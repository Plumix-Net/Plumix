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

// Dart parity source: flutter/packages/flutter/test/rendering/view_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RenderingViewUpstreamDartParityTests : UpstreamDartTestBase
{
    private static ViewConfiguration CreateViewConfiguration(Size? size = null, double devicePixelRatio = 2.0)
    {
        Size effectiveSize = size ?? new Size(20.0, 20.0);
        var constraints = BoxConstraints.Tight(effectiveSize);
        return new ViewConfiguration(
            logicalConstraints: constraints,
            physicalConstraints: constraints * devicePixelRatio,
            devicePixelRatio: devicePixelRatio);
    }

    [Fact(DisplayName = "RenderView does not replace the root layer unnecessarily")]
    public void DoesNotReplaceTheRootLayerUnnecessarily()
    {
        var view = new RenderView(
            configuration: CreateViewConfiguration(),
            view: TestRenderingFlutterBinding.Instance.View);
        var owner = new PipelineOwner();
        view.Attach(owner);
        view.PrepareInitialFrame();
        ContainerLayer firstLayer = (ContainerLayer)view.DebugLayer!;
        view.Configuration = CreateViewConfiguration();
        Assert.True(ReferenceEquals(view.DebugLayer, firstLayer));

        view.Configuration = CreateViewConfiguration(devicePixelRatio: 5.0);
        Assert.False(ReferenceEquals(view.DebugLayer, firstLayer));
    }

    [Fact(DisplayName = "RenderView does not replace the root layer unnecessarily when view resizes")]
    public void DoesNotReplaceTheRootLayerUnnecessarilyWhenViewResizes()
    {
        var view = new RenderView(
            configuration: CreateViewConfiguration(size: new Size(100.0, 100.0)),
            view: TestRenderingFlutterBinding.Instance.View);
        var owner = new PipelineOwner();
        view.Attach(owner);
        view.PrepareInitialFrame();
        ContainerLayer firstLayer = (ContainerLayer)view.DebugLayer!;
        view.Configuration = CreateViewConfiguration(size: new Size(100.0, 1117.0));
        Assert.True(ReferenceEquals(view.DebugLayer, firstLayer));
    }

    [Fact(DisplayName = "ViewConfiguration == and hashCode")]
    public void ViewConfigurationAndHashCode()
    {
        ViewConfiguration viewConfigurationA = CreateViewConfiguration();
        ViewConfiguration viewConfigurationB = CreateViewConfiguration();
        ViewConfiguration viewConfigurationC = CreateViewConfiguration(devicePixelRatio: 3.0);

        Assert.True(Equals(viewConfigurationA, viewConfigurationB));
        Assert.True(!Equals(viewConfigurationA, viewConfigurationC));
        Assert.Equal(viewConfigurationB.GetHashCode(), viewConfigurationA.GetHashCode());
        Assert.True(viewConfigurationA.GetHashCode() != viewConfigurationC.GetHashCode());
    }

    [Fact(DisplayName = "Config can be set and changed after instantiation without calling prepareInitialFrame first")]
    public void ConfigCanBeSetAndChangedAfterInstantiationWithoutCallingPrepareInitialFrameFirst()
    {
        var view = new RenderView(view: TestRenderingFlutterBinding.Instance.View);
        view.Configuration = new ViewConfiguration(
            logicalConstraints: BoxConstraints.Tight(new Size(100.0, 200.0)),
            devicePixelRatio: 3.0);
        view.Configuration = new ViewConfiguration(
            logicalConstraints: BoxConstraints.Tight(new Size(200.0, 300.0)),
            devicePixelRatio: 2.0);
        new PipelineOwner().RootNode = view;
        view.PrepareInitialFrame();
    }
}
