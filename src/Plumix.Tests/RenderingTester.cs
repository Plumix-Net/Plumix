using System.Runtime.ExceptionServices;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/rendering/rendering_tester.dart (Flutter 3.47.0)

namespace Plumix.Tests;

/// <summary>
/// rendering_tester.dart's binding: one 800x600 render view (3x) whose pipeline runs up to a given
/// <see cref="EnginePhase"/>, without the widgets layer.
/// </summary>
/// <remarks>
/// The bindings are process-wide singletons here, so this is not one of them: it adds its own pipeline owner
/// and render view to <see cref="RendererBinding"/> for the length of one test, and
/// <see cref="UpstreamDartTestBase"/> removes them again.
/// </remarks>
internal sealed class TestRenderingFlutterBinding
{
    private static TestRenderingFlutterBinding? s_instance;
    private static int s_nextViewId = 90000;

    private readonly FlutterExceptionHandler? _previousOnError = FlutterError.OnError;
    private readonly bool _previousDisableShadows = RenderingDebug.DisableShadows;
    private readonly List<FlutterErrorDetails> _errors = [];

    private TestRenderingFlutterBinding(Action? onErrors)
    {
        OnErrors = onErrors;
        GestureBinding.Instance.ResetForTests();
        SchedulerBinding.Instance.ResetInternalState();
        FlutterError.OnError = Rethrow;
        View = new FlutterView(new Size(2400, 1800), 3.0, Interlocked.Increment(ref s_nextViewId));
        PlatformDispatcher.Instance.EngineDevicePixelRatioOverride = 3.0;
        PlatformDispatcher.Instance.SetImplicitView(View, new MediaQueryData());
        RenderView = new RenderView(View);
        PipelineOwner = new PipelineOwner(
            onSemanticsOwnerCreated: () => RenderView.ScheduleInitialSemantics(),
            onSemanticsUpdate: update => RenderView.UpdateSemantics(update),
            onSemanticsOwnerDisposed: () => RenderView.ClearSemantics())
        {
            RootNode = RenderView,
        };
        RendererBinding binding = RendererBinding.Instance;
        binding.RootPipelineOwner.AdoptChild(PipelineOwner);
        binding.AddRenderView(RenderView);
        RenderView.PrepareInitialFrame();
        binding.EnsurePersistentFrameCallback();
        binding.DrawFrameOverrideForTests = DrawFrame;
    }

    public static TestRenderingFlutterBinding Instance => EnsureInitialized();

    public FlutterView View { get; }

    public RenderView RenderView { get; }

    public PipelineOwner PipelineOwner { get; }

    /// <summary>
    /// Called to process errors during a rendering phase: when null, an error fails the frame; otherwise it
    /// must take every error.
    /// </summary>
    public Action? OnErrors { get; set; }

    public EnginePhase Phase { get; set; } = EnginePhase.Composite;

    public static TestRenderingFlutterBinding EnsureInitialized(Action? onErrors = null) =>
        s_instance ??= new TestRenderingFlutterBinding(onErrors);

    /// <summary>Ends the test that created the binding, if any.</summary>
    internal static void Reset()
    {
        if (s_instance is not { } instance)
        {
            return;
        }

        s_instance = null;
        FlutterError.OnError = instance._previousOnError;
        RenderingDebug.DisableShadows = instance._previousDisableShadows;
        RendererBinding binding = RendererBinding.Instance;
        binding.DrawFrameOverrideForTests = null;
        binding.RemoveRenderView(instance.RenderView);
        instance.RenderView.Child = null;
        instance.PipelineOwner.RootNode = null;
        binding.RootPipelineOwner.DropChild(instance.PipelineOwner);
        instance.PipelineOwner.Dispose();
        instance.RenderView.Dispose();
        PlatformDispatcher.Instance.ClearImplicitViewForTests();
        PlatformDispatcher.Instance.EngineDevicePixelRatioOverride = null;
        GestureBinding.Instance.ResetForTests();
        SchedulerBinding.Instance.ResetInternalState();
    }

    public SemanticsHandle EnsureSemantics() => SemanticsBinding.Instance.EnsureSemantics();

    /// <summary>Returns and removes the oldest error of the last frame, or null.</summary>
    public FlutterErrorDetails? TakeFlutterErrorDetails()
    {
        if (_errors.Count == 0)
        {
            return null;
        }

        FlutterErrorDetails details = _errors[0];
        _errors.RemoveAt(0);
        return details;
    }

    /// <summary>Returns and removes the errors one by one, as they are asked for.</summary>
    public IEnumerable<FlutterErrorDetails> TakeAllFlutterErrorDetails()
    {
        while (TakeFlutterErrorDetails() is { } details)
        {
            yield return details;
        }
    }

    /// <summary>Returns and removes the exceptions one by one, as they are asked for.</summary>
    public IEnumerable<object> TakeAllFlutterExceptions() =>
        TakeAllFlutterErrorDetails().Select(details => (object)details.Exception);

    public void PumpCompleteFrame() => Collect(() =>
    {
        SchedulerBinding.Instance.HandleBeginFrame(null);
        SchedulerBinding.Instance.HandleDrawFrame();
    });

    public void DrawFrame()
    {
        Assert.True(
            Phase != EnginePhase.Build,
            "rendering_tester does not support testing the build phase; use flutter_test instead");
        Collect(() =>
        {
            PipelineOwner owner = PipelineOwner;
            owner.FlushLayout();
            if (Phase == EnginePhase.Layout)
            {
                return;
            }

            owner.FlushCompositingBits();
            if (Phase == EnginePhase.CompositingBits)
            {
                return;
            }

            owner.FlushPaint();
            if (Phase == EnginePhase.Paint)
            {
                return;
            }

            foreach (RenderView renderView in RendererBinding.Instance.RenderViews.ToList())
            {
                renderView.CompositeFrame();
            }

            if (Phase == EnginePhase.Composite)
            {
                return;
            }

            owner.FlushSemantics();
        });
    }

    private static void Rethrow(FlutterErrorDetails details)
    {
        if (details.Exception is Exception exception)
        {
            ExceptionDispatchInfo.Throw(exception);
        }

        Assert.Fail($"{details.Exception}");
    }

    private void Collect(Action frame)
    {
        FlutterExceptionHandler? previous = FlutterError.OnError;
        FlutterError.OnError = _errors.Add;
        try
        {
            frame();
        }
        finally
        {
            FlutterError.OnError = previous;
        }

        if (_errors.Count == 0)
        {
            return;
        }

        string errors = string.Join("\n---\n", _errors.Select(details => $"{details.Exception}"));
        if (OnErrors is null)
        {
            Assert.Fail($"Caught error while rendering frame:\n{errors}");
        }

        OnErrors();
        Assert.True(
            _errors.Count == 0,
            "There are more errors than the test inspected using "
            + $"TestRenderingFlutterBinding.TakeFlutterErrorDetails:\n{errors}");
    }
}

internal static partial class DartTestKit
{
    internal static RenderConstrainedBox Box200x200 =>
        new(additionalConstraints: BoxConstraints.TightFor(height: 200.0, width: 200.0));

    /// <summary>
    /// Places the box in the render tree at the given constraints and alignment, and runs the pipeline up to
    /// <paramref name="phase"/>.
    /// </summary>
    internal static void Layout(
        RenderBox box,
        BoxConstraints? constraints = null,
        Alignment? alignment = null,
        EnginePhase phase = EnginePhase.Layout,
        Action? onErrors = null)
    {
        Assert.Null(box.Parent); // We stick the box in another, so you can't reuse it easily, sorry.

        RenderView renderView = TestRenderingFlutterBinding.Instance.RenderView;
        renderView.Child = null;
        if (constraints is { } additionalConstraints)
        {
            box = new RenderPositionedBox(
                alignment: alignment ?? Alignment.Center,
                child: new RenderConstrainedBox(additionalConstraints: additionalConstraints, child: box));
        }

        renderView.Child = box;
        PumpFrame(phase: phase, onErrors: onErrors);
    }

    /// <summary>Pumps a single frame, up to <paramref name="phase"/>.</summary>
    internal static void PumpFrame(EnginePhase phase = EnginePhase.Layout, Action? onErrors = null)
    {
        TestRenderingFlutterBinding binding = TestRenderingFlutterBinding.Instance;
        Assert.NotNull(binding.RenderView.Child); // call Layout() first!
        if (onErrors is not null)
        {
            binding.OnErrors = onErrors;
        }

        binding.Phase = phase;
        binding.DrawFrame();
    }

    /// <summary>Absorbs errors that have "overflowed" in their error details.</summary>
    internal static void AbsorbOverflowedErrors()
    {
        List<FlutterErrorDetails> filtered = TestRenderingFlutterBinding.Instance.TakeAllFlutterErrorDetails()
            .Where(details => !details.ToString().Contains("overflowed", StringComparison.Ordinal))
            .ToList();
        filtered.ForEach(details => FlutterError.ReportError(details));
    }

    /// <summary>Reports any errors.</summary>
    internal static void ExpectNoFlutterErrors() =>
        TestRenderingFlutterBinding.Instance.TakeAllFlutterErrorDetails().ToList()
            .ForEach(details => FlutterError.ReportError(details));

    internal sealed class TestCallbackPainter(Action onPaint) : CustomPainter
    {
        public Action OnPaint { get; } = onPaint;

        public override void Paint(Canvas canvas, Size size) => OnPaint();

        public override bool ShouldRepaint(CustomPainter oldDelegate) => true;
    }

    internal class RenderSizedBox(Size size) : RenderBox
    {
        protected override bool SizedByParent => true;

        protected override double ComputeMinIntrinsicWidth(double height) => size.Width;

        protected override double ComputeMaxIntrinsicWidth(double height) => size.Width;

        protected override double ComputeMinIntrinsicHeight(double width) => size.Height;

        protected override double ComputeMaxIntrinsicHeight(double width) => size.Height;

        protected override void PerformResize() => Size = Constraints.Constrain(size);

        protected override void PerformLayout()
        {
        }

        protected override bool HitTestSelf(Offset position) => true;
    }

    internal sealed class TestPushLayerPaintingContext() : PaintingContext(new ContainerLayer(), Rect.Zero)
    {
        public List<ContainerLayer> PushedLayers { get; } = [];

        public override void PushLayer(
            ContainerLayer childLayer,
            PaintingContextCallback painter,
            Offset offset,
            Rect? childPaintBounds = null)
        {
            PushedLayers.Add(childLayer);
            base.PushLayer(childLayer, painter, offset, childPaintBounds);
        }
    }
}
