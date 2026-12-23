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

// Dart parity source: flutter/packages/flutter/test/widgets/feedback_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class FeedbackUpstreamDartParityTests : UpstreamDartTestBase
{
    private TimeSpan _kWaitDuration = TimeSpan.FromSeconds(1);

    private FeedbackTester _feedback = null!;

    private void SetUp()
    {
        _feedback = new FeedbackTester();
    }

    private void TearDown()
    {
        _feedback.Dispose();
    }

    private List<Dictionary<string, object>> _semanticEvents = null!;

    private void FeedbackOnAndroidSetUp()
    {
        _semanticEvents = [];
        SetMockDecodedMessageHandler(SystemChannels.Accessibility,
            message =>
            {
                var typedMessage = (IDictionary<object, object?>)message!;
                _semanticEvents.Add(typedMessage.ToDictionary(e => (string)e.Key, e => e.Value!));
                return Task.FromResult<object?>(null);
            });
    }

    private void FeedbackOnAndroidTearDown()
    {
        SetMockDecodedMessageHandler(SystemChannels.Accessibility,
            null);
    }

    [DebugOnlyFact(DisplayName = "Feedback on Android forTap")]
    public void ForTap()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        FeedbackOnAndroidSetUp();
        AddTearDown(FeedbackOnAndroidTearDown);
        var semanticsTester = new SemanticsTester(tester);

        tester.PumpWidget(new TestWidget(tapHandler: context => () => Feedback.ForTap(context)));
        tester.PumpAndSettle(_kWaitDuration);
        Assert.Equal(0, _feedback.HapticCount);
        Assert.Equal(0, _feedback.ClickSoundCount);
        Assert.Empty(_semanticEvents);

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle(_kWaitDuration);
        RenderObject @object = tester.FirstRenderObject<RenderObject>(Find.ByType<GestureDetector>());

        Assert.Equal(0, _feedback.HapticCount);
        Assert.Equal(1, _feedback.ClickSoundCount);
        Assert.Equal(
            new Dictionary<string, object>
            {
                ["type"] = "tap",
                ["nodeId"] = @object.DebugSemantics!.Id,
                ["data"] = new Dictionary<string, object>(),
            },
            _semanticEvents.Single());
        Assert.True(@object.DebugSemantics!.GetSemanticsData().HasAction(SemanticsActions.Tap));

        semanticsTester.Dispose();
    }

    [DebugOnlyFact(DisplayName = "Feedback on Android forTap Wrapper")]
    public void ForTapWrapper()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        FeedbackOnAndroidSetUp();
        AddTearDown(FeedbackOnAndroidTearDown);
        var semanticsTester = new SemanticsTester(tester);

        int callbackCount = 0;
        void Callback()
        {
            callbackCount++;
        }

        tester.PumpWidget(new TestWidget(tapHandler: context => Feedback.WrapForTap(Callback, context)!));
        tester.PumpAndSettle(_kWaitDuration);
        Assert.Equal(0, _feedback.HapticCount);
        Assert.Equal(0, _feedback.ClickSoundCount);
        Assert.Equal(0, callbackCount);

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle(_kWaitDuration);
        RenderObject @object = tester.FirstRenderObject<RenderObject>(Find.ByType<GestureDetector>());

        Assert.Equal(0, _feedback.HapticCount);
        Assert.Equal(1, _feedback.ClickSoundCount);
        Assert.Equal(1, callbackCount);
        Assert.Equal(
            new Dictionary<string, object>
            {
                ["type"] = "tap",
                ["nodeId"] = @object.DebugSemantics!.Id,
                ["data"] = new Dictionary<string, object>(),
            },
            _semanticEvents.Single());
        Assert.True(@object.DebugSemantics!.GetSemanticsData().HasAction(SemanticsActions.Tap));

        semanticsTester.Dispose();
    }

    [Theory(DisplayName = "Feedback on iOS forTap")]
    [InlineData(TargetPlatform.IOS)]
    public void FeedbackOnIOSForTap(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        tester.PumpWidget(new TestWidget(tapHandler: context => () => Feedback.ForTap(context)));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle(_kWaitDuration);
        Assert.Equal(0, _feedback.HapticCount);
        Assert.Equal(0, _feedback.ClickSoundCount);
    }

    private sealed class TestWidget : StatelessWidget
    {
        public Func<BuildContext, Action?> TapHandler { get; }

        public Func<BuildContext, Action?> LongPressHandler { get; }

        public TestWidget(
            Key? key = null,
            Func<BuildContext, Action?>? tapHandler = null,
            Func<BuildContext, Action?>? longPressHandler = null) : base(key: key)
        {
            tapHandler ??= NullHandler;
            longPressHandler ??= NullHandler;
            TapHandler = tapHandler;
            LongPressHandler = longPressHandler;
        }

        public static Action? NullHandler(BuildContext context) => null;

        public override Widget Build(BuildContext context)
        {
            return new GestureDetector(
                onTap: TapHandler(context),
                onLongPress: LongPressHandler(context),
                child: new Text("X", textDirection: TextDirection.Ltr));
        }
    }
}
