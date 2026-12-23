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

// Dart parity source: flutter/packages/flutter/test/rendering/simple_semantics_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RenderingSimpleSemanticsUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "only send semantics update if semantics have changed")]
    public void OnlySendSemanticsUpdateIfSemanticsHaveChanged()
    {
        var testRender = new TestRender();
        testRender.Properties = new SemanticsProperties(label: "hello");
        testRender.TextDirection = TextDirection.Ltr;

        var tree = new RenderConstrainedBox(
            additionalConstraints: BoxConstraints.TightFor(height: 20.0, width: 20.0),
            child: testRender);
        int semanticsUpdateCount = 0;
        SemanticsHandle semanticsHandle = TestRenderingFlutterBinding.Instance.EnsureSemantics();
        TestRenderingFlutterBinding.Instance.PipelineOwner.SemanticsOwner!.AddListener(() => ++semanticsUpdateCount);

        Layout(tree, phase: EnginePhase.FlushSemantics);

        // Initial render does semantics.
        Assert.Equal(1, semanticsUpdateCount);
        Assert.True(testRender.DescribeSemanticsConfigurationCallCount > 0);

        testRender.DescribeSemanticsConfigurationCallCount = 0;
        semanticsUpdateCount = 0;

        // Request semantics update even though nothing changed.
        testRender.MarkNeedsSemanticsUpdate();
        PumpFrame(phase: EnginePhase.FlushSemantics);

        // Object is asked for semantics, but no update is sent.
        Assert.Equal(0, semanticsUpdateCount);
        Assert.True(testRender.DescribeSemanticsConfigurationCallCount > 0);

        testRender.DescribeSemanticsConfigurationCallCount = 0;
        semanticsUpdateCount = 0;

        // Change semantics and request update.
        testRender.Properties = new SemanticsProperties(label: "bye");
        testRender.MarkNeedsSemanticsUpdate();
        PumpFrame(phase: EnginePhase.FlushSemantics);

        // Object is asked for semantics, and update is sent.
        Assert.Equal(1, semanticsUpdateCount);
        Assert.True(testRender.DescribeSemanticsConfigurationCallCount > 0);

        semanticsHandle.Dispose();
    }

    private sealed class TestRender : RenderSemanticsAnnotations
    {
        public int DescribeSemanticsConfigurationCallCount { get; set; } = 0;

        public TestRender() : base(properties: new SemanticsProperties())
        {
        }

        protected override void DescribeSemanticsConfiguration(SemanticsConfiguration config)
        {
            base.DescribeSemanticsConfiguration(config);
            DescribeSemanticsConfigurationCallCount += 1;
        }
    }
}
