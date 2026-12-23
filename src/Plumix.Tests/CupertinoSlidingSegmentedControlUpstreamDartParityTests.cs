using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartMatchers;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/sliding_segmented_control_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoSlidingSegmentedControlUpstreamDartParityTests : UpstreamDartTestBase
{
    private void SetUp1()
    {
        SetState = null;
        GroupValue = 0;
    }

    [Fact(DisplayName = "Passed in value is child initially selected")]
    public void PassedInValueIsChildInitiallySelected()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(SetupSimpleSegmentedControl());

        Assert.Equal(0, GetHighlightedIndex(tester));
    }

    [Fact(DisplayName = "Null input for value results in no child initially selected")]
    public void NullInputForValueResultsInNoChildInitiallySelected()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var children = new Dictionary<object, Widget> { [0] = new Text("Child 1"), [1] = new Text("Child 2") };

        GroupValue = null;
        tester.PumpWidget(new StatefulBuilder(builder: (_, _) =>
        {
            return Boilerplate(builder: _ =>
            {
                return new CupertinoSlidingSegmentedControl<object>(
                    children: children,
                    groupValue: GroupValue,
                    onValueChanged: DefaultCallback);
            });
        }));

        Assert.Null(GetHighlightedIndex(tester));
    }

    [Fact(DisplayName =
        "If proportionalWidth is true, the width of each segmented control segment is updated when children change")]
    public void IfProportionalWidthIsTrueTheWidthOfEachSegmentedControlSegmentIsUpdatedWhenChildrenChange()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var children = new Dictionary<object, Widget>
        {
            [0] = new SizedBox(width: 50, child: new Text("First")),
            [1] = new SizedBox(width: 100, child: new Text("Second")),
            [2] = new SizedBox(width: 70, child: new Text("Third"))
        };

        tester.PumpWidget(Boilerplate(builder: _ =>
        {
            return new CupertinoSlidingSegmentedControl<object>(
                key: new ValueKey<string>("Segmented Control"),
                children: children,
                groupValue: GroupValue,
                proportionalWidth: true,
                onValueChanged: DefaultCallback);
        }));

        Size GetChildSize(int index)
        {
            return tester.GetSize(Find.Ancestor(
                of: Find.ByWidget(children[index]),
                matching: Find.ByType<MetaData>()));
        }

        Size firstChildSize = GetChildSize(0);
        Assert.Equal(50 + 10.0 * 2, firstChildSize.Width);

        Size secondChildSize = GetChildSize(1);
        Assert.Equal(100 + 10.0 * 2, secondChildSize.Width);

        Size thirdChildSize = GetChildSize(2);
        Assert.Equal(70 + 10.0 * 2, thirdChildSize.Width);

        SetState!(() =>
        {
            children = new Dictionary<object, Widget>
            {
                [0] = new SizedBox(),
                [1] = new SizedBox(width: 220, child: new Text("Second")),
                [2] = new SizedBox(width: 170, child: new Text("Third"))
            };
        });
        tester.Pump();

        firstChildSize = GetChildSize(0);
        Assert.Equal(0 + 10.0 * 2, firstChildSize.Width);

        secondChildSize = GetChildSize(1);
        Assert.Equal(220 + 10.0 * 2, secondChildSize.Width);

        thirdChildSize = GetChildSize(2);
        Assert.Equal(170 + 10.0 * 2, thirdChildSize.Width);
    }

    [Fact(DisplayName =
        "If proportionalWidth is true and the overall segment control width is larger than the max width of "
        + "the parent constraints, each segment scales down")]
    public void IfProportionalWidthIsTrueAndTheOverallSegmentControlWidthIsLargerThanTheMaxWidthOfTheParen()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var children = new Dictionary<object, Widget>
        {
            [0] = new SizedBox(width: 50, child: new Text("First")),
            [1] = new SizedBox(width: 100, child: new Text("Second")),
            [2] = new SizedBox(width: 200, child: new Text("Third"))
        };

        tester.PumpWidget(Boilerplate(builder: _ =>
        {
            return new ConstrainedBox(
                constraints: new BoxConstraints(MaxWidth: 200),
                child: new CupertinoSlidingSegmentedControl<object>(
                    key: new ValueKey<string>("Segmented Control"),
                    children: children,
                    groupValue: GroupValue,
                    proportionalWidth: true,
                    onValueChanged: DefaultCallback));
        }));

        Size GetChildSize(int index)
        {
            return tester.GetSize(Find.Ancestor(
                of: Find.ByWidget(children[index]),
                matching: Find.ByType<MetaData>()));
        }

        // Without constraints, the overall size should be 410:  50 + 100 + 200
        // + 10.0 * 6(horizontal padding). To fit in 194(allowed max width - padding),
        // each segment width should scale down to original width * (194 - separator) / 413.5.
        Size firstChildSize = GetChildSize(0);
        double maxAllowedTotal = 200 - 6 - 2.0;
        double originalTotal = 410;
        Assert.Equal((50 + 10.0 * 2) * maxAllowedTotal / originalTotal, firstChildSize.Width);

        Size secondChildSize = GetChildSize(1);
        Assert.Equal((100 + 10.0 * 2) * maxAllowedTotal / originalTotal, secondChildSize.Width);

        Size thirdChildSize = GetChildSize(2);
        Assert.Equal((200 + 10.0 * 2) * maxAllowedTotal / originalTotal, thirdChildSize.Width);
    }

    [Fact(DisplayName =
        "If proportionalWidth is true and the overall segment control width is smaller than the min width of "
        + "the parent constraints, each segment scales up")]
    public void IfProportionalWidthIsTrueAndTheOverallSegmentControlWidthIsSmallerThanTheMinWidthOfThePare()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var children = new Dictionary<object, Widget>
        {
            [0] = new SizedBox(width: 20, child: new Text("First")),
            [1] = new SizedBox(width: 30, child: new Text("Second")),
            [2] = new SizedBox(width: 50, child: new Text("Third"))
        };

        tester.PumpWidget(Boilerplate(builder: _ =>
        {
            return new ConstrainedBox(
                constraints: new BoxConstraints(MinWidth: 200),
                child: new CupertinoSlidingSegmentedControl<object>(
                    key: new ValueKey<string>("Segmented Control"),
                    children: children,
                    groupValue: GroupValue,
                    proportionalWidth: true,
                    onValueChanged: DefaultCallback));
        }));

        Size GetChildSize(int index)
        {
            return tester.GetSize(Find.Ancestor(
                of: Find.ByWidget(children[index]),
                matching: Find.ByType<MetaData>()));
        }

        // Without constraints, the overall size should be 160.0:  20 + 30 + 50
        // + 10.0 * 6(horizontal padding). To fit in 194(allowed max width - padding),
        // each segment width should scale up to original width * (194 - separator) / 155.5.
        Size firstChildSize = GetChildSize(0);
        double constraintsMinWidth = 200 - 6 - 2.0;
        double originalTotal = 160.0;
        Near((20 + 10.0 * 2) * constraintsMinWidth / originalTotal, firstChildSize.Width);

        Size secondChildSize = GetChildSize(1);
        Near((30 + 10.0 * 2) * constraintsMinWidth / originalTotal, secondChildSize.Width);

        Size thirdChildSize = GetChildSize(2);
        Near((50 + 10.0 * 2) * constraintsMinWidth / originalTotal, thirdChildSize.Width);
    }

    [Fact(DisplayName = "Directionality test - RTL should reverse order of widgets")]
    public void DirectionalityTestRTLShouldReverseOrderOfWidgets()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var children = new Dictionary<object, Widget> { [0] = new Text("Child 1"), [1] = new Text("Child 2") };

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Center(child: new StatefulBuilder(builder: (_, setter) =>
            {
                SetState = setter;
                return new CupertinoSlidingSegmentedControl<object>(
                    children: children,
                    groupValue: GroupValue,
                    onValueChanged: DefaultCallback);
            }))));

        Assert.True(tester.GetTopRight(Find.Text("Child 1")).Dx > tester.GetTopRight(Find.Text("Child 2")).Dx);
    }

    [Fact(DisplayName = "Correct initial selection and toggling behavior - RTL")]
    public void CorrectInitialSelectionAndTogglingBehaviorRTL()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var children = new Dictionary<object, Widget> { [0] = new Text("Child 1"), [1] = new Text("Child 2") };
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Center(child: new StatefulBuilder(builder: (_, setter) =>
            {
                SetState = setter;
                return new CupertinoSlidingSegmentedControl<object>(
                    children: children,
                    groupValue: GroupValue,
                    onValueChanged: DefaultCallback);
            }))));

        // highlightedIndex is 1 instead of 0 because of RTL.
        Assert.Equal(1, GetHighlightedIndex(tester));

        tester.Tap(Find.Text("Child 2"));
        tester.Pump();

        Assert.Equal(0, GetHighlightedIndex(tester));

        tester.Tap(Find.Text("Child 2"));
        tester.Pump();

        Assert.Equal(0, GetHighlightedIndex(tester));
    }

    [Fact(DisplayName = "Disable \"highlighted\" segment during drag, highlight stays")]
    public void DisableHighlightedSegmentDuringDragHighlightStays()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var children = new Dictionary<object, Widget> { [0] = new Text("A"), [1] = new Text("B"), [2] = new Text("C") };
        var disabledChildren = new HashSet<object>();
        tester.PumpWidget(Boilerplate(builder: _ =>
        {
            return new CupertinoSlidingSegmentedControl<object>(
                key: new ValueKey<string>("Segmented Control"),
                children: children,
                disabledChildren: disabledChildren,
                groupValue: GroupValue,
                onValueChanged: DefaultCallback);
        }));

        // Start dragging.
        TestGesture gesture = tester.StartGesture(tester.GetCenter(Find.Text("A")), PointerDeviceKind.Touch);
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        // Move pointer to B.
        gesture.MoveTo(tester.GetCenter(Find.Text("B")));
        tester.PumpAndSettle();

        // Disable B.
        SetState!(() =>
        {
            disabledChildren = new HashSet<object> { 1 };
        });
        tester.PumpAndSettle();

        // During dragging, we can still see the "highlighted" segment.
        Near(
            tester.GetCenter(Find.Text("B")),
            CurrentUnscaledThumbRect(tester, useGlobalCoordinate: true).Center,
            0.01);

        gesture.Up();

        tester.Pump();
        tester.PumpAndSettle();

        // When dragging stops, highlight stays.
        Assert.Equal(1, GetHighlightedIndex(tester));
    }

    [Fact(DisplayName = "Disable \"highlighted\" segment during drag, onValueChanged is still called")]
    public void DisableHighlightedSegmentDuringDragOnValueChangedIsStillCalled()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var children = new Dictionary<object, Widget> { [0] = new Text("A"), [1] = new Text("B"), [2] = new Text("C") };
        var disabledChildren = new HashSet<object>();

        int callbackCalled = 0;

        void OnValueChanged(object? newValue)
        {
            callbackCalled += 1;
            SetState!(() =>
            {
                GroupValue = newValue;
            });
        }

        tester.PumpWidget(Boilerplate(builder: _ =>
        {
            return new CupertinoSlidingSegmentedControl<object>(
                key: new ValueKey<string>("Segmented Control"),
                children: children,
                disabledChildren: disabledChildren,
                groupValue: GroupValue,
                onValueChanged: OnValueChanged);
        }));

        // Start dragging.
        TestGesture gesture = tester.StartGesture(tester.GetCenter(Find.Text("A")), PointerDeviceKind.Touch);
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        // Drag to B.
        gesture.MoveTo(tester.GetCenter(Find.Text("B")));
        tester.Pump();
        tester.PumpAndSettle();

        // Disable B.
        SetState!(() =>
        {
            disabledChildren = new HashSet<object> { 1 };
        });
        tester.PumpAndSettle();

        // Stop dragging.
        gesture.Up();

        tester.Pump();
        tester.PumpAndSettle();

        Assert.Equal(1, GetHighlightedIndex(tester));
        Assert.Equal(1, callbackCalled);
    }

    [Fact(DisplayName = "CupertinoSlidingSegmentedControl can be momentary")]
    public void CupertinoSlidingSegmentedControlCanBeMomentary()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var children = new Dictionary<object, Widget>
        {
            [0] = new Text("A"),
            [1] = new Text("BB"),
            [2] = new Text("CCCC")
        };

        GroupValue = 1;
        tester.PumpWidget(Boilerplate(builder: _ =>
        {
            return new CupertinoSlidingSegmentedControl<object>(
                isMomentary: true,
                children: children,
                groupValue: GroupValue,
                onValueChanged: DefaultCallback);
        }));

        Assert.Null(GetHighlightedIndex(tester));

        // Tap first segment.
        tester.Tap(Find.Text("A"));
        tester.PumpAndSettle();

        // The highlighted index doesn't change.
        Assert.Null(GetHighlightedIndex(tester));
    }

    private static RenderSlidingSegmentedControl<object> GetRenderSegmentedControl(FrameworkDartTester tester) =>
        tester.AllRenderObjects.OfType<RenderSlidingSegmentedControl<object>>().First();

    private static Rect CurrentUnscaledThumbRect(FrameworkDartTester tester, bool useGlobalCoordinate = false)
    {
        RenderSlidingSegmentedControl<object> renderSegmentedControl = GetRenderSegmentedControl(tester);
        Rect local = renderSegmentedControl.CurrentThumbRect!.Value;
        return useGlobalCoordinate ? local.Shift(renderSegmentedControl.LocalToGlobal(Offset.Zero)) : local;
    }

    private static int? GetHighlightedIndex(FrameworkDartTester tester) =>
        GetRenderSegmentedControl(tester).HighlightedIndex;

    private static Widget SetupSimpleSegmentedControl()
    {
        var children = new Dictionary<object, Widget> { [0] = new Text("Child 1"), [1] = new Text("Child 2") };

        return Boilerplate(builder: _ =>
        {
            return new CupertinoSlidingSegmentedControl<object>(
                children: children,
                groupValue: GroupValue,
                onValueChanged: DefaultCallback);
        });
    }

    private static StateSetter? SetState;

    private static object? GroupValue = 0;

    private static void DefaultCallback(object? newValue)
    {
        SetState!(() =>
        {
            GroupValue = newValue;
        });
    }

    private static Widget Boilerplate(WidgetBuilder builder)
    {
        return new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new StatefulBuilder(builder: (context, setter) =>
            {
                SetState = setter;
                return builder(context);
            })));
    }
}
