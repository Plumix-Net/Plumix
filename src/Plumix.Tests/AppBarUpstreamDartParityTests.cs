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

// Dart parity source: material_ui/test/app_bar_test.dart (material_ui 1.14.0)

[Collection(SchedulerTestCollection.Name)]
public sealed class AppBarUpstreamDartParityTests : UpstreamDartTestBase
{
    private void SetUp1()
    {
        SemanticsNode.DebugResetSemanticsIdCounter();
    }

    [Fact(DisplayName = "AppBar centers title on iOS")]
    public void AppBarCentersTitleOnIOS()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: TargetPlatform.Android),
            home: new Scaffold(appBar: new AppBar(title: new Text("X")))));

        Finder title = Find.Text("X");
        Offset center = tester.GetCenter(title);
        Size size = tester.GetSize(title);
        Assert.True(center.Dx < 400 - size.Width / 2.0);

        foreach (var platform in ((TargetPlatform[])[TargetPlatform.IOS, TargetPlatform.MacOS]))
        {
            // Clear the widget tree to avoid animating between platforms.
            tester.PumpWidget(new Container(key: new UniqueKey()));

            tester.PumpWidget(new MaterialApp(
                theme: new ThemeData(platform: platform),
                home: new Scaffold(appBar: new AppBar(title: new Text("X")))));

            center = tester.GetCenter(title);
            size = tester.GetSize(title);
            Assert.True(center.Dx > 400 - size.Width / 2.0);
            Assert.True(center.Dx < 400 + size.Width / 2.0);

            // One action is still centered.
            tester.PumpWidget(new MaterialApp(
                theme: new ThemeData(platform: platform),
                home: new Scaffold(appBar: new AppBar(title: new Text("X"), actions: [new Icon(Icons.ThumbUp)]))));

            center = tester.GetCenter(title);
            size = tester.GetSize(title);
            Assert.True(center.Dx > 400 - size.Width / 2.0);
            Assert.True(center.Dx < 400 + size.Width / 2.0);

            // Two actions is left aligned again.
            tester.PumpWidget(new MaterialApp(
                theme: new ThemeData(platform: platform),
                home: new Scaffold(appBar: new AppBar(
                    title: new Text("X"),
                    actions: [new Icon(Icons.ThumbUp), new Icon(Icons.ThumbUp)]))));

            center = tester.GetCenter(title);
            size = tester.GetSize(title);
            Assert.True(center.Dx < 400 - size.Width / 2.0);
        }
    }

    [Fact(DisplayName = "AppBar centerTitle:true centers on Android")]
    public void AppBarCenterTitleTrueCentersOnAndroid()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: TargetPlatform.Android),
            home: new Scaffold(appBar: new AppBar(centerTitle: true, title: new Text("X")))));

        Finder title = Find.Text("X");
        Offset center = tester.GetCenter(title);
        Size size = tester.GetSize(title);
        Assert.True(center.Dx > 400 - size.Width / 2.0);
        Assert.True(center.Dx < 400 + size.Width / 2.0);
    }

    [Fact(DisplayName = "AppBar centerTitle:false title start edge is 16.0 (LTR)")]
    public void AppBarCenterTitleFalseTitleStartEdgeIs160LTR()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(appBar: new AppBar(
            centerTitle: false,
            title: new Placeholder(key: new ValueKey<string>("X"))))));

        Finder titleWidget = Find.ByKey(new ValueKey<string>("X"));
        Assert.Equal(16.0, tester.GetTopLeft(titleWidget).Dx);
        Assert.Equal(800 - 16.0, tester.GetTopRight(titleWidget).Dx);
    }

    [Fact(DisplayName = "AppBar centerTitle:false title start edge is 16.0 (RTL)")]
    public void AppBarCenterTitleFalseTitleStartEdgeIs160RTL()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Scaffold(appBar: new AppBar(
                centerTitle: false,
                title: new Placeholder(key: new ValueKey<string>("X")))))));

        Finder titleWidget = Find.ByKey(new ValueKey<string>("X"));
        Assert.Equal(800.0 - 16.0, tester.GetTopRight(titleWidget).Dx);
        Assert.Equal(16.0, tester.GetTopLeft(titleWidget).Dx);
    }

    [Fact(DisplayName = "AppBar titleSpacing:32 title start edge is 32.0 (LTR)")]
    public void AppBarTitleSpacing32TitleStartEdgeIs320LTR()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(appBar: new AppBar(
            centerTitle: false,
            titleSpacing: 32.0,
            title: new Placeholder(key: new ValueKey<string>("X"))))));

        Finder titleWidget = Find.ByKey(new ValueKey<string>("X"));
        Assert.Equal(32.0, tester.GetTopLeft(titleWidget).Dx);
        Assert.Equal(800 - 32.0, tester.GetTopRight(titleWidget).Dx);
    }

    [Fact(DisplayName = "AppBar titleSpacing:32 title start edge is 32.0 (RTL)")]
    public void AppBarTitleSpacing32TitleStartEdgeIs320RTL()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Scaffold(appBar: new AppBar(
                centerTitle: false,
                titleSpacing: 32.0,
                title: new Placeholder(key: new ValueKey<string>("X")))))));

        Finder titleWidget = Find.ByKey(new ValueKey<string>("X"));
        Assert.Equal(800.0 - 32.0, tester.GetTopRight(titleWidget).Dx);
        Assert.Equal(32.0, tester.GetTopLeft(titleWidget).Dx);
    }

    [Fact(DisplayName = "AppBar centerTitle:false leading button title left edge is 72.0 (LTR)")]
    public void AppBarCenterTitleFalseLeadingButtonTitleLeftEdgeIs720LTR()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            appBar: new AppBar(centerTitle: false, title: new Text("X")),
            drawer: new Drawer())));

        Assert.Equal(72.0, tester.GetTopLeft(Find.Text("X")).Dx);
    }

    [Fact(DisplayName = "AppBar centerTitle:false leading button title left edge is 72.0 (RTL)")]
    public void AppBarCenterTitleFalseLeadingButtonTitleLeftEdgeIs720RTL()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Scaffold(
                appBar: new AppBar(centerTitle: false, title: new Text("X")),
                drawer: new Drawer()))));

        Assert.Equal(800.0 - 72.0, tester.GetTopRight(Find.Text("X")).Dx);
    }

    [Fact(DisplayName = "AppBar centerTitle:false title overflow OK")]
    public void AppBarCenterTitleFalseTitleOverflowOK()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // The app bar's title should be constrained to fit within the available space
        // between the leading and actions widgets.
        Key titleKey = new UniqueKey();
        Widget leading = new Container();
        List<Widget> actions = [];

        Widget BuildApp()
        {
            return new MaterialApp(home: new Scaffold(appBar: new AppBar(
                leading: leading,
                centerTitle: false,
                title: new Container(key: titleKey, constraints: BoxConstraints.Loose(new Size(1000.0, 1000.0))),
                actions: actions)));
        }

        tester.PumpWidget(BuildApp());

        Finder title = Find.ByKey(titleKey);
        Assert.Equal(72.0, tester.GetTopLeft(title).Dx);
        Assert.Equal(800.0 - 56.0 - 16.0 - 16.0, tester.GetSize(title).Width);

        actions = [new SizedBox(width: 100.0), new SizedBox(width: 100.0)];
        tester.PumpWidget(BuildApp());

        Assert.Equal(72.0, tester.GetTopLeft(title).Dx);
        // The title shrinks by 200.0 to allow for the actions widgets.
        Assert.Equal(800.0 - 56.0 - 16.0 - 16.0 - 200.0, tester.GetSize(title).Width); // Actions' width.

        leading = new Container(); // AppBar will constrain the width to 24.0
        tester.PumpWidget(BuildApp());
        Assert.Equal(72.0, tester.GetTopLeft(title).Dx);
        // Adding a leading widget shouldn't effect the title's size
        Assert.Equal(800.0 - 56.0 - 16.0 - 16.0 - 200.0, tester.GetSize(title).Width);
    }

    [Fact(DisplayName = "AppBar centerTitle:true title overflow OK (LTR)")]
    public void AppBarCenterTitleTrueTitleOverflowOKLTR()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // The app bar's title should be constrained to fit within the available space
        // between the leading and actions widgets. When it's also centered it may
        // also be start or end justified if it doesn't fit in the overall center.
        Key titleKey = new UniqueKey();
        double titleWidth = 700.0;
        Widget? leading = new Container();
        List<Widget> actions = [];

        Widget BuildApp()
        {
            return new MaterialApp(home: new Scaffold(appBar: new AppBar(
                leading: leading,
                centerTitle: true,
                title: new Container(key: titleKey, constraints: BoxConstraints.Loose(new Size(titleWidth, 1000.0))),
                actions: actions)));
        }

        // Centering a title with width 700 within the 800 pixel wide test widget
        // would mean that its start edge would have to be 50. The material spec says
        // that the start edge of the title must be at least 72.
        tester.PumpWidget(BuildApp());

        Finder title = Find.ByKey(titleKey);
        Assert.Equal(72.0, tester.GetTopLeft(title).Dx);
        Assert.Equal(700.0, tester.GetSize(title).Width);

        // Centering a title with width 620 within the 800 pixel wide test widget
        // would mean that its start edge would have to be 90. We reserve 72
        // on the start and the padded actions occupy 96 on the end. That
        // leaves 632, so the title is end justified but its width isn't changed.
        tester.PumpWidget(BuildApp());
        leading = null;
        titleWidth = 620.0;
        actions = [new SizedBox(width: 48.0), new SizedBox(width: 48.0)];
        tester.PumpWidget(BuildApp());
        Assert.Equal(800 - 620 - 48 - 48 - 16, tester.GetTopLeft(title).Dx);
        Assert.Equal(620.0, tester.GetSize(title).Width);
    }

    [Fact(DisplayName = "AppBar centerTitle:true title overflow OK (RTL)")]
    public void AppBarCenterTitleTrueTitleOverflowOKRTL()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // The app bar's title should be constrained to fit within the available space
        // between the leading and actions widgets. When it's also centered it may
        // also be start or end justified if it doesn't fit in the overall center.
        Key titleKey = new UniqueKey();
        double titleWidth = 700.0;
        Widget? leading = new Container();
        List<Widget> actions = [];

        Widget BuildApp()
        {
            return new MaterialApp(home: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new Scaffold(appBar: new AppBar(
                    leading: leading,
                    centerTitle: true,
                    title: new Container(
                        key: titleKey,
                        constraints: BoxConstraints.Loose(new Size(titleWidth, 1000.0))),
                    actions: actions))));
        }

        // Centering a title with width 700 within the 800 pixel wide test widget
        // would mean that its start edge would have to be 50. The material spec says
        // that the start edge of the title must be at least 72.
        tester.PumpWidget(BuildApp());

        Finder title = Find.ByKey(titleKey);
        Assert.Equal(800.0 - 72.0, tester.GetTopRight(title).Dx);
        Assert.Equal(700.0, tester.GetSize(title).Width);

        // Centering a title with width 620 within the 800 pixel wide test widget
        // would mean that its start edge would have to be 90. We reserve 72
        // on the start and the padded actions occupy 96 on the end. That
        // leaves 632, so the title is end justified but its width isn't changed.
        tester.PumpWidget(BuildApp());
        leading = null;
        titleWidth = 620.0;
        actions = [new SizedBox(width: 48.0), new SizedBox(width: 48.0)];
        tester.PumpWidget(BuildApp());
        Assert.Equal(620 + 48 + 48 + 16, tester.GetTopRight(title).Dx);
        Assert.Equal(620.0, tester.GetSize(title).Width);
    }

    [Fact(DisplayName = "AppBar with no Scaffold")]
    public void AppBarWithNoScaffold()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new SizedBox(
            height: MaterialConstants.ToolbarHeight,
            child: new AppBar(
                leading: new Text("L"),
                title: new Text("No Scaffold"),
                actions: [new Text("A1"), new Text("A2")]))));

        Finds.OneWidget(Find.Text("L"));
        Finds.OneWidget(Find.Text("No Scaffold"));
        Finds.OneWidget(Find.Text("A1"));
        Finds.OneWidget(Find.Text("A2"));
    }

    [Fact(DisplayName = "AppBar drawer icon has default size")]
    public void AppBarDrawerIconHasDefaultSize()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            appBar: new AppBar(title: new Text("Howdy!")),
            drawer: new Drawer())));
        double iconSize = IconThemeData.Fallback.Size!.Value;
        Assert.Equal(new Size(iconSize, iconSize), tester.GetSize(Find.ByIcon(Icons.Menu)));
    }

    [Fact(DisplayName = "Material3 - AppBar drawer icon has default color")]
    public void Material3AppBarDrawerIconHasDefaultColor()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var themeData = ThemeData.From(colorScheme: ColorScheme.Light());
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(appBar: new AppBar(title: new Text("Howdy!")), drawer: new Drawer())));

        Assert.Equal(themeData.ColorScheme.OnSurfaceVariant, IconStyle(tester, Icons.Menu)?.Color);
    }

    [Fact(DisplayName = "AppBar drawer icon is sized by iconTheme")]
    public void AppBarDrawerIconIsSizedByIconTheme()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            appBar: new AppBar(title: new Text("Howdy!"), iconTheme: new IconThemeData(Size: 30)),
            drawer: new Drawer())));
        Assert.Equal(new Size(30, 30), tester.GetSize(Find.ByIcon(Icons.Menu)));
    }

    [Fact(DisplayName = "AppBar drawer icon is colored by iconTheme")]
    public void AppBarDrawerIconIsColoredByIconTheme()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var themeData = ThemeData.From(colorScheme: ColorScheme.Light());
        var color = new Color(0xFF2196F3);

        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(
                appBar: new AppBar(title: new Text("Howdy!"), iconTheme: new IconThemeData(Color: color)),
                drawer: new Drawer())));

        Assert.Equal(color, IconStyle(tester, Icons.Menu)?.Color);
    }

    [Fact(DisplayName = "AppBar endDrawer icon has default size")]
    public void AppBarEndDrawerIconHasDefaultSize()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            appBar: new AppBar(title: new Text("Howdy!")),
            endDrawer: new Drawer())));

        double iconSize = IconThemeData.Fallback.Size!.Value;
        Assert.Equal(new Size(iconSize, iconSize), tester.GetSize(Find.ByIcon(Icons.Menu)));
    }

    [Fact(DisplayName = "Material3 - AppBar endDrawer icon has default color")]
    public void Material3AppBarEndDrawerIconHasDefaultColor()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var themeData = ThemeData.From(colorScheme: ColorScheme.Light());
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(appBar: new AppBar(title: new Text("Howdy!")), endDrawer: new Drawer())));

        Assert.Equal(themeData.ColorScheme.OnSurfaceVariant, IconStyle(tester, Icons.Menu)?.Color);
    }

    [Fact(DisplayName = "AppBar endDrawer icon is sized by iconTheme")]
    public void AppBarEndDrawerIconIsSizedByIconTheme()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            appBar: new AppBar(title: new Text("Howdy!"), iconTheme: new IconThemeData(Size: 30)),
            endDrawer: new Drawer())));
        Assert.Equal(new Size(30, 30), tester.GetSize(Find.ByIcon(Icons.Menu)));
    }

    [Fact(DisplayName = "AppBar endDrawer icon is colored by iconTheme")]
    public void AppBarEndDrawerIconIsColoredByIconTheme()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var themeData = ThemeData.From(colorScheme: ColorScheme.Light());
        var color = new Color(0xFF2196F3);

        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(
                appBar: new AppBar(title: new Text("Howdy!"), iconTheme: new IconThemeData(Color: color)),
                endDrawer: new Drawer())));

        Assert.Equal(color, IconStyle(tester, Icons.Menu)?.Color);
    }

    [Fact(DisplayName = "Material3 - leading widget extends to edge and is square")]
    public void Material3LeadingWidgetExtendsToEdgeAndIsSquare()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData(platform: TargetPlatform.Android);
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(
                appBar: new AppBar(
                    leading: new IconButton(icon: new Icon(Icons.Menu), onPressed: () => { }),
                    title: new Text("X")),
                drawer: new Column())));

        // Default IconButton has a size of (48x48).
        Finder hamburger = Find.ByType<IconButton>();
        Assert.Equal(new Offset(4.0, 4.0), tester.GetTopLeft(hamburger));
        Assert.Equal(new Size(48.0, 48.0), tester.GetSize(hamburger));

        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(appBar: new AppBar(leading: new Container(), title: new Text("X")))));

        // Default leading widget has a size of (56x56).
        Finder leadingBox = Find.ByType<Container>();
        Assert.Equal(Offset.Zero, tester.GetTopLeft(leadingBox));
        Assert.Equal(new Size(56.0, 56.0), tester.GetSize(leadingBox));

        // The custom leading widget should still be 56x56 even if its size is smaller.
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(appBar: new AppBar(
                leading: new SizedBox(height: 36, width: 36),
                title: new Text("X")))));

        Finder leading = Find.ByType<SizedBox>();
        Assert.Equal(Offset.Zero, tester.GetTopLeft(leading));
        Assert.Equal(new Size(56.0, 56.0), tester.GetSize(leading));
    }

    [Fact(DisplayName = "Material3 - Action is 4dp from edge and 48dp min")]
    public void Material3ActionIs4dpFromEdgeAnd48dpMin()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(platform: TargetPlatform.Android);
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(appBar: new AppBar(
                title: new Text("X"),
                actions: [
                    new IconButton(icon: new Icon(Icons.Share), onPressed: null, tooltip: "Share", iconSize: 20.0),
                    new IconButton(icon: new Icon(Icons.Add), onPressed: null, tooltip: "Add", iconSize: 60.0)
                ]))));

        Finder addButton = Find.WidgetWithIcon<IconButton>(Icons.Add);
        Assert.Equal(new Offset(800.0, 0.0), tester.GetTopRight(addButton));
        // It's still the size it was plus the 2 * 8dp padding from IconButton.
        Assert.Equal(new Size(60.0 + 2 * 8.0, 56.0), tester.GetSize(addButton));

        Finder shareButton = Find.WidgetWithIcon<IconButton>(Icons.Share);
        // The 20dp icon is expanded to fill the IconButton's touch target to 48dp.
        Assert.Equal(new Size(48.0, 48.0), tester.GetSize(shareButton));
    }

    [Fact(DisplayName = "Material3 - AppBar uses the specified elevation or defaults to 0")]
    public void Material3AppBarUsesTheSpecifiedElevationOrDefaultsTo0()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        Widget BuildAppBar(double? elevation = null)
        {
            return new MaterialApp(home: new Scaffold(appBar: new AppBar(
                title: new Text("Title"),
                elevation: elevation)));
        }

        Material.Material GetMaterial() =>
            tester.Widget<Material.Material>(Find.Descendant(
                of: Find.ByType<AppBar>(),
                matching: Find.ByType<Material.Material>()));

        // Default elevation should be used for the material.
        tester.PumpWidget(BuildAppBar());
        Assert.Equal(0.0, GetMaterial().Elevation);

        // AppBar should use the specified elevation.
        tester.PumpWidget(BuildAppBar(8.0));
        Assert.Equal(8.0, GetMaterial().Elevation);
    }

    [Fact(DisplayName = "Material3 - scrolledUnderElevation with nested scroll view")]
    public void Material3ScrolledUnderElevationWithNestedScrollView()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        Widget BuildAppBar(double? scrolledUnderElevation = null)
        {
            return new MaterialApp(home: new Scaffold(
                appBar: new AppBar(
                    title: new Text("Title"),
                    scrolledUnderElevation: scrolledUnderElevation,
                    notificationPredicate: notification =>
                    {
                        return notification.Depth == 1;
                    }),
                body: ListView.Builder(
                    scrollDirection: Axis.Horizontal,
                    itemCount: 4,
                    itemBuilder: (_, _) =>
                    {
                        return new SizedBox(
                            height: 600.0,
                            width: 800.0,
                            child: ListView.Builder(
                                itemCount: 100,
                                itemBuilder: (_, index) => new ListTile(title: new Text($"Item {index}"))));
                    })));
        }

        Material.Material GetMaterial() =>
            tester.Widget<Material.Material>(Find.Descendant(
                of: Find.ByType<AppBar>(),
                matching: Find.ByType<Material.Material>()));

        tester.PumpWidget(BuildAppBar(scrolledUnderElevation: 10));
        // Starts with the base elevation.
        Assert.Equal(0.0, GetMaterial().Elevation);

        tester.Fling(Find.Text("Item 2"), new Offset(0.0, -600.0), 2000.0);
        tester.PumpAndSettle();

        // After scrolling it should be the scrolledUnderElevation.
        Assert.Equal(10.0, GetMaterial().Elevation);
    }

    [Fact(DisplayName = "AppBar dimensions, with and without bottom, primary")]
    public void AppBarDimensionsWithAndWithoutBottomPrimary()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var topPadding100 = new MediaQueryData(Padding: EdgeInsets.Only(top: 100.0));

        tester.PumpWidget(new Localizations(
            locale: new Locale("en", "US"),
            delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: topPadding100,
                    child: new Scaffold(primary: false, appBar: new AppBar())))));
        Assert.Equal(0.0, AppBarTestHelpers.AppBarTop(tester));
        Assert.Equal(MaterialConstants.ToolbarHeight, AppBarTestHelpers.AppBarHeight(tester));

        tester.PumpWidget(new Localizations(
            locale: new Locale("en", "US"),
            delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: topPadding100,
                    child: new Scaffold(appBar: new AppBar(title: new Text("title")))))));
        Assert.Equal(0.0, AppBarTestHelpers.AppBarTop(tester));
        Assert.True(tester.GetTopLeft(Find.Text("title")).Dy > 100.0);
        Assert.Equal(MaterialConstants.ToolbarHeight + 100.0, AppBarTestHelpers.AppBarHeight(tester));

        tester.PumpWidget(new Localizations(
            locale: new Locale("en", "US"),
            delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: topPadding100,
                    child: new Scaffold(
                        primary: false,
                        appBar: new AppBar(bottom: new PreferredSize(
                            preferredSize: Size.FromHeight(200.0),
                            child: new Container())))))));
        Assert.Equal(0.0, AppBarTestHelpers.AppBarTop(tester));
        Assert.Equal(MaterialConstants.ToolbarHeight + 200.0, AppBarTestHelpers.AppBarHeight(tester));

        tester.PumpWidget(new Localizations(
            locale: new Locale("en", "US"),
            delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: topPadding100,
                    child: new Scaffold(appBar: new AppBar(bottom: new PreferredSize(
                        preferredSize: Size.FromHeight(200.0),
                        child: new Container())))))));
        Assert.Equal(0.0, AppBarTestHelpers.AppBarTop(tester));
        Assert.Equal(MaterialConstants.ToolbarHeight + 100.0 + 200.0, AppBarTestHelpers.AppBarHeight(tester));

        tester.PumpWidget(new Localizations(
            locale: new Locale("en", "US"),
            delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: topPadding100,
                    child: new AppBar(primary: false, title: new Text("title"))))));
        Assert.Equal(0.0, AppBarTestHelpers.AppBarTop(tester));
        Assert.True(tester.GetTopLeft(Find.Text("title")).Dy < 100.0);
    }

    [Fact(DisplayName = "AppBar in body excludes bottom SafeArea padding")]
    public void AppBarInBodyExcludesBottomSafeAreaPadding()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/26163
        tester.PumpWidget(new Localizations(
            locale: new Locale("en", "US"),
            delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(Padding: EdgeInsets.Symmetric(vertical: 100.0)),
                    child: new Scaffold(body: new Column(children: [new AppBar(title: new Text("title"))]))))));
        Assert.Equal(0.0, AppBarTestHelpers.AppBarTop(tester));
        Assert.Equal(MaterialConstants.ToolbarHeight + 100.0, AppBarTestHelpers.AppBarHeight(tester));
    }

    [Fact(DisplayName = "AppBar updates when you add a drawer")]
    public void AppBarUpdatesWhenYouAddADrawer()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(appBar: new AppBar())));
        Finds.Nothing(Find.ByIcon(Icons.Menu));
        tester.PumpWidget(new MaterialApp(home: new Scaffold(drawer: new Drawer(), appBar: new AppBar())));
        Finds.OneWidget(Find.ByIcon(Icons.Menu));
    }

    [Fact(DisplayName = "AppBar does not draw menu for drawer if automaticallyImplyLeading is false")]
    public void AppBarDoesNotDrawMenuForDrawerIfAutomaticallyImplyLeadingIsFalse()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            drawer: new Drawer(),
            appBar: new AppBar(automaticallyImplyLeading: false))));
        Finds.Nothing(Find.ByIcon(Icons.Menu));
    }

    [Fact(DisplayName =
        "AppBar does not draw menu for end drawer if automaticallyImplyActions is false and actions is null")]
    public void AppBarDoesNotDrawMenuForEndDrawerIfAutomaticallyImplyActionsIsFalseAndActionsIsNull()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            endDrawer: new Drawer(),
            appBar: new AppBar(automaticallyImplyActions: false))));
        Finds.Nothing(Find.ByIcon(Icons.Menu));
    }

    [Fact(DisplayName =
        "AppBar draws menu for end drawer if automaticallyImplyActions is true (default) and actions is null")]
    public void AppBarDrawsMenuForEndDrawerIfAutomaticallyImplyActionsIsTrueDefaultAndActionsIsNull()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(endDrawer: new Drawer(), appBar: new AppBar())));
        Finds.OneWidget(Find.ByIcon(Icons.Menu));
    }

    [Fact(DisplayName =
        "AppBar does not draw menu for end drawer if automaticallyImplyActions is true (default) but actions "
        + "are explicitly provided")]
    public void AppBarDoesNotDrawMenuForEndDrawerIfAutomaticallyImplyActionsIsTrueDefaultButActionsAreExpl()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            endDrawer: new Drawer(),
            appBar: new AppBar(actions: [new Icon(Icons.Settings)]))));
        Finds.Nothing(Find.ByIcon(Icons.Menu));
        Finds.OneWidget(Find.ByIcon(Icons.Settings));
    }

    [Fact(DisplayName = "AppBar does not update the leading if a route is popped case 1")]
    public void AppBarDoesNotUpdateTheLeadingIfARouteIsPoppedCase1()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        Page page1 = new MaterialPage<object?>(
            key: new ValueKey<string>("1"),
            child: new Scaffold(key: new ValueKey<string>("1"), appBar: new AppBar()));
        Page page2 = new MaterialPage<object?>(
            key: new ValueKey<string>("2"),
            child: new Scaffold(key: new ValueKey<string>("2"), appBar: new AppBar()));
        List<Page> pages = [page1];
        tester.PumpWidget(new MaterialApp(home: new Navigator(pages: pages, onPopPage: (_, _) => false)));
        Finds.Nothing(Find.ByType<BackButton>());
        // Update pages
        pages = [page2];
        tester.PumpWidget(new MaterialApp(home: new Navigator(pages: pages, onPopPage: (_, _) => false)));
        Finds.Nothing(Find.ByType<BackButton>());
    }

    [Fact(DisplayName = "AppBar does not update the leading if a route is popped case 2")]
    public void AppBarDoesNotUpdateTheLeadingIfARouteIsPoppedCase2()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        Page page1 = new MaterialPage<object?>(
            key: new ValueKey<string>("1"),
            child: new Scaffold(key: new ValueKey<string>("1"), appBar: new AppBar()));
        Page page2 = new MaterialPage<object?>(
            key: new ValueKey<string>("2"),
            child: new Scaffold(key: new ValueKey<string>("2"), appBar: new AppBar()));
        List<Page> pages = [page1, page2];
        tester.PumpWidget(new MaterialApp(home: new Navigator(pages: pages, onPopPage: (_, _) => false)));
        // The page2 should have a back button
        Finds.OneWidget(Find.Descendant(
            of: Find.ByKey(new ValueKey<string>("2")),
            matching: Find.ByType<BackButton>()));
        // Update pages
        pages = [page1];
        tester.PumpWidget(new MaterialApp(home: new Navigator(pages: pages, onPopPage: (_, _) => false)));
        tester.Pump(Ms(10));
        // The back button should persist during the pop animation.
        Finds.OneWidget(Find.Descendant(
            of: Find.ByKey(new ValueKey<string>("2")),
            matching: Find.ByType<BackButton>()));
    }

    [Fact(DisplayName = "Material3 - AppBar ink splash draw on the correct canvas")]
    public void Material3AppBarInkSplashDrawOnTheCorrectCanvas()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/58665
        Key key = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(splashFactory: InkSplash.SplashFactory),
            home: new Center(child: new AppBar(
                title: new Text("Abc"),
                actions: [
                    new IconButton(
                        key: key,
                        icon: new Icon(Icons.AddCircle),
                        tooltip: "First button",
                        onPressed: () => { })
                ],
                flexibleSpace: new DecoratedBox(decoration: new BoxDecoration(Gradient: new LinearGradient(
                    begin: Alignment.TopCenter,
                    end: new Alignment(-0.04, 1.0),
                    colors: [MaterialColors.Blue.Shade500, MaterialColors.Blue.Shade800])))))));
        RenderObject painter = tester.RenderObject<RenderObject>(Find.Descendant(
            of: Find.Descendant(of: Find.ByType<AppBar>(), matching: Find.ByType<Stack>()),
            matching: Find.ByType<Material.Material>().Last));
        tester.Tap(Find.ByKey(key));
        PaintAssert.Paints(
            painter,
            PaintPattern.Paints
                .Save()
                .Translate()
                .Save()
                .Translate()
                .Circle(x: 20.0, y: 20.0));
    }

    [Fact(DisplayName = "AppBar handles loose children 0")]
    public void AppBarHandlesLooseChildren0()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<State<StatefulWidget>>(null);
        tester.PumpWidget(new MaterialApp(home: new Center(child: new AppBar(
            leading: new Placeholder(key: key),
            title: new Text("Abc"),
            actions: [
                new Placeholder(fallbackWidth: 10.0),
                new Placeholder(fallbackWidth: 10.0),
                new Placeholder(fallbackWidth: 10.0)
            ]))));
        Assert.Equal(Offset.Zero, tester.RenderObject<RenderBox>(Find.ByKey(key)).LocalToGlobal(Offset.Zero));
        Assert.Equal(new Size(56.0, 56.0), tester.RenderObject<RenderBox>(Find.ByKey(key)).Size);
    }

    [Fact(DisplayName = "AppBar handles loose children 1")]
    public void AppBarHandlesLooseChildren1()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<State<StatefulWidget>>(null);
        tester.PumpWidget(new MaterialApp(home: new Center(child: new AppBar(
            leading: new Placeholder(key: key),
            title: new Text("Abc"),
            actions: [
                new Placeholder(fallbackWidth: 10.0),
                new Placeholder(fallbackWidth: 10.0),
                new Placeholder(fallbackWidth: 10.0)
            ],
            flexibleSpace: new DecoratedBox(decoration: new BoxDecoration(Gradient: new LinearGradient(
                begin: Alignment.TopCenter,
                end: new Alignment(-0.04, 1.0),
                colors: [MaterialColors.Blue.Shade500, MaterialColors.Blue.Shade800])))))));
        Assert.Equal(Offset.Zero, tester.RenderObject<RenderBox>(Find.ByKey(key)).LocalToGlobal(Offset.Zero));
        Assert.Equal(new Size(56.0, 56.0), tester.RenderObject<RenderBox>(Find.ByKey(key)).Size);
    }

    [Fact(DisplayName = "AppBar handles loose children 2")]
    public void AppBarHandlesLooseChildren2()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<State<StatefulWidget>>(null);
        tester.PumpWidget(new MaterialApp(home: new Center(child: new AppBar(
            leading: new Placeholder(key: key),
            title: new Text("Abc"),
            actions: [
                new Placeholder(fallbackWidth: 10.0),
                new Placeholder(fallbackWidth: 10.0),
                new Placeholder(fallbackWidth: 10.0)
            ],
            flexibleSpace: new DecoratedBox(decoration: new BoxDecoration(Gradient: new LinearGradient(
                begin: Alignment.TopCenter,
                end: new Alignment(-0.04, 1.0),
                colors: [MaterialColors.Blue.Shade500, MaterialColors.Blue.Shade800]))),
            bottom: new PreferredSize(
                preferredSize: new Size(0.0, MaterialConstants.ToolbarHeight),
                child: new Container(
                    height: 50.0,
                    padding: EdgeInsets.All(4.0),
                    child: new Placeholder(color: new Color(0xFFFFFFFF))))))));
        Assert.Equal(Offset.Zero, tester.RenderObject<RenderBox>(Find.ByKey(key)).LocalToGlobal(Offset.Zero));
        Assert.Equal(new Size(56.0, 56.0), tester.RenderObject<RenderBox>(Find.ByKey(key)).Size);
    }

    [Fact(DisplayName = "AppBar handles loose children 3")]
    public void AppBarHandlesLooseChildren3()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<State<StatefulWidget>>(null);
        tester.PumpWidget(new MaterialApp(home: new Center(child: new AppBar(
            leading: new Placeholder(key: key),
            title: new Text("Abc"),
            actions: [
                new Placeholder(fallbackWidth: 10.0),
                new Placeholder(fallbackWidth: 10.0),
                new Placeholder(fallbackWidth: 10.0)
            ],
            bottom: new PreferredSize(
                preferredSize: new Size(0.0, MaterialConstants.ToolbarHeight),
                child: new Container(
                    height: 50.0,
                    padding: EdgeInsets.All(4.0),
                    child: new Placeholder(color: new Color(0xFFFFFFFF))))))));
        Assert.Equal(Offset.Zero, tester.RenderObject<RenderBox>(Find.ByKey(key)).LocalToGlobal(Offset.Zero));
        Assert.Equal(new Size(56.0, 56.0), tester.RenderObject<RenderBox>(Find.ByKey(key)).Size);
    }

    [Fact(DisplayName = "AppBar positioning of leading and trailing widgets with top padding")]
    public void AppBarPositioningOfLeadingAndTrailingWidgetsWithTopPadding()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var topPadding100 = new MediaQueryData(Padding: EdgeInsets.Only(top: 100));
        Key leadingKey = new UniqueKey();
        Key titleKey = new UniqueKey();
        Key trailingKey = new UniqueKey();

        tester.PumpWidget(new Localizations(
            locale: new Locale("en", "US"),
            delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
            child: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new MediaQuery(
                    data: topPadding100,
                    child: new Scaffold(
                        primary: false,
                        appBar: new AppBar(
                            leading: new Placeholder(key: leadingKey),
                            title: new Placeholder(key: titleKey, fallbackHeight: MaterialConstants.ToolbarHeight),
                            actions: [new Placeholder(key: trailingKey, fallbackWidth: 10)]))))));
        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.ByType<AppBar>()));
        Assert.Equal(new Offset(800.0 - 56.0, 100), tester.GetTopLeft(Find.ByKey(leadingKey)));
        Assert.Equal(new Offset(0.0, 100), tester.GetTopLeft(Find.ByKey(trailingKey)));

        // Because the topPadding eliminates the vertical space for the
        // NavigationToolbar within the AppBar, the toolbar is constrained
        // with minHeight=maxHeight=0. The _AppBarTitle widget vertically centers
        // the title, so its Y coordinate relative to the toolbar is -kToolbarHeight / 2
        // (-28). The top of the toolbar is at (screen coordinates) y=100, so the
        // top of the title is 100 + -28 = 72. The toolbar clips its contents
        // so the title isn't actually visible.
        Assert.Equal(new Offset(10 + NavigationToolbar.KMiddleSpacing, 72), tester.GetTopLeft(Find.ByKey(titleKey)));
    }

    [Fact(DisplayName = "AppBar excludes header semantics correctly")]
    public void AppBarExcludesHeaderSemanticsCorrectly()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new MaterialApp(home: new Center(child: new AppBar(
            leading: new Text("Leading"),
            title: new ExcludeSemantics(child: new Text("Title")),
            excludeHeaderSemantics: true,
            actions: [new Text("Action 1")]))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                new TestSemantics(children: [
                    new TestSemantics(children: [
                        new TestSemantics(
                            flags: SemanticsFlags.ScopesRoute,
                            children: [
                                new TestSemantics(children: [
                                    new TestSemantics(label: "Leading", textDirection: TextDirection.Ltr),
                                    new TestSemantics(label: "Action 1", textDirection: TextDirection.Ltr)
                                ])
                            ])
                    ])
                ])
            ]),
            ignoreRect: true,
            ignoreTransform: true,
            ignoreId: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "AppBar can customize sort keys for flexible space")]
    public void AppBarCanCustomizeSortKeysForFlexibleSpace()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new MaterialApp(home: new Center(child: new AppBar(
            leading: new Semantics(sortKey: new OrdinalSortKey(0), child: new Text("Leading")),
            title: new Semantics(sortKey: new OrdinalSortKey(2), child: new Text("Title")),
            flexibleSpace: new Semantics(sortKey: new OrdinalSortKey(1), child: new Text("Flexible Space")),
            useDefaultSemanticsOrder: false))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                new TestSemantics(
                    id: 1,
                    textDirection: TextDirection.Ltr,
                    children: [
                        new TestSemantics(
                            id: 2,
                            children: [
                                new TestSemantics(
                                    id: 3,
                                    flags: SemanticsFlags.ScopesRoute,
                                    children: [
                                        new TestSemantics(
                                            id: 4,
                                            children: [
                                                new TestSemantics(
                                                    id: 6,
                                                    label: "Leading",
                                                    textDirection: TextDirection.Ltr),
                                                new TestSemantics(
                                                    id: 5,
                                                    label: "Flexible Space",
                                                    textDirection: TextDirection.Ltr),
                                                new TestSemantics(
                                                    id: 7,
                                                    flags: SemanticsFlags.IsHeader | SemanticsFlags.NamesRoute,
                                                    label: "Title",
                                                    textDirection: TextDirection.Ltr)
                                            ])
                                    ])
                            ])
                    ])
            ]),
            ignoreRect: true,
            ignoreTransform: true);

        semantics.Dispose();
    }

    // Regression test for https://github.com/flutter/flutter/issues/176566
    [Theory(DisplayName =
        "AppBar title Semantics.namesRoute flag should be null on iOS/macOS platforms regardless of theme platform")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void AppBarTitleSemanticsNamesRouteFlagShouldBeNullOnIOSMacOSPlatformsRegardlessOfThemePlatform(
        TargetPlatform platform)
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        // Regression test for VoiceOver accessibility when theme platform differs from device platform.
        // When someone sets theme.platform to TargetPlatform.android on an iOS/macOS device,
        // VoiceOver should still work correctly by not having a namesRoute flag in the title's
        // semantics.
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: TargetPlatform.Android),
            home: new AppBar(title: new Text("Title"))));

        SemanticsFlags expectedFlags = SemanticsFlags.IsHeader;

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                new TestSemantics(
                    id: 1,
                    textDirection: TextDirection.Ltr,
                    children: [
                        new TestSemantics(
                            id: 2,
                            children: [
                                new TestSemantics(
                                    id: 3,
                                    flags: SemanticsFlags.ScopesRoute,
                                    children: [
                                        new TestSemantics(
                                            id: 4,
                                            children: [
                                                new TestSemantics(
                                                    id: 5,
                                                    flags: expectedFlags,
                                                    label: "Title",
                                                    textDirection: TextDirection.Ltr)
                                            ])
                                    ])
                            ])
                    ])
            ]),
            ignoreRect: true,
            ignoreTransform: true);

        semantics.Dispose();
    }

    // Regression test for https://github.com/flutter/flutter/issues/176566
    [Theory(DisplayName =
        "AppBar title Semantics.namesRoute flag should be non-null on Android/Fuchsia/Linux/Windows platforms "
        + "regardless of theme platform")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    public void AppBarTitleSemanticsNamesRouteFlagShouldBeNonNullOnAndroidFuchsiaLinuxWindowsPlatformsRega(
        TargetPlatform platform)
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        // When someone sets theme.platform to TargetPlatform.iOS on an Android device,
        // TalkBack should still work correctly by having a namesRoute flag in the title's semantics.
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: TargetPlatform.IOS),
            home: new AppBar(title: new Text("Title"))));

        SemanticsFlags expectedFlags = SemanticsFlags.IsHeader | SemanticsFlags.NamesRoute;

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                new TestSemantics(
                    id: 1,
                    textDirection: TextDirection.Ltr,
                    children: [
                        new TestSemantics(
                            id: 2,
                            children: [
                                new TestSemantics(
                                    id: 3,
                                    flags: SemanticsFlags.ScopesRoute,
                                    children: [
                                        new TestSemantics(
                                            id: 4,
                                            children: [
                                                new TestSemantics(
                                                    id: 5,
                                                    flags: expectedFlags,
                                                    label: "Title",
                                                    textDirection: TextDirection.Ltr)
                                            ])
                                    ])
                            ])
                    ])
            ]),
            ignoreRect: true,
            ignoreTransform: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Material3 - AppBar draws a light system bar for a dark background")]
    public void Material3AppBarDrawsALightSystemBarForADarkBackground()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var darkTheme = ThemeData.Dark;
        tester.PumpWidget(new MaterialApp(
            theme: darkTheme,
            home: new Scaffold(appBar: new AppBar(title: new Text("test")))));

        Assert.Equal(Brightness.Dark, darkTheme.ColorScheme.Brightness);
        Assert.Equal(
            new SystemUiOverlayStyle(
                statusBarColor: MaterialColors.Transparent,
                statusBarBrightness: Brightness.Dark,
                statusBarIconBrightness: Brightness.Light),
            SystemChrome.LatestStyle);
    }

    [Fact(DisplayName = "Material3 - AppBar draws a dark system bar for a light background")]
    public void Material3AppBarDrawsADarkSystemBarForALightBackground()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var lightTheme = new ThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: lightTheme,
            home: new Scaffold(appBar: new AppBar(title: new Text("test")))));

        Assert.Equal(Brightness.Light, lightTheme.ColorScheme.Brightness);
        Assert.Equal(
            new SystemUiOverlayStyle(
                statusBarColor: MaterialColors.Transparent,
                statusBarBrightness: Brightness.Light,
                statusBarIconBrightness: Brightness.Dark),
            SystemChrome.LatestStyle);
    }

    [Fact(DisplayName = "Material3 - Default system bar brightness based on AppBar background color brightness.")]
    public void Material3DefaultSystemBarBrightnessBasedOnAppBarBackgroundColorBrightness()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        Widget BuildAppBar(ThemeData theme)
        {
            return new MaterialApp(theme: theme, home: new Scaffold(appBar: new AppBar(title: new Text("Title"))));
        }

        // Using a light theme.
        {
            tester.PumpWidget(BuildAppBar(new ThemeData()));
            Material.Material appBarMaterial = tester.Widget<Material.Material>(Find.Descendant(
                of: Find.ByType<AppBar>(),
                matching: Find.ByType<Material.Material>()));
            Brightness appBarBrightness = ThemeData.EstimateBrightnessForColor(appBarMaterial.Color!);
            Brightness onAppBarBrightness = appBarBrightness == Brightness.Light ? Brightness.Dark : Brightness.Light;

            Assert.Equal(
                new SystemUiOverlayStyle(
                    statusBarColor: MaterialColors.Transparent,
                    statusBarBrightness: appBarBrightness,
                    statusBarIconBrightness: onAppBarBrightness),
                SystemChrome.LatestStyle);
        }

        // Using a dark theme.
        {
            tester.PumpWidget(BuildAppBar(ThemeData.Dark));
            Material.Material appBarMaterial = tester.Widget<Material.Material>(Find.Descendant(
                of: Find.ByType<AppBar>(),
                matching: Find.ByType<Material.Material>()));
            Brightness appBarBrightness = ThemeData.EstimateBrightnessForColor(appBarMaterial.Color!);
            Brightness onAppBarBrightness = appBarBrightness == Brightness.Light ? Brightness.Dark : Brightness.Light;

            Assert.Equal(
                new SystemUiOverlayStyle(
                    statusBarColor: MaterialColors.Transparent,
                    statusBarBrightness: appBarBrightness,
                    statusBarIconBrightness: onAppBarBrightness),
                SystemChrome.LatestStyle);
        }
    }

    [Fact(DisplayName = "Material3 - Default status bar color")]
    public void Material3DefaultStatusBarColor()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            key: new LabeledGlobalKey<State<StatefulWidget>>(null),
            theme: new ThemeData(appBarTheme: new AppBarThemeData()),
            home: new Scaffold(appBar: new AppBar(title: new Text("title")))));

        Assert.Equal(MaterialColors.Transparent, SystemChrome.LatestStyle!.StatusBarColor);
    }

    [Fact(DisplayName = "AppBar systemOverlayStyle is use to style status bar and navigation bar")]
    public void AppBarSystemOverlayStyleIsUseToStyleStatusBarAndNavigationBar()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        SystemUiOverlayStyle systemOverlayStyle = SystemUiOverlayStyle.Light.CopyWith(
            statusBarColor: MaterialColors.Red,
            systemNavigationBarColor: MaterialColors.Green);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(appBar: new AppBar(
            title: new Text("test"),
            systemOverlayStyle: systemOverlayStyle))));

        Assert.Equal(MaterialColors.Red, SystemChrome.LatestStyle!.StatusBarColor);
        Assert.Equal(MaterialColors.Green, SystemChrome.LatestStyle!.SystemNavigationBarColor);
    }

    [Fact(DisplayName = "AppBar shape default")]
    public void AppBarShapeDefault()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new AppBar(
            leading: new Text("L"),
            title: new Text("No Scaffold"),
            actions: [new Text("A1"), new Text("A2")])));

        Finder appBarFinder = Find.ByType<AppBar>();
        AppBar GetAppBarWidget(Finder finder) => tester.Widget<AppBar>(finder);
        Assert.Null(GetAppBarWidget(appBarFinder).Shape);

        Finder materialFinder = Find.ByType<Material.Material>();
        Material.Material GetMaterialWidget(Finder finder) => tester.Widget<Material.Material>(finder);
        Assert.Null(GetMaterialWidget(materialFinder).Shape);
    }

    [Fact(DisplayName = "AppBar with shape")]
    public void AppBarWithShape()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var roundedRectangleBorder = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(15.0)));
        tester.PumpWidget(new MaterialApp(home: new AppBar(
            leading: new Text("L"),
            title: new Text("No Scaffold"),
            actions: [new Text("A1"), new Text("A2")],
            shape: roundedRectangleBorder)));

        Finder appBarFinder = Find.ByType<AppBar>();
        AppBar GetAppBarWidget(Finder finder) => tester.Widget<AppBar>(finder);
        Assert.Equal(roundedRectangleBorder, GetAppBarWidget(appBarFinder).Shape);

        Finder materialFinder = Find.ByType<Material.Material>();
        Material.Material GetMaterialWidget(Finder finder) => tester.Widget<Material.Material>(finder);
        Assert.Equal(roundedRectangleBorder, GetMaterialWidget(materialFinder).Shape);
    }

    [Fact(DisplayName = "AppBars title has upper limit on text scaling, textScaleFactor = 1, 1.34, 2")]
    public void AppBarsTitleHasUpperLimitOnTextScalingTextScaleFactor11342()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        double textScaleFactor = default;

        Widget BuildFrame()
        {
            return new MaterialApp(
                theme: new ThemeData(textTheme: Typography.EnglishLike2014),
                home: new Builder(builder: _ =>
                {
                    return MediaQuery.WithClampedTextScaling(
                        minScaleFactor: textScaleFactor,
                        maxScaleFactor: textScaleFactor,
                        child: new Scaffold(appBar: new AppBar(
                            centerTitle: false,
                            title: new Text("Jumbo", style: new TextStyle(FontSize: 18)))));
                }));
        }

        Finder appBarTitle = Find.Text("Jumbo");

        textScaleFactor = 1;
        tester.PumpWidget(BuildFrame());
        Assert.Equal(18.0, tester.GetRect(appBarTitle).Height);

        textScaleFactor = 1.34;
        tester.PumpWidget(BuildFrame());
        Assert.Equal(24.0, tester.GetRect(appBarTitle).Height);

        textScaleFactor = 2;
        tester.PumpWidget(BuildFrame());
        Assert.Equal(24.0, tester.GetRect(appBarTitle).Height);
    }

    [Fact(DisplayName = "AppBars with jumbo titles, textScaleFactor = 3, 3.5, 4")]
    public void AppBarsWithJumboTitlesTextScaleFactor3354()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        double textScaleFactor = 1.0;
        TextDirection textDirection = TextDirection.Ltr;
        bool centerTitle = false;

        Widget BuildFrame()
        {
            return new MaterialApp(
                theme: new ThemeData(textTheme: Typography.EnglishLike2014),
                home: new Builder(builder: _ =>
                {
                    return new Directionality(
                        textDirection: textDirection,
                        child: new Builder(builder: _ =>
                        {
                            return new Scaffold(appBar: new AppBar(
                                centerTitle: centerTitle,
                                title: MediaQuery.WithClampedTextScaling(
                                    minScaleFactor: textScaleFactor,
                                    maxScaleFactor: textScaleFactor,
                                    child: new Text("Jumbo"))));
                        }));
                }));
        }

        Finder appBarTitle = Find.Text("Jumbo");
        Finder toolbar = Find.ByType<NavigationToolbar>();

        // Overall screen size is 800x600
        // Left or right justified title is padded by 16 on the "start" side.
        // Toolbar height is 56.
        // "Jumbo" title is 100x20.
        tester.PumpWidget(BuildFrame());
        Assert.Equal(Rect.FromLTRB(16, 18, 116, 38), tester.GetRect(appBarTitle));
        Assert.Equal(tester.GetCenter(toolbar).Dy, tester.GetCenter(appBarTitle).Dy);

        textScaleFactor = 3; // "Jumbo" title is 300x60.
        tester.PumpWidget(BuildFrame());
        Assert.Equal(Rect.FromLTRB(16, -2.0, 316, 58), tester.GetRect(appBarTitle));
        Assert.Equal(tester.GetCenter(toolbar).Dy, tester.GetCenter(appBarTitle).Dy);

        textScaleFactor = 3.5; // "Jumbo" title is 350x70.
        tester.PumpWidget(BuildFrame());
        Assert.Equal(Rect.FromLTRB(16, -7.0, 366, 63), tester.GetRect(appBarTitle));
        Assert.Equal(tester.GetCenter(toolbar).Dy, tester.GetCenter(appBarTitle).Dy);

        textScaleFactor = 4; // "Jumbo" title is 400x80.
        tester.PumpWidget(BuildFrame());
        Assert.Equal(Rect.FromLTRB(16, -12.0, 416, 68), tester.GetRect(appBarTitle));
        Assert.Equal(tester.GetCenter(toolbar).Dy, tester.GetCenter(appBarTitle).Dy);

        textDirection = TextDirection.Rtl; // Changed to rtl. "Jumbo" title is still 400x80.
        tester.PumpWidget(BuildFrame());
        Assert.Equal(Rect.FromLTRB(800.0 - 400.0 - 16.0, -12.0, 800.0 - 16.0, 68), tester.GetRect(appBarTitle));
        Assert.Equal(tester.GetCenter(toolbar).Dy, tester.GetCenter(appBarTitle).Dy);

        centerTitle = true; // Changed to true. "Jumbo" title is still 400x80.
        tester.PumpWidget(BuildFrame());
        Assert.Equal(Rect.FromLTRB(200, -12.0, 800.0 - 200.0, 68), tester.GetRect(appBarTitle));
        Assert.Equal(tester.GetCenter(toolbar).Dy, tester.GetCenter(appBarTitle).Dy);
    }

    [Fact(DisplayName = "AppBar respects toolbarHeight")]
    public void AppBarRespectsToolbarHeight()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            appBar: new AppBar(title: new Text("Title"), toolbarHeight: 48),
            body: new Container())));

        Assert.Equal(48.0, AppBarTestHelpers.AppBarHeight(tester));
    }

    [Fact(DisplayName = "AppBar respects leadingWidth")]
    public void AppBarRespectsLeadingWidth()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var key = new ValueKey<string>("leading");
        tester.PumpWidget(new MaterialApp(home: new Scaffold(appBar: new AppBar(
            leading: new Placeholder(key: key),
            leadingWidth: 100,
            title: new Text("Title")))));

        // By default toolbarHeight is 56.0.
        Assert.Equal(Rect.FromLTRB(0, 0, 100, 56), tester.GetRect(Find.ByKey(key)));
    }

    [Fact(DisplayName = "AppBar with EndDrawer doesn't have leading")]
    public void AppBarWithEndDrawerDoesnTHaveLeading()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(appBar: new AppBar(), endDrawer: new Drawer())));

        Finder endDrawerFinder = Find.ByTooltip("Open navigation menu");
        tester.Tap(endDrawerFinder);
        tester.Pump();

        Finder appBarFinder = Find.ByType<NavigationToolbar>();
        NavigationToolbar GetAppBarWidget(Finder finder) => tester.Widget<NavigationToolbar>(finder);
        Assert.Null(GetAppBarWidget(appBarFinder).Leading);
    }

    [Fact(DisplayName = "AppBar.titleSpacing defaults to NavigationToolbar.kMiddleSpacing")]
    public void AppBarTitleSpacingDefaultsToNavigationToolbarKMiddleSpacing()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(appBar: new AppBar(title: new Text("Title")))));

        NavigationToolbar navToolBar = tester.Widget<NavigationToolbar>(Find.ByType<NavigationToolbar>());
        Assert.Equal(NavigationToolbar.KMiddleSpacing, navToolBar.MiddleSpacing);
    }

    [Fact(DisplayName = "Leading, title, and actions show correct default colors")]
    public void LeadingTitleAndActionsShowCorrectDefaultColors()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var themeData = ThemeData.From(colorScheme: ColorScheme.Light(
            onPrimary: MaterialColors.Blue,
            onSurface: MaterialColors.Red,
            onSurfaceVariant: MaterialColors.Yellow));
        bool material3 = themeData.UseMaterial3;
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(appBar: new AppBar(
                leading: new Icon(Icons.AddCircle),
                title: new Text("title"),
                actions: [new Icon(Icons.AcUnit)]))));

        Color TextColor()
        {
            return tester.RenderObject<RenderParagraph>(Find.Text("title")).Text.Style!.Color!;
        }

        Color? LeadingIconColor() => IconStyle(tester, Icons.AddCircle)?.Color;
        Color? ActionIconColor() => IconStyle(tester, Icons.AcUnit)?.Color;

        // M2 default color are onPrimary, and M3 has onSurface for leading and title,
        // onSurfaceVariant for actions.
        Assert.Equal(material3 ? MaterialColors.Red : MaterialColors.Blue, TextColor());
        Assert.Equal(material3 ? MaterialColors.Red : MaterialColors.Blue, LeadingIconColor());
        Assert.Equal(material3 ? MaterialColors.Yellow : MaterialColors.Blue, ActionIconColor());
    }

    [Fact(DisplayName = "Material3 - Icons and IconButtons are colored by IconTheme")]
    public void Material3IconsAndIconButtonsAreColoredByIconTheme()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var iconColor = new Color(0xff00ff00);
        Key leadingIconKey = new UniqueKey();
        Key actionIconKey = new UniqueKey();

        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: ColorScheme.Light()),
            home: new Scaffold(appBar: new AppBar(
                iconTheme: new IconThemeData(Color: iconColor),
                leading: new Icon(Icons.AddCircle, key: leadingIconKey),
                title: new Text("title"),
                actions: [
                    new Icon(Icons.AcUnit, key: actionIconKey),
                    new IconButton(icon: new Icon(Icons.Add), onPressed: () => { })
                ]))));

        Color? LeadingIconColor() => IconStyle(tester, Icons.AddCircle)?.Color;
        Color? ActionIconColor() => IconStyle(tester, Icons.AcUnit)?.Color;
        Color? ActionIconButtonColor() => IconStyle(tester, Icons.Add)?.Color;

        Assert.Equal(iconColor, LeadingIconColor());
        Assert.Equal(iconColor, ActionIconColor());
        Assert.Equal(iconColor, ActionIconButtonColor());
    }

    [Fact(DisplayName = "Material3 - Action icons and IconButtons are colored by ActionIconTheme")]
    public void Material3ActionIconsAndIconButtonsAreColoredByActionIconTheme()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var themeData = ThemeData.From(colorScheme: ColorScheme.Light());

        var actionsIconColor = new Color(0xff0000ff);
        Key leadingIconKey = new UniqueKey();
        Key actionIconKey = new UniqueKey();

        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(appBar: new AppBar(
                actionsIconTheme: new IconThemeData(Color: actionsIconColor),
                leading: new Icon(Icons.AddCircle, key: leadingIconKey),
                title: new Text("title"),
                actions: [
                    new Icon(Icons.AcUnit, key: actionIconKey),
                    new IconButton(icon: new Icon(Icons.Add), onPressed: () => { })
                ]))));

        Color? LeadingIconColor() => IconStyle(tester, Icons.AddCircle)?.Color;
        Color? ActionIconColor() => IconStyle(tester, Icons.AcUnit)?.Color;
        Color? ActionIconButtonColor() => IconStyle(tester, Icons.Add)?.Color;

        Assert.Equal(themeData.ColorScheme.OnSurface, LeadingIconColor());
        Assert.Equal(actionsIconColor, ActionIconColor());
        Assert.Equal(actionsIconColor, ActionIconButtonColor());
    }

    [Fact(DisplayName = "Material3 - The actionIconTheme property overrides iconTheme")]
    public void Material3TheActionIconThemePropertyOverridesIconTheme()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var themeData = ThemeData.From(colorScheme: ColorScheme.Light());

        var overallIconColor = new Color(0xff00ff00);
        var actionsIconColor = new Color(0xff0000ff);
        Key leadingIconKey = new UniqueKey();
        Key actionIconKey = new UniqueKey();

        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(appBar: new AppBar(
                iconTheme: new IconThemeData(Color: overallIconColor),
                actionsIconTheme: new IconThemeData(Color: actionsIconColor),
                leading: new Icon(Icons.AddCircle, key: leadingIconKey),
                title: new Text("title"),
                actions: [
                    new Icon(Icons.AcUnit, key: actionIconKey),
                    new IconButton(icon: new Icon(Icons.Add), onPressed: () => { })
                ]))));

        Color? LeadingIconColor() => IconStyle(tester, Icons.AddCircle)?.Color;
        Color? ActionIconColor() => IconStyle(tester, Icons.AcUnit)?.Color;
        Color? ActionIconButtonColor() => IconStyle(tester, Icons.Add)?.Color;

        Assert.Equal(overallIconColor, LeadingIconColor());
        Assert.Equal(actionsIconColor, ActionIconColor());
        Assert.Equal(actionsIconColor, ActionIconButtonColor());
    }

    [Fact(DisplayName = "Material3 - AppBar.iconTheme should override any IconButtonTheme present in the theme")]
    public void Material3AppBarIconThemeShouldOverrideAnyIconButtonThemePresentInTheTheme()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData(iconButtonTheme: new IconButtonThemeData(style: IconButton.StyleFrom(
            foregroundColor: MaterialColors.Red,
            iconSize: 32.0)));

        var overallIconTheme = new IconThemeData(Color: MaterialColors.Yellow, Size: 30.0);
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(appBar: new AppBar(
                iconTheme: overallIconTheme,
                leading: new IconButton(icon: new Icon(Icons.Menu), onPressed: () => { }),
                title: new Text("title"),
                actions: [new IconButton(icon: new Icon(Icons.Add), onPressed: () => { })]))));

        Color? LeadingIconButtonColor() => IconStyle(tester, Icons.Menu)?.Color;
        double? LeadingIconButtonSize() => IconStyle(tester, Icons.Menu)?.FontSize;
        Color? ActionIconButtonColor() => IconStyle(tester, Icons.Add)?.Color;
        double? ActionIconButtonSize() => IconStyle(tester, Icons.Menu)?.FontSize;

        Assert.Equal(MaterialColors.Yellow, LeadingIconButtonColor());
        Assert.Equal(30.0, LeadingIconButtonSize());
        Assert.Equal(MaterialColors.Yellow, ActionIconButtonColor());
        Assert.Equal(30.0, ActionIconButtonSize());
    }

    [Fact(DisplayName =
        "Material3 - AppBar.iconTheme should override any IconButtonTheme present in the theme for widgets "
        + "containing an iconButton")]
    public void Material3AppBarIconThemeShouldOverrideAnyIconButtonThemePresentInTheThemeForWidgetsContain()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData(iconButtonTheme: new IconButtonThemeData(style: IconButton.StyleFrom(
            foregroundColor: MaterialColors.Red,
            iconSize: 32.0)));

        var overallIconTheme = new IconThemeData(Color: MaterialColors.Yellow, Size: 30.0);
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(appBar: new AppBar(
                iconTheme: overallIconTheme,
                leading: new BackButton(onPressed: () => { }),
                title: new Text("title")))));

        Color? LeadingIconButtonColor() => IconStyle(tester, Icons.ArrowBack)?.Color;
        double? LeadingIconButtonSize() => IconStyle(tester, Icons.ArrowBack)?.FontSize;

        Assert.Equal(MaterialColors.Yellow, LeadingIconButtonColor());
        Assert.Equal(30.0, LeadingIconButtonSize());
    }

    [Fact(DisplayName = "Material3 - AppBar.actionsIconTheme should override any IconButtonTheme present in the theme")]
    public void Material3AppBarActionsIconThemeShouldOverrideAnyIconButtonThemePresentInTheTheme()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData(iconButtonTheme: new IconButtonThemeData(style: IconButton.StyleFrom(
            foregroundColor: MaterialColors.Red,
            iconSize: 32.0)));

        var actionsIconTheme = new IconThemeData(Color: MaterialColors.Yellow, Size: 30.0);
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(appBar: new AppBar(
                actionsIconTheme: actionsIconTheme,
                title: new Text("title"),
                leading: new IconButton(icon: new Icon(Icons.Menu), onPressed: () => { }),
                actions: [new IconButton(icon: new Icon(Icons.Add), onPressed: () => { })]))));

        Color? LeadingIconButtonColor() => IconStyle(tester, Icons.Menu)?.Color;
        double? LeadingIconButtonSize() => IconStyle(tester, Icons.Menu)?.FontSize;
        Color? ActionIconButtonColor() => IconStyle(tester, Icons.Add)?.Color;
        double? ActionIconButtonSize() => IconStyle(tester, Icons.Add)?.FontSize;

        // The leading icon button uses the style in the IconButtonTheme because only actionsIconTheme
        // is provided.
        Assert.Equal(MaterialColors.Red, LeadingIconButtonColor());
        Assert.Equal(32.0, LeadingIconButtonSize());
        Assert.Equal(MaterialColors.Yellow, ActionIconButtonColor());
        Assert.Equal(30.0, ActionIconButtonSize());
    }

    [Fact(DisplayName =
        "Material3 - AppBar.actionsIconTheme should override any IconButtonTheme present in the theme for "
        + "widgets containing an iconButton")]
    public void Material3AppBarActionsIconThemeShouldOverrideAnyIconButtonThemePresentInTheThemeForWidgets()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData(iconButtonTheme: new IconButtonThemeData(style: IconButton.StyleFrom(
            foregroundColor: MaterialColors.Red,
            iconSize: 32.0)));

        var actionsIconTheme = new IconThemeData(Color: MaterialColors.Yellow, Size: 30.0);
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(appBar: new AppBar(
                actionsIconTheme: actionsIconTheme,
                title: new Text("title"),
                actions: [new BackButton(onPressed: () => { })]))));

        Color? ActionIconButtonColor() => IconStyle(tester, Icons.ArrowBack)?.Color;
        double? ActionIconButtonSize() => IconStyle(tester, Icons.ArrowBack)?.FontSize;

        Assert.Equal(MaterialColors.Yellow, ActionIconButtonColor());
        Assert.Equal(30.0, ActionIconButtonSize());
    }

    [Fact(DisplayName =
        "Material3 - The foregroundColor property of the AppBar overrides any IconButtonTheme present in the theme")]
    public void Material3TheForegroundColorPropertyOfTheAppBarOverridesAnyIconButtonThemePresentInTheTheme()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData(
            iconButtonTheme: new IconButtonThemeData(style: IconButton.StyleFrom(foregroundColor: MaterialColors.Red)));

        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(appBar: new AppBar(
                foregroundColor: MaterialColors.Purple,
                title: new Text("title"),
                leading: new IconButton(icon: new Icon(Icons.Menu), onPressed: () => { }),
                actions: [new IconButton(icon: new Icon(Icons.Add), onPressed: () => { })]))));

        Color? LeadingIconButtonColor() => IconStyle(tester, Icons.Menu)?.Color;
        Color? ActionIconButtonColor() => IconStyle(tester, Icons.Add)?.Color;

        Assert.Equal(MaterialColors.Purple, LeadingIconButtonColor());
        Assert.Equal(MaterialColors.Purple, ActionIconButtonColor());
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/130485.
    [Fact(DisplayName = "Material3 - AppBar.iconTheme is correctly applied in dark mode")]
    public void Material3AppBarIconThemeIsCorrectlyAppliedInDarkMode()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData(colorScheme: ColorScheme.Dark().CopyWith(onSurfaceVariant: MaterialColors.Red));
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(appBar: new AppBar(
                iconTheme: new IconThemeData(Color: MaterialColors.White),
                leading: new IconButton(icon: new Icon(Icons.Menu), onPressed: () => { }),
                actions: [new IconButton(icon: new Icon(Icons.Add), onPressed: () => { })]))));

        Color? LeadingIconButtonColor() => IconStyle(tester, Icons.Menu)?.Color;
        Color? ActionIconButtonColor() => IconStyle(tester, Icons.Add)?.Color;

        Assert.Equal(MaterialColors.White, LeadingIconButtonColor());
        Assert.Equal(MaterialColors.White, ActionIconButtonColor());
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/130485.
    [Fact(DisplayName = "Material3 - AppBar.foregroundColor is correctly applied in dark mode")]
    public void Material3AppBarForegroundColorIsCorrectlyAppliedInDarkMode()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData(colorScheme: ColorScheme.Dark().CopyWith(onSurfaceVariant: MaterialColors.Red));
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(appBar: new AppBar(
                foregroundColor: MaterialColors.White,
                leading: new IconButton(icon: new Icon(Icons.Menu), onPressed: () => { }),
                actions: [new IconButton(icon: new Icon(Icons.Add), onPressed: () => { })]))));

        Color? LeadingIconButtonColor() => IconStyle(tester, Icons.Menu)?.Color;
        Color? ActionIconButtonColor() => IconStyle(tester, Icons.Add)?.Color;

        Assert.Equal(MaterialColors.White, LeadingIconButtonColor());
        Assert.Equal(MaterialColors.White, ActionIconButtonColor());
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/130485.
    [Fact(DisplayName = "Material3 - AppBar.iconTheme is correctly applied in light mode")]
    public void Material3AppBarIconThemeIsCorrectlyAppliedInLightMode()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData(colorScheme: ColorScheme.Light().CopyWith(onSurfaceVariant: MaterialColors.Red));
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(appBar: new AppBar(
                iconTheme: new IconThemeData(Color: MaterialColors.Black87),
                leading: new IconButton(icon: new Icon(Icons.Menu), onPressed: () => { }),
                actions: [new IconButton(icon: new Icon(Icons.Add), onPressed: () => { })]))));

        Color? LeadingIconButtonColor() => IconStyle(tester, Icons.Menu)?.Color;
        Color? ActionIconButtonColor() => IconStyle(tester, Icons.Add)?.Color;

        Assert.Equal(MaterialColors.Black87, LeadingIconButtonColor());
        Assert.Equal(MaterialColors.Black87, ActionIconButtonColor());
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/130485.
    [Fact(DisplayName = "Material3 - AppBar.foregroundColor is correctly applied in light mode")]
    public void Material3AppBarForegroundColorIsCorrectlyAppliedInLightMode()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData(colorScheme: ColorScheme.Light().CopyWith(onSurfaceVariant: MaterialColors.Red));
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(appBar: new AppBar(
                foregroundColor: MaterialColors.Black87,
                leading: new IconButton(icon: new Icon(Icons.Menu), onPressed: () => { }),
                actions: [new IconButton(icon: new Icon(Icons.Add), onPressed: () => { })]))));

        Color? LeadingIconButtonColor() => IconStyle(tester, Icons.Menu)?.Color;
        Color? ActionIconButtonColor() => IconStyle(tester, Icons.Add)?.Color;

        Assert.Equal(MaterialColors.Black87, LeadingIconButtonColor());
        Assert.Equal(MaterialColors.Black87, ActionIconButtonColor());
    }

    private static readonly Color ScrolledColor = new Color(0xff00ff00);

    private static readonly Color DefaultColor = new Color(0xff0000ff);

    private static Widget BuildAppBar(
        double contentHeight,
        bool reverse = false,
        bool includeFlexibleSpace = false,
        bool animateColor = false,
        double? scrolledUnderElevation = null)
    {
        return new MaterialApp(home: new Scaffold(
            appBar: new AppBar(
                elevation: 0,
                scrolledUnderElevation: scrolledUnderElevation,
                backgroundColor: WidgetStateColor.ResolveWith(states =>
                {
                    return states.Contains(WidgetState.ScrolledUnder) ? ScrolledColor : DefaultColor;
                }),
                title: new Text("AppBar"),
                flexibleSpace: includeFlexibleSpace ? new FlexibleSpaceBar(title: new Text("FlexibleSpace")) : null,
                animateColor: animateColor),
            body: new ListView(
                reverse: reverse,
                children: [new Container(height: contentHeight, color: MaterialColors.Teal)])));
    }

    [Fact(DisplayName = "backgroundColor with FlexibleSpace")]
    public void BackgroundColorWithFlexibleSpace()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildAppBar(contentHeight: 1200.0, includeFlexibleSpace: true));

        Assert.Equal(DefaultColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
        Assert.Equal(MaterialConstants.ToolbarHeight, tester.GetSize(AppBarTestHelpers.FindAppBarMaterial()).Height);

        TestGesture gesture = tester.StartGesture(new Offset(50.0, 400.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -MaterialConstants.ToolbarHeight));
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(ScrolledColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
        Assert.Equal(MaterialConstants.ToolbarHeight, tester.GetSize(AppBarTestHelpers.FindAppBarMaterial()).Height);

        gesture = tester.StartGesture(new Offset(50.0, 300.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, MaterialConstants.ToolbarHeight));
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(DefaultColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
        Assert.Equal(MaterialConstants.ToolbarHeight, tester.GetSize(AppBarTestHelpers.FindAppBarMaterial()).Height);
    }

    [Fact(DisplayName = "backgroundColor - reverse")]
    public void BackgroundColorReverse()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildAppBar(contentHeight: 1200.0, reverse: true));
        tester.Pump();

        // In this test case, the content always extends under the AppBar, so it
        // should always be the scrolledColor.
        Assert.Equal(ScrolledColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
        Assert.Equal(MaterialConstants.ToolbarHeight, tester.GetSize(AppBarTestHelpers.FindAppBarMaterial()).Height);

        TestGesture gesture = tester.StartGesture(new Offset(50.0, 400.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, MaterialConstants.ToolbarHeight));
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(ScrolledColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
        Assert.Equal(MaterialConstants.ToolbarHeight, tester.GetSize(AppBarTestHelpers.FindAppBarMaterial()).Height);

        gesture = tester.StartGesture(new Offset(50.0, 300.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -MaterialConstants.ToolbarHeight));
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(ScrolledColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
        Assert.Equal(MaterialConstants.ToolbarHeight, tester.GetSize(AppBarTestHelpers.FindAppBarMaterial()).Height);
    }

    [Fact(DisplayName = "backgroundColor with FlexibleSpace - reverse")]
    public void BackgroundColorWithFlexibleSpaceReverse()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildAppBar(contentHeight: 1200.0, reverse: true, includeFlexibleSpace: true));
        tester.Pump();

        // In this test case, the content always extends under the AppBar, so it
        // should always be the scrolledColor.
        Assert.Equal(ScrolledColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
        Assert.Equal(MaterialConstants.ToolbarHeight, tester.GetSize(AppBarTestHelpers.FindAppBarMaterial()).Height);

        TestGesture gesture = tester.StartGesture(new Offset(50.0, 400.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, MaterialConstants.ToolbarHeight));
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(ScrolledColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
        Assert.Equal(MaterialConstants.ToolbarHeight, tester.GetSize(AppBarTestHelpers.FindAppBarMaterial()).Height);

        gesture = tester.StartGesture(new Offset(50.0, 300.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -MaterialConstants.ToolbarHeight));
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(ScrolledColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
        Assert.Equal(MaterialConstants.ToolbarHeight, tester.GetSize(AppBarTestHelpers.FindAppBarMaterial()).Height);
    }

    [Fact(DisplayName = "does not trigger on horizontal scroll")]
    public void DoesNotTriggerOnHorizontalScroll()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            appBar: new AppBar(
                elevation: 0,
                backgroundColor: WidgetStateColor.ResolveWith(states =>
                {
                    return states.Contains(WidgetState.ScrolledUnder) ? ScrolledColor : DefaultColor;
                }),
                title: new Text("AppBar")),
            body: new ListView(
                scrollDirection: Axis.Horizontal,
                children: [new Container(height: 600.0, width: 1200.0, color: MaterialColors.Teal)]))));

        Assert.Equal(DefaultColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));

        TestGesture gesture = tester.StartGesture(new Offset(50.0, 400.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(-100.0, 0.0));
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(DefaultColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));

        gesture = tester.StartGesture(new Offset(50.0, 400.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(100.0, 0.0));
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(DefaultColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
    }

    [Fact(DisplayName = "backgroundColor - not triggered in reverse for short content")]
    public void BackgroundColorNotTriggeredInReverseForShortContent()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildAppBar(contentHeight: 200.0, reverse: true));
        tester.Pump();

        // In reverse, the content here is not long enough to scroll under the app
        // bar.
        Assert.Equal(DefaultColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
        Assert.Equal(MaterialConstants.ToolbarHeight, tester.GetSize(AppBarTestHelpers.FindAppBarMaterial()).Height);

        TestGesture gesture = tester.StartGesture(new Offset(50.0, 400.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, MaterialConstants.ToolbarHeight));
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(DefaultColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
        Assert.Equal(MaterialConstants.ToolbarHeight, tester.GetSize(AppBarTestHelpers.FindAppBarMaterial()).Height);
    }

    [Fact(DisplayName = "backgroundColor with FlexibleSpace - not triggered in reverse for short content")]
    public void BackgroundColorWithFlexibleSpaceNotTriggeredInReverseForShortContent()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildAppBar(contentHeight: 200.0, reverse: true, includeFlexibleSpace: true));
        tester.Pump();

        // In reverse, the content here is not long enough to scroll under the app
        // bar.
        Assert.Equal(DefaultColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
        Assert.Equal(MaterialConstants.ToolbarHeight, tester.GetSize(AppBarTestHelpers.FindAppBarMaterial()).Height);

        TestGesture gesture = tester.StartGesture(new Offset(50.0, 400.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, MaterialConstants.ToolbarHeight));
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(DefaultColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
        Assert.Equal(MaterialConstants.ToolbarHeight, tester.GetSize(AppBarTestHelpers.FindAppBarMaterial()).Height);
    }

    // Regression tests for https://github.com/flutter/flutter/issues/160192.
    private static Widget BuildAppBarWithBody(Widget body) => new MaterialApp(home: new Scaffold(
        appBar: new AppBar(
            elevation: 0,
            backgroundColor: WidgetStateColor.ResolveWith(states =>
                states.Contains(WidgetState.ScrolledUnder) ? ScrolledColor : DefaultColor),
            title: new Text("AppBar")),
        body: body));

    private static Widget BuildPortalWithList(
        OverlayPortalController controller,
        ScrollController? scrollController = null) => BuildAppBarWithBody(new OverlayPortal(
        controller: controller,
        overlayChildBuilder: _ => new Positioned(
            top: 200,
            left: 0,
            width: 200,
            height: 200,
            child: ListView.Builder(
                controller: scrollController,
                itemCount: 50,
                itemBuilder: (_, index) => new Text($"Item {index}"))),
        child: SizedBox.Expand()));

    [Fact(DisplayName =
        "content painted in an Overlay: scrolling OverlayPortal content does not change backgroundColor")]
    public void ScrollingOverlayPortalContentDoesNotChangeBackgroundColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new OverlayPortalController();
        tester.PumpWidget(BuildPortalWithList(controller));
        controller.Show();
        tester.PumpAndSettle();
        Assert.Equal(DefaultColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));

        tester.Drag(Find.Text("Item 2"), new Offset(0, -100));
        tester.PumpAndSettle();
        Assert.Equal(DefaultColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
    }

    [Fact(DisplayName =
        "content painted in an Overlay: initially scrolled OverlayPortal content does not change backgroundColor")]
    public void InitiallyScrolledOverlayPortalContentDoesNotChangeBackgroundColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var scrollController = new ScrollController(initialScrollOffset: 100);
        AddTearDown(scrollController.Dispose);
        var controller = new OverlayPortalController();
        tester.PumpWidget(BuildPortalWithList(controller, scrollController));
        // Showing the overlay dispatches a ScrollMetricsNotification with a
        // non-zero extentBefore.
        controller.Show();
        tester.PumpAndSettle();
        Assert.Equal(DefaultColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
    }

    [Fact(DisplayName =
        "content painted in an Overlay: scrolling the child of an OverlayPortal still changes backgroundColor")]
    public void ScrollingTheChildOfAnOverlayPortalStillChangesBackgroundColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new OverlayPortalController();
        tester.PumpWidget(BuildAppBarWithBody(new OverlayPortal(
            controller: controller,
            overlayChildBuilder: _ => SizedBox.Shrink(),
            child: new ListView(children: [new Container(height: 1200, color: MaterialColors.Teal)]))));
        controller.Show();
        tester.PumpAndSettle();
        Assert.Equal(DefaultColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));

        tester.Drag(Find.ByType<ListView>(), new Offset(0, -300));
        tester.PumpAndSettle();
        Assert.Equal(ScrolledColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
    }

    [Fact(DisplayName =
        "content painted in an Overlay: scrolling Autocomplete options does not change backgroundColor")]
    public void ScrollingAutocompleteOptionsDoesNotChangeBackgroundColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildAppBarWithBody(new Center(child: new Autocomplete<string>(
            optionsViewOpenDirection: OptionsViewOpenDirection.Up,
            optionsBuilder: _ => Enumerable.Range(0, 20).Select(index => $"Option {index}").ToList()))));
        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Option 0"));
        Assert.Equal(DefaultColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));

        tester.Drag(Find.Text("Option 1"), new Offset(0, -100));
        tester.PumpAndSettle();
        Assert.Equal(DefaultColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
    }

    [Fact(DisplayName =
        "content painted in an Overlay: scrolling a MenuAnchor menu does not change backgroundColor")]
    public void ScrollingAMenuAnchorMenuDoesNotChangeBackgroundColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildAppBarWithBody(new Center(child: new MenuAnchor(
            menuChildren: Enumerable.Range(0, 40)
                .Select<int, Widget>(index => new MenuItemButton(
                    onPressed: () => { },
                    child: new Text($"Menu {index}")))
                .ToList(),
            builder: (_, controller, _) => new TextButton(
                onPressed: () => controller.Open(),
                child: new Text("Open"))))));
        tester.Tap(Find.Text("Open"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Menu 0"));
        Assert.Equal(DefaultColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));

        tester.Drag(Find.Text("Menu 2"), new Offset(0, -150));
        tester.PumpAndSettle();
        Assert.Equal(DefaultColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
    }

    [Fact(DisplayName = "scrolledUnderElevation should be maintained when drawer is opened")]
    public void ScrolledUnderElevationShouldBeMaintainedWhenDrawerIsOpened()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var drawerListKey = new LabeledGlobalKey<State<StatefulWidget>>(null);
        var bodyListKey = new LabeledGlobalKey<State<StatefulWidget>>(null);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            appBar: new AppBar(
                elevation: 0,
                backgroundColor: WidgetStateColor.ResolveWith(states =>
                {
                    return states.Contains(WidgetState.ScrolledUnder) ? ScrolledColor : DefaultColor;
                }),
                title: new Text("AppBar")),
            drawer: new Drawer(child: new ListView(
                key: drawerListKey,
                children: [new Container(height: 1200, color: MaterialColors.Red)])),
            body: new ListView(
                key: bodyListKey,
                children: [new Container(height: 1200, color: MaterialColors.Teal)]))));

        // Initial state: AppBar should have the default color.
        Assert.Equal(DefaultColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));

        // Scroll the list view.
        tester.Drag(Find.ByKey(bodyListKey), new Offset(0, -300.0));
        tester.PumpAndSettle();

        // The AppBar should now have the scrolled color.
        Assert.Equal(ScrolledColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));

        // Open the drawer.
        tester.Tap(Find.ByIcon(Icons.Menu));
        tester.PumpAndSettle();

        // The AppBar should still have the scrolled color.
        Assert.Equal(ScrolledColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));

        // Scroll the list inside the drawer.
        tester.Drag(Find.ByKey(drawerListKey), new Offset(0, -300.0));
        tester.PumpAndSettle();

        // The AppBar should still have the scrolled color.
        Assert.Equal(ScrolledColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));

        // Scroll list inside the drawer back to the top.
        tester.Drag(Find.ByKey(drawerListKey), new Offset(0, 300));
        tester.PumpAndSettle();

        // The AppBar should still have the scrolled color.
        Assert.Equal(ScrolledColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));

        // Close the drawer using the Scaffold's method.
        tester.State<ScaffoldState>(Find.ByType<Scaffold>()).CloseDrawer();
        tester.PumpAndSettle();

        // The AppBar should still have the scrolled color.
        Assert.Equal(ScrolledColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));

        // Scroll the list view back to the top.
        tester.Drag(Find.ByKey(bodyListKey), new Offset(0, 300));
        tester.PumpAndSettle();

        // The AppBar should be back to the default color.
        Assert.Equal(DefaultColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
    }

    [Fact(DisplayName = "scrolledUnderElevation should be maintained when endDrawer is opened")]
    public void ScrolledUnderElevationShouldBeMaintainedWhenEndDrawerIsOpened()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var drawerListKey = new LabeledGlobalKey<State<StatefulWidget>>(null);
        var bodyListKey = new LabeledGlobalKey<State<StatefulWidget>>(null);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            appBar: new AppBar(
                elevation: 0,
                backgroundColor: WidgetStateColor.ResolveWith(states =>
                {
                    return states.Contains(WidgetState.ScrolledUnder) ? ScrolledColor : DefaultColor;
                }),
                title: new Text("AppBar")),
            endDrawer: new Drawer(child: new ListView(
                key: drawerListKey,
                children: [new Container(height: 1200, color: MaterialColors.Red)])),
            body: new ListView(
                key: bodyListKey,
                children: [new Container(height: 1200, color: MaterialColors.Teal)]))));

        // Initial state: AppBar should have the default color.
        Assert.Equal(DefaultColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));

        // Scroll the list view.
        tester.Drag(Find.ByKey(bodyListKey), new Offset(0, -300.0));
        tester.PumpAndSettle();

        // The AppBar should now have the scrolled color.
        Assert.Equal(ScrolledColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));

        // Open the drawer.
        tester.Tap(Find.ByIcon(Icons.Menu));
        tester.PumpAndSettle();

        // The AppBar should still have the scrolled color.
        Assert.Equal(ScrolledColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));

        // Scroll the list inside the drawer.
        tester.Drag(Find.ByKey(drawerListKey), new Offset(0, -300.0));
        tester.PumpAndSettle();

        // The AppBar should still have the scrolled color.
        Assert.Equal(ScrolledColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));

        // Scroll list inside the drawer back to the top.
        tester.Drag(Find.ByKey(drawerListKey), new Offset(0, 300));
        tester.PumpAndSettle();

        // The AppBar should still have the scrolled color.
        Assert.Equal(ScrolledColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));

        // Close the drawer using the Scaffold's method.
        tester.State<ScaffoldState>(Find.ByType<Scaffold>()).CloseEndDrawer();
        tester.PumpAndSettle();

        // The AppBar should still have the scrolled color.
        Assert.Equal(ScrolledColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));

        // Scroll the list view back to the top.
        tester.Drag(Find.ByKey(bodyListKey), new Offset(0, 300));
        tester.PumpAndSettle();

        // The AppBar should be back to the default color.
        Assert.Equal(DefaultColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
    }

    // Regression test for https://github.com/flutter/flutter/issues/80256
    [Fact(DisplayName = "The second page should have a back button even it has an end drawer")]
    public void TheSecondPageShouldHaveABackButtonEvenItHasAnEndDrawer()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        Page page1 = new MaterialPage<object?>(
            key: new ValueKey<string>("1"),
            child: new Scaffold(key: new ValueKey<string>("1"), appBar: new AppBar(), endDrawer: new Drawer()));
        Page page2 = new MaterialPage<object?>(
            key: new ValueKey<string>("2"),
            child: new Scaffold(key: new ValueKey<string>("2"), appBar: new AppBar(), endDrawer: new Drawer()));
        List<Page> pages = [page1, page2];
        tester.PumpWidget(new MaterialApp(home: new Navigator(pages: pages, onPopPage: (_, _) => false)));

        // The page2 should have a back button.
        Finds.OneWidget(Find.Descendant(
            of: Find.ByKey(new ValueKey<string>("2")),
            matching: Find.ByType<BackButton>()));
    }

    [Fact(DisplayName = "AppBar title with actions should have the same position regardless of centerTitle")]
    public void AppBarTitleWithActionsShouldHaveTheSamePositionRegardlessOfCenterTitle()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        Key titleKey = new UniqueKey();
        bool centerTitle = false;

        Widget BuildApp()
        {
            return new MaterialApp(home: new Scaffold(appBar: new AppBar(
                centerTitle: centerTitle,
                title: new Container(key: titleKey, constraints: BoxConstraints.Loose(new Size(1000.0, 1000.0))),
                actions: [new SizedBox(width: 48.0)])));
        }

        tester.PumpWidget(BuildApp());
        Finder title = Find.ByKey(titleKey);
        Assert.Equal(16.0, tester.GetTopLeft(title).Dx);

        centerTitle = true;
        tester.PumpWidget(BuildApp());
        Assert.Equal(16.0, tester.GetTopLeft(title).Dx);
    }

    private static Material.Material GetAppBarMaterial(FrameworkDartTester tester)
    {
        return tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<AppBar>(),
            matching: Find.ByType<Material.Material>()).First);
    }

    private static Widget BuildWidget(bool forceMaterialTransparency, Action onPressed)
    {
        return new MaterialApp(home: new Scaffold(
            extendBodyBehindAppBar: true,
            appBar: new AppBar(
                forceMaterialTransparency: forceMaterialTransparency,
                elevation: 3,
                backgroundColor: MaterialColors.Red,
                title: new Text("AppBar")),
            body: new Align(
                alignment: Alignment.TopCenter,
                child: new TextButton(onPressed: onPressed, child: new Text("press me")))));
    }

    [Fact(DisplayName = "forceMaterialTransparency == true allows gestures beneath the app bar")]
    public void ForceMaterialTransparencyTrueAllowsGesturesBeneathTheAppBar()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        bool buttonWasPressed = false;
        Widget widget = BuildWidget(
            forceMaterialTransparency: true,
            onPressed: () =>
            {
                buttonWasPressed = true;
            });
        tester.PumpWidget(widget);

        Material.Material material = GetAppBarMaterial(tester);
        Assert.Equal(MaterialType.Transparency, material.Type);

        Finder buttonFinder = Find.ByType<TextButton>();
        tester.Tap(buttonFinder);
        tester.Pump();
        Assert.True(buttonWasPressed);
    }

    [Fact(DisplayName = "forceMaterialTransparency == false does not allow gestures beneath the app bar")]
    public void ForceMaterialTransparencyFalseDoesNotAllowGesturesBeneathTheAppBar()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // Set this, and tester.tap(warnIfMissed:false), to suppress
        // errors/warning that the button is not hittable (which is expected).
        bool buttonWasPressed = false;
        Widget widget = BuildWidget(
            forceMaterialTransparency: false,
            onPressed: () =>
            {
                buttonWasPressed = true;
            });
        tester.PumpWidget(widget);

        Material.Material material = GetAppBarMaterial(tester);
        Assert.Equal(MaterialType.Canvas, material.Type);

        Finder buttonFinder = Find.ByType<TextButton>();
        tester.Tap(buttonFinder);
        tester.Pump();
        Assert.False(buttonWasPressed);
    }

    [Fact(DisplayName = "AppBar.leading size with custom IconButton")]
    public void AppBarLeadingSizeWithCustomIconButton()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        Key leadingKey = new UniqueKey();
        Key titleKey = new UniqueKey();
        double titleSpacing = 16.0;
        var theme = new ThemeData();

        tester.PumpWidget(new MaterialApp(home: new Scaffold(appBar: new AppBar(
            leading: new IconButton(key: leadingKey, onPressed: () => { }, icon: new Icon(Icons.Menu)),
            centerTitle: false,
            title: new Text("Title", key: titleKey)))));

        Finder buttonFinder = Find.ByType<IconButton>();
        Assert.Equal(new Size(48.0, 48.0), tester.GetSize(buttonFinder));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(buttonFinder));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            buttonFinder,
            PaintPattern.Paints
                .Rect(
                    rect: Rect.FromLTRB(0.0, 0.0, 40.0, 40.0),
                    color: theme.ColorScheme.OnSurface.WithOpacity(0.08)));

        // Get the offset of the Center widget that wraps the IconButton.
        Offset backButtonOffset = tester.GetTopRight(Find.Ancestor(
            of: buttonFinder,
            matching: Find.ByType<Center>()));
        Offset titleOffset = tester.GetTopLeft(Find.ByKey(titleKey));
        Assert.Equal(backButtonOffset.Dx + titleSpacing, titleOffset.Dx);
    }

    [Fact(DisplayName = "AppBar.leading size with custom BackButton")]
    public void AppBarLeadingSizeWithCustomBackButton()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        Key leadingKey = new UniqueKey();
        Key titleKey = new UniqueKey();
        double titleSpacing = 16.0;
        var theme = new ThemeData();

        tester.PumpWidget(new MaterialApp(home: new Scaffold(appBar: new AppBar(
            leading: new BackButton(key: leadingKey, onPressed: () => { }),
            centerTitle: false,
            title: new Text("Title", key: titleKey)))));

        Finder buttonFinder = Find.ByType<BackButton>();
        Assert.Equal(new Size(48.0, 48.0), tester.GetSize(buttonFinder));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(buttonFinder));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            buttonFinder,
            PaintPattern.Paints
                .Rect(
                    rect: Rect.FromLTRB(0.0, 0.0, 40.0, 40.0),
                    color: theme.ColorScheme.OnSurface.WithOpacity(0.08)));

        // Get the offset of the Center widget that wraps the IconButton.
        Offset backButtonOffset = tester.GetTopRight(Find.Ancestor(
            of: buttonFinder,
            matching: Find.ByType<Center>()));
        Offset titleOffset = tester.GetTopLeft(Find.ByKey(titleKey));
        Assert.Equal(backButtonOffset.Dx + titleSpacing, titleOffset.Dx);
    }

    [Fact(DisplayName = "AppBar.leading size with custom CloseButton")]
    public void AppBarLeadingSizeWithCustomCloseButton()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        Key leadingKey = new UniqueKey();
        Key titleKey = new UniqueKey();
        double titleSpacing = 16.0;
        var theme = new ThemeData();

        tester.PumpWidget(new MaterialApp(home: new Scaffold(appBar: new AppBar(
            leading: new CloseButton(key: leadingKey, onPressed: () => { }),
            centerTitle: false,
            title: new Text("Title", key: titleKey)))));

        Finder buttonFinder = Find.ByType<CloseButton>();
        Assert.Equal(new Size(48.0, 48.0), tester.GetSize(buttonFinder));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(buttonFinder));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            buttonFinder,
            PaintPattern.Paints
                .Rect(
                    rect: Rect.FromLTRB(0.0, 0.0, 40.0, 40.0),
                    color: theme.ColorScheme.OnSurface.WithOpacity(0.08)));

        // Get the offset of the Center widget that wraps the IconButton.
        Offset backButtonOffset = tester.GetTopRight(Find.Ancestor(
            of: buttonFinder,
            matching: Find.ByType<Center>()));
        Offset titleOffset = tester.GetTopLeft(Find.ByKey(titleKey));
        Assert.Equal(backButtonOffset.Dx + titleSpacing, titleOffset.Dx);
    }

    [Fact(DisplayName = "AppBar.leading size with custom DrawerButton")]
    public void AppBarLeadingSizeWithCustomDrawerButton()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        Key leadingKey = new UniqueKey();
        Key titleKey = new UniqueKey();
        double titleSpacing = 16.0;
        var theme = new ThemeData();

        tester.PumpWidget(new MaterialApp(home: new Scaffold(appBar: new AppBar(
            leading: new DrawerButton(key: leadingKey, onPressed: () => { }),
            centerTitle: false,
            title: new Text("Title", key: titleKey)))));

        Finder buttonFinder = Find.ByType<DrawerButton>();
        Assert.Equal(new Size(48.0, 48.0), tester.GetSize(buttonFinder));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(buttonFinder));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            buttonFinder,
            PaintPattern.Paints
                .Rect(
                    rect: Rect.FromLTRB(0.0, 0.0, 40.0, 40.0),
                    color: theme.ColorScheme.OnSurface.WithOpacity(0.08)));

        // Get the offset of the Center widget that wraps the IconButton.
        Offset backButtonOffset = tester.GetTopRight(Find.Ancestor(
            of: buttonFinder,
            matching: Find.ByType<Center>()));
        Offset titleOffset = tester.GetTopLeft(Find.ByKey(titleKey));
        Assert.Equal(backButtonOffset.Dx + titleSpacing, titleOffset.Dx);
    }

    // Regression test for https://github.com/flutter/flutter/issues/152315
    [Fact(DisplayName = "AppBar back button navigates to previous page on tap with TooltipTriggerMode.tap")]
    public void AppBarBackButtonNavigatesToPreviousPageOnTapWithTooltipTriggerModeTap()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(tooltipTheme: new TooltipThemeData(TriggerMode: TooltipTriggerMode.Tap)),
            home: new Scaffold(body: new Center(child: new Builder(builder: context =>
            {
                return new ElevatedButton(
                    onPressed: () =>
                    {
                        Navigator.Push(
                            context,
                            new MaterialPageRoute<object?>(
                                builder: _ => new Scaffold(appBar: new AppBar(title: new Text("Second Screen")))));
                    },
                    child: new Text("Go to second screen"));
            })))));

        Finds.Nothing(Find.Text("Second Screen"));

        tester.Tap(Find.Text("Go to second screen"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Second Screen"));

        tester.Tap(Find.ByType<BackButton>());
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("Second Screen"));
    }

    // Regression test for https://github.com/flutter/flutter/issues/152315
    [Fact(DisplayName = "Material2 - AppBar back button navigates to previous page on tap with TooltipTriggerMode.tap")]
    public void Material2AppBarBackButtonNavigatesToPreviousPageOnTapWithTooltipTriggerModeTap()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                useMaterial3: false,
                tooltipTheme: new TooltipThemeData(TriggerMode: TooltipTriggerMode.Tap)),
            home: new Scaffold(body: new Center(child: new Builder(builder: context =>
            {
                return new ElevatedButton(
                    onPressed: () =>
                    {
                        Navigator.Push(
                            context,
                            new MaterialPageRoute<object?>(
                                builder: _ => new Scaffold(appBar: new AppBar(title: new Text("Second Screen")))));
                    },
                    child: new Text("Go to second screen"));
            })))));

        Finds.Nothing(Find.Text("Second Screen"));

        tester.Tap(Find.Text("Go to second screen"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Second Screen"));

        tester.Tap(Find.ByType<BackButton>());
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("Second Screen"));
    }

    [Fact(DisplayName = "AppBar actions padding can be adjusted")]
    public void AppBarActionsPaddingCanBeAdjusted()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        Key appBarKey = new UniqueKey();
        Key actionKey = new UniqueKey();

        Widget BuildAppBar(EdgeInsetsGeometry? actionsPadding = null)
        {
            return new MaterialApp(home: new Scaffold(appBar: new AppBar(
                key: appBarKey,
                actions: [SizedBox.Square(key: actionKey, dimension: 40.0)],
                actionsPadding: actionsPadding)));
        }

        tester.PumpWidget(BuildAppBar());

        // Actions padding default to zero padding.
        Offset actionsOffset = tester.GetTopRight(Find.ByKey(actionKey));
        Offset appBarOffset = tester.GetTopRight(Find.ByKey(appBarKey));
        Assert.Equal(0.0, appBarOffset.Dx - actionsOffset.Dx);

        var actionsPadding = EdgeInsets.Only(right: 8.0);
        tester.PumpWidget(BuildAppBar(actionsPadding: actionsPadding));
        actionsOffset = tester.GetTopRight(Find.ByKey(actionKey));
        Assert.Equal(appBarOffset.Dx - actionsPadding.Right, actionsOffset.Dx);
    }

    [Fact(DisplayName = "Material2 - AppBar draws a light system bar for a dark background")]
    public void Material2AppBarDrawsALightSystemBarForADarkBackground()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var darkTheme = new ThemeData(brightness: Brightness.Dark, useMaterial3: false);
        tester.PumpWidget(new MaterialApp(
            theme: darkTheme,
            home: new Scaffold(appBar: new AppBar(title: new Text("test")))));

        Assert.Equal(Brightness.Dark, darkTheme.ColorScheme.Brightness);
        Assert.Equal(
            new SystemUiOverlayStyle(statusBarBrightness: Brightness.Dark, statusBarIconBrightness: Brightness.Light),
            SystemChrome.LatestStyle);
    }

    [Fact(DisplayName = "Material2 - AppBar drawer icon has default color")]
    public void Material2AppBarDrawerIconHasDefaultColor()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var themeData = ThemeData.From(colorScheme: ColorScheme.Light(), useMaterial3: false);
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(appBar: new AppBar(title: new Text("Howdy!")), drawer: new Drawer())));

        Assert.Equal(themeData.ColorScheme.OnPrimary, IconStyle(tester, Icons.Menu)?.Color);
    }

    [Fact(DisplayName = "Material2 - AppBar endDrawer icon has default color")]
    public void Material2AppBarEndDrawerIconHasDefaultColor()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var themeData = ThemeData.From(colorScheme: ColorScheme.Light(), useMaterial3: false);
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(appBar: new AppBar(title: new Text("Howdy!")), endDrawer: new Drawer())));

        Assert.Equal(themeData.ColorScheme.OnPrimary, IconStyle(tester, Icons.Menu)?.Color);
    }

    [Fact(DisplayName = "Material2 - leading widget extends to edge and is square")]
    public void Material2LeadingWidgetExtendsToEdgeAndIsSquare()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData(platform: TargetPlatform.Android, useMaterial3: false);
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(
                appBar: new AppBar(
                    leading: new IconButton(icon: new Icon(Icons.Menu), onPressed: () => { }),
                    title: new Text("X")),
                drawer: new Column())));

        // Default IconButton has a size of (56x56).
        Finder hamburger = Find.ByType<IconButton>();
        Assert.Equal(Offset.Zero, tester.GetTopLeft(hamburger));
        Assert.Equal(new Size(56.0, 56.0), tester.GetSize(hamburger));

        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(appBar: new AppBar(leading: new Container(), title: new Text("X")))));

        // Default leading widget has a size of (56x56).
        Finder leadingBox = Find.ByType<Container>();
        Assert.Equal(Offset.Zero, tester.GetTopLeft(leadingBox));
        Assert.Equal(new Size(56.0, 56.0), tester.GetSize(leadingBox));

        // The custom leading widget should still be 56x56 even if its size is smaller.
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(appBar: new AppBar(
                leading: new SizedBox(height: 36, width: 36),
                title: new Text("X")))));

        Finder leading = Find.ByType<SizedBox>();
        Assert.Equal(Offset.Zero, tester.GetTopLeft(leading));
        Assert.Equal(new Size(56.0, 56.0), tester.GetSize(leading));
    }

    [Fact(DisplayName = "Material2 - Action is 4dp from edge and 48dp min")]
    public void Material2ActionIs4dpFromEdgeAnd48dpMin()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(platform: TargetPlatform.Android, useMaterial3: false);
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(appBar: new AppBar(
                title: new Text("X"),
                actions: [
                    new IconButton(icon: new Icon(Icons.Share), onPressed: null, tooltip: "Share", iconSize: 20.0),
                    new IconButton(icon: new Icon(Icons.Add), onPressed: null, tooltip: "Add", iconSize: 60.0)
                ]))));

        Finder addButton = Find.WidgetWithIcon<IconButton>(Icons.Add);
        Assert.Equal(new Offset(800.0, 0.0), tester.GetTopRight(addButton));
        // It's still the size it was plus the 2 * 8dp padding from IconButton.
        Assert.Equal(new Size(60.0 + 2 * 8.0, 56.0), tester.GetSize(addButton));

        Finder shareButton = Find.WidgetWithIcon<IconButton>(Icons.Share);
        // The 20dp icon is expanded to fill the IconButton's touch target to 48dp.
        Assert.Equal(new Size(48.0, 56.0), tester.GetSize(shareButton));
    }

    [Fact(DisplayName = "Material2 - AppBar uses the specified elevation or defaults to 4.0")]
    public void Material2AppBarUsesTheSpecifiedElevationOrDefaultsTo40()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        Widget BuildAppBar(double? elevation = null)
        {
            return new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new Scaffold(appBar: new AppBar(title: new Text("Title"), elevation: elevation)));
        }

        Material.Material GetMaterial() =>
            tester.Widget<Material.Material>(Find.Descendant(
                of: Find.ByType<AppBar>(),
                matching: Find.ByType<Material.Material>()));

        // Default elevation should be used for the material.
        tester.PumpWidget(BuildAppBar());
        Assert.Equal(4.0, GetMaterial().Elevation);

        // AppBar should use the specified elevation.
        tester.PumpWidget(BuildAppBar(8.0));
        Assert.Equal(8.0, GetMaterial().Elevation);
    }

    [Fact(DisplayName = "Material2 - AppBar ink splash draw on the correct canvas")]
    public void Material2AppBarInkSplashDrawOnTheCorrectCanvas()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/58665
        Key key = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false, splashFactory: InkSplash.SplashFactory),
            home: new Center(child: new AppBar(
                title: new Text("Abc"),
                actions: [
                    new IconButton(
                        key: key,
                        icon: new Icon(Icons.AddCircle),
                        tooltip: "First button",
                        onPressed: () => { })
                ],
                flexibleSpace: new DecoratedBox(decoration: new BoxDecoration(Gradient: new LinearGradient(
                    begin: Alignment.TopCenter,
                    end: new Alignment(-0.04, 1.0),
                    colors: [MaterialColors.Blue.Shade500, MaterialColors.Blue.Shade800])))))));
        RenderObject painter = tester.RenderObject<RenderObject>(Find.Descendant(
            of: Find.Descendant(of: Find.ByType<AppBar>(), matching: Find.ByType<Stack>()),
            matching: Find.ByType<Material.Material>()));
        tester.Tap(Find.ByKey(key));
        PaintAssert.Paints(
            painter,
            PaintPattern.Paints
                .Save()
                .Translate()
                .Save()
                .Translate()
                .Circle(x: 24.0, y: 28.0));
    }

    [Fact(DisplayName = "Material2 - Default status bar color")]
    public void Material2DefaultStatusBarColor()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            key: new LabeledGlobalKey<State<StatefulWidget>>(null),
            theme: new ThemeData(useMaterial3: false, appBarTheme: new AppBarThemeData()),
            home: new Scaffold(appBar: new AppBar(title: new Text("title")))));

        Assert.Null(SystemChrome.LatestStyle!.StatusBarColor);
    }

    [Fact(DisplayName = "Material2 - AppBar draws a dark system bar for a light background")]
    public void Material2AppBarDrawsADarkSystemBarForALightBackground()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var lightTheme = new ThemeData(primarySwatch: MaterialColors.LightBlue, useMaterial3: false);
        tester.PumpWidget(new MaterialApp(
            theme: lightTheme,
            home: new Scaffold(appBar: new AppBar(title: new Text("test")))));

        Assert.Equal(Brightness.Light, lightTheme.ColorScheme.Brightness);
        Assert.Equal(
            new SystemUiOverlayStyle(statusBarBrightness: Brightness.Light, statusBarIconBrightness: Brightness.Dark),
            SystemChrome.LatestStyle);
    }

    [Fact(DisplayName = "Material2 - Default system bar brightness based on AppBar background color brightness.")]
    public void Material2DefaultSystemBarBrightnessBasedOnAppBarBackgroundColorBrightness()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        Widget BuildAppBar(ThemeData theme)
        {
            return new MaterialApp(theme: theme, home: new Scaffold(appBar: new AppBar(title: new Text("Title"))));
        }

        // Using a light theme.
        {
            tester.PumpWidget(BuildAppBar(new ThemeData(useMaterial3: false)));
            Material.Material appBarMaterial = tester.Widget<Material.Material>(Find.Descendant(
                of: Find.ByType<AppBar>(),
                matching: Find.ByType<Material.Material>()));
            Brightness appBarBrightness = ThemeData.EstimateBrightnessForColor(appBarMaterial.Color!);
            Brightness onAppBarBrightness = appBarBrightness == Brightness.Light ? Brightness.Dark : Brightness.Light;

            Assert.Equal(
                new SystemUiOverlayStyle(
                    statusBarBrightness: appBarBrightness,
                    statusBarIconBrightness: onAppBarBrightness),
                SystemChrome.LatestStyle);
        }

        // Using a dark theme.
        {
            tester.PumpWidget(BuildAppBar(new ThemeData(brightness: Brightness.Dark, useMaterial3: false)));
            Material.Material appBarMaterial = tester.Widget<Material.Material>(Find.Descendant(
                of: Find.ByType<AppBar>(),
                matching: Find.ByType<Material.Material>()));
            Brightness appBarBrightness = ThemeData.EstimateBrightnessForColor(appBarMaterial.Color!);
            Brightness onAppBarBrightness = appBarBrightness == Brightness.Light ? Brightness.Dark : Brightness.Light;

            Assert.Equal(
                new SystemUiOverlayStyle(
                    statusBarBrightness: appBarBrightness,
                    statusBarIconBrightness: onAppBarBrightness),
                SystemChrome.LatestStyle);
        }
    }

    private static TextStyle? IconStyle(FrameworkDartTester tester, IconData icon)
    {
        RichText iconRichText = tester.Widget<RichText>(Find.Descendant(
            of: Find.ByIcon(icon).First,
            matching: Find.ByType<RichText>()));
        return iconRichText.Text.Style;
    }
}
