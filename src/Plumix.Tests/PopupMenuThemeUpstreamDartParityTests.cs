using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/popup_menu_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class PopupMenuThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    private IReadOnlySet<WidgetState> _enabled = new HashSet<WidgetState>();

    private IReadOnlySet<WidgetState> _disabled = new HashSet<WidgetState> { WidgetState.Disabled };

    private static PopupMenuThemeData PopupMenuThemeM2() => new PopupMenuThemeData(
        Color: MaterialColors.Orange,
        Shape: new BeveledRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(12))),
        Elevation: 12.0,
        TextStyle: new TextStyle(Color: new Color(0xffffffff), TextBaseline: TextBaseline.Alphabetic),
        MouseCursor: WidgetStateProperty<MouseCursor?>.ResolveWith(states =>
        {
            if (states.Contains(WidgetState.Disabled))
            {
                return SystemMouseCursors.ContextMenu;
            }

            return SystemMouseCursors.Alias;
        }));

    private static PopupMenuThemeData PopupMenuThemeM3() => new PopupMenuThemeData(
        Color: MaterialColors.Orange,
        Shape: new BeveledRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(12))),
        MenuPadding: EdgeInsets.Symmetric(vertical: 9.0),
        Elevation: 12.0,
        ShadowColor: new Color(0xff00ff00),
        SurfaceTintColor: new Color(0xff00ff00),
        LabelTextStyle: WidgetStateProperty<TextStyle?>.ResolveWith(states =>
        {
            if (states.Contains(WidgetState.Disabled))
            {
                return new TextStyle(Color: new Color(0xfff99ff0), FontSize: 12.0);
            }

            return new TextStyle(Color: new Color(0xfff12099), FontSize: 17.0);
        }),
        MouseCursor: WidgetStateProperty<MouseCursor?>.ResolveWith(states =>
        {
            if (states.Contains(WidgetState.Disabled))
            {
                return SystemMouseCursors.ContextMenu;
            }

            return SystemMouseCursors.Alias;
        }),
        IconColor: new Color(0xfff12099),
        IconSize: 17.0);

    private static TextStyle? IconStyle(FrameworkDartTester tester, IconData icon) =>
        tester.Widget<RichText>(Find.Descendant(
        of: Find.ByIcon(icon),
        matching: Find.ByType<RichText>())).Text.Style;

    [Fact(DisplayName = "PopupMenuThemeData copyWith, ==, hashCode basics")]
    public void PopupMenuThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new PopupMenuThemeData().CopyWith(), new PopupMenuThemeData());
        Assert.Equal(new PopupMenuThemeData().CopyWith().GetHashCode(), new PopupMenuThemeData().GetHashCode());
    }

    [Fact(DisplayName = "PopupMenuThemeData lerp special cases")]
    public void PopupMenuThemeDataLerpSpecialCases()
    {
        Assert.Null(PopupMenuThemeData.Lerp(null, null, 0));
        var data = new PopupMenuThemeData();
        Assert.Same(data, PopupMenuThemeData.Lerp(data, data, 0.5));
    }

    [Fact(DisplayName = "PopupMenuThemeData null fields by default")]
    public void PopupMenuThemeDataNullFieldsByDefault()
    {
        var popupMenuTheme = new PopupMenuThemeData();
        Assert.Null(popupMenuTheme.Color);
        Assert.Null(popupMenuTheme.Shape);
        Assert.Null(popupMenuTheme.MenuPadding);
        Assert.Null(popupMenuTheme.Elevation);
        Assert.Null(popupMenuTheme.ShadowColor);
        Assert.Null(popupMenuTheme.SurfaceTintColor);
        Assert.Null(popupMenuTheme.TextStyle);
        Assert.Null(popupMenuTheme.LabelTextStyle);
        Assert.Null(popupMenuTheme.EnableFeedback);
        Assert.Null(popupMenuTheme.MouseCursor);
    }

    [DebugOnlyFact(DisplayName = "Default PopupMenuThemeData debugFillProperties")]
    public void DefaultPopupMenuThemeDataDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new PopupMenuThemeData().DebugFillProperties(builder);

        List<string> description = DescriptionOf(builder);

        Assert.Empty(description);
    }

    [DebugOnlyFact(DisplayName = "PopupMenuThemeData implements debugFillProperties")]
    public void PopupMenuThemeDataImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        WidgetStateProperty<TextStyle?> labelTextStyle = WidgetStateProperty<TextStyle?>.ResolveWith(states =>
            states.Contains(WidgetState.Disabled)
                ? new TextStyle(Color: new Color(0xfffffff5), FontSize: 12.0)
                : new TextStyle(Color: new Color(0xfffffff6), FontSize: 17.0));
        new PopupMenuThemeData(
            Color: new Color(0xfffffff1),
            Shape: new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(2.0))),
            MenuPadding: EdgeInsets.Symmetric(vertical: 12.0),
            Elevation: 2.0,
            ShadowColor: new Color(0xfffffff2),
            SurfaceTintColor: new Color(0xfffffff3),
            TextStyle: new TextStyle(Color: new Color(0xfffffff4)),
            LabelTextStyle: labelTextStyle,
            EnableFeedback: false,
            MouseCursor: WidgetStateMouseCursor.Clickable,
            Position: PopupMenuPosition.Over,
            IconColor: new Color(0xfffffff8),
            IconSize: 31.0).DebugFillProperties(
            builder);

        List<string> description = DescriptionOf(builder);

        Assert.Equal(
            new string[]
            {
                $"color: {new Color(0xfffffff1)}",
                "shape: RoundedRectangleBorder(BorderSide(width: 0.0, style: none), BorderRadius.circular(2.0))",
                "menuPadding: EdgeInsets(0.0, 12.0, 0.0, 12.0)",
                "elevation: 2.0",
                $"shadowColor: {new Color(0xfffffff2)}",
                $"surfaceTintColor: {new Color(0xfffffff3)}",
                $"text style: TextStyle(inherit: true, color: {new Color(0xfffffff4)})",
                $"labelTextStyle: {Diagnostics.DescribeValue(labelTextStyle)}",
                "enableFeedback: false",
                "mouseCursor: WidgetStateMouseCursor(clickable)",
                "position: over",
                $"iconColor: {new Color(0xfffffff8)}",
                "iconSize: 31.0",
            },
            description);
    }

    [DebugOnlyFact(DisplayName = "Passing no PopupMenuThemeData returns defaults")]
    public void PassingNoPopupMenuThemeDataReturnsDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        Key popupButtonKey = new UniqueKey();
        Key popupButtonApp = new UniqueKey();
        Key enabledPopupItemKey = new UniqueKey();
        Key disabledPopupItemKey = new UniqueKey();
        var theme = new ThemeData();

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            key: popupButtonApp,
            home: new Material.Material(
                child: new Column(
                    children: [
                        new Padding(
                            // The padding makes sure the menu has enough space around it to
                            // get properly aligned when displayed (`_kMenuScreenPadding`).
                            insets: EdgeInsets.All(8.0),
                            child: new PopupMenuButton<object?>(
                                key: popupButtonKey,
                                itemBuilder: context => [
                                    new PopupMenuItem<object?>(
                                        key: enabledPopupItemKey,
                                        child: new Text("Enabled PopupMenuItem")),
                                    new PopupMenuDivider(),
                                    new PopupMenuItem<object?>(
                                        key: disabledPopupItemKey,
                                        enabled: false,
                                        child: new Text("Disabled PopupMenuItem")),
                                    new CheckedPopupMenuItem<object?>(child: new Text("Unchecked item")),
                                    new CheckedPopupMenuItem<object?>(@checked: true, child: new Text("Checked item")),
                                ])),
                    ]))));

        // Test default button icon color.
        Assert.Equal(theme.IconTheme.Color, IconStyle(tester, Icons.Adaptive.More)?.Color);

        tester.Tap(Find.ByKey(popupButtonKey));
        tester.PumpAndSettle();

        /// The last Material widget under popupButtonApp is the [PopupMenuButton]
        /// specified above, so by finding the last descendant of popupButtonApp
        /// that is of type Material, this code retrieves the built
        /// [PopupMenuButton].
        Material.Material button = tester.Widget<Material.Material>(
            Find.Descendant(of: Find.ByKey(popupButtonApp), matching: Find.ByType<Material.Material>()).Last);
        Assert.Equal(theme.ColorScheme.SurfaceContainer, button.Color);
        Assert.Equal(theme.ColorScheme.Shadow, button.ShadowColor);
        Assert.Equal(MaterialColors.Transparent, button.SurfaceTintColor);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(4.0))),
            button.Shape);
        Assert.Equal(3.0, button.Elevation);

        /// The last DefaultTextStyle widget under popupItemKey is the
        /// [PopupMenuItem] specified above, so by finding the last descendant of
        /// popupItemKey that is of type DefaultTextStyle, this code retrieves the
        /// built [PopupMenuItem].
        DefaultTextStyle popupMenuItemLabel = tester.Widget<DefaultTextStyle>(
            Find.Descendant(of: Find.ByKey(enabledPopupItemKey), matching: Find.ByType<DefaultTextStyle>()).Last);
        Assert.Equal("Roboto", popupMenuItemLabel.Style.FontFamily);
        Assert.Equal(theme.ColorScheme.OnSurface, popupMenuItemLabel.Style.Color);

        /// Test disabled text color
        popupMenuItemLabel = tester.Widget<DefaultTextStyle>(
            Find.Descendant(of: Find.ByKey(disabledPopupItemKey), matching: Find.ByType<DefaultTextStyle>()).Last);
        Assert.Equal(theme.ColorScheme.OnSurface.WithOpacity(0.38), popupMenuItemLabel.Style.Color);

        Offset topLeftButton = tester.GetTopLeft(Find.ByType<PopupMenuButton<object?>>());
        Offset topLeftMenu = tester.GetTopLeft(Find.ByWidget(button));
        Assert.Equal(topLeftButton, topLeftMenu);

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByKey(disabledPopupItemKey)));
        tester.PumpAndSettle();
        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));
        gesture.Down(tester.GetCenter(Find.ByKey(enabledPopupItemKey)));
        tester.PumpAndSettle();
        Assert.Equal(
            false ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
            ActiveCursor(gesture));

        // Test unchecked CheckedPopupMenuItem label.
        ListTile listTile = tester.Widget<ListTile>(Find.ByType<ListTile>().First);
        Assert.Equal(theme.ColorScheme.OnSurface, listTile.TitleTextStyle?.Color);

        // Test checked CheckedPopupMenuItem label.
        listTile = tester.Widget<ListTile>(Find.ByType<ListTile>().Last);
        Assert.Equal(theme.ColorScheme.OnSurface, listTile.TitleTextStyle?.Color);

        // Check popup menu padding.
        SingleChildScrollView popupMenu = tester.Widget<SingleChildScrollView>(Find.ByType<SingleChildScrollView>());
        Assert.Equal(EdgeInsets.Symmetric(vertical: 8.0), popupMenu.Padding);
    }

    [DebugOnlyFact(DisplayName = "Popup menu uses values from PopupMenuThemeData")]
    public void PopupMenuUsesValuesFromPopupMenuThemeData()
    {
        using FrameworkDartTester tester = CreateTester();
        PopupMenuThemeData popupMenuTheme = PopupMenuThemeM3();
        Key popupButtonKey = new UniqueKey();
        Key popupButtonApp = new UniqueKey();
        Key enabledPopupItemKey = new UniqueKey();
        Key disabledPopupItemKey = new UniqueKey();

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(popupMenuTheme: popupMenuTheme),
            key: popupButtonApp,
            home: new Material.Material(
                child: new Column(
                    children: [
                        new PopupMenuButton<object?>(
                            // The padding is used in the positioning of the menu when the
                            // position is `PopupMenuPosition.under`. Setting it to zero makes
                            // it easier to test.
                            padding: EdgeInsets.Zero,
                            key: popupButtonKey,
                            itemBuilder: context => [
                                new PopupMenuItem<object>(
                                    key: disabledPopupItemKey,
                                    enabled: false,
                                    child: new Text("disabled")),
                                new PopupMenuDivider(),
                                new PopupMenuItem<object>(
                                    key: enabledPopupItemKey,
                                    onTap: () => { },
                                    child: new Text("enabled")),
                                new CheckedPopupMenuItem<object>(child: new Text("Unchecked item")),
                                new CheckedPopupMenuItem<object>(@checked: true, child: new Text("Checked item")),
                            ]),
                    ]))));

        Assert.Equal(popupMenuTheme.IconColor, IconStyle(tester, Icons.Adaptive.More)?.Color);
        Assert.Equal(
            new Size(popupMenuTheme.IconSize!.Value, popupMenuTheme.IconSize!.Value),
            tester.GetSize(Find.ByIcon(Icons.Adaptive.More)));

        tester.Tap(Find.ByKey(popupButtonKey));
        tester.PumpAndSettle();

        /// The last Material widget under popupButtonApp is the [PopupMenuButton]
        /// specified above, so by finding the last descendant of popupButtonApp
        /// that is of type Material, this code retrieves the built
        /// [PopupMenuButton].
        Material.Material button = tester.Widget<Material.Material>(
            Find.Descendant(of: Find.ByKey(popupButtonApp), matching: Find.ByType<Material.Material>()).Last);
        Assert.Equal(MaterialColors.Orange, button.Color);
        Assert.Equal(new Color(0xff00ff00), button.SurfaceTintColor);
        Assert.Equal(new Color(0xff00ff00), button.ShadowColor);
        Assert.Equal(new BeveledRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(12))), button.Shape);
        Assert.Equal(12.0, button.Elevation);

        DefaultTextStyle popupMenuItemLabel = tester.Widget<DefaultTextStyle>(
            Find.Descendant(of: Find.ByKey(enabledPopupItemKey), matching: Find.ByType<DefaultTextStyle>()).Last);
        Assert.Equal(popupMenuTheme.LabelTextStyle?.Resolve(_enabled), popupMenuItemLabel.Style);

        /// Test disabled text color
        popupMenuItemLabel = tester.Widget<DefaultTextStyle>(
            Find.Descendant(of: Find.ByKey(disabledPopupItemKey), matching: Find.ByType<DefaultTextStyle>()).Last);
        Assert.Equal(popupMenuTheme.LabelTextStyle?.Resolve(_disabled), popupMenuItemLabel.Style);

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByKey(disabledPopupItemKey)));
        tester.PumpAndSettle();
        Assert.Equal(
            popupMenuTheme.MouseCursor?.Resolve(_disabled),
            ActiveCursor(gesture));
        gesture.Down(tester.GetCenter(Find.ByKey(enabledPopupItemKey)));
        tester.PumpAndSettle();
        Assert.Equal(
            popupMenuTheme.MouseCursor?.Resolve(_enabled),
            ActiveCursor(gesture));

        // Test unchecked CheckedPopupMenuItem label.
        ListTile listTile = tester.Widget<ListTile>(Find.ByType<ListTile>().First);
        Assert.Equal(popupMenuTheme.LabelTextStyle?.Resolve(_enabled), listTile.TitleTextStyle);

        // Test checked CheckedPopupMenuItem label.
        listTile = tester.Widget<ListTile>(Find.ByType<ListTile>().Last);
        Assert.Equal(popupMenuTheme.LabelTextStyle?.Resolve(_enabled), listTile.TitleTextStyle);

        // Check popup menu padding.
        SingleChildScrollView popupMenu = tester.Widget<SingleChildScrollView>(Find.ByType<SingleChildScrollView>());
        Assert.Equal(popupMenuTheme.MenuPadding, popupMenu.Padding);
    }

    [DebugOnlyFact(DisplayName = "Popup menu widget properties take priority over theme")]
    public void PopupMenuWidgetPropertiesTakePriorityOverTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        PopupMenuThemeData popupMenuTheme = PopupMenuThemeM3();
        Key popupButtonKey = new UniqueKey();
        Key popupButtonApp = new UniqueKey();
        Key popupItemKey = new UniqueKey();

        var color = new Color(0xfff11fff);
        var surfaceTintColor = new Color(0xfff12fff);
        var shadowColor = new Color(0xfff13fff);
        ShapeBorder shape = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(9.0)));
        EdgeInsets menuPadding = EdgeInsets.Zero;
        const double elevation = 7.0;
        var textStyle = new TextStyle(Color: new Color(0xfff14fff), FontSize: 19.0);
        MouseCursor cursor = SystemMouseCursors.Forbidden;
        var iconColor = new Color(0xfff15fff);
        const double iconSize = 21.5;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(popupMenuTheme: popupMenuTheme),
            key: popupButtonApp,
            home: new Material.Material(
                child: new Column(
                    children: [
                        new PopupMenuButton<object?>(
                            key: popupButtonKey,
                            elevation: elevation,
                            shadowColor: shadowColor,
                            surfaceTintColor: surfaceTintColor,
                            color: color,
                            shape: shape,
                            menuPadding: menuPadding,
                            iconColor: iconColor,
                            iconSize: iconSize,
                            itemBuilder: context => [
                                new PopupMenuItem<object?>(
                                    key: popupItemKey,
                                    labelTextStyle: WidgetStateProperty<TextStyle?>.All(textStyle),
                                    mouseCursor: cursor,
                                    child: new Text("Example")),
                                new CheckedPopupMenuItem<object?>(
                                    @checked: true,
                                    labelTextStyle: WidgetStateProperty<TextStyle?>.All(textStyle),
                                    child: new Text("Checked item")),
                            ]),
                    ]))));

        Assert.Equal(iconColor, IconStyle(tester, Icons.Adaptive.More)?.Color);
        Assert.Equal(new Size(iconSize, iconSize), tester.GetSize(Find.ByIcon(Icons.Adaptive.More)));

        tester.Tap(Find.ByKey(popupButtonKey));
        tester.PumpAndSettle();

        /// The last Material widget under popupButtonApp is the [PopupMenuButton]
        /// specified above, so by finding the last descendant of popupButtonApp
        /// that is of type Material, this code retrieves the built
        /// [PopupMenuButton].
        Material.Material button = tester.Widget<Material.Material>(
            Find.Descendant(of: Find.ByKey(popupButtonApp), matching: Find.ByType<Material.Material>()).Last);
        Assert.Equal(color, button.Color);
        Assert.Equal(shape, button.Shape);
        Assert.Equal(elevation, button.Elevation);
        Assert.Equal(shadowColor, button.ShadowColor);
        Assert.Equal(surfaceTintColor, button.SurfaceTintColor);

        /// The last DefaultTextStyle widget under popupItemKey is the
        /// [PopupMenuItem] specified above, so by finding the last descendant of
        /// popupItemKey that is of type DefaultTextStyle, this code retrieves the
        /// built [PopupMenuItem].
        DefaultTextStyle text = tester.Widget<DefaultTextStyle>(
            Find.Descendant(of: Find.ByKey(popupItemKey), matching: Find.ByType<DefaultTextStyle>()).Last);
        Assert.Equal(textStyle, text.Style);

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByKey(popupItemKey)));
        tester.PumpAndSettle();
        Assert.Equal(cursor, ActiveCursor(gesture));

        // Test CheckedPopupMenuItem label.
        ListTile listTile = tester.Widget<ListTile>(Find.ByType<ListTile>().First);
        Assert.Equal(textStyle, listTile.TitleTextStyle);

        // Check popup menu padding.
        SingleChildScrollView popupMenu = tester.Widget<SingleChildScrollView>(Find.ByType<SingleChildScrollView>());
        Assert.Equal(EdgeInsets.Zero, popupMenu.Padding);
    }

    // These tests are only relevant for Material 2. Once Material 2
    // support is deprecated and the APIs are removed, these tests
    // can be deleted.
    [DebugOnlyFact(DisplayName = "Material 2 Passing no PopupMenuThemeData returns defaults")]
    public void Material2PassingNoPopupMenuThemeDataReturnsDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        Key popupButtonKey = new UniqueKey();
        Key popupButtonApp = new UniqueKey();
        Key enabledPopupItemKey = new UniqueKey();
        Key disabledPopupItemKey = new UniqueKey();
        var theme = new ThemeData(useMaterial3: false);

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            key: popupButtonApp,
            home: new Material.Material(
                child: new Column(
                    children: [
                        new Padding(
                            // The padding makes sure the menu has enough space around it to
                            // get properly aligned when displayed (`_kMenuScreenPadding`).
                            insets: EdgeInsets.All(8.0),
                            child: new PopupMenuButton<object?>(
                                key: popupButtonKey,
                                itemBuilder: context => [
                                    new PopupMenuItem<object?>(
                                        key: enabledPopupItemKey,
                                        child: new Text("Enabled PopupMenuItem")),
                                    new PopupMenuDivider(),
                                    new PopupMenuItem<object?>(
                                        key: disabledPopupItemKey,
                                        enabled: false,
                                        child: new Text("Disabled PopupMenuItem")),
                                ])),
                    ]))));

        tester.Tap(Find.ByKey(popupButtonKey));
        tester.PumpAndSettle();

        /// The last Material widget under popupButtonApp is the [PopupMenuButton]
        /// specified above, so by finding the last descendant of popupButtonApp
        /// that is of type Material, this code retrieves the built
        /// [PopupMenuButton].
        Material.Material button = tester.Widget<Material.Material>(
            Find.Descendant(of: Find.ByKey(popupButtonApp), matching: Find.ByType<Material.Material>()).Last);
        Assert.Null(button.Color);
        Assert.Null(button.Shape);
        Assert.Equal(8.0, button.Elevation);

        /// The last DefaultTextStyle widget under popupItemKey is the
        /// [PopupMenuItem] specified above, so by finding the last descendant of
        /// popupItemKey that is of type DefaultTextStyle, this code retrieves the
        /// built [PopupMenuItem].
        DefaultTextStyle enabledText = tester.Widget<DefaultTextStyle>(
            Find.Descendant(of: Find.ByKey(enabledPopupItemKey), matching: Find.ByType<DefaultTextStyle>()).Last);
        Assert.Equal("Roboto", enabledText.Style.FontFamily);
        Assert.Equal(new Color(0xdd000000), enabledText.Style.Color);

        /// Test disabled text color
        DefaultTextStyle disabledText = tester.Widget<DefaultTextStyle>(
            Find.Descendant(of: Find.ByKey(disabledPopupItemKey), matching: Find.ByType<DefaultTextStyle>()).Last);
        Assert.Equal(theme.DisabledColor, disabledText.Style.Color);

        Offset topLeftButton = tester.GetTopLeft(Find.ByType<PopupMenuButton<object?>>());
        Offset topLeftMenu = tester.GetTopLeft(Find.ByWidget(button));
        Assert.Equal(topLeftButton, topLeftMenu);

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByKey(disabledPopupItemKey)));
        tester.PumpAndSettle();
        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));
        gesture.Down(tester.GetCenter(Find.ByKey(enabledPopupItemKey)));
        tester.PumpAndSettle();
        Assert.Equal(
            false ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
            ActiveCursor(gesture));

        // Check popup menu padding.
        SingleChildScrollView popupMenu = tester.Widget<SingleChildScrollView>(Find.ByType<SingleChildScrollView>());
        Assert.Equal(EdgeInsets.Symmetric(vertical: 8.0), popupMenu.Padding);
    }

    [DebugOnlyFact(DisplayName = "Material 2 Popup menu uses values from PopupMenuThemeData")]
    public void Material2PopupMenuUsesValuesFromPopupMenuThemeData()
    {
        using FrameworkDartTester tester = CreateTester();
        PopupMenuThemeData popupMenuTheme = PopupMenuThemeM2();
        Key popupButtonKey = new UniqueKey();
        Key popupButtonApp = new UniqueKey();
        Key enabledPopupItemKey = new UniqueKey();
        Key disabledPopupItemKey = new UniqueKey();

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(popupMenuTheme: popupMenuTheme, useMaterial3: false),
            key: popupButtonApp,
            home: new Material.Material(
                child: new Column(
                    children: [
                        new PopupMenuButton<object?>(
                            // The padding is used in the positioning of the menu when the
                            // position is `PopupMenuPosition.under`. Setting it to zero makes
                            // it easier to test.
                            padding: EdgeInsets.Zero,
                            key: popupButtonKey,
                            itemBuilder: context => [
                                new PopupMenuItem<object>(
                                    key: disabledPopupItemKey,
                                    enabled: false,
                                    child: new Text("disabled")),
                                new PopupMenuDivider(),
                                new PopupMenuItem<object>(
                                    key: enabledPopupItemKey,
                                    onTap: () => { },
                                    child: new Text("enabled")),
                            ]),
                    ]))));

        tester.Tap(Find.ByKey(popupButtonKey));
        tester.PumpAndSettle();

        /// The last Material widget under popupButtonApp is the [PopupMenuButton]
        /// specified above, so by finding the last descendant of popupButtonApp
        /// that is of type Material, this code retrieves the built
        /// [PopupMenuButton].
        Material.Material button = tester.Widget<Material.Material>(
            Find.Descendant(of: Find.ByKey(popupButtonApp), matching: Find.ByType<Material.Material>()).Last);
        Assert.Equal(popupMenuTheme.Color, button.Color);
        Assert.Equal(popupMenuTheme.Shape, button.Shape);
        Assert.Equal(popupMenuTheme.Elevation, button.Elevation);

        /// The last DefaultTextStyle widget under popupItemKey is the
        /// [PopupMenuItem] specified above, so by finding the last descendant of
        /// popupItemKey that is of type DefaultTextStyle, this code retrieves the
        /// built [PopupMenuItem].
        DefaultTextStyle text = tester.Widget<DefaultTextStyle>(
            Find.Descendant(of: Find.ByKey(enabledPopupItemKey), matching: Find.ByType<DefaultTextStyle>()).Last);
        Assert.Equal(popupMenuTheme.TextStyle, text.Style);

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByKey(disabledPopupItemKey)));
        tester.PumpAndSettle();
        Assert.Equal(
            popupMenuTheme.MouseCursor?.Resolve(_disabled),
            ActiveCursor(gesture));
        gesture.Down(tester.GetCenter(Find.ByKey(enabledPopupItemKey)));
        tester.PumpAndSettle();
        Assert.Equal(
            popupMenuTheme.MouseCursor?.Resolve(_enabled),
            ActiveCursor(gesture));
    }

    [DebugOnlyFact(DisplayName = "Material 2 Popup menu widget properties take priority over theme")]
    public void Material2PopupMenuWidgetPropertiesTakePriorityOverTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        PopupMenuThemeData popupMenuTheme = PopupMenuThemeM2();
        Key popupButtonKey = new UniqueKey();
        Key popupButtonApp = new UniqueKey();
        Key popupItemKey = new UniqueKey();

        Color color = MaterialColors.Purple;
        Color surfaceTintColor = MaterialColors.Amber;
        Color shadowColor = MaterialColors.Green;
        ShapeBorder shape = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(9.0)));
        const double elevation = 7.0;
        var textStyle = new TextStyle(Color: new Color(0xffffffef), FontSize: 19.0);
        MouseCursor cursor = SystemMouseCursors.Forbidden;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(popupMenuTheme: popupMenuTheme),
            key: popupButtonApp,
            home: new Material.Material(
                child: new Column(
                    children: [
                        new PopupMenuButton<object?>(
                            key: popupButtonKey,
                            elevation: elevation,
                            shadowColor: shadowColor,
                            surfaceTintColor: surfaceTintColor,
                            color: color,
                            shape: shape,
                            itemBuilder: context => [
                                new PopupMenuItem<object?>(
                                    key: popupItemKey,
                                    labelTextStyle: WidgetStateProperty<TextStyle?>.All(textStyle),
                                    mouseCursor: cursor,
                                    child: new Text("Example")),
                            ]),
                    ]))));

        tester.Tap(Find.ByKey(popupButtonKey));
        tester.PumpAndSettle();

        /// The last Material widget under popupButtonApp is the [PopupMenuButton]
        /// specified above, so by finding the last descendant of popupButtonApp
        /// that is of type Material, this code retrieves the built
        /// [PopupMenuButton].
        Material.Material button = tester.Widget<Material.Material>(
            Find.Descendant(of: Find.ByKey(popupButtonApp), matching: Find.ByType<Material.Material>()).Last);
        Assert.Equal(color, button.Color);
        Assert.Equal(shape, button.Shape);
        Assert.Equal(elevation, button.Elevation);
        Assert.Equal(shadowColor, button.ShadowColor);
        Assert.Equal(surfaceTintColor, button.SurfaceTintColor);

        /// The last DefaultTextStyle widget under popupItemKey is the
        /// [PopupMenuItem] specified above, so by finding the last descendant of
        /// popupItemKey that is of type DefaultTextStyle, this code retrieves the
        /// built [PopupMenuItem].
        DefaultTextStyle text = tester.Widget<DefaultTextStyle>(
            Find.Descendant(of: Find.ByKey(popupItemKey), matching: Find.ByType<DefaultTextStyle>()).Last);
        Assert.Equal(textStyle, text.Style);

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByKey(popupItemKey)));
        tester.PumpAndSettle();
        Assert.Equal(cursor, ActiveCursor(gesture));
    }
}
