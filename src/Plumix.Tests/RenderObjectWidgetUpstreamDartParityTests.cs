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

// Dart parity source: flutter/packages/flutter/test/widgets/render_object_widget_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RenderObjectWidgetUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly BoxDecoration KBoxDecorationA = new BoxDecoration(Border: null);

    private static readonly BoxDecoration KBoxDecorationB = new BoxDecoration(Border: null);

    private static readonly BoxDecoration KBoxDecorationC = new BoxDecoration(Border: null);

    [Fact(DisplayName = "RenderObjectWidget smoke test")]
    public void RenderObjectWidgetSmokeTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new DecoratedBox(decoration: KBoxDecorationA));
        SingleChildRenderObjectElement element = (SingleChildRenderObjectElement)tester.Element(Find.ByElementType(
            typeof(SingleChildRenderObjectElement)));
        Assert.NotNull(element);
        Assert.IsAssignableFrom<RenderDecoratedBox>(element.RenderObject);
        var renderObject = (RenderDecoratedBox)element.RenderObject;
        Assert.Equal(KBoxDecorationA, renderObject.Decoration);
        Assert.Equal(DecorationPosition.Background, renderObject.Position);

        tester.PumpWidget(new DecoratedBox(decoration: KBoxDecorationB));
        element =
            (SingleChildRenderObjectElement)tester.Element(Find.ByElementType(typeof(SingleChildRenderObjectElement)));
        Assert.NotNull(element);
        Assert.IsAssignableFrom<RenderDecoratedBox>(element.RenderObject);
        renderObject = (RenderDecoratedBox)element.RenderObject;
        Assert.Equal(KBoxDecorationB, renderObject.Decoration);
        Assert.Equal(DecorationPosition.Background, renderObject.Position);
    }

    [Fact(DisplayName = "RenderObjectWidget can add and remove children")]
    public void RenderObjectWidgetCanAddAndRemoveChildren()
    {
        using FrameworkDartTester tester = CreateTester();
        void CheckFullTree()
        {
            SingleChildRenderObjectElement element =
                (SingleChildRenderObjectElement)tester.FirstElement(Find.ByElementType(
                typeof(SingleChildRenderObjectElement)));
            Assert.NotNull(element);
            Assert.IsAssignableFrom<RenderDecoratedBox>(element.RenderObject);
            var renderObject = (RenderDecoratedBox)element.RenderObject;
            Assert.Equal(KBoxDecorationA, renderObject.Decoration);
            Assert.Equal(DecorationPosition.Background, renderObject.Position);
            Assert.NotNull(renderObject.Child);
            Assert.IsAssignableFrom<RenderDecoratedBox>(renderObject.Child);
            var child = (RenderDecoratedBox)renderObject.Child!;
            Assert.Equal(KBoxDecorationB, child.Decoration);
            Assert.Equal(DecorationPosition.Background, child.Position);
            Assert.Null(child.Child);
        }

        void ChildBareTree()
        {
            SingleChildRenderObjectElement element = (SingleChildRenderObjectElement)tester.Element(Find.ByElementType(
                typeof(SingleChildRenderObjectElement)));
            Assert.NotNull(element);
            Assert.IsAssignableFrom<RenderDecoratedBox>(element.RenderObject);
            var renderObject = (RenderDecoratedBox)element.RenderObject;
            Assert.Equal(KBoxDecorationA, renderObject.Decoration);
            Assert.Equal(DecorationPosition.Background, renderObject.Position);
            Assert.Null(renderObject.Child);
        }

        tester.PumpWidget(new DecoratedBox(
            decoration: KBoxDecorationA,
            child: new DecoratedBox(decoration: KBoxDecorationB)));

        CheckFullTree();

        tester.PumpWidget(new DecoratedBox(
            decoration: KBoxDecorationA,
            child: new TestWidget(child: new DecoratedBox(decoration: KBoxDecorationB))));

        CheckFullTree();

        tester.PumpWidget(new DecoratedBox(
            decoration: KBoxDecorationA,
            child: new DecoratedBox(decoration: KBoxDecorationB)));

        CheckFullTree();

        tester.PumpWidget(new DecoratedBox(decoration: KBoxDecorationA));

        ChildBareTree();

        tester.PumpWidget(new DecoratedBox(
            decoration: KBoxDecorationA,
            child: new TestWidget(child: new TestWidget(child: new DecoratedBox(decoration: KBoxDecorationB)))));

        CheckFullTree();

        tester.PumpWidget(new DecoratedBox(decoration: KBoxDecorationA));

        ChildBareTree();
    }

    [Fact(DisplayName = "Detached render tree is intact")]
    public void DetachedRenderTreeIsIntact()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new DecoratedBox(
            decoration: KBoxDecorationA,
            child: new DecoratedBox(
                decoration: KBoxDecorationB,
                child: new DecoratedBox(decoration: KBoxDecorationC))));

        SingleChildRenderObjectElement element = (SingleChildRenderObjectElement)tester.FirstElement(Find.ByElementType(
            typeof(SingleChildRenderObjectElement)));
        Assert.IsAssignableFrom<RenderDecoratedBox>(element.RenderObject);
        var parent = (RenderDecoratedBox)element.RenderObject;
        Assert.IsAssignableFrom<RenderDecoratedBox>(parent.Child);
        var child = (RenderDecoratedBox)parent.Child!;
        Assert.Equal(KBoxDecorationB, child.Decoration);
        Assert.IsAssignableFrom<RenderDecoratedBox>(child.Child);
        var grandChild = (RenderDecoratedBox)child.Child!;
        Assert.Equal(KBoxDecorationC, grandChild.Decoration);
        Assert.Null(grandChild.Child);

        tester.PumpWidget(new DecoratedBox(decoration: KBoxDecorationA));

        element =
            (SingleChildRenderObjectElement)tester.Element(Find.ByElementType(typeof(SingleChildRenderObjectElement)));
        Assert.IsAssignableFrom<RenderDecoratedBox>(element.RenderObject);
        Assert.Equal(parent, element.RenderObject);
        Assert.Null(parent.Child);

        Assert.Null(child.Parent);
        Assert.Equal(KBoxDecorationB, child.Decoration);
        Assert.Equal(grandChild, child.Child);
        Assert.Equal(child, grandChild.Parent);
        Assert.Equal(KBoxDecorationC, grandChild.Decoration);
        Assert.Null(grandChild.Child);
    }

    [Fact(DisplayName = "Can watch inherited widgets")]
    public void CanWatchInheritedWidgets()
    {
        using FrameworkDartTester tester = CreateTester();
        Key boxKey = new UniqueKey();
        var box = new TestOrientedBox(key: boxKey);

        tester.PumpWidget(new MediaQuery(data: new MediaQueryData(Size: new Size(400.0, 300.0)), child: box));

        RenderDecoratedBox renderBox = tester.RenderObject<RenderDecoratedBox>(Find.ByKey(boxKey));
        var decoration = (BoxDecoration)renderBox.Decoration;
        Assert.Equal(new Color(0xFF00FF00), decoration.Color);

        tester.PumpWidget(new MediaQuery(data: new MediaQueryData(Size: new Size(300.0, 400.0)), child: box));

        decoration = (BoxDecoration)renderBox.Decoration;
        Assert.Equal(new Color(0xFF0000FF), decoration.Color);
    }

    [DebugOnlyFact(DisplayName = "RenderObject not visiting children provides helpful error message")]
    public void RenderObjectNotVisitingChildrenProvidesHelpfulErrorMessage()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new TestNonVisitingWidget(child: new Container(color: new Color(0xFFED1D7F))));

        RenderObject renderObject = tester.RenderObject<RenderObject>(Find.ByType<TestNonVisitingWidget>());
        Canvas testCanvas = new Canvas(new PictureRecorder());
        PaintingContext testContext = new TestRecordingPaintingContext(testCanvas);

        // When a parent fails to visit a child in visitChildren, the child's compositing
        // bits won't be cleared properly, leading to an exception during paint.
        renderObject.Paint(testContext, Offset.Zero);

        var error = (FlutterError)tester.TakeException()!;
        Assert.NotNull(error);
        Assert.IsAssignableFrom<FlutterError>(error);
        Assert.Contains("A RenderObject was not visited by the parent's visitChildren", error.ToString());
    }

    private sealed class TestWidget : StatelessWidget
    {
        public Widget Child { get; }

        public TestWidget(Widget child, Key? key = null) : base(key: key)
        {
            Child = child;
        }

        public override Widget Build(BuildContext context) => Child;
    }

    private sealed class TestOrientedBox : SingleChildRenderObjectWidget
    {
        public TestOrientedBox(Key? key = null, Widget? child = null) : base(key: key, child: child)
        {
        }

        private Decoration GetDecoration(BuildContext context)
        {
            return MediaQuery.OrientationOf(context) switch
            {
                Orientation.Landscape => new BoxDecoration(Color: new Color(0xFF00FF00)),
                Orientation.Portrait => new BoxDecoration(Color: new Color(0xFF0000FF)),
            };
        }

        public override RenderDecoratedBox CreateRenderObject(BuildContext context) =>
            new RenderDecoratedBox(decoration: GetDecoration(
            context));

        public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
        {
            ((RenderDecoratedBox)renderObject).Decoration = GetDecoration(context);
        }
    }

    private sealed class TestNonVisitingWidget : SingleChildRenderObjectWidget
    {
        public TestNonVisitingWidget(Widget child, Key? key = null) : base(key: key, child: child)
        {
        }

        public override RenderObject CreateRenderObject(BuildContext context) => new TestNonVisitingRenderObject();
    }

    // Dart mixins: RenderObjectWithChildMixin
    private sealed class TestNonVisitingRenderObject : RenderProxyBox
    {
        protected override Size ComputeDryLayout(BoxConstraints constraints)
        {
            return Child!.GetDryLayout(constraints);
        }

        protected override void PerformLayout()
        {
            Child!.Layout(Constraints, parentUsesSize: true);
            Size = Child!.Size;
        }

        public override void Paint(PaintingContext context, Offset offset)
        {
            context.PaintChild(Child!, offset);
        }

        public override void VisitChildren(Action<RenderObject> visitor)
        {
        }
    }
}
