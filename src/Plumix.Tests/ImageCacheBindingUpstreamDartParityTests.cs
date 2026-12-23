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

// Dart parity source: flutter/packages/flutter/test/painting/image_cache_binding_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ImageCacheBindingUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "PaintingBinding with memory pressure before initInstances")]
    public void PaintingBindingWithMemoryPressureBeforeInitInstances()
    {
        // Observed in devicelab: the device sends a memory pressure event
        // to us before the binding is initialized, so as soon as the
        // ServicesBinding's initInstances sets up the callbacks, we get a
        // call. Previously this would happen synchronously during
        // initInstances (and before the imageCache was initialized, which
        // was a problem), but now it happens asynchronously just after.
        // Plumix has no binding hierarchy: the services binding, which owns the channel buffers, is its own.
        ServicesBinding services = ServicesBinding.Instance;
        AddTearDown(() => ServicesBinding.Instance = services);
        ServicesBinding.Instance = new ServicesBinding();

        ServicesBinding.Instance.ChannelBuffers.Push(
            SystemChannels.System.Name,
            SystemChannels.System.Codec.EncodeMessage(new Dictionary<string, object>
            {
                ["type"] = "memoryPressure",
            }),
            responseData => { });

        PaintingBinding previous = PaintingBinding.Instance;
        AddTearDown(() => PaintingBinding.Instance = previous);
        var binding = new TestPaintingBinding();
        PaintingBinding.Instance = binding;
        Assert.False(binding._handled);
        Assert.NotNull(binding.ImageCache);
        Assert.Equal(0, binding.ImageCache.CurrentSize);

        // allow microtasks to run
        EventLoop.FlushMicrotasks();
        Assert.True(binding._handled);
    }

    // Dart mixins: SchedulerBinding, ServicesBinding, PaintingBinding
    private sealed class TestPaintingBinding : PaintingBinding
    {
        internal bool _handled = false;

        public override void HandleMemoryPressure()
        {
            base.HandleMemoryPressure();
            _handled = true;
        }
    }
}
