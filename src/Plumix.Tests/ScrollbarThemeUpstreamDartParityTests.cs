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

// Dart parity source: material_ui/test/scrollbar_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ScrollbarThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "ScrollbarThemeData copyWith, ==, hashCode basics")]
    public void ScrollbarThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new ScrollbarThemeData().CopyWith(), new ScrollbarThemeData());
        Assert.Equal(new ScrollbarThemeData().CopyWith().GetHashCode(), new ScrollbarThemeData().GetHashCode());
    }

    [Fact(DisplayName = "ScrollbarThemeData lerp special cases")]
    public void ScrollbarThemeDataLerpSpecialCases()
    {
        Assert.Equal(new ScrollbarThemeData(), ScrollbarThemeData.Lerp(null, null, 0));
        var data = new ScrollbarThemeData();
        Assert.True(ReferenceEquals(ScrollbarThemeData.Lerp(data, data, 0.5), data));
    }

    [Theory(DisplayName = "Passing no ScrollbarTheme returns defaults")]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void PassingNoScrollbarThemeReturnsDefaults(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var scrollController = new ScrollController();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                useMaterial3: false,
                scrollbarTheme: new ScrollbarThemeData(
                    trackVisibility: WidgetStateProperty<bool?>.ResolveWith(
                        states => states.Contains(WidgetState.Hovered)))),
            home: new ScrollConfiguration(
                behavior: new NoScrollbarBehavior(),
                child: new Scrollbar(
                    thumbVisibility: true,
                    controller: scrollController,
                    child: new SingleChildScrollView(
                        controller: scrollController,
                        child: new SizedBox(width: 4000.0, height: 4000.0))))));
        tester.PumpAndSettle();
        // Idle scrollbar behavior
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .RRect(
                    rrect: RRect.FromRectAndRadius(KMaterialDesignInitialThumbRect, KDefaultThumbRadius),
                    color: KDefaultIdleThumbColor));

        // Drag scrollbar behavior
        double scrollAmount = 10.0;
        TestGesture dragScrollbarGesture = tester.StartGesture(new Offset(797.0, 45.0), PointerDeviceKind.Touch);
        tester.PumpAndSettle();

        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .RRect(
                    rrect: RRect.FromRectAndRadius(KMaterialDesignInitialThumbRect, KDefaultThumbRadius),
                    color: KDefaultDragThumbColor));

        dragScrollbarGesture.MoveBy(new Offset(0.0, scrollAmount));
        tester.PumpAndSettle();
        dragScrollbarGesture.Up();
        tester.PumpAndSettle();

        // Hover scrollbar behavior
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(new Offset(794.0, 5.0));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(784.0, 0.0, 800.0, 600.0), color: new Color(0x08000000))
                .Line(
                    p1: new Offset(784.0, 0.0),
                    p2: new Offset(784.0, 600.0),
                    strokeWidth: 1.0,
                    color: new Color(0x1a000000))
                .RRect(
                    rrect: RRect.FromRectAndRadius(Rect.FromLTRB(786.0, 10.0, 798.0, 100.0), KDefaultThumbRadius),
                    color: new Color(0x80000000)));

        scrollController.Dispose();
    }

    [Theory(DisplayName = "Scrollbar uses values from ScrollbarTheme")]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void ScrollbarUsesValuesFromScrollbarTheme(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        ScrollbarThemeData scrollbarTheme = ScrollbarTheme();
        var scrollController = new ScrollController();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(scrollbarTheme: scrollbarTheme),
            home: new ScrollConfiguration(
                behavior: new NoScrollbarBehavior(),
                child: new Scrollbar(
                    thumbVisibility: true,
                    controller: scrollController,
                    child: new SingleChildScrollView(
                        controller: scrollController,
                        child: new SizedBox(width: 4000.0, height: 4000.0))))));
        tester.PumpAndSettle();
        // Idle scrollbar behavior
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .RRect(
                    rrect: RRect.FromRectAndRadius(Rect.FromLTRB(785.0, 10.0, 795.0, 97.0), Radius.Circular(6.0)),
                    color: new Color(0xff4caf50)));

        // Drag scrollbar behavior
        double scrollAmount = 10.0;
        TestGesture dragScrollbarGesture = tester.StartGesture(new Offset(797.0, 45.0), PointerDeviceKind.Touch);
        tester.PumpAndSettle();

        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .RRect(
                    rrect: RRect.FromRectAndRadius(Rect.FromLTRB(785.0, 10.0, 795.0, 97.0), Radius.Circular(6.0)),
                    color: new Color(0xfff44336)));

        dragScrollbarGesture.MoveBy(new Offset(0.0, scrollAmount));
        tester.PumpAndSettle();
        dragScrollbarGesture.Up();
        tester.PumpAndSettle();

        // Hover scrollbar behavior
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(new Offset(794.0, 15.0));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(770.0, 0.0, 800.0, 600.0), color: new Color(0xff000000))
                .Line(
                    p1: new Offset(770.0, 00.0),
                    p2: new Offset(770.0, 600.0),
                    strokeWidth: 1.0,
                    color: new Color(0xffffeb3b))
                .RRect(
                    rrect: RRect.FromRectAndRadius(Rect.FromLTRB(775.0, 20.0, 795.0, 107.0), Radius.Circular(6.0)),
                    color: new Color(0xff2196f3)));

        scrollController.Dispose();
    }

    [Fact(DisplayName = "Scrollbar uses values from ScrollbarTheme if exists instead of values from Theme")]
    public void ScrollbarUsesValuesFromScrollbarThemeIfExistsInsteadOfValuesFromTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        ScrollbarThemeData scrollbarTheme = ScrollbarTheme();
        var scrollController = new ScrollController();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(scrollbarTheme: scrollbarTheme),
            home: new ScrollConfiguration(
                behavior: new NoScrollbarBehavior(),
                child: new ScrollbarTheme(
                    data: ScrollbarTheme().CopyWith(thumbColor: WidgetStateProperty<Color?>.All(new Color(0xFF000000))),
                    child: new Scrollbar(
                        thumbVisibility: true,
                        controller: scrollController,
                        child: new SingleChildScrollView(
                            controller: scrollController,
                            child: new SizedBox(width: 4000.0, height: 4000.0)))))));
        tester.PumpAndSettle();
        // Idle scrollbar behavior
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .RRect(
                    rrect: RRect.FromRectAndRadius(Rect.FromLTRB(785.0, 10.0, 795.0, 97.0), Radius.Circular(6.0)),
                    color: new Color(0xFF000000)));

        scrollController.Dispose();
    }

    [Fact(DisplayName = "ScrollbarTheme can disable gestures")]
    public void ScrollbarThemeCanDisableGestures()
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.Fuchsia);
        using FrameworkDartTester tester = CreateTester();
        var scrollController = new ScrollController();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false, scrollbarTheme: new ScrollbarThemeData(interactive: false)),
            home: new Scrollbar(
                thumbVisibility: true,
                controller: scrollController,
                child: new SingleChildScrollView(
                    controller: scrollController,
                    child: new SizedBox(width: 4000.0, height: 4000.0)))));
        tester.PumpAndSettle();
        // Idle scrollbar behavior
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .RRect(
                    rrect: RRect.FromRectAndRadius(KMaterialDesignInitialThumbRect, KDefaultThumbRadius),
                    color: KDefaultIdleThumbColor));

        // Try to drag scrollbar.
        double scrollAmount = 10.0;
        TestGesture dragScrollbarGesture = tester.StartGesture(new Offset(797.0, 45.0), PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        dragScrollbarGesture.MoveBy(new Offset(0.0, scrollAmount));
        tester.PumpAndSettle();
        dragScrollbarGesture.Up();
        tester.PumpAndSettle();
        // Expect no change
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .RRect(
                    rrect: RRect.FromRectAndRadius(KMaterialDesignInitialThumbRect, KDefaultThumbRadius),
                    color: KDefaultIdleThumbColor));

        scrollController.Dispose();
    }

    [Fact(DisplayName = "Scrollbar.interactive takes priority over ScrollbarTheme")]
    public void ScrollbarInteractiveTakesPriorityOverScrollbarTheme()
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.Fuchsia);
        using FrameworkDartTester tester = CreateTester();
        var scrollController = new ScrollController();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false, scrollbarTheme: new ScrollbarThemeData(interactive: false)),
            home: new Scrollbar(
                interactive: true,
                thumbVisibility: true,
                controller: scrollController,
                child: new SingleChildScrollView(
                    controller: scrollController,
                    child: new SizedBox(width: 4000.0, height: 4000.0)))));
        tester.PumpAndSettle();
        // Idle scrollbar behavior
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .RRect(
                    rrect: RRect.FromRectAndRadius(KMaterialDesignInitialThumbRect, KDefaultThumbRadius),
                    color: KDefaultIdleThumbColor));

        // Drag scrollbar.
        double scrollAmount = 10.0;
        TestGesture dragScrollbarGesture = tester.StartGesture(new Offset(797.0, 45.0), PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        dragScrollbarGesture.MoveBy(new Offset(0.0, scrollAmount));
        tester.PumpAndSettle();
        dragScrollbarGesture.Up();
        tester.PumpAndSettle();
        // Gestures handled by Scrollbar.
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .RRect(
                    rrect: RRect.FromRectAndRadius(Rect.FromLTRB(790.0, 10.0, 798.0, 100.0), KDefaultThumbRadius),
                    color: KDefaultIdleThumbColor));

        scrollController.Dispose();
    }

    [Theory(DisplayName = "Scrollbar widget properties take priority over theme")]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void ScrollbarWidgetPropertiesTakePriorityOverTheme(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        double thickness = 4.0;
        double edgeMargin = 2.0;
        var radius = Radius.Circular(3.0);
        var scrollController = new ScrollController();

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                colorScheme: ColorScheme.Light(),
                scrollbarTheme: new ScrollbarThemeData(
                    trackVisibility: WidgetStateProperty<bool?>.ResolveWith(
                        states => states.Contains(WidgetState.Hovered)))),
            home: new ScrollConfiguration(
                behavior: new NoScrollbarBehavior(),
                child: new Scrollbar(
                    thickness: thickness,
                    thumbVisibility: true,
                    radius: radius,
                    controller: scrollController,
                    child: new SingleChildScrollView(
                        controller: scrollController,
                        child: new SizedBox(width: 4000.0, height: 4000.0))))));

        tester.PumpAndSettle();
        // Idle scrollbar behavior
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .RRect(
                    rrect: RRect.FromRectAndRadius(
                        Rect.FromLTRB(800 - thickness - edgeMargin, 0.0, 798.0, 90.0),
                        Radius.Circular(3.0)),
                    color: KDefaultIdleThumbColor));

        // Drag scrollbar behavior.
        double scrollAmount = 10.0;
        TestGesture dragScrollbarGesture = tester.StartGesture(new Offset(797.0, 45.0), PointerDeviceKind.Touch);
        tester.PumpAndSettle();

        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .RRect(
                    rrect: RRect.FromRectAndRadius(
                        Rect.FromLTRB(800 - thickness - edgeMargin, 0.0, 798.0, 90.0),
                        Radius.Circular(3.0)),
                    color: KDefaultDragThumbColor));

        dragScrollbarGesture.MoveBy(new Offset(0.0, scrollAmount));
        tester.PumpAndSettle();
        dragScrollbarGesture.Up();
        tester.PumpAndSettle();

        // Hover scrollbar behavior.
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(new Offset(794.0, 5.0));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(792.0, 0.0, 800.0, 600.0), color: new Color(0x08000000))
                .Line(
                    p1: new Offset(792.0, 0.0),
                    p2: new Offset(792.0, 600.0),
                    strokeWidth: 1.0,
                    color: new Color(0x1a000000))
                .RRect(
                    rrect: RRect.FromRectAndRadius(
                        Rect.FromLTRB(800 - thickness - edgeMargin, 10.0, 798.0, 100.0),
                        Radius.Circular(3.0)),
                    color: new Color(0x80000000)));

        scrollController.Dispose();
    }

    [Theory(DisplayName = "ThemeData colorScheme is used when no ScrollbarTheme is set")]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void ThemeDataColorSchemeIsUsedWhenNoScrollbarThemeIsSet(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        (ScrollController, Widget) BuildFrame(ThemeData appTheme)
        {
            var scrollController = new ScrollController();
            ThemeData theme = (appTheme with
            {
                ScrollbarTheme = new ScrollbarThemeData(
                    trackVisibility: WidgetStateProperty<bool?>.ResolveWith(
                        states => states.Contains(WidgetState.Hovered)))
            });
            return (
                scrollController,
                new MaterialApp(
                    theme: theme,
                    home: new ScrollConfiguration(
                        behavior: new NoScrollbarBehavior(),
                        child: new Scrollbar(
                            thumbVisibility: true,
                            controller: scrollController,
                            child: new SingleChildScrollView(
                                controller: scrollController,
                                child: new SizedBox(width: 4000.0, height: 4000.0))))));
        }

        // Scrollbar defaults for light themes:
        // - coloring based on ColorScheme.onSurface
        (ScrollController controller1, Widget frame1) = BuildFrame(new ThemeData(colorScheme: ColorScheme.Light()));
        tester.PumpWidget(frame1);
        tester.PumpAndSettle();
        // Idle scrollbar behavior
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .RRect(
                    rrect: RRect.FromRectAndRadius(KMaterialDesignInitialThumbRect, KDefaultThumbRadius),
                    color: KDefaultIdleThumbColor));

        // Drag scrollbar behavior
        double scrollAmount = 10.0;
        TestGesture dragScrollbarGesture = tester.StartGesture(new Offset(797.0, 45.0), PointerDeviceKind.Touch);
        tester.PumpAndSettle();

        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .RRect(
                    rrect: RRect.FromRectAndRadius(KMaterialDesignInitialThumbRect, KDefaultThumbRadius),
                    color: KDefaultDragThumbColor));

        dragScrollbarGesture.MoveBy(new Offset(0.0, scrollAmount));
        tester.PumpAndSettle();
        dragScrollbarGesture.Up();
        tester.PumpAndSettle();

        // Hover scrollbar behavior
        TestGesture hoverGesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        hoverGesture.AddPointer();
        hoverGesture.MoveTo(new Offset(794.0, 5.0));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(784.0, 0.0, 800.0, 600.0), color: new Color(0x08000000))
                .Line(
                    p1: new Offset(784.0, 0.0),
                    p2: new Offset(784.0, 600.0),
                    strokeWidth: 1.0,
                    color: new Color(0x1a000000))
                .RRect(
                    rrect: RRect.FromRectAndRadius(Rect.FromLTRB(786.0, 10.0, 798.0, 100.0), KDefaultThumbRadius),
                    color: new Color(0x80000000)));

        hoverGesture.MoveTo(Offset.Zero);

        // Scrollbar defaults for dark themes:
        // - coloring slightly different based on ColorScheme.onSurface
        (ScrollController controller2, Widget frame2) = BuildFrame(new ThemeData(colorScheme: ColorScheme.Dark()));
        tester.PumpWidget(frame2);
        tester.PumpAndSettle(); // Theme change animation

        // Idle scrollbar behavior
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .RRect(
                    rrect: RRect.FromRectAndRadius(Rect.FromLTRB(790.0, 10.0, 798.0, 100.0), KDefaultThumbRadius),
                    color: new Color(0x4dffffff)));

        // Drag scrollbar behavior
        dragScrollbarGesture = tester.StartGesture(new Offset(797.0, 45.0), PointerDeviceKind.Touch);
        tester.PumpAndSettle();

        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .RRect(
                    rrect: RRect.FromRectAndRadius(Rect.FromLTRB(790.0, 10.0, 798.0, 100.0), KDefaultThumbRadius),
                    color: new Color(0xbfffffff)));

        dragScrollbarGesture.MoveBy(new Offset(0.0, scrollAmount));
        tester.PumpAndSettle();
        dragScrollbarGesture.Up();
        tester.PumpAndSettle();

        // Hover scrollbar behavior
        hoverGesture.MoveTo(new Offset(794.0, 5.0));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(784.0, 0.0, 800.0, 600.0), color: new Color(0x0dffffff))
                .Line(
                    p1: new Offset(784.0, 0.0),
                    p2: new Offset(784.0, 600.0),
                    strokeWidth: 1.0,
                    color: new Color(0x40ffffff))
                .RRect(
                    rrect: RRect.FromRectAndRadius(Rect.FromLTRB(786.0, 20.0, 798.0, 110.0), KDefaultThumbRadius),
                    color: new Color(0xa6ffffff)));

        controller1.Dispose();
        controller2.Dispose();
    }

    [Theory(DisplayName = "ScrollbarThemeData.trackVisibility test")]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void ScrollbarThemeDataTrackVisibilityTest(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var scrollController = new ScrollController();
        bool? GetTrackVisibility(IReadOnlySet<WidgetState> states)
        {
            return true;
        }

        tester.PumpWidget(new MaterialApp(
            theme: (new ThemeData(useMaterial3: false) with
            {
                ScrollbarTheme = ScrollbarTheme(
                    trackVisibility: WidgetStateProperty<bool?>.ResolveWith(GetTrackVisibility))
            }),
            home: new ScrollConfiguration(
                behavior: new NoScrollbarBehavior(),
                child: new Scrollbar(
                    thumbVisibility: true,
                    controller: scrollController,
                    child: new SingleChildScrollView(
                        controller: scrollController,
                        child: new SizedBox(width: 4000.0, height: 4000.0))))));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .Rect(color: new Color(0x08000000))
                .Line(strokeWidth: 1.0, color: new Color(0x1a000000))
                .RRect(color: new Color(0xff4caf50)));

        scrollController.Dispose();
    }

    [DebugOnlyFact(DisplayName = "Default ScrollbarTheme debugFillProperties")]
    public void DefaultScrollbarThemeDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new ScrollbarThemeData().DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(
            node => !node.IsFiltered(DiagnosticLevel.Info)).Select<DiagnosticsNode, string>(
                node => node.ToString()).ToList();

        Assert.Equal(new List<string>(), description);
    }

    // Dart prints an opaque `Instance of '_WidgetStatePropertyWith<T>'` here.
    private static string Resolver<T>() =>
        Diagnostics.DescribeValue(WidgetStateProperty<T>.ResolveWith(_ => default!));

    // skip: kIsWeb
    [DebugOnlyFact(DisplayName = "ScrollbarTheme implements debugFillProperties")]
    public void ScrollbarThemeImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new ScrollbarThemeData(
            thickness: WidgetStateProperty<double?>.ResolveWith(GetThickness),
            thumbVisibility: WidgetStateProperty<bool?>.ResolveWith(GetThumbVisibility),
            radius: Radius.Circular(3.0),
            thumbColor: WidgetStateProperty<Color?>.ResolveWith(GetThumbColor),
            trackColor: WidgetStateProperty<Color?>.ResolveWith(GetTrackColor),
            trackBorderColor: WidgetStateProperty<Color?>.ResolveWith(GetTrackBorderColor),
            crossAxisMargin: 3.0,
            mainAxisMargin: 6.0,
            minThumbLength: 120.0).DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(
            node => !node.IsFiltered(DiagnosticLevel.Info)).Select<DiagnosticsNode, string>(
                node => node.ToString()).ToList();

        Assert.Equal(
            new List<string> {
                $"thumbVisibility: {Resolver<bool?>()}",
                $"thickness: {Resolver<double?>()}",
                "radius: Radius.circular(3.0)",
                $"thumbColor: {Resolver<Color?>()}",
                $"trackColor: {Resolver<Color?>()}",
                $"trackBorderColor: {Resolver<Color?>()}",
                "crossAxisMargin: 3.0",
                "mainAxisMargin: 6.0",
                "minThumbLength: 120.0"
             },
            description);
    }

    private static readonly Rect KMaterialDesignInitialThumbRect = Rect.FromLTRB(790.0, 0.0, 798.0, 90.0);

    private static readonly Radius KDefaultThumbRadius = Radius.Circular(8.0);

    private static readonly Color KDefaultIdleThumbColor = new(0x1a000000);

    private static readonly Color KDefaultDragThumbColor = new(0x99000000);

    private sealed class NoScrollbarBehavior : ScrollBehavior
    {
        public NoScrollbarBehavior()
        {
        }

        public override Widget BuildScrollbar(BuildContext context, Widget child, ScrollableDetails details) => child;
    }

    private static ScrollbarThemeData ScrollbarTheme(
        WidgetStateProperty<double?>? thickness = null,
        WidgetStateProperty<bool?>? trackVisibility = null,
        WidgetStateProperty<bool?>? thumbVisibility = null,
        Radius? radius = null,
        WidgetStateProperty<Color?>? thumbColor = null,
        WidgetStateProperty<Color?>? trackColor = null,
        WidgetStateProperty<Color?>? trackBorderColor = null,
        double crossAxisMargin = 5.0,
        double mainAxisMargin = 10.0,
        double minThumbLength = 50.0)
    {
        Radius radiusValue = radius ?? Radius.Circular(6.0);
        return new ScrollbarThemeData(
            thickness: thickness ?? WidgetStateProperty<double?>.ResolveWith(GetThickness),
            trackVisibility: trackVisibility
                ?? WidgetStateProperty<bool?>.ResolveWith(states => states.Contains(WidgetState.Hovered)),
            thumbVisibility: thumbVisibility,
            radius: radiusValue,
            thumbColor: thumbColor ?? WidgetStateProperty<Color?>.ResolveWith(GetThumbColor),
            trackColor: trackColor ?? WidgetStateProperty<Color?>.ResolveWith(GetTrackColor),
            trackBorderColor: trackBorderColor ?? WidgetStateProperty<Color?>.ResolveWith(GetTrackBorderColor),
            crossAxisMargin: crossAxisMargin,
            mainAxisMargin: mainAxisMargin,
            minThumbLength: minThumbLength);
    }

    private static double? GetThickness(IReadOnlySet<WidgetState> states)
    {
        if (states.Contains(WidgetState.Hovered))
        {
            return 20.0;
        }
        return 10.0;
    }

    private static bool? GetThumbVisibility(IReadOnlySet<WidgetState> states) => true;

    private static Color? GetThumbColor(IReadOnlySet<WidgetState> states)
    {
        if (states.Contains(WidgetState.Dragged))
        {
            return MaterialColors.Red;
        }
        if (states.Contains(WidgetState.Hovered))
        {
            return MaterialColors.Blue;
        }
        return MaterialColors.Green;
    }

    private static Color? GetTrackColor(IReadOnlySet<WidgetState> states)
    {
        if (states.Contains(WidgetState.Hovered))
        {
            return MaterialColors.Black;
        }
        return null;
    }

    private static Color? GetTrackBorderColor(IReadOnlySet<WidgetState> states)
    {
        if (states.Contains(WidgetState.Hovered))
        {
            return MaterialColors.Yellow;
        }
        return null;
    }
}
