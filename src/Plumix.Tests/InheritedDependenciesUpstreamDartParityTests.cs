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

// Dart parity source: flutter/packages/flutter/test/widgets/inherited_dependencies_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class InheritedDependenciesUpstreamDartParityTests : UpstreamDartTestBase
{
    [DebugOnlyFact(DisplayName = "InheritedWidget dependencies show up in diagnostic properties")]
    public void InheritedWidgetDependenciesShowUpInDiagnosticProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new Directionality(
            key: key,
            textDirection: TextDirection.Ltr,
            child: new Builder(builder: context =>
            {
                Directionality.Of(context);
                return new SizedBox();
            })));
        var element = (InheritedElement)key.CurrentContext!;
        Assert.Equal(
            "Directionality-[GlobalKey#00000](textDirection: ltr)\n"
                + "└Builder(dependencies: [Directionality-[GlobalKey#00000]])\n"
                + " └SizedBox(renderObject: RenderConstrainedBox#00000)\n",
            FrameworkDartTester.IgnoringHashCodes(element.ToStringDeep(minLevel: DiagnosticLevel.Info)));

        tester.PumpWidget(new Directionality(
            key: key,
            textDirection: TextDirection.Rtl,
            child: new Builder(builder: context =>
            {
                Directionality.Of(context);
                return new SizedBox();
            })));
        Assert.Equal(
            "Directionality-[GlobalKey#00000](textDirection: rtl)\n"
                + "└Builder(dependencies: [Directionality-[GlobalKey#00000]])\n"
                + " └SizedBox(renderObject: RenderConstrainedBox#00000)\n",
            FrameworkDartTester.IgnoringHashCodes(element.ToStringDeep(minLevel: DiagnosticLevel.Info)));
    }
}
