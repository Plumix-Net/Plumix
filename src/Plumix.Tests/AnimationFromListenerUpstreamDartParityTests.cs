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

// Dart parity source: flutter/packages/flutter/test/animation/animation_from_listener_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class AnimationFromListenerUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Animation created from ValueListenable")]
    public void AnimationCreatedFromValueListenable()
    {
        var listenable = new ValueNotifier<double>(0.0);
        var animation = Animation<double>.FromValueListenable(listenable);

        Assert.Equal(AnimationStatus.Forward, animation.Status);
        Assert.Equal(0.0, animation.Value);

        listenable.Value = 1.0;

        Assert.Equal(1.0, animation.Value);

        bool listenerCalled = false;
        void Listener()
        {
            listenerCalled = true;
        }

        animation.AddListener(Listener);

        listenable.Value = 0.5;

        Assert.True(listenerCalled);
        listenerCalled = false;

        animation.RemoveListener(Listener);

        listenable.Value = 0.2;
        Assert.False(listenerCalled);
    }

    [Fact(DisplayName = "Animation created from ValueListenable can transform value")]
    public void AnimationCreatedFromValueListenableCanTransformValue()
    {
        var listenable = new ValueNotifier<double>(0.0);
        var animation = Animation<double>.FromValueListenable(listenable, transformer: input => input / 10.0);

        Assert.Equal(AnimationStatus.Forward, animation.Status);
        Assert.Equal(0.0, animation.Value);

        listenable.Value = 10.0;

        Assert.Equal(1.0, animation.Value);
    }

    [Fact(DisplayName = "Animation created from ValueListenable can be transformed via drive")]
    public void AnimationCreatedFromValueListenableCanBeTransformedViaDrive()
    {
        var listenable = new ValueNotifier<double>(0.0);
        var animation = Animation<double>.FromValueListenable(listenable);
        Animation<Offset> offset = animation.Drive(Animatable<Offset>.FromCallback(value => new Offset(0.0, value)));

        Assert.Equal(Offset.Zero, offset.Value);
        Assert.Equal(AnimationStatus.Forward, offset.Status);

        listenable.Value = 10.0;

        Assert.Equal(new Offset(0.0, 10.0), offset.Value);

        bool listenerCalled = false;
        void Listener()
        {
            listenerCalled = true;
        }

        offset.AddListener(Listener);

        listenable.Value = 0.5;

        Assert.True(listenerCalled);
        listenerCalled = false;

        offset.RemoveListener(Listener);

        listenable.Value = 0.2;
        Assert.False(listenerCalled);
    }
}
