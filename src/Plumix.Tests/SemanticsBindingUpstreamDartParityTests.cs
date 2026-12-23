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

// Dart parity source: flutter/packages/flutter/test/semantics/semantics_binding_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SemanticsBindingUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Listeners are called when semantics are turned on with ensureSemantics")]
    public void ListenersAreCalledWhenSemanticsAreTurnedOnWithEnsureSemantics()
    {
        using FrameworkDartTester tester = CreateTester(semanticsEnabled: false);
        Assert.False(SemanticsBinding.Instance.SemanticsEnabled);

        List<bool> status = [];
        void Listener()
        {
            status.Add(SemanticsBinding.Instance.SemanticsEnabled);
        }

        SemanticsBinding.Instance.AddSemanticsEnabledListener(Listener);
        Assert.False(SemanticsBinding.Instance.SemanticsEnabled);

        SemanticsHandle handle1 = SemanticsBinding.Instance.EnsureSemantics();
        Assert.True(status.Single());
        Assert.True(SemanticsBinding.Instance.SemanticsEnabled);
        status.Clear();

        SemanticsHandle handle2 = SemanticsBinding.Instance.EnsureSemantics();
        Assert.Empty(status);
        // Listener didn't fire again.
        Assert.True(SemanticsBinding.Instance.SemanticsEnabled);

        Assert.False(PlatformDispatcher.Instance.SemanticsEnabled);
        PlatformDispatcher.Instance.UpdateSemanticsEnabled(true);
        Assert.True(PlatformDispatcher.Instance.SemanticsEnabled);
        PlatformDispatcher.Instance.UpdateSemanticsEnabled(false);
        Assert.False(PlatformDispatcher.Instance.SemanticsEnabled);
        Assert.Empty(status);
        // Listener didn't fire again.
        Assert.True(SemanticsBinding.Instance.SemanticsEnabled);

        handle1.Dispose();
        Assert.Empty(status);
        // Listener didn't fire.
        Assert.True(SemanticsBinding.Instance.SemanticsEnabled);

        handle2.Dispose();
        Assert.False(status.Single());
        Assert.False(SemanticsBinding.Instance.SemanticsEnabled);
    }

    [Fact(DisplayName = "Listeners are called when semantics are turned on by platform")]
    public void ListenersAreCalledWhenSemanticsAreTurnedOnByPlatform()
    {
        using FrameworkDartTester tester = CreateTester(semanticsEnabled: false);
        Assert.False(SemanticsBinding.Instance.SemanticsEnabled);

        List<bool> status = [];
        void Listener()
        {
            status.Add(SemanticsBinding.Instance.SemanticsEnabled);
        }

        SemanticsBinding.Instance.AddSemanticsEnabledListener(Listener);
        Assert.False(SemanticsBinding.Instance.SemanticsEnabled);

        PlatformDispatcher.Instance.UpdateSemanticsEnabled(true);
        Assert.True(status.Single());
        Assert.True(SemanticsBinding.Instance.SemanticsEnabled);
        status.Clear();

        SemanticsHandle handle = SemanticsBinding.Instance.EnsureSemantics();
        handle.Dispose();
        Assert.Empty(status);
        // Listener didn't fire.
        Assert.True(SemanticsBinding.Instance.SemanticsEnabled);

        PlatformDispatcher.Instance.UpdateSemanticsEnabled(false);
        Assert.False(status.Single());
        Assert.False(SemanticsBinding.Instance.SemanticsEnabled);
    }

    [Fact(DisplayName = "SemanticsBinding.ensureSemantics triggers creation of semantics owner.")]
    public void SemanticsBindingEnsureSemanticsTriggersCreationOfSemanticsOwner()
    {
        using FrameworkDartTester tester = CreateTester(semanticsEnabled: false);
        Assert.False(SemanticsBinding.Instance.SemanticsEnabled);
        Assert.Null(tester.Binding.PipelineOwner.SemanticsOwner);

        SemanticsHandle handle = SemanticsBinding.Instance.EnsureSemantics();
        Assert.True(SemanticsBinding.Instance.SemanticsEnabled);
        Assert.NotNull(tester.Binding.PipelineOwner.SemanticsOwner);

        handle.Dispose();
        Assert.False(SemanticsBinding.Instance.SemanticsEnabled);
        Assert.Null(tester.Binding.PipelineOwner.SemanticsOwner);
    }
}
