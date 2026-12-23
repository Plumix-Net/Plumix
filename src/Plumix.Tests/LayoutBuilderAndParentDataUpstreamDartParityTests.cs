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

// Dart parity source: flutter/packages/flutter/test/widgets/layout_builder_and_parent_data_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class LayoutBuilderAndParentDataUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Applying parent data inside a LayoutBuilder")]
    public void ApplyingParentDataInsideALayoutBuilder()
    {
        using FrameworkDartTester tester = CreateTester();
        int frame = 1;
        tester.PumpWidget(new SizeChanger(child: new LayoutBuilder(builder: (context, constraints) => new Column(
            children: [new Expanded(flex: frame, child: new Container(height: 100.0))]))));
        frame += 1;
        tester.State<SizeChangerState>(Find.ByType<SizeChanger>()).Trigger();
        tester.Pump();
    }

    private sealed class SizeChanger : StatefulWidget
    {
        public Widget Child { get; }

        public SizeChanger(Widget child, Key? key = null) : base(key: key)
        {
            Child = child;
        }

        public override State CreateState() => new SizeChangerState();
    }

    private sealed class SizeChangerState : State<SizeChanger>
    {
        private bool _flag = false;

        public void Trigger()
        {
            SetState(() => _flag = true);
        }

        public override Widget Build(BuildContext context)
        {
            return new Row(
                textDirection: TextDirection.Ltr,
                children: [new SizedBox(height: _flag ? 50.0 : 100.0, width: 100.0, child: Widget.Child)]);
        }
    }
}
