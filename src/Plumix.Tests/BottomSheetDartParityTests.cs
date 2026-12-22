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

// Dart parity source: material_ui/lib/src/bottom_sheet.dart
// Mirrors material-ui-src/test/bottom_sheet_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class BottomSheetDartParityTests : IDisposable
{
    private static readonly Finder SheetText = Find.Text("BottomSheet");

    private readonly FrameworkDartTester _tester;

    public BottomSheetDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
        // flutter_test: defaultTargetPlatform == android.
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.Android;
        _tester = new FrameworkDartTester(fakeGestureTimers: true, semanticsEnabled: true);
    }

    public void Dispose()
    {
        _tester.Dispose();
        PlatformDefaults.DebugTargetPlatformOverride = null;
        FocusManager.Instance.ResetForTests();
    }

    private static ThemeData Ahem(bool useMaterial3 = true, BottomSheetThemeData? sheetTheme = null) =>
        new(useMaterial3: useMaterial3, fontFamily: TestFonts.Ahem, bottomSheetTheme: sheetTheme);

    private BuildContext PumpApp(ThemeData? theme = null, Func<Widget, Widget>? builder = null)
    {
        _tester.PumpWidget(new MaterialApp(
            theme: theme ?? Ahem(),
            builder: builder is null ? null : (_, child) => builder(child!),
            home: new Center(child: new Text("Test"))));
        return _tester.Element(Find.Text("Test"));
    }

    private LabeledGlobalKey<ScaffoldState> PumpScaffold(ThemeData? theme = null)
    {
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        _tester.PumpWidget(new MaterialApp(
            theme: theme ?? Ahem(),
            home: new Scaffold(key: scaffoldKey, body: new Center(child: new Text("body")))));
        return scaffoldKey;
    }

    private void DragSheet(double dy) => _tester.Drag(SheetText, new Offset(0.0, dy));

    // Flutter: 'Throw if enable drag without an animation controller'
    [DebugOnlyFact]
    public void DragWithoutAnimationControllerAsserts()
    {
        _tester.PumpWidget(new MaterialApp(home: new BottomSheet(
            onClosing: () => { },
            builder: _ => new SizedBox(height: 200, child: new Text("BottomSheet")))));
        FlutterExceptionHandler? handler = FlutterError.OnError;
        FlutterErrorDetails? error = null;
        FlutterError.OnError = details => error ??= details;
        try
        {
            DragSheet(150.0);
        }
        finally
        {
            FlutterError.OnError = handler;
        }

        Assert.NotNull(error);
        Assert.Contains("'BottomSheet.animationController' cannot be null", error.Exception!.ToString());
    }

    // Dart's `_handleDragStart` has no assert: the start callback runs before the update reports the problem.
    [Fact]
    public void DragStartIsReportedWithoutAnAnimationController()
    {
        int started = 0;
        _tester.PumpWidget(new MaterialApp(home: new BottomSheet(
            onClosing: () => { },
            onDragStart: _ => started++,
            builder: _ => new SizedBox(height: 200, child: new Text("BottomSheet")))));
        FlutterExceptionHandler? handler = FlutterError.OnError;
        FlutterError.OnError = _ => { };
        try
        {
            DragSheet(150.0);
        }
        finally
        {
            FlutterError.OnError = handler;
        }

        Assert.Equal(1, started);
    }

    // Flutter: 'Disposing app while bottom sheet is disappearing does not crash'
    [Fact]
    public void DisposingWhileDisappearing()
    {
        BuildContext context = PumpApp();
        Task<object?> result = MaterialBottomSheets.ShowModalBottomSheet<object>(context, _ => new Text("BottomSheet"));
        _tester.PumpAndSettle();
        Finds.OneWidget(SheetText);
        Assert.False(result.IsCompleted);
        _tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        _tester.Pump();
        _tester.PumpWidget(new Container());
        Assert.Null(_tester.TakeException());
    }

    // Flutter: 'Swiping down a BottomSheet should dismiss it by default / when enableDrag is ...'
    [Theory]
    [InlineData(null, true)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    public void SwipingDownAPersistentSheet(bool? enableDrag, bool dismissed)
    {
        ScaffoldState scaffold = PumpScaffold().CurrentState!;
        PersistentBottomSheetController controller = scaffold.ShowBottomSheet(
            _ => new SizedBox(height: 200.0, child: new Text("BottomSheet")),
            enableDrag: enableDrag);
        _tester.PumpAndSettle();
        Finds.OneWidget(SheetText);
        DragSheet(150.0);
        _tester.PumpAndSettle();
        Assert.Equal(dismissed, controller.Closed.IsCompleted);
        Assert.Equal(!dismissed, _tester.Any(SheetText));
    }

    // Flutter: 'Tapping on a BottomSheet should not trigger a rebuild when enableDrag is true'
    [Fact]
    public void TappingAPersistentSheetDoesNotRebuildIt()
    {
        int buildCount = 0;
        PumpScaffold().CurrentState!.ShowBottomSheet(
            _ =>
            {
                buildCount++;
                return new SizedBox(height: 200.0, child: new Text("BottomSheet"));
            },
            enableDrag: true);
        _tester.PumpAndSettle();
        Assert.Equal(1, buildCount);
        _tester.Tap(SheetText);
        _tester.PumpAndSettle();
        Assert.Equal(1, buildCount);
    }

    // Flutter: 'Modal BottomSheet builder should only be called once',
    // 'Swiping down a modal BottomSheet should (not) dismiss it ...'
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SwipingDownAModalSheet(bool enableDrag)
    {
        int builds = 0;
        BuildContext context = PumpApp();
        Task<object?> result = MaterialBottomSheets.ShowModalBottomSheet<object>(
            context,
            _ =>
            {
                builds++;
                return new Text("BottomSheet");
            },
            isDismissible: false,
            enableDrag: enableDrag);
        _tester.PumpAndSettle();
        Assert.Equal(1, builds);
        DragSheet(150.0);
        _tester.PumpAndSettle();
        Assert.Equal(1, builds);
        Assert.Equal(enableDrag, result.IsCompleted);
        Assert.Equal(!enableDrag, _tester.Any(SheetText));
    }

    // Flutter: 'Tapping on a modal BottomSheet should not dismiss it',
    // 'Tapping outside a modal BottomSheet should (not) dismiss it ...'
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TappingInsideAndOutsideAModalSheet(bool isDismissible)
    {
        BuildContext context = PumpApp();
        Task<object?> result = MaterialBottomSheets.ShowModalBottomSheet<object>(
            context,
            _ => new Text("BottomSheet"),
            isDismissible: isDismissible);
        _tester.PumpAndSettle();
        _tester.Tap(SheetText);
        _tester.PumpAndSettle();
        Finds.OneWidget(SheetText);
        Assert.False(result.IsCompleted);
        _tester.TapAt(new Offset(20.0, 20.0));
        _tester.PumpAndSettle();
        Assert.Equal(isDismissible, result.IsCompleted);
        Assert.Equal(!isDismissible, _tester.Any(SheetText));
    }

    // Flutter: 'Verify that the BottomSheet animates non-linearly',
    // 'Verify that accessibleNavigation has no impact on the BottomSheet animation'
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AnimatesNonLinearly(bool accessibleNavigation)
    {
        BuildContext context = PumpApp(builder: child => new MediaQuery(
            data: new MediaQueryData(AccessibleNavigation: accessibleNavigation),
            child: child));
        MaterialBottomSheets.ShowModalBottomSheet<object>(context, _ => new Text("BottomSheet"));
        _tester.Pump();
        CheckNonLinear();
        _tester.PumpAndSettle();
        _tester.TapAt(new Offset(20.0, 20.0));
        _tester.Pump();
        CheckNonLinear();
        _tester.PumpAndSettle();
        Finds.Nothing(SheetText);
    }

    // Dart's `checkNonLinearAnimation`.
    private void CheckNonLinear()
    {
        double first = _tester.GetCenter(SheetText).Dy;
        _tester.Pump(TimeSpan.FromMilliseconds(30));
        double second = _tester.GetCenter(SheetText).Dy;
        _tester.Pump(TimeSpan.FromMilliseconds(30));
        double third = _tester.GetCenter(SheetText).Dy;
        double velocity1 = (second - first) / 30;
        double velocity2 = (third - second) / 30;
        Assert.True(Math.Abs(velocity1 - velocity2) > 0.01, $"{velocity1} {velocity2}");
    }

    // Flutter: 'modal BottomSheet has no top MediaQuery', 'modal BottomSheet can insert a SafeArea'
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SafeAreaAndMediaQuery(bool useSafeArea)
    {
        BuildContext context = PumpApp(builder: child => new MediaQuery(
            data: new MediaQueryData(Padding: EdgeInsets.All(50.0), Size: new Size(400.0, 600.0)),
            child: child));
        BuildContext inner = null!;
        MaterialBottomSheets.ShowModalBottomSheet<object>(
            context,
            sheetContext =>
            {
                inner = sheetContext;
                return new Container();
            },
            useSafeArea: useSafeArea);
        _tester.PumpAndSettle();
        if (useSafeArea)
        {
            SafeArea safeArea = _tester.Widget<SafeArea>(Find.ByType<SafeArea>());
            Assert.True(safeArea is { Left: true, Top: true, Right: true, Bottom: false });
            Assert.Equal(EdgeInsets.FromLTRB(0, 0, 0, 50.0), MediaQuery.Of(inner).Padding);
        }
        else
        {
            Finds.Nothing(Find.ByType<SafeArea>());
            Assert.Equal(0.0, MediaQuery.Of(inner).Padding.Top);
        }
    }

    // Flutter: 'Verify that visual properties are passed through'
    [Fact]
    public void VisualPropertiesArePassedThrough()
    {
        var shape = new BeveledRectangleBorder(borderRadius: BorderRadius.Circular(12));
        MaterialBottomSheets.ShowModalBottomSheet<object>(
            PumpApp(),
            _ => new Text("BottomSheet"),
            backgroundColor: MaterialColors.Pink,
            barrierColor: MaterialColors.Red,
            elevation: 9.0,
            shape: shape,
            clipBehavior: Clip.AntiAlias);
        _tester.PumpAndSettle();
        BottomSheet sheet = _tester.Widget<BottomSheet>(Find.ByType<BottomSheet>());
        Assert.Equal(MaterialColors.Pink, sheet.BackgroundColor);
        Assert.Equal(9.0, sheet.Elevation);
        Assert.Equal(shape, sheet.Shape);
        Assert.Equal(Clip.AntiAlias, sheet.ClipBehavior);
        Assert.Equal(
            MaterialColors.Red,
            _tester.WidgetList<ModalBarrier>(Find.ByType<ModalBarrier>()).Last().Color);
    }

    // Flutter: 'Material3 - BottomSheet uses fallback values', '... has transparent shadow'
    [Fact]
    public void Material3Fallbacks()
    {
        _tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new BottomSheet(
            onClosing: () => { },
            builder: _ => new Container()))));
        Finder finder = Find.Descendant(of: Find.ByType<BottomSheet>(), matching: Find.ByType<MaterialWidget>());
        MaterialWidget material = _tester.Widget<MaterialWidget>(finder);
        ColorScheme colors = Theme.Of(_tester.Element(finder)).ColorScheme;
        Assert.Equal(colors.SurfaceContainerLow, material.Color);
        Assert.Equal(MaterialColors.Transparent, material.SurfaceTintColor);
        Assert.Equal(MaterialColors.Transparent, material.ShadowColor);
        Assert.Equal(1.0, material.Elevation);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.Vertical(top: Radius.Circular(28.0))),
            material.Shape);
        Assert.Equal(640.0, _tester.GetSize(finder).Width);
    }

    // Flutter: 'Drag handle color can take WidgetStateProperty'
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void DragHandleColorResolvesStates(bool modal)
    {
        Color defaultColor = MaterialColors.Blue;
        Color hoveringColor = MaterialColors.Green;
        LabeledGlobalKey<ScaffoldState> scaffoldKey = PumpScaffold(Ahem(sheetTheme: new BottomSheetThemeData(
            DragHandleColor: WidgetStateColor.ResolveWith(
                states => states.Contains(WidgetState.Hovered) ? hoveringColor : defaultColor))));
        if (modal)
        {
            MaterialBottomSheets.ShowModalBottomSheet<object>(
                scaffoldKey.CurrentContext!,
                _ => new Text("BottomSheet"),
                showDragHandle: true);
        }
        else
        {
            scaffoldKey.CurrentState!.ShowBottomSheet(
                _ => new SizedBox(height: 200.0, child: new Text("BottomSheet")),
                showDragHandle: true);
        }

        _tester.PumpAndSettle();
        Finder dragHandle = Find.BySemanticsLabel("Dismiss");
        Assert.Equal(new Size(48.0, 48.0), _tester.GetSize(dragHandle));

        Color? HandleColor() => ((BoxDecoration)_tester.Widget<Container>(
            Find.Descendant(of: dragHandle, matching: Find.ByType<Container>())).Decoration!).Color;

        Assert.Equal(defaultColor, HandleColor());
        var gesture = _tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(new Offset(0.0, 0.0));
        gesture.MoveTo(_tester.GetCenter(dragHandle));
        _tester.Pump();
        Assert.Equal(hoveringColor, HandleColor());
        gesture.MoveTo(new Offset(0.0, 0.0));
        _tester.Pump();
        Assert.Equal(defaultColor, HandleColor());
        gesture.RemovePointer();
    }

    // Flutter: 'Drag handle interactive area size at ...'
    [Theory]
    [InlineData(20.0, 20.0, 48.0, 48.0)]
    [InlineData(100.0, 50.0, 100.0, 50.0)]
    public void DragHandleInteractiveArea(double width, double height, double expectedWidth, double expectedHeight)
    {
        BuildContext context = PumpApp(Ahem(sheetTheme: new BottomSheetThemeData(
            DragHandleSize: new Size(width, height))));
        MaterialBottomSheets.ShowModalBottomSheet<object>(
            context,
            _ => new Text("BottomSheet"),
            showDragHandle: true);
        _tester.PumpAndSettle();
        Assert.Equal(
            new Size(expectedWidth, expectedHeight),
            _tester.GetSize(Find.BySemanticsLabel("Dismiss")));
    }

    // Flutter: 'showModalBottomSheet does not use root Navigator by default', '... when specified'
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RootNavigator(bool useRootNavigator)
    {
        BuildContext inner = null!;
        _tester.PumpWidget(new MaterialApp(home: new Scaffold(
            body: new Navigator(onGenerateRoute: _ => new MaterialPageRoute(context =>
            {
                inner = context;
                return new Center(child: new Text("Show bottom sheet"));
            })),
            bottomNavigationBar: new BottomNavigationBar(items:
            [
                new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "Item 1"),
                new BottomNavigationBarItem(icon: new Icon(Icons.Style), label: "Item 2"),
            ]))));
        MaterialBottomSheets.ShowModalBottomSheet<object>(
            inner,
            _ => new Text("Modal bottom sheet"),
            useRootNavigator: useRootNavigator);
        _tester.PumpAndSettle();
        double barHeight = _tester.GetSize(Find.ByType<BottomNavigationBar>()).Height;
        Assert.Equal(
            useRootNavigator ? 600.0 : 600.0 - barHeight,
            _tester.GetBottomLeft(Find.ByType<BottomSheet>()).Dy,
            3);
    }

    // Flutter: 'Verify that route settings can be set in the showModalBottomSheet'
    [Fact]
    public void RouteSettingsReachTheSheet()
    {
        var settings = new RouteSettings("route_name", "route_argument");
        RouteSettings? retrieved = null;
        MaterialBottomSheets.ShowModalBottomSheet<object>(
            PumpApp(),
            context =>
            {
                retrieved = ModalRoute.SettingsOf(context);
                return new Text("BottomSheet");
            },
            routeSettings: settings);
        _tester.PumpAndSettle();
        Assert.Equal(settings, retrieved);
    }

    // Flutter: 'Verify showModalBottomSheet use AnimationController if provided.',
    // 'the framework do not dispose the transitionAnimationController provided by user.' and the persistent twins
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void UsesAProvidedAnimationController(bool modal)
    {
        TimeSpan two = TimeSpan.FromSeconds(2);
        var controller = new AnimationController(duration: two, reverseDuration: two);
        LabeledGlobalKey<ScaffoldState> scaffoldKey = PumpScaffold();
        if (modal)
        {
            MaterialBottomSheets.ShowModalBottomSheet<object>(
                scaffoldKey.CurrentContext!,
                _ => new Text("BottomSheet"),
                transitionAnimationController: controller);
        }
        else
        {
            MaterialBottomSheets.ShowBottomSheet(
                _tester.Element(Find.Text("body")),
                _ => new Text("BottomSheet"),
                transitionAnimationController: controller);
        }

        _tester.Pump();
        Finds.OneWidget(SheetText);
        _tester.Pump(two);
        Assert.Equal(1.0, controller.Value);
        _tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        _tester.Pump();
        _tester.Pump(two);
        // The bottom sheet should still be present at the very end of the animation.
        Finds.OneWidget(SheetText);
        _tester.Pump(TimeSpan.FromMilliseconds(1));
        Finds.Nothing(SheetText);
        _tester.PumpWidget(SizedBox.Shrink());
        controller.Dispose();
        Assert.Null(_tester.TakeException());
    }

    // Flutter: 'Each of the internal animation controllers should be disposed by the framework.'
    [Fact]
    public void InternalControllersAreDisposed()
    {
        ScaffoldState scaffold = PumpScaffold().CurrentState!;
        for (int i = 0; i < 2; i++)
        {
            scaffold.ShowBottomSheet(_ => new SizedBox(height: 200.0));
            _tester.Pump();
            Finds.OneWidget(Find.ByType<BottomSheet>());
        }

        _tester.PumpWidget(SizedBox.Shrink());
        Assert.Null(_tester.TakeException());
    }

    // Flutter: 'ModalBottomSheetRoute shows BottomSheet correctly'
    [Fact]
    public void RouteShowsTheSheet()
    {
        Navigator.Of(PumpApp()).Push(new ModalBottomSheetRoute<object>(
            isScrollControlled: false,
            builder: _ => new Container()));
        _tester.PumpAndSettle();
        Finds.OneWidget(Find.ByType<BottomSheet>());
    }

    // Flutter: group 'Modal BottomSheet avoids overlapping display features'
    [Theory]
    [InlineData(1000.0, TextDirection.Ltr, 410.0, 800.0)]
    [InlineData(null, TextDirection.Rtl, 410.0, 800.0)]
    [InlineData(null, TextDirection.Ltr, 0.0, 390.0)]
    public void AvoidsDisplayFeatures(double? anchor, TextDirection textDirection, double left, double right)
    {
        BuildContext context = PumpApp(builder: child => new MediaQuery(
            data: new MediaQueryData(
                Size: new Size(800, 600),
                DisplayFeatures:
                [
                    new DisplayFeature(
                        Rect.FromLTRB(390, 0, 410, 600),
                        DisplayFeatureType.Hinge,
                        DisplayFeatureState.Unknown),
                ]),
            child: new Directionality(textDirection, child)));
        MaterialBottomSheets.ShowModalBottomSheet<object>(
            context,
            _ => new Placeholder(),
            anchorPoint: anchor is { } x ? new Offset(x, 0) : null);
        _tester.PumpAndSettle();
        Assert.Equal(left, _tester.GetTopLeft(Find.ByType<Placeholder>()).Dx, 3);
        Assert.Equal(right, _tester.GetBottomRight(Find.ByType<Placeholder>()).Dx, 3);
    }

    // Flutter: group 'constraints'
    [Theory]
    [InlineData("property", null, null, 0.0, 154.0)]
    [InlineData("show", null, null, 0.0, 154.0)]
    [InlineData("modal", null, null, 0.0, 800.0)]
    [InlineData("property", 80.0, null, 360.0, 440.0)]
    [InlineData("show", 80.0, null, 360.0, 440.0)]
    [InlineData("modal", 80.0, null, 360.0, 440.0)]
    [InlineData("show", 80.0, 100.0, 350.0, 450.0)]
    [InlineData("modal", 80.0, 100.0, 350.0, 450.0)]
    public void MaxWidth(string kind, double? themeWidth, double? width, double left, double right)
    {
        ThemeData theme = Ahem(
            useMaterial3: false,
            sheetTheme: themeWidth is { } value
                ? new BottomSheetThemeData(Constraints: new BoxConstraints(MaxWidth: value))
                : null);
        BoxConstraints? constraints = width is { } max ? new BoxConstraints(MaxWidth: max) : null;
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        _tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(
                key: scaffoldKey,
                body: new Center(child: new Text("body")),
                bottomSheet: kind == "property" ? new Text("BottomSheet") : null)));
        if (kind == "show")
        {
            scaffoldKey.CurrentState!.ShowBottomSheet(_ => new Text("BottomSheet"), constraints: constraints);
        }
        else if (kind == "modal")
        {
            MaterialBottomSheets.ShowModalBottomSheet<object>(
                scaffoldKey.CurrentContext!,
                _ => new Text("BottomSheet"),
                constraints: constraints);
        }

        _tester.PumpAndSettle();
        Rect rect = _tester.GetRect(SheetText);
        Assert.Equal(left, rect.Left, 3);
        Assert.Equal(right, rect.Right, 3);
        Assert.Equal(600.0, rect.Bottom, 3);
    }

    // Flutter: 'Material3 - Default constraints are max width 640'
    [Fact]
    public void Material3DefaultWidth()
    {
        _tester.PumpWidget(new MaterialApp(home: new Scaffold(
            body: new Center(child: new Text("body")),
            bottomSheet: new Placeholder(fallbackWidth: 800))));
        Assert.Equal(640.0, _tester.GetSize(Find.ByType<Placeholder>()).Width);
    }

    // Flutter: group 'scrollControlDisabledMaxHeightRatio'
    [Theory]
    [InlineData(false, 9.0 / 16.0, 600.0 * 9.0 / 16.0)]
    [InlineData(false, 8.0 / 16.0, 600.0 * 8.0 / 16.0)]
    [InlineData(true, 8.0 / 16.0, 600.0)]
    public void MaxHeightRatio(bool isScrollControlled, double ratio, double height)
    {
        MaterialBottomSheets.ShowModalBottomSheet<object>(
            PumpApp(),
            _ => SizedBox.Expand(child: new Text("BottomSheet")),
            isScrollControlled: isScrollControlled,
            scrollControlDisabledMaxHeightRatio: ratio);
        _tester.PumpAndSettle();
        Assert.Equal(height, _tester.GetSize(Find.ByType<BottomSheet>()).Height, 3);
    }

    // Flutter: group 'showModalBottomSheet modalBarrierDismissLabel'
    [Theory]
    [InlineData("customLabel", "customLabel")]
    [InlineData(null, "Scrim")]
    public void BarrierLabel(string? label, string expected)
    {
        MaterialBottomSheets.ShowModalBottomSheet<object>(
            PumpApp(),
            _ => new Text("BottomSheet"),
            barrierLabel: label);
        _tester.PumpAndSettle();
        Assert.Equal(
            expected,
            _tester.WidgetList<ModalBarrier>(Find.ByType<ModalBarrier>()).Last().SemanticsLabel);
    }

    private Finder ShowExpandedSheet(bool modal, AnimationStyle? style)
    {
        Key sheetKey = new ValueKey<string>("sheet");
        ScaffoldState scaffold = PumpScaffold().CurrentState!;
        WidgetBuilder builder = _ => SizedBox.Expand(key: sheetKey, child: new Text("BottomSheet"));
        if (modal)
        {
            MaterialBottomSheets.ShowModalBottomSheet<object>(
                scaffold.Context,
                builder,
                sheetAnimationStyle: style);
        }
        else
        {
            scaffold.ShowBottomSheet(builder, sheetAnimationStyle: style);
        }

        _tester.Pump();
        return Find.ByKey(sheetKey);
    }

    // Flutter: 'Bottom sheet animation can be customized', 'Modal bottom sheet default animation',
    // 'Modal bottom sheet animation can be customized'
    [Theory]
    [InlineData(false, 800, 400, 134.6, 0.0)]
    [InlineData(true, 800, 400, 316.7, 262.5)]
    [InlineData(true, 0, 0, 316.7, 262.5)]
    public void AnimationDurations(bool modal, int forward, int reverse, double halfway, double open)
    {
        AnimationStyle? style = forward == 0
            ? null
            : new AnimationStyle(
                Duration: TimeSpan.FromMilliseconds(forward),
                ReverseDuration: TimeSpan.FromMilliseconds(reverse));
        TimeSpan halfForward = TimeSpan.FromMilliseconds((forward == 0 ? 250 : forward) / 2.0);
        TimeSpan halfReverse = TimeSpan.FromMilliseconds((reverse == 0 ? 200 : reverse) / 2.0);
        Finder sheet = ShowExpandedSheet(modal, style);
        _tester.Pump(halfForward);
        Assert.InRange(_tester.GetTopLeft(sheet).Dy, halfway - 0.1, halfway + 0.1);
        _tester.Pump(halfForward);
        Assert.Equal(open, _tester.GetTopLeft(sheet).Dy, 3);
        _tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        _tester.Pump();
        _tester.Pump(halfReverse);
        Assert.InRange(_tester.GetTopLeft(sheet).Dy, halfway - 0.1, halfway + 0.1);
        _tester.Pump(halfReverse);
        Assert.Equal(600.0, _tester.GetTopLeft(sheet).Dy, 3);
        _tester.PumpAndSettle();
        Finds.Nothing(sheet);
    }

    // Flutter: '... AnimationStyle.noAnimation opens and closes immediately'
    [Theory]
    [InlineData(false, 0.0)]
    [InlineData(true, 262.5)]
    public void NoAnimationStyle(bool modal, double open)
    {
        Finder sheet = ShowExpandedSheet(modal, AnimationStyle.NoAnimation);
        Assert.Equal(open, _tester.GetTopLeft(sheet).Dy, 3);
        _tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        _tester.Pump();
        Finds.Nothing(sheet);
    }

    // Flutter: 'ModalBottomSheet uses AnimationStyle curve', '... reverseCurve'
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AnimationCurves(bool reverse)
    {
        Finder sheet = ShowExpandedSheet(
            modal: true,
            reverse ? new AnimationStyle(ReverseCurve: Curves.Linear) : new AnimationStyle(Curve: Curves.Linear));
        if (reverse)
        {
            _tester.PumpAndSettle();
            _tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
            _tester.Pump();
        }

        double[] extents = new double[3];
        for (int i = 0; i < extents.Length; i++)
        {
            _tester.Pump(TimeSpan.FromMilliseconds(50));
            extents[i] = _tester.GetTopLeft(sheet).Dy;
        }

        double step = extents[1] - extents[0];
        Assert.InRange(extents[2] - extents[1], step - 0.1, step + 0.1);
        Assert.True(Math.Abs(step) > 1.0);
        _tester.PumpAndSettle();
    }

    // Flutter: 'requestFocus works correctly in showModalBottomSheet.'
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void RequestFocus(bool requestFocus)
    {
        using var focusNode = new FocusNode();
        _tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Focus(
            focusNode: focusNode,
            child: new Text("Test")))));
        focusNode.RequestFocus();
        _tester.Pump();
        Assert.True(focusNode.HasFocus);
        MaterialBottomSheets.ShowModalBottomSheet<object>(
            _tester.Element(Find.Text("Test")),
            _ => new Text("BottomSheet"),
            requestFocus: requestFocus);
        _tester.PumpAndSettle();
        Assert.Equal(requestFocus, FocusScope.Of(_tester.Element(SheetText)).HasFocus);
        Assert.Equal(!requestFocus, focusNode.HasFocus);
        _tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        _tester.PumpAndSettle();
        Assert.True(focusNode.HasFocus);
    }

    // Flutter: 'BottomSheet does not crash at zero area'
    [Fact]
    public void ZeroArea()
    {
        _tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: SizedBox.Shrink(
            child: new BottomSheet(onClosing: () => { }, builder: _ => new Text("X")))))));
        Assert.Equal(Size.Zero, _tester.GetSize(Find.ByType<BottomSheet>()));
    }

    // Flutter: 'ModalBottomSheet does not jump when drag gesture ends'
    [Fact]
    public void DoesNotJumpWhenADragEnds()
    {
        Key sheetKey = new ValueKey<string>("sheet");
        MaterialBottomSheets.ShowModalBottomSheet<object>(
            PumpApp(),
            _ => SizedBox.Expand(key: sheetKey, child: new SizedBox()),
            showDragHandle: true);
        _tester.PumpAndSettle();
        TestGesture gesture = _tester.CreateGesture();
        gesture.Down(_tester.GetCenter(Find.BySemanticsLabel("Dismiss")));
        foreach (double dy in new[] { 50.0, 50.0, 100.0 })
        {
            gesture.MoveBy(new Offset(0, dy));
            _tester.Pump();
        }

        double before = _tester.GetTopLeft(Find.ByKey(sheetKey)).Dy;
        gesture.Up();
        _tester.Pump();
        Assert.InRange(_tester.GetTopLeft(Find.ByKey(sheetKey)).Dy, before - 0.1, before + 0.1);
        _tester.PumpAndSettle();
    }

    // Dart's `_RenderBottomSheetLayoutWithSizeListener.computeDryBaseline`.
    [Fact]
    public void LayoutReportsADryBaseline()
    {
        MaterialBottomSheets.ShowModalBottomSheet<object>(PumpApp(), _ => new Text("BottomSheet"));
        _tester.PumpAndSettle();
        RenderBottomSheetLayoutWithSizeListener layout = _tester.RenderObject<RenderBottomSheetLayoutWithSizeListener>(
            Find.ByType<BottomSheetLayoutWithSizeListener>());
        double? baseline = layout.GetDryBaseline(layout.Constraints, TextBaseline.Alphabetic);
        double textTop = _tester.GetTopLeft(SheetText).Dy;
        Assert.NotNull(baseline);
        Assert.InRange(baseline.Value, textTop, 600.0);
    }
}
