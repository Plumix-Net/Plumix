using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using Path = Plumix.UI.Path;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/gestures/hit_test_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class HitTestUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "wrapped HitTestResult gets HitTestEntry added to wrapping HitTestResult")]
    public void WrappedHitTestResultGetsHitTestEntryAddedToWrappingHitTestResult()
    {
        var entry1 = new HitTestEntry(new DummyHitTestTarget());
        var entry2 = new HitTestEntry(new DummyHitTestTarget());
        var entry3 = new HitTestEntry(new DummyHitTestTarget());
        var transform = Matrix4.TranslationValues(40.0, 150.0, 0.0);

        var wrapped = new MyHitTestResult();
        wrapped.PublicPushTransform(transform);
        wrapped.Add(entry1);
        Assert.Equal((HitTestEntry[])[entry1], wrapped.Path);
        Assert.Equal(transform, entry1.Transform);

        var wrapping = HitTestResult.Wrap(wrapped);
        Assert.Equal((HitTestEntry[])[entry1], wrapping.Path);
        Assert.Same(wrapped.Path, wrapping.Path);

        wrapping.Add(entry2);
        Assert.Equal((HitTestEntry[])[entry1, entry2], wrapping.Path);
        Assert.Equal((HitTestEntry[])[entry1, entry2], wrapped.Path);
        Assert.Equal(transform, entry2.Transform);

        wrapped.Add(entry3);
        Assert.Equal((HitTestEntry[])[entry1, entry2, entry3], wrapping.Path);
        Assert.Equal((HitTestEntry[])[entry1, entry2, entry3], wrapped.Path);
        Assert.Equal(transform, entry3.Transform);
    }

    [Fact(DisplayName = "HitTestResult should correctly push and pop transforms")]
    public void HitTestResultShouldCorrectlyPushAndPopTransforms()
    {
        Matrix4? CurrentTransform(HitTestResult targetResult)
        {
            var entry = new HitTestEntry(new DummyHitTestTarget());
            targetResult.Add(entry);
            return entry.Transform;
        }

        var result = new MyHitTestResult();

        var m1 = Matrix4.TranslationValues(10.0, 20.0, 0.0);
        var m2 = Matrix4.RotationZ(1.0);
        var m3 = Matrix4.Diagonal3Values(1.1, 1.2, 1.0);

        result.PublicPushTransform(m1);
        Assert.Equal(m1, CurrentTransform(result));

        result.PublicPushTransform(m2);
        Assert.Equal(m2.Multiplied(m1), CurrentTransform(result));
        Assert.Equal(m2.Multiplied(m1), CurrentTransform(result));
        // Test repeated add
        // The `wrapped` is wrapped at [m1, m2]
        var wrapped = MyHitTestResult.Wrap(result);
        Assert.Equal(m2.Multiplied(m1), CurrentTransform(wrapped));

        result.PublicPushTransform(m3);
        // ignore: avoid_dynamic_calls
        Assert.Equal(m3.Multiplied(m2).Multiplied(m1), CurrentTransform(result));
        // ignore: avoid_dynamic_calls
        Assert.Equal(m3.Multiplied(m2).Multiplied(m1), CurrentTransform(wrapped));

        result.PublicPopTransform();
        result.PublicPopTransform();
        Assert.Equal(m1, CurrentTransform(result));

        result.PublicPopTransform();
        result.PublicPushTransform(m3);
        Assert.Equal(m3, CurrentTransform(result));

        result.PublicPushTransform(m2);
        Assert.Equal(m2.Multiplied(m3), CurrentTransform(result));
    }

    [Fact(DisplayName = "HitTestResult should correctly push and pop offsets")]
    public void HitTestResultShouldCorrectlyPushAndPopOffsets()
    {
        Matrix4? CurrentTransform(HitTestResult targetResult)
        {
            var entry = new HitTestEntry(new DummyHitTestTarget());
            targetResult.Add(entry);
            return entry.Transform;
        }

        var result = new MyHitTestResult();

        var m1 = Matrix4.RotationZ(1.0);
        var m2 = Matrix4.Diagonal3Values(1.1, 1.2, 1.0);
        var o3 = new Offset(10.0, 20.0);
        var m3 = Matrix4.TranslationValues(o3.Dx, o3.Dy, 0.0);

        // Test pushing offset as the first element
        result.PublicPushOffset(o3);
        Assert.Equal(m3, CurrentTransform(result));
        result.PublicPopTransform();

        result.PublicPushOffset(o3);
        result.PublicPushTransform(m1);
        Assert.Equal(m1.Multiplied(m3), CurrentTransform(result));
        Assert.Equal(m1.Multiplied(m3), CurrentTransform(result));
        // Test repeated add
        // The `wrapped` is wrapped at [m1, m2]
        var wrapped = MyHitTestResult.Wrap(result);
        Assert.Equal(m1.Multiplied(m3), CurrentTransform(wrapped));

        result.PublicPushTransform(m2);
        // ignore: avoid_dynamic_calls
        Assert.Equal(m2.Multiplied(m1).Multiplied(m3), CurrentTransform(result));
        // ignore: avoid_dynamic_calls
        Assert.Equal(m2.Multiplied(m1).Multiplied(m3), CurrentTransform(wrapped));

        result.PublicPopTransform();
        result.PublicPopTransform();
        result.PublicPopTransform();
        Assert.Equal(Matrix4.Identity(), CurrentTransform(result));

        result.PublicPushTransform(m2);
        result.PublicPushOffset(o3);
        result.PublicPushTransform(m1);

        // ignore: avoid_dynamic_calls
        Assert.Equal(m1.Multiplied(m3).Multiplied(m2), CurrentTransform(result));

        result.PublicPopTransform();

        Assert.Equal(m3.Multiplied(m2), CurrentTransform(result));
    }

    private sealed class DummyHitTestTarget : IHitTestTarget
    {
        public void HandleEvent(PointerEvent @event, HitTestEntry entry)
        {
        }
    }

    private sealed class MyHitTestResult : HitTestResult
    {
        public MyHitTestResult()
        {
        }

        public MyHitTestResult /* .wrap */(HitTestResult result) : base(result: result)
        {
        }

        public void PublicPushTransform(Matrix4 transform) => PushTransform(transform);

        public void PublicPushOffset(Offset offset) => PushOffset(offset);

        public void PublicPopTransform() => PopTransform();
    }
}
