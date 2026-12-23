using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: cupertino_ui/test/segmented_control_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoSegmentedControlDartParityTests
{
    private static readonly ValueKey<string> ControlKey = new("Segmented Control");
    private static readonly IconData TestIcon = new(1);

    // Dart's Map<int, Widget> with a nullable groupValue: string keys, because C#'s `T?` of an int
    // cannot be null.
    private sealed class Model(string? groupValue, params string[] labels)
    {
        public string? GroupValue = groupValue;
        public Dictionary<string, Widget> Children =
            labels.Select((label, index) => (label, index)).ToDictionary(
                pair => $"{pair.index}",
                pair => (Widget)new Text(pair.label));
        public HashSet<string>? DisabledChildren;
        public Action<string>? OnValueChanged;
        public Color? UnselectedColor;
        public Color? SelectedColor;
        public Color? BorderColor;
        public Color? PressedColor;
        public Color? DisabledColor;
        public EdgeInsetsGeometry? Padding;
        public TextDirection TextDirection = TextDirection.Ltr;

        public Widget Control(StateSetter? setState = null) => new CupertinoSegmentedControl<string>(
            key: ControlKey,
            children: Children,
            groupValue: GroupValue,
            onValueChanged: OnValueChanged ?? (value => setState?.Invoke(() => GroupValue = value)),
            unselectedColor: UnselectedColor,
            selectedColor: SelectedColor,
            borderColor: BorderColor,
            pressedColor: PressedColor,
            disabledColor: DisabledColor,
            disabledChildren: DisabledChildren,
            padding: Padding);

        public Widget Build() => new StatefulBuilder((_, setState) => new Directionality(
            TextDirection,
            new Center(child: Control(setState))));
    }

    private static Model Simple() => new("0", "Child 1", "Child 2");

    private static RenderSegmentedControl<string> GetRender(FrameworkDartTester tester) =>
        tester.AllRenderObjects.OfType<RenderSegmentedControl<string>>().First();

    private static List<RenderBox> GetChildren(FrameworkDartTester tester)
    {
        var result = new List<RenderBox>();
        GetRender(tester).VisitChildren(child => result.Add((RenderBox)child));
        return result;
    }

    private static RSuperellipse GetSurroundingShape(FrameworkDartTester tester, int child = 0) =>
        ((SegmentedControlContainerBoxParentData)GetChildren(tester)[child].parentData!).SurroundingRect!.Value;

    private static void ExpectBackgrounds(FrameworkDartTester tester, params (int Index, Color Color)[] expected)
    {
        foreach ((int index, Color color) in expected)
        {
            ColorMatchers.AssertSameColorAs(color, GetRender(tester).BackgroundColors[index]);
        }
    }

    private static TimeSpan Ms(double value) => TimeSpan.FromMilliseconds(value);

    [DebugOnlyTheory]
    [InlineData(0)]
    [InlineData(1)]
    public void NeedAtLeast2Children(int count)
    {
        var children = Enumerable.Range(0, count).ToDictionary(index => index, _ => (Widget)new Text("Child"));
        Assert.Throws<AssertionError>(() => new CupertinoSegmentedControl<int>(children, _ => { }));
    }

    [DebugOnlyFact]
    public void ValueAttributeMustBeTheKeyOfOneOfTheChildrenWidgets()
    {
        AssertionError error = Assert.Throws<AssertionError>(
            () => new Model("2", "Child 1", "Child 2").Control());
        Assert.Contains("children", error.Message);
    }

    [Fact]
    public void TapChangesToggleState()
    {
        using var tester = new FrameworkDartTester();
        var model = new Model("0", "Child 1", "Child 2", "Child 3");
        tester.PumpWidget(model.Build());
        tester.Tap(Find.ByKey(ControlKey));
        Assert.Equal("1", model.GroupValue);
    }

    [Fact]
    public void PaddingWorks()
    {
        using var tester = new FrameworkDartTester();
        var model = new Model(null)
        {
            Children =
            {
                ["0"] = new SizedBox(height: double.PositiveInfinity, child: new Text("Child 1")),
                ["1"] = new SizedBox(height: double.PositiveInfinity, child: new Text("Child 2")),
            },
            OnValueChanged = _ => { },
        };

        void VerifyPadding(EdgeInsets padding)
        {
            Rect rect = padding.DeflateRect(tester.GetRect(Find.ByKey(ControlKey)));
            Assert.Equal(rect.TopLeft, tester.GetTopLeft(Find.ByWidget(model.Children["0"])));
            Assert.Equal(rect.BottomLeft, tester.GetBottomLeft(Find.ByWidget(model.Children["0"])));
            Assert.Equal(rect.TopRight, tester.GetTopRight(Find.ByWidget(model.Children["1"])));
            Assert.Equal(rect.BottomRight, tester.GetBottomRight(Find.ByWidget(model.Children["1"])));
        }

        tester.PumpWidget(model.Build());
        VerifyPadding(EdgeInsets.Symmetric(horizontal: 16.0));
        tester.Tap(Find.Text("Child 2"));
        tester.PumpAndSettle();
        VerifyPadding(EdgeInsets.Symmetric(horizontal: 16.0));

        EdgeInsets custom = EdgeInsets.FromLTRB(1.0, 3.0, 5.0, 7.0);
        model.Padding = custom;
        tester.PumpWidget(model.Build());
        VerifyPadding(custom);
        tester.Tap(Find.Text("Child 1"));
        tester.PumpAndSettle();
        VerifyPadding(custom);
    }

    [Fact]
    public void WidgetsHaveCorrectDefaultStylesAndChangeOnSelection()
    {
        using var tester = new FrameworkDartTester();
        Model model = Simple();
        model.Children["1"] = new Icon(TestIcon);
        tester.PumpWidget(model.Build());
        tester.PumpAndSettle();

        void Expect(Color text, Color icon)
        {
            ColorMatchers.AssertSameColorAs(
                text,
                tester.Widget<DefaultTextStyle>(Find.WidgetWithText<DefaultTextStyle>("Child 1")).Style.Color);
            ColorMatchers.AssertSameColorAs(
                icon,
                tester.Widget<IconTheme>(Find.WidgetWithIcon<IconTheme>(TestIcon)).Data.Color);
        }

        Expect(CupertinoColors.White, CupertinoColors.ActiveBlue);
        tester.Tap(Find.WidgetWithIcon<IconTheme>(TestIcon));
        tester.PumpAndSettle();
        Expect(CupertinoColors.ActiveBlue, CupertinoColors.White);
    }

    [Fact]
    public void SegmentedControlsRespectsThemes()
    {
        using var tester = new FrameworkDartTester();
        Model model = Simple();
        model.Children["1"] = new Icon(TestIcon);
        tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(brightness: Brightness.Dark),
            home: new StatefulBuilder((_, setState) => model.Control(setState))));

        void Expect(Color text, Color icon)
        {
            ColorMatchers.AssertSameColorAs(
                text,
                tester.Widget<DefaultTextStyle>(Find.WidgetWithText<DefaultTextStyle>("Child 1").First).Style.Color);
            ColorMatchers.AssertSameColorAs(icon, IconTheme.Of(tester.Element(Find.ByIcon(TestIcon))).Color);
        }

        Expect(CupertinoColors.White, CupertinoColors.SystemBlue.DarkColor);
        tester.Tap(Find.ByIcon(TestIcon));
        tester.Pump();
        tester.Pump(Ms(500));
        Expect(CupertinoColors.SystemBlue.DarkColor, CupertinoColors.White);
    }

    [Fact]
    public void SegmentedControlIsCorrectWhenUserProvidesCustomColors()
    {
        using var tester = new FrameworkDartTester();
        Color green = CupertinoColors.ActiveGreen.Color;
        Color gray = CupertinoColors.LightBackgroundGray;
        var pressed = new Color(0x638CFC7B);
        Model model = Simple();
        model.UnselectedColor = gray;
        model.SelectedColor = green;
        model.BorderColor = CupertinoColors.Black;
        model.PressedColor = pressed;
        tester.PumpWidget(model.Build());

        Assert.Equal(CupertinoColors.Black, GetRender(tester).BorderColor);
        ExpectBackgrounds(tester, (0, green), (1, gray));

        tester.Tap(Find.Text("Child 2"));
        tester.PumpAndSettle();
        ExpectBackgrounds(tester, (0, gray), (1, green));

        TestGesture gesture = tester.StartGesture(tester.GetCenter(Find.Text("Child 1")), PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        ExpectBackgrounds(tester, (0, pressed), (1, green));
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact]
    public void WidgetsAreCenteredWithinSegments()
    {
        using var tester = new FrameworkDartTester();
        Model model = Simple();
        tester.PumpWidget(new Directionality(TextDirection.Ltr, new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(width: 200.0, height: 200.0, child: model.Control()))));

        // Widgets are centered taking into account 16px of horizontal padding
        Assert.Equal(new Offset(58.0, 100.0), tester.GetCenter(Find.Text("Child 1")));
        Assert.Equal(new Offset(142.0, 100.0), tester.GetCenter(Find.Text("Child 2")));
    }

    [Fact]
    public void StateDoesNotChangeIfOnValueChangedDoesNotCallSetState()
    {
        using var tester = new FrameworkDartTester();
        string? reported = null;
        Model model = Simple();
        model.OnValueChanged = value => reported = value;
        tester.PumpWidget(model.Build());
        ExpectBackgrounds(tester, (0, CupertinoColors.ActiveBlue), (1, CupertinoColors.White));

        tester.Tap(Find.Text("Child 2"));
        tester.Pump();
        Assert.Equal("1", reported);
        ExpectBackgrounds(tester, (0, CupertinoColors.ActiveBlue), (1, CupertinoColors.White));
    }

    [Fact]
    public void ChildrenCanBeNonTextOrIconWidgets()
    {
        using var tester = new FrameworkDartTester();
        Model model = Simple();
        model.Children["1"] = new Container(constraints: BoxConstraints.TightFor(width: 50.0, height: 50.0));
        model.Children["2"] = new Placeholder();
        tester.PumpWidget(model.Build());
        Assert.Equal(3, GetChildren(tester).Count);
    }

    [Fact]
    public void NullInputForValueResultsInNoChildInitiallySelected()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Model(null, "Child 1", "Child 2").Build());
        Assert.Null(GetRender(tester).SelectedIndex);
        ExpectBackgrounds(tester, (0, CupertinoColors.White), (1, CupertinoColors.White));
    }

    [Theory]
    [InlineData("Child 1", 0xFFFFFFFFu)]
    [InlineData("Child 2", 0x33007AFFu)]
    public void LongPressChangesBackgroundColorOfNotSelectedChildOnly(string pressed, uint secondSegment)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Simple().Build());
        Assert.Equal(0, GetRender(tester).SelectedIndex);
        ExpectBackgrounds(tester, (0, CupertinoColors.ActiveBlue), (1, CupertinoColors.White));

        TestGesture gesture = tester.StartGesture(tester.GetCenter(Find.Text(pressed)), PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        ExpectBackgrounds(tester, (0, CupertinoColors.ActiveBlue), (1, new Color(secondSegment)));
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact]
    public void HeightOfSegmentedControlIsDeterminedByTallestWidget()
    {
        using var tester = new FrameworkDartTester();
        var model = new Model(null);
        double[] heights = [100.0, 400.0, 200.0];
        for (int index = 0; index < heights.Length; index++)
        {
            model.Children[$"{index}"] = new Container(constraints: BoxConstraints.TightFor(height: heights[index]));
        }

        tester.PumpWidget(model.Build());
        Assert.Equal(400.0, tester.GetSize(Find.ByKey(ControlKey)).Height);
    }

    [Fact]
    public void WidthOfEachSegmentIsDeterminedByWidestWidget()
    {
        using var tester = new FrameworkDartTester();
        var model = new Model(null);
        double[] widths = [50.0, 100.0, 200.0];
        for (int index = 0; index < widths.Length; index++)
        {
            model.Children[$"{index}"] = new Container(constraints: BoxConstraints.TightFor(width: widths[index]));
        }

        tester.PumpWidget(model.Build());

        // Subtract the 16.0px from each side. Remaining width should be allocated
        // to each child equally.
        double childWidth = (tester.GetSize(Find.ByKey(ControlKey)).Width - 32.0) / 3.0;
        Assert.Equal(200.0, childWidth);
        Assert.All([0, 1, 2], child => Assert.Equal(childWidth, GetSurroundingShape(tester, child).Width));
    }

    [Fact]
    public void WidthIsFiniteInUnboundedSpace()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(TextDirection.Ltr, new Center(child: new Row(children:
            [new Model(null, "Child 1", "Child 2").Control()]))));
        Assert.True(double.IsFinite(tester.GetSize(Find.ByKey(ControlKey)).Width));
    }

    [Fact]
    public void RtlReversesOrderOfWidgetsAndTogglesCorrectly()
    {
        using var tester = new FrameworkDartTester();
        Model model = Simple();
        model.TextDirection = TextDirection.Rtl;
        tester.PumpWidget(model.Build());
        Assert.True(tester.GetTopRight(Find.Text("Child 1")).Dx > tester.GetTopRight(Find.Text("Child 2")).Dx);
        // The rounded corners follow the physical position.
        Assert.Equal(Radius.Circular(3.0), GetSurroundingShape(tester, 1).TopLeft);
        Assert.Equal(Radius.Circular(3.0), GetSurroundingShape(tester).TopRight);
        Assert.Equal(Radius.Zero, GetSurroundingShape(tester).TopLeft);
        ExpectBackgrounds(tester, (0, CupertinoColors.ActiveBlue), (1, CupertinoColors.White));

        tester.Tap(Find.Text("Child 2"));
        tester.PumpAndSettle();
        ExpectBackgrounds(tester, (0, CupertinoColors.White), (1, CupertinoColors.ActiveBlue));

        tester.Tap(Find.Text("Child 2"));
        tester.Pump();
        ExpectBackgrounds(tester, (1, CupertinoColors.ActiveBlue));
    }

    [Fact]
    public void SegmentedControlSemantics()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Simple().Build());
        Assert.Equal(SemanticsRole.RadioGroup, tester.GetSemantics(Find.ByKey(ControlKey)).Role);

        void ExpectSegment(string label, bool selected, bool? focused = null) => SemanticsMatchers.ExpectSemantics(
            Find.Text(label),
            SemanticsMatchers.ContainsSemantics(
                label: label,
                isButton: true,
                isInMutuallyExclusiveGroup: true,
                hasSelectedState: true,
                isSelected: selected,
                isFocusable: true,
                isFocused: focused,
                hasTapAction: true,
                hasFocusAction: true));

        ExpectSegment("Child 1", selected: true);
        ExpectSegment("Child 2", selected: false);
        tester.Tap(Find.Text("Child 2"));
        tester.Pump();
        ExpectSegment("Child 1", selected: false);
        ExpectSegment("Child 2", selected: true, focused: true);
    }

    [Fact]
    public void NonCenteredTapsWorkOnSmallerWidgets()
    {
        using var tester = new FrameworkDartTester();
        var model = new Model("1", "Child 1", "Child 2");
        tester.PumpWidget(model.Build());

        // Tap just inside segment bounds
        double childWidth = GetChildren(tester)[0].Size.Width;
        tester.TapAt(tester.GetCenter(Find.Text("Child 1")) + new Offset((childWidth / 2.0) - 10.0, 0.0));
        Assert.Equal("0", model.GroupValue);
    }

    [Fact]
    public void HitTestsReportAccurateLocalPositionInSegments()
    {
        using var tester = new FrameworkDartTester();
        TapDownDetails? tapDownDetails = null;
        var model = new Model("1", "Child 1", "Child 2");
        model.Children["0"] = new GestureDetector(
            behavior: HitTestBehavior.Opaque,
            onTapDown: details => tapDownDetails = details,
            child: new SizedBox(width: 200.0, height: 200.0));
        tester.PumpWidget(model.Build());

        Offset segmentOffset = tester.GetTopLeft(Find.ByWidget(model.Children["0"]));
        tester.TapAt(segmentOffset + new Offset(7.0, 11.0));
        Assert.Equal(new Offset(7.0, 11.0), tapDownDetails!.LocalPosition);
        Assert.Equal(segmentOffset + new Offset(7.0, 11.0), tapDownDetails.GlobalPosition);
    }

    [Fact]
    public void SegmentStillHittableWithAChildThatHasNoHitbox()
    {
        // Regression test for https://github.com/flutter/flutter/issues/57326.
        using var tester = new FrameworkDartTester();
        Model model = Simple();
        model.Children["1"] = new SizedBox();
        tester.PumpWidget(model.Build());

        // Tap within the bounds of children[1], but not at the center.
        // children[1] is a SizedBox thus not hittable by itself.
        tester.TapAt(tester.GetCenter(Find.ByWidget(model.Children["1"])) + new Offset(10.0, 0.0));
        Assert.Equal("1", model.GroupValue);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AnimationIsCorrectWhenTheSelectedSegmentChangesOrTheWidgetIsRebuilt(bool rebuild)
    {
        using var tester = new FrameworkDartTester();
        Model model = Simple();
        tester.PumpWidget(model.Build());
        tester.Tap(Find.Text("Child 2"));

        void Advance(double? milliseconds)
        {
            TimeSpan? duration = milliseconds is { } value ? Ms(value) : null;
            if (rebuild)
            {
                tester.PumpWidget(model.Build(), duration);
            }
            else
            {
                tester.Pump(duration);
            }
        }

        Advance(null);
        ExpectBackgrounds(tester, (0, CupertinoColors.ActiveBlue), (1, new Color(0x33007aff)));
        (uint First, uint Second)[] frames =
        [
            (0xff3d9aff, 0x64007aff),
            (0xff7bbaff, 0x95007aff),
            (0xffb9daff, 0xc7007aff),
            (0xfff7faff, 0xf8007aff),
            (0xffffffff, 0xff007aff),
        ];
        foreach ((uint first, uint second) in frames)
        {
            Advance(40);
            ExpectBackgrounds(tester, (0, new Color(first)), (1, new Color(second)));
        }

        tester.Tap(Find.Text("Child 2"));
        tester.Pump();
        ExpectBackgrounds(tester, (1, CupertinoColors.ActiveBlue));
    }

    [Fact]
    public void MultipleSegmentsArePressed()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Model("0", "A", "B", "C").Build());
        ExpectBackgrounds(tester, (1, CupertinoColors.White));

        TestGesture gesture1 = tester.StartGesture(tester.GetCenter(Find.Text("B")), PointerDeviceKind.Touch);
        tester.PumpAndSettle(Ms(200));
        ExpectBackgrounds(tester, (1, new Color(0x33007aff)), (2, CupertinoColors.White));

        TestGesture gesture2 = tester.StartGesture(tester.GetCenter(Find.Text("C")), PointerDeviceKind.Touch);
        tester.PumpAndSettle(Ms(200));
        // Press on C has no effect while B is held down.
        ExpectBackgrounds(tester, (1, new Color(0x33007aff)), (2, CupertinoColors.White));

        gesture1.Up();
        gesture2.Up();
        tester.PumpAndSettle();
    }

    [Fact]
    public void TransitionIsTriggeredWhileATransitionIsAlreadyOccurring()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Model("0", "A", "B", "C").Build());
        tester.Tap(Find.Text("B"));
        tester.Pump();
        ExpectBackgrounds(tester, (0, CupertinoColors.ActiveBlue), (1, new Color(0x33007aff)));
        tester.Pump(Ms(40));
        ExpectBackgrounds(tester, (0, new Color(0xff3d9aff)), (1, new Color(0x64007aff)));

        // While A to B transition is occurring, press on C.
        tester.Tap(Find.Text("C"));
        tester.Pump();
        // A and B are now both transitioning to white.
        ExpectBackgrounds(
            tester,
            (0, new Color(0xff3d9aff)),
            (1, new Color(0xffc1deff)),
            (2, new Color(0x33007aff)));

        tester.Pump(Ms(40));
        // B background color has reached unselected state.
        ExpectBackgrounds(
            tester,
            (0, new Color(0xff7bbaff)),
            (1, CupertinoColors.White),
            (2, new Color(0x64007aff)));

        tester.Pump(Ms(100));
        // A background color has reached unselected state.
        ExpectBackgrounds(tester, (0, CupertinoColors.White), (2, new Color(0xe0007aff)));

        tester.Pump(Ms(40));
        // C background color has reached selected state.
        ExpectBackgrounds(tester, (2, CupertinoColors.ActiveBlue));
    }

    [Fact]
    public void SegmentIsSelectedWhileItIsTransitioningToUnselectedState()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Simple().Build());
        tester.Tap(Find.Text("Child 2"));
        tester.Pump();
        tester.Pump(Ms(40));
        ExpectBackgrounds(tester, (0, new Color(0xff3d9aff)), (1, new Color(0x64007aff)));

        // While A to B transition is occurring, press on A again.
        tester.Tap(Find.Text("Child 1"));
        tester.Pump();
        // Both transitions start to reverse.
        ExpectBackgrounds(tester, (0, new Color(0xcd007aff)), (1, new Color(0xffc1deff)));

        tester.Pump(Ms(40));
        // A and B finish transitioning.
        ExpectBackgrounds(tester, (0, CupertinoColors.ActiveBlue), (1, CupertinoColors.White));
    }

    // Dart's three tests whose onValueChanged also edits the children map after setState.
    private static Model EditingModel(FrameworkDartTester tester, Action<Model> edit)
    {
        var model = new Model("0", "A", "B", "C");
        StateSetter? setState = null;
        model.OnValueChanged = value =>
        {
            setState!(() => model.GroupValue = value);
            if (value == "1")
            {
                model.Children = new Dictionary<string, Widget>(model.Children);
                edit(model);
            }
        };
        tester.PumpWidget(new StatefulBuilder((_, setter) =>
        {
            setState = setter;
            return new Directionality(TextDirection.Ltr, new Center(child: model.Control()));
        }));
        return model;
    }

    [Fact]
    public void AddSegmentWhileAnimationIsRunning()
    {
        using var tester = new FrameworkDartTester();
        EditingModel(tester, model => model.Children["3"] = new Text("D"));
        tester.Tap(Find.Text("B"));
        foreach (double? milliseconds in new double?[] { null, 40, 150 })
        {
            tester.Pump(milliseconds is { } value ? Ms(value) : null);
            ExpectBackgrounds(
                tester,
                (0, CupertinoColors.White),
                (1, CupertinoColors.ActiveBlue),
                (3, CupertinoColors.White));
        }
    }

    [Fact]
    public void RemoveSegmentWhileAnimationIsRunning()
    {
        // Dart removes the entry from the map the mounted widget still holds, so the old and new widgets
        // have the same number of children and the running animation is kept.
        using var tester = new FrameworkDartTester();
        var model = new Model("0", "A", "B", "C");
        StateSetter? setState = null;
        model.OnValueChanged = value =>
        {
            setState!(() => model.GroupValue = value);
            model.Children.Remove("2");
            model.Children = new Dictionary<string, Widget>(model.Children);
        };
        tester.PumpWidget(new StatefulBuilder((_, setter) =>
        {
            setState = setter;
            return new Directionality(TextDirection.Ltr, new Center(child: model.Control()));
        }));
        Assert.Equal(3, GetChildren(tester).Count);

        tester.Tap(Find.Text("B"));
        tester.Pump();
        ExpectBackgrounds(tester, (1, new Color(0x33007aff)));
        Assert.Equal(2, GetChildren(tester).Count);
        tester.Pump(Ms(40));
        ExpectBackgrounds(tester, (1, new Color(0x64007aff)));
        tester.Pump(Ms(150));
        ExpectBackgrounds(tester, (1, CupertinoColors.ActiveBlue));
    }

    [Fact]
    public void RemoveCurrentlyAnimatingSegment()
    {
        using var tester = new FrameworkDartTester();
        var model = new Model("0", "A", "B", "C");
        StateSetter? setState = null;
        model.OnValueChanged = _ =>
        {
            model.Children.Remove("1");
            model.Children = new Dictionary<string, Widget>(model.Children);
            setState!(() => model.GroupValue = null);
        };
        tester.PumpWidget(new StatefulBuilder((_, setter) =>
        {
            setState = setter;
            return new Directionality(TextDirection.Ltr, new Center(child: model.Control()));
        }));
        Assert.Equal(3, GetChildren(tester).Count);

        tester.Tap(Find.Text("B"));
        tester.Pump();
        Assert.Equal(2, GetChildren(tester).Count);
        (double Milliseconds, uint First)[] frames = [(40, 0xff3d9aff), (40, 0xff7bbaff), (100, 0xffffffff)];
        foreach ((double milliseconds, uint first) in frames)
        {
            tester.Pump(Ms(milliseconds));
            ExpectBackgrounds(tester, (0, new Color(first)), (1, CupertinoColors.White));
        }
    }

    [Fact]
    public void QuickDoubleTapDoesNotBreakTheInternalState()
    {
        // Regression test: https://github.com/flutter/flutter/issues/43414.
        using var tester = new FrameworkDartTester();
        var model = new Model("0", "A", "B", "C");
        tester.PumpWidget(model.Build());
        tester.Tap(Find.Text("B"));
        // The value has been updated but widget.groupValue is not.
        Assert.Equal("1", model.GroupValue);

        // Land the second tap before the widget gets a chance to rebuild.
        TestGesture secondTap = tester.StartGesture(tester.GetCenter(Find.Text("B")), PointerDeviceKind.Touch);
        tester.Pump();
        secondTap.Up();
        Assert.Equal("1", model.GroupValue);
        tester.Pump();
        Assert.Equal(1, GetRender(tester).SelectedIndex);
        Assert.Null(GetRender(tester).PressedIndex);

        tester.Tap(Find.Text("C"));
        Assert.Equal("2", model.GroupValue);
        tester.PumpAndSettle();
    }

    [Fact]
    public void PaintsFillThenBorderForEachSegment()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Simple().Build());
        List<CanvasCall> shapes = PaintRecording.Record(GetRender(tester))
            .Where(call => call.Method == "drawRSuperellipse")
            .ToList();
        Assert.Equal(4, shapes.Count);
    }

    [DebugOnlyTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void HoveringOverTheControlUpdatesCursorToClickableOnWeb(bool isWeb)
    {
        PlatformDefaults.DebugIsWebOverride = isWeb;
        try
        {
            using var tester = new FrameworkDartTester();
            tester.PumpWidget(new Model("0", "A", "B", "C").Build());
            TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
            gesture.AddPointer(new Offset(10.0, 10.0));
            tester.PumpAndSettle();
            MouseCursor? Cursor() => RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer);
            Assert.Equal(SystemMouseCursors.Basic, Cursor());

            gesture.MoveTo(tester.GetCenter(Find.Text("A")));
            tester.PumpAndSettle();
            Assert.Equal(isWeb ? SystemMouseCursors.Click : SystemMouseCursors.Basic, Cursor());
            gesture.RemovePointer();
        }
        finally
        {
            PlatformDefaults.DebugIsWebOverride = null;
        }
    }

    [Fact]
    public void TapOnDisabledSegmentShouldNotChangeItsState()
    {
        using var tester = new FrameworkDartTester();
        var model = new Model("0", "Child 1", "Child 2", "Child 3") { DisabledChildren = ["1"] };
        tester.PumpWidget(model.Build());
        tester.Tap(Find.Text("Child 2"));
        tester.PumpAndSettle();
        Assert.Equal("0", model.GroupValue);
    }

    [Fact]
    public void BackgroundColorOfDisabledSegmentIsDifferentThanEnabledSegment()
    {
        using var tester = new FrameworkDartTester();
        Model model = Simple();
        model.DisabledChildren = ["0"];
        tester.PumpWidget(model.Build());
        Color disabledSelected = CupertinoColors.SystemBlue.WithOpacity(0.5);
        ExpectBackgrounds(tester, (0, disabledSelected), (1, CupertinoColors.White));

        // Tap on disabled segment should not change its color
        tester.Tap(Find.Text("Child 1"));
        tester.PumpAndSettle();
        ExpectBackgrounds(tester, (0, disabledSelected));

        // When tapping on another enabled segment, the first disabled segment is not selected anymore,
        // it should have a white background (same to unselected color).
        tester.Tap(Find.Text("Child 2"));
        tester.PumpAndSettle();
        ExpectBackgrounds(tester, (0, CupertinoColors.White));
    }

    [Fact]
    public void CustomDisabledColorOfDisabledSegmentIsShowingAsDesired()
    {
        using var tester = new FrameworkDartTester();
        var model = new Model(null, "Child 1", "Child 2", "Child 3")
        {
            DisabledChildren = ["0"],
            DisabledColor = CupertinoColors.SystemGrey2,
        };
        tester.PumpWidget(model.Build());
        ExpectBackgrounds(tester, (0, CupertinoColors.SystemGrey2));
    }

    [Fact]
    public void SegmentedControlCanUseArrowKeys()
    {
        using var tester = new FrameworkDartTester();
        var model = new Model("0", "Child 1", "Child 2", "Child 3");
        tester.PumpWidget(model.Build());
        tester.Tap(Find.Text("Child 1"));
        tester.PumpAndSettle();
        Assert.Equal("0", model.GroupValue);

        (LogicalKeyboardKey Key, string Value)[] steps =
        [
            (LogicalKeyboardKey.ArrowRight, "1"),
            (LogicalKeyboardKey.ArrowDown, "2"),
            (LogicalKeyboardKey.ArrowRight, "0"),
            (LogicalKeyboardKey.ArrowLeft, "2"),
            (LogicalKeyboardKey.ArrowUp, "1"),
        ];
        foreach ((LogicalKeyboardKey key, string value) in steps)
        {
            tester.SendKeyEvent(key);
            tester.PumpAndSettle();
            Assert.Equal(value, model.GroupValue);
        }
    }

    [Fact]
    public void SegmentedControlSkipsDisabledSegmentsWithKeyboard()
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

    [Fact]
    public void DoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new SizedBox(
            width: 0.0,
            height: 0.0,
            child: new Model(null, "X", "Y").Control()))));
        Assert.Equal(default, tester.GetSize(Find.ByKey(ControlKey)));
    }
}
