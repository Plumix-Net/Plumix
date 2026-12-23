using Plumix.Foundation;
using Plumix.UI;

namespace Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/shortcuts.dart

public enum LockState
{
    Ignored,
    Locked,
    Unlocked
}

public interface ShortcutActivator
{
    /// <summary>
    /// All the keys that might be the final event to trigger this shortcut, or null if every key
    /// should be considered (for example <see cref="CharacterActivator"/>).
    /// </summary>
    IReadOnlySet<LogicalKeyboardKey>? Triggers { get; }

    bool Accepts(KeyEvent @event, HardwareKeyboard state);

    string DebugDescribeKeys();

    static bool IsActivatedBy(ShortcutActivator activator, KeyEvent @event)
    {
        ArgumentNullException.ThrowIfNull(activator);
        ArgumentNullException.ThrowIfNull(@event);
        return activator.Accepts(@event, HardwareKeyboard.Instance);
    }
}

public class KeySet<T> : IEquatable<KeySet<T>> where T : notnull
{
    private readonly HashSet<T> _keys;

    public KeySet(T key1, T? key2 = default, T? key3 = default, T? key4 = default)
    {
        _keys = [key1];
        AddOptionalUnique(key2);
        AddOptionalUnique(key3);
        AddOptionalUnique(key4);
    }

    public KeySet(IReadOnlySet<T> keys)
    {
        ArgumentNullException.ThrowIfNull(keys);
        if (keys.Count == 0)
        {
            throw new ArgumentException("A key set cannot be empty.", nameof(keys));
        }

        _keys = [.. keys];
    }

    public IReadOnlySet<T> Keys => new HashSet<T>(_keys);

    public bool Equals(KeySet<T>? other)
    {
        return other != null && other.GetType() == GetType() && _keys.SetEquals(other._keys);
    }

    public override bool Equals(object? obj) => obj is KeySet<T> other && Equals(other);

    public override int GetHashCode()
    {
        int hash = 17;
        foreach (int keyHash in _keys.Select(key => key.GetHashCode()).Order())
        {
            hash = HashCode.Combine(hash, keyHash);
        }

        return hash;
    }

    private protected IReadOnlySet<T> InternalKeys => _keys;

    private void AddOptionalUnique(T? key)
    {
        if (key is null)
        {
            return;
        }

        if (!_keys.Add(key))
        {
            throw new ArgumentException("Each key may appear only once in a KeySet.");
        }
    }
}

/// <summary>
/// A set of <see cref="LogicalKeyboardKey"/>s that can be used as a <see cref="ShortcutActivator"/>.
/// </summary>
public class LogicalKeySet : KeySet<LogicalKeyboardKey>, ShortcutActivator, IDiagnosticable, IEquatable<LogicalKeySet>
{
    private IReadOnlySet<LogicalKeyboardKey>? _triggers;

    public LogicalKeySet(
        LogicalKeyboardKey key1,
        LogicalKeyboardKey? key2 = null,
        LogicalKeyboardKey? key3 = null,
        LogicalKeyboardKey? key4 = null)
        : base(
            key1 ?? throw new ArgumentNullException(nameof(key1)),
            key2,
            key3,
            key4)
    {
    }

    public LogicalKeySet(IReadOnlySet<LogicalKeyboardKey> keys) : base(keys)
    {
    }

    public IReadOnlySet<LogicalKeyboardKey> Triggers => _triggers ??= BuildTriggers();

    public bool Accepts(KeyEvent @event, HardwareKeyboard state)
    {
        ArgumentNullException.ThrowIfNull(@event);
        ArgumentNullException.ThrowIfNull(state);
        if (@event is not (KeyDownEvent or KeyRepeatEvent))
        {
            return false;
        }

        return Triggers.Contains(@event.LogicalKey) && CheckKeyRequirements(state.LogicalKeysPressed);
    }

    public string DebugDescribeKeys()
    {
        List<LogicalKeyboardKey> sortedKeys = [.. InternalKeys];
        sortedKeys.Sort((a, b) =>
        {
            // Put the modifiers first. If it has a synonym, then it is something like shiftLeft.
            bool aIsModifier = a.Synonyms.Count > 0 || Modifiers.Contains(a);
            bool bIsModifier = b.Synonyms.Count > 0 || Modifiers.Contains(b);
            if (aIsModifier && !bIsModifier)
            {
                return -1;
            }

            if (bIsModifier && !aIsModifier)
            {
                return 1;
            }

            return string.CompareOrdinal(a.DebugName, b.DebugName);
        });

        return string.Join(" + ", sortedKeys.Select(key => key.DebugName));
    }

    bool IEquatable<LogicalKeySet>.Equals(LogicalKeySet? other) => Equals(other);

    private bool CheckKeyRequirements(IReadOnlySet<LogicalKeyboardKey> pressed)
    {
        IReadOnlySet<LogicalKeyboardKey> collapsedRequired = LogicalKeyboardKey.CollapseSynonyms(InternalKeys);
        IReadOnlySet<LogicalKeyboardKey> collapsedPressed = LogicalKeyboardKey.CollapseSynonyms(pressed);
        return collapsedRequired.Count == collapsedPressed.Count
               && !collapsedRequired.Except(collapsedPressed).Any();
    }

    private IReadOnlySet<LogicalKeyboardKey> BuildTriggers()
    {
        var result = new HashSet<LogicalKeyboardKey>();
        foreach (LogicalKeyboardKey key in InternalKeys)
        {
            if (UnmapSynonyms.TryGetValue(key, out IReadOnlyList<LogicalKeyboardKey>? unmapped))
            {
                result.UnionWith(unmapped);
            }
            else
            {
                result.Add(key);
            }
        }

        return result;
    }

    private static readonly HashSet<LogicalKeyboardKey> Modifiers =
    [
        LogicalKeyboardKey.Alt,
        LogicalKeyboardKey.Control,
        LogicalKeyboardKey.Meta,
        LogicalKeyboardKey.Shift,
    ];

    private static readonly Dictionary<LogicalKeyboardKey, IReadOnlyList<LogicalKeyboardKey>> UnmapSynonyms = new()
    {
        [LogicalKeyboardKey.Control] = [LogicalKeyboardKey.ControlLeft, LogicalKeyboardKey.ControlRight],
        [LogicalKeyboardKey.Shift] = [LogicalKeyboardKey.ShiftLeft, LogicalKeyboardKey.ShiftRight],
        [LogicalKeyboardKey.Alt] = [LogicalKeyboardKey.AltLeft, LogicalKeyboardKey.AltRight],
        [LogicalKeyboardKey.Meta] = [LogicalKeyboardKey.MetaLeft, LogicalKeyboardKey.MetaRight],
    };

    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new DiagnosticsProperty<IReadOnlySet<LogicalKeyboardKey>?>(
            "keys", Keys, description: DebugDescribeKeys()));
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString() => Diagnostics.DiagnosticableToString(this);
}

/// <summary>
/// A <see cref="DiagnosticsProperty{T}"/> which handles formatting a map of shortcuts, the same type
/// as the <see cref="Widgets.Shortcuts.ShortcutsMap"/> property.
/// </summary>
public class ShortcutMapProperty : DiagnosticsProperty<IReadOnlyDictionary<ShortcutActivator, Intent>>
{
    public ShortcutMapProperty(
        string name,
        IReadOnlyDictionary<ShortcutActivator, Intent> value,
        bool showName = true,
        object? defaultValue = null,
        DiagnosticLevel level = DiagnosticLevel.Info,
        string? description = null)
        : base(name, value, description: description, showName: showName, defaultValue: defaultValue, level: level)
    {
        ArgumentNullException.ThrowIfNull(value);
        _shortcuts = value;
    }

    private readonly IReadOnlyDictionary<ShortcutActivator, Intent> _shortcuts;

    public override string ValueToString(TextTreeConfiguration? parentConfiguration = null)
    {
        IEnumerable<string> entries = _shortcuts.Select(entry => $"{{{entry.Key.DebugDescribeKeys()}}}: {entry.Value}");
        return $"{{{string.Join(", ", entries)}}}";
    }
}

/// <summary>
/// A shortcut key combination of a single key and modifiers.
/// </summary>
public class SingleActivator : Diagnosticable, IMenuSerializableShortcut, IEquatable<SingleActivator>
{
    public SingleActivator(
        LogicalKeyboardKey trigger,
        bool control = false,
        bool shift = false,
        bool alt = false,
        bool meta = false,
        bool includeRepeats = true,
        LockState numLock = LockState.Ignored)
    {
        Trigger = trigger ?? throw new ArgumentNullException(nameof(trigger));
        if (IsModifierKey(Trigger))
        {
            throw new ArgumentException("SingleActivator trigger must not be a modifier key.", nameof(trigger));
        }

        Control = control;
        Shift = shift;
        Alt = alt;
        Meta = meta;
        IncludeRepeats = includeRepeats;
        NumLock = numLock;
    }

    public LogicalKeyboardKey Trigger { get; }

    public bool Control { get; }

    public bool Shift { get; }

    public bool Alt { get; }

    public bool Meta { get; }

    public bool IncludeRepeats { get; }

    public LockState NumLock { get; }

    public IReadOnlySet<LogicalKeyboardKey> Triggers => new HashSet<LogicalKeyboardKey> { Trigger };

    public bool Accepts(KeyEvent @event, HardwareKeyboard state)
    {
        ArgumentNullException.ThrowIfNull(@event);
        ArgumentNullException.ThrowIfNull(state);
        return (@event is KeyDownEvent || (IncludeRepeats && @event is KeyRepeatEvent))
               && Trigger.Equals(@event.LogicalKey)
               && ShouldAcceptModifiers(state.LogicalKeysPressed)
               && ShouldAcceptNumLock(state);
    }

    public string DebugDescribeKeys()
    {
        if (!Constants.KDebugMode)
        {
            return string.Empty;
        }

        var keys = new List<string>();
        if (Control)
        {
            keys.Add("Control");
        }

        if (Alt)
        {
            keys.Add("Alt");
        }

        if (Meta)
        {
            keys.Add("Meta");
        }

        if (Shift)
        {
            keys.Add("Shift");
        }

        keys.Add(Trigger.DebugName);
        return string.Join(" + ", keys);
    }

    /// <summary>Flutter's `SingleActivator.serializeForMenu`; `numLock`/`includeRepeats` are not serialized.</summary>
    public ShortcutSerialization SerializeForMenu()
    {
        return ShortcutSerialization.Modifier(
            Trigger,
            shift: Shift,
            alt: Alt,
            meta: Meta,
            control: Control);
    }

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new MessageProperty("keys", DebugDescribeKeys()));
        properties.Add(new FlagProperty("includeRepeats", value: IncludeRepeats, ifFalse: "excluding repeats"));
    }

    public bool Equals(SingleActivator? other)
    {
        return other != null
               && Trigger.Equals(other.Trigger)
               && Control == other.Control
               && Shift == other.Shift
               && Alt == other.Alt
               && Meta == other.Meta
               && IncludeRepeats == other.IncludeRepeats
               && NumLock == other.NumLock;
    }

    public override bool Equals(object? obj) => obj is SingleActivator other && Equals(other);

    public override int GetHashCode()
    {
        return HashCode.Combine(Trigger, Control, Shift, Alt, Meta, IncludeRepeats, NumLock);
    }

    internal static bool IsModifierKey(LogicalKeyboardKey key)
    {
        return ModifierTriggers.Contains(key);
    }

    private bool ShouldAcceptModifiers(IReadOnlySet<LogicalKeyboardKey> pressed)
    {
        return Control == pressed.Overlaps(ActivatorModifiers.ControlSynonyms)
               && Shift == pressed.Overlaps(ActivatorModifiers.ShiftSynonyms)
               && Alt == pressed.Overlaps(ActivatorModifiers.AltSynonyms)
               && Meta == pressed.Overlaps(ActivatorModifiers.MetaSynonyms);
    }

    private bool ShouldAcceptNumLock(HardwareKeyboard state)
    {
        return NumLock switch
        {
            LockState.Locked => state.LockModesEnabled.Contains(KeyboardLockMode.NumLock),
            LockState.Unlocked => !state.LockModesEnabled.Contains(KeyboardLockMode.NumLock),
            _ => true,
        };
    }

    private static readonly HashSet<LogicalKeyboardKey> ModifierTriggers =
    [
        LogicalKeyboardKey.Control,
        LogicalKeyboardKey.ControlLeft,
        LogicalKeyboardKey.ControlRight,
        LogicalKeyboardKey.Shift,
        LogicalKeyboardKey.ShiftLeft,
        LogicalKeyboardKey.ShiftRight,
        LogicalKeyboardKey.Alt,
        LogicalKeyboardKey.AltLeft,
        LogicalKeyboardKey.AltRight,
        LogicalKeyboardKey.Meta,
        LogicalKeyboardKey.MetaLeft,
        LogicalKeyboardKey.MetaRight,
    ];
}

/// <summary>Dart's `_controlSynonyms` and friends from `shortcuts.dart`.</summary>
internal static class ActivatorModifiers
{
    public static readonly HashSet<LogicalKeyboardKey> ControlSynonyms =
        [.. LogicalKeyboardKey.ExpandSynonyms(new HashSet<LogicalKeyboardKey> { LogicalKeyboardKey.Control })];

    public static readonly HashSet<LogicalKeyboardKey> ShiftSynonyms =
        [.. LogicalKeyboardKey.ExpandSynonyms(new HashSet<LogicalKeyboardKey> { LogicalKeyboardKey.Shift })];

    public static readonly HashSet<LogicalKeyboardKey> AltSynonyms =
        [.. LogicalKeyboardKey.ExpandSynonyms(new HashSet<LogicalKeyboardKey> { LogicalKeyboardKey.Alt })];

    public static readonly HashSet<LogicalKeyboardKey> MetaSynonyms =
        [.. LogicalKeyboardKey.ExpandSynonyms(new HashSet<LogicalKeyboardKey> { LogicalKeyboardKey.Meta })];
}

/// <summary>
/// A shortcut combination that is triggered by a key event producing a specific character.
/// </summary>
public class CharacterActivator : Diagnosticable, IMenuSerializableShortcut, IEquatable<CharacterActivator>
{
    public CharacterActivator(
        string character,
        bool control = false,
        bool alt = false,
        bool meta = false,
        bool includeRepeats = true)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Control = control;
        Alt = alt;
        Meta = meta;
        IncludeRepeats = includeRepeats;
    }

    public string Character { get; }

    public bool Control { get; }

    public bool Alt { get; }

    public bool Meta { get; }

    public bool IncludeRepeats { get; }

    public IReadOnlySet<LogicalKeyboardKey>? Triggers => null;

    public bool Accepts(KeyEvent @event, HardwareKeyboard state)
    {
        ArgumentNullException.ThrowIfNull(@event);
        ArgumentNullException.ThrowIfNull(state);

        // Does not look for shift, since the character will encode that.
        return string.Equals(@event.Character, Character, StringComparison.Ordinal)
               && (@event is KeyDownEvent || (IncludeRepeats && @event is KeyRepeatEvent))
               && Control == state.LogicalKeysPressed.Overlaps(ActivatorModifiers.ControlSynonyms)
               && Alt == state.LogicalKeysPressed.Overlaps(ActivatorModifiers.AltSynonyms)
               && Meta == state.LogicalKeysPressed.Overlaps(ActivatorModifiers.MetaSynonyms);
    }

    public string DebugDescribeKeys()
    {
        if (!Constants.KDebugMode)
        {
            return string.Empty;
        }

        var keys = new List<string>();
        if (Alt)
        {
            keys.Add("Alt");
        }

        if (Control)
        {
            keys.Add("Control");
        }

        if (Meta)
        {
            keys.Add("Meta");
        }

        keys.Add($"'{Character}'");
        return string.Join(" + ", keys);
    }

    /// <summary>Flutter's `CharacterActivator.serializeForMenu`.</summary>
    public ShortcutSerialization SerializeForMenu()
    {
        return ShortcutSerialization.ForCharacter(
            Character,
            alt: Alt,
            control: Control,
            meta: Meta);
    }

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new MessageProperty("character", DebugDescribeKeys()));
        properties.Add(new FlagProperty("includeRepeats", value: IncludeRepeats, ifFalse: "excluding repeats"));
    }

    public bool Equals(CharacterActivator? other)
    {
        return other != null
               && string.Equals(Character, other.Character, StringComparison.Ordinal)
               && Control == other.Control
               && Alt == other.Alt
               && Meta == other.Meta
               && IncludeRepeats == other.IncludeRepeats;
    }

    public override bool Equals(object? obj) => obj is CharacterActivator other && Equals(other);

    public override int GetHashCode() => HashCode.Combine(Character, Control, Alt, Meta, IncludeRepeats);
}

/// <summary>A pair of an activator and the intent it triggers. Dart's <c>_ActivatorIntentPair</c>.</summary>
internal sealed class ActivatorIntentPair : Diagnosticable
{
    public ActivatorIntentPair(ShortcutActivator activator, Intent intent)
    {
        Activator = activator;
        Intent = intent;
    }

    public ShortcutActivator Activator { get; }

    public Intent Intent { get; }

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new DiagnosticsProperty<string>("activator", Activator.DebugDescribeKeys()));
        properties.Add(new DiagnosticsProperty<Intent>("intent", Intent));
    }
}

/// <summary>
/// A manager of keyboard shortcut bindings used by <see cref="Shortcuts"/> to handle key events.
/// </summary>
public class ShortcutManager : ChangeNotifier, IDiagnosticable
{
    private IReadOnlyDictionary<ShortcutActivator, Intent> _shortcuts;
    private IndexedShortcutMap? _indexedShortcutsCache;

    /// <summary>Constructs a <see cref="ShortcutManager"/>.</summary>
    public ShortcutManager(
        IReadOnlyDictionary<ShortcutActivator, Intent>? shortcuts = null,
        bool modal = false)
    {
        if (FlutterMemoryAllocations.KFlutterMemoryAllocationsEnabled)
        {
            MaybeDispatchObjectCreation(this);
        }

        _shortcuts = shortcuts ?? new Dictionary<ShortcutActivator, Intent>();
        Modal = modal;
    }

    /// <summary>
    /// True if the <see cref="ShortcutManager"/> should not pass on keys that it doesn't handle to any
    /// key-handling widgets that are ancestors to this one.
    /// </summary>
    public bool Modal { get; }

    /// <summary>
    /// The shortcut map. When the map is changed, listeners to this manager will be notified.
    /// </summary>
    public IReadOnlyDictionary<ShortcutActivator, Intent> Shortcuts
    {
        get => _shortcuts;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            if (MapsEqual(_shortcuts, value))
            {
                return;
            }

            _shortcuts = value;
            _indexedShortcutsCache = null;
            NotifyListeners();
        }
    }

    private static bool MapsEqual(
        IReadOnlyDictionary<ShortcutActivator, Intent> first,
        IReadOnlyDictionary<ShortcutActivator, Intent> second)
    {
        if (first.Count != second.Count)
        {
            return false;
        }

        foreach ((ShortcutActivator activator, Intent intent) in first)
        {
            if (!second.TryGetValue(activator, out Intent? otherIntent)
                || !Equals(intent, otherIntent))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Dart keys `_indexedShortcuts` by a nullable `LogicalKeyboardKey`; .NET dictionaries reject a
    /// null key, so the untriggered activators live in their own list.
    /// </summary>
    private sealed record IndexedShortcutMap(
        Dictionary<LogicalKeyboardKey, List<ActivatorIntentPair>> ByTrigger,
        List<ActivatorIntentPair> WithoutTrigger);

    private static IndexedShortcutMap IndexShortcuts(IReadOnlyDictionary<ShortcutActivator, Intent> source)
    {
        var byTrigger = new Dictionary<LogicalKeyboardKey, List<ActivatorIntentPair>>();
        var withoutTrigger = new List<ActivatorIntentPair>();
        foreach ((ShortcutActivator activator, Intent intent) in source)
        {
            var pair = new ActivatorIntentPair(activator, intent);
            IReadOnlySet<LogicalKeyboardKey>? triggers = activator.Triggers;
            if (triggers == null)
            {
                withoutTrigger.Add(pair);
                continue;
            }

            foreach (LogicalKeyboardKey trigger in triggers)
            {
                if (!byTrigger.TryGetValue(trigger, out List<ActivatorIntentPair>? pairs))
                {
                    pairs = [];
                    byTrigger[trigger] = pairs;
                }

                pairs.Add(pair);
            }
        }

        return new IndexedShortcutMap(byTrigger, withoutTrigger);
    }

    private IndexedShortcutMap IndexedShortcuts => _indexedShortcutsCache ??= IndexShortcuts(Shortcuts);

    private IEnumerable<ActivatorIntentPair> GetCandidates(LogicalKeyboardKey key) =>
    [
        .. IndexedShortcuts.ByTrigger.GetValueOrDefault(key) ?? [],
        .. IndexedShortcuts.WithoutTrigger,
    ];

    /// <summary>
    /// Returns the intent, if any, that matches the current set of pressed keys.
    /// </summary>
    private Intent? Find(KeyEvent @event, HardwareKeyboard state)
    {
        foreach (ActivatorIntentPair activatorIntent in GetCandidates(@event.LogicalKey))
        {
            if (activatorIntent.Activator.Accepts(@event, state))
            {
                return activatorIntent.Intent;
            }
        }

        return null;
    }

    /// <summary>
    /// Handles a key press <paramref name="event"/> in the given <paramref name="context"/>.
    /// </summary>
    /// <remarks>
    /// If a key mapping is found, then the associated action will be invoked using the intent activated by
    /// the key map and the currently focused widget's context.
    /// </remarks>
    public virtual KeyEventResult HandleKeypress(BuildContext context, KeyEvent @event)
    {
        Intent? intent = Find(@event, HardwareKeyboard.Instance);
        BuildContext? primaryContext = FocusManager.Instance.PrimaryFocus?.Context;
        if (intent != null
            && primaryContext != null
            && Actions.MaybeFind(primaryContext, intent) is { } action)
        {
            (bool enabled, object? invokeResult) = Actions.Of(primaryContext)
                .InvokeActionIfEnabled(action, intent, primaryContext);
            if (enabled)
            {
                return action.ToKeyEventResultObject(intent, invokeResult);
            }
        }

        return Modal ? KeyEventResult.SkipRemainingHandlers : KeyEventResult.Ignored;
    }

    public virtual void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new DiagnosticsProperty<IReadOnlyDictionary<ShortcutActivator, Intent>?>(
            "shortcuts", Shortcuts));
        properties.Add(new FlagProperty("modal", value: Modal, ifTrue: "modal", defaultValue: false));
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString() => Diagnostics.DiagnosticableToString(this);
}

/// <summary>
/// A widget that creates key bindings to specific actions for its descendants.
/// </summary>
public class Shortcuts : StatefulWidget
{
    private readonly IReadOnlyDictionary<ShortcutActivator, Intent> _shortcuts;

    /// <summary>
    /// Creates a const <see cref="Shortcuts"/> widget that owns the map of shortcuts and creates its own
    /// manager.
    /// </summary>
    public Shortcuts(
        IReadOnlyDictionary<ShortcutActivator, Intent> shortcuts,
        Widget child,
        string? debugLabel = null,
        bool includeSemantics = true,
        Key? key = null) : base(key)
    {
        _shortcuts = shortcuts ?? throw new ArgumentNullException(nameof(shortcuts));
        Child = child ?? throw new ArgumentNullException(nameof(child));
        DebugLabel = debugLabel;
        IncludeSemantics = includeSemantics;
    }

    /// <summary>
    /// Creates a <see cref="Shortcuts"/> widget that uses the <paramref name="manager"/> to manage the map
    /// of shortcuts. Dart's <c>Shortcuts.manager</c>.
    /// </summary>
    public Shortcuts(
        ShortcutManager manager,
        Widget child,
        string? debugLabel = null,
        bool includeSemantics = true,
        Key? key = null) : base(key)
    {
        Manager = manager ?? throw new ArgumentNullException(nameof(manager));
        _shortcuts = new Dictionary<ShortcutActivator, Intent>();
        Child = child ?? throw new ArgumentNullException(nameof(child));
        DebugLabel = debugLabel;
        IncludeSemantics = includeSemantics;
    }

    /// <summary>
    /// The <see cref="ShortcutManager"/> that will manage the mapping between key combinations and actions;
    /// if null, this widget creates and owns one.
    /// </summary>
    public ShortcutManager? Manager { get; }

    /// <summary>
    /// The map of shortcuts that describes the mapping between a key sequence and an <see cref="Intent"/>.
    /// Dart's <c>shortcuts</c>: C# does not allow a member with the name of its class.
    /// </summary>
    public IReadOnlyDictionary<ShortcutActivator, Intent> ShortcutsMap => Manager?.Shortcuts ?? _shortcuts;

    /// <summary>The child widget for this <see cref="Shortcuts"/> widget.</summary>
    public Widget Child { get; }

    /// <summary>The debug label that is printed for this node when logged.</summary>
    public string? DebugLabel { get; }

    /// <summary>Whether <see cref="Focus"/> adds semantics for this node.</summary>
    public bool IncludeSemantics { get; }

    public override State CreateState() => new ShortcutsState();

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new DiagnosticsProperty<ShortcutManager?>(
            "manager", Manager, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ShortcutMapProperty(
            "shortcuts", ShortcutsMap, description: string.IsNullOrEmpty(DebugLabel) ? null : DebugLabel));
    }

    private sealed class ShortcutsState : State<Shortcuts>
    {
        private ShortcutManager? _internalManager;

        private ShortcutManager Manager => Widget.Manager ?? _internalManager!;

        public override void Dispose()
        {
            _internalManager?.Dispose();
            base.Dispose();
        }

        public override void InitState()
        {
            base.InitState();
            if (Widget.Manager == null)
            {
                _internalManager = new ShortcutManager { Shortcuts = Widget.ShortcutsMap };
            }
        }

        public override void DidUpdateWidget(Shortcuts oldWidget)
        {
            base.DidUpdateWidget(oldWidget);
            if (!Equals(Widget.Manager, oldWidget.Manager))
            {
                if (Widget.Manager != null)
                {
                    _internalManager?.Dispose();
                    _internalManager = null;
                }
                else
                {
                    _internalManager ??= new ShortcutManager();
                }
            }

            if (_internalManager is not null)
            {
                _internalManager.Shortcuts = Widget.ShortcutsMap;
            }
        }

        private KeyEventResult HandleOnKeyEvent(FocusNode node, KeyEvent @event) =>
            node.Context is { } context ? Manager.HandleKeypress(context, @event) : KeyEventResult.Ignored;

        public override Widget Build(BuildContext context)
        {
            return new Focus(
                debugLabel: Widget.DebugLabel is not null
                    ? $"{nameof(Shortcuts)}: {Widget.DebugLabel}"
                    : nameof(Shortcuts),
                canRequestFocus: false,
                onKeyEvent: HandleOnKeyEvent,
                includeSemantics: Widget.IncludeSemantics,
                child: Widget.Child);
        }
    }
}

/// <summary>
/// A widget that binds key combinations to specific callbacks.
/// </summary>
public class CallbackShortcuts : StatelessWidget
{
    /// <summary>Creates a const <see cref="CallbackShortcuts"/> widget.</summary>
    public CallbackShortcuts(
        IReadOnlyDictionary<ShortcutActivator, System.Action> bindings,
        Widget child,
        Key? key = null) : base(key)
    {
        Bindings = bindings ?? throw new ArgumentNullException(nameof(bindings));
        Child = child ?? throw new ArgumentNullException(nameof(child));
    }

    /// <summary>A map of key combinations to callbacks used to define the shortcut bindings.</summary>
    public IReadOnlyDictionary<ShortcutActivator, System.Action> Bindings { get; }

    /// <summary>The widget below this widget in the tree.</summary>
    public Widget Child { get; }

    // A helper function to make the stack trace more useful if the callback throws, by providing the
    // activator and event as arguments that will appear in the stack trace.
    private bool ApplyKeyEventBinding(ShortcutActivator activator, KeyEvent @event)
    {
        if (activator.Accepts(@event, HardwareKeyboard.Instance))
        {
            Bindings[activator]();
            return true;
        }

        return false;
    }

    public override Widget Build(BuildContext context)
    {
        return new Focus(
            canRequestFocus: false,
            skipTraversal: true,
            onKeyEvent: (_, @event) =>
            {
                KeyEventResult result = KeyEventResult.Ignored;
                // Activates all key bindings that match, returns "handled" if any handle it.
                foreach (ShortcutActivator activator in Bindings.Keys)
                {
                    result = ApplyKeyEventBinding(activator, @event) ? KeyEventResult.Handled : result;
                }

                return result;
            },
            child: Child);
    }
}

/// <summary>
/// An entry returned by <see cref="ShortcutRegistry.AddAll"/> that allows the caller to identify the
/// shortcuts they registered with the <see cref="ShortcutRegistry"/> through the
/// <see cref="ShortcutRegistrar"/>.
/// </summary>
public class ShortcutRegistryEntry : IDisposable
{
    // Tokens can only be created by the ShortcutRegistry.
    internal ShortcutRegistryEntry(ShortcutRegistry registry)
    {
        Registry = registry;
    }

    /// <summary>The <see cref="ShortcutRegistry"/> that this entry was issued by.</summary>
    public ShortcutRegistry Registry { get; }

    /// <summary>Replaces the given shortcut bindings in the <see cref="ShortcutRegistry"/> that this entry
    /// was created from.</summary>
    public void ReplaceAll(IReadOnlyDictionary<ShortcutActivator, Intent> value) => Registry.ReplaceAll(this, value);

    /// <summary>
    /// Called when the entry is no longer needed: the shortcuts associated with this entry are removed. The
    /// entry must not be used afterwards.
    /// </summary>
    public virtual void Dispose() => Registry.DisposeEntry(this);
}

/// <summary>
/// A class used by <see cref="ShortcutRegistrar"/> that allows adding or removing shortcut bindings by
/// descendants of the <see cref="ShortcutRegistrar"/>.
/// </summary>
public class ShortcutRegistry : ChangeNotifier
{
    private readonly Dictionary<ShortcutRegistryEntry, IReadOnlyDictionary<ShortcutActivator, Intent>>
        _registeredShortcuts = [];

    private bool _notificationScheduled;
    private bool _disposed;

    /// <summary>Creates an instance of <see cref="ShortcutRegistry"/>.</summary>
    public ShortcutRegistry()
    {
        if (FlutterMemoryAllocations.KFlutterMemoryAllocationsEnabled)
        {
            MaybeDispatchObjectCreation(this);
        }
    }

    public override void Dispose()
    {
        base.Dispose();
        _disposed = true;
    }

    /// <summary>
    /// Gets the combined shortcut bindings from all contexts that are registered with this
    /// <see cref="ShortcutRegistry"/>.
    /// </summary>
    public IReadOnlyDictionary<ShortcutActivator, Intent> Shortcuts
    {
        get
        {
            _ = DebugAssertNotDisposed(this);
            var result = new Dictionary<ShortcutActivator, Intent>();
            foreach (IReadOnlyDictionary<ShortcutActivator, Intent> entry in _registeredShortcuts.Values)
            {
                foreach ((ShortcutActivator activator, Intent intent) in entry)
                {
                    result[activator] = intent;
                }
            }

            return result;
        }
    }

    /// <summary>
    /// Adds all the shortcut bindings in the given map to this <see cref="ShortcutRegistry"/>, and returns
    /// an entry for managing those bindings.
    /// </summary>
    public ShortcutRegistryEntry AddAll(IReadOnlyDictionary<ShortcutActivator, Intent> value)
    {
        ArgumentNullException.ThrowIfNull(value);
        _ = DebugAssertNotDisposed(this);
        DebugAssertions.Assert(value.Count > 0, "Cannot register an empty map of shortcuts");
        var entry = new ShortcutRegistryEntry(this);
        _registeredShortcuts[entry] = value;
        DebugCheckForDuplicates();
        NotifyListenersNextFrame();
        return entry;
    }

    // Subscriber notification has to happen in the next frame because shortcuts are often registered that
    // affect things in the overlay or different parts of the tree, and so can cause build ordering issues if
    // notifications happen during the build. The _notificationScheduled check makes sure we only notify once
    // per frame.
    private void NotifyListenersNextFrame()
    {
        if (_notificationScheduled)
        {
            return;
        }

        SchedulerBinding.Instance.AddPostFrameCallback(
            _ =>
            {
                _notificationScheduled = false;
                if (!_disposed)
                {
                    NotifyListeners();
                }
            },
            debugLabel: "ShortcutRegistry.notifyListeners");
        _notificationScheduled = true;
    }

    /// <summary>
    /// Returns the <see cref="ShortcutRegistry"/> that belongs to the <see cref="ShortcutRegistrar"/> which
    /// most tightly encloses the given <see cref="BuildContext"/>.
    /// </summary>
    public static ShortcutRegistry Of(BuildContext context)
    {
        return MaybeOf(context)
               ?? throw new FlutterError(
                   $"Unable to find a {nameof(ShortcutRegistrar)} widget in the context.\n"
                   + $"{nameof(ShortcutRegistrar)}.of() was called with a context that does not contain a "
                   + $"{nameof(ShortcutRegistrar)} widget.\n"
                   + $"No {nameof(ShortcutRegistrar)} ancestor could be found starting from the context that was "
                   + $"passed to {nameof(ShortcutRegistrar)}.of().\n"
                   + "The context used was:\n"
                   + $"  {context}");
    }

    /// <summary>
    /// Returns the <see cref="ShortcutRegistry"/> of the <see cref="ShortcutRegistrar"/> that most tightly
    /// encloses the given <see cref="BuildContext"/>, or null.
    /// </summary>
    public static ShortcutRegistry? MaybeOf(BuildContext context)
    {
        return context.DependOnInheritedWidgetOfExactType<ShortcutRegistrarScope>()?.Registry;
    }

    // Replaces all the shortcuts associated with the given entry from this registry.
    internal void ReplaceAll(ShortcutRegistryEntry entry, IReadOnlyDictionary<ShortcutActivator, Intent> value)
    {
        ArgumentNullException.ThrowIfNull(value);
        _ = DebugAssertNotDisposed(this);
        DebugCheckEntryIsValid(entry);
        _registeredShortcuts[entry] = value;
        DebugCheckForDuplicates();
        NotifyListenersNextFrame();
    }

    // Removes all the shortcuts associated with the given entry from this registry.
    internal void DisposeEntry(ShortcutRegistryEntry entry)
    {
        DebugCheckEntryIsValid(entry);
        if (_registeredShortcuts.Remove(entry))
        {
            NotifyListenersNextFrame();
        }
    }

    private void DebugCheckEntryIsValid(ShortcutRegistryEntry entry)
    {
        if (!Constants.KDebugMode || _registeredShortcuts.ContainsKey(entry))
        {
            return;
        }

        if (ReferenceEquals(entry.Registry, this))
        {
            throw new FlutterError(
                $"entry {Diagnostics.DescribeIdentity(entry)} is invalid.\n"
                + "The entry has already been disposed of. Tokens are not valid after "
                + "dispose is called on them, and should no longer be used.");
        }

        throw new FlutterError(
            $"Foreign entry {Diagnostics.DescribeIdentity(entry)} used.\n"
            + "This entry was not created by this registry, it was created by "
            + $"{Diagnostics.DescribeIdentity(entry.Registry)}, and should be used with that "
            + "registry instead.");
    }

    private void DebugCheckForDuplicates()
    {
        if (!Constants.KDebugMode)
        {
            return;
        }

        var previous = new Dictionary<ShortcutActivator, ShortcutRegistryEntry>();
        foreach ((ShortcutRegistryEntry entry, IReadOnlyDictionary<ShortcutActivator, Intent> shortcuts)
                 in _registeredShortcuts)
        {
            foreach (ShortcutActivator shortcut in shortcuts.Keys)
            {
                if (previous.TryGetValue(shortcut, out ShortcutRegistryEntry? previousEntry))
                {
                    throw new FlutterError(
                        $"{nameof(ShortcutRegistry)}: Received a duplicate registration for the "
                        + $"shortcut {shortcut} in {Diagnostics.DescribeIdentity(entry)} and {previousEntry}.");
                }

                previous[shortcut] = entry;
            }
        }
    }
}

/// <summary>
/// A widget that holds a <see cref="ShortcutRegistry"/> which allows descendants to add, remove, or replace
/// shortcuts.
/// </summary>
public class ShortcutRegistrar : StatefulWidget
{
    /// <summary>Creates a const <see cref="ShortcutRegistrar"/>.</summary>
    public ShortcutRegistrar(Widget child, Key? key = null) : base(key)
    {
        Child = child ?? throw new ArgumentNullException(nameof(child));
    }

    /// <summary>The widget below this widget in the tree.</summary>
    public Widget Child { get; }

    public override State CreateState() => new ShortcutRegistrarState();

    private sealed class ShortcutRegistrarState : State<ShortcutRegistrar>
    {
        private readonly ShortcutRegistry _registry = new();
        private readonly ShortcutManager _manager = new();

        public override void InitState()
        {
            base.InitState();
            _registry.AddListener(HandleShortcutsChanged);
        }

        // This shouldn't need to update the widget, and avoids calling setState during build phase.
        private void HandleShortcutsChanged() => _manager.Shortcuts = _registry.Shortcuts;

        public override void Dispose()
        {
            _registry.RemoveListener(HandleShortcutsChanged);
            _registry.Dispose();
            _manager.Dispose();
            base.Dispose();
        }

        public override Widget Build(BuildContext context)
        {
            return new ShortcutRegistrarScope(
                registry: _registry,
                child: new Shortcuts(
                    manager: _manager,
                    debugLabel: "<Shortcut Registrar>",
                    child: Widget.Child));
        }
    }
}

internal sealed class ShortcutRegistrarScope : InheritedWidget
{
    public ShortcutRegistrarScope(ShortcutRegistry registry, Widget child) : base(child)
    {
        Registry = registry;
    }

    public ShortcutRegistry Registry { get; }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget) =>
        !Equals(Registry, ((ShortcutRegistrarScope)oldWidget).Registry);
}
