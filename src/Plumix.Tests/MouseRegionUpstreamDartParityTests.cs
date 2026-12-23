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

// Dart parity source: flutter/packages/flutter/test/widgets/mouse_region_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class MouseRegionUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "detects pointer enter")]
    public void DetectsPointerEnter()
    {
        using FrameworkDartTester tester = CreateTester();
        PointerEnterEvent? enter = null;
        PointerHoverEvent? move = null;
        PointerExitEvent? exit = null;
        tester.PumpWidget(new Center(child: new MouseRegion(
            child: new Container(color: Color.FromARGB(0xff, 0xff, 0x00, 0x00), width: 100.0, height: 100.0),
            onEnter: details => enter = details,
            onHover: details => move = details,
            onExit: details => exit = details)));
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: Offset.Zero);
        tester.Pump();
        move = null;
        enter = null;
        exit = null;
        gesture.MoveTo(new Offset(400.0, 300.0));
        Assert.NotNull(move);
        Assert.Equal(new Offset(400.0, 300.0), move!.Position);
        Assert.Equal(new Offset(50.0, 50.0), move!.LocalPosition);
        Assert.NotNull(enter);
        Assert.Equal(new Offset(400.0, 300.0), enter!.Position);
        Assert.Equal(new Offset(50.0, 50.0), enter!.LocalPosition);
        Assert.Null(exit);
    }

    [Fact(DisplayName = "detects pointer exiting")]
    public void DetectsPointerExiting()
    {
        using FrameworkDartTester tester = CreateTester();
        PointerEnterEvent? enter = null;
        PointerHoverEvent? move = null;
        PointerExitEvent? exit = null;
        tester.PumpWidget(new Center(child: new MouseRegion(
            child: new Container(color: Color.FromARGB(0xff, 0xff, 0x00, 0x00), width: 100.0, height: 100.0),
            onEnter: details => enter = details,
            onHover: details => move = details,
            onExit: details => exit = details)));
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: Offset.Zero);
        gesture.MoveTo(new Offset(400.0, 300.0));
        tester.Pump();
        move = null;
        enter = null;
        exit = null;
        gesture.MoveTo(new Offset(1.0, 1.0));
        Assert.Null(move);
        Assert.Null(enter);
        Assert.NotNull(exit);
        Assert.Equal(new Offset(1.0, 1.0), exit!.Position);
        Assert.Equal(new Offset(-349.0, -249.0), exit!.LocalPosition);
    }

    [Fact(DisplayName = "triggers pointer enter when a mouse is connected")]
    public void TriggersPointerEnterWhenAMouseIsConnected()
    {
        using FrameworkDartTester tester = CreateTester();
        PointerEnterEvent? enter = null;
        PointerHoverEvent? move = null;
        PointerExitEvent? exit = null;
        tester.PumpWidget(new Center(child: new MouseRegion(
            child: new SizedBox(width: 100.0, height: 100.0),
            onEnter: details => enter = details,
            onHover: details => move = details,
            onExit: details => exit = details)));
        tester.Pump();

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: new Offset(400.0, 300.0));
        Assert.Null(move);
        Assert.NotNull(enter);
        Assert.Equal(new Offset(400.0, 300.0), enter!.Position);
        Assert.Equal(new Offset(50.0, 50.0), enter!.LocalPosition);
        Assert.Null(exit);
    }

    [Fact(DisplayName = "triggers pointer exit when a mouse is disconnected")]
    public void TriggersPointerExitWhenAMouseIsDisconnected()
    {
        using FrameworkDartTester tester = CreateTester();
        PointerEnterEvent? enter = null;
        PointerHoverEvent? move = null;
        PointerExitEvent? exit = null;
        tester.PumpWidget(new Center(child: new MouseRegion(
            child: new SizedBox(width: 100.0, height: 100.0),
            onEnter: details => enter = details,
            onHover: details => move = details,
            onExit: details => exit = details)));
        tester.Pump();

        TestGesture? gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: new Offset(400.0, 300.0));
        tester.Pump();
        move = null;
        enter = null;
        exit = null;
        gesture.RemovePointer();
        gesture = null;
        Assert.Null(move);
        Assert.Null(enter);
        Assert.NotNull(exit);
        Assert.Equal(new Offset(400.0, 300.0), exit!.Position);
        Assert.Equal(new Offset(50.0, 50.0), exit!.LocalPosition);
        exit = null;
        tester.Pump();
        Assert.Null(move);
        Assert.Null(enter);
        Assert.Null(exit);
    }

    [Fact(DisplayName = "triggers pointer enter when widget appears")]
    public void TriggersPointerEnterWhenWidgetAppears()
    {
        using FrameworkDartTester tester = CreateTester();
        PointerEnterEvent? enter = null;
        PointerHoverEvent? move = null;
        PointerExitEvent? exit = null;
        tester.PumpWidget(new Center(child: new SizedBox(width: 100.0, height: 100.0)));
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: Offset.Zero);
        gesture.MoveTo(new Offset(400.0, 300.0));
        tester.Pump();
        Assert.Null(enter);
        Assert.Null(move);
        Assert.Null(exit);
        tester.PumpWidget(new Center(child: new MouseRegion(
            child: new SizedBox(width: 100.0, height: 100.0),
            onEnter: details => enter = details,
            onHover: details => move = details,
            onExit: details => exit = details)));
        tester.Pump();
        Assert.Null(move);
        Assert.NotNull(enter);
        Assert.Equal(new Offset(400.0, 300.0), enter!.Position);
        Assert.Equal(new Offset(50.0, 50.0), enter!.LocalPosition);
        Assert.Null(exit);
    }

    [Fact(DisplayName = "doesn't trigger pointer exit when widget disappears")]
    public void DoesntTriggerPointerExitWhenWidgetDisappears()
    {
        using FrameworkDartTester tester = CreateTester();
        PointerEnterEvent? enter = null;
        PointerHoverEvent? move = null;
        PointerExitEvent? exit = null;
        tester.PumpWidget(new Center(child: new MouseRegion(
            child: new SizedBox(width: 100.0, height: 100.0),
            onEnter: details => enter = details,
            onHover: details => move = details,
            onExit: details => exit = details)));
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: Offset.Zero);
        gesture.MoveTo(new Offset(400.0, 300.0));
        tester.Pump();
        move = null;
        enter = null;
        exit = null;
        tester.PumpWidget(new Center(child: new SizedBox(width: 100.0, height: 100.0)));
        Assert.Null(enter);
        Assert.Null(move);
        Assert.Null(exit);
    }

    [Fact(DisplayName = "triggers pointer enter when widget moves in")]
    public void TriggersPointerEnterWhenWidgetMovesIn()
    {
        using FrameworkDartTester tester = CreateTester();
        PointerEnterEvent? enter = null;
        PointerHoverEvent? move = null;
        PointerExitEvent? exit = null;
        tester.PumpWidget(new Container(
            alignment: Alignment.TopLeft,
            child: new MouseRegion(
                child: new SizedBox(width: 100.0, height: 100.0),
                onEnter: details => enter = details,
                onHover: details => move = details,
                onExit: details => exit = details)));
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: new Offset(401.0, 301.0));
        tester.Pump();
        Assert.Null(enter);
        Assert.Null(move);
        Assert.Null(exit);
        tester.PumpWidget(new Container(
            alignment: Alignment.Center,
            child: new MouseRegion(
                child: new SizedBox(width: 100.0, height: 100.0),
                onEnter: details => enter = details,
                onHover: details => move = details,
                onExit: details => exit = details)));
        tester.Pump();
        Assert.NotNull(enter);
        Assert.Equal(new Offset(401.0, 301.0), enter!.Position);
        Assert.Equal(new Offset(51.0, 51.0), enter!.LocalPosition);
        Assert.Null(move);
        Assert.Null(exit);
    }

    [Fact(DisplayName = "triggers pointer exit when widget moves out")]
    public void TriggersPointerExitWhenWidgetMovesOut()
    {
        using FrameworkDartTester tester = CreateTester();
        PointerEnterEvent? enter = null;
        PointerHoverEvent? move = null;
        PointerExitEvent? exit = null;
        tester.PumpWidget(new Container(
            alignment: Alignment.Center,
            child: new MouseRegion(
                child: new SizedBox(width: 100.0, height: 100.0),
                onEnter: details => enter = details,
                onHover: details => move = details,
                onExit: details => exit = details)));
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: new Offset(400.0, 300.0));
        tester.Pump();
        enter = null;
        move = null;
        exit = null;
        tester.PumpWidget(new Container(
            alignment: Alignment.TopLeft,
            child: new MouseRegion(
                child: new SizedBox(width: 100.0, height: 100.0),
                onEnter: details => enter = details,
                onHover: details => move = details,
                onExit: details => exit = details)));
        tester.Pump();
        Assert.Null(enter);
        Assert.Null(move);
        Assert.NotNull(exit);
        Assert.Equal(new Offset(400.0, 300.0), exit!.Position);
        Assert.Equal(new Offset(50.0, 50.0), exit!.LocalPosition);
    }

    [Fact(DisplayName = "Hover works with nested listeners")]
    public void HoverWorksWithNestedListeners()
    {
        using FrameworkDartTester tester = CreateTester();
        var key1 = new UniqueKey();
        var key2 = new UniqueKey();
        List<PointerEnterEvent> enter1 = [];
        List<PointerHoverEvent> move1 = [];
        List<PointerExitEvent> exit1 = [];
        List<PointerEnterEvent> enter2 = [];
        List<PointerHoverEvent> move2 = [];
        List<PointerExitEvent> exit2 = [];
        void ClearLists()
        {
            enter1.Clear();
            move1.Clear();
            exit1.Clear();
            enter2.Clear();
            move2.Clear();
            exit2.Clear();
        }

        tester.PumpWidget(new Container());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.MoveTo(new Offset(400.0, 0.0));
        tester.Pump();
        tester.PumpWidget(new Column(
            mainAxisAlignment: MainAxisAlignment.Center,
            children:
            [
                new MouseRegion(
                    onEnter: details => enter1.Add(details),
                    onHover: details => move1.Add(details),
                    onExit: details => exit1.Add(details),
                    key: key1,
                    child: new Container(
                        width: 200.0,
                        height: 200.0,
                        padding: EdgeInsets.All(50.0),
                        child: new MouseRegion(
                            key: key2,
                            onEnter: details => enter2.Add(details),
                            onHover: details => move2.Add(details),
                            onExit: details => exit2.Add(details),
                            child: new Container()))),
            ]));
        Offset center = tester.GetCenter(Find.ByKey(key2));
        gesture.MoveTo(center);
        tester.Pump();
        Assert.NotEmpty(move2);
        Assert.NotEmpty(enter2);
        Assert.Empty(exit2);
        Assert.NotEmpty(move1);
        Assert.Equal(center, move1[^1].Position);
        Assert.NotEmpty(enter1);
        Assert.Equal(center, enter1[^1].Position);
        Assert.Empty(exit1);
        ClearLists();

        // Now make sure that exiting the child only triggers the child exit, not
        // the parent too.
        center = center - new Offset(75.0, 0.0);
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        Assert.Empty(move2);
        Assert.Empty(enter2);
        Assert.NotEmpty(exit2);
        Assert.NotEmpty(move1);
        Assert.Equal(center, move1[^1].Position);
        Assert.Empty(enter1);
        Assert.Empty(exit1);
        ClearLists();
    }

    [Fact(DisplayName = "Hover transfers between two listeners")]
    public void HoverTransfersBetweenTwoListeners()
    {
        using FrameworkDartTester tester = CreateTester();
        var key1 = new UniqueKey();
        var key2 = new UniqueKey();
        List<PointerEnterEvent> enter1 = [];
        List<PointerHoverEvent> move1 = [];
        List<PointerExitEvent> exit1 = [];
        List<PointerEnterEvent> enter2 = [];
        List<PointerHoverEvent> move2 = [];
        List<PointerExitEvent> exit2 = [];
        void ClearLists()
        {
            enter1.Clear();
            move1.Clear();
            exit1.Clear();
            enter2.Clear();
            move2.Clear();
            exit2.Clear();
        }

        tester.PumpWidget(new Container());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.MoveTo(new Offset(400.0, 0.0));
        tester.Pump();
        tester.PumpWidget(new Column(
            mainAxisAlignment: MainAxisAlignment.Center,
            children:
            [
                new MouseRegion(
                    key: key1,
                    child: new SizedBox(width: 100.0, height: 100.0),
                    onEnter: details => enter1.Add(details),
                    onHover: details => move1.Add(details),
                    onExit: details => exit1.Add(details)),
                new MouseRegion(
                    key: key2,
                    child: new SizedBox(width: 100.0, height: 100.0),
                    onEnter: details => enter2.Add(details),
                    onHover: details => move2.Add(details),
                    onExit: details => exit2.Add(details)),
            ]));
        Offset center1 = tester.GetCenter(Find.ByKey(key1));
        Offset center2 = tester.GetCenter(Find.ByKey(key2));
        gesture.MoveTo(center1);
        tester.Pump();
        Assert.NotEmpty(move1);
        Assert.Equal(center1, move1[^1].Position);
        Assert.NotEmpty(enter1);
        Assert.Equal(center1, enter1[^1].Position);
        Assert.Empty(exit1);
        Assert.Empty(move2);
        Assert.Empty(enter2);
        Assert.Empty(exit2);
        ClearLists();
        gesture.MoveTo(center2);
        tester.Pump();
        Assert.Empty(move1);
        Assert.Empty(enter1);
        Assert.NotEmpty(exit1);
        Assert.Equal(center2, exit1[^1].Position);
        Assert.NotEmpty(move2);
        Assert.Equal(center2, move2[^1].Position);
        Assert.NotEmpty(enter2);
        Assert.Equal(center2, enter2[^1].Position);
        Assert.Empty(exit2);
        ClearLists();
        gesture.MoveTo(new Offset(400.0, 450.0));
        tester.Pump();
        Assert.Empty(move1);
        Assert.Empty(enter1);
        Assert.Empty(exit1);
        Assert.Empty(move2);
        Assert.Empty(enter2);
        Assert.NotEmpty(exit2);
        Assert.Equal(new Offset(400.0, 450.0), exit2[^1].Position);
        ClearLists();
        tester.PumpWidget(new Container());
        Assert.Empty(move1);
        Assert.Empty(enter1);
        Assert.Empty(exit1);
        Assert.Empty(move2);
        Assert.Empty(enter2);
        Assert.Empty(exit2);
    }

    [DebugOnlyFact(DisplayName = "applies mouse cursor")]
    public void AppliesMouseCursor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Scaffold(topLeft: new MouseRegion(
            cursor: SystemMouseCursors.Text,
            child: new SizedBox(width: 10.0, height: 10.0))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: new Offset(100.0, 100.0));

        tester.Pump();
        Assert.Equal(SystemMouseCursors.Basic, RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));

        gesture.MoveTo(new Offset(5.0, 5.0));
        Assert.Equal(SystemMouseCursors.Text, RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));

        gesture.MoveTo(new Offset(100.0, 100.0));
        Assert.Equal(SystemMouseCursors.Basic, RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));
    }

    [Fact(DisplayName = "needsCompositing set when parent class needsCompositing is set")]
    public void NeedsCompositingSetWhenParentClassNeedsCompositingIsSet()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MouseRegion(onEnter: _ => { }, child: new RepaintBoundary(child: new Placeholder())));

        RenderMouseRegion listener = tester.RenderObject<RenderMouseRegion>(Find.ByType<MouseRegion>().First);
        Assert.True(listener.NeedsCompositing);

        tester.PumpWidget(new MouseRegion(onEnter: _ => { }, child: new Placeholder()));

        listener = tester.RenderObject<RenderMouseRegion>(Find.ByType<MouseRegion>().First);
        Assert.False(listener.NeedsCompositing);
    }

    [Fact(DisplayName = "works with transform")]
    public void WorksWithTransform()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/31986.
        Key key = new UniqueKey();
        const double scaleFactor = 2.0;
        const double localWidth = 150.0;
        const double localHeight = 100.0;
        List<PointerEvent> events = [];

        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: Transform.Scale(
            scale: scaleFactor,
            child: new MouseRegion(
                onEnter: @event => events.Add(@event),
                onHover: @event => events.Add(@event),
                onExit: @event => events.Add(@event),
                child: new Container(
                    key: key,
                    color: new Color(0xFF0000FF),
                    height: localHeight,
                    width: localWidth,
                    child: new Text("Hi")))))));

        Offset topLeft = tester.GetTopLeft(Find.ByKey(key));
        Offset topRight = tester.GetTopRight(Find.ByKey(key));
        Offset bottomLeft = tester.GetBottomLeft(Find.ByKey(key));
        Assert.Equal(scaleFactor * localWidth, topRight.Dx - topLeft.Dx);
        Assert.Equal(scaleFactor * localHeight, bottomLeft.Dy - topLeft.Dy);

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(topLeft - new Offset(1.0, 1.0));
        tester.Pump();
        Assert.Empty(events);

        gesture.MoveTo(topLeft + new Offset(1.0, 1.0));
        tester.Pump();
        Assert.Equal(2, events.Count);
        Assert.IsAssignableFrom<PointerEnterEvent>(events[0]);
        Assert.IsAssignableFrom<PointerHoverEvent>(events[^1]);
        events.Clear();

        gesture.MoveTo(bottomLeft + new Offset(1.0, -1.0));
        tester.Pump();
        Assert.IsAssignableFrom<PointerHoverEvent>(events.Single());
        Assert.Equal(new Offset(0.0, scaleFactor * localHeight - 2.0), events.Single().Delta);
        events.Clear();

        gesture.MoveTo(bottomLeft + new Offset(1.0, 1.0));
        tester.Pump();
        Assert.IsAssignableFrom<PointerExitEvent>(events.Single());
        events.Clear();
    }

    [Fact(DisplayName = "needsCompositing is always false")]
    public void NeedsCompositingIsAlwaysFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        // Pretend that we have a mouse connected.
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();

        tester.PumpWidget(Transform.Scale(scale: 2.0, child: new MouseRegion(opaque: false)));
        RenderMouseRegion mouseRegion = tester.RenderObject<RenderMouseRegion>(Find.ByType<MouseRegion>());
        Assert.False(mouseRegion.NeedsCompositing);
        // No TransformLayer for `Transform.scale` is added because composting is
        // not required and therefore the transform is executed on the canvas
        // directly. (One TransformLayer is always present for the root
        // transform.)
        Assert.Equal(1, tester.Layers.OfType<TransformLayer>().Count());

        // Test that needsCompositing stays false with callback change
        tester.PumpWidget(Transform.Scale(scale: 2.0, child: new MouseRegion(opaque: false, onHover: _ => { })));
        Assert.False(mouseRegion.NeedsCompositing);
        // If compositing was required, a dedicated TransformLayer for
        // `Transform.scale` would be added.
        Assert.Equal(1, tester.Layers.OfType<TransformLayer>().Count());
    }

    [Fact(DisplayName = "Callbacks aren't called during build")]
    public void CallbacksArentCalledDuringBuild()
    {
        using FrameworkDartTester tester = CreateTester();
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: Offset.Zero);

        int numEntrances = 0;
        int numExits = 0;

        tester.PumpWidget(new Center(child: new HoverFeedback(
            onEnter: () => numEntrances += 1,
            onExit: () => numExits += 1)));

        gesture.MoveTo(tester.GetCenter(Find.ByType<Text>()));
        tester.PumpAndSettle();
        Assert.Equal(1, numEntrances);
        Assert.Equal(0, numExits);
        Finds.OneWidget(Find.Text("HOVERING"));

        tester.PumpWidget(new Container());
        tester.Pump();
        Assert.Equal(1, numEntrances);
        Assert.Equal(0, numExits);

        tester.PumpWidget(new Center(child: new HoverFeedback(
            onEnter: () => numEntrances += 1,
            onExit: () => numExits += 1)));
        tester.Pump();
        Assert.Equal(2, numEntrances);
        Assert.Equal(0, numExits);
    }

    [Fact(DisplayName = "MouseRegion activate/deactivate don't duplicate annotations")]
    public void MouseRegionActivateDeactivateDontDuplicateAnnotations()
    {
        using FrameworkDartTester tester = CreateTester();
        var feedbackKey = new LabeledGlobalKey<State>(null);
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();

        int numEntrances = 0;
        int numExits = 0;

        tester.PumpWidget(new Center(child: new HoverFeedback(
            key: feedbackKey,
            onEnter: () => numEntrances += 1,
            onExit: () => numExits += 1)));

        gesture.MoveTo(tester.GetCenter(Find.ByType<Text>()));
        tester.PumpAndSettle();
        Assert.Equal(1, numEntrances);
        Assert.Equal(0, numExits);
        Finds.OneWidget(Find.Text("HOVERING"));

        tester.PumpWidget(new Center(child: new HoverFeedback(
            key: feedbackKey,
            onEnter: () => numEntrances += 1,
            onExit: () => numExits += 1)));
        tester.Pump();
        Assert.Equal(1, numEntrances);
        Assert.Equal(0, numExits);
        tester.PumpWidget(new Container());
        tester.Pump();
        Assert.Equal(1, numEntrances);
        Assert.Equal(0, numExits);
    }

    [Fact(DisplayName = "detects pointer enter with closure arguments")]
    public void DetectsPointerEnterWithClosureArguments()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new HoverClientWithClosures());
        Finds.OneWidget(Find.Text("not hovering"));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        // Move to a position out of MouseRegion
        Finder mouseRegionFinder = Find.Ancestor(of: Find.Text("not hovering"), matching: Find.ByType<MouseRegion>());
        gesture.MoveTo(tester.GetBottomRight(mouseRegionFinder) + new Offset(10.0, -10.0));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("not hovering"));

        // Move into MouseRegion
        gesture.MoveBy(new Offset(-20.0, 0.0));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("HOVERING"));
    }

    [Fact(DisplayName = "A MouseRegion mounted under the pointer should take effect in the next postframe")]
    public void AMouseRegionMountedUnderThePointerShouldTakeEffectInTheNextPostframe()
    {
        using FrameworkDartTester tester = CreateTester();
        bool hovered = false;

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: new Offset(5.0, 5.0));

        tester.PumpWidget(new StatefulBuilder(builder: (context, setState) => new ColumnContainer(
            children: [new Text(hovered ? "hover outer" : "unhover outer")])));

        Finds.OneWidget(Find.Text("unhover outer"));

        tester.PumpWidget(new StatefulBuilder(builder: (context, setState) => new ColumnContainer(
            children:
            [
                new HoverClient(
                    onHover: value => setState(() => hovered = value),
                    child: new Text(hovered ? "hover inner" : "unhover inner")),
                new Text(hovered ? "hover outer" : "unhover outer"),
            ])));

        Finds.OneWidget(Find.Text("unhover outer"));
        Finds.OneWidget(Find.Text("unhover inner"));

        tester.Pump();

        Finds.OneWidget(Find.Text("hover outer"));
        Finds.OneWidget(Find.Text("hover inner"));
        Assert.False(tester.Binding.HasScheduledFrame);
    }

    [Fact(DisplayName = "A MouseRegion unmounted under the pointer should not trigger state change")]
    public void AMouseRegionUnmountedUnderThePointerShouldNotTriggerStateChange()
    {
        using FrameworkDartTester tester = CreateTester();
        bool hovered = true;

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: new Offset(5.0, 5.0));

        tester.PumpWidget(new StatefulBuilder(builder: (context, setState) => new ColumnContainer(
            children:
            [
                new HoverClient(
                    onHover: value => setState(() => hovered = value),
                    child: new Text(hovered ? "hover inner" : "unhover inner")),
                new Text(hovered ? "hover outer" : "unhover outer"),
            ])));

        Finds.OneWidget(Find.Text("hover outer"));
        Finds.OneWidget(Find.Text("hover inner"));
        Assert.True(tester.Binding.HasScheduledFrame);

        tester.Pump();
        Finds.OneWidget(Find.Text("hover outer"));
        Finds.OneWidget(Find.Text("hover inner"));
        Assert.False(tester.Binding.HasScheduledFrame);

        tester.PumpWidget(new StatefulBuilder(builder: (context, setState) => new ColumnContainer(
            children: [new Text(hovered ? "hover outer" : "unhover outer")])));

        Finds.OneWidget(Find.Text("hover outer"));
        Assert.False(tester.Binding.HasScheduledFrame);
    }

    [Fact(DisplayName = "A MouseRegion moved into the mouse should take effect in the next postframe")]
    public void AMouseRegionMovedIntoTheMouseShouldTakeEffectInTheNextPostframe()
    {
        using FrameworkDartTester tester = CreateTester();
        bool hovered = false;
        List<bool> logHovered = [];
        bool moved = false;
        StateSetter mySetState = null!;

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: new Offset(5.0, 5.0));

        tester.PumpWidget(new StatefulBuilder(builder: (context, setState) =>
        {
            mySetState = setState;
            return new ColumnContainer(
                children:
                [
                    new Container(
                        height: 100.0,
                        width: 10.0,
                        alignment: moved ? Alignment.TopLeft : Alignment.BottomLeft,
                        child: SizedBox.Square(
                            dimension: 10.0,
                            child: new HoverClient(
                                onHover: value =>
                                {
                                    setState(() => hovered = value);
                                    logHovered.Add(value);
                                },
                                child: new Text(hovered ? "hover inner" : "unhover inner")))),
                    new Text(hovered ? "hover outer" : "unhover outer"),
                ]);
        }));

        Finds.OneWidget(Find.Text("unhover inner"));
        Finds.OneWidget(Find.Text("unhover outer"));
        Assert.Empty(logHovered);
        Assert.False(tester.Binding.HasScheduledFrame);

        mySetState(() => moved = true);
        // The first frame is for the widget movement to take effect.
        tester.Pump();
        Finds.OneWidget(Find.Text("unhover inner"));
        Finds.OneWidget(Find.Text("unhover outer"));
        Assert.Equal((bool[])[true], logHovered);
        logHovered.Clear();

        // The second frame is for the mouse hover to take effect.
        tester.Pump();
        Finds.OneWidget(Find.Text("hover inner"));
        Finds.OneWidget(Find.Text("hover outer"));
        Assert.Empty(logHovered);
        Assert.False(tester.Binding.HasScheduledFrame);
    }

    private static Widget TripleRegions(Action<string> addLog, bool? opaqueC = null)
    {
        // Same as MouseRegion, but when opaque is null, use the default value.
        Widget MouseRegionWithOptionalOpaque(
            PointerEnterEventListener? onEnter = null,
            PointerHoverEventListener? onHover = null,
            PointerExitEventListener? onExit = null,
            Widget? child = null,
            bool? opaque = null)
        {
            if (opaque == null)
            {
                return new MouseRegion(onEnter: onEnter, onHover: onHover, onExit: onExit, child: child);
            }
            return new MouseRegion(
                onEnter: onEnter, onHover: onHover, onExit: onExit, opaque: opaque.Value, child: child);
        }

        return new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Align(
                alignment: Alignment.TopLeft,
                child: new MouseRegion(
                    onEnter: e => addLog("enterA"),
                    onHover: e => addLog("hoverA"),
                    onExit: e => addLog("exitA"),
                    child: SizedBox.Square(
                        dimension: 150.0,
                        child: new Stack(
                            children:
                            [
                                new Positioned(
                                    left: 20.0,
                                    top: 20.0,
                                    width: 80.0,
                                    height: 80.0,
                                    child: new MouseRegion(
                                        onEnter: e => addLog("enterB"),
                                        onHover: e => addLog("hoverB"),
                                        onExit: e => addLog("exitB"))),
                                new Positioned(
                                    left: 50.0,
                                    top: 50.0,
                                    width: 80.0,
                                    height: 80.0,
                                    child: MouseRegionWithOptionalOpaque(
                                        opaque: opaqueC,
                                        onEnter: e => addLog("enterC"),
                                        onHover: e => addLog("hoverC"),
                                        onExit: e => addLog("exitC"))),
                            ])))));
    }

    [Fact(DisplayName =
        "MouseRegion respects opacity: a transparent one should allow MouseRegions behind it to receive pointers")]
    public void ATransparentOneShouldAllowMouseRegionsBehindItToReceivePointers()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> logs = [];
        tester.PumpWidget(TripleRegions(opaqueC: false, addLog: log => logs.Add(log)));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        tester.PumpAndSettle();

        // Move to the overlapping area.
        gesture.MoveTo(new Offset(75.0, 75.0));
        tester.PumpAndSettle();
        Assert.Equal((string[])["enterA", "enterB", "enterC", "hoverC", "hoverB", "hoverA"], logs);
        logs.Clear();

        // Move to the B only area.
        gesture.MoveTo(new Offset(25.0, 75.0));
        tester.PumpAndSettle();
        Assert.Equal((string[])["exitC", "hoverB", "hoverA"], logs);
        logs.Clear();

        // Move back to the overlapping area.
        gesture.MoveTo(new Offset(75.0, 75.0));
        tester.PumpAndSettle();
        Assert.Equal((string[])["enterC", "hoverC", "hoverB", "hoverA"], logs);
        logs.Clear();

        // Move to the C only area.
        gesture.MoveTo(new Offset(125.0, 75.0));
        tester.PumpAndSettle();
        Assert.Equal((string[])["exitB", "hoverC", "hoverA"], logs);
        logs.Clear();

        // Move back to the overlapping area.
        gesture.MoveTo(new Offset(75.0, 75.0));
        tester.PumpAndSettle();
        Assert.Equal((string[])["enterB", "hoverC", "hoverB", "hoverA"], logs);
        logs.Clear();

        // Move out.
        gesture.MoveTo(new Offset(160.0, 160.0));
        tester.PumpAndSettle();
        Assert.Equal((string[])["exitC", "exitB", "exitA"], logs);
    }

    [Fact(DisplayName =
        "MouseRegion respects opacity: an opaque one should prevent MouseRegions behind it receiving pointers")]
    public void AnOpaqueOneShouldPreventMouseRegionsBehindItReceivingPointers()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> logs = [];
        tester.PumpWidget(TripleRegions(opaqueC: true, addLog: log => logs.Add(log)));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        tester.PumpAndSettle();

        // Move to the overlapping area.
        gesture.MoveTo(new Offset(75.0, 75.0));
        tester.PumpAndSettle();
        Assert.Equal((string[])["enterA", "enterC", "hoverC", "hoverA"], logs);
        logs.Clear();

        // Move to the B only area.
        gesture.MoveTo(new Offset(25.0, 75.0));
        tester.PumpAndSettle();
        Assert.Equal((string[])["exitC", "enterB", "hoverB", "hoverA"], logs);
        logs.Clear();

        // Move back to the overlapping area.
        gesture.MoveTo(new Offset(75.0, 75.0));
        tester.PumpAndSettle();
        Assert.Equal((string[])["exitB", "enterC", "hoverC", "hoverA"], logs);
        logs.Clear();

        // Move to the C only area.
        gesture.MoveTo(new Offset(125.0, 75.0));
        tester.PumpAndSettle();
        Assert.Equal((string[])["hoverC", "hoverA"], logs);
        logs.Clear();

        // Move back to the overlapping area.
        gesture.MoveTo(new Offset(75.0, 75.0));
        tester.PumpAndSettle();
        Assert.Equal((string[])["hoverC", "hoverA"], logs);
        logs.Clear();

        // Move out.
        gesture.MoveTo(new Offset(160.0, 160.0));
        tester.PumpAndSettle();
        Assert.Equal((string[])["exitC", "exitA"], logs);
    }

    [Fact(DisplayName = "Changing MouseRegion's callbacks is effective and doesn't repaint")]
    public void ChangingMouseRegionsCallbacksIsEffectiveAndDoesntRepaint()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> logs = [];
        Key key = new ValueKey<int>(1);

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: new Offset(20.0, 20.0));

        tester.PumpWidget(new Scaffold(topLeft: SizedBox.Square(
            dimension: 10.0,
            child: new MouseRegion(
                onEnter: _ => logs.Add("enter1"),
                onHover: _ => logs.Add("hover1"),
                onExit: _ => logs.Add("exit1"),
                child: new CustomPaint(painter: new DelegatedPainter(onPaint: () => logs.Add("paint"), key: key))))));
        Assert.Equal((string[])["paint"], logs);
        logs.Clear();

        gesture.MoveTo(new Offset(5.0, 5.0));
        Assert.Equal((string[])["enter1", "hover1"], logs);
        logs.Clear();

        tester.PumpWidget(new Scaffold(topLeft: SizedBox.Square(
            dimension: 10.0,
            child: new MouseRegion(
                onEnter: _ => logs.Add("enter2"),
                onHover: _ => logs.Add("hover2"),
                onExit: _ => logs.Add("exit2"),
                child: new CustomPaint(painter: new DelegatedPainter(onPaint: () => logs.Add("paint"), key: key))))));
        Assert.Empty(logs);

        gesture.MoveTo(new Offset(6.0, 6.0));
        Assert.Equal((string[])["hover2"], logs);
        logs.Clear();

        // Compare: It repaints if the MouseRegion is deactivated.
        tester.PumpWidget(new Scaffold(topLeft: SizedBox.Square(
            dimension: 10.0,
            child: new MouseRegion(
                opaque: false,
                child: new CustomPaint(painter: new DelegatedPainter(onPaint: () => logs.Add("paint"), key: key))))));
        Assert.Equal((string[])["paint"], logs);
    }

    [DebugOnlyFact(DisplayName = "Changing MouseRegion.cursor is effective and repaints")]
    public void ChangingMouseRegionCursorIsEffectiveAndRepaints()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> logPaints = [];
        List<string> logEnters = [];

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: new Offset(100.0, 100.0));

        void OnPaintChild()
        {
            logPaints.Add("paint");
        }

        tester.PumpWidget(new Scaffold(topLeft: SizedBox.Square(
            dimension: 10.0,
            child: new MouseRegion(
                cursor: SystemMouseCursors.Forbidden,
                onEnter: _ => logEnters.Add("enter"),
                child: new CustomPaint(painter: new DelegatedPainter(onPaint: OnPaintChild))))));
        gesture.MoveTo(new Offset(5.0, 5.0));

        Assert.Equal((string[])["paint"], logPaints);
        Assert.Equal(SystemMouseCursors.Forbidden, RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));
        Assert.Equal((string[])["enter"], logEnters);
        logPaints.Clear();
        logEnters.Clear();

        tester.PumpWidget(new Scaffold(topLeft: SizedBox.Square(
            dimension: 10.0,
            child: new MouseRegion(
                cursor: SystemMouseCursors.Text,
                onEnter: _ => logEnters.Add("enter"),
                child: new CustomPaint(painter: new DelegatedPainter(onPaint: OnPaintChild))))));

        Assert.Equal((string[])["paint"], logPaints);
        Assert.Equal(SystemMouseCursors.Text, RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));
        Assert.Empty(logEnters);
        logPaints.Clear();
        logEnters.Clear();
    }

    [DebugOnlyFact(DisplayName = "Changing whether MouseRegion.cursor is null is effective and repaints")]
    public void ChangingWhetherMouseRegionCursorIsNullIsEffectiveAndRepaints()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> logEnters = [];
        List<string> logPaints = [];

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: new Offset(100.0, 100.0));

        void OnPaintChild()
        {
            logPaints.Add("paint");
        }

        tester.PumpWidget(new Scaffold(topLeft: SizedBox.Square(
            dimension: 10.0,
            child: new MouseRegion(
                cursor: SystemMouseCursors.Forbidden,
                child: new MouseRegion(
                    cursor: SystemMouseCursors.Text,
                    onEnter: _ => logEnters.Add("enter"),
                    child: new CustomPaint(painter: new DelegatedPainter(onPaint: OnPaintChild)))))));
        gesture.MoveTo(new Offset(5.0, 5.0));

        Assert.Equal((string[])["paint"], logPaints);
        Assert.Equal((string[])["enter"], logEnters);
        Assert.Equal(SystemMouseCursors.Text, RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));
        logPaints.Clear();
        logEnters.Clear();

        tester.PumpWidget(new Scaffold(topLeft: SizedBox.Square(
            dimension: 10.0,
            child: new MouseRegion(
                cursor: SystemMouseCursors.Forbidden,
                child: new MouseRegion(
                    onEnter: _ => logEnters.Add("enter"),
                    child: new CustomPaint(painter: new DelegatedPainter(onPaint: OnPaintChild)))))));

        Assert.Equal((string[])["paint"], logPaints);
        Assert.Empty(logEnters);
        Assert.Equal(SystemMouseCursors.Forbidden, RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));
        logPaints.Clear();
        logEnters.Clear();

        tester.PumpWidget(new Scaffold(topLeft: SizedBox.Square(
            dimension: 10.0,
            child: new MouseRegion(
                cursor: SystemMouseCursors.Forbidden,
                child: new MouseRegion(
                    cursor: SystemMouseCursors.Text,
                    child: new CustomPaint(painter: new DelegatedPainter(onPaint: OnPaintChild)))))));

        Assert.Equal((string[])["paint"], logPaints);
        Assert.Equal(SystemMouseCursors.Text, RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));
        Assert.Empty(logEnters);
        logPaints.Clear();
        logEnters.Clear();
    }

    [DebugOnlyFact(DisplayName = "Does not trigger side effects during a reparent")]
    public void DoesNotTriggerSideEffectsDuringAReparent()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> logEnters = [];
        List<string> logExits = [];
        List<string> logCursors = [];

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: new Offset(100.0, 100.0));
        SystemChannels.MouseCursor.SetPlatformMethodCallHandler(_ =>
        {
            logCursors.Add("cursor");
            return Task.FromResult<object?>(null);
        });

        var key = new LabeledGlobalKey<State>(null);

        // Pump a row of 2 SizedBox's, each taking 50px of width.
        tester.PumpWidget(new Scaffold(topLeft: new SizedBox(
            width: 100.0,
            height: 50.0,
            child: new Row(
                children:
                [
                    SizedBox.Square(
                        dimension: 50.0,
                        child: new MouseRegion(
                            key: key,
                            onEnter: _ => logEnters.Add("enter"),
                            onExit: _ => logEnters.Add("enter"),
                            cursor: SystemMouseCursors.Click)),
                    new SizedBox(width: 50.0, height: 50.0),
                ]))));

        // Move to the mouse region inside the first box.
        gesture.MoveTo(new Offset(40.0, 5.0));

        Assert.Equal((string[])["enter"], logEnters);
        Assert.Empty(logExits);
        Assert.NotEmpty(logCursors);
        Assert.Equal(SystemMouseCursors.Click, RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));
        logEnters.Clear();
        logExits.Clear();
        logCursors.Clear();

        // Move MouseRegion to the second box while resizing them so that the
        // mouse is still on the MouseRegion
        tester.PumpWidget(new Scaffold(topLeft: new SizedBox(
            width: 100.0,
            height: 50.0,
            child: new Row(
                children:
                [
                    new SizedBox(width: 30.0, height: 50.0),
                    new SizedBox(
                        width: 70.0,
                        height: 50.0,
                        child: new MouseRegion(
                            key: key,
                            onEnter: _ => logEnters.Add("enter"),
                            onExit: _ => logEnters.Add("enter"),
                            cursor: SystemMouseCursors.Click)),
                ]))));

        Assert.Empty(logEnters);
        Assert.Empty(logExits);
        Assert.Empty(logCursors);
        Assert.Equal(SystemMouseCursors.Click, RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));
    }

    [Fact(DisplayName = "Handle mouse events should ignore the detached MouseTrackerAnnotation")]
    public void HandleMouseEventsShouldIgnoreTheDetachedMouseTrackerAnnotation()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new DefaultTextStyle(
            style: new TextStyle(FontSize: 14.0),
            child: new Draggable<int>(
                feedback: new Container(width: 20.0, height: 20.0, color: new Color(0xFF0000FF)),
                childWhenDragging: new Container(width: 20.0, height: 20.0, color: new Color(0xFFFFFF00)),
                child: new GestureDetector(onTap: () => { }, child: new Text("Drag me")))))));

        // Long press the button with mouse.
        Offset textFieldPos = tester.GetCenter(Find.ByType<Text>());
        TestGesture gesture = tester.StartGesture(textFieldPos, kind: PointerDeviceKind.Mouse);
        tester.Pump(TimeSpan.FromSeconds(2));
        tester.PumpAndSettle();

        // Drag the Draggable Widget will replace the child with [childWhenDragging].
        gesture.MoveBy(new Offset(10.0, 10.0));
        tester.Pump();
        // Trigger detach the button.
        // Continue drag mouse should not trigger any assert.
        gesture.MoveBy(new Offset(10.0, 10.0));

        // Dispose gesture
        gesture.Cancel();
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "stylus input works")]
    public void StylusInputWorks()
    {
        using FrameworkDartTester tester = CreateTester();
        bool onEnter = false;
        bool onExit = false;
        bool onHover = false;
        tester.PumpWidget(new TestWidgetsApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new MouseRegion(
                onEnter: _ => onEnter = true,
                onExit: _ => onExit = true,
                onHover: _ => onHover = true,
                child: new SizedBox(width: 10.0, height: 10.0)))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Stylus);
        gesture.AddPointer(location: new Offset(20.0, 20.0));
        tester.Pump();

        Assert.False(onEnter);
        Assert.False(onHover);
        Assert.False(onExit);

        gesture.MoveTo(new Offset(5.0, 5.0));
        tester.Pump();

        Assert.True(onEnter);
        Assert.True(onHover);
        Assert.False(onExit);

        gesture.MoveTo(new Offset(20.0, 20.0));
        tester.Pump();

        Assert.True(onEnter);
        Assert.True(onHover);
        Assert.True(onExit);
    }

    private sealed class HoverClient : StatefulWidget
    {
        public Action<bool>? OnHover { get; }

        public Widget? Child { get; }

        public Action? OnEnter { get; }

        public Action? OnExit { get; }

        public HoverClient(
            Key? key = null,
            Action<bool>? onHover = null,
            Widget? child = null,
            Action? onEnter = null,
            Action? onExit = null) : base(key: key)
        {
            OnHover = onHover;
            Child = child;
            OnEnter = onEnter;
            OnExit = onExit;
        }

        public override State CreateState() => new HoverClientState();
    }

    private sealed class HoverClientState : State<HoverClient>
    {
        private void OnExit(PointerExitEvent details)
        {
            Widget.OnExit?.Invoke();
            Widget.OnHover?.Invoke(false);
        }

        private void OnEnter(PointerEnterEvent details)
        {
            Widget.OnEnter?.Invoke();
            Widget.OnHover?.Invoke(true);
        }

        public override Widget Build(BuildContext context)
        {
            return new MouseRegion(onEnter: OnEnter, onExit: OnExit, child: Widget.Child);
        }
    }

    private sealed class HoverFeedback : StatefulWidget
    {
        public Action? OnEnter { get; }

        public Action? OnExit { get; }

        public HoverFeedback(Key? key = null, Action? onEnter = null, Action? onExit = null) : base(key: key)
        {
            OnEnter = onEnter;
            OnExit = onExit;
        }

        public override State CreateState() => new HoverFeedbackState();
    }

    private sealed class HoverFeedbackState : State<HoverFeedback>
    {
        private bool _hovering = false;

        public override Widget Build(BuildContext context)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new HoverClient(
                    onHover: hovering => SetState(() => _hovering = hovering),
                    onEnter: Widget.OnEnter,
                    onExit: Widget.OnExit,
                    child: new Text(_hovering ? "HOVERING" : "not hovering")));
        }
    }

    private sealed class Scaffold : StatelessWidget
    {
        public Widget? TopLeft { get; }

        public Widget? Background { get; }

        public Scaffold(Widget? topLeft = null, Widget? background = null)
        {
            TopLeft = topLeft;
            Background = background;
        }

        public override Widget Build(BuildContext context)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Stack(
                    children:
                    [
                        .. Background is null ? (Widget[])[] : [Background],
                        new Align(alignment: Alignment.TopLeft, child: TopLeft),
                    ]));
        }
    }

    private sealed class DelegatedPainter : CustomPainter
    {
        public Key? Key { get; }

        public Action OnPaint { get; }

        public DelegatedPainter(Action onPaint, Key? key = null)
        {
            Key = key;
            OnPaint = onPaint;
        }

        public override void Paint(Canvas canvas, Size size)
        {
            OnPaint();
        }

        public override bool ShouldRepaint(CustomPainter oldDelegate) => !(oldDelegate is DelegatedPainter
            && Key == ((DelegatedPainter)oldDelegate).Key);
    }

    private sealed class HoverClientWithClosures : StatefulWidget
    {
        public HoverClientWithClosures()
        {
        }

        public override State CreateState() => new HoverClientWithClosuresState();
    }

    private sealed class HoverClientWithClosuresState : State<HoverClientWithClosures>
    {
        private bool _hovering = false;

        public override Widget Build(BuildContext context)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MouseRegion(
                    onEnter: _ => SetState(() => _hovering = true),
                    onExit: _ => SetState(() => _hovering = false),
                    child: new Text(_hovering ? "HOVERING" : "not hovering")));
        }
    }

    private sealed class ColumnContainer : StatelessWidget
    {
        public List<Widget> Children { get; }

        public ColumnContainer(List<Widget> children)
        {
            Children = children;
        }

        public override Widget Build(BuildContext context)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Column(crossAxisAlignment: CrossAxisAlignment.Start, children: Children));
        }
    }
}
