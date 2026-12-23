using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartMatchers;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/floating_action_button_location_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class FloatingActionButtonLocationUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "still animates motion when the floating action button is null")]
    public void StillAnimatesMotionWhenTheFloatingActionButtonIsNull()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(showFab: false));

        Finds.Nothing(Find.ByType<FloatingActionButton>());
        Assert.Equal(0, SchedulerBinding.Instance.TransientCallbackCount);

        tester.PumpWidget(BuildFrame(showFab: false, location: FloatingActionButtonLocation.EndFloat));

        Finds.Nothing(Find.ByType<FloatingActionButton>());
        Assert.True(SchedulerBinding.Instance.TransientCallbackCount > 0);

        tester.PumpWidget(BuildFrame(showFab: false, location: FloatingActionButtonLocation.CenterFloat));

        Finds.Nothing(Find.ByType<FloatingActionButton>());
        Assert.True(SchedulerBinding.Instance.TransientCallbackCount > 0);
    }

    [Fact(DisplayName = "moves fab from center to end and back")]
    public void MovesFabFromCenterToEndAndBack()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(location: FloatingActionButtonLocation.EndFloat));

        Assert.Equal(new Offset(756.0, 356.0), tester.GetCenter(Find.ByType<FloatingActionButton>()));
        Assert.Equal(0, SchedulerBinding.Instance.TransientCallbackCount);

        tester.PumpWidget(BuildFrame(location: FloatingActionButtonLocation.CenterFloat));

        Assert.True(SchedulerBinding.Instance.TransientCallbackCount > 0);

        tester.PumpAndSettle();

        Assert.Equal(new Offset(400.0, 356.0), tester.GetCenter(Find.ByType<FloatingActionButton>()));
        Assert.Equal(0, SchedulerBinding.Instance.TransientCallbackCount);

        tester.PumpWidget(BuildFrame(location: FloatingActionButtonLocation.EndFloat));

        Assert.True(SchedulerBinding.Instance.TransientCallbackCount > 0);

        tester.PumpAndSettle();

        Assert.Equal(new Offset(756.0, 356.0), tester.GetCenter(Find.ByType<FloatingActionButton>()));
        Assert.Equal(0, SchedulerBinding.Instance.TransientCallbackCount);
    }

    [Fact(DisplayName = "moves to and from custom-defined positions")]
    public void MovesToAndFromCustomDefinedPositions()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(location: new StartTopFloatingActionButtonLocation()));

        Assert.Equal(new Offset(44.0, 56.0), tester.GetCenter(Find.ByType<FloatingActionButton>()));

        tester.PumpWidget(BuildFrame(location: FloatingActionButtonLocation.CenterFloat));
        Assert.True(SchedulerBinding.Instance.TransientCallbackCount > 0);

        tester.PumpAndSettle();

        Assert.Equal(new Offset(400.0, 356.0), tester.GetCenter(Find.ByType<FloatingActionButton>()));
        Assert.Equal(0, SchedulerBinding.Instance.TransientCallbackCount);

        tester.PumpWidget(BuildFrame(location: new StartTopFloatingActionButtonLocation()));

        Assert.True(SchedulerBinding.Instance.TransientCallbackCount > 0);

        tester.PumpAndSettle();

        Assert.Equal(new Offset(44.0, 56.0), tester.GetCenter(Find.ByType<FloatingActionButton>()));
        Assert.Equal(0, SchedulerBinding.Instance.TransientCallbackCount);
    }

    private GeometryListener? _geometryListener;

    private ScaffoldGeometry? _geometry;

    private GeometryListenerState? _listenerState;

    private Size? _previousRect;

    private IEnumerable<double>? _previousRotations;

    private static readonly double MaxDeltaWidth = 12.5;

    private static readonly double MaxDeltaHeight = 12.5;

    private static readonly double MaxDeltaRotation = 0.09;

    private void SetupListener(FrameworkDartTester tester)
    {
        // Measure the delta in width and height of the fab, and check that it never grows
        // by more than the expected maximum deltas.
        void Check()
        {
            _geometry = _listenerState?.Cache.Value;
            Size? currentRect = _geometry?.FloatingActionButtonArea?.Size;
            // Measure the delta in width and height of the rect, and check that
            // it never grows by more than a safe amount.
            if (_previousRect is { } previousRect && currentRect is { } rect)
            {
                double deltaWidth = rect.Width - previousRect.Width;
                double deltaHeight = rect.Height - previousRect.Height;
                Assert.True(Math.Abs(deltaWidth) <= MaxDeltaWidth);
                Assert.True(Math.Abs(deltaHeight) <= MaxDeltaHeight);
            }
            _previousRect = currentRect;

            // Measure the delta in rotation.
            // Check that it never grows by more than a safe amount.
            //
            // There may be multiple transitions all active at
            // the same time. We are concerned only with the closest one.
            IEnumerable<RotationTransition> rotationTransitions = tester.WidgetList<RotationTransition>(
                Find.ByType<RotationTransition>());
            IEnumerable<double> currentRotations = rotationTransitions.Select<RotationTransition, double>(
                t => t.Turns.Value);

            if ((_previousRotations?.Any() ?? false) && currentRotations.Any() && _previousRect is not null
                && currentRect is not null)
            {
                List<double> deltas = [];
                foreach (double currentRotation in currentRotations)
                {
                    double minDelta = default;
                    foreach (double previousRotation in _previousRotations!)
                    {
                        double delta = Math.Abs((previousRotation - currentRotation));
                        minDelta = delta;
                        minDelta = Math.Min(delta, minDelta);
                    }
                    deltas.Add(minDelta);
                }

                if (deltas.Where(delta => delta < MaxDeltaRotation).Any() == false)
                {
                    Assert.Fail("The Floating Action Button's rotation should not change "
                        + $"faster than {MaxDeltaRotation} per animation step.\n"
                        + $"Detected deltas were: {deltas}\n"
                        + $"Previous values: {_previousRotations}, current values: {currentRotations}\n"
                        + $"Previous rect: {_previousRect}, current rect: {currentRect}");
                }
            }
            _previousRotations = currentRotations;
        }

        _listenerState = tester.State<GeometryListenerState>(Find.ByType<GeometryListener>());
        _listenerState!.GeometryListenable!.AddListener(Check);
    }

    private void SetUp1()
    {
        // We create the geometry listener here, but it can only be set up
        // after it is pumped into the widget tree and a tester is
        // available.
        _geometryListener = new GeometryListener();
        _geometry = null;
        _listenerState = null;
        _previousRect = null;
        _previousRotations = null;
    }

    [Fact(DisplayName = "moving the fab to centerFloat")]
    public void MovingTheFabToCenterFloat()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // Create a scaffold with the fab at endFloat
        tester.PumpWidget(BuildFrame(location: FloatingActionButtonLocation.EndFloat, listener: _geometryListener));
        SetupListener(tester);

        // Move the fab to centerFloat'
        tester.PumpWidget(BuildFrame(
            location: FloatingActionButtonLocation.CenterFloat,
            listener: _geometryListener));
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "interrupting motion towards the StartTop location.")]
    public void InterruptingMotionTowardsTheStartTopLocation()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(
            location: FloatingActionButtonLocation.CenterFloat,
            listener: _geometryListener));
        SetupListener(tester);

        // Move the fab to the top start after creating the fab.
        tester.PumpWidget(BuildFrame(
            location: new StartTopFloatingActionButtonLocation(),
            listener: _geometryListener));
        tester.Pump(FloatingActionButtonConstants.Segue / 2);

        // Interrupt motion to move to the end float
        tester.PumpWidget(BuildFrame(location: FloatingActionButtonLocation.EndFloat, listener: _geometryListener));
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "interrupting entrance to remove the fab.")]
    public void InterruptingEntranceToRemoveTheFab()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(
            showFab: false,
            location: FloatingActionButtonLocation.CenterFloat,
            listener: _geometryListener));
        SetupListener(tester);

        // Animate the fab in.
        tester.PumpWidget(BuildFrame(location: FloatingActionButtonLocation.EndFloat, listener: _geometryListener));
        tester.Pump(FloatingActionButtonConstants.Segue / 2);

        // Remove the fab.
        tester.PumpWidget(BuildFrame(
            showFab: false,
            location: FloatingActionButtonLocation.EndFloat,
            listener: _geometryListener));
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "interrupting entrance of a new fab.")]
    public void InterruptingEntranceOfANewFab()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(
            showFab: false,
            location: FloatingActionButtonLocation.EndFloat,
            listener: _geometryListener));
        SetupListener(tester);

        // Bring in a new fab.
        tester.PumpWidget(BuildFrame(
            location: FloatingActionButtonLocation.CenterFloat,
            listener: _geometryListener));
        tester.Pump(FloatingActionButtonConstants.Segue / 2);

        // Interrupt motion to move the fab.
        tester.PumpWidget(BuildFrame(location: FloatingActionButtonLocation.EndFloat, listener: _geometryListener));
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Docked floating action button locations")]
    public void DockedFloatingActionButtonLocations()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(
            location: FloatingActionButtonLocation.EndDocked,
            bab: new SizedBox(height: 100.0),
            viewInsets: EdgeInsets.Zero));

        // Scaffold 800x600, FAB is 56x56, BAB is 800x100, FAB's center is
        // at the top of the BAB.
        Assert.Equal(new Offset(756.0, 500.0), tester.GetCenter(Find.ByType<FloatingActionButton>()));

        tester.PumpWidget(BuildFrame(
            location: FloatingActionButtonLocation.CenterDocked,
            bab: new SizedBox(height: 100.0),
            viewInsets: EdgeInsets.Zero));
        tester.PumpAndSettle();
        Assert.Equal(new Offset(400.0, 500.0), tester.GetCenter(Find.ByType<FloatingActionButton>()));

        tester.PumpWidget(BuildFrame(
            location: FloatingActionButtonLocation.EndDocked,
            bab: new SizedBox(height: 100.0),
            viewInsets: EdgeInsets.Zero));
        tester.PumpAndSettle();
        Assert.Equal(new Offset(756.0, 500.0), tester.GetCenter(Find.ByType<FloatingActionButton>()));
    }

    [Fact(DisplayName = "Docked floating action button locations: no BAB, small BAB")]
    public void DockedFloatingActionButtonLocationsNoBABSmallBAB()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(location: FloatingActionButtonLocation.EndDocked, viewInsets: EdgeInsets.Zero));
        Assert.Equal(new Offset(756.0, 572.0), tester.GetCenter(Find.ByType<FloatingActionButton>()));

        tester.PumpWidget(BuildFrame(
            location: FloatingActionButtonLocation.EndDocked,
            bab: new SizedBox(height: 16.0),
            viewInsets: EdgeInsets.Zero));
        Assert.Equal(new Offset(756.0, 572.0), tester.GetCenter(Find.ByType<FloatingActionButton>()));
    }

    [Fact(DisplayName = "Contained floating action button locations")]
    public void ContainedFloatingActionButtonLocations()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(
            location: FloatingActionButtonLocation.EndContained,
            bab: new SizedBox(height: 100.0),
            viewInsets: EdgeInsets.Zero));

        // Scaffold 800x600, FAB is 56x56, BAB is 800x100, FAB's center is
        // at the top of the BAB.
        // Formula: scaffold height - BAB height + FAB height / 2 + BAB top & bottom margins.
        Assert.Equal(new Offset(756.0, 550.0), tester.GetCenter(Find.ByType<FloatingActionButton>()));
    }

    [Fact(DisplayName = "Mini-start-top floating action button location")]
    public void MiniStartTopFloatingActionButtonLocation()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            appBar: new AppBar(),
            floatingActionButton: new FloatingActionButton(onPressed: () => { }, mini: true),
            floatingActionButtonLocation: FloatingActionButtonLocation.MiniStartTop,
            body: new Column(children: [new ListTile(leading: new CircleAvatar())]))));
        Assert.Equal(
            tester.GetCenter(Find.ByType<CircleAvatar>()).Dx,
            tester.GetCenter(Find.ByType<FloatingActionButton>()).Dx);
        Assert.Equal(MaterialConstants.ToolbarHeight, tester.GetCenter(Find.ByType<FloatingActionButton>()).Dy);
    }

    [Fact(DisplayName = "Start-top floating action button location LTR")]
    public void StartTopFloatingActionButtonLocationLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            appBar: new AppBar(),
            floatingActionButton: new FloatingActionButton(onPressed: null),
            floatingActionButtonLocation: FloatingActionButtonLocation.StartTop)));
        Near(Rect.FromLTWH(16.0, 28.0, 56.0, 56.0), tester.GetRect(Find.ByType<FloatingActionButton>()));
    }

    [Fact(DisplayName = "End-top floating action button location RTL")]
    public void EndTopFloatingActionButtonLocationRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Scaffold(
                appBar: new AppBar(),
                floatingActionButton: new FloatingActionButton(onPressed: null),
                floatingActionButtonLocation: FloatingActionButtonLocation.EndTop))));
        Near(Rect.FromLTWH(16.0, 28.0, 56.0, 56.0), tester.GetRect(Find.ByType<FloatingActionButton>()));
    }

    [Fact(DisplayName = "Start-top floating action button location RTL")]
    public void StartTopFloatingActionButtonLocationRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Scaffold(
                appBar: new AppBar(),
                floatingActionButton: new FloatingActionButton(onPressed: null),
                floatingActionButtonLocation: FloatingActionButtonLocation.StartTop))));
        Near(
            Rect.FromLTWH(800.0 - 56.0 - 16.0, 28.0, 56.0, 56.0),
            tester.GetRect(Find.ByType<FloatingActionButton>()));
    }

    [Fact(DisplayName = "End-top floating action button location LTR")]
    public void EndTopFloatingActionButtonLocationLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            appBar: new AppBar(),
            floatingActionButton: new FloatingActionButton(onPressed: null),
            floatingActionButtonLocation: FloatingActionButtonLocation.EndTop)));
        Near(
            Rect.FromLTWH(800.0 - 56.0 - 16.0, 28.0, 56.0, 56.0),
            tester.GetRect(Find.ByType<FloatingActionButton>()));
    }

    [Fact(DisplayName = "centerTop")]
    public void CenterTop()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(SingleFabScaffold(FloatingActionButtonLocation.CenterTop));

        Assert.Equal(new Offset(CenterOffsetX, TopOffsetY), tester.GetCenter(Find.ByType<FloatingActionButton>()));
    }

    [Fact(DisplayName = "endTop")]
    public void EndTop()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(SingleFabScaffold(FloatingActionButtonLocation.EndTop));

        Assert.Equal(new Offset(RightOffsetX, TopOffsetY), tester.GetCenter(Find.ByType<FloatingActionButton>()));
    }

    [Fact(DisplayName = "startFloat")]
    public void StartFloat()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(SingleFabScaffold(FloatingActionButtonLocation.StartFloat));

        Assert.Equal(new Offset(LeftOffsetX, FloatOffsetY), tester.GetCenter(Find.ByType<FloatingActionButton>()));
    }

    [Fact(DisplayName = "centerFloat")]
    public void CenterFloat()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(SingleFabScaffold(FloatingActionButtonLocation.CenterFloat));

        Assert.Equal(new Offset(CenterOffsetX, FloatOffsetY), tester.GetCenter(Find.ByType<FloatingActionButton>()));
    }

    [Fact(DisplayName = "endFloat")]
    public void EndFloat()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(SingleFabScaffold(FloatingActionButtonLocation.EndFloat));

        Assert.Equal(new Offset(RightOffsetX, FloatOffsetY), tester.GetCenter(Find.ByType<FloatingActionButton>()));
    }

    [Fact(DisplayName = "startDocked")]
    public void StartDocked()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(SingleFabScaffold(FloatingActionButtonLocation.StartDocked));

        Assert.Equal(new Offset(LeftOffsetX, DockedOffsetY), tester.GetCenter(Find.ByType<FloatingActionButton>()));
    }

    [Fact(DisplayName = "centerDocked")]
    public void CenterDocked()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(SingleFabScaffold(FloatingActionButtonLocation.CenterDocked));

        Assert.Equal(new Offset(CenterOffsetX, DockedOffsetY), tester.GetCenter(Find.ByType<FloatingActionButton>()));
    }

    [Fact(DisplayName = "endDocked")]
    public void EndDocked()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(SingleFabScaffold(FloatingActionButtonLocation.EndDocked));

        Assert.Equal(new Offset(RightOffsetX, DockedOffsetY), tester.GetCenter(Find.ByType<FloatingActionButton>()));
    }

    [Fact(DisplayName = "endContained")]
    public void EndContained()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(SingleFabScaffold(FloatingActionButtonLocation.EndContained));

        Assert.Equal(
            new Offset(RightOffsetX, ContainedOffsetY),
            tester.GetCenter(Find.ByType<FloatingActionButton>()));
    }

    [Fact(DisplayName = "miniEndTop")]
    public void MiniEndTop()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(SingleFabScaffold(FloatingActionButtonLocation.MiniEndTop));

        Assert.Equal(new Offset(MiniRightOffsetX, TopOffsetY), tester.GetCenter(Find.ByType<FloatingActionButton>()));
    }

    [Fact(DisplayName = "miniStartFloat")]
    public void MiniStartFloat()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(SingleFabScaffold(FloatingActionButtonLocation.MiniStartFloat));

        Assert.Equal(
            new Offset(MiniLeftOffsetX, MiniFloatOffsetY),
            tester.GetCenter(Find.ByType<FloatingActionButton>()));
    }

    [Fact(DisplayName = "miniCenterFloat")]
    public void MiniCenterFloat()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(SingleFabScaffold(FloatingActionButtonLocation.MiniCenterFloat));

        Assert.Equal(
            new Offset(CenterOffsetX, MiniFloatOffsetY),
            tester.GetCenter(Find.ByType<FloatingActionButton>()));
    }

    [Fact(DisplayName = "miniEndFloat")]
    public void MiniEndFloat()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(SingleFabScaffold(FloatingActionButtonLocation.MiniEndFloat));

        Assert.Equal(
            new Offset(MiniRightOffsetX, MiniFloatOffsetY),
            tester.GetCenter(Find.ByType<FloatingActionButton>()));
    }

    [Fact(DisplayName = "miniStartDocked")]
    public void MiniStartDocked()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(SingleFabScaffold(FloatingActionButtonLocation.MiniStartDocked));

        Assert.Equal(
            new Offset(MiniLeftOffsetX, DockedOffsetY),
            tester.GetCenter(Find.ByType<FloatingActionButton>()));
    }

    [Fact(DisplayName = "miniEndDocked")]
    public void MiniEndDocked()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(SingleFabScaffold(FloatingActionButtonLocation.MiniEndDocked));

        Assert.Equal(
            new Offset(MiniRightOffsetX, DockedOffsetY),
            tester.GetCenter(Find.ByType<FloatingActionButton>()));
    }

    // Test a few RTL cases.
    [Fact(DisplayName = "endTop, RTL")]
    public void EndTopRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(SingleFabScaffold(FloatingActionButtonLocation.EndTop, textDirection: TextDirection.Rtl));

        Assert.Equal(new Offset(LeftOffsetX, TopOffsetY), tester.GetCenter(Find.ByType<FloatingActionButton>()));
    }

    [Fact(DisplayName = "miniStartFloat, RTL")]
    public void MiniStartFloatRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(SingleFabScaffold(
            FloatingActionButtonLocation.MiniStartFloat,
            textDirection: TextDirection.Rtl));

        Assert.Equal(
            new Offset(MiniRightOffsetX, MiniFloatOffsetY),
            tester.GetCenter(Find.ByType<FloatingActionButton>()));
    }

    [Fact(DisplayName = "Almost end float")]
    public void AlmostEndFloat()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(SingleFabScaffold(new AlmostEndFloatFabLocation()));

        Assert.Equal(
            new Offset(RightOffsetX - 50, FloatOffsetY),
            tester.GetCenter(Find.ByType<FloatingActionButton>()));
    }

    [Fact(DisplayName = "Almost end float, RTL")]
    public void AlmostEndFloatRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(SingleFabScaffold(new AlmostEndFloatFabLocation(), textDirection: TextDirection.Rtl));

        Assert.Equal(
            new Offset(LeftOffsetX + 50, FloatOffsetY),
            tester.GetCenter(Find.ByType<FloatingActionButton>()));
    }

    [Fact(DisplayName = "Quarter end top")]
    public void QuarterEndTop()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(SingleFabScaffold(new QuarterEndTopFabLocation()));

        Assert.Equal(
            new Offset(RightOffsetX * 0.75 + LeftOffsetX * 0.25, TopOffsetY),
            tester.GetCenter(Find.ByType<FloatingActionButton>()));
    }

    [Fact(DisplayName = "Quarter end top, RTL")]
    public void QuarterEndTopRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(SingleFabScaffold(new QuarterEndTopFabLocation(), textDirection: TextDirection.Rtl));

        Assert.Equal(
            new Offset(LeftOffsetX * 0.75 + RightOffsetX * 0.25, TopOffsetY),
            tester.GetCenter(Find.ByType<FloatingActionButton>()));
    }

    private static Widget BuildTest(
        FloatingActionButtonLocation location,
        MediaQueryData data,
        Key key,
        bool mini = false,
        bool appBar = false,
        bool bottomNavigationBar = false,
        bool bottomSheet = false,
        bool resizeToAvoidBottomInset = true)
    {
        return new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new MediaQuery(
                data: data,
                child: new Scaffold(
                    resizeToAvoidBottomInset: resizeToAvoidBottomInset,
                    bottomSheet: bottomSheet
                        ? new SizedBox(height: 100, child: new Center(child: new Text("BottomSheet")))
                        : null,
                    appBar: appBar ? new AppBar(title: new Text("Demo")) : null,
                    bottomNavigationBar: bottomNavigationBar
                        ? new BottomNavigationBar(items: [
                            new BottomNavigationBarItem(icon: new Icon(Icons.Star), label: "0"),
                            new BottomNavigationBarItem(icon: new Icon(Icons.StarBorder), label: "1")
                        ])
                        : null,
                    floatingActionButtonLocation: location,
                    floatingActionButton: new Builder(builder: context =>
                    {
                        return new FloatingActionButton(
                            onPressed: () =>
                            {
                                ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(content: new Text("Snacky!")));
                            },
                            mini: mini,
                            key: key,
                            child: new Text("FAB"));
                    }))));
    }

    private static void RunFloatTests(
        FrameworkDartTester tester,
        FloatingActionButtonLocation location,
        Rect defaultRect,
        Rect bottomNavigationBarRect,
        Rect bottomSheetRect,
        Rect snackBarRect,
        bool mini = false)
    {
        double keyboardHeight = 200.0;
        double viewPadding = 50.0;
        Key floatingActionButton = new UniqueKey();
        double bottomNavHeight = 106.0;
        // Default
        tester.PumpWidget(BuildTest(
            location,
            new MediaQueryData(ViewPadding: EdgeInsets.Only(bottom: viewPadding)),
            floatingActionButton,
            mini: mini));
        Near(defaultRect, tester.GetRect(Find.ByKey(floatingActionButton)));
        // Present keyboard and check position, should change
        tester.PumpWidget(BuildTest(
            location,
            new MediaQueryData(
                ViewPadding: EdgeInsets.Only(bottom: viewPadding),
                ViewInsets: EdgeInsets.Only(bottom: keyboardHeight)),
            floatingActionButton,
            mini: mini));
        Near(
            defaultRect.Translate(0.0, viewPadding - keyboardHeight),
            tester.GetRect(Find.ByKey(floatingActionButton)));

        // With resizeToAvoidBottomInset: false
        // With keyboard presented, should maintain default position
        tester.PumpWidget(BuildTest(
            location,
            new MediaQueryData(
                ViewPadding: EdgeInsets.Only(bottom: viewPadding),
                ViewInsets: EdgeInsets.Only(bottom: keyboardHeight)),
            floatingActionButton,
            resizeToAvoidBottomInset: false,
            mini: mini));
        Near(defaultRect, tester.GetRect(Find.ByKey(floatingActionButton)));

        // BottomNavigationBar default
        tester.PumpWidget(BuildTest(
            location,
            new MediaQueryData(
                Padding: EdgeInsets.Only(bottom: viewPadding),
                ViewPadding: EdgeInsets.Only(bottom: viewPadding)),
            floatingActionButton,
            bottomNavigationBar: true,
            mini: mini));
        Near(bottomNavigationBarRect, tester.GetRect(Find.ByKey(floatingActionButton)));
        // Present keyboard and check position, FAB position changes
        tester.PumpWidget(BuildTest(
            location,
            new MediaQueryData(
                Padding: EdgeInsets.Only(bottom: viewPadding),
                ViewPadding: EdgeInsets.Only(bottom: viewPadding),
                ViewInsets: EdgeInsets.Only(bottom: keyboardHeight)),
            floatingActionButton,
            bottomNavigationBar: true,
            mini: mini));
        Near(
            bottomNavigationBarRect.Translate(0.0, -keyboardHeight + bottomNavHeight),
            tester.GetRect(Find.ByKey(floatingActionButton)));

        // BottomNavigationBar with resizeToAvoidBottomInset: false
        // With keyboard presented, should maintain default position
        tester.PumpWidget(BuildTest(
            location,
            new MediaQueryData(
                Padding: EdgeInsets.Only(bottom: viewPadding),
                ViewPadding: EdgeInsets.Only(bottom: viewPadding),
                ViewInsets: EdgeInsets.Only(bottom: keyboardHeight)),
            floatingActionButton,
            bottomNavigationBar: true,
            resizeToAvoidBottomInset: false,
            mini: mini));
        Near(bottomNavigationBarRect, tester.GetRect(Find.ByKey(floatingActionButton)));

        // BottomNavigationBar + BottomSheet default
        tester.PumpWidget(BuildTest(
            location,
            new MediaQueryData(
                Padding: EdgeInsets.Only(bottom: viewPadding),
                ViewPadding: EdgeInsets.Only(bottom: viewPadding)),
            floatingActionButton,
            bottomNavigationBar: true,
            bottomSheet: true,
            mini: mini));
        Near(bottomSheetRect.Translate(0.0, -bottomNavHeight), tester.GetRect(Find.ByKey(floatingActionButton)));
        // Present keyboard and check position, FAB position changes
        tester.PumpWidget(BuildTest(
            location,
            new MediaQueryData(
                Padding: EdgeInsets.Only(bottom: viewPadding),
                ViewPadding: EdgeInsets.Only(bottom: viewPadding),
                ViewInsets: EdgeInsets.Only(bottom: keyboardHeight)),
            floatingActionButton,
            bottomNavigationBar: true,
            bottomSheet: true,
            mini: mini));
        Near(bottomSheetRect.Translate(0.0, -keyboardHeight), tester.GetRect(Find.ByKey(floatingActionButton)));

        // BottomNavigationBar + BottomSheet with resizeToAvoidBottomInset: false
        // With keyboard presented, should maintain default position
        tester.PumpWidget(BuildTest(
            location,
            new MediaQueryData(
                Padding: EdgeInsets.Only(bottom: viewPadding),
                ViewPadding: EdgeInsets.Only(bottom: viewPadding),
                ViewInsets: EdgeInsets.Only(bottom: keyboardHeight)),
            floatingActionButton,
            bottomNavigationBar: true,
            bottomSheet: true,
            resizeToAvoidBottomInset: false,
            mini: mini));
        Near(bottomSheetRect.Translate(0.0, -bottomNavHeight), tester.GetRect(Find.ByKey(floatingActionButton)));

        // BottomSheet default
        tester.PumpWidget(BuildTest(
            location,
            new MediaQueryData(ViewPadding: EdgeInsets.Only(bottom: viewPadding)),
            floatingActionButton,
            bottomSheet: true,
            mini: mini));
        Near(bottomSheetRect, tester.GetRect(Find.ByKey(floatingActionButton)));
        // Present keyboard and check position, bottomSheet and FAB both resize
        tester.PumpWidget(BuildTest(
            location,
            new MediaQueryData(
                ViewPadding: EdgeInsets.Only(bottom: viewPadding),
                ViewInsets: EdgeInsets.Only(bottom: keyboardHeight)),
            floatingActionButton,
            bottomSheet: true,
            mini: mini));
        Near(bottomSheetRect.Translate(0.0, -keyboardHeight), tester.GetRect(Find.ByKey(floatingActionButton)));

        // bottomSheet with resizeToAvoidBottomInset: false
        // With keyboard presented, should maintain default bottomSheet position
        tester.PumpWidget(BuildTest(
            location,
            new MediaQueryData(
                ViewPadding: EdgeInsets.Only(bottom: viewPadding),
                ViewInsets: EdgeInsets.Only(bottom: keyboardHeight)),
            floatingActionButton,
            bottomSheet: true,
            resizeToAvoidBottomInset: false,
            mini: mini));
        Near(bottomSheetRect, tester.GetRect(Find.ByKey(floatingActionButton)));

        // SnackBar default
        tester.PumpWidget(BuildTest(
            location,
            new MediaQueryData(ViewPadding: EdgeInsets.Only(bottom: viewPadding)),
            floatingActionButton,
            mini: mini));
        tester.Tap(Find.ByKey(floatingActionButton));
        tester.PumpAndSettle(); // Show SnackBar
        Near(snackBarRect, tester.GetRect(Find.ByKey(floatingActionButton)));

        // SnackBar when resized for presented keyboard
        tester.PumpWidget(BuildTest(
            location,
            new MediaQueryData(
                ViewPadding: EdgeInsets.Only(bottom: viewPadding),
                ViewInsets: EdgeInsets.Only(bottom: keyboardHeight)),
            floatingActionButton,
            mini: mini));
        tester.Tap(Find.ByKey(floatingActionButton));
        tester.PumpAndSettle(); // Show SnackBar
        Near(
            snackBarRect.Translate(0.0, -keyboardHeight + 16.0 / 2),
            tester.GetRect(Find.ByKey(floatingActionButton)));
    }

    [Fact(DisplayName = "startFloat")]
    public void StartFloat2()
    {
        using FrameworkDartTester tester = CreateTester();
        var defaultRect = Rect.FromLTRB(16.0, 478.0, 72.0, 534.0);
        // Positioned relative to BottomNavigationBar
        var bottomNavigationBarRect = Rect.FromLTRB(16.0, 422.0, 72.0, 478.0);
        // Position relative to BottomSheet
        var bottomSheetRect = Rect.FromLTRB(16.0, 472.0, 72.0, 528.0);
        // Positioned relative to SnackBar
        var snackBarRect = Rect.FromLTRB(16.0, 478.0, 72.0, 534.0);
        RunFloatTests(
            tester,
            FloatingActionButtonLocation.StartFloat,
            defaultRect: defaultRect,
            bottomNavigationBarRect: bottomNavigationBarRect,
            bottomSheetRect: bottomSheetRect,
            snackBarRect: snackBarRect);
    }

    [Fact(DisplayName = "miniStartFloat")]
    public void MiniStartFloat2()
    {
        using FrameworkDartTester tester = CreateTester();
        var defaultRect = Rect.FromLTRB(12.0, 490.0, 60.0, 538.0);
        // Positioned relative to BottomNavigationBar
        var bottomNavigationBarRect = Rect.FromLTRB(12.0, 434.0, 60.0, 482.0);
        // Positioned relative to BottomSheet
        var bottomSheetRect = Rect.FromLTRB(12.0, 480.0, 60.0, 528.0);
        // Positioned relative to SnackBar
        var snackBarRect = Rect.FromLTRB(12.0, 490.0, 60.0, 538.0);
        RunFloatTests(
            tester,
            FloatingActionButtonLocation.MiniStartFloat,
            defaultRect: defaultRect,
            bottomNavigationBarRect: bottomNavigationBarRect,
            bottomSheetRect: bottomSheetRect,
            snackBarRect: snackBarRect,
            mini: true);
    }

    [Fact(DisplayName = "centerFloat")]
    public void CenterFloat2()
    {
        using FrameworkDartTester tester = CreateTester();
        var defaultRect = Rect.FromLTRB(372.0, 478.0, 428.0, 534.0);
        // Positioned relative to BottomNavigationBar
        var bottomNavigationBarRect = Rect.FromLTRB(372.0, 422.0, 428.0, 478.0);
        // Positioned relative to BottomSheet
        var bottomSheetRect = Rect.FromLTRB(372.0, 472.0, 428.0, 528.0);
        // Positioned relative to SnackBar
        var snackBarRect = Rect.FromLTRB(372.0, 478.0, 428.0, 534.0);
        RunFloatTests(
            tester,
            FloatingActionButtonLocation.CenterFloat,
            defaultRect: defaultRect,
            bottomNavigationBarRect: bottomNavigationBarRect,
            bottomSheetRect: bottomSheetRect,
            snackBarRect: snackBarRect);
    }

    [Fact(DisplayName = "miniCenterFloat")]
    public void MiniCenterFloat2()
    {
        using FrameworkDartTester tester = CreateTester();
        var defaultRect = Rect.FromLTRB(376.0, 490.0, 424.0, 538.0);
        // Positioned relative to BottomNavigationBar
        var bottomNavigationBarRect = Rect.FromLTRB(376.0, 434.0, 424.0, 482.0);
        // Positioned relative to BottomSheet
        var bottomSheetRect = Rect.FromLTRB(376.0, 480.0, 424.0, 528.0);
        // Positioned relative to SnackBar
        var snackBarRect = Rect.FromLTRB(376.0, 490.0, 424.0, 538.0);
        RunFloatTests(
            tester,
            FloatingActionButtonLocation.MiniCenterFloat,
            defaultRect: defaultRect,
            bottomNavigationBarRect: bottomNavigationBarRect,
            bottomSheetRect: bottomSheetRect,
            snackBarRect: snackBarRect,
            mini: true);
    }

    [Fact(DisplayName = "endFloat")]
    public void EndFloat2()
    {
        using FrameworkDartTester tester = CreateTester();
        var defaultRect = Rect.FromLTRB(728.0, 478.0, 784.0, 534.0);
        // Positioned relative to BottomNavigationBar
        var bottomNavigationBarRect = Rect.FromLTRB(728.0, 422.0, 784.0, 478.0);
        // Positioned relative to BottomSheet
        var bottomSheetRect = Rect.FromLTRB(728.0, 472.0, 784.0, 528.0);
        // Positioned relative to SnackBar
        var snackBarRect = Rect.FromLTRB(728.0, 478.0, 784.0, 534.0);
        RunFloatTests(
            tester,
            FloatingActionButtonLocation.EndFloat,
            defaultRect: defaultRect,
            bottomNavigationBarRect: bottomNavigationBarRect,
            bottomSheetRect: bottomSheetRect,
            snackBarRect: snackBarRect);
    }

    [Fact(DisplayName = "miniEndFloat")]
    public void MiniEndFloat2()
    {
        using FrameworkDartTester tester = CreateTester();
        var defaultRect = Rect.FromLTRB(740.0, 490.0, 788.0, 538.0);
        // Positioned relative to BottomNavigationBar
        var bottomNavigationBarRect = Rect.FromLTRB(740.0, 434.0, 788.0, 482.0);
        // Positioned relative to BottomSheet
        var bottomSheetRect = Rect.FromLTRB(740.0, 480.0, 788.0, 528.0);
        // Positioned relative to SnackBar
        var snackBarRect = Rect.FromLTRB(740.0, 490.0, 788.0, 538.0);
        RunFloatTests(
            tester,
            FloatingActionButtonLocation.MiniEndFloat,
            defaultRect: defaultRect,
            bottomNavigationBarRect: bottomNavigationBarRect,
            bottomSheetRect: bottomSheetRect,
            snackBarRect: snackBarRect,
            mini: true);
    }

    private static void RunDockedTests(
        FrameworkDartTester tester,
        FloatingActionButtonLocation location,
        Rect defaultRect,
        Rect bottomNavigationBarRect,
        Rect bottomSheetRect,
        Rect snackBarRect,
        bool mini = false)
    {
        double keyboardHeight = 200.0;
        double viewPadding = 50.0;
        double bottomNavHeight = 106.0;
        double scaffoldHeight = 600.0;
        Key floatingActionButton = new UniqueKey();
        double fabHeight = mini ? 48.0 : 56.0;
        // Default
        tester.PumpWidget(BuildTest(
            location,
            new MediaQueryData(ViewPadding: EdgeInsets.Only(bottom: viewPadding)),
            floatingActionButton,
            mini: mini));
        Near(defaultRect, tester.GetRect(Find.ByKey(floatingActionButton)));
        // Present keyboard and check position, should change
        tester.PumpWidget(BuildTest(
            location,
            new MediaQueryData(
                ViewPadding: EdgeInsets.Only(bottom: viewPadding),
                ViewInsets: EdgeInsets.Only(bottom: keyboardHeight)),
            floatingActionButton,
            mini: mini));
        Near(
            defaultRect.Translate(0.0, viewPadding - keyboardHeight - 16.0),
            tester.GetRect(Find.ByKey(floatingActionButton)));
        // The FAB should be away from the keyboard
        Assert.True(tester.GetRect(Find.ByKey(floatingActionButton)).Bottom < scaffoldHeight - keyboardHeight);

        // With resizeToAvoidBottomInset: false
        // With keyboard presented, should maintain default position
        tester.PumpWidget(BuildTest(
            location,
            new MediaQueryData(
                ViewPadding: EdgeInsets.Only(bottom: viewPadding),
                ViewInsets: EdgeInsets.Only(bottom: keyboardHeight)),
            floatingActionButton,
            resizeToAvoidBottomInset: false,
            mini: mini));
        Near(defaultRect, tester.GetRect(Find.ByKey(floatingActionButton)));

        // BottomNavigationBar default
        tester.PumpWidget(BuildTest(
            location,
            new MediaQueryData(
                Padding: EdgeInsets.Only(bottom: viewPadding),
                ViewPadding: EdgeInsets.Only(bottom: viewPadding)),
            floatingActionButton,
            bottomNavigationBar: true,
            mini: mini));
        Near(bottomNavigationBarRect, tester.GetRect(Find.ByKey(floatingActionButton)));
        // Present keyboard and check position, FAB position changes
        tester.PumpWidget(BuildTest(
            location,
            new MediaQueryData(
                Padding: EdgeInsets.Only(bottom: viewPadding),
                ViewPadding: EdgeInsets.Only(bottom: viewPadding),
                ViewInsets: EdgeInsets.Only(bottom: keyboardHeight)),
            floatingActionButton,
            bottomNavigationBar: true,
            mini: mini));
        Near(
            bottomNavigationBarRect.Translate(
                0.0,
                bottomNavHeight + fabHeight / 2.0 - keyboardHeight - 16.0 - fabHeight),
            tester.GetRect(Find.ByKey(floatingActionButton)));
        // The FAB should be away from the keyboard
        Assert.True(tester.GetRect(Find.ByKey(floatingActionButton)).Bottom < scaffoldHeight - keyboardHeight);

        // BottomNavigationBar with resizeToAvoidBottomInset: false
        // With keyboard presented, should maintain default position
        tester.PumpWidget(BuildTest(
            location,
            new MediaQueryData(
                Padding: EdgeInsets.Only(bottom: viewPadding),
                ViewPadding: EdgeInsets.Only(bottom: viewPadding),
                ViewInsets: EdgeInsets.Only(bottom: keyboardHeight)),
            floatingActionButton,
            bottomNavigationBar: true,
            resizeToAvoidBottomInset: false,
            mini: mini));
        Near(bottomNavigationBarRect, tester.GetRect(Find.ByKey(floatingActionButton)));

        // BottomNavigationBar + BottomSheet default
        tester.PumpWidget(BuildTest(
            location,
            new MediaQueryData(
                Padding: EdgeInsets.Only(bottom: viewPadding),
                ViewPadding: EdgeInsets.Only(bottom: viewPadding)),
            floatingActionButton,
            bottomNavigationBar: true,
            bottomSheet: true,
            mini: mini));
        Near(bottomSheetRect, tester.GetRect(Find.ByKey(floatingActionButton)));
        // Present keyboard and check position, FAB position changes
        tester.PumpWidget(BuildTest(
            location,
            new MediaQueryData(
                Padding: EdgeInsets.Only(bottom: viewPadding),
                ViewPadding: EdgeInsets.Only(bottom: viewPadding),
                ViewInsets: EdgeInsets.Only(bottom: keyboardHeight)),
            floatingActionButton,
            bottomNavigationBar: true,
            bottomSheet: true,
            mini: mini));
        Near(
            bottomSheetRect.Translate(0.0, -keyboardHeight + bottomNavHeight),
            tester.GetRect(Find.ByKey(floatingActionButton)));
        // The FAB should be away from the keyboard
        Assert.True(tester.GetRect(Find.ByKey(floatingActionButton)).Bottom < scaffoldHeight - keyboardHeight);

        // BottomNavigationBar + BottomSheet with resizeToAvoidBottomInset: false
        // With keyboard presented, should maintain default position
        tester.PumpWidget(BuildTest(
            location,
            new MediaQueryData(
                Padding: EdgeInsets.Only(bottom: viewPadding),
                ViewPadding: EdgeInsets.Only(bottom: viewPadding),
                ViewInsets: EdgeInsets.Only(bottom: keyboardHeight)),
            floatingActionButton,
            bottomNavigationBar: true,
            bottomSheet: true,
            resizeToAvoidBottomInset: false,
            mini: mini));
        Near(bottomSheetRect, tester.GetRect(Find.ByKey(floatingActionButton)));

        // SnackBar default
        tester.PumpWidget(BuildTest(
            location,
            new MediaQueryData(ViewPadding: EdgeInsets.Only(bottom: viewPadding)),
            floatingActionButton,
            mini: mini));
        tester.Tap(Find.ByKey(floatingActionButton));
        tester.PumpAndSettle(); // Show SnackBar
        Near(snackBarRect, tester.GetRect(Find.ByKey(floatingActionButton)));

        // SnackBar with BottomNavigationBar
        tester.PumpWidget(BuildTest(
            location,
            new MediaQueryData(
                Padding: EdgeInsets.Only(bottom: viewPadding),
                ViewPadding: EdgeInsets.Only(bottom: viewPadding)),
            floatingActionButton,
            bottomNavigationBar: true,
            mini: mini));
        tester.Tap(Find.ByKey(floatingActionButton));
        tester.PumpAndSettle(); // Show SnackBar
        Near(snackBarRect.Translate(0.0, -bottomNavHeight), tester.GetRect(Find.ByKey(floatingActionButton)));

        // SnackBar when resized for presented keyboard
        tester.PumpWidget(BuildTest(
            location,
            new MediaQueryData(
                ViewPadding: EdgeInsets.Only(bottom: viewPadding),
                ViewInsets: EdgeInsets.Only(bottom: keyboardHeight)),
            floatingActionButton,
            mini: mini));
        tester.Tap(Find.ByKey(floatingActionButton));
        tester.PumpAndSettle(); // Show SnackBar
        Near(snackBarRect.Translate(0.0, -keyboardHeight), tester.GetRect(Find.ByKey(floatingActionButton)));
        // The FAB should be away from the keyboard
        Assert.True(tester.GetRect(Find.ByKey(floatingActionButton)).Bottom < scaffoldHeight - keyboardHeight);
    }

    [Fact(DisplayName = "startDocked")]
    public void StartDocked2()
    {
        using FrameworkDartTester tester = CreateTester();
        var defaultRect = Rect.FromLTRB(16.0, 494.0, 72.0, 550.0);
        // Positioned relative to BottomNavigationBar
        var bottomNavigationBarRect = Rect.FromLTRB(16.0, 466.0, 72.0, 522.0);
        // Positioned relative to BottomNavigationBar & BottomSheet
        var bottomSheetRect = Rect.FromLTRB(16.0, 366.0, 72.0, 422.0);
        // Positioned relative to SnackBar
        var snackBarRect = Rect.FromLTRB(16.0, 486.0, 72.0, 542.0);
        RunDockedTests(
            tester,
            FloatingActionButtonLocation.StartDocked,
            defaultRect: defaultRect,
            bottomNavigationBarRect: bottomNavigationBarRect,
            bottomSheetRect: bottomSheetRect,
            snackBarRect: snackBarRect);
    }

    [Fact(DisplayName = "miniStartDocked")]
    public void MiniStartDocked2()
    {
        using FrameworkDartTester tester = CreateTester();
        var defaultRect = Rect.FromLTRB(12.0, 502.0, 60.0, 550.0);
        // Positioned relative to BottomNavigationBar
        var bottomNavigationBarRect = Rect.FromLTRB(12.0, 470.0, 60.0, 518.0);
        // Positioned relative to BottomNavigationBar & BottomSheet
        var bottomSheetRect = Rect.FromLTRB(12.0, 370.0, 60.0, 418.0);
        // Positioned relative to SnackBar
        var snackBarRect = Rect.FromLTRB(12.0, 494.0, 60.0, 542.0);
        RunDockedTests(
            tester,
            FloatingActionButtonLocation.MiniStartDocked,
            defaultRect: defaultRect,
            bottomNavigationBarRect: bottomNavigationBarRect,
            bottomSheetRect: bottomSheetRect,
            snackBarRect: snackBarRect,
            mini: true);
    }

    [Fact(DisplayName = "centerDocked")]
    public void CenterDocked2()
    {
        using FrameworkDartTester tester = CreateTester();
        var defaultRect = Rect.FromLTRB(372.0, 494.0, 428.0, 550.0);
        // Positioned relative to BottomNavigationBar
        var bottomNavigationBarRect = Rect.FromLTRB(372.0, 466.0, 428.0, 522.0);
        // Positioned relative to BottomNavigationBar & BottomSheet
        var bottomSheetRect = Rect.FromLTRB(372.0, 366.0, 428.0, 422.0);
        // Positioned relative to SnackBar
        var snackBarRect = Rect.FromLTRB(372.0, 486.0, 428.0, 542.0);
        RunDockedTests(
            tester,
            FloatingActionButtonLocation.CenterDocked,
            defaultRect: defaultRect,
            bottomNavigationBarRect: bottomNavigationBarRect,
            bottomSheetRect: bottomSheetRect,
            snackBarRect: snackBarRect);
    }

    [Fact(DisplayName = "miniCenterDocked")]
    public void MiniCenterDocked()
    {
        using FrameworkDartTester tester = CreateTester();
        var defaultRect = Rect.FromLTRB(376.0, 502.0, 424.0, 550.0);
        // Positioned relative to BottomNavigationBar
        var bottomNavigationBarRect = Rect.FromLTRB(376.0, 470.0, 424.0, 518.0);
        // Positioned relative to BottomNavigationBar & BottomSheet
        var bottomSheetRect = Rect.FromLTRB(376.0, 370.0, 424.0, 418.0);
        // Positioned relative to SnackBar
        var snackBarRect = Rect.FromLTRB(376.0, 494.0, 424.0, 542.0);
        RunDockedTests(
            tester,
            FloatingActionButtonLocation.MiniCenterDocked,
            defaultRect: defaultRect,
            bottomNavigationBarRect: bottomNavigationBarRect,
            bottomSheetRect: bottomSheetRect,
            snackBarRect: snackBarRect,
            mini: true);
    }

    [Fact(DisplayName = "endDocked")]
    public void EndDocked2()
    {
        using FrameworkDartTester tester = CreateTester();
        var defaultRect = Rect.FromLTRB(728.0, 494.0, 784.0, 550.0);
        // Positioned relative to BottomNavigationBar
        var bottomNavigationBarRect = Rect.FromLTRB(728.0, 466.0, 784.0, 522.0);
        // Positioned relative to BottomNavigationBar & BottomSheet
        var bottomSheetRect = Rect.FromLTRB(728.0, 366.0, 784.0, 422.0);
        // Positioned relative to SnackBar
        var snackBarRect = Rect.FromLTRB(728.0, 486.0, 784.0, 542.0);
        RunDockedTests(
            tester,
            FloatingActionButtonLocation.EndDocked,
            defaultRect: defaultRect,
            bottomNavigationBarRect: bottomNavigationBarRect,
            bottomSheetRect: bottomSheetRect,
            snackBarRect: snackBarRect);
    }

    [Fact(DisplayName = "miniEndDocked")]
    public void MiniEndDocked2()
    {
        using FrameworkDartTester tester = CreateTester();
        var defaultRect = Rect.FromLTRB(740.0, 502.0, 788.0, 550.0);
        // Positioned relative to BottomNavigationBar
        var bottomNavigationBarRect = Rect.FromLTRB(740.0, 470.0, 788.0, 518.0);
        // Positioned relative to BottomNavigationBar & BottomSheet
        var bottomSheetRect = Rect.FromLTRB(740.0, 370.0, 788.0, 418.0);
        // Positioned relative to SnackBar
        var snackBarRect = Rect.FromLTRB(740.0, 494.0, 788.0, 542.0);
        RunDockedTests(
            tester,
            FloatingActionButtonLocation.MiniEndDocked,
            defaultRect: defaultRect,
            bottomNavigationBarRect: bottomNavigationBarRect,
            bottomSheetRect: bottomSheetRect,
            snackBarRect: snackBarRect,
            mini: true);
    }

    private static void RunTopTests(
        FrameworkDartTester tester,
        FloatingActionButtonLocation location,
        Rect defaultRect,
        Rect appBarRect,
        bool mini = false)
    {
        double viewPadding = 50.0;
        Key floatingActionButton = new UniqueKey();
        // Default
        tester.PumpWidget(BuildTest(
            location,
            new MediaQueryData(ViewPadding: EdgeInsets.Only(top: viewPadding)),
            floatingActionButton,
            mini: mini));
        Near(defaultRect, tester.GetRect(Find.ByKey(floatingActionButton)));

        // AppBar default
        tester.PumpWidget(BuildTest(
            location,
            new MediaQueryData(ViewPadding: EdgeInsets.Only(top: viewPadding)),
            floatingActionButton,
            appBar: true,
            mini: mini));
        Near(appBarRect, tester.GetRect(Find.ByKey(floatingActionButton)));
    }

    [Fact(DisplayName = "centerTop")]
    public void CenterTop2()
    {
        using FrameworkDartTester tester = CreateTester();
        var defaultRect = Rect.FromLTRB(372.0, 50.0, 428.0, 106.0);
        // Positioned relative to AppBar
        var appBarRect = Rect.FromLTRB(372.0, 28.0, 428.0, 84.0);
        RunTopTests(tester, FloatingActionButtonLocation.CenterTop, defaultRect: defaultRect, appBarRect: appBarRect);
    }

    [Fact(DisplayName = "miniCenterTop")]
    public void MiniCenterTop()
    {
        using FrameworkDartTester tester = CreateTester();
        var defaultRect = Rect.FromLTRB(376.0, 50.0, 424.0, 98.0);
        // Positioned relative to AppBar
        var appBarRect = Rect.FromLTRB(376.0, 32.0, 424.0, 80.0);
        RunTopTests(
            tester,
            FloatingActionButtonLocation.MiniCenterTop,
            defaultRect: defaultRect,
            appBarRect: appBarRect,
            mini: true);
    }

    [Fact(DisplayName = "endTop")]
    public void EndTop2()
    {
        using FrameworkDartTester tester = CreateTester();
        var defaultRect = Rect.FromLTRB(728.0, 50.0, 784.0, 106.0);
        // Positioned relative to AppBar
        var appBarRect = Rect.FromLTRB(728.0, 28.0, 784.0, 84.0);
        RunTopTests(tester, FloatingActionButtonLocation.EndTop, defaultRect: defaultRect, appBarRect: appBarRect);
    }

    [Fact(DisplayName = "miniEndTop")]
    public void MiniEndTop2()
    {
        using FrameworkDartTester tester = CreateTester();
        var defaultRect = Rect.FromLTRB(740.0, 50.0, 788.0, 98.0);
        // Positioned relative to AppBar
        var appBarRect = Rect.FromLTRB(740.0, 32.0, 788.0, 80.0);
        RunTopTests(
            tester,
            FloatingActionButtonLocation.MiniEndTop,
            defaultRect: defaultRect,
            appBarRect: appBarRect,
            mini: true);
    }

    private sealed class GeometryListener : StatefulWidget
    {
        public GeometryListener()
        {
        }

        public override State CreateState() => new GeometryListenerState();
    }

    private sealed class GeometryListenerState : State<GeometryListener>
    {
        public override Widget Build(BuildContext context)
        {
            return new CustomPaint(painter: Cache);
        }

        public int NumNotifications { get; set; } = 0;

        public IValueListenable<ScaffoldGeometry>? GeometryListenable { get; set; }

        public GeometryCachePainter Cache { get; set; } = null!;

        public override void DidChangeDependencies()
        {
            base.DidChangeDependencies();
            IValueListenable<ScaffoldGeometry> newListenable = Scaffold.GeometryOf(Context);
            if (Equals(GeometryListenable, newListenable))
            {
                return;
            }

            GeometryListenable?.RemoveListener(OnGeometryChanged);
            GeometryListenable = With(newListenable, it =>
            {
                it.AddListener(OnGeometryChanged);
            });
            Cache = new GeometryCachePainter(GeometryListenable!);
        }

        public void OnGeometryChanged()
        {
            NumNotifications += 1;
        }
    }

    private static readonly double LeftOffsetX = 44.0;

    private static readonly double CenterOffsetX = 400.0;

    private static readonly double RightOffsetX = 756.0;

    private static readonly double MiniLeftOffsetX = LeftOffsetX
        - FloatingActionButtonLocation.MiniButtonOffsetAdjustment;

    private static readonly double MiniRightOffsetX = RightOffsetX
        + FloatingActionButtonLocation.MiniButtonOffsetAdjustment;

    private static readonly double TopOffsetY = 56.0;

    private static readonly double FloatOffsetY = 500.0;

    private static readonly double DockedOffsetY = 544.0;

    private static readonly double ContainedOffsetY = 544.0 + 56.0 / 2;

    private static readonly double MiniFloatOffsetY = FloatOffsetY
        + FloatingActionButtonLocation.MiniButtonOffsetAdjustment;

    private static Widget SingleFabScaffold(
        FloatingActionButtonLocation location,
        bool useMaterial3 = false,
        FloatingActionButtonAnimator? animator = null,
        bool mini = false,
        TextDirection textDirection = TextDirection.Ltr)
    {
        return new MaterialApp(
            theme: new ThemeData(useMaterial3: useMaterial3),
            home: new Directionality(
                textDirection: textDirection,
                child: new Scaffold(
                    appBar: new AppBar(title: new Text("FloatingActionButtonLocation Test.")),
                    bottomNavigationBar: new BottomNavigationBar(items: [
                        new BottomNavigationBarItem(icon: new Icon(Icons.Home), label: "Home"),
                        new BottomNavigationBarItem(icon: new Icon(Icons.School), label: "School")
                    ]),
                    floatingActionButton: new FloatingActionButton(
                        onPressed: () => { },
                        mini: mini,
                        child: new Icon(Icons.BeachAccess)),
                    floatingActionButtonLocation: location,
                    floatingActionButtonAnimator: animator)));
    }

    private sealed class GeometryCachePainter : CustomPainter
    {
        public GeometryCachePainter(
            IValueListenable<ScaffoldGeometry> geometryListenable) : base(repaint: geometryListenable)
        {
            GeometryListenable = geometryListenable;
        }

        public IValueListenable<ScaffoldGeometry> GeometryListenable { get; }

        public ScaffoldGeometry Value { get; set; } = null!;

        public override void Paint(Canvas canvas, Size size)
        {
            Value = GeometryListenable.Value;
        }

        public override bool ShouldRepaint(CustomPainter oldDelegate)
        {
            return true;
        }
    }

    private static Widget BuildFrame(
        bool showFab = true,
        FloatingActionButtonLocation? location = null,
        GeometryListener? listener = null,
        TextDirection textDirection = TextDirection.Ltr,
        EdgeInsets? viewInsets = null,
        Widget? bab = null)
    {
        FloatingActionButton? fab = showFab
            ? new FloatingActionButton(onPressed: null, child: new Text("1"))
            : null;
        EdgeInsets viewInsetsValue = viewInsets ?? EdgeInsets.Only(bottom: 200.0);
        return new Localizations(
            locale: new Locale("en", "us"),
            delegates: [DefaultWidgetsLocalizations.Delegate, DefaultMaterialLocalizations.Delegate],
            child: new Directionality(
                textDirection: textDirection,
                child: new MediaQuery(
                    data: new MediaQueryData(ViewInsets: viewInsetsValue),
                    child: new Scaffold(
                        appBar: new AppBar(title: new Text("FabLocation Test")),
                        floatingActionButtonLocation: location,
                        floatingActionButton: fab,
                        bottomNavigationBar: bab,
                        body: listener))));
    }

    private sealed class StartTopFloatingActionButtonLocation : FloatingActionButtonLocation
    {
        public StartTopFloatingActionButtonLocation()
        {
        }

        public override Offset GetOffset(ScaffoldPrelayoutGeometry scaffoldGeometry)
        {
            double fabX = default;
            switch (scaffoldGeometry.TextDirection)
            {
                case TextDirection.Rtl:
                    double startPadding = 16.0 + scaffoldGeometry.MinInsets.Right;
                    fabX = scaffoldGeometry.ScaffoldSize.Width - scaffoldGeometry.FloatingActionButtonSize.Width
                        - startPadding;
                    break;
                case TextDirection.Ltr:
                    fabX = 16.0 + scaffoldGeometry.MinInsets.Left;
                    break;
            }
            double fabY = scaffoldGeometry.ContentTop - (scaffoldGeometry.FloatingActionButtonSize.Height / 2.0);
            return new Offset(fabX, fabY);
        }
    }

    private sealed class AlmostEndFloatFabLocation : StandardFabLocation
    {
        public override double GetOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment)
        {
            double directionalAdjustment = scaffoldGeometry.TextDirection == TextDirection.Ltr ? -50.0 : 50.0;
            return FabEndOffsetX.GetOffsetX(scaffoldGeometry, adjustment) + directionalAdjustment;
        }

        public override double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
            FabFloatOffsetY.GetOffsetY(scaffoldGeometry, adjustment);
    }

    private sealed class QuarterEndTopFabLocation : StandardFabLocation
    {
        public override double GetOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
            (FabEndOffsetX.GetOffsetX(scaffoldGeometry, adjustment) * 0.75)
            + (((StandardFabLocation)StartFloat).GetOffsetX(scaffoldGeometry, adjustment) * 0.25);

        public override double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
            FabTopOffsetY.GetOffsetY(scaffoldGeometry, adjustment);
    }
}
