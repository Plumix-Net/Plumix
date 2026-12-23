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

// Dart parity source: flutter/packages/flutter/test/rendering/dynamic_intrinsics_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class DynamicIntrinsicsUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Whether using intrinsics means you get hooked into layout")]
    public void WhetherUsingIntrinsicsMeansYouGetHookedIntoLayout()
    {
        RenderBox root = null!;
        RenderFixedSize inner = null!;
        Layout(
            root = new RenderIntrinsicSize(child: new RenderParentSize(child: inner = new RenderFixedSize())),
            constraints: new BoxConstraints(MaxWidth: 1000.0, MaxHeight: 1000.0));
        Assert.Equal(inner.Size, root.Size);

        inner.Grow();
        PumpFrame();
        Assert.Equal(inner.Size, root.Size);
    }

    [Fact(DisplayName = "Parent returns correct intrinsics")]
    public void ParentReturnsCorrectIntrinsics()
    {
        RenderParentSize parent = null!;
        RenderFixedSize inner = null!;

        Layout(
            new RenderIntrinsicSize(child: parent = new RenderParentSize(child: inner = new RenderFixedSize())),
            constraints: new BoxConstraints(MaxWidth: 1000.0, MaxHeight: 1000.0));

        ExpectIntrinsicDimensions(parent, 100.0);

        inner.Grow();
        PumpFrame();

        ExpectIntrinsicDimensions(parent, 200.0);
    }

    [DebugOnlyFact(DisplayName = "Intrinsic checks are turned on")]
    public void IntrinsicChecksAreTurnedOn()
    {
        List<FlutterErrorDetails> errorDetails = [];
        Layout(
            new RenderInvalidIntrinsics(),
            constraints: new BoxConstraints(MaxWidth: 1000.0, MaxHeight: 1000.0),
            onErrors: () => errorDetails.AddRange(TestRenderingFlutterBinding.Instance.TakeAllFlutterErrorDetails()));

        Assert.NotEmpty(errorDetails);
        Assert.All(errorDetails, details => Assert.Contains("violate the intrinsic protocol", details.ToString()));
    }

    private sealed class RenderFixedSize : RenderBox
    {
        public double Dimension { get; set; } = 100.0;

        public void Grow()
        {
            Dimension *= 2.0;
            MarkNeedsLayout();
        }

        protected override double ComputeMinIntrinsicWidth(double height) => Dimension;

        protected override double ComputeMaxIntrinsicWidth(double height) => Dimension;

        protected override double ComputeMinIntrinsicHeight(double width) => Dimension;

        protected override double ComputeMaxIntrinsicHeight(double width) => Dimension;

        protected override void PerformLayout()
        {
            Size = Size.Square(Dimension);
        }
    }

    private sealed class RenderParentSize : RenderProxyBox
    {
        public RenderParentSize(RenderBox child) : base(child)
        {
        }

        protected override bool SizedByParent => true;

        protected override void PerformResize()
        {
            Size = Constraints.Biggest;
        }

        protected override void PerformLayout()
        {
            Child!.Layout(Constraints);
        }
    }

    private sealed class RenderIntrinsicSize : RenderProxyBox
    {
        public RenderIntrinsicSize(RenderBox child) : base(child)
        {
        }

        protected override void PerformLayout()
        {
            Child!.Layout(Constraints);
            Size = new Size(
                Child!.GetMinIntrinsicWidth(double.PositiveInfinity),
                Child!.GetMinIntrinsicHeight(double.PositiveInfinity));
        }
    }

    private sealed class RenderInvalidIntrinsics : RenderBox
    {
        protected override bool SizedByParent => true;

        protected override double ComputeMinIntrinsicWidth(double height) => -1.0;

        protected override double ComputeMaxIntrinsicWidth(double height) => -1.0;

        protected override double ComputeMinIntrinsicHeight(double width) => -1.0;

        protected override double ComputeMaxIntrinsicHeight(double width) => -1.0;

        protected override Size ComputeDryLayout(BoxConstraints constraints) => Size.Zero;
    }

    private static void ExpectIntrinsicDimensions(RenderBox @object, double dimension)
    {
        Assert.Equal(dimension, @object.GetMinIntrinsicWidth(double.PositiveInfinity));
        Assert.Equal(dimension, @object.GetMaxIntrinsicWidth(double.PositiveInfinity));
        Assert.Equal(dimension, @object.GetMinIntrinsicHeight(double.PositiveInfinity));
        Assert.Equal(dimension, @object.GetMaxIntrinsicHeight(double.PositiveInfinity));
    }
}
