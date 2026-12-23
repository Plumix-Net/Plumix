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

// Dart parity source: flutter/packages/flutter/test/widgets/did_update_widget_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class DidUpdateWidgetUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Can call setState from didUpdateWidget")]
    public void CanCallSetStateFromDidUpdateWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new WidgetUnderTest(text: "hello")));

        Finds.OneWidget(Find.Text("hello"));
        Finds.Nothing(Find.Text("world"));
        WidgetUnderTestState state = tester.State<WidgetUnderTestState>(Find.ByType<WidgetUnderTest>());
        Assert.Equal(0, state.SetStateCalled);
        Assert.Equal(0, state.DidUpdateWidgetCalled);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new WidgetUnderTest(text: "world")));

        Finds.OneWidget(Find.Text("world"));
        Finds.Nothing(Find.Text("hello"));
        Assert.Equal(1, state.SetStateCalled);
        Assert.Equal(1, state.DidUpdateWidgetCalled);
    }

    private sealed class WidgetUnderTest : StatefulWidget
    {
        public string Text { get; }

        public WidgetUnderTest(string text, Key? key = null) : base(key: key)
        {
            Text = text;
        }

        public override State CreateState() => new WidgetUnderTestState();
    }

    private sealed class WidgetUnderTestState : State<WidgetUnderTest>
    {
        public string Text { get => field ??= Widget.Text; set; } = null!;

        public int SetStateCalled { get; set; } = 0;

        public int DidUpdateWidgetCalled { get; set; } = 0;

        public override void DidUpdateWidget(WidgetUnderTest oldWidget)
        {
            base.DidUpdateWidget(oldWidget);
            DidUpdateWidgetCalled += 1;
            if (oldWidget.Text != Widget.Text)
            {
                // This setState is load bearing for the test.
                SetState(() => Text = Widget.Text);
            }
        }

        public override void SetState(Action fn)
        {
            base.SetState(fn);
            SetStateCalled += 1;
        }

        public override Widget Build(BuildContext context)
        {
            return new Text(Text);
        }
    }
}
