using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestUtils;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/tab_controller_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class TabControllerUpstreamDartParityTests : UpstreamDartTestBase
{
    [DebugOnlyFact(DisplayName = "$TabController dispatches creation in constructor.")]
    public void TabControllerDispatchesCreationInConstructor()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.Equal(
            ["Created", "Disposed"],
            MemoryEvents<TabController>(() => new TabController(length: 1, vsync: new TestVSync()).Dispose()));
    }
}
