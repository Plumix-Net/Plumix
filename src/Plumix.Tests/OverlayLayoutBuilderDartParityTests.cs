using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/overlay_layout_builder_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class OverlayLayoutBuilderDartParityTests
{
    private readonly OverlayPortalController _controller1 = new OverlayPortalController(debugLabel: "controller1");

    private void SetUp() => _controller1.Show();

    [Fact(DisplayName = "Basic test")]
    public void BasicTest()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        StateSetter setState = null!;
        var transform = Matrix4.Identity();
        OverlayEntry overlayEntry = null!;
        tester.AddTearDown(() =>
        {
            overlayEntry.Remove();
            overlayEntry.Dispose();
        });

        Matrix4 paintTransform = null!;
        Size regularChildSize = default;
        Rect regularChildRectInTheater = default;
        Size theaterSize = default;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry = new OverlayEntry(builder: context => new Positioned(
                        left: 10.0,
                        top: 20.0,
                        child: new StatefulBuilder(builder: (context, setter) =>
                        {
                            setState = setter;
                            return new Transform(
                                transform: transform,
                                alignment: Alignment.TopLeft,
                                child: OverlayPortal.WithLayoutBuilder(
                                    controller: _controller1,
                                    overlayChildBuilder: (context, layoutInfo) =>
                                    {
                                        paintTransform = layoutInfo.ChildPaintTransform;
                                        regularChildSize = layoutInfo.ChildSize;
                                        regularChildRectInTheater = MatrixUtils.TransformRect(
                                            paintTransform,
                                            Offset.Zero & layoutInfo.ChildSize);
                                        theaterSize = layoutInfo.OverlaySize;
                                        return new SizedBox();
                                    },
                                    child: new SizedBox(width: 40.0, height: 50.0)));
                        }))),
                ])));
        // Does not schedule a new frame by itself.
        Assert.False(tester.Binding.HasScheduledFrame);
        Assert.Equal(Matrix4.TranslationValues(10.0, 20.0, 0.0), paintTransform);
        Assert.Equal(new Size(40.0, 50.0), regularChildSize);
        Assert.Equal(new Size(800.0, 600.0), theaterSize);
        Assert.Equal(new Offset(10.0, 20.0) & regularChildSize, regularChildRectInTheater);

        setState(() => transform = Matrix4.Diagonal3Values(2.0, 4.0, 1.0));
        Assert.True(tester.Binding.HasScheduledFrame);
        tester.Pump();

        Assert.Equal(Matrix4.TranslationValues(10.0, 20.0, 0.0).Multiplied(transform), paintTransform);
        Assert.Equal(new Size(40.0, 50.0), regularChildSize);
        Assert.Equal(new Size(800.0, 600.0), theaterSize);
        Assert.Equal(new Offset(10.0, 20.0) & new Size(80.0, 200.0), regularChildRectInTheater);
    }

    [Fact(DisplayName = "child changes size")]
    public void ChildChangesSize()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        StateSetter setState = null!;
        OverlayEntry overlayEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        Size regularChildSize = default;
        var childSize = new Size(40.0, 50.0);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry = new OverlayEntry(builder: context => new Positioned(
                        left: 10.0,
                        top: 20.0,
                        child: new StatefulBuilder(builder: (context, setter) =>
                        {
                            setState = setter;
                            return OverlayPortal.WithLayoutBuilder(
                                controller: _controller1,
                                overlayChildBuilder: (context, layoutInfo) =>
                                {
                                    regularChildSize = layoutInfo.ChildSize;
                                    return new SizedBox();
                                },
                                child: SizedBox.FromSize(size: childSize));
                        }))),
                ])));
        Assert.Equal(childSize, regularChildSize);

        setState(() => childSize = new Size(123.0, 321.0));

        tester.Pump();
        Assert.Equal(childSize, regularChildSize);
    }

    [Fact(DisplayName = "builder callback is called when OverlayPortal rebuilds")]
    public void BuilderCallbackIsCalledWhenOverlayPortalRebuilds()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        StateSetter setState = null!;
        var color = new Color(0x12345678);
        OverlayEntry overlayEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        Widget Builder(BuildContext context, OverlayChildLayoutInfo info) => new ColoredBox(color: color);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry =
                        new OverlayEntry(builder: context => new StatefulBuilder(builder: (context, setter) =>
                    {
                        setState = setter;
                        return OverlayPortal.WithLayoutBuilder(
                            controller: _controller1,
                            overlayChildBuilder: Builder,
                            child: new SizedBox());
                    })),
                ])));
        PaintAssert.Paints(Find.ByType<ColoredBox>(), PaintPattern.Paints.Rect(color: color));

        setState(() => color = new Color(0x87654321));
        tester.Pump();
        PaintAssert.Paints(Find.ByType<ColoredBox>(), PaintPattern.Paints.Rect(color: color));
    }

    [Fact(DisplayName = "Positioned works in the builder")]
    public void PositionedWorksInTheBuilder()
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

        var key = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry = new OverlayEntry(builder: context => OverlayPortal.WithLayoutBuilder(
                        controller: _controller1,
                        overlayChildBuilder: (_, _) => new Positioned(
                            left: 123.0,
                            top: 37.0,
                            width: 12.0,
                            height: 23.0,
                            child: new SizedBox(key: key)),
                        child: new SizedBox(width: 10.0, height: 20.0))),
                ])));

        Rect rect = tester.GetRect(Find.ByKey(key));
        Assert.Equal(Rect.FromLTWH(123.0, 37.0, 12.0, 23.0), rect);
    }

    [Fact(DisplayName = "Rebuilds when the layout info changes")]
    public void RebuildsWhenTheLayoutInfoChanges()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        StateSetter setState = null!;
        var transform = Matrix4.Identity();
        OverlayEntry overlayEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        Matrix4 paintTransform = null!;

        Widget BuildOverlayChild(BuildContext context, OverlayChildLayoutInfo layoutInfo)
        {
            paintTransform = layoutInfo.ChildPaintTransform;
            return new SizedBox();
        }

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry = new OverlayEntry(builder: context => new Positioned(
                        left: 10.0,
                        top: 20.0,
                        child: new StatefulBuilder(builder: (context, setter) =>
                        {
                            setState = setter;
                            return new Transform(
                                transform: transform,
                                child: OverlayPortal.WithLayoutBuilder(
                                    controller: _controller1,
                                    overlayChildBuilder: BuildOverlayChild,
                                    child: new SizedBox(width: 40.0, height: 50.0)));
                        }))),
                ])));

        Assert.Equal(Matrix4.TranslationValues(10.0, 20.0, 0.0), paintTransform);
        setState(() => transform = Matrix4.Diagonal3Values(2.0, 4.0, 1.0));
        tester.Pump();
        Assert.Equal(Matrix4.TranslationValues(10.0, 20.0, 0.0).Multiplied(transform), paintTransform);
    }

    [Fact(DisplayName = "Still works if child and overlay child are null")]
    public void StillWorksIfChildAndOverlayChildAreNull()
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

        Size regularChildSize = default;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    overlayEntry = new OverlayEntry(builder: context => new Positioned(
                        left: 10.0,
                        top: 20.0,
                        child: OverlayPortal.WithLayoutBuilder(
                            controller: _controller1,
                            overlayChildBuilder: (context, layoutInfo) =>
                            {
                                regularChildSize = layoutInfo.ChildSize;
                                return new NullLeaf();
                            },
                            child: null))),
                ])));
        Assert.Equal(Size.Zero, regularChildSize);
    }

    [DebugOnlyFact(DisplayName = "Screams if RenderFollower is spotted in path")]
    public void ScreamsIfRenderFollowerIsSpottedInPath()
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

        tester.PumpWidget(
            new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Overlay(
                    initialEntries:
                    [
                        overlayEntry = new OverlayEntry(builder: context => new CompositedTransformFollower(
                            link: new LayerLink(),
                            child: OverlayPortal.WithLayoutBuilder(
                                controller: _controller1,
                                overlayChildBuilder: (_, _) => new SizedBox(),
                                child: null))),
                    ])),
            phase: EnginePhase.Layout);

        FlutterError error = Assert.IsAssignableFrom<FlutterError>(tester.TakeException());
        Assert.Contains("RenderFollowerLayer", error.Message);
    }

    private sealed class NullLeaf : Widget
    {
        public NullLeaf()
        {
        }

        public override Element CreateElement() => new NullElement(this);
    }

    private sealed class NullElement : Element
    {
        public NullElement(Widget widget) : base(widget: widget)
        {
        }

        protected override void OnMount()
        {
            base.OnMount();
            Rebuild(force: true);
        }

        public override bool DebugDoingBuild => throw new NotImplementedException();
    }
}
