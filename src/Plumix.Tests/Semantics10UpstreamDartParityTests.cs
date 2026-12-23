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

// Dart parity source: flutter/packages/flutter/test/widgets/semantics_10_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class Semantics10UpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName =
        "can cease to be semantics boundary after markNeedsSemanticsUpdate() has already been called once")]
    public void CanCeaseToBeSemanticsBoundaryAfterMarkNeedsSemanticsUpdateHasAlreadyBeenCalledOn()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(BuildTestWidgets(excludeSemantics: false, label: "label", isSemanticsBoundary: true));

        // The following should not trigger an assert.
        tester.PumpWidget(BuildTestWidgets(
            excludeSemantics: true,
            label: "label CHANGED",
            isSemanticsBoundary: false));

        semantics.Dispose();
    }

    private static Widget BuildTestWidgets(bool excludeSemantics, string label, bool isSemanticsBoundary)
    {
        return new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                label: "container",
                container: true,
                child: new ExcludeSemantics(
                    excluding: excludeSemantics,
                    child: new TestWidget(
                        label: label,
                        isSemanticBoundary: isSemanticsBoundary,
                        child: new Column(
                            children: [new Semantics(label: "child1"), new Semantics(label: "child2")])))));
    }

    private sealed class TestWidget : SingleChildRenderObjectWidget
    {
        public string Label { get; }

        public bool IsSemanticBoundary { get; }

        public TestWidget(Widget child, string label, bool isSemanticBoundary, Key? key = null) : base(key: key,
            child: child)
        {
            Label = label;
            IsSemanticBoundary = isSemanticBoundary;
        }

        public override RenderTest CreateRenderObject(BuildContext context)
        {
            return new RenderTest() { Label = Label, IsSemanticBoundary = IsSemanticBoundary };
        }

        public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
        {
            ((RenderTest)renderObject).Label = Label;
            ((RenderTest)renderObject).IsSemanticBoundary = IsSemanticBoundary;
        }
    }

    private sealed class RenderTest : RenderProxyBox
    {
        private string _label = "<>";

        private bool _isSemanticBoundary = false;

        protected override void DescribeSemanticsConfiguration(SemanticsConfiguration config)
        {
            base.InvokeDescribeSemanticsConfiguration(config);

            if (!IsSemanticBoundary)
            {
                return;
            }

            config.IsSemanticBoundary = IsSemanticBoundary;
            config.Label = Label;
            config.TextDirection = TextDirection.Ltr;
        }

        public string Label
        {
            get => _label;
            set
            {
                if (value == _label)
                {
                    return;
                }
                _label = value;
                MarkNeedsSemanticsUpdate();
            }
        }

        public bool IsSemanticBoundary
        {
            get => _isSemanticBoundary;
            set
            {
                if (_isSemanticBoundary == value)
                {
                    return;
                }
                _isSemanticBoundary = value;
                MarkNeedsSemanticsUpdate();
            }
        }
    }
}
