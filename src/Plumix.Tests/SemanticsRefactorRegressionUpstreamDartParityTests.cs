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

// Dart parity source: flutter/packages/flutter/test/widgets/semantics_refactor_regression_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SemanticsRefactorRegressionUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "finder does not return dirty semantics nodes")]
    public void FinderDoesNotReturnDirtySemanticsNodes()
    {
        using FrameworkDartTester tester = CreateTester();
        var key1 = new UniqueKey();
        var key2 = new UniqueKey();
        const string label = "label";
        // not merged
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                key: key1,
                label: label,
                container: true,
                child: new Semantics(
                    key: key2,
                    label: label,
                    container: true,
                    child: new SizedBox(width: 100.0, height: 100.0)))));

        Finds.NWidgets(Find.BySemanticsLabel(label), 2);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                key: key1,
                container: true,
                child: new Semantics(key: key2, label: label, child: new SizedBox(width: 100.0, height: 100.0)))));
        Finds.OneWidget(Find.BySemanticsLabel(label));
    }
}
