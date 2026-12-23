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

// Dart parity source: flutter/packages/flutter/test/widgets/absorb_pointer_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class AbsorbPointerUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "AbsorbPointer semantics drops semantics when its ignoreSemantics is true")]
    public void DropsSemanticsWhenItsIgnoreSemanticsIsTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var key = new UniqueKey();
        tester.PumpWidget(new TestWidgetsApp(home: new AbsorbPointer(
            ignoringSemantics: true,
            child: new TestButton(key: key, onPressed: () => { }, child: new Text("button")))));
        Assert.False(semantics.IncludesNodeWith(label: "button"));
        semantics.Dispose();
    }

    [Fact(DisplayName = "AbsorbPointer semantics ignores user interactions")]
    public void IgnoresUserInteractions()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new UniqueKey();
        tester.PumpWidget(new TestWidgetsApp(home: new AbsorbPointer(child: new TestButton(
            key: key,
            onPressed: () => { },
            child: new Text("button")))));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key)),
            SemanticsMatchers.MatchesSemantics(
                label: "button",
                isButton: true,
                isFocusable: true,
                hasEnabledState: true,
                isEnabled: true));
    }
}
