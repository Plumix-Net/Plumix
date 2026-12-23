using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestUtils;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/material_states_controller_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class MaterialStatesControllerUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "WidgetStatesController constructor")]
    public void WidgetStatesControllerConstructor()
    {
        Assert.Equal(new HashSet<WidgetState>(), new WidgetStatesController().Value);
        Assert.Equal(new HashSet<WidgetState>(), new WidgetStatesController(new HashSet<WidgetState>()).Value);
        Assert.Equal(
            new HashSet<WidgetState> { WidgetState.Selected },
            new WidgetStatesController(new HashSet<WidgetState> { WidgetState.Selected }).Value);
    }

    [DebugOnlyFact(DisplayName = "WidgetStatesController dispatches memory events")]
    public void WidgetStatesControllerDispatchesMemoryEvents()
    {
        Assert.Equal(
            ["Created", "Disposed"],
            MemoryEvents<WidgetStatesController>(() => new WidgetStatesController().Dispose()));
    }

    [Fact(DisplayName = "WidgetStatesController update, listener")]
    public void WidgetStatesControllerUpdateListener()
    {
        int count = 0;
        void ValueChanged()
        {
            count += 1;
        }

        var controller = new WidgetStatesController();
        controller.AddListener(ValueChanged);

        controller.Update(WidgetState.Selected, true);
        Assert.Equal(new HashSet<WidgetState> { WidgetState.Selected }, controller.Value);
        Assert.Equal(1, count);
        controller.Update(WidgetState.Selected, true);
        Assert.Equal(new HashSet<WidgetState> { WidgetState.Selected }, controller.Value);
        Assert.Equal(1, count);

        controller.Update(WidgetState.Hovered, false);
        Assert.Equal(1, count);
        Assert.Equal(new HashSet<WidgetState> { WidgetState.Selected }, controller.Value);
        controller.Update(WidgetState.Selected, false);
        Assert.Equal(2, count);
        Assert.Equal(new HashSet<WidgetState>(), controller.Value);

        controller.Update(WidgetState.Hovered, true);
        Assert.Equal(new HashSet<WidgetState> { WidgetState.Hovered }, controller.Value);
        Assert.Equal(3, count);
        controller.Update(WidgetState.Hovered, true);
        Assert.Equal(new HashSet<WidgetState> { WidgetState.Hovered }, controller.Value);
        Assert.Equal(3, count);
        controller.Update(WidgetState.Pressed, true);
        Assert.Equal(new HashSet<WidgetState> { WidgetState.Hovered, WidgetState.Pressed }, controller.Value);
        Assert.Equal(4, count);
        controller.Update(WidgetState.Selected, true);
        Assert.Equal(
            new HashSet<WidgetState> { WidgetState.Hovered, WidgetState.Pressed, WidgetState.Selected },
            controller.Value);
        Assert.Equal(5, count);
        controller.Update(WidgetState.Selected, false);
        Assert.Equal(new HashSet<WidgetState> { WidgetState.Hovered, WidgetState.Pressed }, controller.Value);
        Assert.Equal(6, count);
        controller.Update(WidgetState.Selected, false);
        Assert.Equal(new HashSet<WidgetState> { WidgetState.Hovered, WidgetState.Pressed }, controller.Value);
        Assert.Equal(6, count);
        controller.Update(WidgetState.Pressed, false);
        Assert.Equal(new HashSet<WidgetState> { WidgetState.Hovered }, controller.Value);
        Assert.Equal(7, count);
        controller.Update(WidgetState.Hovered, false);
        Assert.Equal(new HashSet<WidgetState>(), controller.Value);
        Assert.Equal(8, count);

        controller.RemoveListener(ValueChanged);
        controller.Update(WidgetState.Selected, true);
        Assert.Equal(new HashSet<WidgetState> { WidgetState.Selected }, controller.Value);
        Assert.Equal(8, count);
    }

    [Fact(DisplayName = "WidgetStatesController const initial value")]
    public void WidgetStatesControllerConstInitialValue()
    {
        int count = 0;
        void ValueChanged()
        {
            count += 1;
        }

        var controller = new WidgetStatesController(new HashSet<WidgetState> { WidgetState.Selected });
        controller.AddListener(ValueChanged);

        controller.Update(WidgetState.Selected, true);
        Assert.Equal(new HashSet<WidgetState> { WidgetState.Selected }, controller.Value);
        Assert.Equal(0, count);

        controller.Update(WidgetState.Selected, false);
        Assert.Equal(new HashSet<WidgetState>(), controller.Value);
        Assert.Equal(1, count);
    }
}
