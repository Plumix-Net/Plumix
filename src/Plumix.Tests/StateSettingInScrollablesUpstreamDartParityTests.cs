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

// Dart parity source: flutter/packages/flutter/test/widgets/state_setting_in_scrollables_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class StateSettingInScrollablesUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Can animate scroll after setState")]
    public void CanAnimateScrollAfterSetState()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(textDirection: TextDirection.Ltr, child: new Foo()));
        Assert.Equal(0.0, tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position.Pixels);
        tester.Tap(Find.ByType<GestureDetector>().First);
        tester.PumpAndSettle();
        Assert.Equal(200.0, tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position.Pixels);
    }

    private sealed class Foo : StatefulWidget
    {
        public Foo(Key? key = null) : base(key: key)
        {
        }

        public override State CreateState() => new FooState();
    }

    private sealed class FooState : State<Foo>
    {
        public ScrollController ScrollController { get; } = new ScrollController();

        public override void Dispose()
        {
            ScrollController.Dispose();
            base.Dispose();
        }

        public override Widget Build(BuildContext context)
        {
            return new LayoutBuilder(builder: (context, constraints) => new ScrollConfiguration(
                behavior: new FooScrollBehavior(),
                child: new ListView(
                    controller: ScrollController,
                    children:
                    [
                        new GestureDetector(
                            onTap: () =>
                            {
                                SetState(() => { });
                                ScrollController.AnimateTo(
                                    200.0,
                                    duration: TimeSpan.FromMilliseconds(500),
                                    curve: Curves.Linear);
                            },
                            child: new DecoratedBox(
                                decoration: new BoxDecoration(Color: new Color(0x00000000)),
                                child: new SizedBox(height: 200.0))),
                        new DecoratedBox(
                            decoration: new BoxDecoration(Color: new Color(0x00000000)),
                            child: new SizedBox(height: 200.0)),
                        new DecoratedBox(
                            decoration: new BoxDecoration(Color: new Color(0x00000000)),
                            child: new SizedBox(height: 200.0)),
                        new DecoratedBox(
                            decoration: new BoxDecoration(Color: new Color(0x00000000)),
                            child: new SizedBox(height: 200.0)),
                        new DecoratedBox(
                            decoration: new BoxDecoration(Color: new Color(0x00000000)),
                            child: new SizedBox(height: 200.0)),
                        new DecoratedBox(
                            decoration: new BoxDecoration(Color: new Color(0x00000000)),
                            child: new SizedBox(height: 200.0)),
                    ])));
        }
    }

    private sealed class FooScrollBehavior : ScrollBehavior
    {
        public FooScrollBehavior()
        {
        }

        public override bool ShouldNotify(ScrollBehavior old) => true;
    }
}
