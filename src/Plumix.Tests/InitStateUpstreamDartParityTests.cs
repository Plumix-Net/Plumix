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

// Dart parity source: flutter/packages/flutter/test/widgets/init_state_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class InitStateUpstreamDartParityTests : UpstreamDartTestBase
{
    private static List<string> Ancestors = [];

    [Fact(DisplayName = "initState() is called when we are in the tree")]
    public void InitStateIsCalledWhenWeAreInTheTree()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Parent(child: new TestWidget()));
        DartMatchers.ContainsAllInOrder((string[])["Parent", "View", "RootWidget"], Ancestors);
    }

    private sealed class TestWidget : StatefulWidget
    {
        public TestWidget(Key? key = null) : base(key: key)
        {
        }

        public override State CreateState() => new TestWidgetState();
    }

    private sealed class TestWidgetState : State<TestWidget>
    {
        public override void InitState()
        {
            base.InitState();
            Context.VisitAncestorElements(element =>
            {
                Ancestors.Add(element.Widget.GetType().Name);
                return true;
            });
        }

        public override Widget Build(BuildContext context) => new Container();
    }

    private sealed class Parent : StatelessWidget
    {
        public Widget Child { get; }

        public Parent(Widget child, Key? key = null) : base(key: key)
        {
            Child = child;
        }

        public override Widget Build(BuildContext context) => Child;
    }
}
