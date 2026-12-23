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

// Dart parity source: flutter/packages/flutter/test/widgets/semantics_zero_surface_size_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SemanticsZeroSurfaceSizeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "has only root node if surface size is 0x0")]
    public void HasOnlyRootNodeIfSurfaceSizeIs0x0()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new Semantics(selected: true));

        semantics.ExpectHasSemantics(
            new TestSemantics(
                id: 0,
                rect: Rect.FromLTRB(0.0, 0.0, 2400.0, 1800.0),
                children:
                [
                    new TestSemantics(
                        id: 1,
                        rect: Rect.FromLTRB(0.0, 0.0, 800.0, 600.0),
                        flags: SemanticsFlags.HasSelectedState | SemanticsFlags.IsSelected),
                ]),
            ignoreTransform: true);

        tester.Binding.SetSurfaceSize(Size.Zero);
        tester.PumpAndSettle();

        semantics.ExpectHasSemantics(new TestSemantics(id: 0, rect: Rect.Zero), ignoreTransform: true);

        tester.Binding.SetSurfaceSize(null);
        semantics.Dispose();
    }
}
