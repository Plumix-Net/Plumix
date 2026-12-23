using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/radio_group_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RadioGroupUpstreamDartParityTests
{
    [Fact(DisplayName = "Radio group control test")]
    public void RadioGroupControlTest()
    {
        using var tester = new FrameworkDartTester();
        var key0 = new UniqueKey();
        var key1 = new UniqueKey();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new TestRadioGroup<int?>(child: new Column(
                children: [new TestRadio<int?>(key: key0, value: 0), new TestRadio<int?>(key: key1, value: 1)]))));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key0)),
            SemanticsMatchers.ContainsSemantics(isInMutuallyExclusiveGroup: true, isChecked: false, isEnabled: true));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key1)),
            SemanticsMatchers.ContainsSemantics(isInMutuallyExclusiveGroup: true, isChecked: false, isEnabled: true));

        tester.Tap(Find.ByKey(key0));
        tester.PumpAndSettle();
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key0)),
            SemanticsMatchers.ContainsSemantics(isInMutuallyExclusiveGroup: true, isChecked: true, isEnabled: true));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key1)),
            SemanticsMatchers.ContainsSemantics(isInMutuallyExclusiveGroup: true, isChecked: false, isEnabled: true));

        tester.Tap(Find.ByKey(key1));
        tester.PumpAndSettle();
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key0)),
            SemanticsMatchers.ContainsSemantics(isInMutuallyExclusiveGroup: true, isChecked: false, isEnabled: true));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key1)),
            SemanticsMatchers.ContainsSemantics(isInMutuallyExclusiveGroup: true, isChecked: true, isEnabled: true));
    }

    [Fact(DisplayName = "Radio group can have disabled radio")]
    public void RadioGroupCanHaveDisabledRadio()
    {
        using var tester = new FrameworkDartTester();
        var key0 = new UniqueKey();
        var key1 = new UniqueKey();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new TestRadioGroup<int?>(child: new Column(
                children:
                [
                    new TestRadio<int?>(key: key0, value: 0, enabled: false),
                    new TestRadio<int?>(key: key1, value: 1),
                ]))));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key0)),
            SemanticsMatchers.ContainsSemantics(isInMutuallyExclusiveGroup: true, isChecked: false, isEnabled: false));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key1)),
            SemanticsMatchers.ContainsSemantics(isInMutuallyExclusiveGroup: true, isChecked: false, isEnabled: true));

        tester.Tap(Find.ByKey(key0));
        tester.PumpAndSettle();
        // Can't be select because the radio is disabled.
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key0)),
            SemanticsMatchers.ContainsSemantics(isInMutuallyExclusiveGroup: true, isChecked: false, isEnabled: false));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key1)),
            SemanticsMatchers.ContainsSemantics(isInMutuallyExclusiveGroup: true, isChecked: false, isEnabled: true));
    }

    [Fact(DisplayName = "Radio group will not merge up")]
    public void RadioGroupWillNotMergeUp()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                container: true,
                child: new Column(
                    children:
                    [
                        new TestCheckbox(value: true, onChanged: value => { }),
                        new TestRadioGroup<int?>(child: new Column(
                            children: [new TestRadio<int?>(value: 0), new TestRadio<int?>(value: 1)])),
                        new TestCheckbox(value: true, onChanged: value => { }),
                    ]))));
        SemanticsNode radioGroup = tester.GetSemantics(Find.ByType(typeof(RadioGroup<int?>)));
        Assert.Equal(2, radioGroup.Children.Count);
    }

    [Fact(DisplayName = "Radio group can use arrow key")]
    public void RadioGroupCanUseArrowKey()
    {
        using var tester = new FrameworkDartTester();
        var key0 = new UniqueKey();
        var key1 = new UniqueKey();
        var key2 = new UniqueKey();
        var focusNode = new FocusNode();
        tester.AddTearDown(() => focusNode.Dispose());
        tester.PumpWidget(new TestWidgetsApp(home: new TestRadioGroup<int?>(child: new Column(
            children:
            [
                new TestRadio<int?>(key: key0, focusNode: focusNode, value: 0),
                new TestRadio<int?>(key: key1, value: 1),
                new TestRadio<int?>(key: key2, value: 2),
            ]))));

        TestRadioGroupState<int?> state = tester.State<TestRadioGroupState<int?>>(Find.ByType(
            typeof(TestRadioGroup<int?>)));

        tester.Tap(Find.ByKey(key0));
        focusNode.RequestFocus();
        tester.PumpAndSettle();
        Assert.Equal(0, state.GroupValue);
        Assert.True(focusNode.HasFocus);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.PumpAndSettle();
        Assert.Equal(1, state.GroupValue);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.PumpAndSettle();
        Assert.Equal(2, state.GroupValue);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.PumpAndSettle();
        // Wrap around
        Assert.Equal(0, state.GroupValue);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        tester.PumpAndSettle();
        // Wrap around
        Assert.Equal(2, state.GroupValue);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.PumpAndSettle();
        // Wrap around
        Assert.Equal(1, state.GroupValue);
    }

    [Fact(DisplayName = "Radio group arrow key skips disabled radio")]
    public void RadioGroupArrowKeySkipsDisabledRadio()
    {
        using var tester = new FrameworkDartTester();
        var key0 = new UniqueKey();
        var key1 = new UniqueKey();
        var key2 = new UniqueKey();
        var focusNode = new FocusNode();
        tester.AddTearDown(() => focusNode.Dispose());
        tester.PumpWidget(new TestWidgetsApp(home: new TestRadioGroup<int?>(child: new Column(
            children:
            [
                new TestRadio<int?>(key: key0, focusNode: focusNode, value: 0),
                new TestRadio<int?>(key: key1, enabled: false, value: 1),
                new TestRadio<int?>(key: key2, value: 2),
            ]))));

        TestRadioGroupState<int?> state = tester.State<TestRadioGroupState<int?>>(Find.ByType(
            typeof(TestRadioGroup<int?>)));

        tester.Tap(Find.ByKey(key0));
        focusNode.RequestFocus();
        tester.PumpAndSettle();
        Assert.Equal(0, state.GroupValue);
        Assert.True(focusNode.HasFocus);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.PumpAndSettle();
        Assert.Equal(2, state.GroupValue);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.PumpAndSettle();
        // Wrap around
        Assert.Equal(0, state.GroupValue);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.PumpAndSettle();
        Assert.Equal(2, state.GroupValue);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        tester.PumpAndSettle();
        Assert.Equal(0, state.GroupValue);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.PumpAndSettle();
        // Wrap around
        Assert.Equal(2, state.GroupValue);
    }

    [Fact(DisplayName = "Radio group can tab in and out")]
    public void RadioGroupCanTabInAndOut()
    {
        using var tester = new FrameworkDartTester();
        var key0 = new UniqueKey();
        var key1 = new UniqueKey();
        var key2 = new UniqueKey();
        var radio0 = new FocusNode();
        tester.AddTearDown(() => radio0.Dispose());
        var radio1 = new FocusNode();
        tester.AddTearDown(() => radio1.Dispose());
        var textFieldBefore = new FocusNode();
        tester.AddTearDown(() => textFieldBefore.Dispose());
        var textFieldAfter = new FocusNode();
        tester.AddTearDown(() => textFieldAfter.Dispose());
        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new TestTextField(focusNode: textFieldBefore),
                new TestRadioGroup<int?>(child: new Column(
                    children:
                    [
                        new TestRadio<int?>(key: key0, focusNode: radio0, value: 0),
                        new TestRadio<int?>(key: key1, focusNode: radio1, value: 1),
                        new TestRadio<int?>(key: key2, value: 2),
                    ])),
                new TestTextField(focusNode: textFieldAfter),
            ])));

        textFieldBefore.RequestFocus();
        tester.Pump();
        Assert.True(textFieldBefore.HasFocus);

        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.Pump();
        // If no selected radio, focus the first.
        Assert.False(textFieldBefore.HasFocus);
        Assert.True(radio0.HasFocus);

        // tab out the radio group.
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.Pump();
        Assert.False(radio0.HasFocus);
        Assert.False(radio1.HasFocus);
        Assert.True(textFieldAfter.HasFocus);

        // Select the radio 1
        tester.Tap(Find.ByKey(key1));
        tester.Pump();
        TestRadioGroupState<int?> state = tester.State<TestRadioGroupState<int?>>(Find.ByType(
            typeof(TestRadioGroup<int?>)));
        Assert.Equal(1, state.GroupValue);
        // focus textFieldAfter again.
        textFieldAfter.RequestFocus();
        tester.Pump();
        Assert.True(textFieldAfter.HasFocus);

        // shift+tab in the radio again.
        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        tester.Pump();
        // Should focus selected radio
        Assert.False(radio0.HasFocus);
        Assert.True(radio1.HasFocus);
        Assert.False(textFieldAfter.HasFocus);
    }

    [DebugOnlyFact(DisplayName = "Radio group throws on multiple selection")]
    public void RadioGroupThrowsOnMultipleSelection()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new UniqueKey();
        tester.PumpWidget(new TestWidgetsApp(home: new TestRadioGroup<int?>(child: new Column(
            children:
            [
                new TestRadio<int?>(value: 0),
                new TestRadio<int?>(key: key1, value: 1),
                new TestRadio<int?>(value: 1),
                new TestRadio<int?>(value: 2),
            ]))));

        Assert.Null(tester.TakeException());

        tester.Tap(Find.ByKey(key1));
        tester.Pump();

        Assert.Equal(
            "RadioGroupPolicy can't be used for a radio group that allows multiple selection.",
            Assert.IsAssignableFrom<FlutterError>(tester.TakeException()).Message);
    }

    [Fact(DisplayName = "Radio group does not throw when number of children decreases")]
    public void RadioGroupDoesNotThrowWhenNumberOfChildrenDecreases()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidgetsApp(home: new RadioGroup<int?>(
            onChanged: _ => { },
            groupValue: 4,
            child: new Column(
                children:
                [
                    new TestRadio<int?>(value: 0),
                    new TestRadio<int?>(value: 1),
                    new TestRadio<int?>(value: 2),
                    new TestRadio<int?>(value: 3),
                    new TestRadio<int?>(value: 4),
                ]))));

        Assert.Null(tester.TakeException());

        tester.PumpWidget(new TestWidgetsApp(home: new RadioGroup<int?>(
            onChanged: _ => { },
            groupValue: 4,
            child: new Column(
                children:
                [
                    new TestRadio<int?>(value: 1),
                    new TestRadio<int?>(value: 2),
                    new TestRadio<int?>(value: 3),
                    new TestRadio<int?>(value: 4),
                ]))));

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Radio group does not intercept key events when no radio is focused")]
    public void RadioGroupDoesNotInterceptKeyEventsWhenNoRadioIsFocused()
    {
        using var tester = new FrameworkDartTester();
        List<string> log = [];
        Dictionary<ShortcutActivator, Intent> shortcuts = new Dictionary<ShortcutActivator, Intent>
        {
            [new SingleActivator(LogicalKeyboardKey.ArrowLeft)] = new VoidCallbackIntent(() => log.Add("←")),
            [new SingleActivator(LogicalKeyboardKey.ArrowRight)] = new VoidCallbackIntent(() => log.Add("→")),
            [new SingleActivator(LogicalKeyboardKey.ArrowDown)] = new VoidCallbackIntent(() => log.Add("↓")),
            [new SingleActivator(LogicalKeyboardKey.ArrowUp)] = new VoidCallbackIntent(() => log.Add("↑")),
            [new SingleActivator(LogicalKeyboardKey.Space)] = new VoidCallbackIntent(() => log.Add("_")),
        };

        var firstRadioFocusNode = new FocusNode();
        tester.AddTearDown(() => firstRadioFocusNode.Dispose());
        var textFieldFocusNode = new FocusNode();
        tester.AddTearDown(() => textFieldFocusNode.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: new Shortcuts(
            shortcuts: shortcuts,
            child: new TestRadioGroup<int?>(child: new Column(
                children:
                [
                    new TestRadio<int?>(focusNode: firstRadioFocusNode, value: 0),
                    new TestRadio<int?>(value: 1),
                    new TestRadio<int?>(value: 2),
                    new TestTextField(focusNode: textFieldFocusNode),
                ])))));

        TestRadioGroupState<int?> state = tester.State<TestRadioGroupState<int?>>(Find.ByType(
            typeof(TestRadioGroup<int?>)));

        // Focus on the first radio and toggle it.
        firstRadioFocusNode.RequestFocus();
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.Space);
        tester.PumpAndSettle();
        Assert.Equal(0, state.GroupValue);
        Assert.True(firstRadioFocusNode.HasFocus);

        // Toggle the second radio with shortcut.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.PumpAndSettle();
        Assert.Equal(1, state.GroupValue);
        // Log is empty because radio group handles shortcuts.
        Assert.Empty(log);

        // Toggle the first radio with shortcut.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        tester.PumpAndSettle();
        Assert.Equal(0, state.GroupValue);
        Assert.Empty(log);

        // Move focus to the text field.
        // Now radio group will ignore shortcuts as there are no focused radios.
        textFieldFocusNode.RequestFocus();
        tester.PumpAndSettle();

        // Verify that shortcuts are not intercepted by the radio group.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        tester.PumpAndSettle();
        Assert.Equal(0, state.GroupValue);
        Assert.Equal((string[])["←"], log);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.PumpAndSettle();
        Assert.Equal(0, state.GroupValue);
        Assert.Equal((string[])["←", "→"], log);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.PumpAndSettle();
        Assert.Equal(0, state.GroupValue);
        Assert.Equal((string[])["←", "→", "↓"], log);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.PumpAndSettle();
        Assert.Equal(0, state.GroupValue);
        Assert.Equal((string[])["←", "→", "↓", "↑"], log);

        tester.SendKeyEvent(LogicalKeyboardKey.Space);
        tester.PumpAndSettle();
        Assert.Equal(0, state.GroupValue);
        Assert.Equal((string[])["←", "→", "↓", "↑", "_"], log);

        log.Clear();
        Assert.Empty(log);

        // Focus on the first radio.
        firstRadioFocusNode.RequestFocus();
        tester.Pump();
        Assert.Equal(0, state.GroupValue);
        Assert.True(firstRadioFocusNode.HasFocus);

        // Verify that radio group handles shortcuts again.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.PumpAndSettle();
        Assert.Equal(1, state.GroupValue);
        Assert.Empty(log);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.PumpAndSettle();
        Assert.Equal(0, state.GroupValue);
        Assert.Empty(log);
    }

    [Fact(DisplayName = "RadioGroup does not crash at zero area")]
    public void RadioGroupDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        var focusNode1 = new FocusNode();
        var focusNode2 = new FocusNode();
        tester.AddTearDown(() => focusNode1.Dispose());
        tester.AddTearDown(() => focusNode2.Dispose());
        tester.PumpWidget(new TestWidgetsApp(
            home: new Center(child: SizedBox.Shrink(child: new TestRadioGroup<int?>(child: new Column(
            children:
            [
                new RawRadio<int>(
                    value: 1,
                    mouseCursor: WidgetStateProperty<MouseCursor>.All(SystemMouseCursors.Click),
                    toggleable: false,
                    focusNode: focusNode1,
                    autofocus: false,
                    groupRegistry: new TestRadioGroupRegistry<int>(),
                    enabled: true,
                    builder: (context, state) => new Text("X")),
                new RawRadio<int>(
                    value: 2,
                    mouseCursor: WidgetStateProperty<MouseCursor>.All(SystemMouseCursors.Click),
                    toggleable: false,
                    focusNode: focusNode2,
                    autofocus: false,
                    groupRegistry: new TestRadioGroupRegistry<int>(),
                    enabled: true,
                    builder: (context, state) => new Text("Y")),
            ]))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType(typeof(TestRadioGroup<int?>))));
    }
}
