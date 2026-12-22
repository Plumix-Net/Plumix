using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Material;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using MaterialMagnifier = Plumix.Material.Magnifier;

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class MagnifierTests : IDisposable
{
    public MagnifierTests()
    {
        SchedulerBinding.ResetForTests();
    }

    public void Dispose()
    {
        SchedulerBinding.ResetForTests();
    }

    [Fact]
    public void RawMagnifier_UsesFlutterDefaultsAndValidatesContracts()
    {
        var widget = new RawMagnifier(size: new Size(80, 40));

        Assert.Equal(Clip.None, widget.ClipBehavior);
        Assert.Equal(default, widget.FocalPointOffset);
        Assert.Equal(1, widget.MagnificationScale);
        Assert.Equal(1, widget.Decoration.Opacity);
        Assert.Null(widget.Decoration.Shadows);
        Assert.Equal(0, ShapeBorderGeometry.ResolveRadius(widget.Decoration.Shape).TopLeft.X);
        Assert.Throws<ArgumentOutOfRangeException>(() => new RawMagnifier(new Size(-1, 10)));
        Assert.Throws<ArgumentOutOfRangeException>(() => new RawMagnifier(new Size(10, 10), magnificationScale: 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new MagnifierDecoration(opacity: 1.1));
    }

    [Fact]
    public void RawMagnifier_WiresLayoutPaintPropertiesAndCompositedLensLayer()
    {
        var decoration = new MagnifierDecoration(
            opacity: 0.75,
            shape: new RoundedRectangleBorder(
                new BorderSide(Colors.Blue, 2), Plumix.Rendering.BorderRadius.Circular(9)),
            shadows: [new Plumix.Rendering.BoxShadow(color: Colors.Black, blurRadius: 2)]);
        using var harness = new WidgetRenderHarness(new Align(
            alignment: Alignment.TopLeft,
            child: new RawMagnifier(
                size: new Size(80, 40),
                focalPointOffset: new Offset(3, 12),
                magnificationScale: 1.5,
                decoration: decoration,
                clipBehavior: Clip.HardEdge,
                child: new ColoredBox(Colors.Gray))));

        harness.Pump(new Size(240, 160));

        var render = FindDescendant<RenderMagnifier>(harness.RenderView);
        Assert.NotNull(render);
        Assert.Equal(new Size(80, 40), render!.Size);
        Assert.Equal(new Offset(3, 12), render.FocalPointOffset);
        Assert.Equal(1.5, render.MagnificationScale);
        Assert.Equal(decoration, render.Decoration);
        Assert.Equal(Clip.HardEdge, render.ClipBehavior);

        var layer = FindLayer<MagnifierLayer>(harness.Pipeline.RootLayer);
        Assert.NotNull(layer);
        Assert.Equal(new Size(80, 40), layer!.LensRect.Size);
        Assert.Equal(new Offset(3, 12), layer.FocalPointOffset);

    }

    [Fact]
    public void RawMagnifier_WithBackdropFilters_ComposesAsFlutterDoes()
    {
        IRenderBackend previous = RenderBackend.Current;
        RenderBackend.Current = new BackdropFilteringBackend(previous);
        try
        {
            using var harness = new WidgetRenderHarness(new Align(
                alignment: Alignment.TopLeft,
                child: new Padding(
                    EdgeInsets.FromLTRB(20, 10, 0, 0),
                    child: new RawMagnifier(
                        size: new Size(80, 40),
                        focalPointOffset: new Offset(3, 12),
                        magnificationScale: 1.5,
                        decoration: new MagnifierDecoration(
                            shadows: [new Plumix.Rendering.BoxShadow(color: Colors.Black, blurRadius: 2)])))));

            harness.Pump(new Size(240, 160));

            // _RenderMagnification: the backdrop scaled by 1.5 about the lens center, shifted by the focal point.
            // The center is (40, 20) in the Opacity layer's space, which the padding offsets; the lens layer of the
            // Avalonia path is not used.
            Assert.Null(FindDescendant<RenderMagnifier>(harness.RenderView));
            Assert.Null(FindLayer<MagnifierLayer>(harness.Pipeline.RootLayer));
            var backdrop = FindLayer<BackdropFilterLayer>(harness.Pipeline.RootLayer);
            var matrix = Assert.IsType<ImageFilter.Matrix>(backdrop!.ImageFilter);
            Assert.Equal(FilterQuality.High, matrix.FilterQuality);
            IReadOnlyList<double> storage = matrix.Values;
            Assert.Equal(1.5, storage[0], 9);
            Assert.Equal(1.5, storage[5], 9);
            Assert.Equal((1.5 * (-3 - 40)) + 40, storage[12], 9);
            Assert.Equal((1.5 * (-12 - 20)) + 20, storage[13], 9);
        }
        finally
        {
            RenderBackend.Current = previous;
        }
    }

    [Fact]
    public void MagnifierController_ShiftWithinBoundsUsesShortestTranslationAndGuardsSize()
    {
        var bounds = Rect.FromLTWH(10, 20, 100, 80);

        Assert.Equal(
            Rect.FromLTWH(10, 20, 30, 20),
            MagnifierController.ShiftWithinBounds(Rect.FromLTWH(0, 5, 30, 20), bounds));
        Assert.Equal(
            Rect.FromLTWH(80, 80, 30, 20),
            MagnifierController.ShiftWithinBounds(Rect.FromLTWH(95, 95, 30, 20), bounds));
        Assert.Equal(
            Rect.FromLTWH(30, 40, 30, 20),
            MagnifierController.ShiftWithinBounds(Rect.FromLTWH(30, 40, 30, 20), bounds));
        Assert.Throws<ArgumentException>(() =>
            MagnifierController.ShiftWithinBounds(Rect.FromLTWH(0, 0, 101, 20), bounds));
    }

    [Fact]
    public async Task MagnifierController_InsertsBelowAnchorInRootOverlay()
    {
        var anchorEntry = new OverlayEntry(_ => new ContextProbe());
        using var harness = new WidgetRenderHarness(new Overlay(initialEntries: [anchorEntry]));
        harness.Pump(new Size(240, 160));
        var probeState = harness.FindState<ContextProbeState>();
        OverlayState overlay = harness.FindState<OverlayState>();
        var controller = new MagnifierController();

        await controller.Show(
            probeState.Context,
            _ => new SizedBox(width: 20, height: 10),
            below: anchorEntry);
        harness.Pump(new Size(240, 160));

        Assert.Equal(2, overlay.Entries.Count);
        Assert.Same(controller.OverlayEntry, overlay.Entries[0]);
        Assert.Same(anchorEntry, overlay.Entries[1]);
        OverlayEntry firstEntry = overlay.Entries[0];
        probeState = harness.FindState<ContextProbeState>();

        await controller.Show(
            probeState.Context,
            _ => new SizedBox(width: 30, height: 15),
            below: anchorEntry);

        Assert.Equal(2, overlay.Entries.Count);
        Assert.NotSame(firstEntry, controller.OverlayEntry);
        Assert.Same(controller.OverlayEntry, overlay.Entries[0]);

        controller.RemoveFromOverlay();
        Assert.Null(controller.OverlayEntry);
        Assert.Single(overlay.Entries);
    }

    [Fact]
    public async Task MagnifierController_ShownTracksForwardAndReverseAnimationStatus()
    {
        var rootEntry = new OverlayEntry(_ => new ContextProbe());
        using var harness = new WidgetRenderHarness(new Overlay(initialEntries: [rootEntry]));
        harness.Pump(new Size(240, 160));
        var probeState = harness.FindState<ContextProbeState>();
        using var animation = new AnimationController(duration: TimeSpan.FromMilliseconds(100));
        var controller = new MagnifierController(animation);
        double now = AnimationPump.CurrentSeconds;

        Task show = controller.Show(probeState.Context, _ => new SizedBox(width: 20, height: 10));
        Assert.Equal(AnimationStatus.Forward, animation.Status);
        Assert.True(controller.Shown);
        SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(now));
        SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(now + 0.2));
        await show;

        Assert.Equal(AnimationStatus.Completed, animation.Status);
        Assert.True(controller.Shown);

        Task hide = controller.Hide();
        Assert.Equal(AnimationStatus.Reverse, animation.Status);
        Assert.False(controller.Shown);
        SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(now + 0.2));
        SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(now + 0.4));
        await hide;

        Assert.Equal(AnimationStatus.Dismissed, animation.Status);
        Assert.False(controller.Shown);
        Assert.Null(controller.OverlayEntry);
    }

    [Fact]
    public async Task MagnifierController_ShowsAndRemovesRootOverlayEntry()
    {
        var probe = new ContextProbe();
        using var harness = new WidgetRenderHarness(new Overlay(initialEntries:
        [
            new OverlayEntry(_ => new Navigator(new BuilderPageRoute(_ => probe))),
        ]));
        harness.Pump(new Size(240, 160));
        var probeState = harness.FindState<ContextProbeState>();
        var controller = new MagnifierController();

        await controller.Show(
            probeState.Context,
            _ => new Positioned(
                left: 20,
                top: 20,
                child: new RawMagnifier(size: new Size(60, 30))));
        harness.Pump(new Size(240, 160));

        Assert.True(controller.Shown);
        Assert.NotNull(controller.OverlayEntry);
        Assert.NotNull(FindDescendant<RenderMagnifier>(harness.RenderView));

        await controller.Hide();
        harness.Pump(new Size(240, 160));

        Assert.False(controller.Shown);
        Assert.Null(controller.OverlayEntry);
        Assert.Null(FindDescendant<RenderMagnifier>(harness.RenderView));
    }

    [Fact]
    public void MaterialMagnifier_BuildsRawMagnifierWithAndroid12Defaults()
    {
        using var harness = new WidgetRenderHarness(new MaterialMagnifier());
        harness.Pump(new Size(200, 120));

        var render = FindDescendant<RenderMagnifier>(harness.RenderView);
        Assert.NotNull(render);
        Assert.Equal(MaterialMagnifier.DefaultMagnifierSize, render!.Size);
        Assert.Equal(1.25, render.MagnificationScale);
        Assert.Equal(
            new Offset(
                0,
                MaterialMagnifier.StandardVerticalFocalPointShift
                + (MaterialMagnifier.DefaultMagnifierSize.Height / 2.0)),
            render.FocalPointOffset);
        Assert.Equal(40, ShapeBorderGeometry.ResolveRadius(render.Decoration.Shape).TopLeft.X);
        Assert.Equal(Clip.HardEdge, render.ClipBehavior);
        Assert.Equal(1, render.Decoration.Shadows!.Count);
    }

    [Fact]
    public void TextMagnifier_ClampsLineScreenAndFieldFocalGeometry()
    {
        var info = new ValueNotifier<MagnifierInfo>(new MagnifierInfo(
            GlobalGesturePosition: new Offset(8, 12),
            CaretRect: Rect.FromLTWH(8, 10, 2, 20),
            FieldBounds: Rect.FromLTWH(20, 5, 140, 80),
            CurrentLineBoundaries: Rect.FromLTWH(20, 10, 120, 20)));
        using var harness = new WidgetRenderHarness(
            new MediaQuery(
                new MediaQueryData(Size: new Size(200, 120)),
                new Stack(children: [new TextMagnifier(info)])));

        harness.Pump(new Size(200, 120));
        var state = harness.FindState<TextMagnifier.TextMagnifierState>();

        Assert.Equal(0, state.MagnifierPosition!.Value.Dx, 3);
        Assert.Equal(0, state.MagnifierPosition.Value.Dy, 3);
        Assert.True(state.ExtraFocalPointOffset.Dx > 0);
        Assert.False(state.PositionShouldBeAnimated);

        info.Value = info.Value with
        {
            GlobalGesturePosition = new Offset(100, 60),
            CaretRect = Rect.FromLTWH(100, 58, 2, 20),
            CurrentLineBoundaries = Rect.FromLTWH(20, 58, 120, 20),
        };
        harness.Pump(new Size(200, 120));

        Assert.True(state.MagnifierPosition.Value.Dy > 0);
        Assert.True(state.PositionShouldBeAnimated);
    }

    [Fact]
    public void AdaptiveConfigurationRoutesAndroidIOSAndDesktopLikeFlutter()
    {
        var info = new ValueNotifier<MagnifierInfo>(MagnifierInfo.Empty);
        var controller = new MagnifierController();

        Assert.IsType<TextMagnifier>(BuildAdaptive(TargetPlatform.Android, controller, info));
        Assert.IsType<CupertinoTextMagnifier>(BuildAdaptive(TargetPlatform.IOS, controller, info));
        Assert.Null(BuildAdaptive(TargetPlatform.Windows, controller, info));
        Assert.True(TextMagnifier.AdaptiveMagnifierConfiguration.ShouldDisplayHandlesInMagnifier
                    == OperatingSystem.IsIOS());
    }

    [Fact]
    public void CupertinoMagnifier_UsesSourceGeometryAndAnimationValues()
    {
        var animation = new AnimationController(duration: TimeSpan.FromMilliseconds(150));
        animation.SetValue(0.5);
        using var harness = new WidgetRenderHarness(new CupertinoMagnifier(
            inOutAnimation: animation,
            additionalFocalPointOffset: new Offset(2, 3)));

        harness.Pump(new Size(200, 120));

        var render = FindDescendant<RenderMagnifier>(harness.RenderView);
        Assert.NotNull(render);
        Assert.Equal(CupertinoMagnifier.DefaultSize, render!.Size);
        Assert.Equal(0.5, render.Decoration.Opacity);
        Assert.Equal(2, render.Decoration.Shape is OutlinedBorder shapeOutlined ? shapeOutlined.Side.Width : 0.0);
        Assert.Equal(1, render.MagnificationScale);
        Assert.Equal(2, render.FocalPointOffset.Dx);

        // The focal point cancels the in / out translation: `kMagnifierAboveFocalPoint * (1 - value)`.
        Assert.Equal(
            (CupertinoMagnifier.DefaultSize.Height / 2.0)
            - CupertinoMagnifier.MagnifierAboveFocalPoint
            + (CupertinoMagnifier.MagnifierAboveFocalPoint * 0.5)
            + 3,
            render.FocalPointOffset.Dy,
            3);
        animation.Dispose();
    }

    private static Widget? BuildAdaptive(
        TargetPlatform platform,
        MagnifierController controller,
        ValueNotifier<MagnifierInfo> info)
    {
        Widget? result = null;
        using var harness = new WidgetRenderHarness(new Theme(
            ThemeData.Light with { Platform = platform },
            new Builder(context =>
            {
                result = TextMagnifier.AdaptiveMagnifierConfiguration.MagnifierBuilder(
                    context,
                    controller,
                    info);
                return new SizedBox();
            })));
        harness.Pump(new Size(100, 100));
        return result;
    }

    private static T? FindDescendant<T>(RenderObject? root) where T : RenderObject
    {
        if (root is T target)
        {
            return target;
        }

        T? result = null;
        root?.VisitChildren(child => result ??= FindDescendant<T>(child));
        return result;
    }

    private static T? FindLayer<T>(Layer layer) where T : Layer
    {
        if (layer is T target)
        {
            return target;
        }

        if (layer is not ContainerLayer container)
        {
            return null;
        }

        foreach (Layer child in container.Children)
        {
            T? result = FindLayer<T>(child);
            if (result != null)
            {
                return result;
            }
        }

        return null;
    }

    private sealed class BackdropFilteringBackend(IRenderBackend inner) : IRenderBackend
    {
        public RasterImage RasterizeScene(ContainerFlowLayer root, int width, int height) =>
            inner.RasterizeScene(root, width, height);

        public void CompileFragmentProgram(RuntimeFragmentProgram program) => inner.CompileFragmentProgram(program);

        public bool SupportsBackdropFilters => true;
    }

    private sealed class WidgetRenderHarness : IDisposable
    {
        private readonly BuildOwner _owner = TestBuildOwner.Create();
        private readonly HarnessRootElement _rootElement;

        public WidgetRenderHarness(Widget rootWidget)
        {
            RenderView = new RenderView(new FlutterView(new Size(800, 600)));
            Pipeline = new PipelineOwner(RenderView);
            Pipeline.Attach(RenderView);
            _rootElement = new HarnessRootElement(RenderView, rootWidget);
            _rootElement.Attach(_owner);
            _owner.BuildScope(_rootElement, () => _rootElement.Mount(parent: null, newSlot: null));
            _owner.PumpFrame();
        }

        public RenderView RenderView { get; }

        public PipelineOwner Pipeline { get; }

        public void Pump(Size size)
        {
            _owner.PumpFrame(Pipeline, size);
        }

        public T FindState<T>() where T : State
        {
            return FindState<T>(_rootElement)
                   ?? throw new InvalidOperationException($"State {typeof(T).Name} was not found.");
        }

        public void Dispose() => _rootElement.UnmountRoot();

        private static T? FindState<T>(Element element) where T : State
        {
            if (element is StatefulElement stateful && stateful.State is T state)
            {
                return state;
            }

            T? result = null;
            element.VisitChildren(child => result ??= FindState<T>(child));
            return result;
        }

        private sealed class HarnessRootElement : Element, IRenderObjectHost
        {
            private readonly RenderView _renderView;
            private Element? _child;

            public HarnessRootElement(RenderView renderView, Widget widget) : base(widget)
            {
                _renderView = renderView;
            }

            public override RenderObject? RenderObject => _child?.RenderObject;
            public override Element? RenderObjectAttachingChild => _child;
            protected override void OnMount() { base.OnMount(); Rebuild(); }
            protected override void PerformRebuild()
            {
                base.PerformRebuild();
                _child = UpdateChild(_child, new Directionality(Plumix.UI.TextDirection.Ltr, Widget), Slot);
            }
            public override void Update(Widget newWidget)
            {
                base.Update(newWidget);
                Owner!.BuildScope(this, () => Rebuild(force: true));
            }
            public override void ForgetChild(Element child) { if (ReferenceEquals(_child, child)) _child = null; }
            public override void VisitChildren(Action<Element> visitor) { if (_child is not null) visitor(_child); }
            public void InsertRenderObjectChild(RenderObject child, object? slot)
            {
                _renderView.Child = (RenderBox)child;
            }
            public void MoveRenderObjectChild(RenderObject child, object? oldSlot, object? newSlot) { }
            public void RemoveRenderObjectChild(RenderObject child, object? slot)
            {
                if (ReferenceEquals(_renderView.Child, child)) _renderView.Child = null;
            }
        }
    }

    private sealed class ContextProbe : StatefulWidget
    {
        public override State CreateState() => new ContextProbeState();
    }

    private sealed class ContextProbeState : State
    {
        public override Widget Build(BuildContext context) => new SizedBox();
    }
}
