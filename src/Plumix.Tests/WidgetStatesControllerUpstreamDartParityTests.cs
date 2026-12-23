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

// Dart parity source: flutter/packages/flutter/test/widgets/widget_states_controller_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class WidgetStatesControllerUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "WidgetStatesController const initial value")]
    public void WidgetStatesControllerConstInitialValue()
    {
        int count = 0;
        void ValueChanged()
        {
            count += 1;
        }

        var controller = new WidgetStatesController([WidgetState.Selected]);
        controller.AddListener(ValueChanged);

        controller.Update(WidgetState.Selected, true);
        Assert.Equal([WidgetState.Selected], controller.Value);
        Assert.Equal(0, count);

        controller.Update(WidgetState.Selected, false);
        Assert.Equal([], controller.Value);
        Assert.Equal(1, count);
    }
}
