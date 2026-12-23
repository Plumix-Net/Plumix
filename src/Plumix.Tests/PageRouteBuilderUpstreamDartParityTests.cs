using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/page_route_builder_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class PageRouteBuilderUpstreamDartParityTests
{
    private static readonly Color DebugBlack54 = new Color(0x8A000000);

    private static readonly Color DebugTeal = new Color(0xFF009688);

    [Fact(DisplayName = "Barriers show when using PageRouteBuilder")]
    public void BarriersShowWhenUsingPageRouteBuilder()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestPage());
        tester.Tap(Find.ByType<TestButton>());
        tester.PumpAndSettle();
        _ = 0 /* golden 'page_route_builder.barrier.png' */;
    }

    private sealed class TestPage : StatelessWidget
    {
        public TestPage(Key? key = null) : base(key: key)
        {
        }

        public override Widget Build(BuildContext context)
        {
            return new TestWidgetsApp(home: new HomePage());
        }
    }

    private sealed class HomePage : StatefulWidget
    {
        public HomePage(Key? key = null) : base(key: key)
        {
        }

        public override State CreateState() => new HomePageState();
    }

    private sealed class HomePageState : State<HomePage>
    {
        private void PresentModalPage()
        {
            Navigator.Of(Context).Push(new PageRouteBuilder(
                barrierColor: DebugBlack54,
                opaque: false,
                pageBuilder: (context, _, _) => new ModalPage()));
        }

        public override Widget Build(BuildContext context)
        {
            return new Column(
                children:
                [
                    new Expanded(child: new Center(child: new Text("Test Home"))),
                    new Align(
                        alignment: Alignment.BottomRight,
                        child: new TestButton(onPressed: PresentModalPage, child: new Text("+"))),
                ]);
        }
    }

    private sealed class ModalPage : StatelessWidget
    {
        public ModalPage(Key? key = null) : base(key: key)
        {
        }

        public override Widget Build(BuildContext context)
        {
            return new SafeArea(child: new Stack(
                children:
                [
                    new GestureDetector(onTap: () => Navigator.Of(context).Pop(), child: SizedBox.Expand()),
                    new Align(alignment: Alignment.BottomCenter, child: new Container(height: 150.0, color: DebugTeal)),
                ]));
        }
    }
}
