using Plumix.Foundation;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/sensitive_content_test.dart
// Dart parity source: flutter/packages/flutter/test/widgets/sensitive_content_host_test.dart
// Dart parity source: flutter/packages/flutter/test/widgets/sensitive_content_unknown_test.dart
// Dart parity source: flutter/packages/flutter/test/widgets/sensitive_content_error_handling_test.dart
// Dart parity source: flutter/packages/flutter/test/widgets/sensitive_content_utils.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SensitiveContentDartParityTests : IDisposable
{
    // Default content sensitivity setting for testing.
    private const ContentSensitivity DefaultContentSensitivitySetting = ContentSensitivity.AutoSensitive;

    private readonly TargetPlatform? _previousPlatform = PlatformDefaults.DebugTargetPlatformOverride;

    // The ContentSensitivity levels that get set by the native platform via calls to
    // `SensitiveContent.setContentSensitivity`.
    private readonly List<ContentSensitivity> _setContentSensitivityArgs = [];

    public SensitiveContentDartParityTests()
    {
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.Android;
        SensitiveContentHost.DebugReset();
    }

    public void Dispose()
    {
        SystemChannels.SensitiveContent.SetPlatformMethodCallHandler(null);
        SensitiveContentHost.DebugReset();
        PlatformDefaults.DebugTargetPlatformOverride = _previousPlatform;
    }

    // sensitive_content_host_test.dart, one row per Dart test. The tree is a Column of SensitiveContent widgets:
    // S(ensitive), A(utoSensitive), N(otSensitive); "X-" is disposed and "X>Y" changes to Y after the first pump.
    [Theory(DisplayName = "SensitiveContentHost determines content sensitivity for tree as expected")]
    [InlineData("S S", null, null, "S", "S")]
    [InlineData("S- S", null, null, "S", "S")]
    [InlineData("S S S", null, null, "S", "S")]
    [InlineData("S- S S", null, null, "S", "S")]
    [InlineData("S A", null, null, "S", "S")]
    [InlineData("S- A", null, "S", "A", "SA")]
    [InlineData("S A-", null, null, "S", "S")]
    [InlineData("S A- A", null, null, "S", "S")]
    [InlineData("S N", null, null, "S", "S")]
    [InlineData("S- N", null, "S", "N", "SN")]
    [InlineData("S N-", null, null, "S", "S")]
    [InlineData("S N- N", null, null, "S", "S")]
    [InlineData("S A N", null, null, "S", "S")]
    [InlineData("S- A N", null, "S", "A", "SA")]
    [InlineData("S A- N", null, null, "S", "S")]
    [InlineData("S A N-", null, null, "S", "S")]
    [InlineData("S S A N", null, null, "S", "S")]
    [InlineData("S- S A N", null, null, "S", "S")]
    [InlineData("S S A- N", null, null, "S", "S")]
    [InlineData("S S A N-", null, null, "S", "S")]
    [InlineData("S A- A N", null, null, "S", "S")]
    [InlineData("S A N- N", null, null, "S", "S")]
    [InlineData("A A", null, null, "A", "")]
    [InlineData("A- A", null, null, "A", "")]
    [InlineData("A N", null, null, "A", "")]
    [InlineData("A- N", null, null, "N", "N")]
    [InlineData("A N-", null, null, "A", "")]
    [InlineData("A N- N", null, null, "A", "")]
    [InlineData("A A N", null, null, "A", "")]
    [InlineData("A- A N", null, null, "A", "")]
    [InlineData("A A N-", null, null, "A", "")]
    [InlineData("N N", null, null, "N", "N")]
    [InlineData("N- N", null, null, "N", "N")]
    [InlineData("S>S", "S", "S", "S", "S")]
    [InlineData("S>A", "S", "S", "A", "SA")]
    [InlineData("S>N", "S", "S", "N", "SN")]
    [InlineData("A>S", "A", "", "S", "S")]
    [InlineData("A>A", "A", "", "A", "")]
    [InlineData("A>N", "A", "", "N", "N")]
    [InlineData("N>S", "N", "N", "S", "NS")]
    [InlineData("N>A", "N", "N", "A", "NA")]
    [InlineData("N>N", "N", "N", "N", "N")]
    [InlineData("S>A S", "S", "S", "S", "S")]
    [InlineData("S>N S", "S", "S", "S", "S")]
    [InlineData("S>A A", "S", "S", "A", "SA")]
    [InlineData("S>N A", "S", "S", "A", "SA")]
    [InlineData("S>A N", "S", "S", "A", "SA")]
    [InlineData("S>N N", "S", "S", "N", "SN")]
    [InlineData("A>S S", "S", "S", "S", "S")]
    [InlineData("A>N S", "S", "S", "S", "S")]
    [InlineData("A>S A", "A", "", "S", "S")]
    [InlineData("A>N A", "A", "", "A", "")]
    [InlineData("A>S N", "A", "", "S", "S")]
    [InlineData("A>N N", "A", "", "N", "N")]
    [InlineData("N>S S", "S", "NS", "S", "NS")]
    [InlineData("N>A S", "S", "NS", "S", "NS")]
    [InlineData("N>S A", "A", "NA", "S", "NAS")]
    [InlineData("N>A A", "A", "NA", "A", "NA")]
    [InlineData("N>S N", "N", "N", "S", "NS")]
    [InlineData("N>A N", "N", "N", "A", "NA")]
    public void HostDeterminesContentSensitivityForTree(
        string tree,
        string? firstSensitivity,
        string? firstArgs,
        string sensitivity,
        string args)
    {
        using var tester = new FrameworkDartTester();
        MockPlatform();

        var widgets = new List<Widget>();
        Key? disposed = null;
        Key? changed = null;
        ContentSensitivity newSensitivity = default;
        foreach (string item in tree.Split(' '))
        {
            ContentSensitivity initial = Parse(item[0]);
            var key = new ValueKey<string>("sc" + widgets.Count);
            if (item.EndsWith('-'))
            {
                disposed = key;
                widgets.Add(new DisposeTester(
                    new SensitiveContent(sensitivity: initial, child: new Container()),
                    key));
            }
            else if (item.Length == 3)
            {
                changed = key;
                newSensitivity = Parse(item[2]);
                widgets.Add(new ChangeContentSensitivityTester(initial, key: key));
            }
            else
            {
                widgets.Add(new SensitiveContent(sensitivity: initial, child: new Container()));
            }
        }

        tester.PumpWidget(new Column(children: widgets));
        if (firstSensitivity is not null)
        {
            Assert.Equal(Parse(firstSensitivity[0]), SensitiveContentHost.Instance.CalculatedContentSensitivity);
        }

        if (firstArgs is not null)
        {
            Assert.Equal(firstArgs.Select(Parse), _setContentSensitivityArgs);
        }

        if (disposed is not null)
        {
            tester.FirstState<DisposeTesterState>(Find.ByKey(disposed)).DisposeWidget();
            tester.Pump();
        }

        if (changed is not null)
        {
            tester.FirstState<ChangeContentSensitivityTesterState>(Find.ByKey(changed))
                .ChangeContentSensitivityTo(newSensitivity);
            tester.Pump();
        }

        Assert.Equal(Parse(sensitivity[0]), SensitiveContentHost.Instance.CalculatedContentSensitivity);
        Assert.Equal(args.Select(Parse), _setContentSensitivityArgs);
    }

    [Fact(DisplayName = "one SenstiveContent widget sets content sensitivity for tree as expected")]
    public void OneSensitiveContentWidgetSetsContentSensitivityForTree()
    {
        using var tester = new FrameworkDartTester();
        MockPlatform();
        tester.PumpWidget(new SensitiveContent(ContentSensitivity.Sensitive, new Container()));

        Assert.Equal(ContentSensitivity.Sensitive, SensitiveContentHost.Instance.CalculatedContentSensitivity);
        Assert.Equal([ContentSensitivity.Sensitive], _setContentSensitivityArgs);
    }

    [Fact(DisplayName = "disposing only SensitiveContent widget in the tree sets content sensitivity back to the "
        + "default as expected")]
    public void DisposingTheOnlySensitiveContentWidgetRestoresTheDefault()
    {
        using var tester = new FrameworkDartTester();
        MockPlatform();
        tester.PumpWidget(new SensitiveContent(ContentSensitivity.Sensitive, new Container()));
        tester.PumpWidget(new Container());

        Assert.Null(SensitiveContentHost.Instance.CalculatedContentSensitivity);
        Assert.Equal(
            [ContentSensitivity.Sensitive, DefaultContentSensitivitySetting],
            _setContentSensitivityArgs);
    }

    // The nested cases; Dart's loop over the children of a sensitive widget breaks before its first iteration, so
    // those rows are what it means to check.
    [Theory(DisplayName = "when a SensitiveContent widget has a SensitiveContent child")]
    [InlineData("S", "S", "S", "S")]
    [InlineData("S", "A", "S", "S")]
    [InlineData("S", "N", "S", "S")]
    [InlineData("A", "A", "A", "")]
    [InlineData("A", "N", "A", "")]
    [InlineData("N", "S", "S", "NS")]
    [InlineData("N", "A", "A", "NA")]
    public void WhenASensitiveContentWidgetHasASensitiveContentChild(
        string parent,
        string child,
        string sensitivity,
        string args)
    {
        using var tester = new FrameworkDartTester();
        MockPlatform();
        tester.PumpWidget(new SensitiveContent(
            Parse(parent[0]),
            new SensitiveContent(Parse(child[0]), new Container())));
        tester.Pump();

        Assert.Equal(Parse(sensitivity[0]), SensitiveContentHost.Instance.CalculatedContentSensitivity);
        Assert.Equal(args.Select(Parse), _setContentSensitivityArgs);
    }

    [Fact(DisplayName = "SensitiveContent widget can be tested without mocking method channels")]
    public void SensitiveContentCanBeTestedWithoutMockingMethodChannels()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new SensitiveContent(ContentSensitivity.Sensitive, new Container()));

        Finds.OneWidget(Find.ByType<SensitiveContent>());
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "while SensitiveContent widget is being registered, SizedBox.shrink is built initially, then "
        + "child widget is built upon completion")]
    public void WhileRegisteringSizedBoxShrinkIsBuiltThenTheChild()
    {
        using var tester = new FrameworkDartTester();
        var setContentSensitivityCompleter = new TaskCompletionSource<object?>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        MockPlatform(setContentSensitivity: _ => setContentSensitivityCompleter.Task);
        var childWidget = new Container();

        tester.PumpWidget(new SensitiveContent(ContentSensitivity.Sensitive, childWidget));

        Finds.Nothing(Find.ByWidget(childWidget));
        SizedBox shrinkBox = tester.FirstWidget<SizedBox>(Find.ByType<SizedBox>());
        Assert.Equal(0.0, shrinkBox.Width);
        Assert.Equal(0.0, shrinkBox.Height);

        setContentSensitivityCompleter.SetResult(null);
        EventLoopPump.SpinUntil(() =>
        {
            tester.Pump();
            return Find.ByWidget(childWidget).Evaluate().Any();
        });

        Finds.OneWidget(Find.ByWidget(childWidget));
        Finds.Nothing(Find.ByType<SizedBox>());
    }

    [Fact(DisplayName = "when SensitiveContent widget changes sensitivity, SizedBox.shrink is built initially, then "
        + "child widget is built upon completion")]
    public void WhenSensitivityChangesSizedBoxShrinkIsBuiltThenTheChild()
    {
        using var tester = new FrameworkDartTester();
        var setContentSensitivityCompleter = new TaskCompletionSource<object?>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        MockPlatform(setContentSensitivity: _ =>
            // Make second call to update content sensitivity awaits the Future for test.
            _setContentSensitivityArgs.Count == 2
                ? setContentSensitivityCompleter.Task
                : Task.FromResult<object?>(null));
        var scKey = new ValueKey<string>("scKey");
        var childWidget = new Container();

        tester.PumpWidget(new ChangeContentSensitivityTester(ContentSensitivity.Sensitive, childWidget, scKey));
        tester.Pump();
        Finds.OneWidget(Find.ByWidget(childWidget));

        tester.FirstState<ChangeContentSensitivityTesterState>(Find.ByKey(scKey))
            .ChangeContentSensitivityTo(ContentSensitivity.AutoSensitive);
        tester.Pump();

        // FutureBuilder keeps the old snapshot's data but goes back to waiting.
        Finds.Nothing(Find.ByWidget(childWidget));
        SizedBox shrinkBox = tester.FirstWidget<SizedBox>(Find.ByType<SizedBox>());
        Assert.Equal(0.0, shrinkBox.Width);
        Assert.Equal(0.0, shrinkBox.Height);

        setContentSensitivityCompleter.SetResult(null);
        EventLoopPump.SpinUntil(() =>
        {
            tester.Pump();
            return Find.ByWidget(childWidget).Evaluate().Any();
        });

        Finds.Nothing(Find.ByType<SizedBox>());

        // Ensure setContentSensitivity was not called more than once upon re-registration.
        Assert.Equal(2, _setContentSensitivityArgs.Count);
    }

    [Fact(DisplayName = "when SensitiveContentService.getContentSensitivity returns ContentSensitivity.unknown, "
        + "FlutterError is thrown and the fallback ContentSensitivity is notSensitive")]
    public void WhenGetContentSensitivityReturnsUnknownTheFallbackIsNotSensitive()
    {
        using var tester = new FrameworkDartTester();
        MockPlatform(getContentSensitivity: 3);

        tester.PumpWidget(new SensitiveContent(ContentSensitivity.NotSensitive, new Container()));

        Assert.IsType<FlutterError>(tester.TakeException());
        Assert.Equal(ContentSensitivity.NotSensitive, SensitiveContentHost.Instance.CalculatedContentSensitivity);
    }

    [Fact(DisplayName = "when SensitiveContentService.setContentSensitivity fails, SensitiveContentHost.register "
        + "throws FlutterError but still updates calculatedContentSensitivity")]
    public void WhenSetContentSensitivityFailsRegisterReportsAndStillUpdates()
    {
        using var tester = new FrameworkDartTester();
        MockPlatform(setContentSensitivity: FailCall(1, ContentSensitivity.Sensitive));

        tester.PumpWidget(new SensitiveContent(ContentSensitivity.Sensitive, new Container()));

        Assert.IsType<FlutterError>(tester.TakeException());
        Assert.Equal(ContentSensitivity.Sensitive, SensitiveContentHost.Instance.CalculatedContentSensitivity);
    }

    [Fact(DisplayName = "when SensitiveContentService.setContentSensitivity fails, SensitiveContentHost.unregister "
        + "throws FlutterError when no SensitiveContent widgets are left in the tree")]
    public void WhenSetContentSensitivityFailsUnregisterReportsWithNoWidgetsLeft()
    {
        using var tester = new FrameworkDartTester();
        MockPlatform(setContentSensitivity: FailCall(2, ContentSensitivity.AutoSensitive));

        tester.PumpWidget(new SensitiveContent(ContentSensitivity.Sensitive, new Container()));
        tester.PumpWidget(new Container());

        Assert.IsType<FlutterError>(tester.TakeException());
        Assert.Null(SensitiveContentHost.Instance.CalculatedContentSensitivity);
    }

    [Fact(DisplayName = "when SensitiveContentService.setContentSensitivity fails, SensitiveContentHost.unregister "
        + "throws FlutterError and still updates calculatedContentSensitivity when there are SensitiveContent widgets "
        + "left in the tree")]
    public void WhenSetContentSensitivityFailsUnregisterReportsAndStillUpdates()
    {
        using var tester = new FrameworkDartTester();
        MockPlatform(setContentSensitivity: FailCall(2, ContentSensitivity.AutoSensitive));
        var scKey = new ValueKey<string>("sc");

        tester.PumpWidget(new Column(children:
        [
            new DisposeTester(new SensitiveContent(ContentSensitivity.Sensitive, new Container()), scKey),
            new SensitiveContent(ContentSensitivity.AutoSensitive, new Container()),
        ]));
        tester.FirstState<DisposeTesterState>(Find.ByKey(scKey)).DisposeWidget();
        tester.Pump();

        Assert.IsType<FlutterError>(tester.TakeException());
        Assert.Equal(ContentSensitivity.AutoSensitive, SensitiveContentHost.Instance.CalculatedContentSensitivity);
    }

    [Fact(DisplayName = "SensitiveContentService is unsupported outside Android")]
    public async Task ServiceIsUnsupportedOutsideAndroid()
    {
        MockPlatform();
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.IOS;

        Assert.False(await new SensitiveContentService().IsSupported());
    }

    private static ContentSensitivity Parse(char letter) => letter switch
    {
        'S' => ContentSensitivity.Sensitive,
        'A' => ContentSensitivity.AutoSensitive,
        'N' => ContentSensitivity.NotSensitive,
        _ => throw new ArgumentOutOfRangeException(nameof(letter)),
    };

    private void MockPlatform(
        Func<ContentSensitivity, Task<object?>>? setContentSensitivity = null,
        int getContentSensitivity = (int)DefaultContentSensitivitySetting)
    {
        SystemChannels.SensitiveContent.SetPlatformMethodCallHandler(call =>
        {
            switch (call.Method)
            {
                case "SensitiveContent.setContentSensitivity":
                    var sensitivity = (ContentSensitivity)Convert.ToInt32(call.Arguments);
                    _setContentSensitivityArgs.Add(sensitivity);
                    return setContentSensitivity?.Invoke(sensitivity) ?? Task.FromResult<object?>(null);
                case "SensitiveContent.getContentSensitivity":
                    return Task.FromResult<object?>(getContentSensitivity);
                case "SensitiveContent.isSupported":
                    return Task.FromResult<object?>(true);
                default:
                    return Task.FromResult<object?>(null);
            }
        });
    }

    /// <summary>Throws a platform exception from the given call to set content sensitivity.</summary>
    private Func<ContentSensitivity, Task<object?>> FailCall(int number, ContentSensitivity expected) => sensitivity =>
        _setContentSensitivityArgs.Count == number && sensitivity == expected
            ? Task.FromException<object?>(new PlatformException(code: "test exception"))
            : Task.FromResult<object?>(null);

    /// <summary>Widget to test disposing a <see cref="SensitiveContent"/> widget.</summary>
    private sealed class DisposeTester(SensitiveContent child, Key? key = null) : StatefulWidget(key)
    {
        public SensitiveContent Child { get; } = child;

        public override State CreateState() => new DisposeTesterState();
    }

    private sealed class DisposeTesterState : State<DisposeTester>
    {
        private bool _widgetDisposed;

        public void DisposeWidget() => SetState(() => _widgetDisposed = true);

        public override Widget Build(BuildContext context) => _widgetDisposed ? new Container() : Widget.Child;
    }

    /// <summary>Widget to test changing the sensitivity of a <see cref="SensitiveContent"/> widget.</summary>
    private sealed class ChangeContentSensitivityTester(
        ContentSensitivity initialContentSensitivity,
        Widget? child = null,
        Key? key = null) : StatefulWidget(key)
    {
        public ContentSensitivity InitialContentSensitivity { get; } = initialContentSensitivity;

        public Widget? Child { get; } = child;

        public override State CreateState() => new ChangeContentSensitivityTesterState();
    }

    private sealed class ChangeContentSensitivityTesterState : State<ChangeContentSensitivityTester>
    {
        private ContentSensitivity _contentSensitivity;

        public override void InitState()
        {
            base.InitState();
            _contentSensitivity = Widget.InitialContentSensitivity;
        }

        public void ChangeContentSensitivityTo(ContentSensitivity newContentSensitivity) =>
            SetState(() => _contentSensitivity = newContentSensitivity);

        public override Widget Build(BuildContext context) =>
            new SensitiveContent(_contentSensitivity, Widget.Child ?? new Container());
    }
}
