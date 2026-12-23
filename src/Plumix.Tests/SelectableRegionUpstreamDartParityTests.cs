using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/selectable_region_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SelectableRegionUpstreamDartParityTests
{
    private static readonly TextStyle MaterialDefaultTextStyle = new TextStyle(
        FontSize: 48.0,
        FontFamily: "monospace",
        FontWeight: FontWeight.W900);

    private const double KTestHandleSize = 22.0;

    private static readonly TextSelectionControls DraggableSelectionControls = new TestDraggableSelectionControls();

    private static readonly TextSelectionControls DraggableSelectionControlsWithToolbar =
        new TestDraggableSelectionControlsWithToolbar();

    private static readonly TextSelectionControls DraggableSelectionHandleControls =
        new TestDraggableSelectionHandleControls();

    private readonly MockClipboard _mockClipboard = new MockClipboard();

    private void SetUp()
    {
        SystemChannels.Platform.SetMockMethodCallHandler(_mockClipboard.HandleMethodCall);
        Clipboard.SetData(new ClipboardData(text: "empty")).Await();
    }

    private void TearDown()
    {
        SystemChannels.Platform.SetMockMethodCallHandler(null);
    }

    private static void SetAppLifecycleState(AppLifecycleState state)
    {
        ByteData? message = new StringCodec().EncodeMessage(
            $"AppLifecycleState.{state.ToString().ToLowerInvariant()}");
        WidgetsTestUtils.HandlePlatformMessage("flutter/lifecycle", message, data => { });
    }

    [Fact(DisplayName = "SelectableRegion mouse selection single click sends correct events")]
    public void MouseSelectionSingleClickSendsCorrectEvents()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var spy = new UniqueKey();
        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new SelectionSpy(key: spy))));
        tester.PumpAndSettle();

        RenderSelectionSpy renderSelectionSpy = tester.RenderObject<RenderSelectionSpy>(Find.ByKey(spy));
        TestGesture gesture = tester.StartGesture(new Offset(200.0, 200.0), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.PumpAndSettle();
        renderSelectionSpy.Events.Clear();

        gesture.MoveTo(new Offset(200.0, 100.0));
        Assert.Equal(2, renderSelectionSpy.Events.Count);
        Assert.Equal(SelectionEventType.StartEdgeUpdate, renderSelectionSpy.Events[0].Type);
        var startEdge = (SelectionEdgeUpdateEvent)renderSelectionSpy.Events[0];
        Assert.Equal(new Offset(200.0, 200.0), startEdge.GlobalPosition);
        Assert.Equal(SelectionEventType.EndEdgeUpdate, renderSelectionSpy.Events[1].Type);
        var endEdge = (SelectionEdgeUpdateEvent)renderSelectionSpy.Events[1];
        Assert.Equal(new Offset(200.0, 100.0), endEdge.GlobalPosition);
        renderSelectionSpy.Events.Clear();

        gesture.MoveTo(new Offset(100.0, 100.0));
        Assert.Equal(1, renderSelectionSpy.Events.Count);
        Assert.Equal(SelectionEventType.EndEdgeUpdate, renderSelectionSpy.Events[0].Type);
        endEdge = (SelectionEdgeUpdateEvent)renderSelectionSpy.Events[0];
        Assert.Equal(new Offset(100.0, 100.0), endEdge.GlobalPosition);

        gesture.Up();
    }

    [Fact(DisplayName = "SelectableRegion mouse double click sends select-word event")]
    public void MouseDoubleClickSendsSelectWordEvent()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var spy = new UniqueKey();

        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new SelectionSpy(key: spy))));

        RenderSelectionSpy renderSelectionSpy = tester.RenderObject<RenderSelectionSpy>(Find.ByKey(spy));
        TestGesture gesture = tester.StartGesture(new Offset(200.0, 200.0), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.Pump();
        renderSelectionSpy.Events.Clear();
        gesture.Down(new Offset(200.0, 200.0));
        tester.Pump();
        gesture.Up();
        Assert.Equal(1, renderSelectionSpy.Events.Count);
        Assert.IsAssignableFrom<SelectWordSelectionEvent>(renderSelectionSpy.Events[0]);
        var selectionEvent = (SelectWordSelectionEvent)renderSelectionSpy.Events[0];
        Assert.Equal(new Offset(200.0, 200.0), selectionEvent.GlobalPosition);
    }

    [Fact(DisplayName = "SelectableRegion touch double click sends select-word event")]
    public void TouchDoubleClickSendsSelectWordEvent()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var spy = new UniqueKey();

        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new SelectionSpy(key: spy))));

        RenderSelectionSpy renderSelectionSpy = tester.RenderObject<RenderSelectionSpy>(Find.ByKey(spy));
        TestGesture gesture = tester.StartGesture(new Offset(200.0, 200.0), kind: PointerDeviceKind.Touch);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.Pump();
        renderSelectionSpy.Events.Clear();
        gesture.Down(new Offset(200.0, 200.0));
        tester.Pump();
        gesture.Up();
        Assert.Equal(1, renderSelectionSpy.Events.Count);
        Assert.IsAssignableFrom<SelectWordSelectionEvent>(renderSelectionSpy.Events[0]);
        var selectionEvent = (SelectWordSelectionEvent)renderSelectionSpy.Events[0];
        Assert.Equal(new Offset(200.0, 200.0), selectionEvent.GlobalPosition);
    }

    [Fact(DisplayName = "SelectableRegion Does not crash when using Navigator pages")]
    public void DoesNotCrashWhenUsingNavigatorPages()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/119776
        tester.PumpWidget(new TestWidgetsApp(home: new Navigator(
            pages:
            [
                new TestPage(child: new Column(
                    children:
                    [
                        new Text("How are you?"),
                        BuildSelectableRegion(child: new SelectAllWidget(child: new SizedBox(
                            width: 100.0,
                            height: 100.0))),
                        new Text("Fine, thank you."),
                    ])),
                new TestPage(child: new Text("Foreground Page")),
            ],
            onPopPage: (_, _) => false)));

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "SelectableRegion can draw handles when they are at rect boundaries")]
    public void CanDrawHandlesWhenTheyAreAtRectBoundaries()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var spy = new UniqueKey();

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Text("How are you?"),
                BuildSelectableRegion(child: new SelectAllWidget(
                    key: spy,
                    child: new SizedBox(width: 100.0, height: 100.0))),
                new Text("Fine, thank you."),
            ])));
        tester.PumpAndSettle();

        TestGesture gesture = tester.StartGesture(tester.GetCenter(Find.ByKey(spy)), kind: PointerDeviceKind.Touch);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump(TimeSpan.FromMilliseconds(500));
        gesture.Up();
        tester.Pump();

        RenderSelectAll renderSpy = tester.RenderObject<RenderSelectAll>(Find.ByKey(spy));
        Assert.NotNull(renderSpy.StartHandle);
        Assert.NotNull(renderSpy.EndHandle);
    }

    [Fact(DisplayName = "SelectableRegion touch does not accept drag")]
    public void TouchDoesNotAcceptDrag()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var spy = new UniqueKey();

        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new SelectionSpy(key: spy))));

        RenderSelectionSpy renderSelectionSpy = tester.RenderObject<RenderSelectionSpy>(Find.ByKey(spy));
        TestGesture gesture = tester.StartGesture(new Offset(200.0, 200.0), kind: PointerDeviceKind.Touch);
        tester.AddTearDown(() => gesture.RemovePointer());
        gesture.MoveTo(new Offset(200.0, 100.0));
        gesture.Up();
        Assert.True(renderSelectionSpy.Events.All(element => element is ClearSelectionEvent));
    }

    [Fact(DisplayName = "SelectableRegion does not merge semantics node of the children")]
    public void DoesNotMergeSemanticsNodeOfTheChildren()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Center(child: new Column(
            mainAxisSize: MainAxisSize.Min,
            children:
            [
                new Text("Line one"),
                new Text("Line two"),
                new TestButton(onPressed: () => { }, child: new Text("Button")),
            ])))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    new TestSemantics(
                        textDirection: TextDirection.Ltr,
                        children:
                        [
                            new TestSemantics(
                                children:
                                [
                                    new TestSemantics(label: "Line one", textDirection: TextDirection.Ltr),
                                    new TestSemantics(label: "Line two", textDirection: TextDirection.Ltr),
                                    new TestSemantics(
                                        flags: SemanticsFlags.IsButton
                                            | SemanticsFlags.HasEnabledState
                                            | SemanticsFlags.IsEnabled
                                            | SemanticsFlags.IsFocusable,
                                        actions: SemanticsActions.Tap | SemanticsActions.Focus,
                                        label: "button",
                                        textDirection: TextDirection.Ltr,
                                        children:
                                        [
                                            new TestSemantics(
                                                flags: SemanticsFlags.IsFocusable,
                                                actions: SemanticsActions.Tap | SemanticsActions.Focus,
                                                label: "Button",
                                                textDirection: TextDirection.Ltr),
                                        ]),
                                ]),
                        ]),
                ]),
            ignoreRect: true,
            ignoreTransform: true,
            ignoreId: true);

        semantics.Dispose();
    }

    [Theory(DisplayName = "SelectableRegion Horizontal PageView beats SelectionArea child touch drag gestures on iOS")]
    [InlineData(TargetPlatform.IOS)]
    public void HorizontalPageViewBeatsSelectionAreaChildTouchDragGesturesOnIOS(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var pageController = new PageController();
        const string testValue = "abc def ghi jkl mno pqr stu vwx yz";
        tester.AddTearDown(() => pageController.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: new PageView(
            controller: pageController,
            children:
            [
                new Center(child: BuildSelectableRegion(child: new Text(testValue))),
                new SizedBox(height: 200.0, child: new Center(child: new Text("Page 2"))),
            ])));

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text(testValue),
            matching: Find.ByType<RichText>()));
        Offset gPos = TextOffsetToPosition(paragraph, testValue.IndexOf("g"));
        Offset pPos = TextOffsetToPosition(paragraph, testValue.IndexOf("p"));

        // A double tap + drag should take precedence over parent drags.
        TestGesture gesture = tester.StartGesture(gPos, kind: PointerDeviceKind.Touch);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.Pump();
        gesture.Down(gPos);
        tester.PumpAndSettle();
        gesture.MoveTo(pPos);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.NotEmpty(paragraph.Selections);
        Assert.Equal(
            new TextSelection(BaseOffset: testValue.IndexOf("g"), ExtentOffset: testValue.IndexOf("p") + 3),
            paragraph.Selections[0]);

        Assert.NotNull(pageController.Page);
        Assert.Equal(0.0, pageController.Page);
        // A horizontal drag directly on the SelectableRegion should move the page
        // view to the next page.
        Rect selectableTextRect = tester.GetRect(Find.ByType<SelectableRegion>());
        tester.DragFrom(selectableTextRect.CenterRight - new Offset(0.1, 0.0), new Offset(-500.0, 0.0));
        tester.PumpAndSettle();
        Assert.NotNull(pageController.Page);
        Assert.Equal(1.0, pageController.Page);
    }

    [Theory(DisplayName = "SelectableRegion Vertical PageView beats SelectionArea child touch drag gestures")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void VerticalPageViewBeatsSelectionAreaChildTouchDragGestures(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/150897.
        var pageController = new PageController();
        const string testValue = "abc def ghi jkl mno pqr stu vwx yz";
        tester.AddTearDown(() => pageController.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: new PageView(
            scrollDirection: Axis.Vertical,
            controller: pageController,
            children:
            [
                new Center(child: BuildSelectableRegion(child: new Text(testValue))),
                new SizedBox(height: 200.0, child: new Center(child: new Text("Page 2"))),
            ])));

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text(testValue),
            matching: Find.ByType<RichText>()));
        Offset gPos = TextOffsetToPosition(paragraph, testValue.IndexOf("g"));
        Offset pPos = TextOffsetToPosition(paragraph, testValue.IndexOf("p"));

        // A double tap + drag should take precedence over parent drags.
        TestGesture gesture = tester.StartGesture(gPos, kind: PointerDeviceKind.Touch);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.Pump();
        gesture.Down(gPos);
        tester.PumpAndSettle();
        gesture.MoveTo(pPos);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.NotEmpty(paragraph.Selections);
        Assert.Equal(
            new TextSelection(BaseOffset: testValue.IndexOf("g"), ExtentOffset: testValue.IndexOf("p") + 3),
            paragraph.Selections[0]);

        Assert.NotNull(pageController.Page);
        Assert.Equal(0.0, pageController.Page);
        // A vertical drag directly on the SelectableRegion should move the page
        // view to the next page.
        Rect selectableTextRect = tester.GetRect(Find.ByType<SelectableRegion>());
        // Simulate a pan by drag vertically first.
        gesture.Down(selectableTextRect.Center);
        tester.Pump();
        gesture.MoveTo(selectableTextRect.Center + new Offset(0.0, -200.0));
        // Introduce horizontal movement.
        gesture.MoveTo(selectableTextRect.Center + new Offset(5.0, -300.0));
        gesture.MoveTo(selectableTextRect.Center + new Offset(-10.0, -400.0));
        // Continue dragging vertically.
        gesture.MoveTo(selectableTextRect.Center + new Offset(0.0, -500.0));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.NotNull(pageController.Page);
        Assert.Equal(1.0, pageController.Page);
    }

    [Theory(DisplayName = "SelectableRegion Vertical PageView beats SelectionArea child touch drag gestures on iOS")]
    [InlineData(TargetPlatform.IOS)]
    public void VerticalPageViewBeatsSelectionAreaChildTouchDragGesturesOnIOS(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/150897.
        var pageController = new PageController();
        const string testValue = "abc def ghi jkl mno pqr stu vwx yz";
        tester.AddTearDown(() => pageController.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: new PageView(
            scrollDirection: Axis.Vertical,
            controller: pageController,
            children:
            [
                new Center(child: BuildSelectableRegion(child: new Text(testValue))),
                new SizedBox(height: 200.0, child: new Center(child: new Text("Page 2"))),
            ])));

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text(testValue),
            matching: Find.ByType<RichText>()));
        Offset gPos = TextOffsetToPosition(paragraph, testValue.IndexOf("g"));
        Offset pPos = TextOffsetToPosition(paragraph, testValue.IndexOf("p"));

        // A double tap + drag should take precedence over parent drags.
        TestGesture gesture = tester.StartGesture(gPos, kind: PointerDeviceKind.Touch);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.Pump();
        gesture.Down(gPos);
        tester.PumpAndSettle();
        gesture.MoveTo(pPos);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.NotEmpty(paragraph.Selections);
        Assert.Equal(
            new TextSelection(BaseOffset: testValue.IndexOf("g"), ExtentOffset: testValue.IndexOf("p") + 3),
            paragraph.Selections[0]);

        Assert.NotNull(pageController.Page);
        Assert.Equal(0.0, pageController.Page);
        // A vertical drag directly on the SelectableRegion should move the page
        // view to the next page.
        Rect selectableTextRect = tester.GetRect(Find.ByType<SelectableRegion>());
        // Simulate a pan by drag vertically first.
        gesture.Down(selectableTextRect.Center);
        tester.Pump();
        gesture.MoveTo(selectableTextRect.Center + new Offset(0.0, -200.0));
        // Introduce horizontal movement.
        gesture.MoveTo(selectableTextRect.Center + new Offset(5.0, -300.0));
        gesture.MoveTo(selectableTextRect.Center + new Offset(-10.0, -400.0));
        // Continue dragging vertically.
        gesture.MoveTo(selectableTextRect.Center + new Offset(0.0, -500.0));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.NotNull(pageController.Page);
        Assert.Equal(1.0, pageController.Page);
    }

    [Fact(DisplayName = "SelectableRegion mouse single-click selection collapses the selection")]
    public void MouseSingleClickSelectionCollapsesTheSelection()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var spy = new UniqueKey();

        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new SelectionSpy(key: spy))));
        tester.PumpAndSettle();

        RenderSelectionSpy renderSelectionSpy = tester.RenderObject<RenderSelectionSpy>(Find.ByKey(spy));
        TestGesture gesture = tester.StartGesture(new Offset(200.0, 200.0), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(2, renderSelectionSpy.Events.Count);
        Assert.IsAssignableFrom<SelectionEdgeUpdateEvent>(renderSelectionSpy.Events[0]);
        Assert.Equal(
            SelectionEventType.StartEdgeUpdate,
            ((SelectionEdgeUpdateEvent)renderSelectionSpy.Events[0]).Type);
        Assert.IsAssignableFrom<SelectionEdgeUpdateEvent>(renderSelectionSpy.Events[1]);
        Assert.Equal(SelectionEventType.EndEdgeUpdate, ((SelectionEdgeUpdateEvent)renderSelectionSpy.Events[1]).Type);
    }

    [Fact(DisplayName = "SelectableRegion touch long press sends select-word event")]
    public void TouchLongPressSendsSelectWordEvent()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var spy = new UniqueKey();

        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new SelectionSpy(key: spy))));
        tester.PumpAndSettle();

        RenderSelectionSpy renderSelectionSpy = tester.RenderObject<RenderSelectionSpy>(Find.ByKey(spy));
        renderSelectionSpy.Events.Clear();
        TestGesture gesture = tester.StartGesture(new Offset(200.0, 200.0), kind: PointerDeviceKind.Touch);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump(TimeSpan.FromMilliseconds(500));
        gesture.Up();
        Assert.Equal(1, renderSelectionSpy.Events.Count);
        Assert.IsAssignableFrom<SelectWordSelectionEvent>(renderSelectionSpy.Events[0]);
        var selectionEvent = (SelectWordSelectionEvent)renderSelectionSpy.Events[0];
        Assert.Equal(new Offset(200.0, 200.0), selectionEvent.GlobalPosition);
    }

    [Fact(DisplayName = "SelectableRegion touch long press and drag sends correct events")]
    public void TouchLongPressAndDragSendsCorrectEvents()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var spy = new UniqueKey();

        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new SelectionSpy(key: spy))));
        tester.PumpAndSettle();

        RenderSelectionSpy renderSelectionSpy = tester.RenderObject<RenderSelectionSpy>(Find.ByKey(spy));
        renderSelectionSpy.Events.Clear();
        TestGesture gesture = tester.StartGesture(new Offset(200.0, 200.0), kind: PointerDeviceKind.Touch);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump(TimeSpan.FromMilliseconds(500));
        Assert.Equal(1, renderSelectionSpy.Events.Count);
        Assert.IsAssignableFrom<SelectWordSelectionEvent>(renderSelectionSpy.Events[0]);
        var selectionEvent = (SelectWordSelectionEvent)renderSelectionSpy.Events[0];
        Assert.Equal(new Offset(200.0, 200.0), selectionEvent.GlobalPosition);

        renderSelectionSpy.Events.Clear();
        gesture.MoveTo(new Offset(200.0, 50.0));
        gesture.Up();
        Assert.Equal(1, renderSelectionSpy.Events.Count);
        Assert.Equal(SelectionEventType.EndEdgeUpdate, renderSelectionSpy.Events[0].Type);
        var edgeEvent = (SelectionEdgeUpdateEvent)renderSelectionSpy.Events[0];
        Assert.Equal(new Offset(200.0, 50.0), edgeEvent.GlobalPosition);
        Assert.Equal(TextGranularity.Word, edgeEvent.Granularity);
    }

    [Fact(DisplayName = "SelectableRegion touch long press cancel does not send ClearSelectionEvent")]
    public void TouchLongPressCancelDoesNotSendClearSelectionEvent()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var spy = new UniqueKey();

        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new SelectionSpy(key: spy))));
        tester.PumpAndSettle();

        RenderSelectionSpy renderSelectionSpy = tester.RenderObject<RenderSelectionSpy>(Find.ByKey(spy));
        renderSelectionSpy.Events.Clear();
        TestGesture gesture = tester.StartGesture(new Offset(200.0, 200.0), kind: PointerDeviceKind.Touch);

        tester.AddTearDown(() => gesture.RemovePointer());

        tester.Pump(TimeSpan.FromMilliseconds(500));
        gesture.Cancel();
        Assert.False(renderSelectionSpy.Events.Any(element => element is ClearSelectionEvent));
    }

    [Fact(DisplayName = "SelectableRegion scrolling after the selection does not send ClearSelectionEvent")]
    public void ScrollingAfterTheSelectionDoesNotSendClearSelectionEvent()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/128765
        var spy = new UniqueKey();

        tester.PumpWidget(new TestWidgetsApp(home: new SizedBox(
            height: 750.0,
            child: new SingleChildScrollView(child: new SizedBox(
                height: 2000.0,
                child: BuildSelectableRegion(child: new SelectionSpy(key: spy)))))));
        tester.PumpAndSettle();

        RenderSelectionSpy renderSelectionSpy = tester.RenderObject<RenderSelectionSpy>(Find.ByKey(spy));
        renderSelectionSpy.Events.Clear();
        TestGesture selectGesture = tester.StartGesture(new Offset(200.0, 200.0), kind: PointerDeviceKind.Touch);
        tester.AddTearDown(() => selectGesture.RemovePointer());
        tester.Pump(TimeSpan.FromMilliseconds(500));
        selectGesture.Up();
        Assert.Equal(1, renderSelectionSpy.Events.Count);
        Assert.IsAssignableFrom<SelectWordSelectionEvent>(renderSelectionSpy.Events[0]);

        renderSelectionSpy.Events.Clear();
        TestGesture scrollGesture = tester.StartGesture(new Offset(250.0, 850.0), kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromMilliseconds(500));
        scrollGesture.MoveTo(Offset.Zero);
        scrollGesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(0, renderSelectionSpy.Events.Count);
    }

    [Fact(DisplayName = "SelectableRegion mouse long press does not send select-word event")]
    public void MouseLongPressDoesNotSendSelectWordEvent()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var spy = new UniqueKey();

        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new SelectionSpy(key: spy))));
        tester.PumpAndSettle();

        RenderSelectionSpy renderSelectionSpy = tester.RenderObject<RenderSelectionSpy>(Find.ByKey(spy));
        renderSelectionSpy.Events.Clear();
        TestGesture gesture = tester.StartGesture(new Offset(200.0, 200.0), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump(TimeSpan.FromMilliseconds(500));
        gesture.Up();
        Assert.True(renderSelectionSpy.Events.All(element => element is SelectionEdgeUpdateEvent));
    }

    [Fact(DisplayName = "Can extend StaticSelectionContainerDelegate")]
    public void CanExtendStaticSelectionContainerDelegate()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        SelectedContent? content = null;

        // Inserts a new line between selected content of children selectables.
        var selectionDelegate = new ColumnSelectionContainerDelegate();

        tester.AddTearDown(() => selectionDelegate.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(
            onSelectionChanged: selectedContent => content = selectedContent,
            child: new SelectionContainer(
                @delegate: selectionDelegate,
                child: new Center(child: new Column(
                    children: [new Text("Hello World!"), new Text("How are you!")]))))));

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Hello World!"),
            matching: Find.ByType<RichText>()));
        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you!"),
            matching: Find.ByType<RichText>()));
        TestGesture mouseGesture = tester.StartGesture(
            TextOffsetToPosition(paragraph, 4),
            kind: PointerDeviceKind.Mouse);

        Assert.Null(content);
        tester.AddTearDown(() => mouseGesture.RemovePointer());
        tester.Pump();

        // Move selection to second paragraph.
        mouseGesture.MoveTo(TextOffsetToPosition(paragraph2, 10));
        tester.PumpAndSettle();
        Assert.NotNull(content);
        Assert.Equal("o World!\n" + "How are yo", content!.PlainText);
        mouseGesture.Up();
        tester.Pump();
    }

    [Theory(DisplayName = "dragging handle or selecting word triggers haptic feedback on Android")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void DraggingHandleOrSelectingWordTriggersHapticFeedbackOnAndroid(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        List<MethodCall> log = [];
        SystemChannels.Platform.SetMockMethodCallHandler((MethodCall methodCall) =>
        {
            log.Add(methodCall);
            return null;
        });
        tester.AddTearDown(() => SystemChannels.Platform.SetMockMethodCallHandler(_mockClipboard.HandleMethodCall));

        tester.PumpWidget(new TestWidgetsApp(
            textStyle: MaterialDefaultTextStyle,
            home: new SelectableRegion(
                selectionControls: DraggableSelectionControls,
                child: new Text("How are you?"))));
        tester.PumpAndSettle();

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph, 6), kind: PointerDeviceKind.Touch);
        // at the 'r'
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump(TimeSpan.FromMilliseconds(500));
        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(500));
        // `are` is selected.
        Assert.Equal(new TextSelection(BaseOffset: 4, ExtentOffset: 7), paragraph.Selections[0]);
        WidgetsTestUtils.AssertMethodCall("HapticFeedback.vibrate", "HapticFeedbackType.selectionClick", log[^1]);
        log.Clear();
        IReadOnlyList<TextBox> boxes = paragraph.GetBoxesForSelection(paragraph.Selections[0]);
        Assert.Equal(1, boxes.Count);
        Offset handlePos = Globalize(boxes[0].ToRect().BottomRight, paragraph);
        gesture.Down(handlePos);
        var endPos = new Offset(TextOffsetToPosition(paragraph, 8).Dx, handlePos.Dy);

        // Select 1 more character by dragging end handle to trigger feedback.
        gesture.MoveTo(endPos);
        Assert.Equal(new TextSelection(BaseOffset: 4, ExtentOffset: 8), paragraph.Selections[0]);
        // Only Android vibrate when dragging the handle.
        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Android:
            {
                WidgetsTestUtils.AssertMethodCall(
                    "HapticFeedback.vibrate",
                    "HapticFeedbackType.selectionClick",
                    log[^1]);
                break;
            }
            case TargetPlatform.Fuchsia:
            case TargetPlatform.IOS:
            case TargetPlatform.Linux:
            case TargetPlatform.MacOS:
            case TargetPlatform.Windows:
            {
                Assert.Empty(log);
                break;
            }
        }
        gesture.Up();
    }

    [Theory(DisplayName = "SelectionArea integration selection is not cleared when app loses focus on desktop")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void SelectionIsNotClearedWhenAppLosesFocusOnDesktop(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var focusNode = new FocusNode();
        var selectableKey = new LabeledGlobalKey<State>(null);
        tester.AddTearDown(() => focusNode.Dispose());
        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(
            key: selectableKey,
            focusNode: focusNode,
            child: new Center(child: new Text("How are you")))));
        SetAppLifecycleState(AppLifecycleState.Resumed);
        tester.PumpAndSettle();

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph, 2), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.Pump();

        gesture.Down(TextOffsetToPosition(paragraph, 2));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 3), paragraph.Selections[0]);

        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 3), paragraph.Selections[0]);
        Assert.True(focusNode.HasFocus);

        // Setting the app lifecycle state to AppLifecycleState.inactive to simulate
        // a lose of window focus.
        SetAppLifecycleState(AppLifecycleState.Inactive);
        tester.PumpAndSettle();
        Assert.False(focusNode.HasFocus);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 3), paragraph.Selections[0]);
    }

    [Theory(DisplayName =
        "SelectionArea integration touch can select word-by-word on double tap drag on mobile platforms")]
    [MemberData(nameof(TargetPlatformVariant.MobileData), MemberType = typeof(TargetPlatformVariant))]
    public void TouchCanSelectWordByWordOnDoubleTapDragOnMobilePlatforms(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(
            textStyle: MaterialDefaultTextStyle,
            home: new SelectableRegion(
                selectionControls: DraggableSelectionControls,
                child: new Center(child: new Text("How are you")))));
        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph, 2), kind: PointerDeviceKind.Touch);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.Pump();

        gesture.Down(TextOffsetToPosition(paragraph, 2));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 3), paragraph.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph, 3));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 4), paragraph.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph, 4));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), paragraph.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph, 7));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 8), paragraph.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph, 8));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 11), paragraph.Selections[0]);

        // Check backward selection.
        gesture.MoveTo(TextOffsetToPosition(paragraph, 1));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 3), paragraph.Selections[0]);

        // Start a new double-click drag.
        gesture.Up();
        tester.Pump();
        gesture.Down(TextOffsetToPosition(paragraph, 5));
        tester.Pump();
        gesture.Up();
        Assert.False(paragraph.Selections.Count == 0);
        Assert.Equal(TextSelection.Collapsed(offset: 5), paragraph.Selections[0]);
        tester.Pump(GestureConstants.DoubleTapTimeout);

        // Double-click.
        gesture.Down(TextOffsetToPosition(paragraph, 5));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        gesture.Down(TextOffsetToPosition(paragraph, 5));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 4, ExtentOffset: 7), paragraph.Selections[0]);

        // Selecting across line should select to the end.
        gesture.MoveTo(TextOffsetToPosition(paragraph, 5) + new Offset(0.0, 200.0));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 4, ExtentOffset: 11), paragraph.Selections[0]);
        gesture.Up();
    }

    [Theory(DisplayName =
        "SelectionArea integration touch can select multiple widgets on double tap drag on mobile platforms")]
    [MemberData(nameof(TargetPlatformVariant.MobileData), MemberType = typeof(TargetPlatformVariant))]
    public void TouchCanSelectMultipleWidgetsOnDoubleTapDragOnMobilePlatforms(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Column(
            children: [new Text("How are you?"), new Text("Good, and you?"), new Text("Fine, thank you.")]))));
        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph1, 2), kind: PointerDeviceKind.Touch);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.Pump();

        gesture.Down(TextOffsetToPosition(paragraph1, 2));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 3), paragraph1.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph1, 4));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), paragraph1.Selections[0]);

        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Good, and you?"),
            matching: Find.ByType<RichText>()));
        gesture.MoveTo(TextOffsetToPosition(paragraph2, 5));
        // Should select the rest of paragraph 1.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 12), paragraph1.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 6), paragraph2.Selections[0]);

        RenderParagraph paragraph3 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Fine, thank you."),
            matching: Find.ByType<RichText>()));
        gesture.MoveTo(TextOffsetToPosition(paragraph3, 6));
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 12), paragraph1.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 14), paragraph2.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 11), paragraph3.Selections[0]);

        gesture.Up();
    }

    [Theory(DisplayName =
        "SelectionArea integration touch can select multiple widgets on double tap drag and return to "
        + "origin word on mobile platforms")]
    [MemberData(nameof(TargetPlatformVariant.MobileData), MemberType = typeof(TargetPlatformVariant))]
    public void TouchCanSelectMultipleWidgetsOnDoubleTapDragAndReturnToOriginWordOnMobilePlatfor(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Column(
            children: [new Text("How are you?"), new Text("Good, and you?"), new Text("Fine, thank you.")]))));
        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph1, 2), kind: PointerDeviceKind.Touch);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.Pump();

        gesture.Down(TextOffsetToPosition(paragraph1, 2));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 3), paragraph1.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph1, 4));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), paragraph1.Selections[0]);

        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Good, and you?"),
            matching: Find.ByType<RichText>()));
        gesture.MoveTo(TextOffsetToPosition(paragraph2, 5));
        // Should select the rest of paragraph 1.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 12), paragraph1.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 6), paragraph2.Selections[0]);

        RenderParagraph paragraph3 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Fine, thank you."),
            matching: Find.ByType<RichText>()));
        gesture.MoveTo(TextOffsetToPosition(paragraph3, 6));
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 12), paragraph1.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 14), paragraph2.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 11), paragraph3.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph2, 5));
        // Should clear the selection on paragraph 3.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 12), paragraph1.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 6), paragraph2.Selections[0]);
        Assert.True(paragraph3.Selections.Count == 0);

        gesture.MoveTo(TextOffsetToPosition(paragraph1, 4));
        // Should clear the selection on paragraph 2.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), paragraph1.Selections[0]);
        Assert.True(paragraph2.Selections.Count == 0);
        Assert.True(paragraph3.Selections.Count == 0);

        gesture.Up();
    }

    [Theory(DisplayName =
        "SelectionArea integration touch can reverse selection across multiple widgets on double tap drag "
        + "on mobile platforms")]
    [MemberData(nameof(TargetPlatformVariant.MobileData), MemberType = typeof(TargetPlatformVariant))]
    public void TouchCanReverseSelectionAcrossMultipleWidgetsOnDoubleTapDragOnMobilePlatforms(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Column(
            children: [new Text("How are you?"), new Text("Good, and you?"), new Text("Fine, thank you.")]))));
        RenderParagraph paragraph3 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Fine, thank you."),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph3, 10), kind: PointerDeviceKind.Touch);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.Pump();

        gesture.Down(TextOffsetToPosition(paragraph3, 10));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 6, ExtentOffset: 11), paragraph3.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph3, 4));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 11, ExtentOffset: 4), paragraph3.Selections[0]);

        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Good, and you?"),
            matching: Find.ByType<RichText>()));
        gesture.MoveTo(TextOffsetToPosition(paragraph2, 5));
        Assert.Equal(new TextSelection(BaseOffset: 11, ExtentOffset: 0), paragraph3.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 14, ExtentOffset: 5), paragraph2.Selections[0]);

        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        gesture.MoveTo(TextOffsetToPosition(paragraph1, 6));
        Assert.Equal(new TextSelection(BaseOffset: 11, ExtentOffset: 0), paragraph3.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 14, ExtentOffset: 0), paragraph2.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 12, ExtentOffset: 4), paragraph1.Selections[0]);

        gesture.Up();
    }

    [Theory(DisplayName = "SelectionArea integration touch cannot triple tap or triple tap drag on Android and iOS")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    public void TouchCannotTripleTapOrTripleTapDragOnAndroidAndIOS(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        const string longText = "Hello world this is some long piece of text "
            + "that will represent a long paragraph, when triple clicking this block "
            + "of text all of it will be selected.\n"
            + "This will be the start of a new line. When triple clicking this block "
            + "of text all of it should be selected.";

        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Center(child: new Text(
            longText)))));
        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text(longText),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph, 2), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.Pump();

        gesture.Down(TextOffsetToPosition(paragraph, 2));
        tester.Pump();
        gesture.Up();
        tester.Pump();

        gesture.Down(TextOffsetToPosition(paragraph, 2));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 150), paragraph.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph, 155));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 257), paragraph.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph, 170));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 257), paragraph.Selections[0]);

        // Check backward selection.
        gesture.MoveTo(TextOffsetToPosition(paragraph, 1));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 150), paragraph.Selections[0]);

        // Start a new triple-click drag.
        gesture.Up();
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        gesture.Down(TextOffsetToPosition(paragraph, 151));
        tester.PumpAndSettle();
        gesture.Up();
        Assert.True(paragraph.Selections.Count > 0);
        Assert.Equal(1, paragraph.Selections.Count);
        Assert.Equal(TextSelection.Collapsed(offset: 151), paragraph.Selections[0]);
        tester.Pump(GestureConstants.DoubleTapTimeout);

        // Triple-click.
        gesture.Down(TextOffsetToPosition(paragraph, 151));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        gesture.Down(TextOffsetToPosition(paragraph, 151));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        gesture.Down(TextOffsetToPosition(paragraph, 151));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 150, ExtentOffset: 257), paragraph.Selections[0]);
        gesture.Up();
        tester.PumpAndSettle();

        // Reset selection.
        tester.TapAt(TextOffsetToPosition(paragraph, 0));
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        Assert.Equal(TextSelection.Collapsed(offset: 0), paragraph.Selections[0]);

        // Trying to triple-click with a touch gesture should not work.
        TestGesture touchGesture = tester.StartGesture(
            TextOffsetToPosition(paragraph, 2),
            kind: PointerDeviceKind.Touch);
        tester.AddTearDown(() => touchGesture.RemovePointer());
        tester.Pump();
        touchGesture.Up();
        tester.Pump();

        touchGesture.Down(TextOffsetToPosition(paragraph, 2));
        tester.Pump();
        touchGesture.Up();
        tester.Pump();

        touchGesture.Down(TextOffsetToPosition(paragraph, 2));
        tester.Pump();
        touchGesture.Up();
        tester.PumpAndSettle();
        // The selection is collapsed on Android because the max consecutive tap count
        // on native Android is 2 when the pointer device kind is not precise like
        // for a touch.
        //
        // On iOS the selection is maintained because the tap occurred on the active
        // selection.
        Assert.Equal(
            PlatformDefaults.TargetPlatform == TargetPlatform.IOS
                ? new TextSelection(BaseOffset: 0, ExtentOffset: 5)
                : TextSelection.Collapsed(offset: 2),
            paragraph.Selections[0]);
    }

    [Theory(DisplayName =
        "SelectionArea integration RenderParagraph should invalidate cachedRect on window size change")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void RenderParagraphShouldInvalidateCachedRectOnWindowSizeChange(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/155143.
        tester.AddTearDown(() => tester.View.Reset());
        const string testString = "How are you doing today? Good, and you?";

        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Center(child: new Text(
            testString)))));
        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.TextContaining("How are you"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph, 2), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();

        gesture.MoveTo(TextOffsetToPosition(paragraph, testString.Length));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 2, ExtentOffset: testString.Length), paragraph.Selections[0]);
        gesture.Up();
        tester.PumpAndSettle();

        // Change the size of the window.
        tester.View.PhysicalSize = new Size(800.0, 400.0);
        tester.PumpAndSettle();

        // Start a new drag.
        gesture.Down(TextOffsetToPosition(paragraph, 0));
        tester.PumpAndSettle();
        gesture.Up();
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        Assert.False(paragraph.Selections.Count == 0);
        Assert.Equal(TextSelection.Collapsed(offset: 0), paragraph.Selections[0]);

        gesture.Down(TextOffsetToPosition(paragraph, 2));
        tester.PumpAndSettle();

        // Select to the end.
        gesture.MoveTo(TextOffsetToPosition(paragraph, testString.Length));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 2, ExtentOffset: testString.Length), paragraph.Selections[0]);

        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "SelectionArea integration RenderParagraph should invalidate cached bounding boxes")]
    public void RenderParagraphShouldInvalidateCachedBoundingBoxes()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var outerText = new UniqueKey();
        tester.AddTearDown(() => tester.View.Reset());

        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Center(child: new Text(
            "How are you doing today? Good, and you?",
            key: outerText)))));
        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(
            Find.Descendant(of: Find.ByKey(outerText), matching: Find.ByType<RichText>()).First);
        SelectableRegionState state = tester.State<SelectableRegionState>(Find.ByType<SelectableRegion>());

        // Double click to select word at position.
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph, 27), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.Pump();
        gesture.Down(TextOffsetToPosition(paragraph, 27));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        // Should select "Good".
        Assert.Equal(new TextSelection(BaseOffset: 25, ExtentOffset: 29), paragraph.Selections[0]);

        // Change the size of the window.
        tester.View.PhysicalSize = new Size(800.0, 400.0);
        tester.PumpAndSettle();
        state.ClearSelection();
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        Assert.True(paragraph.Selections.Count == 0);

        // Double click at the same position.
        gesture.Down(TextOffsetToPosition(paragraph, 27));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        gesture.Down(TextOffsetToPosition(paragraph, 27));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        // Should select "Good" again.
        Assert.False(paragraph.Selections.Count == 0);
        Assert.Equal(new TextSelection(BaseOffset: 25, ExtentOffset: 29), paragraph.Selections[0]);
    }

    [Theory(DisplayName = "SelectionArea integration mouse can select single text on desktop platforms")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void MouseCanSelectSingleTextOnDesktopPlatforms(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Center(child: new Text(
            "How are you")))));
        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph, 2), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();

        gesture.MoveTo(TextOffsetToPosition(paragraph, 4));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 2, ExtentOffset: 4), paragraph.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph, 6));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 2, ExtentOffset: 6), paragraph.Selections[0]);

        // Check backward selection.
        gesture.MoveTo(TextOffsetToPosition(paragraph, 1));
        tester.Pump();
        Assert.False(paragraph.Selections.Count == 0);
        Assert.Equal(new TextSelection(BaseOffset: 2, ExtentOffset: 1), paragraph.Selections[0]);

        // Start a new drag.
        gesture.Up();
        tester.PumpAndSettle();

        gesture.Down(TextOffsetToPosition(paragraph, 5));
        tester.PumpAndSettle();
        Assert.False(paragraph.Selections.Count == 0);
        Assert.Equal(TextSelection.Collapsed(offset: 5), paragraph.Selections[0]);

        // Selecting across line should select to the end.
        gesture.MoveTo(TextOffsetToPosition(paragraph, 5) + new Offset(0.0, 200.0));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 5, ExtentOffset: 11), paragraph.Selections[0]);

        gesture.Up();
    }

    [Theory(DisplayName = "SelectionArea integration mouse can select single text on mobile platforms")]
    [MemberData(nameof(TargetPlatformVariant.MobileData), MemberType = typeof(TargetPlatformVariant))]
    public void MouseCanSelectSingleTextOnMobilePlatforms(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Center(child: new Text(
            "How are you")))));
        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph, 2), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();

        gesture.MoveTo(TextOffsetToPosition(paragraph, 4));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 2, ExtentOffset: 4), paragraph.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph, 6));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 2, ExtentOffset: 6), paragraph.Selections[0]);

        // Check backward selection.
        gesture.MoveTo(TextOffsetToPosition(paragraph, 1));
        tester.Pump();
        Assert.False(paragraph.Selections.Count == 0);
        Assert.Equal(new TextSelection(BaseOffset: 2, ExtentOffset: 1), paragraph.Selections[0]);

        // Start a new drag.
        gesture.Up();
        tester.PumpAndSettle();

        gesture.Down(TextOffsetToPosition(paragraph, 5));
        tester.PumpAndSettle();
        gesture.MoveTo(TextOffsetToPosition(paragraph, 6));
        tester.Pump();
        Assert.False(paragraph.Selections.Count == 0);
        Assert.Equal(new TextSelection(BaseOffset: 5, ExtentOffset: 6), paragraph.Selections[0]);

        // Selecting across line should select to the end.
        gesture.MoveTo(TextOffsetToPosition(paragraph, 5) + new Offset(0.0, 200.0));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 5, ExtentOffset: 11), paragraph.Selections[0]);

        gesture.Up();
    }

    [Theory(DisplayName = "SelectionArea integration mouse drag finalizes the selection")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void MouseDragFinalizesTheSelection(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        SelectableRegionSelectionStatus? selectionStatus = null;
        var textKey = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Center(child: new Text(
            "How are you",
            key: textKey)))));
        tester.PumpAndSettle();
        Assert.NotNull(textKey.CurrentContext);
        IValueListenable<SelectableRegionSelectionStatus>? selectionStatusNotifier =
            SelectableRegionSelectionStatusScope.MaybeOf(
            textKey.CurrentContext!);
        void OnSelectionStatusChange()
        {
            selectionStatus = selectionStatusNotifier?.Value;
        }

        selectionStatusNotifier?.AddListener(OnSelectionStatusChange);
        tester.AddTearDown(() => selectionStatusNotifier?.RemoveListener(OnSelectionStatusChange));
        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph, 2), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();

        gesture.MoveTo(TextOffsetToPosition(paragraph, 4));
        tester.Pump();
        Assert.Equal(SelectableRegionSelectionStatus.Changing, selectionStatus);
        gesture.Up();
        tester.Pump();

        Assert.Equal(1, paragraph.Selections.Count);
        Assert.Equal(SelectableRegionSelectionStatus.Finalized, selectionStatus);
    }

    [Theory(DisplayName = "SelectionArea integration touch drag does not finalize selection on mobile platforms")]
    [MemberData(nameof(TargetPlatformVariant.MobileData), MemberType = typeof(TargetPlatformVariant))]
    public void TouchDragDoesNotFinalizeSelectionOnMobilePlatforms(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        SelectableRegionSelectionStatus? selectionStatus = null;
        var textKey = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Center(child: new Text(
            "How are you",
            key: textKey)))));
        tester.PumpAndSettle();
        Assert.NotNull(textKey.CurrentContext);
        IValueListenable<SelectableRegionSelectionStatus>? selectionStatusNotifier =
            SelectableRegionSelectionStatusScope.MaybeOf(
            textKey.CurrentContext!);
        void OnSelectionStatusChange()
        {
            selectionStatus = selectionStatusNotifier?.Value;
        }

        selectionStatusNotifier?.AddListener(OnSelectionStatusChange);
        tester.AddTearDown(() => selectionStatusNotifier?.RemoveListener(OnSelectionStatusChange));
        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph, 2), kind: PointerDeviceKind.Touch);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();

        gesture.MoveTo(TextOffsetToPosition(paragraph, 4));
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(0, paragraph.Selections.Count);
        Assert.Null(selectionStatus);
    }

    [Fact(DisplayName = "SelectionArea integration mouse can select word-by-word on double click drag")]
    public void MouseCanSelectWordByWordOnDoubleClickDrag()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Center(child: new Text(
            "How are you")))));
        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph, 2), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.Pump();

        gesture.Down(TextOffsetToPosition(paragraph, 2));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 3), paragraph.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph, 3));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 4), paragraph.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph, 4));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), paragraph.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph, 7));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 8), paragraph.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph, 8));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 11), paragraph.Selections[0]);

        // Check backward selection.
        gesture.MoveTo(TextOffsetToPosition(paragraph, 1));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 3), paragraph.Selections[0]);

        // Start a new double-click drag.
        gesture.Up();
        tester.Pump();
        gesture.Down(TextOffsetToPosition(paragraph, 5));
        tester.Pump();
        gesture.Up();
        Assert.False(paragraph.Selections.Count == 0);
        Assert.Equal(TextSelection.Collapsed(offset: 5), paragraph.Selections[0]);
        tester.Pump(GestureConstants.DoubleTapTimeout);

        // Double-click.
        gesture.Down(TextOffsetToPosition(paragraph, 5));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        gesture.Down(TextOffsetToPosition(paragraph, 5));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 4, ExtentOffset: 7), paragraph.Selections[0]);

        // Selecting across line should select to the end.
        gesture.MoveTo(TextOffsetToPosition(paragraph, 5) + new Offset(0.0, 200.0));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 4, ExtentOffset: 11), paragraph.Selections[0]);
        gesture.Up();
    }

    [Fact(DisplayName = "SelectionArea integration mouse can select multiple widgets on double click drag")]
    public void MouseCanSelectMultipleWidgetsOnDoubleClickDrag()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Column(
            children: [new Text("How are you?"), new Text("Good, and you?"), new Text("Fine, thank you.")]))));
        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph1, 2), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.Pump();

        gesture.Down(TextOffsetToPosition(paragraph1, 2));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 3), paragraph1.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph1, 4));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), paragraph1.Selections[0]);

        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Good, and you?"),
            matching: Find.ByType<RichText>()));
        gesture.MoveTo(TextOffsetToPosition(paragraph2, 5));
        // Should select the rest of paragraph 1.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 12), paragraph1.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 6), paragraph2.Selections[0]);

        RenderParagraph paragraph3 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Fine, thank you."),
            matching: Find.ByType<RichText>()));
        gesture.MoveTo(TextOffsetToPosition(paragraph3, 6));
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 12), paragraph1.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 14), paragraph2.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 11), paragraph3.Selections[0]);

        gesture.Up();
    }

    [Fact(DisplayName =
        "SelectionArea integration mouse can select multiple widgets on double click drag and return to origin word")]
    public void MouseCanSelectMultipleWidgetsOnDoubleClickDragAndReturnToOriginWord()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Column(
            children: [new Text("How are you?"), new Text("Good, and you?"), new Text("Fine, thank you.")]))));
        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph1, 2), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.Pump();

        gesture.Down(TextOffsetToPosition(paragraph1, 2));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 3), paragraph1.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph1, 4));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), paragraph1.Selections[0]);

        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Good, and you?"),
            matching: Find.ByType<RichText>()));
        gesture.MoveTo(TextOffsetToPosition(paragraph2, 5));
        // Should select the rest of paragraph 1.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 12), paragraph1.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 6), paragraph2.Selections[0]);

        RenderParagraph paragraph3 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Fine, thank you."),
            matching: Find.ByType<RichText>()));
        gesture.MoveTo(TextOffsetToPosition(paragraph3, 6));
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 12), paragraph1.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 14), paragraph2.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 11), paragraph3.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph2, 5));
        // Should clear the selection on paragraph 3.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 12), paragraph1.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 6), paragraph2.Selections[0]);
        Assert.True(paragraph3.Selections.Count == 0);

        gesture.MoveTo(TextOffsetToPosition(paragraph1, 4));
        // Should clear the selection on paragraph 2.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), paragraph1.Selections[0]);
        Assert.True(paragraph2.Selections.Count == 0);
        Assert.True(paragraph3.Selections.Count == 0);

        gesture.Up();
    }

    [Fact(DisplayName =
        "SelectionArea integration mouse can reverse selection across multiple widgets on double click drag")]
    public void MouseCanReverseSelectionAcrossMultipleWidgetsOnDoubleClickDrag()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Column(
            children: [new Text("How are you?"), new Text("Good, and you?"), new Text("Fine, thank you.")]))));
        RenderParagraph paragraph3 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Fine, thank you."),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph3, 10), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.Pump();

        gesture.Down(TextOffsetToPosition(paragraph3, 10));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 6, ExtentOffset: 11), paragraph3.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph3, 4));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 11, ExtentOffset: 4), paragraph3.Selections[0]);

        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Good, and you?"),
            matching: Find.ByType<RichText>()));
        gesture.MoveTo(TextOffsetToPosition(paragraph2, 5));
        Assert.Equal(new TextSelection(BaseOffset: 11, ExtentOffset: 0), paragraph3.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 14, ExtentOffset: 5), paragraph2.Selections[0]);

        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        gesture.MoveTo(TextOffsetToPosition(paragraph1, 6));
        Assert.Equal(new TextSelection(BaseOffset: 11, ExtentOffset: 0), paragraph3.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 14, ExtentOffset: 0), paragraph2.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 12, ExtentOffset: 4), paragraph1.Selections[0]);

        gesture.Up();
    }

    [Fact(DisplayName = "SelectionArea integration mouse can select paragraph-by-paragraph on triple click drag")]
    public void MouseCanSelectParagraphByParagraphOnTripleClickDrag()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        const string longText = "Hello world this is some long piece of text "
            + "that will represent a long paragraph, when triple clicking this block "
            + "of text all of it will be selected.\n"
            + "This will be the start of a new line. When triple clicking this block "
            + "of text all of it should be selected.";

        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Center(child: new Text(
            longText)))));
        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text(longText),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph, 2), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.Pump();

        gesture.Down(TextOffsetToPosition(paragraph, 2));
        tester.Pump();
        gesture.Up();
        tester.Pump();

        gesture.Down(TextOffsetToPosition(paragraph, 2));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 150), paragraph.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph, 155));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 257), paragraph.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph, 170));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 257), paragraph.Selections[0]);

        // Check backward selection.
        gesture.MoveTo(TextOffsetToPosition(paragraph, 1));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 150), paragraph.Selections[0]);

        // Start a new triple-click drag.
        gesture.Up();
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        gesture.Down(TextOffsetToPosition(paragraph, 151));
        tester.PumpAndSettle();
        gesture.Up();
        Assert.True(paragraph.Selections.Count > 0);
        Assert.Equal(1, paragraph.Selections.Count);
        Assert.Equal(TextSelection.Collapsed(offset: 151), paragraph.Selections[0]);
        tester.Pump(GestureConstants.DoubleTapTimeout);

        // Triple-click.
        gesture.Down(TextOffsetToPosition(paragraph, 151));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        gesture.Down(TextOffsetToPosition(paragraph, 151));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        gesture.Down(TextOffsetToPosition(paragraph, 151));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 150, ExtentOffset: 257), paragraph.Selections[0]);

        // Selecting across line should select to the end.
        gesture.MoveTo(TextOffsetToPosition(paragraph, 5) + new Offset(0.0, -200.0));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 257, ExtentOffset: 0), paragraph.Selections[0]);
        gesture.Up();
    }

    [Fact(DisplayName =
        "SelectionArea integration mouse can select multiple widgets on triple click drag when selecting "
        + "inside a WidgetSpan")]
    public void MouseCanSelectMultipleWidgetsOnTripleClickDragWhenSelectingInsideAWidgetSpan()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(
            home: BuildSelectableRegion(child: Text.Rich(new WidgetSpan(child: new Column(
            children:
            [
                new Text("Text widget A."),
                new Text("Text widget B."),
                new Text("Text widget C."),
                new Text("Text widget D."),
                new Text("Text widget E."),
            ]))))));
        RenderParagraph paragraphC = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.TextContaining("Text widget C."),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraphC, 2), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.Pump();

        gesture.Down(TextOffsetToPosition(paragraphC, 2));
        tester.Pump();
        gesture.Up();
        tester.Pump();

        gesture.Down(TextOffsetToPosition(paragraphC, 2));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 14), paragraphC.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraphC, 7));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 14), paragraphC.Selections[0]);

        RenderParagraph paragraphE = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.TextContaining("Text widget E."),
            matching: Find.ByType<RichText>()));
        RenderParagraph paragraphD = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.TextContaining("Text widget D."),
            matching: Find.ByType<RichText>()));
        gesture.MoveTo(TextOffsetToPosition(paragraphE, 5));
        // Should select line C-E.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 14), paragraphC.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 14), paragraphD.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 14), paragraphE.Selections[0]);

        gesture.Up();
    }

    [Fact(DisplayName = "SelectionArea integration mouse can select multiple widgets on triple click drag")]
    public void MouseCanSelectMultipleWidgetsOnTripleClickDrag()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Column(
            children:
            [
                new Text("How are you?\n" + "This is the first text widget."),
                new Text("Good, and you?\n" + "This is the second text widget."),
                new Text("Fine, thank you.\n" + "This is the third text widget."),
            ]))));
        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.TextContaining("first text widget"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph1, 2), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.Pump();

        gesture.Down(TextOffsetToPosition(paragraph1, 2));
        tester.Pump();
        gesture.Up();
        tester.Pump();

        gesture.Down(TextOffsetToPosition(paragraph1, 2));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 13), paragraph1.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph1, 14));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 43), paragraph1.Selections[0]);

        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.TextContaining("second text widget"),
            matching: Find.ByType<RichText>()));
        gesture.MoveTo(TextOffsetToPosition(paragraph2, 5));
        // Should select line 1 of text widget 2.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 43), paragraph1.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 15), paragraph2.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph2, 16));
        // Should select the rest of text widget 2.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 43), paragraph1.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 46), paragraph2.Selections[0]);

        RenderParagraph paragraph3 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.TextContaining("third text widget"),
            matching: Find.ByType<RichText>()));
        gesture.MoveTo(TextOffsetToPosition(paragraph3, 6));
        // Should select line 1 of text widget 3.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 43), paragraph1.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 46), paragraph2.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 17), paragraph3.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph3, 18));
        // Should select the rest of text widget 3.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 43), paragraph1.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 46), paragraph2.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 47), paragraph3.Selections[0]);

        gesture.Up();
    }

    [Fact(DisplayName =
        "SelectionArea integration mouse can select multiple widgets on triple click drag and return to "
        + "origin paragraph")]
    public void MouseCanSelectMultipleWidgetsOnTripleClickDragAndReturnToOriginParagraph()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Column(
            children:
            [
                new Text("How are you?\n" + "This is the first text widget."),
                new Text("Good, and you?\n" + "This is the second text widget."),
                new Text("Fine, thank you.\n" + "This is the third text widget."),
            ]))));
        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.TextContaining("second text widget"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph2, 2), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.Pump();

        gesture.Down(TextOffsetToPosition(paragraph2, 2));
        tester.Pump();
        gesture.Up();
        tester.Pump();

        gesture.Down(TextOffsetToPosition(paragraph2, 2));
        tester.PumpAndSettle();
        // Should select line 1 of text widget 2.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 15), paragraph2.Selections[0]);

        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.TextContaining("first text widget"),
            matching: Find.ByType<RichText>()));

        // Should select line 2 of text widget 1.
        gesture.MoveTo(TextOffsetToPosition(paragraph1, 14));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 43, ExtentOffset: 13), paragraph1.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 15, ExtentOffset: 0), paragraph2.Selections[0]);

        RenderParagraph paragraph3 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.TextContaining("third text widget"),
            matching: Find.ByType<RichText>()));
        gesture.MoveTo(TextOffsetToPosition(paragraph1, 5));
        // Should select rest of text widget 1.
        Assert.Equal(new TextSelection(BaseOffset: 43, ExtentOffset: 0), paragraph1.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 15, ExtentOffset: 0), paragraph2.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph2, 2));
        // Should clear the selection on paragraph 1 and return to the origin paragraph.
        Assert.True(paragraph1.Selections.Count == 0);
        Assert.Equal(new TextSelection(BaseOffset: 15, ExtentOffset: 0), paragraph2.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph3, 6));
        // Should select line 1 of text widget 3.
        Assert.True(paragraph1.Selections.Count == 0);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 46), paragraph2.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 17), paragraph3.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph3, 18));
        // Should select line 2 of text widget 3.
        Assert.True(paragraph1.Selections.Count == 0);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 46), paragraph2.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 47), paragraph3.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph2, 5));
        // Should clear the selection on paragraph 3 and return to the origin paragraph.
        Assert.True(paragraph1.Selections.Count == 0);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 15), paragraph2.Selections[0]);
        Assert.True(paragraph3.Selections.Count == 0);

        gesture.Up();
    }

    [Fact(DisplayName =
        "SelectionArea integration mouse can reverse selection across multiple widgets on triple click drag")]
    public void MouseCanReverseSelectionAcrossMultipleWidgetsOnTripleClickDrag()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Column(
            children:
            [
                new Text("How are you?\n" + "This is the first text widget."),
                new Text("Good, and you?\n" + "This is the second text widget."),
                new Text("Fine, thank you.\n" + "This is the third text widget."),
            ]))));
        RenderParagraph paragraph3 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.TextContaining("Fine, thank you."),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph3, 18), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.Pump();

        gesture.Down(TextOffsetToPosition(paragraph3, 18));
        tester.Pump();
        gesture.Up();
        tester.Pump();

        gesture.Down(TextOffsetToPosition(paragraph3, 18));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 17, ExtentOffset: 47), paragraph3.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph3, 4));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 47, ExtentOffset: 0), paragraph3.Selections[0]);

        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.TextContaining("Good, and you?"),
            matching: Find.ByType<RichText>()));
        gesture.MoveTo(TextOffsetToPosition(paragraph2, 5));
        Assert.Equal(new TextSelection(BaseOffset: 47, ExtentOffset: 0), paragraph3.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 46, ExtentOffset: 0), paragraph2.Selections[0]);

        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.TextContaining("How are you?"),
            matching: Find.ByType<RichText>()));
        gesture.MoveTo(TextOffsetToPosition(paragraph1, 6));
        Assert.Equal(new TextSelection(BaseOffset: 47, ExtentOffset: 0), paragraph3.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 46, ExtentOffset: 0), paragraph2.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 43, ExtentOffset: 0), paragraph1.Selections[0]);

        gesture.Up();
    }

    [Fact(DisplayName = "SelectionArea integration mouse can select multiple widgets")]
    public void MouseCanSelectMultipleWidgets()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Column(
            children: [new Text("How are you?"), new Text("Good, and you?"), new Text("Fine, thank you.")]))));
        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph1, 2), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();

        gesture.MoveTo(TextOffsetToPosition(paragraph1, 4));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 2, ExtentOffset: 4), paragraph1.Selections[0]);

        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Good, and you?"),
            matching: Find.ByType<RichText>()));
        gesture.MoveTo(TextOffsetToPosition(paragraph2, 5));
        // Should select the rest of paragraph 1.
        Assert.Equal(new TextSelection(BaseOffset: 2, ExtentOffset: 12), paragraph1.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 5), paragraph2.Selections[0]);

        RenderParagraph paragraph3 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Fine, thank you."),
            matching: Find.ByType<RichText>()));
        gesture.MoveTo(TextOffsetToPosition(paragraph3, 6));
        Assert.Equal(new TextSelection(BaseOffset: 2, ExtentOffset: 12), paragraph1.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 14), paragraph2.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 6), paragraph3.Selections[0]);

        gesture.Up();
    }

    [Theory(DisplayName =
        "SelectionArea integration mouse shift + click holds the selection start in place and moves the end")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void MouseShiftClickHoldsTheSelectionStartInPlaceAndMovesTheEnd(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(
            textStyle: MaterialDefaultTextStyle,
            home: new SelectableRegion(
                selectionControls: DraggableSelectionControls,
                child: new Column(
                    children: [new Text("How are you?"), new Text("Good, and you?"), new Text("Fine, thank you.")]))));
        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph1, 9), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(TextSelection.Collapsed(offset: 9), paragraph1.Selections[0]);

        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Good, and you?"),
            matching: Find.ByType<RichText>()));
        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        gesture.Down(TextOffsetToPosition(paragraph2, 5));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 9, ExtentOffset: 12), paragraph1.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 5), paragraph2.Selections[0]);

        RenderParagraph paragraph3 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Fine, thank you."),
            matching: Find.ByType<RichText>()));
        gesture.Down(TextOffsetToPosition(paragraph3, 13));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 9, ExtentOffset: 12), paragraph1.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 14), paragraph2.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 13), paragraph3.Selections[0]);

        gesture.Down(TextOffsetToPosition(paragraph1, 4));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 9, ExtentOffset: 4), paragraph1.Selections[0]);
        Assert.True(paragraph2.Selections.Count == 0);
        Assert.True(paragraph3.Selections.Count == 0);

        gesture.Down(TextOffsetToPosition(paragraph1, 0));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 9, ExtentOffset: 0), paragraph1.Selections[0]);
        Assert.True(paragraph2.Selections.Count == 0);
        Assert.True(paragraph3.Selections.Count == 0);
        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
    }

    [Theory(DisplayName =
        "SelectionArea integration mouse shift + click collapses the selection when it has not been initialized")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void MouseShiftClickCollapsesTheSelectionWhenItHasNotBeenInitialized(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Column(
            children: [new Text("How are you?"), new Text("Good, and you?"), new Text("Fine, thank you.")]))));
        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Good, and you?"),
            matching: Find.ByType<RichText>()));
        RenderParagraph paragraph3 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Fine, thank you."),
            matching: Find.ByType<RichText>()));
        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph1, 9), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(TextSelection.Collapsed(offset: 9), paragraph1.Selections[0]);
        Assert.True(paragraph2.Selections.Count == 0);
        Assert.True(paragraph3.Selections.Count == 0);
        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
    }

    [Fact(DisplayName =
        "SelectionArea integration collapsing selection should clear selection of all other selectables")]
    public void CollapsingSelectionShouldClearSelectionOfAllOtherSelectables()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(
            textStyle: MaterialDefaultTextStyle,
            home: new SelectableRegion(
                selectionControls: DraggableSelectionControls,
                child: new Column(
                    children: [new Text("How are you?"), new Text("Good, and you?"), new Text("Fine, thank you.")]))));
        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph1, 2), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(TextSelection.Collapsed(offset: 2), paragraph1.Selections[0]);

        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Good, and you?"),
            matching: Find.ByType<RichText>()));
        gesture.Down(TextOffsetToPosition(paragraph2, 5));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.True(paragraph1.Selections.Count == 0);
        Assert.Equal(TextSelection.Collapsed(offset: 5), paragraph2.Selections[0]);

        RenderParagraph paragraph3 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Fine, thank you."),
            matching: Find.ByType<RichText>()));
        gesture.Down(TextOffsetToPosition(paragraph3, 13));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        Assert.True(paragraph1.Selections.Count == 0);
        Assert.True(paragraph2.Selections.Count == 0);
        Assert.Equal(TextSelection.Collapsed(offset: 13), paragraph3.Selections[0]);
    }

    [Fact(DisplayName = "SelectionArea integration mouse can work with disabled container")]
    public void MouseCanWorkWithDisabledContainer()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Column(
            children:
            [
                new Text("How are you?"),
                SelectionContainer.Disabled(child: new Text("Good, and you?")),
                new Text("Fine, thank you."),
            ]))));
        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph1, 2), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();

        gesture.MoveTo(TextOffsetToPosition(paragraph1, 4));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 2, ExtentOffset: 4), paragraph1.Selections[0]);

        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Good, and you?"),
            matching: Find.ByType<RichText>()));
        gesture.MoveTo(TextOffsetToPosition(paragraph2, 5));
        // Should select the rest of paragraph 1.
        Assert.Equal(new TextSelection(BaseOffset: 2, ExtentOffset: 12), paragraph1.Selections[0]);
        // paragraph2 is in a disabled container.
        Assert.True(paragraph2.Selections.Count == 0);

        RenderParagraph paragraph3 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Fine, thank you."),
            matching: Find.ByType<RichText>()));
        gesture.MoveTo(TextOffsetToPosition(paragraph3, 6));
        Assert.Equal(new TextSelection(BaseOffset: 2, ExtentOffset: 12), paragraph1.Selections[0]);
        Assert.True(paragraph2.Selections.Count == 0);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 6), paragraph3.Selections[0]);

        gesture.Up();
    }

    [Fact(DisplayName = "SelectionArea integration mouse can reverse selection")]
    public void MouseCanReverseSelection()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Column(
            children: [new Text("How are you?"), new Text("Good, and you?"), new Text("Fine, thank you.")]))));
        RenderParagraph paragraph3 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Fine, thank you."),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph3, 10), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();

        gesture.MoveTo(TextOffsetToPosition(paragraph3, 4));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 10, ExtentOffset: 4), paragraph3.Selections[0]);

        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Good, and you?"),
            matching: Find.ByType<RichText>()));
        gesture.MoveTo(TextOffsetToPosition(paragraph2, 5));
        Assert.Equal(new TextSelection(BaseOffset: 10, ExtentOffset: 0), paragraph3.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 14, ExtentOffset: 5), paragraph2.Selections[0]);

        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        gesture.MoveTo(TextOffsetToPosition(paragraph1, 6));
        Assert.Equal(new TextSelection(BaseOffset: 10, ExtentOffset: 0), paragraph3.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 14, ExtentOffset: 0), paragraph2.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 12, ExtentOffset: 6), paragraph1.Selections[0]);

        gesture.Up();
    }

    [Theory(DisplayName = "SelectionArea integration long press selection overlay behavior on iOS and Android")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    public void LongPressSelectionOverlayBehaviorOnIOSAndAndroid(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // This test verifies that all platforms wait until long press end to
        // show the context menu, and only Android waits until long press end to
        // show the selection handles.
        bool isPlatformAndroid = PlatformDefaults.TargetPlatform == TargetPlatform.Android;
        HashSet<ContextMenuButtonType> buttonTypes = [];
        var toolbarKey = new UniqueKey();
        tester.PumpWidget(new TestWidgetsApp(home: new SelectableRegion(
            selectionControls: TestTextSelectionHandleControls.Instance,
            contextMenuBuilder: (context, selectableRegionState) =>
            {
                buttonTypes =
                    selectableRegionState.ContextMenuButtonItems.Select(buttonItem => buttonItem.Type).ToHashSet();
                return SizedBox.Shrink(key: toolbarKey);
            },
            child: new Text("How are you?"))));

        Assert.True(buttonTypes.Count == 0);
        Finds.Nothing(Find.ByKey(toolbarKey));

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph, 2), kind: PointerDeviceKind.Touch);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump(TimeSpan.FromMilliseconds(500));
        tester.PumpAndSettle();

        // All platform except Android should show the selection handles when the
        // long press starts.
        List<FadeTransition> transitions = Find.Descendant(
            of: Find.ByWidgetPredicate(w => w.GetType().Name == "SelectionHandleOverlay"),
            matching: Find.ByType<FadeTransition>()).Evaluate().Select(e => e.Widget).Cast<FadeTransition>().ToList();
        Assert.Equal(isPlatformAndroid ? 0 : 2, transitions.Count);
        FadeTransition? left = null;
        FadeTransition? right = null;
        if (!isPlatformAndroid)
        {
            left = transitions[0];
            right = transitions[1];
            Assert.Equal(1.0, left.Opacity.Value);
            Assert.Equal(1.0, right.Opacity.Value);
        }
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 3), paragraph.Selections[0]);
        Finds.Nothing(Find.ByKey(toolbarKey));

        gesture.MoveTo(TextOffsetToPosition(paragraph, 8));
        tester.PumpAndSettle();
        transitions = Find.Descendant(
            of: Find.ByWidgetPredicate(w => w.GetType().Name == "SelectionHandleOverlay"),
            matching: Find.ByType<FadeTransition>()).Evaluate().Select(e => e.Widget).Cast<FadeTransition>().ToList();
        // All platform except Android should show the selection handles while doing
        // a long press drag.
        Assert.Equal(isPlatformAndroid ? 0 : 2, transitions.Count);
        if (!isPlatformAndroid)
        {
            left = transitions[0];
            right = transitions[1];
            Assert.Equal(1.0, left.Opacity.Value);
            Assert.Equal(1.0, right.Opacity.Value);
        }
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 11), paragraph.Selections[0]);
        Finds.Nothing(Find.ByKey(toolbarKey));

        gesture.Up();
        tester.PumpAndSettle();
        transitions = Find.Descendant(
            of: Find.ByWidgetPredicate(w => w.GetType().Name == "SelectionHandleOverlay"),
            matching: Find.ByType<FadeTransition>()).Evaluate().Select(e => e.Widget).Cast<FadeTransition>().ToList();
        Assert.Equal(2, transitions.Count);
        left = transitions[0];
        right = transitions[1];

        // All platforms should show the selection handles and context menu when
        // the long press ends.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 11), paragraph.Selections[0]);
        Assert.Equal(1.0, left.Opacity.Value);
        Assert.Equal(1.0, right.Opacity.Value);
        Finds.OneWidget(Find.ByKey(toolbarKey));
    }

    [Theory(DisplayName = "SelectionArea integration single tap on the previous selection toggles the toolbar on iOS")]
    [InlineData(TargetPlatform.IOS)]
    public void SingleTapOnThePreviousSelectionTogglesTheToolbarOnIOS(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        HashSet<ContextMenuButtonType> buttonTypes = [];
        var toolbarKey = new UniqueKey();

        tester.PumpWidget(new TestWidgetsApp(home: new SelectableRegion(
            selectionControls: TestTextSelectionHandleControls.Instance,
            contextMenuBuilder: (context, selectableRegionState) =>
            {
                buttonTypes =
                    selectableRegionState.ContextMenuButtonItems.Select(buttonItem => buttonItem.Type).ToHashSet();
                return SizedBox.Shrink(key: toolbarKey);
            },
            child: new Column(
                children: [new Text("How are you?"), new Text("Good, and you?"), new Text("Fine, thank you.")]))));

        Assert.True(buttonTypes.Count == 0);
        Finds.Nothing(Find.ByKey(toolbarKey));

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph, 2), kind: PointerDeviceKind.Touch);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump(TimeSpan.FromMilliseconds(500));
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 3), paragraph.Selections[0]);
        Assert.Contains(ContextMenuButtonType.Copy, buttonTypes);
        Assert.Contains(ContextMenuButtonType.SelectAll, buttonTypes);
        Finds.OneWidget(Find.ByKey(toolbarKey));

        gesture.Down(TextOffsetToPosition(paragraph, 2));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 3), paragraph.Selections[0]);
        Assert.Contains(ContextMenuButtonType.Copy, buttonTypes);
        Assert.Contains(ContextMenuButtonType.SelectAll, buttonTypes);
        Finds.Nothing(Find.ByKey(toolbarKey));

        gesture.Down(TextOffsetToPosition(paragraph, 2));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 3), paragraph.Selections[0]);
        Assert.Contains(ContextMenuButtonType.Copy, buttonTypes);
        Assert.Contains(ContextMenuButtonType.SelectAll, buttonTypes);
        Finds.OneWidget(Find.ByKey(toolbarKey));

        // Collapse selection.
        tester.TapAt(TextOffsetToPosition(paragraph, 9));
        tester.Pump();
        Assert.False(paragraph.Selections.Count == 0);
        Assert.Equal(TextSelection.Collapsed(offset: 9), paragraph.Selections[0]);
        Finds.Nothing(Find.ByKey(toolbarKey));
    }

    [Theory(DisplayName = "SelectionArea integration right-click mouse can select word at position on Apple platforms")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void RightClickMouseCanSelectWordAtPositionOnApplePlatforms(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        HashSet<ContextMenuButtonType> buttonTypes = [];
        var toolbarKey = new UniqueKey();

        tester.PumpWidget(new TestWidgetsApp(home: new SelectableRegion(
            selectionControls: TestTextSelectionHandleControls.Instance,
            contextMenuBuilder: (context, selectableRegionState) =>
            {
                buttonTypes =
                    selectableRegionState.ContextMenuButtonItems.Select(buttonItem => buttonItem.Type).ToHashSet();
                return SizedBox.Shrink(key: toolbarKey);
            },
            child: new Center(child: new Text("How are you")))));

        Assert.True(buttonTypes.Count == 0);
        Finds.Nothing(Find.ByKey(toolbarKey));

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you"),
            matching: Find.ByType<RichText>()));
        TestGesture primaryMouseButtonGesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        TestGesture gesture = tester.StartGesture(
            TextOffsetToPosition(paragraph, 2),
            kind: PointerDeviceKind.Mouse,
            buttons: PointerButtons.Secondary);
        tester.AddTearDown(() => primaryMouseButtonGesture.RemovePointer());
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 3), paragraph.Selections[0]);

        gesture.Up();
        tester.Pump();

        Assert.Contains(ContextMenuButtonType.Copy, buttonTypes);
        Assert.Contains(ContextMenuButtonType.SelectAll, buttonTypes);
        Finds.OneWidget(Find.ByKey(toolbarKey));

        gesture.Down(TextOffsetToPosition(paragraph, 6));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 4, ExtentOffset: 7), paragraph.Selections[0]);

        gesture.Up();
        tester.Pump();

        Assert.Contains(ContextMenuButtonType.Copy, buttonTypes);
        Assert.Contains(ContextMenuButtonType.SelectAll, buttonTypes);
        Finds.OneWidget(Find.ByKey(toolbarKey));

        gesture.Down(TextOffsetToPosition(paragraph, 9));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 8, ExtentOffset: 11), paragraph.Selections[0]);

        gesture.Up();
        tester.Pump();

        Assert.Contains(ContextMenuButtonType.Copy, buttonTypes);
        Assert.Contains(ContextMenuButtonType.SelectAll, buttonTypes);
        Finds.OneWidget(Find.ByKey(toolbarKey));

        // Collapse selection.
        primaryMouseButtonGesture.Down(TextOffsetToPosition(paragraph, 1));
        tester.Pump();
        primaryMouseButtonGesture.Up();
        tester.PumpAndSettle();
        // Selection is collapsed.
        Assert.False(paragraph.Selections.Count == 0);
        Assert.Equal(TextSelection.Collapsed(offset: 1), paragraph.Selections[0]);
        Finds.Nothing(Find.ByKey(toolbarKey));
    }

    [Theory(DisplayName =
        "SelectionArea integration right-click mouse on an active selection does not clear the selection in "
        + "other selectables on Apple platforms")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void RightClickMouseOnAnActiveSelectionDoesNotClearTheSelectionInOtherSelectablesOnAp(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/150268.
        HashSet<ContextMenuButtonType> buttonTypes = [];
        var toolbarKey = new UniqueKey();

        tester.PumpWidget(new TestWidgetsApp(home: new SelectableRegion(
            selectionControls: TestTextSelectionHandleControls.Instance,
            contextMenuBuilder: (context, selectableRegionState) =>
            {
                buttonTypes =
                    selectableRegionState.ContextMenuButtonItems.Select(buttonItem => buttonItem.Type).ToHashSet();
                return SizedBox.Shrink(key: toolbarKey);
            },
            child: new Column(
                children: [new Text("How are you?"), new Text("Good, and you?"), new Text("Fine, thank you.")]))));

        Assert.True(buttonTypes.Count == 0);
        Finds.Nothing(Find.ByKey(toolbarKey));

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Good, and you?"),
            matching: Find.ByType<RichText>()));
        RenderParagraph paragraph3 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Fine, thank you."),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph, 2), kind: PointerDeviceKind.Mouse);
        TestGesture secondaryMouseButtonGesture = tester.CreateGesture(
            kind: PointerDeviceKind.Mouse,
            buttons: PointerButtons.Secondary);
        tester.AddTearDown(() => secondaryMouseButtonGesture.RemovePointer());
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.MoveTo(TextOffsetToPosition(paragraph3, 5));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.NotEmpty(paragraph.Selections);
        Assert.NotEmpty(paragraph2.Selections);
        Assert.NotEmpty(paragraph3.Selections);
        Assert.Equal(new TextSelection(BaseOffset: 2, ExtentOffset: 12), paragraph.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 14), paragraph2.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 5), paragraph3.Selections[0]);

        // Right-clicking on the active selection should retain the selection.
        secondaryMouseButtonGesture.Down(TextOffsetToPosition(paragraph2, 7));
        tester.Pump();
        secondaryMouseButtonGesture.Up();
        tester.PumpAndSettle();
        Assert.NotEmpty(paragraph.Selections);
        Assert.NotEmpty(paragraph2.Selections);
        Assert.NotEmpty(paragraph3.Selections);
        Assert.Equal(new TextSelection(BaseOffset: 2, ExtentOffset: 12), paragraph.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 14), paragraph2.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 5), paragraph3.Selections[0]);

        Assert.Contains(ContextMenuButtonType.Copy, buttonTypes);
        Assert.Contains(ContextMenuButtonType.SelectAll, buttonTypes);
        Finds.OneWidget(Find.ByKey(toolbarKey));
    }

    [Theory(DisplayName =
        "SelectionArea integration right-click mouse at the same position as previous right-click toggles "
        + "the context menu on macOS")]
    [InlineData(TargetPlatform.MacOS)]
    public void RightClickMouseAtTheSamePositionAsPreviousRightClickTogglesTheContextMenuOnMacOS(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        HashSet<ContextMenuButtonType> buttonTypes = [];
        var toolbarKey = new UniqueKey();

        tester.PumpWidget(new TestWidgetsApp(home: new SelectableRegion(
            selectionControls: TestTextSelectionHandleControls.Instance,
            contextMenuBuilder: (context, selectableRegionState) =>
            {
                buttonTypes =
                    selectableRegionState.ContextMenuButtonItems.Select(buttonItem => buttonItem.Type).ToHashSet();
                return SizedBox.Shrink(key: toolbarKey);
            },
            child: new Center(child: new Text("How are you")))));

        Assert.True(buttonTypes.Count == 0);
        Finds.Nothing(Find.ByKey(toolbarKey));

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(
            TextOffsetToPosition(paragraph, 2),
            kind: PointerDeviceKind.Mouse,
            buttons: PointerButtons.Secondary);
        TestGesture primaryMouseButtonGesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => primaryMouseButtonGesture.RemovePointer());
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 3), paragraph.Selections[0]);

        gesture.Up();
        tester.Pump();

        Assert.Contains(ContextMenuButtonType.Copy, buttonTypes);
        Assert.Contains(ContextMenuButtonType.SelectAll, buttonTypes);
        Finds.OneWidget(Find.ByKey(toolbarKey));

        gesture.Down(TextOffsetToPosition(paragraph, 2));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 3), paragraph.Selections[0]);

        gesture.Up();
        tester.Pump();

        // Right-click at same position will toggle the context menu off.
        Assert.Contains(ContextMenuButtonType.Copy, buttonTypes);
        Assert.Contains(ContextMenuButtonType.SelectAll, buttonTypes);
        Finds.Nothing(Find.ByKey(toolbarKey));

        gesture.Down(TextOffsetToPosition(paragraph, 9));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 8, ExtentOffset: 11), paragraph.Selections[0]);

        gesture.Up();
        tester.Pump();

        Assert.Contains(ContextMenuButtonType.Copy, buttonTypes);
        Assert.Contains(ContextMenuButtonType.SelectAll, buttonTypes);
        Finds.OneWidget(Find.ByKey(toolbarKey));

        gesture.Down(TextOffsetToPosition(paragraph, 9));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 8, ExtentOffset: 11), paragraph.Selections[0]);

        gesture.Up();
        tester.Pump();

        // Right-click at same position will toggle the context menu off.
        Assert.Contains(ContextMenuButtonType.Copy, buttonTypes);
        Assert.Contains(ContextMenuButtonType.SelectAll, buttonTypes);
        Finds.Nothing(Find.ByKey(toolbarKey));

        gesture.Down(TextOffsetToPosition(paragraph, 6));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 4, ExtentOffset: 7), paragraph.Selections[0]);

        gesture.Up();
        tester.Pump();

        Assert.Contains(ContextMenuButtonType.Copy, buttonTypes);
        Assert.Contains(ContextMenuButtonType.SelectAll, buttonTypes);
        Finds.OneWidget(Find.ByKey(toolbarKey));

        // Collapse selection.
        primaryMouseButtonGesture.Down(TextOffsetToPosition(paragraph, 1));
        tester.Pump();
        primaryMouseButtonGesture.Up();
        tester.PumpAndSettle();
        // Selection is collapsed.
        Assert.False(paragraph.Selections.Count == 0);
        Assert.Equal(TextSelection.Collapsed(offset: 1), paragraph.Selections[0]);
        Finds.Nothing(Find.ByKey(toolbarKey));
    }

    [Theory(DisplayName =
        "SelectionArea integration right-click mouse shows the context menu at position on Android, "
        + "Fuchsia, and Windows")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Windows)]
    public void RightClickMouseShowsTheContextMenuAtPositionOnAndroidFuchsiaAndWindows(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        HashSet<ContextMenuButtonType> buttonTypes = [];
        var toolbarKey = new UniqueKey();

        tester.PumpWidget(new TestWidgetsApp(home: new SelectableRegion(
            selectionControls: TestTextSelectionHandleControls.Instance,
            contextMenuBuilder: (context, selectableRegionState) =>
            {
                buttonTypes =
                    selectableRegionState.ContextMenuButtonItems.Select(buttonItem => buttonItem.Type).ToHashSet();
                return SizedBox.Shrink(key: toolbarKey);
            },
            child: new Center(child: new Text("How are you")))));

        Assert.True(buttonTypes.Count == 0);
        Finds.Nothing(Find.ByKey(toolbarKey));

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(
            TextOffsetToPosition(paragraph, 2),
            kind: PointerDeviceKind.Mouse,
            buttons: PointerButtons.Secondary);
        TestGesture primaryMouseButtonGesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => primaryMouseButtonGesture.RemovePointer());
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.Pump();

        // Selection is collapsed.
        Assert.False(paragraph.Selections.Count == 0);
        Assert.Equal(TextSelection.Collapsed(offset: 2), paragraph.Selections[0]);
        Assert.Equal(1, buttonTypes.Count);
        Assert.Contains(ContextMenuButtonType.SelectAll, buttonTypes);
        Finds.OneWidget(Find.ByKey(toolbarKey));

        gesture.Down(TextOffsetToPosition(paragraph, 6));
        tester.Pump();
        Assert.False(paragraph.Selections.Count == 0);
        Assert.Equal(TextSelection.Collapsed(offset: 6), paragraph.Selections[0]);

        gesture.Up();
        tester.Pump();

        Assert.Equal(1, buttonTypes.Count);
        Assert.Contains(ContextMenuButtonType.SelectAll, buttonTypes);
        Finds.OneWidget(Find.ByKey(toolbarKey));

        gesture.Down(TextOffsetToPosition(paragraph, 9));
        tester.Pump();
        Assert.False(paragraph.Selections.Count == 0);
        Assert.Equal(TextSelection.Collapsed(offset: 9), paragraph.Selections[0]);

        gesture.Up();
        tester.Pump();

        Assert.Equal(1, buttonTypes.Count);
        Assert.Contains(ContextMenuButtonType.SelectAll, buttonTypes);
        Finds.OneWidget(Find.ByKey(toolbarKey));

        // Collapse selection.
        primaryMouseButtonGesture.Down(TextOffsetToPosition(paragraph, 1));
        tester.Pump();
        primaryMouseButtonGesture.Up();
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        // Selection is collapsed.
        Assert.False(paragraph.Selections.Count == 0);
        Assert.Equal(TextSelection.Collapsed(offset: 1), paragraph.Selections[0]);
        Finds.Nothing(Find.ByKey(toolbarKey));

        // Create an uncollapsed selection by dragging.
        primaryMouseButtonGesture.Down(TextOffsetToPosition(paragraph, 0));
        tester.Pump();
        primaryMouseButtonGesture.MoveTo(TextOffsetToPosition(paragraph, 5));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 5), paragraph.Selections[0]);
        primaryMouseButtonGesture.Up();
        tester.Pump();

        // Right click on previous selection should not collapse the selection.
        gesture.Down(TextOffsetToPosition(paragraph, 2));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 5), paragraph.Selections[0]);
        Finds.OneWidget(Find.ByKey(toolbarKey));

        // Right click anywhere outside previous selection should collapse the
        // selection.
        gesture.Down(TextOffsetToPosition(paragraph, 7));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        Assert.False(paragraph.Selections.Count == 0);
        Assert.Equal(TextSelection.Collapsed(offset: 7), paragraph.Selections[0]);
        Finds.OneWidget(Find.ByKey(toolbarKey));

        // Collapse selection.
        primaryMouseButtonGesture.Down(TextOffsetToPosition(paragraph, 1));
        tester.Pump();
        primaryMouseButtonGesture.Up();
        tester.PumpAndSettle();
        // Selection is collapsed.
        Assert.False(paragraph.Selections.Count == 0);
        Assert.Equal(TextSelection.Collapsed(offset: 1), paragraph.Selections[0]);
        Finds.Nothing(Find.ByKey(toolbarKey));
    }

    [Theory(DisplayName = "SelectionArea integration right-click mouse toggles the context menu on Linux")]
    [InlineData(TargetPlatform.Linux)]
    public void RightClickMouseTogglesTheContextMenuOnLinux(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        HashSet<ContextMenuButtonType> buttonTypes = [];
        var toolbarKey = new UniqueKey();

        tester.PumpWidget(new TestWidgetsApp(home: new SelectableRegion(
            selectionControls: TestTextSelectionHandleControls.Instance,
            contextMenuBuilder: (context, selectableRegionState) =>
            {
                buttonTypes =
                    selectableRegionState.ContextMenuButtonItems.Select(buttonItem => buttonItem.Type).ToHashSet();
                return SizedBox.Shrink(key: toolbarKey);
            },
            child: new Center(child: new Text("How are you")))));

        Assert.True(buttonTypes.Count == 0);
        Finds.Nothing(Find.ByKey(toolbarKey));

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(
            TextOffsetToPosition(paragraph, 2),
            kind: PointerDeviceKind.Mouse,
            buttons: PointerButtons.Secondary);
        TestGesture primaryMouseButtonGesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => primaryMouseButtonGesture.RemovePointer());
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.Pump();
        // Selection is collapsed.
        Assert.False(paragraph.Selections.Count == 0);
        Assert.Equal(TextSelection.Collapsed(offset: 2), paragraph.Selections[0]);

        // Context menu toggled on.
        Assert.Equal(1, buttonTypes.Count);
        Assert.Contains(ContextMenuButtonType.SelectAll, buttonTypes);
        Finds.OneWidget(Find.ByKey(toolbarKey));

        gesture.Down(TextOffsetToPosition(paragraph, 6));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        Assert.False(paragraph.Selections.Count == 0);
        Assert.Equal(TextSelection.Collapsed(offset: 2), paragraph.Selections[0]);

        // Context menu toggled off. Selection remains the same.
        Finds.Nothing(Find.ByKey(toolbarKey));

        gesture.Down(TextOffsetToPosition(paragraph, 9));
        tester.Pump();
        Assert.False(paragraph.Selections.Count == 0);
        Assert.Equal(TextSelection.Collapsed(offset: 9), paragraph.Selections[0]);

        gesture.Up();
        tester.Pump();

        // Context menu toggled on.
        Assert.Equal(1, buttonTypes.Count);
        Assert.Contains(ContextMenuButtonType.SelectAll, buttonTypes);
        Finds.OneWidget(Find.ByKey(toolbarKey));

        // Collapse selection.
        primaryMouseButtonGesture.Down(TextOffsetToPosition(paragraph, 1));
        tester.Pump();
        primaryMouseButtonGesture.Up();
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        // Selection is collapsed.
        Assert.False(paragraph.Selections.Count == 0);
        Assert.Equal(TextSelection.Collapsed(offset: 1), paragraph.Selections[0]);
        Finds.Nothing(Find.ByKey(toolbarKey));

        primaryMouseButtonGesture.Down(TextOffsetToPosition(paragraph, 0));
        tester.Pump();
        primaryMouseButtonGesture.MoveTo(TextOffsetToPosition(paragraph, 5));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 5), paragraph.Selections[0]);
        primaryMouseButtonGesture.Up();
        tester.Pump();

        // Right click on previous selection should not collapse the selection.
        gesture.Down(TextOffsetToPosition(paragraph, 2));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 5), paragraph.Selections[0]);
        Finds.OneWidget(Find.ByKey(toolbarKey));

        // Right click anywhere outside previous selection should first toggle the context
        // menu off.
        gesture.Down(TextOffsetToPosition(paragraph, 7));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 5), paragraph.Selections[0]);
        Finds.Nothing(Find.ByKey(toolbarKey));

        // Right click again should collapse the selection and toggle the context
        // menu on.
        gesture.Down(TextOffsetToPosition(paragraph, 7));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        Assert.False(paragraph.Selections.Count == 0);
        Assert.Equal(TextSelection.Collapsed(offset: 7), paragraph.Selections[0]);
        Finds.OneWidget(Find.ByKey(toolbarKey));

        // Collapse selection.
        primaryMouseButtonGesture.Down(TextOffsetToPosition(paragraph, 1));
        tester.Pump();
        primaryMouseButtonGesture.Up();
        tester.PumpAndSettle();
        // Selection is collapsed.
        Assert.False(paragraph.Selections.Count == 0);
        Assert.Equal(TextSelection.Collapsed(offset: 1), paragraph.Selections[0]);
        Finds.Nothing(Find.ByKey(toolbarKey));
    }

    [Theory(DisplayName = "SelectionArea integration can copy a selection made with the mouse")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Windows)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void CanCopyASelectionMadeWithTheMouse(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Column(
            children: [new Text("How are you?"), new Text("Good, and you?"), new Text("Fine, thank you.")]))));
        // Select from offset 2 of paragraph 1 to offset 6 of paragraph3.
        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph1, 2), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();

        RenderParagraph paragraph3 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Fine, thank you."),
            matching: Find.ByType<RichText>()));
        gesture.MoveTo(TextOffsetToPosition(paragraph3, 6));
        gesture.Up();

        // keyboard copy.
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.KeyC, control: true));

        var clipboardData = (Dictionary<string, object?>)_mockClipboard.ClipboardData!;
        Assert.Equal("w are you?Good, and you?Fine, ", clipboardData.GetValueOrDefault("text"));
    }

    [Theory(DisplayName =
        "SelectionArea integration does not override TextField keyboard shortcuts if the TextField is "
        + "focused - non apple")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Windows)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void DoesNotOverrideTextFieldKeyboardShortcutsIfTheTextFieldIsFocusedNonApple(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var controller = new TextEditingController(text: "I am fine, thank you.");
        tester.AddTearDown(() => controller.Dispose());
        var selectableRegionFocus = new FocusNode();
        tester.AddTearDown(() => selectableRegionFocus.Dispose());
        var textFieldFocus = new FocusNode();
        tester.AddTearDown(() => textFieldFocus.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(
            focusNode: selectableRegionFocus,
            child: new Column(
                children:
                [
                    new Text("How are you?"),
                    new Text("Good, and you?"),
                    new TestTextField(controller: controller, focusNode: textFieldFocus),
                ]))));
        textFieldFocus.RequestFocus();
        tester.Pump();

        // Make sure keyboard select all works on TextField.
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.KeyA, control: true));
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 21), controller.Selection);

        // Make sure no selection in SelectableRegion.
        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Good, and you?"),
            matching: Find.ByType<RichText>()));
        Assert.True(paragraph1.Selections.Count == 0);
        Assert.True(paragraph2.Selections.Count == 0);

        // Focus selectable region.
        selectableRegionFocus.RequestFocus();
        tester.Pump();

        // Reset controller selection once the TextField is unfocused.
        controller.Selection = TextSelection.Collapsed(offset: -1);

        // Make sure keyboard select all will be handled by selectable region now.
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.KeyA, control: true));
        Assert.Equal(TextSelection.Collapsed(offset: -1), controller.Selection);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 14), paragraph2.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 12), paragraph1.Selections[0]);
    }

    [Theory(DisplayName =
        "SelectionArea integration does not override TextField keyboard shortcuts if the TextField is focused - apple")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void DoesNotOverrideTextFieldKeyboardShortcutsIfTheTextFieldIsFocusedApple(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var controller = new TextEditingController(text: "I am fine, thank you.");
        tester.AddTearDown(() => controller.Dispose());
        var selectableRegionFocus = new FocusNode();
        tester.AddTearDown(() => selectableRegionFocus.Dispose());
        var textFieldFocus = new FocusNode();
        tester.AddTearDown(() => textFieldFocus.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(
            focusNode: selectableRegionFocus,
            child: new Column(
                children:
                [
                    new Text("How are you?"),
                    new Text("Good, and you?"),
                    new TestTextField(controller: controller, focusNode: textFieldFocus),
                ]))));
        textFieldFocus.RequestFocus();
        tester.Pump();

        // Make sure keyboard select all works on TextField.
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.KeyA, meta: true));
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 21), controller.Selection);

        // Make sure no selection in SelectableRegion.
        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Good, and you?"),
            matching: Find.ByType<RichText>()));
        Assert.True(paragraph1.Selections.Count == 0);
        Assert.True(paragraph2.Selections.Count == 0);

        // Focus selectable region.
        selectableRegionFocus.RequestFocus();
        tester.Pump();

        // Reset controller selection once the TextField is unfocused.
        controller.Selection = TextSelection.Collapsed(offset: -1);

        // Make sure keyboard select all will be handled by selectable region now.
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.KeyA, meta: true));
        Assert.Equal(TextSelection.Collapsed(offset: -1), controller.Selection);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 14), paragraph2.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 12), paragraph1.Selections[0]);
    }

    [Theory(DisplayName = "SelectionArea integration select all")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Windows)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void SelectAll(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var focusNode = new FocusNode();
        tester.AddTearDown(() => focusNode.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(
            focusNode: focusNode,
            child: new Column(
                children: [new Text("How are you?"), new Text("Good, and you?"), new Text("Fine, thank you.")]))));
        tester.PumpAndSettle();
        focusNode.RequestFocus();

        // keyboard select all.
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.KeyA, control: true));

        RenderParagraph paragraph3 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Fine, thank you."),
            matching: Find.ByType<RichText>()));
        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Good, and you?"),
            matching: Find.ByType<RichText>()));
        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 16), paragraph3.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 14), paragraph2.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 12), paragraph1.Selections[0]);
    }

    [Theory(DisplayName = "SelectionArea integration mouse selection can handle widget span")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Windows)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void MouseSelectionCanHandleWidgetSpan(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var outerText = new UniqueKey();

        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Center(child: Text.Rich(
            new TextSpan(
                children:
                [
                    new TextSpan(text: "How are you?"),
                    new WidgetSpan(child: new Text("Good, and you?")),
                    new TextSpan(text: "Fine, thank you."),
                ]),
            key: outerText)))));
        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(
            Find.Descendant(of: Find.ByKey(outerText), matching: Find.ByType<RichText>()).First);
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph, 2), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.MoveTo(TextOffsetToPosition(paragraph, 17));
        // right after `Fine`.
        gesture.Up();

        // keyboard copy.
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.KeyC, control: true));
        var clipboardData = (Dictionary<string, object?>)_mockClipboard.ClipboardData!;
        Assert.Equal("w are you?Good, and you?Fine", clipboardData.GetValueOrDefault("text"));
    }

    [Theory(DisplayName = "SelectionArea integration double click + drag mouse selection can handle widget span")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Windows)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void DoubleClickDragMouseSelectionCanHandleWidgetSpan(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var outerText = new UniqueKey();

        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Center(child: Text.Rich(
            new TextSpan(
                children:
                [
                    new TextSpan(text: "How are you?"),
                    new WidgetSpan(child: new Text("Good, and you?")),
                    new TextSpan(text: "Fine, thank you."),
                ]),
            key: outerText)))));
        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(
            Find.Descendant(of: Find.ByKey(outerText), matching: Find.ByType<RichText>()).First);
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph, 0), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.Pump();

        gesture.Down(TextOffsetToPosition(paragraph, 0));
        tester.Pump();
        gesture.MoveTo(TextOffsetToPosition(paragraph, 17));
        // right after `Fine`.
        gesture.Up();

        // keyboard copy.
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.KeyC, control: true));
        var clipboardData = (Dictionary<string, object?>)_mockClipboard.ClipboardData!;
        Assert.Equal("How are you?Good, and you?Fine,", clipboardData.GetValueOrDefault("text"));
    }

    [Theory(DisplayName =
        "SelectionArea integration double click + drag mouse selection can handle widget span - multiline")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Windows)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void DoubleClickDragMouseSelectionCanHandleWidgetSpanMultiline(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var outerText = new UniqueKey();
        var innerText = new UniqueKey();

        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Center(child: Text.Rich(
            new TextSpan(
                children:
                [
                    new TextSpan(text: "How are you\n" + "?"),
                    new WidgetSpan(child: new Text("Good, and you?", key: innerText)),
                    new TextSpan(text: "Fine, thank you."),
                ]),
            key: outerText)))));
        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(
            Find.Descendant(of: Find.ByKey(outerText), matching: Find.ByType<RichText>()).First);
        RenderParagraph innerParagraph = tester.RenderObject<RenderParagraph>(
            Find.Descendant(of: Find.ByKey(innerText), matching: Find.ByType<RichText>()).First);
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph, 0), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.Pump();

        gesture.Down(TextOffsetToPosition(paragraph, 0));
        tester.Pump();
        gesture.MoveTo(TextOffsetToPosition(innerParagraph, 2));
        // on `Good`.
        // Should not crash.
        Assert.Null(tester.TakeException());
    }

    [Theory(DisplayName = "SelectionArea integration select word event can select inline widget")]
    [InlineData(TargetPlatform.MacOS)]
    public void SelectWordEventCanSelectInlineWidget(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var outerText = new UniqueKey();
        var innerText = new UniqueKey();

        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Center(child: Text.Rich(
            new TextSpan(
                children:
                [
                    new TextSpan(text: "How are\n" + " you?"),
                    new WidgetSpan(child: new Text("Good, and you?", key: innerText)),
                    new TextSpan(text: "Fine, thank you."),
                ]),
            key: outerText)))));
        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(
            Find.Descendant(of: Find.ByKey(outerText), matching: Find.ByType<RichText>()).First);
        RenderParagraph innerParagraph = tester.RenderObject<RenderParagraph>(
            Find.Descendant(of: Find.ByKey(innerText), matching: Find.ByType<RichText>()).First);
        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByKey(innerText)),
            kind: PointerDeviceKind.Mouse,
            buttons: PointerButtons.Secondary);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.Pump();

        // Should select "and".
        Assert.True(paragraph.Selections.Count == 0);
        Assert.Equal(new TextSelection(BaseOffset: 6, ExtentOffset: 9), innerParagraph.Selections[0]);
    }

    [Theory(DisplayName =
        "SelectionArea integration select word event should not crash when its position is at an "
        + "unselectable inline element")]
    [InlineData(TargetPlatform.MacOS)]
    public void SelectWordEventShouldNotCrashWhenItsPositionIsAtAnUnselectableInlineElement(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var focusNode = new FocusNode();
        var flutterLogo = new UniqueKey();
        tester.AddTearDown(() => focusNode.Dispose());

        tester.PumpWidget(new TestWidgetsApp(
            home: BuildSelectableRegion(child: new Center(child: Text.Rich(new TextSpan(
            children:
            [
                new TextSpan(
                    text: "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor "
                        + "incididunt ut labore et dolore magna aliqua."),
                new WidgetSpan(child: new FlutterLogo(key: flutterLogo)),
                new TextSpan(text: "Hello, world."),
            ]))))));
        Offset gestureOffset = tester.GetCenter(Find.ByKey(flutterLogo).First);

        // Right click on unselectable element.
        TestGesture gesture = tester.StartGesture(
            gestureOffset,
            kind: PointerDeviceKind.Mouse,
            buttons: PointerButtons.Secondary);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.Pump();

        // Should not crash.
        Assert.Null(tester.TakeException());
    }

    [Theory(DisplayName =
        "SelectionArea integration can select word when a selectables rect is completely inside of another "
        + "selectables rect")]
    [InlineData(TargetPlatform.MacOS)]
    public void CanSelectWordWhenASelectablesRectIsCompletelyInsideOfAnotherSelectablesRect(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/127076.
        var outerText = new UniqueKey();

        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Center(child: Text.Rich(
            new TextSpan(
                children:
                [
                    new TextSpan(
                        text: "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor "
                            + "incididunt ut labore et dolore magna aliqua."),
                    new WidgetSpan(child: new Text("Some text in a WidgetSpan. ")),
                    new TextSpan(text: "Hello, world."),
                ]),
            key: outerText)))));
        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(
            Find.Descendant(of: Find.ByKey(outerText), matching: Find.ByType<RichText>()).First);

        // Right click to select word at position.
        TestGesture gesture = tester.StartGesture(
            TextOffsetToPosition(paragraph, 125),
            kind: PointerDeviceKind.Mouse,
            buttons: PointerButtons.Secondary);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.Pump();
        // Should select "Hello".
        Assert.Equal(new TextSelection(BaseOffset: 124, ExtentOffset: 129), paragraph.Selections[0]);
    }

    [Theory(DisplayName =
        "SelectionArea integration can select word when selectable is broken up by an unselectable WidgetSpan")]
    [InlineData(TargetPlatform.MacOS)]
    public void CanSelectWordWhenSelectableIsBrokenUpByAnUnselectableWidgetSpan(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var outerText = new UniqueKey();

        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Center(child: Text.Rich(
            new TextSpan(
                children:
                [
                    new TextSpan(
                        text: "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor "
                            + "incididunt ut labore et dolore magna aliqua."),
                    new WidgetSpan(child: SizedBox.Shrink()),
                    new TextSpan(text: "Hello, world."),
                ]),
            key: outerText)))));
        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(
            Find.Descendant(of: Find.ByKey(outerText), matching: Find.ByType<RichText>()).First);

        // Right click to select word at position.
        TestGesture gesture = tester.StartGesture(
            TextOffsetToPosition(paragraph, 125),
            kind: PointerDeviceKind.Mouse,
            buttons: PointerButtons.Secondary);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.Pump();
        // Should select "Hello".
        Assert.Equal(new TextSelection(BaseOffset: 124, ExtentOffset: 129), paragraph.Selections[0]);
    }

    [Theory(DisplayName = "SelectionArea integration widget span is ignored if it does not contain text - non Apple")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Windows)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void WidgetSpanIsIgnoredIfItDoesNotContainTextNonApple(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var outerText = new UniqueKey();

        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Center(child: Text.Rich(
            new TextSpan(
                children:
                [
                    new TextSpan(text: "How are you?"),
                    new WidgetSpan(child: new Placeholder()),
                    new TextSpan(text: "Fine, thank you."),
                ]),
            key: outerText)))));
        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(
            Find.Descendant(of: Find.ByKey(outerText), matching: Find.ByType<RichText>()).First);
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph, 2), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.MoveTo(TextOffsetToPosition(paragraph, 17));
        // right after `Fine`.
        gesture.Up();

        // keyboard copy.
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.KeyC, control: true));
        var clipboardData = (Dictionary<string, object?>)_mockClipboard.ClipboardData!;
        Assert.Equal("w are you?Fine", clipboardData.GetValueOrDefault("text"));
    }

    [Theory(DisplayName = "SelectionArea integration widget span is ignored if it does not contain text - Apple")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void WidgetSpanIsIgnoredIfItDoesNotContainTextApple(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var outerText = new UniqueKey();

        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Center(child: Text.Rich(
            new TextSpan(
                children:
                [
                    new TextSpan(text: "How are you?"),
                    new WidgetSpan(child: new Placeholder()),
                    new TextSpan(text: "Fine, thank you."),
                ]),
            key: outerText)))));
        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(
            Find.Descendant(of: Find.ByKey(outerText), matching: Find.ByType<RichText>()).First);
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph, 2), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.MoveTo(TextOffsetToPosition(paragraph, 17));
        // right after `Fine`.
        gesture.Up();

        // keyboard copy.
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.KeyC, meta: true));
        var clipboardData = (Dictionary<string, object?>)_mockClipboard.ClipboardData!;
        Assert.Equal("w are you?Fine", clipboardData.GetValueOrDefault("text"));
    }

    [Fact(DisplayName = "SelectionArea integration mouse can select across bidi text")]
    public void MouseCanSelectAcrossBidiText()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Column(
            children:
            [
                new Text("How are you?"),
                new Text("جيد وانت؟", textDirection: TextDirection.Rtl),
                new Text("Fine, thank you."),
            ]))));
        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph1, 2), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();

        gesture.MoveTo(TextOffsetToPosition(paragraph1, 4));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 2, ExtentOffset: 4), paragraph1.Selections[0]);

        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("جيد وانت؟"),
            matching: Find.ByType<RichText>()));
        gesture.MoveTo(TextOffsetToPosition(paragraph2, 5));
        // Should select the rest of paragraph 1.
        Assert.Equal(new TextSelection(BaseOffset: 2, ExtentOffset: 12), paragraph1.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 5), paragraph2.Selections[0]);

        RenderParagraph paragraph3 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Fine, thank you."),
            matching: Find.ByType<RichText>()));
        // Add a little offset to cross the boundary between paragraph 2 and 3.
        gesture.MoveTo(TextOffsetToPosition(paragraph3, 6) + new Offset(0.0, 1.0));
        Assert.Equal(new TextSelection(BaseOffset: 2, ExtentOffset: 12), paragraph1.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 9), paragraph2.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 6), paragraph3.Selections[0]);

        gesture.Up();
    }

    [Fact(DisplayName = "SelectionArea integration long press and drag touch moves selection word by word")]
    public void LongPressAndDragTouchMovesSelectionWordByWord()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Column(
            children: [new Text("How are you?"), new Text("Good, and you?"), new Text("Fine, thank you.")]))));
        tester.PumpAndSettle();
        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph1, 6), kind: PointerDeviceKind.Touch);
        // at the 'r'
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump(TimeSpan.FromMilliseconds(500));
        // `are` is selected.
        Assert.Equal(new TextSelection(BaseOffset: 4, ExtentOffset: 7), paragraph1.Selections[0]);

        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Good, and you?"),
            matching: Find.ByType<RichText>()));
        gesture.MoveTo(TextOffsetToPosition(paragraph2, 7));
        Assert.Equal(new TextSelection(BaseOffset: 4, ExtentOffset: 12), paragraph1.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 9), paragraph2.Selections[0]);
        gesture.Up();
    }

    [Fact(DisplayName = "SelectionArea integration can drag end handle when not covering entire screen")]
    public void CanDragEndHandleWhenNotCoveringEntireScreen()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/104620.
        tester.PumpWidget(new TestWidgetsApp(
            textStyle: MaterialDefaultTextStyle,
            home: new Column(
                children:
                [
                    new Text("How are you?"),
                    new SelectableRegion(
                        selectionControls: DraggableSelectionControls,
                        child: new Text("Good, and you?")),
                    new Text("Fine, thank you."),
                ])));
        tester.PumpAndSettle();

        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Good, and you?"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph2, 7), kind: PointerDeviceKind.Touch);
        // at the 'a'
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump(TimeSpan.FromMilliseconds(500));
        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(500));
        Assert.Equal(new TextSelection(BaseOffset: 6, ExtentOffset: 9), paragraph2.Selections[0]);
        IReadOnlyList<TextBox> boxes = paragraph2.GetBoxesForSelection(paragraph2.Selections[0]);
        Assert.Equal(1, boxes.Count);

        Offset handlePos = Globalize(boxes[0].ToRect().BottomRight, paragraph2);
        gesture.Down(handlePos);

        gesture.MoveTo(TextOffsetToPosition(paragraph2, 11) + new Offset(0.0, paragraph2.Size.Height / 2.0));
        Assert.Equal(new TextSelection(BaseOffset: 6, ExtentOffset: 11), paragraph2.Selections[0]);
        gesture.Up();
    }

    [Fact(DisplayName = "SelectionArea integration can drag start handle when not covering entire screen")]
    public void CanDragStartHandleWhenNotCoveringEntireScreen()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/104620.
        tester.PumpWidget(new TestWidgetsApp(
            textStyle: MaterialDefaultTextStyle,
            home: new Column(
                children:
                [
                    new Text("How are you?"),
                    new SelectableRegion(
                        selectionControls: DraggableSelectionControls,
                        child: new Text("Good, and you?")),
                    new Text("Fine, thank you."),
                ])));
        tester.PumpAndSettle();
        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Good, and you?"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph2, 7), kind: PointerDeviceKind.Touch);
        // at the 'a'
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump(TimeSpan.FromMilliseconds(500));
        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(500));
        Assert.Equal(new TextSelection(BaseOffset: 6, ExtentOffset: 9), paragraph2.Selections[0]);
        IReadOnlyList<TextBox> boxes = paragraph2.GetBoxesForSelection(paragraph2.Selections[0]);
        Assert.Equal(1, boxes.Count);

        Offset handlePos = Globalize(boxes[0].ToRect().BottomLeft, paragraph2);
        gesture.Down(handlePos);

        gesture.MoveTo(TextOffsetToPosition(paragraph2, 11) + new Offset(0.0, paragraph2.Size.Height / 2.0));
        Assert.Equal(new TextSelection(BaseOffset: 11, ExtentOffset: 9), paragraph2.Selections[0]);
        gesture.Up();
    }

    [Fact(DisplayName = "SelectionArea integration can drag start selection handle")]
    public void CanDragStartSelectionHandle()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(
            textStyle: MaterialDefaultTextStyle,
            home: new SelectableRegion(
                selectionControls: DraggableSelectionControls,
                child: new Column(
                    children: [new Text("How are you?"), new Text("Good, and you?"), new Text("Fine, thank you.")]))));
        tester.PumpAndSettle();
        RenderParagraph paragraph3 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Fine, thank you."),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph3, 7), kind: PointerDeviceKind.Touch);
        // at the 'h'
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump(TimeSpan.FromMilliseconds(500));
        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(500));
        Assert.Equal(new TextSelection(BaseOffset: 6, ExtentOffset: 11), paragraph3.Selections[0]);
        IReadOnlyList<TextBox> boxes = paragraph3.GetBoxesForSelection(paragraph3.Selections[0]);
        Assert.Equal(1, boxes.Count);

        Offset handlePos = Globalize(boxes[0].ToRect().BottomLeft, paragraph3);
        gesture.Down(handlePos);
        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Good, and you?"),
            matching: Find.ByType<RichText>()));
        gesture.MoveTo(TextOffsetToPosition(paragraph2, 5) + new Offset(0.0, paragraph2.Size.Height / 2.0));
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 11), paragraph3.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 5, ExtentOffset: 14), paragraph2.Selections[0]);

        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        gesture.MoveTo(TextOffsetToPosition(paragraph1, 6) + new Offset(0.0, paragraph1.Size.Height / 2.0));
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 11), paragraph3.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 14), paragraph2.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 6, ExtentOffset: 12), paragraph1.Selections[0]);
        gesture.Up();
    }

    [Fact(DisplayName = "SelectionArea integration can drag start selection handle across end selection handle")]
    public void CanDragStartSelectionHandleAcrossEndSelectionHandle()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(
            textStyle: MaterialDefaultTextStyle,
            home: new SelectableRegion(
                selectionControls: DraggableSelectionControls,
                child: new Column(
                    children: [new Text("How are you?"), new Text("Good, and you?"), new Text("Fine, thank you.")]))));
        tester.PumpAndSettle();
        RenderParagraph paragraph3 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Fine, thank you."),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph3, 7), kind: PointerDeviceKind.Touch);
        // at the 'h'
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump(TimeSpan.FromMilliseconds(500));
        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(500));
        Assert.Equal(new TextSelection(BaseOffset: 6, ExtentOffset: 11), paragraph3.Selections[0]);
        IReadOnlyList<TextBox> boxes = paragraph3.GetBoxesForSelection(paragraph3.Selections[0]);
        Assert.Equal(1, boxes.Count);

        Offset handlePos = Globalize(boxes[0].ToRect().BottomLeft, paragraph3);
        gesture.Down(handlePos);
        gesture.MoveTo(TextOffsetToPosition(paragraph3, 14) + new Offset(0.0, paragraph3.Size.Height / 2.0));
        Assert.Equal(new TextSelection(BaseOffset: 14, ExtentOffset: 11), paragraph3.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph3, 4) + new Offset(0.0, paragraph3.Size.Height / 2.0));
        Assert.Equal(new TextSelection(BaseOffset: 4, ExtentOffset: 11), paragraph3.Selections[0]);
        gesture.Up();
    }

    [Fact(DisplayName = "SelectionArea integration can drag end selection handle across start selection handle")]
    public void CanDragEndSelectionHandleAcrossStartSelectionHandle()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(
            textStyle: MaterialDefaultTextStyle,
            home: new SelectableRegion(
                selectionControls: DraggableSelectionControls,
                child: new Column(
                    children: [new Text("How are you?"), new Text("Good, and you?"), new Text("Fine, thank you.")]))));
        tester.PumpAndSettle();
        RenderParagraph paragraph3 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Fine, thank you."),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph3, 7), kind: PointerDeviceKind.Touch);
        // at the 'h'
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump(TimeSpan.FromMilliseconds(500));
        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(500));
        Assert.Equal(new TextSelection(BaseOffset: 6, ExtentOffset: 11), paragraph3.Selections[0]);
        IReadOnlyList<TextBox> boxes = paragraph3.GetBoxesForSelection(paragraph3.Selections[0]);
        Assert.Equal(1, boxes.Count);

        Offset handlePos = Globalize(boxes[0].ToRect().BottomRight, paragraph3);
        gesture.Down(handlePos);
        gesture.MoveTo(TextOffsetToPosition(paragraph3, 4) + new Offset(0.0, paragraph3.Size.Height / 2.0));
        Assert.Equal(new TextSelection(BaseOffset: 6, ExtentOffset: 4), paragraph3.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph3, 12) + new Offset(0.0, paragraph3.Size.Height / 2.0));
        Assert.Equal(new TextSelection(BaseOffset: 6, ExtentOffset: 12), paragraph3.Selections[0]);
        gesture.Up();
    }

    [Fact(DisplayName = "SelectionArea integration can select all from toolbar")]
    public void CanSelectAllFromToolbar()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(
            textStyle: MaterialDefaultTextStyle,
            home: new SelectableRegion(
                selectionControls: DraggableSelectionControlsWithToolbar,
                child: new Column(
                    children: [new Text("How are you?"), new Text("Good, and you?"), new Text("Fine, thank you.")]))));
        tester.PumpAndSettle();
        RenderParagraph paragraph3 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Fine, thank you."),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph3, 7), kind: PointerDeviceKind.Touch);
        // at the 'h'
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump(TimeSpan.FromMilliseconds(500));
        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(500));
        Assert.Equal(new TextSelection(BaseOffset: 6, ExtentOffset: 11), paragraph3.Selections[0]);
        Finds.OneWidget(Find.Text("Select all"));

        tester.Tap(Find.Text("Select all"));
        tester.Pump();

        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Good, and you?"),
            matching: Find.ByType<RichText>()));
        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 16), paragraph3.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 14), paragraph2.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 12), paragraph1.Selections[0]);
    }

    [Fact(DisplayName = "SelectionArea integration can copy from toolbar")]
    public void CanCopyFromToolbar()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(
            textStyle: MaterialDefaultTextStyle,
            home: new SelectableRegion(
                selectionControls: DraggableSelectionControlsWithToolbar,
                child: new Column(
                    children: [new Text("How are you?"), new Text("Good, and you?"), new Text("Fine, thank you.")]))));
        tester.PumpAndSettle();
        RenderParagraph paragraph3 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Fine, thank you."),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph3, 7), kind: PointerDeviceKind.Touch);
        // at the 'h'
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump(TimeSpan.FromMilliseconds(500));
        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(500));
        Assert.Equal(new TextSelection(BaseOffset: 6, ExtentOffset: 11), paragraph3.Selections[0]);
        Finds.OneWidget(Find.Text("Copy"));

        tester.Tap(Find.Text("Copy"));
        tester.Pump();

        // Selection should be cleared.
        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Good, and you?"),
            matching: Find.ByType<RichText>()));
        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        Assert.True(paragraph3.Selections.Count == 0);
        Assert.True(paragraph2.Selections.Count == 0);
        Assert.True(paragraph1.Selections.Count == 0);

        var clipboardData = (Dictionary<string, object?>)_mockClipboard.ClipboardData!;
        Assert.Equal("thank", clipboardData.GetValueOrDefault("text"));
    }

    [Theory(DisplayName = "SelectionArea integration can use keyboard to granularly extend selection - character")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CanUseKeyboardToGranularlyExtendSelectionCharacter(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Column(
            children: [new Text("How are you?"), new Text("Good, and you?"), new Text("Fine, thank you.")]))));
        // Select from offset 2 of paragraph1 to offset 6 of paragraph1.
        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph1, 2), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.MoveTo(TextOffsetToPosition(paragraph1, 6));
        gesture.Up();
        tester.Pump();

        // Ho[w ar]e you?
        // Good, and you?
        // Fine, thank you.
        Assert.Equal(1, paragraph1.Selections.Count);
        Assert.Equal(2, paragraph1.Selections[0].Start);
        Assert.Equal(6, paragraph1.Selections[0].End);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowRight, shift: true));
        tester.Pump();
        // Ho[w are] you?
        // Good, and you?
        // Fine, thank you.
        Assert.Equal(1, paragraph1.Selections.Count);
        Assert.Equal(2, paragraph1.Selections[0].Start);
        Assert.Equal(7, paragraph1.Selections[0].End);

        for (int i = 0; i < 5; i += 1)
        {
            WidgetsTestUtils.SendKeyCombination(
                tester,
                new SingleActivator(LogicalKeyboardKey.ArrowRight, shift: true));
            tester.Pump();
            Assert.Equal(1, paragraph1.Selections.Count);
            Assert.Equal(2, paragraph1.Selections[0].Start);
            Assert.Equal(8 + i, paragraph1.Selections[0].End);
        }

        for (int i = 0; i < 5; i += 1)
        {
            WidgetsTestUtils.SendKeyCombination(
                tester,
                new SingleActivator(LogicalKeyboardKey.ArrowLeft, shift: true));
            tester.Pump();
            Assert.Equal(1, paragraph1.Selections.Count);
            Assert.Equal(2, paragraph1.Selections[0].Start);
            Assert.Equal(11 - i, paragraph1.Selections[0].End);
        }
    }

    [Theory(DisplayName = "SelectionArea integration can use keyboard to granularly extend selection - word")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CanUseKeyboardToGranularlyExtendSelectionWord(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Column(
            children: [new Text("How are you?"), new Text("Good, and you?"), new Text("Fine, thank you.")]))));
        // Select from offset 2 of paragraph1 to offset 6 of paragraph1.
        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph1, 2), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.MoveTo(TextOffsetToPosition(paragraph1, 6));
        gesture.Up();
        tester.Pump();

        bool alt = default;
        bool control = default;
        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
            {
                alt = false;
                control = true;
                break;
            }
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
            {
                alt = true;
                control = false;
                break;
            }
        }

        // Ho[w ar]e you?
        // Good, and you?
        // Fine, thank you.
        Assert.Equal(1, paragraph1.Selections.Count);
        Assert.Equal(2, paragraph1.Selections[0].Start);
        Assert.Equal(6, paragraph1.Selections[0].End);

        WidgetsTestUtils.SendKeyCombination(
            tester,
            new SingleActivator(LogicalKeyboardKey.ArrowRight, shift: true, alt: alt, control: control));
        tester.Pump();
        // Ho[w are] you?
        // Good, and you?
        // Fine, thank you.
        Assert.Equal(1, paragraph1.Selections.Count);
        Assert.Equal(2, paragraph1.Selections[0].Start);
        Assert.Equal(7, paragraph1.Selections[0].End);

        WidgetsTestUtils.SendKeyCombination(
            tester,
            new SingleActivator(LogicalKeyboardKey.ArrowRight, shift: true, alt: alt, control: control));
        tester.Pump();
        // Ho[w are you]?
        // Good, and you?
        // Fine, thank you.
        Assert.Equal(1, paragraph1.Selections.Count);
        Assert.Equal(2, paragraph1.Selections[0].Start);
        Assert.Equal(11, paragraph1.Selections[0].End);

        WidgetsTestUtils.SendKeyCombination(
            tester,
            new SingleActivator(LogicalKeyboardKey.ArrowRight, shift: true, alt: alt, control: control));
        tester.Pump();
        // Ho[w are you?]
        // Good, and you?
        // Fine, thank you.
        Assert.Equal(1, paragraph1.Selections.Count);
        Assert.Equal(2, paragraph1.Selections[0].Start);
        Assert.Equal(12, paragraph1.Selections[0].End);

        WidgetsTestUtils.SendKeyCombination(
            tester,
            new SingleActivator(LogicalKeyboardKey.ArrowRight, shift: true, alt: alt, control: control));
        tester.Pump();
        // Ho[w are you?
        // Good], and you?
        // Fine, thank you.
        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Good, and you?"),
            matching: Find.ByType<RichText>()));
        Assert.Equal(1, paragraph1.Selections.Count);
        Assert.Equal(2, paragraph1.Selections[0].Start);
        Assert.Equal(12, paragraph1.Selections[0].End);
        Assert.Equal(1, paragraph2.Selections.Count);
        Assert.Equal(0, paragraph2.Selections[0].Start);
        Assert.Equal(4, paragraph2.Selections[0].End);

        WidgetsTestUtils.SendKeyCombination(
            tester,
            new SingleActivator(LogicalKeyboardKey.ArrowLeft, shift: true, alt: alt, control: control));
        tester.Pump();
        // Ho[w are you?
        // ]Good, and you?
        // Fine, thank you.
        Assert.Equal(1, paragraph1.Selections.Count);
        Assert.Equal(2, paragraph1.Selections[0].Start);
        Assert.Equal(12, paragraph1.Selections[0].End);
        Assert.Equal(1, paragraph2.Selections.Count);
        Assert.Equal(0, paragraph2.Selections[0].Start);
        Assert.Equal(0, paragraph2.Selections[0].End);

        WidgetsTestUtils.SendKeyCombination(
            tester,
            new SingleActivator(LogicalKeyboardKey.ArrowLeft, shift: true, alt: alt, control: control));
        tester.Pump();
        // Ho[w are ]you?
        // Good, and you?
        // Fine, thank you.
        Assert.Equal(1, paragraph1.Selections.Count);
        Assert.Equal(2, paragraph1.Selections[0].Start);
        Assert.Equal(8, paragraph1.Selections[0].End);
        Assert.Equal(1, paragraph2.Selections.Count);
        Assert.Equal(0, paragraph2.Selections[0].Start);
        Assert.Equal(0, paragraph2.Selections[0].End);
    }

    [Theory(DisplayName = "SelectionArea integration can use keyboard to granularly extend selection - line")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CanUseKeyboardToGranularlyExtendSelectionLine(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Column(
            children: [new Text("How are you?"), new Text("Good, and you?"), new Text("Fine, thank you.")]))));
        // Select from offset 2 of paragraph1 to offset 6 of paragraph1.
        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph1, 2), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.MoveTo(TextOffsetToPosition(paragraph1, 6));
        gesture.Up();
        tester.Pump();

        bool alt = default;
        bool meta = default;
        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
            {
                meta = false;
                alt = true;
                break;
            }
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
            {
                meta = true;
                alt = false;
                break;
            }
        }

        // Ho[w ar]e you?
        // Good, and you?
        // Fine, thank you.
        Assert.Equal(1, paragraph1.Selections.Count);
        Assert.Equal(2, paragraph1.Selections[0].Start);
        Assert.Equal(6, paragraph1.Selections[0].End);

        WidgetsTestUtils.SendKeyCombination(
            tester,
            new SingleActivator(LogicalKeyboardKey.ArrowRight, shift: true, alt: alt, meta: meta));
        tester.Pump();
        // Ho[w are you?]
        // Good, and you?
        // Fine, thank you.
        Assert.Equal(1, paragraph1.Selections.Count);
        Assert.Equal(2, paragraph1.Selections[0].Start);
        Assert.Equal(12, paragraph1.Selections[0].End);

        WidgetsTestUtils.SendKeyCombination(
            tester,
            new SingleActivator(LogicalKeyboardKey.ArrowRight, shift: true, alt: alt, meta: meta));
        tester.Pump();
        // Ho[w are you?
        // Good, and you?]
        // Fine, thank you.
        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Good, and you?"),
            matching: Find.ByType<RichText>()));
        Assert.Equal(1, paragraph1.Selections.Count);
        Assert.Equal(2, paragraph1.Selections[0].Start);
        Assert.Equal(12, paragraph1.Selections[0].End);
        Assert.Equal(1, paragraph2.Selections.Count);
        Assert.Equal(0, paragraph2.Selections[0].Start);
        Assert.Equal(14, paragraph2.Selections[0].End);

        WidgetsTestUtils.SendKeyCombination(
            tester,
            new SingleActivator(LogicalKeyboardKey.ArrowLeft, shift: true, alt: alt, meta: meta));
        tester.Pump();
        // Ho[w are you?]
        // Good, and you?
        // Fine, thank you.
        Assert.Equal(1, paragraph1.Selections.Count);
        Assert.Equal(2, paragraph1.Selections[0].Start);
        Assert.Equal(12, paragraph1.Selections[0].End);
        Assert.Equal(1, paragraph2.Selections.Count);
        Assert.Equal(0, paragraph2.Selections[0].Start);
        Assert.Equal(0, paragraph2.Selections[0].End);

        WidgetsTestUtils.SendKeyCombination(
            tester,
            new SingleActivator(LogicalKeyboardKey.ArrowLeft, shift: true, alt: alt, meta: meta));
        tester.Pump();
        // [Ho]w are you?
        // Good, and you?
        // Fine, thank you.
        Assert.Equal(1, paragraph1.Selections.Count);
        Assert.Equal(0, paragraph1.Selections[0].Start);
        Assert.Equal(2, paragraph1.Selections[0].End);
    }

    [Theory(DisplayName = "SelectionArea integration should not throw range error when selecting previous paragraph")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void ShouldNotThrowRangeErrorWhenSelectingPreviousParagraph(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Column(
            children: [new Text("How are you?"), new Text("Good, and you?"), new Text("Fine, thank you.")]))));
        // Select from offset 2 of paragraph3 to offset 6 of paragraph3.
        RenderParagraph paragraph3 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Fine, thank you."),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph3, 2), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.MoveTo(TextOffsetToPosition(paragraph3, 6));
        gesture.Up();
        tester.Pump();

        bool alt = default;
        bool meta = default;
        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
            {
                meta = false;
                alt = true;
                break;
            }
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
            {
                meta = true;
                alt = false;
                break;
            }
        }

        // How are you?
        // Good, and you?
        // Fi[ne, ]thank you.
        Assert.Equal(1, paragraph3.Selections.Count);
        Assert.Equal(2, paragraph3.Selections[0].Start);
        Assert.Equal(6, paragraph3.Selections[0].End);

        WidgetsTestUtils.SendKeyCombination(
            tester,
            new SingleActivator(LogicalKeyboardKey.ArrowLeft, shift: true, alt: alt, meta: meta));
        tester.Pump();
        // How are you?
        // Good, and you?
        // [Fine, ]thank you.
        Assert.Equal(1, paragraph3.Selections.Count);
        Assert.Equal(0, paragraph3.Selections[0].Start);
        Assert.Equal(6, paragraph3.Selections[0].End);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowLeft, shift: true));
        tester.Pump();
        // How are you?
        // Good, and you[?
        // Fine, ]thank you.
        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Good, and you?"),
            matching: Find.ByType<RichText>()));
        Assert.Equal(1, paragraph3.Selections.Count);
        Assert.Equal(0, paragraph3.Selections[0].Start);
        Assert.Equal(6, paragraph3.Selections[0].End);
        Assert.Equal(1, paragraph2.Selections.Count);
        Assert.Equal(13, paragraph2.Selections[0].Start);
        Assert.Equal(14, paragraph2.Selections[0].End);
    }

    [Theory(DisplayName = "SelectionArea integration can use keyboard to granularly extend selection - document")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CanUseKeyboardToGranularlyExtendSelectionDocument(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Column(
            children: [new Text("How are you?"), new Text("Good, and you?"), new Text("Fine, thank you.")]))));
        // Select from offset 2 of paragraph1 to offset 6 of paragraph1.
        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph1, 2), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.MoveTo(TextOffsetToPosition(paragraph1, 6));
        gesture.Up();
        tester.Pump();

        bool alt = default;
        bool meta = default;
        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
            {
                meta = false;
                alt = true;
                break;
            }
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
            {
                meta = true;
                alt = false;
                break;
            }
        }

        // Ho[w ar]e you?
        // Good, and you?
        // Fine, thank you.
        Assert.Equal(1, paragraph1.Selections.Count);
        Assert.Equal(2, paragraph1.Selections[0].Start);
        Assert.Equal(6, paragraph1.Selections[0].End);

        WidgetsTestUtils.SendKeyCombination(
            tester,
            new SingleActivator(LogicalKeyboardKey.ArrowDown, shift: true, meta: meta, alt: alt));
        tester.Pump();
        // Ho[w are you?
        // Good, and you?
        // Fine, thank you.]
        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Good, and you?"),
            matching: Find.ByType<RichText>()));
        RenderParagraph paragraph3 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Fine, thank you."),
            matching: Find.ByType<RichText>()));
        Assert.Equal(1, paragraph1.Selections.Count);
        Assert.Equal(2, paragraph1.Selections[0].Start);
        Assert.Equal(12, paragraph1.Selections[0].End);
        Assert.Equal(1, paragraph2.Selections.Count);
        Assert.Equal(0, paragraph2.Selections[0].Start);
        Assert.Equal(14, paragraph2.Selections[0].End);
        Assert.Equal(1, paragraph3.Selections.Count);
        Assert.Equal(0, paragraph3.Selections[0].Start);
        Assert.Equal(16, paragraph3.Selections[0].End);

        WidgetsTestUtils.SendKeyCombination(
            tester,
            new SingleActivator(LogicalKeyboardKey.ArrowUp, shift: true, meta: meta, alt: alt));
        tester.Pump();
        // [Ho]w are you?
        // Good, and you?
        // Fine, thank you.
        Assert.Equal(1, paragraph1.Selections.Count);
        Assert.Equal(0, paragraph1.Selections[0].Start);
        Assert.Equal(2, paragraph1.Selections[0].End);
        Assert.Equal(1, paragraph2.Selections.Count);
        Assert.Equal(0, paragraph2.Selections[0].Start);
        Assert.Equal(0, paragraph2.Selections[0].End);
        Assert.Equal(1, paragraph3.Selections.Count);
        Assert.Equal(0, paragraph3.Selections[0].Start);
        Assert.Equal(0, paragraph3.Selections[0].End);
    }

    [Theory(DisplayName = "SelectionArea integration can use keyboard to directionally extend selection")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CanUseKeyboardToDirectionallyExtendSelection(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Column(
            children: [new Text("How are you?"), new Text("Good, and you?"), new Text("Fine, thank you.")]))));
        // Select from offset 2 of paragraph2 to offset 6 of paragraph2.
        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Good, and you?"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph2, 2), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.MoveTo(TextOffsetToPosition(paragraph2, 6));
        gesture.Up();
        tester.Pump();

        // How are you?
        // Go[od, ]and you?
        // Fine, thank you.
        Assert.Equal(1, paragraph2.Selections.Count);
        Assert.Equal(2, paragraph2.Selections[0].Start);
        Assert.Equal(6, paragraph2.Selections[0].End);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowDown, shift: true));
        tester.Pump();
        // How are you?
        // Go[od, and you?
        // Fine, t]hank you.
        RenderParagraph paragraph3 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Fine, thank you."),
            matching: Find.ByType<RichText>()));
        Assert.Equal(1, paragraph2.Selections.Count);
        Assert.Equal(2, paragraph2.Selections[0].Start);
        Assert.Equal(14, paragraph2.Selections[0].End);
        Assert.Equal(1, paragraph3.Selections.Count);
        Assert.Equal(0, paragraph3.Selections[0].Start);
        Assert.Equal(7, paragraph3.Selections[0].End);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowDown, shift: true));
        tester.Pump();
        // How are you?
        // Go[od, and you?
        // Fine, thank you.]
        Assert.Equal(1, paragraph2.Selections.Count);
        Assert.Equal(2, paragraph2.Selections[0].Start);
        Assert.Equal(14, paragraph2.Selections[0].End);
        Assert.Equal(1, paragraph3.Selections.Count);
        Assert.Equal(0, paragraph3.Selections[0].Start);
        Assert.Equal(16, paragraph3.Selections[0].End);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowUp, shift: true));
        tester.Pump();
        // How are you?
        // Go[od, ]and you?
        // Fine, thank you.
        Assert.Equal(1, paragraph2.Selections.Count);
        Assert.Equal(2, paragraph2.Selections[0].Start);
        Assert.Equal(6, paragraph2.Selections[0].End);
        Assert.Equal(1, paragraph3.Selections.Count);
        Assert.Equal(0, paragraph3.Selections[0].Start);
        Assert.Equal(0, paragraph3.Selections[0].End);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowUp, shift: true));
        tester.Pump();
        // How a[re you?
        // Go]od, and you?
        // Fine, thank you.
        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        Assert.Equal(1, paragraph1.Selections.Count);
        Assert.Equal(5, paragraph1.Selections[0].Start);
        Assert.Equal(12, paragraph1.Selections[0].End);
        Assert.Equal(1, paragraph2.Selections.Count);
        Assert.Equal(0, paragraph2.Selections[0].Start);
        Assert.Equal(2, paragraph2.Selections[0].End);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowUp, shift: true));
        tester.Pump();
        // [How are you?
        // Go]od, and you?
        // Fine, thank you.
        Assert.Equal(1, paragraph1.Selections.Count);
        Assert.Equal(0, paragraph1.Selections[0].Start);
        Assert.Equal(12, paragraph1.Selections[0].End);
        Assert.Equal(1, paragraph2.Selections.Count);
        Assert.Equal(0, paragraph2.Selections[0].Start);
        Assert.Equal(2, paragraph2.Selections[0].End);
    }

    private ValueNotifier<MagnifierInfo> _magnifierInfo = null!;

    private readonly Widget _fakeMagnifier = new Container(key: new UniqueKey());

    [Fact(DisplayName = "SelectionArea integration magnifier Can drag handles to show, unshow, and update magnifier")]
    public void CanDragHandlesToShowUnshowAndUpdateMagnifier()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        const string text = "Monkeys and rabbits in my soup";

        tester.PumpWidget(new TestWidgetsApp(
            textStyle: MaterialDefaultTextStyle,
            home: new SelectableRegion(
                magnifierConfiguration: new TextMagnifierConfiguration(magnifierBuilder: (_, controller,
                    localMagnifierInfo) =>
                {
                    _magnifierInfo = localMagnifierInfo;
                    return _fakeMagnifier;
                }),
                selectionControls: DraggableSelectionControls,
                child: new Text(text))));
        tester.PumpAndSettle();

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text(text),
            matching: Find.ByType<RichText>()));

        // Show the selection handles.
        TestGesture activateSelectionGesture = tester.StartGesture(
            TextOffsetToPosition(paragraph, (int)(text.Length / 2)),
            kind: PointerDeviceKind.Touch);
        tester.AddTearDown(() => activateSelectionGesture.RemovePointer());
        tester.Pump(TimeSpan.FromMilliseconds(500));
        activateSelectionGesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(500));

        // Drag the handle around so that the magnifier shows.
        TextBox selectionBox = paragraph.GetBoxesForSelection(paragraph.Selections[0])[0];
        Offset leftHandlePos = Globalize(selectionBox.ToRect().BottomLeft, paragraph);
        TestGesture gesture = tester.StartGesture(leftHandlePos, kind: PointerDeviceKind.Touch);
        gesture.MoveTo(TextOffsetToPosition(paragraph, text.Length - 2));
        tester.Pump();

        // Expect the magnifier to show and then store it's position.
        Finds.OneWidget(Find.ByKey(_fakeMagnifier.Key!));
        Offset firstDragGesturePosition = _magnifierInfo.Value.GlobalGesturePosition;

        gesture.MoveTo(TextOffsetToPosition(paragraph, text.Length));
        tester.Pump();

        // Expect the position the magnifier gets to have moved.
        Assert.NotEqual(_magnifierInfo.Value.GlobalGesturePosition, firstDragGesturePosition);

        // Lift the pointer and expect the magnifier to disappear.
        gesture.Up();
        tester.Pump();

        Finds.Nothing(Find.ByKey(_fakeMagnifier.Key!));
    }

    [Theory(DisplayName = "toolbar is hidden on Android and iOS when orientation changes")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.Android)]
    public void ToolbarIsHiddenOnAndroidAndIOSWhenOrientationChanges(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.AddTearDown(() => tester.View.Reset());

        tester.PumpWidget(new TestWidgetsApp(
            textStyle: MaterialDefaultTextStyle,
            home: new SelectableRegion(
                selectionControls: DraggableSelectionControlsWithToolbar,
                child: new Text("How are you?"))));
        tester.PumpAndSettle();

        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph1, 6), kind: PointerDeviceKind.Touch);
        // at the 'r'
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump(TimeSpan.FromMilliseconds(500));
        // `are` is selected.
        Assert.Equal(new TextSelection(BaseOffset: 4, ExtentOffset: 7), paragraph1.Selections[0]);
        tester.PumpAndSettle();

        gesture.Up();
        tester.PumpAndSettle();
        // Text selection toolbar has appeared.
        Finds.OneWidget(Find.Text("Copy"));

        // Hide the toolbar by changing orientation.
        tester.View.PhysicalSize = new Size(1800.0, 2400.0);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Copy"));

        // Handles should be hidden as well on Android
        Finds.NWidgets(
            Find.Descendant(of: Find.ByType<CompositedTransformFollower>(), matching: Find.ByType<Padding>()),
            PlatformDefaults.TargetPlatform == TargetPlatform.Android ? 0 : 2);
    }

    [Fact(DisplayName = "can hide context menu with DismissIntent")]
    public void CanHideContextMenuWithDismissIntent()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var toolbarKey = new UniqueKey();
        tester.PumpWidget(new TestWidgetsApp(home: new SelectableRegion(
            selectionControls: TestTextSelectionHandleControls.Instance,
            contextMenuBuilder: (context, selectableRegionState) => SizedBox.Shrink(key: toolbarKey),
            child: new Text("How are you?"))));
        tester.PumpAndSettle();

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph, 6), kind: PointerDeviceKind.Touch);
        // at the 'r'
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump(TimeSpan.FromMilliseconds(500));
        // `are` is selected.
        Assert.Equal(new TextSelection(BaseOffset: 4, ExtentOffset: 7), paragraph.Selections[0]);
        tester.PumpAndSettle();

        gesture.Up();
        tester.PumpAndSettle();
        // Context menu has appeared.
        Finds.OneWidget(Find.ByKey(toolbarKey));

        // Hide the context menu using the DismissIntent.
        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.Pump();
        Finds.Nothing(Find.ByKey(toolbarKey));
    }

    [Theory(DisplayName = "Ensure SelectableRegion does not affect the layout of its children")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void EnsureSelectableRegionDoesNotAffectTheLayoutOfItsChildren(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            crossAxisAlignment: CrossAxisAlignment.Stretch,
            children:
            [
                new SelectableRegion(
                    contextMenuBuilder: EmptyContextMenu,
                    selectionControls: EmptyTextSelectionControls.Instance,
                    child: new Text("row 1")),
                new Text("row 2"),
            ])));
        tester.PumpAndSettle();
        double xOffset1 = tester.GetTopLeft(Find.Text("row 1")).Dx;
        double xOffset2 = tester.GetTopLeft(Find.Text("row 2")).Dx;
        Size size1 = tester.GetSize(Find.Text("row 1"));
        Size size2 = tester.GetSize(Find.Text("row 2"));
        Assert.Equal(xOffset2, xOffset1);
        Assert.Equal(size2, size1);
    }

    [Theory(DisplayName = "SelectableRegion preserves constraints from parent rather than loosening them")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void SelectableRegionPreservesConstraintsFromParentRatherThanLooseningThem(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new ConstrainedBox(
            constraints: new BoxConstraints(MinWidth: 300.0, MinHeight: 400.0),
            child: new SelectableRegion(
                contextMenuBuilder: EmptyContextMenu,
                selectionControls: EmptyTextSelectionControls.Instance,
                child: new Container(
                    key: new ValueKey<string>("container"),
                    constraints: new BoxConstraints(MaxWidth: 200.0, MaxHeight: 200.0),
                    child: new Column(
                        crossAxisAlignment: CrossAxisAlignment.Stretch,
                        children: [new Text("Row 1")])))))));
        tester.PumpAndSettle();

        // Because min constraints win, the container size should be forced to 300x400.
        Size containerSize = tester.GetSize(Find.ByKey(new ValueKey<string>("container")));
        Assert.Equal(300.0, containerSize.Width);
        Assert.Equal(400.0, containerSize.Height);
    }

    [Theory(DisplayName = "the selection behavior when clicking `Copy` item in mobile platforms")]
    [MemberData(nameof(TargetPlatformVariant.MobileData), MemberType = typeof(TargetPlatformVariant))]
    public void TheSelectionBehaviorWhenClickingCopyItemInMobilePlatforms(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        IReadOnlyList<ContextMenuButtonItem> buttonItems = [];

        tester.PumpWidget(new TestWidgetsApp(home: new SelectableRegion(
            selectionControls: TestTextSelectionHandleControls.Instance,
            contextMenuBuilder: (context, selectableRegionState) =>
            {
                buttonItems = selectableRegionState.ContextMenuButtonItems;
                return SizedBox.Shrink();
            },
            child: new Text("How are you?"))));
        tester.PumpAndSettle();

        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        tester.LongPressAt(TextOffsetToPosition(paragraph1, 6));
        // at the 'r'
        tester.Pump(GestureConstants.LongPressTimeout);
        // `are` is selected.
        Assert.Equal(new TextSelection(BaseOffset: 4, ExtentOffset: 7), paragraph1.Selections[0]);

        // Press `Copy` item.
        Assert.Equal(ContextMenuButtonType.Copy, buttonItems[0].Type);
        buttonItems[0].OnPressed?.Invoke();

        SelectableRegionState regionState = tester.State<SelectableRegionState>(Find.ByType<SelectableRegion>());

        // In Android copy should clear the selection.
        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            {
                Assert.Null(regionState.SelectionOverlay);
                Assert.Null(regionState.SelectionOverlay?.StartHandleLayerLink);
                Assert.Null(regionState.SelectionOverlay?.EndHandleLayerLink);
                break;
            }
            case TargetPlatform.IOS:
            {
                Assert.NotNull(regionState.SelectionOverlay);
                Assert.NotNull(regionState.SelectionOverlay?.StartHandleLayerLink);
                Assert.NotNull(regionState.SelectionOverlay?.EndHandleLayerLink);
                break;
            }
            case TargetPlatform.Linux:
            case TargetPlatform.MacOS:
            case TargetPlatform.Windows:
            {
                // Test doesn't run these platforms.
                break;
            }
        }
    }

    [Theory(DisplayName = "the handles do not disappear when clicking `Select all` item in mobile platforms")]
    [MemberData(nameof(TargetPlatformVariant.MobileData), MemberType = typeof(TargetPlatformVariant))]
    public void TheHandlesDoNotDisappearWhenClickingSelectAllItemInMobilePlatforms(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        IReadOnlyList<ContextMenuButtonItem> buttonItems = [];

        tester.PumpWidget(new TestWidgetsApp(home: new SelectableRegion(
            selectionControls: TestTextSelectionHandleControls.Instance,
            contextMenuBuilder: (context, selectableRegionState) =>
            {
                buttonItems = selectableRegionState.ContextMenuButtonItems;
                return SizedBox.Shrink();
            },
            child: new Text("How are you?"))));
        tester.PumpAndSettle();

        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        tester.LongPressAt(TextOffsetToPosition(paragraph1, 6));
        // at the 'r'
        tester.Pump(GestureConstants.LongPressTimeout);
        // `are` is selected.
        Assert.Equal(new TextSelection(BaseOffset: 4, ExtentOffset: 7), paragraph1.Selections[0]);

        ContextMenuButtonItem selectAllButton = null!;
        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Android:
            {
                // On Android, the select all button is after the share button.
                Assert.Equal(ContextMenuButtonType.SelectAll, buttonItems[2].Type);
                selectAllButton = buttonItems[2];
                break;
            }
            case TargetPlatform.IOS:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.MacOS:
            case TargetPlatform.Windows:
            {
                Assert.Equal(ContextMenuButtonType.SelectAll, buttonItems[1].Type);
                selectAllButton = buttonItems[1];
                break;
            }
        }

        // Press `Select All` item.
        selectAllButton.OnPressed?.Invoke();

        SelectableRegionState regionState = tester.State<SelectableRegionState>(Find.ByType<SelectableRegion>());

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Android:
            case TargetPlatform.IOS:
            case TargetPlatform.Fuchsia:
            {
                Assert.NotNull(regionState.SelectionOverlay);
                Assert.NotNull(regionState.SelectionOverlay?.StartHandleLayerLink);
                Assert.NotNull(regionState.SelectionOverlay?.EndHandleLayerLink);
                break;
            }
            case TargetPlatform.Linux:
            case TargetPlatform.MacOS:
            case TargetPlatform.Windows:
            {
                // Test doesn't run these platforms.
                break;
            }
        }
    }

    [Fact(DisplayName = "Selection behavior when clicking the `Share` button on Android")]
    public void SelectionBehaviorWhenClickingTheShareButtonOnAndroid()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        IReadOnlyList<ContextMenuButtonItem> buttonItems = [];

        tester.PumpWidget(new TestWidgetsApp(home: new SelectableRegion(
            selectionControls: TestTextSelectionHandleControls.Instance,
            contextMenuBuilder: (context, selectableRegionState) =>
            {
                buttonItems = selectableRegionState.ContextMenuButtonItems;
                return SizedBox.Shrink();
            },
            child: new Text("How are you?"))));
        tester.PumpAndSettle();

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        tester.LongPressAt(TextOffsetToPosition(paragraph, 6));
        // at the 'r'
        tester.Pump(GestureConstants.LongPressTimeout);

        // `are` is selected.
        Assert.Equal(new TextSelection(BaseOffset: 4, ExtentOffset: 7), paragraph.Selections[0]);

        string? lastShare = null;
        SystemChannels.Platform.SetMockMethodCallHandler((MethodCall methodCall) =>
        {
            if (methodCall.Method == "Share.invoke")
            {
                Assert.IsAssignableFrom<string>(methodCall.Arguments);
                lastShare = (string)methodCall.Arguments!;
            }
            return null;
        });
        tester.AddTearDown(() => SystemChannels.Platform.SetMockMethodCallHandler(null));

        SelectableRegionState regionState = tester.State<SelectableRegionState>(Find.ByType<SelectableRegion>());

        // Press the `Share` button.
        Assert.Equal(ContextMenuButtonType.Share, buttonItems[1].Type);
        buttonItems[1].OnPressed?.Invoke();
        Assert.Equal("are", lastShare);
        // On Android, share should clear the selection.
        Assert.Null(regionState.SelectionOverlay);
        Assert.Null(regionState.SelectionOverlay?.StartHandleLayerLink);
        Assert.Null(regionState.SelectionOverlay?.EndHandleLayerLink);
    }

    [Theory(DisplayName = "builds the correct button items")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void BuildsTheCorrectButtonItems(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        IReadOnlyList<ContextMenuButtonItem> buttonItems = [];
        var toolbarKey = new UniqueKey();

        tester.PumpWidget(new TestWidgetsApp(home: new SelectableRegion(
            selectionControls: TestTextSelectionHandleControls.Instance,
            contextMenuBuilder: (context, selectableRegionState) =>
            {
                buttonItems = selectableRegionState.ContextMenuButtonItems;
                return SizedBox.Shrink(key: toolbarKey);
            },
            child: new Text("How are you?"))));
        tester.PumpAndSettle();

        Finds.Nothing(Find.ByKey(toolbarKey));

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph, 6), kind: PointerDeviceKind.Touch);
        // at the 'r'
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump(TimeSpan.FromMilliseconds(500));
        // `are` is selected.
        Assert.Equal(new TextSelection(BaseOffset: 4, ExtentOffset: 7), paragraph.Selections[0]);

        gesture.Up();
        tester.PumpAndSettle();

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Android:
            {
                // On Android, the share button is before the select all button.
                Assert.Equal(3, buttonItems.Count);
                Assert.Equal(ContextMenuButtonType.Copy, buttonItems[0].Type);
                Assert.Equal(ContextMenuButtonType.Share, buttonItems[1].Type);
                Assert.Equal(ContextMenuButtonType.SelectAll, buttonItems[2].Type);
                break;
            }
            case TargetPlatform.IOS:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.MacOS:
            case TargetPlatform.Windows:
            {
                Assert.Equal(2, buttonItems.Count);
                Assert.Equal(ContextMenuButtonType.Copy, buttonItems[0].Type);
                Assert.Equal(ContextMenuButtonType.SelectAll, buttonItems[1].Type);
                break;
            }
        }
    }

    [Fact(DisplayName = "can clear selection through SelectableRegionState")]
    public void CanClearSelectionThroughSelectableRegionState()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new Column(
            children: [new Text("How are you?"), new Text("Good, and you?"), new Text("Fine, thank you.")]))));

        SelectableRegionState state = tester.State<SelectableRegionState>(Find.ByType<SelectableRegion>());
        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph1, 2), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.Up();
        tester.Pump();

        gesture.Down(TextOffsetToPosition(paragraph1, 2));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 3), paragraph1.Selections[0]);

        gesture.MoveTo(TextOffsetToPosition(paragraph1, 4));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), paragraph1.Selections[0]);

        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Good, and you?"),
            matching: Find.ByType<RichText>()));
        gesture.MoveTo(TextOffsetToPosition(paragraph2, 5));
        // Should select the rest of paragraph 1.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 12), paragraph1.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 6), paragraph2.Selections[0]);

        RenderParagraph paragraph3 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Fine, thank you."),
            matching: Find.ByType<RichText>()));
        gesture.MoveTo(TextOffsetToPosition(paragraph3, 6));
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 12), paragraph1.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 14), paragraph2.Selections[0]);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 11), paragraph3.Selections[0]);
        gesture.Up();
        tester.PumpAndSettle();

        // Clear selection programmatically.
        state.ClearSelection();
        Assert.Empty(paragraph1.Selections);
        Assert.Empty(paragraph2.Selections);
        Assert.Empty(paragraph3.Selections);
    }

    [Theory(DisplayName = "Text processing actions are added to the toolbar")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void TextProcessingActionsAreAddedToTheToolbar(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        using var mockProcessTextHandler = new MockProcessTextHandler();

        HashSet<string?> buttonLabels = [];

        tester.PumpWidget(new TestWidgetsApp(home: new SelectableRegion(
            selectionControls: TestTextSelectionHandleControls.Instance,
            contextMenuBuilder: (context, selectableRegionState) =>
            {
                buttonLabels =
                    selectableRegionState.ContextMenuButtonItems.Select(buttonItem => buttonItem.Label).ToHashSet();
                return SizedBox.Shrink();
            },
            child: new Text("How are you?"))));
        tester.PumpAndSettle();

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph, 6), kind: PointerDeviceKind.Touch);
        // at the 'r'
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump(TimeSpan.FromMilliseconds(500));
        // `are` is selected.
        Assert.Equal(new TextSelection(BaseOffset: 4, ExtentOffset: 7), paragraph.Selections[0]);

        gesture.Up();
        tester.PumpAndSettle();

        // The text processing actions are available on Android only.
        bool areTextActionsSupported = PlatformDefaults.TargetPlatform == TargetPlatform.Android;
        Assert.Equal(areTextActionsSupported, buttonLabels.Contains(MockProcessTextHandler.FakeAction1Label));
        Assert.Equal(areTextActionsSupported, buttonLabels.Contains(MockProcessTextHandler.FakeAction2Label));
    }

    [Fact(DisplayName = "onSelectionChanged SelectedContentRange is accurate")]
    public void OnSelectionChangedSelectedContentRangeIsAccurate()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        List<string> dataModel = ["How are you?", "Good, and you?", "Fine, thank you."];
        var selectionNotifier = new SelectionListenerNotifier();
        SelectedContentRange? selectedRange = null;
        tester.AddTearDown(() => selectionNotifier.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(child: new SelectionListener(
            selectionNotifier: selectionNotifier,
            child: new Column(children: [new Text(dataModel[0]), new Text(dataModel[1]), new Text(dataModel[2])])))));

        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Good, and you?"),
            matching: Find.ByType<RichText>()));
        RenderParagraph paragraph3 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Fine, thank you."),
            matching: Find.ByType<RichText>()));
        TestGesture mouseGesture = tester.StartGesture(
            TextOffsetToPosition(paragraph1, 4),
            kind: PointerDeviceKind.Mouse);

        tester.AddTearDown(() => mouseGesture.RemovePointer());
        tester.Pump();

        // Selection on paragraph1.
        mouseGesture.MoveTo(TextOffsetToPosition(paragraph1, 7));
        tester.PumpAndSettle();
        Assert.Equal(SelectionStatus.Uncollapsed, selectionNotifier.Selection.Status);
        selectedRange = selectionNotifier.Selection.Range;
        Assert.NotNull(selectedRange);
        Assert.Equal(4, selectedRange!.StartOffset);
        Assert.Equal(7, selectedRange.EndOffset);

        // Selection on paragraph1.
        mouseGesture.MoveTo(TextOffsetToPosition(paragraph1, 10));
        tester.PumpAndSettle();
        Assert.Equal(SelectionStatus.Uncollapsed, selectionNotifier.Selection.Status);
        selectedRange = selectionNotifier.Selection.Range;
        Assert.NotNull(selectedRange);
        Assert.Equal(4, selectedRange!.StartOffset);
        Assert.Equal(10, selectedRange.EndOffset);

        // Selection on paragraph1 and paragraph2.
        mouseGesture.MoveTo(TextOffsetToPosition(paragraph2, 10));
        tester.PumpAndSettle();
        Assert.Equal(SelectionStatus.Uncollapsed, selectionNotifier.Selection.Status);
        selectedRange = selectionNotifier.Selection.Range;
        Assert.NotNull(selectedRange);
        Assert.Equal(4, selectedRange!.StartOffset);
        Assert.Equal(22, selectedRange.EndOffset);

        // Selection on paragraph1, paragraph2, and paragraph3.
        mouseGesture.MoveTo(TextOffsetToPosition(paragraph3, 10));
        tester.PumpAndSettle();
        Assert.Equal(SelectionStatus.Uncollapsed, selectionNotifier.Selection.Status);
        selectedRange = selectionNotifier.Selection.Range;
        Assert.NotNull(selectedRange);
        Assert.Equal(4, selectedRange!.StartOffset);
        Assert.Equal(36, selectedRange.EndOffset);
        mouseGesture.Up();
        tester.Pump();
        Assert.Equal(SelectionStatus.Uncollapsed, selectionNotifier.Selection.Status);
        selectedRange = selectionNotifier.Selection.Range;
        Assert.NotNull(selectedRange);
        Assert.Equal(4, selectedRange!.StartOffset);
        Assert.Equal(36, selectedRange.EndOffset);

        // Collapsed selection.
        mouseGesture.Down(TextOffsetToPosition(paragraph1, 3));
        tester.Pump();
        mouseGesture.Up();
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        Assert.Equal(SelectionStatus.Collapsed, selectionNotifier.Selection.Status);
        selectedRange = selectionNotifier.Selection.Range;
        Assert.NotNull(selectedRange);
        Assert.Equal(3, selectedRange!.StartOffset);
        Assert.Equal(3, selectedRange.EndOffset);

        // Backwards selection.
        mouseGesture.Down(TextOffsetToPosition(paragraph3, 4));
        tester.Pump();
        mouseGesture.MoveTo(TextOffsetToPosition(paragraph1, 0));
        tester.PumpAndSettle();
        Assert.Equal(SelectionStatus.Uncollapsed, selectionNotifier.Selection.Status);
        selectedRange = selectionNotifier.Selection.Range;
        Assert.NotNull(selectedRange);
        Assert.Equal(30, selectedRange!.StartOffset);
        Assert.Equal(0, selectedRange.EndOffset);
        mouseGesture.Up();
        tester.Pump();
        Assert.Equal(SelectionStatus.Uncollapsed, selectionNotifier.Selection.Status);
        selectedRange = selectionNotifier.Selection.Range;
        Assert.NotNull(selectedRange);
        Assert.Equal(30, selectedRange!.StartOffset);
        Assert.Equal(0, selectedRange.EndOffset);

        // Collapsed selection.
        mouseGesture.Down(TextOffsetToPosition(paragraph1, 0));
        tester.PumpAndSettle();
        mouseGesture.Up();
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        Assert.Equal(SelectionStatus.Collapsed, selectionNotifier.Selection.Status);
        selectedRange = selectionNotifier.Selection.Range;
        Assert.NotNull(selectedRange);
        Assert.Equal(0, selectedRange!.StartOffset);
        Assert.Equal(0, selectedRange.EndOffset);
    }

    [Fact(DisplayName = "onSelectionChange is called when the selection changes through gestures")]
    public void OnSelectionChangeIsCalledWhenTheSelectionChangesThroughGestures()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        SelectedContent? content = null;

        tester.PumpWidget(new TestWidgetsApp(
            textStyle: MaterialDefaultTextStyle,
            home: new SelectableRegion(
                onSelectionChanged: selectedContent => content = selectedContent,
                selectionControls: DraggableSelectionControls,
                child: new Center(child: new Text("How are you")))));

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you"),
            matching: Find.ByType<RichText>()));
        TestGesture mouseGesture = tester.StartGesture(
            TextOffsetToPosition(paragraph, 4),
            kind: PointerDeviceKind.Mouse);
        TestGesture touchGesture = tester.CreateGesture();

        Assert.Null(content);
        tester.AddTearDown(() => mouseGesture.RemovePointer());
        tester.AddTearDown(() => touchGesture.RemovePointer());
        tester.Pump();

        // Called on drag.
        mouseGesture.MoveTo(TextOffsetToPosition(paragraph, 7));
        tester.PumpAndSettle();
        Assert.NotNull(content);
        Assert.Equal("are", content!.PlainText);

        // Updates on drag.
        mouseGesture.MoveTo(TextOffsetToPosition(paragraph, 10));
        tester.PumpAndSettle();
        Assert.NotNull(content);
        Assert.Equal("are yo", content!.PlainText);

        // Called on drag end.
        mouseGesture.Up();
        tester.Pump();
        Assert.NotNull(content);
        Assert.Equal("are yo", content!.PlainText);

        // Backwards selection.
        mouseGesture.Down(TextOffsetToPosition(paragraph, 3));
        tester.Pump();
        mouseGesture.Up();
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        Assert.NotNull(content);
        Assert.Equal("", content!.PlainText);

        mouseGesture.Down(TextOffsetToPosition(paragraph, 3));
        tester.Pump();

        mouseGesture.MoveTo(TextOffsetToPosition(paragraph, 0));
        tester.PumpAndSettle();
        Assert.NotNull(content);
        Assert.Equal("How", content!.PlainText);

        mouseGesture.Up();
        tester.Pump();
        Assert.NotNull(content);
        Assert.Equal("How", content!.PlainText);

        // Called on double tap.
        mouseGesture.Down(TextOffsetToPosition(paragraph, 6));
        tester.Pump();
        mouseGesture.Up();
        tester.Pump();
        mouseGesture.Down(TextOffsetToPosition(paragraph, 6));
        tester.PumpAndSettle();
        Assert.NotNull(content);
        Assert.Equal("are", content!.PlainText);
        mouseGesture.Up();
        tester.PumpAndSettle();

        // Called on tap.
        mouseGesture.Down(TextOffsetToPosition(paragraph, 0));
        tester.PumpAndSettle();
        mouseGesture.Up();
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        Assert.NotNull(content);
        Assert.Equal("", content!.PlainText);

        // With touch gestures.
        // Called on long press start.
        touchGesture.Down(TextOffsetToPosition(paragraph, 0));
        tester.PumpAndSettle(GestureConstants.LongPressTimeout);
        Assert.NotNull(content);
        Assert.Equal("How", content!.PlainText);

        // Called on long press update.
        touchGesture.MoveTo(TextOffsetToPosition(paragraph, 5));
        tester.PumpAndSettle();
        Assert.NotNull(content);
        Assert.Equal("How are", content!.PlainText);

        // Called on long press end.
        touchGesture.Up();
        tester.PumpAndSettle();
        Assert.NotNull(content);
        Assert.Equal("How are", content!.PlainText);

        // Long press to select 'you'.
        touchGesture.Down(TextOffsetToPosition(paragraph, 9));
        tester.PumpAndSettle(GestureConstants.LongPressTimeout);
        Assert.NotNull(content);
        Assert.Equal("you", content!.PlainText);
        touchGesture.Up();
        tester.PumpAndSettle();

        // Called while moving selection handles.
        IReadOnlyList<TextBox> boxes = paragraph.GetBoxesForSelection(paragraph.Selections[0]);
        Assert.Equal(1, boxes.Count);
        Offset startHandlePos = Globalize(boxes[0].ToRect().BottomLeft, paragraph);
        Offset endHandlePos = Globalize(boxes[0].ToRect().BottomRight, paragraph);
        var startPos = new Offset(TextOffsetToPosition(paragraph, 4).Dx, startHandlePos.Dy);
        var endPos = new Offset(TextOffsetToPosition(paragraph, 6).Dx, endHandlePos.Dy);

        // Start handle.
        touchGesture.Down(startHandlePos);
        touchGesture.MoveTo(startPos);
        tester.PumpAndSettle();
        Assert.NotNull(content);
        Assert.Equal("are you", content!.PlainText);
        touchGesture.Up();
        tester.PumpAndSettle();

        // End handle.
        touchGesture.Down(endHandlePos);
        touchGesture.MoveTo(endPos);
        tester.PumpAndSettle();
        Assert.NotNull(content);
        Assert.Equal("ar", content!.PlainText);
        touchGesture.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "onSelectionChange is called when the selection changes through keyboard actions")]
    public void OnSelectionChangeIsCalledWhenTheSelectionChangesThroughKeyboardActions()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        SelectedContent? content = null;

        tester.PumpWidget(new TestWidgetsApp(home: BuildSelectableRegion(
            onSelectionChanged: selectedContent => content = selectedContent,
            child: new Column(
                children: [new Text("How are you?"), new Text("Good, and you?"), new Text("Fine, thank you.")]))));

        Assert.Null(content);
        tester.Pump();

        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Good, and you?"),
            matching: Find.ByType<RichText>()));
        RenderParagraph paragraph3 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Fine, thank you."),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph1, 2), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.MoveTo(TextOffsetToPosition(paragraph1, 6));
        gesture.Up();
        tester.Pump();

        Assert.Equal(1, paragraph1.Selections.Count);
        Assert.Equal(2, paragraph1.Selections[0].Start);
        Assert.Equal(6, paragraph1.Selections[0].End);
        Assert.NotNull(content);
        Assert.Equal("w ar", content!.PlainText);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowRight, shift: true));
        tester.Pump();
        Assert.Equal(1, paragraph1.Selections.Count);
        Assert.Equal(2, paragraph1.Selections[0].Start);
        Assert.Equal(7, paragraph1.Selections[0].End);
        Assert.NotNull(content);
        Assert.Equal("w are", content!.PlainText);

        for (int i = 0; i < 5; i += 1)
        {
            WidgetsTestUtils.SendKeyCombination(
                tester,
                new SingleActivator(LogicalKeyboardKey.ArrowRight, shift: true));
            tester.Pump();
            Assert.Equal(1, paragraph1.Selections.Count);
            Assert.Equal(2, paragraph1.Selections[0].Start);
            Assert.Equal(8 + i, paragraph1.Selections[0].End);
            Assert.NotNull(content);
        }
        Assert.NotNull(content);
        Assert.Equal("w are you?", content!.PlainText);

        for (int i = 0; i < 5; i += 1)
        {
            WidgetsTestUtils.SendKeyCombination(
                tester,
                new SingleActivator(LogicalKeyboardKey.ArrowLeft, shift: true));
            tester.Pump();
            Assert.Equal(1, paragraph1.Selections.Count);
            Assert.Equal(2, paragraph1.Selections[0].Start);
            Assert.Equal(11 - i, paragraph1.Selections[0].End);
            Assert.NotNull(content);
        }
        Assert.NotNull(content);
        Assert.Equal("w are", content!.PlainText);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowDown, shift: true));
        tester.Pump();
        Assert.Equal(1, paragraph1.Selections.Count);
        Assert.Equal(2, paragraph1.Selections[0].Start);
        Assert.Equal(12, paragraph1.Selections[0].End);
        Assert.Equal(1, paragraph2.Selections.Count);
        Assert.Equal(0, paragraph2.Selections[0].Start);
        Assert.Equal(8, paragraph2.Selections[0].End);
        Assert.NotNull(content);
        Assert.Equal("w are you?Good, an", content!.PlainText);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowDown, shift: true));
        tester.Pump();
        Assert.Equal(1, paragraph1.Selections.Count);
        Assert.Equal(2, paragraph1.Selections[0].Start);
        Assert.Equal(12, paragraph1.Selections[0].End);
        Assert.Equal(1, paragraph2.Selections.Count);
        Assert.Equal(0, paragraph2.Selections[0].Start);
        Assert.Equal(14, paragraph2.Selections[0].End);
        Assert.Equal(1, paragraph3.Selections.Count);
        Assert.Equal(0, paragraph3.Selections[0].Start);
        Assert.Equal(9, paragraph3.Selections[0].End);
        Assert.NotNull(content);
        Assert.Equal("w are you?Good, and you?Fine, tha", content!.PlainText);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowDown, shift: true));
        tester.Pump();
        Assert.Equal(1, paragraph1.Selections.Count);
        Assert.Equal(2, paragraph1.Selections[0].Start);
        Assert.Equal(12, paragraph1.Selections[0].End);
        Assert.Equal(1, paragraph2.Selections.Count);
        Assert.Equal(0, paragraph2.Selections[0].Start);
        Assert.Equal(14, paragraph2.Selections[0].End);
        Assert.Equal(1, paragraph3.Selections.Count);
        Assert.Equal(0, paragraph3.Selections[0].Start);
        Assert.Equal(16, paragraph3.Selections[0].End);
        Assert.NotNull(content);
        Assert.Equal("w are you?Good, and you?Fine, thank you.", content!.PlainText);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowUp, shift: true));
        tester.Pump();
        Assert.Equal(1, paragraph1.Selections.Count);
        Assert.Equal(2, paragraph1.Selections[0].Start);
        Assert.Equal(12, paragraph1.Selections[0].End);
        Assert.Equal(1, paragraph2.Selections.Count);
        Assert.Equal(0, paragraph2.Selections[0].Start);
        Assert.Equal(8, paragraph2.Selections[0].End);
        Assert.Equal(1, paragraph3.Selections.Count);
        Assert.NotNull(content);
        Assert.Equal("w are you?Good, an", content!.PlainText);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowUp, shift: true));
        tester.Pump();
        Assert.Equal(1, paragraph1.Selections.Count);
        Assert.Equal(2, paragraph1.Selections[0].Start);
        Assert.Equal(7, paragraph1.Selections[0].End);
        Assert.Equal(1, paragraph2.Selections.Count);
        Assert.Equal(1, paragraph3.Selections.Count);
        Assert.NotNull(content);
        Assert.Equal("w are", content!.PlainText);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowUp, shift: true));
        tester.Pump();
        Assert.Equal(1, paragraph1.Selections.Count);
        Assert.Equal(0, paragraph1.Selections[0].Start);
        Assert.Equal(2, paragraph1.Selections[0].End);
        Assert.Equal(1, paragraph2.Selections.Count);
        Assert.Equal(1, paragraph3.Selections.Count);
        Assert.NotNull(content);
        Assert.Equal("Ho", content!.PlainText);
    }

    private void BrowserContextMenuSetUp()
    {
        SystemChannels.ContextMenu.SetMockMethodCallHandler((MethodCall call) =>
        {
            // Just complete successfully, so that BrowserContextMenu thinks that
            // the engine successfully received its call.
            return null;
        });
        BrowserContextMenu.DisableContextMenu().Await();
    }

    private void BrowserContextMenuTearDown()
    {
        BrowserContextMenu.EnableContextMenu().Await();
        SystemChannels.ContextMenu.SetMockMethodCallHandler(null);
    }

    [DebugOnlyFact(DisplayName = "SelectableRegion applies correct mouse cursors in its empty region")]
    public void SelectableRegionAppliesCorrectMouseCursorsInItsEmptyRegion()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var innerRegion = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new TestWidgetsApp(home: new MouseRegion(
            cursor: SystemMouseCursors.Grab,
            child: new Center(child: new Container(
                decoration: new BoxDecoration(Border: Border.All()),
                child: new SelectableRegion(
                    contextMenuBuilder: EmptyContextMenu,
                    selectionControls: EmptyTextSelectionControls.Instance,
                    child: new Padding(
                        insets: EdgeInsets.All(40.0),
                        child: new MouseRegion(
                            key: innerRegion,
                            cursor: SystemMouseCursors.Forbidden,
                            onHover: _ => { },
                            child: new Container(color: new Color(0xFFAA9933), width: 200.0, height: 50.0)))))))));

        tester.Pump();

        var region1 = new Offset(10.0, 10.0);
        Offset region2 = tester.GetTopLeft(Find.ByKey(innerRegion)) - new Offset(3.0, 3.0);
        Offset region3 = tester.GetCenter(Find.ByKey(innerRegion));

        TestGesture gesture = tester.StartGesture(region1, kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        Assert.Equal(
            SystemMouseCursors.Grab, RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Device));

        gesture.MoveTo(region2);
        Assert.Equal(
            SystemMouseCursors.Grab, RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Device));

        gesture.MoveTo(region3);
        Assert.Equal(SystemMouseCursors.Forbidden, RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(
            gesture.Device));

        gesture.MoveTo(region2);
        Assert.Equal(
            SystemMouseCursors.Grab, RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Device));
    }

    [Fact(DisplayName = "selects all text including trailing newline using mouse drag")]
    public void SelectsAllTextIncludingTrailingNewlineUsingMouseDrag()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/154253.
        const string text = "Hello world\n";
        tester.PumpWidget(new TestWidgetsApp(home: new SelectableRegion(
            contextMenuBuilder: EmptyContextMenu,
            selectionControls: EmptyTextSelectionControls.Instance,
            child: new Text(text, style: new TextStyle(Height: 1.4)))));
        tester.PumpAndSettle();
        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text(text),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(tester.GetTopLeft(Find.Text(text)), kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.MoveTo(tester.GetBottomRight(Find.Text(text)));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.NotEmpty(paragraph.Selections);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 12), paragraph.Selections[0]);
    }

    [Theory(DisplayName = "context menu overlay entry is built after selection handles")]
    [InlineData(TargetPlatform.Android)]
    public void ContextMenuOverlayEntryIsBuiltAfterSelectionHandles(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        List<string> buildOrder = [];
        var selectionControls = new TextSelectionControlsSpy(onBuildHandle: () => buildOrder.Add("handle"));

        tester.PumpWidget(new TestWidgetsApp(home: new SelectableRegion(
            selectionControls: selectionControls,
            contextMenuBuilder: (context, selectableRegionState) =>
            {
                buildOrder.Add("contextMenu");
                return SizedBox.Shrink();
            },
            child: new Text("How are you?"))));

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));

        // Long press to trigger selection handles and context menu.
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph, 2), kind: PointerDeviceKind.Touch);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump(TimeSpan.FromMilliseconds(500));
        gesture.Up();
        tester.PumpAndSettle();

        // Verify that the context menu was built after the selection handles,
        // which means the context menu overlay entry is on top and receives
        // hit tests first.
        Assert.Equal((string[])["handle", "handle", "contextMenu"], buildOrder);
    }

    [Theory(DisplayName = "selects backwards across multiple Text widgets and WidgetSpans via mouse drag")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void SelectsBackwardsAcrossMultipleTextWidgetsAndWidgetSpansViaMouseDrag(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/166462.
        tester.PumpWidget(new TestWidgetsApp(home: new SelectableRegion(
            selectionControls: EmptyTextSelectionControls.Instance,
            child: new Column(
                children: Enumerable.Range(0, 5).Select((int index) => Text.Rich(
                    new TextSpan(
                        children:
                        [
                            new WidgetSpan(child: new Text($"{index + 1}. ")),
                            new TextSpan(text: $"Item {index + 1}"),
                        ]),
                    key: new ValueKey<int>(index))).ToList()))));
        tester.PumpAndSettle();

        // Start at the bottom right of the last item.
        Offset dragStart = tester.GetBottomRight(Find.ByKey(new ValueKey<int>(4)));
        // End at the top left of the first item.
        Offset dragEnd = tester.GetTopLeft(Find.ByKey(new ValueKey<int>(0)));

        TestGesture gesture = tester.StartGesture(dragStart, kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();

        // Drag backwards up to the top left.
        gesture.MoveTo(dragEnd);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        for (int i = 0; i < 5; i += 1)
        {
            IEnumerable<RenderParagraph> paragraphs = tester.RenderObjectList<RenderParagraph>(Find.Descendant(
                of: Find.ByKey(new ValueKey<int>(i)),
                matching: Find.ByType<RichText>()));

            // The inner widget (WidgetSpan) contains the index text.
            RenderParagraph innerParagraph = paragraphs.First(p => p.Text.ToPlainText().Contains($"{i + 1}. "));

            // The outer widget contains the placeholder character and the item text.
            RenderParagraph outerParagraph = paragraphs.First(p => p.Text.ToPlainText().Contains($"Item {i + 1}"));

            // Check the WidgetSpan's inner text first.
            Assert.NotEmpty(innerParagraph.Selections);
            Assert.Equal(0, innerParagraph.Selections[0].Start);
            Assert.Equal(innerParagraph.Text.ToPlainText().Length, innerParagraph.Selections[0].End);

            // Then check the outer text.
            Assert.NotEmpty(outerParagraph.Selections);
            Assert.Equal(1, outerParagraph.Selections[0].Start);
            Assert.Equal(outerParagraph.Text.ToPlainText().Length, outerParagraph.Selections[0].End);
        }
    }

    private static Offset TextOffsetToPosition(RenderParagraph paragraph, int offset)
    {
        var caret = Rect.FromLTWH(0.0, 0.0, 2.0, 20.0);
        Offset localOffset = paragraph.GetOffsetForCaret(new TextPosition(Offset: offset), caret)
            + new Offset(0.0, paragraph.PreferredLineHeight);
        return paragraph.LocalToGlobal(localOffset) + new Offset(false ? 1.0 : 0.0, -2.0);
    }

    private static Offset Globalize(Offset point, RenderBox box)
    {
        return box.LocalToGlobal(point);
    }

    private class TestDraggableSelectionControls : TextSelectionControls
    {
        public override Widget BuildHandle(
            BuildContext context,
            TextSelectionHandleType type,
            double textLineHeight,
            Action? onTap = null)
        {
            Widget handle = SizedBox.Square(
                dimension: KTestHandleSize,
                child: new CustomPaint(
                    painter: new TestHandlePainter(),
                    child: new GestureDetector(onTap: onTap, behavior: HitTestBehavior.Translucent)));
            return type switch
            {
                TextSelectionHandleType.Left => Transform.Rotate(angle: Math.PI / 2.0, child: handle),
                TextSelectionHandleType.Right => handle,
                TextSelectionHandleType.Collapsed => Transform.Rotate(angle: Math.PI / 4.0, child: handle),
            };
        }

        public override Offset GetHandleAnchor(TextSelectionHandleType type, double textLineHeight)
        {
            return type switch
            {
                TextSelectionHandleType.Collapsed => new Offset(KTestHandleSize / 2.0, -4.0),
                TextSelectionHandleType.Left => new Offset(KTestHandleSize, 0.0),
                TextSelectionHandleType.Right => Offset.Zero,
            };
        }

        public override Size GetHandleSize(double textLineHeight)
        {
            return new Size(KTestHandleSize, KTestHandleSize);
        }

        public override bool CanSelectAll(ITextSelectionDelegate @delegate)
        {
            TextEditingValue value = @delegate.TextEditingValue;
            return @delegate.SelectAllEnabled
                && value.Text.Length > 0
                && !(value.Selection.Start == 0 && value.Selection.End == value.Text.Length);
        }

        public override Widget BuildToolbar(
            BuildContext context,
            Rect globalEditableRegion,
            double textLineHeight,
            Offset selectionMidpoint,
            IReadOnlyList<TextSelectionPoint> endpoints,
            ITextSelectionDelegate @delegate,
            IValueListenable<ClipboardStatus>? clipboardStatus,
            Offset? lastSecondaryTapDownPosition) => SizedBox.Shrink();
    }

    private sealed class TestHandlePainter : CustomPainter
    {
        public override void Paint(Canvas canvas, Size size)
        {
            canvas.DrawRect(Offset.Zero & size, new Paint() { Color = new Color(0xFF000000) });
        }

        public override bool ShouldRepaint(CustomPainter oldDelegate) => false;
    }

    private sealed class TestDraggableSelectionControlsWithToolbar : TestDraggableSelectionControls
    {
        public override Widget BuildToolbar(
            BuildContext context,
            Rect globalEditableRegion,
            double textLineHeight,
            Offset selectionMidpoint,
            IReadOnlyList<TextSelectionPoint> endpoints,
            ITextSelectionDelegate @delegate,
            IValueListenable<ClipboardStatus>? clipboardStatus,
            Offset? lastSecondaryTapDownPosition)
        {
            List<Widget> items = [];
            if (CanCopy(@delegate))
            {
                items.Add(new GestureDetector(onTap: () => HandleCopy(@delegate), child: new Text("Copy")));
            }
            if (CanSelectAll(@delegate))
            {
                items.Add(new GestureDetector(onTap: () => HandleSelectAll(@delegate), child: new Text("Select all")));
            }
            return new Column(mainAxisSize: MainAxisSize.Min, children: items);
        }
    }

    // Dart mixins: TextSelectionHandleControls
    private sealed class TestDraggableSelectionHandleControls : TestDraggableSelectionControls,
        ITextSelectionHandleControls
    {
    }

    private static Widget EmptyContextMenu(BuildContext context, SelectableRegionState state) => SizedBox.Shrink();

    private static SelectableRegion BuildSelectableRegion(
        Widget child,
        Key? key = null,
        FocusNode? focusNode = null,
        Action<SelectedContent?>? onSelectionChanged = null,
        SelectableRegionContextMenuBuilder? contextMenuBuilder = null,
        TextSelectionControls? selectionControls = null,
        TextMagnifierConfiguration? magnifierConfiguration = null)
    {
        contextMenuBuilder ??= EmptyContextMenu;
        magnifierConfiguration ??= TextMagnifierConfiguration.Disabled;
        return new SelectableRegion(
            key: key,
            contextMenuBuilder: contextMenuBuilder,
            selectionControls: selectionControls ?? TestTextSelectionHandleControls.Instance,
            focusNode: focusNode,
            onSelectionChanged: onSelectionChanged,
            magnifierConfiguration: magnifierConfiguration,
            child: child);
    }

    private sealed class ColumnSelectionContainerDelegate : StaticSelectionContainerDelegate
    {
        public override SelectedContent? GetSelectedContent()
        {
            List<SelectedContent> selections =
            Selectables.Select(selectable => selectable.GetSelectedContent()).OfType<SelectedContent>().ToList();
            if (selections.Count == 0)
            {
                return null;
            }
            return new SelectedContent(plainText: string.Join(
                "\n",
                selections.Select(selectedContent => selectedContent.PlainText)));
        }
    }

    private sealed class SelectionSpy : LeafRenderObjectWidget
    {
        public SelectionSpy(Key? key = null) : base(key: key)
        {
        }

        public override RenderObject CreateRenderObject(BuildContext context)
        {
            return new RenderSelectionSpy(SelectionContainer.MaybeOf(context));
        }

        public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
        {
        }
    }

    // Dart mixins: Selectable, SelectionRegistrant
    private sealed class RenderSelectionSpy : RenderProxyBox, ISelectable
    {
        private readonly SelectionRegistrant _registrant;

        public HashSet<Action> Listeners { get; } = [];

        public List<SelectionEvent> Events { get; set; } = [];

        public SelectionGeometry Value { get; } = new SelectionGeometry(
            hasContent: true,
            status: SelectionStatus.Uncollapsed,
            startSelectionPoint: new SelectionPoint(
                localPosition: Offset.Zero,
                lineHeight: 0.0,
                handleType: TextSelectionHandleType.Left),
            endSelectionPoint: new SelectionPoint(
                localPosition: Offset.Zero,
                lineHeight: 0.0,
                handleType: TextSelectionHandleType.Left));

        public RenderSelectionSpy(ISelectionRegistrar? registrar)
        {
            _registrant = new SelectionRegistrant(this) { Registrar = registrar };
        }

        public override void Dispose()
        {
            _registrant.Dispose();
            base.Dispose();
        }

        public IReadOnlyList<Rect> BoundingBoxes => [PaintBounds];

        protected override Size ComputeDryLayout(BoxConstraints constraints) => constraints.Biggest;

        protected override void PerformLayout() => Size = ComputeDryLayout(Constraints);

        public void AddListener(Action listener) => Listeners.Add(listener);

        public void RemoveListener(Action listener) => Listeners.Remove(listener);

        public SelectionResult DispatchSelectionEvent(SelectionEvent @event)
        {
            Events.Add(@event);
            return SelectionResult.End;
        }

        public SelectedContent? GetSelectedContent()
        {
            return new SelectedContent(plainText: "content");
        }

        public SelectedContentRange? GetSelection()
        {
            return null;
        }

        public int ContentLength => 1;

        public void PushHandleLayers(LayerLink? startHandle, LayerLink? endHandle)
        {
        }
    }

    private sealed class SelectAllWidget : SingleChildRenderObjectWidget
    {
        public SelectAllWidget(Key? key = null, Widget? child = null) : base(key: key, child: child)
        {
        }

        public override RenderObject CreateRenderObject(BuildContext context)
        {
            return new RenderSelectAll(SelectionContainer.MaybeOf(context));
        }

        public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
        {
        }
    }

    // Dart mixins: Selectable, SelectionRegistrant
    private sealed class RenderSelectAll : RenderProxyBox, ISelectable
    {
        private readonly SelectionRegistrant _registrant;

        public HashSet<Action> Listeners { get; } = [];

        public LayerLink? StartHandle { get; set; }

        public LayerLink? EndHandle { get; set; }

        private SelectionGeometry _value = new SelectionGeometry(
            hasContent: true,
            status: SelectionStatus.Uncollapsed,
            startSelectionPoint: new SelectionPoint(
                localPosition: Offset.Zero,
                lineHeight: 0.0,
                handleType: TextSelectionHandleType.Left),
            endSelectionPoint: new SelectionPoint(
                localPosition: Offset.Zero,
                lineHeight: 0.0,
                handleType: TextSelectionHandleType.Left));

        public RenderSelectAll(ISelectionRegistrar? registrar)
        {
            _registrant = new SelectionRegistrant(this) { Registrar = registrar };
        }

        public override void Dispose()
        {
            _registrant.Dispose();
            base.Dispose();
        }

        public IReadOnlyList<Rect> BoundingBoxes => [PaintBounds];

        public void AddListener(Action listener) => Listeners.Add(listener);

        public void RemoveListener(Action listener) => Listeners.Remove(listener);

        public SelectionResult DispatchSelectionEvent(SelectionEvent @event)
        {
            SetValue(new SelectionGeometry(
                hasContent: true,
                status: SelectionStatus.Uncollapsed,
                startSelectionPoint: new SelectionPoint(
                    localPosition: new Offset(0.0, Size.Height),
                    lineHeight: 0.0,
                    handleType: TextSelectionHandleType.Left),
                endSelectionPoint: new SelectionPoint(
                    localPosition: new Offset(Size.Width, Size.Height),
                    lineHeight: 0.0,
                    handleType: TextSelectionHandleType.Left)));
            return SelectionResult.End;
        }

        public SelectedContent? GetSelectedContent()
        {
            return new SelectedContent(plainText: "content");
        }

        public SelectedContentRange? GetSelection()
        {
            return null;
        }

        public int ContentLength => 1;

        public SelectionGeometry Value => _value;

        // setter
        public void SetValue(SelectionGeometry other)
        {
            if (other == _value)
            {
                return;
            }
            _value = other;
            foreach (Action callback in Listeners)
            {
                callback();
            }
        }

        public void PushHandleLayers(LayerLink? startHandle, LayerLink? endHandle)
        {
            this.StartHandle = startHandle;
            this.EndHandle = endHandle;
        }
    }

    // Dart mixins: TextSelectionHandleControls
    private sealed class TextSelectionControlsSpy : TextSelectionControls, ITextSelectionHandleControls
    {
        public Action? OnBuildHandle { get; }

        public TextSelectionControlsSpy(Action? onBuildHandle = null)
        {
            OnBuildHandle = onBuildHandle;
        }

        public override Size GetHandleSize(double textLineHeight) => new Size(20.0, 30.0);

        public override Widget BuildHandle(
            BuildContext context,
            TextSelectionHandleType type,
            double textLineHeight,
            Action? onTap = null)
        {
            OnBuildHandle?.Invoke();
            return new SizedBox(width: 20.0, height: 30.0);
        }

        public override Offset GetHandleAnchor(TextSelectionHandleType type, double textLineHeight)
        {
            return Offset.Zero;
        }

        public override Widget BuildToolbar(
            BuildContext context,
            Rect globalEditableRegion,
            double textLineHeight,
            Offset selectionMidpoint,
            IReadOnlyList<TextSelectionPoint> endpoints,
            ITextSelectionDelegate @delegate,
            IValueListenable<ClipboardStatus>? clipboardStatus,
            Offset? lastSecondaryTapDownPosition) => SizedBox.Shrink();
    }
}
