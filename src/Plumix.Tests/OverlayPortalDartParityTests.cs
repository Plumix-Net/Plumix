using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/overlay_portal_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class OverlayPortalDartParityTests
{
    [Theory(DisplayName = "OverlayPortal opens in a shrink-wrapped Overlay")]
    [InlineData(false, false, false)]
    [InlineData(false, false, true)]
    [InlineData(false, true, false)]
    [InlineData(false, true, true)]
    [InlineData(true, false, false)]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    [InlineData(true, true, true)]
    public void OpensInAShrinkWrappedOverlay(bool bounded, bool useLayoutBuilder, bool tightAnchor)
    {
        using var tester = new FrameworkDartTester();
        var controller = new OverlayPortalController();
        Key overlayChildKey = new ValueKey<string>("overlay child");
        const double anchorDimension = 40.0;
        double dimension = 100.0;
        OverlayChildLayoutInfo? layoutInfo = null;

        Widget portal = useLayoutBuilder
            ? OverlayPortal.WithLayoutBuilder(
                controller: controller,
                overlayChildBuilder: (_, info) =>
                {
                    layoutInfo = info;
                    return new SizedBox(key: overlayChildKey);
                },
                child: SizedBox.Square(dimension: anchorDimension))
            : new OverlayPortal(
                controller: controller,
                overlayChildBuilder: _ => new SizedBox(key: overlayChildKey),
                child: SizedBox.Square(dimension: anchorDimension));
        if (tightAnchor)
        {
            // Layout then starts at the layout surrogate, which uses the theater's cached constraints.
            portal = SizedBox.Square(dimension: anchorDimension, child: portal);
        }

        var overlayEntry = new OverlayEntry(
            canSizeOverlay: true,
            builder: _ => SizedBox.Square(dimension: dimension, child: new Center(child: portal)));
        tester.AddTearDown(() =>
        {
            overlayEntry.Remove();
            overlayEntry.Dispose();
        });
        Widget overlay = new Overlay(alwaysSizeToContent: bounded, initialEntries: [overlayEntry]);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: bounded ? new Center(child: overlay) : new UnconstrainedBox(child: overlay)));
        Assert.Equal(new Size(100.0, 100.0), tester.GetSize(Find.ByType<Overlay>()));
        Finds.Nothing(Find.ByKey(overlayChildKey));

        void ExpectOverlayChild(double expected)
        {
            Assert.Null(tester.TakeException());
            Assert.Equal(new Size(expected, expected), tester.GetSize(Find.ByType<Overlay>()));
            Assert.Equal(new Size(expected, expected), tester.GetSize(Find.ByKey(overlayChildKey)));
            if (useLayoutBuilder)
            {
                Assert.Equal(new Size(expected, expected), layoutInfo?.OverlaySize);
                Assert.Equal(new Size(anchorDimension, anchorDimension), layoutInfo?.ChildSize);
            }
        }

        controller.Show();
        tester.Pump();
        ExpectOverlayChild(100.0);

        dimension = 200.0;
        overlayEntry.MarkNeedsBuild();
        tester.Pump();
        ExpectOverlayChild(200.0);

        controller.Hide();
        tester.Pump();
        Finds.Nothing(Find.ByKey(overlayChildKey));

        controller.Show();
        tester.Pump();
        ExpectOverlayChild(200.0);
    }

    [Fact(DisplayName = "toggling an overlay child does not leave a parentless attached semantics node")]
    public void TogglingAnOverlayChildDoesNotLeaveAParentlessSemanticsNode()
    {
        using var tester = new FrameworkDartTester();
        var controller = new OverlayPortalController();

        // The fragment whose conflict changes is the sibling's, not that of the toggled portal.
        Widget sibling = OverlayPortal.WithLayoutBuilder(
            controller: new OverlayPortalController(),
            overlayChildBuilder: (_, _) => SizedBox.Shrink(),
            child: new Semantics(explicitChildNodes: true, child: new Text("sibling")));
        Widget portal = OverlayPortal.WithLayoutBuilder(
            controller: controller,
            overlayChildBuilder: (_, _) => new Align(alignment: Alignment.TopLeft, child: new Text("overlay child")),
            child: new Semantics(explicitChildNodes: true, child: new Text("anchor")));
        portal = new SizedBox(
            width: 200.0,
            height: 100.0,
            child: Overlay.Wrap(child: new ExcludeSemantics(child: portal)));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: Overlay.Wrap(child: new Semantics(
                container: true,
                child: new Column(children: [sibling, portal])))));

        for (int round = 0; round < 2; round += 1)
        {
            controller.Show();
            tester.PumpAndSettle();
            Finds.OneWidget(Find.Text("overlay child"));

            controller.Hide();
            tester.PumpAndSettle();
            Finds.Nothing(Find.Text("overlay child"));
        }

        Assert.Null(tester.TakeException());
    }

    private static readonly OverlayPortalController Controller1 = new OverlayPortalController(
        debugLabel: "controller1");

    private readonly OverlayPortalController _controller2 = new OverlayPortalController(debugLabel: "controller2");

    private readonly OverlayPortalController _controller3 = new OverlayPortalController(debugLabel: "controller3");

    private readonly OverlayPortalController _controller4 = new OverlayPortalController(debugLabel: "controller4");

    private void SetUp()
    {
        Controller1.Show();
        _controller2.Show();
        _controller3.Show();
        _controller4.Show();
        PaintOrder.Painted.Clear();
    }

    [Fact(DisplayName = "The overlay child sees the right inherited widgets")]
    public void TheOverlayChildSeesTheRightInheritedWidgets()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        int buildCount = 0;
        TextDirection? directionSeenByOverlayChild = null;
        TextDirection textDirection = TextDirection.Rtl;
        StateSetter setState = null!;
        OverlayEntry overlayEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry =
                        new OverlayEntry(builder: context => new StatefulBuilder(builder: (context, setter) =>
                    {
                        setState = setter;
                        return new Directionality(
                            textDirection: textDirection,
                            child: new OverlayPortal(
                                controller: Controller1,
                                overlayChildBuilder: context =>
                                {
                                    buildCount += 1;
                                    directionSeenByOverlayChild = Directionality.MaybeOf(context);
                                    return new SizedBox();
                                },
                                child: new SizedBox()));
                    })),
                ])));
        Assert.Equal(1, buildCount);
        Assert.Equal(textDirection, directionSeenByOverlayChild);

        setState(() => textDirection = TextDirection.Ltr);
        tester.Pump();
        Assert.Equal(2, buildCount);
        Assert.Equal(textDirection, directionSeenByOverlayChild);
    }

    [Fact(DisplayName =
        "OverlayPortal overlayChild located in root Overlay receives MediaQuery properties from root Overlay context")]
    public void OverlayPortalOverlayChildLocatedInRootOverlayReceivesMediaQueryPropertiesFromRoo()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var controller = new OverlayPortalController();
        var rootPadding = EdgeInsets.All(10.0);
        var innerPadding = EdgeInsets.All(20.0);

        MediaQueryData? overlayChildData = null;
        OverlayEntry? outerEntry = null;
        OverlayEntry? innerEntry = null;
        tester.AddTearDown(() =>
        {
            outerEntry?.Remove();
            outerEntry?.Dispose();
            innerEntry?.Remove();
            innerEntry?.Dispose();
        });

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(Padding: rootPadding),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Overlay(
                    initialEntries:
                    [
                        outerEntry = new OverlayEntry(builder: context => new MediaQuery(
                            data: new MediaQueryData(Padding: innerPadding),
                            child: new Overlay(
                                initialEntries:
                                [
                                    innerEntry = new OverlayEntry(builder: context => new OverlayPortal(
                                        controller: controller,
                                        overlayLocation: OverlayChildLocation.RootOverlay,
                                        overlayChildBuilder: context =>
                                        {
                                            overlayChildData = MediaQuery.Of(context);
                                            return new SizedBox();
                                        },
                                        child: new SizedBox())),
                                ]))),
                    ]))));

        controller.Show();
        tester.Pump();

        Assert.Equal(rootPadding, overlayChildData?.Padding);
    }

    [Fact(DisplayName = "OverlayPortal overlayChild receives MediaQuery properties from Overlay context")]
    public void OverlayPortalOverlayChildReceivesMediaQueryPropertiesFromOverlayContext()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var controller = new OverlayPortalController();
        var expectedPadding = EdgeInsets.All(10.0);
        var expectedViewInsets = EdgeInsets.Only(bottom: 300.0);
        var expectedViewPadding = EdgeInsets.Only(top: 50.0, bottom: 20.0);
        var expectedSize = new Size(800.0, 600.0);

        MediaQueryData? overlayChildData = null;
        OverlayEntry? entry = null;
        tester.AddTearDown(() =>
        {
            entry?.Remove();
            entry?.Dispose();
        });

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(
                Padding: expectedPadding,
                ViewInsets: expectedViewInsets,
                ViewPadding: expectedViewPadding,
                Size: expectedSize),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Overlay(
                    initialEntries:
                    [
                        entry = new OverlayEntry(builder: context => new MediaQuery(
                            data: MediaQuery.Of(context).CopyWith(
                                padding: EdgeInsets.Zero,
                                viewInsets: EdgeInsets.Zero,
                                viewPadding: EdgeInsets.Zero),
                            child: new OverlayPortal(
                                controller: controller,
                                overlayChildBuilder: context =>
                                {
                                    overlayChildData = MediaQuery.Of(context);
                                    return new SizedBox();
                                },
                                child: new SizedBox()))),
                    ]))));

        controller.Show();
        tester.Pump();

        Assert.Equal(expectedPadding, overlayChildData?.Padding);
        Assert.Equal(expectedViewInsets, overlayChildData?.ViewInsets);
        Assert.Equal(expectedViewPadding, overlayChildData?.ViewPadding);
        Assert.Equal(expectedSize, overlayChildData?.Size);
    }

    [DebugOnlyFact(DisplayName = "The overlay portal update semantics does not dirty overlay")]
    public void TheOverlayPortalUpdateSemanticsDoesNotDirtyOverlay()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        StateSetter setState = null!;
        OverlayEntry overlayEntry = null!;
        var overlayKey = new UniqueKey();
        string msg = "msg";
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                container: true,
                child: new Overlay(
                    key: overlayKey,
                    initialEntries:
                    [
                        overlayEntry = new OverlayEntry(builder: context => new Semantics(
                            container: true,
                            explicitChildNodes: true,
                            child: new StatefulBuilder(builder: (context, setter) =>
                            {
                                setState = setter;
                                return new OverlayPortal(
                                    controller: Controller1,
                                    overlayChildBuilder: context => new Semantics(
                                        label: msg,
                                        child: new SizedBox(width: 100.0, height: 100.0)),
                                    child: new Text("overlay child"));
                            }))),
                    ]))));
        RenderObject renderObject = tester.RenderObject<RenderObject>(Find.ByKey(overlayKey));
        Assert.False(renderObject.DebugNeedsSemanticsUpdate);
        Finds.OneWidget(Find.BySemanticsLabel(msg));
        setState(() => msg = "msg2");
        // stop before updating semantics.
        tester.Pump(null, EnginePhase.Composite);
        Assert.True(renderObject.DebugNeedsSemanticsUpdate);
    }

    [Fact(DisplayName = "Safe to deactivate and re-activate OverlayPortal")]
    public void SafeToDeactivateAndReActivateOverlayPortal()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        OverlayEntry overlayEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        Widget widget = new Directionality(
            key: new LabeledGlobalKey<State>("key"),
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry = new OverlayEntry(builder: context => new OverlayPortal(
                        controller: Controller1,
                        overlayChildBuilder: context => new SizedBox(),
                        child: new SizedBox())),
                ]));

        tester.PumpWidget(widget);
        tester.PumpWidget(new SizedBox(child: widget));
    }

    [Fact(DisplayName = "Safe to deactivate and re-activate OverlayPortal")]
    public void SafeToDeactivateAndReActivateOverlayPortal2()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var key = new LabeledGlobalKey<State>(null);
        Widget portal = new OverlayPortal(
            key: key,
            controller: Controller1,
            overlayChildBuilder: context => new SizedBox(),
            child: new SizedBox());

        List<Widget> children = [portal, new SizedBox()];
        StateSetter setState = null!;

        OverlayEntry overlayEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry =
                        new OverlayEntry(builder: context => new StatefulBuilder(builder: (context, setter) =>
                    {
                        setState = setter;
                        return new Column(children: children);
                    })),
                ])));

        Controller1.Show();
        tester.Pump();

        setState(() => children = [new SizedBox(), portal]);
        tester.Pump();
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Safe to hide overlay child and remove OverlayPortal in the same frame")]
    public void SafeToHideOverlayChildAndRemoveOverlayPortalInTheSameFrame()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        // Regression test for https://github.com/flutter/flutter/issues/129025.
        OverlayEntry overlayEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        Widget widget = new Directionality(
            key: new LabeledGlobalKey<State>("key"),
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry = new OverlayEntry(builder: context => new OverlayPortal(
                        controller: Controller1,
                        overlayChildBuilder: context => new SizedBox(),
                        child: new SizedBox())),
                ]));

        Controller1.Show();
        tester.PumpWidget(widget);

        Controller1.Hide();
        tester.PumpWidget(new SizedBox());
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Safe to hide overlay child and reparent OverlayPortal in the same frame")]
    public void SafeToHideOverlayChildAndReparentOverlayPortalInTheSameFrame()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var overlayPortal = new OverlayPortal(
            key: new LabeledGlobalKey<State>("key"),
            controller: Controller1,
            overlayChildBuilder: context => new SizedBox(),
            child: new SizedBox());

        List<Widget> children = [new SizedBox(), overlayPortal];

        OverlayEntry overlayEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        StateSetter setState = null!;
        Widget widget = new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry = new OverlayStatefulEntry(builder: (context, setter) =>
                    {
                        setState = setter;
                        return new Column(children: children);
                    }),
                ]));

        Controller1.Show();
        tester.PumpWidget(widget);

        Controller1.Hide();
        setState(() => children = [overlayPortal, new SizedBox()]);
        tester.PumpWidget(widget);
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Safe to hide overlay child and reparent OverlayPortal in the same frame 2")]
    public void SafeToHideOverlayChildAndReparentOverlayPortalInTheSameFrame2()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        OverlayEntry overlayEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        Widget widget = new Directionality(
            key: new LabeledGlobalKey<State>("key"),
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry = new OverlayEntry(builder: context => new OverlayPortal(
                        controller: Controller1,
                        overlayChildBuilder: context => new SizedBox(),
                        child: new SizedBox())),
                ]));

        Controller1.Show();
        tester.PumpWidget(widget);

        Controller1.Hide();
        tester.PumpWidget(new SizedBox(child: widget));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName =
        "Overlay child remains accessible via tree walk when there is no relayout boundary between "
        + "OverlayPortal and Overlay")]
    public void OverlayChildRemainsAccessibleViaTreeWalkWhenThereIsNoRelayoutBoundaryBetweenOver()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        // Regression test for https://github.com/flutter/flutter/issues/133545.
        OverlayEntry overlayEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        var key = new LabeledGlobalKey<State>("key");
        Widget widget = new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry = new OverlayEntry(builder: context =>
                    {
                        // The Positioned widget prevents a relayout boundary from being
                        // introduced between the Overlay and OverlayPortal.
                        return new Positioned(
                            top: 0.0,
                            left: 0.0,
                            child: new OverlayPortal(
                                controller: Controller1,
                                overlayChildBuilder: context => new SizedBox(key: key),
                                child: new SizedBox()));
                    }),
                ]));

        Controller1.Hide();
        tester.PumpWidget(widget);

        Controller1.Show();
        tester.Pump();
        Finds.OneWidget(Find.ByKey(key));
        Assert.Null(tester.TakeException());
        VerifyTreeIsClean(tester);
    }

    [Fact(DisplayName = "Throws when the same controller is attached to multiple OverlayPortal")]
    public void ThrowsWhenTheSameControllerIsAttachedToMultipleOverlayPortal()
    {
        SetUp();
        /* TODO experimentalLeakTesting: LeakTesting.settings.withIgnoredAll() */
    }

    [Fact(DisplayName = "Properly size itself when the theater is given unbounded constraints")]
    public void ProperlySizeItselfWhenTheTheaterIsGivenUnboundedConstraints()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        // Regression test https://github.com/flutter/flutter/issues/153903.
        OverlayEntry overlayEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        var size = Size.Square(40.0);

        Widget widget = new Directionality(
            key: new LabeledGlobalKey<State>("key"),
            textDirection: TextDirection.Ltr,
            child: new UnconstrainedBox(child: new Overlay(
                initialEntries:
                [
                    overlayEntry = new OverlayEntry(
                        canSizeOverlay: true,
                        builder: context => new OverlayPortal(
                            controller: Controller1,
                            overlayChildBuilder: context => new SizedBox(),
                            child: SizedBox.FromSize(size: size))),
                ])));

        Controller1.Show();
        tester.PumpWidget(widget);
        Assert.Equal(size, tester.GetSize(Find.ByType<Overlay>()));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "show/hide works")]
    public void ShowHideWorks()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        OverlayEntry overlayEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        var controller = new OverlayPortalController(debugLabel: "local controller");

        Widget target = new SizedBox();
        Widget widget = new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry = new OverlayEntry(builder: context => new OverlayPortal(
                        controller: controller,
                        overlayChildBuilder: context => target)),
                ]));

        tester.PumpWidget(widget);
        Finds.Nothing(Find.ByWidget(target));

        tester.Pump();
        Finds.Nothing(Find.ByWidget(target));

        controller.Show();
        tester.Pump();
        Finds.OneWidget(Find.ByWidget(target));

        controller.Hide();
        tester.Pump();
        Finds.Nothing(Find.ByWidget(target));

        controller.Show();
        tester.Pump();
        Finds.OneWidget(Find.ByWidget(target));
    }

    [Fact(DisplayName = "overlayChildBuilder is not evaluated until show is called")]
    public void OverlayChildBuilderIsNotEvaluatedUntilShowIsCalled()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        OverlayEntry overlayEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        var controller = new OverlayPortalController(debugLabel: "local controller");

        Widget widget = new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry = new OverlayEntry(builder: context => new OverlayPortal(
                        controller: controller,
                        overlayChildBuilder: context => throw new InvalidOperationException("Unreachable"),
                        child: new SizedBox())),
                ]));

        tester.PumpWidget(widget);
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "overlay child can use Positioned")]
    public void OverlayChildCanUsePositioned()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        double dimensions = 30.0;
        StateSetter setState = null!;
        OverlayEntry overlayEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry =
                        new OverlayEntry(builder: context => new StatefulBuilder(builder: (context, setter) =>
                    {
                        setState = setter;
                        return new OverlayPortal(
                            controller: Controller1,
                            overlayChildBuilder: context => new Positioned(
                                width: dimensions,
                                height: dimensions,
                                child: new Placeholder()),
                            child: new SizedBox());
                    })),
                ])));

        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.ByType<Placeholder>()));
        Assert.Equal(new Size(30.0, 30.0), tester.GetSize(Find.ByType<Placeholder>()));

        setState(() => dimensions = 50.0);
        tester.Pump();
        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.ByType<Placeholder>()));
        Assert.Equal(new Size(50.0, 50.0), tester.GetSize(Find.ByType<Placeholder>()));
    }

    [Fact(DisplayName = "overlay child can be hit tested")]
    public void OverlayChildCanBeHitTested()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        double offset = 0.0;
        StateSetter setState = null!;
        OverlayEntry overlayEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        bool isHit = false;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry =
                        new OverlayEntry(builder: context => new StatefulBuilder(builder: (context, setter) =>
                    {
                        setState = setter;
                        return new OverlayPortal(
                            controller: Controller1,
                            overlayChildBuilder: context => new Positioned(
                                left: offset,
                                top: offset,
                                width: 1.0,
                                height: 1.0,
                                child: new GestureDetector(onTap: () => isHit = true)),
                            child: new SizedBox());
                    })),
                ])));
        Assert.True(!isHit);
        tester.TapAt(new Offset(0.5, 0.5));
        Assert.True(isHit);
        isHit = false;

        setState(() => offset = 50.0);
        tester.Pump();
        Assert.True(!isHit);

        tester.TapAt(new Offset(0.5, 0.5));
        Assert.False(isHit);
        isHit = false;

        tester.TapAt(new Offset(50.5, 50.5));
        Assert.True(isHit);
    }

    [Fact(DisplayName = "works in a LayoutBuilder")]
    public void WorksInALayoutBuilder()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        OverlayEntry overlayEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry = new OverlayEntry(builder: context => new LayoutBuilder(builder: (context,
                        constraints) => new OverlayPortal(
                        controller: Controller1,
                        overlayChildBuilder: context => new SizedBox(),
                        child: new SizedBox()))),
                ])));

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "works in a LayoutBuilder 2")]
    public void WorksInALayoutBuilder2()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        OverlayEntry overlayEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        StateSetter setState = null!;
        bool shouldShowChild = false;

        Widget LayoutBuilder(BuildContext context, BoxConstraints constraints)
        {
            return new OverlayPortal(
                controller: _controller2,
                overlayChildBuilder: context => new SizedBox(),
                child: new SizedBox());
        }

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry = new OverlayStatefulEntry(builder: (context, setter) =>
                    {
                        setState = setter;
                        return new OverlayPortal(
                            controller: Controller1,
                            overlayChildBuilder: context => new SizedBox(),
                            child: shouldShowChild ? new LayoutBuilder(builder: LayoutBuilder) : null);
                    }),
                ])));

        Assert.Null(tester.TakeException());
        setState(() => shouldShowChild = true);

        tester.Pump();
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "works in a LayoutBuilder 3")]
    public void WorksInALayoutBuilder3()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        OverlayEntry overlayEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        StateSetter setState = null!;
        bool shouldShowChild = false;

        Widget LayoutBuilder(BuildContext context, BoxConstraints constraints)
        {
            return new OverlayPortal(
                controller: _controller2,
                overlayChildBuilder: context => new SizedBox(),
                child: new SizedBox());
        }

        Controller1.Hide();
        _controller2.Hide();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry = new OverlayStatefulEntry(builder: (context, setter) =>
                    {
                        setState = setter;
                        // The Positioned widget ensures there's no relayout boundary
                        // between the Overlay and the OverlayPortal.
                        return new Positioned(
                            top: 0.0,
                            left: 0.0,
                            child: new OverlayPortal(
                                controller: Controller1,
                                overlayChildBuilder: context => new SizedBox(),
                                child: shouldShowChild ? new LayoutBuilder(builder: LayoutBuilder) : null));
                    }),
                ])));

        Controller1.Show();
        _controller2.Show();
        setState(() => shouldShowChild = true);

        tester.Pump();
        Assert.Null(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "throws when no Overlay")]
    public void ThrowsWhenNoOverlay()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: SizedBox.Square(
                dimension: 50.0,
                child: new OverlayPortal(
                    controller: Controller1,
                    overlayChildBuilder: context => new SizedBox(),
                    child: new SizedBox()))));

        Assert.StartsWith(
            "No Overlay widget found.\n"
                + "OverlayPortal widgets require an Overlay widget ancestor.\n"
                + "An overlay lets widgets float on top of other widget children.\n"
                + "To introduce an Overlay widget, you can either directly include one, or use a widget "
                + "that contains an Overlay itself, such as a Navigator or WidgetsApp.\n"
                + "The specific widget that could not find a Overlay ancestor was:\n",
            tester.TakeException()!.ToString());
    }

    [Fact(DisplayName = "widget is laid out before overlay child")]
    public void WidgetIsLaidOutBeforeOverlayChild()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var widgetKey = new LabeledGlobalKey<State>("widget");
        RenderBox childBox = new RenderConstrainedBox(additionalConstraints: new BoxConstraints());
        RenderBox overlayChildBox = new RenderConstrainedBox(additionalConstraints: new BoxConstraints());
        OverlayEntry overlayEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        int layoutCount = 0;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry = new OverlayEntry(builder: context => new ManyRelayoutBoundaries(
                        levels: 50,
                        child: new Builder(builder: context => new OverlayPortal(
                            key: widgetKey,
                            controller: Controller1,
                            overlayChildBuilder: context => new LayoutBuilder(builder: (context, constraints) =>
                            {
                                VerifyOverlayChildReadyForLayout(widgetKey);
                                layoutCount += 1;
                                return new WidgetToRenderBoxAdapter(renderBox: overlayChildBox);
                            }),
                            child: new WidgetToRenderBoxAdapter(renderBox: childBox))))),
                ])));
        Assert.Equal(1, layoutCount);

        // Make the widget's render object dirty and verifies in the LayoutBuilder's
        // callback that the widget's render object is already laid out.
        RenderObject renderChild1 = widgetKey.CurrentContext!.FindRenderObject()!;
        renderChild1.MarkNeedsLayout();
        // Dirty both render subtree branches.
        childBox.MarkNeedsLayout();
        RebuildLayoutBuilderSubtree(overlayChildBox, tester);

        // Make sure childBox's depth is greater than that of the overlay
        // child, and childBox's parent isn't dirty (childBox is a dirty relayout
        // boundary).
        Assert.True(widgetKey.CurrentContext!.FindRenderObject()!.Depth < overlayChildBox.Depth);

        tester.Pump();
        Assert.Equal(2, layoutCount);
        VerifyTreeIsClean(tester);
    }

    [Fact(DisplayName = "OverlayPortal child inside a TableRow does not crash")]
    public void OverlayPortalChildInsideATableRowDoesNotCrash()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        // Exercise the pre-mount show path while the layout surrogate is still
        // waiting to be adopted by its parent.
        var controller = new OverlayPortalController();
        controller.Show();
        var overlayKey = new ValueKey<string>("overlay-child");
        OverlayEntry overlayEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry = new OverlayEntry(builder: context => new Table(
                        children:
                        [
                            new TableRow(
                                children:
                                [
                                    new OverlayPortal(
                                        controller: controller,
                                        overlayChildBuilder: context => new Align(
                                            alignment: Alignment.TopLeft,
                                            child: new SizedBox(key: overlayKey, width: 10.0, height: 10.0)),
                                        child: new SizedBox(width: 10.0, height: 10.0)),
                                ]),
                        ])),
                ])));
        Assert.Null(tester.TakeException());
        Finds.OneWidget(Find.ByKey(overlayKey));
        // Confirm the overlay child actually completed layout. The depth-invariant
        // restoration must hold for the deferred-layout box to be laid out.
        Assert.Equal(new Size(10.0, 10.0), tester.GetSize(Find.ByKey(overlayKey)));
    }

    [Fact(DisplayName = "adding/removing overlay child does not redirty overlay more than once")]
    public void AddingRemovingOverlayChildDoesNotRedirtyOverlayMoreThanOnce()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var widgetKey = new LabeledGlobalKey<State>("widget");
        var overlayKey = new LabeledGlobalKey<State>("overlay");
        RenderBox childBox = new RenderConstrainedBox(additionalConstraints: new BoxConstraints());
        RenderBox overlayChildBox = new RenderConstrainedBox(additionalConstraints: new BoxConstraints());
        var overlayLayoutCounter = new RenderLayoutCounter();
        OverlayEntry overlayEntry1 = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry1,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        OverlayEntry overlayEntry2 = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry2,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        int layoutCount = 0;
        Controller1.Hide();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                key: overlayKey,
                initialEntries:
                [
                    overlayEntry1 = new OverlayEntry(builder: context => new WidgetToRenderBoxAdapter(
                        renderBox: overlayLayoutCounter)),
                    overlayEntry2 = new OverlayEntry(builder: context => new ManyRelayoutBoundaries(
                        levels: 50,
                        child: new Builder(builder: context => new OverlayPortal(
                            key: widgetKey,
                            controller: Controller1,
                            overlayChildBuilder: context => new LayoutBuilder(builder: (context, constraints) =>
                            {
                                layoutCount += 1;
                                Assert.False(
                                    tester.RenderObject<RenderObject>(Find.ByType<Overlay>()).DebugNeedsLayout);
                                return new WidgetToRenderBoxAdapter(renderBox: overlayChildBox);
                            }),
                            child: new WidgetToRenderBoxAdapter(renderBox: childBox))))),
                ])));
        Assert.Equal(0, layoutCount);
        Assert.Equal(1, overlayLayoutCounter.LayoutCount);
        VerifyTreeIsClean(tester);

        // Add overlay child.
        Controller1.Show();
        tester.Pump();
        Assert.Equal(1, layoutCount);
        Assert.Equal(1, overlayLayoutCounter.LayoutCount);
        VerifyTreeIsClean(tester);

        // Remove the overlay child.
        Controller1.Hide();
        tester.Pump();
        Assert.Equal(1, layoutCount);
        Assert.Equal(1, overlayLayoutCounter.LayoutCount);
        VerifyTreeIsClean(tester);
    }

    private static readonly Key ChildKey = new ValueKey<string>("child");

    /// <summary>The widget the "Adding/removing overlay child causes repaint" group shares.</summary>
    private Widget BuildRepaintGroupWidget(FrameworkDartTester tester)
    {
        var overlayEntry = new OverlayEntry(builder: context => new RepaintBoundary(child: new OverlayPortal(
            controller: Controller1,
            overlayChildBuilder: context => new SizedBox(),
            child: new SizedBox(key: ChildKey))));
        tester.AddTearDown(() =>
        {
            overlayEntry.Remove();
            overlayEntry.Dispose();
        });
        return new Directionality(
            key: new LabeledGlobalKey<State>("key"),
            textDirection: TextDirection.Ltr,
            child: new Overlay(initialEntries: [overlayEntry]));
    }

    [DebugOnlyFact(DisplayName = "Adding/removing overlay child causes repaint Adding child")]
    public void AddingChild()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        Controller1.Hide();
        tester.PumpWidget(BuildRepaintGroupWidget(tester));

        RenderBox renderTheater = tester.RenderObject<RenderBox>(Find.ByType<Overlay>());
        RenderBox renderChild = tester.RenderObject<RenderBox>(Find.ByKey(ChildKey));
        Assert.True(!renderTheater.DebugNeedsPaint);
        Assert.True(!renderChild.DebugNeedsPaint);

        Controller1.Show();
        tester.Pump(null, EnginePhase.Layout);
        Assert.True(renderTheater.DebugNeedsPaint);
        Assert.False(renderChild.DebugNeedsPaint);

        // Discard the dirty render tree.
        tester.PumpWidget(new SizedBox());
    }

    [DebugOnlyFact(DisplayName = "Adding/removing overlay child causes repaint Removing child")]
    public void RemovingChild()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        Controller1.Show();
        tester.PumpWidget(BuildRepaintGroupWidget(tester));

        RenderBox renderTheater = tester.RenderObject<RenderBox>(Find.ByType<Overlay>());
        RenderBox renderChild = tester.RenderObject<RenderBox>(Find.ByKey(ChildKey));
        Assert.True(!renderTheater.DebugNeedsPaint);
        Assert.True(!renderChild.DebugNeedsPaint);

        Controller1.Hide();
        tester.Pump(null, EnginePhase.Layout);
        Assert.True(renderTheater.DebugNeedsPaint);
        Assert.False(renderChild.DebugNeedsPaint);

        // Discard the dirty render tree.
        tester.PumpWidget(new SizedBox());
    }

    [Fact(DisplayName = "Adding/Removing OverlayPortal in LayoutBuilder during layout")]
    public void AddingRemovingOverlayPortalInLayoutBuilderDuringLayout()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var widgetKey = new LabeledGlobalKey<State>("widget");
        var overlayKey = new LabeledGlobalKey<State>("overlay");
        Controller1.Hide();
        StateSetter setState = null!;
        OverlayEntry overlayEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        Size size = Size.Zero;

        Widget overlayPortal = new OverlayPortal(
            key: widgetKey,
            controller: Controller1,
            overlayChildBuilder: context => new Placeholder(),
            child: new Placeholder());

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                key: overlayKey,
                initialEntries:
                [
                    overlayEntry =
                        new OverlayEntry(builder: context => new StatefulBuilder(builder: (context, stateSetter) =>
                    {
                        setState = stateSetter;
                        return new Center(child: SizedBox.FromSize(
                            size: size,
                            child: new LayoutBuilder(builder: (context, constraints) =>
                            {
                                // This layout callback adds/removes an OverlayPortal during layout.
                                return constraints.MaxHeight > 0.0 ? overlayPortal : new SizedBox();
                            })));
                    })),
                ])));
        Controller1.Show();
        tester.Pump();
        Assert.Null(tester.TakeException());

        // Adds the OverlayPortal from within a LayoutBuilder, in a layout callback.
        setState(() => size = new Size(300.0, 300.0));
        tester.Pump();
        Assert.Null(tester.TakeException());

        // Removes the OverlayPortal from within a LayoutBuilder, in a layout callback.
        setState(() => size = Size.Zero);
        tester.Pump();
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Change overlay constraints")]
    public void ChangeOverlayConstraints()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var widgetKey = new LabeledGlobalKey<State>("widget outer");
        var overlayKey = new LabeledGlobalKey<State>("overlay");
        RenderBox childBox = new RenderConstrainedBox(additionalConstraints: new BoxConstraints());
        RenderBox overlayChildBox = new RenderConstrainedBox(additionalConstraints: new BoxConstraints());
        var overlayLayoutCounter = new RenderLayoutCounter();
        int layoutCount = 0;
        StateSetter setState = null!;
        double dimension = 100.0;

        tester.PumpWidget(new StatefulBuilder(builder: (context, stateSetter) =>
        {
            setState = stateSetter;
            return new Center(child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: SizedBox.Square(
                    dimension: dimension,
                    child: new Overlay(
                        key: overlayKey,
                        initialEntries:
                        [
                            BuildOverlayEntry(context => new WidgetToRenderBoxAdapter(renderBox: overlayLayoutCounter)),
                            BuildOverlayEntry(outerEntryContext => new Center(child: new ManyRelayoutBoundaries(
                                levels: 50,
                                child: new Builder(builder: context => new OverlayPortal(
                                    key: widgetKey,
                                    controller: Controller1,
                                    overlayChildBuilder: context => new LayoutBuilder(builder: (context, constraints) =>
                                    {
                                        layoutCount += 1;
                                        // Both overlays need to be clean at this point.
                                        VerifyOverlaysAreClean(tester);
                                        return new WidgetToRenderBoxAdapter(renderBox: overlayChildBox);
                                    }),
                                    child: new WidgetToRenderBoxAdapter(renderBox: childBox)))))),
                        ]))));
        }));

        Assert.Equal(1, layoutCount);
        Assert.Equal(1, overlayLayoutCounter.LayoutCount);
        Assert.Equal(Size.Square(50.0), childBox.Size);
        Assert.Equal(Size.Square(100.0), overlayChildBox.Size);
        VerifyTreeIsClean(tester);

        // The incoming constraints changed.
        setState(() => dimension = 150.0);
        tester.Pump();
        Assert.Equal(Size.Square(50.0), childBox.Size);
        Assert.Equal(Size.Square(150.0), overlayChildBox.Size);

        Assert.Equal(2, layoutCount);
        Assert.Equal(2, overlayLayoutCounter.LayoutCount);
        VerifyTreeIsClean(tester);
    }

    [Fact(DisplayName = "Can target the root overlay")]
    public void CanTargetTheRootOverlay()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var widgetKey = new LabeledGlobalKey<State>("widget outer");
        var rootOverlayKey = new LabeledGlobalKey<State>("root overlay");
        var localOverlayKey = new LabeledGlobalKey<State>("local overlay");
        RenderBox childBox = new RenderConstrainedBox(additionalConstraints: new BoxConstraints());
        RenderBox overlayChildBox = new RenderConstrainedBox(additionalConstraints: new BoxConstraints());
        var overlayLayoutCounter = new RenderLayoutCounter();
        int layoutCount = 0;
        OverlayChildLocation location = OverlayChildLocation.NearestOverlay;
        StateSetter setState = null!;

        // This tree has 3 nested Overlays.
        tester.PumpWidget(new StatefulBuilder(builder: (context, stateSetter) =>
        {
            setState = stateSetter;
            return new Center(child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Overlay(
                    key: rootOverlayKey,
                    initialEntries:
                    [
                        BuildOverlayEntry(context => new Overlay(
                            initialEntries:
                            [
                                BuildOverlayEntry(context => new Overlay(
                                    key: localOverlayKey,
                                    initialEntries:
                                    [
                                        BuildOverlayEntry(context => new WidgetToRenderBoxAdapter(
                                            renderBox: overlayLayoutCounter)),
                                        BuildOverlayEntry(outerEntryContext => new Center(
                                            child: new Builder(builder: context => new OverlayPortal(
                                            key: widgetKey,
                                            controller: Controller1,
                                            overlayLocation: location,
                                            overlayChildBuilder: context =>
                                                new LayoutBuilder(builder: (context, constraints) =>
                                            {
                                                layoutCount += 1;
                                                // Both overlays need to be clean at this point.
                                                VerifyOverlaysAreClean(tester);
                                                return new WidgetToRenderBoxAdapter(renderBox: overlayChildBox);
                                            }),
                                            child: new WidgetToRenderBoxAdapter(renderBox: childBox))))),
                                    ])),
                            ])),
                    ])));
        }));

        Assert.Equal(1, layoutCount);
        Assert.Equal(1, overlayLayoutCounter.LayoutCount);
        Assert.Equal(3, AncestorRenderTheaters(overlayChildBox).Count);

        VerifyTreeIsClean(tester);

        // Now targets the root overlay.
        setState(() => location = OverlayChildLocation.RootOverlay);
        tester.Pump();

        Assert.Equal(2, layoutCount);
        Assert.Equal(1, overlayLayoutCounter.LayoutCount);
        Assert.Equal(
            tester.RenderObject<RenderObject>(Find.ByKey(rootOverlayKey)),
            AncestorRenderTheaters(overlayChildBox).Single());
        VerifyTreeIsClean(tester);
    }

    [Fact(DisplayName = "Listens to overlay changes")]
    public void ListensToOverlayChanges()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        // Use global key to ensure `OverlayCatcher` will be reparented instead
        // of destroyed when Overlay gets swapped.
        var container = new GlobalObjectKey<State>("container");
        var controller1 = new OverlayPortalController();
        var overlayPortal = new UniqueKey();
        Widget overlayBody = SizedBox.Square(
            dimension: 100.0,
            child: new OverlayPortal(
                controller: controller1,
                overlayChildBuilder: context => new Placeholder(key: overlayPortal)));

        var overlayEntry1 = new OverlayEntry(builder: context => new Container(key: container, child: overlayBody));
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry1,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        var overlayEntry2 = new OverlayEntry(builder: context => new Container(key: container, child: overlayBody));
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry2,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new OverlaySwaps(overlayEntry1, overlayEntry2)));

        controller1.Show();
        tester.Pump();

        RenderObject parentTheater = AncestorRenderTheaters(tester.RenderObject<RenderObject>(Find.ByKey(
            overlayPortal))).Single();

        OverlaySwapsState swaps = tester.State<OverlaySwapsState>(Find.ByType<OverlaySwaps>());
        swaps.Swaps();
        tester.Pump();

        RenderObject newParentTheater = AncestorRenderTheaters(tester.RenderObject<RenderObject>(Find.ByKey(
            overlayPortal))).Single();
        Assert.NotEqual(newParentTheater, parentTheater);
    }

    [Fact(DisplayName = "Listens to root overlay changes")]
    public void ListensToRootOverlayChanges()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var oldRoot = new LabeledGlobalKey<OverlayState>(null);
        var newRoot = new LabeledGlobalKey<OverlayState>(null);
        var overlayPortal = new UniqueKey();
        Widget overlayBody = SizedBox.Square(
            dimension: 100.0,
            child: new OverlayPortal(
                controller: Controller1,
                overlayLocation: OverlayChildLocation.RootOverlay,
                overlayChildBuilder: context => new Placeholder(key: overlayPortal)));

        var innerEntry = new OverlayEntry(builder: context => new Container(child: overlayBody));
        tester.AddTearDown(() => DartMatchers.Also(
            innerEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        var midEntry = new OverlayEntry(builder: context => new Overlay(initialEntries: [innerEntry]));
        tester.AddTearDown(() => DartMatchers.Also(
            midEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(key: oldRoot, initialEntries: [midEntry])));

        RenderObject parentTheater = AncestorRenderTheaters(tester.RenderObject<RenderObject>(Find.ByKey(
            overlayPortal))).Single();
        Assert.Equal(oldRoot.CurrentContext?.FindRenderObject(), parentTheater);

        var outerEntry = new OverlayEntry(builder: context => new Overlay(key: oldRoot, initialEntries: [midEntry]));
        tester.AddTearDown(() => DartMatchers.Also(
            outerEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(key: newRoot, initialEntries: [outerEntry])));

        parentTheater = AncestorRenderTheaters(tester.RenderObject<RenderObject>(Find.ByKey(overlayPortal))).Single();
        Assert.Equal(newRoot.CurrentContext?.FindRenderObject(), parentTheater);
    }

    [Fact(DisplayName = "Root location uses view boundary")]
    public void RootLocationUsesViewBoundary()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var overlayPortal = new UniqueKey();
        var outer = new LabeledGlobalKey<OverlayState>(null);
        var inner = new LabeledGlobalKey<OverlayState>(null);
        Widget overlayBody = SizedBox.Square(
            dimension: 100.0,
            child: new OverlayPortal(
                controller: Controller1,
                overlayLocation: OverlayChildLocation.RootOverlay,
                overlayChildBuilder: context => new Placeholder(key: overlayPortal)));

        var innerEntry = new OverlayEntry(builder: context => overlayBody);
        tester.AddTearDown(() => DartMatchers.Also(
            innerEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        var outerEntry = new OverlayEntry(builder: context => new ViewAnchor(
            view: new View(
                view: new FlutterView(
                    tester.View.PhysicalSize,
                    tester.View.DevicePixelRatio,
                    tester.View.ViewId + 1000),
                child: new Overlay(key: inner, initialEntries: [innerEntry])),
            child: new Placeholder()));
        tester.AddTearDown(() => DartMatchers.Also(
            outerEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(key: outer, initialEntries: [outerEntry])));

        Controller1.Show();
        tester.PumpAndSettle();

        Assert.Equal(
            inner.CurrentContext?.FindRenderObject(),
            AncestorRenderTheaters(tester.RenderObject<RenderObject>(Find.ByKey(overlayPortal))).Single());
    }

    [Fact(DisplayName = "PortalController can be assigned to another after deactivate")]
    public void PortalControllerCanBeAssignedToAnotherAfterDeactivate()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var controller1 = new OverlayPortalController();
        var overlayKey = new LabeledGlobalKey<OverlayState>(null);

        var overlayEntry1 = new OverlayEntry(builder: context => new OverlayPortal(
            controller: controller1,
            overlayChildBuilder: context => new Placeholder()));

        var overlayEntry2 = new OverlayEntry(builder: context => new OverlayPortal(
            controller: controller1,
            overlayChildBuilder: context => new Placeholder()));

        tester.AddTearDown(() =>
        {
            overlayEntry1.Remove();
            overlayEntry1.Dispose();
            overlayEntry2.Dispose();
        });

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(key: overlayKey, initialEntries: [overlayEntry1])));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(key: overlayKey, initialEntries: [overlayEntry2])));

        VerifyTreeIsClean(tester);
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Reactivation maintains portal state")]
    public void ReactivationMaintainsPortalState()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var controller1 = new OverlayPortalController();
        var portalKey = new LabeledGlobalKey<State<OverlayPortal>>(null);

        OverlayEntry overlayEntry1 = null!;
        OverlayEntry overlayEntry2 = null!;
        tester.AddTearDown(() =>
        {
            overlayEntry1.Remove();
            overlayEntry1.Dispose();
            overlayEntry2.Remove();
            overlayEntry2.Dispose();
        });

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry1 = new OverlayEntry(builder: context => new OverlayPortal(
                        key: portalKey,
                        controller: controller1,
                        overlayChildBuilder: context => new Placeholder())),
                ])));

        controller1.Show();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new SizedBox(child: new Overlay(
                initialEntries:
                [
                    overlayEntry2 = new OverlayEntry(builder: context => new OverlayPortal(
                        key: portalKey,
                        controller: controller1,
                        overlayChildBuilder: context => new Placeholder())),
                ]))));

        Finds.OneWidget(Find.ByType<Placeholder>());
        Assert.True(controller1.IsShowing);
    }

    [Fact(DisplayName = "attachTarget is restored after reparenting")]
    public void AttachTargetIsRestoredAfterReparenting()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var portalKey = new LabeledGlobalKey<State<OverlayPortal>>(null);
        RenderBox childBox = new RenderConstrainedBox(additionalConstraints: new BoxConstraints());
        RenderBox overlayChildBox = new RenderConstrainedBox(additionalConstraints: new BoxConstraints());

        bool moveToSecondOverlay = false;

        Widget child = new WidgetToRenderBoxAdapter(renderBox: childBox);
        Widget overlayChild = new WidgetToRenderBoxAdapter(renderBox: overlayChildBox);

        var overlayEntry1 = new OverlayEntry(
            builder: context => !moveToSecondOverlay
                ? new OverlayPortal(
                    key: portalKey,
                    controller: Controller1,
                    overlayChildBuilder: context => overlayChild,
                    child: child)
                : new SizedBox());
        var overlayEntry2 = new OverlayEntry(
            builder: context => moveToSecondOverlay
                ? new OverlayPortal(
                    key: portalKey,
                    controller: Controller1,
                    overlayChildBuilder: context => overlayChild,
                    child: child)
                : new SizedBox());
        tester.AddTearDown(() =>
        {
            overlayEntry1.Remove();
            overlayEntry1.Dispose();
            overlayEntry2.Remove();
            overlayEntry2.Dispose();
        });

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Stack(
                children:
                [
                    new Overlay(initialEntries: [overlayEntry1]),
                    new Overlay(initialEntries: [overlayEntry2]),
                ])));

        // Move to second overlay
        moveToSecondOverlay = true;
        overlayEntry1.MarkNeedsBuild();
        overlayEntry2.MarkNeedsBuild();
        tester.Pump();

        VerifyTreeIsClean(tester);
    }

    [Fact(DisplayName = "GlobalKey Reparenting child is laid out before overlay child after OverlayEntry shuffle")]
    public void ChildIsLaidOutBeforeOverlayChildAfterOverlayEntryShuffle()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        int layoutCount = 0;

        var widgetKey = new LabeledGlobalKey<State>("widget");
        RenderBox childBox = new RenderConstrainedBox(additionalConstraints: new BoxConstraints());
        RenderBox overlayChildBox = new RenderConstrainedBox(additionalConstraints: new BoxConstraints());
        var overlayEntry1 = new OverlayEntry(builder: context => new ManyRelayoutBoundaries(
            levels: 50,
            child: new Builder(builder: context => new OverlayPortal(
                key: widgetKey,
                controller: Controller1,
                overlayChildBuilder: context => new LayoutBuilder(builder: (context, constraints) =>
                {
                    layoutCount += 1;
                    VerifyOverlayChildReadyForLayout(widgetKey);
                    return new WidgetToRenderBoxAdapter(renderBox: overlayChildBox);
                }),
                child: new WidgetToRenderBoxAdapter(renderBox: childBox)))));
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry1,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        var overlayEntry2 = new OverlayEntry(builder: context => new Placeholder());
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry2,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        var overlayEntry3 = new OverlayEntry(builder: context => new Placeholder());
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry3,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(initialEntries: [overlayEntry1, overlayEntry2, overlayEntry3])));
        Assert.Equal(1, layoutCount);
        VerifyTreeIsClean(tester);

        widgetKey.CurrentContext!.FindRenderObject()!.MarkNeedsLayout();
        childBox.MarkNeedsLayout();
        RebuildLayoutBuilderSubtree(overlayChildBox, tester);
        // Make sure childBox's depth is greater than that of the overlay child.
        Assert.True(widgetKey.CurrentContext!.FindRenderObject()!.Depth < overlayChildBox.Depth);

        tester.State<OverlayState>(Find.ByType<Overlay>()).Rearrange([overlayEntry3, overlayEntry2, overlayEntry1]);
        tester.Pump();
        Assert.Equal(2, layoutCount);
        Assert.True(widgetKey.CurrentContext!.FindRenderObject()!.Depth < overlayChildBox.Depth);
        VerifyTreeIsClean(tester);
    }

    [Fact(DisplayName = "GlobalKey Reparenting widget is laid out before overlay child after reparenting")]
    public void WidgetIsLaidOutBeforeOverlayChildAfterReparenting()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var targetGlobalKey = new LabeledGlobalKey<State>("target widget");
        RenderBox childBox = new RenderConstrainedBox(additionalConstraints: new BoxConstraints());
        RenderBox overlayChildBox = new RenderConstrainedBox(additionalConstraints: new BoxConstraints());

        StateSetter setState1 = null!;
        StateSetter setState2 = null!;
        bool targetMovedToOverlayEntry3 = false;

        int layoutCount1 = 0;
        int layoutCount2 = 0;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    BuildOverlayEntry(context => new ManyRelayoutBoundaries(
                        levels: 50,
                        child: new StatefulBuilder(builder: (context, stateSetter) =>
                        {
                            setState1 = stateSetter;
                            return targetMovedToOverlayEntry3
                                ? new SizedBox()
                                : new OverlayPortal(
                                    key: targetGlobalKey,
                                    controller: Controller1,
                                    overlayChildBuilder: context => new LayoutBuilder(builder: (context, constraints) =>
                                    {
                                        layoutCount1 += 1;
                                        VerifyOverlayChildReadyForLayout(targetGlobalKey);
                                        return new WidgetToRenderBoxAdapter(renderBox: overlayChildBox);
                                    }),
                                    child: new WidgetToRenderBoxAdapter(renderBox: childBox));
                        }))),
                    BuildOverlayEntry(context => new Placeholder()),
                    BuildOverlayEntry(context => new SizedBox(child: new StatefulBuilder(builder: (context,
                        stateSetter) =>
                    {
                        setState2 = stateSetter;
                        return !targetMovedToOverlayEntry3
                            ? new SizedBox()
                            : new OverlayPortal(
                                key: targetGlobalKey,
                                controller: Controller1,
                                overlayChildBuilder: context => new LayoutBuilder(builder: (context, constraints) =>
                                {
                                    layoutCount2 += 1;
                                    VerifyOverlayChildReadyForLayout(targetGlobalKey);
                                    return new WidgetToRenderBoxAdapter(renderBox: overlayChildBox);
                                }),
                                child: new WidgetToRenderBoxAdapter(renderBox: childBox));
                    }))),
                ])));

        Assert.Equal(1, layoutCount1);
        Assert.Equal(0, layoutCount2);

        targetGlobalKey.CurrentContext!.FindRenderObject()!.MarkNeedsLayout();
        childBox.MarkNeedsLayout();
        RebuildLayoutBuilderSubtree(overlayChildBox, tester);
        setState1(() => { });
        setState2(() => { });
        targetMovedToOverlayEntry3 = true;

        tester.Pump();

        Assert.True(targetGlobalKey.CurrentContext!.FindRenderObject()!.Depth < overlayChildBox.Depth);
        VerifyTreeIsClean(tester);
        Assert.Equal(1, layoutCount1);
        Assert.Equal(1, layoutCount2);
    }

    [Fact(DisplayName = "GlobalKey Reparenting Swap child and overlayChild")]
    public void SwapChildAndOverlayChild()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        RenderBox childBox = new RenderConstrainedBox(additionalConstraints: new BoxConstraints());
        RenderBox overlayChildBox = new RenderConstrainedBox(additionalConstraints: new BoxConstraints());

        StateSetter setState = null!;
        bool swapChildAndRemoteChild = false;

        // WidgetToRenderBoxAdapter has its own builtin GlobalKey.
        Widget child1 = new WidgetToRenderBoxAdapter(renderBox: overlayChildBox);
        Widget child2 = new WidgetToRenderBoxAdapter(renderBox: childBox);

        OverlayEntry overlayEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry = new OverlayEntry(builder: context => new ManyRelayoutBoundaries(
                        levels: 50,
                        child: new StatefulBuilder(builder: (context, stateSetter) =>
                        {
                            setState = stateSetter;
                            return new OverlayPortal(
                                controller: Controller1,
                                overlayChildBuilder: context => swapChildAndRemoteChild ? child1 : child2,
                                child: swapChildAndRemoteChild ? child2 : child1);
                        }))),
                ])));

        setState(() => swapChildAndRemoteChild = true);
        tester.Pump();
        VerifyTreeIsClean(tester);
    }

    [Fact(DisplayName = "GlobalKey Reparenting forgetChild")]
    public void ForgetChild()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        RenderBox childBox = new RenderConstrainedBox(additionalConstraints: new BoxConstraints());
        RenderBox overlayChildBox = new RenderConstrainedBox(additionalConstraints: new BoxConstraints());

        StateSetter setState1 = null!;
        StateSetter setState2 = null!;
        bool takeChildren = false;

        // WidgetToRenderBoxAdapter has its own builtin GlobalKey.
        Widget child1 = new WidgetToRenderBoxAdapter(renderBox: overlayChildBox);
        Widget child2 = new WidgetToRenderBoxAdapter(renderBox: childBox);

        OverlayEntry overlayEntry1 = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry1,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        OverlayEntry overlayEntry2 = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry2,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        Controller1.Hide();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry1 =
                        new OverlayEntry(builder: context => new StatefulBuilder(builder: (context, stateSetter) =>
                    {
                        setState2 = stateSetter;
                        return new OverlayPortal(
                            controller: Controller1,
                            overlayChildBuilder: context => child2,
                            child: takeChildren ? child1 : null);
                    })),
                    overlayEntry2 = new OverlayEntry(builder: context => new ManyRelayoutBoundaries(
                        levels: 50,
                        child: new StatefulBuilder(builder: (context, stateSetter) =>
                        {
                            setState1 = stateSetter;
                            return new OverlayPortal(
                                controller: _controller2,
                                overlayChildBuilder: context => child1,
                                child: takeChildren ? null : child2);
                        }))),
                ])));

        Controller1.Show();
        _controller2.Hide();
        setState2(() => takeChildren = true);
        setState1(() => { });

        tester.Pump();
        VerifyTreeIsClean(tester);
    }

    [Fact(DisplayName = "GlobalKey Reparenting Paint order")]
    public void GlobalKeyReparentingPaintOrder()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var outerKey = new LabeledGlobalKey<State>("Original Outer Widget");
        var innerKey = new LabeledGlobalKey<State>("Original Inner Widget");

        StateSetter setState = null!;

        Widget child1 = new PaintOrder();
        Widget child2 = new PaintOrder();
        Widget child3 = new PaintOrder();
        Widget child4 = new PaintOrder();
        Controller1.Show();
        _controller2.Show();
        _controller3.Show();
        _controller4.Show();

        // Expected Order child1 -> innerKey -> child4.
        Widget widget = new Column(
            children:
            [
                new OverlayPortal(controller: Controller1, overlayChildBuilder: context => child1),
                new OverlayPortal(
                    key: outerKey,
                    controller: _controller2,
                    overlayChildBuilder: context => new OverlayPortal(
                        key: innerKey,
                        controller: _controller3,
                        overlayChildBuilder: context => child3,
                        child: child2)),
                new OverlayPortal(controller: _controller4, overlayChildBuilder: context => child4),
            ]);

        OverlayEntry overlayEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry =
                        new OverlayEntry(builder: context => new StatefulBuilder(builder: (context, stateSetter) =>
                    {
                        setState = stateSetter;
                        return widget;
                    })),
                ])));

        Assert.Equal((Widget[])[child1, child2, child3, child4], PaintOrder.Painted);
        PaintOrder.Painted.Clear();

        // Swap the nested OverlayPortal.
        widget = new Column(
            children:
            [
                new OverlayPortal(controller: Controller1, overlayChildBuilder: context => child1),
                new OverlayPortal(
                    key: innerKey,
                    controller: _controller3,
                    overlayChildBuilder: context => new OverlayPortal(
                        key: outerKey,
                        controller: _controller2,
                        overlayChildBuilder: context => child3,
                        child: child2)),
                new OverlayPortal(controller: _controller4, overlayChildBuilder: context => child4),
            ]);

        setState(() => { });
        tester.Pump();

        Assert.Equal((Widget[])[child1, child3, child2, child4], PaintOrder.Painted);
    }

    private StateSetter? _setState1;

    private StateSetter? _setState2;

    private bool _swapped = false;

    private void SetState(bool newValue)
    {
        _swapped = newValue;
        _setState1?.Invoke(() => { });
        _setState2?.Invoke(() => { });
    }

    private void GlobalKeyReparentingSwappingTearDown()
    {
        _swapped = false;
        _setState1 = null;
        _setState2 = null;
    }

    [Fact(DisplayName = "GlobalKey Reparenting Swapping between OverlayEntry & overlayChild")]
    public void BetweenOverlayEntryOverlayChild()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(GlobalKeyReparentingSwappingTearDown);
        var counter1 = new RenderLayoutCounter();
        var counter2 = new RenderLayoutCounter();

        OverlayEntry overlayEntry1 = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry1,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        OverlayEntry overlayEntry2 = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry2,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry1 = new OverlayStatefulEntry(builder: (context, stateSetter) =>
                    {
                        _setState1 = stateSetter;
                        // WidgetToRenderBoxAdapter is keyed by the render box.
                        return new WidgetToRenderBoxAdapter(renderBox: _swapped ? counter2 : counter1);
                    }),
                    overlayEntry2 = new OverlayStatefulEntry(builder: (context, stateSetter) =>
                    {
                        _setState2 = stateSetter;
                        return new OverlayPortal(
                            controller: Controller1,
                            overlayChildBuilder: context => new WidgetToRenderBoxAdapter(
                                renderBox: _swapped ? counter1 : counter2),
                            child: new SizedBox());
                    }),
                ])));

        Assert.Equal(1, counter1.LayoutCount);
        Assert.Equal(1, counter2.LayoutCount);

        SetState(newValue: true);
        tester.Pump();

        Assert.Equal(2, counter1.LayoutCount);
        Assert.Equal(2, counter2.LayoutCount);

        SetState(newValue: false);
        tester.Pump();

        Assert.Equal(3, counter1.LayoutCount);
        Assert.Equal(3, counter2.LayoutCount);
    }

    [Fact(DisplayName = "GlobalKey Reparenting Swapping between OverlayEntry & overlayChild, featuring LayoutBuilder")]
    public void BetweenOverlayEntryOverlayChildFeaturingLayoutBuilder()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(GlobalKeyReparentingSwappingTearDown);
        var counter1 = new RenderLayoutCounter();
        var counter2 = new RenderLayoutCounter();

        OverlayEntry overlayEntry1 = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry1,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        OverlayEntry overlayEntry2 = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry2,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry1 = new OverlayStatefulEntry(builder: (context, stateSetter) =>
                    {
                        _setState1 = stateSetter;
                        return new WidgetToRenderBoxAdapter(renderBox: _swapped ? counter2 : counter1);
                    }),
                    overlayEntry2 = new OverlayStatefulEntry(builder: (context, stateSetter) =>
                    {
                        _setState2 = stateSetter;
                        return new LayoutBuilder(builder: (context, constraints) => new OverlayPortal(
                            controller: Controller1,
                            overlayChildBuilder: context => new WidgetToRenderBoxAdapter(
                                renderBox: _swapped ? counter1 : counter2),
                            child: new SizedBox()));
                    }),
                ])));

        Assert.Equal(1, counter1.LayoutCount);
        Assert.Equal(1, counter2.LayoutCount);

        SetState(newValue: true);
        tester.Pump();

        Assert.Equal(2, counter1.LayoutCount);
        Assert.Equal(2, counter2.LayoutCount);

        SetState(newValue: false);
        tester.Pump();

        Assert.Equal(3, counter1.LayoutCount);
        Assert.Equal(3, counter2.LayoutCount);
    }

    [Fact(DisplayName = "GlobalKey Reparenting Swapping between overlayChild & overlayChild")]
    public void BetweenOverlayChildOverlayChild()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(GlobalKeyReparentingSwappingTearDown);
        var counter1 = new RenderLayoutCounter();
        var counter2 = new RenderLayoutCounter();

        OverlayEntry overlayEntry1 = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry1,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        OverlayEntry overlayEntry2 = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry2,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry1 = new OverlayStatefulEntry(builder: (context, stateSetter) =>
                    {
                        _setState1 = stateSetter;
                        return new OverlayPortal(
                            controller: Controller1,
                            overlayChildBuilder: context => new WidgetToRenderBoxAdapter(
                                renderBox: _swapped ? counter2 : counter1),
                            child: new SizedBox());
                    }),
                    overlayEntry2 = new OverlayStatefulEntry(builder: (context, stateSetter) =>
                    {
                        _setState2 = stateSetter;
                        return new OverlayPortal(
                            controller: _controller2,
                            overlayChildBuilder: context => new WidgetToRenderBoxAdapter(
                                renderBox: _swapped ? counter1 : counter2),
                            child: new SizedBox());
                    }),
                ])));

        Assert.Equal(1, counter1.LayoutCount);
        Assert.Equal(1, counter2.LayoutCount);

        SetState(newValue: true);
        tester.Pump();

        Assert.Equal(2, counter1.LayoutCount);
        Assert.Equal(2, counter2.LayoutCount);

        SetState(newValue: false);
        tester.Pump();

        Assert.Equal(3, counter1.LayoutCount);
        Assert.Equal(3, counter2.LayoutCount);
    }

    [Fact(DisplayName = "GlobalKey Reparenting Swapping between overlayChild & overlayChild, featuring LayoutBuilder")]
    public void BetweenOverlayChildOverlayChildFeaturingLayoutBuilder()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(GlobalKeyReparentingSwappingTearDown);
        var counter1 = new RenderLayoutCounter();
        var counter2 = new RenderLayoutCounter();

        OverlayEntry overlayEntry1 = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry1,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        OverlayEntry overlayEntry2 = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry2,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry1 = new OverlayStatefulEntry(builder: (context, stateSetter) =>
                    {
                        _setState1 = stateSetter;
                        return new LayoutBuilder(builder: (context, constraints) => new OverlayPortal(
                            controller: Controller1,
                            overlayChildBuilder: context => new WidgetToRenderBoxAdapter(
                                renderBox: _swapped ? counter2 : counter1),
                            child: new SizedBox()));
                    }),
                    overlayEntry2 = new OverlayStatefulEntry(builder: (context, stateSetter) =>
                    {
                        _setState2 = stateSetter;
                        return new LayoutBuilder(builder: (context, constraints) => new OverlayPortal(
                            controller: _controller2,
                            overlayChildBuilder: context => new WidgetToRenderBoxAdapter(
                                renderBox: _swapped ? counter1 : counter2),
                            child: new SizedBox()));
                    }),
                ])));

        Assert.Equal(1, counter1.LayoutCount);
        Assert.Equal(1, counter2.LayoutCount);

        SetState(newValue: true);
        tester.Pump();

        Assert.Equal(2, counter1.LayoutCount);
        Assert.Equal(2, counter2.LayoutCount);

        SetState(newValue: false);
        tester.Pump();

        Assert.Equal(3, counter1.LayoutCount);
        Assert.Equal(3, counter2.LayoutCount);
    }

    [Fact(DisplayName = "GlobalKey Reparenting Swapping between child & overlayChild")]
    public void BetweenChildOverlayChild()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(GlobalKeyReparentingSwappingTearDown);
        var counter1 = new RenderLayoutCounter();
        var counter2 = new RenderLayoutCounter();

        OverlayEntry overlayEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry = new OverlayStatefulEntry(builder: (context, stateSetter) =>
                    {
                        _setState1 = stateSetter;
                        return new OverlayPortal(
                            controller: Controller1,
                            overlayChildBuilder: context => new WidgetToRenderBoxAdapter(
                                renderBox: _swapped ? counter2 : counter1),
                            child: new WidgetToRenderBoxAdapter(renderBox: _swapped ? counter1 : counter2));
                    }),
                ])));

        Assert.Equal(1, counter1.LayoutCount);
        Assert.Equal(1, counter2.LayoutCount);

        SetState(newValue: true);
        tester.Pump();

        Assert.Equal(2, counter1.LayoutCount);
        Assert.Equal(2, counter2.LayoutCount);

        SetState(newValue: false);
        tester.Pump();

        Assert.Equal(3, counter1.LayoutCount);
        Assert.Equal(3, counter2.LayoutCount);
    }

    [Fact(DisplayName = "GlobalKey Reparenting Swapping between child & overlayChild, featuring LayoutBuilder")]
    public void BetweenChildOverlayChildFeaturingLayoutBuilder()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(GlobalKeyReparentingSwappingTearDown);
        var counter1 = new RenderLayoutCounter();
        var counter2 = new RenderLayoutCounter();

        OverlayEntry overlayEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry = new OverlayStatefulEntry(builder: (context, stateSetter) =>
                    {
                        _setState1 = stateSetter;
                        return new LayoutBuilder(builder: (context, constraints) => new OverlayPortal(
                            controller: Controller1,
                            overlayChildBuilder: context => new WidgetToRenderBoxAdapter(
                                renderBox: _swapped ? counter2 : counter1),
                            child: new WidgetToRenderBoxAdapter(renderBox: _swapped ? counter1 : counter2)));
                    }),
                ])));

        Assert.Equal(1, counter1.LayoutCount);
        Assert.Equal(1, counter2.LayoutCount);

        SetState(newValue: true);
        tester.Pump();

        Assert.Equal(2, counter1.LayoutCount);
        Assert.Equal(2, counter2.LayoutCount);

        SetState(newValue: false);
        tester.Pump();

        Assert.Equal(3, counter1.LayoutCount);
        Assert.Equal(3, counter2.LayoutCount);
    }

    [Fact(DisplayName =
        "GlobalKey Reparenting Safe to move the overlay child to a different Overlay and remove the old Overlay")]
    public void SafeToMoveTheOverlayChildToADifferentOverlayAndRemoveTheOldOverlay()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        Controller1.Show();
        var key = new LabeledGlobalKey<State>("key");
        var oldOverlayKey = new LabeledGlobalKey<State>("old overlay");
        var newOverlayKey = new LabeledGlobalKey<State>("new overlay");
        var overlayChildKey = new LabeledGlobalKey<State>("overlay child key");

        OverlayEntry overlayEntry1 = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry1,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        OverlayEntry overlayEntry2 = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry2,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                key: oldOverlayKey,
                initialEntries:
                [
                    overlayEntry1 = new OverlayEntry(builder: context => new OverlayPortal(
                        key: key,
                        controller: Controller1,
                        overlayChildBuilder: context => new SizedBox(key: overlayChildKey),
                        child: new SizedBox())),
                ])));

        Finds.OneWidget(Find.ByKey(overlayChildKey));
        Finds.Nothing(Find.ByKey(newOverlayKey));
        Finds.OneWidget(Find.ByKey(oldOverlayKey));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                key: newOverlayKey,
                initialEntries:
                [
                    overlayEntry2 = new OverlayEntry(builder: context => new OverlayPortal(
                        key: key,
                        controller: Controller1,
                        overlayChildBuilder: context => new SizedBox(key: overlayChildKey),
                        child: new SizedBox())),
                ])));

        Assert.Null(tester.TakeException());
        Finds.OneWidget(Find.ByKey(overlayChildKey));
        Finds.OneWidget(Find.ByKey(newOverlayKey));
        Finds.Nothing(Find.ByKey(oldOverlayKey));
    }

    [Fact(DisplayName = "Paint order show bringsToTop")]
    public void ShowBringsToTop()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        Controller1.Hide();

        var child1 = new PaintOrder();
        var child2 = new PaintOrder();

        OverlayEntry overlayEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry = new OverlayEntry(builder: context => new Column(
                        children:
                        [
                            new OverlayPortal(controller: Controller1, overlayChildBuilder: context => child1),
                            new OverlayPortal(controller: _controller2, overlayChildBuilder: context => child2),
                        ])),
                ])));

        // Only child2 is visible.
        Assert.Equal((PaintOrder[])[child2], PaintOrder.Painted);

        PaintOrder.Painted.Clear();
        Controller1.Show();
        tester.Pump();
        Assert.Equal((PaintOrder[])[child2, child1], PaintOrder.Painted);

        PaintOrder.Painted.Clear();
        _controller2.Show();
        tester.Pump();
        Assert.Equal((PaintOrder[])[child1, child2], PaintOrder.Painted);

        PaintOrder.Painted.Clear();
        _controller2.Hide();
        Controller1.Hide();
        tester.Pump();
        Assert.Empty(PaintOrder.Painted);
    }

    [Fact(DisplayName = "Paint order Paint order does not change after global key reparenting")]
    public void PaintOrderDoesNotChangeAfterGlobalKeyReparenting()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var key = new LabeledGlobalKey<State>(null);

        StateSetter setState = null!;
        bool reparented = false;

        // WidgetToRenderBoxAdapter has its own builtin GlobalKey.
        RenderBox child1Box = new RenderConstrainedBox(additionalConstraints: new BoxConstraints());
        RenderBox child2Box = new RenderConstrainedBox(additionalConstraints: new BoxConstraints());
        Widget child1 = new WidgetToRenderBoxAdapter(renderBox: child1Box);
        Widget child2 = new WidgetToRenderBoxAdapter(renderBox: child2Box);

        Widget overlayPortal1 = new OverlayPortal(
            key: key,
            controller: Controller1,
            overlayChildBuilder: context => child1,
            child: new SizedBox());

        Widget overlayPortal2 = new OverlayPortal(
            controller: _controller2,
            overlayChildBuilder: context => child2,
            child: new SizedBox());

        OverlayEntry overlayEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry = new OverlayEntry(builder: context => new Column(
                        children:
                        [
                            new StatefulBuilder(builder: (context, stateSetter) =>
                            {
                                setState = stateSetter;
                                return reparented ? new SizedBox(child: overlayPortal1) : overlayPortal1;
                            }),
                            overlayPortal2,
                        ])),
                ])));

        RenderObject theater = tester.RenderObject<RenderObject>(Find.ByType<Overlay>());
        List<RenderObject> childrenVisited = [];
        theater.VisitChildren(childrenVisited.Add);
        Assert.Equal(3, childrenVisited.Count);
        AssertContainsAllInOrder((RenderObject[])[child1Box.Parent!, child2Box.Parent!], childrenVisited);
        childrenVisited.Clear();

        setState(() => reparented = true);
        tester.Pump();
        theater.VisitChildren(childrenVisited.Add);
        // The child list stays the same.
        AssertContainsAllInOrder((RenderObject[])[child1Box.Parent!, child2Box.Parent!], childrenVisited);
    }

    [Fact(DisplayName = "Semantics ordering and transform")]
    public void OrderingAndTransform()
    {
        using var tester = new FrameworkDartTester(devicePixelRatio: 3.0);
        SetUp();
        var semantics = new SemanticsTester(tester);
        OverlayEntry entry = null!;
        tester.AddTearDown(() =>
        {
            entry.Remove();
            entry.Dispose();
        });

        Widget widget = new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    entry = new OverlayEntry(builder: context => new DefaultTextStyle(
                        style: new TextStyle(FontSize: 10.0),
                        child: new Row(
                            mainAxisSize: MainAxisSize.Min,
                            crossAxisAlignment: CrossAxisAlignment.End,
                            children:
                            [
                                new Semantics(
                                    container: true,
                                    explicitChildNodes: true,
                                    child: new OverlayPortal(
                                        controller: Controller1,
                                        overlayChildBuilder: context => new Positioned(
                                            left: 0.0,
                                            top: 0.0,
                                            child: new Text("BBBB")),
                                        child: new Text("A"))),
                                new Text("CC"),
                            ]))),
                ]));

        tester.PumpWidget(widget);
        var node1Transform = Matrix4.Identity();
        node1Transform.ScaleByDouble(3.0, 3.0, 1.0, 1.0);
        node1Transform.TranslateByDouble(0.0, TestSemantics.FullScreen.Height - 10.0, 0.0, 1.0);
        Matrix4 node3Transform = node1Transform.Clone();
        node3Transform.TranslateByDouble(10.0, 0.0, 0.0, 1.0);

        var expected = TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    id: 1,
                    rect: Offset.Zero & new Size(10.0, 10.0),
                    transform: node1Transform,
                    children:
                    [
                        new TestSemantics(
                            id: 2,
                            label: "A",
                            rect: Offset.Zero & new Size(10.0, 10.0),
                            children:
                            [
                                new TestSemantics(
                                    id: 4,
                                    rect: Rect.FromLTRB(0.0, 0.0, 800.0, 600.0),
                                    transform: Matrix4.Diagonal3Values(3.0, 3.0, 1.0),
                                    children:
                                    [
                                        new TestSemantics(
                                            id: 5,
                                            label: "BBBB",
                                            rect: Rect.FromLTRB(0.0, 0.0, 40.0, 10.0)),
                                    ]),
                            ]),
                    ]),
                new TestSemantics(
                    id: 3,
                    label: "CC",
                    rect: Offset.Zero & new Size(20.0, 10.0),
                    transform: node3Transform),
            ]);

        semantics.ExpectHasSemantics(expected);
        semantics.Dispose();
    }

    [Fact(DisplayName = "Semantics OverlayPortal overlay child clipping")]
    public void OverlayPortalOverlayChildClipping()
    {
        using var tester = new FrameworkDartTester(devicePixelRatio: 3.0);
        SetUp();
        var semantics = new SemanticsTester(tester);

        OverlayEntry entry = null!;
        tester.AddTearDown(() =>
        {
            entry.Remove();
            entry.Dispose();
        });

        Widget widget = new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    entry = new OverlayEntry(builder: context => new DefaultTextStyle(
                        style: new TextStyle(FontSize: 10.0),
                        child: new ListView(
                            children:
                            [
                                new SizedBox(height: TestSemantics.FullScreen.Height - 5.0),
                                new Semantics(
                                    container: true,
                                    explicitChildNodes: true,
                                    child: new OverlayPortal(
                                        controller: Controller1,
                                        overlayChildBuilder: context => new Positioned(
                                            left: 0.0,
                                            right: 0.0,
                                            top: 0.0,
                                            height: 10.0,
                                            child: new ListView(children: [new SizedBox(height: 3.0), new Text("B")])),
                                        child: new Text("A"))),
                            ]))),
                ]));
        tester.PumpWidget(widget);

        SemanticsNode clippedOverlayPortal = semantics.NodesWith(label: "A").Single();
        SemanticsNode clippedOverlayChild = semantics.NodesWith(label: "B").Single();

        Assert.Equal(Offset.Zero & new Size(800.0, 5.0), clippedOverlayPortal.Rect);
        Assert.Equal(Offset.Zero & new Size(800.0, 7.0), clippedOverlayChild.Rect);

        Assert.Null(clippedOverlayPortal.Transform);
        // The parent SemanticsNode is created by the ListView.
        Assert.Equal(Matrix4.TranslationValues(0.0, 3.0, 0.0), clippedOverlayChild.Transform);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Semantics OverlayPortal's semantics node is hidden")]
    public void OverlayPortalsSemanticsNodeIsHidden()
    {
        using var tester = new FrameworkDartTester(devicePixelRatio: 3.0);
        SetUp();
        var semantics = new SemanticsTester(tester);

        OverlayEntry entry = null!;
        tester.AddTearDown(() =>
        {
            entry.Remove();
            entry.Dispose();
        });

        Widget widget = new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    entry = new OverlayEntry(builder: context => new DefaultTextStyle(
                        style: new TextStyle(FontSize: 10.0),
                        child: new ListView(
                            children:
                            [
                                new SizedBox(height: TestSemantics.FullScreen.Height),
                                new Semantics(
                                    container: true,
                                    explicitChildNodes: true,
                                    child: new OverlayPortal(
                                        controller: Controller1,
                                        overlayChildBuilder: context => new Positioned(
                                            left: 0.0,
                                            top: 0.0,
                                            child: new Text("B")),
                                        child: new Text("A"))),
                            ]))),
                ]));
        tester.PumpWidget(widget);

        SemanticsNode clippedOverlayPortal = semantics.NodesWith(label: "A").Single();
        SemanticsNode clippedOverlayChild = semantics.NodesWith(label: "B").Single();

        Assert.Equal(Offset.Zero & new Size(800.0, 10.0), clippedOverlayPortal.Rect);
        Assert.Equal(Offset.Zero & new Size(10.0, 10.0), clippedOverlayChild.Rect);

        Assert.Null(clippedOverlayPortal.Transform);
        Assert.Null(clippedOverlayChild.Transform);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Semantics OverlayPortal's semantics node is dropped but the element is kept alive")]
    public void OverlayPortalsSemanticsNodeIsDroppedButTheElementIsKeptAlive()
    {
        using var tester = new FrameworkDartTester(devicePixelRatio: 3.0);
        SetUp();
        var semantics = new SemanticsTester(tester);

        var controller = new ScrollController(initialScrollOffset: 10.0);
        tester.AddTearDown(controller.Dispose);

        OverlayEntry entry = null!;
        tester.AddTearDown(() =>
        {
            entry.Remove();
            entry.Dispose();
        });

        Widget widget = new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    entry = new OverlayEntry(builder: context => new DefaultTextStyle(
                        style: new TextStyle(FontSize: 10.0),
                        child: new ListView(
                            controller: controller,
                            cacheExtent: 0.0,
                            addAutomaticKeepAlives: false,
                            addRepaintBoundaries: false,
                            addSemanticIndexes: false,
                            children:
                            [
                                new SizedBox(height: TestSemantics.FullScreen.Height),
                                new KeepAlive(
                                    keepAlive: true,
                                    child: new Semantics(
                                        container: true,
                                        explicitChildNodes: true,
                                        child: new OverlayPortal(
                                            controller: Controller1,
                                            overlayChildBuilder: context => new Positioned(
                                                left: 0.0,
                                                top: 0.0,
                                                child: new Text("B")),
                                            child: new Text("A")))),
                            ]))),
                ]));
        tester.PumpWidget(widget);
        Assert.NotEmpty(semantics.NodesWith(label: "A"));
        Assert.NotEmpty(semantics.NodesWith(label: "B"));

        controller.JumpTo(0.0);
        tester.Pump();

        Assert.Empty(semantics.NodesWith(label: "A"));
        Assert.NotEmpty(semantics.NodesWith(label: "B"));
        semantics.Dispose();

        RenderObject overlayRenderObject = tester.RenderObject<RenderObject>(Find.ByType<Overlay>());
        // Paints 'B' but not both 'A' and 'B'.
        PaintAssert.Paints(overlayRenderObject, PaintPattern.Paints.Paragraph());
        PaintAssert.DoesNotPaint(overlayRenderObject, PaintPattern.Paints.Paragraph().Paragraph());
    }

    [Fact(DisplayName = "overlay child can compute the paint transform of the regular child relative to the Overlay")]
    public void OverlayChildCanComputeThePaintTransformOfTheRegularChildRelativeToTheOverlay()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        StateSetter setState = null!;
        var padding = EdgeInsets.Only(left: 10.0);
        Matrix4 computedPaintTransform = null!;
        double zOffset = 123.0;

        OverlayEntry entry = null!;
        tester.AddTearDown(() =>
        {
            entry.Remove();
            entry.Dispose();
        });

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    entry = new OverlayEntry(builder: context => new StatefulBuilder(builder: (context, setter) =>
                    {
                        setState = setter;
                        return new Transform(
                            transform: Matrix4.TranslationValues(0.0, 0.0, zOffset),
                            child: new Padding(
                                insets: padding,
                                child: new OverlayPortal(
                                    controller: Controller1,
                                    overlayChildBuilder: context => new LayoutBuilder(builder: (context, constraints) =>
                                    {
                                        RenderBox placeholderRenderBox = tester.RenderObject<RenderBox>(
                                            Find.ByType<Placeholder>());
                                        RenderBox overlayRenderBox = tester.RenderObject<RenderBox>(
                                            Find.ByType<Overlay>());
                                        computedPaintTransform = placeholderRenderBox.GetTransformTo(overlayRenderBox);
                                        Assert.True(placeholderRenderBox.HasSize);
                                        return new SizedBox();
                                    }),
                                    child: new Placeholder())));
                    })),
                ])));

        // During the initial layout, the Padding wouldn't have computed its
        // child's offset if the overlay child was laid out via treewalk, since
        // RenderPadding.performLayout calls child.layout before computing the
        // child offset.
        Assert.Equal(Matrix4.TranslationValues(10.0, 0.0, 123.0), computedPaintTransform);

        setState(() =>
        {
            padding = EdgeInsets.Only(top: 20.0);
            zOffset = 321.0;
        });
        tester.Pump();
        Assert.Equal(Matrix4.TranslationValues(0.0, 20.0, 321.0), computedPaintTransform);
    }

    [Fact(DisplayName = "OverlayPortal does not crash at zero area")]
    public void OverlayPortalDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.View.PhysicalSize = Size.Zero;
        var controller = new OverlayPortalController();
        tester.AddTearDown(tester.View.Reset);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new OverlayPortal(
                controller: controller,
                overlayChildBuilder: _ => new Text("")))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<OverlayPortal>()));
        controller.Show();
    }

    [Fact(DisplayName = "OverlayPortal does not throw when reparenting and overlay child requests re-layout")]
    public void OverlayPortalDoesNotThrowWhenReparentingAndOverlayChildRequestsReLayout()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        StateSetter setState = null!;
        OverlayEntry entry = null!;
        tester.AddTearDown(() =>
        {
            entry.Remove();
            entry.Dispose();
        });

        var portal = new OverlayPortal(
            key: new LabeledGlobalKey<State>("OverlayPortal"),
            controller: DartMatchers.Also(
                new OverlayPortalController(),
                it =>
                {
                    it.Show();
                }),
            overlayChildBuilder: context => new MetaData(),
            child: new Placeholder());

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    entry = new OverlayEntry(builder: context => new LayoutBuilder(builder: (context,
                        constraints) => new StatefulBuilder(builder: (context, setter) =>
                    {
                        setState = setter;
                        // This subtree re-inflates whenever it rebuilds,
                        // because of the new GlobalKey.
                        return new KeyedSubtree(key: new LabeledGlobalKey<State>(null), child: portal);
                    }))),
                ])));

        // Overlay child calls markNeedsLayout.
        tester.RenderObject<RenderObject>(Find.ByType<MetaData>()).MarkNeedsLayout();
        // Triggers reparent.
        setState(() => { });

        tester.Pump();
        Assert.Null(tester.TakeException());
    }

    private sealed class ManyRelayoutBoundaries : StatelessWidget
    {
        public Widget Child { get; }

        public int Levels { get; }

        public ManyRelayoutBoundaries(int levels, Widget child)
        {
            Levels = levels;
            Child = child;
        }

        public override Widget Build(BuildContext context)
        {
            Widget result = Levels <= 1 ? Child : new ManyRelayoutBoundaries(levels: Levels - 1, child: Child);
            return SizedBox.Square(dimension: 50.0, child: result);
        }
    }

    private static void RebuildLayoutBuilderSubtree(RenderBox descendant, FrameworkDartTester tester)
    {
        Assert.True(descendant is not IRenderAbstractLayoutBuilder<BoxConstraints>);

        RenderObject? node = descendant.Parent;
        while (node != null)
        {
            if (node is not IRenderAbstractLayoutBuilder<BoxConstraints>)
            {
                node = node.Parent;
            }
            else
            {
                Element layoutBuilderElement = tester.Element(Find.ByElementPredicate(
                    element => element.Widget is LayoutBuilder && element.RenderObject == node));
                layoutBuilderElement.MarkNeedsBuild();
                return;
            }
        }
        Assert.True(false);
    }

    private static void VerifyOverlaysAreClean(FrameworkDartTester tester) => Assert.All(
        tester.RenderObjectList<RenderObject>(Find.ByType<Overlay>()),
        renderObject => Assert.True(!renderObject.DebugNeedsLayout || renderObject.DebugDoingThisLayout));

    private static void VerifyTreeIsClean(FrameworkDartTester tester)
    {
        RenderObject renderObject = tester.RenderView;
        bool hasDirtyNode = renderObject.DebugNeedsLayout;

        void Visitor(RenderObject renderObject)
        {
            Assert.False(renderObject.DebugNeedsLayout, $"{renderObject} is dirty");
            hasDirtyNode = hasDirtyNode || renderObject.DebugNeedsLayout;
            if (!hasDirtyNode)
            {
                renderObject.VisitChildren(Visitor);
            }
        }

        Visitor(renderObject);
    }

    private static void VerifyOverlayChildReadyForLayout(GlobalKey overlayWidgetKey)
    {
        RenderOverlayPortalSurrogate layoutSurrogate = Assert.IsType<RenderOverlayPortalSurrogate>(
            overlayWidgetKey.CurrentContext!.FindRenderObject());
        if (layoutSurrogate.DebugNeedsLayout)
        {
            Assert.True(layoutSurrogate.DebugDoingThisLayout);
        }
        Assert.True(!layoutSurrogate.DebugNeedsLayout || layoutSurrogate.DebugDoingThisLayout);
    }

    private static void AssertContainsAllInOrder(RenderObject[] expected, List<RenderObject> actual) =>
        Assert.Equal(expected, actual.Where(expected.Contains));

    private static List<RenderObject> AncestorRenderTheaters(RenderObject child)
    {
        List<RenderObject> results = [];
        RenderObject? node = child;
        while (node != null)
        {
            if (node is RenderOverlayTheater)
            {
                results.Add(node);
            }
            node = node.Parent;
        }
        return results;
    }

    private sealed class OverlayStatefulEntry : OverlayEntry
    {
        public OverlayStatefulEntry(
            StatefulWidgetBuilder builder) : base(builder: context => new StatefulBuilder(builder: builder))
        {
        }
    }

    private sealed class RenderLayoutCounter : RenderProxyBox
    {
        public int LayoutCount { get; set; } = 0;

        private bool _parentDoingLayout = false;

        public override void Layout(IConstraints constraints, bool parentUsesSize = false)
        {
            Assert.True(!_parentDoingLayout);
            _parentDoingLayout = true;
            LayoutCount += 1;
            base.Layout(constraints, parentUsesSize: parentUsesSize);
            _parentDoingLayout = false;
        }

        protected override void PerformLayout()
        {
            base.PerformLayout();
            if (!_parentDoingLayout)
            {
                LayoutCount += 1;
            }
        }
    }

    private static OverlayEntry BuildOverlayEntry(WidgetBuilder builder) => new OverlayEntry(builder: builder);

    private sealed class PaintOrder : SingleChildRenderObjectWidget
    {
        public static List<PaintOrder> Painted { get; set; } = [];

        public PaintOrder()
        {
        }

        public void OnPaint() => Painted.Add(this);

        public override RenderPaintRecorder CreateRenderObject(BuildContext context) => new RenderPaintRecorder() {
            OnPaint = OnPaint };

        public override void UpdateRenderObject(BuildContext context, RenderObject renderObject) =>
            ((RenderPaintRecorder)renderObject).OnPaint =
            OnPaint;
    }

    private sealed class RenderPaintRecorder : RenderProxyBox
    {
        public Action? OnPaint { get; set; }

        public override void Paint(PaintingContext context, Offset offset)
        {
            OnPaint?.Invoke();
            base.Paint(context, offset);
        }
    }

    private sealed class OverlaySwaps : StatefulWidget
    {
        public OverlayEntry Entry { get; }

        public OverlayEntry EntryAfterSwap { get; }

        public OverlaySwaps(OverlayEntry entry, OverlayEntry entryAfterSwap, Key? key = null) : base(key: key)
        {
            Entry = entry;
            EntryAfterSwap = entryAfterSwap;
        }

        public override State CreateState() => new OverlaySwapsState();
    }

    private sealed class OverlaySwapsState : State<OverlaySwaps>
    {
        public UniqueKey OverlayKey { get; set; } = null!;

        public OverlayEntry Entry { get; set; } = null!;

        public override void InitState()
        {
            base.InitState();
            OverlayKey = new UniqueKey();
            Entry = Widget.Entry;
        }

        public void Swaps()
        {
            SetState(() =>
            {
                OverlayKey = new UniqueKey();
                Entry = Widget.EntryAfterSwap;
            });
        }

        public override Widget Build(BuildContext context)
        {
            return new Overlay(key: OverlayKey, initialEntries: [Entry]);
        }
    }
}
