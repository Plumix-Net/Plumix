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

// Dart parity source: flutter/packages/flutter/test/widgets/simple_semantics_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SimpleSemanticsUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Simple tree is simple")]
    public void SimpleTreeIsSimple()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new Center(child: new Text("Hello!", textDirection: TextDirection.Ltr)));

        semantics.ExpectHasSemantics(TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(
                    id: 1,
                    label: "Hello!",
                    textDirection: TextDirection.Ltr,
                    rect: Rect.FromLTRB(0.0, 0.0, 84.0, 14.0),
                    transform: Matrix4.TranslationValues(358.0, 293.0, 0.0)),
            ]));

        semantics.Dispose();
    }

    [Fact(DisplayName = "Simple tree is simple - WidgetsApp")]
    public void SimpleTreeIsSimpleWidgetsApp()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new Semantics(
            label: "Hello!",
            child: new SizedBox(width: 10.0, height: 10.0)))));

        semantics.ExpectHasSemantics(TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(
                    id: 1,
                    rect: Rect.FromLTWH(0.0, 0.0, 800.0, 600.0),
                    children:
                    [
                        new TestSemantics(
                            id: 2,
                            rect: Rect.FromLTWH(0.0, 0.0, 800.0, 600.0),
                            children:
                            [
                                new TestSemantics(
                                    id: 3,
                                    label: "Hello!",
                                    textDirection: TextDirection.Ltr,
                                    rect: Rect.FromLTRB(0.0, 0.0, 10.0, 10.0),
                                    transform: Matrix4.TranslationValues(395.0, 295.0, 0.0)),
                            ]),
                    ]),
            ]));

        semantics.Dispose();
    }
}
