using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: cupertino_ui/test/sliding_segmented_control_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoSlidingSegmentedControlDartParityTests
{
    private static readonly ValueKey<string> ControlKey = new("Segmented Control");
    private static readonly IconData TestIcon = new(1);

    // Dart's `boilerplate`, `groupValue` and `defaultCallback`. String keys, because C#'s `T?` of an
    // int cannot be null.
    private sealed class Model
    {
        public Model(string? groupValue, params string[] labels)
        {
            GroupValue = groupValue;
            Children = labels.Select((label, index) => (label, index)).ToDictionary(
                pair => $"{pair.index}",
                pair => (Widget)new Text(pair.label));
            OnValueChanged = value => SetState(() => GroupValue = value);
        }

        public string? GroupValue;
        public IReadOnlyDictionary<string, Widget> Children;
        public HashSet<string>? DisabledChildren;
        public Action<string?> OnValueChanged;
        public EdgeInsetsGeometry? Padding;
        public bool ProportionalWidth;
        public bool IsMomentary;
        public CupertinoDynamicColor? ThumbColor;
        public Color? BackgroundColor;
        public TextDirection TextDirection = TextDirection.Ltr;
        public Func<Widget, Widget> Wrap = child => child;

        public StateSetter SetState { get; private set; } = null!;

        public Widget Control() => new CupertinoSlidingSegmentedControl<string>(
            key: ControlKey,
            children: Children,
            groupValue: GroupValue,
            onValueChanged: OnValueChanged,
            disabledChildren: DisabledChildren,
            padding: Padding,
            thumbColor: ThumbColor,
            backgroundColor: BackgroundColor,
            proportionalWidth: ProportionalWidth,
            isMomentary: IsMomentary);

        public Widget Build() => new Directionality(
            TextDirection,
            new Center(child: new StatefulBuilder((_, setState) =>
            {
                SetState = setState;
                return Wrap(Control());
            })));

        public Finder Segment(string key) =>
            Find.Ancestor(of: Find.ByWidget(Children[key]), matching: Find.ByType<MetaData>());
    }

    private static Model Simple() => new("0", "Child 1", "Child 2");

    private static Model Abc() => new("0", "A", "B", "C");

    private static Model Sized(params double[] widths) => new("0")
    {
        Children = Widths(widths),
    };

    private static Dictionary<string, Widget> Widths(params double[] widths) =>
        widths.Select((width, index) => (width, index)).ToDictionary(
            pair => $"{pair.index}",
            pair => (Widget)new SizedBox(width: pair.width, child: new Text($"{pair.index}")));

    private static RenderSlidingSegmentedControl<string> GetRender(FrameworkDartTester tester) =>
        tester.AllRenderObjects.OfType<RenderSlidingSegmentedControl<string>>().First();

    private static int? HighlightedIndex(FrameworkDartTester tester) => GetRender(tester).HighlightedIndex;

    private static double ThumbScale(FrameworkDartTester tester) => GetRender(tester).ThumbScale;

    private static Rect ThumbRect(FrameworkDartTester tester)
    {
        RenderSlidingSegmentedControl<string> render = GetRender(tester);
        return render.CurrentThumbRect!.Value.Shift(render.LocalToGlobal(Offset.Zero));
    }

    private static double Opacity(FrameworkDartTester tester, string label) =>
        tester.RenderObject<RenderAnimatedOpacity>(
            Find.Ancestor(matching: Find.ByType<AnimatedOpacity>(), of: Find.Text(label))).Opacity.Value;

    private static void ExpectClose(double expected, double actual, double epsilon = 0.01) =>
        Assert.InRange(actual, expected - epsilon, expected + epsilon);

    private static void ExpectClose(Offset expected, Offset actual)
    {
        ExpectClose(expected.Dx, actual.Dx);
        ExpectClose(expected.Dy, actual.Dy);
    }

    // The unscaled thumb stays put while the pressed label shrinks towards the control's edge:
    // `edge` is -1 for the leading segment, 1 for the trailing one.
    private static void ExpectThumbAt(FrameworkDartTester tester, string label, int edge)
    {
        double delta = tester.GetSize(Find.Text(label)).Width * (1.0 - ThumbScale(tester)) / 2.0;
        ExpectClose(
            tester.GetCenter(Find.Text(label)) - new Offset(edge * delta, 0.0),
            ThumbRect(tester).Center);
    }

    private static TimeSpan Ms(double value) => TimeSpan.FromMilliseconds(value);

    private static TestGesture Press(FrameworkDartTester tester, string label) =>
        tester.StartGesture(tester.GetCenter(Find.Text(label)), PointerDeviceKind.Touch);

    // Starts a long press on "A" and lets the thumb settle.
    private static TestGesture StartDragging(FrameworkDartTester tester)
    {
        TestGesture gesture = Press(tester, "A");
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1.0));
        return gesture;
    }

    [Fact]
    public void NeedAtLeast2Children()
    {
        ArgumentException none = Assert.Throws<ArgumentException>(() => new Model(null).Control());
        Assert.Contains("children", none.Message);
        ArgumentException one = Assert.Throws<ArgumentException>(() => new Model(null, "Child 1").Control());
        Assert.Contains("children", one.Message);
        ArgumentException missing = Assert.Throws<ArgumentException>(
            () => new Model("-1", "Child 1", "Child 2", "Child 3").Control());
        Assert.Contains("groupValue", missing.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void PaddingWorks()
    {
        using var tester = new FrameworkDartTester();
        Model model = Simple();

        void VerifyPadding(EdgeInsets padding)
        {
            Rect rect = padding.DeflateRect(tester.GetRect(Find.ByKey(ControlKey)));
            Assert.Equal(rect.TopLeft, tester.GetTopLeft(model.Segment("0")));
            Assert.Equal(rect.BottomLeft, tester.GetBottomLeft(model.Segment("0")));
            Assert.Equal(rect.TopRight, tester.GetTopRight(model.Segment("1")));
            Assert.Equal(rect.BottomRight, tester.GetBottomRight(model.Segment("1")));
        }

        EdgeInsets padding = EdgeInsets.Symmetric(vertical: 2.0, horizontal: 3.0);
        tester.PumpWidget(model.Build());
        VerifyPadding(padding);
        tester.Tap(Find.Text("Child 2"));
        tester.PumpAndSettle();
        VerifyPadding(padding);

        padding = EdgeInsets.FromLTRB(1.0, 3.0, 5.0, 7.0);
        model.Padding = padding;
        tester.PumpWidget(model.Build());
        VerifyPadding(padding);
        tester.Tap(Find.Text("Child 1"));
        tester.PumpAndSettle();
        VerifyPadding(padding);
    }

    [Fact]
    public void TapChangesToggleState()
    {
        using var tester = new FrameworkDartTester();
        var model = new Model("0", "Child 1", "Child 2", "Child 3");
        tester.PumpWidget(model.Build());
        tester.Tap(Find.Text("Child 2"));
        Assert.Equal("1", model.GroupValue);
        tester.Tap(Find.Text("Child 2"));
        Assert.Equal("1", model.GroupValue);
    }

    [Fact]
    public void SegmentedControlsRespectTheme()
    {
        using var tester = new FrameworkDartTester();
        var model = new Model("0")
        {
            Children = new Dictionary<string, Widget> { ["0"] = new Text("Child 1"), ["1"] = new Icon(TestIcon) },
        };
        tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(brightness: Brightness.Dark),
            home: model.Build()));

        FontWeight? Weight() => tester
            .FirstWidget<DefaultTextStyle>(Find.WidgetWithText<DefaultTextStyle>("Child 1")).Style.FontWeight;

        Assert.Equal(FontWeight.W600, Weight());
        tester.Tap(Find.ByIcon(TestIcon));
        tester.Pump();
        tester.PumpAndSettle();
        Assert.Equal("1", model.GroupValue);
        Assert.Equal(FontWeight.W500, Weight());
    }

    [Fact]
    public void SegmentedControlDarkMode()
    {
        using var tester = new FrameworkDartTester();
        var model = new Model("0", "Child 1", "Child 2")
        {
            ThumbColor = CupertinoColors.SystemGreen,
            BackgroundColor = CupertinoColors.SystemRed,
        };

        Color? Background() => ((ShapeDecoration)tester.Widget<Container>(Find.Descendant(
            of: Find.ByType<UnconstrainedBox>(),
            matching: Find.ByType<Container>())).Decoration!).Color;

        tester.PumpWidget(new MediaQuery(
            new MediaQueryData(PlatformBrightness: Brightness.Light),
            model.Build()));
        ColorMatchers.AssertSameColorAs(CupertinoColors.SystemGreen.Color, GetRender(tester).ThumbColor);
        ColorMatchers.AssertSameColorAs(CupertinoColors.SystemRed.Color, Background()!);

        tester.PumpWidget(new MediaQuery(
            new MediaQueryData(PlatformBrightness: Brightness.Dark),
            model.Build()));
        ColorMatchers.AssertSameColorAs(CupertinoColors.SystemGreen.DarkColor, GetRender(tester).ThumbColor);
        ColorMatchers.AssertSameColorAs(CupertinoColors.SystemRed.DarkColor, Background()!);
    }

    [Fact]
    public void ChildrenCanBeNonTextOrIconWidgets()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Model("0")
        {
            Children = new Dictionary<string, Widget>
            {
                ["0"] = new Text("Child 1"),
                ["1"] = new SizedBox(width: 50.0, height: 50.0),
                ["2"] = new Placeholder(),
            },
        }.Build());
        Assert.Null(tester.TakeException());
    }

    [Theory]
    [InlineData("0", null, 0)]
    [InlineData(null, null, null)]
    // Disabled segment can be selected programmatically.
    [InlineData("0", "0", 0)]
    public void InitialSelection(string? groupValue, string? disabled, int? expected)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Model(groupValue, "Child 1", "Child 2", "Child 3")
        {
            DisabledChildren = disabled is null ? null : [disabled],
        }.Build());
        Assert.Equal(expected, HighlightedIndex(tester));
    }

    [Fact]
    public void LongPressNotSelectedChildInteractions()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Model("2", "Child 1", "Child 2", "Child 3", "Child 4", "Child 5").Build());
        Assert.Equal(1.0, Opacity(tester, "Child 1"));

        TestGesture gesture = Press(tester, "Child 1");
        tester.PumpAndSettle();
        Assert.Equal(0.2, Opacity(tester, "Child 1"), 6);

        // Slightly outside of the segmented control.
        gesture.MoveBy(new Offset(0.0, 50.0));
        tester.PumpAndSettle();
        Assert.Equal(0.2, Opacity(tester, "Child 1"), 6);

        // Far away from the segmented control.
        gesture.MoveBy(new Offset(0.0, 200.0));
        tester.PumpAndSettle();
        Assert.Equal(1.0, Opacity(tester, "Child 1"));

        gesture.MoveTo(tester.GetCenter(Find.Text("Child 5")));
        tester.PumpAndSettle();
        Assert.Equal(1.0, Opacity(tester, "Child 1"));
        Assert.Equal(0.2, Opacity(tester, "Child 5"), 6);

        gesture.MoveTo(tester.GetCenter(Find.Text("Child 2")));
        tester.PumpAndSettle();
        Assert.Equal(1.0, Opacity(tester, "Child 1"));
        Assert.Equal(1.0, Opacity(tester, "Child 5"));
        Assert.Equal(0.2, Opacity(tester, "Child 2"), 6);
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact]
    public void LongPressDoesNotChangeTheOpacityOfCurrentlySelectedChild()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Simple().Build());
        TestGesture gesture = Press(tester, "Child 1");
        tester.Pump();
        tester.PumpAndSettle();
        Assert.Equal(1.0, Opacity(tester, "Child 1"));
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact]
    public void HeightOfSegmentedControlIsDeterminedByTallestWidget()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Model("0")
        {
            Children = new Dictionary<string, Widget>
            {
                ["0"] = new SizedBox(height: 100.0),
                ["1"] = new SizedBox(height: 400.0),
                ["2"] = new SizedBox(height: 200.0),
            },
        }.Build());
        Assert.Equal(400.0 + (2 * 2), tester.GetSize(Find.ByKey(ControlKey)).Height);
    }

    [Fact]
    public void WidthOfEachSegmentIsDeterminedByWidestWidgetByDefault()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Sized(50.0, 100.0, 200.0).Build());
        Assert.Equal(200.0 + (10.0 * 2), (tester.GetSize(Find.ByKey(ControlKey)).Width - 8.0) / 3.0);
    }

    [Fact]
    public void ProportionalWidthSizesEachSegmentByItsOwnContent()
    {
        using var tester = new FrameworkDartTester();
        Model model = Sized(50.0, 100.0, 70.0);
        model.ProportionalWidth = true;
        tester.PumpWidget(model.Build());

        ExpectSegmentWidths(tester, model, 70.0, 120.0, 90.0);
        Assert.Equal(280.0 + 6.0 + 2.0, tester.GetSize(Find.ByKey(ControlKey)).Width);

        // The widths are updated when children change.
        model.SetState(() => model.Children = Widths(0.0, 220.0, 170.0));
        tester.Pump();
        ExpectSegmentWidths(tester, model, 20.0, 240.0, 190.0);
    }

    [Fact]
    public void ProportionalWidthRebuild()
    {
        using var tester = new FrameworkDartTester();
        Model model = Sized(50.0, 200.0, 70.0);
        tester.PumpWidget(model.Build());
        ExpectSegmentWidths(tester, model, 220.0, 220.0, 220.0);
        model.SetState(() => model.ProportionalWidth = true);
        tester.Pump();
        ExpectSegmentWidths(tester, model, 70.0, 220.0, 90.0);
    }

    [Theory]
    // The overall width is larger than the max width of the parent constraints: each segment scales down.
    [InlineData(0.0, 200.0, 50.0, 100.0, 200.0, 410.0)]
    // The overall width is smaller than the min width of the parent constraints: each segment scales up.
    [InlineData(200.0, double.PositiveInfinity, 20.0, 30.0, 50.0, 160.0)]
    public void ProportionalWidthScalesToTheParentConstraints(
        double minWidth,
        double maxWidth,
        double first,
        double second,
        double third,
        double originalTotal)
    {
        using var tester = new FrameworkDartTester();
        Model model = Sized(first, second, third);
        model.ProportionalWidth = true;
        model.Wrap = child => new ConstrainedBox(new BoxConstraints(MinWidth: minWidth, MaxWidth: maxWidth), child);
        tester.PumpWidget(model.Build());

        double scale = (200.0 - 6.0 - 2.0) / originalTotal;
        ExpectSegmentWidths(
            tester,
            model,
            (first + 20.0) * scale,
            (second + 20.0) * scale,
            (third + 20.0) * scale);
    }

    private static void ExpectSegmentWidths(FrameworkDartTester tester, Model model, params double[] widths)
    {
        for (int index = 0; index < widths.Length; index++)
        {
            Assert.Equal(widths[index], tester.GetSize(model.Segment($"{index}")).Width, 6);
        }
    }

    [Fact]
    public void WidthIsFiniteInUnboundedSpace()
    {
        using var tester = new FrameworkDartTester();
        Model model = Sized(50.0, 70.0);
        model.Wrap = child => new Row(children: [child]);
        tester.PumpWidget(model.Build());

        // 2 children + 4 child padding + 2 outer padding + 1 separator
        Assert.Equal((70.0 * 2) + (10.0 * 4) + (3 * 2) + 1, tester.GetSize(Find.ByKey(ControlKey)).Width);
    }

    [Fact]
    public void RtlReversesOrderOfWidgetsAndSelection()
    {
        using var tester = new FrameworkDartTester();
        Model model = Simple();
        model.TextDirection = TextDirection.Rtl;
        tester.PumpWidget(model.Build());
        Assert.True(tester.GetTopRight(Find.Text("Child 1")).Dx > tester.GetTopRight(Find.Text("Child 2")).Dx);

        // HighlightedIndex is 1 instead of 0 because of RTL.
        Assert.Equal(1, HighlightedIndex(tester));
        tester.Tap(Find.Text("Child 2"));
        tester.Pump();
        Assert.Equal(0, HighlightedIndex(tester));
        tester.Tap(Find.Text("Child 2"));
        tester.Pump();
        Assert.Equal(0, HighlightedIndex(tester));
    }

    [Fact]
    public void SegmentedControlSemantics()
    {
        using var tester = new FrameworkDartTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        tester.PumpWidget(Simple().Build());

        void ExpectSegment(string label, bool isSelected, bool? isFocused) =>
            SemanticsMatchers.ExpectSemantics(Find.Text(label), SemanticsMatchers.ContainsSemantics(
                label: label,
                isButton: true,
                isInMutuallyExclusiveGroup: true,
                hasSelectedState: true,
                isSelected: isSelected,
                isFocusable: true,
                isFocused: isFocused,
                hasTapAction: true,
                hasFocusAction: true));

        Finder control = Find.ByType<CupertinoSlidingSegmentedControl<string>>();
        Assert.Equal(SemanticsRole.RadioGroup, tester.GetSemantics(control).Role);
        ExpectSegment("Child 1", isSelected: true, isFocused: null);
        ExpectSegment("Child 2", isSelected: false, isFocused: null);

        tester.Tap(Find.Text("Child 2"));
        tester.Pump();

        Assert.Equal(SemanticsRole.RadioGroup, tester.GetSemantics(control).Role);
        ExpectSegment("Child 1", isSelected: false, isFocused: null);
        ExpectSegment("Child 2", isSelected: true, isFocused: true);
        handle.Dispose();
    }

    [Fact]
    public void NonCenteredTapsWorkOnSmallerWidgets()
    {
        using var tester = new FrameworkDartTester();
        var model = new Model("0")
        {
            Children = new Dictionary<string, Widget> { ["0"] = new Text("Child 1"), ["1"] = new SizedBox() },
        };
        tester.PumpWidget(model.Build());
        Offset centerOfTwo = tester.GetCenter(Find.ByWidget(model.Children["1"]));
        // Tap within the bounds of children[1], but not at the center. children[1] is a SizedBox thus
        // not hittable by itself.
        tester.TapAt(centerOfTwo + new Offset(10.0, 0.0));
        Assert.Equal("1", model.GroupValue);
    }

    [Fact]
    public void NonCenteredTapsWorkOnProportionalSegments()
    {
        using var tester = new FrameworkDartTester();
        var model = new Model("0")
        {
            ProportionalWidth = true,
            Children = new Dictionary<string, Widget>
            {
                ["0"] = new SizedBox(width: 50.0, height: 30.0),
                ["1"] = new SizedBox(),
                ["2"] = new SizedBox(width: 100.0, height: 30.0),
            },
        };
        tester.PumpWidget(model.Build());
        ExpectSegmentWidths(tester, model, 70.0, 20.0, 120.0);

        Offset center = tester.GetCenter(model.Segment("0"));
        tester.TapAt(center + new Offset(35.0 + 1.0, 0.0));
        Assert.Equal("1", model.GroupValue);
        tester.TapAt(center + new Offset(35.0 + 1.0 + 20.0 + 1.0, 0.0));
        Assert.Equal("2", model.GroupValue);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void HitTestsReportAccurateLocalPositionInSegments(bool proportionalWidth)
    {
        using var tester = new FrameworkDartTester();
        TapDownDetails? details = null;
        var model = new Model("0")
        {
            ProportionalWidth = proportionalWidth,
            Children = new Dictionary<string, Widget>
            {
                ["0"] = new GestureDetector(
                    behavior: HitTestBehavior.Opaque,
                    onTapDown: value => details = value,
                    child: new SizedBox(width: 200.0, height: 200.0)),
                ["1"] = new Text("Child 2"),
            },
        };
        tester.PumpWidget(model.Build());

        Offset topLeft = tester.GetTopLeft(Find.ByWidget(model.Children["0"]));
        tester.TapAt(topLeft + new Offset(7.0, 11.0));
        ExpectClose(new Offset(7.0, 11.0), details!.LocalPosition);
        ExpectClose(topLeft + new Offset(7.0, 11.0), details.GlobalPosition);
    }

    [Fact]
    public void ThumbAnimationIsCorrectWhenTheSelectedSegmentChanges()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Simple().Build());
        Rect initialRect = ThumbRect(tester);
        Assert.Equal(1.0, ThumbScale(tester));
        TestGesture gesture = Press(tester, "Child 2");
        tester.Pump();

        // Does not move until tapUp.
        Assert.Equal(1.0, ThumbScale(tester));
        Assert.Equal(initialRect, ThumbRect(tester));

        // Tap up and the sliding animation should play.
        gesture.Up();
        tester.Pump();
        tester.Pump(Ms(10.0));
        Assert.Equal(1.0, ThumbScale(tester));
        Assert.True(ThumbRect(tester).Center.Dx > initialRect.Center.Dx);

        tester.PumpAndSettle();
        Assert.Equal(1.0, ThumbScale(tester));
        ExpectClose(tester.GetCenter(Find.Text("Child 2")), ThumbRect(tester).Center);

        // Press the currently selected widget.
        gesture.Down(tester.GetCenter(Find.Text("Child 2")));
        tester.Pump();
        tester.Pump(Ms(10.0));

        // The thumb shrinks but does not move: the shrink alignment is `centerRight`.
        Assert.True(ThumbScale(tester) < 1.0);
        ExpectThumbAt(tester, "Child 2", edge: 1);

        tester.PumpAndSettle();
        ExpectClose(0.95, ThumbScale(tester));
        ExpectThumbAt(tester, "Child 2", edge: 1);

        // Drag to Child 1.
        gesture.MoveTo(tester.GetCenter(Find.Text("Child 1")));
        tester.Pump();
        tester.Pump(Ms(10.0));
        ExpectClose(0.95, ThumbScale(tester));
        Assert.True(ThumbRect(tester).Center.Dx < tester.GetCenter(Find.Text("Child 2")).Dx);

        tester.PumpAndSettle();
        ExpectClose(0.95, ThumbScale(tester));
        ExpectThumbAt(tester, "Child 1", edge: -1);

        gesture.Up();
        tester.Pump();
        tester.Pump(Ms(10.0));
        Assert.True(ThumbScale(tester) > 0.95);
        tester.PumpAndSettle();
        ExpectClose(1.0, ThumbScale(tester));
    }

    [Fact]
    public void ThumbDoesNotGoOutOfBoundsInAnimation()
    {
        using var tester = new FrameworkDartTester();
        var model = new Model("0")
        {
            Children = new Dictionary<string, Widget>
            {
                ["0"] = new Text("Child 1", maxLines: 1),
                ["1"] = new Text("wiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiide Child 2", maxLines: 1),
                ["2"] = new SizedBox(height: 400.0),
            },
        };
        tester.PumpWidget(model.Build());
        Rect initialThumbRect = ThumbRect(tester);

        // Starts animating towards 1.
        model.SetState(() => model.GroupValue = "1");
        tester.Pump(Ms(10.0));

        // Now let the segments shrink.
        model.Children = new Dictionary<string, Widget>
        {
            ["0"] = new Text("C1", maxLines: 1),
            ["1"] = new Text("C2", maxLines: 1),
        };
        tester.PumpWidget(model.Build());

        RenderSlidingSegmentedControl<string> render = GetRender(tester);
        Offset origin = render.LocalToGlobal(Offset.Zero);
        Assert.True(origin.Dx > initialThumbRect.Left);

        Rect thumbRect = ThumbRect(tester);
        Assert.Equal(400.0, initialThumbRect.Height);
        Assert.True(thumbRect.Height < 100.0);
        // The -1 and the +1 are to account for the thumb's EdgeInsets.
        Assert.True(origin.Dx - 1.0 <= thumbRect.Left);
        Assert.True(origin.Dx + render.Size.Width + 1.0 >= thumbRect.Right);
    }

    [Fact]
    public void TransitionIsTriggeredWhileATransitionIsAlreadyOccurring()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Abc().Build());
        double CenterX(string label) => tester.GetCenter(Find.Text(label)).Dx;

        tester.Tap(Find.Text("B"));
        tester.Pump();
        tester.Pump();
        tester.Pump(Ms(40.0));

        // Between A and B.
        double first = ThumbRect(tester).Center.Dx;
        Assert.InRange(first, CenterX("A") + 0.001, CenterX("B") - 0.001);

        // While A to B transition is occurring, press on C.
        tester.Tap(Find.Text("C"));
        tester.Pump();
        tester.Pump(Ms(40.0));

        // Between the initial Rect and B.
        Assert.InRange(ThumbRect(tester).Center.Dx, first + 0.001, CenterX("B") - 0.001);

        tester.Pump(Ms(500.0));
        ExpectClose(tester.GetCenter(Find.Text("C")), ThumbRect(tester).Center);
    }

    [Fact]
    public void InsertSegmentWhileAnimationIsRunning()
    {
        using var tester = new FrameworkDartTester();
        var children = new SortedDictionary<string, Widget>
        {
            ["0"] = new Text("A"),
            ["2"] = new Text("C"),
            ["3"] = new Text("D"),
        };
        var model = new Model("0") { Children = children };
        tester.PumpWidget(model.Build());
        tester.Tap(Find.Text("D"));
        tester.Pump();
        tester.Pump(Ms(40.0));

        children["1"] = new Text("B");
        tester.PumpWidget(model.Build());
        tester.PumpAndSettle();
        ExpectClose(tester.GetCenter(Find.Text("D")), ThumbRect(tester).Center);
    }

    [Fact]
    public void ChangeSelectionProgrammaticallyWhenDragging()
    {
        using var tester = new FrameworkDartTester();
        bool callbackCalled = false;
        Model model = Abc();
        model.OnValueChanged = _ => callbackCalled = true;
        tester.PumpWidget(model.Build());
        TestGesture gesture = StartDragging(tester);

        model.SetState(() => model.GroupValue = "1");
        tester.Pump();
        tester.PumpAndSettle();

        // The ongoing drag gesture should veto the programmatic change.
        ExpectThumbAt(tester, "A", edge: -1);

        // Move the pointer to 'B'. The onValueChanged callback will not be called, since the parent
        // widget thinks we're already at 'B'.
        gesture.MoveTo(tester.GetCenter(Find.Text("B")));
        gesture.Up();
        tester.Pump();
        tester.PumpAndSettle();
        ExpectClose(tester.GetCenter(Find.Text("B")), ThumbRect(tester).Center);
        Assert.False(callbackCalled);
    }

    [Fact]
    public void DisablingTheHighlightedSegmentDuringDragKeepsItAndStillReports()
    {
        using var tester = new FrameworkDartTester();
        int callbackCalled = 0;
        Model model = Abc();
        model.OnValueChanged = value =>
        {
            callbackCalled++;
            model.SetState(() => model.GroupValue = value);
        };
        tester.PumpWidget(model.Build());
        TestGesture gesture = StartDragging(tester);

        gesture.MoveTo(tester.GetCenter(Find.Text("B")));
        tester.PumpAndSettle();

        // Disable B.
        model.SetState(() => model.DisabledChildren = ["1"]);
        tester.PumpAndSettle();
        ExpectClose(tester.GetCenter(Find.Text("B")), ThumbRect(tester).Center);

        gesture.Up();
        tester.Pump();
        tester.PumpAndSettle();
        Assert.Equal(1, HighlightedIndex(tester));
        Assert.Equal(1, callbackCalled);
    }

    [Fact]
    public void DraggingOutOfBoundDoesNotCauseOutOfRangeException()
    {
        using var tester = new FrameworkDartTester();
        var model = new Model("0", "A", "BB", "CCC") { ProportionalWidth = true };
        tester.PumpWidget(model.Build());
        Assert.Equal(33.0, tester.GetSize(model.Segment("0")).Width);
        Assert.Equal(59.0, tester.GetSize(model.Segment("2")).Width);

        TestGesture gesture = StartDragging(tester);
        gesture.MoveTo(new Offset(-100.0, 0.0));
        tester.Pump();
        Assert.Equal(0, HighlightedIndex(tester));

        Offset thirdChild = tester.GetCenter(Find.Text("CCC"));
        gesture.MoveTo(thirdChild);
        tester.Pump();
        gesture.MoveTo(thirdChild + new Offset(100.0, 0.0));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(2, HighlightedIndex(tester));
        Assert.Null(tester.TakeException());
    }

    [Fact]
    public void DisallowNewGestureWhenDragging()
    {
        using var tester = new FrameworkDartTester();
        bool callbackCalled = false;
        Model model = Abc();
        model.OnValueChanged = _ => callbackCalled = true;
        tester.PumpWidget(model.Build());
        TestGesture gesture = StartDragging(tester);

        // Tap a different segment.
        tester.Tap(Find.Text("C"));
        tester.Pump();
        tester.PumpAndSettle();
        ExpectThumbAt(tester, "A", edge: -1);

        // A different drag.
        tester.Drag(Find.Text("A"), new Offset(300.0, 0.0));
        tester.Pump();
        tester.PumpAndSettle();
        ExpectThumbAt(tester, "A", edge: -1);

        gesture.Up();
        Assert.False(callbackCalled);
        tester.PumpAndSettle();
    }

    [Fact]
    public void GestureOutlivesTheWidget()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Abc().Build());
        TestGesture gesture = StartDragging(tester);
        tester.PumpWidget(new Placeholder());
        gesture.MoveBy(new Offset(200.0, 0.0));
        tester.Pump();
        tester.Pump();
        gesture.Up();
        tester.Pump();
        Assert.Null(tester.TakeException());
    }

    [Fact]
    public void ComputeDryLayoutIsPure()
    {
        using var tester = new FrameworkDartTester();
        Model model = Abc();
        model.Wrap = child => new SizedBox(width: 10.0, child: child);
        tester.PumpWidget(model.Build());
        Assert.True(GetRender(tester).GetDryLayout(new BoxConstraints(MinWidth: 0.0)).Width > 10.0);
        Assert.Null(tester.TakeException());
    }

    [Fact]
    public void HasConsistentSizeIndependentOfGroupValue()
    {
        using var tester = new FrameworkDartTester();
        var model = new Model(null, "A", "BB", "CCCC");
        tester.PumpWidget(model.Build());
        RenderSlidingSegmentedControl<string> render = GetRender(tester);
        Size size = render.Size;
        foreach (string value in model.Children.Keys)
        {
            model.SetState(() => model.GroupValue = value);
            tester.Pump();
            tester.PumpAndSettle();
            Assert.Equal(size, render.Size);
        }
    }

    [Fact]
    public void ScrollViewInteraction()
    {
        using var tester = new FrameworkDartTester();
        using var controller = new ScrollController();
        Model model = Simple();
        tester.PumpWidget(new Directionality(
            TextDirection.Ltr,
            new ListView(
                controller: controller,
                children:
                [
                    new SizedBox(height: 100.0),
                    model.Build(),
                    new SizedBox(height: 1000.0),
                ])));

        // Tapping still works.
        tester.Tap(Find.Text("Child 2"));
        tester.Pump();
        Assert.Equal("1", model.GroupValue);

        // Vertical drag works for the scroll view. The first MoveBy only makes the
        // VerticalDragGestureRecognizer win the arena.
        TestGesture gesture = Press(tester, "Child 1");
        gesture.MoveBy(new Offset(0.0, -100.0));
        gesture.MoveBy(new Offset(0.0, -100.0));
        tester.Pump();
        Assert.Equal(100.0, controller.Offset);
        Assert.Equal("1", model.GroupValue);

        gesture.MoveBy(new Offset(0.0, 100.0));
        gesture.Up();
        tester.Pump();
        Assert.Equal(0.0, controller.Offset);
        Assert.Equal("1", model.GroupValue);

        // Long press vertical drag is recognized by the segmented control.
        gesture.Down(tester.GetCenter(Find.Text("Child 1")));
        tester.Pump(Ms(600.0));
        gesture.MoveBy(new Offset(0.0, -100.0));
        gesture.MoveBy(new Offset(0.0, -100.0));
        tester.Pump();
        Assert.Equal(0.0, controller.Offset);
        Assert.Equal("1", model.GroupValue);

        gesture.MoveBy(new Offset(0.0, 100.0));
        gesture.MoveBy(new Offset(0.0, 100.0));
        gesture.Up();
        tester.Pump();
        Assert.Equal(0.0, controller.Offset);
        Assert.Equal("0", model.GroupValue);

        // Horizontal drag is recognized by the segmented control.
        gesture.Down(tester.GetCenter(Find.Text("Child 1")));
        gesture.MoveBy(new Offset(50.0, 0.0));
        gesture.MoveTo(tester.GetCenter(Find.Text("Child 2")));
        gesture.Up();
        tester.Pump();
        Assert.Equal(0.0, controller.Offset);
        Assert.Equal("1", model.GroupValue);
    }

    [DebugOnlyTheory]
    [InlineData(true)]
    [InlineData(false)]
    public void HoveringUpdatesCursorToClickableOnWeb(bool isWeb)
    {
        using var tester = new FrameworkDartTester();
        bool? previous = PlatformDefaults.DebugIsWebOverride;
        PlatformDefaults.DebugIsWebOverride = isWeb;
        try
        {
            tester.PumpWidget(new Model(null, "A", "BB", "CCCC").Build());
            TestGesture gesture = tester.CreateGesture(PointerDeviceKind.Mouse);
            gesture.AddPointer(new Offset(10.0, 10.0));
            tester.PumpAndSettle();
            Assert.Equal(
                SystemMouseCursors.Basic,
                RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
            gesture.MoveTo(tester.GetCenter(Find.Text("A")));
            tester.PumpAndSettle();
            Assert.Equal(
                isWeb ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
                RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
        }
        finally
        {
            PlatformDefaults.DebugIsWebOverride = previous;
        }
    }

    [Fact]
    public void SegmentCanBeDisabled()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Model("1", "A", "BB", "CCCC") { DisabledChildren = ["0"] }.Build());
        Assert.Equal(1, HighlightedIndex(tester));
        foreach ((string label, int expected) in new[] { ("A", 1), ("CCCC", 2), ("A", 2) })
        {
            tester.Tap(Find.Text(label));
            tester.PumpAndSettle();
            Assert.Equal(expected, HighlightedIndex(tester));
        }
    }

    [Fact]
    public void SeveralSegmentsCanBeDisabled()
    {
        using var tester = new FrameworkDartTester();
        int calls = 0;
        tester.PumpWidget(new Model("0", "A", "BB", "CCCC")
        {
            DisabledChildren = ["0", "1", "2"],
            OnValueChanged = _ => calls++,
        }.Build());
        foreach (string label in new[] { "A", "CCCC", "BB" })
        {
            tester.Tap(Find.Text(label));
            tester.PumpAndSettle();
            Assert.Equal(0, calls);
        }
    }

    [Fact]
    public void CanBeMomentary()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Model("1", "A", "BB", "CCCC") { IsMomentary = true }.Build());
        Assert.Null(HighlightedIndex(tester));
        tester.Tap(Find.Text("A"));
        tester.PumpAndSettle();
        Assert.Null(HighlightedIndex(tester));
    }

    [Fact]
    public void MomentaryScalesUpSelectedSegment()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Model(null, "A", "BB", "CCCC") { IsMomentary = true }.Build());
        double Scale() => tester.Widget<ScaleTransition>(
            Find.Ancestor(of: Find.Text("A"), matching: Find.ByType<ScaleTransition>())).Scale.Value;

        TestGesture gesture = Press(tester, "A");
        tester.PumpAndSettle();
        Assert.True(Scale() > 1.0);
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(1.0, Scale(), 6);
    }

    [Fact]
    public void CanUseArrowKeys()
    {
        using var tester = new FrameworkDartTester();
        var model = new Model("0", "Child 1", "Child 2", "Child 3");
        tester.PumpWidget(model.Build());
        tester.Tap(Find.Text("Child 1"));
        tester.PumpAndSettle();
        Assert.Equal("0", model.GroupValue);
        foreach ((LogicalKeyboardKey key, string expected) in new[]
                 {
                     (LogicalKeyboardKey.ArrowRight, "1"),
                     (LogicalKeyboardKey.ArrowDown, "2"),
                     (LogicalKeyboardKey.ArrowRight, "0"),
                     (LogicalKeyboardKey.ArrowLeft, "2"),
                     (LogicalKeyboardKey.ArrowUp, "1"),
                 })
        {
            tester.SendKeyEvent(key);
            tester.PumpAndSettle();
            Assert.Equal(expected, model.GroupValue);
        }
    }

    [Fact]
    public void KeyboardSkipsDisabledSegments()
    {
        using var tester = new FrameworkDartTester();
        var model = new Model("0", "Child 1", "Child 2", "Child 3") { DisabledChildren = ["1"] };
        tester.PumpWidget(model.Build());
        tester.Tap(Find.Text("Child 1"));
        tester.PumpAndSettle();
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.PumpAndSettle();
        Assert.Equal("2", model.GroupValue);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        tester.PumpAndSettle();
        Assert.Equal("0", model.GroupValue);
    }
}
