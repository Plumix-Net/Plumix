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

// Dart parity source: flutter/packages/flutter/test/semantics/semantics_binding_set_semantics_tree_enabled_test.dart
// (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SemanticsBindingSetSemanticsTreeEnabledUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "SemanticsHandle ensureSemantics calls setSemanticsTreeEnabled")]
    public void SemanticsHandleEnsureSemanticsCallsSetSemanticsTreeEnabled()
    {
        SemanticsBinding binding = SemanticsBinding.Instance;
        Assert.False(PlatformDispatcher.Instance.SemanticsTreeEnabled);
        SemanticsHandle handle = binding.EnsureSemantics();
        Assert.True(PlatformDispatcher.Instance.SemanticsTreeEnabled);
        handle.Dispose();
        Assert.False(PlatformDispatcher.Instance.SemanticsTreeEnabled);
    }
}
