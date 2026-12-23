using System.Text.RegularExpressions;
using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.SemanticsMatchers;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/popup_menu_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class PopupMenuUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "PopupMenuButton calls onCanceled callback when an item is not selected")]
    public void PopupMenuButtonCallsOnCanceledCallbackWhenAnItemIsNotSelected()
    {
        using FrameworkDartTester tester = CreateTester();
        int cancels = 0;
        BuildContext popupContext = null!;
        Key noCallbackKey = new UniqueKey();
        Key withCallbackKey = new UniqueKey();

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Column(children: [
            new PopupMenuButton<int>(
                key: noCallbackKey,
                itemBuilder: _ =>
                {
                    return [new PopupMenuItem<int>(value: 1, child: new Text("Tap me please!"))];
                }),
            new PopupMenuButton<int>(
                key: withCallbackKey,
                onCanceled: () => cancels++,
                itemBuilder: context =>
                {
                    popupContext = context;
                    return [new PopupMenuItem<int>(value: 1, child: new Text("Tap me, too!"))];
                })
        ]))));

        // Make sure everything works if no callback is provided
        tester.Tap(Find.ByKey(noCallbackKey));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.TapAt(Offset.Zero);
        tester.Pump();
        Assert.Equal(0, cancels);

        // Make sure callback is called when a non-selection tap occurs
        tester.Tap(Find.ByKey(withCallbackKey));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.TapAt(Offset.Zero);
        tester.Pump();
        Assert.Equal(1, cancels);

        // Make sure callback is called when back navigation occurs
        tester.Tap(Find.ByKey(withCallbackKey));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Navigator.Of(popupContext).Pop();
        tester.Pump();
        Assert.Equal(2, cancels);
    }

    [Fact(DisplayName = "Disabled PopupMenuButton is focusable with directional navigation")]
    public void DisabledPopupMenuButtonIsFocusableWithDirectionalNavigation()
    {
        using FrameworkDartTester tester = CreateTester();
        Key popupButtonKey = new UniqueKey();
        var childKey = new LabeledGlobalKey<State<StatefulWidget>>(null);

        tester.PumpWidget(new MaterialApp(home: new Builder(builder: context =>
        {
            return new MediaQuery(
                data: MediaQuery.Of(context).CopyWith(navigationMode: NavigationMode.Directional),
                child: new Material.Material(child: new Column(children: [
                    new PopupMenuButton<int>(
                        key: popupButtonKey,
                        enabled: false,
                        child: new Container(key: childKey),
                        itemBuilder: _ =>
                        {
                            return [new PopupMenuItem<int>(value: 1, child: new Text("Tap me please!"))];
                        },
                        onSelected: _ => { })
                ])));
        })));
        Focus.Of(childKey.CurrentContext!).RequestFocus();
        tester.Pump();

        Assert.True(Focus.Of(childKey.CurrentContext!).HasPrimaryFocus);
    }

    [Fact(DisplayName = "PopupMenu positioning inside nested Navigator")]
    public void PopupMenuPositioningInsideNestedNavigator()
    {
        using FrameworkDartTester tester = CreateTester();
        Key buttonKey = new UniqueKey();

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            appBar: new AppBar(title: new Text("Example")),
            body: new Padding(
                EdgeInsets.All(8.0),
                child: new Navigator(onGenerateRoute: _ =>
                {
                    return new MaterialPageRoute<object?>(builder: _ =>
                    {
                        return new Padding(
                            EdgeInsets.All(8.0),
                            child: new Center(child: new PopupMenuButton<int>(
                                key: buttonKey,
                                itemBuilder: _ => [
                                    new PopupMenuItem<int>(value: 1, child: new Text("Item 1")),
                                    new PopupMenuItem<int>(value: 2, child: new Text("Item 2"))
                                ],
                                child: new Text("Show Menu"))));
                    });
                })))));

        Finder buttonFinder = Find.ByKey(buttonKey);
        Finder popupFinder = Find.BySemanticsLabel("Popup menu");
        tester.Tap(buttonFinder);
        tester.PumpAndSettle();

        Offset buttonTopLeft = tester.GetTopLeft(buttonFinder);
        Assert.Equal(buttonTopLeft, tester.GetTopLeft(popupFinder));
    }

    [Fact(DisplayName = "PopupMenu positioning inside nested Navigator when useRootNavigator")]
    public void PopupMenuPositioningInsideNestedNavigatorWhenUseRootNavigator()
    {
        using FrameworkDartTester tester = CreateTester();
        Key buttonKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            appBar: new AppBar(title: new Text("Example")),
            body: new Padding(
                EdgeInsets.All(8.0),
                child: new Navigator(onGenerateRoute: _ =>
                {
                    return new MaterialPageRoute<object?>(builder: _ =>
                    {
                        return new Padding(
                            EdgeInsets.All(8.0),
                            child: new Center(child: new PopupMenuButton<int>(
                                key: buttonKey,
                                useRootNavigator: true,
                                itemBuilder: _ => [
                                    new PopupMenuItem<int>(value: 1, child: new Text("Item 1")),
                                    new PopupMenuItem<int>(value: 2, child: new Text("Item 2"))
                                ],
                                child: new Text("Show Menu"))));
                    });
                })))));

        Finder buttonFinder = Find.ByKey(buttonKey);
        Finder popupFinder = Find.BySemanticsLabel("Popup menu");
        tester.Tap(buttonFinder);
        tester.PumpAndSettle();

        Offset buttonTopLeft = tester.GetTopLeft(buttonFinder);
        Assert.Equal(buttonTopLeft, tester.GetTopLeft(popupFinder));
    }

    [Fact(DisplayName = "Disabled PopupMenuButton with a child has button semantics")]
    public void DisabledPopupMenuButtonWithAChildHasButtonSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/147043
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new PopupMenuButton<int>(
            enabled: false,
            itemBuilder: _ =>
            {
                return [new PopupMenuItem<int>(value: 1, child: new Text("Item 1"))];
            },
            child: new Text("XXX")))));

        ExpectSemantics(
            tester.GetSemantics(Find.ByType<PopupMenuButton<int>>()),
            MatchesSemantics(
                isButton: true,
                hasEnabledState: true,
                hasExpandedState: true,
                label: "XXX",
                tooltip: "Show menu"));
    }

    [Fact(DisplayName = "PopupMenuButton with a padded tap target has button semantics")]
    public void PopupMenuButtonWithAPaddedTapTargetHasButtonSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/147043
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new PopupMenuButton<int>(
            style: new ButtonStyle(TapTargetSize: MaterialTapTargetSize.Padded),
            itemBuilder: _ =>
            {
                return [new PopupMenuItem<int>(value: 1, child: new Text("Item 1"))];
            },
            child: new Text("XXX")))));

        ExpectSemantics(
            tester.GetSemantics(Find.ByType<PopupMenuButton<int>>()),
            MatchesSemantics(
                isButton: true,
                hasEnabledState: true,
                isEnabled: true,
                hasExpandedState: true,
                label: "XXX",
                tooltip: "Show menu",
                hasTapAction: true,
                hasFocusAction: true,
                isFocusable: true));
    }

    [Fact(DisplayName = "Material3 - PopupMenuItem default padding")]
    public void Material3PopupMenuItemDefaultPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        Key popupMenuButtonKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(),
            home: new Scaffold(body: new Center(child: new PopupMenuButton<string>(
                key: popupMenuButtonKey,
                child: new Text("button"),
                onSelected: _ => { },
                itemBuilder: _ =>
                {
                    return [
                        new PopupMenuItem<string>(value: "0", enabled: false, child: new Text("Item 0")),
                        new PopupMenuItem<string>(value: "1", child: new Text("Item 1"))
                    ];
                })))));

        // Show the menu.
        tester.Tap(Find.ByKey(popupMenuButtonKey));
        tester.PumpAndSettle();

        EdgeInsetsGeometry PaddingFor(string text)
        {
            return tester.Widget<Padding>(Find.WidgetWithText<Padding>("Item 0").First).Insets;
        }

        Assert.Equal(EdgeInsets.Symmetric(horizontal: 12.0), PaddingFor("Item 0"));
        Assert.Equal(EdgeInsets.Symmetric(horizontal: 12.0), PaddingFor("Item 1"));
    }

    [Fact(DisplayName = "CheckedPopupMenuItem child height is a minimum, child is vertically centered")]
    public void CheckedPopupMenuItemChildHeightIsAMinimumChildIsVerticallyCentered()
    {
        using FrameworkDartTester tester = CreateTester();
        Key popupMenuButtonKey = new UniqueKey();
        Type menuItemType = new CheckedPopupMenuItem<string>(child: new Text("item")).GetType();

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new PopupMenuButton<string>(
            key: popupMenuButtonKey,
            child: new Text("button"),
            onSelected: _ => { },
            itemBuilder: _ =>
            {
                return [
                    new CheckedPopupMenuItem<string>(@checked: true, value: "0", child: new Text("Item 0")),
                    new CheckedPopupMenuItem<string>(
                        @checked: true,
                        height: 60,
                        value: "1",
                        child: new SizedBox(height: 40, child: new Text("Item 1"))),
                    new CheckedPopupMenuItem<string>(
                        @checked: true,
                        height: 75,
                        value: "2",
                        child: new SizedBox(child: new Text("Item 2"))),
                    new CheckedPopupMenuItem<string>(
                        @checked: true,
                        height: 100,
                        value: "3",
                        child: new SizedBox(child: new Text("Item 3")))
                ];
            })))));

        // Show the menu
        tester.Tap(Find.ByKey(popupMenuButtonKey));
        tester.PumpAndSettle();

        // The menu items and their InkWells should have the expected vertical size
        Assert.Equal(56.0, tester.GetSize(Find.WidgetWithText(menuItemType, "Item 0")).Height);
        Assert.Equal(60.0, tester.GetSize(Find.WidgetWithText(menuItemType, "Item 1")).Height);
        Assert.Equal(75.0, tester.GetSize(Find.WidgetWithText(menuItemType, "Item 2")).Height);
        Assert.Equal(100.0, tester.GetSize(Find.WidgetWithText(menuItemType, "Item 3")).Height);
        // We evaluate the InkWell at the first index because that is the ListTile's
        // InkWell, which wins in the gesture arena over the child's InkWell and
        // is the one of interest.
        Assert.Equal(56.0, tester.GetSize(Find.WidgetWithText<InkWell>("Item 0").At(1)).Height);
        Assert.Equal(60.0, tester.GetSize(Find.WidgetWithText<InkWell>("Item 1").At(1)).Height);
        Assert.Equal(75.0, tester.GetSize(Find.WidgetWithText<InkWell>("Item 2").At(1)).Height);
        Assert.Equal(100.0, tester.GetSize(Find.WidgetWithText<InkWell>("Item 3").At(1)).Height);

        // Menu item children which whose height is less than the PopupMenuItem
        // are vertically centered.
        Assert.Equal(
            tester.GetRect(Find.Text("Item 0")).Center.Dy,
            tester.GetRect(Find.WidgetWithText(menuItemType, "Item 0")).Center.Dy);
        Assert.Equal(
            tester.GetRect(Find.Text("Item 2")).Center.Dy,
            tester.GetRect(Find.WidgetWithText(menuItemType, "Item 2")).Center.Dy);
    }

    [Fact(DisplayName = "CheckedPopupMenuItem custom padding")]
    public void CheckedPopupMenuItemCustomPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        Key popupMenuButtonKey = new UniqueKey();
        Type menuItemType = new CheckedPopupMenuItem<string>(child: new Text("item")).GetType();

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new PopupMenuButton<string>(
            key: popupMenuButtonKey,
            child: new Text("button"),
            onSelected: _ => { },
            itemBuilder: _ =>
            {
                return [
                    new CheckedPopupMenuItem<string>(padding: EdgeInsets.Zero, value: "0", child: new Text("Item 0")),
                    new CheckedPopupMenuItem<string>(
                        padding: EdgeInsets.Zero,
                        height: 0,
                        value: "0",
                        child: new Text("Item 1")),
                    new CheckedPopupMenuItem<string>(
                        padding: EdgeInsets.All(20),
                        value: "0",
                        child: new Text("Item 2")),
                    new CheckedPopupMenuItem<string>(
                        padding: EdgeInsets.All(20),
                        height: 100,
                        value: "0",
                        child: new Text("Item 3"))
                ];
            })))));

        // Show the menu
        tester.Tap(Find.ByKey(popupMenuButtonKey));
        tester.PumpAndSettle();

        // The menu items and their InkWells should have the expected vertical size
        // given the interactions between heights and padding.
        Assert.Equal(
            56.0,
            tester.GetSize(Find.WidgetWithText(menuItemType, "Item 0")).Height); // Minimum ListTile height (56)
        Assert.Equal(
            56.0,
            tester.GetSize(Find.WidgetWithText(menuItemType, "Item 1")).Height); // Minimum ListTile height (56)
        Assert.Equal(
            96.0,
            tester.GetSize(Find.WidgetWithText(
                menuItemType,
                "Item 2")).Height); // Padding (20.0 + 20.0) + Height of ListTile (56) = 96
        // Height value of 100, since child (56) + padding (40) < 100
        Assert.Equal(100.0, tester.GetSize(Find.WidgetWithText(menuItemType, "Item 3")).Height);

        EdgeInsetsGeometry PaddingFor(string text)
        {
            ConstrainedBox widget = tester.Widget<ConstrainedBox>(Find.Ancestor(
                of: Find.Text(text),
                matching: Find.ByWidgetPredicate(
                    widget => widget is ConstrainedBox constrainedBox && constrainedBox.Child is Padding)));
            return (((Padding)widget.Child!)).Insets;
        }

        Assert.Equal(EdgeInsets.Zero, PaddingFor("Item 0"));
        Assert.Equal(EdgeInsets.Zero, PaddingFor("Item 1"));
        Assert.Equal(EdgeInsets.All(20), PaddingFor("Item 2"));
        Assert.Equal(EdgeInsets.All(20), PaddingFor("Item 3"));
    }

    [DebugOnlyFact(DisplayName = "PopupMenuButton's child and icon properties cannot be simultaneously defined")]
    public void PopupMenuButtonSChildAndIconPropertiesCannotBeSimultaneouslyDefined()
    {
        Assert.Throws<AssertionError>(() =>
        {
            new PopupMenuButton<int>(itemBuilder: _ => [], icon: new Icon(Icons.Error), child: new Container());
        });
    }

    [Fact(DisplayName = "showMenu uses root navigator if useRootNavigator is true")]
    public void ShowMenuUsesRootNavigatorIfUseRootNavigatorIsTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        var rootObserver = new MenuObserver();
        var nestedObserver = new MenuObserver();

        tester.PumpWidget(new MaterialApp(
            navigatorObservers: [rootObserver],
            home: new Navigator(
                observers: [nestedObserver],
                onGenerateRoute: _ =>
                {
                    return new MaterialPageRoute<object?>(builder: context =>
                    {
                        return new ElevatedButton(
                            onPressed: () =>
                            {
                                PopupMenus.ShowMenu<int>(
                                    context: context,
                                    useRootNavigator: true,
                                    position: RelativeRect.Fill,
                                    items: [new PopupMenuItem<int>(value: 1, child: new Text("1"))]);
                            },
                            child: new Text("Show Menu"));
                    });
                })));

        // Open the dialog.
        tester.Tap(Find.ByType<ElevatedButton>());

        Assert.Equal(1, rootObserver.MenuCount);
        Assert.Equal(0, nestedObserver.MenuCount);
    }

    [DebugOnlyFact(DisplayName = "PopupMenuButton has expected default mouse cursor on hover")]
    public void PopupMenuButtonHasExpectedDefaultMouseCursorOnHover()
    {
        using FrameworkDartTester tester = CreateTester();
        Key key = new ValueKey<int>(1);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new PopupMenuButton<string>(
            key: key,
            itemBuilder: _ => [
                new PopupMenuItem<string>(value: "a", child: new Text("A")),
                new PopupMenuItem<string>(value: "b", child: new Text("B"))
            ])))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.ByKey(key)));
        tester.Pump();

        Assert.Equal(
            false ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
    }

    [DebugOnlyFact(DisplayName = "CheckedPopupMenuItem changes mouse cursor when hovered")]
    public void CheckedPopupMenuItemChangesMouseCursorWhenHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        Key key = new ValueKey<int>(1);
        // Test CheckedPopupMenuItem() constructor
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Align(
            alignment: Alignment.TopLeft,
            child: new Material.Material(child: new MouseRegion(
                cursor: SystemMouseCursors.Forbidden,
                child: new Semantics(
                    role: SemanticsRole.Menu,
                    child: new CheckedPopupMenuItem<int>(
                        key: key,
                        mouseCursor: SystemMouseCursors.Text,
                        value: 1,
                        child: new Container()))))))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.ByKey(key)));

        tester.Pump();

        Assert.Equal(
            SystemMouseCursors.Text,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));

        // Test default cursor
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Align(
            alignment: Alignment.TopLeft,
            child: new Material.Material(child: new MouseRegion(
                cursor: SystemMouseCursors.Forbidden,
                child: new Semantics(
                    role: SemanticsRole.Menu,
                    child: new CheckedPopupMenuItem<int>(key: key, value: 1, child: new Container()))))))));

        Assert.Equal(
            false ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));

        // Test default cursor when disabled
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Align(
            alignment: Alignment.TopLeft,
            child: new Material.Material(child: new MouseRegion(
                cursor: SystemMouseCursors.Forbidden,
                child: new Semantics(
                    role: SemanticsRole.Menu,
                    child: new CheckedPopupMenuItem<int>(
                        key: key,
                        value: 1,
                        enabled: false,
                        child: new Container()))))))));

        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
    }

    [Fact(DisplayName = "Vertically long PopupMenu does not overlap with the status bar and bottom notch")]
    public void VerticallyLongPopupMenuDoesNotOverlapWithTheStatusBarAndBottomNotch()
    {
        using FrameworkDartTester tester = CreateTester();
        double windowPaddingTop = 44;
        double windowPaddingBottom = 34;

        tester.PumpWidget(new MaterialApp(
            builder: (_, child) =>
            {
                return new MediaQuery(
                    data: new MediaQueryData(Padding: EdgeInsets.Only(
                        top: windowPaddingTop,
                        bottom: windowPaddingBottom)),
                    child: child!);
            },
            home: new Scaffold(
                appBar: new AppBar(title: new Text("PopupMenu Test")),
                body: new PopupMenuButton<int>(
                    child: new Text("Show Menu"),
                    itemBuilder: _ => [.. Enumerable.Range(0, 20).Select(
                        i => new PopupMenuItem<int>(value: i, child: new Text($"Item {i}")))]))));

        tester.Tap(Find.Text("Show Menu"));
        tester.PumpAndSettle();

        Offset topRightOfMenu = tester.GetTopRight(Find.ByType<SingleChildScrollView>());
        Offset bottomRightOfMenu = tester.GetBottomRight(Find.ByType<SingleChildScrollView>());

        Assert.Equal(windowPaddingTop + 8.0, topRightOfMenu.Dy);
        Assert.Equal(600.0 - windowPaddingBottom - 8.0, bottomRightOfMenu.Dy); // Screen height is 600.
    }

    // Regression test for https://github.com/flutter/flutter/issues/82874
    [Fact(DisplayName = "PopupMenu position test when have unsafe area - left/right padding")]
    public void PopupMenuPositionTestWhenHaveUnsafeAreaLeftRightPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        var buttonKey = new LabeledGlobalKey<State<StatefulWidget>>(null);
        var padding = EdgeInsets.Only(left: 300.0, top: 32.0, right: 310.0, bottom: 64.0);
        EdgeInsets? mediaQueryPadding = null;

        Widget BuildFrame(double width, double height)
        {
            return new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                builder: (_, child) =>
                {
                    return new MediaQuery(data: new MediaQueryData(Padding: padding), child: child!);
                },
                home: new Scaffold(
                    appBar: new AppBar(
                        title: new Text("PopupMenu Test"),
                        actions: [
                            new PopupMenuButton<int>(
                                child: new SizedBox(
                                    key: buttonKey,
                                    height: height,
                                    width: width,
                                    child: new ColoredBox(color: MaterialColors.Pink)),
                                itemBuilder: _ =>
                                {
                                    return [
                                        new PopupMenuItem<int>(
                                            value: 1,
                                            child: new Builder(builder: context =>
                                            {
                                                mediaQueryPadding = MediaQuery.PaddingOf(context);
                                                // A long long text string.
                                                return new Text(string.Concat(Enumerable.Repeat("-1-", 500)));
                                            })),
                                        new PopupMenuItem<int>(value: 2, child: new Text("-2-"))
                                    ];
                                })
                        ]),
                    body: SizedBox.Shrink()));
        }

        tester.PumpWidget(BuildFrame(20.0, 20.0));

        tester.Tap(Find.ByKey(buttonKey));
        tester.PumpAndSettle();

        Offset button = tester.GetTopRight(Find.ByKey(buttonKey));
        Assert.Equal(new Offset(800.0 - padding.Right, padding.Top), button); // The topPadding is 32.0.

        Offset popupMenuTopRight = tester.GetTopRight(Find.ByType<SingleChildScrollView>());

        // The menu should be positioned directly next to the top of the button.
        // The 8.0 pixels is [_kMenuScreenPadding].
        Assert.Equal(new Offset(800.0 - padding.Right - 8.0, padding.Top + 8.0), popupMenuTopRight);

        Offset popupMenuTopLeft = tester.GetTopLeft(Find.ByType<SingleChildScrollView>());
        Assert.Equal(new Offset(padding.Left + 8.0, padding.Top + 8.0), popupMenuTopLeft);

        Offset popupMenuBottomLeft = tester.GetBottomLeft(Find.ByType<SingleChildScrollView>());
        Assert.Equal(new Offset(padding.Left + 8.0, 600.0 - padding.Bottom - 8.0), popupMenuBottomLeft);

        // The `MediaQueryData.padding` should be removed.
        Assert.Equal(EdgeInsets.Zero, mediaQueryPadding);
    }

    private static Widget BuildFrame(bool? widgetEnableFeedback = null, bool? themeEnableFeedback = null)
    {
        return new MaterialApp(home: new Scaffold(body: new PopupMenuTheme(
            data: new PopupMenuThemeData(EnableFeedback: themeEnableFeedback),
            child: new PopupMenuButton<int>(
                enableFeedback: widgetEnableFeedback,
                child: new Text("Show Menu"),
                itemBuilder: _ =>
                {
                    return [new PopupMenuItem<int>(value: 1, child: new Text("One"))];
                }))));
    }

    [Fact(DisplayName = "PopupMenuItem onTap should be calling after Navigator.pop")]
    public void PopupMenuItemOnTapShouldBeCallingAfterNavigatorPop()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(appBar: new AppBar(actions: [
            new PopupMenuButton<int>(itemBuilder: context => [
                new PopupMenuItem<int>(
                    onTap: () =>
                    {
                        MaterialBottomSheets.ShowModalBottomSheet<object?>(
                            context: context,
                            builder: _ =>
                            {
                                return new SizedBox(
                                    height: 200.0,
                                    child: new Center(child: new Text("ModalBottomSheet")));
                            });
                    },
                    value: 10,
                    child: new Text("ACTION"))
            ])
        ]))));

        tester.Tap(Find.ByType<PopupMenuButton<int>>());
        tester.PumpAndSettle();

        tester.Tap(Find.Text("ACTION"));
        tester.PumpAndSettle();

        // Verify that the ModalBottomSheet is displayed
        Finder modalBottomSheet = Find.Text("ModalBottomSheet");
        Finds.OneWidget(modalBottomSheet);
    }

    [Fact(DisplayName = "Material3 - PopupMenuItem overrides ListTile.titleTextStyle")]
    public void Material3PopupMenuItemOverridesListTileTitleTextStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        Key popupMenuButtonKey = new UniqueKey();
        var theme = new ThemeData();

        Widget BuildMenu()
        {
            return new MaterialApp(
                theme: theme,
                home: new Scaffold(body: new Center(child: new PopupMenuButton<string>(
                    key: popupMenuButtonKey,
                    child: new Text("button"),
                    onSelected: _ => { },
                    itemBuilder: _ =>
                    {
                        return [
                            new PopupMenuItem<string>(value: "0", child: new Text("Item 0")),
                            new PopupMenuItem<string>(value: "1", child: new ListTile(title: new Text("Item 1")))
                        ];
                    }))));
        }

        tester.PumpWidget(BuildMenu());

        // Show the menu.
        tester.Tap(Find.ByKey(popupMenuButtonKey));
        tester.PumpAndSettle();

        // Test popup menu item with a Text widget.
        Assert.Equal(14.0, LabelStyle(tester, "Item 0")!.FontSize);
        Assert.Equal(theme.ColorScheme.OnSurface, LabelStyle(tester, "Item 0")!.Color);

        // Test popup menu item with a ListTile widget.
        Assert.Equal(14.0, LabelStyle(tester, "Item 1")!.FontSize);
        Assert.Equal(theme.ColorScheme.OnSurface, LabelStyle(tester, "Item 1")!.Color);

        // Close the menu.
        tester.TapAt(new Offset(20.0, 20.0));
        tester.PumpAndSettle();

        // Test custom text theme.
        var customTextStyle = new TextStyle(FontSize: 20.0, FontWeight: FontWeight.Bold, FontStyle: FontStyle.Italic);
        theme = (theme with { TextTheme = new TextTheme(labelLarge: customTextStyle) });
        tester.PumpWidget(BuildMenu());

        // Show the menu.
        tester.Tap(Find.ByKey(popupMenuButtonKey));
        tester.PumpAndSettle();

        // Test popup menu item with a Text widget with custom text theme.
        Assert.Equal(customTextStyle.FontSize, LabelStyle(tester, "Item 0")!.FontSize);
        Assert.Equal(customTextStyle.FontWeight, LabelStyle(tester, "Item 0")!.FontWeight);
        Assert.Equal(customTextStyle.FontStyle, LabelStyle(tester, "Item 0")!.FontStyle);

        // Test popup menu item with a ListTile widget with custom text theme.
        Assert.Equal(customTextStyle.FontSize, LabelStyle(tester, "Item 1")!.FontSize);
        Assert.Equal(customTextStyle.FontWeight, LabelStyle(tester, "Item 1")!.FontWeight);
        Assert.Equal(customTextStyle.FontStyle, LabelStyle(tester, "Item 1")!.FontStyle);
    }

    [Fact(DisplayName = "PopupMenuButton does not use root navigator if useRootNavigator is false")]
    public void PopupMenuButtonDoesNotUseRootNavigatorIfUseRootNavigatorIsFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        var rootObserver = new MenuObserver();
        var nestedObserver = new MenuObserver();

        tester.PumpWidget(new MaterialApp(
            navigatorObservers: [rootObserver],
            home: new Navigator(
                observers: [nestedObserver],
                onGenerateRoute: _ =>
                {
                    return new MaterialPageRoute<object?>(builder: _ =>
                    {
                        return new Material.Material(child: new PopupMenuButton<string>(
                            child: new Text("button"),
                            itemBuilder: _ =>
                            {
                                return [
                                    new CheckedPopupMenuItem<string>(value: "item1", child: new Text("item 1")),
                                    new CheckedPopupMenuItem<string>(value: "item2", child: new Text("item 2"))
                                ];
                            }));
                    });
                })));

        // Open the dialog.
        tester.Tap(Find.Text("button"));

        Assert.Equal(0, rootObserver.MenuCount);
        Assert.Equal(1, nestedObserver.MenuCount);
    }

    [Fact(DisplayName = "PopupMenuDivider custom thickness")]
    public void PopupMenuDividerCustomThickness()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new PopupMenuButton<string>(
            onSelected: _ => { },
            child: new Text("Menu Button"),
            itemBuilder: _ => [new PopupMenuDivider(thickness: 5.0)])))));

        tester.Tap(Find.ByType<PopupMenuButton<string>>());
        tester.Pump();
        Container container = tester.Widget<Container>(Find.ByType<Container>());
        var decoration = ((BoxDecoration)container.Decoration!);
        Assert.Equal(5.0, decoration.Border!.Bottom.Width);
    }

    [Fact(DisplayName = "PopupMenuDivider custom indent")]
    public void PopupMenuDividerCustomIndent()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new PopupMenuButton<string>(
            onSelected: _ => { },
            child: new Text("Menu Button"),
            itemBuilder: _ => [new PopupMenuDivider(indent: 5.0)])))));

        tester.Tap(Find.ByType<PopupMenuButton<string>>());
        tester.Pump();
        Container container = tester.Widget<Container>(Find.ByType<Container>());
        EdgeInsets margin = container.Margin!.Value.Resolve(TextDirection.Ltr);
        Assert.Equal(5.0, margin.Left);
    }

    [Fact(DisplayName = "PopupMenuDivider custom color")]
    public void PopupMenuDividerCustomColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new PopupMenuButton<string>(
            onSelected: _ => { },
            child: new Text("Menu Button"),
            itemBuilder: _ => [new PopupMenuDivider(color: MaterialColors.DeepOrange)])))));

        tester.Tap(Find.ByType<PopupMenuButton<string>>());
        tester.Pump();
        Container container = tester.Widget<Container>(Find.ByType<Container>());
        var decoration = ((BoxDecoration)container.Decoration!);
        Assert.Equal(MaterialColors.DeepOrange, decoration.Border!.Bottom.Color);
    }

    [Fact(DisplayName = "PopupMenuDivider custom end indent")]
    public void PopupMenuDividerCustomEndIndent()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new PopupMenuButton<string>(
            onSelected: _ => { },
            child: new Text("Menu Button"),
            itemBuilder: _ => [new PopupMenuDivider(endIndent: 5.0)])))));

        tester.Tap(Find.ByType<PopupMenuButton<string>>());
        tester.Pump();
        Container container = tester.Widget<Container>(Find.ByType<Container>());
        EdgeInsets margin = container.Margin!.Value.Resolve(TextDirection.Ltr);
        Assert.Equal(5.0, margin.Right);
    }

    [Fact(DisplayName = "PopupMenuDivider custom radius")]
    public void PopupMenuDividerCustomRadius()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new PopupMenuButton<string>(
            onSelected: _ => { },
            child: new Text("Menu Button"),
            itemBuilder: _ => [new PopupMenuDivider(radius: BorderRadius.All(Radius.Circular(5)))])))));

        tester.Tap(Find.ByType<PopupMenuButton<string>>());
        tester.Pump();
        Container container = tester.Widget<Container>(Find.ByType<Container>());
        var decoration = ((BoxDecoration)container.Decoration!);
        var borderRadius = decoration.BorderRadius!.Value.Resolve(TextDirection.Ltr);
        Assert.Equal(Radius.Circular(5), borderRadius.BottomLeft);
        Assert.Equal(Radius.Circular(5), borderRadius.BottomRight);
        Assert.Equal(Radius.Circular(5), borderRadius.TopLeft);
        Assert.Equal(Radius.Circular(5), borderRadius.TopRight);
    }

    [Fact(DisplayName = "CheckedPopupMenuItem does not crash at zero area")]
    public void CheckedPopupMenuItemDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new Center(
                        child: SizedBox.Shrink(child: new CheckedPopupMenuItem<string>(child: new Text("X")))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<CheckedPopupMenuItem<string>>()));
    }

    [Fact(DisplayName = "PopupMenuItem does not crash at zero area")]
    public void PopupMenuItemDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new Center(child: SizedBox.Shrink(child: new PopupMenuItem<string>(child: new Text("X")))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<PopupMenuItem<string>>()));
    }

    [Fact(DisplayName = "PopupMenuButton does not crash at zero area")]
    public void PopupMenuButtonDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        // This test case only verifies the layout of the button itself, not the
        // overlay, because there doesn't seem to be a way to open the menu at zero
        // area. Though, this should be sufficient since the overlay has been verified
        // by similar tests for MenuAnchor and PopupMenuItem.
        tester.View.PhysicalSize = Size.Zero;
        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox
            .Shrink(child: new PopupMenuButton<string>(itemBuilder: _ => [
            new PopupMenuItem<string>(value: "X", child: new Text("X"))
        ])))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<PopupMenuButton<string>>()));
    }

    [Fact(DisplayName = "PopupMenuDivider does not crash at zero area")]
    public void PopupMenuDividerDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox.Shrink(child: new PopupMenuDivider()))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<PopupMenuDivider>()));
    }

    private sealed class MenuObserver : NavigatorObserver
    {
        public int MenuCount { get; set; } = 0;

        public override void DidPush(Route route, Route? previousRoute)
        {
            if (route.GetType().Name.Contains("PopupMenuRoute"))
            {
                MenuCount++;
            }
            base.DidPush(route, previousRoute);
        }
    }

    private static TextStyle? LabelStyle(FrameworkDartTester tester, string label)
    {
        return tester.Widget<RichText>(Find.Descendant(
            of: Find.Text(label),
            matching: Find.ByType<RichText>())).Text.Style;
    }
}
