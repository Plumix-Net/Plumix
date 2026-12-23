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

// Dart parity source: flutter/packages/flutter/test/widgets/gesture_detector_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class GestureDetectorUpstreamDartParityTests : UpstreamDartTestBase
{
    private Offset _forcePressOffset = new Offset(400.0, 50.0);

    [Fact(DisplayName = "Uncontested scrolls start immediately")]
    public void UncontestedScrollsStartImmediately()
    {
        using FrameworkDartTester tester = CreateTester();
        bool didStartDrag = false;
        double? updatedDragDelta = null;
        bool didEndDrag = false;

        Widget widget = new GestureDetector(
            onVerticalDragStart: details => didStartDrag = true,
            onVerticalDragUpdate: details => updatedDragDelta = details.PrimaryDelta,
            onVerticalDragEnd: details => didEndDrag = true,
            child: new Container(color: new Color(0xFF00FF00)));

        tester.PumpWidget(widget);
        Assert.False(didStartDrag);
        Assert.Null(updatedDragDelta);
        Assert.False(didEndDrag);

        var firstLocation = new Offset(10.0, 10.0);
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        Assert.True(didStartDrag);
        didStartDrag = false;
        Assert.Null(updatedDragDelta);
        Assert.False(didEndDrag);

        var secondLocation = new Offset(10.0, 9.0);
        gesture.MoveTo(secondLocation);
        Assert.False(didStartDrag);
        Assert.Equal(-1.0, updatedDragDelta);
        updatedDragDelta = null;
        Assert.False(didEndDrag);

        gesture.Up();
        Assert.False(didStartDrag);
        Assert.Null(updatedDragDelta);
        Assert.True(didEndDrag);
        didEndDrag = false;

        tester.PumpWidget(new Container());
    }

    [Fact(DisplayName = "Match two scroll gestures in succession")]
    public void MatchTwoScrollGesturesInSuccession()
    {
        using FrameworkDartTester tester = CreateTester();
        int gestureCount = 0;
        double dragDistance = 0.0;

        var downLocation = new Offset(10.0, 10.0);
        var upLocation = new Offset(10.0, 50.0);
        // must be far enough to be more than kTouchSlop
        Widget widget = new GestureDetector(
            dragStartBehavior: DragStartBehavior.Down,
            onVerticalDragUpdate: details => dragDistance += details.PrimaryDelta ?? 0.0,
            onVerticalDragEnd: details => gestureCount += 1,
            onHorizontalDragUpdate: details =>
            {
                Assert.Fail("gesture should not match");
            },
            onHorizontalDragEnd: details =>
            {
                Assert.Fail("gesture should not match");
            },
            child: new Container(color: new Color(0xFF00FF00)));
        tester.PumpWidget(widget);

        TestGesture gesture = tester.StartGesture(downLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        gesture.MoveTo(upLocation);
        gesture.Up();

        gesture = tester.StartGesture(downLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        gesture.MoveTo(upLocation);
        gesture.Up();

        Assert.Equal(2, gestureCount);
        Assert.Equal(40.0 * 2.0, dragDistance);
        // delta between down and up, twice
        tester.PumpWidget(new Container());
    }

    [Fact(DisplayName = "Pan doesn't crash")]
    public void PanDoesntCrash()
    {
        using FrameworkDartTester tester = CreateTester();
        bool didStartPan = false;
        Offset? panDelta = null;
        bool didEndPan = false;

        tester.PumpWidget(new GestureDetector(
            onPanStart: details => didStartPan = true,
            onPanUpdate: details => panDelta = (panDelta ?? Offset.Zero) + details.Delta,
            onPanEnd: details => didEndPan = true,
            child: new Container(color: new Color(0xFF00FF00))));

        Assert.False(didStartPan);
        Assert.Null(panDelta);
        Assert.False(didEndPan);

        tester.DragFrom(new Offset(10.0, 10.0), new Offset(20.0, 30.0));

        Assert.True(didStartPan);
        Assert.Equal(20.0, panDelta!.Value.Dx);
        Assert.Equal(30.0, panDelta!.Value.Dy);
        Assert.True(didEndPan);
    }

    [Fact(DisplayName = "DragEndDetails returns the last known position")]
    public void DragEndDetailsReturnsTheLastKnownPosition()
    {
        using FrameworkDartTester tester = CreateTester();
        var updateOffset = new Offset(10.0, 10.0);
        var paddingOffset = EdgeInsets.All(10.0);
        Offset? endOffset = null;
        Offset? globalEndOffset = null;

        tester.PumpWidget(new Padding(
            insets: paddingOffset,
            child: new GestureDetector(
                onPanStart: details => { },
                onPanUpdate: details => updateOffset += details.Delta,
                onPanEnd: details =>
                {
                    endOffset = details.LocalPosition;
                    globalEndOffset = details.GlobalPosition;
                },
                child: new Container(color: new Color(0xFF00FF00)))));

        tester.DragFrom(new Offset(20.0, 20.0), new Offset(30.0, 40.0));

        Assert.NotNull(endOffset);
        Assert.Equal(endOffset, updateOffset);
        // Make sure details.globalPosition works correctly.
        Assert.Equal(
            globalEndOffset,
            new Offset(endOffset!.Value.Dx + paddingOffset.Left, endOffset!.Value.Dy + paddingOffset.Top));
    }

    [Theory(DisplayName = "Tap Empty")]
    [InlineData(PointerButtons.Primary)]
    [InlineData(PointerButtons.Secondary)]
    [InlineData(PointerButtons.Tertiary)]
    public void TapEmpty(PointerButtons variantButton)
    {
        using FrameworkDartTester tester = CreateTester();
        bool didTap = false;
        tester.PumpWidget(new Center(child: new GestureDetector(
            onTap: variantButton == PointerButtons.Primary ? () => didTap = true : null,
            onSecondaryTap: variantButton == PointerButtons.Secondary ? () => didTap = true : null,
            onTertiaryTapUp: variantButton == PointerButtons.Tertiary ? _ => didTap = true : null)));
        Assert.False(didTap);
        tester.TapAt(new Offset(10.0, 10.0), buttons: variantButton);
        Assert.True(didTap);
    }

    [Theory(DisplayName = "Tap Only container")]
    [InlineData(PointerButtons.Primary)]
    [InlineData(PointerButtons.Secondary)]
    [InlineData(PointerButtons.Tertiary)]
    public void OnlyContainer(PointerButtons variantButton)
    {
        using FrameworkDartTester tester = CreateTester();
        bool didTap = false;
        tester.PumpWidget(new Center(child: new GestureDetector(
            onTap: variantButton == PointerButtons.Primary ? () => didTap = true : null,
            onSecondaryTap: variantButton == PointerButtons.Secondary ? () => didTap = true : null,
            onTertiaryTapUp: variantButton == PointerButtons.Tertiary ? _ => didTap = true : null,
            child: new Container())));
        Assert.False(didTap);
        tester.TapAt(new Offset(10.0, 10.0));
        Assert.False(didTap);
    }

    [Theory(DisplayName = "Tap Tap down occurs after kPressTimeout")]
    [InlineData(PointerButtons.Primary)]
    [InlineData(PointerButtons.Secondary)]
    [InlineData(PointerButtons.Tertiary)]
    public void TapDownOccursAfterKPressTimeout(PointerButtons variantButton)
    {
        using FrameworkDartTester tester = CreateTester();
        int tapDown = 0;
        int tap = 0;
        int tapCancel = 0;
        int longPress = 0;

        tester.PumpWidget(new Container(
            alignment: Alignment.TopLeft,
            child: new Container(
                alignment: Alignment.Center,
                height: 100.0,
                color: new Color(0xFF00FF00),
                child: new RawGestureDetector(
                    behavior: HitTestBehavior.Translucent,
                    gestures: new Dictionary<Type, IGestureRecognizerFactory>
                    {
                        [typeof(LongPressGestureRecognizer)] =
                            new GestureRecognizerFactoryWithHandlers<LongPressGestureRecognizer>(
                            () => new LongPressGestureRecognizer(),
                            instance =>
                            {
                                instance.OnLongPress = variantButton == PointerButtons.Primary
                                    ? () => longPress += 1
                                    : null;
                                instance.OnSecondaryLongPress = variantButton == PointerButtons.Secondary
                                    ? () => longPress += 1
                                    : null;
                                instance.OnTertiaryLongPress = variantButton == PointerButtons.Tertiary
                                    ? () => longPress += 1
                                    : null;
                            }),
                    },
                    child: new GestureDetector(
                        onTapDown: variantButton == PointerButtons.Primary ? details => tapDown += 1 : null,
                        onSecondaryTapDown: variantButton == PointerButtons.Secondary ? details => tapDown += 1 : null,
                        onTertiaryTapDown: variantButton == PointerButtons.Tertiary ? details => tapDown += 1 : null,
                        onTap: variantButton == PointerButtons.Primary ? () => tap += 1 : null,
                        onSecondaryTap: variantButton == PointerButtons.Secondary ? () => tap += 1 : null,
                        onTertiaryTapUp: variantButton == PointerButtons.Tertiary ? details => tap += 1 : null,
                        onTapCancel: variantButton == PointerButtons.Primary ? () => tapCancel += 1 : null,
                        onSecondaryTapCancel: variantButton == PointerButtons.Secondary ? () => tapCancel += 1 : null,
                        onTertiaryTapCancel: variantButton == PointerButtons.Tertiary
                            ? () => tapCancel += 1
                            : null)))));

        // Pointer is dragged from the center of the 800x100 gesture detector
        // to a point (400,300) below it. This should never call onTap.
        void DragOut(TimeSpan timeout)
        {
            TestGesture gesture = tester.StartGesture(
                new Offset(400.0, 50.0),
                buttons: variantButton,
                kind: PointerDeviceKind.Touch);
            // If the timeout is less than kPressTimeout the recognizer will not
            // trigger any callbacks. If the timeout is greater than kLongPressTimeout
            // then onTapDown, onLongPress, and onCancel will be called.
            tester.Pump(timeout);
            gesture.MoveTo(new Offset(400.0, 300.0));
            gesture.Up();
        }

        DragOut(GestureConstants.PressTimeout * 0.5);
        // generates nothing
        Assert.Equal(0, tapDown);
        Assert.Equal(0, tapCancel);
        Assert.Equal(0, tap);
        Assert.Equal(0, longPress);

        DragOut(GestureConstants.PressTimeout);
        // generates tapDown, tapCancel
        Assert.Equal(1, tapDown);
        Assert.Equal(1, tapCancel);
        Assert.Equal(0, tap);
        Assert.Equal(0, longPress);

        DragOut(GestureConstants.LongPressTimeout);
        // generates tapDown, longPress, tapCancel
        Assert.Equal(2, tapDown);
        Assert.Equal(2, tapCancel);
        Assert.Equal(0, tap);
        Assert.Equal(1, longPress);
    }

    [Theory(DisplayName = "Tap Long Press Up Callback called after long press")]
    [InlineData(PointerButtons.Primary)]
    [InlineData(PointerButtons.Secondary)]
    [InlineData(PointerButtons.Tertiary)]
    public void LongPressUpCallbackCalledAfterLongPress(PointerButtons variantButton)
    {
        using FrameworkDartTester tester = CreateTester();
        int longPressUp = 0;

        tester.PumpWidget(new Container(
            alignment: Alignment.TopLeft,
            child: new Container(
                alignment: Alignment.Center,
                height: 100.0,
                color: new Color(0xFF00FF00),
                child: new RawGestureDetector(gestures: new Dictionary<Type, IGestureRecognizerFactory>
                {
                    [typeof(LongPressGestureRecognizer)] =
                        new GestureRecognizerFactoryWithHandlers<LongPressGestureRecognizer>(
                        () => new LongPressGestureRecognizer(),
                        instance =>
                        {
                            instance.OnLongPressUp = variantButton == PointerButtons.Primary
                                ? () => longPressUp += 1
                                : null;
                            instance.OnSecondaryLongPressUp = variantButton == PointerButtons.Secondary
                                ? () => longPressUp += 1
                                : null;
                            instance.OnTertiaryLongPressUp = variantButton == PointerButtons.Tertiary
                                ? () => longPressUp += 1
                                : null;
                        }),
                }))));

        void LongPress(TimeSpan timeout)
        {
            TestGesture gesture = tester.StartGesture(
                new Offset(400.0, 50.0),
                buttons: variantButton,
                kind: PointerDeviceKind.Touch);
            tester.Pump(timeout);
            gesture.Up();
        }

        LongPress(GestureConstants.LongPressTimeout + TimeSpan.FromSeconds(1));
        // To make sure the time for long press has occurred
        Assert.Equal(1, longPressUp);
    }

    [Fact(DisplayName = "Primary and secondary long press callbacks should work together in GestureDetector")]
    public void PrimaryAndSecondaryLongPressCallbacksShouldWorkTogetherInGestureDetector()
    {
        using FrameworkDartTester tester = CreateTester();
        bool primaryLongPress = false;
        bool secondaryLongPress = false;

        tester.PumpWidget(new Container(
            alignment: Alignment.TopLeft,
            child: new Container(
                alignment: Alignment.Center,
                height: 100.0,
                color: new Color(0xFF00FF00),
                child: new GestureDetector(
                    onLongPress: () => primaryLongPress = true,
                    onSecondaryLongPress: () => secondaryLongPress = true))));

        void LongPress(TimeSpan timeout, PointerButtons buttons)
        {
            TestGesture gesture = tester.StartGesture(
                new Offset(400.0, 50.0),
                buttons: buttons,
                kind: PointerDeviceKind.Touch);
            tester.Pump(timeout);
            gesture.Up();
        }

        // Adding a second to make sure the time for long press has occurred.
        LongPress(GestureConstants.LongPressTimeout + TimeSpan.FromSeconds(1), PointerButtons.Primary);
        Assert.True(primaryLongPress);

        LongPress(GestureConstants.LongPressTimeout + TimeSpan.FromSeconds(1), PointerButtons.Secondary);
        Assert.True(secondaryLongPress);
    }

    [Fact(DisplayName = "Force Press Callback called after force press")]
    public void ForcePressCallbackCalledAfterForcePress()
    {
        using FrameworkDartTester tester = CreateTester();
        int forcePressStart = 0;
        int forcePressPeaked = 0;
        int forcePressUpdate = 0;
        int forcePressEnded = 0;

        tester.PumpWidget(new Container(
            alignment: Alignment.TopLeft,
            child: new Container(
                alignment: Alignment.Center,
                height: 100.0,
                color: new Color(0xFF00FF00),
                child: new GestureDetector(
                    onForcePressStart: _ => forcePressStart += 1,
                    onForcePressEnd: _ => forcePressEnded += 1,
                    onForcePressPeak: _ => forcePressPeaked += 1,
                    onForcePressUpdate: _ => forcePressUpdate += 1))));
        int pointerValue = tester.NextPointer;

        TestGesture gesture = tester.CreateGesture();
        gesture.DownWithCustomEvent(
            _forcePressOffset,
            new PointerDownEvent(
                pointer: pointerValue,
                position: _forcePressOffset,
                pressure: 0.0,
                pressureMax: 6.0,
                pressureMin: 0.0));

        gesture.UpdateWithCustomEvent(new PointerMoveEvent(pointer: pointerValue, pressure: 0.3, pressureMin: 0.0));

        Assert.Equal(0, forcePressStart);
        Assert.Equal(0, forcePressPeaked);
        Assert.Equal(0, forcePressUpdate);
        Assert.Equal(0, forcePressEnded);

        gesture.UpdateWithCustomEvent(new PointerMoveEvent(pointer: pointerValue, pressure: 0.5, pressureMin: 0.0));

        Assert.Equal(1, forcePressStart);
        Assert.Equal(0, forcePressPeaked);
        Assert.Equal(1, forcePressUpdate);
        Assert.Equal(0, forcePressEnded);

        gesture.UpdateWithCustomEvent(new PointerMoveEvent(pointer: pointerValue, pressure: 0.6, pressureMin: 0.0));
        gesture.UpdateWithCustomEvent(new PointerMoveEvent(pointer: pointerValue, pressure: 0.7, pressureMin: 0.0));
        gesture.UpdateWithCustomEvent(new PointerMoveEvent(pointer: pointerValue, pressure: 0.2, pressureMin: 0.0));
        gesture.UpdateWithCustomEvent(new PointerMoveEvent(pointer: pointerValue, pressure: 0.3, pressureMin: 0.0));

        Assert.Equal(1, forcePressStart);
        Assert.Equal(0, forcePressPeaked);
        Assert.Equal(5, forcePressUpdate);
        Assert.Equal(0, forcePressEnded);

        gesture.UpdateWithCustomEvent(new PointerMoveEvent(pointer: pointerValue, pressure: 0.9, pressureMin: 0.0));

        Assert.Equal(1, forcePressStart);
        Assert.Equal(1, forcePressPeaked);
        Assert.Equal(6, forcePressUpdate);
        Assert.Equal(0, forcePressEnded);

        gesture.Up();

        Assert.Equal(1, forcePressStart);
        Assert.Equal(1, forcePressPeaked);
        Assert.Equal(6, forcePressUpdate);
        Assert.Equal(1, forcePressEnded);
    }

    [Fact(DisplayName = "Force Press Callback not called if long press triggered before force press")]
    public void ForcePressCallbackNotCalledIfLongPressTriggeredBeforeForcePress()
    {
        using FrameworkDartTester tester = CreateTester();
        int forcePressStart = 0;
        int longPressTimes = 0;

        tester.PumpWidget(new Container(
            alignment: Alignment.TopLeft,
            child: new Container(
                alignment: Alignment.Center,
                height: 100.0,
                color: new Color(0xFF00FF00),
                child: new GestureDetector(
                    onForcePressStart: _ => forcePressStart += 1,
                    onLongPress: () => longPressTimes += 1))));

        int pointerValue = tester.NextPointer;
        const double maxPressure = 6.0;

        TestGesture gesture = tester.CreateGesture();

        gesture.DownWithCustomEvent(
            _forcePressOffset,
            new PointerDownEvent(
                pointer: pointerValue,
                position: _forcePressOffset,
                pressure: 0.0,
                pressureMax: maxPressure,
                pressureMin: 0.0));

        gesture.UpdateWithCustomEvent(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(400.0, 50.0),
            pressure: 0.3,
            pressureMin: 0.0,
            pressureMax: maxPressure));

        Assert.Equal(0, forcePressStart);
        Assert.Equal(0, longPressTimes);

        // Trigger the long press.
        tester.Pump(GestureConstants.LongPressTimeout + TimeSpan.FromSeconds(1));

        Assert.Equal(1, longPressTimes);
        Assert.Equal(0, forcePressStart);

        // Failed attempt to trigger the force press.
        gesture.UpdateWithCustomEvent(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(400.0, 50.0),
            pressure: 0.5,
            pressureMin: 0.0,
            pressureMax: maxPressure));

        Assert.Equal(1, longPressTimes);
        Assert.Equal(0, forcePressStart);
    }

    [Fact(DisplayName = "Force Press Callback not called if drag triggered before force press")]
    public void ForcePressCallbackNotCalledIfDragTriggeredBeforeForcePress()
    {
        using FrameworkDartTester tester = CreateTester();
        int forcePressStart = 0;
        int horizontalDragStart = 0;

        tester.PumpWidget(new Container(
            alignment: Alignment.TopLeft,
            child: new Container(
                alignment: Alignment.Center,
                height: 100.0,
                color: new Color(0xFF00FF00),
                child: new GestureDetector(
                    onForcePressStart: _ => forcePressStart += 1,
                    onHorizontalDragStart: _ => horizontalDragStart += 1))));

        int pointerValue = tester.NextPointer;

        TestGesture gesture = tester.CreateGesture();

        gesture.DownWithCustomEvent(
            _forcePressOffset,
            new PointerDownEvent(
                pointer: pointerValue,
                position: _forcePressOffset,
                pressure: 0.0,
                pressureMax: 6.0,
                pressureMin: 0.0));

        gesture.UpdateWithCustomEvent(new PointerMoveEvent(pointer: pointerValue, pressure: 0.3, pressureMin: 0.0));

        Assert.Equal(0, forcePressStart);
        Assert.Equal(0, horizontalDragStart);

        // Trigger horizontal drag.
        gesture.MoveBy(new Offset(100.0, 0.0));

        Assert.Equal(1, horizontalDragStart);
        Assert.Equal(0, forcePressStart);

        // Failed attempt to trigger the force press.
        gesture.UpdateWithCustomEvent(new PointerMoveEvent(pointer: pointerValue, pressure: 0.5, pressureMin: 0.0));

        Assert.Equal(1, horizontalDragStart);
        Assert.Equal(0, forcePressStart);
    }

    [Fact(DisplayName = "default semantics tap")]
    public void DefaultSemanticsTap()
    {
        using FrameworkDartTester tester = CreateTester();
        TapDownDetails? receivedTapDownDetails = null;
        TapUpDetails? receivedTapUpDetails = null;
        bool tapped = false;
        SemanticsOwner semanticsOwner = tester.Binding.PipelineOwner.SemanticsOwner!;
        var key = new UniqueKey();
        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new RawGestureDetector(
            key: key,
            gestures: new Dictionary<Type, IGestureRecognizerFactory>
            {
                [typeof(TapGestureRecognizer)] = new GestureRecognizerFactoryWithHandlers<TapGestureRecognizer>(
                    () => new TapGestureRecognizer(postAcceptSlopTolerance: null),
                    instance =>
                    {
                        instance.OnTapDown = details => receivedTapDownDetails = details;
                        instance.OnTapUp = details => receivedTapUpDetails = details;
                        instance.OnTap = () => tapped = true;
                    }),
            },
            child: new SizedBox(width: 20.0, height: 20.0)))));
        SemanticsNode node = tester.Semantics.Find(Find.ByKey(key));
        Assert.True(node.GetSemanticsData().HasAction(SemanticsActions.Tap));

        semanticsOwner.PerformAction(node.Id, SemanticsActions.Tap);
        tester.Pump();
        Assert.Equal(new Offset(10.0, 10.0), receivedTapDownDetails!.LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), receivedTapDownDetails!.GlobalPosition);
        Assert.Equal(new Offset(10.0, 10.0), receivedTapUpDetails!.LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), receivedTapUpDetails!.GlobalPosition);
        Assert.True(tapped);
    }

    [Fact(DisplayName = "default semantics long press")]
    public void LongPress()
    {
        using FrameworkDartTester tester = CreateTester();
        LongPressDownDetails? receivedLongPressDownDetails = null;
        LongPressStartDetails? receivedLongPressStartDetails = null;
        LongPressEndDetails? receivedLongPressEndDetails = null;
        bool pressed = false;
        bool upped = false;
        SemanticsOwner semanticsOwner = tester.Binding.PipelineOwner.SemanticsOwner!;
        var key = new UniqueKey();
        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new RawGestureDetector(
            key: key,
            gestures: new Dictionary<Type, IGestureRecognizerFactory>
            {
                [typeof(LongPressGestureRecognizer)] =
                    new GestureRecognizerFactoryWithHandlers<LongPressGestureRecognizer>(
                    () => new LongPressGestureRecognizer(),
                    instance =>
                    {
                        instance.OnLongPressDown = details => receivedLongPressDownDetails = details;
                        instance.OnLongPressStart = details => receivedLongPressStartDetails = details;
                        instance.OnLongPressEnd = details => receivedLongPressEndDetails = details;
                        instance.OnLongPressUp = () => upped = true;
                        instance.OnLongPress = () => pressed = true;
                    }),
            },
            child: new SizedBox(width: 20.0, height: 20.0)))));
        SemanticsNode node = tester.Semantics.Find(Find.ByKey(key));
        Assert.True(node.GetSemanticsData().HasAction(SemanticsActions.LongPress));

        semanticsOwner.PerformAction(node.Id, SemanticsActions.LongPress);
        tester.Pump();
        Assert.Equal(new Offset(10.0, 10.0), receivedLongPressDownDetails!.Value.LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), receivedLongPressDownDetails!.Value.GlobalPosition);
        Assert.Equal(new Offset(10.0, 10.0), receivedLongPressStartDetails!.Value.LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), receivedLongPressStartDetails!.Value.GlobalPosition);
        Assert.Equal(new Offset(10.0, 10.0), receivedLongPressEndDetails!.Value.LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), receivedLongPressEndDetails!.Value.GlobalPosition);
        Assert.True(pressed);
        Assert.True(upped);
    }

    [Fact(DisplayName = "default semantics horizontal drag")]
    public void HorizontalDrag()
    {
        using FrameworkDartTester tester = CreateTester();
        DragDownDetails? receivedDragDownDetails = null;
        DragStartDetails? receivedDragStartDetails = null;
        DragUpdateDetails? receivedDragUpdateDetails = null;
        DragEndDetails? receivedDragEndDetails = null;
        SemanticsOwner semanticsOwner = tester.Binding.PipelineOwner.SemanticsOwner!;
        var key = new UniqueKey();
        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new RawGestureDetector(
            key: key,
            gestures: new Dictionary<Type, IGestureRecognizerFactory>
            {
                [typeof(HorizontalDragGestureRecognizer)] =
                    new GestureRecognizerFactoryWithHandlers<HorizontalDragGestureRecognizer>(
                    () => new HorizontalDragGestureRecognizer(),
                    instance =>
                    {
                        instance.OnDown = details => receivedDragDownDetails = details;
                        instance.OnStart = details => receivedDragStartDetails = details;
                        instance.OnUpdate = details => receivedDragUpdateDetails = details;
                        instance.OnEnd = details => receivedDragEndDetails = details;
                    }),
            },
            child: new SizedBox(width: 20.0, height: 20.0)))));
        SemanticsNode node = tester.Semantics.Find(Find.ByKey(key));
        Assert.True(node.GetSemanticsData().HasAction(SemanticsActions.ScrollRight));

        semanticsOwner.PerformAction(node.Id, SemanticsActions.ScrollRight);
        tester.Pump();
        Assert.Equal(new Offset(10.0, 10.0), receivedDragDownDetails!.Value.LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), receivedDragDownDetails!.Value.GlobalPosition);
        Assert.Equal(new Offset(10.0, 10.0), receivedDragStartDetails!.Value.LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), receivedDragStartDetails!.Value.GlobalPosition);
        Offset delta = receivedDragUpdateDetails!.Value.Delta;
        Offset local = new Offset(10.0, 10.0) + delta;
        RenderObject @object = tester.RenderObject<RenderObject>(Find.ByKey(key));
        Matrix4 transform = @object.GetTransformTo(null);
        Offset global = MatrixUtils.TransformPoint(transform, local);
        Assert.Equal(local, receivedDragEndDetails!.Value.LocalPosition);
        Assert.Equal(global, receivedDragEndDetails!.Value.GlobalPosition);
    }

    [Fact(DisplayName = "default semantics vertical drag")]
    public void VerticalDrag()
    {
        using FrameworkDartTester tester = CreateTester();
        DragDownDetails? receivedDragDownDetails = null;
        DragStartDetails? receivedDragStartDetails = null;
        DragUpdateDetails? receivedDragUpdateDetails = null;
        DragEndDetails? receivedDragEndDetails = null;
        SemanticsOwner semanticsOwner = tester.Binding.PipelineOwner.SemanticsOwner!;
        var key = new UniqueKey();
        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new RawGestureDetector(
            key: key,
            gestures: new Dictionary<Type, IGestureRecognizerFactory>
            {
                [typeof(VerticalDragGestureRecognizer)] =
                    new GestureRecognizerFactoryWithHandlers<VerticalDragGestureRecognizer>(
                    () => new VerticalDragGestureRecognizer(),
                    instance =>
                    {
                        instance.OnDown = details => receivedDragDownDetails = details;
                        instance.OnStart = details => receivedDragStartDetails = details;
                        instance.OnUpdate = details => receivedDragUpdateDetails = details;
                        instance.OnEnd = details => receivedDragEndDetails = details;
                    }),
            },
            child: new SizedBox(width: 20.0, height: 20.0)))));
        SemanticsNode node = tester.Semantics.Find(Find.ByKey(key));
        Assert.True(node.GetSemanticsData().HasAction(SemanticsActions.ScrollUp));

        semanticsOwner.PerformAction(node.Id, SemanticsActions.ScrollUp);
        tester.Pump();
        Assert.Equal(new Offset(10.0, 10.0), receivedDragDownDetails!.Value.LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), receivedDragDownDetails!.Value.GlobalPosition);
        Assert.Equal(new Offset(10.0, 10.0), receivedDragStartDetails!.Value.LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), receivedDragStartDetails!.Value.GlobalPosition);
        Offset delta = receivedDragUpdateDetails!.Value.Delta;
        Offset local = new Offset(10.0, 10.0) + delta;
        RenderObject @object = tester.RenderObject<RenderObject>(Find.ByKey(key));
        Matrix4 transform = @object.GetTransformTo(null);
        Offset global = MatrixUtils.TransformPoint(transform, local);
        Assert.Equal(local, receivedDragEndDetails!.Value.LocalPosition);
        Assert.Equal(global, receivedDragEndDetails!.Value.GlobalPosition);
    }

    [Fact(DisplayName = "default semantics pan")]
    public void DefaultSemanticsPan()
    {
        using FrameworkDartTester tester = CreateTester();
        DragDownDetails? receivedDragDownDetails = null;
        DragStartDetails? receivedDragStartDetails = null;
        DragUpdateDetails? receivedDragUpdateDetails = null;
        DragEndDetails? receivedDragEndDetails = null;
        SemanticsOwner semanticsOwner = tester.Binding.PipelineOwner.SemanticsOwner!;
        var key = new UniqueKey();
        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new RawGestureDetector(
            key: key,
            gestures: new Dictionary<Type, IGestureRecognizerFactory>
            {
                [typeof(PanGestureRecognizer)] = new GestureRecognizerFactoryWithHandlers<PanGestureRecognizer>(
                    () => new PanGestureRecognizer(),
                    instance =>
                    {
                        instance.OnDown = details => receivedDragDownDetails = details;
                        instance.OnStart = details => receivedDragStartDetails = details;
                        instance.OnUpdate = details => receivedDragUpdateDetails = details;
                        instance.OnEnd = details => receivedDragEndDetails = details;
                    }),
            },
            child: new SizedBox(width: 20.0, height: 20.0)))));
        SemanticsNode node = tester.Semantics.Find(Find.ByKey(key));
        Assert.True(node.GetSemanticsData().HasAction(SemanticsActions.ScrollRight));

        semanticsOwner.PerformAction(node.Id, SemanticsActions.ScrollRight);
        tester.Pump();
        Assert.Equal(new Offset(10.0, 10.0), receivedDragDownDetails!.Value.LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), receivedDragDownDetails!.Value.GlobalPosition);
        Assert.Equal(new Offset(10.0, 10.0), receivedDragStartDetails!.Value.LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), receivedDragStartDetails!.Value.GlobalPosition);
        Offset delta = receivedDragUpdateDetails!.Value.Delta;

        Assert.Equal(new Offset(10.0, 10.0) + delta, receivedDragEndDetails!.Value.LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0) + delta, receivedDragEndDetails!.Value.GlobalPosition);

        // scroll vertically
        receivedDragDownDetails = null;
        receivedDragStartDetails = null;
        receivedDragUpdateDetails = null;
        receivedDragEndDetails = null;

        Assert.True(node.GetSemanticsData().HasAction(SemanticsActions.ScrollUp));

        semanticsOwner.PerformAction(node.Id, SemanticsActions.ScrollUp);
        tester.Pump();
        Assert.Equal(new Offset(10.0, 10.0), receivedDragDownDetails!.Value.LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), receivedDragDownDetails!.Value.GlobalPosition);
        Assert.Equal(new Offset(10.0, 10.0), receivedDragStartDetails!.Value.LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), receivedDragStartDetails!.Value.GlobalPosition);
        delta = receivedDragUpdateDetails!.Value.Delta;
        Offset local = new Offset(10.0, 10.0) + delta;
        RenderObject @object = tester.RenderObject<RenderObject>(Find.ByKey(key));
        Matrix4 transform = @object.GetTransformTo(null);
        Offset global = MatrixUtils.TransformPoint(transform, local);
        Assert.Equal(local, receivedDragEndDetails!.Value.LocalPosition);
        Assert.Equal(global, receivedDragEndDetails!.Value.GlobalPosition);
    }

    [DebugOnlyFact(DisplayName =
        "RawGestureDetectorState's debugFillProperties should not show semantics when excludeFromSemantics is true")]
    public void ShouldNotShowSemanticsWhenExcludeFromSemanticsIsTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        var key = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new RawGestureDetector(
            key: key,
            semantics: new EmptySemanticsGestureDelegate(),
            excludeFromSemantics: true,
            child: new Container()));
        key.CurrentState!.DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(node => !node.IsFiltered(DiagnosticLevel.Info)).Select(
            node => node.ToString()).ToList();

        Assert.Equal((string[])["gestures: <none>", "excludeFromSemantics: true"], description);
    }

    [DebugOnlyFact(DisplayName =
        "RawGestureDetectorState's debugFillProperties error control test constructor duplicate drag recognizer")]
    public void ConstructorDuplicateDragRecognizer()
    {
        FlutterError error = null!;
        try
        {
            new GestureDetector(onVerticalDragStart: _ => { }, onHorizontalDragStart: _ => { }, onPanStart: _ => { });
        }
        catch (FlutterError e)
        {
            error = e;
        }
        finally
        {
            Assert.Equal(
                "FlutterError\n"
                    + "   Incorrect GestureDetector arguments.\n"
                    + "   Simultaneously having a vertical drag gesture recognizer, a\n"
                    + "   horizontal drag gesture recognizer, and a pan gesture recognizer\n"
                    + "   will result in the pan gesture recognizer being ignored, since\n"
                    + "   the other two will catch all drags.\n",
                error.ToStringDeep());
        }
    }

    [Fact(DisplayName = "supportedDevices update test")]
    public void SupportedDevicesUpdateTest()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/111716
        bool didStartPan = false;
        Offset? panDelta = null;
        bool didEndPan = false;
        Widget BuildFrame(HashSet<PointerDeviceKind>? supportedDevices)
        {
            return new GestureDetector(
                onPanStart: details => didStartPan = true,
                onPanUpdate: details => panDelta = (panDelta ?? Offset.Zero) + details.Delta,
                onPanEnd: details => didEndPan = true,
                supportedDevices: supportedDevices,
                child: new Container(color: new Color(0xFF00FF00)));
        }

        tester.PumpWidget(BuildFrame([PointerDeviceKind.Mouse]));

        Assert.False(didStartPan);
        Assert.Null(panDelta);
        Assert.False(didEndPan);

        tester.DragFrom(new Offset(10.0, 10.0), new Offset(20.0, 30.0), kind: PointerDeviceKind.Mouse);

        // Matching device should allow gesture.
        Assert.True(didStartPan);
        Assert.Equal(20.0, panDelta!.Value.Dx);
        Assert.Equal(30.0, panDelta!.Value.Dy);
        Assert.True(didEndPan);

        didStartPan = false;
        panDelta = null;
        didEndPan = false;

        tester.PumpWidget(BuildFrame([PointerDeviceKind.Stylus]));

        tester.DragFrom(new Offset(10.0, 10.0), new Offset(20.0, 30.0), kind: PointerDeviceKind.Mouse);
        // Non-matching device should not lead to any callbacks.
        Assert.False(didStartPan);
        Assert.Null(panDelta);
        Assert.False(didEndPan);

        tester.DragFrom(new Offset(10.0, 10.0), new Offset(20.0, 30.0), kind: PointerDeviceKind.Stylus);
        // Matching device should allow gesture.
        Assert.True(didStartPan);
        Assert.Equal(20.0, panDelta!.Value.Dx);
        Assert.Equal(30.0, panDelta!.Value.Dy);
        Assert.True(didEndPan);

        didStartPan = false;
        panDelta = null;
        didEndPan = false;

        // If set to null, events from all device types will be recognized
        tester.PumpWidget(BuildFrame(null));

        tester.DragFrom(new Offset(10.0, 10.0), new Offset(20.0, 30.0), kind: PointerDeviceKind.Unknown);
        Assert.True(didStartPan);
        Assert.Equal(20.0, panDelta!.Value.Dx);
        Assert.Equal(30.0, panDelta!.Value.Dy);
        Assert.True(didEndPan);
    }

    [Fact(DisplayName = "supportedDevices is respected")]
    public void SupportedDevicesIsRespected()
    {
        using FrameworkDartTester tester = CreateTester();
        bool didStartPan = false;
        Offset? panDelta = null;
        bool didEndPan = false;

        tester.PumpWidget(new GestureDetector(
            onPanStart: details => didStartPan = true,
            onPanUpdate: details => panDelta = (panDelta ?? Offset.Zero) + details.Delta,
            onPanEnd: details => didEndPan = true,
            supportedDevices: new HashSet<PointerDeviceKind>((PointerDeviceKind[])[PointerDeviceKind.Mouse]),
            child: new Container(color: new Color(0xFF00FF00))));

        Assert.False(didStartPan);
        Assert.Null(panDelta);
        Assert.False(didEndPan);

        tester.DragFrom(new Offset(10.0, 10.0), new Offset(20.0, 30.0), kind: PointerDeviceKind.Mouse);

        // Matching device should allow gesture.
        Assert.True(didStartPan);
        Assert.Equal(20.0, panDelta!.Value.Dx);
        Assert.Equal(30.0, panDelta!.Value.Dy);
        Assert.True(didEndPan);

        didStartPan = false;
        panDelta = null;
        didEndPan = false;

        tester.DragFrom(new Offset(10.0, 10.0), new Offset(20.0, 30.0), kind: PointerDeviceKind.Stylus);

        // Non-matching device should not lead to any callbacks.
        Assert.False(didStartPan);
        Assert.Null(panDelta);
        Assert.False(didEndPan);
    }

    [Fact(DisplayName = "DoubleTap onDoubleTap is called even if onDoubleTapDown has not been not provided")]
    public void OnDoubleTapIsCalledEvenIfOnDoubleTapDownHasNotBeenNotProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> log = [];
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new GestureDetector(
                onDoubleTap: () => log.Add("double-tap"),
                child: new Container(width: 100.0, height: 100.0, color: new Color(0xFF00FF00)))));

        tester.Tap(Find.ByType<Container>());
        tester.Pump(GestureConstants.DoubleTapMinTime);
        tester.Tap(Find.ByType<Container>());
        tester.PumpAndSettle();
        Assert.Equal((string[])["double-tap"], log);
    }

    [Fact(DisplayName = "DoubleTap onDoubleTapDown is called even if onDoubleTap has not been not provided")]
    public void OnDoubleTapDownIsCalledEvenIfOnDoubleTapHasNotBeenNotProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> log = [];
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new GestureDetector(
                onDoubleTapDown: _ => log.Add("double-tap-down"),
                child: new Container(width: 100.0, height: 100.0, color: new Color(0xFF00FF00)))));

        tester.Tap(Find.ByType<Container>());
        tester.Pump(GestureConstants.DoubleTapMinTime);
        tester.Tap(Find.ByType<Container>());
        tester.PumpAndSettle();
        Assert.Equal((string[])["double-tap-down"], log);
    }

    private sealed class EmptySemanticsGestureDelegate : SemanticsGestureDelegate
    {
        public override void AssignSemantics(RenderSemanticsGestureHandler renderObject)
        {
        }
    }
}
