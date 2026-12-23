// Dart parity source: cupertino_ui/test/dialog_test.dart, action_sheet_test.dart and popup_surface_test.dart
// (cupertino_ui 1.1.7). CupertinoDialogTests, CupertinoActionSheetTests and CupertinoDialogGestureTests cover the rest.

using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoDialogDartParityTests : CupertinoDartTestBase
{
    private static readonly string LongMessage = Repeat("Long message", 200);

    private static readonly Finder Modal = Find.ByType<ClipRSuperellipse>();

    private static string Repeat(string text, int count) => string.Concat(Enumerable.Repeat(text, count));

    private static Widget AppThatLaunchesDialog(WidgetBuilder dialogBuilder) =>
        new CupertinoApp(home: new Center(child: new Builder(builder: context => new CupertinoButton(
            onPressed: () => CupertinoDialogs.ShowCupertinoDialog<object?>(context, dialogBuilder),
            child: new Text("Go")))));

    private static Widget AppThatLaunchesActionSheet(
        WidgetBuilder sheetBuilder,
        Brightness brightness = Brightness.Light) =>
        new CupertinoApp(
            theme: new CupertinoThemeData(brightness: brightness),
            home: new Center(child: new Builder(builder: context => new CupertinoButton(
                onPressed: () => CupertinoDialogs.ShowCupertinoModalPopup<object?>(context, sheetBuilder),
                child: new Text("Go")))));

    private static Widget AlertAction(string text, Action? onPressed = null, bool destructive = false) =>
        new CupertinoDialogAction(new Text(text), onPressed: onPressed, isDestructiveAction: destructive);

    private static Widget SheetAction(string text, Action? onPressed = null) =>
        new CupertinoActionSheetAction(new Text(text), onPressed ?? (() => { }));

    /// <summary>The dialog or the action sheet with the same content and actions: the two Dart files mirror.</summary>
    private static Widget Launcher(
        bool sheet,
        Func<BuildContext, Func<string, Action?, Widget>, IReadOnlyList<Widget>> actions,
        Widget? title = null,
        Widget? message = null,
        ScrollController? controller = null) => sheet
        ? AppThatLaunchesActionSheet(context => new CupertinoActionSheet(
            title: title,
            message: message,
            actions: actions(context, SheetAction),
            actionScrollController: controller))
        : AppThatLaunchesDialog(context => new CupertinoAlertDialog(
            title: title,
            content: message,
            actions: actions(context, (text, onPressed) => AlertAction(text, onPressed)),
            actionScrollController: controller));

    private static Type ActionType(bool sheet) =>
        sheet ? typeof(CupertinoActionSheetAction) : typeof(CupertinoDialogAction);

    private Rect ActionRect(string text, bool sheet = false) =>
        Tester.GetRect(Find.WidgetWithText(ActionType(sheet), text));

    private Size ActionsSection => Tester.GetSize(Find.ByType<CupertinoAlertActionSection>());

    private Size SheetActionsSection => Tester.GetSize(Find.ByType<ActionSheetActionSection>());

    private static Widget Scaled(double scale, Widget child) =>
        MediaQuery.WithClampedTextScaling(child, minScaleFactor: scale, maxScaleFactor: scale);

    // TAPS

    // Flutter: 'Taps on button calls onPressed' (dialog: during the entrance animation)
    [Fact]
    public void TapsOnButtonCallOnPressedOnTheFirstFrame()
    {
        bool didDelete = false;
        Tester.PumpWidget(AppThatLaunchesDialog(context => new CupertinoAlertDialog(
            title: new Text("The title"),
            content: new Text("The content"),
            actions:
            [
                AlertAction("Cancel"),
                AlertAction(
                    "Delete",
                    () =>
                    {
                        didDelete = true;
                        Navigator.Pop(context);
                    },
                    destructive: true),
            ])));
        TapText("Go");
        Tester.Pump();
        Assert.False(didDelete);

        TapText("Delete");
        Tester.Pump();
        Assert.True(didDelete);
        Finds.Nothing(Find.Text("Delete"));
    }

    // Flutter: 'Taps on button calls onPressed' (sheet), 'Taps at the padding of buttons calls onPressed'
    [Theory]
    [InlineData(false, 0.0)]
    [InlineData(false, 20.0)]
    [InlineData(true, 0.0)]
    [InlineData(true, 20.0)]
    public void TapsOnAButtonOrItsPaddingCallOnPressed(bool sheet, double outside)
    {
        int presses = 0;
        Tester.PumpWidget(Launcher(sheet, (context, action) =>
        [
            action("One", () =>
            {
                presses += 1;
                Navigator.Pop(context);
            }),
        ]));
        TapText("Go");
        Tester.Pump();
        Tester.Pump(Seconds(1));
        Assert.Equal(0, presses);

        Tester.TapAt(outside == 0.0
            ? Tester.GetCenter(Find.Text("One"))
            : Tester.GetTopLeft(Find.Text("One")) - new Offset(outside, 0));
        Assert.Equal(1, presses);
        Tester.Pump();
        Tester.Pump(Seconds(1));
        Finds.Nothing(Find.Text("One"));
    }

    // Flutter: 'Can tap after scrolling' (both files)
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CanTapAfterScrolling(bool sheet)
    {
        int? wasPressed = null;
        Tester.PumpWidget(Launcher(sheet, (_, action) => Generate(20, action, index =>
        {
            Assert.Null(wasPressed);
            wasPressed = index;
        })));
        TapTextAndSettle("Go");
        Finds.Nothing(HitTestable(Find.Text("Button 19")));

        TestGesture gesture = Tester.StartGesture(Tester.GetCenter(Find.Text("Button 1")), PointerDeviceKind.Touch);
        Tester.PumpAndSettle();
        // The dragging gesture must be dispatched in at least two segments, the first past the slop.
        gesture.MoveBy(new Offset(0, -20));
        Tester.PumpAndSettle();
        gesture.MoveBy(new Offset(0, -1000));
        Tester.PumpAndSettle();
        gesture.Up();
        Tester.PumpAndSettle();
        Finds.One(HitTestable(Find.Text("Button 19")));

        TapTextAndSettle("Button 19");
        Assert.Equal(19, wasPressed);
    }

    private static IReadOnlyList<Widget> Generate(
        int count,
        Func<string, Action?, Widget> action,
        Action<int>? onPressed = null) => Enumerable.Range(0, count)
        .Select(index => action($"Button {index}", () => onPressed?.Invoke(index)))
        .ToList();

    // Flutter: 'Taps on a button can be slided to other buttons', 'Taps on the content can be slided to other buttons',
    // 'Taps on the barrier can not be slided to buttons' (both files)
    [Theory]
    [InlineData(false, "Two", 1)]
    [InlineData(false, "The title", 1)]
    [InlineData(false, "barrier", null)]
    [InlineData(true, "Two", 1)]
    [InlineData(true, "The title", 1)]
    [InlineData(true, "barrier", null)]
    public void TapsCanBeSlidedToOtherButtonsFromInsideOnly(bool sheet, string from, int? expected)
    {
        int? pressed = null;
        Tester.PumpWidget(Launcher(
            sheet,
            (context, action) =>
            [
                action("One", () =>
                {
                    Assert.Null(pressed);
                    pressed = 1;
                    Navigator.Pop(context);
                }),
                action("Two", () => pressed = 2),
            ],
            title: new Text("The title")));
        TapTextAndSettle("Go");
        Assert.Null(pressed);

        TestGesture gesture = Tester.StartGesture(
            from == "barrier" ? new Offset(100, 100) : Tester.GetCenter(Find.Text(from)),
            PointerDeviceKind.Touch);
        Tester.PumpAndSettle();
        gesture.MoveTo(Tester.GetCenter(Find.Text("One")));
        Tester.PumpAndSettle();
        gesture.Up();
        Assert.Equal(expected, pressed);
        Tester.PumpAndSettle();
        Assert.Equal(expected is null, Find.Text("One").HasFound);
    }

    // Flutter: 'Sliding taps can still yield to scrolling after horizontal movement' (both files)
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SlidingTapsCanStillYieldToScrollingAfterHorizontalMovement(bool sheet)
    {
        int? pressed = null;
        Tester.PumpWidget(Launcher(
            sheet,
            (_, action) => Generate(10, action, index =>
            {
                Assert.Null(pressed);
                pressed = index;
            }),
            message: new Text(LongMessage)));
        TapTextAndSettle("Go");

        TestGesture gesture = Tester.StartGesture(Tester.GetCenter(Find.Text("Button 0")), PointerDeviceKind.Touch);
        Tester.PumpAndSettle();
        // First a horizontal movement, then a vertical one.
        gesture.MoveBy(new Offset(-10, 2));
        gesture.MoveBy(new Offset(-100, 2));
        Tester.PumpAndSettle();
        gesture.MoveBy(new Offset(0, -40));
        gesture.MoveBy(new Offset(0, -1000));
        Tester.PumpAndSettle();
        // Stop scrolling: no button is triggered.
        gesture.Up();
        Tester.PumpAndSettle();

        TapText("Button 9");
        Assert.Equal(9, pressed);
    }

    // Flutter: 'Sliding taps is responsive even before the drag starts' (both files)
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SlidingTapsIsResponsiveEvenBeforeTheDragStarts(bool sheet)
    {
        int? pressed = null;
        Tester.PumpWidget(Launcher(
            sheet,
            (_, action) => Generate(10, action, index =>
            {
                Assert.Null(pressed);
                pressed = index;
            }),
            message: new Text(LongMessage)));
        TapTextAndSettle("Go");

        // The location right within the upper edge of button 1.
        Offset start = ActionRect("Button 1", sheet).TopLeft + new Offset(30, 5);
        Tester.TapAt(start);
        Assert.Equal(1, pressed);
        pressed = null;

        TestGesture gesture = Tester.StartGesture(start, PointerDeviceKind.Touch);
        Tester.PumpAndSettle();
        gesture.MoveBy(new Offset(0, -10));
        Tester.PumpAndSettle();
        gesture.Up();
        Tester.PumpAndSettle();
        Assert.Equal(0, pressed);
    }

    // Flutter: 'Sliding taps only recognizes the primary pointer' (both files)
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SlidingTapsOnlyRecognizesThePrimaryPointer(bool sheet)
    {
        int? pressed = null;
        Tester.PumpWidget(Launcher(
            sheet,
            (_, action) => Generate(8, action, index =>
            {
                Assert.Null(pressed);
                pressed = index;
            }),
            title: new Text("The title")));
        TapTextAndSettle("Go");

        TestGesture gesture1 = Tester.StartGesture(Tester.GetCenter(Find.Text("Button 0")), PointerDeviceKind.Touch);
        gesture1.MoveBy(new Offset(0, 20));
        Tester.PumpAndSettle();
        TestGesture gesture2 = Tester.StartGesture(Tester.GetCenter(Find.Text("Button 1")), PointerDeviceKind.Touch);
        gesture2.MoveBy(new Offset(0, 20));
        Tester.PumpAndSettle();
        gesture1.MoveTo(Tester.GetCenter(Find.Text("Button 2")));
        Tester.PumpAndSettle();
        gesture1.Up();
        Tester.PumpAndSettle();
        Assert.Equal(2, pressed);
        pressed = null;

        TapTextAndSettle("Button 3");
        Assert.Equal(3, pressed);
        pressed = null;

        gesture2.MoveTo(Tester.GetCenter(Find.Text("Button 4")));
        Tester.PumpAndSettle();
        gesture2.Up();
        Tester.PumpAndSettle();
        // Non-primary pointers should not trigger any actions.
        Assert.Null(pressed);
    }

    // Flutter: 'Non-primary pointers can trigger scroll' (both files)
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void NonPrimaryPointersCanTriggerScroll(bool sheet)
    {
        int? pressed = null;
        Tester.PumpWidget(Launcher(sheet, (_, action) => Generate(12, action, index => pressed = index)));
        TapTextAndSettle("Go");

        TestGesture gesture1 = Tester.StartGesture(Tester.GetCenter(Find.Text("Button 0")), PointerDeviceKind.Touch);
        Tester.PumpAndSettle();
        Assert.True(Tester.GetTopLeft(Find.Text("Button 11")).Dy > 400);

        TestGesture gesture2 = Tester.StartGesture(Tester.GetCenter(Find.Text("Button 1")), PointerDeviceKind.Touch);
        gesture2.MoveBy(new Offset(0, -20));
        gesture2.MoveBy(new Offset(0, -500));
        Tester.PumpAndSettle();
        Assert.True(Tester.GetTopLeft(Find.Text("Button 11")).Dy < 400);

        // Releasing the primary pointer does not trigger any actions: the scroll won.
        gesture1.Up();
        Tester.PumpAndSettle();
        Assert.Null(pressed);
        gesture2.Up();
    }

    // Flutter: 'Taps on legacy button calls onPressed and renders correctly' (both files)
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TapsOnLegacyButtonCallOnPressed(bool sheet)
    {
        bool wasPressed = false;
        Tester.PumpWidget(Launcher(sheet, (context, action) =>
        [
            new GestureDetector(
                onTap: () =>
                {
                    Assert.False(wasPressed);
                    wasPressed = true;
                    Navigator.Pop(context);
                },
                behavior: HitTestBehavior.Opaque,
                child: new ConstrainedBox(
                    new BoxConstraints(MinWidth: 0, MinHeight: 45),
                    child: new Container(
                        alignment: AlignmentDirectional.Center,
                        padding: EdgeInsets.Symmetric(vertical: 16.0, horizontal: 10.0),
                        child: new Text("Legacy")))),
            action("One", null),
            action("Two", null),
        ]));
        TapTextAndSettle("Go");
        Assert.False(wasPressed);

        TestGesture gesture = Tester.StartGesture(Tester.GetCenter(Find.Text("Legacy")), PointerDeviceKind.Touch);
        Tester.Pump(Seconds(1));
        Assert.False(wasPressed);
        gesture.Up();
        Tester.PumpAndSettle();
        Assert.True(wasPressed);
        Finds.Nothing(Find.Text("Legacy"));
    }

    // Flutter: 'Pressing on disabled buttons does not trigger highlight', the slide from the disabled one
    [Fact]
    public void ATapCanSlideFromADisabledButtonToAnEnabledOne()
    {
        bool pressedEnable = false;
        Tester.PumpWidget(AppThatLaunchesDialog(context => new CupertinoAlertDialog(actions:
        [
            AlertAction("Disabled"),
            AlertAction("Enabled", () => pressedEnable = true, destructive: true),
        ])));
        TapTextAndSettle("Go");
        TestGesture gesture = Tester.StartGesture(Tester.GetCenter(Find.Text("Disabled")), PointerDeviceKind.Touch);
        Tester.PumpAndSettle(Seconds(1));
        gesture.MoveTo(Tester.GetCenter(Find.Text("Enabled")));
        Tester.PumpAndSettle();
        Assert.False(pressedEnable);
        gesture.Up();
        Assert.True(pressedEnable);
    }

    // Flutter: 'Cancel button tap calls onPressed'
    [Fact]
    public void CancelButtonTapCallsOnPressed()
    {
        int presses = 0;
        Tester.PumpWidget(AppThatLaunchesActionSheet(context => new CupertinoActionSheet(
            cancelButton: SheetAction("Cancel", () =>
            {
                presses += 1;
                Navigator.Pop(context);
            }))));
        TapTextAndSettle("Go");
        TapText("Cancel");
        Assert.Equal(1, presses);
        Tester.Pump();
        Tester.Pump(Seconds(1));
        Finds.Nothing(Find.Text("Cancel"));
    }

    // BARRIER

    // Flutter: 'Dialog not barrier dismissible by default', 'Dialog configurable to be barrier dismissible'
    [Theory]
    [InlineData(null)]
    [InlineData(true)]
    public void DialogBarrierDismissible(bool? dismissible)
    {
        Tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoButton(
            onPressed: null,
            child: new Text("Go")))));
        BuildContext context = Tester.Element(Find.Text("Go"));
        Widget Builder(BuildContext _) => new Container(
            width: 100.0,
            height: 100.0,
            alignment: Alignment.Center,
            child: new Text("Dialog"));
        _ = dismissible is { } value
            ? CupertinoDialogs.ShowCupertinoDialog<object?>(context, Builder, barrierDismissible: value)
            : CupertinoDialogs.ShowCupertinoDialog<object?>(context, Builder);
        Tester.PumpAndSettle(Seconds(1));
        Finds.OneWidget(Find.Text("Dialog"));

        // Tap on the barrier.
        Tester.TapAt(new Offset(10.0, 10.0));
        Tester.PumpAndSettle(Seconds(1));
        Assert.Equal(dismissible is null, Find.Text("Dialog").HasFound);
    }

    // Flutter: 'Verify that a tap on modal barrier dismisses an action sheet',
    // 'Verify that a tap on title section (not buttons) does not dismiss an action sheet'
    [Fact]
    public void ATapOnTheBarrierDismissesAnActionSheetButATapOnTheTitleDoesNot()
    {
        Tester.PumpWidget(AppThatLaunchesActionSheet(_ => new CupertinoActionSheet(title: new Text("Action Sheet"))));
        TapText("Go");
        Tester.Pump();
        Tester.Pump(Seconds(5));
        Finds.OneWidget(Find.Text("Action Sheet"));

        TapText("Action Sheet");
        Tester.Pump();
        Finds.OneWidget(Find.Text("Action Sheet"));

        Tester.TapAt(new Offset(20.0, 20.0));
        Tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Action Sheet"));

        // On the very first frame of the entrance too.
        TapText("Go");
        Tester.Pump();
        Finds.OneWidget(Find.Text("Action Sheet"));
        Tester.TapAt(new Offset(20.0, 20.0));
        Tester.Pump();
        Finds.Nothing(Find.Text("Action Sheet"));
    }

    // Flutter: 'showCupertinoDialog - custom barrierLabel'
    [Fact]
    public void CustomBarrierLabelIsNotExposedWhenNotDismissible()
    {
        Tester.PumpWidget(new CupertinoApp(home: new Center(child: new Text("X"))));
        _ = CupertinoDialogs.ShowCupertinoDialog<object?>(
            Tester.Element(Find.Text("X")),
            _ => new CupertinoAlertDialog(title: new Text("Title"), actions: [AlertAction("Yes"), AlertAction("No")]),
            barrierLabel: "Custom label");
        Tester.PumpAndSettle();
        var semantics = new SemanticsTester(Tester);
        Assert.Empty(semantics.NodesWith(label: "Custom label"));
        semantics.Dispose();
    }

    // Flutter: 'showCupertinoDialog - custom barrierColor'
    [Fact]
    public void CustomBarrierColor()
    {
        var barrierColor = new Color(0xFFF44336);
        Tester.PumpWidget(new CupertinoApp(home: new Center(child: new Text("X"))));
        _ = CupertinoDialogs.ShowCupertinoDialog<object?>(
            Tester.Element(Find.Text("X")),
            context => new CupertinoAlertDialog(
                title: new Text("Title"),
                actions: [AlertAction("Yes"), AlertAction("No", () => Navigator.Pop(context))]),
            barrierColor: barrierColor);
        Tester.PumpAndSettle();
        Assert.Equal(barrierColor, Tester.Widget<ModalBarrier>(Find.ByType<ModalBarrier>().Last).Color);

        TapTextAndSettle("No");
        Finds.Nothing(Find.ByWidgetPredicate(
            widget => widget is ModalBarrier barrier && barrier.Color == barrierColor));
    }

    // DIALOG STYLES

    private TextStyle PumpActionStyle(Widget action, CupertinoThemeData? theme = null)
    {
        Widget child = new Directionality(TextDirection.Ltr, action);
        Tester.PumpWidget(theme is null ? child : new CupertinoTheme(theme, child));
        return Tester.Widget<DefaultTextStyle>(Find.ByType<DefaultTextStyle>()).Style;
    }

    // Flutter: 'Dialog destructive action style', 'Dialog default action style' (both), 'Dialog default and destructive
    // action styles', 'Dialog disabled action style', 'Dialog enabled action style': no MediaQuery and no theme above.
    [Fact]
    public void DialogActionStylesResolveWithoutAnApp()
    {
        TextStyle destructive = PumpActionStyle(new CupertinoDialogAction(new Text("Ok"), isDestructiveAction: true));
        ColorMatchers.AssertSameColorAs(CupertinoColors.SystemRed.Color, destructive.Color!.WithAlpha(255));

        TextStyle plain = PumpActionStyle(
            new CupertinoDialogAction(new Text("Ok")),
            new CupertinoThemeData(primaryColor: CupertinoColors.SystemGreen));
        ColorMatchers.AssertSameColorAs(CupertinoColors.SystemGreen.Color, plain.Color!.WithAlpha(255));
        Assert.Equal("CupertinoSystemText", plain.FontFamily);

        TextStyle isDefault = PumpActionStyle(new CupertinoDialogAction(new Text("Ok"), isDefaultAction: true));
        Assert.Equal(FontWeight.W600, isDefault.FontWeight);

        TextStyle both = PumpActionStyle(new CupertinoDialogAction(
            new Text("Ok"),
            isDefaultAction: true,
            isDestructiveAction: true));
        ColorMatchers.AssertSameColorAs(CupertinoColors.SystemRed.Color, both.Color!.WithAlpha(255));
        Assert.Equal(FontWeight.W600, both.FontWeight);

        TextStyle disabled = PumpActionStyle(new CupertinoDialogAction(new Text("Ok")));
        Assert.InRange(disabled.Color!.Opacity, 127 / 255.0, 128 / 255.0);
        TextStyle enabled = PumpActionStyle(new CupertinoDialogAction(new Text("Ok"), onPressed: () => { }));
        Assert.Equal(1.0, enabled.Color!.Opacity);
    }

    // Flutter: 'Dialog dark theme'
    [Fact]
    public void DialogDarkTheme()
    {
        PumpDarkDialog();
        RichText cancel = Tester.Widget<RichText>(
            Find.Descendant(of: Find.Text("Cancel"), matching: Find.ByType<RichText>()));
        ColorMatchers.AssertSameColorAs(new Color(0xFF0A84FF), cancel.Text.Style!.Color);
        PaintAssert.Paints(
            Find.ByType<CupertinoAlertDialog>(),
            PaintPattern.Paints.Rect(color: new Color(0xCC2D2D2D)));
    }

    private void PumpDarkDialog() => Tester.PumpWidget(new CupertinoApp(home: new MediaQuery(
        new MediaQueryData(PlatformBrightness: Brightness.Dark),
        new CupertinoAlertDialog(
            title: new Text("The Title"),
            content: new Text("Content"),
            actions:
            [
                new CupertinoDialogAction(new Text("Cancel"), onPressed: () => { }, isDefaultAction: true),
                new CupertinoDialogAction(new Text("OK")),
            ]))));

    // Flutter: 'CupertinoAlertDialog divider spans full width and applies color'
    [Fact]
    public void DialogDividerSpansFullWidthInTheDarkSeparatorColor()
    {
        PumpDarkDialog();
        Assert.Single(Tester.ElementList(Find.ByType<DecoratedBox>()), element =>
            ((DecoratedBox)element.Widget).Decoration is BoxDecoration { Color: { } color }
            && ColorMatchers.IsSameColorAs(color, CupertinoDynamicColor.Resolve(CupertinoColors.Separator, element))
            && Tester.GetSize(element) == new Size(270.0, 0.3));
    }

    // Flutter: 'Has semantic annotations'
    [Fact]
    public void DialogHasSemanticAnnotations()
    {
        Tester.PumpWidget(new CupertinoApp(home: new CupertinoAlertDialog(
            title: new Text("The Title"),
            content: new Text("Content"),
            actions: [AlertAction("Cancel"), AlertAction("OK")])));

        SemanticsMatchers.ExpectSemantics(
            Find.BySemanticsLabel("Alert"),
            SemanticsMatchers.ContainsSemantics(
                role: SemanticsRole.AlertDialog,
                namesRoute: true,
                scopesRoute: true,
                children:
                [
                    SemanticsMatchers.ContainsSemantics(hasImplicitScrolling: true, children:
                    [
                        SemanticsMatchers.ContainsSemantics(label: "The Title"),
                        SemanticsMatchers.ContainsSemantics(label: "Content"),
                    ]),
                    SemanticsMatchers.ContainsSemantics(hasImplicitScrolling: true, children:
                    [
                        SemanticsMatchers.ContainsSemantics(label: "Cancel", isButton: true),
                        SemanticsMatchers.ContainsSemantics(label: "OK", isButton: true),
                    ]),
                ]));
    }

    // Flutter: 'Check for Directionality'
    [Theory]
    [InlineData(TextDirection.Ltr)]
    [InlineData(TextDirection.Rtl)]
    public void SideBySideActionsFollowTheDirectionality(TextDirection direction)
    {
        Tester.PumpWidget(new CupertinoApp(home: new Directionality(
            direction,
            new CupertinoAlertDialog(actions:
            [
                new CupertinoDialogAction(new Text("No"), isDefaultAction: true),
                new CupertinoDialogAction(new Text("Yes")),
            ]))));
        Assert.Equal(
            direction == TextDirection.Ltr,
            Tester.GetCenter(Find.Text("Yes")).Dx > Tester.GetCenter(Find.Text("No")).Dx);
    }

    // DIALOG LAYOUT

    // Flutter: 'Message is scrollable, has correct padding with large text sizes'
    [Fact]
    public void MessageIsScrollableWithCorrectPaddingAtLargeTextSizes()
    {
        ScrollController scrollController = NewScrollController();
        Tester.PumpWidget(AppThatLaunchesDialog(_ => Scaled(3.0, new CupertinoAlertDialog(
            title: new Text("The Title"),
            content: new Text(Repeat("Very long content ", 20)),
            actions: [AlertAction("Cancel"), AlertAction("OK", destructive: true)],
            scrollController: scrollController))));
        TapTextAndSettle("Go");
        Assert.Equal(0.0, scrollController.Offset);
        scrollController.JumpTo(100.0);
        Assert.Equal(100.0, scrollController.Offset);
        // Set the scroll position back to zero.
        scrollController.JumpTo(0.0);
        Tester.PumpAndSettle();

        // The dialog's size is 310 wide in accessibility mode, and the full height minus the margins.
        Assert.Equal(new Size(310.0, 560.0 - (24.0 * 2)), Tester.GetSize(Modal));
        Assert.Equal(new Size(270.0, 132.0), Tester.GetSize(Find.Text("The Title")));
        Assert.Equal(new Offset(265.0, 80.0 + 24.0), Tester.GetTopLeft(Find.Text("The Title")));
        Assert.Equal(new Size(310.0, 148.0), ActionRect("Cancel").Size);
        Assert.Equal(new Size(310.0, 98.0), ActionRect("OK").Size);
    }

    // Flutter: 'Dialog respects small constraints.'
    [Fact]
    public void DialogRespectsSmallConstraints()
    {
        Tester.PumpWidget(AppThatLaunchesDialog(_ => new Center(child: new ConstrainedBox(
            BoxConstraints.Tight(new Size(200.0, 100.0)),
            child: new CupertinoAlertDialog(
                title: new Text("The Title"),
                content: new Text("The message"),
                actions: [AlertAction("Option 1"), AlertAction("Option 2"), AlertAction("Option 3")])))));
        TapText("Go");
        Tester.Pump();
        Assert.Equal(new Size(200.0 - (40.0 * 2), 100.0 - 40.0 - (24.0 * 2)), Tester.GetSize(Modal));
    }

    // Flutter: 'Button list is scrollable, has correct position with large text sizes.'
    [Fact]
    public void ButtonListIsScrollableWithCorrectPositionAtLargeTextSizes()
    {
        ScrollController controller = NewScrollController();
        Tester.PumpWidget(AppThatLaunchesDialog(_ => Scaled(3.0, new CupertinoAlertDialog(
            title: new Text("The title"),
            content: new Text("The content."),
            actions:
            [
                AlertAction("One"),
                AlertAction("Two"),
                AlertAction("Three"),
                AlertAction("Chocolate Brownies"),
                AlertAction("Cancel", destructive: true),
            ],
            actionScrollController: controller))));
        TapText("Go");
        Tester.Pump();
        Assert.Equal(0.0, controller.Offset);
        controller.JumpTo(100.0);
        Assert.Equal(100.0, controller.Offset);
        controller.JumpTo(0.0);

        (string Text, double Height)[] expected =
            [("One", 98.0), ("Two", 98.0), ("Three", 98.0), ("Chocolate Brownies", 248.0), ("Cancel", 148.0)];
        foreach ((string text, double height) in expected)
        {
            Close(400.0, ActionRect(text).Center.Dx);
            Close(height, Tester.GetSize(Find.WidgetWithText<CupertinoDialogAction>(text)).Height);
        }
    }

    // Flutter: 'Title Section is empty, Button section is not empty.'
    [Fact]
    public void TitleSectionIsEmpty()
    {
        Tester.PumpWidget(AppThatLaunchesDialog(context => MediaQuery.WithNoTextScaling(
            context,
            new CupertinoAlertDialog(actions: [AlertAction("One"), AlertAction("Two")]))));
        TapText("Go");
        Tester.Pump();
        // An empty content section does not render some empty space in the dialog.
        Assert.Equal(Tester.GetSize(Modal), ActionsSection);
        Assert.Equal(270.75, ActionRect("One").Top);
        Assert.Equal(ActionRect("Two").Height, ActionRect("One").Height);
    }

    // Flutter: 'Button section is empty, Title section is not empty.'
    [Fact]
    public void ButtonSectionIsEmpty()
    {
        Tester.PumpWidget(AppThatLaunchesDialog(context => MediaQuery.WithNoTextScaling(
            context,
            new CupertinoAlertDialog(title: new Text("The title"), content: new Text("The content.")))));
        TapText("Go");
        Tester.Pump();
        Assert.Equal(Tester.GetSize(Modal), Tester.GetSize(Find.ByType<CupertinoAlertContentSection>()));
    }

    private void OpenDialog(string message, double textScale, params Widget[] actions)
    {
        Tester.PumpWidget(AppThatLaunchesDialog(_ => Scaled(textScale, new CupertinoAlertDialog(
            title: new Text("The Title"),
            content: new Text(message),
            actions: actions))));
        TapTextAndSettle("Go");
    }

    // Flutter: 'Actions section height for 1 button is height of button.', '… for 2 side-by-side buttons is height of
    // tallest button.', '… for 2 stacked buttons with enough room is height of both buttons.'
    [Fact]
    public void ActionsSectionHeightWithEnoughRoom()
    {
        const double divider = 0.3;
        OpenDialog("The message", 1.0, AlertAction("OK"));
        Assert.Equal(ActionRect("OK").Size, ActionsSection);

        Tester.PumpWidget(new SizedBox());
        OpenDialog("The message", 1.0, AlertAction("OK"), AlertAction("Cancel", destructive: true));
        Close(ActionRect("OK").Width, ActionRect("Cancel").Width);
        Close(ActionsSection.Width, ActionRect("OK").Width + ActionRect("Cancel").Width + divider);
        Close(ActionsSection.Height, Math.Max(ActionRect("OK").Height, ActionRect("Cancel").Height));

        Tester.PumpWidget(new SizedBox());
        OpenDialog("The message", 1.0, AlertAction("OK"), AlertAction("This is too long to fit", destructive: true));
        Rect longButton = ActionRect("This is too long to fit");
        Close(ActionRect("OK").Width, longButton.Width);
        Close(ActionRect("OK").Width, ActionsSection.Width);
        Close(ActionRect("OK").Height + divider + longButton.Height, ActionsSection.Height);
    }

    // Flutter: 'Actions section height for 2 stacked buttons without enough room and regular font is 1.5 buttons
    // tall.', '… large accessibility font is 50% of dialog height.', '… for 3 buttons without
    // enough room is 1.5 buttons tall.'
    [Fact]
    public void ActionsSectionHeightWithoutEnoughRoom()
    {
        string message = Repeat("The message\n", 40);
        OpenDialog(message, 1.0, AlertAction("OK"), AlertAction("This is too long to fit", destructive: true));
        Close(67.8, ActionsSection.Height);

        Tester.PumpWidget(new SizedBox());
        OpenDialog(message, 1.0, AlertAction("Option 1"), AlertAction("Option 2"), AlertAction("Option 3"));
        Close(ActionRect("Option 1").Width, ActionRect("Option 2").Width);
        Close(ActionRect("Option 1").Width, ActionsSection.Width);
        Close(67.8, ActionsSection.Height);

        Tester.PumpWidget(new SizedBox());
        OpenDialog(
            Repeat("The message\n", 20),
            3.0,
            AlertAction("This button is multi line"),
            AlertAction("This button is multi line", destructive: true));
        // The two multiline buttons with large text are taller than 50% of the dialog height.
        Assert.Equal(280.0 - 24.0, ActionsSection.Height);
    }

    // Flutter: 'Actions section correctly renders overscrolls with very far scrolls' (both files)
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void VeryFarOverscrollsMoveTheButtonsOutOfTheModal(bool sheet)
    {
        Tester.PumpWidget(Launcher(
            sheet,
            (_, action) => Generate(4, action),
            message: new Text(Repeat("message", sheet ? 300 : 1000))));
        TapTextAndSettle("Go");

        TestGesture gesture = Tester.StartGesture(Tester.GetCenter(Find.Text("Button 0")), PointerDeviceKind.Touch);
        Tester.PumpAndSettle();
        // The button should be pressed now, since the scrolling gesture has not taken over.
        gesture.MoveBy(new Offset(0, 40));
        Tester.PumpAndSettle();
        // The scrolling gesture should take over now, and the first button is dragged out of the visible area.
        gesture.MoveBy(new Offset(0, 1000));
        Tester.PumpAndSettle();
        Assert.True(Tester.GetTopLeft(Find.Text("Button 0")).Dy > Tester.GetRect(Modal.First).Bottom);
        gesture.Up();
        Tester.PumpAndSettle();
    }

    // Flutter: 'Actions are accessible by key'
    [Fact]
    public void ActionsAreAccessibleByKey()
    {
        Tester.PumpWidget(AppThatLaunchesDialog(_ => new CupertinoAlertDialog(actions:
        [
            new CupertinoDialogAction(new Text("Option 1"), key: new ValueKey<string>("option_1")),
            new CupertinoDialogAction(new Text("Option 2"), key: new ValueKey<string>("option_2")),
        ])));
        TapText("Go");
        Tester.Pump();
        Finds.OneWidget(Find.ByKey(new ValueKey<string>("option_1")));
        Finds.OneWidget(Find.ByKey(new ValueKey<string>("option_2")));
        Finds.Nothing(Find.ByKey(new ValueKey<string>("option_3")));
    }

    // Flutter: 'Dialog widget insets by MediaQuery viewInsets'
    [Fact]
    public void DialogWidgetInsetsByMediaQueryViewInsets()
    {
        void Pump(EdgeInsets insets) => Tester.PumpWidget(new CupertinoApp(home: new MediaQuery(
            new MediaQueryData(ViewInsets: insets),
            new CupertinoAlertDialog(content: new Placeholder(fallbackHeight: 200.0)))));

        Pump(EdgeInsets.Zero);
        Rect withoutInsets = Tester.GetRect(Find.ByType<Placeholder>());

        // No change yet: the padding is animated.
        Pump(EdgeInsets.FromLTRB(40.0, 30.0, 20.0, 10.0));
        Assert.Equal(withoutInsets, Tester.GetRect(Find.ByType<Placeholder>()));

        // Once the animation settles the dialog is padded by the new viewInsets.
        Tester.Pump(Seconds(1));
        Assert.Equal(withoutInsets.Translate(10, 10), Tester.GetRect(Find.ByType<Placeholder>()));
    }

    // Flutter: 'CupertinoDialogRoute is state restorable'
    [Fact]
    public void CupertinoDialogRouteIsStateRestorable()
    {
        Finder dialog = Find.ByType<CupertinoAlertDialog>();
        Tester.PumpWidget(new CupertinoApp(
            restorationScopeId: "app",
            home: new Builder(builder: context => new CupertinoPageScaffold(
                navigationBar: new CupertinoNavigationBar(middle: new Text("Home")),
                child: new Center(child: new CupertinoButton(
                    onPressed: () => Navigator.Of(context).RestorablePush(RestorableDialogBuilder),
                    child: new Text("X")))))));
        Finds.Nothing(dialog);

        TapTextAndSettle("X");
        Finds.OneWidget(dialog);

        TestRestorationData restorationData = Tester.GetRestorationData();
        Tester.RestartAndRestore();
        Finds.OneWidget(dialog);

        // Tap on the barrier.
        Tester.TapAt(new Offset(10.0, 10.0));
        Tester.PumpAndSettle();
        Finds.Nothing(dialog);

        Tester.RestoreFrom(restorationData);
        Finds.OneWidget(dialog);
    }

    private static Route RestorableDialogBuilder(BuildContext context, object? arguments) =>
        new CupertinoDialogRoute<object?>(
            context: context,
            builder: _ => new CupertinoAlertDialog(
                title: new Text("Title"),
                content: new Text("Content"),
                actions: [AlertAction("Yes"), AlertAction("No")]));

    // Flutter: 'Conflicting scrollbars are not applied by ScrollBehavior to CupertinoAlertDialog' and
    // '… to CupertinoActionSheet'; '… scrollbars controllers should be different' (both files)
    [Theory]
    [MemberData(nameof(AllPlatforms))]
    public void ConflictingScrollbarsAreNotAppliedByScrollBehavior(TargetPlatform platform)
    {
        SetPlatform(platform);
        foreach (bool sheet in new[] { false, true })
        {
            Tester.PumpWidget(new SizedBox());
            Tester.PumpWidget(Launcher(
                sheet,
                (_, action) => [action("One", null), action("Two", null)],
                title: new Text("Test Title"),
                message: new Text("Test Content"),
                controller: NewScrollController()));
            TapText("Go");
            Tester.Pump();
            Finds.Nothing(Find.ByType<RawScrollbar>());
            Finds.NWidgets(Find.ByType<CupertinoScrollbar>(), 2);

            Tester.PumpWidget(new SizedBox());
            Tester.PumpWidget(Launcher(sheet, (_, action) => [action("OK", null)], message: new Text("Content")));
            TapText("Go");
            Tester.Pump();
            IReadOnlyList<CupertinoScrollbar> scrollbars =
                Tester.WidgetList<CupertinoScrollbar>(Find.ByType<CupertinoScrollbar>());
            Assert.Equal(2, scrollbars.Count);
            Assert.NotSame(scrollbars[0].Controller, scrollbars[1].Controller);
        }
    }

    // ANIMATIONS

    private void OpenDeletableDialog()
    {
        Tester.PumpWidget(AppThatLaunchesDialog(context => new CupertinoAlertDialog(
            title: new Text("The title"),
            content: new Text("The content"),
            actions:
            [
                AlertAction("Cancel"),
                AlertAction("Delete", () => Navigator.Pop(context), destructive: true),
            ])));
        TapText("Go");
        // Enter animation.
        Tester.Pump();
    }

    // Flutter: 'ScaleTransition animation for showCupertinoDialog()'
    [Fact]
    public void ScaleTransitionAnimationForShowCupertinoDialog()
    {
        OpenDeletableDialog();
        double Scale() => Tester.Widget<Transform>(Find.ByType<Transform>()).Matrix[0];
        Close(1.3, Scale(), 0.001);
        foreach (double expected in new[] { 1.205, 1.100, 1.043, 1.017, 1.006, 1.002 })
        {
            Tester.Pump(Ms(50));
            Close(expected, Scale(), 0.001);
        }

        TapText("Delete");
        Tester.Pump();
        Tester.Pump(Ms(50));
        // No scaling on exit animation.
        Finds.Nothing(Find.ByType<Transform>());
    }

    // Flutter: 'FadeTransition animation for showCupertinoDialog()'
    [Fact]
    public void FadeTransitionAnimationForShowCupertinoDialog()
    {
        OpenDeletableDialog();
        double Opacity() => Tester.FirstWidget<FadeTransition>(Find.Ancestor(
            of: Find.ByType<CupertinoAlertDialog>(),
            matching: Find.ByType<FadeTransition>())).Opacity.Value;
        foreach (double expected in new[] { 0.316, 0.665, 0.856, 0.942, 0.977, 0.991, 0.997 })
        {
            Tester.Pump(Ms(50));
            Close(expected, Opacity(), 0.001);
        }

        TapText("Delete");
        foreach (double expected in new[] { 0.997, 0.681, 0.333, 0.143, 0.057, 0.022 })
        {
            Tester.Pump(Ms(50));
            Close(expected, Opacity(), 0.001);
        }
    }

    // Flutter: 'Enter/exit animation is correct', 'Animation is correct if entering is canceled halfway': the state the
    // Dart tests check besides their goldens.
    [Theory]
    [InlineData(400)]
    [InlineData(200)]
    public void AnActionSheetIsGoneAfterItsExitAnimation(int enterMs)
    {
        Tester.PumpWidget(AppThatLaunchesActionSheet(_ => new CupertinoActionSheet(
            title: new Text("The title"),
            actions: [SheetAction("One")],
            cancelButton: SheetAction("Cancel"))));
        TapText("Go");
        PumpFrames(enterMs);
        Finds.OneWidget(Find.ByType<CupertinoActionSheet>());
        Tester.TapAt(new Offset(20.0, 20.0));
        PumpFrames(450);
        Finds.Nothing(Find.ByType<CupertinoActionSheet>());
    }

    private void PumpFrames(double milliseconds)
    {
        for (double elapsed = 0.0; elapsed <= milliseconds; elapsed += 16.683)
        {
            Tester.Pump(Ms(16.683));
        }
    }

    // DISPLAY FEATURES

    // Flutter: 'showCupertinoDialog avoids overlapping display features' group
    [Theory]
    [InlineData(1000.0, TextDirection.Ltr, 410.0, 800.0)]
    [InlineData(null, TextDirection.Rtl, 410.0, 800.0)]
    [InlineData(null, TextDirection.Ltr, 0.0, 390.0)]
    public void DialogAvoidsOverlappingDisplayFeatures(
        double? anchor,
        TextDirection direction,
        double left,
        double right)
    {
        Tester.PumpWidget(new CupertinoApp(
            builder: (_, child) => new MediaQuery(
                // Display has a vertical hinge down the middle.
                new MediaQueryData(
                    Size: new Size(800, 600),
                    DisplayFeatures:
                    [
                        new DisplayFeature(Rect.FromLTRB(390, 0, 410, 600), DisplayFeatureType.Hinge),
                    ]),
                new Directionality(direction, child!)),
            home: new Center(child: new Text("Test"))));
        _ = CupertinoDialogs.ShowCupertinoDialog<object?>(
            Tester.Element(Find.Text("Test")),
            _ => new Placeholder(),
            anchorPoint: anchor is { } dx ? new Offset(dx, 0) : null);
        Tester.PumpAndSettle();
        Assert.Equal(Rect.FromLTRB(left, 0.0, right, 600.0), Tester.GetRect(Find.ByType<Placeholder>()));
    }

    // CURSORS

    // Flutter: 'Hovering over Cupertino alert dialog action updates cursor to clickable on Web',
    // 'CupertinoDialogAction.mouseCursor can customize the mouse cursor', the two action sheet twins
    [DebugOnlyTheory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void ActionMouseCursor(bool sheet, bool custom)
    {
        MouseCursor? cursor = custom ? SystemMouseCursors.Grab : null;
        Tester.PumpWidget(Launcher(sheet, (_, _) =>
        [
            sheet
                ? new CupertinoActionSheetAction(new Text("One"), () => { }, mouseCursor: cursor)
                : new CupertinoDialogAction(new Text("One"), onPressed: () => { }, mouseCursor: cursor),
        ]));
        TapTextAndSettle("Go");
        TestGesture gesture = AddMouse();
        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));
        gesture.MoveTo(Tester.GetCenter(Find.Text("One")));
        Tester.PumpAndSettle();
        Assert.Equal(cursor ?? SystemMouseCursors.Basic, ActiveCursor(gesture));
    }

    // ZERO AREA

    // Flutter: 'CupertinoDialogAction does not crash at zero area', '… CupertinoPopupSurface …',
    // '… CupertinoAlertDialog …'
    [Fact]
    public void DoesNotCrashAtZeroArea()
    {
        foreach (Widget widget in new Widget[]
                 {
                     new CupertinoDialogAction(new Text("X")),
                     new CupertinoPopupSurface(new Text("X")),
                     new CupertinoAlertDialog(),
                 })
        {
            Tester.PumpWidget(new CupertinoApp(home: new Center(child: SizedBox.Shrink(child: widget))));
            Assert.Equal(Size.Zero, Tester.GetSize(Find.ByWidget(widget)));
        }
    }

    // Flutter: 'CupertinoActionSheetAction does not crash at zero area'
    [Fact]
    public void ActionSheetActionDoesNotCrashAtZeroArea()
    {
        Tester.View.PhysicalSize = Size.Zero;
        FocusNode focusNode = NewFocusNode();
        Tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoActionSheetAction(
            new Text("X"),
            () => { },
            focusNode: focusNode))));
        Assert.Equal(Size.Zero, Tester.GetSize(Find.ByType<CupertinoActionSheetAction>()));
        focusNode.RequestFocus();
        Tester.PumpAndSettle();
        Tester.View.ResetPhysicalSize();
    }

    // ACTION SHEET

    // Flutter: 'Action sheet destructive text style', 'Action sheet default text style': no MediaQuery above
    [Fact]
    public void ActionSheetActionStylesResolveWithoutAnApp()
    {
        TextStyle Pump(CupertinoActionSheetAction action)
        {
            Tester.PumpWidget(new Directionality(TextDirection.Ltr, action));
            return Tester.Widget<DefaultTextStyle>(Find.WidgetWithText<DefaultTextStyle>("Ok")).Style;
        }

        TextStyle destructive = Pump(
            new CupertinoActionSheetAction(new Text("Ok"), () => { }, isDestructiveAction: true));
        ColorMatchers.AssertSameColorAs(Color.FromARGB(255, 255, 59, 48), destructive.Color);
        TextStyle isDefault = Pump(new CupertinoActionSheetAction(new Text("Ok"), () => { }, isDefaultAction: true));
        Assert.Equal(FontWeight.W600, isDefault.FontWeight);
    }

    // Flutter: 'Action sheet dark mode'
    [Fact]
    public void ActionSheetFollowsAThemeChangeWhileOpen()
    {
        var brightness = new ValueNotifier<Brightness>(Brightness.Light);
        Tester.PumpWidget(AppThatLaunchesActionSheet(_ => new ValueListenableBuilder<Brightness>(
            brightness,
            (_, value, _) => new CupertinoTheme(
                new CupertinoThemeData(
                    brightness: value,
                    primaryColor: CupertinoDynamicColor.WithBrightnessAndContrast(
                        color: Color.FromARGB(255, 0, 122, 255),
                        darkColor: Color.FromARGB(255, 10, 132, 255),
                        highContrastColor: Color.FromARGB(255, 0, 64, 221),
                        darkHighContrastColor: Color.FromARGB(255, 64, 156, 255))),
                new CupertinoActionSheet(actions: [SheetAction("action")])))));
        TapText("Go");
        Tester.Pump();
        Color? ActionColor() => Tester.Widget<DefaultTextStyle>(Find.Descendant(
            of: Find.WidgetWithText<CupertinoActionSheetAction>("action"),
            matching: Find.ByType<DefaultTextStyle>())).Style.Color;
        ColorMatchers.AssertSameColorAs(Color.FromARGB(255, 0, 122, 255), ActionColor());

        brightness.Value = Brightness.Dark;
        Tester.Pump();
        ColorMatchers.AssertSameColorAs(Color.FromARGB(255, 10, 132, 255), ActionColor());
    }

    // Flutter: 'Button appearance is correct with text scaling'
    [Fact]
    public void ActionSheetButtonFontSizesWithTextScaling()
    {
        double[] bodySizes = [14, 15, 16, 17, 19, 21, 23, 28, 33, 40, 47, 53];
        double[] expected = [21, 21, 21, 21, 23, 24, 24, 28, 33, 40, 47, 53];
        for (int i = 0; i < bodySizes.Length; i += 1)
        {
            Tester.PumpWidget(new CupertinoApp(home: Scaled(
                bodySizes[i] / 17.0,
                new Center(child: SheetAction("Button")))));
            RichText text = Tester.Widget<RichText>(
                Find.Descendant(of: Find.Text("Button"), matching: Find.ByType<RichText>()));
            Close(expected[i], text.TextScaler.Scale(text.Text.Style!.FontSize!.Value), 0.001);
        }
    }

    private Rect SheetRect => Tester.GetRect(Find.ByType<CupertinoActionSheet>());

    // Flutter: 'Content section but no actions'
    [Fact]
    public void ActionSheetContentSectionButNoActions()
    {
        Tester.PumpWidget(AppThatLaunchesActionSheet(_ => new CupertinoActionSheet(
            title: new Text("The title"),
            message: new Text("The message."),
            messageScrollController: NewScrollController())));
        TapText("Go");
        Tester.Pump();
        Tester.Pump(Seconds(1));
        // The dialog has padding: 8 dips on the sides, on top and at the bottom.
        Close(SheetRect.BottomLeft - new Offset(-8.0, 8.0), Tester.GetBottomLeft(Modal));
        Close(SheetRect.Height - 16.0, Tester.GetSize(Modal).Height);
        Close(SheetRect.Width - 16.0, Tester.GetSize(Modal).Width);
    }

    // Flutter: 'Actions but no content section'
    [Fact]
    public void ActionSheetActionsButNoContentSection()
    {
        Tester.PumpWidget(AppThatLaunchesActionSheet(_ => new CupertinoActionSheet(
            actions: [SheetAction("One"), SheetAction("Two")])));
        TapText("Go");
        Tester.Pump();
        Tester.Pump(Seconds(1));
        Offset inset = SheetRect.TopLeft + new Offset(8.0, 8.0);
        Close(inset, Tester.GetTopLeft(Find.ByType<ActionSheetActionSection>()));
        Close(inset, ActionRect("One", sheet: true).TopLeft);
        Close(SheetRect.BottomLeft + new Offset(8.0, -8.0), ActionRect("Two", sheet: true).BottomLeft);
    }

    // Flutter: 'Action section is scrollable'
    [Fact]
    public void ActionSheetActionSectionIsScrollable()
    {
        ScrollController controller = NewScrollController();
        string[] labels = ["One", "Two", "Three", "Four", "Five"];
        Tester.PumpWidget(AppThatLaunchesActionSheet(_ => Scaled(3.0, new CupertinoActionSheet(
            title: new Text("The title"),
            message: new Text("The message."),
            actions: labels.Select(label => SheetAction(label)).ToList(),
            actionScrollController: controller))));
        TapText("Go");
        Tester.Pump();
        Tester.Pump(Seconds(1));
        Assert.Equal(0.0, controller.Offset);
        controller.JumpTo(100.0);
        Assert.Equal(100.0, controller.Offset);
        controller.JumpTo(0.0);
        foreach (string label in labels)
        {
            Close(400.0, ActionRect(label, sheet: true).Center.Dx);
            Close(95.4, ActionRect(label, sheet: true).Height);
        }
    }

    // Flutter: 'Content section is scrollable', 'Takes maximum vertical space with one action and long content'
    [Theory]
    [InlineData(3.0)]
    [InlineData(1.0)]
    public void ActionSheetContentSectionIsScrollableAndFillsTheScreen(double scale)
    {
        ScrollController controller = NewScrollController();
        Tester.PumpWidget(AppThatLaunchesActionSheet(_ => Scaled(scale, new CupertinoActionSheet(
            message: new Text(Repeat("Very long content ", 1000)),
            actions: [SheetAction("One")],
            messageScrollController: controller))));
        TapText("Go");
        Tester.Pump();
        controller.JumpTo(100.0);
        Assert.Equal(100.0, controller.Offset);
        controller.JumpTo(0.0);
        Assert.Equal(600.0, SheetRect.Height);
    }

    // Flutter: 'Action sheet width is correct when given infinite horizontal space',
    // '… height … infinite vertical space'
    [Fact]
    public void ActionSheetSizeWithInfiniteSpace()
    {
        CupertinoActionSheet Sheet() => new(actions: [SheetAction("One"), SheetAction("Two")]);
        Tester.PumpWidget(AppThatLaunchesActionSheet(_ => new Row(children: [Sheet()])));
        TapText("Go");
        Tester.Pump();
        Assert.Equal(600.0, SheetRect.Width);

        Tester.PumpWidget(new SizedBox());
        Tester.PumpWidget(AppThatLaunchesActionSheet(_ => new Column(children: [Sheet()])));
        TapText("Go");
        Tester.Pump();
        Close(130.64, SheetRect.Height);
    }

    // Flutter: '1 action button with cancel button' … '4+ action buttons with cancel button', '… without
    // cancel button'
    [Theory]
    [InlineData(1, true, 57.17)]
    [InlineData(2, true, 84.0)]
    [InlineData(3, true, 84.0)]
    [InlineData(4, true, 84.0)]
    [InlineData(1, false, 57.17)]
    [InlineData(2, false, 84.0)]
    public void ActionSheetActionsSectionHeight(int count, bool cancel, double expected)
    {
        Tester.PumpWidget(AppThatLaunchesActionSheet(_ => new CupertinoActionSheet(
            title: new Text("The title"),
            message: new Text(Repeat("Very long content", 200)),
            actions: Generate(count, SheetAction),
            cancelButton: cancel ? SheetAction("Cancel") : null)));
        TapText("Go");
        Tester.Pump();
        Close(expected, SheetActionsSection.Height);
    }

    // Flutter: 'Action sheet semantics'
    [Fact]
    public void ActionSheetSemantics()
    {
        Tester.PumpWidget(AppThatLaunchesActionSheet(_ => new CupertinoActionSheet(
            title: new Text("The title"),
            message: new Text("The message"),
            actions: [SheetAction("One"), SheetAction("Two")],
            cancelButton: SheetAction("Cancel"))));
        TapTextAndSettle("Go");
        SemanticsMatcher Button(string label) => SemanticsMatchers.ContainsSemantics(
            label: label,
            isButton: true,
            isFocusable: true,
            hasTapAction: true,
            hasFocusAction: true);
        SemanticsMatchers.ExpectSemantics(
            Find.BySemanticsLabel("Alert"),
            SemanticsMatchers.ContainsSemantics(
                role: SemanticsRole.Dialog,
                label: "Alert",
                namesRoute: true,
                scopesRoute: true,
                children:
                [
                    SemanticsMatchers.ContainsSemantics(hasImplicitScrolling: true, children:
                    [
                        SemanticsMatchers.ContainsSemantics(label: "The title"),
                        SemanticsMatchers.ContainsSemantics(label: "The message"),
                    ]),
                    SemanticsMatchers.ContainsSemantics(
                        hasImplicitScrolling: true,
                        children: [Button("One"), Button("Two")]),
                    Button("Cancel"),
                ]));
    }

    // Flutter: 'Action sheet semantics label is localized'
    [Fact]
    public void ActionSheetSemanticsLabelIsLocalized()
    {
        Tester.PumpWidget(new CupertinoApp(
            locale: new Locale("pt"),
            localizationsDelegates: GlobalCupertinoLocalizations.Delegates,
            supportedLocales: [new Locale("pt")],
            home: new Center(child: new Text("Go"))));
        _ = CupertinoDialogs.ShowCupertinoModalPopup<object?>(
            Tester.Element(Find.Text("Go")),
            _ => new CupertinoActionSheet(title: new Text("The title"), actions: [SheetAction("One")]));
        Tester.PumpAndSettle();
        Finds.Nothing(Find.BySemanticsLabel("Alert"));
        SemanticsMatchers.ExpectSemantics(
            Find.BySemanticsLabel("Alerta"),
            SemanticsMatchers.ContainsSemantics(
                role: SemanticsRole.Dialog,
                label: "Alerta",
                namesRoute: true,
                scopesRoute: true));
    }

    // Flutter: 'Action sheets emits haptic vibration on sliding into a button'
    [Fact]
    public void ActionSheetEmitsHapticVibrationOnSlidingIntoAButton()
    {
        SetPlatform(TargetPlatform.IOS);
        using var feedback = new FeedbackTester();
        Tester.PumpWidget(AppThatLaunchesActionSheet(_ => new CupertinoActionSheet(
            title: new Text("The title"),
            actions: [SheetAction("One"), SheetAction("Two"), SheetAction("Three")])));
        TapTextAndSettle("Go");
        TestGesture gesture = Tester.StartGesture(Tester.GetCenter(Find.Text("One")), PointerDeviceKind.Touch);
        Tester.PumpAndSettle();
        // Tapping down on a button should not emit vibration.
        Assert.Equal(0, feedback.HapticCount);
        gesture.MoveTo(Tester.GetCenter(Find.Text("Two")));
        Tester.PumpAndSettle();
        Assert.Equal(1, feedback.HapticCount);
        gesture.MoveTo(Tester.GetCenter(Find.Text("Three")));
        Tester.PumpAndSettle();
        Assert.Equal(2, feedback.HapticCount);
        gesture.Up();
        Assert.Equal(2, feedback.HapticCount);
    }

    // FOCUS

    private (FocusNode One, FocusNode Two, FocusNode Cancel) OpenFocusableSheet(
        Action? onOne = null,
        Action? onCancel = null,
        Brightness brightness = Brightness.Light,
        Color? focusColor = null)
    {
        AlwaysShowFocusHighlights();
        FocusNode one = NewFocusNode();
        FocusNode two = NewFocusNode();
        FocusNode cancel = NewFocusNode();
        Tester.PumpWidget(AppThatLaunchesActionSheet(
            _ => new CupertinoActionSheet(
                title: new Text("Title"),
                message: new Text("Message"),
                actions:
                [
                    new CupertinoActionSheetAction(new Text("One"), onOne ?? (() => { }), focusNode: one),
                    new CupertinoActionSheetAction(new Text("Two"), () => { }, focusNode: two),
                ],
                cancelButton: new CupertinoActionSheetAction(
                    new Text("Cancel"),
                    onCancel ?? (() => { }),
                    focusNode: cancel,
                    focusColor: focusColor)),
            brightness));
        TapTextAndSettle("Go");
        return (one, two, cancel);
    }

    // Flutter: 'CupertinoActionSheet appearance changes correctly when actions or cancel button is focused'
    [Fact]
    public void ActionSheetHalosFollowTheFocus()
    {
        (FocusNode one, FocusNode two, FocusNode cancel) = OpenFocusableSheet();
        Finder halos = Find.Ancestor(
            of: Find.ByType<ActionSheetButtonBackground>(),
            matching: Find.Descendant(of: Find.ByType<CupertinoFocusHalo>(), matching: Find.ByType<DecoratedBox>()));
        ShapeBorder Border(string text) => ((ShapeDecoration)Tester.Widget<DecoratedBox>(Find.Ancestor(
            of: Find.WidgetWithText<CupertinoActionSheetAction>(text),
            matching: halos)).Decoration).Shape;
        var focusedSide = new BorderSide(
            HSLColor.FromColor(CupertinoColors.ActiveBlue.WithOpacity(0.80))
                .WithLightness(0.69)
                .WithSaturation(0.835)
                .ToColor(),
            3.5);
        BorderRadius radius = BorderRadius.All(Radius.Circular(12));

        void Expect(bool actions, bool cancelButton)
        {
            Assert.Equal(
                new RoundedRectangleBorder(
                    side: actions ? focusedSide : BorderSide.None,
                    borderRadius: radius.CopyWith(topLeft: Radius.Zero, topRight: Radius.Zero)),
                Border("One"));
            Assert.Equal(
                new RoundedRectangleBorder(side: cancelButton ? focusedSide : BorderSide.None, borderRadius: radius),
                Border("Cancel"));
        }

        Expect(false, false);
        one.RequestFocus();
        Tester.PumpAndSettle();
        Expect(true, false);
        two.RequestFocus();
        Tester.PumpAndSettle();
        Expect(true, false);
        cancel.RequestFocus();
        Tester.PumpAndSettle();
        Expect(false, true);
        cancel.Unfocus();
        Tester.PumpAndSettle();
        Expect(false, false);
    }

    // Flutter: 'CupertinoActionSheetActions in CupertinoActionSheet can be focused and unfocused', '… can be
    // traversed
    // with keyboard'
    [Fact]
    public void ActionSheetActionsCanBeFocusedAndTraversed()
    {
        (FocusNode one, FocusNode two, FocusNode cancel) = OpenFocusableSheet();
        void Expect(FocusNode? focused)
        {
            foreach (FocusNode node in new[] { one, two, cancel })
            {
                Assert.Equal(ReferenceEquals(node, focused), node.HasPrimaryFocus);
            }
        }

        Expect(null);
        foreach (FocusNode node in new[] { one, two, cancel })
        {
            Tester.SendKeyEvent(LogicalKeyboardKey.Tab);
            Tester.PumpAndSettle();
            Expect(node);
        }

        foreach (FocusNode node in new[] { one, two, cancel })
        {
            node.RequestFocus();
            Tester.PumpAndSettle();
            Expect(node);
            node.Unfocus();
            Tester.PumpAndSettle();
            Expect(null);
        }
    }

    // Flutter: 'CupertinoActionSheetAction in CupertinoActionSheet actions can be selected with keyboard', '… as
    // CupertinoActionSheet cancel button can be selected with keyboard'
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ActionSheetActionsCanBeSelectedWithTheKeyboard(bool cancelButton)
    {
        string? selected = null;
        OpenFocusableSheet(onOne: () => selected = "One", onCancel: () => selected = "Cancel");
        if (cancelButton)
        {
            // Shift+Tab moves the focus to the last button.
            Tester.SendKeyDownEvent(LogicalKeyboardKey.ShiftLeft);
            Tester.SendKeyEvent(LogicalKeyboardKey.Tab);
            Tester.SendKeyUpEvent(LogicalKeyboardKey.ShiftLeft);
        }
        else
        {
            Tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        }

        Tester.PumpAndSettle();
        Assert.Null(selected);
        Tester.SendKeyEvent(LogicalKeyboardKey.Space);
        Tester.PumpAndSettle();
        Assert.Equal(cancelButton ? "Cancel" : "One", selected);
    }

    // Flutter: 'CupertinoActionSheetAction has correct focused appearance in light theme', '… in dark theme',
    // '… with custom focus color'
    [Theory]
    [InlineData(Brightness.Light, null, 0.18)]
    [InlineData(Brightness.Dark, null, 0.26)]
    [InlineData(Brightness.Dark, 0xFFFFAAAAu, 0.26)]
    public void ActionSheetActionFocusedAppearance(Brightness brightness, uint? customColor, double opacity)
    {
        Color? focusColor = customColor is { } value ? new Color(value) : null;
        FocusNode cancel = OpenFocusableSheet(brightness: brightness, focusColor: focusColor).Cancel;
        Finder box = Find.Descendant(
            of: Find.ByType<CupertinoActionSheetAction>(),
            matching: Find.ByType<DecoratedBox>());
        Finds.Nothing(box);
        cancel.RequestFocus();
        Tester.PumpAndSettle();
        ColorMatchers.AssertSameColorAs(
            HSLColor.FromColor((focusColor ?? CupertinoColors.ActiveBlue).WithOpacity(opacity)).ToColor(),
            ((BoxDecoration)Tester.Widget<DecoratedBox>(box).Decoration).Color);
        cancel.Unfocus();
        Tester.PumpAndSettle();
        Finds.Nothing(box);
    }

    // POPUP SURFACE

    private void DisableVibrance()
    {
        CupertinoPopupSurface.DebugIsVibrancePainted = false;
        AddTearDown(() => CupertinoPopupSurface.DebugIsVibrancePainted = true);
    }

    // Flutter: 'Setting debugIsVibrancePainted to false removes the color filter', 'Setting blurSigma to zero removes
    // blur', 'Positive blurSigma applies blur'
    [DebugOnlyFact]
    public void PopupSurfaceBackdropFilters()
    {
        Finder filter = Find.Descendant(
            of: Find.ByType<CupertinoPopupSurface>(),
            matching: Find.ByType<BackdropFilter>());
        Tester.PumpWidget(new CupertinoApp(home: new CupertinoPopupSurface(
            new SizedBox(),
            blurSigma: 0,
            isSurfacePainted: false)));
        Finds.OneWidget(filter);

        DisableVibrance();
        Tester.PumpWidget(new CupertinoApp(home: new CupertinoPopupSurface(
            new SizedBox(),
            blurSigma: 0,
            isSurfacePainted: false)));
        Finds.Nothing(filter);

        Tester.PumpWidget(new CupertinoApp(home: new CupertinoPopupSurface(
            new SizedBox(),
            blurSigma: 5,
            isSurfacePainted: false)));
        Finds.OneWidget(filter);
    }

    // Flutter: 'Setting a blurSigma to a negative number throws'
    [DebugOnlyFact]
    public void PopupSurfaceNegativeBlurSigmaThrows()
    {
        AssertionError error = Assert.Throws<AssertionError>(
            () => new CupertinoPopupSurface(new SizedBox(), blurSigma: -1, isSurfacePainted: false));
        Assert.Contains("CupertinoPopupSurface requires a non-negative blur sigma.", error.ToString());
    }

    // Flutter: 'CupertinoPopupSurface uses unbounded blur'
    [Fact]
    public void PopupSurfaceUsesUnboundedBlur()
    {
        Tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoPopupSurface(new Text("X")))));
        static IEnumerable<ImageFilter.Blur> Blurs(ImageFilter? filter) => filter switch
        {
            ImageFilter.Blur blur => [blur],
            ImageFilter.Compose compose => Blurs(compose.Outer).Concat(Blurs(compose.Inner)),
            _ => [],
        };
        List<ImageFilter.Blur> blurs = Tester.Layers.OfType<BackdropFilterLayer>()
            .SelectMany(layer => Blurs(layer.ImageFilter))
            .ToList();
        Assert.NotEmpty(blurs);
        Assert.All(blurs, blur => Assert.Null(blur.Bounds));
    }
}
