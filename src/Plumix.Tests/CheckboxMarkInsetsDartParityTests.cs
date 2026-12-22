using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using MaterialWidget = Plumix.Material.Material;

namespace Plumix.Tests;

// Dart parity source: material_ui/lib/src/checkbox.dart, checkbox_theme.dart
// Mirrors material-ui-src/test/checkbox_test.dart and checkbox_theme_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class CheckboxMarkInsetsDartParityTests : IDisposable
{
    public CheckboxMarkInsetsDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
        // flutter_test: defaultTargetPlatform == android.
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.Android;
    }

    public void Dispose()
    {
        PlatformDefaults.DebugTargetPlatformOverride = null;
        FocusManager.Instance.ResetForTests();
    }

    private static FrameworkDartTester CreateTester() =>
        new(fakeGestureTimers: true, semanticsEnabled: true, registerTestTextInput: true);

    private static Widget PadFrame(
        bool? value,
        EdgeInsets? markInsets = null,
        bool tristate = false,
        CheckboxThemeData? checkboxTheme = null) => new MaterialApp(
        theme: checkboxTheme is null ? null : new ThemeData(checkboxTheme: checkboxTheme),
        home: new MaterialWidget(
            child: new Center(
                child: new Checkbox(
                    value: value,
                    tristate: tristate,
                    markInsets: markInsets,
                    onChanged: _ => { }))));

    private static void PumpFrame(FrameworkDartTester tester, Widget frame)
    {
        tester.PumpWidget(frame);
        tester.PumpAndSettle();
    }

    // The bounds of the check mark path painted by the checkbox under test.
    private static Rect PaintedCheckBounds(FrameworkDartTester tester) => tester
        .RecordPaint(Find.ByType<Checkbox>())
        .First(call => call.Method == "drawPath" && call.Style == PaintingStyle.Stroke)
        .Path!.GetBounds();

    // The length of the indeterminate dash painted by the checkbox under test.
    private static double PaintedDashLength(FrameworkDartTester tester)
    {
        CanvasCall line = tester.RecordPaint(Find.ByType<Checkbox>()).First(call => call.Method == "drawLine");
        return (line.EndOffset!.Value - line.Offset!.Value).Distance;
    }

    // Flutter: 'Checkbox.markInsets defaults to null'
    [Fact]
    public void MarkInsetsDefaultsToNull()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(PadFrame(true));
        Assert.Null(tester.Widget<Checkbox>(Find.ByType<Checkbox>()).MarkInsets);
    }

    // Flutter: 'Checkbox with no markInsets paints the check at full stroke width'
    [DebugOnlyFact]
    public void NoMarkInsetsPaintsTheCheckAtFullStrokeWidth()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpFrame(tester, PadFrame(true));
        PaintAssert.Paints(Find.ByType<Checkbox>(), PaintPattern.Paints.Path(strokeWidth: 2.0));
    }

    // Flutter: 'Checkbox.markInsets shrinks the check mark and its stroke'
    [DebugOnlyFact]
    public void MarkInsetsShrinksTheCheckMarkAndItsStroke()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpFrame(tester, PadFrame(true, markInsets: EdgeInsets.All(4.5)));
        // inner = 18 - 9 = 9, scale = 9/18 = 0.5, strokeWidth = 2.0 * 0.5 = 1.0
        PaintAssert.Paints(Find.ByType<Checkbox>(), PaintPattern.Paints.Path(strokeWidth: 1.0));
    }

    // Flutter: 'Checkbox.markInsets shrinks the indeterminate dash'
    [DebugOnlyFact]
    public void MarkInsetsShrinksTheIndeterminateDash()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpFrame(tester, PadFrame(null, tristate: true, markInsets: EdgeInsets.All(4.5)));
        PaintAssert.Paints(Find.ByType<Checkbox>(), PaintPattern.Paints.Line(strokeWidth: 1.0));
    }

    // Flutter: 'Checkbox.markInsets larger than the box collapses the mark without crashing'
    [DebugOnlyFact]
    public void MarkInsetsLargerThanTheBoxCollapsesTheMarkWithoutCrashing()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpFrame(tester, PadFrame(true, markInsets: EdgeInsets.All(9.0)));
        Assert.Null(tester.TakeException());
        PaintAssert.DoesNotPaint(Find.ByType<Checkbox>(), PaintPattern.Paints.Path());
    }

    // Flutter: 'Checkbox.markInsets falls back to CheckboxThemeData.markInsets'
    [DebugOnlyFact]
    public void MarkInsetsFallsBackToTheTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpFrame(tester, PadFrame(
            true,
            checkboxTheme: new CheckboxThemeData(MarkInsets: EdgeInsets.All(4.5))));
        PaintAssert.Paints(Find.ByType<Checkbox>(), PaintPattern.Paints.Path(strokeWidth: 1.0));
    }

    // Flutter: 'Checkbox.markInsets overrides CheckboxThemeData.markInsets'
    [DebugOnlyFact]
    public void MarkInsetsOverridesTheTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpFrame(tester, PadFrame(
            true,
            markInsets: EdgeInsets.All(4.5),
            checkboxTheme: new CheckboxThemeData(MarkInsets: EdgeInsets.Zero)));
        PaintAssert.Paints(Find.ByType<Checkbox>(), PaintPattern.Paints.Path(strokeWidth: 1.0));
    }

    // Flutter: 'Checkbox.markInsets keeps the check mark proportional with asymmetric insets'
    [DebugOnlyFact]
    public void MarkInsetsKeepsTheCheckMarkProportionalWithAsymmetricInsets()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpFrame(tester, PadFrame(true));
        Rect uninset = PaintedCheckBounds(tester);
        double aspect = uninset.Width / uninset.Height;

        // Each of these leaves a different amount of room on each axis. The mark shrinks to the smaller of
        // the two, so its shape never changes.
        foreach (EdgeInsets markInsets in new[]
                 {
                     EdgeInsets.Only(left: 9.0),
                     EdgeInsets.Only(top: 9.0),
                     EdgeInsets.Only(right: 4.5),
                     EdgeInsets.Symmetric(horizontal: 6.0),
                 })
        {
            PumpFrame(tester, PadFrame(true, markInsets: markInsets));
            Rect inset = PaintedCheckBounds(tester);
            Assert.Equal(aspect, inset.Width / inset.Height, 0.001);
            Assert.True(inset.Width <= uninset.Width);
            Assert.True(inset.Height <= uninset.Height);
        }
    }

    // Flutter: 'Checkbox.markInsets centers a half-size mark in the right half of the box'
    [DebugOnlyFact]
    public void MarkInsetsCentersAHalfSizeMarkInTheRightHalfOfTheBox()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpFrame(tester, PadFrame(true));
        Rect uninset = PaintedCheckBounds(tester);
        // The 18x18 box is centered in the checkbox's render box.
        Size size = tester.GetSize(Find.ByType<Checkbox>());
        var boxOrigin = new Offset((size.Width / 2.0) - 9.0, (size.Height / 2.0) - 9.0);

        PumpFrame(tester, PadFrame(true, markInsets: EdgeInsets.Only(left: 9.0)));
        Rect inset = PaintedCheckBounds(tester);

        // The remaining space is 9x18, so the mark is drawn in a 9x9 square at (9, 4.5) within the box:
        // half size, vertically centered.
        Assert.Equal(boxOrigin.Dx + 9.0 + ((uninset.Left - boxOrigin.Dx) / 2.0), inset.Left, 0.001);
        Assert.Equal(boxOrigin.Dy + 4.5 + ((uninset.Top - boxOrigin.Dy) / 2.0), inset.Top, 0.001);
        Assert.Equal(uninset.Width / 2.0, inset.Width, 0.001);
        Assert.Equal(uninset.Height / 2.0, inset.Height, 0.001);
    }

    // Flutter: 'Checkbox.markInsets shrinks the indeterminate dash by the smaller inset'
    [DebugOnlyFact]
    public void MarkInsetsShrinksTheIndeterminateDashByTheSmallerInset()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpFrame(tester, PadFrame(null, tristate: true));
        double uninset = PaintedDashLength(tester);

        // Only the horizontal axis is inset, but the dash still scales by half, matching the check mark
        // rather than stretching to the inner width.
        PumpFrame(tester, PadFrame(null, tristate: true, markInsets: EdgeInsets.Only(left: 9.0)));
        Assert.Equal(uninset / 2.0, PaintedDashLength(tester), 0.001);
    }

    // Flutter: 'CheckboxThemeData copyWith, ==, hashCode basics' and 'Checkbox theme lerp ...', for
    // `markInsets`.
    [Fact]
    public void ThemeDataCarriesMarkInsets()
    {
        Assert.Equal(
            new CheckboxThemeData(MarkInsets: EdgeInsets.All(2.0)),
            new CheckboxThemeData().CopyWith(markInsets: EdgeInsets.All(2.0)));
        Assert.NotEqual(
            new CheckboxThemeData(MarkInsets: EdgeInsets.All(2.0)),
            new CheckboxThemeData(MarkInsets: EdgeInsets.All(3.0)));

        var a = new CheckboxThemeData(MarkInsets: EdgeInsets.All(4.0));
        var b = new CheckboxThemeData(MarkInsets: EdgeInsets.All(2.0));
        Assert.Null(CheckboxThemeData.Lerp(null, null, 0).MarkInsets);
        Assert.Equal(EdgeInsets.All(2.0), CheckboxThemeData.Lerp(a, null, 0.5).MarkInsets);
        Assert.Equal(EdgeInsets.All(1.0), CheckboxThemeData.Lerp(null, a, 0.25).MarkInsets);
        Assert.Equal(EdgeInsets.All(3.0), CheckboxThemeData.Lerp(a, b, 0.5).MarkInsets);
    }
}
