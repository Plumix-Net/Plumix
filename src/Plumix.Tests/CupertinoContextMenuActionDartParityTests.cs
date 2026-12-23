using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/context_menu_action_test.dart (cupertino_ui 1.1.7).

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoContextMenuActionDartParityTests : CupertinoDartTestBase
{
    private static Finder Action => Find.ByType<CupertinoContextMenuAction>();

    private TextStyle ActionTextStyle => Tester.Widget<DefaultTextStyle>(
        Find.Descendant(of: Action, matching: Find.ByType<DefaultTextStyle>())).Style;

    private Color? IconColor =>
        Tester.Widget<Icon>(Find.Descendant(of: Action, matching: Find.ByType<Icon>())).Color;

    private void PumpAction(
        Action? onPressed = null,
        bool isDestructiveAction = false,
        bool isDefaultAction = false,
        Brightness brightness = Brightness.Light) => Tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(brightness: brightness),
            home: new CupertinoPageScaffold(child: new Center(child: new CupertinoContextMenuAction(
                key: new UniqueKey(),
                onPressed: onPressed,
                trailingIcon: CupertinoIcons.Home,
                isDestructiveAction: isDestructiveAction,
                isDefaultAction: isDefaultAction,
                child: new Text("I am a CupertinoContextMenuAction"))))));

    [Fact(DisplayName = "responds to taps")]
    public void RespondsToTaps()
    {
        bool wasPressed = false;
        PumpAction(onPressed: () => wasPressed = true);
        Assert.False(wasPressed);
        Tester.Tap(Action);
        Assert.True(wasPressed);
    }

    [Theory(DisplayName = "turns grey when pressed and held")]
    [InlineData(Brightness.Light, 0xFFF1F1F1, 0xFFDDDDDD)]
    [InlineData(Brightness.Dark, 0xFF212122, 0xFF3F3F40)]
    public void TurnsGreyWhenPressedAndHeld(Brightness brightness, uint background, uint pressed)
    {
        void Expect(uint color) =>
            PaintAssert.Paints(Action, PaintPattern.Paints.Rect(color: new Color(color)));

        PumpAction(brightness: brightness);
        Expect(background);
        TestGesture gesture = StartGesture(Tester.GetCenter(Action));
        Tester.Pump();
        Expect(pressed);
        gesture.Up();
        Tester.Pump();
        Expect(background);
    }

    [Theory(DisplayName = "icon and textStyle colors are correct out of the box / for destructive actions / textStyle "
        + "is correct for defaultAction for Brightness.light / Brightness.dark")]
    [InlineData(false, false, Brightness.Light)]
    [InlineData(true, false, Brightness.Light)]
    [InlineData(false, true, Brightness.Light)]
    [InlineData(false, true, Brightness.Dark)]
    public void TextStyleAndIconColor(bool destructive, bool isDefault, Brightness brightness)
    {
        PumpAction(isDestructiveAction: destructive, isDefaultAction: isDefault, brightness: brightness);
        CupertinoDynamicColor expected = destructive ? CupertinoColors.DestructiveRed : CupertinoColors.Label;
        Color resolved = expected.ResolveFrom(Tester.Element(Action));
        ColorMatchers.AssertSameColorAs(resolved, ActionTextStyle.Color);
        ColorMatchers.AssertSameColorAs(resolved, IconColor);
        Assert.Equal(isDefault ? FontWeight.W600 : FontWeight.W400, ActionTextStyle.FontWeight);
    }

    [DebugOnlyFact(DisplayName = "Hovering over Cupertino context menu action updates cursor to clickable on Web")]
    public void HoveringKeepsTheBasicCursor()
    {
        PumpAction();
        TestGesture gesture = AddMouse();
        gesture.MoveTo(Tester.GetCenter(Action));
        Tester.PumpAndSettle();
        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));
        PumpAction(onPressed: () => { });
        gesture.MoveTo(new Offset(10, 10));
        Tester.PumpAndSettle();
        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));
        gesture.MoveTo(Tester.GetCenter(Action));
        Tester.PumpAndSettle();
        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));
    }

    [Fact(DisplayName = "CupertinoContextMenuAction does not crash at zero area")]
    public void ZeroArea()
    {
        Tester.PumpWidget(new CupertinoApp(home: new Center(
            child: SizedBox.Shrink(child: new CupertinoContextMenuAction(child: new Text("X"))))));
        Assert.Equal(Size.Zero, Tester.GetSize(Action));
    }
}
