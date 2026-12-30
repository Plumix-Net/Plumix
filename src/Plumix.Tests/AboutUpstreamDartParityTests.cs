using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/about_test.dart (material_ui 1.14.0)

[Collection(SchedulerTestCollection.Name)]
public sealed class AboutUpstreamDartParityTests : UpstreamDartTestBase
{
    private void TearDown1()
    {
        LicenseRegistry.Reset();
    }

    private static Widget BuildWithoutTitle(Widget child)
    {
        return new MediaQuery(
            data: new MediaQueryData(),
            child: new Localizations(
                locale: new Locale("en", "US"),
                delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Theme(data: new ThemeData(), child: child))));
    }
    [Fact(DisplayName = "AboutDialog defaults the application name to the executable name without a Title ancestor")]
    public void AboutDialogDefaultsTheApplicationNameToTheExecutableNameWithoutATitleAncestor()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/191887.
        tester.PumpWidget(BuildWithoutTitle(new AboutDialog()));

        string expectedName = AboutDialogs.DefaultApplicationName;
        Finds.OneWidget(Find.Text(expectedName));
    }

    [Fact(DisplayName = "Material3 has sentence case labels")]
    public void Material3HasSentenceCaseLabels()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            builder: (_, child) =>
            {
                return new MediaQuery(
                    data: new MediaQueryData(
                        Size: new Size(800, 600),
                        DisplayFeatures: [
                            new DisplayFeature(
                                Bounds: Rect.FromLTRB(390, 0, 410, 600),
                                Type: DisplayFeatureType.Hinge,
                                State: DisplayFeatureState.Unknown)
                        ]),
                    child: child!);
            },
            home: new Builder(builder: context => new ElevatedButton(
                onPressed: () =>
                {
                    AboutDialogs.ShowAboutDialog(context: context, useRootNavigator: false, applicationName: "A");
                },
                child: new Text("Show About Dialog")))));

        // Open the dialog.
        tester.Tap(Find.ByType<ElevatedButton>());
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Close"));
        Finds.OneWidget(Find.Text("View licenses"));
    }

    [Theory(DisplayName = "Material2/Material3 - AboutListTile control test")]
    [InlineData(true)]
    [InlineData(false)]
    public void AboutListTileControlTest(bool material3)
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        var logo = new FlutterLogo();

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: material3),
            title: "Pirate app",
            home: new Scaffold(
                appBar: new AppBar(title: new Text("Home")),
                drawer: new Drawer(child: new ListView(children: [
                    new AboutListTile(
                        applicationVersion: "0.1.2",
                        applicationIcon: logo,
                        applicationLegalese: "I am the very model of a modern major general.",
                        aboutBoxChildren: [new Text("About box")])
                ])))));

        Finds.Nothing(Find.Text("About Pirate app"));
        Finds.Nothing(Find.Text("0.1.2"));
        Finds.Nothing(Find.ByWidget(logo));
        Finds.Nothing(Find.Text("I am the very model of a modern major general."));
        Finds.Nothing(Find.Text("About box"));

        tester.Tap(Find.ByType<IconButton>());
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("About Pirate app"));
        Finds.Nothing(Find.Text("0.1.2"));
        Finds.Nothing(Find.ByWidget(logo));
        Finds.Nothing(Find.Text("I am the very model of a modern major general."));
        Finds.Nothing(Find.Text("About box"));

        tester.Tap(Find.Text("About Pirate app"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("About Pirate app"));
        Finds.OneWidget(Find.Text("0.1.2"));
        Finds.OneWidget(Find.ByWidget(logo));
        Finds.OneWidget(Find.Text("I am the very model of a modern major general."));
        Finds.OneWidget(Find.Text("About box"));

        LicenseRegistry.AddLicense(() =>
        {
            return ToAsync([
                new LicenseEntryWithLineBreaks(["Pirate package "], "Pirate license")
            ]);
        });

        tester.Tap(Find.Text((material3 ? "View licenses" : "VIEW LICENSES")));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Pirate app"));
        Finds.OneWidget(Find.Text("0.1.2"));
        Finds.OneWidget(Find.ByWidget(logo));
        Finds.OneWidget(Find.Text("I am the very model of a modern major general."));
        tester.Tap(Find.Text("Pirate package "));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Pirate license"));
    }

    [Fact(DisplayName = "About box logic defaults to executable name for app name")]
    public void AboutBoxLogicDefaultsToExecutableNameForAppName()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            title: "flutter_tester",
            home: new Material.Material(child: new AboutListTile())));
        Finds.OneWidget(Find.Text("About flutter_tester"));
    }

    [Fact(DisplayName = "LicensePage control test")]
    public void LicensePageControlTest()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        LicenseRegistry.AddLicense(() =>
        {
            return ToAsync([new LicenseEntryWithLineBreaks(["AAA"], "BBB")]);
        });

        LicenseRegistry.AddLicense(() =>
        {
            return ToAsync([
                new LicenseEntryWithLineBreaks(["Another package"], "Another license")
            ]);
        });

        tester.PumpWidget(new MaterialApp(home: new Center(child: new LicensePage())));

        Finds.Nothing(Find.Text("AAA"));
        Finds.Nothing(Find.Text("BBB"));
        Finds.Nothing(Find.Text("Another package"));
        Finds.Nothing(Find.Text("Another license"));

        tester.PumpAndSettle();

        // Check for packages.
        Finds.OneWidget(Find.Text("AAA"));
        Finds.OneWidget(Find.Text("Another package"));

        // Check license is displayed after entering into license page for 'AAA'.
        tester.Tap(Find.Text("AAA"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("BBB"));

        /// Go back to list of packages.
        tester.Tap(Find.ByTooltip("Back"));
        tester.PumpAndSettle();

        /// Check license is displayed after entering into license page for
        /// 'Another package'.
        tester.Tap(Find.Text("Another package"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Another license"));
    }

    [Fact(DisplayName = "LicensePage control test with all properties")]
    public void LicensePageControlTestWithAllProperties()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        var logo = new FlutterLogo();

        LicenseRegistry.AddLicense(() =>
        {
            return ToAsync([new LicenseEntryWithLineBreaks(["AAA"], "BBB")]);
        });

        LicenseRegistry.AddLicense(() =>
        {
            return ToAsync([
                new LicenseEntryWithLineBreaks(["Another package"], "Another license")
            ]);
        });

        tester.PumpWidget(new MaterialApp(
            title: "Pirate app",
            home: new Center(child: new LicensePage(
                applicationName: "LicensePage test app",
                applicationVersion: "0.1.2",
                applicationIcon: logo,
                applicationLegalese: "I am the very model of a modern major general."))));

        Finds.Nothing(Find.Text("Pirate app"));
        Finds.OneWidget(Find.Text("LicensePage test app"));
        Finds.OneWidget(Find.Text("0.1.2"));
        Finds.OneWidget(Find.ByWidget(logo));
        Finds.OneWidget(Find.Text("I am the very model of a modern major general."));
        Finds.Nothing(Find.Text("AAA"));
        Finds.Nothing(Find.Text("BBB"));
        Finds.Nothing(Find.Text("Another package"));
        Finds.Nothing(Find.Text("Another license"));

        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("Pirate app"));
        Finds.OneWidget(Find.Text("LicensePage test app"));
        Finds.OneWidget(Find.Text("0.1.2"));
        Finds.OneWidget(Find.ByWidget(logo));
        Finds.OneWidget(Find.Text("I am the very model of a modern major general."));

        // Check for packages.
        Finds.OneWidget(Find.Text("AAA"));
        Finds.OneWidget(Find.Text("Another package"));

        // Check license is displayed after entering into license page for 'AAA'.
        tester.Tap(Find.Text("AAA"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("BBB"));

        /// Go back to list of packages.
        tester.Tap(Find.ByTooltip("Back"));
        tester.PumpAndSettle();

        /// Check license is displayed after entering into license page for
        /// 'Another package'.
        tester.Tap(Find.Text("Another package"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Another license"));
    }

    [Fact(DisplayName = "_PackagesView includes safe area padding")]
    public void PackagesViewIncludesSafeAreaPadding()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        double safeAreaBottom = 34.0;
        double safeAreaLeft = 20.0;
        double safeAreaRight = 12.0;

        LicenseRegistry.AddLicense(() =>
        {
            return ToAsync([new LicenseEntryWithLineBreaks(["AAA"], "BBB")]);
        });

        tester.PumpWidget(new MaterialApp(home: new MediaQuery(
            data: new MediaQueryData(Padding: EdgeInsets.Only(
                bottom: safeAreaBottom,
                left: safeAreaLeft,
                right: safeAreaRight)),
            child: new Center(child: new LicensePage()))));

        tester.PumpAndSettle();

        ListView listView = tester.Widget<ListView>(Find.ByType<ListView>());
        var listPadding = listView.Padding!.Value.Resolve(TextDirection.Ltr);

        Assert.Equal(safeAreaBottom, listPadding.Bottom);
        Assert.Equal(safeAreaLeft, listPadding.Left);
        Assert.Equal(safeAreaRight, listPadding.Right);
    }

    [Fact(DisplayName = "_PackageLicensePage includes safe area padding")]
    public void PackageLicensePageIncludesSafeAreaPadding()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        double safeAreaBottom = 34.0;
        double safeAreaLeft = 20.0;
        double safeAreaRight = 12.0;

        LicenseRegistry.AddLicense(() =>
        {
            return ToAsync([new LicenseEntryWithLineBreaks(["AAA"], "BBB")]);
        });

        tester.PumpWidget(new MaterialApp(home: new MediaQuery(
            data: new MediaQueryData(Padding: EdgeInsets.Only(
                bottom: safeAreaBottom,
                left: safeAreaLeft,
                right: safeAreaRight)),
            child: new Center(child: new LicensePage()))));

        tester.PumpAndSettle();

        // Navigate to the package license page.
        tester.Tap(Find.Text("AAA"));
        tester.PumpAndSettle();

        // Find the ListView that displays license entries and verify its padding
        // includes the bottom safe area inset.
        ListView listView = tester.Widget<ListView>(Find.ByType<ListView>());
        var listPadding = listView.Padding!.Value.Resolve(TextDirection.Ltr);

        // The bottom padding should include both the gutter size and the bottom
        // safe area padding from MediaQuery.
        double expectedGutter = MediaQuery.WidthOf(tester.Element(Find.ByType<ListView>())) >= 720 ? 24.0 : 12.0;
        Assert.Equal(expectedGutter + safeAreaBottom, listPadding.Bottom);
        Assert.Equal(expectedGutter + safeAreaLeft, listPadding.Left);
        Assert.Equal(expectedGutter + safeAreaRight, listPadding.Right);
    }

    [Fact(DisplayName = "Material2 - _PackageLicensePage title style without AppBarTheme")]
    public void Material2PackageLicensePageTitleStyleWithoutAppBarTheme()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        LicenseRegistry.AddLicense(() =>
        {
            return ToAsync([new LicenseEntryWithLineBreaks(["AAA"], "BBB")]);
        });

        var titleTextStyle = new TextStyle(FontSize: 20, Color: MaterialColors.Black, Inherit: false);
        var subtitleTextStyle = new TextStyle(FontSize: 15, Color: MaterialColors.Red, Inherit: false);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                useMaterial3: false,
                primaryTextTheme: new TextTheme(titleLarge: titleTextStyle, titleSmall: subtitleTextStyle)),
            home: new Center(child: new LicensePage())));
        tester.PumpAndSettle();

        // Check for packages.
        Finds.OneWidget(Find.Text("AAA"));

        // Check license is displayed after entering into license page for 'AAA'.
        tester.Tap(Find.Text("AAA"));
        tester.PumpAndSettle();

        // Check for titles style.
        Text title = tester.Widget<Text>(Find.Text("AAA"));
        Assert.Equal(titleTextStyle, title.Style);
        Text subtitle = tester.Widget<Text>(Find.Text("1 license."));
        Assert.Equal(subtitleTextStyle, subtitle.Style);
    }

    [Fact(DisplayName = "Material3 - _PackageLicensePage title style without AppBarTheme")]
    public void Material3PackageLicensePageTitleStyleWithoutAppBarTheme()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        LicenseRegistry.AddLicense(() =>
        {
            return ToAsync([new LicenseEntryWithLineBreaks(["AAA"], "BBB")]);
        });

        var titleTextStyle = new TextStyle(FontSize: 20, Color: MaterialColors.Black, Inherit: false);
        var subtitleTextStyle = new TextStyle(FontSize: 15, Color: MaterialColors.Red, Inherit: false);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(textTheme: new TextTheme(titleLarge: titleTextStyle, titleSmall: subtitleTextStyle)),
            home: new Center(child: new LicensePage())));
        tester.PumpAndSettle();

        // Check for packages.
        Finds.OneWidget(Find.Text("AAA"));

        // Check license is displayed after entering into license page for 'AAA'.
        tester.Tap(Find.Text("AAA"));
        tester.PumpAndSettle();

        // Check for titles style.
        Text title = tester.Widget<Text>(Find.Text("AAA"));
        Assert.Equal(titleTextStyle, title.Style);
        Text subtitle = tester.Widget<Text>(Find.Text("1 license."));
        Assert.Equal(subtitleTextStyle, subtitle.Style);
    }

    [Fact(DisplayName = "_PackageLicensePage title style with AppBarTheme")]
    public void PackageLicensePageTitleStyleWithAppBarTheme()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        LicenseRegistry.AddLicense(() =>
        {
            return ToAsync([new LicenseEntryWithLineBreaks(["AAA"], "BBB")]);
        });

        var titleTextStyle = new TextStyle(FontSize: 20, Color: MaterialColors.Indigo);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                primaryTextTheme: new TextTheme(
                    titleLarge: new TextStyle(FontSize: 12, Color: MaterialColors.Grey),
                    titleSmall: new TextStyle(FontSize: 10, Color: MaterialColors.Grey)),
                appBarTheme: new AppBarThemeData(
                    TitleTextStyle: titleTextStyle,
                    ForegroundColor: MaterialColors.Indigo)),
            home: new Center(child: new LicensePage())));
        tester.PumpAndSettle();

        // Check for packages.
        Finds.OneWidget(Find.Text("AAA"));

        // Check license is displayed after entering into license page for 'AAA'.
        tester.Tap(Find.Text("AAA"));
        tester.PumpAndSettle();

        // Check for titles style.
        Text title = tester.Widget<Text>(Find.Text("AAA"));
        Assert.Equal(titleTextStyle, title.Style);
    }

    [Theory(DisplayName = "Material2/Material3 - LicensePage respects the notch")]
    [InlineData(true)]
    [InlineData(false)]
    public void LicensePageRespectsTheNotch(bool material3)
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        double safeareaPadding = 27.0;

        LicenseRegistry.AddLicense(() =>
        {
            return ToAsync([new LicenseEntryWithLineBreaks(["ABC"], "DEF")]);
        });

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: material3),
            home: new MediaQuery(
            data: new MediaQueryData(Padding: EdgeInsets.All(safeareaPadding)),
            child: new LicensePage())));

        tester.PumpAndSettle();

        // The position of the top left of app bar title should indicate whether
        // the safe area is sufficiently respected.
        Assert.Equal(
            new Offset(16.0 + safeareaPadding, (material3 ? 14.0 : 18.0) + safeareaPadding),
            tester.GetTopLeft(Find.Text("Licenses")));
    }

    [Fact(DisplayName = "LicensePage returns early if unmounted")]
    public void LicensePageReturnsEarlyIfUnmounted()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        var licenseCompleter = new TaskCompletionSource<LicenseEntry>();
        LicenseRegistry.AddLicense(() =>
        {
            return FromTask(licenseCompleter.Task);
        });

        tester.PumpWidget(new MaterialApp(home: new LicensePage()));
        tester.Pump();

        tester.PumpWidget(new MaterialApp(home: new Placeholder()));

        tester.PumpAndSettle();
        var licenseEntry = new FakeLicenseEntry();
        licenseCompleter.SetResult(licenseEntry);
        Assert.False(licenseEntry.PackagesCalled);
    }

    [Fact(DisplayName = "LicensePage returns late if unmounted")]
    public void LicensePageReturnsLateIfUnmounted()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        var licenseCompleter = new TaskCompletionSource<LicenseEntry>();
        LicenseRegistry.AddLicense(() =>
        {
            return FromTask(licenseCompleter.Task);
        });

        tester.PumpWidget(new MaterialApp(home: new LicensePage()));
        tester.Pump();
        var licenseEntry = new FakeLicenseEntry();
        licenseCompleter.SetResult(licenseEntry);

        tester.PumpWidget(new MaterialApp(home: new Placeholder()));

        tester.PumpAndSettle();
        Assert.True(licenseEntry.PackagesCalled);
    }

    [Fact(DisplayName = "LicensePage logic defaults to executable name for app name")]
    public void LicensePageLogicDefaultsToExecutableNameForAppName()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            title: "flutter_tester",
            home: new Material.Material(child: new LicensePage())));
        Finds.OneWidget(Find.Text("flutter_tester"));
    }

    [Fact(DisplayName = "showLicensePage uses root navigator if useRootNavigator is true")]
    public void ShowLicensePageUsesRootNavigatorIfUseRootNavigatorIsTrue()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        var rootObserver = new LicensePageObserver();
        var nestedObserver = new LicensePageObserver();

        tester.PumpWidget(new MaterialApp(
            navigatorObservers: [rootObserver],
            initialRoute: "/",
            onGenerateRoute: _ =>
            {
                return new PageRouteBuilder(pageBuilder: (_, _, _) => new Navigator(
                    observers: [nestedObserver],
                    onGenerateRoute: _ =>
                    {
                        return new PageRouteBuilder(pageBuilder: (context, _, _) =>
                        {
                            return new ElevatedButton(
                                onPressed: () =>
                                {
                                    AboutDialogs.ShowLicensePage(
                                        context: context,
                                        useRootNavigator: true,
                                        applicationName: "A");
                                },
                                child: new Text("Show License Page"));
                        });
                    }));
            }));

        // Open the dialog.
        tester.Tap(Find.ByType<ElevatedButton>());

        Assert.Equal(1, rootObserver.LicensePageCount);
        Assert.Equal(0, nestedObserver.LicensePageCount);
    }

    private AboutDialogObserver _rootObserver = null!;

    private void SetUp2()
    {
        _rootObserver = new AboutDialogObserver();
    }

    [Fact(DisplayName = "Barrier is dismissible with default parameter")]
    public void BarrierIsDismissibleWithDefaultParameter()
    {
        AddTearDown(TearDown1);
        SetUp2();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            navigatorObservers: [_rootObserver],
            home: new Material.Material(child: new Center(child: new Builder(builder: context =>
            {
                return new ElevatedButton(
                    child: new Text("X"),
                    onPressed: () => AboutDialogs.ShowAboutDialog(context: context));
            })))));

        // Open the dialog.
        tester.Tap(Find.ByType<ElevatedButton>());
        tester.PumpAndSettle();
        Assert.Equal(1, _rootObserver.DialogCount);

        // Tap on the barrier.
        tester.TapAt(new Offset(10.0, 10.0));
        tester.PumpAndSettle();
        Assert.Equal(0, _rootObserver.DialogCount);
    }

    [Fact(DisplayName = "Barrier is not dismissible with barrierDismissible is false")]
    public void BarrierIsNotDismissibleWithBarrierDismissibleIsFalse()
    {
        AddTearDown(TearDown1);
        SetUp2();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            navigatorObservers: [_rootObserver],
            home: new Material.Material(child: new Center(child: new Builder(builder: context =>
            {
                return new ElevatedButton(
                    child: new Text("X"),
                    onPressed: () => AboutDialogs.ShowAboutDialog(context: context, barrierDismissible: false));
            })))));

        // Open the dialog.
        tester.Tap(Find.ByType<ElevatedButton>());
        tester.PumpAndSettle();
        Assert.Equal(1, _rootObserver.DialogCount);

        // Tap on the barrier, which shouldn't do anything this time.
        tester.TapAt(new Offset(10.0, 10.0));
        tester.PumpAndSettle();
        Assert.Equal(1, _rootObserver.DialogCount);
    }

    [Fact(DisplayName = "Barrier color")]
    public void BarrierColor()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material
            .Material(child: new Center(child: new Builder(builder: context =>
        {
            return new ElevatedButton(
                child: new Text("X"),
                onPressed: () => AboutDialogs.ShowAboutDialog(context: context));
        })))));

        // Open the dialog.
        tester.Tap(Find.ByType<ElevatedButton>());
        tester.PumpAndSettle();
        Assert.Equal(
            Theme.Of(tester.Element(Find.ByType<ElevatedButton>())).ColorScheme.Scrim.WithAlpha(0x52),
            tester.Widget<ModalBarrier>(Find.ByType<ModalBarrier>().Last).Color);

        // Dismiss the dialog.
        tester.TapAt(new Offset(10.0, 10.0));

        tester.PumpWidget(new MaterialApp(home: new Material
            .Material(child: new Center(child: new Builder(builder: context =>
        {
            return new ElevatedButton(
                child: new Text("X"),
                onPressed: () => AboutDialogs.ShowAboutDialog(context: context, barrierColor: MaterialColors.Pink));
        })))));

        // Open the dialog.
        tester.Tap(Find.ByType<ElevatedButton>());
        tester.PumpAndSettle();
        Assert.Equal(MaterialColors.Pink, tester.Widget<ModalBarrier>(Find.ByType<ModalBarrier>().Last).Color);
    }

    [Fact(DisplayName = "Barrier Label")]
    public void BarrierLabel()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material
            .Material(child: new Center(child: new Builder(builder: context =>
        {
            return new ElevatedButton(
                child: new Text("X"),
                onPressed: () => AboutDialogs.ShowAboutDialog(context: context, barrierLabel: "Custom Label"));
        })))));

        // Open the dialog.
        tester.Tap(Find.ByType<ElevatedButton>());
        tester.PumpAndSettle();
        Assert.Equal("Custom Label", tester.Widget<ModalBarrier>(Find.ByType<ModalBarrier>().Last).SemanticsLabel);
    }

    [Fact(DisplayName = "showAboutDialog uses root navigator by default")]
    public void ShowAboutDialogUsesRootNavigatorByDefault()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        var rootObserver = new AboutDialogObserver();
        var nestedObserver = new AboutDialogObserver();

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
                                AboutDialogs.ShowAboutDialog(context: context, applicationName: "A");
                            },
                            child: new Text("Show About Dialog"));
                    });
                })));

        // Open the dialog.
        tester.Tap(Find.ByType<ElevatedButton>());

        Assert.Equal(1, rootObserver.DialogCount);
        Assert.Equal(0, nestedObserver.DialogCount);
    }

    [Fact(DisplayName = "showAboutDialog uses nested navigator if useRootNavigator is false")]
    public void ShowAboutDialogUsesNestedNavigatorIfUseRootNavigatorIsFalse()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        var rootObserver = new AboutDialogObserver();
        var nestedObserver = new AboutDialogObserver();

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
                                AboutDialogs.ShowAboutDialog(
                                    context: context,
                                    useRootNavigator: false,
                                    applicationName: "A");
                            },
                            child: new Text("Show About Dialog"));
                    });
                })));

        // Open the dialog.
        tester.Tap(Find.ByType<ElevatedButton>());

        Assert.Equal(0, rootObserver.DialogCount);
        Assert.Equal(1, nestedObserver.DialogCount);
    }

    [Fact(DisplayName = "default positioning")]
    public void DefaultPositioning()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            builder: (_, child) =>
            {
                return new MediaQuery(
                    data: new MediaQueryData(
                        Size: new Size(800, 600),
                        DisplayFeatures: [
                            new DisplayFeature(
                                Bounds: Rect.FromLTRB(390, 0, 410, 600),
                                Type: DisplayFeatureType.Hinge,
                                State: DisplayFeatureState.Unknown)
                        ]),
                    child: child!);
            },
            home: new Builder(builder: context => new ElevatedButton(
                onPressed: () =>
                {
                    AboutDialogs.ShowAboutDialog(context: context, useRootNavigator: false, applicationName: "A");
                },
                child: new Text("Show About Dialog")))));

        // Open the dialog.
        tester.Tap(Find.ByType<ElevatedButton>());
        tester.PumpAndSettle();

        // By default it should place the dialog on the left screen
        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.ByType<AboutDialog>()));
        Assert.Equal(new Offset(390.0, 600.0), tester.GetBottomRight(Find.ByType<AboutDialog>()));
    }

    [Fact(DisplayName = "positioning using anchorPoint")]
    public void PositioningUsingAnchorPoint()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            builder: (_, child) =>
            {
                return new MediaQuery(
                    data: new MediaQueryData(
                        Size: new Size(800, 600),
                        DisplayFeatures: [
                            new DisplayFeature(
                                Bounds: Rect.FromLTRB(390, 0, 410, 600),
                                Type: DisplayFeatureType.Hinge,
                                State: DisplayFeatureState.Unknown)
                        ]),
                    child: child!);
            },
            home: new Builder(builder: context => new ElevatedButton(
                onPressed: () =>
                {
                    AboutDialogs.ShowAboutDialog(
                        context: context,
                        useRootNavigator: false,
                        applicationName: "A",
                        anchorPoint: new Offset(1000, 0));
                },
                child: new Text("Show About Dialog")))));

        // Open the dialog.
        tester.Tap(Find.ByType<ElevatedButton>());
        tester.PumpAndSettle();

        // The anchorPoint hits the right side of the display
        Assert.Equal(new Offset(410.0, 0.0), tester.GetTopLeft(Find.ByType<AboutDialog>()));
        Assert.Equal(new Offset(800.0, 600.0), tester.GetBottomRight(Find.ByType<AboutDialog>()));
    }

    [Fact(DisplayName = "positioning using Directionality")]
    public void PositioningUsingDirectionality()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            builder: (_, child) =>
            {
                return new MediaQuery(
                    data: new MediaQueryData(
                        Size: new Size(800, 600),
                        DisplayFeatures: [
                            new DisplayFeature(
                                Bounds: Rect.FromLTRB(390, 0, 410, 600),
                                Type: DisplayFeatureType.Hinge,
                                State: DisplayFeatureState.Unknown)
                        ]),
                    child: new Directionality(textDirection: TextDirection.Rtl, child: child!));
            },
            home: new Builder(builder: context => new ElevatedButton(
                onPressed: () =>
                {
                    AboutDialogs.ShowAboutDialog(context: context, useRootNavigator: false, applicationName: "A");
                },
                child: new Text("Show About Dialog")))));

        // Open the dialog.
        tester.Tap(Find.ByType<ElevatedButton>());
        tester.PumpAndSettle();

        // Since this is rtl, the first screen is the on the right
        Assert.Equal(new Offset(410.0, 0.0), tester.GetTopLeft(Find.ByType<AboutDialog>()));
        Assert.Equal(new Offset(800.0, 600.0), tester.GetBottomRight(Find.ByType<AboutDialog>()));
    }

    [Fact(DisplayName = "AboutListTile's child should not be offset when the icon is not specified.")]
    public void AboutListTileSChildShouldNotBeOffsetWhenTheIconIsNotSpecified()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new AboutListTile(child: new Text("About")))));

        Finds.Nothing(Find.Descendant(of: Find.ByType<AboutListTile>(), matching: Find.ByType<Icon>()));
    }

    [Fact(DisplayName = "AboutDialog's contents are scrollable")]
    public void AboutDialogSContentsAreScrollable()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        Key contentKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(home: new Navigator(onGenerateRoute: _ =>
        {
            return new MaterialPageRoute<object?>(builder: context =>
            {
                return new ElevatedButton(
                    onPressed: () =>
                    {
                        AboutDialogs.ShowAboutDialog(
                            context: context,
                            useRootNavigator: false,
                            applicationName: "A",
                            children: [new Container(key: contentKey, color: MaterialColors.Orange, height: 500)]);
                    },
                    child: new Text("Show About Dialog"));
            });
        })));

        tester.Tap(Find.Text("Show About Dialog"));
        tester.PumpAndSettle();

        // Try dragging by the [AboutDialog]'s title.
        RenderBox box = tester.RenderObject<RenderBox>(Find.Text("A"));
        Offset originalOffset = box.LocalToGlobal(Offset.Zero);
        tester.Drag(Find.ByKey(contentKey), new Offset(0.0, -20.0));

        Assert.Equal(originalOffset.Translate(0.0, -20.0), box.LocalToGlobal(Offset.Zero));

        // Try dragging by the additional children in contents.
        box = tester.RenderObject<RenderBox>(Find.ByKey(contentKey));
        originalOffset = box.LocalToGlobal(Offset.Zero);
        tester.Drag(Find.ByKey(contentKey), new Offset(0.0, -20.0));

        Assert.Equal(originalOffset.Translate(0.0, -20.0), box.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "Material2 - LicensePage's color must be same whether loading or done")]
    public void Material2LicensePageSColorMustBeSameWhetherLoadingOrDone()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        var scaffoldColor = new Color(0xFF123456);
        var cardColor = new Color(0xFF654321);

        tester.PumpWidget(new MaterialApp(
            theme: (new ThemeData(useMaterial3: false) with
            {
                ScaffoldBackgroundColor = scaffoldColor,
                CardColor = cardColor
            }),
            home: new Scaffold(body: new Center(child: new Builder(builder: context => new GestureDetector(
                child: new Text("Show licenses"),
                onTap: () =>
                {
                    AboutDialogs.ShowLicensePage(
                        context: context,
                        applicationName: "MyApp",
                        applicationVersion: "1.0.0");
                }))))));

        tester.Tap(Find.Text("Show licenses"));
        tester.Pump();
        tester.Pump();

        // Check color when loading.
        List<Material.Material> materialLoadings = tester.WidgetList<Material.Material>(
            Find.ByType<Material.Material>()).ToList();
        Assert.Equal(4, materialLoadings.Count);
        Assert.Equal(scaffoldColor, materialLoadings[1].Color);
        Assert.Equal(cardColor, materialLoadings[2].Color);

        tester.PumpAndSettle();

        // Check color when done.
        Finds.OneWidget(Find.ByKey(new ValueKey<ConnectionState>(ConnectionState.Done)));
        List<Material.Material> materialDones = tester.WidgetList<Material.Material>(
            Find.ByType<Material.Material>()).ToList();
        Assert.Equal(3, materialDones.Count);
        Assert.Equal(scaffoldColor, materialDones[0].Color);
        Assert.Equal(cardColor, materialDones[1].Color);
    }

    [Fact(DisplayName = "Material3 - LicensePage's color must be same whether loading or done")]
    public void Material3LicensePageSColorMustBeSameWhetherLoadingOrDone()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        var scaffoldColor = new Color(0xFF123456);
        var cardColor = new Color(0xFF654321);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(scaffoldBackgroundColor: scaffoldColor, cardColor: cardColor),
            home: new Scaffold(body: new Center(child: new Builder(builder: context => new GestureDetector(
                child: new Text("Show licenses"),
                onTap: () =>
                {
                    AboutDialogs.ShowLicensePage(
                        context: context,
                        applicationName: "MyApp",
                        applicationVersion: "1.0.0");
                }))))));

        tester.Tap(Find.Text("Show licenses"));
        tester.Pump();
        tester.Pump();

        // Check color when loading.
        List<Material.Material> materialLoadings = tester.WidgetList<Material.Material>(
            Find.ByType<Material.Material>()).ToList();
        Assert.Equal(5, materialLoadings.Count);
        Assert.Equal(scaffoldColor, materialLoadings[1].Color);
        Assert.Equal(cardColor, materialLoadings[2].Color);

        tester.PumpAndSettle();

        // Check color when done.
        Finds.OneWidget(Find.ByKey(new ValueKey<ConnectionState>(ConnectionState.Done)));
        List<Material.Material> materialDones = tester.WidgetList<Material.Material>(
            Find.ByType<Material.Material>()).ToList();
        Assert.Equal(4, materialDones.Count);
        Assert.Equal(scaffoldColor, materialDones[0].Color);
        Assert.Equal(cardColor, materialDones[1].Color);
    }

    [Theory(DisplayName = "Conflicting scrollbars are not applied by ScrollBehavior to _PackageLicensePage")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void ConflictingScrollbarsAreNotAppliedByScrollBehaviorToPackageLicensePage(TargetPlatform platform)
    {
        AddTearDown(TearDown1);
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/83819
        LicenseRegistry.AddLicense(() =>
        {
            return ToAsync([new LicenseEntryWithLineBreaks(["AAA"], "BBB")]);
        });

        tester.PumpWidget(new MaterialApp(home: new Center(child: new LicensePage())));
        tester.PumpAndSettle();

        // Check for packages.
        Finds.OneWidget(Find.Text("AAA"));
        // Check license is displayed after entering into license page for 'AAA'.
        tester.Tap(Find.Text("AAA"));
        tester.PumpAndSettle();

        // The inherited ScrollBehavior should not apply Scrollbars since they are
        // already built in to the widget.
        switch (PlatformDefaults.DebugTargetPlatformOverride)
        {
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.MacOS:
            case TargetPlatform.Windows:
                Finds.Nothing(Find.ByType<CupertinoScrollbar>());
                break;
            case TargetPlatform.IOS:
                Finds.OneWidget(Find.ByType<CupertinoScrollbar>());
                break;
            case null:
                break;
        }
        Finds.OneWidget(Find.ByType<Scrollbar>());
        Finds.Nothing(Find.ByType<RawScrollbar>());
    }

    [Theory(DisplayName = "ListView of license entries is primary")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void ListViewOfLicenseEntriesIsPrimary(TargetPlatform platform)
    {
        AddTearDown(TearDown1);
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/120710
        LicenseRegistry.AddLicense(() =>
        {
            return ToAsync([
                new LicenseEntryWithLineBreaks(
                    ["AAA"],
                    string.Join("\n", Enumerable.Range(0, 500)
                        .Select<int, string>(_ => "BBBB")
                        .ToList()))
            ]);
        });

        tester.PumpWidget(new MaterialApp(
            title: "Flutter Code Sample",
            home: new Scaffold(body: new Builder(builder: context => new TextButton(
                child: new Text("Show License Page"),
                onPressed: () =>
                {
                    AboutDialogs.ShowLicensePage(context: context);
                })))));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Show License Page"));
        tester.Tap(Find.Text("Show License Page"));
        tester.PumpAndSettle();

        // Check for packages.
        Finds.OneWidget(Find.Text("AAA"));
        // Check license is displayed after entering into license page for 'AAA'.
        tester.Tap(Find.Text("AAA"));
        tester.PumpAndSettle();

        // The inherited ScrollBehavior should not apply Scrollbars since they are
        // already built in to the widget.
        switch (PlatformDefaults.DebugTargetPlatformOverride)
        {
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.MacOS:
            case TargetPlatform.Windows:
                Finds.Nothing(Find.ByType<CupertinoScrollbar>());
                break;
            case TargetPlatform.IOS:
                Finds.OneWidget(Find.ByType<CupertinoScrollbar>());
                break;
            case null:
                break;
        }
        Finds.OneWidget(Find.ByType<Scrollbar>());
        Finds.Nothing(Find.ByType<RawScrollbar>());
        tester.Drag(Find.ByType<ListView>(), new Offset(0.0, 20.0));
        tester.PumpAndSettle(); // No exception triggered.
    }

    [Fact(DisplayName = "LicensePage padding")]
    public void LicensePagePadding()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        var logo = new FlutterLogo();

        tester.PumpWidget(new MaterialApp(
            title: "Pirate app",
            home: new Center(child: new LicensePage(
                applicationName: "LicensePage test app",
                applicationIcon: logo,
                applicationVersion: "0.1.2",
                applicationLegalese: "I am the very model of a modern major general."))));

        Finder appName = Find.Text("LicensePage test app");
        Finder appIcon = Find.ByType<FlutterLogo>();
        Finder appVersion = Find.Text("0.1.2");
        Finder appLegalese = Find.Text("I am the very model of a modern major general.");
        Finder appPowered = Find.Text("Powered by Flutter");

        Finds.OneWidget(appName);
        Finds.OneWidget(appIcon);
        Finds.OneWidget(appVersion);
        Finds.OneWidget(appLegalese);
        Finds.OneWidget(appPowered);

        // Bottom padding is applied to the app version and app legalese text.
        double appNameBottomPadding = tester.GetTopLeft(appIcon).Dy - tester.GetBottomLeft(appName).Dy;
        Assert.Equal(0.0, appNameBottomPadding);

        double appIconBottomPadding = tester.GetTopLeft(appVersion).Dy - tester.GetBottomLeft(appIcon).Dy;
        Assert.Equal(0.0, appIconBottomPadding);

        double appVersionBottomPadding = tester.GetTopLeft(appLegalese).Dy - tester.GetBottomLeft(appVersion).Dy;
        Assert.Equal(18.0, appVersionBottomPadding);

        double appLegaleseBottomPadding = tester.GetTopLeft(appPowered).Dy - tester.GetBottomLeft(appLegalese).Dy;
        Assert.Equal(18.0, appLegaleseBottomPadding);
    }

    [Fact(DisplayName = "LicensePage has no extra padding between app icon and app powered text")]
    public void LicensePageHasNoExtraPaddingBetweenAppIconAndAppPoweredText()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/99559
        var logo = new FlutterLogo();

        tester.PumpWidget(new MaterialApp(
            title: "Pirate app",
            home: new Center(child: new LicensePage(applicationIcon: logo))));

        Finder appName = Find.Text("LicensePage test app");
        Finder appIcon = Find.ByType<FlutterLogo>();
        Finder appVersion = Find.Text("0.1.2");
        Finder appLegalese = Find.Text("I am the very model of a modern major general.");
        Finder appPowered = Find.Text("Powered by Flutter");

        Finds.Nothing(appName);
        Finds.OneWidget(appIcon);
        Finds.Nothing(appVersion);
        Finds.Nothing(appLegalese);
        Finds.OneWidget(appPowered);

        // Padding between app icon and app powered text.
        double appIconBottomPadding = tester.GetTopLeft(appPowered).Dy - tester.GetBottomLeft(appIcon).Dy;
        Assert.Equal(18.0, appIconBottomPadding);
    }

    [Theory(DisplayName = "Material2/Material3 - Error handling test")]
    [InlineData(true)]
    [InlineData(false)]
    public void ErrorHandlingTest(bool material3)
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        LicenseRegistry.AddLicense(() => Failing());
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: material3),
            home: new Material.Material(child: new AboutListTile())));
        tester.Tap(Find.ByType<ListTile>());
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(2));
        tester.Tap(Find.Text((material3 ? "View licenses" : "VIEW LICENSES")));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(2));
        ExpectLicenseFailureIsReported(tester);
    }

    [Theory(DisplayName = "Material2/Material3 - LicensePage master view layout position - ltr")]
    [InlineData(true)]
    [InlineData(false)]
    public void LicensePageMasterViewLayoutPositionLtr(bool material3)
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        TextDirection textDirection = TextDirection.Ltr;
        var defaultSize = new Size(800.0, 600.0);
        var wideSize = new Size(1200.0, 600.0);
        string title = "License ABC";
        LicenseRegistry.AddLicense(() =>
        {
            return ToAsync([new LicenseEntryWithLineBreaks(["ABC"], "DEF")]);
        });

        AddTearDown(() =>
        {
            tester.Binding.SetSurfaceSize(null);
        });

        // Configure to show the default layout.
        tester.Binding.SetSurfaceSize(defaultSize);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: material3),
            title: title,
            home: new Scaffold(body: new Directionality(textDirection: textDirection, child: new LicensePage()))));

        tester.PumpAndSettle(); // Finish rendering the page.

        // If the layout width is less than 840.0 pixels, nested layout is
        // used which positions license page title at the top center.
        Offset titleOffset = tester.GetCenter(Find.Text(title));
        Assert.Equal(new Offset(defaultSize.Width / 2, (material3 ? 96.0 : 92.0)), titleOffset);
        Assert.Equal(new Offset(defaultSize.Width / 2, 328.0), tester.GetCenter(Find.ByType<ListView>()));

        // Configure a wide window to show the lateral UI.
        tester.Binding.SetSurfaceSize(wideSize);

        tester.PumpWidget(new MaterialApp(
            title: title,
            home: new Scaffold(body: new Directionality(textDirection: textDirection, child: new LicensePage()))));

        tester.PumpAndSettle(); // Finish rendering the page.

        // If the layout width is greater than 840.0 pixels, lateral UI layout
        // is used which positions license page title and packageList
        // at the top left.
        titleOffset = tester.GetTopRight(Find.Text(title));
        Assert.Equal(new Offset(292.0, 136.0), titleOffset);
        Assert.True(titleOffset.Dx < wideSize.Width - 320); // Default master view width is 320.0.
        Assert.Equal(new Offset(160, 356), tester.GetCenter(Find.ByType<ListView>()));
    }

    [Theory(DisplayName = "Material2/Material3 - LicensePage master view layout position - rtl")]
    [InlineData(true)]
    [InlineData(false)]
    public void LicensePageMasterViewLayoutPositionRtl(bool material3)
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        TextDirection textDirection = TextDirection.Rtl;
        var defaultSize = new Size(800.0, 600.0);
        var wideSize = new Size(1200.0, 600.0);
        string title = "License ABC";
        LicenseRegistry.AddLicense(() =>
        {
            return ToAsync([new LicenseEntryWithLineBreaks(["ABC"], "DEF")]);
        });

        AddTearDown(() =>
        {
            tester.Binding.SetSurfaceSize(null);
        });

        // Configure to show the default layout.
        tester.Binding.SetSurfaceSize(defaultSize);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: material3),
            title: title,
            home: new Scaffold(body: new Directionality(textDirection: textDirection, child: new LicensePage()))));

        tester.PumpAndSettle(); // Finish rendering the page.

        // If the layout width is less than 840.0 pixels, nested layout is
        // used which positions license page title at the top center.
        Offset titleOffset = tester.GetCenter(Find.Text(title));
        Assert.Equal(new Offset(defaultSize.Width / 2, (material3 ? 96.0 : 92.0)), titleOffset);
        Assert.Equal(new Offset(defaultSize.Width / 2, 328.0), tester.GetCenter(Find.ByType<ListView>()));

        // Configure a wide window to show the lateral UI.
        tester.Binding.SetSurfaceSize(wideSize);

        tester.PumpWidget(new MaterialApp(
            title: title,
            home: new Scaffold(body: new Directionality(textDirection: textDirection, child: new LicensePage()))));

        tester.PumpAndSettle(); // Finish rendering the page.

        // If the layout width is greater than 840.0 pixels, lateral UI layout
        // is used which positions license page title and packageList
        // at the top right.
        titleOffset = tester.GetTopLeft(Find.Text(title));
        Assert.Equal(new Offset(908.0, 136.0), titleOffset);
        Assert.True(titleOffset.Dx > wideSize.Width - 320); // Default master view width is 320.0.
        Assert.Equal(new Offset(1040.0, 356.0), tester.GetCenter(Find.ByType<ListView>()));
    }

    [Fact(DisplayName = "License page title in lateral UI does not use AppBarTheme.foregroundColor")]
    public void LicensePageTitleInLateralUIDoesNotUseAppBarThemeForegroundColor()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/108991
        var theme = new ThemeData(appBarTheme: new AppBarThemeData(ForegroundColor: new Color(0xFFFFFFFF)));
        string title = "License ABC";
        LicenseRegistry.AddLicense(() =>
        {
            return ToAsync([new LicenseEntryWithLineBreaks(["ABC"], "DEF")]);
        });

        AddTearDown(() =>
        {
            tester.Binding.SetSurfaceSize(null);
        });

        // Configure a wide window to show the lateral UI.
        tester.Binding.SetSurfaceSize(new Size(1200.0, 600.0));

        tester.PumpWidget(new MaterialApp(title: title, theme: theme, home: new Scaffold(body: new LicensePage())));

        tester.PumpAndSettle(); // Finish rendering the page.

        var renderParagraph = ((RenderParagraph)tester.RenderObject<RenderObject>(Find.Text("ABC").Last));

        // License page title should not use AppBarTheme's foregroundColor.
        Assert.NotEqual(theme.AppBarTheme.ForegroundColor, renderParagraph.Text.Style!.Color);

        // License page title in the lateral UI uses default text style color.
        Assert.Equal(theme.TextTheme.TitleLarge!.Color, renderParagraph.Text.Style!.Color);
    }

    [Fact(DisplayName = "License page default title text color in the nested UI")]
    public void LicensePageDefaultTitleTextColorInTheNestedUI()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/108991
        var theme = new ThemeData();
        string title = "License ABC";
        LicenseRegistry.AddLicense(() =>
        {
            return ToAsync([new LicenseEntryWithLineBreaks(["ABC"], "DEF")]);
        });

        tester.PumpWidget(new MaterialApp(title: title, theme: theme, home: new Scaffold(body: new LicensePage())));

        tester.PumpAndSettle(); // Finish rendering the page.

        // Currently in the master view.
        Finds.OneWidget(Find.Text("License ABC"));

        // Navigate to the license page.
        tester.Tap(Find.Text("ABC"));
        tester.PumpAndSettle();

        // Master view is no longer visible.
        Finds.Nothing(Find.Text("License ABC"));

        var renderParagraph = ((RenderParagraph)tester.RenderObject<RenderObject>(Find.Text("ABC").First));
        Assert.Equal(theme.TextTheme.TitleLarge!.Color, renderParagraph.Text.Style!.Color);
    }

    // These tests are only relevant for Material 2. Once Material 2
    // support is deprecated and the APIs are removed, these tests
    // can be deleted.
    [Fact(DisplayName = "License page default title text color in the nested UI")]
    public void LicensePageDefaultTitleTextColorInTheNestedUI2()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/108991
        var theme = new ThemeData(useMaterial3: false);
        string title = "License ABC";
        LicenseRegistry.AddLicense(() =>
        {
            return ToAsync([new LicenseEntryWithLineBreaks(["ABC"], "DEF")]);
        });

        tester.PumpWidget(new MaterialApp(title: title, theme: theme, home: new Scaffold(body: new LicensePage())));

        tester.PumpAndSettle(); // Finish rendering the page.

        // Currently in the master view.
        Finds.OneWidget(Find.Text("License ABC"));

        // Navigate to the license page.
        tester.Tap(Find.Text("ABC"));
        tester.PumpAndSettle();

        // Master view is no longer visible.
        Finds.Nothing(Find.Text("License ABC"));

        var renderParagraph = ((RenderParagraph)tester.RenderObject<RenderObject>(Find.Text("ABC").First));
        Assert.Equal(theme.PrimaryTextTheme.TitleLarge!.Color, renderParagraph.Text.Style!.Color);
    }

    [Fact(DisplayName = "Adaptive AboutDialog shows correct widget on each platform")]
    public void AdaptiveAboutDialogShowsCorrectWidgetOnEachPlatform()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        foreach (var platform in ((TargetPlatform[])[TargetPlatform.IOS, TargetPlatform.MacOS]))
        {
            tester.PumpWidget(new MaterialApp(
                theme: new ThemeData(platform: platform),
                home: new Material.Material(child: new Center(child: new ElevatedButton(
                    onPressed: null,
                    child: new Text("Go"))))));

            BuildContext context = tester.Element(Find.Text("Go"));

            AboutDialogs.ShowAdaptiveAboutDialog(
                context: context,
                applicationIcon: new Icon(Icons.Abc),
                applicationName: "Test",
                applicationVersion: "1.0.0",
                applicationLegalese: "Application Legalese",
                children: [new Text("Test1")]);

            tester.PumpAndSettle(TimeSpan.FromSeconds(1));
            Finds.Widgets(Find.ByType<CupertinoDialogAction>());
        }

        foreach (var platform in ((TargetPlatform[])[
            TargetPlatform.Android,
            TargetPlatform.Fuchsia,
            TargetPlatform.Linux,
            TargetPlatform.Windows
        ]))
        {
            tester.PumpWidget(new MaterialApp(
                theme: new ThemeData(platform: platform),
                home: new Material.Material(child: new Center(child: new ElevatedButton(
                    onPressed: null,
                    child: new Text("Go"))))));

            BuildContext context = tester.Element(Find.Text("Go"));

            AboutDialogs.ShowAboutDialog(
                context: context,
                applicationIcon: new Icon(Icons.Abc),
                applicationName: "Test",
                applicationVersion: "1.0.0");

            tester.PumpAndSettle(TimeSpan.FromSeconds(1));
            Finds.Nothing(Find.ByType<CupertinoDialogAction>());
        }
    }

    [Fact(DisplayName = "Adaptive AboutDialog closes correctly on each platform")]
    public void AdaptiveAboutDialogClosesCorrectlyOnEachPlatform()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        foreach (var platform in ((TargetPlatform[])[TargetPlatform.IOS, TargetPlatform.MacOS]))
        {
            tester.PumpWidget(new MaterialApp(
                theme: new ThemeData(platform: platform),
                home: new Material.Material(child: new Center(child: new ElevatedButton(
                    onPressed: null,
                    child: new Text("Go"))))));

            BuildContext context = tester.Element(Find.Text("Go"));

            AboutDialogs.ShowAdaptiveAboutDialog(
                context: context,
                applicationName: "Test",
                applicationVersion: "1.0.0");

            tester.PumpAndSettle(TimeSpan.FromSeconds(1));
            Finds.Widgets(Find.ByType<CupertinoDialogAction>());

            tester.Tap(Find.Text("Close"));
            tester.PumpAndSettle();
            Finds.Nothing(Find.ByType<CupertinoAlertDialog>());
        }

        foreach (var platform in ((TargetPlatform[])[
            TargetPlatform.Android,
            TargetPlatform.Fuchsia,
            TargetPlatform.Linux,
            TargetPlatform.Windows
        ]))
        {
            tester.PumpWidget(new MaterialApp(
                theme: new ThemeData(platform: platform),
                home: new Material.Material(child: new Center(child: new ElevatedButton(
                    onPressed: null,
                    child: new Text("Go"))))));

            BuildContext context = tester.Element(Find.Text("Go"));

            AboutDialogs.ShowAdaptiveAboutDialog(
                context: context,
                applicationName: "Test",
                applicationVersion: "1.0.0");

            tester.PumpAndSettle(TimeSpan.FromSeconds(1));
            Finds.Widgets(Find.ByType<TextButton>());

            tester.Tap(Find.Text("Close"));
            tester.PumpAndSettle();
            Finds.Nothing(Find.ByType<AlertDialog>());
        }
    }

    [Fact(DisplayName = "showLicensePage inherits ambient Theme")]
    public void ShowLicensePageInheritsAmbientTheme()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(colorScheme: ColorScheme.FromSeed(seedColor: new Color(0XFFFF0000)));

        tester.PumpWidget(new MaterialApp(home: new Theme(
            data: theme,
            child: new Builder(builder: context => new ElevatedButton(
                onPressed: () =>
                {
                    AboutDialogs.ShowAboutDialog(
                        context: context,
                        applicationName: "Sample Test",
                        applicationVersion: "v1.0.0");
                },
                child: new Text("Show About Dialog"))))));

        // Open the dialog.
        tester.Tap(Find.ByType<ElevatedButton>());
        tester.PumpAndSettle();

        tester.Tap(Find.Text("View licenses"));
        tester.PumpAndSettle();

        ThemeData licensePageTheme = Theme.Of(tester.Element(Find.Text("Powered by Flutter")));
        Assert.Equal(licensePageTheme.ColorScheme.Primary, theme.ColorScheme.Primary);
    }

    [Fact(DisplayName = "AboutDialog renders at zero area")]
    public void AboutDialogRendersAtZeroArea()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox
            .Shrink(child: new Scaffold(body: new AboutDialog(children: [
            new Text("X")
        ]))))));
        Finder xText = Find.Text("X");
        Assert.True(tester.GetSize(xText).IsEmpty);
    }

    [Fact(DisplayName = "AboutListTile renders at zero area")]
    public void AboutListTileRendersAtZeroArea()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Center(
                    child: SizedBox.Shrink(child: new Scaffold(body: new AboutListTile(child: new Text("X")))))));
        Finder xText = Find.Text("X");
        Assert.True(tester.GetSize(xText).IsEmpty);
    }

    private static async IAsyncEnumerable<LicenseEntry> ToAsync(IEnumerable<LicenseEntry> entries)
    {
        foreach (LicenseEntry entry in entries)
        {
            await Task.CompletedTask;
            yield return entry;
        }
    }

    private static async IAsyncEnumerable<LicenseEntry> FromTask(Task<LicenseEntry> entry)
    {
        yield return await entry;
    }

    private static void ExpectLicenseFailureIsReported(FrameworkDartTester tester)
    {
        Finder message = Find.Text("Exception: Injected failure");
        Assert.True(
            EventLoopPump.SpinUntil(() =>
            {
                tester.PumpAndSettle();
                return message.Evaluate().Any();
            }),
            "The failure is not shown.");
        if (Constants.KDebugMode)
        {
            Assert.Equal("Injected failure", Assert.IsType<Exception>(tester.TakeException()).Message);
        }
    }

    private static async IAsyncEnumerable<LicenseEntry> Failing()
    {
        await Task.FromException(new Exception("Injected failure"));
        yield break;
    }

    private sealed class FakeLicenseEntry : LicenseEntry
    {
        public FakeLicenseEntry()
        {
        }

        public bool PackagesCalled => _packagesCalled;

        private bool _packagesCalled = false;

        public override IEnumerable<LicenseParagraph> Paragraphs => [];

        public override IEnumerable<string> Packages
        {
            get
            {
                _packagesCalled = true;
                return [];
            }
        }
    }

    private sealed class LicensePageObserver : NavigatorObserver
    {
        public int LicensePageCount { get; set; } = 0;

        public override void DidPush(Route route, Route? previousRoute)
        {
            if (route is MaterialPageRoute<object?>)
            {
                LicensePageCount++;
            }
            base.DidPush(route, previousRoute);
        }
    }

    private sealed class AboutDialogObserver : NavigatorObserver
    {
        public int DialogCount { get; set; } = 0;

        public override void DidPush(Route route, Route? previousRoute)
        {
            if (route is DialogRoute<object?>)
            {
                DialogCount++;
            }
            base.DidPush(route, previousRoute);
        }

        public override void DidPop(Route route, Route? previousRoute)
        {
            if (route is DialogRoute<object?>)
            {
                DialogCount--;
            }
            base.DidPop(route, previousRoute);
        }
    }

    [Fact(DisplayName = "AboutListTile dense property is applied")]
    public void AboutListTileDensePropertyIsApplied()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: new AboutListTile()))));
        Rect tileRect = tester.GetRect(Find.ByType<AboutListTile>());
        Assert.Equal(56.0, tileRect.Height);

        tester.PumpWidget(
            new MaterialApp(home: new Material.Material(child: new Center(child: new AboutListTile(dense: false)))));
        tileRect = tester.GetRect(Find.ByType<AboutListTile>());
        Assert.Equal(56.0, tileRect.Height);

        tester.PumpWidget(
            new MaterialApp(home: new Material.Material(child: new Center(child: new AboutListTile(dense: true)))));
        tileRect = tester.GetRect(Find.ByType<AboutListTile>());
        Assert.Equal(48.0, tileRect.Height);
    }

    [Fact(DisplayName = "LicensePage renders at zero area")]
    public void LicensePageRendersAtZeroArea()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Center(
                    child: SizedBox.Shrink(child: new Scaffold(body: new LicensePage(applicationName: "X"))))));
        Finder xText = Find.Text("X");
        Assert.True(tester.GetSize(xText).IsEmpty);
    }
}
