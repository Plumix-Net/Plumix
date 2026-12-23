using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using static Plumix.Tests.UpstreamDartTestBase;

namespace Plumix.Tests;

// C#-only test infrastructure: material_ui/test/tabs_utils.dart (material_ui 1.11.1), the helpers of
// tabs_test.dart and tab_bar_theme_test.dart.

internal static class TabsTestUtils
{
    // This returns render paragraph of the Tab label text.
    internal static RenderParagraph GetTabText(FrameworkDartTester tester, string text) => tester
        .RenderObject<RenderParagraph>(Find.Descendant(
        of: Find.ByWidgetPredicate(widget => widget.GetType().Name == "TabStyle"),
        matching: Find.Text(text)));

    // This creates and returns a TabController.
    internal static TabController CreateTabController(
        int length,
        ITickerProvider vsync,
        int initialIndex = 0,
        TimeSpan? animationDuration = null)
    {
        var result = new TabController(
            length: length,
            vsync: vsync,
            initialIndex: initialIndex,
            animationDuration: animationDuration);
        AddTearDown(result.Dispose);
        return result;
    }

    // Ease out sine (decelerating).
    internal static double DecelerateInterpolation(double fraction) => Math.Sin((fraction * Math.PI) / 2.0);

    // Ease in sine (accelerating).
    internal static double AccelerateInterpolation(double fraction) => 1.0 - Math.Cos((fraction * Math.PI) / 2.0);

    // dart:ui's lerpDouble.
    private static double LerpDouble(double a, double b, double t) => (a * (1.0 - t)) + (b * t);

    // Returns Tab indicator RRect with elastic animation.
    internal static RRect TabIndicatorRRectElasticAnimation(
        RenderBox tabBarBox,
        Rect currentRect,
        Rect fromRect,
        Rect toRect,
        double progress)
    {
        const double indicatorWeight = 3.0;
        double leftFraction = AccelerateInterpolation(progress);
        double rightFraction = DecelerateInterpolation(progress);

        return RRect.FromLTRBAndCorners(
            LerpDouble(fromRect.Left, toRect.Left, leftFraction),
            tabBarBox.Size.Height - indicatorWeight,
            LerpDouble(fromRect.Right, toRect.Right, rightFraction),
            tabBarBox.Size.Height,
            topLeft: Radius.Circular(indicatorWeight),
            topRight: Radius.Circular(indicatorWeight));
    }

    // This widget is used to test widget state in the tabs_test.dart file.
    internal sealed class TabStateMarker : StatefulWidget
    {
        public TabStateMarker(Key? key = null, Widget? child = null) : base(key: key)
        {
            Child = child;
        }

        public Widget? Child { get; }

        public override State CreateState() => new TabStateMarkerState();
    }

    internal sealed class TabStateMarkerState : State<TabStateMarker>
    {
        public string? Marker { get; set; }

        public override Widget Build(BuildContext context) => Widget.Child ?? new Container();
    }

    // This widget creates a TabController and passes it to the builder.
    internal sealed class TabControllerFrame : StatefulWidget
    {
        public TabControllerFrame(
            int length,
            Func<BuildContext, TabController, Widget> builder,
            Key? key = null,
            int initialIndex = 0) : base(key: key)
        {
            Length = length;
            Builder = builder;
            InitialIndex = initialIndex;
        }

        public int Length { get; }

        public int InitialIndex { get; }

        public Func<BuildContext, TabController, Widget> Builder { get; }

        public override State CreateState() => new TabControllerFrameState();
    }

    internal sealed class TabControllerFrameState : State<TabControllerFrame>
    {
        private TabController _controller = null!;

        public override void InitState()
        {
            base.InitState();
            _controller = new TabController(vsync: this, length: Widget.Length, initialIndex: Widget.InitialIndex);
        }

        public override void Dispose()
        {
            _controller.Dispose();
            base.Dispose();
        }

        public override Widget Build(BuildContext context) => Widget.Builder(context, _controller);
    }

    // Test utility class to test tab indicator drawing.
    internal sealed class TabIndicatorRecordingCanvas(Color indicatorColor)
    {
        // Assuming that the indicatorWeight is 2.0, the default.
        private const double IndicatorWeight = 2.0;

        private readonly Canvas _canvas = new(new PictureRecorder());

        public Rect IndicatorRect
        {
            get
            {
                CanvasCall line = _canvas.DebugCalls.Last(
                    call => call.Method == "drawLine" && call.Color == indicatorColor);
                return Rect.FromPoints(line.Offset!.Value, line.EndOffset!.Value).Inflate(IndicatorWeight / 2.0);
            }
        }

        public static implicit operator Canvas(TabIndicatorRecordingCanvas canvas) => canvas._canvas;
    }

    // This creates a Fake implementation of ScrollMetrics.
    internal sealed class TabMockScrollMetrics : IScrollMetrics
    {
        public double MinScrollExtent => throw new NotSupportedException();

        public double MaxScrollExtent => throw new NotSupportedException();

        public bool HasContentDimensions => throw new NotSupportedException();

        public double Pixels => throw new NotSupportedException();

        public bool HasPixels => throw new NotSupportedException();

        public double ViewportDimension => throw new NotSupportedException();

        public bool HasViewportDimension => throw new NotSupportedException();

        public AxisDirection AxisDirection => throw new NotSupportedException();

        public double DevicePixelRatio => throw new NotSupportedException();
    }

    internal sealed class TabBarTestScrollPhysics : ScrollPhysics
    {
        public TabBarTestScrollPhysics(ScrollPhysics? parent = null) : base(parent: parent)
        {
        }

        public override ScrollPhysics ApplyTo(ScrollPhysics? ancestor) =>
            new TabBarTestScrollPhysics(parent: BuildParent(ancestor));

        public override double ApplyPhysicsToUserOffset(IScrollMetrics position, double offset) =>
            offset == 10 ? 20 : offset;

        internal static readonly SpringDescription DefaultSpring =
            SpringDescription.WithDampingRatio(mass: 0.5, stiffness: 500.0, ratio: 1.1);

        public override SpringDescription Spring => DefaultSpring;
    }

    // This widget is used to log the lifecycle of the TabBarView children.
    internal sealed class TabBody : StatefulWidget
    {
        public TabBody(int index, List<string> log, Key? key = null, string marker = "") : base(key: key)
        {
            Index = index;
            Log = log;
            Marker = marker;
        }

        public int Index { get; }

        public List<string> Log { get; }

        public string Marker { get; }

        public override State CreateState() => new TabBodyState();
    }

    internal sealed class TabBodyState : State<TabBody>
    {
        public override void InitState()
        {
            Widget.Log.Add($"init: {Widget.Index}");
            base.InitState();
        }

        public override void DidUpdateWidget(TabBody oldWidget)
        {
            base.DidUpdateWidget(oldWidget);
            // To keep the logging straight, widgets must not change their index.
            DebugAssertions.Assert(oldWidget.Index == Widget.Index);
        }

        public override void Dispose()
        {
            Widget.Log.Add($"dispose: {Widget.Index}");
            base.Dispose();
        }

        public override Widget Build(BuildContext context) => new Center(
            child: Widget.Marker.Length == 0
                ? new Text($"{Widget.Index}")
                : new Text($"{Widget.Index}-{Widget.Marker}"));
    }

    // This widget is used to test the lifecycle of the TabBarView children with Ink widget.
    internal sealed class TabKeepAliveInk : StatefulWidget
    {
        public TabKeepAliveInk(string title, Key? key = null) : base(key: key)
        {
            Title = title;
        }

        public string Title { get; }

        public override State CreateState() => new TabKeepAliveInkState();
    }

    internal sealed class TabKeepAliveInkState : AutomaticKeepAliveClientMixin<TabKeepAliveInk>
    {
        protected override bool WantKeepAlive => true;

        public override Widget Build(BuildContext context)
        {
            base.Build(context); // See AutomaticKeepAliveClientMixin.
            return new Ink(child: new Text(Widget.Title));
        }
    }

    // This widget is used to test the lifecycle of the TabBarView children.
    internal sealed class TabAlwaysKeepAliveWidget : StatefulWidget
    {
        public TabAlwaysKeepAliveWidget(Key? key = null) : base(key: key)
        {
        }

        public static string Text { get; set; } = "AlwaysKeepAlive";

        public override State CreateState() => new TabAlwaysKeepAliveWidgetState();
    }

    internal sealed class TabAlwaysKeepAliveWidgetState :
        AutomaticKeepAliveClientMixin<TabAlwaysKeepAliveWidget>
    {
        protected override bool WantKeepAlive => true;

        public override Widget Build(BuildContext context)
        {
            base.Build(context); // See AutomaticKeepAliveClientMixin.
            return new Text(TabAlwaysKeepAliveWidget.Text);
        }
    }

    // This decoration is used to test the indicator decoration image configuration.
    internal sealed record TestIndicatorDecoration : Decoration
    {
        public List<TestIndicatorBoxPainter> Painters { get; } = [];

        public override BoxPainter CreateBoxPainter(Action? onChanged = null)
        {
            var painter = new TestIndicatorBoxPainter();
            Painters.Add(painter);
            return painter;
        }
    }

    internal sealed class TestIndicatorBoxPainter : BoxPainter
    {
        public ImageConfiguration? LastConfiguration { get; set; }

        public override void Paint(Canvas canvas, Offset offset, ImageConfiguration configuration)
        {
            LastConfiguration = configuration;
        }
    }

    // This decoration is used to test async image loading in indicator.
    internal sealed record TabBarAsyncImageIndicatorDecoration : Decoration
    {
        public TabBarAsyncImageIndicatorDecoration()
        {
            _paintCounter = new TabBarPaintCounter();
        }

        private readonly TabBarPaintCounter _paintCounter;

        /// The number of times the indicator has been painted.
        public int PaintCount => _paintCounter.Count;

        public override BoxPainter CreateBoxPainter(Action? onChanged = null) =>
            new TabBarAsyncImageIndicatorBoxPainter(onChanged: onChanged, onPaint: _paintCounter.Increment);
    }

    // Helper class to track paint counts.
    internal sealed class TabBarPaintCounter
    {
        public int Count { get; set; } = 0;

        public void Increment()
        {
            Count++;
        }
    }

    // Box painter that simulates async image loading for testing TabBar indicators.
    internal sealed class TabBarAsyncImageIndicatorBoxPainter : BoxPainter
    {
        public TabBarAsyncImageIndicatorBoxPainter(
            Action? onChanged = null,
            Action? onPaint = null) : base(onChanged)
        {
            OnPaint = onPaint;
        }

        public Action? OnPaint { get; }

        private bool _imagePainted = false;

        public override void Paint(Canvas canvas, Offset offset, ImageConfiguration configuration)
        {
            OnPaint?.Invoke();

            // Simulate async image loading on first paint.
            if (!_imagePainted && OnChanged is not null)
            {
                _imagePainted = true;
                EventLoop.ScheduleMicrotask(() => OnChanged());
            }

            // Paint a simple rectangle to indicate the indicator was painted.
            var paint = new Paint();
            paint.Color = MaterialColors.Blue;
            paint.Style = PaintingStyle.Fill;
            canvas.DrawRect(
                Rect.FromLTWH(
                    offset.Dx,
                    configuration.Size!.Value.Height - 2.0,
                    configuration.Size!.Value.Width,
                    2.0),
                paint);
        }
    }
}
