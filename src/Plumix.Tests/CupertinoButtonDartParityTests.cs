using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/button_test.dart (cupertino_ui 1.1.7): the gesture, keyboard and mouse cases;
// sizes, colors, styles and semantics are in CupertinoButtonTests.

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoButtonDartParityTests : CupertinoDartTestBase
{
    private static Finder Button => Find.ByType<CupertinoButton>();

    private double Opacity =>
        Tester.Widget<FadeTransition>(Find.Descendant(of: Button, matching: Find.ByType<FadeTransition>()))
            .Opacity.Value;

    private static Widget Boilerplate(Widget child) =>
        new Directionality(TextDirection.Ltr, new Center(child: child));

    [Fact(DisplayName = "Button takes taps")]
    public void TakesTaps()
    {
        bool value = false;
        Tester.PumpWidget(new StatefulBuilder((_, setState) => Boilerplate(new CupertinoButton(
            child: new Text("Tap me"),
            onPressed: () => setState(() => value = true)))));
        Assert.False(value);
        // No animating by default.
        Assert.Equal(0, SchedulerBinding.Instance.TransientCallbackCount);

        Tester.Tap(Button);
        Assert.True(value);
        // Animates.
        Assert.Equal(1, SchedulerBinding.Instance.TransientCallbackCount);
    }

    [Fact(DisplayName = "Disabled button doesn't animate")]
    public void DisabledDoesNotAnimate()
    {
        Tester.PumpWidget(Boilerplate(new CupertinoButton(child: new Text("Tap me"), onPressed: null)));
        Assert.Equal(0, SchedulerBinding.Instance.TransientCallbackCount);
        Tester.Tap(Button);
        // Still doesn't animate.
        Assert.Equal(0, SchedulerBinding.Instance.TransientCallbackCount);
    }

    [Fact(DisplayName = "Enabled button animates")]
    public void EnabledAnimates()
    {
        Tester.PumpWidget(Boilerplate(new CupertinoButton(child: new Text("Tap me"), onPressed: () => { })));
        Tester.Tap(Button);
        // Enter animation.
        Tester.Pump();
        (double Milliseconds, double Opacity)[] steps =
            [(50, 0.403), (100, 0.400), (50, 0.650), (50, 0.894), (50, 0.988), (50, 1.0)];
        foreach ((double milliseconds, double opacity) in steps)
        {
            Tester.Pump(Ms(milliseconds));
            Close(opacity, Opacity, 0.001);
        }
    }

    [Fact(DisplayName = "OnLongPress works!")]
    public void OnLongPressWorks()
    {
        bool value = false;
        Tester.PumpWidget(Boilerplate(new CupertinoButton(
            child: new Text("XXXX"),
            onPressed: null,
            onLongPress: () => value = !value)));
        Tester.PumpAndSettle();
        Tester.LongPress(Button);
        Tester.PumpAndSettle();
        Assert.True(value);
        Tester.LongPress(Button);
        Tester.PumpAndSettle();
        Assert.False(value);
    }

    [DebugOnlyFact(DisplayName = "Hovering over Cupertino button updates cursor to clickable on Web")]
    public void HoverCursor()
    {
        Tester.PumpWidget(new CupertinoApp(
            home: new Center(child: CupertinoButton.Filled(child: new Text("Tap me"), onPressed: () => { }))));
        TestGesture gesture = AddMouse();
        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));
        gesture.MoveTo(Tester.GetCenter(Button));
        Tester.PumpAndSettle();
        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));
    }

    [Fact(DisplayName = "CupertinoButton.onFocusChange callback")]
    public void OnFocusChange()
    {
        FocusNode focusNode = NewFocusNode();
        bool focused = false;
        Tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoButton(
            onPressed: () => { },
            focusNode: focusNode,
            onFocusChange: value => focused = value,
            child: new Text("Tap me")))));

        focusNode.RequestFocus();
        Tester.Pump();
        Assert.True(focused);
        Assert.True(focusNode.HasFocus);

        focusNode.Unfocus();
        Tester.Pump();
        Assert.False(focused);
        Assert.False(focusNode.HasFocus);
    }

    [Fact(DisplayName = "Button can be activated by keyboard shortcuts")]
    public void KeyboardShortcuts()
    {
        AlwaysShowFocusHighlights();
        bool value = true;
        Tester.PumpWidget(new CupertinoApp(home: new Center(child: new StatefulBuilder((_, setState) =>
            new CupertinoButton(
                onPressed: () => setState(() => value = !value),
                autofocus: true,
                child: new Text("Tap me"))))));
        Tester.Pump();
        Tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        Tester.Pump();
        Assert.False(value);
        Tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        Tester.Pump();
        Assert.True(value);
        Tester.SendKeyEvent(LogicalKeyboardKey.Space);
        Tester.Pump();
        Assert.False(value);
        Tester.SendKeyEvent(LogicalKeyboardKey.Space);
        Tester.Pump();
        Assert.True(value);
    }

    [Theory(DisplayName = "Press and move on button and animation works")]
    [MemberData(nameof(AllPlatforms))]
    public void PressAndMove(TargetPlatform platform)
    {
        SetPlatform(platform);
        Tester.PumpWidget(Boilerplate(new CupertinoButton(onPressed: () => { }, child: new Text("Tap me"))));
        TestGesture gesture = StartGesture(Tester.GetTopLeft(Button));
        Tester.PumpAndSettle();
        Assert.Equal(0.4, Opacity);

        double moveDistance = CupertinoButton.TapMoveSlop();
        gesture.MoveBy(new Offset(0, -moveDistance + 1));
        Tester.PumpAndSettle();
        Assert.Equal(0.4, Opacity);

        gesture.MoveBy(new Offset(0, -2));
        Tester.PumpAndSettle();
        Assert.Equal(1.0, Opacity);

        gesture.MoveBy(new Offset(0, 1));
        Tester.PumpAndSettle();
        Assert.Equal(0.4, Opacity);
        gesture.Up();
        Tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Drag outside button within ListView does not leave the button pressed")]
    public void DragOutsideWithinListView()
    {
        Tester.PumpWidget(new Directionality(TextDirection.Ltr, new MediaQuery(
            data: new MediaQueryData(),
            child: new Center(child: new ListView(
                children: [new CupertinoButton(onPressed: () => { }, child: new Text("Tap me"))])))));
        TestGesture gesture = Tester.CreateGesture(PointerDeviceKind.Touch);
        gesture.Down(Tester.GetTopLeft(Button));
        gesture.MoveBy(new Offset(1, 1));
        gesture.MoveBy(new Offset(0, -CupertinoButton.TapMoveSlop() - 5));
        Tester.PumpAndSettle();
        Assert.Equal(1.0, Opacity);
        gesture.Up();
    }

    [Fact(DisplayName = "onPressed trigger takes into account MoveSlop.")]
    public void OnPressedTakesMoveSlopIntoAccount()
    {
        bool value = false;
        Tester.PumpWidget(Boilerplate(new CupertinoButton(onPressed: () => value = true, child: new Text("Tap me"))));

        TestGesture gesture = StartGesture(Tester.GetCenter(Button));
        gesture.MoveTo(Tester.GetRect(Button).BottomRight + new Offset(0, CupertinoButton.TapMoveSlop()));
        gesture.Up();
        Assert.False(value);

        gesture = StartGesture(Tester.GetTopLeft(Button));
        gesture.MoveTo(Tester.GetRect(Button).BottomRight + new Offset(0, CupertinoButton.TapMoveSlop()));
        gesture.MoveBy(new Offset(0, -1));
        gesture.Up();
        Assert.True(value);
    }

    [DebugOnlyFact(DisplayName = "Mouse cursor resolves in enabled/disabled/pressed/focused states")]
    public void MouseCursorStates()
    {
        FocusNode focusNode = NewFocusNode();
        AlwaysShowFocusHighlights();
        WidgetStateMouseCursor cursor = WidgetStateMouseCursor.ResolveWith(states =>
            states.Contains(WidgetState.Disabled) ? SystemMouseCursors.Forbidden
            : states.Contains(WidgetState.Pressed) ? SystemMouseCursors.Grab
            : states.Contains(WidgetState.Focused) ? SystemMouseCursors.Copy
            : SystemMouseCursors.Basic);

        Widget Build(bool enabled) => new CupertinoApp(home: new Center(child: new CupertinoButton(
            focusNode: focusNode,
            onPressed: enabled ? () => { } : null,
            mouseCursor: cursor,
            child: new Text("Tap Me"))));

        Tester.PumpWidget(Build(enabled: true));
        TestGesture gesture = Tester.CreateGesture(PointerDeviceKind.Mouse);
        gesture.AddPointer(Tester.GetCenter(Button));
        Tester.Pump();
        gesture.MoveTo(Tester.GetCenter(Button));
        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));

        Tester.PumpWidget(Build(enabled: false));
        gesture.MoveTo(Tester.GetCenter(Button));
        Assert.Equal(SystemMouseCursors.Forbidden, ActiveCursor(gesture));

        Tester.PumpWidget(Build(enabled: true));
        focusNode.RequestFocus();
        Tester.Pump();
        Assert.Equal(SystemMouseCursors.Copy, ActiveCursor(gesture));

        focusNode.Unfocus();
        gesture.Down(Tester.GetCenter(Button));
        Tester.Pump();
        Assert.Equal(SystemMouseCursors.Grab, ActiveCursor(gesture));
        gesture.Up();
        gesture.RemovePointer();
    }
}
