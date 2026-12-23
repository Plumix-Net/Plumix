// Dart parity source: cupertino_ui 1.1.7 test/; ports the tests that cupertino_ui 1.1.7 added since 1.0.0
// for components whose other upstream tests live in this project's per-component files.

using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoUiDeltaDartParityTests : IDisposable
{
    private readonly FrameworkDartTester _tester;

    public CupertinoUiDeltaDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.Android;
        _tester = new FrameworkDartTester();
    }

    public void Dispose()
    {
        _tester.Dispose();
        PlatformDefaults.DebugTargetPlatformOverride = null;
        FocusManager.Instance.ResetForTests();
    }

    // Flutter: action_sheet_test.dart 'Action sheet semantics label is localized'
    [Fact]
    public void ActionSheetSemanticsLabelIsLocalized()
    {
        SemanticsHandle handle = _tester.EnsureSemantics();
        _tester.PumpWidget(new CupertinoApp(
            locale: new Locale("pt"),
            localizationsDelegates: GlobalCupertinoLocalizations.Delegates,
            supportedLocales: [new Locale("pt")],
            home: new Center(child: new Builder(builder: context => new CupertinoButton(
                onPressed: () => _ = CupertinoDialogs.ShowCupertinoModalPopup<object?>(
                    context,
                    _ => new CupertinoActionSheet(
                        title: new Text("The title"),
                        actions: [new CupertinoActionSheetAction(onPressed: () => { }, child: new Text("One"))])),
                child: new Text("Go"))))));
        _tester.Tap(Find.Text("Go"));
        _tester.PumpAndSettle();

        Finds.Nothing(Find.BySemanticsLabel("Alert"));
        SemanticsMatchers.ExpectSemantics(
            _tester.GetSemantics(Find.BySemanticsLabel("Alerta")),
            SemanticsMatchers.ContainsSemantics(
                label: "Alerta",
                role: SemanticsRole.Dialog,
                namesRoute: true,
                scopesRoute: true));
        handle.Dispose();
    }

    // Flutter: bottom_tab_bar_test.dart 'CupertinoTabBar requires at least one item', '... supports one item'
    [DebugOnlyFact]
    public void TabBarRequiresAtLeastOneItem()
    {
        AssertionError error = Assert.Throws<AssertionError>(() => new CupertinoTabBar(items: []));
        Assert.Contains("CupertinoTabBar requires at least one tab.", error.Message);

        _tester.PumpWidget(new CupertinoApp(home: new Align(
            alignment: Alignment.BottomCenter,
            child: new CupertinoTabBar(items:
            [
                new BottomNavigationBarItem(icon: new Icon(CupertinoIcons.Search), label: "Tab 1"),
            ]))));
        Finds.OneWidget(Find.ByType<CupertinoTabBar>());
        Assert.Null(_tester.TakeException());
    }

    // Flutter: magnifier_test.dart 'CupertinoMagnifier focal point is based on its size'
    [Fact]
    public void MagnifierFocalPointIsBasedOnItsSize()
    {
        foreach (Size size in new[] { CupertinoMagnifier.DefaultSize, new Size(100.0, 200.0) })
        {
            _tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(
                child: new CupertinoMagnifier(size: size))));
            Assert.Equal(
                new Offset(0.0, (size.Height / 2.0) - CupertinoMagnifier.MagnifierAboveFocalPoint),
                _tester.Widget<RawMagnifier>(Find.ByType<RawMagnifier>()).FocalPointOffset);
        }
    }

    // Flutter: magnifier_test.dart 'CupertinoMagnifier keeps magnifying the same point during inOutAnimation'
    [Fact]
    public void MagnifierKeepsMagnifyingTheSamePoint()
    {
        var controller = new AnimationController(vsync: new TestVSync());
        _tester.PumpWidget(new CupertinoApp(home: new Center(child: new AnimatedBuilder(
            animation: controller,
            builder: (_, _) => new CupertinoMagnifier(inOutAnimation: controller)))));
        Offset MagnifiedPoint()
        {
            Finder finder = Find.ByType<RawMagnifier>();
            return _tester.GetCenter(finder) + _tester.Widget<RawMagnifier>(finder).FocalPointOffset;
        }

        controller.SetValue(1.0);
        _tester.Pump();
        Offset atRest = MagnifiedPoint();
        foreach (double value in new[] { 0.0, 0.25, 0.5, 0.75 })
        {
            controller.SetValue(value);
            _tester.Pump();
            Assert.Equal(atRest.Dx, MagnifiedPoint().Dx, 1e-6);
            Assert.Equal(atRest.Dy, MagnifiedPoint().Dy, 1e-6);
        }

        _tester.PumpWidget(new SizedBox());
        controller.Dispose();
    }

    // Flutter: picker_test.dart 'Does not throw when disposed during the tap-to-select animation'
    [Fact]
    public void PickerDoesNotThrowWhenDisposedDuringTheTapToSelectAnimation()
    {
        bool showPicker = true;
        Action<Action>? setOuterState = null;
        _tester.PumpWidget(new CupertinoApp(home: new StatefulBuilder((_, setState) =>
        {
            setOuterState = action => setState(action);
            return new Center(child: showPicker
                ? new SizedBox(height: 216.0, child: new CupertinoPicker(
                    itemExtent: 32.0,
                    onSelectedItemChanged: _ => { },
                    children: [.. Enumerable.Range(0, 20).Select(i => new Center(child: new Text($"Item {i}")))]))
                : SizedBox.Shrink());
        })));

        // Tapping an item that is not centred starts the tap-to-select animation.
        _tester.Tap(Find.Text("Item 2"));
        _tester.Pump();
        _tester.Pump(TimeSpan.FromMilliseconds(50));

        // Remove the picker while that animation is still running.
        setOuterState!(() => showPicker = false);
        _tester.PumpAndSettle();
        Assert.Null(_tester.TakeException());
        Finds.Nothing(Find.ByType<CupertinoPicker>());
    }

    // Flutter: route_test.dart 'CupertinoPageRoute can opt out of route semantics', 'CupertinoPage can opt out ...'
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void RouteCanOptOutOfRouteSemantics(bool usePage, bool includeRouteSemantics)
    {
        SemanticsHandle handle = _tester.EnsureSemantics();
        _tester.PumpWidget(usePage
            ? new MediaQuery(
                MediaQueryData.FromView(_tester.View),
                new Localizations(
                    locale: new Locale("en", "US"),
                    delegates: [DefaultCupertinoLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
                    child: new Directionality(TextDirection.Ltr, new Navigator(
                        pages:
                        [
                            new CupertinoPage<object?>(
                                includeRouteSemantics: includeRouteSemantics,
                                child: new Text("Page")),
                        ],
                        onPopPage: (_, _) => throw new InvalidOperationException("The test should never pop.")))))
            : new CupertinoApp(onGenerateRoute: _ => new CupertinoPageRoute<object?>(
                includeRouteSemantics: includeRouteSemantics,
                builder: _ => new Text("Page"))));

        // Upstream only checks the opt-out; the default is asserted here so the search is known to find it.
        Assert.Equal(includeRouteSemantics, AnyScopesRoute(_tester.SemanticsRootNode!));
        handle.Dispose();
    }

    private static bool AnyScopesRoute(SemanticsNode node)
    {
        bool found = node.GetSemanticsData().Flags.HasFlag(SemanticsFlags.ScopesRoute);
        node.VisitChildren(child =>
        {
            found |= AnyScopesRoute(child);
            return true;
        });
        return found;
    }

    // Flutter: theme_test.dart 'NoDefaultCupertinoThemeData equality'
    [Fact]
    public void NoDefaultThemeDataEquality()
    {
        var a = new NoDefaultCupertinoThemeData();
        Assert.Equal(a, a.CopyWith());
        Assert.NotEqual(a, a.CopyWith(brightness: Brightness.Light));

        var red = new NoDefaultCupertinoThemeData(selectionHandleColor: CupertinoColors.SystemRed);
        var blue = new NoDefaultCupertinoThemeData(selectionHandleColor: CupertinoColors.SystemBlue);
        NoDefaultCupertinoThemeData redCopy = red.CopyWith();
        Assert.NotEqual(red, blue);
        Assert.Equal(red, redCopy);
        Assert.Equal(red.GetHashCode(), redCopy.GetHashCode());
        Assert.NotEqual(red.GetHashCode(), blue.GetHashCode());
    }

    // Flutter: checkbox_test.dart, the `ShapeBorder.lerp(...).copyWith()` calls at the top of main()
    [Fact]
    public void ShapeToCircleLerpsCanBeCopied()
    {
        ShapeBorder[] shapes = [new RoundedRectangleBorder(), new RoundedSuperellipseBorder()];
        foreach (ShapeBorder shape in shapes)
        {
            var lerped = Assert.IsAssignableFrom<OutlinedBorder>(ShapeBorder.Lerp(shape, new CircleBorder(), 0.5));
            Assert.Equal(lerped, lerped.CopyWith());
        }
    }
}
