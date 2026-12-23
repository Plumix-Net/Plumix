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

// Dart parity source: flutter/packages/flutter/test/widgets/scroll_aware_image_provider_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ScrollAwareImageProviderUpstreamDartParityTests : UpstreamDartTestBase
{
    private RasterImage _testImage = null!;

    private void SetUpAll()
    {
        _testImage = CreateTestImage(width: 10, height: 10);
    }

    private void TearDownAll()
    {
        _testImage.Dispose();
    }

    private void TearDown()
    {
        PaintingBinding.Instance.ImageCache.Clear();
    }

    private static DisposableBuildContext<State> CreateContext(FrameworkDartTester tester)
    {
        var key = new LabeledGlobalKey<TestWidgetState>(null);
        tester.PumpWidget(new TestWidget(key));
        var context = new DisposableBuildContext<State>(key.CurrentState!);
        return context;
    }

    [Fact(DisplayName = "equality and hashCode Two identical instances should be equal and have same hashCode")]
    public void TwoIdenticalInstancesShouldBeEqualAndHaveSameHashCode()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUpAll();
        AddTearDown(TearDownAll);
        AddTearDown(TearDown);
        DisposableBuildContext<State> context = CreateContext(tester);

        RasterImage image = _testImage.Clone();
        var testImageProvider = new TestImageProvider();

        var imageProvider1 = new ScrollAwareImageProvider(context: context, imageProvider: testImageProvider);

        var imageProvider2 = new ScrollAwareImageProvider(context: context, imageProvider: testImageProvider);

        testImageProvider.Complete(image);
        image.Dispose();

        Assert.True(Equals(imageProvider1, imageProvider2));
        Assert.Equal(imageProvider2.GetHashCode(), imageProvider1.GetHashCode());
    }

    [Fact(DisplayName =
        "equality and hashCode ScrollAwareImageProvider instances with same context but different images "
        + "should not be equal")]
    public void ScrollAwareImageProviderInstancesWithSameContextButDifferentImagesShouldNotBeEqu()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUpAll();
        AddTearDown(TearDownAll);
        AddTearDown(TearDown);
        DisposableBuildContext<State> context = CreateContext(tester);

        RasterImage image1 = _testImage.Clone();
        RasterImage image2 = _testImage.Clone();

        var testImageProvider1 = new TestImageProvider();
        var testImageProvider2 = new TestImageProvider();

        var imageProvider1 = new ScrollAwareImageProvider(context: context, imageProvider: testImageProvider1);

        var imageProvider2 = new ScrollAwareImageProvider(context: context, imageProvider: testImageProvider2);

        testImageProvider1.Complete(image1);
        testImageProvider2.Complete(image2);
        image1.Dispose();
        image2.Dispose();

        Assert.False(Equals(imageProvider1, imageProvider2));
        Assert.NotEqual(imageProvider2.GetHashCode(), imageProvider1.GetHashCode());
    }

    [Fact(DisplayName = "equality and hashCode ScrollAwareImageProvider instance should be equal to itself")]
    public void ScrollAwareImageProviderInstanceShouldBeEqualToItself()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUpAll();
        AddTearDown(TearDownAll);
        AddTearDown(TearDown);
        DisposableBuildContext<State> context = CreateContext(tester);

        RasterImage image = _testImage.Clone();
        var testImageProvider = new TestImageProvider();

        var imageProvider = new ScrollAwareImageProvider(context: context, imageProvider: testImageProvider);

        testImageProvider.Complete(image);
        image.Dispose();

        Assert.True(Equals(imageProvider, imageProvider));
    }

    [Fact(DisplayName =
        "equality and hashCode ScrollAwareImageProvider instances with different contexts should not be equal")]
    public void ScrollAwareImageProviderInstancesWithDifferentContextsShouldNotBeEqual()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUpAll();
        AddTearDown(TearDownAll);
        AddTearDown(TearDown);
        DisposableBuildContext<State> context1 = CreateContext(tester);
        DisposableBuildContext<State> context2 = CreateContext(tester);

        RasterImage image1 = _testImage.Clone();
        RasterImage image2 = _testImage.Clone();

        var testImageProvider1 = new TestImageProvider();
        var testImageProvider2 = new TestImageProvider();

        var imageProvider1 = new ScrollAwareImageProvider(context: context1, imageProvider: testImageProvider1);

        var imageProvider2 = new ScrollAwareImageProvider(context: context2, imageProvider: testImageProvider2);

        testImageProvider1.Complete(image1);
        testImageProvider2.Complete(image2);
        image1.Dispose();
        image2.Dispose();

        Assert.False(Equals(imageProvider1, imageProvider2));
    }

    private sealed class TestWidget : StatefulWidget
    {
        public TestWidget(Key? key) : base(key: key)
        {
        }

        public override State CreateState() => new TestWidgetState();
    }

    private sealed class TestWidgetState : State<TestWidget>
    {
        public override Widget Build(BuildContext context) => new SizedBox(height: 50.0);
    }
}
