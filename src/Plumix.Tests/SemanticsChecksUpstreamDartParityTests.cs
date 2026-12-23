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

// Dart parity source: flutter/packages/flutter/test/widgets/semantics_checks_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SemanticsChecksUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "expandable success case, no actions")]
    public void SuccessCaseNoActions()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Semantics(expanded: false, child: new SizedBox()));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "expandable success case, collapsed with expand action")]
    public void SuccessCaseCollapsedWithExpandAction()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Semantics(expanded: false, onExpand: () => { }, child: new SizedBox()));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "expandable success case, expanded with collapse action")]
    public void SuccessCaseExpandedWithCollapseAction()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Semantics(expanded: true, onCollapse: () => { }, child: new SizedBox()));
        Assert.Null(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "expandable failure case, both expand and collapse actions are set")]
    public void FailureCaseBothExpandAndCollapseActionsAreSet()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Semantics(
            expanded: false,
            onExpand: () => { },
            onCollapse: () => { },
            child: new SizedBox()));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.Equal(
            "An expandable node cannot have both expand and collapse actions set at the same time.",
            error.Message);
    }

    [DebugOnlyFact(DisplayName = "expandable failure case, expanded with expand action")]
    public void FailureCaseExpandedWithExpandAction()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Semantics(expanded: true, onExpand: () => { }, child: new SizedBox()));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.Equal("An expanded node cannot have an expand action.", error.Message);
    }

    [DebugOnlyFact(DisplayName = "expandable failure case, collapsed with collapse action")]
    public void FailureCaseCollapsedWithCollapseAction()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Semantics(expanded: false, onCollapse: () => { }, child: new SizedBox()));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.Equal("A collapsed node cannot have a collapse action.", error.Message);
    }
}
