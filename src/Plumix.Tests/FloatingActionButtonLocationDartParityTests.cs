using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/lib/src/floating_action_button_location.dart
// Mirrors material-ui-src/test/floating_action_button_location_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class FloatingActionButtonLocationDartParityTests : IDisposable
{
    private const double LeftOffsetX = 44.0;
    private const double CenterOffsetX = 400.0;
    private const double RightOffsetX = 756.0;
    private const double MiniAdjustment = FloatingActionButtonLocation.MiniButtonOffsetAdjustment;
    private const double MiniLeftOffsetX = LeftOffsetX - MiniAdjustment;
    private const double MiniRightOffsetX = RightOffsetX + MiniAdjustment;

    private const double TopOffsetY = 56.0;
    private const double FloatOffsetY = 500.0;
    private const double DockedOffsetY = 544.0;
    private const double ContainedOffsetY = 544.0 + (56.0 / 2);
    private const double MiniFloatOffsetY = FloatOffsetY + MiniAdjustment;

    private static readonly Finder Fab = Find.ByType<FloatingActionButton>();

    private readonly FrameworkDartTester _tester;

    public FloatingActionButtonLocationDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
        // flutter_test: defaultTargetPlatform == android.
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.Android;
        _tester = new FrameworkDartTester(fakeGestureTimers: true);
    }

    public void Dispose()
    {
        _tester.Dispose();
        PlatformDefaults.DebugTargetPlatformOverride = null;
        FocusManager.Instance.ResetForTests();
    }

    private static StandardFabLocation Location(string name) => name switch
    {
        "startTop" => (StandardFabLocation)FloatingActionButtonLocation.StartTop,
        "miniStartTop" => (StandardFabLocation)FloatingActionButtonLocation.MiniStartTop,
        "centerTop" => (StandardFabLocation)FloatingActionButtonLocation.CenterTop,
        "miniCenterTop" => (StandardFabLocation)FloatingActionButtonLocation.MiniCenterTop,
        "endTop" => (StandardFabLocation)FloatingActionButtonLocation.EndTop,
        "miniEndTop" => (StandardFabLocation)FloatingActionButtonLocation.MiniEndTop,
        "startFloat" => (StandardFabLocation)FloatingActionButtonLocation.StartFloat,
        "miniStartFloat" => (StandardFabLocation)FloatingActionButtonLocation.MiniStartFloat,
        "centerFloat" => (StandardFabLocation)FloatingActionButtonLocation.CenterFloat,
        "miniCenterFloat" => (StandardFabLocation)FloatingActionButtonLocation.MiniCenterFloat,
        "endFloat" => (StandardFabLocation)FloatingActionButtonLocation.EndFloat,
        "miniEndFloat" => (StandardFabLocation)FloatingActionButtonLocation.MiniEndFloat,
        "startDocked" => (StandardFabLocation)FloatingActionButtonLocation.StartDocked,
        "miniStartDocked" => (StandardFabLocation)FloatingActionButtonLocation.MiniStartDocked,
        "centerDocked" => (StandardFabLocation)FloatingActionButtonLocation.CenterDocked,
        "miniCenterDocked" => (StandardFabLocation)FloatingActionButtonLocation.MiniCenterDocked,
        "endDocked" => (StandardFabLocation)FloatingActionButtonLocation.EndDocked,
        "miniEndDocked" => (StandardFabLocation)FloatingActionButtonLocation.MiniEndDocked,
        _ => (StandardFabLocation)FloatingActionButtonLocation.EndContained,
    };

    // Dart's `_singleFabScaffold`.
    private void PumpSingleFab(
        FloatingActionButtonLocation location,
        FloatingActionButtonAnimator? animator = null,
        bool mini = false,
        TextDirection textDirection = TextDirection.Ltr)
    {
        _tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false, fontFamily: TestFonts.Ahem),
            home: new Directionality(
                textDirection,
                new Scaffold(
                    appBar: new AppBar(title: new Text("FloatingActionButtonLocation Test.")),
                    bottomNavigationBar: new BottomNavigationBar(items:
                    [
                        new BottomNavigationBarItem(icon: new Icon(Icons.Home), label: "Home"),
                        new BottomNavigationBarItem(icon: new Icon(Icons.School), label: "School"),
                    ]),
                    floatingActionButton: new FloatingActionButton(
                        onPressed: () => { },
                        mini: mini,
                        child: new Icon(Icons.BeachAccess)),
                    floatingActionButtonLocation: location,
                    floatingActionButtonAnimator: animator))));
    }

    private static readonly FloatingActionButton DefaultFab = new(onPressed: null, child: new Text("1"));

    // Dart's `_buildFrame`.
    private void PumpFrame(
        FloatingActionButtonLocation? location = null,
        bool fab = true,
        Widget? listener = null,
        double viewInset = 200.0,
        Widget? bab = null)
    {
        _tester.PumpWidget(new Localizations(
            locale: new Locale("en", "us"),
            delegates: [DefaultWidgetsLocalizations.Delegate, DefaultMaterialLocalizations.Delegate],
            child: new Directionality(
                TextDirection.Ltr,
                new MediaQuery(
                    data: new MediaQueryData(ViewInsets: EdgeInsets.Only(bottom: viewInset)),
                    child: new Scaffold(
                        appBar: new AppBar(title: new Text("FabLocation Test")),
                        floatingActionButtonLocation: location,
                        floatingActionButton: fab ? DefaultFab : null,
                        bottomNavigationBar: bab,
                        body: listener)))));
    }

    private static int Callbacks => SchedulerBinding.Instance.TransientCallbackCount;

    private void SettleTo(double x, double y)
    {
        Assert.True(Callbacks > 0);
        _tester.PumpAndSettle();
        Assert.Equal(0, Callbacks);
        AssertCenter(x, y);
    }

    private void AssertCenter(double x, double y)
    {
        Offset center = _tester.GetCenter(Fab);
        Assert.Equal(x, center.Dx, 3);
        Assert.Equal(y, center.Dy, 3);
    }

    // Dart: every private location overrides `toString`.
    [Fact]
    public void LocationsDescribeThemselves()
    {
        foreach (string name in new[]
                 {
                     "startTop", "miniStartTop", "centerTop", "miniCenterTop", "endTop", "miniEndTop",
                     "startFloat", "miniStartFloat", "centerFloat", "miniCenterFloat", "endFloat", "miniEndFloat",
                     "startDocked", "miniStartDocked", "centerDocked", "miniCenterDocked", "endDocked",
                     "miniEndDocked", "endContained",
                 })
        {
            Assert.Equal($"FloatingActionButtonLocation.{name}", Location(name).ToString());
            Assert.Equal(name.StartsWith("mini", StringComparison.Ordinal), Location(name).IsMini());
        }
    }

    // Flutter: 'still animates motion when the floating action button is null'
    [Fact]
    public void AnimatesMotionWithoutAButton()
    {
        PumpFrame(fab: false);
        Finds.Nothing(Fab);
        Assert.Equal(0, Callbacks);
        PumpFrame(FloatingActionButtonLocation.EndFloat, fab: false);
        Finds.Nothing(Fab);
        Assert.True(Callbacks > 0);
        PumpFrame(FloatingActionButtonLocation.CenterFloat, fab: false);
        Finds.Nothing(Fab);
        Assert.True(Callbacks > 0);
        _tester.PumpAndSettle();
    }

    // Flutter: 'moves fab from center to end and back', 'moves to and from custom-defined positions'
    [Fact]
    public void MovesBetweenLocations()
    {
        PumpFrame(FloatingActionButtonLocation.EndFloat);
        AssertCenter(756.0, 356.0);
        Assert.Equal(0, Callbacks);
        PumpFrame(FloatingActionButtonLocation.CenterFloat);
        SettleTo(400.0, 356.0);
        PumpFrame(FloatingActionButtonLocation.EndFloat);
        SettleTo(756.0, 356.0);
        PumpFrame(new StartTopLocation());
        SettleTo(44.0, 56.0);
        PumpFrame(FloatingActionButtonLocation.CenterFloat);
        SettleTo(400.0, 356.0);
        PumpFrame(new StartTopLocation());
        SettleTo(44.0, 56.0);
    }

    public enum Interruption
    {
        None,
        TowardsStartTop,
        RemoveDuringEntrance,
        MoveDuringEntrance,
    }

    // Flutter: group 'interrupts in-progress animations without jumps'
    [Theory]
    [InlineData(Interruption.None)]
    [InlineData(Interruption.TowardsStartTop)]
    [InlineData(Interruption.RemoveDuringEntrance)]
    [InlineData(Interruption.MoveDuringEntrance)]
    public void InterruptsWithoutJumps(Interruption interruption)
    {
        // The maximum amounts we expect the fab width and height to change during one step of a transition.
        const double maxDelta = 12.5;
        // The maximum amount we expect the fab icon to rotate during one step of a transition.
        const double maxDeltaRotation = 0.09;
        TimeSpan half = FloatingActionButtonConstants.Segue / 2;
        var listener = new GeometryListener();
        Size? previousSize = null;
        List<double>? previousRotations = null;

        void Check()
        {
            Size? size = _tester.State<GeometryListenerState>(Find.ByType<GeometryListener>())
                .Cache.Value?.FloatingActionButtonArea?.Size;
            List<double> rotations = _tester.WidgetList<RotationTransition>(Find.ByType<RotationTransition>())
                .Select(transition => transition.Turns.Value)
                .ToList();
            if (previousSize is { } before && size is { } now)
            {
                Assert.True(Math.Abs(now.Width - before.Width) <= maxDelta, $"width {before} -> {now}");
                Assert.True(Math.Abs(now.Height - before.Height) <= maxDelta, $"height {before} -> {now}");
            }

            if (previousRotations is { Count: > 0 } && rotations.Count > 0
                && previousSize is not null && size is not null)
            {
                Assert.Contains(
                    rotations,
                    rotation => previousRotations.Min(previous => Math.Abs(previous - rotation)) < maxDeltaRotation);
            }

            previousSize = size;
            previousRotations = rotations;
        }

        bool startsEmpty = interruption is Interruption.RemoveDuringEntrance or Interruption.MoveDuringEntrance;
        PumpFrame(
            interruption is Interruption.None or Interruption.MoveDuringEntrance
                ? FloatingActionButtonLocation.EndFloat
                : FloatingActionButtonLocation.CenterFloat,
            fab: !startsEmpty,
            listener: listener);
        _tester.State<GeometryListenerState>(Find.ByType<GeometryListener>()).Geometry!.AddListener(Check);

        switch (interruption)
        {
            case Interruption.None:
                PumpFrame(FloatingActionButtonLocation.CenterFloat, listener: listener);
                break;
            case Interruption.TowardsStartTop:
                PumpFrame(new StartTopLocation(), listener: listener);
                _tester.Pump(half);
                PumpFrame(FloatingActionButtonLocation.EndFloat, listener: listener);
                break;
            case Interruption.RemoveDuringEntrance:
                PumpFrame(FloatingActionButtonLocation.EndFloat, listener: listener);
                _tester.Pump(half);
                PumpFrame(FloatingActionButtonLocation.EndFloat, fab: false, listener: listener);
                break;
            default:
                PumpFrame(FloatingActionButtonLocation.CenterFloat, listener: listener);
                _tester.Pump(half);
                PumpFrame(FloatingActionButtonLocation.EndFloat, listener: listener);
                break;
        }

        _tester.PumpAndSettle();
        Assert.NotNull(previousRotations);
    }

    // Flutter: 'Docked floating action button locations', '... no BAB, small BAB',
    // 'Contained floating action button locations'
    [Fact]
    public void DockedAndContainedLocations()
    {
        SizedBox bab = new(height: 100.0);
        PumpFrame(FloatingActionButtonLocation.EndDocked, bab: bab, viewInset: 0.0);
        AssertCenter(756.0, 500.0);
        PumpFrame(FloatingActionButtonLocation.CenterDocked, bab: bab, viewInset: 0.0);
        _tester.PumpAndSettle();
        AssertCenter(400.0, 500.0);
        PumpFrame(FloatingActionButtonLocation.EndDocked, viewInset: 0.0);
        _tester.PumpAndSettle();
        AssertCenter(756.0, 572.0);
        PumpFrame(FloatingActionButtonLocation.EndDocked, bab: new SizedBox(height: 16.0), viewInset: 0.0);
        AssertCenter(756.0, 572.0);
        PumpFrame(FloatingActionButtonLocation.EndContained, bab: bab, viewInset: 0.0);
        _tester.PumpAndSettle();
        AssertCenter(756.0, 550.0);
    }

    // Flutter: 'Mini-start-top floating action button location'
    [Fact]
    public void MiniStartTopAlignsWithAListTileLeading()
    {
        _tester.PumpWidget(new MaterialApp(home: new Scaffold(
            appBar: new AppBar(),
            floatingActionButton: new FloatingActionButton(onPressed: () => { }, mini: true),
            floatingActionButtonLocation: FloatingActionButtonLocation.MiniStartTop,
            body: new Column(children: [new ListTile(leading: new CircleAvatar())]))));
        AssertCenter(_tester.GetCenter(Find.ByType<CircleAvatar>()).Dx, 56.0);
    }

    // Flutter: 'Start-top / End-top floating action button location LTR / RTL'
    [Theory]
    [InlineData("startTop", TextDirection.Ltr, 16.0)]
    [InlineData("endTop", TextDirection.Rtl, 16.0)]
    [InlineData("startTop", TextDirection.Rtl, 728.0)]
    [InlineData("endTop", TextDirection.Ltr, 728.0)]
    public void TopLocationRect(string name, TextDirection textDirection, double left)
    {
        _tester.PumpWidget(new MaterialApp(home: new Directionality(textDirection, new Scaffold(
            appBar: new AppBar(),
            floatingActionButton: new FloatingActionButton(onPressed: null),
            floatingActionButtonLocation: Location(name)))));
        SameRect(Rect.FromLTWH(left, 28.0, 56.0, 56.0), _tester.GetRect(Fab));
    }

    // Flutter: group 'New Floating Action Button Locations'
    [Theory]
    [InlineData("startTop", LeftOffsetX, TopOffsetY, TextDirection.Ltr)]
    [InlineData("centerTop", CenterOffsetX, TopOffsetY, TextDirection.Ltr)]
    [InlineData("endTop", RightOffsetX, TopOffsetY, TextDirection.Ltr)]
    [InlineData("startFloat", LeftOffsetX, FloatOffsetY, TextDirection.Ltr)]
    [InlineData("centerFloat", CenterOffsetX, FloatOffsetY, TextDirection.Ltr)]
    [InlineData("endFloat", RightOffsetX, FloatOffsetY, TextDirection.Ltr)]
    [InlineData("startDocked", LeftOffsetX, DockedOffsetY, TextDirection.Ltr)]
    [InlineData("centerDocked", CenterOffsetX, DockedOffsetY, TextDirection.Ltr)]
    [InlineData("endDocked", RightOffsetX, DockedOffsetY, TextDirection.Ltr)]
    [InlineData("endContained", RightOffsetX, ContainedOffsetY, TextDirection.Ltr)]
    [InlineData("miniStartTop", MiniLeftOffsetX, TopOffsetY, TextDirection.Ltr)]
    [InlineData("miniEndTop", MiniRightOffsetX, TopOffsetY, TextDirection.Ltr)]
    [InlineData("miniStartFloat", MiniLeftOffsetX, MiniFloatOffsetY, TextDirection.Ltr)]
    [InlineData("miniCenterFloat", CenterOffsetX, MiniFloatOffsetY, TextDirection.Ltr)]
    [InlineData("miniEndFloat", MiniRightOffsetX, MiniFloatOffsetY, TextDirection.Ltr)]
    [InlineData("miniStartDocked", MiniLeftOffsetX, DockedOffsetY, TextDirection.Ltr)]
    [InlineData("miniEndDocked", MiniRightOffsetX, DockedOffsetY, TextDirection.Ltr)]
    [InlineData("endTop", LeftOffsetX, TopOffsetY, TextDirection.Rtl)]
    [InlineData("miniStartFloat", MiniRightOffsetX, MiniFloatOffsetY, TextDirection.Rtl)]
    public void NewLocations(string name, double x, double y, TextDirection textDirection)
    {
        PumpSingleFab(Location(name), textDirection: textDirection);
        AssertCenter(x, y);
    }

    // Flutter: group 'Custom Floating Action Button Locations'
    [Theory]
    [InlineData(TextDirection.Ltr)]
    [InlineData(TextDirection.Rtl)]
    public void CustomLocations(TextDirection textDirection)
    {
        bool ltr = textDirection == TextDirection.Ltr;
        PumpSingleFab(new AlmostEndFloatLocation(), textDirection: textDirection);
        AssertCenter(ltr ? RightOffsetX - 50 : LeftOffsetX + 50, FloatOffsetY);
        PumpSingleFab(new QuarterEndTopLocation(), textDirection: textDirection);
        _tester.PumpAndSettle();
        double near = ltr ? RightOffsetX : LeftOffsetX;
        double far = ltr ? LeftOffsetX : RightOffsetX;
        AssertCenter((near * 0.75) + (far * 0.25), TopOffsetY);
    }

    // Flutter: 'Moves between new locations and new locations', '... and old locations'
    [Fact]
    public void MovesBetweenNewLocations()
    {
        PumpSingleFab(FloatingActionButtonLocation.CenterTop);
        AssertCenter(CenterOffsetX, TopOffsetY);
        PumpSingleFab(FloatingActionButtonLocation.StartFloat);
        SettleTo(LeftOffsetX, FloatOffsetY);
        PumpSingleFab(FloatingActionButtonLocation.StartDocked);
        SettleTo(LeftOffsetX, DockedOffsetY);
        PumpSingleFab(FloatingActionButtonLocation.EndDocked);
        SettleTo(RightOffsetX, DockedOffsetY);
        PumpSingleFab(FloatingActionButtonLocation.CenterFloat);
        SettleTo(CenterOffsetX, FloatOffsetY);
        PumpSingleFab(FloatingActionButtonLocation.CenterTop);
        SettleTo(CenterOffsetX, TopOffsetY);
    }

    // Flutter: 'Moves between new locations and old locations with custom animator'
    [Fact]
    public void MovesWithACustomAnimator()
    {
        var animator = new LinearMovementAnimator();
        var begin = new Offset(CenterOffsetX, TopOffsetY);
        var end = new Offset(RightOffsetX - 50, FloatOffsetY);
        TimeSpan duration = FloatingActionButtonConstants.Segue * 2;
        PumpSingleFab(FloatingActionButtonLocation.CenterTop, animator);
        Assert.Equal(0, Callbacks);
        PumpSingleFab(new AlmostEndFloatLocation(), animator);
        Assert.True(Callbacks > 0);
        foreach (double t in new[] { 0.25, 0.5, 0.75 })
        {
            _tester.Pump(duration * 0.25);
            Offset expected = Offset.Lerp(begin, end, t);
            AssertCenter(expected.Dx, expected.Dy);
        }

        SettleTo(end.Dx, end.Dy);
    }

    // Flutter: 'Animator can be updated'
    [Fact]
    public void AnimatorCanBeUpdated()
    {
        TimeSpan quarter = FloatingActionButtonConstants.Segue * 0.5;
        PumpSingleFab(FloatingActionButtonLocation.StartFloat, FloatingActionButtonAnimator.Scaling);
        Assert.Equal(0, Callbacks);
        Assert.Equal(44.0, _tester.GetCenter(Fab).Dx);
        PumpSingleFab(FloatingActionButtonLocation.EndFloat, FloatingActionButtonAnimator.Scaling);
        Assert.True(_tester.GetTopLeft(Fab).Dx < 16.0);
        _tester.Pump(quarter);
        Assert.True(_tester.GetTopLeft(Fab).Dx > 16.0);
        _tester.Pump(quarter);
        Assert.Equal(756.0, _tester.GetCenter(Fab).Dx, 6);
        Assert.True(_tester.GetTopRight(Fab).Dx < 800 - 16);
        _tester.Pump(quarter);
        Assert.True(_tester.GetTopRight(Fab).Dx < 800 - 16);
        _tester.Pump(quarter);
        Assert.Equal(800.0 - 16.0, _tester.GetTopRight(Fab).Dx, 6);

        var animator = new NoScalingAnimator();
        PumpSingleFab(FloatingActionButtonLocation.StartFloat, animator);
        _tester.Pump(quarter);
        Assert.Equal(756.0, _tester.GetCenter(Fab).Dx, 6);
        Assert.Equal(800.0 - 16.0, _tester.GetTopRight(Fab).Dx, 6);
        _tester.Pump(quarter);
        Assert.Equal(44.0, _tester.GetCenter(Fab).Dx, 6);
        Assert.True(_tester.GetTopLeft(Fab).Dx < 16.0);
    }

    // Dart's `buildTest` of the group 'Locations account for safe interactive areas'.
    private Rect SafeAreaRect(
        FloatingActionButtonLocation location,
        bool mini,
        bool keyboard = false,
        bool resize = true,
        bool bar = false,
        bool sheet = false,
        bool snackBar = false,
        double topPadding = 0.0,
        bool appBar = false)
    {
        Key fabKey = new ValueKey<string>("fab");
        EdgeInsets viewPadding = topPadding > 0.0
            ? EdgeInsets.Only(top: topPadding)
            : EdgeInsets.Only(bottom: 50.0);
        _tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false, fontFamily: TestFonts.Ahem),
            home: new MediaQuery(
                data: new MediaQueryData(
                    Padding: bar ? viewPadding : EdgeInsets.Zero,
                    ViewPadding: viewPadding,
                    ViewInsets: EdgeInsets.Only(bottom: keyboard ? 200.0 : 0.0)),
                child: new Scaffold(
                    resizeToAvoidBottomInset: resize,
                    bottomSheet: sheet
                        ? new SizedBox(height: 100, child: new Center(child: new Text("BottomSheet")))
                        : null,
                    appBar: appBar ? new AppBar(title: new Text("Demo")) : null,
                    bottomNavigationBar: bar
                        ? new BottomNavigationBar(items:
                        [
                            new BottomNavigationBarItem(icon: new Icon(Icons.Star), label: "0"),
                            new BottomNavigationBarItem(icon: new Icon(Icons.StarBorder), label: "1"),
                        ])
                        : null,
                    floatingActionButtonLocation: location,
                    floatingActionButton: new Builder(context => new FloatingActionButton(
                        onPressed: () => ScaffoldMessenger.Of(context)
                            .ShowSnackBar(new SnackBar(content: new Text("Snacky!"))),
                        mini: mini,
                        key: fabKey,
                        child: new Text("FAB")))))));
        if (snackBar)
        {
            _tester.Tap(Find.ByKey(fabKey));
            _tester.PumpAndSettle();
        }

        return _tester.GetRect(Find.ByKey(fabKey));
    }

    private static void SameRect(Rect expected, Rect actual)
    {
        Assert.Equal(expected.Left, actual.Left, 3);
        Assert.Equal(expected.Top, actual.Top, 3);
        Assert.Equal(expected.Right, actual.Right, 3);
        Assert.Equal(expected.Bottom, actual.Bottom, 3);
    }

    // Flutter: `runFloatTests` of the group 'Locations account for safe interactive areas'
    [Theory]
    [InlineData("startFloat", 16.0)]
    [InlineData("miniStartFloat", 12.0)]
    [InlineData("centerFloat", 372.0)]
    [InlineData("miniCenterFloat", 376.0)]
    [InlineData("endFloat", 728.0)]
    [InlineData("miniEndFloat", 740.0)]
    public void FloatLocationsAccountForSafeAreas(string name, double left)
    {
        StandardFabLocation location = Location(name);
        bool mini = location.IsMini();
        double size = mini ? 48.0 : 56.0;
        const double barHeight = 106.0;
        const double keyboardHeight = 200.0;
        Rect regular = Rect.FromLTWH(left, mini ? 490.0 : 478.0, size, size);
        Rect bar = Rect.FromLTWH(left, mini ? 434.0 : 422.0, size, size);
        Rect sheet = Rect.FromLTWH(left, mini ? 480.0 : 472.0, size, size);
        Rect snackBar = regular;

        SameRect(regular, SafeAreaRect(location, mini));
        SameRect(regular.Translate(0.0, 50.0 - keyboardHeight), SafeAreaRect(location, mini, keyboard: true));
        SameRect(regular, SafeAreaRect(location, mini, keyboard: true, resize: false));

        SameRect(bar, SafeAreaRect(location, mini, bar: true));
        SameRect(
            bar.Translate(0.0, -keyboardHeight + barHeight),
            SafeAreaRect(location, mini, keyboard: true, bar: true));
        SameRect(bar, SafeAreaRect(location, mini, keyboard: true, bar: true, resize: false));

        SameRect(sheet.Translate(0.0, -barHeight), SafeAreaRect(location, mini, bar: true, sheet: true));
        SameRect(
            sheet.Translate(0.0, -keyboardHeight),
            SafeAreaRect(location, mini, keyboard: true, bar: true, sheet: true));
        SameRect(
            sheet.Translate(0.0, -barHeight),
            SafeAreaRect(location, mini, keyboard: true, bar: true, sheet: true, resize: false));

        SameRect(sheet, SafeAreaRect(location, mini, sheet: true));
        SameRect(
            sheet.Translate(0.0, -keyboardHeight),
            SafeAreaRect(location, mini, keyboard: true, sheet: true));
        SameRect(sheet, SafeAreaRect(location, mini, keyboard: true, sheet: true, resize: false));

        SameRect(snackBar, SafeAreaRect(location, mini, snackBar: true));
        SameRect(
            snackBar.Translate(0.0, -keyboardHeight + (FloatingActionButtonConstants.Margin / 2)),
            SafeAreaRect(location, mini, keyboard: true, snackBar: true));
    }

    // Flutter: `runDockedTests` of the group 'Locations account for safe interactive areas'
    [Theory]
    [InlineData("startDocked", 16.0)]
    [InlineData("miniStartDocked", 12.0)]
    [InlineData("centerDocked", 372.0)]
    [InlineData("miniCenterDocked", 376.0)]
    [InlineData("endDocked", 728.0)]
    [InlineData("miniEndDocked", 740.0)]
    public void DockedLocationsAccountForSafeAreas(string name, double left)
    {
        StandardFabLocation location = Location(name);
        bool mini = location.IsMini();
        double size = mini ? 48.0 : 56.0;
        const double barHeight = 106.0;
        const double keyboardHeight = 200.0;
        const double margin = FloatingActionButtonConstants.Margin;
        Rect regular = Rect.FromLTWH(left, mini ? 502.0 : 494.0, size, size);
        Rect bar = Rect.FromLTWH(left, mini ? 470.0 : 466.0, size, size);
        Rect sheet = Rect.FromLTWH(left, mini ? 370.0 : 366.0, size, size);
        Rect snackBar = Rect.FromLTWH(left, mini ? 494.0 : 486.0, size, size);

        void AwayFromKeyboard(Rect expected, Rect actual)
        {
            SameRect(expected, actual);
            Assert.True(actual.Bottom < 600.0 - keyboardHeight);
        }

        SameRect(regular, SafeAreaRect(location, mini));
        AwayFromKeyboard(
            regular.Translate(0.0, 50.0 - keyboardHeight - margin),
            SafeAreaRect(location, mini, keyboard: true));
        SameRect(regular, SafeAreaRect(location, mini, keyboard: true, resize: false));

        SameRect(bar, SafeAreaRect(location, mini, bar: true));
        AwayFromKeyboard(
            bar.Translate(0.0, barHeight + (size / 2.0) - keyboardHeight - margin - size),
            SafeAreaRect(location, mini, keyboard: true, bar: true));
        SameRect(bar, SafeAreaRect(location, mini, keyboard: true, bar: true, resize: false));

        SameRect(sheet, SafeAreaRect(location, mini, bar: true, sheet: true));
        AwayFromKeyboard(
            sheet.Translate(0.0, -keyboardHeight + barHeight),
            SafeAreaRect(location, mini, keyboard: true, bar: true, sheet: true));
        SameRect(sheet, SafeAreaRect(location, mini, keyboard: true, bar: true, sheet: true, resize: false));

        SameRect(snackBar, SafeAreaRect(location, mini, snackBar: true));
        SameRect(
            snackBar.Translate(0.0, -barHeight),
            SafeAreaRect(location, mini, bar: true, snackBar: true));
        AwayFromKeyboard(
            snackBar.Translate(0.0, -keyboardHeight),
            SafeAreaRect(location, mini, keyboard: true, snackBar: true));
    }

    // Flutter: `runTopTests` of the group 'Locations account for safe interactive areas'
    [Theory]
    [InlineData("startTop", 16.0)]
    [InlineData("miniStartTop", 12.0)]
    [InlineData("centerTop", 372.0)]
    [InlineData("miniCenterTop", 376.0)]
    [InlineData("endTop", 728.0)]
    [InlineData("miniEndTop", 740.0)]
    public void TopLocationsAccountForSafeAreas(string name, double left)
    {
        StandardFabLocation location = Location(name);
        bool mini = location.IsMini();
        double size = mini ? 48.0 : 56.0;
        SameRect(Rect.FromLTWH(left, 50.0, size, size), SafeAreaRect(location, mini, topPadding: 50.0));
        SameRect(
            Rect.FromLTWH(left, mini ? 32.0 : 28.0, size, size),
            SafeAreaRect(location, mini, topPadding: 50.0, appBar: true));
    }

    // Dart's `_StartTopFloatingActionButtonLocation`.
    private sealed class StartTopLocation : FloatingActionButtonLocation
    {
        public override Offset GetOffset(ScaffoldPrelayoutGeometry scaffoldGeometry)
        {
            double x = scaffoldGeometry.TextDirection == TextDirection.Rtl
                ? scaffoldGeometry.ScaffoldSize.Width
                  - scaffoldGeometry.FloatingActionButtonSize.Width
                  - (Margin + scaffoldGeometry.MinInsets.Right)
                : Margin + scaffoldGeometry.MinInsets.Left;
            return new Offset(
                x,
                scaffoldGeometry.ContentTop - (scaffoldGeometry.FloatingActionButtonSize.Height / 2.0));
        }

        // Dart compares the const instances, which are canonicalized.
        public override bool Equals(object? obj) => obj is StartTopLocation;

        public override int GetHashCode() => 1;
    }

    // Dart's `_AlmostEndFloatFabLocation`.
    private sealed class AlmostEndFloatLocation : StandardFabLocation
    {
        public override double GetOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
            FabEndOffsetX.GetOffsetX(scaffoldGeometry, adjustment)
            + (scaffoldGeometry.TextDirection == TextDirection.Ltr ? -50.0 : 50.0);

        public override double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
            FabFloatOffsetY.GetOffsetY(scaffoldGeometry, adjustment);
    }

    // Dart's `_QuarterEndTopFabLocation`.
    private sealed class QuarterEndTopLocation : StandardFabLocation
    {
        public override double GetOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
            (FabEndOffsetX.GetOffsetX(scaffoldGeometry, adjustment) * 0.75)
            + (((StandardFabLocation)StartFloat).GetOffsetX(scaffoldGeometry, adjustment) * 0.25);

        public override double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
            FabTopOffsetY.GetOffsetY(scaffoldGeometry, adjustment);
    }

    // Dart's `_LinearMovementFabAnimator`.
    private sealed class LinearMovementAnimator : FloatingActionButtonAnimator
    {
        public override Offset GetOffset(Offset begin, Offset end, double progress) =>
            Offset.Lerp(begin, end, progress);

        public override Animation<double> GetScaleAnimation(Animation<double> parent) =>
            new AlwaysStoppedAnimation<double>(1.0);

        public override Animation<double> GetRotationAnimation(Animation<double> parent) =>
            new AlwaysStoppedAnimation<double>(1.0);
    }

    // Dart's `_NoScalingFabAnimator`.
    private sealed class NoScalingAnimator : FloatingActionButtonAnimator
    {
        public override Offset GetOffset(Offset begin, Offset end, double progress) => progress < 0.5 ? begin : end;

        public override Animation<double> GetScaleAnimation(Animation<double> parent) =>
            new AlwaysStoppedAnimation<double>(1.0);

        public override Animation<double> GetRotationAnimation(Animation<double> parent) =>
            new AlwaysStoppedAnimation<double>(1.0);
    }

    // Dart's `_GeometryListener`: Scaffold.GeometryOf's value is only available at paint time, so a painter
    // caches it.
    private sealed class GeometryListener : StatefulWidget
    {
        public override State CreateState() => new GeometryListenerState();
    }

    private sealed class GeometryListenerState : State<GeometryListener>
    {
        public IValueListenable<ScaffoldGeometry>? Geometry { get; private set; }

        public GeometryCachePainter Cache { get; private set; } = null!;

        public override void DidChangeDependencies()
        {
            base.DidChangeDependencies();
            IValueListenable<ScaffoldGeometry> geometry = Scaffold.GeometryOf(Context);
            if (ReferenceEquals(Geometry, geometry))
            {
                return;
            }

            Geometry = geometry;
            Cache = new GeometryCachePainter(geometry);
        }

        public override Widget Build(BuildContext context) => new CustomPaint(painter: Cache);
    }

    private sealed class GeometryCachePainter(IValueListenable<ScaffoldGeometry> geometry)
        : CustomPainter(repaint: geometry)
    {
        public ScaffoldGeometry? Value { get; private set; }

        public override void Paint(Canvas canvas, Size size) => Value = geometry.Value;

        public override bool ShouldRepaint(CustomPainter oldDelegate) => true;
    }
}
