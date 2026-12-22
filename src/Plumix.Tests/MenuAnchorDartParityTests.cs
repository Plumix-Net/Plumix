using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using MaterialWidget = Plumix.Material.Material;

namespace Plumix.Tests;

// Dart parity source: material_ui/lib/src/menu_anchor.dart
// Mirrors material-ui-src/test/menu_anchor_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class MenuAnchorDartParityTests : IDisposable
{
    public MenuAnchorDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
        // flutter_test: defaultTargetPlatform == android.
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.Android;
    }

    public void Dispose()
    {
        PlatformDefaults.DebugTargetPlatformOverride = null;
        FocusManager.Instance.ResetForTests();
    }

    private static FrameworkDartTester CreateTester() =>
        new(fakeGestureTimers: true, semanticsEnabled: true, registerTestTextInput: true);

    // The Dart tests' `builder` with a `TextButton` that opens the menu.
    private static MenuAnchorChildBuilder OpenButton(string text) =>
        (_, controller, _) => new TextButton(onPressed: () => controller.Open(), child: new Text(text));

    private static void ExpectFocusIn(FrameworkDartTester tester, Finder item) =>
        Finds.OneWidget(Find.Ancestor(
            of: Find.ByElement((Element)FocusManager.Instance.PrimaryFocus!.Context!),
            matching: item));

    // Flutter: 'Menu scrollbar does not inherit MediaQuery padding'
    [DebugOnlyFact]
    public void MenuScrollbarDoesNotInheritMediaQueryPadding()
    {
        // Regression test for https://github.com/flutter/flutter/issues/188155.
        using FrameworkDartTester tester = CreateTester();
        tester.View.DevicePixelRatio = 1.0;
        tester.View.Padding = FakeViewPadding.Create(left: 8.0, top: 16.0, right: 32.0, bottom: 24.0);
        EdgeInsets? menuItemPadding = null;

        tester.PumpWidget(new MaterialApp(
            home: new MaterialWidget(
                child: new MenuAnchor(
                    style: new MenuStyle(
                        maximumSize: WidgetStateProperty<Size?>.All(Size.FromHeight(100.0))),
                    menuChildren:
                    [
                        new Builder(context =>
                        {
                            menuItemPadding = MediaQuery.PaddingOf(context);
                            return new MenuItemButton(onPressed: () => { }, child: new Text("Item 0"));
                        }),
                        new MenuItemButton(onPressed: () => { }, child: new Text("Item 1")),
                        new MenuItemButton(onPressed: () => { }, child: new Text("Item 2")),
                        new MenuItemButton(onPressed: () => { }, child: new Text("Item 3")),
                    ],
                    builder: OpenButton("Open menu")))));

        tester.Tap(Find.Text("Open menu"));
        tester.PumpAndSettle();

        CustomPaint scrollbarPaint = tester.Widget<CustomPaint>(Find.Descendant(
            of: Find.ByType<Scrollbar>(),
            matching: Find.ByWidgetPredicate(
                widget => widget is CustomPaint { ForegroundPainter: ScrollbarPainter })));
        // The scrollbar ignores the view padding, but the menu children still observe it.
        Assert.Equal(EdgeInsets.Zero, ((ScrollbarPainter)scrollbarPaint.ForegroundPainter!).Padding);
        Assert.Equal(EdgeInsets.FromLTRB(8.0, 16.0, 32.0, 24.0), menuItemPadding);

        // The menu scrolls all the way to the bottom and the scrollbar thumb reaches the end of its track
        // instead of stopping short of it.
        ScrollableState scrollable = tester.State<ScrollableState>(
            Find.Descendant(of: Find.ByType<Scrollbar>(), matching: Find.ByType<Scrollable>()));
        Assert.True(scrollable.Position.MaxScrollExtent > 0.0);
        tester.Drag(Find.ByType<Scrollbar>(), new Offset(0.0, -200.0));
        tester.PumpAndSettle();
        Assert.Equal(scrollable.Position.MaxScrollExtent, scrollable.Position.Pixels);

        // The thumb is painted at the very end of the track rather than stopping short of it by the height
        // of the removed bottom padding.
        double scrollbarExtent = tester.GetSize(Find.ByType<Scrollbar>()).Height;
        PaintAssert.Paints(Find.ByType<Scrollbar>(), PaintPattern.Paints.Something(call =>
        {
            // The thumb is a rect on Android and a rounded rect elsewhere. The track shares the same shape
            // but always starts at the top, so only the thumb is considered here.
            (double Top, double Bottom)? shape = call.Method switch
            {
                "drawRect" => (call.Rect!.Value.Top, call.Rect.Value.Bottom),
                "drawRRect" => (call.RRect!.Value.Top, call.RRect.Value.Bottom),
                _ => null,
            };
            return shape is { } value
                   && value.Top > 0.0
                   && Math.Abs(value.Bottom - scrollbarExtent) < Constants.PrecisionErrorTolerance;
        }));
    }

    // Flutter: 'MenuItemButton does not clip leadingIcon'
    [Fact]
    public void MenuItemButtonDoesNotClipLeadingIcon()
    {
        // This is a regression test for https://github.com/flutter/flutter/issues/192732.
        const string label = "This is a very long menu item label that must be clipped";
        using FrameworkDartTester tester = CreateTester();
        Key leading = new ValueKey<string>("leading");
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new MenuAnchor(
                    menuChildren:
                    [
                        new SizedBox(
                            width: 200.0,
                            child: new MenuItemButton(
                                leadingIcon: new Badge(
                                    label: new Text("1"),
                                    child: new Icon(Icons.Add, key: leading)),
                                onPressed: () => { },
                                child: new Text(label, maxLines: 1))),
                    ],
                    builder: OpenButton("Open")))));

        tester.Tap(Find.Text("Open"));
        tester.PumpAndSettle();

        // Decorations that paint outside the leading icon's bounds stay visible.
        Finds.Nothing(Find.Ancestor(of: Find.ByKey(leading), matching: Find.ByType<ClipRect>()));

        // The label itself is still clipped so that long labels truncate.
        Finder labelFinder = Find.Text(label);
        Finds.OneWidget(Find.Ancestor(of: labelFinder, matching: Find.ByType<ClipRect>()));
        Assert.True(tester.RenderObject<RenderParagraph>(labelFinder).DidExceedMaxLines);
    }

    // Flutter: 'getShortcutLabel formats unlocalized non-Unicode keys'
    [Theory]
    [InlineData(TargetPlatform.Android, "Ctrl+")]
    [InlineData(TargetPlatform.Fuchsia, "Ctrl+")]
    [InlineData(TargetPlatform.Linux, "Ctrl+")]
    [InlineData(TargetPlatform.Windows, "Ctrl+")]
    [InlineData(TargetPlatform.IOS, "\u2303 ")]
    [InlineData(TargetPlatform.MacOS, "\u2303 ")]
    public void GetShortcutLabelFormatsUnlocalizedNonUnicodeKeys(TargetPlatform platform, string prefix)
    {
        PlatformDefaults.DebugTargetPlatformOverride = platform;
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new MaterialWidget(
                child: new MenuBar(
                    children:
                    [
                        new SubmenuButton(
                            menuChildren:
                            [
                                new MenuItemButton(
                                    shortcut: new SingleActivator(LogicalKeyboardKey.Tab, control: true),
                                    child: new Text("Sub Menu 10")),
                                new MenuItemButton(
                                    shortcut: new SingleActivator(LogicalKeyboardKey.F1, control: true),
                                    child: new Text("Sub Menu 11")),
                            ],
                            child: new Text("Menu 0")),
                    ]))));
        tester.Tap(Find.Text("Menu 0"));
        tester.Pump();

        Finds.OneWidget(Find.Text(prefix + "Tab"));
        Finds.OneWidget(Find.Text(prefix + "F1"));
    }

    // Flutter: 'MenuAnchor applies semanticLabel to the expanded menu overlay'
    [Fact]
    public void AppliesSemanticLabelToTheExpandedMenuOverlay()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new MenuController();
        tester.PumpWidget(new MaterialApp(
            home: new MaterialWidget(
                child: new Center(
                    child: new MenuAnchor(
                        controller: controller,
                        semanticLabel: "Custom Menu Label",
                        menuChildren: [new Text("Menu Item")])))));

        Finds.Nothing(Find.BySemanticsLabel("Custom Menu Label"));

        controller.Open();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.BySemanticsLabel("Custom Menu Label"));
    }

    // Flutter: 'Escape closes MenuAnchor opened by tap without childFocusNode'
    [Fact]
    public void EscapeClosesMenuAnchorOpenedByTapWithoutChildFocusNode()
    {
        // Regression test for https://github.com/flutter/flutter/issues/195059.
        using FrameworkDartTester tester = CreateTester();
        using var outsideFocusNode = new FocusNode(debugLabel: "Outside Focus");
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Column(
                    children:
                    [
                        new TextButton(
                            focusNode: outsideFocusNode,
                            autofocus: true,
                            onPressed: () => { },
                            child: new Text("Outside")),
                        new MenuAnchor(
                            menuChildren:
                            [
                                new MenuItemButton(onPressed: () => { }, child: new Text("Item 1")),
                                new MenuItemButton(onPressed: () => { }, child: new Text("Item 2")),
                            ],
                            builder: (_, controller, _) => new TextButton(
                                onPressed: () =>
                                {
                                    if (controller.IsOpen)
                                    {
                                        controller.Close();
                                    }
                                    else
                                    {
                                        controller.Open();
                                    }
                                },
                                child: new Text("Open menu"))),
                    ]))));

        tester.Pump();
        Assert.True(outsideFocusNode.HasPrimaryFocus);

        tester.Tap(Find.Text("Open menu"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Item 1"));

        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Item 1"));
        Assert.True(outsideFocusNode.HasPrimaryFocus);

        // Reopen by tap, traverse with arrow key, and close with Escape.
        tester.Tap(Find.Text("Open menu"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Item 1"));

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        ExpectFocusIn(tester, Find.WidgetWithText<MenuItemButton>("Item 1"));

        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Item 1"));
        Assert.True(outsideFocusNode.HasPrimaryFocus);
    }

    // Flutter: 'Escape closes MenuAnchor opened by tap inside a Dialog before dismissing the Dialog'
    [Fact]
    public void EscapeClosesMenuAnchorInsideADialogBeforeDismissingTheDialog()
    {
        // Regression test for https://github.com/flutter/flutter/issues/195059.
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Builder(context => new TextButton(
                    onPressed: () => _ = MaterialDialogs.ShowDialog<object>(
                        context: context,
                        builder: _ => new AlertDialog(
                            title: new Text("Dialog Title"),
                            content: new MenuAnchor(
                                menuChildren:
                                [
                                    new MenuItemButton(onPressed: () => { }, child: new Text("Menu Item 1")),
                                ],
                                builder: OpenButton("Open menu")))),
                    child: new Text("Show Dialog"))))));

        tester.Tap(Find.Text("Show Dialog"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Dialog Title"));

        tester.Tap(Find.Text("Open menu"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Menu Item 1"));

        // First Escape closes only the MenuAnchor menu, keeping the Dialog open.
        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Menu Item 1"));
        Finds.OneWidget(Find.Text("Dialog Title"));

        // Second Escape dismisses the Dialog.
        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Dialog Title"));
    }
}
