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

// Dart parity source: flutter/packages/flutter/test/rendering/non_normalized_constraints_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class NonNormalizedConstraintsUpstreamDartParityTests : UpstreamDartTestBase
{
    [DebugOnlyFact(DisplayName = "Stack parsing in non-normalized constraints error")]
    public void StackParsingInNonNormalizedConstraintsError()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Foo(child: new Placeholder()), duration: TimeSpan.Zero, phase: EnginePhase.Layout);
        object? exception = tester.TakeException();
        string text = exception!.ToString()!;
        Assert.Contains("BoxConstraints has non-normalized width constraints.", text);
        Assert.Contains(
            "which probably computed the invalid constraints in question:\n" + "  RenderFoo.PerformLayout (",
            text);
        Assert.Contains("NonNormalizedConstraintsUpstreamDartParityTests.cs:", text);
    }

    private sealed class RenderFoo : RenderShiftedBox
    {
        public RenderFoo(RenderBox? child = null) : base(child)
        {
        }

        protected override void PerformLayout()
        {
            Child?.Layout(new BoxConstraints(MinWidth: 100.0, MaxWidth: 50.0));
        }
    }

    private sealed class Foo : SingleChildRenderObjectWidget
    {
        public Foo(Key? key = null, Widget? child = null) : base(key: key, child: child)
        {
        }

        public override RenderFoo CreateRenderObject(BuildContext context)
        {
            return new RenderFoo();
        }
    }
}
