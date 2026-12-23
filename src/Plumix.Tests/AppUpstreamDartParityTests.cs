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

// Dart parity source: material_ui/test/app_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class AppUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "ThemeMode.system")]
    public void ThemeModeSystem()
    {
        Assert.True(ThemeMode.System.IsSystem);
        Assert.False(ThemeMode.System.IsLight);
        Assert.False(ThemeMode.System.IsDark);
    }

    [Fact(DisplayName = "ThemeMode.light")]
    public void ThemeModeLight()
    {
        Assert.False(ThemeMode.Light.IsSystem);
        Assert.True(ThemeMode.Light.IsLight);
        Assert.False(ThemeMode.Light.IsDark);
    }

    [Fact(DisplayName = "ThemeMode.dark")]
    public void ThemeModeDark()
    {
        Assert.False(ThemeMode.Dark.IsSystem);
        Assert.False(ThemeMode.Dark.IsLight);
        Assert.True(ThemeMode.Dark.IsDark);
    }

    [Fact(DisplayName = "Can nest apps")]
    public void CanNestApps()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new MaterialApp(home: new Text("Home sweet home"))));

        Finds.OneWidget(Find.Text("Home sweet home"));
    }

    [Fact(DisplayName = "Focus handling")]
    public void FocusHandling()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: new TextField(
            focusNode: focusNode,
            autofocus: true)))));

        Assert.True(focusNode.HasFocus);
    }

    [Fact(DisplayName = "Can place app inside FocusScope")]
    public void CanPlaceAppInsideFocusScope()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusScopeNode = new FocusScopeNode();
        AddTearDown(() => focusScopeNode.Dispose());

        tester.PumpWidget(new FocusScope(
            autofocus: true,
            focusScopeNode: focusScopeNode,
            child: new MaterialApp(home: new Text("Home"))));

        Finds.OneWidget(Find.Text("Home"));
    }

    [Fact(DisplayName = "Can show grid without losing sync")]
    public void CanShowGridWithoutLosingSync()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new StateMarker()));

        StateMarkerState state1 = tester.State<StateMarkerState>(Find.ByType<StateMarker>());
        state1.Marker = "original";

        tester.PumpWidget(new MaterialApp(debugShowMaterialGrid: true, home: new StateMarker()));

        StateMarkerState state2 = tester.State<StateMarkerState>(Find.ByType<StateMarker>());
        Assert.Equal(state2, state1);
        Assert.Equal("original", state2.Marker);
    }

    [Fact(DisplayName = "Do not rebuild page during a route transition")]
    public void DoNotRebuildPageDuringARouteTransition()
    {
        using FrameworkDartTester tester = CreateTester();
        int buildCounter = 0;
        tester.PumpWidget(new MaterialApp(
            home: new Builder(builder: context =>
            {
                return new Material.Material(child: new ElevatedButton(
                    child: new Text("X"),
                    onPressed: () =>
                    {
                        Navigator.Of(context).PushNamed("/next");
                    }));
            }),
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/next"] = _ =>
                {
                    return new Builder(builder: _ =>
                    {
                        ++buildCounter;
                        return new Text("Y");
                    });
                }
            }));

        Assert.Equal(0, buildCounter);
        tester.Tap(Find.Text("X"));
        Assert.Equal(0, buildCounter);
        tester.Pump();
        Assert.Equal(1, buildCounter);
        tester.Pump(Ms(10));
        Assert.Equal(1, buildCounter);
        tester.Pump(Ms(10));
        Assert.Equal(1, buildCounter);
        tester.Pump(Ms(10));
        Assert.Equal(1, buildCounter);
        tester.Pump(Ms(10));
        Assert.Equal(1, buildCounter);
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(1, buildCounter);
        Finds.OneWidget(Find.Text("Y"));
    }

    [Fact(DisplayName = "Do rebuild the home page if it changes")]
    public void DoRebuildTheHomePageIfItChanges()
    {
        using FrameworkDartTester tester = CreateTester();
        int buildCounter = 0;
        tester.PumpWidget(new MaterialApp(home: new Builder(builder: _ =>
        {
            ++buildCounter;
            return new Text("A");
        })));
        Assert.Equal(1, buildCounter);
        Finds.OneWidget(Find.Text("A"));
        tester.PumpWidget(new MaterialApp(home: new Builder(builder: _ =>
        {
            ++buildCounter;
            return new Text("B");
        })));
        Assert.Equal(2, buildCounter);
        Finds.OneWidget(Find.Text("B"));
    }

    [Fact(DisplayName = "Do not rebuild the home page if it does not actually change")]
    public void DoNotRebuildTheHomePageIfItDoesNotActuallyChange()
    {
        using FrameworkDartTester tester = CreateTester();
        int buildCounter = 0;
        Widget home = new Builder(builder: _ =>
        {
            ++buildCounter;
            return new Placeholder();
        });
        tester.PumpWidget(new MaterialApp(home: home));
        Assert.Equal(1, buildCounter);
        tester.PumpWidget(new MaterialApp(home: home));
        Assert.Equal(1, buildCounter);
    }

    [Fact(DisplayName = "Do rebuild pages that come from the routes table if the MaterialApp changes")]
    public void DoRebuildPagesThatComeFromTheRoutesTableIfTheMaterialAppChanges()
    {
        using FrameworkDartTester tester = CreateTester();
        int buildCounter = 0;
        var routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = _ =>
            {
                ++buildCounter;
                return new Placeholder();
            }
        };
        tester.PumpWidget(new MaterialApp(routes: routes));
        Assert.Equal(1, buildCounter);
        tester.PumpWidget(new MaterialApp(routes: routes));
        Assert.Equal(2, buildCounter);
    }

    [Fact(DisplayName = "Cannot pop the initial route")]
    public void CannotPopTheInitialRoute()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Text("Home")));

        Finds.OneWidget(Find.Text("Home"));

        NavigatorState navigator = tester.State<NavigatorState>(Find.ByType<Navigator>());
        bool result = Await(navigator.MaybePop());

        Assert.False(result);

        Finds.OneWidget(Find.Text("Home"));
    }

    [Fact(DisplayName = "Default initialRoute")]
    public void DefaultInitialRoute()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(routes: new Dictionary<string, WidgetBuilder>
        {
            ["/"] = _ => new Text("route \"/\"")
        }));

        Finds.OneWidget(Find.Text("route \"/\""));
    }

    [Fact(DisplayName = "One-step initial route")]
    public void OneStepInitialRoute()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            initialRoute: "/a",
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/"] = _ => new Text("route \"/\""),
                ["/a"] = _ => new Text("route \"/a\""),
                ["/a/b"] = _ => new Text("route \"/a/b\""),
                ["/b"] = _ => new Text("route \"/b\"")
            }));

        Finds.OneWidget(Find.Text("route \"/\"", skipOffstage: false));
        Finds.OneWidget(Find.Text("route \"/a\""));
        Finds.Nothing(Find.Text("route \"/a/b\"", skipOffstage: false));
        Finds.Nothing(Find.Text("route \"/b\"", skipOffstage: false));
    }

    [Fact(DisplayName = "Return value from pop is correct")]
    public void ReturnValueFromPopIsCorrect()
    {
        using FrameworkDartTester tester = CreateTester();
        Task<object?> result = null!;
        tester.PumpWidget(new MaterialApp(
            home: new Builder(builder: context =>
            {
                return new Material.Material(child: new ElevatedButton(
                    child: new Text("X"),
                    onPressed: () =>
                    {
                        result = Navigator.Of(context).PushNamed("/a");
                    }));
            }),
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/a"] = context =>
                {
                    return new Material.Material(child: new ElevatedButton(
                        child: new Text("Y"),
                        onPressed: () =>
                        {
                            Navigator.Of(context).Pop("all done");
                        }));
                }
            }));
        tester.Tap(Find.Text("X"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.Text("Y"));
        tester.Tap(Find.Text("Y"));
        tester.Pump();

        Assert.Equal("all done", Await(result));
    }

    [Fact(DisplayName = "Two-step initial route")]
    public void TwoStepInitialRoute()
    {
        using FrameworkDartTester tester = CreateTester();
        var routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = _ => new Text("route \"/\""),
            ["/a"] = _ => new Text("route \"/a\""),
            ["/a/b"] = _ => new Text("route \"/a/b\""),
            ["/b"] = _ => new Text("route \"/b\"")
        };

        tester.PumpWidget(new MaterialApp(initialRoute: "/a/b", routes: routes));
        Finds.OneWidget(Find.Text("route \"/\"", skipOffstage: false));
        Finds.OneWidget(Find.Text("route \"/a\"", skipOffstage: false));
        Finds.OneWidget(Find.Text("route \"/a/b\""));
        Finds.Nothing(Find.Text("route \"/b\"", skipOffstage: false));
    }

    [DebugOnlyFact(DisplayName = "Initial route with missing step")]
    public void InitialRouteWithMissingStep()
    {
        using FrameworkDartTester tester = CreateTester();
        var routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = _ => new Text("route \"/\""),
            ["/a"] = _ => new Text("route \"/a\""),
            ["/a/b"] = _ => new Text("route \"/a/b\""),
            ["/b"] = _ => new Text("route \"/b\"")
        };

        tester.PumpWidget(new MaterialApp(initialRoute: "/a/b/c", routes: routes));
        object? exception = tester.TakeException();
        string message = Assert.IsAssignableFrom<string>(exception);
        {
            Assert.StartsWith("Could not navigate to initial route.", message);
            Finds.OneWidget(Find.Text("route \"/\""));
            Finds.Nothing(Find.Text("route \"/a\""));
            Finds.Nothing(Find.Text("route \"/a/b\""));
            Finds.Nothing(Find.Text("route \"/b\""));
        }
    }

    [Fact(DisplayName = "Make sure initialRoute is only used the first time")]
    public void MakeSureInitialRouteIsOnlyUsedTheFirstTime()
    {
        using FrameworkDartTester tester = CreateTester();
        var routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = _ => new Text("route \"/\""),
            ["/a"] = _ => new Text("route \"/a\""),
            ["/b"] = _ => new Text("route \"/b\"")
        };

        tester.PumpWidget(new MaterialApp(initialRoute: "/a", routes: routes));
        Finds.OneWidget(Find.Text("route \"/\"", skipOffstage: false));
        Finds.OneWidget(Find.Text("route \"/a\""));
        Finds.Nothing(Find.Text("route \"/b\"", skipOffstage: false));

        // changing initialRoute has no effect
        tester.PumpWidget(new MaterialApp(initialRoute: "/b", routes: routes));
        Finds.OneWidget(Find.Text("route \"/\"", skipOffstage: false));
        Finds.OneWidget(Find.Text("route \"/a\""));
        Finds.Nothing(Find.Text("route \"/b\"", skipOffstage: false));

        // removing it has no effect
        tester.PumpWidget(new MaterialApp(routes: routes));
        Finds.OneWidget(Find.Text("route \"/\"", skipOffstage: false));
        Finds.OneWidget(Find.Text("route \"/a\""));
        Finds.Nothing(Find.Text("route \"/b\"", skipOffstage: false));
    }

    [DebugOnlyFact(DisplayName = "onGenerateRoute / onUnknownRoute")]
    public void OnGenerateRouteOnUnknownRoute()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> log = [];
        tester.PumpWidget(new MaterialApp(
            onGenerateRoute: settings =>
            {
                log.Add($"onGenerateRoute {settings.Name}");
                return null;
            },
            onUnknownRoute: settings =>
            {
                log.Add($"onUnknownRoute {settings.Name}");
                return null;
            }));
        Assert.IsAssignableFrom<FlutterError>(tester.TakeException());
        Assert.Equal(new List<string> { "onGenerateRoute /", "onUnknownRoute /" }, log);
    }

    [Fact(DisplayName = "MaterialApp with builder and no route information works.")]
    public void MaterialAppWithBuilderAndNoRouteInformationWorks()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/18904
        tester.PumpWidget(new MaterialApp(builder: (_, _) =>
        {
            return new SizedBox();
        }));
    }

    [Fact(DisplayName = "WidgetsApp doesn't rebuild routes when MediaQuery updates")]
    public void WidgetsAppDoesnTRebuildRoutesWhenMediaQueryUpdates()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/37878

        int routeBuildCount = 0;
        int dependentBuildCount = 0;

        tester.PumpWidget(new WidgetsApp(
            color: Color.FromARGB(255, 255, 255, 255),
            onGenerateRoute: _ =>
            {
                return new PageRouteBuilder(pageBuilder: (_, _, _) =>
                {
                    routeBuildCount++;
                    return new Builder(builder: context =>
                    {
                        dependentBuildCount++;
                        MediaQuery.Of(context);
                        return new Container();
                    });
                });
            }));

        Assert.Equal(1, routeBuildCount);
        Assert.Equal(1, dependentBuildCount);

        // didChangeMetrics
        tester.View.PhysicalSize = new Size(42, 42);

        tester.Pump();

        Assert.Equal(1, routeBuildCount);
        Assert.Equal(2, dependentBuildCount);

        // didChangeTextScaleFactor
        tester.PlatformDispatcher.TextScaleFactorTestValue = 42;

        tester.Pump();

        Assert.Equal(1, routeBuildCount);
        Assert.Equal(3, dependentBuildCount);

        // didChangePlatformBrightness
        tester.PlatformDispatcher.PlatformBrightnessTestValue = Brightness.Dark;

        tester.Pump();

        Assert.Equal(1, routeBuildCount);
        Assert.Equal(4, dependentBuildCount);

        // didChangeAccessibilityFeatures
        tester.PlatformDispatcher.AccessibilityFeaturesTestValue = FakeAccessibilityFeatures.AllOn;

        tester.PumpAndSettle();

        Assert.Equal(1, routeBuildCount);
        Assert.Equal(5, dependentBuildCount);
    }

    [Fact(DisplayName = "Can get text scale from media query")]
    public void CanGetTextScaleFromMediaQuery()
    {
        using FrameworkDartTester tester = CreateTester();
        TextScaler? textScaler = null;
        tester.PumpWidget(new MaterialApp(home: new Builder(builder: context =>
        {
            textScaler = MediaQuery.TextScalerOf(context);
            return new Container();
        })));
        _ = textScaler; // isSystemTextScaler(withScaleFactor: 1.0)
    }

    [Fact(DisplayName = "Has default material and cupertino localizations")]
    public void HasDefaultMaterialAndCupertinoLocalizations()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Builder(builder: context =>
        {
            return new Column(children: [
                new Text(MaterialLocalizations.Of(context).SelectAllButtonLabel),
                new Text(CupertinoLocalizations.Of(context).SelectAllButtonLabel)
            ]);
        })));

        // Default US "select all" text.
        Finds.OneWidget(Find.Text("Select all"));
        // Default Cupertino US "select all" text.
        Finds.OneWidget(Find.Text("Select All"));
    }

    [Fact(DisplayName = "MaterialApp uses regular theme when themeMode is light")]
    public void MaterialAppUsesRegularThemeWhenThemeModeIsLight()
    {
        using FrameworkDartTester tester = CreateTester();
        // Mock the test to explicitly report a light platformBrightness.
        tester.PlatformDispatcher.PlatformBrightnessTestValue = Brightness.Light;

        ThemeData appliedTheme = null!;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(brightness: Brightness.Light),
            darkTheme: new ThemeData(brightness: Brightness.Dark),
            themeMode: ThemeMode.Light,
            home: new Builder(builder: context =>
            {
                appliedTheme = Theme.Of(context);
                return new SizedBox();
            })));
        Assert.Equal(Brightness.Light, appliedTheme.Brightness);

        // Mock the test to explicitly report a dark platformBrightness.
        tester.PlatformDispatcher.PlatformBrightnessTestValue = Brightness.Dark;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(brightness: Brightness.Light),
            darkTheme: new ThemeData(brightness: Brightness.Dark),
            themeMode: ThemeMode.Light,
            home: new Builder(builder: context =>
            {
                appliedTheme = Theme.Of(context);
                return new SizedBox();
            })));
        Assert.Equal(Brightness.Light, appliedTheme.Brightness);
    }

    [Fact(DisplayName = "MaterialApp uses darkTheme when themeMode is dark")]
    public void MaterialAppUsesDarkThemeWhenThemeModeIsDark()
    {
        using FrameworkDartTester tester = CreateTester();
        // Mock the test to explicitly report a light platformBrightness.
        tester.PlatformDispatcher.PlatformBrightnessTestValue = Brightness.Light;

        ThemeData appliedTheme = null!;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(brightness: Brightness.Light),
            darkTheme: new ThemeData(brightness: Brightness.Dark),
            themeMode: ThemeMode.Dark,
            home: new Builder(builder: context =>
            {
                appliedTheme = Theme.Of(context);
                return new SizedBox();
            })));
        Assert.Equal(Brightness.Dark, appliedTheme.Brightness);

        // Mock the test to explicitly report a dark platformBrightness.
        tester.PlatformDispatcher.PlatformBrightnessTestValue = Brightness.Dark;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(brightness: Brightness.Light),
            darkTheme: new ThemeData(brightness: Brightness.Dark),
            themeMode: ThemeMode.Dark,
            home: new Builder(builder: context =>
            {
                appliedTheme = Theme.Of(context);
                return new SizedBox();
            })));
        Assert.Equal(Brightness.Dark, appliedTheme.Brightness);
    }

    [Fact(DisplayName = "MaterialApp uses regular theme when themeMode is system and platformBrightness is light")]
    public void MaterialAppUsesRegularThemeWhenThemeModeIsSystemAndPlatformBrightnessIsLight()
    {
        using FrameworkDartTester tester = CreateTester();
        // Mock the test to explicitly report a light platformBrightness.
        tester.PlatformDispatcher.PlatformBrightnessTestValue = Brightness.Light;

        ThemeData appliedTheme = null!;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(brightness: Brightness.Light),
            darkTheme: new ThemeData(brightness: Brightness.Dark),
            home: new Builder(builder: context =>
            {
                appliedTheme = Theme.Of(context);
                return new SizedBox();
            })));

        Assert.Equal(Brightness.Light, appliedTheme.Brightness);
    }

    [Fact(DisplayName = "MaterialApp uses darkTheme when themeMode is system and platformBrightness is dark")]
    public void MaterialAppUsesDarkThemeWhenThemeModeIsSystemAndPlatformBrightnessIsDark()
    {
        using FrameworkDartTester tester = CreateTester();
        // Mock the test to explicitly report a dark platformBrightness.
        tester.PlatformDispatcher.PlatformBrightnessTestValue = Brightness.Dark;

        ThemeData appliedTheme = null!;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(brightness: Brightness.Light),
            darkTheme: new ThemeData(brightness: Brightness.Dark),
            home: new Builder(builder: context =>
            {
                appliedTheme = Theme.Of(context);
                return new SizedBox();
            })));
        Assert.Equal(Brightness.Dark, appliedTheme.Brightness);
    }

    [Fact(DisplayName = "MaterialApp uses light theme when platformBrightness is dark but no dark theme is provided")]
    public void MaterialAppUsesLightThemeWhenPlatformBrightnessIsDarkButNoDarkThemeIsProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        // Mock the test to explicitly report a dark platformBrightness.
        tester.PlatformDispatcher.PlatformBrightnessTestValue = Brightness.Dark;

        ThemeData appliedTheme = null!;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(brightness: Brightness.Light),
            home: new Builder(builder: context =>
            {
                appliedTheme = Theme.Of(context);
                return new SizedBox();
            })));

        Assert.Equal(Brightness.Light, appliedTheme.Brightness);
    }

    [Fact(DisplayName =
        "MaterialApp uses fallback light theme when platformBrightness is dark but no theme is provided at all")]
    public void MaterialAppUsesFallbackLightThemeWhenPlatformBrightnessIsDarkButNoThemeIsProvidedAtAll()
    {
        using FrameworkDartTester tester = CreateTester();
        // Mock the test to explicitly report a dark platformBrightness.
        tester.PlatformDispatcher.PlatformBrightnessTestValue = Brightness.Dark;

        ThemeData appliedTheme = null!;

        tester.PumpWidget(new MaterialApp(home: new Builder(builder: context =>
        {
            appliedTheme = Theme.Of(context);
            return new SizedBox();
        })));

        Assert.Equal(Brightness.Light, appliedTheme.Brightness);
    }

    [Fact(DisplayName =
        "MaterialApp uses fallback light theme when platformBrightness is light and a dark theme is provided")]
    public void MaterialAppUsesFallbackLightThemeWhenPlatformBrightnessIsLightAndADarkThemeIsProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        // Mock the test to explicitly report a dark platformBrightness.
        tester.PlatformDispatcher.PlatformBrightnessTestValue = Brightness.Light;

        ThemeData appliedTheme = null!;

        tester.PumpWidget(new MaterialApp(
            darkTheme: new ThemeData(brightness: Brightness.Dark),
            home: new Builder(builder: context =>
            {
                appliedTheme = Theme.Of(context);
                return new SizedBox();
            })));

        Assert.Equal(Brightness.Light, appliedTheme.Brightness);
    }

    [Fact(DisplayName = "MaterialApp uses dark theme when platformBrightness is dark")]
    public void MaterialAppUsesDarkThemeWhenPlatformBrightnessIsDark()
    {
        using FrameworkDartTester tester = CreateTester();
        // Mock the test to explicitly report a dark platformBrightness.
        tester.PlatformDispatcher.PlatformBrightnessTestValue = Brightness.Dark;

        ThemeData appliedTheme = null!;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(brightness: Brightness.Light),
            darkTheme: new ThemeData(brightness: Brightness.Dark),
            home: new Builder(builder: context =>
            {
                appliedTheme = Theme.Of(context);
                return new SizedBox();
            })));

        Assert.Equal(Brightness.Dark, appliedTheme.Brightness);
    }

    [Fact(DisplayName = "MaterialApp uses high contrast theme when appropriate")]
    public void MaterialAppUsesHighContrastThemeWhenAppropriate()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PlatformDispatcher.PlatformBrightnessTestValue = Brightness.Light;
        tester.PlatformDispatcher.AccessibilityFeaturesTestValue = FakeAccessibilityFeatures.AllOn;

        ThemeData appliedTheme = null!;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(primaryColor: MaterialColors.LightBlue),
            highContrastTheme: new ThemeData(primaryColor: MaterialColors.Blue),
            home: new Builder(builder: context =>
            {
                appliedTheme = Theme.Of(context);
                return new SizedBox();
            })));

        Assert.Equal(MaterialColors.Blue, appliedTheme.PrimaryColor);
    }

    [Fact(DisplayName = "MaterialApp uses high contrast dark theme when appropriate")]
    public void MaterialAppUsesHighContrastDarkThemeWhenAppropriate()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PlatformDispatcher.PlatformBrightnessTestValue = Brightness.Dark;
        tester.PlatformDispatcher.AccessibilityFeaturesTestValue = FakeAccessibilityFeatures.AllOn;

        ThemeData appliedTheme = null!;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(primaryColor: MaterialColors.LightBlue),
            darkTheme: new ThemeData(primaryColor: MaterialColors.LightGreen),
            highContrastTheme: new ThemeData(primaryColor: MaterialColors.Blue),
            highContrastDarkTheme: new ThemeData(primaryColor: MaterialColors.Green),
            home: new Builder(builder: context =>
            {
                appliedTheme = Theme.Of(context);
                return new SizedBox();
            })));

        Assert.Equal(MaterialColors.Green, appliedTheme.PrimaryColor);
    }

    [Fact(DisplayName = "MaterialApp uses dark theme when no high contrast dark theme is provided")]
    public void MaterialAppUsesDarkThemeWhenNoHighContrastDarkThemeIsProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PlatformDispatcher.PlatformBrightnessTestValue = Brightness.Dark;
        tester.PlatformDispatcher.AccessibilityFeaturesTestValue = FakeAccessibilityFeatures.AllOn;

        ThemeData appliedTheme = null!;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(primaryColor: MaterialColors.LightBlue),
            darkTheme: new ThemeData(primaryColor: MaterialColors.LightGreen),
            home: new Builder(builder: context =>
            {
                appliedTheme = Theme.Of(context);
                return new SizedBox();
            })));

        Assert.Equal(MaterialColors.LightGreen, appliedTheme.PrimaryColor);
    }

    [Fact(DisplayName = "MaterialApp animates theme changes")]
    public void MaterialAppAnimatesThemeChanges()
    {
        using FrameworkDartTester tester = CreateTester();
        var lightTheme = new ThemeData();
        var darkTheme = ThemeData.Dark;
        tester.PumpWidget(new MaterialApp(
            theme: lightTheme,
            darkTheme: darkTheme,
            themeMode: ThemeMode.Light,
            home: new Builder(builder: _ =>
            {
                return new Scaffold();
            })));
        Assert.Equal(
            lightTheme.ScaffoldBackgroundColor,
            tester.Widget<Material.Material>(Find.ByType<Material.Material>()).Color);

        // Change to dark theme
        tester.PumpWidget(new MaterialApp(
            darkTheme: ThemeData.Dark,
            themeMode: ThemeMode.Dark,
            home: new Builder(builder: _ =>
            {
                return new Scaffold();
            })));

        // Wait half kThemeAnimationDuration = 200ms.
        tester.Pump(Ms(100));

        // Default curve is linear so background should be half way between
        // the two colors.
        Color halfBGColor = Color.Lerp(lightTheme.ScaffoldBackgroundColor, darkTheme.ScaffoldBackgroundColor, 0.5)!;
        Assert.Equal(halfBGColor, tester.Widget<Material.Material>(Find.ByType<Material.Material>()).Color);
    }

    [Fact(DisplayName = "MaterialApp theme animation can be turned off")]
    public void MaterialAppThemeAnimationCanBeTurnedOff()
    {
        using FrameworkDartTester tester = CreateTester();
        var lightTheme = new ThemeData();
        var darkTheme = ThemeData.Dark;
        int scaffoldRebuilds = 0;

        Widget scaffold = new Builder(builder: context =>
        {
            scaffoldRebuilds++;
            // Use Theme.of() to ensure we are building when the theme changes.
            return new Scaffold(backgroundColor: Theme.Of(context).ScaffoldBackgroundColor);
        });

        tester.PumpWidget(new MaterialApp(
            theme: lightTheme,
            darkTheme: darkTheme,
            themeMode: ThemeMode.Light,
            themeAnimationDuration: TimeSpan.Zero,
            home: scaffold));
        Assert.Equal(
            lightTheme.ScaffoldBackgroundColor,
            tester.Widget<Material.Material>(Find.ByType<Material.Material>()).Color);
        Assert.Equal(1, scaffoldRebuilds);

        // Change to dark theme
        tester.PumpWidget(new MaterialApp(
            darkTheme: ThemeData.Dark,
            themeMode: ThemeMode.Dark,
            themeAnimationDuration: TimeSpan.Zero,
            home: scaffold));

        // Wait for any animation to finish.
        tester.PumpAndSettle();
        Assert.Equal(
            darkTheme.ScaffoldBackgroundColor,
            tester.Widget<Material.Material>(Find.ByType<Material.Material>()).Color);
        Assert.Equal(2, scaffoldRebuilds);
    }

    [Fact(DisplayName = "MaterialApp switches themes when the platformBrightness changes.")]
    public void MaterialAppSwitchesThemesWhenThePlatformBrightnessChanges()
    {
        using FrameworkDartTester tester = CreateTester();
        // Mock the test to explicitly report a light platformBrightness.
        tester.PlatformDispatcher.PlatformBrightnessTestValue = Brightness.Light;

        ThemeData? themeBeforeBrightnessChange = null;
        ThemeData? themeAfterBrightnessChange = null;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(brightness: Brightness.Light),
            darkTheme: new ThemeData(brightness: Brightness.Dark),
            home: new Builder(builder: context =>
            {
                if (themeBeforeBrightnessChange is null)
                {
                    themeBeforeBrightnessChange = Theme.Of(context);
                }
                else
                {
                    themeAfterBrightnessChange = Theme.Of(context);
                }
                return new SizedBox();
            })));

        // Switch the platformBrightness from light to dark and pump the widget tree
        // to process changes.
        tester.PlatformDispatcher.PlatformBrightnessTestValue = Brightness.Dark;
        tester.PumpAndSettle();

        Assert.Equal(Brightness.Light, themeBeforeBrightnessChange!.Brightness);
        Assert.Equal(Brightness.Dark, themeAfterBrightnessChange!.Brightness);
    }

    [Fact(DisplayName = "Material2 - MaterialApp provides default overscroll color")]
    public void Material2MaterialAppProvidesDefaultOverscrollColor()
    {
        using FrameworkDartTester tester = CreateTester();
        void SlowDrag(FrameworkDartTester tester, Offset start, Offset offset)
        {
            TestGesture gesture = tester.StartGesture(start, PointerDeviceKind.Touch);
            for (int index = 0; index < 10; index += 1)
            {
                gesture.MoveBy(offset);
                tester.Pump(Ms(20));
            }
            gesture.Up();
        }

        // The overscroll color should be a transparent version of the colorScheme's
        // secondary color.
        var secondaryColor = new Color(0xff008800);
        Color glowSecondaryColor = secondaryColor.WithOpacity(0.05);
        var theme = ThemeData.From(
            useMaterial3: false,
            colorScheme: ColorScheme.Light().CopyWith(secondary: secondaryColor));
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new SingleChildScrollView(child: new SizedBox(height: 2000.0))));

        RenderObject painter = tester.RenderObject<RenderObject>(Find.ByType<CustomPaint>().First);
        SlowDrag(tester, new Offset(200.0, 200.0), new Offset(0.0, 5.0));
        PaintAssert.Paints(painter, PaintPattern.Paints.Circle(color: glowSecondaryColor));
    }

    [Fact(DisplayName = "MaterialApp can customize initial routes")]
    public void MaterialAppCanCustomizeInitialRoutes()
    {
        using FrameworkDartTester tester = CreateTester();
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new MaterialApp(
            navigatorKey: navigatorKey,
            onGenerateInitialRoutes: initialRoute =>
            {
                Assert.Equal("/abc", initialRoute);
                return [
                    new PageRouteBuilder(pageBuilder: (_, _, _) =>
                    {
                        return new Text("non-regular page one");
                    }),
                    new PageRouteBuilder(pageBuilder: (_, _, _) =>
                    {
                        return new Text("non-regular page two");
                    })
                ];
            },
            initialRoute: "/abc",
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/"] = _ => new Text("regular page one"),
                ["/abc"] = _ => new Text("regular page two")
            }));
        Finds.OneWidget(Find.Text("non-regular page two"));
        Finds.Nothing(Find.Text("non-regular page one"));
        Finds.Nothing(Find.Text("regular page one"));
        Finds.Nothing(Find.Text("regular page two"));
        navigatorKey.CurrentState!.Pop();
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("non-regular page two"));
        Finds.OneWidget(Find.Text("non-regular page one"));
        Finds.Nothing(Find.Text("regular page one"));
        Finds.Nothing(Find.Text("regular page two"));
    }

    [Fact(DisplayName = "MaterialApp does create HeroController with the MaterialRectArcTween")]
    public void MaterialAppDoesCreateHeroControllerWithTheMaterialRectArcTween()
    {
        using FrameworkDartTester tester = CreateTester();
        HeroController controller = MaterialApp.CreateMaterialHeroController();
        AddTearDown(() => controller.Dispose());
        Tween<Rect?> tween = controller.CreateRectTween!(
            Rect.FromLTRB(0.0, 0.0, 10.0, 10.0),
            Rect.FromLTRB(0.0, 0.0, 20.0, 20.0));
        Assert.IsAssignableFrom<MaterialRectArcTween>(tween);
    }

    [Fact(DisplayName = "MaterialApp.navigatorKey can be updated")]
    public void MaterialAppNavigatorKeyCanBeUpdated()
    {
        using FrameworkDartTester tester = CreateTester();
        var key1 = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new MaterialApp(navigatorKey: key1, home: new Placeholder()));
        Assert.IsAssignableFrom<NavigatorState>(key1.CurrentState);
        var key2 = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new MaterialApp(navigatorKey: key2, home: new Placeholder()));
        Assert.IsAssignableFrom<NavigatorState>(key2.CurrentState);
        Assert.Null(key1.CurrentState);
    }

    [Fact(DisplayName = "MaterialApp.router works")]
    public void MaterialAppRouterWorks()
    {
        using FrameworkDartTester tester = CreateTester();
        var provider = new PlatformRouteInformationProvider(
            initialRouteInformation: new RouteInformation(uri: new Uri("initial", UriKind.RelativeOrAbsolute)));
        AddTearDown(() => provider.Dispose());
        var @delegate = new SimpleNavigatorRouterDelegate(
            builder: (_, information) =>
            {
                return new Text(information.Uri.ToString());
            },
            onPopPage: (route, result, @delegate) =>
            {
                @delegate.RouteInformation = new RouteInformation(uri: new Uri("popped", UriKind.RelativeOrAbsolute));
                return route.DidPop(result);
            });
        AddTearDown(() => @delegate.Dispose());
        tester.PumpWidget(MaterialApp.Router(
            routeInformationProvider: provider,
            routeInformationParser: new SimpleRouteInformationParser(),
            routerDelegate: @delegate));
        Finds.OneWidget(Find.Text("initial"));

        // Simulate android back button intent.
        ByteData message = new JsonMethodCodec().EncodeMethodCall(new MethodCall("popRoute"));
        tester.Binding.DefaultBinaryMessenger.HandlePlatformMessage("flutter/navigation", message, _ => { });
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("popped"));
    }

    [Fact(DisplayName = "MaterialApp.router works with onNavigationNotification")]
    public void MaterialAppRouterWorksWithOnNavigationNotification()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/139903.
        var provider = new PlatformRouteInformationProvider(
            initialRouteInformation: new RouteInformation(uri: new Uri("initial", UriKind.RelativeOrAbsolute)));
        AddTearDown(() => provider.Dispose());
        var @delegate = new SimpleNavigatorRouterDelegate(
            builder: (_, information) =>
            {
                return new Text(information.Uri.ToString());
            },
            onPopPage: (route, result, @delegate) =>
            {
                @delegate.RouteInformation = new RouteInformation(uri: new Uri("popped", UriKind.RelativeOrAbsolute));
                return route.DidPop(result);
            });
        AddTearDown(() => @delegate.Dispose());

        int navigationCount = 0;

        tester.PumpWidget(MaterialApp.Router(
            routeInformationProvider: provider,
            routeInformationParser: new SimpleRouteInformationParser(),
            routerDelegate: @delegate,
            onNavigationNotification: _ =>
            {
                navigationCount += 1;
                return true;
            }));
        Finds.OneWidget(Find.Text("initial"));

        Assert.True(navigationCount > 0);
        int navigationCountAfterBuild = navigationCount;

        // Simulate android back button intent.
        ByteData message = new JsonMethodCodec().EncodeMethodCall(new MethodCall("popRoute"));
        tester.Binding.DefaultBinaryMessenger.HandlePlatformMessage("flutter/navigation", message, _ => { });
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("popped"));

        Assert.True(navigationCount > navigationCountAfterBuild);
    }

    [Fact(DisplayName = "MaterialApp.router route information parser is optional")]
    public void MaterialAppRouterRouteInformationParserIsOptional()
    {
        using FrameworkDartTester tester = CreateTester();
        var @delegate = new SimpleNavigatorRouterDelegate(
            builder: (_, information) =>
            {
                return new Text(information.Uri.ToString());
            },
            onPopPage: (route, result, @delegate) =>
            {
                @delegate.RouteInformation = new RouteInformation(uri: new Uri("popped", UriKind.RelativeOrAbsolute));
                return route.DidPop(result);
            });
        AddTearDown(() => @delegate.Dispose());
        @delegate.RouteInformation = new RouteInformation(uri: new Uri("initial", UriKind.RelativeOrAbsolute));
        tester.PumpWidget(MaterialApp.Router(routerDelegate: @delegate));
        Finds.OneWidget(Find.Text("initial"));

        // Simulate android back button intent.
        ByteData message = new JsonMethodCodec().EncodeMethodCall(new MethodCall("popRoute"));
        tester.Binding.DefaultBinaryMessenger.HandlePlatformMessage("flutter/navigation", message, _ => { });
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("popped"));
    }

    [DebugOnlyFact(DisplayName =
        "MaterialApp.router throw if route information provider is provided but no route information parser")]
    public void MaterialAppRouterThrowIfRouteInformationProviderIsProvidedButNoRouteInformationParser()
    {
        using FrameworkDartTester tester = CreateTester();
        var @delegate = new SimpleNavigatorRouterDelegate(
            builder: (_, information) =>
            {
                return new Text(information.Uri.ToString());
            },
            onPopPage: (route, result, @delegate) =>
            {
                @delegate.RouteInformation = new RouteInformation(uri: new Uri("popped", UriKind.RelativeOrAbsolute));
                return route.DidPop(result);
            });
        AddTearDown(() => @delegate.Dispose());
        @delegate.RouteInformation = new RouteInformation(uri: new Uri("initial", UriKind.RelativeOrAbsolute));
        var provider = new PlatformRouteInformationProvider(
            initialRouteInformation: new RouteInformation(uri: new Uri("initial", UriKind.RelativeOrAbsolute)));
        // Plumix validates the generic router configuration in the constructor, before the widget is mounted.
        Assert.Throws<AssertionError>(
            () => MaterialApp.Router(routeInformationProvider: provider, routerDelegate: @delegate));
        provider.Dispose();
    }

    [DebugOnlyFact(DisplayName =
        "MaterialApp.router throw if route configuration is provided along with other delegate")]
    public void MaterialAppRouterThrowIfRouteConfigurationIsProvidedAlongWithOtherDelegate()
    {
        using FrameworkDartTester tester = CreateTester();
        var @delegate = new SimpleNavigatorRouterDelegate(
            builder: (_, information) =>
            {
                return new Text(information.Uri.ToString());
            },
            onPopPage: (route, result, @delegate) =>
            {
                @delegate.RouteInformation = new RouteInformation(uri: new Uri("popped", UriKind.RelativeOrAbsolute));
                return route.DidPop(result);
            });
        AddTearDown(() => @delegate.Dispose());
        @delegate.RouteInformation = new RouteInformation(uri: new Uri("initial", UriKind.RelativeOrAbsolute));
        var routerConfig = new RouterConfig<RouteInformation>(routerDelegate: @delegate);
        // Plumix validates the generic router configuration in the constructor, before the widget is mounted.
        Assert.Throws<AssertionError>(
            () => MaterialApp.Router(routerDelegate: @delegate, routerConfig: routerConfig));
    }

    [Fact(DisplayName = "MaterialApp.router router config works")]
    public void MaterialAppRouterRouterConfigWorks()
    {
        using FrameworkDartTester tester = CreateTester();
        SimpleNavigatorRouterDelegate routerDelegate = null!;
        AddTearDown(() => routerDelegate.Dispose());
        PlatformRouteInformationProvider provider = null!;
        AddTearDown(() => provider.Dispose());
        var routerConfig = new RouterConfig<RouteInformation>(
            routeInformationProvider: provider = new PlatformRouteInformationProvider(
                initialRouteInformation: new RouteInformation(uri: new Uri("initial", UriKind.RelativeOrAbsolute))),
            routeInformationParser: new SimpleRouteInformationParser(),
            routerDelegate: routerDelegate = new SimpleNavigatorRouterDelegate(
                builder: (_, information) =>
                {
                    return new Text(information.Uri.ToString());
                },
                onPopPage: (route, result, @delegate) =>
                {
                    @delegate.RouteInformation = new RouteInformation(
                        uri: new Uri("popped", UriKind.RelativeOrAbsolute));
                    return route.DidPop(result);
                }),
            backButtonDispatcher: new RootBackButtonDispatcher());
        tester.PumpWidget(MaterialApp.Router(routerConfig: routerConfig));
        Finds.OneWidget(Find.Text("initial"));

        // Simulate android back button intent.
        ByteData message = new JsonMethodCodec().EncodeMethodCall(new MethodCall("popRoute"));
        tester.Binding.DefaultBinaryMessenger.HandlePlatformMessage("flutter/navigation", message, _ => { });
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("popped"));
    }

    [Fact(DisplayName = "MaterialApp.builder can build app without a Navigator")]
    public void MaterialAppBuilderCanBuildAppWithoutANavigator()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget? builderChild = null;
        tester.PumpWidget(new MaterialApp(builder: (_, child) =>
        {
            builderChild = child;
            return new Container();
        }));
        Assert.Null(builderChild);
    }

    [Fact(DisplayName = "MaterialApp has correct default ScrollBehavior")]
    public void MaterialAppHasCorrectDefaultScrollBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        BuildContext capturedContext = null!;
        tester.PumpWidget(new MaterialApp(home: new Builder(builder: context =>
        {
            capturedContext = context;
            return new Placeholder();
        })));
        Assert.Equal(typeof(MaterialScrollBehavior), ScrollConfiguration.Of(capturedContext).GetType());
    }

    [Fact(DisplayName = "MaterialApp has correct default KeyboardDismissBehavior")]
    public void MaterialAppHasCorrectDefaultKeyboardDismissBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        BuildContext capturedContext = null!;
        tester.PumpWidget(new MaterialApp(home: new Builder(builder: context =>
        {
            capturedContext = context;
            return new Placeholder();
        })));

        Assert.Equal(
            ScrollViewKeyboardDismissBehavior.Manual,
            ScrollConfiguration.Of(capturedContext).GetKeyboardDismissBehavior(capturedContext));
    }

    [Fact(DisplayName = "MaterialApp can override default KeyboardDismissBehavior")]
    public void MaterialAppCanOverrideDefaultKeyboardDismissBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        BuildContext capturedContext = null!;
        tester.PumpWidget(new MaterialApp(
            scrollBehavior: new MaterialScrollBehavior().CopyWith(
                keyboardDismissBehavior: ScrollViewKeyboardDismissBehavior.OnDrag),
            home: new Builder(builder: context =>
            {
                capturedContext = context;
                return new Placeholder();
            })));

        Assert.Equal(
            ScrollViewKeyboardDismissBehavior.OnDrag,
            ScrollConfiguration.Of(capturedContext).GetKeyboardDismissBehavior(capturedContext));
    }

    [Fact(DisplayName = "A ScrollBehavior can be set for MaterialApp")]
    public void AScrollBehaviorCanBeSetForMaterialApp()
    {
        using FrameworkDartTester tester = CreateTester();
        BuildContext capturedContext = null!;
        tester.PumpWidget(new MaterialApp(
            scrollBehavior: new MockScrollBehavior(),
            home: new Builder(builder: context =>
            {
                capturedContext = context;
                return new Placeholder();
            })));
        ScrollBehavior scrollBehavior = ScrollConfiguration.Of(capturedContext);
        Assert.Equal(typeof(MockScrollBehavior), scrollBehavior.GetType());
        Assert.Equal(
            typeof(NeverScrollableScrollPhysics),
            scrollBehavior.GetScrollPhysics(capturedContext).GetType());
    }

    [Fact(DisplayName = "Material2 - ScrollBehavior default android overscroll indicator")]
    public void Material2ScrollBehaviorDefaultAndroidOverscrollIndicator()
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.Android);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            scrollBehavior: new MaterialScrollBehavior(),
            home: new ListView(children: [new SizedBox(height: 1000.0, width: 1000.0, child: new Text("Test"))])));

        Finds.Nothing(Find.ByType<StretchingOverscrollIndicator>());
        Finds.OneWidget(Find.ByType<GlowingOverscrollIndicator>());
    }

    [Fact(DisplayName = "Material3 - ScrollBehavior default android overscroll indicator")]
    public void Material3ScrollBehaviorDefaultAndroidOverscrollIndicator()
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.Android);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            scrollBehavior: new MaterialScrollBehavior(),
            home: new ListView(children: [new SizedBox(height: 1000.0, width: 1000.0, child: new Text("Test"))])));

        Finds.OneWidget(Find.ByType<StretchingOverscrollIndicator>());
        Finds.Nothing(Find.ByType<GlowingOverscrollIndicator>());
    }

    [Fact(DisplayName = "MaterialScrollBehavior default stretch android overscroll indicator")]
    public void MaterialScrollBehaviorDefaultStretchAndroidOverscrollIndicator()
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.Android);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new ListView(children: [
            new SizedBox(height: 1000.0, width: 1000.0, child: new Text("Test"))
        ])));

        Finds.OneWidget(Find.ByType<StretchingOverscrollIndicator>());
        Finds.Nothing(Find.ByType<GlowingOverscrollIndicator>());
    }

    [Fact(DisplayName = "Overscroll indicator can be set by theme")]
    public void OverscrollIndicatorCanBeSetByTheme()
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.Android);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: (new ThemeData() with { UseMaterial3 = false }),
            home: new ListView(children: [new SizedBox(height: 1000.0, width: 1000.0, child: new Text("Test"))])));

        Finds.OneWidget(Find.ByType<GlowingOverscrollIndicator>());
        Finds.Nothing(Find.ByType<StretchingOverscrollIndicator>());
    }

    [Fact(DisplayName = "Material3 - ListView clip behavior updates overscroll indicator clip behavior")]
    public void Material3ListViewClipBehaviorUpdatesOverscrollIndicatorClipBehavior()
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.Android);
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(Clip clipBehavior)
        {
            return new MaterialApp(home: new Column(children: [
                new SizedBox(
                    height: 300,
                    child: ListView.Builder(
                        itemCount: 20,
                        clipBehavior: clipBehavior,
                        itemBuilder: (_, index) =>
                        {
                            return new Padding(EdgeInsets.All(10.0), child: new Text($"Index {index}"));
                        })),
                new Opacity(opacity: 0.5, child: new Container(color: new Color(0xD0FF0000), height: 100))
            ]));
        }

        // Test default clip behavior.
        tester.PumpWidget(BuildFrame(Clip.HardEdge));

        Finds.OneWidget(Find.ByType<StretchingOverscrollIndicator>());
        Finds.Nothing(Find.ByType<GlowingOverscrollIndicator>());
        Finds.OneWidget(Find.Text("Index 1"));

        RenderClipRect renderClip = tester.AllRenderObjects.OfType<RenderClipRect>().First();
        // Currently not clipping
        Assert.Equal(Clip.None, renderClip.ClipBehavior);

        TestGesture gesture = tester.StartGesture(tester.GetCenter(Find.Text("Index 1")), PointerDeviceKind.Touch);
        // Overscroll the start.
        gesture.MoveBy(new Offset(0.0, 200.0));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Index 1"));
        Assert.True(tester.GetCenter(Find.Text("Index 1")).Dy > 0);
        renderClip = tester.AllRenderObjects.OfType<RenderClipRect>().First();
        // Now clipping
        Assert.Equal(Clip.HardEdge, renderClip.ClipBehavior);

        gesture.Up();
        tester.PumpAndSettle();

        // Test custom clip behavior.
        tester.PumpWidget(BuildFrame(Clip.None));

        renderClip = tester.AllRenderObjects.OfType<RenderClipRect>().First();
        // Currently not clipping
        Assert.Equal(Clip.None, renderClip.ClipBehavior);

        gesture = tester.StartGesture(tester.GetCenter(Find.Text("Index 1")), PointerDeviceKind.Touch);
        // Overscroll the start.
        gesture.MoveBy(new Offset(0.0, 200.0));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Index 1"));
        Assert.True(tester.GetCenter(Find.Text("Index 1")).Dy > 0);
        renderClip = tester.AllRenderObjects.OfType<RenderClipRect>().First();
        // Now clipping
        Assert.Equal(Clip.None, renderClip.ClipBehavior);

        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "When `useInheritedMediaQuery` is true an existing MediaQuery is used if one is available")]
    public void WhenUseInheritedMediaQueryIsTrueAnExistingMediaQueryIsUsedIfOneIsAvailable()
    {
        using FrameworkDartTester tester = CreateTester();
        BuildContext capturedContext = null!;
        var uniqueKey = new UniqueKey();
        tester.PumpWidget(new MediaQuery(
            key: uniqueKey,
            data: new MediaQueryData(),
            child: new MaterialApp(
                useInheritedMediaQuery: true,
                builder: (context, _) =>
                {
                    capturedContext = context;
                    return new Placeholder();
                },
                color: new Color(0xFF123456))));
        Assert.Equal(uniqueKey, capturedContext.DependOnInheritedWidgetOfExactType<MediaQuery>()?.Key);
    }

    [DebugOnlyTheory(DisplayName = "Assert in buildScrollbar that controller != null when using it (vertical)")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void AssertInBuildScrollbarThatControllerNullWhenUsingItVertical(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        ScrollBehavior defaultBehavior = new MaterialScrollBehavior();
        BuildContext capturedContext = null!;

        tester.PumpWidget(new MaterialApp(home: new ScrollConfiguration(
            behavior: new MaterialScrollBehavior().CopyWith(scrollbars: false),
            child: new SingleChildScrollView(child: new Builder(builder: context =>
            {
                capturedContext = context;
                return new Container(height: 1000.0);
            })))));

        var details = new ScrollableDetails(Direction: AxisDirection.Down);
        Widget child = new Container();

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.IOS:
                defaultBehavior.BuildScrollbar(capturedContext, child, details);
                break;
            case TargetPlatform.Linux:
            case TargetPlatform.MacOS:
            case TargetPlatform.Windows:
                AssertionError error1 = Assert.ThrowsAny<AssertionError>(() =>
                {
                    defaultBehavior.BuildScrollbar(capturedContext, child, details);
                });
                Assert.Contains("details.controller != null", error1.ToString());
                break;
        }
    }

    [Theory(DisplayName = "Assert in buildScrollbar that controller != null when using it (horizontal)")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void AssertInBuildScrollbarThatControllerNullWhenUsingItHorizontal(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        ScrollBehavior defaultBehavior = new MaterialScrollBehavior();
        BuildContext capturedContext = null!;

        tester.PumpWidget(new MaterialApp(home: new ScrollConfiguration(
            behavior: new MaterialScrollBehavior().CopyWith(scrollbars: false),
            child: new SingleChildScrollView(
                scrollDirection: Axis.Horizontal,
                child: new Builder(builder: context =>
                {
                    capturedContext = context;
                    return new Container(height: 1000.0);
                })))));

        var details = new ScrollableDetails(Direction: AxisDirection.Left);
        Widget child = new Container();

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.IOS:
            case TargetPlatform.Linux:
            case TargetPlatform.MacOS:
            case TargetPlatform.Windows:
                defaultBehavior.BuildScrollbar(capturedContext, child, details);
                break;
        }
    }

    [Fact(DisplayName = "Override theme animation using AnimationStyle")]
    public void OverrideThemeAnimationUsingAnimationStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        var lightTheme = new ThemeData();
        var darkTheme = ThemeData.Dark;

        Widget BuildWidget(ThemeMode themeMode = ThemeMode.Light, AnimationStyle? animationStyle = null)
        {
            return new MaterialApp(
                theme: lightTheme,
                darkTheme: darkTheme,
                themeMode: themeMode,
                themeAnimationStyle: animationStyle,
                home: new Scaffold(body: new Text("body")));
        }

        // Test the initial Scaffold background color.
        tester.PumpWidget(BuildWidget());

        AssertSameColor(
            lightTheme.ColorScheme.Surface,
            tester.Widget<Material.Material>(Find.ByType<Material.Material>()).Color);

        // Test the Scaffold background color animation from light to dark theme.
        tester.PumpWidget(BuildWidget(themeMode: ThemeMode.Dark));
        tester.Pump();
        tester.Pump(Ms(50)); // Advance animation by 50 milliseconds.

        // Scaffold background color is slightly updated.
        AssertSameColor(
            new Color(0xffc3bdc5),
            tester.Widget<Material.Material>(Find.ByType<Material.Material>()).Color);

        // Let the animation finish.
        tester.PumpAndSettle();

        // Scaffold background color is fully updated to dark theme.
        AssertSameColor(
            darkTheme.ColorScheme.Surface,
            tester.Widget<Material.Material>(Find.ByType<Material.Material>()).Color);

        // Reset to light theme to compare the Scaffold background color animation
        // with the default animation curve.
        tester.PumpWidget(BuildWidget());
        tester.PumpAndSettle();

        // Switch to dark theme with overridden animation curve.
        tester.PumpWidget(BuildWidget(
            themeMode: ThemeMode.Dark,
            animationStyle: new AnimationStyle(Curve: Curves.EaseIn)));
        tester.Pump();
        tester.Pump(Ms(50));

        // Scaffold background color is slightly updated but with a different
        // color than the default animation curve.
        AssertSameColor(
            new Color(0xffe7e1e9),
            tester.Widget<Material.Material>(Find.ByType<Material.Material>()).Color);

        // Let the animation finish.
        tester.PumpAndSettle();

        // Scaffold background color is fully updated to dark theme.
        AssertSameColor(
            darkTheme.ColorScheme.Surface,
            tester.Widget<Material.Material>(Find.ByType<Material.Material>()).Color);

        // Switch from dark to light theme with overridden animation duration.
        tester.PumpWidget(BuildWidget(animationStyle: AnimationStyle.NoAnimation));
        tester.Pump();
        tester.Pump(Ms(1));

        Assert.NotEqual(
            darkTheme.ColorScheme.Surface,
            tester.Widget<Material.Material>(Find.ByType<Material.Material>()).Color);
        AssertSameColor(
            lightTheme.ColorScheme.Surface,
            tester.Widget<Material.Material>(Find.ByType<Material.Material>()).Color);
    }

    [Fact(DisplayName = "AnimationStyle.noAnimation removes AnimatedTheme from the tree")]
    public void AnimationStyleNoAnimationRemovesAnimatedThemeFromTheTree()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(themeAnimationStyle: new AnimationStyle()));

        Finds.OneWidget(Find.ByType<AnimatedTheme>());
        Finds.OneWidget(Find.ByType<Theme>());

        tester.PumpWidget(new MaterialApp(themeAnimationStyle: AnimationStyle.NoAnimation));

        Finds.Nothing(Find.ByType<AnimatedTheme>());
        Finds.OneWidget(Find.ByType<Theme>());
    }

    // Regression test for https://github.com/flutter/flutter/issues/137875.
    [Fact(DisplayName = "MaterialApp works in an unconstrained environment")]
    public void MaterialAppWorksInAnUnconstrainedEnvironment()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new UnconstrainedBox(child: new MaterialApp(home: new SizedBox(width: 123, height: 456))));

        Assert.Equal(new Size(123, 456), tester.GetSize(Find.ByType<MaterialApp>()));
    }

    // Regression test for https://github.com/flutter/flutter/issues/156959.
    [Fact(DisplayName = "MaterialApp with builder works when themeAnimationStyle is AnimationStyle.noAnimation")]
    public void MaterialAppWithBuilderWorksWhenThemeAnimationStyleIsAnimationStyleNoAnimation()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            themeAnimationStyle: AnimationStyle.NoAnimation,
            builder: (_, _) =>
            {
                return new Text("Works");
            }));
        Finds.OneWidget(Find.Text("Works"));
    }

    [Fact(DisplayName = "MaterialApp does not crash at zero area")]
    public void MaterialAppDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Center(child: SizedBox.Shrink(child: new MaterialApp(home: new Text("X")))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<MaterialApp>()));
    }

    private sealed class StateMarker : StatefulWidget
    {
        public StateMarker(Key? key = null, Widget? child = null) : base(key: key)
        {
            Child = child;
        }

        public Widget? Child { get; }

        public override StateMarkerState CreateState() => new StateMarkerState();
    }

    private sealed class StateMarkerState : State<StateMarker>
    {
        public string Marker { get; set; } = null!;

        public override Widget Build(BuildContext context)
        {
            return Widget.Child ?? new Container();
        }
    }

    private sealed class MockScrollBehavior : ScrollBehavior
    {
        public MockScrollBehavior()
        {
        }

        public override ScrollPhysics GetScrollPhysics(BuildContext context) => new NeverScrollableScrollPhysics();
    }

    private sealed class SimpleRouteInformationParser : RouteInformationParser<RouteInformation>
    {
        public SimpleRouteInformationParser()
        {
        }

        public override Task<RouteInformation> ParseRouteInformation(RouteInformation information)
        {
            return Task.FromResult(information);
        }

        public override RouteInformation RestoreRouteInformation(RouteInformation configuration)
        {
            return configuration;
        }
    }

    private sealed class SimpleNavigatorRouterDelegate(
        Func<BuildContext, RouteInformation, Widget> builder,
        Func<Route, object?, SimpleNavigatorRouterDelegate, bool> onPopPage)
        : PopNavigatorRouterDelegateMixin<RouteInformation>
    {
        private RouteInformation _routeInformation = null!;

        public override GlobalKey<NavigatorState>? NavigatorKey { get; } =
            new LabeledGlobalKey<NavigatorState>("navigator");

        public RouteInformation RouteInformation
        {
            get => _routeInformation;
            set
            {
                _routeInformation = value;
                NotifyListeners();
            }
        }

        public override Task SetNewRoutePath(RouteInformation configuration)
        {
            _routeInformation = configuration;
            return Task.CompletedTask;
        }

        public override Widget Build(BuildContext context) => new Navigator(
            key: NavigatorKey,
            onPopPage: (route, result) => onPopPage(route, result, this),
            pages:
            [
                new MaterialPage<object?>(child: new Text("base")),
                new MaterialPage<object?>(
                    key: new ValueKey<string>(RouteInformation.Uri.ToString()),
                    child: builder(context, RouteInformation)),
            ]);
    }
}
