using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.SemanticsMatchers;
using Plumix.Cupertino;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/snack_bar_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class SnackBarUpstreamDartParityTests : UpstreamDartTestBase
{
    /// Start test for "SnackBar dismiss test".
    private static void TestSnackBarDismiss(
        FrameworkDartTester tester,
        Key tapTarget,
        double scaffoldWidth,
        Action<DismissDirection> onDismissDirectionChange,
        Action onDragGestureChange)
    {
        Dictionary<DismissDirection, List<Offset>> dragGestures = GetDragGesturesOfDismissDirections(scaffoldWidth);

        foreach (DismissDirection key in dragGestures.Keys)
        {
            onDismissDirectionChange(key);

            foreach (Offset dragGesture in dragGestures[key]!)
            {
                onDragGestureChange();

                Finds.Nothing(Find.Text("bar1"));
                Finds.Nothing(Find.Text("bar2"));
                tester.Tap(Find.ByKey(tapTarget)); // queue bar1
                tester.Tap(Find.ByKey(tapTarget)); // queue bar2
                Finds.Nothing(Find.Text("bar1"));
                Finds.Nothing(Find.Text("bar2"));
                tester.Pump(); // schedule animation for bar1
                Finds.OneWidget(Find.Text("bar1"));
                Finds.Nothing(Find.Text("bar2"));
                tester.Pump(); // begin animation
                Finds.OneWidget(Find.Text("bar1"));
                Finds.Nothing(Find.Text("bar2"));
                // 0.75s // animation last frame; two second timer starts here
                tester.Pump(TimeSpan.FromMilliseconds(750));
                tester.Drag(Find.Text("bar1"), dragGesture);
                tester.Pump(); // bar1 dismissed, bar2 begins animating
                Finds.Nothing(Find.Text("bar1"));
                Finds.OneWidget(Find.Text("bar2"));
                // 0.75s // animation last frame; two second timer starts here
                tester.Pump(TimeSpan.FromMilliseconds(750));
                tester.Drag(Find.Text("bar2"), dragGesture);
                tester.Pump(); // bar2 dismissed
                Finds.Nothing(Find.Text("bar1"));
                Finds.Nothing(Find.Text("bar2"));
            }
        }
    }

    /// Create drag gestures for DismissDirections.
    private static Dictionary<DismissDirection, List<Offset>> GetDragGesturesOfDismissDirections(
        double scaffoldWidth)
    {
        var dragGestures = new Dictionary<DismissDirection, List<Offset>>();

        foreach (DismissDirection val in Enum.GetValues<DismissDirection>())
        {
            switch (val)
            {
                case DismissDirection.Down:
                    dragGestures[val] = [new Offset(0.0, 50.0)]; // drag to bottom gesture
                    break;
                case DismissDirection.Up:
                    dragGestures[val] = [new Offset(0.0, -50.0)]; // drag to top gesture
                    break;
                case DismissDirection.Vertical:
                    dragGestures[val] = [new Offset(0.0, 50.0), new Offset(0.0, -50.0)];
                    break;
                case DismissDirection.StartToEnd:
                    dragGestures[val] = [new Offset(scaffoldWidth, 0.0)]; // drag to right gesture
                    break;
                case DismissDirection.EndToStart:
                    dragGestures[val] = [new Offset(-scaffoldWidth, 0.0)]; // drag to left gesture
                    break;
                case DismissDirection.Horizontal:
                    dragGestures[val] = [new Offset(scaffoldWidth, 0.0), new Offset(-scaffoldWidth, 0.0)];
                    break;
                case DismissDirection.None:
                    break;
            }
        }

        return dragGestures;
    }

    [Fact(DisplayName = "SnackBar control test")]
    public void SnackBarControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        const string helloSnackBar = "Hello SnackBar";
        var tapTarget = new ValueKey<string>("tap-target");
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        key: tapTarget,
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text(helloSnackBar),
                            duration: TimeSpan.FromSeconds(2))),
                        behavior: HitTestBehavior.Opaque,
                        child: new SizedBox(height: 100.0, width: 100.0))))));
        Finds.Nothing(Find.Text(helloSnackBar));
        tester.Tap(Find.ByKey(tapTarget));
        Finds.Nothing(Find.Text(helloSnackBar));
        tester.Pump(); // schedule animation
        Finds.OneWidget(Find.Text(helloSnackBar));
        tester.Pump(); // begin animation
        Finds.OneWidget(Find.Text(helloSnackBar));
        tester.Pump(TimeSpan.FromMilliseconds(750)); // 0.75s // animation last frame; two second timer starts here
        Finds.OneWidget(Find.Text(helloSnackBar));
        tester.Pump(TimeSpan.FromMilliseconds(750)); // 1.50s
        Finds.OneWidget(Find.Text(helloSnackBar));
        tester.Pump(TimeSpan.FromMilliseconds(750)); // 2.25s
        Finds.OneWidget(Find.Text(helloSnackBar));
        // 3.00s // timer triggers to dismiss snackbar, reverse animation is scheduled
        tester.Pump(TimeSpan.FromMilliseconds(750));
        tester.Pump(); // begin animation
        Finds.OneWidget(Find.Text(helloSnackBar)); // frame 0 of dismiss animation
        // 3.75s // last frame of animation, snackbar removed from build
        tester.Pump(TimeSpan.FromMilliseconds(750));
        Finds.Nothing(Find.Text(helloSnackBar));
    }

    [Fact(DisplayName = "SnackBar twice test")]
    public void SnackBarTwiceTest()
    {
        using FrameworkDartTester tester = CreateTester();
        int snackBarCount = 0;
        var tapTarget = new ValueKey<string>("tap-target");
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        key: tapTarget,
                        onTap: () =>
                        {
                            snackBarCount += 1;
                            ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                content: new Text($"bar{snackBarCount}"),
                                duration: TimeSpan.FromSeconds(2)));
                        },
                        behavior: HitTestBehavior.Opaque,
                        child: new SizedBox(height: 100.0, width: 100.0))))));
        Finds.Nothing(Find.Text("bar1"));
        Finds.Nothing(Find.Text("bar2"));
        tester.Tap(Find.ByKey(tapTarget)); // queue bar1
        tester.Tap(Find.ByKey(tapTarget)); // queue bar2
        Finds.Nothing(Find.Text("bar1"));
        Finds.Nothing(Find.Text("bar2"));
        tester.Pump(); // schedule animation for bar1
        Finds.OneWidget(Find.Text("bar1"));
        Finds.Nothing(Find.Text("bar2"));
        tester.Pump(); // begin animation
        Finds.OneWidget(Find.Text("bar1"));
        Finds.Nothing(Find.Text("bar2"));
        tester.Pump(TimeSpan.FromMilliseconds(750)); // 0.75s // animation last frame; two second timer starts here
        Finds.OneWidget(Find.Text("bar1"));
        Finds.Nothing(Find.Text("bar2"));
        tester.Pump(TimeSpan.FromMilliseconds(750)); // 1.50s
        Finds.OneWidget(Find.Text("bar1"));
        Finds.Nothing(Find.Text("bar2"));
        tester.Pump(TimeSpan.FromMilliseconds(750)); // 2.25s
        Finds.OneWidget(Find.Text("bar1"));
        Finds.Nothing(Find.Text("bar2"));
        // 3.00s // timer triggers to dismiss snackbar, reverse animation is scheduled
        tester.Pump(TimeSpan.FromMilliseconds(750));
        tester.Pump(); // begin animation
        Finds.OneWidget(Find.Text("bar1"));
        Finds.Nothing(Find.Text("bar2"));
        // 3.75s // last frame of animation, snackbar removed from build, new snack bar put in its place
        tester.Pump(TimeSpan.FromMilliseconds(750));
        Finds.Nothing(Find.Text("bar1"));
        Finds.OneWidget(Find.Text("bar2"));
        tester.Pump(); // begin animation
        Finds.Nothing(Find.Text("bar1"));
        Finds.OneWidget(Find.Text("bar2"));
        tester.Pump(TimeSpan.FromMilliseconds(750)); // 4.50s // animation last frame; two second timer starts here
        Finds.Nothing(Find.Text("bar1"));
        Finds.OneWidget(Find.Text("bar2"));
        tester.Pump(TimeSpan.FromMilliseconds(750)); // 5.25s
        Finds.Nothing(Find.Text("bar1"));
        Finds.OneWidget(Find.Text("bar2"));
        tester.Pump(TimeSpan.FromMilliseconds(750)); // 6.00s
        Finds.Nothing(Find.Text("bar1"));
        Finds.OneWidget(Find.Text("bar2"));
        // 6.75s // timer triggers to dismiss snackbar, reverse animation is scheduled
        tester.Pump(TimeSpan.FromMilliseconds(750));
        tester.Pump(); // begin animation
        Finds.Nothing(Find.Text("bar1"));
        Finds.OneWidget(Find.Text("bar2"));
        // 7.50s // last frame of animation, snackbar removed from build, new snack bar put in its place
        tester.Pump(TimeSpan.FromMilliseconds(750));
        Finds.Nothing(Find.Text("bar1"));
        Finds.Nothing(Find.Text("bar2"));
    }

    [Fact(DisplayName = "SnackBar cancel test")]
    public void SnackBarCancelTest()
    {
        using FrameworkDartTester tester = CreateTester();
        int snackBarCount = 0;
        var tapTarget = new ValueKey<string>("tap-target");
        int time = default;
        ScaffoldFeatureController<SnackBar, SnackBarClosedReason> lastController = null!;
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        key: tapTarget,
                        onTap: () =>
                        {
                            snackBarCount += 1;
                            lastController = ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                content: new Text($"bar{snackBarCount}"),
                                duration: TimeSpan.FromSeconds(time)));
                        },
                        behavior: HitTestBehavior.Opaque,
                        child: new SizedBox(height: 100.0, width: 100.0))))));
        Finds.Nothing(Find.Text("bar1"));
        Finds.Nothing(Find.Text("bar2"));
        time = 1000;
        tester.Tap(Find.ByKey(tapTarget)); // queue bar1
        var firstController = lastController;
        time = 2;
        tester.Tap(Find.ByKey(tapTarget)); // queue bar2
        Finds.Nothing(Find.Text("bar1"));
        Finds.Nothing(Find.Text("bar2"));
        tester.Pump(); // schedule animation for bar1
        Finds.OneWidget(Find.Text("bar1"));
        Finds.Nothing(Find.Text("bar2"));
        tester.Pump(); // begin animation
        Finds.OneWidget(Find.Text("bar1"));
        Finds.Nothing(Find.Text("bar2"));
        tester.Pump(TimeSpan.FromMilliseconds(750)); // 0.75s // animation last frame; two second timer starts here
        Finds.OneWidget(Find.Text("bar1"));
        Finds.Nothing(Find.Text("bar2"));
        tester.Pump(TimeSpan.FromMilliseconds(750)); // 1.50s
        Finds.OneWidget(Find.Text("bar1"));
        Finds.Nothing(Find.Text("bar2"));
        tester.Pump(TimeSpan.FromMilliseconds(750)); // 2.25s
        Finds.OneWidget(Find.Text("bar1"));
        Finds.Nothing(Find.Text("bar2"));
        tester.Pump(TimeSpan.FromMilliseconds(10000)); // 12.25s
        Finds.OneWidget(Find.Text("bar1"));
        Finds.Nothing(Find.Text("bar2"));

        firstController.Close(); // snackbar is manually dismissed

        tester.Pump(TimeSpan.FromMilliseconds(750)); // 13.00s // reverse animation is scheduled
        tester.Pump(); // begin animation
        Finds.OneWidget(Find.Text("bar1"));
        Finds.Nothing(Find.Text("bar2"));
        // 13.75s // last frame of animation, snackbar removed from build, new snack bar put in its place
        tester.Pump(TimeSpan.FromMilliseconds(750));
        Finds.Nothing(Find.Text("bar1"));
        Finds.OneWidget(Find.Text("bar2"));
        tester.Pump(); // begin animation
        Finds.Nothing(Find.Text("bar1"));
        Finds.OneWidget(Find.Text("bar2"));
        tester.Pump(TimeSpan.FromMilliseconds(750)); // 14.50s // animation last frame; two second timer starts here
        Finds.Nothing(Find.Text("bar1"));
        Finds.OneWidget(Find.Text("bar2"));
        tester.Pump(TimeSpan.FromMilliseconds(750)); // 15.25s
        Finds.Nothing(Find.Text("bar1"));
        Finds.OneWidget(Find.Text("bar2"));
        tester.Pump(TimeSpan.FromMilliseconds(750)); // 16.00s
        Finds.Nothing(Find.Text("bar1"));
        Finds.OneWidget(Find.Text("bar2"));
        // 16.75s // timer triggers to dismiss snackbar, reverse animation is scheduled
        tester.Pump(TimeSpan.FromMilliseconds(750));
        tester.Pump(); // begin animation
        Finds.Nothing(Find.Text("bar1"));
        Finds.OneWidget(Find.Text("bar2"));
        // 17.50s // last frame of animation, snackbar removed from build, new snack bar put in its place
        tester.Pump(TimeSpan.FromMilliseconds(750));
        Finds.Nothing(Find.Text("bar1"));
        Finds.Nothing(Find.Text("bar2"));
    }

    [Fact(DisplayName = "SnackBar dismiss test")]
    public void SnackBarDismissTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var tapTarget = new ValueKey<string>("tap-target");
        DismissDirection dismissDirection = default;
        double width = default;
        int snackBarCount = 0;

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Builder(builder: context =>
                {
                    width = MediaQuery.SizeOf(context).Width;

                    return new GestureDetector(
                        key: tapTarget,
                        onTap: () =>
                        {
                            snackBarCount += 1;
                            ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                content: new Text($"bar{snackBarCount}"),
                                duration: TimeSpan.FromSeconds(2),
                                dismissDirection: dismissDirection));
                        },
                        behavior: HitTestBehavior.Opaque,
                        child: new SizedBox(height: 100.0, width: 100.0));
                }))));

        TestSnackBarDismiss(
            tester: tester,
            tapTarget: tapTarget,
            scaffoldWidth: width,
            onDismissDirectionChange: dir => dismissDirection = dir,
            onDragGestureChange: () => snackBarCount = 0);
    }

    [Fact(DisplayName = "SnackBar dismissDirection can be customised from SnackBarThemeData")]
    public void SnackBarDismissDirectionCanBeCustomisedFromSnackBarThemeData()
    {
        using FrameworkDartTester tester = CreateTester();
        var tapTarget = new ValueKey<string>("tap-target");
        double width = default;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                snackBarTheme: new SnackBarThemeData(dismissDirection: DismissDirection.StartToEnd)),
            home: new Scaffold(
                body: new Builder(builder: context =>
                {
                    width = MediaQuery.SizeOf(context).Width;

                    return new GestureDetector(
                        key: tapTarget,
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("swipe ltr"),
                            duration: TimeSpan.FromSeconds(2))),
                        behavior: HitTestBehavior.Opaque,
                        child: new SizedBox(height: 100.0, width: 100.0));
                }))));

        Finds.Nothing(Find.Text("swipe ltr"));
        tester.Tap(Find.ByKey(tapTarget));
        Finds.Nothing(Find.Text("swipe ltr"));
        tester.Pump(); // schedule animation for snack bar
        Finds.OneWidget(Find.Text("swipe ltr"));
        tester.Pump(); // begin animation
        Finds.OneWidget(Find.Text("swipe ltr"));
        tester.Pump(TimeSpan.FromMilliseconds(750));
        tester.Drag(Find.Text("swipe ltr"), new Offset(width, 0.0));
        tester.Pump(); // snack bar dismissed
        Finds.Nothing(Find.Text("swipe ltr"));
    }

    [Fact(DisplayName = "dismissDirection from SnackBar should be preferred over SnackBarThemeData")]
    public void DismissDirectionFromSnackBarShouldBePreferredOverSnackBarThemeData()
    {
        using FrameworkDartTester tester = CreateTester();
        var tapTarget = new ValueKey<string>("tap-target");
        double width = default;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                snackBarTheme: new SnackBarThemeData(dismissDirection: DismissDirection.StartToEnd)),
            home: new Scaffold(
                body: new Builder(builder: context =>
                {
                    width = MediaQuery.SizeOf(context).Width;

                    return new GestureDetector(
                        key: tapTarget,
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("swipe rtl"),
                            duration: TimeSpan.FromSeconds(2),
                            dismissDirection: DismissDirection.EndToStart)),
                        behavior: HitTestBehavior.Opaque,
                        child: new SizedBox(height: 100.0, width: 100.0));
                }))));

        Finds.Nothing(Find.Text("swipe rtl"));
        tester.Tap(Find.ByKey(tapTarget));
        Finds.Nothing(Find.Text("swipe rtl"));
        tester.Pump(); // schedule animation for snack bar
        Finds.OneWidget(Find.Text("swipe rtl"));
        tester.Pump(); // begin animation
        Finds.OneWidget(Find.Text("swipe rtl"));
        tester.Pump(TimeSpan.FromMilliseconds(750));
        tester.Drag(Find.Text("swipe rtl"), new Offset(-width, 0.0));
        tester.Pump(); // snack bar dismissed
        Finds.Nothing(Find.Text("swipe rtl"));
    }

    [Fact(DisplayName = "SnackBar cannot be tapped twice")]
    public void SnackBarCannotBeTappedTwice()
    {
        using FrameworkDartTester tester = CreateTester();
        int tapCount = 0;
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("I am a snack bar."),
                            duration: TimeSpan.FromSeconds(2),
                            action: new SnackBarAction(label: "ACTION", onPressed: () => ++tapCount))),
                        child: new Text("X"))))));
        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750));

        Assert.Equal(0, tapCount);
        tester.Tap(Find.Text("ACTION"));
        Assert.Equal(1, tapCount);
        tester.Tap(Find.Text("ACTION"));
        Assert.Equal(1, tapCount);
        tester.Pump();
        tester.Tap(Find.Text("ACTION"));
        Assert.Equal(1, tapCount);
    }

    [Fact(DisplayName = "Material2 - Light theme SnackBar has dark background")]
    public void Material2LightThemeSnackBarHasDarkBackground()
    {
        using FrameworkDartTester tester = CreateTester();
        var lightTheme = new ThemeData(brightness: Brightness.Light, useMaterial3: false);
        tester.PumpWidget(new MaterialApp(
            theme: lightTheme,
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("I am a snack bar."),
                            duration: TimeSpan.FromSeconds(2),
                            action: new SnackBarAction(label: "ACTION", onPressed: () => { }))),
                        child: new Text("X"))))));

        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750));

        RenderPhysicalModel renderModel = tester.RenderObject<RenderPhysicalModel>(
            Find.WidgetWithText<Material.Material>("I am a snack bar.").First);
        // There is a somewhat complicated background color calculation based
        // off of the surface color. For the default light theme it
        // should be this value.
        AssertSameColor(new Color(0xFF333333), renderModel.Color);
    }

    [Fact(DisplayName = "Material3 - Light theme SnackBar has dark background")]
    public void Material3LightThemeSnackBarHasDarkBackground()
    {
        using FrameworkDartTester tester = CreateTester();
        var lightTheme = new ThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: lightTheme,
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("I am a snack bar."),
                            duration: TimeSpan.FromSeconds(2),
                            action: new SnackBarAction(label: "ACTION", onPressed: () => { }))),
                        child: new Text("X"))))));

        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750));

        Finder material = Find.WidgetWithText<Material.Material>("I am a snack bar.").First;
        RenderPhysicalModel renderModel = tester.RenderObject<RenderPhysicalModel>(material);

        Assert.Equal(lightTheme.ColorScheme.InverseSurface, renderModel.Color);
    }

    [Fact(DisplayName = "Dark theme SnackBar has light background")]
    public void DarkThemeSnackBarHasLightBackground()
    {
        using FrameworkDartTester tester = CreateTester();
        var darkTheme = ThemeData.Dark;
        tester.PumpWidget(new MaterialApp(
            theme: darkTheme,
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("I am a snack bar."),
                            duration: TimeSpan.FromSeconds(2),
                            action: new SnackBarAction(label: "ACTION", onPressed: () => { }))),
                        child: new Text("X"))))));

        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750));

        RenderPhysicalModel renderModel = tester.RenderObject<RenderPhysicalModel>(
            Find.WidgetWithText<Material.Material>("I am a snack bar.").First);
        Assert.Equal(darkTheme.ColorScheme.OnSurface, renderModel.Color);
    }

    [Fact(DisplayName = "Material2 - Dark theme SnackBar has primary text buttons")]
    public void Material2DarkThemeSnackBarHasPrimaryTextButtons()
    {
        using FrameworkDartTester tester = CreateTester();
        var darkTheme = new ThemeData(brightness: Brightness.Dark, useMaterial3: false);
        tester.PumpWidget(new MaterialApp(
            theme: darkTheme,
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("I am a snack bar."),
                            duration: TimeSpan.FromSeconds(2),
                            action: new SnackBarAction(label: "ACTION", onPressed: () => { }))),
                        child: new Text("X"))))));

        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750));

        TextStyle buttonTextStyle = tester.Widget<RichText>(Find.Descendant(
            of: Find.Text("ACTION"),
            matching: Find.ByType<RichText>())).Text.Style!;
        Assert.Equal(darkTheme.ColorScheme.Primary, buttonTextStyle.Color);
    }

    [Fact(DisplayName = "Material3 - Dark theme SnackBar has primary text buttons")]
    public void Material3DarkThemeSnackBarHasPrimaryTextButtons()
    {
        using FrameworkDartTester tester = CreateTester();
        var darkTheme = ThemeData.Dark;
        tester.PumpWidget(new MaterialApp(
            theme: darkTheme,
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("I am a snack bar."),
                            duration: TimeSpan.FromSeconds(2),
                            action: new SnackBarAction(label: "ACTION", onPressed: () => { }))),
                        child: new Text("X"))))));

        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750));

        TextStyle buttonTextStyle = tester.Widget<RichText>(Find.Descendant(
            of: Find.Text("ACTION"),
            matching: Find.ByType<RichText>())).Text.Style!;
        Assert.Equal(darkTheme.ColorScheme.InversePrimary, buttonTextStyle.Color);
    }

    [Fact(DisplayName = "SnackBar should inherit theme data from its ancestor")]
    public void SnackBarShouldInheritThemeDataFromItsAncestor()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(
            colorScheme: ColorScheme.FromSeed(seedColor: MaterialColors.Green, brightness: Brightness.Dark));
        ThemeData? themeBeforeSnackBar = null;
        ThemeData? themeAfterSnackBar = null;
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(
                body: new Builder(builder: context =>
                {
                    themeBeforeSnackBar = Theme.Of(context);
                    return new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Builder(builder: context =>
                            {
                                themeAfterSnackBar = Theme.Of(context);
                                return new Text("I am a snack bar.");
                            }),
                            duration: TimeSpan.FromSeconds(2),
                            action: new SnackBarAction(label: "ACTION", onPressed: () => { }))),
                        child: new Text("X"));
                }))));

        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750));

        // Fields replaced by SnackBar.
        ThemeData comparedTheme = themeBeforeSnackBar!.CopyWith(colorScheme: themeAfterSnackBar!.ColorScheme);
        Assert.Equal(themeAfterSnackBar, comparedTheme);
    }

    [Fact(DisplayName = "Snackbar margin can be customized")]
    public void SnackbarMarginCanBeCustomized()
    {
        using FrameworkDartTester tester = CreateTester();
        const double padding = 20.0;
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("I am a snack bar."),
                            margin: EdgeInsets.All(padding),
                            behavior: SnackBarBehavior.Floating)),
                        child: new Text("X"))))));

        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750));

        Finder materialFinder = Find.Descendant(
            of: Find.ByType<SnackBar>(),
            matching: Find.ByType<Material.Material>());
        Offset snackBarBottomLeft = tester.GetBottomLeft(materialFinder);
        Offset snackBarBottomRight = tester.GetBottomRight(materialFinder);
        Assert.Equal(padding, snackBarBottomLeft.Dx);
        Assert.Equal(600 - padding, snackBarBottomLeft.Dy); // Device height is 600.
        Assert.Equal(800 - padding, snackBarBottomRight.Dx); // Device width is 800.
    }

    [Fact(DisplayName = "SnackbarBehavior.floating is positioned within safe area")]
    public void SnackbarBehaviorFloatingIsPositionedWithinSafeArea()
    {
        using FrameworkDartTester tester = CreateTester();
        const double viewPadding = 50.0;
        const double floatingSnackBarDefaultBottomMargin = 10.0;
        tester.PumpWidget(new MaterialApp(
            home: new MediaQuery(
                data: new MediaQueryData(
                    // Simulate non-safe area.
                    ViewPadding: EdgeInsets.Only(bottom: viewPadding)),
                child: new Scaffold(
                    body: new Builder(
                        builder: context => new GestureDetector(
                            onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                content: new Text("I am a snack bar."),
                                behavior: SnackBarBehavior.Floating)),
                            child: new Text("X")))))));

        tester.Tap(Find.Text("X"));
        tester.Pump(); // Start animation
        tester.Pump(TimeSpan.FromMilliseconds(750));

        Finder materialFinder = Find.Descendant(
            of: Find.ByType<SnackBar>(),
            matching: Find.ByType<Material.Material>());
        Offset snackBarBottomLeft = tester.GetBottomLeft(materialFinder);
        Assert.Equal(600 - viewPadding - floatingSnackBarDefaultBottomMargin, snackBarBottomLeft.Dy);
    }

    [Fact(DisplayName = "Snackbar padding can be customized")]
    public void SnackbarPaddingCanBeCustomized()
    {
        using FrameworkDartTester tester = CreateTester();
        const double padding = 20.0;
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("I am a snack bar."),
                            padding: EdgeInsets.All(padding))),
                        child: new Text("X"))))));

        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750));

        Finder textFinder = Find.Text("I am a snack bar.");
        Finder materialFinder = Find.Descendant(
            of: Find.ByType<SnackBar>(),
            matching: Find.ByType<Material.Material>());
        Offset textBottomLeft = tester.GetBottomLeft(textFinder);
        Offset textTopRight = tester.GetTopRight(textFinder);
        Offset snackBarBottomLeft = tester.GetBottomLeft(materialFinder);
        Offset snackBarTopRight = tester.GetTopRight(materialFinder);
        Assert.Equal(padding, textBottomLeft.Dx - snackBarBottomLeft.Dx);
        Assert.Equal(padding, snackBarTopRight.Dx - textTopRight.Dx);
        Assert.Equal(padding, snackBarBottomLeft.Dy - textBottomLeft.Dy);
        Assert.Equal(padding, textTopRight.Dy - snackBarTopRight.Dy);
    }

    [Fact(DisplayName = "Snackbar width can be customized")]
    public void SnackbarWidthCanBeCustomized()
    {
        using FrameworkDartTester tester = CreateTester();
        const double width = 200.0;
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("I am a snack bar."),
                            width: width,
                            behavior: SnackBarBehavior.Floating)),
                        child: new Text("X"))))));

        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750));

        Finder materialFinder = Find.Descendant(
            of: Find.ByType<SnackBar>(),
            matching: Find.ByType<Material.Material>());
        Offset snackBarBottomLeft = tester.GetBottomLeft(materialFinder);
        Offset snackBarBottomRight = tester.GetBottomRight(materialFinder);
        Assert.Equal((800 - width) / 2, snackBarBottomLeft.Dx); // Device width is 800.
        Assert.Equal((800 + width) / 2, snackBarBottomRight.Dx); // Device width is 800.
    }

    [Fact(DisplayName = "Snackbar width can be customized from ThemeData")]
    public void SnackbarWidthCanBeCustomizedFromThemeData()
    {
        using FrameworkDartTester tester = CreateTester();
        const double width = 200.0;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                snackBarTheme: new SnackBarThemeData(width: width, behavior: SnackBarBehavior.Floating)),
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("Feeling snackish"))),
                        child: new Text("X"))))));

        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750));

        Finder materialFinder = Find.Descendant(
            of: Find.ByType<SnackBar>(),
            matching: Find.ByType<Material.Material>());
        Offset snackBarBottomLeft = tester.GetBottomLeft(materialFinder);
        Offset snackBarBottomRight = tester.GetBottomRight(materialFinder);
        Assert.Equal((800 - width) / 2, snackBarBottomLeft.Dx); // Device width is 800.
        Assert.Equal((800 + width) / 2, snackBarBottomRight.Dx); // Device width is 800.
    }

    [Fact(DisplayName = "Snackbar width customization takes preference of widget over theme")]
    public void SnackbarWidthCustomizationTakesPreferenceOfWidgetOverTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        const double themeWidth = 200.0;
        const double widgetWidth = 400.0;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                snackBarTheme: new SnackBarThemeData(width: themeWidth, behavior: SnackBarBehavior.Floating)),
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("Feeling super snackish"),
                            width: widgetWidth)),
                        child: new Text("X"))))));

        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750));

        Finder materialFinder = Find.Descendant(
            of: Find.ByType<SnackBar>(),
            matching: Find.ByType<Material.Material>());
        Offset snackBarBottomLeft = tester.GetBottomLeft(materialFinder);
        Offset snackBarBottomRight = tester.GetBottomRight(materialFinder);
        Assert.Equal((800 - widgetWidth) / 2, snackBarBottomLeft.Dx); // Device width is 800.
        Assert.Equal((800 + widgetWidth) / 2, snackBarBottomRight.Dx); // Device width is 800.
    }

    [Fact(DisplayName = "Material2 - Snackbar labels can be colored as MaterialColor")]
    public void Material2SnackbarLabelsCanBeColoredAsMaterialColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("I am a snack bar."),
                            duration: TimeSpan.FromSeconds(2),
                            action: new SnackBarAction(
                                textColor: MaterialColors.LightBlue,
                                disabledTextColor: MaterialColors.Red,
                                label: "ACTION",
                                onPressed: () => { }))),
                        child: new Text("X"))))));

        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750));

        Element actionTextBox = tester.Element(Find.Text("ACTION"));
        Assert.IsAssignableFrom<Text>(actionTextBox.Widget);
        TextStyle? style = ((Text)actionTextBox.Widget).Style;

        TextStyle defaultStyle = DefaultTextStyle.Of(actionTextBox).Style;
        Assert.Equal(MaterialColors.LightBlue, defaultStyle.Merge(style).Color);
    }

    [Fact(DisplayName = "Material3 - Snackbar labels can be colored as MaterialColor")]
    public void Material3SnackbarLabelsCanBeColoredAsMaterialColor()
    {
        using FrameworkDartTester tester = CreateTester();
        MaterialColor usedColor = MaterialColors.Teal;

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("I am a snack bar."),
                            duration: TimeSpan.FromSeconds(2),
                            action: new SnackBarAction(
                                textColor: usedColor,
                                label: "ACTION",
                                onPressed: () => { }))),
                        child: new Text("X"))))));

        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750));

        Element actionTextButton = tester.Element(Find.WidgetWithText<TextButton>("ACTION"));
        var textButton = (TextButton)actionTextButton.Widget;
        ButtonStyle buttonStyle = textButton.Style!;
        if (buttonStyle.ForegroundColor is WidgetStateColor)
        {
            // Same color when resolved
            Assert.Equal(usedColor, buttonStyle.ForegroundColor!.Resolve(new HashSet<WidgetState>()));
        }
        else
        {
            Assert.True(false);
        }
    }

    [Fact(DisplayName = "Snackbar labels can be colored as WidgetStateColor (Material 3)")]
    public void SnackbarLabelsCanBeColoredAsWidgetStateColorMaterial3()
    {
        using FrameworkDartTester tester = CreateTester();
        var usedColor = new TestMaterialStateColor();

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("I am a snack bar."),
                            duration: TimeSpan.FromSeconds(2),
                            action: new SnackBarAction(
                                textColor: usedColor,
                                label: "ACTION",
                                onPressed: () => { }))),
                        child: new Text("X"))))));

        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750));

        Element actionTextButton = tester.Element(Find.WidgetWithText<TextButton>("ACTION"));
        var textButton = (TextButton)actionTextButton.Widget;
        ButtonStyle buttonStyle = textButton.Style!;
        if (buttonStyle.ForegroundColor is WidgetStateColor)
        {
            // Exactly the same object
            Assert.Equal(usedColor, buttonStyle.ForegroundColor);
        }
        else
        {
            Assert.True(false);
        }
    }

    [Fact(DisplayName = "Material2 - SnackBar button text alignment")]
    public void Material2SnackBarButtonTextAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new MediaQuery(
                data: new MediaQueryData(
                    Padding: EdgeInsets.Only(left: 10.0, top: 20.0, right: 30.0, bottom: 40.0)),
                child: new Scaffold(
                    body: new Builder(
                        builder: context => new GestureDetector(
                            onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                content: new Text("I am a snack bar."),
                                duration: TimeSpan.FromSeconds(2),
                                action: new SnackBarAction(label: "ACTION", onPressed: () => { }))),
                            child: new Text("X")))))));
        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750)); // Animation last frame.

        Offset textBottomLeft = tester.GetBottomLeft(Find.Text("I am a snack bar."));
        Offset textBottomRight = tester.GetBottomRight(Find.Text("I am a snack bar."));
        Offset actionTextBottomLeft = tester.GetBottomLeft(Find.Text("ACTION"));
        Offset actionTextBottomRight = tester.GetBottomRight(Find.Text("ACTION"));
        Offset snackBarBottomLeft = tester.GetBottomLeft(Find.ByType<SnackBar>());
        Offset snackBarBottomRight = tester.GetBottomRight(Find.ByType<SnackBar>());

        Assert.Equal(24.0 + 10.0, textBottomLeft.Dx - snackBarBottomLeft.Dx); // margin + left padding
        Assert.Equal(17.0 + 40.0, snackBarBottomLeft.Dy - textBottomLeft.Dy); // margin + bottom padding
        Assert.Equal(24.0 + 12.0, actionTextBottomLeft.Dx - textBottomRight.Dx); // action padding + margin
        // action (padding + margin) + right padding
        Assert.Equal(24.0 + 12.0 + 30.0, snackBarBottomRight.Dx - actionTextBottomRight.Dx);
        Assert.Equal(17.0 + 40.0, snackBarBottomRight.Dy - actionTextBottomRight.Dy); // margin + bottom padding
    }

    [Fact(DisplayName = "Material3 - SnackBar button text alignment")]
    public void Material3SnackBarButtonTextAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new MediaQuery(
                data: new MediaQueryData(
                    Padding: EdgeInsets.Only(left: 10.0, top: 20.0, right: 30.0, bottom: 40.0)),
                child: new Scaffold(
                    body: new Builder(
                        builder: context => new GestureDetector(
                            onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                content: new Text("I am a snack bar."),
                                duration: TimeSpan.FromSeconds(2),
                                action: new SnackBarAction(label: "ACTION", onPressed: () => { }))),
                            child: new Text("X")))))));
        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750)); // Animation last frame.

        Offset textBottomLeft = tester.GetBottomLeft(Find.Text("I am a snack bar."));
        Offset textBottomRight = tester.GetBottomRight(Find.Text("I am a snack bar."));
        Offset actionTextBottomLeft = tester.GetBottomLeft(Find.Text("ACTION"));
        Offset actionTextBottomRight = tester.GetBottomRight(Find.Text("ACTION"));
        Offset snackBarBottomLeft = tester.GetBottomLeft(Find.ByType<SnackBar>());
        Offset snackBarBottomRight = tester.GetBottomRight(Find.ByType<SnackBar>());

        Assert.Equal(24.0 + 10.0, textBottomLeft.Dx - snackBarBottomLeft.Dx); // margin + left padding
        Assert.Equal(14.0 + 40.0, snackBarBottomLeft.Dy - textBottomLeft.Dy); // margin + bottom padding
        Assert.Equal(24.0 + 12.0, actionTextBottomLeft.Dx - textBottomRight.Dx); // action padding + margin
        // action (padding + margin) + right padding
        Assert.Equal(24.0 + 12.0 + 30.0, snackBarBottomRight.Dx - actionTextBottomRight.Dx);
        Assert.Equal(14.0 + 40.0, snackBarBottomRight.Dy - actionTextBottomRight.Dy); // margin + bottom padding
    }

    [Fact(
        DisplayName = "Material2 - Custom padding between SnackBar and its contents when set to "
            + "SnackBarBehavior.fixed")]
    public void Material2CustomPaddingBetweenSnackBarAndItsContentsWhenSetToSnackBarBehaviorFixed()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new MediaQuery(
                data: new MediaQueryData(
                    Padding: EdgeInsets.Only(left: 10.0, top: 20.0, right: 30.0, bottom: 40.0)),
                child: new Scaffold(
                    bottomNavigationBar: new BottomNavigationBar(
                        items: [
                            new BottomNavigationBarItem(icon: new Icon(Icons.Favorite), label: "Animutation"),
                            new BottomNavigationBarItem(icon: new Icon(Icons.Block), label: "Zombo.com"),
                        ]),
                    body: new Builder(
                        builder: context => new GestureDetector(
                            onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                content: new Text("I am a snack bar."),
                                duration: TimeSpan.FromSeconds(2),
                                action: new SnackBarAction(label: "ACTION", onPressed: () => { }))),
                            child: new Text("X")))))));
        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750)); // Animation last frame.

        Offset textBottomLeft = tester.GetBottomLeft(Find.Text("I am a snack bar."));
        Offset textBottomRight = tester.GetBottomRight(Find.Text("I am a snack bar."));
        Offset actionTextBottomLeft = tester.GetBottomLeft(Find.Text("ACTION"));
        Offset actionTextBottomRight = tester.GetBottomRight(Find.Text("ACTION"));
        Offset snackBarBottomLeft = tester.GetBottomLeft(Find.ByType<SnackBar>());
        Offset snackBarBottomRight = tester.GetBottomRight(Find.ByType<SnackBar>());

        Assert.Equal(24.0 + 10.0, textBottomLeft.Dx - snackBarBottomLeft.Dx); // margin + left padding
        Assert.Equal(17.0, snackBarBottomLeft.Dy - textBottomLeft.Dy); // margin (with no bottom padding)
        Assert.Equal(24.0 + 12.0, actionTextBottomLeft.Dx - textBottomRight.Dx); // action padding + margin
        // action (padding + margin) + right padding
        Assert.Equal(24.0 + 12.0 + 30.0, snackBarBottomRight.Dx - actionTextBottomRight.Dx);
        Assert.Equal(17.0, snackBarBottomRight.Dy - actionTextBottomRight.Dy); // margin (with no bottom padding)
    }

    [Fact(
        DisplayName = "Material3 - Custom padding between SnackBar and its contents when set to "
            + "SnackBarBehavior.fixed")]
    public void Material3CustomPaddingBetweenSnackBarAndItsContentsWhenSetToSnackBarBehaviorFixed()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new MediaQuery(
                data: new MediaQueryData(
                    Padding: EdgeInsets.Only(left: 10.0, top: 20.0, right: 30.0, bottom: 40.0)),
                child: new Scaffold(
                    bottomNavigationBar: new BottomNavigationBar(
                        items: [
                            new BottomNavigationBarItem(icon: new Icon(Icons.Favorite), label: "Animutation"),
                            new BottomNavigationBarItem(icon: new Icon(Icons.Block), label: "Zombo.com"),
                        ]),
                    body: new Builder(
                        builder: context => new GestureDetector(
                            onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                content: new Text("I am a snack bar."),
                                duration: TimeSpan.FromSeconds(2),
                                action: new SnackBarAction(label: "ACTION", onPressed: () => { }))),
                            child: new Text("X")))))));
        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750)); // Animation last frame.

        Offset textBottomLeft = tester.GetBottomLeft(Find.Text("I am a snack bar."));
        Offset textBottomRight = tester.GetBottomRight(Find.Text("I am a snack bar."));
        Offset actionTextBottomLeft = tester.GetBottomLeft(Find.Text("ACTION"));
        Offset actionTextBottomRight = tester.GetBottomRight(Find.Text("ACTION"));
        Offset snackBarBottomLeft = tester.GetBottomLeft(Find.ByType<SnackBar>());
        Offset snackBarBottomRight = tester.GetBottomRight(Find.ByType<SnackBar>());

        Assert.Equal(24.0 + 10.0, textBottomLeft.Dx - snackBarBottomLeft.Dx); // margin + left padding
        Assert.Equal(14.0, snackBarBottomLeft.Dy - textBottomLeft.Dy); // margin (with no bottom padding)
        Assert.Equal(24.0 + 12.0, actionTextBottomLeft.Dx - textBottomRight.Dx); // action padding + margin
        // action (padding + margin) + right padding
        Assert.Equal(24.0 + 12.0 + 30.0, snackBarBottomRight.Dx - actionTextBottomRight.Dx);
        Assert.Equal(14.0, snackBarBottomRight.Dy - actionTextBottomRight.Dy); // margin (with no bottom padding)
    }

    [Fact(DisplayName = "SnackBar should push FloatingActionButton above")]
    public void SnackBarShouldPushFloatingActionButtonAbove()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new MediaQuery(
                data: new MediaQueryData(
                    Padding: EdgeInsets.Only(left: 10.0, top: 20.0, right: 30.0, bottom: 40.0)),
                child: new Scaffold(
                    floatingActionButton: new FloatingActionButton(
                        child: new Icon(Icons.Send),
                        onPressed: () => { }),
                    body: new Builder(
                        builder: context => new GestureDetector(
                            onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                content: new Text("I am a snack bar."),
                                duration: TimeSpan.FromSeconds(2),
                                action: new SnackBarAction(label: "ACTION", onPressed: () => { }))),
                            child: new Text("X")))))));

        // Get the Rect of the FAB to compare after the SnackBar appears.
        Rect originalFabRect = tester.GetRect(Find.ByType<FloatingActionButton>());

        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750)); // Animation last frame.

        Rect fabRect = tester.GetRect(Find.ByType<FloatingActionButton>());

        // FAB should shift upwards after SnackBar appears.
        Assert.True(fabRect.Center.Dy < originalFabRect.Center.Dy);

        Offset snackBarTopRight = tester.GetTopRight(Find.ByType<SnackBar>());

        // FAB's surrounding padding is set to [kFloatingActionButtonMargin] in floating_action_button_location.dart
        // by default.
        const int defaultFabPadding = 16;

        // FAB should be positioned above the SnackBar by the default padding.
        Assert.Equal(snackBarTopRight.Dy - defaultFabPadding, fabRect.BottomRight.Dy);
    }

    [Fact(DisplayName = "Material2 - Floating SnackBar button text alignment")]
    public void Material2FloatingSnackBarButtonTextAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                useMaterial3: false,
                snackBarTheme: new SnackBarThemeData(behavior: SnackBarBehavior.Floating)),
            home: new MediaQuery(
                data: new MediaQueryData(
                    Padding: EdgeInsets.Only(left: 10.0, top: 20.0, right: 30.0, bottom: 40.0)),
                child: new Scaffold(
                    body: new Builder(
                        builder: context => new GestureDetector(
                            onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                content: new Text("I am a snack bar."),
                                duration: TimeSpan.FromSeconds(2),
                                action: new SnackBarAction(label: "ACTION", onPressed: () => { }))),
                            child: new Text("X")))))));
        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750)); // Animation last frame.

        Offset textBottomLeft = tester.GetBottomLeft(Find.Text("I am a snack bar."));
        Offset textBottomRight = tester.GetBottomRight(Find.Text("I am a snack bar."));
        Offset actionTextBottomLeft = tester.GetBottomLeft(Find.Text("ACTION"));
        Offset actionTextBottomRight = tester.GetBottomRight(Find.Text("ACTION"));
        Offset snackBarBottomLeft = tester.GetBottomLeft(Find.ByType<SnackBar>());
        Offset snackBarBottomRight = tester.GetBottomRight(Find.ByType<SnackBar>());

        Assert.Equal(31.0 + 10.0, textBottomLeft.Dx - snackBarBottomLeft.Dx); // margin + left padding
        Assert.Equal(27.0, snackBarBottomLeft.Dy - textBottomLeft.Dy); // margin (with no bottom padding)
        Assert.Equal(16.0 + 8.0, actionTextBottomLeft.Dx - textBottomRight.Dx); // action padding + margin
        // margin + right (padding + margin)
        Assert.Equal(31.0 + 30.0 + 8.0, snackBarBottomRight.Dx - actionTextBottomRight.Dx);
        Assert.Equal(27.0, snackBarBottomRight.Dy - actionTextBottomRight.Dy); // margin (with no bottom padding)
    }

    [Fact(DisplayName = "Material3 - Floating SnackBar button text alignment")]
    public void Material3FloatingSnackBarButtonTextAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(snackBarTheme: new SnackBarThemeData(behavior: SnackBarBehavior.Floating)),
            home: new MediaQuery(
                data: new MediaQueryData(
                    Padding: EdgeInsets.Only(left: 10.0, top: 20.0, right: 30.0, bottom: 40.0)),
                child: new Scaffold(
                    body: new Builder(
                        builder: context => new GestureDetector(
                            onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                content: new Text("I am a snack bar."),
                                duration: TimeSpan.FromSeconds(2),
                                action: new SnackBarAction(label: "ACTION", onPressed: () => { }))),
                            child: new Text("X")))))));
        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750)); // Animation last frame.

        Offset textBottomLeft = tester.GetBottomLeft(Find.Text("I am a snack bar."));
        Offset textBottomRight = tester.GetBottomRight(Find.Text("I am a snack bar."));
        Offset actionTextBottomLeft = tester.GetBottomLeft(Find.Text("ACTION"));
        Offset actionTextBottomRight = tester.GetBottomRight(Find.Text("ACTION"));
        Offset snackBarBottomLeft = tester.GetBottomLeft(Find.ByType<SnackBar>());
        Offset snackBarBottomRight = tester.GetBottomRight(Find.ByType<SnackBar>());

        Assert.Equal(31.0 + 10.0, textBottomLeft.Dx - snackBarBottomLeft.Dx); // margin + left padding
        Assert.Equal(24.0, snackBarBottomLeft.Dy - textBottomLeft.Dy); // margin (with no bottom padding)
        Assert.Equal(16.0 + 8.0, actionTextBottomLeft.Dx - textBottomRight.Dx); // action padding + margin
        // margin + right (padding + margin)
        Assert.Equal(31.0 + 30.0 + 8.0, snackBarBottomRight.Dx - actionTextBottomRight.Dx);
        Assert.Equal(24.0, snackBarBottomRight.Dy - actionTextBottomRight.Dy); // margin (with no bottom padding)
    }

    [Fact(
        DisplayName = "Material2 - Custom padding between SnackBar and its contents when set to "
            + "SnackBarBehavior.floating")]
    public void Material2CustomPaddingBetweenSnackBarAndItsContentsWhenSetToSnackBarBehaviorFloating()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                useMaterial3: false,
                snackBarTheme: new SnackBarThemeData(behavior: SnackBarBehavior.Floating)),
            home: new MediaQuery(
                data: new MediaQueryData(
                    Padding: EdgeInsets.Only(left: 10.0, top: 20.0, right: 30.0, bottom: 40.0)),
                child: new Scaffold(
                    bottomNavigationBar: new BottomNavigationBar(
                        items: [
                            new BottomNavigationBarItem(icon: new Icon(Icons.Favorite), label: "Animutation"),
                            new BottomNavigationBarItem(icon: new Icon(Icons.Block), label: "Zombo.com"),
                        ]),
                    body: new Builder(
                        builder: context => new GestureDetector(
                            onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                content: new Text("I am a snack bar."),
                                duration: TimeSpan.FromSeconds(2),
                                action: new SnackBarAction(label: "ACTION", onPressed: () => { }))),
                            child: new Text("X")))))));
        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750)); // Animation last frame.

        Offset textBottomLeft = tester.GetBottomLeft(Find.Text("I am a snack bar."));
        Offset textBottomRight = tester.GetBottomRight(Find.Text("I am a snack bar."));
        Offset actionTextBottomLeft = tester.GetBottomLeft(Find.Text("ACTION"));
        Offset actionTextBottomRight = tester.GetBottomRight(Find.Text("ACTION"));
        Offset snackBarBottomLeft = tester.GetBottomLeft(Find.ByType<SnackBar>());
        Offset snackBarBottomRight = tester.GetBottomRight(Find.ByType<SnackBar>());

        Assert.Equal(31.0 + 10.0, textBottomLeft.Dx - snackBarBottomLeft.Dx); // margin + left padding
        Assert.Equal(27.0, snackBarBottomLeft.Dy - textBottomLeft.Dy); // margin (with no bottom padding)
        Assert.Equal(16.0 + 8.0, actionTextBottomLeft.Dx - textBottomRight.Dx); // action (margin + padding)
        // margin + right (padding + margin)
        Assert.Equal(31.0 + 30.0 + 8.0, snackBarBottomRight.Dx - actionTextBottomRight.Dx);
        Assert.Equal(27.0, snackBarBottomRight.Dy - actionTextBottomRight.Dy); // margin (with no bottom padding)
    }

    [Fact(
        DisplayName = "Material3 - Custom padding between SnackBar and its contents when set to "
            + "SnackBarBehavior.floating")]
    public void Material3CustomPaddingBetweenSnackBarAndItsContentsWhenSetToSnackBarBehaviorFloating()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(snackBarTheme: new SnackBarThemeData(behavior: SnackBarBehavior.Floating)),
            home: new MediaQuery(
                data: new MediaQueryData(
                    Padding: EdgeInsets.Only(left: 10.0, top: 20.0, right: 30.0, bottom: 40.0)),
                child: new Scaffold(
                    bottomNavigationBar: new BottomNavigationBar(
                        items: [
                            new BottomNavigationBarItem(icon: new Icon(Icons.Favorite), label: "Animutation"),
                            new BottomNavigationBarItem(icon: new Icon(Icons.Block), label: "Zombo.com"),
                        ]),
                    body: new Builder(
                        builder: context => new GestureDetector(
                            onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                content: new Text("I am a snack bar."),
                                duration: TimeSpan.FromSeconds(2),
                                action: new SnackBarAction(label: "ACTION", onPressed: () => { }))),
                            child: new Text("X")))))));
        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750)); // Animation last frame.

        Offset textBottomLeft = tester.GetBottomLeft(Find.Text("I am a snack bar."));
        Offset textBottomRight = tester.GetBottomRight(Find.Text("I am a snack bar."));
        Offset actionTextBottomLeft = tester.GetBottomLeft(Find.Text("ACTION"));
        Offset actionTextBottomRight = tester.GetBottomRight(Find.Text("ACTION"));
        Offset snackBarBottomLeft = tester.GetBottomLeft(Find.ByType<SnackBar>());
        Offset snackBarBottomRight = tester.GetBottomRight(Find.ByType<SnackBar>());

        Assert.Equal(31.0 + 10.0, textBottomLeft.Dx - snackBarBottomLeft.Dx); // margin + left padding
        Assert.Equal(24.0, snackBarBottomLeft.Dy - textBottomLeft.Dy); // margin (with no bottom padding)
        Assert.Equal(16.0 + 8.0, actionTextBottomLeft.Dx - textBottomRight.Dx); // action (margin + padding)
        // margin + right (padding + margin)
        Assert.Equal(31.0 + 30.0 + 8.0, snackBarBottomRight.Dx - actionTextBottomRight.Dx);
        Assert.Equal(24.0, snackBarBottomRight.Dy - actionTextBottomRight.Dy); // margin (with no bottom padding)
    }

    [Fact(DisplayName = "SnackBarClosedReason")]
    public void SnackBarClosedReasonTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldMessengerKey = new LabeledGlobalKey<ScaffoldMessengerState>(null);
        bool actionPressed = false;
        SnackBarClosedReason? closedReason = null;

        tester.PumpWidget(new MaterialApp(
            scaffoldMessengerKey: scaffoldMessengerKey,
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("snack"),
                            duration: TimeSpan.FromSeconds(2),
                            action: new SnackBarAction(
                                label: "ACTION",
                                onPressed: () => actionPressed = true))).Closed.Then(
                            reason => closedReason = reason),
                        child: new Text("X"))))));

        // Pop up the snack bar and then press its action button.
        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750));
        Assert.False(actionPressed);
        tester.Tap(Find.Text("ACTION"));
        Assert.True(actionPressed);
        // Closed reason is only set when the animation is complete.
        tester.Pump(TimeSpan.FromMilliseconds(250));
        Assert.Null(closedReason);
        // Wait for animation to complete.
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        Assert.Equal(SnackBarClosedReason.Action, closedReason);

        // Pop up the snack bar and then swipe downwards to dismiss it.
        tester.Tap(Find.Text("X"));
        tester.Pump(TimeSpan.FromMilliseconds(750));
        tester.Pump(TimeSpan.FromMilliseconds(750));
        tester.Drag(Find.Text("snack"), new Offset(0.0, 50.0));
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        Assert.Equal(SnackBarClosedReason.Swipe, closedReason);

        // Pop up the snack bar and then remove it.
        tester.Tap(Find.Text("X"));
        tester.Pump(TimeSpan.FromMilliseconds(750));
        scaffoldMessengerKey.CurrentState!.RemoveCurrentSnackBar();
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        Assert.Equal(SnackBarClosedReason.Remove, closedReason);

        // Pop up the snack bar and then hide it.
        tester.Tap(Find.Text("X"));
        tester.Pump(TimeSpan.FromMilliseconds(750));
        scaffoldMessengerKey.CurrentState!.HideCurrentSnackBar();
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        Assert.Equal(SnackBarClosedReason.Hide, closedReason);

        // Remove action to test SnackBarClosedReason.timeout because Snackbar with
        // action doesn't timeout.
        tester.PumpWidget(new MaterialApp(
            scaffoldMessengerKey: scaffoldMessengerKey,
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("snack"),
                            duration: TimeSpan.FromSeconds(2))).Closed.Then(
                            reason => closedReason = reason),
                        child: new Text("X"))))));

        // Pop up the snack bar and then let it time out.
        tester.Tap(Find.Text("X"));
        tester.Pump(TimeSpan.FromMilliseconds(750));
        tester.Pump(TimeSpan.FromMilliseconds(750));
        tester.Pump(TimeSpan.FromMilliseconds(1500));
        tester.Pump(); // begin animation
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        Assert.Equal(SnackBarClosedReason.Timeout, closedReason);
    }

    [Fact(DisplayName = "accessible navigation behavior with action")]
    public void AccessibleNavigationBehaviorWithAction()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);

        tester.PumpWidget(new MaterialApp(
            home: new MediaQuery(
                data: new MediaQueryData(AccessibleNavigation: true),
                child: new ScaffoldMessenger(
                    child: new Builder(
                        builder: context => new Scaffold(
                            key: scaffoldKey,
                            body: new GestureDetector(
                                onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                    content: new Text("snack"),
                                    duration: TimeSpan.FromSeconds(1),
                                    action: new SnackBarAction(label: "ACTION", onPressed: () => { }))),
                                child: new Text("X"))))))));
        tester.Tap(Find.Text("X"));
        tester.Pump();
        // Find action immediately
        Finds.OneWidget(Find.Text("ACTION"));
        // Snackbar doesn't close
        tester.Pump(TimeSpan.FromSeconds(10));
        Finds.OneWidget(Find.Text("ACTION"));
        tester.Tap(Find.Text("ACTION"));
        tester.Pump();
        // Snackbar closes immediately
        Finds.Nothing(Find.Text("ACTION"));
    }

    [Fact(DisplayName = "contributes dismiss semantics")]
    public void ContributesDismissSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);

        tester.PumpWidget(new MaterialApp(
            home: new MediaQuery(
                data: new MediaQueryData(AccessibleNavigation: true),
                child: new ScaffoldMessenger(
                    child: new Builder(
                        builder: context => new Scaffold(
                            key: scaffoldKey,
                            body: new GestureDetector(
                                onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                    content: new Text("snack"),
                                    duration: TimeSpan.FromSeconds(1),
                                    action: new SnackBarAction(label: "ACTION", onPressed: () => { }))),
                                child: new Text("X"))))))));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        ExpectSemantics(
            tester.GetSemantics(Find.Text("snack")),
            MatchesSemantics(
                isLiveRegion: true,
                hasDismissAction: true,
                hasScrollDownAction: true,
                hasScrollUpAction: true,
                label: "snack",
                textDirection: TextDirection.Ltr));
        handle.Dispose();
    }

    [Fact(DisplayName = "SnackBar default display duration test")]
    public void SnackBarDefaultDisplayDurationTest()
    {
        using FrameworkDartTester tester = CreateTester();
        const string helloSnackBar = "Hello SnackBar";
        var tapTarget = new ValueKey<string>("tap-target");
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        key: tapTarget,
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text(helloSnackBar))),
                        behavior: HitTestBehavior.Opaque,
                        child: new SizedBox(height: 100.0, width: 100.0))))));
        Finds.Nothing(Find.Text(helloSnackBar));
        tester.Tap(Find.ByKey(tapTarget));
        Finds.Nothing(Find.Text(helloSnackBar));
        tester.Pump(); // schedule animation
        Finds.OneWidget(Find.Text(helloSnackBar));
        tester.Pump(); // begin animation
        Finds.OneWidget(Find.Text(helloSnackBar));
        tester.Pump(TimeSpan.FromMilliseconds(750)); // 0.75s // animation last frame; four second timer starts here
        Finds.OneWidget(Find.Text(helloSnackBar));
        tester.Pump(TimeSpan.FromMilliseconds(750)); // 1.50s
        Finds.OneWidget(Find.Text(helloSnackBar));
        tester.Pump(TimeSpan.FromMilliseconds(750)); // 2.25s
        Finds.OneWidget(Find.Text(helloSnackBar));
        tester.Pump(TimeSpan.FromMilliseconds(750)); // 3.00s
        Finds.OneWidget(Find.Text(helloSnackBar));
        tester.Pump(TimeSpan.FromMilliseconds(750)); // 3.75s
        Finds.OneWidget(Find.Text(helloSnackBar));
        // 4.75s // timer triggers to dismiss snackbar, reverse animation is scheduled
        tester.Pump(TimeSpan.FromMilliseconds(1000));
        tester.Pump(); // begin animation
        Finds.OneWidget(Find.Text(helloSnackBar)); // frame 0 of dismiss animation
        // 5.50s // last frame of animation, snackbar removed from build
        tester.Pump(TimeSpan.FromMilliseconds(750));
        Finds.Nothing(Find.Text(helloSnackBar));
    }

    [Fact(DisplayName = "SnackBar handles updates to accessibleNavigation")]
    public void SnackBarHandlesUpdatesToAccessibleNavigation()
    {
        using FrameworkDartTester tester = CreateTester();
        void Boilerplate(bool accessibleNavigation) => tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(AccessibleNavigation: accessibleNavigation),
            child: new MaterialApp(
                home: new Scaffold(
                    body: new Builder(
                        builder: context => new GestureDetector(
                            onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                content: new Text("test"),
                                action: new SnackBarAction(label: "foo", onPressed: () => { }))),
                            behavior: HitTestBehavior.Opaque,
                            child: new Text("X")))))));

        Boilerplate(accessibleNavigation: false);
        Finds.Nothing(Find.Text("test"));
        tester.Tap(Find.Text("X"));
        tester.Pump(); // schedule animation
        Finds.OneWidget(Find.Text("test"));
        tester.Pump(); // begin animation
        tester.Pump(TimeSpan.FromMilliseconds(4750)); // 4.75s
        Finds.OneWidget(Find.Text("test"));

        // Enabled accessible navigation
        Boilerplate(accessibleNavigation: true);

        tester.Pump(TimeSpan.FromMilliseconds(4000)); // 8.75s
        tester.Pump();
        Finds.OneWidget(Find.Text("test"));

        // disable accessible navigation
        Boilerplate(accessibleNavigation: false);
        tester.PumpAndSettle(TimeSpan.FromMilliseconds(5750));
        Finds.OneWidget(Find.Text("test"));

        tester.Tap(Find.Text("foo"));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("test"));
    }

    [Fact(DisplayName = "Snackbar calls onVisible once")]
    public void SnackbarCallsOnVisibleOnce()
    {
        using FrameworkDartTester tester = CreateTester();
        var tapTarget = new ValueKey<string>("tap-target");
        int called = 0;
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        key: tapTarget,
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("hello"),
                            duration: TimeSpan.FromSeconds(1),
                            onVisible: () => called += 1)),
                        behavior: HitTestBehavior.Opaque,
                        child: new SizedBox(height: 100.0, width: 100.0))))));

        tester.Tap(Find.ByKey(tapTarget));
        tester.Pump(); // start animation
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("hello"));
        Assert.Equal(1, called);
    }

    [Fact(DisplayName = "Snackbar does not call onVisible when it is queued")]
    public void SnackbarDoesNotCallOnVisibleWhenItIsQueued()
    {
        using FrameworkDartTester tester = CreateTester();
        var tapTarget = new ValueKey<string>("tap-target");
        int called = 0;
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        key: tapTarget,
                        onTap: () =>
                        {
                            ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                content: new Text("hello"),
                                duration: TimeSpan.FromSeconds(1),
                                onVisible: () => called += 1));
                            ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                content: new Text("hello 2"),
                                duration: TimeSpan.FromSeconds(1),
                                onVisible: () => called += 1));
                        },
                        behavior: HitTestBehavior.Opaque,
                        child: new SizedBox(height: 100.0, width: 100.0))))));

        tester.Tap(Find.ByKey(tapTarget));
        tester.Pump(); // start animation
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("hello"));
        Assert.Equal(1, called);
    }

    [Theory(
        DisplayName = "SnackBar position $behavior should align SnackBar with the bottom of Scaffold when "
            + "Scaffold has no other elements")]
    [InlineData(SnackBarBehavior.Fixed)]
    [InlineData(SnackBarBehavior.Floating)]
    public void SnackBarPositionBehaviorAlignSnackBarWithBottomScaffoldScaffoldHasNoOtherElem(SnackBarBehavior behavior)
    {
        using FrameworkDartTester tester = CreateTester();
        var snackBar = new SnackBar(content: new Text("SnackBar text"), behavior: behavior);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Container())));

        ScaffoldMessengerState scaffoldMessengerState =
            tester.State<ScaffoldMessengerState>(Find.ByType<ScaffoldMessenger>());
        scaffoldMessengerState.ShowSnackBar(snackBar);

        tester.PumpAndSettle(); // Have the SnackBar fully animate out.

        Offset snackBarBottomRight = tester.GetBottomRight(Find.ByType<SnackBar>());
        Offset scaffoldBottomRight = tester.GetBottomRight(Find.ByType<Scaffold>());

        Assert.Equal(scaffoldBottomRight, snackBarBottomRight);

        Offset snackBarBottomLeft = tester.GetBottomLeft(Find.ByType<SnackBar>());
        Offset scaffoldBottomLeft = tester.GetBottomLeft(Find.ByType<Scaffold>());

        Assert.Equal(scaffoldBottomLeft, snackBarBottomLeft);
    }

    [Theory(
        DisplayName = "SnackBar position $behavior should align SnackBar with the top of BottomNavigationBar "
            + "when Scaffold has no FloatingActionButton")]
    [InlineData(SnackBarBehavior.Fixed)]
    [InlineData(SnackBarBehavior.Floating)]
    public void SnackBarPositionBehaviorAlignSnackBarWithTopBottomNavigationBarScaffoldHasNoF(SnackBarBehavior behavior)
    {
        using FrameworkDartTester tester = CreateTester();
        var snackBar = new SnackBar(content: new Text("SnackBar text"), behavior: behavior);
        var boxKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Container(),
                bottomNavigationBar: new SizedBox(key: boxKey, width: 800, height: 60))));

        ScaffoldMessengerState scaffoldMessengerState =
            tester.State<ScaffoldMessengerState>(Find.ByType<ScaffoldMessenger>());
        scaffoldMessengerState.ShowSnackBar(snackBar);

        tester.PumpAndSettle(); // Have the SnackBar fully animate out.

        Offset snackBarBottomRight = tester.GetBottomRight(Find.ByType<SnackBar>());
        Offset bottomNavigationBarTopRight = tester.GetTopRight(Find.ByKey(boxKey));

        Assert.Equal(bottomNavigationBarTopRight, snackBarBottomRight);

        Offset snackBarBottomLeft = tester.GetBottomLeft(Find.ByType<SnackBar>());
        Offset bottomNavigationBarTopLeft = tester.GetTopLeft(Find.ByKey(boxKey));

        Assert.Equal(bottomNavigationBarTopLeft, snackBarBottomLeft);
    }

    [Fact(DisplayName = "SnackBar position Padding of $SnackBarBehavior.fixed is not consumed by viewInsets")]
    public void SnackBarPositionPaddingOfSnackBarBehaviorFixedIsNotConsumedByViewInsets()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget child = new MaterialApp(
            home: new Scaffold(
                resizeToAvoidBottomInset: false,
                floatingActionButton: new FloatingActionButton(child: new Icon(Icons.Send), onPressed: () => { }),
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("I am a snack bar."),
                            duration: TimeSpan.FromSeconds(2),
                            action: new SnackBarAction(label: "ACTION", onPressed: () => { }),
                            behavior: SnackBarBehavior.Fixed)),
                        child: new Text("X")))));

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(Padding: EdgeInsets.Only(bottom: 20.0)),
            child: child));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle(); // Show snackbar
        Offset initialBottomLeft = tester.GetBottomLeft(Find.ByType<SnackBar>());
        Offset initialBottomRight = tester.GetBottomRight(Find.ByType<SnackBar>());
        // Consume bottom padding - as if by the keyboard opening
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(ViewPadding: EdgeInsets.All(20), ViewInsets: EdgeInsets.All(100)),
            child: child));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle(); // Have the SnackBar fully animate out.

        Offset finalBottomLeft = tester.GetBottomLeft(Find.ByType<SnackBar>());
        Offset finalBottomRight = tester.GetBottomRight(Find.ByType<SnackBar>());

        Assert.Equal(finalBottomLeft, initialBottomLeft);
        Assert.Equal(finalBottomRight, initialBottomRight);
    }

    [Fact(
        DisplayName = "SnackBar position $SnackBarBehavior.fixed should align SnackBar with the bottom of "
            + "Scaffold when Scaffold has a FloatingActionButton")]
    public void SnackBarPositionSnackBarBehaviorFixedAlignSnackBarWithBottomScaffoldScaffoldHasFloatingActionBu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Container(),
                floatingActionButton: new FloatingActionButton(onPressed: () => { }))));

        ScaffoldMessengerState scaffoldMessengerState =
            tester.State<ScaffoldMessengerState>(Find.ByType<ScaffoldMessenger>());
        scaffoldMessengerState.ShowSnackBar(new SnackBar(
            content: new Text("Snackbar text"),
            behavior: SnackBarBehavior.Fixed));

        tester.PumpAndSettle(); // Have the SnackBar fully animate out.

        Offset snackBarBottomRight = tester.GetBottomRight(Find.ByType<SnackBar>());
        Offset scaffoldBottomRight = tester.GetBottomRight(Find.ByType<Scaffold>());

        Assert.Equal(scaffoldBottomRight, snackBarBottomRight);

        Offset snackBarBottomLeft = tester.GetBottomLeft(Find.ByType<SnackBar>());
        Offset scaffoldBottomLeft = tester.GetBottomLeft(Find.ByType<Scaffold>());

        Assert.Equal(scaffoldBottomLeft, snackBarBottomLeft);
    }

    [Fact(
        DisplayName = "SnackBar position $SnackBarBehavior.floating should align SnackBar with the top of "
            + "FloatingActionButton when Scaffold has a FloatingActionButton")]
    public void SnackBarPositionSnackBarBehaviorFloatingAlignSnackBarWithTopFloatingActionButtonScaffoldHasFloa()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                floatingActionButton: new FloatingActionButton(child: new Icon(Icons.Send), onPressed: () => { }),
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("I am a snack bar."),
                            duration: TimeSpan.FromSeconds(2),
                            action: new SnackBarAction(label: "ACTION", onPressed: () => { }),
                            behavior: SnackBarBehavior.Floating)),
                        child: new Text("X"))))));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle(); // Have the SnackBar fully animate out.

        Offset snackBarBottomLeft = tester.GetBottomLeft(Find.ByType<SnackBar>());
        Offset floatingActionButtonTopLeft = tester.GetTopLeft(Find.ByType<FloatingActionButton>());

        // Since padding between the SnackBar and the FAB is created by the SnackBar,
        // the bottom offset of the SnackBar should be equal to the top offset of the FAB
        Assert.Equal(floatingActionButtonTopLeft.Dy, snackBarBottomLeft.Dy);
    }

    [Fact(
        DisplayName = "SnackBar position $SnackBarBehavior.floating should not align SnackBar with the top of "
            + "FloatingActionButton when Scaffold has a FloatingActionButton and "
            + "floatingActionButtonLocation is set to a top position")]
    public void SnackBarPositionSnackBarBehaviorFloatingNotAlignSnackBarWithTopFloatingActionButtonScaffoldHasF()
    {
        using FrameworkDartTester tester = CreateTester();
        void PumpApp(FloatingActionButtonLocation fabLocation) => tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                floatingActionButton: new FloatingActionButton(child: new Icon(Icons.Send), onPressed: () => { }),
                floatingActionButtonLocation: fabLocation,
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("I am a snack bar."),
                            duration: TimeSpan.FromSeconds(2),
                            action: new SnackBarAction(label: "ACTION", onPressed: () => { }),
                            behavior: SnackBarBehavior.Floating)),
                        child: new Text("X"))))));

        List<FloatingActionButtonLocation> topLocations = [
            FloatingActionButtonLocation.StartTop,
            FloatingActionButtonLocation.CenterTop,
            FloatingActionButtonLocation.EndTop,
            FloatingActionButtonLocation.MiniStartTop,
            FloatingActionButtonLocation.MiniCenterTop,
            FloatingActionButtonLocation.MiniEndTop,
        ];

        foreach (FloatingActionButtonLocation location in topLocations)
        {
            PumpApp(fabLocation: location);

            tester.Tap(Find.Text("X"));
            tester.PumpAndSettle(); // Have the SnackBar fully animate out.

            Offset snackBarBottomLeft = tester.GetBottomLeft(Find.ByType<SnackBar>());

            Assert.Equal(600, snackBarBottomLeft.Dy); // Device height is 600.
        }
    }

    [Fact(
        DisplayName = "SnackBar position $SnackBarBehavior.floating should align SnackBar with the top of "
            + "FloatingActionButton when Scaffold has a FloatingActionButton and "
            + "floatingActionButtonLocation is not set to a top position")]
    public void SnackBarPositionSnackBarBehaviorFloatingAlignSnackBarWithTopFloatingActionButtonScaffoldHasFloa2()
    {
        using FrameworkDartTester tester = CreateTester();
        void PumpApp(FloatingActionButtonLocation fabLocation) => tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                floatingActionButton: new FloatingActionButton(child: new Icon(Icons.Send), onPressed: () => { }),
                floatingActionButtonLocation: fabLocation,
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("I am a snack bar."),
                            duration: TimeSpan.FromSeconds(2),
                            action: new SnackBarAction(label: "ACTION", onPressed: () => { }),
                            behavior: SnackBarBehavior.Floating)),
                        child: new Text("X"))))));

        List<FloatingActionButtonLocation> nonTopLocations = [
            FloatingActionButtonLocation.StartDocked,
            FloatingActionButtonLocation.StartFloat,
            FloatingActionButtonLocation.CenterDocked,
            FloatingActionButtonLocation.CenterFloat,
            FloatingActionButtonLocation.EndContained,
            FloatingActionButtonLocation.EndDocked,
            FloatingActionButtonLocation.EndFloat,
            FloatingActionButtonLocation.MiniStartDocked,
            FloatingActionButtonLocation.MiniStartFloat,
            FloatingActionButtonLocation.MiniCenterDocked,
            FloatingActionButtonLocation.MiniCenterFloat,
            FloatingActionButtonLocation.MiniEndDocked,
            FloatingActionButtonLocation.MiniEndFloat,
            // Regression test related to https://github.com/flutter/flutter/pull/131303.
            new CustomFloatingActionButtonLocation(),
        ];

        foreach (FloatingActionButtonLocation location in nonTopLocations)
        {
            PumpApp(fabLocation: location);

            tester.Tap(Find.Text("X"));
            tester.PumpAndSettle(); // Have the SnackBar fully animate out.

            Offset snackBarBottomLeft = tester.GetBottomLeft(Find.ByType<SnackBar>());
            Offset floatingActionButtonTopLeft = tester.GetTopLeft(Find.ByType<FloatingActionButton>());

            // Since padding between the SnackBar and the FAB is created by the SnackBar,
            // the bottom offset of the SnackBar should be equal to the top offset of the FAB
            Assert.Equal(floatingActionButtonTopLeft.Dy, snackBarBottomLeft.Dy);
        }
    }

    [Fact(
        DisplayName = "SnackBar position $SnackBarBehavior.fixed should align SnackBar with the top of "
            + "BottomNavigationBar when Scaffold has a BottomNavigationBar and FloatingActionButton")]
    public void SnackBarPositionSnackBarBehaviorFixedAlignSnackBarWithTopBottomNavigationBarScaffoldHasBottomNa()
    {
        using FrameworkDartTester tester = CreateTester();
        var boxKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Container(),
                bottomNavigationBar: new SizedBox(key: boxKey, width: 800, height: 60),
                floatingActionButton: new FloatingActionButton(onPressed: () => { }))));

        ScaffoldMessengerState scaffoldMessengerState =
            tester.State<ScaffoldMessengerState>(Find.ByType<ScaffoldMessenger>());
        scaffoldMessengerState.ShowSnackBar(new SnackBar(
            content: new Text("SnackBar text"),
            behavior: SnackBarBehavior.Fixed));

        tester.PumpAndSettle(); // Have the SnackBar fully animate out.

        Offset snackBarBottomRight = tester.GetBottomRight(Find.ByType<SnackBar>());
        Offset bottomNavigationBarTopRight = tester.GetTopRight(Find.ByKey(boxKey));

        Assert.Equal(bottomNavigationBarTopRight, snackBarBottomRight);

        Offset snackBarBottomLeft = tester.GetBottomLeft(Find.ByType<SnackBar>());
        Offset bottomNavigationBarTopLeft = tester.GetTopLeft(Find.ByKey(boxKey));

        Assert.Equal(bottomNavigationBarTopLeft, snackBarBottomLeft);
    }

    [Fact(
        DisplayName = "SnackBar position $SnackBarBehavior.floating should align SnackBar with the top of "
            + "FloatingActionButton when Scaffold has BottomNavigationBar and FloatingActionButton")]
    public void SnackBarPositionSnackBarBehaviorFloatingAlignSnackBarWithTopFloatingActionButtonScaffoldHasBott()
    {
        using FrameworkDartTester tester = CreateTester();
        var boxKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Container(),
                bottomNavigationBar: new SizedBox(key: boxKey, width: 800, height: 60),
                floatingActionButton: new FloatingActionButton(onPressed: () => { }))));

        ScaffoldMessengerState scaffoldMessengerState =
            tester.State<ScaffoldMessengerState>(Find.ByType<ScaffoldMessenger>());
        scaffoldMessengerState.ShowSnackBar(new SnackBar(
            content: new Text("SnackBar text"),
            behavior: SnackBarBehavior.Floating));

        tester.PumpAndSettle(); // Have the SnackBar fully animate out.

        Offset snackBarBottomRight = tester.GetBottomRight(Find.ByType<SnackBar>());
        Offset fabTopRight = tester.GetTopRight(Find.ByType<FloatingActionButton>());

        Assert.Equal(fabTopRight.Dy, snackBarBottomRight.Dy);
    }

    [Fact(
        DisplayName = "SnackBar position $SnackBarBehavior.floating should align SnackBar with the top of "
            + "BottomNavigationBar when Scaffold has both BottomNavigationBar and FloatingActionButton "
            + "and BottomNavigationBar.top is higher than FloatingActionButton.top")]
    public void SnackBarPositionSnackBarBehaviorFloatingAlignSnackBarWithTopBottomNavigationBarScaffoldHasBothB()
    {
        using FrameworkDartTester tester = CreateTester();
        var boxKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Container(),
                bottomNavigationBar: new SizedBox(key: boxKey, width: 800, height: 200),
                floatingActionButton: new FloatingActionButton(onPressed: () => { }),
                floatingActionButtonLocation: FloatingActionButtonLocation.EndContained)));

        ScaffoldMessengerState scaffoldMessengerState =
            tester.State<ScaffoldMessengerState>(Find.ByType<ScaffoldMessenger>());
        scaffoldMessengerState.ShowSnackBar(new SnackBar(
            content: new Text("SnackBar text"),
            behavior: SnackBarBehavior.Floating));

        tester.PumpAndSettle(); // Have the SnackBar fully animate out.

        Offset snackBarBottomRight = tester.GetBottomRight(Find.ByType<SnackBar>());
        Offset fabTopRight = tester.GetTopRight(Find.ByType<FloatingActionButton>());
        Offset navBarTopRight = tester.GetTopRight(Find.ByKey(boxKey));

        // Test the top of the navigation bar is higher than the top of the floating action button.
        Assert.True(fabTopRight.Dy > navBarTopRight.Dy);

        Assert.Equal(navBarTopRight.Dy, snackBarBottomRight.Dy);
    }

    private void OpenFloatingSnackBar(FrameworkDartTester tester)
    {
        ScaffoldMessengerState scaffoldMessengerState =
            tester.State<ScaffoldMessengerState>(Find.ByType<ScaffoldMessenger>());
        scaffoldMessengerState.ShowSnackBar(new SnackBar(
            content: new Text("SnackBar text"),
            behavior: SnackBarBehavior.Floating));
        tester.PumpAndSettle(); // Have the SnackBar fully animate out.
    }

    private const string OffScreenMessage =
        "Floating SnackBar presented off screen.\n"
        + "A SnackBar with behavior property set to SnackBarBehavior.floating is fully or partially off screen "
        + "because some or all the widgets provided to Scaffold.floatingActionButton, "
        + "Scaffold.persistentFooterButtons and Scaffold.bottomNavigationBar take up too much vertical "
        + "space.\n"
        + "Consider constraining the size of these widgets to allow room for the SnackBar to be visible.";

    [DebugOnlyFact(
        DisplayName = "SnackBar position Snackbar with SnackBarBehavior.floating will assert when offset too "
            + "high by a large Scaffold.floatingActionButton")]
    public void SnackBarPositionSnackbarWithSnackBarBehaviorFloatingWillAssertOffsetTooHighByLargeScaffoldFloat()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/84263
        void Boilerplate(double? fabHeight) => tester.PumpWidget(new MaterialApp(
            home: new Scaffold(floatingActionButton: new Container(height: fabHeight))));

        // Run once with a visible SnackBar to compute the empty space above SnackBar.
        const double mediumFabHeight = 100;
        Boilerplate(fabHeight: mediumFabHeight);
        OpenFloatingSnackBar(tester);
        Assert.Null(tester.TakeException());
        double spaceAboveSnackBar = tester.GetTopLeft(Find.ByType<SnackBar>()).Dy;

        // Run with the Snackbar fully off screen.
        Boilerplate(fabHeight: spaceAboveSnackBar + mediumFabHeight * 2);
        OpenFloatingSnackBar(tester);
        var exception = (AssertionError)tester.TakeException()!;
        Assert.Equal(OffScreenMessage, exception.Message);

        // Run with the Snackbar partially off screen.
        Boilerplate(fabHeight: spaceAboveSnackBar + mediumFabHeight + 10);
        OpenFloatingSnackBar(tester);
        exception = (AssertionError)tester.TakeException()!;
        Assert.Equal(OffScreenMessage, exception.Message);

        // Run with the Snackbar fully visible right on the top of the screen.
        Boilerplate(fabHeight: spaceAboveSnackBar + mediumFabHeight);
        OpenFloatingSnackBar(tester);
        Assert.Null(tester.TakeException());
    }

    [DebugOnlyFact(
        DisplayName = "SnackBar position Material2 - Snackbar with SnackBarBehavior.floating will assert when "
            + "offset too high by a large Scaffold.persistentFooterButtons")]
    public void SnackBarPositionMaterial2SnackbarWithSnackBarBehaviorFloatingWillAssertOffsetTooHighByLargeScaf()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/84263
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(persistentFooterButtons: [new SizedBox(height: 1000)])));

        OpenFloatingSnackBar(tester);
        tester.PumpAndSettle(); // Have the SnackBar fully animate out.

        var exception = (AssertionError)tester.TakeException()!;
        Assert.Equal(OffScreenMessage, exception.Message);
    }

    [DebugOnlyFact(
        DisplayName = "SnackBar position Material3 - Snackbar with SnackBarBehavior.floating will assert when "
            + "offset too high by a large Scaffold.persistentFooterButtons")]
    public void SnackBarPositionMaterial3SnackbarWithSnackBarBehaviorFloatingWillAssertOffsetTooHighByLargeScaf()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/84263
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(persistentFooterButtons: [new SizedBox(height: 1000)])));

        FlutterExceptionHandler? handler = FlutterError.OnError;
        List<string> errorMessages = [];
        FlutterError.OnError = details => errorMessages.Add(details.ExceptionAsString());
        AddTearDown(() => FlutterError.OnError = handler);

        OpenFloatingSnackBar(tester);
        tester.PumpAndSettle(); // Have the SnackBar fully animate out.

        Assert.True(errorMessages.Contains(OffScreenMessage));
    }

    [DebugOnlyFact(
        DisplayName = "SnackBar position Material2 - Snackbar with SnackBarBehavior.floating will assert when "
            + "offset too high by a large Scaffold.bottomNavigationBar")]
    public void SnackBarPositionMaterial2SnackbarWithSnackBarBehaviorFloatingWillAssertOffsetTooHighByLargeScaf2()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/84263
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(bottomNavigationBar: new SizedBox(height: 1000))));

        OpenFloatingSnackBar(tester);
        tester.PumpAndSettle(); // Have the SnackBar fully animate out.
        var exception = (AssertionError)tester.TakeException()!;
        Assert.Equal(OffScreenMessage, exception.Message);
    }

    [DebugOnlyFact(
        DisplayName = "SnackBar position Material3 - Snackbar with SnackBarBehavior.floating will assert when "
            + "offset too high by a large Scaffold.bottomNavigationBar")]
    public void SnackBarPositionMaterial3SnackbarWithSnackBarBehaviorFloatingWillAssertOffsetTooHighByLargeScaf2()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/84263
        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new SizedBox(height: 1000))));

        FlutterExceptionHandler? handler = FlutterError.OnError;
        List<string> errorMessages = [];
        FlutterError.OnError = details => errorMessages.Add(details.ExceptionAsString());
        AddTearDown(() => FlutterError.OnError = handler);

        OpenFloatingSnackBar(tester);
        tester.PumpAndSettle(); // Have the SnackBar fully animate out.

        Assert.True(errorMessages.Contains(OffScreenMessage));
    }

    [Fact(
        DisplayName = "SnackBar position SnackBar has correct end padding when it contains an action with fixed "
            + "behavior")]
    public void SnackBarPositionSnackBarHasCorrectEndPaddingWhenItContainsAnActionWithFixedBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("Some content"),
                            behavior: SnackBarBehavior.Fixed,
                            action: new SnackBarAction(label: "ACTION", onPressed: () => { }))),
                        child: new Text("X"))))));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Offset snackBarTopRight = tester.GetTopRight(Find.ByType<SnackBar>());
        Offset actionTopRight = tester.GetTopRight(Find.ByType<SnackBarAction>());

        Assert.Equal(12.0, snackBarTopRight.Dx - actionTopRight.Dx);
    }

    [Fact(
        DisplayName = "SnackBar position SnackBar has correct end padding when it contains an action with "
            + "floating behavior")]
    public void SnackBarPositionSnackBarHasCorrectEndPaddingWhenItContainsAnActionWithFloatingBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("Some content"),
                            behavior: SnackBarBehavior.Floating,
                            action: new SnackBarAction(label: "ACTION", onPressed: () => { }))),
                        child: new Text("X"))))));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();
        Offset snackBarTopRight = tester.GetTopRight(Find.ByType<SnackBar>());
        Offset actionTopRight = tester.GetTopRight(Find.ByType<SnackBarAction>());

        // button margin + horizontal scaffold outside margin
        Assert.Equal(8.0 + 15.0, snackBarTopRight.Dx - actionTopRight.Dx);
    }

    [Fact(
        DisplayName = "SnackBar position Material3 - Floating snackbar with custom width is centered when text "
            + "direction is rtl")]
    public void SnackBarPositionMaterial3FloatingSnackbarWithCustomWidthIsCenteredWhenTextDirectionIsRtl()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/140125.
        const double customWidth = 400.0;
        tester.PumpWidget(new MaterialApp(
            home: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new Scaffold(
                    body: new Builder(
                        builder: context => new GestureDetector(
                            onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                behavior: SnackBarBehavior.Floating,
                                width: customWidth,
                                content: new Text("Feeling super snackish"))),
                            child: new Text("X")))))));

        tester.Tap(Find.Text("X"));
        tester.Pump(); // Start animation.
        tester.Pump(TimeSpan.FromMilliseconds(750));

        Finder materialFinder = Find.Descendant(
            of: Find.ByType<SnackBar>(),
            matching: Find.ByType<Material.Material>());
        Offset snackBarBottomLeft = tester.GetBottomLeft(materialFinder);
        Offset snackBarBottomRight = tester.GetBottomRight(materialFinder);
        Assert.Equal((800 - customWidth) / 2, snackBarBottomLeft.Dx); // Device width is 800.
        Assert.Equal((800 + customWidth) / 2, snackBarBottomRight.Dx); // Device width is 800.
    }

    [Fact(
        DisplayName = "SnackBar position Material2 - Floating snackbar with custom width is centered when text "
            + "direction is rtl")]
    public void SnackBarPositionMaterial2FloatingSnackbarWithCustomWidthIsCenteredWhenTextDirectionIsRtl()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/147838.
        const double customWidth = 400.0;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new Scaffold(
                    body: new Builder(
                        builder: context => new GestureDetector(
                            onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                behavior: SnackBarBehavior.Floating,
                                width: customWidth,
                                content: new Text("Feeling super snackish"))),
                            child: new Text("X")))))));

        tester.Tap(Find.Text("X"));
        tester.Pump(); // Start animation.
        tester.Pump(TimeSpan.FromMilliseconds(750));

        Finder materialFinder = Find.Descendant(
            of: Find.ByType<SnackBar>(),
            matching: Find.ByType<Material.Material>());
        Offset snackBarBottomLeft = tester.GetBottomLeft(materialFinder);
        Offset snackBarBottomRight = tester.GetBottomRight(materialFinder);
        Assert.Equal((800 - customWidth) / 2, snackBarBottomLeft.Dx); // Device width is 800.
        Assert.Equal((800 + customWidth) / 2, snackBarBottomRight.Dx); // Device width is 800.
    }

    [Fact(DisplayName = "SnackBars hero across transitions when using ScaffoldMessenger")]
    public void SnackBarsHeroAcrossTransitionsWhenUsingScaffoldMessenger()
    {
        using FrameworkDartTester tester = CreateTester();
        const string snackBarText = "hello snackbar";
        const string firstHeader = "home";
        const string secondHeader = "second";
        var snackTarget = new ValueKey<string>("snack-target");
        var transitionTarget = new ValueKey<string>("transition-target");

        Widget BuildApp() => new MaterialApp(
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/"] = context => new Scaffold(
                    appBar: new AppBar(title: new Text(firstHeader)),
                    body: new Center(
                        child: new ElevatedButton(
                            key: transitionTarget,
                            child: new Text("PUSH"),
                            onPressed: () => Navigator.Of(context).PushNamed("/second"))),
                    floatingActionButton: new FloatingActionButton(
                        key: snackTarget,
                        onPressed: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text(snackBarText))),
                        child: new Text("X"))),
                ["/second"] = context => new Scaffold(appBar: new AppBar(title: new Text(secondHeader))),
            });

        tester.PumpWidget(BuildApp());

        Finds.Nothing(Find.Text(snackBarText));
        Finds.OneWidget(Find.Text(firstHeader));
        Finds.Nothing(Find.Text(secondHeader));

        // Present SnackBar
        tester.Tap(Find.ByKey(snackTarget));
        tester.Pump(); // schedule animation
        Finds.OneWidget(Find.Text(snackBarText));
        tester.Pump(); // begin animation
        Finds.OneWidget(Find.Text(snackBarText));
        tester.Pump(TimeSpan.FromMilliseconds(750));
        Finds.OneWidget(Find.Text(snackBarText));
        // Push new route
        tester.Tap(Find.ByKey(transitionTarget));
        tester.Pump();
        Finds.OneWidget(Find.Text(snackBarText));
        Finds.OneWidget(Find.Text(firstHeader));
        Finds.OneWidget(Find.Text(secondHeader, skipOffstage: false));
        tester.Pump();
        Finds.OneWidget(Find.Text(snackBarText));
        Finds.OneWidget(Find.Text(firstHeader));
        Finds.OneWidget(Find.Text(secondHeader));
        tester.Pump(TimeSpan.FromMilliseconds(1500));
        Finds.OneWidget(Find.Text(snackBarText));
        Finds.Nothing(Find.Text(firstHeader));
        Finds.OneWidget(Find.Text(secondHeader));
    }

    [Fact(DisplayName = "Should have only one SnackBar during back swipe navigation")]
    public void ShouldHaveOnlyOneSnackBarDuringBackSwipeNavigation()
    {
        using FrameworkDartTester tester = CreateTester();
        const string snackBarText = "hello snackbar";
        var snackTarget = new ValueKey<string>("snack-target");
        var transitionTarget = new ValueKey<string>("transition-target");

        Widget BuildApp()
        {
            var pageTransitionTheme = new PageTransitionsTheme(
                builders: Enum.GetValues<TargetPlatform>().ToDictionary(
                    platform => platform,
                    PageTransitionsBuilder (_) => new CupertinoPageTransitionsBuilder()));
            return new MaterialApp(
                theme: new ThemeData(pageTransitionsTheme: pageTransitionTheme),
                initialRoute: "/",
                routes: new Dictionary<string, WidgetBuilder>
                {
                    ["/"] = context => new Scaffold(
                        body: new Center(
                            child: new ElevatedButton(
                                key: transitionTarget,
                                child: new Text("PUSH"),
                                onPressed: () => Navigator.Of(context).PushNamed("/second")))),
                    ["/second"] = context => new Scaffold(
                        floatingActionButton: new FloatingActionButton(
                            key: snackTarget,
                            onPressed: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                content: new Text(snackBarText))),
                            child: new Text("X"))),
                });
        }

        tester.PumpWidget(BuildApp());

        // Transition to second page.
        tester.Tap(Find.ByKey(transitionTarget));
        tester.PumpAndSettle();

        // Present SnackBar
        tester.Tap(Find.ByKey(snackTarget));
        tester.Pump(); // schedule animation
        Finds.OneWidget(Find.Text(snackBarText));
        tester.Pump(); // begin animation
        Finds.OneWidget(Find.Text(snackBarText));
        tester.Pump(TimeSpan.FromMilliseconds(750));
        Finds.OneWidget(Find.Text(snackBarText));

        // Start the gesture at the edge of the screen.
        TestGesture gesture = tester.StartGesture(new Offset(5.0, 200.0), PointerDeviceKind.Touch);
        // Trigger the swipe.
        gesture.MoveBy(new Offset(100.0, 0.0));

        // Back gestures should trigger and draw the hero transition in the very same
        // frame (since the "from" route has already moved to reveal the "to" route).
        tester.Pump();

        // We should have only one SnackBar displayed on the screen.
        Finds.OneWidget(Find.Text(snackBarText));
    }

    [Fact(DisplayName = "ScaffoldMessenger does not duplicate a SnackBar when presenting a MaterialBanner.")]
    public void ScaffoldMessengerDoesNotDuplicateASnackBarWhenPresentingAMaterialBanner()
    {
        using FrameworkDartTester tester = CreateTester();
        var materialBannerTapTarget = new ValueKey<string>("materialbanner-tap-target");
        var snackBarTapTarget = new ValueKey<string>("snackbar-tap-target");
        const string snackBarText = "SnackBar";
        const string materialBannerText = "MaterialBanner";
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Builder(
                    builder: context => new Column(
                        children: [
                            new GestureDetector(
                                key: snackBarTapTarget,
                                onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                    content: new Text(snackBarText))),
                                behavior: HitTestBehavior.Opaque,
                                child: new SizedBox(height: 100.0, width: 100.0)),
                            new GestureDetector(
                                key: materialBannerTapTarget,
                                onTap: () => ScaffoldMessenger.Of(context).ShowMaterialBanner(new MaterialBanner(
                                    content: new Text(materialBannerText),
                                    actions: [
                                        new TextButton(
                                            child: new Text("DISMISS"),
                                            onPressed: () =>
                                                ScaffoldMessenger.Of(context).HideCurrentMaterialBanner()),
                                    ])),
                                behavior: HitTestBehavior.Opaque,
                                child: new SizedBox(height: 100.0, width: 100.0)),
                        ])))));
        tester.Tap(Find.ByKey(snackBarTapTarget));
        tester.Tap(Find.ByKey(materialBannerTapTarget));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text(snackBarText));
        Finds.OneWidget(Find.Text(materialBannerText));
    }

    [Fact(
        DisplayName = "Material2 - ScaffoldMessenger presents SnackBars to only the root Scaffold when "
            + "Scaffolds are nested.")]
    public void Material2ScaffoldMessengerPresentsSnackBarsToOnlyTheRootScaffoldWhenScaffoldsAreNested()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            // https://github.com/flutter/flutter/issues/143616
            debugShowCheckedModeBanner: false,
            home: new Scaffold(
                body: new Scaffold(),
                floatingActionButton: new FloatingActionButton(onPressed: () => { }))));

        ScaffoldMessengerState scaffoldMessengerState =
            tester.State<ScaffoldMessengerState>(Find.ByType<ScaffoldMessenger>());
        scaffoldMessengerState.ShowSnackBar(new SnackBar(
            content: new Text("ScaffoldMessenger"),
            duration: TimeSpan.FromSeconds(2),
            action: new SnackBarAction(label: "ACTION", onPressed: () => { }),
            behavior: SnackBarBehavior.Floating));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByType<SnackBar>());
        // The FloatingActionButton helps us identify which Scaffold has the
        // SnackBar here. Since the outer Scaffold contains a FAB, the SnackBar
        // should be above it. If the inner Scaffold had the SnackBar, it would be
        // overlapping the FAB.
        Offset snackBarTopRight = tester.GetTopRight(Find.ByType<SnackBar>());
        Assert.Equal(465.0, snackBarTopRight.Dy);
    }

    [Fact(
        DisplayName = "Material3 - ScaffoldMessenger presents SnackBars to only the root Scaffold when "
            + "Scaffolds are nested.")]
    public void Material3ScaffoldMessengerPresentsSnackBarsToOnlyTheRootScaffoldWhenScaffoldsAreNested()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                // https://github.com/flutter/flutter/issues/143616
                debugShowCheckedModeBanner: false,
                home: new Scaffold(
                    body: new Scaffold(),
                    floatingActionButton: new FloatingActionButton(onPressed: () => { }))));

        ScaffoldMessengerState scaffoldMessengerState =
            tester.State<ScaffoldMessengerState>(Find.ByType<ScaffoldMessenger>());
        scaffoldMessengerState.ShowSnackBar(new SnackBar(
            content: new Text("ScaffoldMessenger"),
            duration: TimeSpan.FromSeconds(2),
            action: new SnackBarAction(label: "ACTION", onPressed: () => { }),
            behavior: SnackBarBehavior.Floating));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByType<SnackBar>());
        // The FloatingActionButton helps us identify which Scaffold has the
        // SnackBar here. Since the outer Scaffold contains a FAB, the SnackBar
        // should be above it. If the inner Scaffold had the SnackBar, it would be
        // overlapping the FAB.
        Offset snackBarTopRight = tester.GetTopRight(Find.ByType<SnackBar>());
        Assert.Equal(465.0, snackBarTopRight.Dy);
    }

    [Fact(DisplayName = "ScaffoldMessengerState clearSnackBars works as expected")]
    public void ScaffoldMessengerStateClearSnackBarsWorksAsExpected()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> snackBars = ["Hello Snackbar", "Hi Snackbar", "Bye Snackbar"];
        int snackBarCounter = 0;
        var tapTarget = new ValueKey<string>("tap-target");
        GlobalKey<ScaffoldMessengerState> scaffoldMessengerKey = new LabeledGlobalKey<ScaffoldMessengerState>(null);

        tester.PumpWidget(new MaterialApp(
            home: new ScaffoldMessenger(
                key: scaffoldMessengerKey,
                child: new Scaffold(
                    body: new Builder(
                        builder: context => new GestureDetector(
                            key: tapTarget,
                            onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                content: new Text(snackBars[snackBarCounter++]),
                                duration: TimeSpan.FromSeconds(2))),
                            behavior: HitTestBehavior.Opaque,
                            child: new SizedBox(height: 100.0, width: 100.0)))))));
        Finds.Nothing(Find.Text(snackBars[0]));
        Finds.Nothing(Find.Text(snackBars[1]));
        Finds.Nothing(Find.Text(snackBars[2]));
        tester.Tap(Find.ByKey(tapTarget));
        tester.Tap(Find.ByKey(tapTarget));
        tester.Tap(Find.ByKey(tapTarget));
        Finds.Nothing(Find.Text(snackBars[0]));
        Finds.Nothing(Find.Text(snackBars[1]));
        Finds.Nothing(Find.Text(snackBars[2]));
        tester.Pump(); // schedule animation
        Finds.OneWidget(Find.Text(snackBars[0]));
        scaffoldMessengerKey.CurrentState!.ClearSnackBars();
        Finds.OneWidget(Find.Text(snackBars[0]));
        tester.Pump(TimeSpan.FromSeconds(2));
        Finds.Nothing(Find.Text(snackBars[0]));
        Finds.Nothing(Find.Text(snackBars[1]));
        Finds.Nothing(Find.Text(snackBars[2]));
    }

    private Widget DoBuildApp(
        SnackBarBehavior? behavior,
        EdgeInsetsGeometry? margin = null,
        double? width = null,
        double? actionOverflowThreshold = null) => new MaterialApp(
        home: new Scaffold(
            floatingActionButton: new FloatingActionButton(child: new Icon(Icons.Send), onPressed: () => { }),
            body: new Builder(
                builder: context => new GestureDetector(
                    onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                        behavior: behavior,
                        margin: margin,
                        width: width,
                        content: new Text("I am a snack bar."),
                        duration: TimeSpan.FromSeconds(2),
                        action: new SnackBarAction(label: "ACTION", onPressed: () => { }),
                        actionOverflowThreshold: actionOverflowThreshold)),
                    child: new Text("X")))));

    [DebugOnlyFact(DisplayName = "Setting SnackBarBehavior.fixed will still assert for margin")]
    public void SettingSnackBarBehaviorFixedWillStillAssertForMargin()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/84935
        tester.PumpWidget(DoBuildApp(behavior: SnackBarBehavior.Fixed, margin: EdgeInsets.All(8.0)));
        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750));
        var exception = (AssertionError)tester.TakeException()!;
        Assert.Equal(
            "Margin can only be used with floating behavior. SnackBarBehavior.fixed was set in the SnackBar "
                + "constructor.",
            exception.Message);
    }

    [DebugOnlyFact(DisplayName = "Default SnackBarBehavior will still assert for margin")]
    public void DefaultSnackBarBehaviorWillStillAssertForMargin()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/84935
        tester.PumpWidget(DoBuildApp(behavior: null, margin: EdgeInsets.All(8.0)));
        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750));
        var exception = (AssertionError)tester.TakeException()!;
        Assert.Equal(
            "Margin can only be used with floating behavior. SnackBarBehavior.fixed was set by default.",
            exception.Message);
    }

    [DebugOnlyFact(DisplayName = "Setting SnackBarBehavior.fixed will still assert for width")]
    public void SettingSnackBarBehaviorFixedWillStillAssertForWidth()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/84935
        tester.PumpWidget(DoBuildApp(behavior: SnackBarBehavior.Fixed, width: 5.0));
        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750));
        var exception = (AssertionError)tester.TakeException()!;
        Assert.Equal(
            "Width can only be used with floating behavior. SnackBarBehavior.fixed was set in the SnackBar "
                + "constructor.",
            exception.Message);
    }

    [DebugOnlyFact(DisplayName = "Default SnackBarBehavior will still assert for width")]
    public void DefaultSnackBarBehaviorWillStillAssertForWidth()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/84935
        tester.PumpWidget(DoBuildApp(behavior: null, width: 5.0));
        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750));
        var exception = (AssertionError)tester.TakeException()!;
        Assert.Equal(
            "Width can only be used with floating behavior. SnackBarBehavior.fixed was set by default.",
            exception.Message);
    }

    [DebugOnlyTheory(DisplayName = "SnackBar will assert for actionOverflowThreshold outside of 0-1 range")]
    [InlineData(-1.0)]
    [InlineData(-.0001)]
    [InlineData(1.000001)]
    [InlineData(5)]
    public void SnackBarWillAssertForActionOverflowThresholdOutsideOf01Range(double overflowThreshold)
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(DoBuildApp(actionOverflowThreshold: overflowThreshold, behavior: SnackBarBehavior.Fixed));
        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750));

        var exception = (AssertionError)tester.TakeException()!;
        Assert.Equal("Action overflow threshold must be between 0 and 1 inclusive", exception.Message);
    }

    [Fact(DisplayName = "SnackBar has tooltip for Close Button")]
    public void SnackBarHasTooltipForCloseButton()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/143793
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            // https://github.com/flutter/flutter/issues/143616
            debugShowCheckedModeBanner: false,
            home: new Scaffold(
                bottomSheet: new SizedBox(
                    width: 200,
                    height: 50,
                    child: new ColoredBox(color: MaterialColors.Pink)))));

        ScaffoldMessengerState scaffoldMessengerState =
            tester.State<ScaffoldMessengerState>(Find.ByType<ScaffoldMessenger>());
        scaffoldMessengerState.ShowSnackBar(new SnackBar(
            content: new Text("Snackbar with close button"),
            duration: TimeSpan.FromDays(365),
            action: new SnackBarAction(label: "ACTION", onPressed: () => { }),
            behavior: SnackBarBehavior.Floating,
            showCloseIcon: true));
        tester.PumpAndSettle(); // Have the SnackBar fully animate in.

        Finds.OneWidget(Find.ByTooltip(MaterialLocalizations.Of(scaffoldMessengerState.Context).CloseButtonLabel));
    }

    [DebugOnlyFact(DisplayName = "ScaffoldMessenger will alert for snackbars that cannot be presented")]
    public void ScaffoldMessengerWillAlertForSnackbarsThatCannotBePresented()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/103004
        tester.PumpWidget(new MaterialApp(home: new Center()));

        ScaffoldMessengerState scaffoldMessengerState =
            tester.State<ScaffoldMessengerState>(Find.ByType<ScaffoldMessenger>());
        Assert.ThrowsAny<AssertionError>(
            () => scaffoldMessengerState.ShowSnackBar(new SnackBar(content: new Text("SnackBar"))));
    }

    [Fact(DisplayName = "SnackBarAction backgroundColor works as a Color")]
    public void SnackBarActionBackgroundColorWorksAsAColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color backgroundColor = MaterialColors.Blue;

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("I am a snack bar."),
                            duration: TimeSpan.FromSeconds(2),
                            action: new SnackBarAction(
                                backgroundColor: backgroundColor,
                                label: "ACTION",
                                onPressed: () => { }))),
                        child: new Text("Tap"))))));

        tester.Tap(Find.Text("Tap"));
        tester.PumpAndSettle();

        Material.Material materialBeforeDismissed = tester.Widget<Material.Material>(Find.Descendant(
            of: Find.WidgetWithText<TextButton>("ACTION"),
            matching: Find.ByType<Material.Material>()));
        Assert.Equal(backgroundColor, materialBeforeDismissed.Color);

        tester.Tap(Find.Text("ACTION"));
        tester.Pump();

        Material.Material materialAfterDismissed = tester.Widget<Material.Material>(Find.Descendant(
            of: Find.WidgetWithText<TextButton>("ACTION"),
            matching: Find.ByType<Material.Material>()));
        Assert.Equal(MaterialColors.Transparent, materialAfterDismissed.Color);
    }

    [Fact(DisplayName = "SnackBarAction backgroundColor works as a WidgetStateColor")]
    public void SnackBarActionBackgroundColorWorksAsAWidgetStateColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var backgroundColor = WidgetStateColor.ResolveWith(states =>
        {
            if (states.Contains(WidgetState.Disabled))
            {
                return MaterialColors.Blue;
            }

            return MaterialColors.Purple;
        });

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("I am a snack bar."),
                            duration: TimeSpan.FromSeconds(2),
                            action: new SnackBarAction(
                                backgroundColor: backgroundColor,
                                label: "ACTION",
                                onPressed: () => { }))),
                        child: new Text("Tap"))))));

        tester.Tap(Find.Text("Tap"));
        tester.PumpAndSettle();

        Material.Material materialBeforeDismissed = tester.Widget<Material.Material>(Find.Descendant(
            of: Find.WidgetWithText<TextButton>("ACTION"),
            matching: Find.ByType<Material.Material>()));
        Assert.Equal(MaterialColors.Purple, materialBeforeDismissed.Color);

        tester.Tap(Find.Text("ACTION"));
        tester.Pump();

        Material.Material materialAfterDismissed = tester.Widget<Material.Material>(Find.Descendant(
            of: Find.WidgetWithText<TextButton>("ACTION"),
            matching: Find.ByType<Material.Material>()));
        Assert.Equal(MaterialColors.Blue, materialAfterDismissed.Color);
    }

    [Fact(DisplayName = "SnackBarAction disabledBackgroundColor works as expected")]
    public void SnackBarActionDisabledBackgroundColorWorksAsExpected()
    {
        using FrameworkDartTester tester = CreateTester();
        Color backgroundColor = MaterialColors.Blue;
        Color disabledBackgroundColor = MaterialColors.Red;

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("I am a snack bar."),
                            duration: TimeSpan.FromSeconds(2),
                            action: new SnackBarAction(
                                backgroundColor: backgroundColor,
                                disabledBackgroundColor: disabledBackgroundColor,
                                label: "ACTION",
                                onPressed: () => { }))),
                        child: new Text("Tap"))))));

        tester.Tap(Find.Text("Tap"));
        tester.PumpAndSettle();

        Material.Material materialBeforeDismissed = tester.Widget<Material.Material>(Find.Descendant(
            of: Find.WidgetWithText<TextButton>("ACTION"),
            matching: Find.ByType<Material.Material>()));
        Assert.Equal(backgroundColor, materialBeforeDismissed.Color);

        tester.Tap(Find.Text("ACTION"));
        tester.Pump();

        Material.Material materialAfterDismissed = tester.Widget<Material.Material>(Find.Descendant(
            of: Find.WidgetWithText<TextButton>("ACTION"),
            matching: Find.ByType<Material.Material>()));
        Assert.Equal(disabledBackgroundColor, materialAfterDismissed.Color);
    }

    [DebugOnlyFact(
        DisplayName = "SnackBarAction asserts when backgroundColor is a WidgetStateColor and "
            + "disabledBackgroundColor is also provided")]
    public void SnackBarActionAssertsBackgroundColorWidgetStateColorDisabledBackgroundColorAlsoProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        Color backgroundColor = WidgetStateColor.ResolveWith(states =>
        {
            if (states.Contains(WidgetState.Disabled))
            {
                return MaterialColors.Blue;
            }

            return MaterialColors.Purple;
        });
        Color disabledBackgroundColor = MaterialColors.Red;

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("I am a snack bar."),
                            duration: TimeSpan.FromSeconds(2),
                            action: new SnackBarAction(
                                backgroundColor: backgroundColor,
                                disabledBackgroundColor: disabledBackgroundColor,
                                label: "ACTION",
                                onPressed: () => { }))),
                        child: new Text("Tap"))))));

        tester.Tap(Find.Text("Tap"));
        tester.PumpAndSettle();

        Assert.Contains(
            "disabledBackgroundColor must not be provided when background color is a WidgetStateColor",
            ((AssertionError)tester.TakeException()!).ToString());
    }

    [Fact(DisplayName = "SnackBar material applies SnackBar.clipBehavior")]
    public void SnackBarMaterialAppliesSnackBarClipBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Container())));

        ScaffoldMessengerState scaffoldMessengerState =
            tester.State<ScaffoldMessengerState>(Find.ByType<ScaffoldMessenger>());
        scaffoldMessengerState.ShowSnackBar(new SnackBar(content: new Text("I am a snack bar.")));

        tester.PumpAndSettle(); // Have the SnackBar fully animate out.

        Material.Material material = tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<SnackBar>(),
            matching: Find.ByType<Material.Material>()));

        Assert.Equal(Clip.HardEdge, material.ClipBehavior);

        scaffoldMessengerState.HideCurrentSnackBar(); // Hide the SnackBar.

        tester.PumpAndSettle(); // Have the SnackBar fully animate out.

        scaffoldMessengerState.ShowSnackBar(new SnackBar(
            content: new Text("I am a snack bar."),
            clipBehavior: Clip.AntiAlias));

        tester.PumpAndSettle(); // Have the SnackBar fully animate in.

        material = tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<SnackBar>(),
            matching: Find.ByType<Material.Material>()));

        Assert.Equal(Clip.AntiAlias, material.ClipBehavior);
    }

    [Fact(DisplayName = "Tap on button behind snack bar defined by width")]
    public void TapOnButtonBehindSnackBarDefinedByWidth()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.View.PhysicalSize = Size.Square(200);
        tester.View.DevicePixelRatio = 1;
        AddTearDown(() => tester.View.Reset());

        const string buttonText = "Show snackbar";
        const string snackbarContent = "Snackbar";
        const string buttonText2 = "Try press me";

        var completer = new TaskCompletionSource();

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Builder(
                    builder: context => new Column(
                        mainAxisAlignment: MainAxisAlignment.SpaceBetween,
                        crossAxisAlignment: CrossAxisAlignment.Stretch,
                        children: [
                            new ElevatedButton(
                                onPressed: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                    behavior: SnackBarBehavior.Floating,
                                    width: 100,
                                    content: new Text(snackbarContent))),
                                child: new Text(buttonText)),
                            new ElevatedButton(onPressed: () => completer.SetResult(), child: new Text(buttonText2)),
                        ])))));

        tester.Tap(Find.Text(buttonText));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text(snackbarContent));
        tester.TapAt(tester.GetTopLeft(Find.Text(buttonText2)));
        Finds.OneWidget(Find.Text(snackbarContent));

        Assert.True(completer.Task.IsCompleted);
    }

    [Fact(DisplayName = "Tap on button behind snack bar defined by margin")]
    public void TapOnButtonBehindSnackBarDefinedByMargin()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/78537.
        tester.View.PhysicalSize = Size.Square(200);
        tester.View.DevicePixelRatio = 1;
        AddTearDown(() => tester.View.Reset());

        const string buttonText = "Show snackbar";
        const string snackbarContent = "Snackbar";
        const string buttonText2 = "Try press me";

        var completer = new TaskCompletionSource();

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Builder(
                    builder: context => new Column(
                        mainAxisAlignment: MainAxisAlignment.SpaceBetween,
                        crossAxisAlignment: CrossAxisAlignment.Stretch,
                        children: [
                            new ElevatedButton(
                                onPressed: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                    behavior: SnackBarBehavior.Floating,
                                    margin: EdgeInsets.Only(left: 100),
                                    content: new Text(snackbarContent))),
                                child: new Text(buttonText)),
                            new ElevatedButton(onPressed: () => completer.SetResult(), child: new Text(buttonText2)),
                        ])))));

        tester.Tap(Find.Text(buttonText));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text(snackbarContent));
        tester.TapAt(tester.GetTopLeft(Find.Text(buttonText2)));
        Finds.OneWidget(Find.Text(snackbarContent));

        Assert.True(completer.Task.IsCompleted);
    }

    [Fact(DisplayName = "Can't tap on button behind snack bar defined by margin and HitTestBehavior.opaque")]
    public void CantTapOnButtonBehindSnackBarDefinedByMarginAndHitTestBehaviorOpaque()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/78537.
        tester.View.PhysicalSize = Size.Square(200);
        tester.View.DevicePixelRatio = 1;
        AddTearDown(() => tester.View.Reset());

        const string buttonText = "Show snackbar";
        const string snackbarContent = "Snackbar";
        const string buttonText2 = "Try press me";

        var completer = new TaskCompletionSource();

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Builder(
                    builder: context => new Column(
                        mainAxisAlignment: MainAxisAlignment.SpaceBetween,
                        crossAxisAlignment: CrossAxisAlignment.Stretch,
                        children: [
                            new ElevatedButton(
                                onPressed: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                    hitTestBehavior: HitTestBehavior.Opaque,
                                    behavior: SnackBarBehavior.Floating,
                                    margin: EdgeInsets.Only(left: 100),
                                    content: new Text(snackbarContent))),
                                child: new Text(buttonText)),
                            new ElevatedButton(onPressed: () => completer.SetResult(), child: new Text(buttonText2)),
                        ])))));

        tester.Tap(Find.Text(buttonText));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text(snackbarContent));
        tester.TapAt(tester.GetTopLeft(Find.Text(buttonText2)));
        Finds.OneWidget(Find.Text(snackbarContent));

        Assert.False(completer.Task.IsCompleted);
    }

    [Fact(DisplayName = "Action text button uses correct overlay color")]
    public void ActionTextButtonUsesCorrectOverlayColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("I am a snack bar."),
                            action: new SnackBarAction(label: "ACTION", onPressed: () => { }))),
                        child: new Text("X"))))));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        ButtonStyle? actionButtonStyle = tester.Widget<TextButton>(Find.WidgetWithText<TextButton>("ACTION")).Style;
        Assert.Equal(
            theme.ColorScheme.InversePrimary.WithOpacity(0.08),
            actionButtonStyle?.OverlayColor?.Resolve(new HashSet<WidgetState> { WidgetState.Hovered }));
    }

    [Fact(DisplayName = "Can interact with widgets behind SnackBar when insetPadding is set in SnackBarThemeData")]
    public void CanInteractWithWidgetsBehindSnackBarWhenInsetPaddingIsSetInSnackBarThemeData()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/148566.
        tester.View.PhysicalSize = Size.Square(200);
        tester.View.DevicePixelRatio = 1;
        AddTearDown(() => tester.View.Reset());

        const string buttonText = "Show snackbar";
        const string snackbarContent = "Snackbar";
        const string buttonText2 = "Try press me";

        var completer = new TaskCompletionSource();

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(snackBarTheme: new SnackBarThemeData(insetPadding: EdgeInsets.Only(left: 100))),
            home: new Scaffold(
                body: new Builder(
                    builder: context => new Column(
                        mainAxisAlignment: MainAxisAlignment.SpaceBetween,
                        crossAxisAlignment: CrossAxisAlignment.Stretch,
                        children: [
                            new ElevatedButton(
                                onPressed: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                    behavior: SnackBarBehavior.Floating,
                                    content: new Text(snackbarContent))),
                                child: new Text(buttonText)),
                            new ElevatedButton(onPressed: () => completer.SetResult(), child: new Text(buttonText2)),
                        ])))));

        tester.Tap(Find.Text(buttonText));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text(snackbarContent));
        tester.TapAt(tester.GetTopLeft(Find.Text(buttonText2)));
        Finds.OneWidget(Find.Text(snackbarContent));

        Assert.True(completer.Task.IsCompleted);
    }

    [Fact(DisplayName = "Setting persist to true prevents timeout")]
    public void SettingPersistToTruePreventsTimeout()
    {
        using FrameworkDartTester tester = CreateTester();
        const string buttonText = "Show snackbar";
        const string snackbarContent = "Snackbar";

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Builder(
                    builder: context => new ElevatedButton(
                        onPressed: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            duration: TimeSpan.FromSeconds(1),
                            persist: true,
                            showCloseIcon: true,
                            content: new Text(snackbarContent))),
                        child: new Text(buttonText))))));

        tester.Tap(Find.Text(buttonText));
        tester.Pump(TimeSpan.FromMilliseconds(750));
        // The snackbar shows up before the timeout.
        Finds.OneWidget(Find.Text(snackbarContent));

        tester.Pump(TimeSpan.FromMilliseconds(1500));
        tester.PumpAndSettle();
        // The snackbar is still there after the timeout.
        Finds.OneWidget(Find.Text(snackbarContent));

        tester.Tap(Find.ByIcon(Icons.Close));
        tester.PumpAndSettle();
        // The snackbar is dismissed.
        Finds.Nothing(Find.Text(snackbarContent));
    }

    [Fact(DisplayName = "Setting persist to false so snackbar auto dismisses")]
    public void SettingPersistToFalseSoSnackbarAutoDismisses()
    {
        using FrameworkDartTester tester = CreateTester();
        const string buttonText = "Show";
        const string snackbarContent = "SnackbarContent";

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Builder(
                    builder: context => new ElevatedButton(
                        onPressed: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            duration: TimeSpan.FromSeconds(1),
                            persist: false,
                            showCloseIcon: true,
                            content: new Text(snackbarContent))),
                        child: new Text(buttonText))))));

        tester.Tap(Find.ByType<ElevatedButton>());
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(750));
        // The snackbar shows up before the timeout.
        Finds.OneWidget(Find.Text(snackbarContent));

        tester.Pump(TimeSpan.FromMilliseconds(1500));
        tester.PumpAndSettle();
        // The snackbar auto dismisses after the timeout.
        Finds.Nothing(Find.Text(snackbarContent));
    }

    [Fact(DisplayName = "Setting persist to false overrides accessibleNavigation")]
    public void SettingPersistToFalseOverridesAccessibleNavigation()
    {
        using FrameworkDartTester tester = CreateTester();
        const string buttonText = "Show";
        const string snackbarContent = "SnackbarContent";

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(AccessibleNavigation: true),
            child: new MaterialApp(
                home: new Scaffold(
                    body: new Builder(
                        builder: context => new ElevatedButton(
                            onPressed: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                duration: TimeSpan.FromSeconds(1),
                                persist: false,
                                action: new SnackBarAction(label: "Action", onPressed: () => { }),
                                content: new Text(snackbarContent))),
                            child: new Text(buttonText)))))));

        tester.Tap(Find.ByType<ElevatedButton>());
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text(snackbarContent));

        tester.Pump(TimeSpan.FromSeconds(10));
        tester.PumpAndSettle();
        // The snackbar auto dismisses after the timeout.
        Finds.Nothing(Find.Text(snackbarContent));
    }

    [Fact(DisplayName = "SnackBarAction does not crash at zero area")]
    public void SnackBarActionDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Center(child: SizedBox.Shrink(child: new SnackBarAction(label: "X", onPressed: () => { })))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<SnackBarAction>()));
    }

    [Fact(DisplayName = "SnackBar action overflow calculation respects MediaQuery textScaler")]
    public void SnackBarActionOverflowCalculationRespectsMediaQueryTextScaler()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildSnackBar(TextScaler textScaler) => new MaterialApp(
            home: new MediaQuery(
                data: new MediaQueryData(Size: new Size(800, 600), TextScaler: textScaler),
                child: new Scaffold(
                    body: new Builder(
                        builder: context => new GestureDetector(
                            onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                content: new Text("Message"),
                                action: new SnackBarAction(label: "Action Label", onPressed: () => { }))),
                            child: new Text("Show"))))));

        // With no scaling, the action label fits on the same row as content.
        tester.PumpWidget(BuildSnackBar(textScaler: TextScaler.NoScaling));
        tester.Tap(Find.Text("Show"));
        tester.PumpAndSettle();

        Offset actionTopLeft1 = tester.GetTopLeft(Find.Text("Action Label"));
        // Action and content are on the same line (action is not below content).
        Assert.True(actionTopLeft1.Dy <= tester.GetBottomLeft(Find.Text("Message")).Dy);

        ScaffoldMessenger.Of(tester.Element(Find.Text("Show"))).ClearSnackBars();
        tester.PumpAndSettle();

        // With a large text scaler, the action button width is scaled up and overflows
        // to a separate row below the content.
        tester.PumpWidget(BuildSnackBar(textScaler: TextScaler.Linear(3.0)));
        tester.Tap(Find.Text("Show"));
        tester.PumpAndSettle();

        Offset contentBottomLeft2 = tester.GetBottomLeft(Find.Text("Message"));
        Offset actionTopLeft2 = tester.GetTopLeft(Find.Text("Action Label"));
        // Action overflows and is positioned below the content text.
        Assert.True(actionTopLeft2.Dy >= contentBottomLeft2.Dy);
    }

    [Fact(DisplayName = "SnackBar does not allocate 40% empty space on right when action overflows")]
    public void SnackBarDoesNotAllocate40EmptySpaceOnRightWhenActionOverflows()
    {
        using FrameworkDartTester tester = CreateTester();
        const double screenWidth = 500.0;
        tester.View.PhysicalSize = new Size(screenWidth, 800.0);
        tester.View.DevicePixelRatio = 1.0;
        AddTearDown(() => tester.View.Reset());

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new SizedBox(key: new ValueKey<string>("content"), height: 20),
                            action: new SnackBarAction(label: "Overflow Action", onPressed: () => { }),
                            actionOverflowThreshold: 0.1)),
                        child: new Text("Show"))))));

        tester.Tap(Find.Text("Show"));
        tester.PumpAndSettle();

        // In unfixed code, when the action overflowed to a second row, a SizedBox(width: snackBarWidth * 0.4)
        // was placed next to the content Expanded widget in the first row, reserving 40% empty space on the right
        // (188px).
        // The content is now given standard horizontalPadding on the right (24px) instead of 40% empty space.
        // For screenWidth = 500, horizontalPadding = 24 on start and end, the content width is 452px (500 - 24 -
        // 24).
        Assert.Equal(452.0, tester.GetSize(Find.ByKey(new ValueKey<string>("content"))).Width);
        Assert.Equal(screenWidth - 24.0, tester.GetTopRight(Find.ByKey(new ValueKey<string>("content"))).Dx);

        // Verify the spacer SizedBox has width equal to horizontalPadding (24.0), not 40% of snackBarWidth (188.0).
        Row contentRow = tester.Widget<Row>(
            Find.Descendant(of: Find.ByType<SnackBar>(), matching: Find.ByType<Row>()).First);
        Assert.Equal(2, contentRow.Children.Count);
        Assert.IsAssignableFrom<Expanded>(contentRow.Children.First());
        Assert.IsAssignableFrom<SizedBox>(contentRow.Children.Last());
        Assert.Equal(24.0, ((SizedBox)contentRow.Children.Last()).Width);
    }

    [Fact(DisplayName = "SnackBar respects custom padding when action overflows")]
    public void SnackBarRespectsCustomPaddingWhenActionOverflows()
    {
        using FrameworkDartTester tester = CreateTester();
        const double screenWidth = 500.0;
        var customPadding = EdgeInsets.Only(left: 36, right: 48);
        tester.View.PhysicalSize = new Size(screenWidth, 800.0);
        tester.View.DevicePixelRatio = 1.0;
        AddTearDown(() => tester.View.Reset());

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new SizedBox(key: new ValueKey<string>("content"), height: 20),
                            action: new SnackBarAction(label: "Overflow Action", onPressed: () => { }),
                            actionOverflowThreshold: 0.1,
                            padding: customPadding)),
                        child: new Text("Show"))))));

        tester.Tap(Find.Text("Show"));
        tester.PumpAndSettle();

        // When a custom padding is provided, it is applied on both sides by the outer
        // Padding, so no extra spacer is inserted in the content row.
        Row contentRow = tester.Widget<Row>(
            Find.Descendant(of: Find.ByType<SnackBar>(), matching: Find.ByType<Row>()).First);
        Assert.Equal(1, contentRow.Children.Count);
        Assert.IsAssignableFrom<Expanded>(contentRow.Children.Single());

        Assert.Equal(
            screenWidth - customPadding.Horizontal,
            tester.GetSize(Find.ByKey(new ValueKey<string>("content"))).Width);
        Assert.Equal(customPadding.Left, tester.GetTopLeft(Find.ByKey(new ValueKey<string>("content"))).Dx);
        Assert.Equal(
            screenWidth - customPadding.Right,
            tester.GetTopRight(Find.ByKey(new ValueKey<string>("content"))).Dx);
    }

    private sealed class TestMaterialStateColor : WidgetStateColor
    {
        public TestMaterialStateColor() : base(_colorRed)
        {
        }

        private static readonly uint _colorRed = 0xFFF44336;

        private static readonly uint _colorBlue = 0xFF2196F3;

        public override Color Resolve(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Pressed))
            {
                return new Color(_colorBlue);
            }

            return new Color(_colorRed);
        }
    }

    private sealed class CustomFloatingActionButtonLocation : StandardFabLocation
    {
        public override double GetOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
            FabEndOffsetX.GetOffsetX(scaffoldGeometry, adjustment);

        public override double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
            FabFloatOffsetY.GetOffsetY(scaffoldGeometry, adjustment);
    }
}
