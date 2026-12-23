using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/animated_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class AnimatedThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    private MockOnEndFunction _mockOnEndFunction = null!;

    private static readonly Key SwitchKey = new ValueKey<string>("switchKey");

    private void SetUp1()
    {
        _mockOnEndFunction = new MockOnEndFunction();
    }

    [Fact(DisplayName = "AnimatedTheme onEnd callback test")]
    public void AnimatedThemeOnEndCallbackTest()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new TestAnimatedThemeWidget(
                callback: _mockOnEndFunction.Handler,
                switchKey: SwitchKey))));

        Finder widgetFinder = Find.ByKey(SwitchKey);

        tester.Tap(widgetFinder);

        tester.Pump();
        Assert.Equal(0, _mockOnEndFunction.Called);
        tester.Pump(AnimationDuration);
        Assert.Equal(0, _mockOnEndFunction.Called);
        tester.Pump(AdditionalDelay);
        Assert.Equal(1, _mockOnEndFunction.Called);

        tester.Tap(widgetFinder);

        tester.Pump();
        tester.Pump(AnimationDuration + AdditionalDelay);
        Assert.Equal(2, _mockOnEndFunction.Called);

        tester.Tap(widgetFinder);

        tester.Pump();
        tester.Pump(AnimationDuration + AdditionalDelay);
        Assert.Equal(3, _mockOnEndFunction.Called);
    }

    private sealed class MockOnEndFunction
    {
        public int Called { get; set; } = 0;

        public void Handler()
        {
            Called++;
        }
    }

    private static readonly TimeSpan AnimationDuration = Ms(1000);

    private static readonly TimeSpan AdditionalDelay = Ms(1);

    private sealed class TestAnimatedThemeWidget : StatefulWidget
    {
        public TestAnimatedThemeWidget(Key switchKey, Action? callback = null)
        {
            Callback = callback;
            SwitchKey = switchKey;
        }

        public Action? Callback { get; }

        public Key SwitchKey { get; }

        public override State<TestAnimatedThemeWidget> CreateState() => new TestAnimatedThemeWidgetState();
    }

    private sealed class TestAnimatedThemeWidgetState : State<TestAnimatedThemeWidget>
    {
        public bool Toggle { get; set; } = false;

        public override Widget Build(BuildContext context)
        {
            return new Stack(children: [
                new AnimatedTheme(
                    data: Toggle ? ThemeData.Dark : new ThemeData(),
                    duration: AnimationDuration,
                    onEnd: Widget.Callback,
                    child: new Placeholder()),
                new GestureDetector(
                    key: Widget.SwitchKey,
                    behavior: HitTestBehavior.Opaque,
                    onTap: () =>
                    {
                        SetState(() =>
                        {
                            Toggle = !Toggle;
                        });
                    },
                    child: new SizedBox(width: 48.0, height: 48.0))
            ]);
        }
    }
}
