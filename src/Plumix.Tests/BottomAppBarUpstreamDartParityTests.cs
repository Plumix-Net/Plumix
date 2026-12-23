using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using Path = Plumix.UI.Path;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/bottom_app_bar_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class BottomAppBarUpstreamDartParityTests : UpstreamDartTestBase
{
    private sealed class ClipCachePainter : CustomPainter
    {
        public ClipCachePainter(BuildContext context)
        {
            Context = context;
        }

        public Path Value { get; set; } = null!;

        public BuildContext Context { get; set; } = null!;

        public override void Paint(Canvas canvas, Size size)
        {
            RenderPhysicalShape physicalShape = FindPhysicalShapeChild(Context)!;
            Value = physicalShape.Clipper!.GetClip(size);
        }

        public RenderPhysicalShape? FindPhysicalShapeChild(BuildContext context)
        {
            RenderPhysicalShape? result = null;
            context.VisitChildElements(e =>
            {
                RenderObject renderObject = e.FindRenderObject()!;
                if (Equals(renderObject.GetType(), typeof(RenderPhysicalShape)))
                {
                    Assert.True(result is null);
                    result = ((RenderPhysicalShape)renderObject);
                }
                else
                {
                    result = FindPhysicalShapeChild(e);
                }
            });
            return result;
        }

        public override bool ShouldRepaint(CustomPainter oldDelegate)
        {
            return true;
        }
    }

    private sealed class ShapeListener : StatefulWidget
    {
        public ShapeListener(Widget child, Key? key = null) : base(key: key)
        {
            Child = child;
        }

        public Widget Child { get; }

        public override State CreateState() => new ShapeListenerState();
    }

    private sealed class ShapeListenerState : State<ShapeListener>
    {
        public override Widget Build(BuildContext context)
        {
            return new CustomPaint(painter: Cache, child: Widget.Child);
        }

        public ClipCachePainter Cache { get; set; } = null!;

        public override void DidChangeDependencies()
        {
            base.DidChangeDependencies();
            Cache = new ClipCachePainter(Context);
        }
    }
}
