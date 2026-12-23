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

// Dart parity source: flutter/packages/flutter/test/widgets/semantics_keep_alive_offstage_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SemanticsKeepAliveOffstageUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Un-layouted RenderObject in keep alive offstage area do not crash semantics compiler")]
    public void UnLayoutedRenderObjectInKeepAliveOffstageAreaDoNotCrashSemanticsCompiler()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/20313.
        var semantics = new SemanticsTester(tester);

        const string initialLabel = "Foo";
        const double bottomScrollOffset = 3000.0;

        var controller = new ScrollController(initialScrollOffset: bottomScrollOffset);

        tester.PumpWidget(BuildTestWidget(extraPadding: false, text: initialLabel, controller: controller));
        tester.PumpAndSettle();

        // The ProblemWidget has been instantiated (it is on screen).
        Assert.Equal(1, tester.WidgetList<Widget>(Find.WidgetWithText(typeof(ProblemWidget), initialLabel)).Count());
        semantics.ExpectIncludesNodeWith(label: initialLabel);

        controller.JumpTo(0.0);
        tester.PumpAndSettle();

        // The ProblemWidget is not on screen...
        Assert.Equal(0, tester.WidgetList<Widget>(Find.WidgetWithText(typeof(ProblemWidget), initialLabel)).Count());
        // ... but still in the tree as offstage.
        Assert.Equal(
            1,
            tester.WidgetList<Widget>(Find.WidgetWithText(typeof(ProblemWidget), initialLabel, skipOffstage: false))
                .Count());
        Assert.False(semantics.IncludesNodeWith(label: initialLabel));

        // Introduce a new Padding widget to offstage subtree that will not get its
        // size calculated because it's offstage.
        tester.PumpWidget(BuildTestWidget(extraPadding: true, text: initialLabel, controller: controller));
        RenderPadding renderPadding = tester.RenderObject<RenderPadding>(Find.ByKey(
            PaddingWidget,
            skipOffstage: false));
        Assert.False(renderPadding.HasSize);
        Assert.False(semantics.IncludesNodeWith(label: initialLabel));

        // Change the semantics of the offstage ProblemWidget without crashing.
        const string newLabel = "Bar";
        Assert.NotEqual(initialLabel, newLabel);
        tester.PumpWidget(BuildTestWidget(extraPadding: true, text: newLabel, controller: controller));

        // The label has changed.
        Assert.Equal(
            0,
            tester.WidgetList<Widget>(Find.WidgetWithText(typeof(ProblemWidget), initialLabel, skipOffstage: false))
                .Count());
        Assert.Equal(
            1,
            tester.WidgetList<Widget>(Find.WidgetWithText(typeof(ProblemWidget), newLabel, skipOffstage: false))
                .Count());
        Assert.False(semantics.IncludesNodeWith(label: initialLabel));
        Assert.False(semantics.IncludesNodeWith(label: newLabel));

        // Bringing the offstage node back on the screen produces correct semantics tree.
        controller.JumpTo(bottomScrollOffset);
        tester.PumpAndSettle();

        Assert.Equal(0, tester.WidgetList<Widget>(Find.WidgetWithText(typeof(ProblemWidget), initialLabel)).Count());
        Assert.Equal(1, tester.WidgetList<Widget>(Find.WidgetWithText(typeof(ProblemWidget), newLabel)).Count());
        Assert.False(semantics.IncludesNodeWith(label: initialLabel));
        semantics.ExpectIncludesNodeWith(label: newLabel);

        semantics.Dispose();
    }

    private static readonly Key PaddingWidget = new LabeledGlobalKey<State>(null);

    private static Widget BuildTestWidget(bool extraPadding, string text, ScrollController controller)
    {
        return new TestWidgetsApp(home: new Column(
            children:
            [
                new Expanded(child: new Container()),
                new SizedBox(
                    height: 500.0,
                    child: new ListView(
                        controller: controller,
                        children:
                        [
                            .. Enumerable.Range(0, 10).Select(i => new Container(
                                color: i % 2 == 0 ? new Color(0xFFFF0000) : new Color(0xFF0000FF),
                                height: 250.0,
                                child: new Text($"Item {i}"))),
                            new ProblemWidget(extraPadding: extraPadding, text: text),
                        ])),
                new Expanded(child: new Container()),
            ]));
    }

    private sealed class ProblemWidget : StatefulWidget
    {
        public bool ExtraPadding { get; }

        public string Text { get; }

        public ProblemWidget(bool extraPadding, string text, Key? key = null) : base(key: key)
        {
            ExtraPadding = extraPadding;
            Text = text;
        }

        public override State CreateState() => new ProblemWidgetState();
    }

    private sealed class ProblemWidgetState : AutomaticKeepAliveClientMixin<ProblemWidget>
    {
        public override Widget Build(BuildContext context)
        {
            base.Build(context);
            Widget child = new Semantics(container: true, child: new Text(Widget.Text));
            if (Widget.ExtraPadding)
            {
                child = new Semantics(
                    container: true,
                    child: new Padding(key: PaddingWidget, insets: EdgeInsets.All(20.0), child: child));
            }
            return child;
        }

        protected override bool WantKeepAlive => true;
    }
}
