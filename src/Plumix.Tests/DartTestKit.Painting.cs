using System.Diagnostics;
using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Xunit;

// Dart parity source: the helper libraries of Flutter's own painting tests, one member per Dart declaration:
//   flutter/packages/flutter/test/painting/mocks_for_image_cache.dart
//   flutter/packages/flutter/test/painting/no_op_codec.dart
//   flutter/packages/flutter/test/painting/fake_codec.dart
//   flutter/packages/flutter/test/painting/common_matchers.dart

namespace Plumix.Tests;

internal static partial class DartTestKit
{
    /// <summary>The points inside common_matchers.dart's <c>isUnitCircle</c>.</summary>
    internal static readonly Offset[] UnitCircleIncludes =
    [
        new Offset(-0.6035617555492896, 0.2230970398703236),
        new Offset(-0.7738478165627277, 0.5640447581420576),
        new Offset(-0.46090034164788385, -0.692017006684612),
        new Offset(-0.2138540316101296, -0.09997005339529785),
        new Offset(-0.46919827227410416, 0.29581721423767027),
        new Offset(-0.43628713652733153, 0.5065324817995975),
        Offset.Zero,
        new Offset(0.49296904381712725, -0.5922438805080081),
        new Offset(0.2901141594861445, -0.3181478162967859),
        new Offset(0.45229946324502146, 0.4324593232323706),
        new Offset(0.11827752132593572, 0.806442226027837),
        new Offset(0.8854165569581154, -0.08604230149167624),
    ];

    /// <summary>The points outside common_matchers.dart's <c>isUnitCircle</c>.</summary>
    internal static readonly Offset[] UnitCircleExcludes =
    [
        new Offset(-100.0, -100.0),
        new Offset(-100.0, 100.0),
        new Offset(-1.1104403014186688, -1.1234939207590569),
        new Offset(-1.1852827482514838, -0.5029551986333607),
        new Offset(-1.0253256532179804, -0.02034402043932526),
        new Offset(-1.4488532714237397, 0.4948740308904742),
        new Offset(-1.03142206223176, 0.81070400258819),
        new Offset(-1.006747917852356, 1.3712062218039343),
        new Offset(-0.5241429900291878, -1.2852518410112541),
        new Offset(-0.8879593765104428, -0.9999680025850874),
        new Offset(-0.9120835110799488, -0.4361605900585557),
        new Offset(-0.8184877240407303, 1.1202520775469589),
        new Offset(-0.15746058420492282, -1.1905035795387513),
        new Offset(-0.11519948876183506, 1.3848147258237393),
        new Offset(0.0035741796943844495, -1.3383908620447724),
        new Offset(0.34408827443814394, 1.4514436242950461),
        new Offset(0.709487222145941, -1.3468012918181573),
        new Offset(0.6287522653614315, -0.8315879623940617),
        new Offset(0.9716071801865485, 0.24311969613525442),
        new Offset(0.7632982576031955, 0.8329765574976169),
        new Offset(0.9923766847309081, 1.0592617071813715),
        new Offset(1.2696730082820435, -1.0353385446957046),
        new Offset(1.4266154921521208, -0.8382633931857755),
        new Offset(1.298035226938996, -0.11544603567954526),
        new Offset(1.4143230992455558, 0.10842501221141165),
        new Offset(1.465352952354424, 0.6999947490821032),
        new Offset(1.0462985816010146, 1.3874230508561505),
        new Offset(100.0, -100.0),
        new Offset(100.0, 100.0),
    ];

    internal static Codec CreateNoOpCodec() => new NoOpCodec();

    internal static Task<Codec> NoOpDecoderBufferCallback(
        ImmutableBuffer buffer,
        TargetImageSizeCallback? getTargetSize = null) => Task.FromResult<Codec>(new NoOpCodec());

    /// <summary>The first image of the stream; the listener that waited for it is gone again.</summary>
    internal static Task<ImageInfo> ExtractOneFrame(ImageStream stream)
    {
        var completer = new TaskCompletionSource<ImageInfo>();
        ImageStreamListener listener = null!;
        listener = new ImageStreamListener((image, _) =>
        {
            completer.SetResult(image);
            stream.RemoveListener(listener);
        });
        stream.AddListener(listener);
        return completer.Task;
    }

    private sealed class NoOpCodec : Codec
    {
        public override int FrameCount => throw new NotImplementedException();

        public override int RepetitionCount => throw new NotImplementedException();

        public override Task<FrameInfo> GetNextFrame() => throw new NotImplementedException();

        public override void Dispose()
        {
        }
    }

    internal sealed class FakeCodec : Codec
    {
        private readonly List<FrameInfo> _frameInfos;
        private int _nextFrame;

        private FakeCodec(int frameCount, int repetitionCount, List<FrameInfo> frameInfos)
        {
            FrameCount = frameCount;
            RepetitionCount = repetitionCount;
            _frameInfos = frameInfos;
        }

        public override int FrameCount { get; }

        public override int RepetitionCount { get; }

        public int NumFramesAsked { get; private set; }

        /// <summary>Creates a codec from encoded image data.</summary>
        public static FakeCodec FromData(byte[] data)
        {
            using Codec codec = ImageDecoding.InstantiateImageCodec(data).Await();
            List<FrameInfo> frames = [];
            for (int i = 0; i < codec.FrameCount; i += 1)
            {
                frames.Add(codec.GetNextFrame().Await());
            }

            return new FakeCodec(codec.FrameCount, codec.RepetitionCount, frames);
        }

        public override Task<FrameInfo> GetNextFrame()
        {
            NumFramesAsked += 1;
            FrameInfo result = _frameInfos[_nextFrame];
            _nextFrame = (_nextFrame + 1) % FrameCount;
            return Task.FromResult(result);
        }

        public override void Dispose()
        {
        }
    }

    internal sealed class TestImageInfo(int value, RasterImage image, double scale = 1.0, string? debugLabel = null)
        : ImageInfo(image, scale, debugLabel)
    {
        public int Value { get; } = value;

        public override string ToString() => $"TestImageInfo({Value})";

        public override ImageInfo Clone() => new TestImageInfo(Value, Image.Clone(), Scale, DebugLabel);

        public override int GetHashCode() => HashCode.Combine(Value, Image, Scale, DebugLabel);

        public override bool Equals(object? obj) =>
            obj is TestImageInfo other
            && other.Value == Value
            && other.Image.IsCloneOf(Image)
            && other.Scale.Equals(Scale)
            && other.DebugLabel == DebugLabel;
    }

    /// <summary>
    /// mocks_for_image_cache.dart's <c>TestImageProvider</c>; image_test_utils.dart's is
    /// <see cref="DartTestImageProvider"/>.
    /// </summary>
    internal class TestKeyImageProvider(int key, int imageValue, RasterImage image) : ImageProvider<int>
    {
        public int Key { get; } = key;

        public int ImageValue { get; } = imageValue;

        public RasterImage Image { get; } = image;

        public override ValueTask<int> ObtainKey(ImageConfiguration configuration) => ValueTask.FromResult(Key);

        protected override ImageStreamCompleter LoadImage(int key, ImageDecoderCallback decode) =>
            new OneFrameImageStreamCompleter(
                Task.FromResult<ImageInfo>(new TestImageInfo(ImageValue, image: Image.Clone())));

        public override string ToString() => $"TestImageProvider({Key}, {ImageValue})";
    }

    internal sealed class FailingTestImageProvider(int key, int imageValue, RasterImage image)
        : TestKeyImageProvider(key, imageValue, image)
    {
        protected override ImageStreamCompleter LoadImage(int key, ImageDecoderCallback decode) =>
            new OneFrameImageStreamCompleter(
                Task.FromException<ImageInfo>(new InvalidOperationException("loading failed!")));
    }

    internal sealed class ErrorImageProvider : ImageProvider<ErrorImageProvider>
    {
        protected override ImageStreamCompleter LoadImage(ErrorImageProvider key, ImageDecoderCallback decode) =>
            throw new UnreachableException();

        public override ValueTask<ErrorImageProvider> ObtainKey(ImageConfiguration configuration) =>
            ValueTask.FromResult(this);
    }

    internal sealed class ObtainKeyErrorImageProvider : ImageProvider<ObtainKeyErrorImageProvider>
    {
        protected override ImageStreamCompleter LoadImage(
            ObtainKeyErrorImageProvider key,
            ImageDecoderCallback decode) => throw new UnreachableException();

        public override ValueTask<ObtainKeyErrorImageProvider> ObtainKey(ImageConfiguration configuration) =>
            throw new UnreachableException();
    }

    internal sealed class LoadErrorImageProvider : ImageProvider<LoadErrorImageProvider>
    {
        protected override ImageStreamCompleter LoadImage(LoadErrorImageProvider key, ImageDecoderCallback decode) =>
            throw new UnreachableException();

        public override ValueTask<LoadErrorImageProvider> ObtainKey(ImageConfiguration configuration) =>
            ValueTask.FromResult(this);
    }

    internal sealed class LoadErrorCompleterImageProvider : ImageProvider<LoadErrorCompleterImageProvider>
    {
        protected override ImageStreamCompleter LoadImage(
            LoadErrorCompleterImageProvider key,
            ImageDecoderCallback decode) =>
            new OneFrameImageStreamCompleter(Task.FromException<ImageInfo>(new UnreachableException()));

        public override ValueTask<LoadErrorCompleterImageProvider> ObtainKey(ImageConfiguration configuration) =>
            ValueTask.FromResult(this);
    }

    internal sealed class TestImageStreamCompleter : ImageStreamCompleter
    {
        public void TestSetImage(RasterImage image) => SetImage(new ImageInfo(image: image));
    }

    /// <summary>
    /// flutter_test's <c>expectAsync1</c>: the test fails when the callback was not called
    /// <paramref name="count"/> times by its end.
    /// </summary>
    internal static Action<T> ExpectAsync1<T>(Action<T> callback, int count = 1)
    {
        int calls = 0;
        UpstreamDartTestBase.AddTearDown(() =>
        {
            EventLoopPump.SpinUntil(() => calls >= count);
            Assert.Equal(count, calls);
        });
        return value =>
        {
            calls++;
            callback(value);
        };
    }
}
