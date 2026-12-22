using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: flutter/packages/flutter/test/widgets/scroll_aware_image_provider_test.dart

[Collection(SchedulerTestCollection.Name)]
public sealed class ScrollAwareImageProviderDartParityTests : IDisposable
{
    private static readonly TimeSpan TwoSeconds = TimeSpan.FromSeconds(2);

    public ScrollAwareImageProviderDartParityTests()
    {
        // Images other tests left loading must not land in the cache half way through these.
        EventLoop.RunPendingTasks();
        ImageCache.Shared.Clear();
    }

    public void Dispose() => ImageCache.Shared.Clear();

    private static T FindPhysics<T>(FrameworkDartTester tester) where T : ScrollPhysics =>
        (T)Scrollable.Of(tester.FirstElement(Find.ByType<TestWidget>())).Position.Physics;

    private static bool DefaultRecommendation(FrameworkDartTester tester, double velocity)
    {
        Element element = tester.FirstElement(Find.ByType<TestWidget>());
        return new ScrollPhysics().RecommendDeferredLoading(velocity, Scrollable.Of(element).Position, element);
    }

    private static DisposableBuildContext<TestWidgetState> CreateContext(FrameworkDartTester tester)
    {
        var key = new LabeledGlobalKey<TestWidgetState>("widget");
        tester.PumpWidget(new TestWidget(key));
        return new DisposableBuildContext<TestWidgetState>(key.CurrentState!);
    }

    private static void ExpectNotResolved(TestImageProvider provider, ImageStream? stream = null)
    {
        Assert.Null(provider.Configuration);
        Assert.Null(stream?.Completer);
        Assert.False(ImageCache.Shared.ContainsKey(provider));
        Assert.Equal(0, ImageCache.Shared.CurrentSize);
    }

    private static void ExpectLoading(TestImageProvider provider, ImageStream stream)
    {
        Assert.Equal(ImageConfiguration.Empty, provider.Configuration);
        Assert.NotNull(stream.Completer);
        Assert.True(stream.Completer.HasListeners);
        Assert.True(ImageCache.Shared.ContainsKey(provider));
        Assert.Equal(0, ImageCache.Shared.CurrentSize);
        provider.Complete();
        Assert.True(EventLoopPump.SpinUntil(() => ImageCache.Shared.CurrentSize == 1));
    }

    [Fact]
    public void EqualityAndHashCode()
    {
        using var tester = new FrameworkDartTester();
        using DisposableBuildContext<TestWidgetState> context = CreateContext(tester);
        var image1 = new TestImageProvider();
        var image2 = new TestImageProvider();
        var provider = new ScrollAwareImageProvider(context, image1);
        var same = new ScrollAwareImageProvider(context, image1);
        var otherImage = new ScrollAwareImageProvider(context, image2);

        Assert.True(provider.Equals(provider));
        Assert.True(provider.Equals(same));
        Assert.Equal(provider.GetHashCode(), same.GetHashCode());
        Assert.False(provider.Equals(otherImage));
        Assert.NotEqual(provider.GetHashCode(), otherImage.GetHashCode());

        using DisposableBuildContext<TestWidgetState> otherContext = CreateContext(tester);
        Assert.False(provider.Equals(new ScrollAwareImageProvider(otherContext, image1)));
    }

    [Fact]
    public void DoesNotDelayIfWidgetIsNotInScrollable()
    {
        using var tester = new FrameworkDartTester();
        using DisposableBuildContext<TestWidgetState> context = CreateContext(tester);
        var image = new TestImageProvider();
        var provider = new ScrollAwareImageProvider(context, image);
        ExpectNotResolved(image);
        ExpectLoading(image, provider.Resolve(ImageConfiguration.Empty));
    }

    [Fact]
    public void DoesNotDelayIfInScrollableThatIsNotScrolling()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<TestWidgetState>("widget");
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(physics: new RecordingPhysics(), children: [new TestWidget(key)])));
        using var context = new DisposableBuildContext<TestWidgetState>(key.CurrentState!);
        var image = new TestImageProvider();
        ExpectNotResolved(image);
        ExpectLoading(image, new ScrollAwareImageProvider(context, image).Resolve(ImageConfiguration.Empty));
        Assert.Equal([0.0], FindPhysics<RecordingPhysics>(tester).Velocities);
    }

    [Theory]
    [InlineData(100.0, false)]
    [InlineData(3000.0, true)]
    public void DelaysOnlyIfTheScrollableIsScrollingFast(double target, bool deferred)
    {
        using var tester = new FrameworkDartTester();
        using var controller = new ScrollController();
        List<LabeledGlobalKey<TestWidgetState>> keys = PumpList(tester, controller);
        using var context = new DisposableBuildContext<TestWidgetState>(keys[^1].CurrentState!);
        var image = new TestImageProvider();
        ExpectNotResolved(image);

        _ = controller.AnimateTo(target, TwoSeconds, Curves.FastLinearToSlowEaseIn);
        tester.Pump();
        RecordingPhysics physics = FindPhysics<RecordingPhysics>(tester);
        Assert.Empty(physics.Velocities);
        ImageStream stream = new ScrollAwareImageProvider(context, image).Resolve(ImageConfiguration.Empty);
        Assert.Single(physics.Velocities);
        Assert.Equal(deferred, DefaultRecommendation(tester, physics.Velocities[0]));

        if (deferred)
        {
            ExpectNotResolved(image, stream);
            tester.Pump(TimeSpan.FromSeconds(1));
            tester.RunAsync();
            Assert.Equal(0.0, physics.Velocities[^1]);
        }

        ExpectLoading(image, stream);
    }

    [Fact]
    public void DelaysWhileScrollingFastAndFizzlesIfDisposed()
    {
        using var tester = new FrameworkDartTester();
        using var controller = new ScrollController();
        List<LabeledGlobalKey<TestWidgetState>> keys = PumpList(tester, controller);
        var context = new DisposableBuildContext<TestWidgetState>(keys[^1].CurrentState!);
        var image = new TestImageProvider();

        _ = controller.AnimateTo(3000.0, TwoSeconds, Curves.FastLinearToSlowEaseIn);
        tester.Pump();
        RecordingPhysics physics = FindPhysics<RecordingPhysics>(tester);
        ImageStream stream = new ScrollAwareImageProvider(context, image).Resolve(ImageConfiguration.Empty);
        Assert.Single(physics.Velocities);
        ExpectNotResolved(image, stream);

        // as if we had picked a context that scrolled out of the tree.
        context.Dispose();

        tester.Pump(TimeSpan.FromSeconds(1));
        tester.RunAsync();
        Assert.Single(physics.Velocities);
        ExpectNotResolved(image, stream);
        image.Complete();
        tester.RunAsync();
        Assert.Equal(0, ImageCache.Shared.CurrentSize);
    }

    [Fact]
    public void ResolvesFromImageCacheAndDoesNotSetCompleterTwice()
    {
        using var tester = new FrameworkDartTester();
        var physics = new ControllablePhysics();
        using DisposableBuildContext<TestWidgetState> context = PumpScrollView(tester, physics);
        var image = new TestImageProvider();
        FindPhysics<ControllablePhysics>(tester).Recommendation.Value = true;

        ImageStream stream = new ScrollAwareImageProvider(context, image).Resolve(ImageConfiguration.Empty);
        ExpectNotResolved(image, stream);

        // Simulate a case where someone else has managed to complete this stream - so it can land in the cache
        // right before we stop scrolling fast. If we miss the early return, we will fail.
        image.Complete();
        ImageCache.Shared.PutIfAbsent(image, image.Load);
        FindPhysics<ControllablePhysics>(tester).Recommendation.Value = false;
        Assert.True(EventLoopPump.SpinUntil(() => ImageCache.Shared.CurrentSize == 1));

        Assert.True(ImageCache.Shared.ContainsKey(image));
        Assert.Equal(1, ImageCache.Shared.CurrentSize);
        Assert.Equal(1, image.LoadCallCount);
        Assert.Null(stream.Completer);
    }

    [Fact]
    public void DoesNotBlockLruUpdatesToImageCache()
    {
        ImageCache cache = ImageCache.Shared;
        int oldSize = cache.MaximumSize;
        cache.MaximumSize = 1;
        try
        {
            using var tester = new FrameworkDartTester();
            using DisposableBuildContext<TestWidgetState> context = PumpScrollView(tester, new ControllablePhysics());
            var image = new TestImageProvider();
            FindPhysics<ControllablePhysics>(tester).Recommendation.Value = true;
            ImageStream stream = new ScrollAwareImageProvider(context, image).Resolve(ImageConfiguration.Empty);
            ExpectNotResolved(image, stream);

            // Occupy the only slot in the cache with another image.
            var image2 = new TestImageProvider();
            image2.Complete();
            Task precache = ImageConfigurationUtils.PrecacheImage(image2, context.Context!);
            Assert.True(EventLoopPump.SpinUntil(() => cache.CurrentSize == 1));
            Assert.False(cache.ContainsKey(image));
            Assert.True(cache.ContainsKey(image2));

            // Complete the original image while we're still scrolling fast.
            image.Complete();
            stream.SetCompleter(image.Load());
            Assert.False(cache.ContainsKey(image));
            Assert.True(cache.ContainsKey(image2));
            Assert.Equal(1, image.LoadCallCount);

            tester.Pump();
            tester.RunAsync();

            // After pumping a frame, the original image should be in the cache because it took the LRU slot.
            Assert.True(cache.ContainsKey(image));
            Assert.False(cache.ContainsKey(image2));
            Assert.Equal(1, cache.CurrentSize);
            Assert.Equal(1, image.LoadCallCount);
            Assert.True(EventLoopPump.SpinUntil(() => precache.IsCompletedSuccessfully));
        }
        finally
        {
            cache.MaximumSize = oldSize;
        }
    }

    private static List<LabeledGlobalKey<TestWidgetState>> PumpList(
        FrameworkDartTester tester,
        ScrollController controller)
    {
        var keys = new List<LabeledGlobalKey<TestWidgetState>>();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: ListView.Builder(
                physics: new RecordingPhysics(),
                controller: controller,
                itemBuilder: (_, index) =>
                {
                    keys.Add(new LabeledGlobalKey<TestWidgetState>($"item {index}"));
                    return new TestWidget(keys[^1]);
                },
                itemCount: 50)));
        return keys;
    }

    private static DisposableBuildContext<TestWidgetState> PumpScrollView(
        FrameworkDartTester tester,
        ControllablePhysics physics)
    {
        var key = new LabeledGlobalKey<TestWidgetState>("widget");
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new SingleChildScrollView(physics: physics, child: new TestWidget(key))));
        return new DisposableBuildContext<TestWidgetState>(key.CurrentState!);
    }

    private sealed class TestWidget(Key? key) : StatefulWidget(key)
    {
        public override State CreateState() => new TestWidgetState();
    }

    private sealed class TestWidgetState : State<TestWidget>
    {
        public override Widget Build(BuildContext context) => new SizedBox(height: 50);
    }

    private sealed class RecordingPhysics(ScrollPhysics? parent = null) : ScrollPhysics(parent)
    {
        public List<double> Velocities { get; } = [];

        public override ScrollPhysics ApplyTo(ScrollPhysics? ancestor) => new RecordingPhysics(BuildParent(ancestor));

        public override bool RecommendDeferredLoading(double velocity, IScrollMetrics metrics, BuildContext context)
        {
            Velocities.Add(velocity);
            return base.RecommendDeferredLoading(velocity, metrics, context);
        }
    }

    private sealed class Flag
    {
        public bool Value { get; set; }
    }

    private sealed class ControllablePhysics(ScrollPhysics? parent = null) : ScrollPhysics(parent)
    {
        public Flag Recommendation { get; } = new();

        public override ScrollPhysics ApplyTo(ScrollPhysics? ancestor) =>
            new ControllablePhysics(BuildParent(ancestor));

        public override bool RecommendDeferredLoading(double velocity, IScrollMetrics metrics, BuildContext context) =>
            Recommendation.Value;
    }

    // painting/image_test_utils.dart `TestImageProvider`.
    private sealed class TestImageProvider : ImageProvider<object>
    {
        private readonly TaskCompletionSource<ImageInfo> _completer = new();

        public ImageConfiguration? Configuration { get; private set; }

        public int LoadCallCount { get; private set; }

        public void Complete() => _completer.SetResult(new ImageInfo(AvaloniaImages.Wrap(new TestImage())));

        public override ValueTask<object> ObtainKey(ImageConfiguration configuration) =>
            ValueTask.FromResult<object>(this);

        protected override void ResolveStreamForKey(
            ImageConfiguration configuration,
            ImageStream stream,
            object key,
            ImageErrorListener handleError)
        {
            Configuration = configuration;
            base.ResolveStreamForKey(configuration, stream, key, handleError);
        }

        public ImageStreamCompleter Load()
        {
            LoadCallCount++;
            return new OneFrameImageStreamCompleter(_completer.Task);
        }

        protected override ImageStreamCompleter LoadImage(object key, ImageDecoderCallback decode) => Load();
    }

    private sealed class TestImage : global::Avalonia.Media.IImage
    {
        public global::Avalonia.Size Size => new(10, 10);

        public void Draw(
            global::Avalonia.Media.DrawingContext context,
            global::Avalonia.Rect sourceRect,
            global::Avalonia.Rect destRect)
        {
        }
    }
}
