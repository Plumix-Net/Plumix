using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/widgets/invert_colors_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class InvertColorsUpstreamDartParityTests : UpstreamDartTestBase
{
    private sealed class InvertColorTestWidget : LeafRenderObjectWidget
    {
        public Color Color { get; }

        public ColorFilter? Filter { get; }

        public InvertColorTestWidget(Color color, ColorFilter? filter = null, Key? key = null) : base(key: key)
        {
            Color = color;
            Filter = filter;
        }

        public override RenderInvertColorTest CreateRenderObject(BuildContext context)
        {
            return new RenderInvertColorTest(Color, Filter);
        }

        public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
        {
            ((RenderInvertColorTest)renderObject).Color = Color;
            ((RenderInvertColorTest)renderObject).Filter = Filter;
        }
    }

    private sealed class RenderInvertColorTest : RenderProxyBox
    {
        private Color _color;

        private ColorFilter? _filter;

        public RenderInvertColorTest(Color color, ColorFilter? filter)
        {
            _color = color;
            _filter = filter;
        }

        public Color Color
        {
            get => _color;
            set
            {
                if (Color == value)
                {
                    return;
                }
                _color = value;
                MarkNeedsPaint();
            }
        }

        public ColorFilter? Filter
        {
            get => _filter;
            set
            {
                if (Filter == value)
                {
                    return;
                }
                _filter = value;
                MarkNeedsPaint();
            }
        }

        public override void Paint(PaintingContext context, Offset offset)
        {
            var paint = new Paint();
            paint.Style = PaintingStyle.Fill;
            paint.Color = Color;
            paint.ColorFilter = Filter;
            paint.InvertColors = true;
            context.Canvas.DrawRect(offset & Size, paint);
        }
    }
}
