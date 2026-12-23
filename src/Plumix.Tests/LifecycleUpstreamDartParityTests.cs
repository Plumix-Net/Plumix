using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/services/lifecycle_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class LifecycleUpstreamDartParityTests : UpstreamDartTestBase
{
    private void ReadInitialLifecycleState(string state)
    {
        PlatformDispatcher dispatcher = PlatformDispatcher.Instance;
        string previous = dispatcher.InitialLifecycleState;
        AddTearDown(() => dispatcher.ResetInitialLifecycleStateForTests(previous, accessed: true));
        WidgetsBinding.Instance.ResetLifecycleStateForTests();
        SchedulerBinding.Instance.ResetInternalState();
        dispatcher.ResetInitialLifecycleStateForTests(state);
        ServicesBinding.Instance.ReadInitialLifecycleStateFromNativeWindow();
    }

    [Fact(DisplayName = "initialLifecycleState is used to init state paused")]
    public void InitialLifecycleStateIsUsedToInitStatePaused()
    {
        // Use paused as the initial state.
        ReadInitialLifecycleState("AppLifecycleState.paused");

        // The lifecycleState should now be the state we passed above,
        // even though no lifecycle event was fired from the platform.
        Assert.Equal(AppLifecycleState.Paused, SchedulerBinding.Instance.LifecycleState);
    }

    [Fact(DisplayName = "Handles all of the allowed states of AppLifecycleState")]
    public void HandlesAllOfTheAllowedStatesOfAppLifecycleState()
    {
        foreach (AppLifecycleState state in Enum.GetValues<AppLifecycleState>())
        {
            ReadInitialLifecycleState($"AppLifecycleState.{Diagnostics.EnumName(state)}");
            Assert.Equal(state, SchedulerBinding.Instance.LifecycleState);
        }
    }

    [Fact(DisplayName = "AppLifecycleState values are in the right order for the state machine to be correct")]
    public void AppLifecycleStateValuesAreInTheRightOrderForTheStateMachineToBeCorrect()
    {
        Assert.Equal(
            [
                AppLifecycleState.Detached,
                AppLifecycleState.Resumed,
                AppLifecycleState.Inactive,
                AppLifecycleState.Hidden,
                AppLifecycleState.Paused,
            ],
            Enum.GetValues<AppLifecycleState>());
    }
}
