using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/widgets/two_dimensional_viewport_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TwoDimensionalViewportUpstreamDartParityTests : UpstreamDartTestBase
{
    [Theory(DisplayName = "TwoDimensionalChildDelegate TwoDimensionalChildBuilderDelegate repaintBoundaries")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void RepaintBoundaries(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        // Default - adds repaint boundaries
        TwoDimensionalChildBuilderDelegate delegate1 = null!;
        AddTearDown(() => delegate1.Dispose());
        tester.PumpWidget(SimpleBuilderTest(@delegate: delegate1 = new TwoDimensionalChildBuilderDelegate(
            maxXIndex: 0,
            maxYIndex: 0,
            builder: (context, vicinity) => SizedBox.Square(
                dimension: 200.0,
                child: new Center(child: new Text($"C{vicinity.XIndex}:R{vicinity.YIndex}"))))));
        tester.PumpAndSettle();

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            {
                Finds.NWidgets(Find.ByType<RepaintBoundary>(), 7);
                break;
            }
            case TargetPlatform.IOS:
            case TargetPlatform.Linux:
            case TargetPlatform.MacOS:
            case TargetPlatform.Windows:
            {
                Finds.NWidgets(Find.ByType<RepaintBoundary>(), 3);
                break;
            }
        }

        // None
        TwoDimensionalChildBuilderDelegate delegate2 = null!;
        AddTearDown(() => delegate2.Dispose());
        tester.PumpWidget(SimpleBuilderTest(@delegate: delegate2 = new TwoDimensionalChildBuilderDelegate(
            maxXIndex: 0,
            maxYIndex: 0,
            addRepaintBoundaries: false,
            builder: (context, vicinity) => SizedBox.Square(
                dimension: 200.0,
                child: new Center(child: new Text($"C{vicinity.XIndex}:R{vicinity.YIndex}"))))));
        tester.PumpAndSettle();

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            {
                Finds.NWidgets(Find.ByType<RepaintBoundary>(), 6);
                break;
            }
            case TargetPlatform.IOS:
            case TargetPlatform.Linux:
            case TargetPlatform.MacOS:
            case TargetPlatform.Windows:
            {
                Finds.NWidgets(Find.ByType<RepaintBoundary>(), 2);
                break;
            }
        }
    }

    [Theory(DisplayName =
        "TwoDimensionalChildDelegate TwoDimensionalChildBuilderDelegate will return null from build for "
        + "exceeding maxXIndex and maxYIndex")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void WillReturnNullFromBuildForExceedingMaxXIndexAndMaxYIndex(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        BuildContext capturedContext = null!;
        var @delegate = new TwoDimensionalChildBuilderDelegate(
            maxXIndex: 0,
            maxYIndex: 0,
            addRepaintBoundaries: false,
            builder: (context, vicinity) =>
            {
                capturedContext = context;
                return SizedBox.Square(
                    dimension: 200.0,
                    child: new Center(child: new Text($"C{vicinity.XIndex}:R{vicinity.YIndex}")));
            });

        tester.PumpWidget(SimpleBuilderTest(@delegate: @delegate));
        tester.PumpAndSettle();
        // maxXIndex
        Assert.Null(@delegate.Build(capturedContext, new ChildVicinity(xIndex: 1, yIndex: 0)));

        // maxYIndex
        Assert.Null(@delegate.Build(capturedContext, new ChildVicinity(xIndex: 0, yIndex: 1)));

        // Both
        Assert.Null(@delegate.Build(capturedContext, new ChildVicinity(xIndex: 1, yIndex: 1)));
    }

    [Fact(DisplayName =
        "TwoDimensionalChildDelegate TwoDimensionalChildBuilderDelegate builder delegate supports automatic "
        + "keep alive - default true")]
    public void BuilderDelegateSupportsAutomaticKeepAliveDefaultTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        var firstCell = new ChildVicinity(xIndex: 0, yIndex: 0);
        var verticalController = new ScrollController();
        var checkBoxKey = new UniqueKey();
        var builderDelegate = new TwoDimensionalChildBuilderDelegate(
            maxXIndex: 5,
            maxYIndex: 5,
            builder: (context, vicinity) => SizedBox.Square(
                dimension: 200.0,
                child: new Center(
                    child: vicinity == firstCell
                        ? new KeepAliveCheckBox(key: checkBoxKey)
                        : new Text($"R{vicinity.XIndex}:C{vicinity.YIndex}"))));

        tester.PumpWidget(SimpleBuilderTest(
            @delegate: builderDelegate,
            verticalDetails: ScrollableDetails.Vertical(controller: verticalController)));
        tester.PumpAndSettle();

        Assert.True(verticalController.HasClients);
        Assert.Equal(0.0, verticalController.Position.Pixels);
        Finds.OneWidget(Find.ByKey(checkBoxKey));
        Assert.False(tester.State<KeepAliveCheckBoxState>(Find.ByKey(checkBoxKey)).CheckValue);
        Assert.False(tester.State<KeepAliveCheckBoxState>(Find.ByKey(checkBoxKey)).WantsKeepAlive);
        // Scroll away, disposing of the checkbox.
        verticalController.JumpTo(verticalController.Position.MaxScrollExtent);
        tester.Pump();
        Assert.Equal(600.0, verticalController.Position.Pixels);
        Finds.Nothing(Find.ByKey(checkBoxKey));

        // Bring back into view, still unchecked, not kept alive.
        verticalController.JumpTo(0.0);
        tester.Pump();
        Assert.Equal(0.0, verticalController.Position.Pixels);
        Finds.OneWidget(Find.ByKey(checkBoxKey));
        tester.Tap(Find.ByKey(checkBoxKey));
        tester.PumpAndSettle();
        Assert.True(tester.State<KeepAliveCheckBoxState>(Find.ByKey(checkBoxKey)).CheckValue);
        Assert.True(tester.State<KeepAliveCheckBoxState>(Find.ByKey(checkBoxKey)).WantsKeepAlive);

        // Scroll away again, checkbox should be kept alive now.
        verticalController.JumpTo(verticalController.Position.MaxScrollExtent);
        tester.Pump();
        Assert.Equal(600.0, verticalController.Position.Pixels);
        Finds.OneWidget(Find.ByKey(checkBoxKey));
        Assert.True(tester.State<KeepAliveCheckBoxState>(Find.ByKey(checkBoxKey)).CheckValue);
        Assert.True(tester.State<KeepAliveCheckBoxState>(Find.ByKey(checkBoxKey)).WantsKeepAlive);

        // Bring back into view, still checked, after being kept alive.
        verticalController.JumpTo(0.0);
        tester.Pump();
        Assert.Equal(0.0, verticalController.Position.Pixels);
        Finds.OneWidget(Find.ByKey(checkBoxKey));
        Assert.True(tester.State<KeepAliveCheckBoxState>(Find.ByKey(checkBoxKey)).CheckValue);
        Assert.True(tester.State<KeepAliveCheckBoxState>(Find.ByKey(checkBoxKey)).WantsKeepAlive);
    }

    [Theory(DisplayName = "TwoDimensionalChildDelegate TwoDimensionalChildListDelegate repaintBoundaries")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void TwoDimensionalChildDelegateTwoDimensionalChildListDelegateRepaintBoundaries(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        List<List<Widget>> children = [];
        children.Add([new SizedBox(height: 200.0, width: 200.0, child: new Center(child: new Text("R0:C0")))]);
        // Default - adds repaint boundaries
        TwoDimensionalChildListDelegate delegate1 = null!;
        AddTearDown(() => delegate1.Dispose());
        tester.PumpWidget(SimpleListTest(@delegate: delegate1 = new TwoDimensionalChildListDelegate(
            children: children)));
        tester.PumpAndSettle();

        // In the tests below the number of RepaintBoundary widgets depends on:
        // ModalRoute - builds 2
        // TwoDimensionalChildListDelegate - builds 1 unless addRepaintBoundaries is false
        Assert.IsAssignableFrom<PageRoute>(ModalRoute.Of(tester.Element(Find.ByType<SimpleListTableViewport>())));
        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            {
                Finds.NWidgets(Find.ByType<RepaintBoundary>(), 7);
                break;
            }
            case TargetPlatform.IOS:
            case TargetPlatform.Linux:
            case TargetPlatform.MacOS:
            case TargetPlatform.Windows:
            {
                Finds.NWidgets(Find.ByType<RepaintBoundary>(), 3);
                break;
            }
        }

        // None
        TwoDimensionalChildListDelegate delegate2 = null!;
        AddTearDown(() => delegate2.Dispose());
        tester.PumpWidget(SimpleListTest(@delegate: delegate2 = new TwoDimensionalChildListDelegate(
            children: [[new Container()]],
            addRepaintBoundaries: false)));
        tester.PumpAndSettle();

        Assert.IsAssignableFrom<PageRoute>(ModalRoute.Of(tester.Element(Find.ByType<SimpleListTableViewport>())));
        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            {
                Finds.NWidgets(Find.ByType<RepaintBoundary>(), 6);
                break;
            }
            case TargetPlatform.IOS:
            case TargetPlatform.Linux:
            case TargetPlatform.MacOS:
            case TargetPlatform.Windows:
            {
                Finds.NWidgets(Find.ByType<RepaintBoundary>(), 2);
                break;
            }
        }
    }

    [Fact(DisplayName = "TwoDimensionalChildDelegate list delegate supports automatic keep alive - default true")]
    public void ListDelegateSupportsAutomaticKeepAliveDefaultTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        var checkBoxKey = new UniqueKey();
        Widget originCell = SizedBox.Square(
            dimension: 200.0,
            child: new Center(child: new KeepAliveCheckBox(key: checkBoxKey)));
        Widget otherCell = SizedBox.Square(dimension: 200.0);
        var verticalController = new ScrollController();
        var listDelegate = new TwoDimensionalChildListDelegate(
            children:
            [
                [originCell, otherCell, otherCell, otherCell, otherCell],
                [otherCell, otherCell, otherCell, otherCell, otherCell],
                [otherCell, otherCell, otherCell, otherCell, otherCell],
                [otherCell, otherCell, otherCell, otherCell, otherCell],
                [otherCell, otherCell, otherCell, otherCell, otherCell],
            ]);

        tester.PumpWidget(SimpleListTest(
            @delegate: listDelegate,
            verticalDetails: ScrollableDetails.Vertical(controller: verticalController)));
        tester.PumpAndSettle();

        Assert.True(verticalController.HasClients);
        Assert.Equal(0.0, verticalController.Position.Pixels);
        Finds.OneWidget(Find.ByKey(checkBoxKey));
        Assert.False(tester.State<KeepAliveCheckBoxState>(Find.ByKey(checkBoxKey)).CheckValue);
        Assert.False(tester.State<KeepAliveCheckBoxState>(Find.ByKey(checkBoxKey)).WantsKeepAlive);
        // Scroll away, disposing of the checkbox.
        verticalController.JumpTo(verticalController.Position.MaxScrollExtent);
        tester.Pump();
        Assert.Equal(400.0, verticalController.Position.Pixels);
        Finds.Nothing(Find.ByKey(checkBoxKey));

        // Bring back into view, still unchecked, not kept alive.
        verticalController.JumpTo(0.0);
        tester.Pump();
        Assert.Equal(0.0, verticalController.Position.Pixels);
        Finds.OneWidget(Find.ByKey(checkBoxKey));
        tester.Tap(Find.ByKey(checkBoxKey));
        tester.PumpAndSettle();
        Assert.True(tester.State<KeepAliveCheckBoxState>(Find.ByKey(checkBoxKey)).CheckValue);
        Assert.True(tester.State<KeepAliveCheckBoxState>(Find.ByKey(checkBoxKey)).WantsKeepAlive);

        // Scroll away again, checkbox should be kept alive now.
        verticalController.JumpTo(verticalController.Position.MaxScrollExtent);
        tester.Pump();
        Assert.Equal(400.0, verticalController.Position.Pixels);
        Finds.OneWidget(Find.ByKey(checkBoxKey));
        Assert.True(tester.State<KeepAliveCheckBoxState>(Find.ByKey(checkBoxKey)).CheckValue);
        Assert.True(tester.State<KeepAliveCheckBoxState>(Find.ByKey(checkBoxKey)).WantsKeepAlive);

        // Bring back into view, still checked, after being kept alive.
        verticalController.JumpTo(0.0);
        tester.Pump();
        Assert.Equal(0.0, verticalController.Position.Pixels);
        Finds.OneWidget(Find.ByKey(checkBoxKey));
        Assert.True(tester.State<KeepAliveCheckBoxState>(Find.ByKey(checkBoxKey)).CheckValue);
        Assert.True(tester.State<KeepAliveCheckBoxState>(Find.ByKey(checkBoxKey)).WantsKeepAlive);
    }

    [Fact(DisplayName =
        "TwoDimensionalChildDelegate Ensure KeepAlive widget is not held onto when it no longer should be "
        + "kept alive offscreen")]
    public void EnsureKeepAliveWidgetIsNotHeldOntoWhenItNoLongerShouldBeKeptAliveOffscreen()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/138977
        var checkBoxKey = new UniqueKey();
        Widget originCell = new KeepAliveOnlyWhenHovered(key: checkBoxKey, child: SizedBox.Square(dimension: 200.0));
        Widget otherCell = SizedBox.Square(dimension: 200.0, child: new Placeholder());
        var verticalController = new ScrollController();
        var listDelegate = new TwoDimensionalChildListDelegate(
            children:
            [
                [originCell, otherCell, otherCell, otherCell, otherCell],
                [otherCell, otherCell, otherCell, otherCell, otherCell],
                [otherCell, otherCell, otherCell, otherCell, otherCell],
                [otherCell, otherCell, otherCell, otherCell, otherCell],
                [otherCell, otherCell, otherCell, otherCell, otherCell],
            ]);

        tester.PumpWidget(SimpleListTest(
            @delegate: listDelegate,
            verticalDetails: ScrollableDetails.Vertical(controller: verticalController)));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByKey(checkBoxKey));

        // Scroll away, should not be kept alive (disposed).
        verticalController.JumpTo(verticalController.Position.MaxScrollExtent);
        tester.Pump();
        Finds.Nothing(Find.ByKey(checkBoxKey));

        // Bring back into view
        verticalController.JumpTo(0.0);
        tester.Pump();
        Finds.OneWidget(Find.ByKey(checkBoxKey));

        // Hover over widget to make it keep alive.
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: Offset.Zero);
        tester.Pump();
        gesture.MoveTo(tester.GetCenter(Find.ByKey(checkBoxKey)));
        tester.Pump();

        // Scroll away, should be kept alive still.
        verticalController.JumpTo(verticalController.Position.MaxScrollExtent);
        tester.Pump();
        Finds.OneWidget(Find.ByKey(checkBoxKey));

        // Move the pointer outside the widget bounds to trigger exit event
        // and remove it from keep alive bucket.
        gesture.MoveTo(new Offset(300.0, 300.0));
        tester.Pump();
        Finds.Nothing(Find.ByKey(checkBoxKey));
    }

    [Theory(DisplayName = "RenderTwoDimensionalViewport correctly resizes dimensions")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CorrectlyResizesDimensions(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var childKey = new UniqueKey();
        var @delegate = new TwoDimensionalChildBuilderDelegate(
            maxXIndex: 0,
            maxYIndex: 0,
            builder: (context, vicinity) => SizedBox.Square(key: childKey, dimension: 200.0));

        tester.PumpWidget(SimpleBuilderTest(@delegate: @delegate));
        tester.PumpAndSettle();
        RenderTwoDimensionalViewport viewport = GetViewport(tester, childKey);
        Assert.Equal(new Size(800.0, 600.0), viewport.ViewportDimension);
        tester.View.PhysicalSize = new Size(300.0, 300.0);
        tester.View.DevicePixelRatio = 1.0;
        tester.PumpWidget(SimpleBuilderTest(@delegate: @delegate));
        tester.PumpAndSettle();
        viewport = GetViewport(tester, childKey);
        Assert.Equal(new Size(300.0, 300.0), viewport.ViewportDimension);
    }

    [DebugOnlyTheory(DisplayName =
        "RenderTwoDimensionalViewport asserts vicinity is valid when children are asked to build")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void AssertsVicinityIsValidWhenChildrenAreAskedToBuild(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        Dictionary<ChildVicinity, UniqueKey> childKeys = new Dictionary<ChildVicinity, UniqueKey>();
        var @delegate = new TwoDimensionalChildBuilderDelegate(
            maxXIndex: 5,
            maxYIndex: 5,
            builder: (context, vicinity) =>
            {
                childKeys[vicinity] = childKeys.GetValueOrDefault(vicinity) ?? new UniqueKey();
                return SizedBox.Square(key: childKeys.GetValueOrDefault(vicinity), dimension: 200.0);
            });

        tester.PumpWidget(SimpleBuilderTest(@delegate: @delegate));
        tester.PumpAndSettle();

        RenderTwoDimensionalViewport viewport = GetViewport(tester, childKeys.Values.First());
        AssertionError error1 = Assert.ThrowsAny<AssertionError>(() => viewport.BuildOrObtainChildFor(
            ChildVicinity.Invalid));
        Assert.Contains("ChildVicinity.invalid", error1.ToString());
    }

    [DebugOnlyTheory(DisplayName = "RenderTwoDimensionalViewport asserts that content dimensions have been applied")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void AssertsThatContentDimensionsHaveBeenApplied(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var @delegate = new TwoDimensionalChildBuilderDelegate(
            maxXIndex: 5,
            maxYIndex: 5,
            builder: (context, vicinity) => SizedBox.Square(dimension: 200.0));

        tester.PumpWidget(SimpleBuilderTest(@delegate: @delegate, applyDimensions: false));
        var error = (FlutterError)tester.TakeException()!;
        Assert.Contains("was not given content dimensions", error.Message);
    }

    [Theory(DisplayName = "RenderTwoDimensionalViewport will not rebuild a child if it can be reused")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void WillNotRebuildAChildIfItCanBeReused(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        List<ChildVicinity> builtChildren = [];
        var controller = new ScrollController();
        var @delegate = new TwoDimensionalChildBuilderDelegate(
            maxXIndex: 5,
            maxYIndex: 5,
            builder: (context, vicinity) =>
            {
                builtChildren.Add(vicinity);
                return SizedBox.Square(dimension: 200.0);
            });

        tester.PumpWidget(SimpleBuilderTest(
            @delegate: @delegate,
            verticalDetails: ScrollableDetails.Vertical(controller: controller)));
        Assert.Equal(0.0, controller.Position.Pixels);
        Assert.Equal(20, builtChildren.Count);
        Assert.Equal(new ChildVicinity(xIndex: 0, yIndex: 0), builtChildren[0]);
        builtChildren.Clear();
        controller.JumpTo(1.0);
        // Move slightly to trigger another layout
        tester.Pump();
        Assert.Equal(1.0, controller.Position.Pixels);
        Assert.Equal(5, builtChildren.Count);
        // Next row of children was built
        // Children from the first layout pass were re-used, not rebuilt.
        Assert.False(builtChildren.Contains(new ChildVicinity(xIndex: 0, yIndex: 0)));
    }

    [DebugOnlyTheory(DisplayName =
        "RenderTwoDimensionalViewport asserts the layoutOffset has been set by the subclass")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void AssertsTheLayoutOffsetHasBeenSetByTheSubclass(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var @delegate = new TwoDimensionalChildBuilderDelegate(
            maxXIndex: 5,
            maxYIndex: 5,
            builder: (context, vicinity) => SizedBox.Square(dimension: 200.0));

        tester.PumpWidget(SimpleBuilderTest(@delegate: @delegate, setLayoutOffset: false));
        var error = (AssertionError)tester.TakeException()!;
        Assert.Contains("was not provided a layoutOffset", error.Message);
    }

    [DebugOnlyTheory(DisplayName =
        "RenderTwoDimensionalViewport asserts the children have a size after layoutChildSequence")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void AssertsTheChildrenHaveASizeAfterLayoutChildSequence(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var @delegate = new TwoDimensionalChildBuilderDelegate(
            maxXIndex: 5,
            maxYIndex: 5,
            builder: (context, vicinity) => SizedBox.Square(dimension: 200.0));

        tester.PumpWidget(SimpleBuilderTest(@delegate: @delegate, forgetToLayoutChild: true));
        var error = (AssertionError)tester.TakeException()!;
        Assert.Contains("child.HasSize", error.ToString());
    }

    private static Finder FindKey(ChildVicinity vicinity)
    {
        return Find.ByKey(new ValueKey<ChildVicinity>(vicinity));
    }

    [Fact(DisplayName = "RenderTwoDimensionalViewport showOnScreen & showInViewport Axis.vertical")]
    public void AxisVertical()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(SimpleBuilderTest(useCacheExtent: true));
        // Child visible at origin
        Assert.Equal(0.0, tester.GetTopLeft(FindKey(new ChildVicinity(xIndex: 0, yIndex: 0))).Dy);
        tester.RenderObject<RenderObject>(Find.ByKey(
            new ValueKey<ChildVicinity>(new ChildVicinity(xIndex: 0, yIndex: 0)),
            skipOffstage: false)).ShowOnScreen();
        tester.Pump();
        Assert.Equal(0.0, tester.GetTopLeft(FindKey(new ChildVicinity(xIndex: 0, yIndex: 0))).Dy);
        // (0, 3) is in the cache extent, and will be brought into view next
        Assert.Equal(600.0, tester.GetTopLeft(FindKey(new ChildVicinity(xIndex: 0, yIndex: 3))).Dy);
        tester.RenderObject<RenderObject>(Find.ByKey(
            new ValueKey<ChildVicinity>(new ChildVicinity(xIndex: 0, yIndex: 3)),
            skipOffstage: false)).ShowOnScreen();
        tester.Pump();
        // Now in view
        Assert.Equal(400.0, tester.GetTopLeft(FindKey(new ChildVicinity(xIndex: 0, yIndex: 3))).Dy);

        // If already visible, no change
        tester.RenderObject<RenderObject>(Find.ByKey(
            new ValueKey<ChildVicinity>(new ChildVicinity(xIndex: 0, yIndex: 3)),
            skipOffstage: false)).ShowOnScreen();
        tester.Pump();
        Assert.Equal(400.0, tester.GetTopLeft(FindKey(new ChildVicinity(xIndex: 0, yIndex: 3))).Dy);
    }

    [Fact(DisplayName = "RenderTwoDimensionalViewport showOnScreen & showInViewport Axis.vertical reverse")]
    public void AxisVerticalReverse()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(SimpleBuilderTest(
            verticalDetails: ScrollableDetails.Vertical(reverse: true),
            useCacheExtent: true));

        Assert.Equal(400.0, tester.GetTopLeft(FindKey(new ChildVicinity(xIndex: 0, yIndex: 0))).Dy);
        tester.RenderObject<RenderObject>(Find.ByKey(
            new ValueKey<ChildVicinity>(new ChildVicinity(xIndex: 0, yIndex: 0)),
            skipOffstage: false)).ShowOnScreen();
        tester.Pump();
        // Already visible so no change.
        Assert.Equal(400.0, tester.GetTopLeft(FindKey(new ChildVicinity(xIndex: 0, yIndex: 0))).Dy);
        // (0, 3) is in the cache extent, and will be brought into view next
        Assert.Equal(-200.0, tester.GetTopLeft(FindKey(new ChildVicinity(xIndex: 0, yIndex: 3))).Dy);
        tester.RenderObject<RenderObject>(Find.ByKey(
            new ValueKey<ChildVicinity>(new ChildVicinity(xIndex: 0, yIndex: 3)),
            skipOffstage: false)).ShowOnScreen();
        tester.Pump();
        // Now in view
        Assert.Equal(0.0, tester.GetTopLeft(FindKey(new ChildVicinity(xIndex: 0, yIndex: 3))).Dy);

        // If already visible, no change
        tester.RenderObject<RenderObject>(Find.ByKey(
            new ValueKey<ChildVicinity>(new ChildVicinity(xIndex: 0, yIndex: 3)),
            skipOffstage: false)).ShowOnScreen();
        tester.Pump();
        Assert.Equal(0.0, tester.GetTopLeft(FindKey(new ChildVicinity(xIndex: 0, yIndex: 3))).Dy);
    }

    [Theory(DisplayName = "RenderTwoDimensionalViewport correctly reorders children and wont throw assertion failure")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CorrectlyReordersChildrenAndWontThrowAssertionFailure(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var delegate1 = new TwoDimensionalChildBuilderDelegate(
            maxXIndex: 5,
            maxYIndex: 5,
            addAutomaticKeepAlives: false,
            addRepaintBoundaries: false,
            builder: (context, vicinity) =>
            {
                ValueKey<int>? key = vicinity switch
                {
                    ChildVicinity { XIndex: 1, YIndex: 1 } => new ValueKey<int>(1),
                    ChildVicinity { XIndex: 1, YIndex: 2 } => new ValueKey<int>(2),
                    _ => null,
                };
                return SizedBox.Square(key: key, dimension: 200.0);
            });
        var delegate2 = new TwoDimensionalChildBuilderDelegate(
            maxXIndex: 5,
            maxYIndex: 5,
            addAutomaticKeepAlives: false,
            addRepaintBoundaries: false,
            builder: (context, vicinity) =>
            {
                ValueKey<int>? key = null;
                if (vicinity == new ChildVicinity(xIndex: 0, yIndex: 0))
                {
                    key = new ValueKey<int>(1);
                }
                else if (vicinity == new ChildVicinity(xIndex: 1, yIndex: 1))
                {
                    key = new ValueKey<int>(2);
                }
                return SizedBox.Square(key: key, dimension: 200.0);
            });

        tester.PumpWidget(SimpleBuilderTest(@delegate: delegate1));
        Assert.Equal(Rect.FromLTWH(200.0, 200.0, 200.0, 200.0), tester.GetRect(Find.ByKey(new ValueKey<int>(1))));
        tester.PumpWidget(SimpleBuilderTest(@delegate: delegate2));
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 200.0, 200.0), tester.GetRect(Find.ByKey(new ValueKey<int>(1))));
        tester.PumpWidget(SimpleBuilderTest(@delegate: delegate1));
        Assert.Equal(Rect.FromLTWH(200.0, 200.0, 200.0, 200.0), tester.GetRect(Find.ByKey(new ValueKey<int>(1))));
    }

    [Theory(DisplayName = "RenderTwoDimensionalViewport state is preserved after reordering")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void StateIsPreservedAfterReordering(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var delegate1 = new TwoDimensionalChildBuilderDelegate(
            maxXIndex: 5,
            maxYIndex: 5,
            addAutomaticKeepAlives: false,
            addRepaintBoundaries: false,
            builder: (context, vicinity) =>
            {
                ValueKey<int>? key = vicinity switch
                {
                    ChildVicinity { XIndex: 0, YIndex: 0 } => new ValueKey<int>(1),
                    ChildVicinity { XIndex: 1, YIndex: 1 } => new ValueKey<int>(2),
                    _ => null,
                };
                return new TestToggleable(key: key);
            });
        var delegate2 = new TwoDimensionalChildBuilderDelegate(
            maxXIndex: 5,
            maxYIndex: 5,
            addAutomaticKeepAlives: false,
            addRepaintBoundaries: false,
            builder: (context, vicinity) =>
            {
                ValueKey<int>? key = null;
                if (vicinity == new ChildVicinity(xIndex: 0, yIndex: 0))
                {
                    key = new ValueKey<int>(1);
                }
                else if (vicinity == new ChildVicinity(xIndex: 1, yIndex: 1))
                {
                    key = new ValueKey<int>(2);
                }
                return new TestToggleable(key: key);
            });

        tester.PumpWidget(SimpleBuilderTest(@delegate: delegate1));
        State stateBeforeReordering = tester.State<State>(Find.ByKey(new ValueKey<int>(2)));

        tester.PumpWidget(SimpleBuilderTest(@delegate: delegate2));
        Assert.Equal(stateBeforeReordering, tester.State<State>(Find.ByKey(new ValueKey<int>(2))));

        tester.PumpWidget(SimpleBuilderTest(@delegate: delegate1));
        Assert.Equal(stateBeforeReordering, tester.State<State>(Find.ByKey(new ValueKey<int>(2))));
    }

    [Theory(DisplayName = "RenderTwoDimensionalViewport Child sorting and layout logic remain consistent")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void ChildSortingAndLayoutLogicRemainConsistent(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        // Verify that sorting rules are unchanged after removing nested loops:
        // - Main axis vertical → Row-major order (y-index first, then x-index).
        // - Main axis horizontal → Column-major order (x-index first, then y-index).
        Dictionary<ChildVicinity, UniqueKey> childKeys = new Dictionary<ChildVicinity, UniqueKey>();

        // Configure grid dimensions: create a dense grid of child widgets to simulate the original nested loop
        // scenario.
        const int maxXCount = 5;
        // Total number of columns (x-axis).
        const int maxYCount = 10;
        // Total number of rows (y-axis).
        // Create delegate to build child widgets with fixed size (200x200).
        var @delegate = new TwoDimensionalChildBuilderDelegate(
            maxXIndex: maxXCount - 1,
            maxYIndex: maxYCount - 1,
            builder: (context, vicinity) =>
            {
                childKeys[vicinity] = childKeys.GetValueOrDefault(vicinity) ?? new UniqueKey();
                return SizedBox.Square(key: childKeys.GetValueOrDefault(vicinity), dimension: 200.0);
            });

        // Set viewport size to fit all children exactly (no overflow, no partial visibility).
        tester.View.PhysicalSize = new Size(200.0 * (double)maxXCount, 200.0 * (double)maxYCount);
        tester.View.DevicePixelRatio = 1.0;
        // Clean up resources after test: dispose delegate and reset viewport settings.
        AddTearDown(() =>
        {
            @delegate.Dispose();
            tester.View.ResetPhysicalSize();
            tester.View.ResetDevicePixelRatio();
        });

        // 1. Test with main axis set to vertical (default behavior).
        tester.PumpWidget(SimpleBuilderTest(@delegate: @delegate));
        tester.PumpAndSettle();
        RenderTwoDimensionalViewport viewport = GetViewport(tester, childKeys.Values.First());
        List<ChildVicinity> verticalOrder = [];
        RenderBox? child = viewport.FirstChild;

        // Traverse all children in the viewport's paint order.
        while (child != null)
        {
            var parentData = (TwoDimensionalViewportParentData)child.parentData!;
            if (parentData is TwoDimensionalViewportParentData)
            {
                verticalOrder.Add(parentData.Vicinity);
            }
            child = viewport.ChildAfter(child);
        }

        // Verify row-major order for vertical main axis.
        for (int y = 0; y < maxYCount; y++)
        {
            for (int x = 0; x < maxXCount; x++)
            {
                var expectedVicinity = new ChildVicinity(xIndex: x, yIndex: y);
                int expectedListIndex = y * maxXCount + x;
                Assert.Equal(expectedVicinity, verticalOrder[expectedListIndex]);
            }
        }

        // 2. Test with main axis set to horizontal.
        tester.PumpWidget(SimpleBuilderTest(@delegate: @delegate, mainAxis: Axis.Horizontal));
        tester.PumpAndSettle();
        viewport = GetViewport(tester, childKeys.Values.First());
        List<ChildVicinity> horizontalOrder = [];
        child = viewport.FirstChild;

        // Traverse all children in the viewport's paint order.
        while (child != null)
        {
            var parentData = (TwoDimensionalViewportParentData)child.parentData!;
            if (parentData is TwoDimensionalViewportParentData)
            {
                horizontalOrder.Add(parentData.Vicinity);
            }
            child = viewport.ChildAfter(child);
        }

        // Verify column-major order for horizontal main axis.
        for (int x = 0; x < maxXCount; x++)
        {
            for (int y = 0; y < maxYCount; y++)
            {
                var expectedVicinity = new ChildVicinity(xIndex: x, yIndex: y);
                // Calculate expected index in the horizontalOrder list (column * rows + row)
                int expectedListIndex = x * maxYCount + y;
                Assert.Equal(expectedVicinity, horizontalOrder[expectedListIndex]);
            }
        }
    }

    private sealed class TestToggleable : StatefulWidget
    {
        public TestToggleable(Key? key = null) : base(key: key)
        {
        }

        public override State CreateState() => new TestToggleableState();
    }

    private sealed class TestToggleableState : ToggleableState<TestToggleable>
    {
        private readonly NoOpToggleablePainter _painter = new NoOpToggleablePainter();

        public override Action<bool?>? OnChanged => null;

        public override bool Tristate => false;

        public override bool? Value => false;

        public override void Dispose()
        {
            _painter.Dispose();
            base.Dispose();
        }

        public override Widget Build(BuildContext context)
        {
            return BuildToggleable(
                size: new Size(200.0, 200.0),
                painter: DartMatchers.Also(
                    _painter,
                    it =>
                    {
                        it.Position = Position;
                    }));
        }
    }

    private sealed class NoOpToggleablePainter : ToggleablePainter
    {
        public override void Paint(Canvas canvas, Size size)
        {
        }
    }

    private static RenderTwoDimensionalViewport GetViewport(FrameworkDartTester tester, Key childKey)
    {
        return (RenderSimpleBuilderTableViewport)RenderAbstractViewport.Of(tester.RenderObject<RenderObject>(Find.ByKey(
            childKey)));
    }

    /* TODO mixin _SomeDelegateMixin on TwoDimensionalChildDelegate {} */
}
