using Plumix.Foundation;
using System.Runtime.CompilerServices;
using Plumix.Rendering;
using Plumix.UI;
using Xunit;

namespace Plumix.Tests;

// C#-only test infrastructure: flutter_test's `paints` matcher (flutter_test/lib/src/mock_canvas.dart)
// and `TestRecordingPaintingContext` (flutter_test/lib/src/recording_canvas.dart), over the debug call
// list Plumix's `Canvas` records. Only the predicates the ported tests use are implemented.

/// <summary>
/// flutter_test's <c>TestRecordingPaintingContext</c>: children and pushed layers paint inline into one
/// recording canvas, and clips go straight to that canvas.
/// </summary>
internal sealed class TestRecordingPaintingContext(Canvas? canvas = null)
    : PaintingContext(new OffsetLayer(), default)
{
    private readonly Canvas _canvas = canvas ?? new Canvas(new PictureRecorder());

    public override Canvas Canvas => _canvas;

    /// <summary>The recorded calls, in order.</summary>
    public IReadOnlyList<CanvasCall> Calls => _canvas.DebugCalls;

    public override void PaintChild(RenderObject child, Offset offset) => child.Paint(this, offset);

    public override void PushLayer(
        ContainerLayer childLayer,
        PaintingContextCallback painter,
        Offset offset,
        Rect? childPaintBounds = null)
    {
        painter(this, offset);
    }

    public override ClipRectLayer? PushClipRect(
        bool needsCompositing,
        Offset offset,
        Rect clipRect,
        PaintingContextCallback painter,
        Clip clipBehavior = Clip.HardEdge,
        ClipRectLayer? oldLayer = null)
    {
        Rect shifted = clipRect.Shift(new Offset(offset.Dx, offset.Dy));
        ClipRectAndPaint(shifted, clipBehavior, shifted, () => painter(this, offset));
        return null;
    }

    public override ClipRRectLayer? PushClipRRect(
        bool needsCompositing,
        Offset offset,
        Rect bounds,
        RRect clipRRect,
        PaintingContextCallback painter,
        Clip clipBehavior = Clip.AntiAlias,
        ClipRRectLayer? oldLayer = null)
    {
        ClipRRectAndPaint(clipRRect.Shift(offset), clipBehavior, bounds.Shift(offset), () => painter(this, offset));
        return null;
    }

    public override ClipRSuperellipseLayer? PushClipRSuperellipse(
        bool needsCompositing,
        Offset offset,
        Rect bounds,
        RSuperellipse clipRSuperellipse,
        PaintingContextCallback painter,
        Clip clipBehavior = Clip.AntiAlias,
        ClipRSuperellipseLayer? oldLayer = null)
    {
        ClipRSuperellipseAndPaint(
            clipRSuperellipse.Shift(offset),
            clipBehavior,
            bounds.Shift(offset),
            () => painter(this, offset));
        return null;
    }

    public override ClipPathLayer? PushClipPath(
        bool needsCompositing,
        Offset offset,
        Rect bounds,
        Plumix.UI.Path clipPath,
        PaintingContextCallback painter,
        Clip clipBehavior = Clip.AntiAlias,
        ClipPathLayer? oldLayer = null)
    {
        ClipPathAndPaint(clipPath.Shift(offset), clipBehavior, bounds.Shift(offset), () => painter(this, offset));
        return null;
    }
}

/// <summary>Records what a render object paints, the way flutter_test's <c>paints</c> matcher does.</summary>
internal static class PaintRecording
{
    /// <summary>
    /// Keeps the canvas call log on in profile and release builds, as flutter_test's recording canvas
    /// is, so paint assertions do not depend on the build mode.
    /// </summary>
    [ModuleInitializer]
    internal static void RecordCanvasCallsInEveryBuildMode() => Canvas.DebugRecordCallsInEveryBuildMode = true;

    /// <summary>Paints <paramref name="renderObject"/> at the origin into a recording context.</summary>
    public static IReadOnlyList<CanvasCall> Record(RenderObject renderObject)
    {
        ArgumentNullException.ThrowIfNull(renderObject);
        var context = new TestRecordingPaintingContext();
        renderObject.Paint(context, default);
        return context.Calls;
    }

    /// <summary>flutter_test's <c>paintsExactlyCountTimes(#method, count)</c> counterpart.</summary>
    public static int CountCalls(this IReadOnlyList<CanvasCall> calls, string method) =>
        calls.Count(call => call.Method == method);
}

/// <summary>
/// flutter_test's <c>PaintPattern</c>: each step matches the next recorded call of its kind, which must
/// then carry the step's arguments; calls of other kinds in between are skipped.
/// </summary>
internal sealed class PaintPattern
{
    private readonly List<Step> _steps = [];

    /// <summary>flutter_test's <c>paints</c>: a new, empty pattern.</summary>
    public static PaintPattern Paints => new();

    public PaintPattern Rect(
        Rect? rect = null,
        Color? color = null,
        PaintingStyle? style = null,
        double? strokeWidth = null,
        bool? hasMaskFilter = null) => Add(
        "drawRect",
        call => Check(call, color, style, strokeWidth)
                ?? (rect is { } expected && call.Rect != expected ? $"rect {call.Rect} != {expected}" : null)
                ?? (hasMaskFilter is { } mask && (call.MaskFilter is not null) != mask
                    ? $"hasMaskFilter {call.MaskFilter is not null} != {mask}"
                    : null));

    public PaintPattern RRect(
        RRect? rrect = null,
        Color? color = null,
        PaintingStyle? style = null,
        double? strokeWidth = null,
        bool? hasMaskFilter = null) => Add(
        "drawRRect",
        call => Check(call, color, style, strokeWidth)
                ?? (hasMaskFilter is { } mask && (call.MaskFilter is not null) != mask
                    ? $"hasMaskFilter {call.MaskFilter is not null} != {mask}"
                    : null)
                ?? (rrect is { } expected && !RRectNearlyEquals(call.RRect, expected)
                    ? $"rrect {call.RRect} != {expected}"
                    : null));

    /// <summary>mock_canvas.dart's <c>..drrect(...)</c>: both rounded rectangles are compared exactly.</summary>
    public PaintPattern DRRect(
        RRect? outer = null,
        RRect? inner = null,
        Color? color = null,
        PaintingStyle? style = null,
        double? strokeWidth = null) => Add(
        "drawDRRect",
        call => Check(call, color, style, strokeWidth)
                ?? (outer is { } o && call.RRect != o ? $"outer {call.RRect} != {o}" : null)
                ?? (inner is { } i && call.InnerRRect != i ? $"inner {call.InnerRRect} != {i}" : null));

    /// <summary><c>..rsuperellipse(rsuperellipse: ...)</c>; the canvas records the shape's path.</summary>
    public PaintPattern RSuperellipse(
        RSuperellipse? rsuperellipse = null,
        Color? color = null,
        PaintingStyle? style = null,
        double? strokeWidth = null) => Add(
        "drawRSuperellipse",
        call => Check(call, color, style, strokeWidth)
                ?? (rsuperellipse is { } expected
                    ? PathMatchers.CoversSameAreaAs(
                        call.Path!,
                        expected.ToPath(),
                        Plumix.UI.Rect.FromLTRB(0.0, 0.0, expected.Right + 10.0, expected.Bottom + 10.0))
                    : null));

    // mock_canvas.dart `_RRectPaintPredicate`: edges and radii compared within 0.0001.
    private static bool RRectNearlyEquals(RRect? actual, RRect expected)
    {
        const double eps = .0001;
        if (actual is not { } a)
        {
            return false;
        }

        static bool Near(double x, double y) => Math.Abs(x - y) <= eps;
        return Near(a.Left, expected.Left) && Near(a.Right, expected.Right)
               && Near(a.Top, expected.Top) && Near(a.Bottom, expected.Bottom)
               && Near(a.BottomLeft.X, expected.BottomLeft.X) && Near(a.BottomLeft.Y, expected.BottomLeft.Y)
               && Near(a.BottomRight.X, expected.BottomRight.X) && Near(a.BottomRight.Y, expected.BottomRight.Y)
               && Near(a.TopLeft.X, expected.TopLeft.X) && Near(a.TopLeft.Y, expected.TopLeft.Y)
               && Near(a.TopRight.X, expected.TopRight.X) && Near(a.TopRight.Y, expected.TopRight.Y);
    }

    public PaintPattern Circle(
        double? x = null,
        double? y = null,
        double? radius = null,
        Color? color = null,
        PaintingStyle? style = null,
        double? strokeWidth = null,
        bool? hasMaskFilter = null) => Add(
        "drawCircle",
        call => Check(call, color, style, strokeWidth)
                ?? (hasMaskFilter is { } mask && (call.MaskFilter is not null) != mask
                    ? $"hasMaskFilter {call.MaskFilter is not null} != {mask}"
                    : null)
                ?? (x is { } ex && call.Center!.Value.Dx != ex ? $"x {call.Center!.Value.Dx} != {ex}" : null)
                ?? (y is { } ey && call.Center!.Value.Dy != ey ? $"y {call.Center!.Value.Dy} != {ey}" : null)
                ?? (radius is { } er && call.Radius != er ? $"radius {call.Radius} != {er}" : null));

    /// <summary>mock_canvas.dart's <c>..arc(...)</c>.</summary>
    public PaintPattern Arc(
        Rect? rect = null,
        Color? color = null,
        PaintingStyle? style = null,
        double? strokeWidth = null,
        StrokeCap? strokeCap = null,
        double? startAngle = null,
        double? sweepAngle = null) => Add(
        "drawArc",
        call => Check(call, color, style, strokeWidth)
                ?? (startAngle is { } start && Math.Abs(call.StartAngle!.Value - start) > 1e-10
                    ? $"startAngle {call.StartAngle} != {start}"
                    : null)
                ?? (sweepAngle is { } sweep && Math.Abs(call.SweepAngle!.Value - sweep) > 1e-10
                    ? $"sweepAngle {call.SweepAngle} != {sweep}"
                    : null)
                ?? (rect is { } expected && call.Rect != expected ? $"rect {call.Rect} != {expected}" : null)
                ?? (strokeCap is { } cap && call.Paint?.StrokeCap != cap
                    ? $"strokeCap {call.Paint?.StrokeCap} != {cap}"
                    : null));

    public PaintPattern Path(
        Color? color = null,
        IEnumerable<Offset>? includes = null,
        IEnumerable<Offset>? excludes = null,
        PaintingStyle? style = null,
        double? strokeWidth = null,
        bool? hasMaskFilter = null) => Add(
        "drawPath",
        call => Check(call, color, style, strokeWidth)
                ?? (hasMaskFilter is { } mask && (call.MaskFilter is not null) != mask
                    ? $"hasMaskFilter {call.MaskFilter is not null} != {mask}"
                    : null)
                ?? CheckPath(call.Path, includes, excludes));

    public PaintPattern Line(
        Offset? p1 = null,
        Offset? p2 = null,
        Color? color = null,
        double? strokeWidth = null,
        bool? hasMaskFilter = null) => Add(
        "drawLine",
        call => Check(call, color, null, strokeWidth)
                ?? (hasMaskFilter is { } mask && (call.MaskFilter is not null) != mask
                    ? $"hasMaskFilter {call.MaskFilter is not null} != {mask}"
                    : null)
                ?? (p1 is { } start && call.Offset != start ? $"p1 {call.Offset} != {start}" : null)
                ?? (p2 is { } end && call.EndOffset != end ? $"p2 {call.EndOffset} != {end}" : null));

    public PaintPattern Paragraph(Offset? offset = null) => Add(
        "drawParagraph",
        call => offset is { } expected && call.Offset != expected ? $"offset {call.Offset} != {expected}" : null);

    public PaintPattern Shadow(Color? color = null, double? elevation = null) => Add(
        "drawShadow",
        call => (color is { } expected && !ColorsMatch(call.Color, expected)
                    ? $"color {call.Color} != {expected}"
                    : null)
                ?? (elevation is { } e && call.Elevation != e ? $"elevation {call.Elevation} != {e}" : null));

    public PaintPattern Save() => Add("save", _ => null);

    /// <summary>mock_canvas.dart's <c>..saveLayer()</c>.</summary>
    public PaintPattern SaveLayer(Rect? bounds = null) => Add(
        "saveLayer",
        call => bounds is { } expected && call.Rect != expected ? $"bounds {call.Rect} != {expected}" : null);

    /// <summary>
    /// mock_canvas.dart's <c>..drawImageRect(source:, destination:)</c> (its <c>..image()</c> step matches
    /// <c>drawImage</c> only).
    /// </summary>
    public PaintPattern DrawImageRect(Rect? source = null, Rect? destination = null) => Add(
        "drawImageRect",
        call => (source is { } src && call.SourceRect != src ? $"source {call.SourceRect} != {src}" : null)
                ?? (destination is { } dst && call.Rect != dst ? $"destination {call.Rect} != {dst}" : null));

    public PaintPattern Restore() => Add("restore", _ => null);

    public PaintPattern Translate(double? x = null, double? y = null) => Add(
        "translate",
        call => (x is { } ex && call.Dx != ex ? $"dx {call.Dx} != {ex}" : null)
                ?? (y is { } ey && call.Dy != ey ? $"dy {call.Dy} != {ey}" : null));

    public PaintPattern Scale(double? x = null, double? y = null) => Add(
        "scale",
        call => (x is { } ex && call.Dx != ex ? $"sx {call.Dx} != {ex}" : null)
                ?? (y is { } ey && call.Dy != ey ? $"sy {call.Dy} != {ey}" : null));

    public PaintPattern Rotate(double? angle = null) => Add(
        "rotate",
        call => angle is { } expected && call.Radius != expected ? $"angle {call.Radius} != {expected}" : null);

    public PaintPattern ClipRect(Rect? rect = null) => Add(
        "clipRect",
        call => rect is { } expected && call.Rect != expected ? $"rect {call.Rect} != {expected}" : null);

    public PaintPattern ClipRRect(RRect? rrect = null) => Add(
        "clipRRect",
        call => rrect is { } expected && call.RRect != expected ? $"rrect {call.RRect} != {expected}" : null);

    public PaintPattern ClipPath() => Add("clipPath", _ => null);

    /// <summary><c>..clipPath(pathMatcher: isPathThat(includes: ..., excludes: ...))</c>.</summary>
    public PaintPattern ClipPath(IEnumerable<Offset> includes, IEnumerable<Offset> excludes) => Add(
        "clipPath",
        call => CheckPath(call.Path, includes, excludes));

    /// <summary>
    /// <c>..clipPath(pathMatcher: coversSameAreaAs(expected, areaToCompare: ..., sampleSize: ...))</c>.
    /// </summary>
    public PaintPattern ClipPath(Plumix.UI.Path coversSameAreaAs, Rect areaToCompare, int sampleSize = 20) => Add(
        "clipPath",
        call => call.Path is null
            ? "the call recorded no path"
            : PathMatchers.CoversSameAreaAs(call.Path, coversSameAreaAs, areaToCompare, sampleSize));

    /// <summary>
    /// mock_canvas.dart's <c>..something(predicate)</c>: skips calls until <paramref name="predicate"/>
    /// returns true for one; a predicate that throws fails the match with its message.
    /// </summary>
    public PaintPattern Something(Func<CanvasCall, bool> predicate)
    {
        _steps.Add(new Step("something", null, (calls, index) =>
        {
            while (index < calls.Count)
            {
                CanvasCall call = calls[index];
                index++;
                string? failure = RunPredicate(predicate, call, out bool matched);
                if (failure is not null)
                {
                    return (index, $"a \"something\" step considered {call.Method} incorrect: {failure}");
                }

                if (matched)
                {
                    return (index, null);
                }
            }

            return (index, "none of the painted methods satisfied the \"something\" step");
        }));
        return this;
    }

    /// <summary>
    /// mock_canvas.dart's <c>..saveRestore()</c>: skips calls to the next save, then to its matching restore.
    /// </summary>
    public PaintPattern SaveRestore()
    {
        _steps.Add(new Step("saveRestore", null, (calls, index) =>
        {
            while (index < calls.Count && calls[index].Method != "save")
            {
                index++;
            }

            int depth = 0;
            while (index < calls.Count)
            {
                string method = calls[index].Method;
                index++;
                if (method == "save")
                {
                    depth++;
                }
                else if (method == "restore" && --depth == 0)
                {
                    return (index, null);
                }
            }

            return (index, "the next save had no matching restore");
        }));
        return this;
    }

    /// <summary>
    /// mock_canvas.dart's <c>..everything(predicate)</c>: every remaining call must satisfy
    /// <paramref name="predicate"/>.
    /// </summary>
    public PaintPattern Everything(Func<CanvasCall, bool> predicate)
    {
        _steps.Add(new Step("everything", null, (calls, index) =>
        {
            if (index >= calls.Count)
            {
                return (index, "no calls were left for the \"everything\" step");
            }

            while (index < calls.Count)
            {
                CanvasCall call = calls[index];
                index++;
                string? failure = RunPredicate(predicate, call, out bool matched);
                if (failure is not null || !matched)
                {
                    return (index, $"an \"everything\" step considered {call.Method} incorrect: {failure}");
                }
            }

            return (index, null);
        }));
        return this;
    }

    private static string? RunPredicate(Func<CanvasCall, bool> predicate, CanvasCall call, out bool matched)
    {
        try
        {
            matched = predicate(call);
            return null;
        }
        catch (Exception exception)
        {
            matched = false;
            return exception.Message;
        }
    }

    /// <summary>Whether <paramref name="calls"/> match; <c>isNot(paints..)</c> is its negation.</summary>
    public bool Matches(IReadOnlyList<CanvasCall> calls) => Describe(calls) is null;

    /// <summary>Why <paramref name="calls"/> do not match, or null when they do.</summary>
    public string? Describe(IReadOnlyList<CanvasCall> calls)
    {
        if (calls.Count == 0)
        {
            return "painted nothing";
        }

        int index = 0;
        for (int stepIndex = 0; stepIndex < _steps.Count; stepIndex++)
        {
            Step step = _steps[stepIndex];
            if (step.Match is not null)
            {
                (index, string? matchFailure) = step.Match(calls, index);
                if (matchFailure is not null)
                {
                    return $"step {stepIndex} ({step.Method}): {matchFailure}";
                }

                continue;
            }

            while (index < calls.Count && calls[index].Method != step.Method)
            {
                index++;
            }

            if (index >= calls.Count)
            {
                return $"step {stepIndex} ({step.Method}): no matching call; painted "
                       + string.Join(", ", calls.Select(call => call.Method));
            }

            if (step.Check!(calls[index]) is { } failure)
            {
                return $"step {stepIndex} ({step.Method}) at call {index}: {failure}";
            }

            index++;
        }

        return null;
    }

    private PaintPattern Add(string method, Func<CanvasCall, string?> check)
    {
        _steps.Add(new Step(method, check, null));
        return this;
    }

    // mock_canvas.dart's `_colorsMatch`: same colour space, every channel within 1/255.
    private static bool ColorsMatch(Color? actual, Color expected)
    {
        const double limit = 1.0 / 255.0;
        return actual is not null
               && actual.ColorSpace == expected.ColorSpace
               && Math.Abs(actual.A - expected.A) < limit
               && Math.Abs(actual.R - expected.R) < limit
               && Math.Abs(actual.G - expected.G) < limit
               && Math.Abs(actual.B - expected.B) < limit;
    }

    private static string? Check(CanvasCall call, Color? color, PaintingStyle? style, double? strokeWidth)
    {
        if (color is { } expectedColor && !ColorsMatch(call.Color, expectedColor))
        {
            return $"color {call.Color} != {expectedColor}";
        }

        if (style is { } expectedStyle && call.Style != expectedStyle)
        {
            return $"style {call.Style} != {expectedStyle}";
        }

        if (strokeWidth is { } expectedWidth && call.StrokeWidth != expectedWidth)
        {
            return $"strokeWidth {call.StrokeWidth} != {expectedWidth}";
        }

        return null;
    }

    internal static string? CheckPath(
        Plumix.UI.Path? path,
        IEnumerable<Offset>? includes,
        IEnumerable<Offset>? excludes)
    {
        if (path is null)
        {
            return includes is null && excludes is null ? null : "the call recorded no path";
        }

        foreach (Offset point in includes ?? [])
        {
            if (!path.Contains(point))
            {
                return $"path does not contain {point}";
            }
        }

        foreach (Offset point in excludes ?? [])
        {
            if (path.Contains(point))
            {
                return $"path unexpectedly contains {point}";
            }
        }

        return null;
    }

    private readonly record struct Step(
        string Method,
        Func<CanvasCall, string?>? Check,
        Func<IReadOnlyList<CanvasCall>, int, (int Index, string? Failure)>? Match);
}

/// <summary>xUnit assertions over <see cref="PaintPattern"/>.</summary>
internal static class PaintAssert
{
    /// <summary><c>expect(renderObject, paints..)</c>.</summary>
    public static void Paints(RenderObject renderObject, PaintPattern pattern) =>
        Paints(PaintRecording.Record(renderObject), pattern);

    /// <summary>
    /// <c>expect(finder, paints..)</c>: what the single match's render object paints (live tester).
    /// </summary>
    public static void Paints(Finder finder, PaintPattern pattern) =>
        Paints(FrameworkDartTester.RequireCurrent().RecordPaint(finder), pattern);

    /// <summary><c>expect(finder, isNot(paints..))</c>.</summary>
    public static void DoesNotPaint(Finder finder, PaintPattern pattern) =>
        DoesNotPaint(FrameworkDartTester.RequireCurrent().RenderObject<RenderObject>(finder), pattern);

    /// <summary><c>expect((Canvas canvas) => ..., paints..)</c>.</summary>
    public static void Paints(Action<Canvas> paint, PaintPattern pattern)
    {
        var context = new TestRecordingPaintingContext();
        paint(context.Canvas);
        Paints(context.Calls, pattern);
    }

    /// <summary><c>expect((PaintingContext context, Offset offset) => ..., paints..)</c>.</summary>
    public static void Paints(Action<PaintingContext, Offset> paint, PaintPattern pattern)
    {
        var context = new TestRecordingPaintingContext();
        paint(context, default);
        Paints(context.Calls, pattern);
    }

    /// <summary><c>expect((PaintingContext context, Offset offset) => ..., isNot(paints..))</c>.</summary>
    public static void DoesNotPaint(Action<PaintingContext, Offset> paint, PaintPattern pattern)
    {
        var context = new TestRecordingPaintingContext();
        paint(context, default);
        Assert.False(pattern.Matches(context.Calls), "the paint pattern unexpectedly matched");
    }

    /// <summary><c>expect(path, isPathThat(includes: ..., excludes: ...))</c>.</summary>
    public static void PathThat(
        Plumix.UI.Path? path,
        IEnumerable<Offset>? includes = null,
        IEnumerable<Offset>? excludes = null) =>
        Assert.Null(PaintPattern.CheckPath(path, includes ?? [], excludes ?? []));

    /// <summary><c>expect((Canvas canvas) => ..., paintsAssertion)</c>.</summary>
    public static void PaintsAssertion(Action<Canvas> paint) =>
        Assert.Throws<AssertionError>(() => paint(new TestRecordingPaintingContext().Canvas));

    public static void Paints(IReadOnlyList<CanvasCall> calls, PaintPattern pattern)
    {
        if (pattern.Describe(calls) is { } failure)
        {
            Assert.Fail(failure);
        }
    }

    /// <summary>
    /// <c>expect(renderObject, paintsNothing)</c>: nothing but <c>save</c>/<c>restore</c> was recorded.
    /// </summary>
    public static void PaintsNothing(Finder finder) =>
        PaintsNothing(FrameworkDartTester.RequireCurrent().RenderObject<RenderObject>(finder));

    public static void PaintsNothing(RenderObject renderObject)
    {
        List<string> painting = PaintRecording.Record(renderObject)
            .Where(call => call.Method is not ("save" or "restore"))
            .Select(call => call.Method)
            .ToList();
        Assert.True(painting.Count == 0, "painted something: " + string.Join(", ", painting));
    }

    /// <summary><c>expect(renderObject, isNot(paints..))</c>.</summary>
    public static void DoesNotPaint(RenderObject renderObject, PaintPattern pattern) =>
        Assert.False(pattern.Matches(PaintRecording.Record(renderObject)), "the paint pattern unexpectedly matched");
}

/// <summary>flutter_test's path matchers (matchers.dart).</summary>
internal static class PathMatchers
{
    /// <summary><c>expect(path, isPathThat(includes: ..., excludes: ...))</c>.</summary>
    public static void AssertPathThat(
        Plumix.UI.Path path,
        IEnumerable<Offset> includes,
        IEnumerable<Offset> excludes) => Assert.Null(PaintPattern.CheckPath(path, includes, excludes));

    /// <summary><c>expect(path, isUnitCircle)</c>.</summary>
    public static void AssertUnitCircle(Plumix.UI.Path path) => AssertPathThat(
        path,
        includes:
        [
            new Offset(-0.6035617555492896, 0.2230970398703236),
            new Offset(-0.7738478165627277, 0.5640447581420576),
            new Offset(-0.46090034164788385, -0.692017006684612),
            new Offset(-0.2138540316101296, -0.09997005339529785),
            new Offset(-0.46919827227410416, 0.29581721423767027),
            new Offset(-0.43628713652733153, 0.5065324817995975),
            new Offset(0.49296904381712725, -0.5922438805080081),
            new Offset(0.2901141594861445, -0.3181478162967859),
            new Offset(0.45229946324502146, 0.4324593232323706),
            new Offset(0.11827752132593572, 0.806442226027837),
            new Offset(0.8854165569581154, -0.08604230149167624),
            Offset.Zero,
        ],
        excludes:
        [
            new Offset(-100.0, -100.0),
            new Offset(-100.0, 100.0),
            new Offset(-1.1104403014186688, -1.1234939207590569),
            new Offset(-1.1852827482514838, -0.5029551986333607),
            new Offset(-1.0253256532179804, -0.02034402043932526),
            new Offset(-1.4488532714237397, 0.4948740308904742),
            new Offset(-1.03142206223176, 0.81070400258819),
            new Offset(-1.006747917852356, 1.3712062218039343),
            new Offset(-0.5241429900291878, -1.2852518410112541),
            new Offset(-0.8879593765104428, -0.9999680025850874),
            new Offset(-0.9120835110799488, -0.4361605900585557),
            new Offset(-0.8184877240407303, 1.1202520775469589),
            new Offset(-0.15746058420492282, -1.1905035795387513),
            new Offset(-0.11519948876183506, 1.3848147258237393),
            new Offset(0.0035741796943844495, -1.3383908620447724),
            new Offset(0.34408827443814394, 1.4514436242950461),
            new Offset(0.709487222145941, -1.3468012918181573),
            new Offset(0.6287522653614315, -0.8315879623940617),
            new Offset(0.9716071801865485, 0.24311969613525442),
            new Offset(0.7632982576031955, 0.8329765574976169),
            new Offset(0.9923766847309081, 1.0592617071813715),
            new Offset(1.2696730082820435, -1.0353385446957046),
            new Offset(1.4266154921521208, -0.8382633931857755),
            new Offset(1.298035226938996, -0.11544603567954526),
            new Offset(1.4143230992455558, 0.10842501221141165),
            new Offset(1.465352952354424, 0.6999947490821032),
            new Offset(1.0462985816010146, 1.3874230508561505),
            new Offset(100.0, -100.0),
            new Offset(100.0, 100.0),
        ]);

    /// <summary>
    /// matchers.dart's <c>coversSameAreaAs</c>: samples a <paramref name="sampleSize"/>-square grid (and
    /// a jittered point next to each grid point) and requires both paths to agree on containment.
    /// </summary>
    /// <remarks>
    /// As in Dart, the grid starts at the origin and spans <paramref name="areaToCompare"/>'s size; the
    /// jitter comes from a seeded <see cref="Random"/>, not Dart's <c>Random(1)</c>.
    /// </remarks>
    public static string? CoversSameAreaAs(
        Plumix.UI.Path actual,
        Plumix.UI.Path expected,
        Rect areaToCompare,
        int sampleSize = 20)
    {
        double stepX = areaToCompare.Width / sampleSize;
        double stepY = areaToCompare.Height / sampleSize;
        var random = new Random(1);
        for (int i = 0; i < sampleSize; i += 1)
        {
            for (int j = 0; j < sampleSize; j += 1)
            {
                var offset = new Offset(i * stepX, j * stepY);
                if (Sample(offset) is { } failure)
                {
                    return failure;
                }

                var noise = new Offset(stepX * random.NextDouble(), stepY * random.NextDouble());
                if (Sample(offset + noise) is { } noisyFailure)
                {
                    return noisyFailure;
                }
            }
        }

        return null;

        string? Sample(Offset point) => expected.Contains(point) == actual.Contains(point)
            ? null
            : $"expected path {(expected.Contains(point) ? "contains" : "does not contain")} {point}, actual "
              + $"{(actual.Contains(point) ? "does" : "does not")}";
    }
}
