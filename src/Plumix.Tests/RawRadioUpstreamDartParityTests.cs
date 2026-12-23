using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/raw_radio_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RawRadioUpstreamDartParityTests
{
    [Fact(DisplayName = "RawRadio control test")]
    public void RawRadioControlTest()
    {
        using var tester = new FrameworkDartTester();
        var node = new FocusNode();
        tester.AddTearDown(() => node.Dispose());
        ToggleableState? actualState = null;
        var registry = new TestRegistry<int?>();

        Widget BuildWidget()
        {
            return new RawRadio<int?>(
                value: 0,
                mouseCursor: WidgetStateProperty<MouseCursor>.All(SystemMouseCursors.Click),
                toggleable: true,
                focusNode: node,
                autofocus: false,
                enabled: true,
                groupRegistry: registry,
                builder: (context, state) =>
                {
                    actualState = state;
                    return new CustomPaint(size: new Size(40.0, 40.0), painter: new TestPainter());
                });
        }

        tester.PumpWidget(BuildWidget());
        Assert.True(actualState!.Tristate);
        Assert.False(actualState!.Value);
        Assert.Null(registry.GroupValue);

        State state = tester.State<State>(Find.ByType(typeof(RawRadio<int?>)));
        Assert.True(registry.Clients.Contains((RadioClient<int?>)state));

        tester.Tap(Find.ByType(typeof(RawRadio<int?>)));
        // Rebuilds with new group value
        tester.PumpWidget(BuildWidget());

        Assert.Equal(0, registry.GroupValue);
        Assert.True(actualState!.Value);
    }

    [Fact(DisplayName = "RawRadio disabled")]
    public void RawRadioDisabled()
    {
        using var tester = new FrameworkDartTester();
        var node = new FocusNode();
        tester.AddTearDown(() => node.Dispose());
        var registry = new TestRegistry<int?>();

        Widget BuildWidget()
        {
            return new RawRadio<int?>(
                value: 0,
                mouseCursor: WidgetStateProperty<MouseCursor>.All(SystemMouseCursors.Click),
                toggleable: true,
                focusNode: node,
                autofocus: false,
                enabled: false,
                groupRegistry: registry,
                builder: (context, state) => new CustomPaint(size: new Size(40.0, 40.0), painter: new TestPainter()));
        }

        tester.PumpWidget(BuildWidget());
        tester.Tap(Find.ByType(typeof(RawRadio<int?>)));
        // onChanged won't fire
        Assert.Null(registry.GroupValue);
    }

    [DebugOnlyFact(DisplayName = "RawRadio enabled without registry throws")]
    public void RawRadioEnabledWithoutRegistryThrows()
    {
        using var tester = new FrameworkDartTester();
        var node = new FocusNode();
        tester.AddTearDown(() => node.Dispose());

        Widget BuildWidget()
        {
            return new RawRadio<int?>(
                value: 0,
                mouseCursor: WidgetStateProperty<MouseCursor>.All(SystemMouseCursors.Click),
                toggleable: true,
                focusNode: node,
                autofocus: false,
                enabled: true,
                groupRegistry: null,
                builder: (context, state) => new CustomPaint(size: new Size(40.0, 40.0), painter: new TestPainter()));
        }

        Assert.ThrowsAny<AssertionError>(() => tester.PumpWidget(BuildWidget()));
    }

    [Fact(DisplayName =
        "Raw Radio accessibility announcements on various platforms Unselected radio should be vocalized "
        + "via hint on iOS/macOS platform")]
    public void UnselectedRadioShouldBeVocalizedViaHintOnIOSMacOSPlatform()
    {
        using var tester = new FrameworkDartTester();
        var registry = new TestRegistry<int>();
        registry.LocalGroupValue = 2;
        // To mark radio as unselected.
        WidgetsLocalizations localizations = new DefaultWidgetsLocalizations();
        var node = new FocusNode();
        tester.AddTearDown(() => node.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: new RawRadio<int>(
            value: 1,
            mouseCursor: WidgetStateProperty<MouseCursor>.All(SystemMouseCursors.Click),
            toggleable: false,
            focusNode: node,
            autofocus: false,
            enabled: true,
            groupRegistry: registry,
            builder: (context, state) => SizedBox.Square(dimension: 24.0))));

        SemanticsNode semanticNode = tester.GetSemantics(Find.ByType(typeof(RawRadio<int>)));
        // Radio semantics should have hint.
        if (PlatformDefaults.TargetPlatform == TargetPlatform.IOS
            || PlatformDefaults.TargetPlatform == TargetPlatform.MacOS)
        {
            Assert.Equal(localizations.RadioButtonUnselectedLabel, semanticNode.Hint);
        }
        else
        {
            Assert.True(string.IsNullOrEmpty(semanticNode.Hint));
        }
    }

    [Fact(DisplayName =
        "Raw Radio accessibility announcements on various platforms Selected radio should be vocalized via "
        + "the selected flag on all platforms")]
    public void SelectedRadioShouldBeVocalizedViaTheSelectedFlagOnAllPlatforms()
    {
        using var tester = new FrameworkDartTester();
        var registry = new TestRegistry<int>();
        registry.LocalGroupValue = 1;
        // To mark radio as selected.
        var node = new FocusNode();
        tester.AddTearDown(() => node.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: new RawRadio<int>(
            value: 1,
            mouseCursor: WidgetStateProperty<MouseCursor>.All(SystemMouseCursors.Click),
            toggleable: false,
            focusNode: node,
            autofocus: false,
            enabled: true,
            groupRegistry: registry,
            builder: (context, state) => SizedBox.Square(dimension: 24.0))));

        SemanticsNode semantics = tester.GetSemantics(Find.ByType(typeof(RawRadio<int>)));
        // Radio semantics should not have hint.
        Assert.True(string.IsNullOrEmpty(semantics.Hint));
    }

    [Fact(DisplayName = "RawRadio does not crash at zero area")]
    public void RawRadioDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        var focusNode = new FocusNode();
        tester.AddTearDown(() => focusNode.Dispose());
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Shrink(child: new RawRadio<int>(
                value: 1,
                mouseCursor: WidgetStateProperty<MouseCursor>.All(SystemMouseCursors.Click),
                toggleable: false,
                focusNode: focusNode,
                autofocus: false,
                groupRegistry: new TestRegistry<int>(),
                enabled: true,
                builder: (context, state) => new Text("X"))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType(typeof(RawRadio<int>))));
    }

    private sealed class TestRegistry<T> : RadioGroupRegistry<T>
    {
        public HashSet<RadioClient<T>> Clients { get; } = [];

        public T? LocalGroupValue { get; set; }

        public T? GroupValue => LocalGroupValue;

        public Action<T?> OnChanged => newValue => LocalGroupValue = newValue;

        public void RegisterClient(RadioClient<T> radio) => Clients.Add(radio);

        public void UnregisterClient(RadioClient<T> radio) => Clients.Remove(radio);
    }

    private sealed class TestPainter : CustomPainter
    {
        public override void Paint(Canvas canvas, Size size)
        {
        }

        public override bool ShouldRepaint(CustomPainter oldDelegate) => true;
    }
}
