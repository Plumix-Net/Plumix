using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/shortcuts_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ShortcutsUpstreamDartParityTests
{
    private Color _kOrangeColor = new Color(0xFFFF8800);

    private Color _kBlueColor = new Color(0xFF0000FF);

    [Fact(DisplayName = "LogicalKeySet LogicalKeySet passes parameters correctly.")]
    public void LogicalKeySetPassesParametersCorrectly()
    {
        var set1 = new LogicalKeySet(LogicalKeyboardKey.KeyA);
        var set2 = new LogicalKeySet(LogicalKeyboardKey.KeyA, LogicalKeyboardKey.KeyB);
        var set3 = new LogicalKeySet(LogicalKeyboardKey.KeyA, LogicalKeyboardKey.KeyB, LogicalKeyboardKey.KeyC);
        var set4 = new LogicalKeySet(
            LogicalKeyboardKey.KeyA,
            LogicalKeyboardKey.KeyB,
            LogicalKeyboardKey.KeyC,
            LogicalKeyboardKey.KeyD);
        var setFromSet = new LogicalKeySet(
            new HashSet<LogicalKeyboardKey> { LogicalKeyboardKey.KeyA,
                LogicalKeyboardKey.KeyB, LogicalKeyboardKey.KeyC, LogicalKeyboardKey.KeyD });
        Assert.Equal((LogicalKeyboardKey[])[LogicalKeyboardKey.KeyA], set1.Keys);
        Assert.Equal((LogicalKeyboardKey[])[LogicalKeyboardKey.KeyA, LogicalKeyboardKey.KeyB], set2.Keys);
        Assert.Equal(
            (LogicalKeyboardKey[])[LogicalKeyboardKey.KeyA, LogicalKeyboardKey.KeyB, LogicalKeyboardKey.KeyC],
            set3.Keys);
        Assert.Equal(
            (LogicalKeyboardKey[])
            [
                LogicalKeyboardKey.KeyA,
                LogicalKeyboardKey.KeyB,
                LogicalKeyboardKey.KeyC,
                LogicalKeyboardKey.KeyD,
            ],
            set4.Keys);
        Assert.Equal(
            (LogicalKeyboardKey[])
            [
                LogicalKeyboardKey.KeyA,
                LogicalKeyboardKey.KeyB,
                LogicalKeyboardKey.KeyC,
                LogicalKeyboardKey.KeyD,
            ],
            setFromSet.Keys);
    }

    [Fact(DisplayName = "LogicalKeySet LogicalKeySet works as a map key.")]
    public void LogicalKeySetWorksAsAMapKey()
    {
        var set1 = new LogicalKeySet(LogicalKeyboardKey.KeyA);
        var set2 = new LogicalKeySet(
            LogicalKeyboardKey.KeyA,
            LogicalKeyboardKey.KeyB,
            LogicalKeyboardKey.KeyC,
            LogicalKeyboardKey.KeyD);
        var set3 = new LogicalKeySet(
            LogicalKeyboardKey.KeyD,
            LogicalKeyboardKey.KeyC,
            LogicalKeyboardKey.KeyB,
            LogicalKeyboardKey.KeyA);
        var set4 = new LogicalKeySet(
            new HashSet<LogicalKeyboardKey> { LogicalKeyboardKey.KeyD,
                LogicalKeyboardKey.KeyC, LogicalKeyboardKey.KeyB, LogicalKeyboardKey.KeyA });
        Dictionary<LogicalKeySet, string> map = new Dictionary<LogicalKeySet, string>
        {
            [set1] = "one",
        };
        Assert.Equal(set2, set3);
        Assert.Equal(set2, set4);
        Assert.Equal(set3.GetHashCode(), set2.GetHashCode());
        Assert.Equal(set4.GetHashCode(), set2.GetHashCode());
        Assert.True(map.ContainsKey(set1));
        Assert.True(map.ContainsKey(new LogicalKeySet(LogicalKeyboardKey.KeyA)));
        Assert.Equal(
            new LogicalKeySet(
                new HashSet<LogicalKeyboardKey> { LogicalKeyboardKey.KeyA,
                    LogicalKeyboardKey.KeyB, LogicalKeyboardKey.KeyC, LogicalKeyboardKey.KeyD }),
            set2);
    }

    [Fact(DisplayName = "LogicalKeySet handles two keys")]
    public void HandlesTwoKeys()
    {
        using var tester = new FrameworkDartTester();
        int invoked = 0;
        tester.PumpWidget(ActivatorTester(
            new LogicalKeySet(LogicalKeyboardKey.KeyC, LogicalKeyboardKey.Control),
            intent => invoked += 1));
        tester.Pump();

        // LCtrl -> KeyC: Accept
        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlLeft);
        Assert.Equal(0, invoked);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyC);
        Assert.Equal(1, invoked);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyC);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlLeft);
        Assert.Equal(1, invoked);
        invoked = 0;

        // KeyC -> LCtrl: Accept
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyC);
        Assert.Equal(0, invoked);
        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlLeft);
        Assert.Equal(1, invoked);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyC);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlLeft);
        Assert.Equal(1, invoked);
        invoked = 0;

        // RCtrl -> KeyC: Accept
        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlRight);
        Assert.Equal(0, invoked);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyC);
        Assert.Equal(1, invoked);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyC);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlRight);
        Assert.Equal(1, invoked);
        invoked = 0;

        // LCtrl -> LShift -> KeyC: Reject
        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlLeft);
        tester.SendKeyDownEvent(LogicalKeyboardKey.ShiftLeft);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyC);
        Assert.Equal(0, invoked);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyC);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlLeft);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ShiftLeft);
        Assert.Equal(0, invoked);
        invoked = 0;

        // LCtrl -> KeyA -> KeyC: Reject
        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlLeft);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyA);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyC);
        Assert.Equal(0, invoked);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyC);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlLeft);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyA);
        Assert.Equal(0, invoked);
        invoked = 0;

        Assert.Empty(HardwareKeyboard.Instance.LogicalKeysPressed);
    }

    [Fact(DisplayName = "LogicalKeySet LogicalKeySet.hashCode is stable")]
    public void LogicalKeySetHashCodeIsStable()
    {
        var set1 = new LogicalKeySet(LogicalKeyboardKey.KeyA);
        Assert.Equal(set1.GetHashCode(), set1.GetHashCode());

        var set2 = new LogicalKeySet(LogicalKeyboardKey.KeyA, LogicalKeyboardKey.KeyB);
        Assert.Equal(set2.GetHashCode(), set2.GetHashCode());

        var set3 = new LogicalKeySet(LogicalKeyboardKey.KeyA, LogicalKeyboardKey.KeyB, LogicalKeyboardKey.KeyC);
        Assert.Equal(set3.GetHashCode(), set3.GetHashCode());

        var set4 = new LogicalKeySet(
            LogicalKeyboardKey.KeyA,
            LogicalKeyboardKey.KeyB,
            LogicalKeyboardKey.KeyC,
            LogicalKeyboardKey.KeyD);
        Assert.Equal(set4.GetHashCode(), set4.GetHashCode());
    }

    [Fact(DisplayName = "LogicalKeySet LogicalKeySet.hashCode is order-independent")]
    public void LogicalKeySetHashCodeIsOrderIndependent()
    {
        Assert.Equal(
            new LogicalKeySet(LogicalKeyboardKey.KeyA).GetHashCode(),
            new LogicalKeySet(LogicalKeyboardKey.KeyA).GetHashCode());
        Assert.Equal(
            new LogicalKeySet(LogicalKeyboardKey.KeyB, LogicalKeyboardKey.KeyA).GetHashCode(),
            new LogicalKeySet(LogicalKeyboardKey.KeyA, LogicalKeyboardKey.KeyB).GetHashCode());
        Assert.Equal(
            new LogicalKeySet(LogicalKeyboardKey.KeyC, LogicalKeyboardKey.KeyB, LogicalKeyboardKey.KeyA).GetHashCode(),
            new LogicalKeySet(LogicalKeyboardKey.KeyA, LogicalKeyboardKey.KeyB, LogicalKeyboardKey.KeyC).GetHashCode());
        Assert.Equal(
            new LogicalKeySet(
                LogicalKeyboardKey.KeyD,
                LogicalKeyboardKey.KeyC,
                LogicalKeyboardKey.KeyB,
                LogicalKeyboardKey.KeyA).GetHashCode(),
            new LogicalKeySet(
                LogicalKeyboardKey.KeyA,
                LogicalKeyboardKey.KeyB,
                LogicalKeyboardKey.KeyC,
                LogicalKeyboardKey.KeyD).GetHashCode());
    }

    [Fact(DisplayName = "LogicalKeySet isActivatedBy works as expected")]
    public void IsActivatedByWorksAsExpected()
    {
        using var tester = new FrameworkDartTester();
        // Collect some key events to use for testing.
        List<KeyEvent> events = [];
        tester.PumpWidget(new Focus(
            autofocus: true,
            onKeyEvent: (node, @event) =>
            {
                events.Add(@event);
                return KeyEventResult.Ignored;
            },
            child: new SizedBox()));

        var set = new LogicalKeySet(LogicalKeyboardKey.KeyA, LogicalKeyboardKey.Control);

        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlLeft);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyA);
        Assert.True(ShortcutActivator.IsActivatedBy(set, events[^1]));
        tester.SendKeyRepeatEvent(LogicalKeyboardKey.KeyA);
        Assert.True(ShortcutActivator.IsActivatedBy(set, events[^1]));
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyA);
        Assert.False(ShortcutActivator.IsActivatedBy(set, events[^1]));
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlLeft);
        Assert.False(ShortcutActivator.IsActivatedBy(set, events[^1]));
    }

    [DebugOnlyFact(DisplayName = "LogicalKeySet LogicalKeySet diagnostics work.")]
    public void LogicalKeySetDiagnosticsWork()
    {
        var builder = new DiagnosticPropertiesBuilder();

        new LogicalKeySet(LogicalKeyboardKey.KeyA, LogicalKeyboardKey.KeyB).DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(node => !node.IsFiltered(DiagnosticLevel.Info)).Select(
            node => node.ToString()!).ToList();

        Assert.Equal(1, description.Count);
        Assert.Equal("keys: Key A + Key B", description[0]);
    }

    [Fact(DisplayName = "SingleActivator handles Ctrl-C")]
    public void HandlesCtrlC()
    {
        using var tester = new FrameworkDartTester();
        int invoked = 0;
        tester.PumpWidget(ActivatorTester(
            new SingleActivator(LogicalKeyboardKey.KeyC, control: true),
            intent => invoked += 1));
        tester.Pump();

        // LCtrl -> KeyC: Accept
        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlLeft);
        Assert.Equal(0, invoked);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyC);
        Assert.Equal(1, invoked);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyC);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlLeft);
        Assert.Equal(1, invoked);
        invoked = 0;

        // KeyC -> LCtrl: Reject
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyC);
        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlLeft);
        Assert.Equal(0, invoked);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyC);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlLeft);
        invoked = 0;

        // LShift -> LCtrl -> KeyC: Reject
        tester.SendKeyDownEvent(LogicalKeyboardKey.ShiftLeft);
        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlLeft);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyC);
        Assert.Equal(0, invoked);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyC);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlLeft);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ShiftLeft);
        invoked = 0;

        // With Ctrl-C pressed, KeyA -> Release KeyA: Reject
        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlLeft);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyC);
        invoked = 0;
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyA);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyA);
        Assert.Equal(0, invoked);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyC);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlLeft);
        invoked = 0;

        // LCtrl -> KeyA -> KeyC: Accept
        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlLeft);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyA);
        Assert.Equal(0, invoked);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyC);
        Assert.Equal(1, invoked);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyA);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyC);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlLeft);
        invoked = 0;

        // RCtrl -> KeyC: Accept
        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlRight);
        Assert.Equal(0, invoked);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyC);
        Assert.Equal(1, invoked);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyC);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlRight);
        Assert.Equal(1, invoked);
        invoked = 0;

        // LCtrl -> RCtrl -> KeyC: Accept
        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlLeft);
        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlRight);
        Assert.Equal(0, invoked);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyC);
        Assert.Equal(1, invoked);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyC);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlLeft);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlRight);
        Assert.Equal(1, invoked);
        invoked = 0;

        // While holding Ctrl-C, press KeyA: Reject
        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlLeft);
        Assert.Equal(0, invoked);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyC);
        Assert.Equal(1, invoked);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyA);
        Assert.Equal(1, invoked);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyC);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyA);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlLeft);
        Assert.Equal(1, invoked);
        invoked = 0;

        Assert.Empty(HardwareKeyboard.Instance.LogicalKeysPressed);
    }

    [Fact(DisplayName = "SingleActivator handles repeated events")]
    public void HandlesRepeatedEvents()
    {
        using var tester = new FrameworkDartTester();
        int invoked = 0;
        tester.PumpWidget(ActivatorTester(
            new SingleActivator(LogicalKeyboardKey.KeyC, control: true),
            intent => invoked += 1));
        tester.Pump();

        // LCtrl -> KeyC: Accept
        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlLeft);
        Assert.Equal(0, invoked);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyC);
        Assert.Equal(1, invoked);
        tester.SendKeyRepeatEvent(LogicalKeyboardKey.KeyC);
        Assert.Equal(2, invoked);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyC);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlLeft);
        Assert.Equal(2, invoked);
        invoked = 0;

        Assert.Empty(HardwareKeyboard.Instance.LogicalKeysPressed);
    }

    [Fact(DisplayName = "SingleActivator rejects repeated events if requested")]
    public void RejectsRepeatedEventsIfRequested()
    {
        using var tester = new FrameworkDartTester();
        int invoked = 0;
        tester.PumpWidget(ActivatorTester(
            new SingleActivator(LogicalKeyboardKey.KeyC, control: true, includeRepeats: false),
            intent => invoked += 1));
        tester.Pump();

        // LCtrl -> KeyC: Accept
        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlLeft);
        Assert.Equal(0, invoked);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyC);
        Assert.Equal(1, invoked);
        tester.SendKeyRepeatEvent(LogicalKeyboardKey.KeyC);
        Assert.Equal(1, invoked);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyC);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlLeft);
        Assert.Equal(1, invoked);
        invoked = 0;

        Assert.Empty(HardwareKeyboard.Instance.LogicalKeysPressed);
    }

    [Fact(DisplayName = "SingleActivator handles Shift-Ctrl-C")]
    public void HandlesShiftCtrlC()
    {
        using var tester = new FrameworkDartTester();
        int invoked = 0;
        tester.PumpWidget(ActivatorTester(
            new SingleActivator(LogicalKeyboardKey.KeyC, shift: true, control: true),
            intent => invoked += 1));
        tester.Pump();

        // LShift -> LCtrl -> KeyC: Accept
        tester.SendKeyDownEvent(LogicalKeyboardKey.ShiftLeft);
        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlLeft);
        Assert.Equal(0, invoked);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyC);
        Assert.Equal(1, invoked);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyC);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlLeft);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ShiftLeft);
        Assert.Equal(1, invoked);
        invoked = 0;

        // LCtrl -> LShift -> KeyC: Accept
        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlLeft);
        tester.SendKeyDownEvent(LogicalKeyboardKey.ShiftLeft);
        Assert.Equal(0, invoked);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyC);
        Assert.Equal(1, invoked);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyC);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlLeft);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ShiftLeft);
        Assert.Equal(1, invoked);
        invoked = 0;

        // LCtrl -> KeyC -> LShift: Reject
        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlLeft);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyC);
        tester.SendKeyDownEvent(LogicalKeyboardKey.ShiftLeft);
        Assert.Equal(0, invoked);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyC);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlLeft);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ShiftLeft);
        Assert.Equal(0, invoked);
        invoked = 0;

        Assert.Empty(HardwareKeyboard.Instance.LogicalKeysPressed);
    }

    [Fact(DisplayName = "SingleActivator isActivatedBy works as expected")]
    public void SingleActivatorIsActivatedByWorksAsExpected()
    {
        using var tester = new FrameworkDartTester();
        // Collect some key events to use for testing.
        List<KeyEvent> events = [];
        tester.PumpWidget(new Focus(
            autofocus: true,
            onKeyEvent: (node, @event) =>
            {
                events.Add(@event);
                return KeyEventResult.Ignored;
            },
            child: new SizedBox()));

        var singleActivator = new SingleActivator(LogicalKeyboardKey.KeyA, control: true);

        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlLeft);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyA);
        Assert.True(ShortcutActivator.IsActivatedBy(singleActivator, events[^1]));
        tester.SendKeyRepeatEvent(LogicalKeyboardKey.KeyA);
        Assert.True(ShortcutActivator.IsActivatedBy(singleActivator, events[^1]));
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyA);
        Assert.False(ShortcutActivator.IsActivatedBy(singleActivator, events[^1]));
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlLeft);
        Assert.False(ShortcutActivator.IsActivatedBy(singleActivator, events[^1]));

        var noRepeatSingleActivator = new SingleActivator(
            LogicalKeyboardKey.KeyA,
            control: true,
            includeRepeats: false);

        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlLeft);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyA);
        Assert.True(ShortcutActivator.IsActivatedBy(noRepeatSingleActivator, events[^1]));
        tester.SendKeyRepeatEvent(LogicalKeyboardKey.KeyA);
        Assert.False(ShortcutActivator.IsActivatedBy(noRepeatSingleActivator, events[^1]));
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyA);
        Assert.False(ShortcutActivator.IsActivatedBy(noRepeatSingleActivator, events[^1]));
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlLeft);
        Assert.False(ShortcutActivator.IsActivatedBy(noRepeatSingleActivator, events[^1]));
    }

    [Fact(DisplayName = "SingleActivator numLock works as expected when set to LockState.locked")]
    public void NumLockWorksAsExpectedWhenSetToLockStateLocked()
    {
        using var tester = new FrameworkDartTester();
        // Collect some key events to use for testing.
        List<KeyEvent> events = [];
        tester.PumpWidget(new Focus(
            autofocus: true,
            onKeyEvent: (node, @event) =>
            {
                events.Add(@event);
                return KeyEventResult.Ignored;
            },
            child: new SizedBox()));

        var singleActivator = new SingleActivator(LogicalKeyboardKey.Numpad4, numLock: LockState.Locked);

        // Lock NumLock.
        tester.SendKeyEvent(LogicalKeyboardKey.NumLock);
        Assert.True(HardwareKeyboard.Instance.LockModesEnabled.Contains(KeyboardLockMode.NumLock));

        tester.SendKeyDownEvent(LogicalKeyboardKey.Numpad4);
        Assert.True(ShortcutActivator.IsActivatedBy(singleActivator, events[^1]));

        tester.SendKeyUpEvent(LogicalKeyboardKey.Numpad4);

        // Unlock NumLock.
        tester.SendKeyEvent(LogicalKeyboardKey.NumLock);
        Assert.False(HardwareKeyboard.Instance.LockModesEnabled.Contains(KeyboardLockMode.NumLock));

        tester.SendKeyDownEvent(LogicalKeyboardKey.Numpad4);
        Assert.False(ShortcutActivator.IsActivatedBy(singleActivator, events[^1]));

        tester.SendKeyUpEvent(LogicalKeyboardKey.Numpad4);
    }

    [Fact(DisplayName = "SingleActivator numLock works as expected when set to LockState.unlocked")]
    public void NumLockWorksAsExpectedWhenSetToLockStateUnlocked()
    {
        using var tester = new FrameworkDartTester();
        // Collect some key events to use for testing.
        List<KeyEvent> events = [];
        tester.PumpWidget(new Focus(
            autofocus: true,
            onKeyEvent: (node, @event) =>
            {
                events.Add(@event);
                return KeyEventResult.Ignored;
            },
            child: new SizedBox()));

        var singleActivator = new SingleActivator(LogicalKeyboardKey.Numpad4, numLock: LockState.Unlocked);

        // Lock NumLock.
        tester.SendKeyEvent(LogicalKeyboardKey.NumLock);
        Assert.True(HardwareKeyboard.Instance.LockModesEnabled.Contains(KeyboardLockMode.NumLock));

        tester.SendKeyDownEvent(LogicalKeyboardKey.Numpad4);
        Assert.False(ShortcutActivator.IsActivatedBy(singleActivator, events[^1]));

        tester.SendKeyUpEvent(LogicalKeyboardKey.Numpad4);

        // Unlock NumLock.
        tester.SendKeyEvent(LogicalKeyboardKey.NumLock);
        Assert.False(HardwareKeyboard.Instance.LockModesEnabled.Contains(KeyboardLockMode.NumLock));

        tester.SendKeyDownEvent(LogicalKeyboardKey.Numpad4);
        Assert.True(ShortcutActivator.IsActivatedBy(singleActivator, events[^1]));

        tester.SendKeyUpEvent(LogicalKeyboardKey.Numpad4);
    }

    [Fact(DisplayName = "SingleActivator numLock works as expected when set to LockState.ignored")]
    public void NumLockWorksAsExpectedWhenSetToLockStateIgnored()
    {
        using var tester = new FrameworkDartTester();
        // Collect some key events to use for testing.
        List<KeyEvent> events = [];
        tester.PumpWidget(new Focus(
            autofocus: true,
            onKeyEvent: (node, @event) =>
            {
                events.Add(@event);
                return KeyEventResult.Ignored;
            },
            child: new SizedBox()));

        var singleActivator = new SingleActivator(LogicalKeyboardKey.Numpad4);

        // Lock NumLock.
        tester.SendKeyEvent(LogicalKeyboardKey.NumLock);
        Assert.True(HardwareKeyboard.Instance.LockModesEnabled.Contains(KeyboardLockMode.NumLock));

        tester.SendKeyDownEvent(LogicalKeyboardKey.Numpad4);
        Assert.True(ShortcutActivator.IsActivatedBy(singleActivator, events[^1]));

        tester.SendKeyUpEvent(LogicalKeyboardKey.Numpad4);

        // Unlock NumLock.
        tester.SendKeyEvent(LogicalKeyboardKey.NumLock);
        Assert.False(HardwareKeyboard.Instance.LockModesEnabled.Contains(KeyboardLockMode.NumLock));

        tester.SendKeyDownEvent(LogicalKeyboardKey.Numpad4);
        Assert.True(ShortcutActivator.IsActivatedBy(singleActivator, events[^1]));

        tester.SendKeyUpEvent(LogicalKeyboardKey.Numpad4);
    }

    [DebugOnlyFact(DisplayName = "SingleActivator diagnostics. single key")]
    public void SingleKey()
    {
        var builder = new DiagnosticPropertiesBuilder();

        new SingleActivator(LogicalKeyboardKey.KeyA).DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(node => !node.IsFiltered(DiagnosticLevel.Info)).Select(
            node => node.ToString()!).ToList();

        Assert.Equal(1, description.Count);
        Assert.Equal("keys: Key A", description[0]);
    }

    [DebugOnlyFact(DisplayName = "SingleActivator diagnostics. no repeats")]
    public void NoRepeats()
    {
        var builder = new DiagnosticPropertiesBuilder();

        new SingleActivator(LogicalKeyboardKey.KeyA, includeRepeats: false).DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(node => !node.IsFiltered(DiagnosticLevel.Info)).Select(
            node => node.ToString()!).ToList();

        Assert.Equal(2, description.Count);
        Assert.Equal("keys: Key A", description[0]);
        Assert.Equal("excluding repeats", description[1]);
    }

    [DebugOnlyFact(DisplayName = "SingleActivator diagnostics. combination")]
    public void Combination()
    {
        var builder = new DiagnosticPropertiesBuilder();

        new SingleActivator(LogicalKeyboardKey.KeyA, control: true, shift: true, alt: true, meta: true)
            .DebugFillProperties(
            builder);

        List<string> description = builder.Properties.Where(node => !node.IsFiltered(DiagnosticLevel.Info)).Select(
            node => node.ToString()!).ToList();

        Assert.Equal(1, description.Count);
        Assert.Equal("keys: Control + Alt + Meta + Shift + Key A", description[0]);
    }

    [Fact(DisplayName = "Shortcuts Default constructed Shortcuts has empty shortcuts")]
    public void DefaultConstructedShortcutsHasEmptyShortcuts()
    {
        using var tester = new FrameworkDartTester();
        var shortcuts = new Shortcuts(shortcuts: new Dictionary<ShortcutActivator, Intent>(), child: new SizedBox());
        tester.PumpWidget(shortcuts);
        Assert.NotNull(shortcuts.ShortcutsMap);
        Assert.Empty(shortcuts.ShortcutsMap);
    }

    [Fact(DisplayName = "Shortcuts Default constructed Shortcuts.manager has empty shortcuts")]
    public void DefaultConstructedShortcutsManagerHasEmptyShortcuts()
    {
        using var tester = new FrameworkDartTester();
        var manager = new ShortcutManager();
        tester.AddTearDown(() => manager.Dispose());
        Assert.NotNull(manager.Shortcuts);
        Assert.Empty(manager.Shortcuts);
        var shortcuts = new Shortcuts(manager: manager, child: new SizedBox());
        tester.PumpWidget(shortcuts);
        Assert.NotNull(shortcuts.ShortcutsMap);
        Assert.Empty(shortcuts.ShortcutsMap);
    }

    [Fact(DisplayName = "Shortcuts Shortcuts.manager passes on shortcuts")]
    public void ShortcutsManagerPassesOnShortcuts()
    {
        using var tester = new FrameworkDartTester();
        Dictionary<ShortcutActivator, Intent> testShortcuts = new Dictionary<ShortcutActivator, Intent>
        {
            [new LogicalKeySet(LogicalKeyboardKey.Shift)] = new TestIntent(),
        };
        var manager = new ShortcutManager(shortcuts: testShortcuts);
        tester.AddTearDown(() => manager.Dispose());
        Assert.NotNull(manager.Shortcuts);
        Assert.Equal(testShortcuts, manager.Shortcuts);
        var shortcuts = new Shortcuts(manager: manager, child: new SizedBox());
        tester.PumpWidget(shortcuts);
        Assert.NotNull(shortcuts.ShortcutsMap);
        Assert.Equal(testShortcuts, shortcuts.ShortcutsMap);
    }

    [Fact(DisplayName = "Shortcuts ShortcutManager handles shortcuts")]
    public void ShortcutManagerHandlesShortcuts()
    {
        using var tester = new FrameworkDartTester();
        var containerKey = new LabeledGlobalKey<State>(null);
        List<LogicalKeyboardKey> pressedKeys = [];
        var testManager = new TestShortcutManager(
            pressedKeys,
            shortcuts: new Dictionary<ShortcutActivator, Intent>
            {
                [new LogicalKeySet(LogicalKeyboardKey.Shift)] = new TestIntent(),
            });
        tester.AddTearDown(() => testManager.Dispose());
        bool invoked = false;
        tester.PumpWidget(new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(TestIntent)] = new TestAction(onInvoke: intent =>
                {
                    invoked = true;
                    return true;
                }),
            },
            child: new Shortcuts(
                manager: testManager,
                child: new Focus(
                    autofocus: true,
                    child: new SizedBox(key: containerKey, width: 100.0, height: 100.0)))));
        tester.Pump();
        tester.SendKeyDownEvent(LogicalKeyboardKey.ShiftLeft);
        Assert.True(invoked);
        Assert.Equal((LogicalKeyboardKey[])[LogicalKeyboardKey.ShiftLeft], pressedKeys);
    }

    [Fact(DisplayName = "Shortcuts Shortcuts.manager lets manager handle shortcuts")]
    public void ShortcutsManagerLetsManagerHandleShortcuts()
    {
        using var tester = new FrameworkDartTester();
        var containerKey = new LabeledGlobalKey<State>(null);
        List<LogicalKeyboardKey> pressedKeys = [];
        var testManager = new TestShortcutManager(
            pressedKeys,
            shortcuts: new Dictionary<ShortcutActivator, Intent>
            {
                [new LogicalKeySet(LogicalKeyboardKey.Shift)] = new TestIntent(),
            });
        tester.AddTearDown(() => testManager.Dispose());
        bool invoked = false;
        tester.PumpWidget(new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(TestIntent)] = new TestAction(onInvoke: intent =>
                {
                    invoked = true;
                    return true;
                }),
            },
            child: new Shortcuts(
                manager: testManager,
                child: new Focus(
                    autofocus: true,
                    child: new SizedBox(key: containerKey, width: 100.0, height: 100.0)))));
        tester.Pump();
        tester.SendKeyDownEvent(LogicalKeyboardKey.ShiftLeft);
        Assert.True(invoked);
        Assert.Equal((LogicalKeyboardKey[])[LogicalKeyboardKey.ShiftLeft], pressedKeys);
    }

    [Fact(DisplayName = "Shortcuts ShortcutManager ignores key presses with no primary focus")]
    public void ShortcutManagerIgnoresKeyPressesWithNoPrimaryFocus()
    {
        using var tester = new FrameworkDartTester();
        var containerKey = new LabeledGlobalKey<State>(null);
        List<LogicalKeyboardKey> pressedKeys = [];
        var testManager = new TestShortcutManager(
            pressedKeys,
            shortcuts: new Dictionary<ShortcutActivator, Intent>
            {
                [new LogicalKeySet(LogicalKeyboardKey.Shift)] = new TestIntent(),
            });
        tester.AddTearDown(() => testManager.Dispose());
        bool invoked = false;
        tester.PumpWidget(new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(TestIntent)] = new TestAction(onInvoke: intent =>
                {
                    invoked = true;
                    return true;
                }),
            },
            child: new Shortcuts(
                manager: testManager,
                child: new SizedBox(key: containerKey, width: 100.0, height: 100.0))));
        tester.Pump();
        Assert.Null(FocusManager.Instance.PrimaryFocus);
        tester.SendKeyDownEvent(LogicalKeyboardKey.ShiftLeft);
        Assert.False(invoked);
        Assert.Empty(pressedKeys);
    }

    [DebugOnlyFact(DisplayName = "Shortcuts X dispatches object creation in constructor")]
    public void XDispatchesObjectCreationInConstructor()
    {
        Assert.Equal(
            ["Created", "Disposed"],
            DartTestUtils.MemoryEvents<ShortcutManager>(() => new ShortcutManager().Dispose()));
    }

    [Fact(DisplayName = "Shortcuts Shortcuts passes to the next Shortcuts widget if it doesn't map the key")]
    public void ShortcutsPassesToTheNextShortcutsWidgetIfItDoesntMapTheKey()
    {
        using var tester = new FrameworkDartTester();
        var containerKey = new LabeledGlobalKey<State>(null);
        List<LogicalKeyboardKey> pressedKeys = [];
        var testManager = new TestShortcutManager(
            pressedKeys,
            shortcuts: new Dictionary<ShortcutActivator, Intent>
            {
                [new LogicalKeySet(LogicalKeyboardKey.Shift)] = new TestIntent(),
            });
        tester.AddTearDown(() => testManager.Dispose());
        bool invoked = false;
        tester.PumpWidget(new Shortcuts(
            manager: testManager,
            child: new Actions(
                actions: new Dictionary<Type, FlutterAction>
                {
                    [typeof(TestIntent)] = new TestAction(onInvoke: intent =>
                    {
                        invoked = true;
                        return invoked;
                    }),
                },
                child: new Shortcuts(
                    shortcuts: new Dictionary<ShortcutActivator, Intent>
                    {
                        [new LogicalKeySet(LogicalKeyboardKey.KeyA)] = Intent.DoNothing,
                    },
                    child: new Focus(
                        autofocus: true,
                        child: new SizedBox(key: containerKey, width: 100.0, height: 100.0))))));
        tester.Pump();
        tester.SendKeyDownEvent(LogicalKeyboardKey.ShiftLeft);
        Assert.True(invoked);
        Assert.Equal((LogicalKeyboardKey[])[LogicalKeyboardKey.ShiftLeft], pressedKeys);
    }

    [Fact(DisplayName = "Shortcuts Shortcuts can disable a shortcut with Intent.doNothing")]
    public void ShortcutsCanDisableAShortcutWithIntentDoNothing()
    {
        using var tester = new FrameworkDartTester();
        var containerKey = new LabeledGlobalKey<State>(null);
        List<LogicalKeyboardKey> pressedKeys = [];
        var testManager = new TestShortcutManager(
            pressedKeys,
            shortcuts: new Dictionary<ShortcutActivator, Intent>
            {
                [new LogicalKeySet(LogicalKeyboardKey.Shift)] = new TestIntent(),
            });
        tester.AddTearDown(() => testManager.Dispose());
        bool invoked = false;
        tester.PumpWidget(new TestWidgetsApp(home: new Shortcuts(
            manager: testManager,
            child: new Actions(
                actions: new Dictionary<Type, FlutterAction>
                {
                    [typeof(TestIntent)] = new TestAction(onInvoke: intent =>
                    {
                        invoked = true;
                        return invoked;
                    }),
                },
                child: new Shortcuts(
                    shortcuts: new Dictionary<ShortcutActivator, Intent>
                    {
                        [new LogicalKeySet(LogicalKeyboardKey.Shift)] = Intent.DoNothing,
                    },
                    child: new Focus(
                        autofocus: true,
                        child: new SizedBox(key: containerKey, width: 100.0, height: 100.0)))))));
        tester.Pump();
        tester.SendKeyDownEvent(LogicalKeyboardKey.ShiftLeft);
        Assert.False(invoked);
        Assert.Empty(pressedKeys);
    }

    [Fact(DisplayName = "Shortcuts Shortcuts that aren't bound to an action don't absorb keys meant for text fields")]
    public void ShortcutsThatArentBoundToAnActionDontAbsorbKeysMeantForTextFields()
    {
        using var tester = new FrameworkDartTester();
        var textFieldKey = new LabeledGlobalKey<State>(null);
        List<LogicalKeyboardKey> pressedKeys = [];
        var testManager = new TestShortcutManager(
            pressedKeys,
            shortcuts: new Dictionary<ShortcutActivator, Intent>
            {
                [new LogicalKeySet(LogicalKeyboardKey.KeyA)] = new TestIntent(),
            });
        tester.AddTearDown(() => testManager.Dispose());
        tester.PumpWidget(new TestWidgetsApp(home: new Shortcuts(
            manager: testManager,
            child: new TestTextField(key: textFieldKey, autofocus: true))));
        tester.Pump();
        bool handled = tester.SendKeyEvent(LogicalKeyboardKey.KeyA);
        Assert.False(handled);
        Assert.Equal((LogicalKeyboardKey[])[LogicalKeyboardKey.KeyA], pressedKeys);
    }

    [Fact(DisplayName = "Shortcuts Shortcuts that are bound to an action do override text fields")]
    public void ShortcutsThatAreBoundToAnActionDoOverrideTextFields()
    {
        using var tester = new FrameworkDartTester();
        var textFieldKey = new LabeledGlobalKey<State>(null);
        List<LogicalKeyboardKey> pressedKeys = [];
        var testManager = new TestShortcutManager(
            pressedKeys,
            shortcuts: new Dictionary<ShortcutActivator, Intent>
            {
                [new LogicalKeySet(LogicalKeyboardKey.KeyA)] = new TestIntent(),
            });
        tester.AddTearDown(() => testManager.Dispose());
        bool invoked = false;
        tester.PumpWidget(new TestWidgetsApp(home: new Shortcuts(
            manager: testManager,
            child: new Actions(
                actions: new Dictionary<Type, FlutterAction>
                {
                    [typeof(TestIntent)] = new TestAction(onInvoke: intent =>
                    {
                        invoked = true;
                        return invoked;
                    }),
                },
                child: new TestTextField(key: textFieldKey, autofocus: true)))));
        tester.Pump();
        bool result = tester.SendKeyEvent(LogicalKeyboardKey.KeyA);
        Assert.True(result);
        Assert.Equal((LogicalKeyboardKey[])[LogicalKeyboardKey.KeyA], pressedKeys);
        Assert.True(invoked);
    }

    [Fact(DisplayName = "Shortcuts Shortcuts can override intents that apply to text fields")]
    public void ShortcutsCanOverrideIntentsThatApplyToTextFields()
    {
        using var tester = new FrameworkDartTester();
        var textFieldKey = new LabeledGlobalKey<State>(null);
        List<LogicalKeyboardKey> pressedKeys = [];
        var testManager = new TestShortcutManager(
            pressedKeys,
            shortcuts: new Dictionary<ShortcutActivator, Intent>
            {
                [new LogicalKeySet(LogicalKeyboardKey.KeyA)] = new TestIntent(),
            });
        tester.AddTearDown(() => testManager.Dispose());
        bool invoked = false;
        tester.PumpWidget(new TestWidgetsApp(home: new Shortcuts(
            manager: testManager,
            child: new Actions(
                actions: new Dictionary<Type, FlutterAction>
                {
                    [typeof(TestIntent)] = new TestAction(onInvoke: intent =>
                    {
                        invoked = true;
                        return invoked;
                    }),
                },
                child: new Actions(
                    actions: new Dictionary<Type, FlutterAction>
                    {
                        [typeof(TestIntent)] = new DoNothingAction(consumesKey: false),
                    },
                    child: new TestTextField(key: textFieldKey, autofocus: true))))));
        tester.Pump();
        bool result = tester.SendKeyEvent(LogicalKeyboardKey.KeyA);
        Assert.False(result);
        Assert.False(invoked);
    }

    [Fact(DisplayName =
        "Shortcuts Shortcuts can override intents that apply to text fields with DoNothingAndStopPropagationIntent")]
    public void ShortcutsCanOverrideIntentsThatApplyToTextFieldsWithDoNothingAndStopPropagationI()
    {
        using var tester = new FrameworkDartTester();
        var textFieldKey = new LabeledGlobalKey<State>(null);
        List<LogicalKeyboardKey> pressedKeys = [];
        var testManager = new TestShortcutManager(
            pressedKeys,
            shortcuts: new Dictionary<ShortcutActivator, Intent>
            {
                [new LogicalKeySet(LogicalKeyboardKey.KeyA)] = new TestIntent(),
            });
        tester.AddTearDown(() => testManager.Dispose());
        bool invoked = false;
        tester.PumpWidget(new TestWidgetsApp(home: new Shortcuts(
            manager: testManager,
            child: new Actions(
                actions: new Dictionary<Type, FlutterAction>
                {
                    [typeof(TestIntent)] = new TestAction(onInvoke: intent =>
                    {
                        invoked = true;
                        return invoked;
                    }),
                },
                child: new Shortcuts(
                    shortcuts: new Dictionary<ShortcutActivator, Intent>
                    {
                        [new LogicalKeySet(LogicalKeyboardKey.KeyA)] = new DoNothingAndStopPropagationIntent(),
                    },
                    child: new TestTextField(key: textFieldKey, autofocus: true))))));
        tester.Pump();
        bool result = tester.SendKeyEvent(LogicalKeyboardKey.KeyA);
        Assert.False(result);
        Assert.False(invoked);
    }

    [DebugOnlyFact(DisplayName = "Shortcuts Shortcuts diagnostics work.")]
    public void ShortcutsDiagnosticsWork()
    {
        var builder = new DiagnosticPropertiesBuilder();

        new Shortcuts(
            shortcuts: new Dictionary<ShortcutActivator, Intent>
            {
                [new LogicalKeySet(LogicalKeyboardKey.Shift, LogicalKeyboardKey.KeyA)] = new ActivateIntent(),
                [new LogicalKeySet(LogicalKeyboardKey.Shift, LogicalKeyboardKey.ArrowRight)] =
                    new DirectionalFocusIntent(
                    TraversalDirection.Right),
            },
            child: new SizedBox()).DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(node => !node.IsFiltered(DiagnosticLevel.Info)).Select(
            node => node.ToString()!).ToList();

        Assert.Equal(1, description.Count);
        Assert.Equal(
            "shortcuts: {{Shift + Key A}: ActivateIntent#00000, {Shift + Arrow Right}: "
                + "DirectionalFocusIntent#00000(direction: right)}",
            FrameworkDartTester.IgnoringHashCodes(description[0]));
    }

    [DebugOnlyFact(DisplayName = "Shortcuts Shortcuts diagnostics work when debugLabel specified.")]
    public void ShortcutsDiagnosticsWorkWhenDebugLabelSpecified()
    {
        var builder = new DiagnosticPropertiesBuilder();

        new Shortcuts(
            debugLabel: "<Debug Label>",
            shortcuts: new Dictionary<ShortcutActivator, Intent>
            {
                [new LogicalKeySet(LogicalKeyboardKey.KeyA, LogicalKeyboardKey.KeyB)] = new ActivateIntent(),
            },
            child: new SizedBox()).DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(node => !node.IsFiltered(DiagnosticLevel.Info)).Select(
            node => node.ToString()!).ToList();

        Assert.Equal(1, description.Count);
        Assert.Equal("shortcuts: <Debug Label>", description[0]);
    }

    [DebugOnlyFact(DisplayName = "Shortcuts Shortcuts diagnostics work when manager not specified.")]
    public void ShortcutsDiagnosticsWorkWhenManagerNotSpecified()
    {
        var builder = new DiagnosticPropertiesBuilder();

        new Shortcuts(
            shortcuts: new Dictionary<ShortcutActivator, Intent>
            {
                [new LogicalKeySet(LogicalKeyboardKey.KeyA, LogicalKeyboardKey.KeyB)] = new ActivateIntent(),
            },
            child: new SizedBox()).DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(node => !node.IsFiltered(DiagnosticLevel.Info)).Select(
            node => node.ToString()!).ToList();

        Assert.Equal(1, description.Count);
        Assert.Equal(
            "shortcuts: {{Key A + Key B}: ActivateIntent#00000}",
            FrameworkDartTester.IgnoringHashCodes(description[0]));
    }

    [DebugOnlyFact(DisplayName = "Shortcuts Shortcuts diagnostics work when manager specified.")]
    public void ShortcutsDiagnosticsWorkWhenManagerSpecified()
    {
        var builder = new DiagnosticPropertiesBuilder();
        List<LogicalKeyboardKey> pressedKeys = [];
        var testManager = new TestShortcutManager(
            pressedKeys,
            shortcuts: new Dictionary<ShortcutActivator, Intent>
            {
                [new LogicalKeySet(LogicalKeyboardKey.KeyA, LogicalKeyboardKey.KeyB)] = new ActivateIntent(),
            });

        new Shortcuts(manager: testManager, child: new SizedBox()).DebugFillProperties(
            builder);

        List<string> description = builder.Properties.Where(node => !node.IsFiltered(DiagnosticLevel.Info)).Select(
            node => node.ToString()!).ToList();

        Assert.Equal(2, description.Count);
        Assert.Equal(
            "manager: TestShortcutManager#00000(shortcuts: {LogicalKeySet#00000(keys: Key A + Key B): "
                + "ActivateIntent#00000})",
            FrameworkDartTester.IgnoringHashCodes(description[0]));
        Assert.Equal(
            "shortcuts: {{Key A + Key B}: ActivateIntent#00000}",
            FrameworkDartTester.IgnoringHashCodes(description[1]));
    }

    [Fact(DisplayName = "Shortcuts Shortcuts pass debug label to focus node.")]
    public void ShortcutsPassDebugLabelToFocusNode()
    {
        using var tester = new FrameworkDartTester();
        const string debugLabel = "<My Shortcuts Debug Label>";
        tester.PumpWidget(new Shortcuts(
            debugLabel: debugLabel,
            shortcuts: new Dictionary<ShortcutActivator, Intent>(),
            child: new SizedBox()));

        FocusNode focusNode = Focus.Of(tester.Element(Find.ByType<SizedBox>()));
        Assert.Equal("Shortcuts: <My Shortcuts Debug Label>", focusNode.DebugLabel);
    }

    [DebugOnlyFact(DisplayName = "Shortcuts Shortcuts support multiple intents")]
    public void ShortcutsSupportMultipleIntents()
    {
        using var tester = new FrameworkDartTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        bool? value = true;
        Widget BuildApp()
        {
            return new TestWidgetsApp(
                shortcuts: new Dictionary<ShortcutActivator, Intent>
                {
                    [new LogicalKeySet(LogicalKeyboardKey.Space)] = new PrioritizedIntents(
                        orderedIntents:
                        [
                            new ActivateIntent(),
                            new ScrollIntent(direction: AxisDirection.Down, type: ScrollIncrementType.Page),
                        ]),
                    [new LogicalKeySet(LogicalKeyboardKey.Tab)] = new NextFocusIntent(),
                    [new LogicalKeySet(LogicalKeyboardKey.PageUp)] = new ScrollIntent(
                        direction: AxisDirection.Up,
                        type: ScrollIncrementType.Page),
                },
                home: new Center(child: new ListView(
                    primary: true,
                    children:
                    [
                        new StatefulBuilder(builder: (context, setState) =>
                        {
                            // A focusable widget that handles ActivateIntent.
                            return new Actions(
                                actions: new Dictionary<Type, FlutterAction>
                                {
                                    [typeof(ActivateIntent)] = new CallbackAction<ActivateIntent>(onInvoke: intent =>
                                    {
                                        setState(() => value = !(value ?? false));
                                        return null;
                                    }),
                                },
                                child: new Focus(child: new Container(
                                    color: value.Value ? _kOrangeColor : _kBlueColor,
                                    width: 48.0,
                                    height: 48.0)));
                        }),
                        new Container(color: _kBlueColor, height: 1000.0),
                    ])));
        }

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        Assert.Equal(
            "FocusScopeNode#00000(ModalScopeState Focus Scope [PRIMARY FOCUS])",
            FrameworkDartTester.IgnoringHashCodes(FocusManager.Instance.PrimaryFocus!.ToStringShort()));
        ScrollController controller = PrimaryScrollController.Of(tester.Element(Find.ByType<ListView>()));
        Assert.Equal(0.0, controller.Position.Pixels);
        Assert.True(value);

        tester.SendKeyEvent(LogicalKeyboardKey.Space);
        tester.PumpAndSettle();
        // ScrollView scrolls
        Assert.Equal(448.0, controller.Position.Pixels);
        Assert.True(value);

        tester.SendKeyEvent(LogicalKeyboardKey.PageUp);
        tester.PumpAndSettle();
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.PumpAndSettle();
        // Focus is now on the focusable widget.
        Assert.Equal(
            "FocusNode#00000([PRIMARY FOCUS])",
            FrameworkDartTester.IgnoringHashCodes(FocusManager.Instance.PrimaryFocus!.ToStringShort()));
        Assert.True(value);
        Assert.Equal(0.0, controller.Position.Pixels);

        tester.SendKeyEvent(LogicalKeyboardKey.Space);
        tester.PumpAndSettle();
        // Focusable widget is toggled, scroll view does not scroll.
        Assert.False(value);
        Assert.Equal(0.0, controller.Position.Pixels);

        tester.SendKeyEvent(LogicalKeyboardKey.Space);
        tester.PumpAndSettle();
        Assert.True(value);
        Assert.Equal(0.0, controller.Position.Pixels);
    }

    [Fact(DisplayName = "Shortcuts Shortcuts support activators that returns null in triggers")]
    public void ShortcutsSupportActivatorsThatReturnsNullInTriggers()
    {
        using var tester = new FrameworkDartTester();
        int invoked = 0;
        tester.PumpWidget(ActivatorTester(
            new DumbLogicalActivator(LogicalKeyboardKey.KeyC),
            intent => invoked += 1,
            new SingleActivator(LogicalKeyboardKey.KeyC, control: true),
            intent => invoked += 10));
        tester.Pump();

        // Press KeyC: Accepted by DumbLogicalActivator
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyC);
        Assert.Equal(1, invoked);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyC);
        Assert.Equal(1, invoked);
        invoked = 0;

        // Press ControlLeft + KeyC: Accepted by SingleActivator
        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlLeft);
        Assert.Equal(0, invoked);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyC);
        Assert.Equal(10, invoked);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyC);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlLeft);
        Assert.Equal(10, invoked);
        invoked = 0;

        // Press ControlLeft + ShiftLeft + KeyC: Accepted by DumbLogicalActivator
        tester.SendKeyDownEvent(LogicalKeyboardKey.ShiftLeft);
        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlLeft);
        Assert.Equal(0, invoked);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyC);
        Assert.Equal(1, invoked);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyC);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlLeft);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ShiftLeft);
        Assert.Equal(1, invoked);
        invoked = 0;
    }

    [Fact(DisplayName = "Shortcuts Shortcuts does not insert a semantics node when includeSemantics is false")]
    public void ShortcutsDoesNotInsertASemanticsNodeWhenIncludeSemanticsIsFalse()
    {
        using var tester = new FrameworkDartTester();
        var semanticsTester = new SemanticsTester(tester);
        tester.AddTearDown(() => semanticsTester.Dispose());

        // By default, includeSemantics is true.
        tester.PumpWidget(new Shortcuts(
            shortcuts: new Dictionary<ShortcutActivator, Intent>(),
            child: new SizedBox()));

        semanticsTester.ExpectHasSemantics(
            TestSemantics.Root(children: [new TestSemantics(id: 1)]),
            ignoreRect: true,
            ignoreTransform: true);

        tester.PumpWidget(new Shortcuts(
            includeSemantics: false,
            shortcuts: new Dictionary<ShortcutActivator, Intent>(),
            child: new SizedBox()));

        semanticsTester.ExpectHasSemantics(TestSemantics.Root(), ignoreRect: true, ignoreTransform: true);

        semanticsTester.Dispose();
    }

    [Fact(DisplayName = "CharacterActivator is triggered on events with correct character")]
    public void IsTriggeredOnEventsWithCorrectCharacter()
    {
        using var tester = new FrameworkDartTester();
        int invoked = 0;
        tester.PumpWidget(ActivatorTester(new CharacterActivator("?"), intent => invoked += 1));
        tester.Pump();

        // Press Shift + /
        tester.SendKeyDownEvent(LogicalKeyboardKey.ShiftLeft);
        tester.SendKeyDownEvent(LogicalKeyboardKey.Slash, character: "?");
        Assert.Equal(1, invoked);
        tester.SendKeyUpEvent(LogicalKeyboardKey.Slash);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ShiftLeft);
        Assert.Equal(1, invoked);
        invoked = 0;
    }

    [Fact(DisplayName = "CharacterActivator handles repeated events")]
    public void CharacterActivatorHandlesRepeatedEvents()
    {
        using var tester = new FrameworkDartTester();
        int invoked = 0;
        tester.PumpWidget(ActivatorTester(new CharacterActivator("?"), intent => invoked += 1));
        tester.Pump();

        // Press KeyC: Accepted by DumbLogicalActivator
        tester.SendKeyDownEvent(LogicalKeyboardKey.ShiftLeft);
        tester.SendKeyDownEvent(LogicalKeyboardKey.Slash, character: "?");
        Assert.Equal(1, invoked);
        tester.SendKeyRepeatEvent(LogicalKeyboardKey.Slash, character: "?");
        Assert.Equal(2, invoked);
        tester.SendKeyUpEvent(LogicalKeyboardKey.Slash);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ShiftLeft);
        Assert.Equal(2, invoked);
        invoked = 0;
    }

    [Fact(DisplayName = "CharacterActivator rejects repeated events if requested")]
    public void CharacterActivatorRejectsRepeatedEventsIfRequested()
    {
        using var tester = new FrameworkDartTester();
        int invoked = 0;
        tester.PumpWidget(ActivatorTester(new CharacterActivator("?", includeRepeats: false), intent => invoked += 1));
        tester.Pump();

        // Press Shift + /
        tester.SendKeyDownEvent(LogicalKeyboardKey.ShiftLeft);
        tester.SendKeyDownEvent(LogicalKeyboardKey.Slash, character: "?");
        Assert.Equal(1, invoked);
        tester.SendKeyRepeatEvent(LogicalKeyboardKey.Slash, character: "?");
        Assert.Equal(1, invoked);
        tester.SendKeyUpEvent(LogicalKeyboardKey.Slash);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ShiftLeft);
        Assert.Equal(1, invoked);
        invoked = 0;
    }

    [Fact(DisplayName = "CharacterActivator handles Alt, Ctrl and Meta")]
    public void HandlesAltCtrlAndMeta()
    {
        using var tester = new FrameworkDartTester();
        int invoked = 0;
        tester.PumpWidget(ActivatorTester(
            new CharacterActivator("?", alt: true, meta: true, control: true),
            intent => invoked += 1));
        tester.Pump();

        // Press Shift + /
        tester.SendKeyDownEvent(LogicalKeyboardKey.ShiftLeft);
        tester.SendKeyDownEvent(LogicalKeyboardKey.Slash, character: "?");
        tester.SendKeyUpEvent(LogicalKeyboardKey.Slash);
        Assert.Equal(0, invoked);

        // Press Left Alt + Ctrl + Meta + Shift + /
        tester.SendKeyDownEvent(LogicalKeyboardKey.AltLeft);
        tester.SendKeyDownEvent(LogicalKeyboardKey.MetaLeft);
        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlLeft);
        Assert.Equal(0, invoked);
        tester.SendKeyDownEvent(LogicalKeyboardKey.Slash, character: "?");
        Assert.Equal(1, invoked);
        tester.SendKeyUpEvent(LogicalKeyboardKey.Slash);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ShiftLeft);
        tester.SendKeyUpEvent(LogicalKeyboardKey.MetaLeft);
        tester.SendKeyUpEvent(LogicalKeyboardKey.AltLeft);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlLeft);
        Assert.Equal(1, invoked);
        invoked = 0;

        // Press Right Alt + Ctrl + Meta + Shift + /
        tester.SendKeyDownEvent(LogicalKeyboardKey.ShiftRight);
        tester.SendKeyDownEvent(LogicalKeyboardKey.AltRight);
        tester.SendKeyDownEvent(LogicalKeyboardKey.MetaRight);
        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlRight);
        Assert.Equal(0, invoked);
        tester.SendKeyDownEvent(LogicalKeyboardKey.Slash, character: "?");
        Assert.Equal(1, invoked);
        tester.SendKeyUpEvent(LogicalKeyboardKey.Slash);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ShiftRight);
        tester.SendKeyUpEvent(LogicalKeyboardKey.MetaRight);
        tester.SendKeyUpEvent(LogicalKeyboardKey.AltRight);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlRight);
        Assert.Equal(1, invoked);
        invoked = 0;
    }

    [Fact(DisplayName = "CharacterActivator isActivatedBy works as expected")]
    public void CharacterActivatorIsActivatedByWorksAsExpected()
    {
        using var tester = new FrameworkDartTester();
        // Collect some key events to use for testing.
        List<KeyEvent> events = [];
        tester.PumpWidget(new Focus(
            autofocus: true,
            onKeyEvent: (node, @event) =>
            {
                events.Add(@event);
                return KeyEventResult.Ignored;
            },
            child: new SizedBox()));

        var characterActivator = new CharacterActivator("a");

        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyA);
        Assert.True(ShortcutActivator.IsActivatedBy(characterActivator, events[^1]));
        tester.SendKeyRepeatEvent(LogicalKeyboardKey.KeyA);
        Assert.True(ShortcutActivator.IsActivatedBy(characterActivator, events[^1]));
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyA);
        Assert.False(ShortcutActivator.IsActivatedBy(characterActivator, events[^1]));

        var noRepeatCharacterActivator = new CharacterActivator("a", includeRepeats: false);

        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyA);
        Assert.True(ShortcutActivator.IsActivatedBy(noRepeatCharacterActivator, events[^1]));
        tester.SendKeyRepeatEvent(LogicalKeyboardKey.KeyA);
        Assert.False(ShortcutActivator.IsActivatedBy(noRepeatCharacterActivator, events[^1]));
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyA);
        Assert.False(ShortcutActivator.IsActivatedBy(noRepeatCharacterActivator, events[^1]));
    }

    [DebugOnlyFact(DisplayName = "CharacterActivator diagnostics. single key")]
    public void CharacterActivatorDiagnosticsSingleKey()
    {
        var builder = new DiagnosticPropertiesBuilder();

        new CharacterActivator("A").DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(node => !node.IsFiltered(DiagnosticLevel.Info)).Select(
            node => node.ToString()!).ToList();

        Assert.Equal(1, description.Count);
        Assert.Equal("character: 'A'", description[0]);
    }

    [DebugOnlyFact(DisplayName = "CharacterActivator diagnostics. no repeats")]
    public void CharacterActivatorDiagnosticsNoRepeats()
    {
        var builder = new DiagnosticPropertiesBuilder();

        new CharacterActivator("A", includeRepeats: false).DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(node => !node.IsFiltered(DiagnosticLevel.Info)).Select(
            node => node.ToString()!).ToList();

        Assert.Equal(2, description.Count);
        Assert.Equal("character: 'A'", description[0]);
        Assert.Equal("excluding repeats", description[1]);
    }

    [DebugOnlyFact(DisplayName = "CharacterActivator diagnostics. combination")]
    public void CharacterActivatorDiagnosticsCombination()
    {
        var builder = new DiagnosticPropertiesBuilder();

        new CharacterActivator("A", control: true, meta: true).DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(node => !node.IsFiltered(DiagnosticLevel.Info)).Select(
            node => node.ToString()!).ToList();

        Assert.Equal(1, description.Count);
        Assert.Equal("character: Control + Meta + 'A'", description[0]);
    }

    [Fact(DisplayName = "CallbackShortcuts trigger on key events")]
    public void TriggerOnKeyEvents()
    {
        using var tester = new FrameworkDartTester();
        int invokedA = 0;
        int invokedB = 0;
        tester.PumpWidget(new CallbackShortcuts(
            bindings: new Dictionary<ShortcutActivator, Action>
            {
                [new SingleActivator(LogicalKeyboardKey.KeyA)] = () => invokedA += 1,
                [new SingleActivator(LogicalKeyboardKey.KeyB)] = () => invokedB += 1,
            },
            child: new Focus(autofocus: true, child: new Placeholder())));
        tester.Pump();

        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyA);
        tester.Pump();
        Assert.Equal(1, invokedA);
        Assert.Equal(0, invokedB);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyA);
        Assert.Equal(1, invokedA);
        Assert.Equal(0, invokedB);
        invokedA = 0;
        invokedB = 0;
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyB);
        Assert.Equal(0, invokedA);
        Assert.Equal(1, invokedB);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyB);
        Assert.Equal(0, invokedA);
        Assert.Equal(1, invokedB);
    }

    [Fact(DisplayName = "CallbackShortcuts nested CallbackShortcuts stop propagation")]
    public void NestedCallbackShortcutsStopPropagation()
    {
        using var tester = new FrameworkDartTester();
        int invokedOuter = 0;
        int invokedInner = 0;
        tester.PumpWidget(new CallbackShortcuts(
            bindings: new Dictionary<ShortcutActivator, Action>
            {
                [new SingleActivator(LogicalKeyboardKey.KeyA)] = () => invokedOuter += 1,
            },
            child: new CallbackShortcuts(
                bindings: new Dictionary<ShortcutActivator, Action>
                {
                    [new SingleActivator(LogicalKeyboardKey.KeyA)] = () => invokedInner += 1,
                },
                child: new Focus(autofocus: true, child: new Placeholder()))));
        tester.Pump();

        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyA);
        Assert.Equal(0, invokedOuter);
        Assert.Equal(1, invokedInner);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyA);
        Assert.Equal(0, invokedOuter);
        Assert.Equal(1, invokedInner);
    }

    [Fact(DisplayName = "CallbackShortcuts non-overlapping nested CallbackShortcuts fire appropriately")]
    public void NonOverlappingNestedCallbackShortcutsFireAppropriately()
    {
        using var tester = new FrameworkDartTester();
        int invokedOuter = 0;
        int invokedInner = 0;
        tester.PumpWidget(new CallbackShortcuts(
            bindings: new Dictionary<ShortcutActivator, Action>
            {
                [new CharacterActivator("b")] = () => invokedOuter += 1,
            },
            child: new CallbackShortcuts(
                bindings: new Dictionary<ShortcutActivator, Action>
                {
                    [new CharacterActivator("a")] = () => invokedInner += 1,
                },
                child: new Focus(autofocus: true, child: new Placeholder()))));
        tester.Pump();

        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyA);
        Assert.Equal(0, invokedOuter);
        Assert.Equal(1, invokedInner);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyB);
        Assert.Equal(1, invokedOuter);
        Assert.Equal(1, invokedInner);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyA);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyB);
        Assert.Equal(1, invokedOuter);
        Assert.Equal(1, invokedInner);
    }

    [Fact(DisplayName = "CallbackShortcuts Works correctly with Shortcuts too")]
    public void WorksCorrectlyWithShortcutsToo()
    {
        using var tester = new FrameworkDartTester();
        int invokedCallbackA = 0;
        int invokedCallbackB = 0;
        int invokedActionA = 0;
        int invokedActionB = 0;

        void Clear()
        {
            invokedCallbackA = 0;
            invokedCallbackB = 0;
            invokedActionA = 0;
            invokedActionB = 0;
        }

        tester.PumpWidget(new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(TestIntent)] = new TestAction(onInvoke: intent =>
                {
                    invokedActionA += 1;
                    return true;
                }),
                [typeof(TestIntent2)] = new TestAction(onInvoke: intent =>
                {
                    invokedActionB += 1;
                    return true;
                }),
            },
            child: new CallbackShortcuts(
                bindings: new Dictionary<ShortcutActivator, Action>
                {
                    [new CharacterActivator("b")] = () => invokedCallbackB += 1,
                },
                child: new Shortcuts(
                    shortcuts: new Dictionary<ShortcutActivator, Intent>
                    {
                        [new LogicalKeySet(LogicalKeyboardKey.KeyA)] = new TestIntent(),
                        [new LogicalKeySet(LogicalKeyboardKey.KeyB)] = new TestIntent2(),
                    },
                    child: new CallbackShortcuts(
                        bindings: new Dictionary<ShortcutActivator, Action>
                        {
                            [new CharacterActivator("a")] = () => invokedCallbackA += 1,
                        },
                        child: new Focus(autofocus: true, child: new Placeholder()))))));
        tester.Pump();

        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyA);
        Assert.Equal(1, invokedCallbackA);
        Assert.Equal(0, invokedCallbackB);
        Assert.Equal(0, invokedActionA);
        Assert.Equal(0, invokedActionB);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyA);
        Clear();
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyB);
        Assert.Equal(0, invokedCallbackA);
        Assert.Equal(0, invokedCallbackB);
        Assert.Equal(0, invokedActionA);
        Assert.Equal(1, invokedActionB);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyB);
    }

    [Fact(DisplayName = "ShortcutRegistrar trigger ShortcutRegistrar on key events")]
    public void TriggerShortcutRegistrarOnKeyEvents()
    {
        using var tester = new FrameworkDartTester();
        int invokedA = 0;
        int invokedB = 0;
        tester.PumpWidget(new ShortcutRegistrar(child: new TestCallbackRegistration(
            shortcuts: new Dictionary<ShortcutActivator, Intent>
            {
                [new SingleActivator(LogicalKeyboardKey.KeyA)] = new VoidCallbackIntent(() => invokedA += 1),
                [new SingleActivator(LogicalKeyboardKey.KeyB)] = new VoidCallbackIntent(() => invokedB += 1),
            },
            child: new Actions(
                actions: new Dictionary<Type, FlutterAction>
                {
                    [typeof(VoidCallbackIntent)] = new VoidCallbackAction(),
                },
                child: new Focus(autofocus: true, child: new Placeholder())))));
        tester.Pump();

        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyA);
        tester.Pump();
        Assert.Equal(1, invokedA);
        Assert.Equal(0, invokedB);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyA);
        Assert.Equal(1, invokedA);
        Assert.Equal(0, invokedB);
        invokedA = 0;
        invokedB = 0;
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyB);
        Assert.Equal(0, invokedA);
        Assert.Equal(1, invokedB);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyB);
        Assert.Equal(0, invokedA);
        Assert.Equal(1, invokedB);
    }

    [Fact(DisplayName = "ShortcutRegistrar WidgetsApp has a ShortcutRegistrar listening")]
    public void WidgetsAppHasAShortcutRegistrarListening()
    {
        using var tester = new FrameworkDartTester();
        int invokedA = 0;
        int invokedB = 0;
        tester.PumpWidget(new TestWidgetsApp(home: new TestCallbackRegistration(
            shortcuts: new Dictionary<ShortcutActivator, Intent>
            {
                [new SingleActivator(LogicalKeyboardKey.KeyA)] = new VoidCallbackIntent(() => invokedA += 1),
                [new SingleActivator(LogicalKeyboardKey.KeyB)] = new VoidCallbackIntent(() => invokedB += 1),
            },
            child: new Actions(
                actions: new Dictionary<Type, FlutterAction>
                {
                    [typeof(VoidCallbackIntent)] = new VoidCallbackAction(),
                },
                child: new Focus(autofocus: true, child: new Placeholder())))));
        tester.Pump();

        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyA);
        tester.Pump();
        Assert.Equal(1, invokedA);
        Assert.Equal(0, invokedB);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyA);
        Assert.Equal(1, invokedA);
        Assert.Equal(0, invokedB);
        invokedA = 0;
        invokedB = 0;
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyB);
        Assert.Equal(0, invokedA);
        Assert.Equal(1, invokedB);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyB);
        Assert.Equal(0, invokedA);
        Assert.Equal(1, invokedB);
    }

    [Fact(DisplayName = "ShortcutRegistrar doesn't override text field shortcuts")]
    public void DoesntOverrideTextFieldShortcuts()
    {
        using var tester = new FrameworkDartTester();
        var controller = new TextEditingController();
        tester.AddTearDown(() => controller.Dispose());
        tester.PumpWidget(new TestWidgetsApp(home: new ShortcutRegistrar(child: new TestCallbackRegistration(
            shortcuts: new Dictionary<ShortcutActivator, Intent>
            {
                [new SingleActivator(LogicalKeyboardKey.KeyA, control: true)] = new SelectAllTextIntent(
                    SelectionChangedCause.Keyboard),
            },
            child: new TestTextField(autofocus: true, controller: controller)))));
        controller.Text = "Testing";
        tester.Pump();

        // Send a "Ctrl-A", which should be bound to select all by default.
        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlLeft);
        tester.SendKeyEvent(LogicalKeyboardKey.KeyA);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlLeft);
        tester.Pump();

        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(7, controller.Selection.ExtentOffset);
    }

    [Fact(DisplayName = "ShortcutRegistrar nested ShortcutRegistrars stop propagation")]
    public void NestedShortcutRegistrarsStopPropagation()
    {
        using var tester = new FrameworkDartTester();
        int invokedOuter = 0;
        int invokedInner = 0;
        tester.PumpWidget(new ShortcutRegistrar(child: new TestCallbackRegistration(
            shortcuts: new Dictionary<ShortcutActivator, Intent>
            {
                [new SingleActivator(LogicalKeyboardKey.KeyA)] = new VoidCallbackIntent(() => invokedOuter += 1),
            },
            child: new ShortcutRegistrar(child: new TestCallbackRegistration(
                shortcuts: new Dictionary<ShortcutActivator, Intent>
                {
                    [new SingleActivator(LogicalKeyboardKey.KeyA)] = new VoidCallbackIntent(() => invokedInner += 1),
                },
                child: new Actions(
                    actions: new Dictionary<Type, FlutterAction>
                    {
                        [typeof(VoidCallbackIntent)] = new VoidCallbackAction(),
                    },
                    child: new Focus(autofocus: true, child: new Placeholder())))))));
        tester.Pump();

        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyA);
        Assert.Equal(0, invokedOuter);
        Assert.Equal(1, invokedInner);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyA);
        Assert.Equal(0, invokedOuter);
        Assert.Equal(1, invokedInner);
    }

    [Fact(DisplayName = "ShortcutRegistrar non-overlapping nested ShortcutRegistrars fire appropriately")]
    public void NonOverlappingNestedShortcutRegistrarsFireAppropriately()
    {
        using var tester = new FrameworkDartTester();
        int invokedOuter = 0;
        int invokedInner = 0;
        tester.PumpWidget(new ShortcutRegistrar(child: new TestCallbackRegistration(
            shortcuts: new Dictionary<ShortcutActivator, Intent>
            {
                [new CharacterActivator("b")] = new VoidCallbackIntent(() => invokedOuter += 1),
            },
            child: new ShortcutRegistrar(child: new TestCallbackRegistration(
                shortcuts: new Dictionary<ShortcutActivator, Intent>
                {
                    [new CharacterActivator("a")] = new VoidCallbackIntent(() => invokedInner += 1),
                },
                child: new Actions(
                    actions: new Dictionary<Type, FlutterAction>
                    {
                        [typeof(VoidCallbackIntent)] = new VoidCallbackAction(),
                    },
                    child: new Focus(autofocus: true, child: new Placeholder())))))));
        tester.Pump();

        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyA);
        Assert.Equal(0, invokedOuter);
        Assert.Equal(1, invokedInner);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyB);
        Assert.Equal(1, invokedOuter);
        Assert.Equal(1, invokedInner);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyA);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyB);
        Assert.Equal(1, invokedOuter);
        Assert.Equal(1, invokedInner);
    }

    [Fact(DisplayName = "ShortcutRegistrar Works correctly with Shortcuts too")]
    public void ShortcutRegistrarWorksCorrectlyWithShortcutsToo()
    {
        using var tester = new FrameworkDartTester();
        int invokedCallbackA = 0;
        int invokedCallbackB = 0;
        int invokedActionA = 0;
        int invokedActionB = 0;

        void Clear()
        {
            invokedCallbackA = 0;
            invokedCallbackB = 0;
            invokedActionA = 0;
            invokedActionB = 0;
        }

        tester.PumpWidget(new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(TestIntent)] = new TestAction(onInvoke: intent =>
                {
                    invokedActionA += 1;
                    return true;
                }),
                [typeof(TestIntent2)] = new TestAction(onInvoke: intent =>
                {
                    invokedActionB += 1;
                    return true;
                }),
                [typeof(VoidCallbackIntent)] = new VoidCallbackAction(),
            },
            child: new ShortcutRegistrar(child: new TestCallbackRegistration(
                shortcuts: new Dictionary<ShortcutActivator, Intent>
                {
                    [new CharacterActivator("b")] = new VoidCallbackIntent(() => invokedCallbackB += 1),
                },
                child: new Shortcuts(
                    shortcuts: new Dictionary<ShortcutActivator, Intent>
                    {
                        [new SingleActivator(LogicalKeyboardKey.KeyA)] = new TestIntent(),
                        [new SingleActivator(LogicalKeyboardKey.KeyB)] = new TestIntent2(),
                    },
                    child: new ShortcutRegistrar(child: new TestCallbackRegistration(
                        shortcuts: new Dictionary<ShortcutActivator, Intent>
                        {
                            [new CharacterActivator("a")] = new VoidCallbackIntent(() => invokedCallbackA += 1),
                        },
                        child: new Focus(autofocus: true, child: new Placeholder()))))))));
        tester.Pump();

        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyA);
        Assert.Equal(1, invokedCallbackA);
        Assert.Equal(0, invokedCallbackB);
        Assert.Equal(0, invokedActionA);
        Assert.Equal(0, invokedActionB);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyA);
        Clear();
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyB);
        Assert.Equal(0, invokedCallbackA);
        Assert.Equal(0, invokedCallbackB);
        Assert.Equal(0, invokedActionA);
        Assert.Equal(1, invokedActionB);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyB);
    }

    [Fact(DisplayName = "ShortcutRegistrar Updating shortcuts triggers dependency rebuild")]
    public void UpdatingShortcutsTriggersDependencyRebuild()
    {
        using var tester = new FrameworkDartTester();
        // Const in Dart, so the same instances.
        var selectAll = new SelectAllTextIntent(SelectionChangedCause.Keyboard);
        var activate = new ActivateIntent();
        List<Dictionary<ShortcutActivator, Intent>> shortcutsChanged = [];
        void DependenciesUpdated(Dictionary<ShortcutActivator, Intent> shortcuts)
        {
            shortcutsChanged.Add(shortcuts);
        }

        tester.PumpWidget(new ShortcutRegistrar(child: new TestCallbackRegistration(
            onDependencyUpdate: DependenciesUpdated,
            shortcuts: new Dictionary<ShortcutActivator, Intent>
            {
                [new SingleActivator(LogicalKeyboardKey.KeyA)] = selectAll,
                [new SingleActivator(LogicalKeyboardKey.KeyB)] = activate,
            },
            child: new Actions(
                actions: new Dictionary<Type, FlutterAction>
                {
                    [typeof(VoidCallbackIntent)] = new VoidCallbackAction(),
                },
                child: new Focus(autofocus: true, child: new Placeholder())))));

        tester.PumpWidget(new ShortcutRegistrar(child: new TestCallbackRegistration(
            onDependencyUpdate: DependenciesUpdated,
            shortcuts: new Dictionary<ShortcutActivator, Intent>
            {
                [new SingleActivator(LogicalKeyboardKey.KeyA)] = selectAll,
            },
            child: new Actions(
                actions: new Dictionary<Type, FlutterAction>
                {
                    [typeof(VoidCallbackIntent)] = new VoidCallbackAction(),
                },
                child: new Focus(autofocus: true, child: new Placeholder())))));

        tester.PumpWidget(new ShortcutRegistrar(child: new TestCallbackRegistration(
            onDependencyUpdate: DependenciesUpdated,
            shortcuts: new Dictionary<ShortcutActivator, Intent>
            {
                [new SingleActivator(LogicalKeyboardKey.KeyA)] = selectAll,
                [new SingleActivator(LogicalKeyboardKey.KeyB)] = activate,
            },
            child: new Actions(
                actions: new Dictionary<Type, FlutterAction>
                {
                    [typeof(VoidCallbackIntent)] = new VoidCallbackAction(),
                },
                child: new Focus(autofocus: true, child: new Placeholder())))));

        Assert.Equal(2, shortcutsChanged.Count);
        Assert.Equal(
            new Dictionary<ShortcutActivator, Intent>
            {
                [new SingleActivator(LogicalKeyboardKey.KeyA)] = selectAll,
                [new SingleActivator(LogicalKeyboardKey.KeyB)] = activate,
            },
            shortcutsChanged[^1]);
    }

    [DebugOnlyFact(DisplayName = "ShortcutRegistrar using a disposed token asserts")]
    public void UsingADisposedTokenAsserts()
    {
        using var tester = new FrameworkDartTester();
        var registry = new ShortcutRegistry();
        tester.AddTearDown(() => registry.Dispose());
        ShortcutRegistryEntry token = registry.AddAll(new Dictionary<ShortcutActivator, Intent>
        {
            [new SingleActivator(LogicalKeyboardKey.KeyA)] = new DoNothingIntent(),
        });
        token.Dispose();
        Assert.ThrowsAny<FlutterError>(() => token.ReplaceAll(new Dictionary<ShortcutActivator, Intent>()));
    }

    [DebugOnlyFact(DisplayName = "ShortcutRegistrar setting duplicate bindings asserts")]
    public void SettingDuplicateBindingsAsserts()
    {
        using var tester = new FrameworkDartTester();
        var registry = new ShortcutRegistry();
        tester.AddTearDown(() => registry.Dispose());
        ShortcutRegistryEntry token = registry.AddAll(new Dictionary<ShortcutActivator, Intent>
        {
            [new SingleActivator(LogicalKeyboardKey.KeyA)] = new DoNothingIntent(),
        });
        Assert.ThrowsAny<AssertionError>(() =>
        {
            ShortcutRegistryEntry token2 = registry.AddAll(new Dictionary<ShortcutActivator, Intent>
            {
                [new SingleActivator(LogicalKeyboardKey.KeyA)] = new ActivateIntent(),
            });
            token2.Dispose();
        });
        token.Dispose();
    }

    [DebugOnlyFact(DisplayName = "ShortcutRegistrar dispatches object creation in constructor")]
    public void DispatchesObjectCreationInConstructor()
    {
        Assert.Equal(
            ["Created", "Disposed"],
            DartTestUtils.MemoryEvents<ShortcutRegistry>(() => new ShortcutRegistry().Dispose()));
    }

    [Fact(DisplayName = "ShortcutRegistrar sets debug label on focus node")]
    public void SetsDebugLabelOnFocusNode()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new ShortcutRegistrar(child: new SizedBox()));
        FocusNode focusNode = Focus.Of(tester.Element(Find.ByType<SizedBox>()));
        Assert.Equal("Shortcuts: <Shortcut Registrar>", focusNode.DebugLabel);
    }

    private sealed class TestCallbackRegistration : StatefulWidget
    {
        public Dictionary<ShortcutActivator, Intent> Shortcuts { get; }

        public Action<Dictionary<ShortcutActivator, Intent>>? OnDependencyUpdate { get; }

        public Widget Child { get; }

        public TestCallbackRegistration(
            Dictionary<ShortcutActivator, Intent> shortcuts,
            Widget child,
            Key? key = null,
            Action<Dictionary<ShortcutActivator, Intent>>? onDependencyUpdate = null) : base(key: key)
        {
            Shortcuts = shortcuts;
            OnDependencyUpdate = onDependencyUpdate;
            Child = child;
        }

        public override State CreateState() => new TestCallbackRegistrationState();
    }

    private sealed class TestCallbackRegistrationState : State<TestCallbackRegistration>
    {
        private ShortcutRegistryEntry? _registryToken;

        public override void DidChangeDependencies()
        {
            base.DidChangeDependencies();
            _registryToken?.Dispose();
            _registryToken = ShortcutRegistry.Of(Context).AddAll(Widget.Shortcuts);
        }

        public override void DidUpdateWidget(TestCallbackRegistration oldWidget)
        {
            base.DidUpdateWidget(oldWidget);
            if (Widget.Shortcuts != oldWidget.Shortcuts || _registryToken == null)
            {
                _registryToken?.Dispose();
                _registryToken = ShortcutRegistry.Of(Context).AddAll(Widget.Shortcuts);
            }
            Widget.OnDependencyUpdate?.Invoke(
                new Dictionary<ShortcutActivator, Intent>(ShortcutRegistry.Of(Context).Shortcuts));
        }

        public override void Dispose()
        {
            _registryToken?.Dispose();
            base.Dispose();
        }

        public override Widget Build(BuildContext context)
        {
            return Widget.Child;
        }
    }

    private sealed class TestAction : CallbackAction<Intent>
    {
        public TestAction(Func<Intent, object?> onInvoke) : base(onInvoke: onInvoke)
        {
        }
    }

    private sealed class DumbLogicalActivator : ShortcutActivator
    {
        public LogicalKeyboardKey Key { get; }

        public DumbLogicalActivator(LogicalKeyboardKey key)
        {
            Key = key;
        }

        public IReadOnlySet<LogicalKeyboardKey>? Triggers => null;

        public bool Accepts(KeyEvent @event, HardwareKeyboard state)
        {
            return (@event is KeyDownEvent || @event is KeyRepeatEvent) && @event.LogicalKey == Key;
        }

        public string DebugDescribeKeys()
        {
            return Key.KeyLabel;
        }
    }

    private sealed class TestIntent : Intent
    {
        public TestIntent()
        {
        }
    }

    private sealed class TestIntent2 : Intent
    {
        public TestIntent2()
        {
        }
    }

    private sealed class TestShortcutManager : ShortcutManager
    {
        public List<LogicalKeyboardKey> Keys { get; set; }

        public TestShortcutManager(
            List<LogicalKeyboardKey> keys,
            Dictionary<ShortcutActivator, Intent>? shortcuts = null) : base(shortcuts: shortcuts)
        {
            Keys = keys;
        }

        public override KeyEventResult HandleKeypress(BuildContext context, KeyEvent @event)
        {
            if (@event is KeyDownEvent || @event is KeyRepeatEvent)
            {
                Keys.Add(@event.LogicalKey);
            }
            return base.HandleKeypress(context, @event);
        }
    }

    private static Widget ActivatorTester(
        ShortcutActivator activator,
        Action<Intent> onInvoke,
        ShortcutActivator? activator2 = null,
        Action<Intent>? onInvoke2 = null)
    {
        bool hasSecond = activator2 != null && onInvoke2 != null;
        return new Actions(
            key: new LabeledGlobalKey<State>(null),
            actions:
            new Dictionary<Type, FlutterAction>((IEnumerable<KeyValuePair<Type, FlutterAction>>)[
                new KeyValuePair<Type, FlutterAction>(typeof(TestIntent), new TestAction(onInvoke: intent =>
                {
                    onInvoke(intent);
                    return true;
                })),
                .. hasSecond ? (KeyValuePair<Type, FlutterAction>[])[new KeyValuePair<Type,
                    FlutterAction>(typeof(TestIntent2), new TestAction(onInvoke: intent =>
                {
                    onInvoke2!(intent);
                    return null;
                }))] : [],
            ]),
            child: new Shortcuts(
                shortcuts:
                new Dictionary<ShortcutActivator, Intent>((IEnumerable<KeyValuePair<ShortcutActivator, Intent>>)[
                    new KeyValuePair<ShortcutActivator, Intent>(activator, new TestIntent()),
                    .. hasSecond ? (KeyValuePair<ShortcutActivator, Intent>[])[new KeyValuePair<ShortcutActivator,
                        Intent>(activator2!, new TestIntent2())] : [],
                ]),
                child: new Focus(autofocus: true, child: new SizedBox(width: 100.0, height: 100.0))));
    }
}
