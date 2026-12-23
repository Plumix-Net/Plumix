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

// Dart parity source: flutter/packages/flutter/test/widgets/async_lifecycle_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class AsyncLifecycleUpstreamDartParityTests : UpstreamDartTestBase
{
    private Color _red = new Color(0xffff0000);

    private Color _green = new Color(0xff00ff00);

    private sealed class InvalidOnInitLifecycleWidget : StatefulWidget
    {
        public InvalidOnInitLifecycleWidget(Key? key = null) : base(key: key)
        {
        }

        public override State CreateState() => new InvalidOnInitLifecycleWidgetState();
    }

    private sealed class InvalidOnInitLifecycleWidgetState : State<InvalidOnInitLifecycleWidget>
    {
        public override void InitState()
        {
            base.InitState();
        }

        public override Widget Build(BuildContext context)
        {
            return new Container();
        }
    }

    private sealed class InvalidDidUpdateWidgetLifecycleWidget : StatefulWidget
    {
        public Color Color { get; }

        public InvalidDidUpdateWidgetLifecycleWidget(Color color, Key? key = null) : base(key: key)
        {
            Color = color;
        }

        public override State CreateState() => new InvalidDidUpdateWidgetLifecycleWidgetState();
    }

    private sealed class InvalidDidUpdateWidgetLifecycleWidgetState : State<InvalidDidUpdateWidgetLifecycleWidget>
    {
        public override void DidUpdateWidget(InvalidDidUpdateWidgetLifecycleWidget oldWidget)
        {
            base.DidUpdateWidget(oldWidget);
        }

        public override Widget Build(BuildContext context)
        {
            return new ColoredBox(color: Widget.Color);
        }
    }
}
