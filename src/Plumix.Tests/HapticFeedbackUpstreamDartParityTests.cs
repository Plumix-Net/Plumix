using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/services/haptic_feedback_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class HapticFeedbackUpstreamDartParityTests : UpstreamDartTestBase
{
    private readonly List<MethodCall> _log = [];

    public HapticFeedbackUpstreamDartParityTests()
    {
        SystemChannels.Platform.SetPlatformMethodCallHandler(call =>
        {
            _log.Add(call);
            return Task.FromResult<object?>(null);
        });
        AddTearDown(() => SystemChannels.Platform.SetPlatformMethodCallHandler(null));
    }

    [Fact(DisplayName = "Haptic feedback control test")]
    public void HapticFeedbackControlTest()
    {
        Await(HapticFeedback.Vibrate());

        MethodCall call = Assert.Single(_log);
        Assert.Equal("HapticFeedback.vibrate", call.Method);
        Assert.Null(call.Arguments);
    }

    [Fact(DisplayName = "Haptic feedback variation tests")]
    public void HapticFeedbackVariationTests()
    {
        void CallAndVerifyHapticFunction(Func<Task> hapticFunction, string platformMethodArgument)
        {
            _log.Clear();
            Await(hapticFunction());
            MethodCall call = Assert.Single(_log);
            Assert.Equal("HapticFeedback.vibrate", call.Method);
            Assert.Equal(platformMethodArgument, call.Arguments);
        }

        CallAndVerifyHapticFunction(HapticFeedback.LightImpact, "HapticFeedbackType.lightImpact");
        CallAndVerifyHapticFunction(HapticFeedback.MediumImpact, "HapticFeedbackType.mediumImpact");
        CallAndVerifyHapticFunction(HapticFeedback.HeavyImpact, "HapticFeedbackType.heavyImpact");
        CallAndVerifyHapticFunction(HapticFeedback.SelectionClick, "HapticFeedbackType.selectionClick");
        CallAndVerifyHapticFunction(HapticFeedback.SuccessNotification, "HapticFeedbackType.successNotification");
        CallAndVerifyHapticFunction(HapticFeedback.WarningNotification, "HapticFeedbackType.warningNotification");
        CallAndVerifyHapticFunction(HapticFeedback.ErrorNotification, "HapticFeedbackType.errorNotification");
    }
}
