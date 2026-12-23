using System.Collections.Generic;
using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;

namespace Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/radio_group.dart
public class RadioGroup<T> : StatefulWidget
{
    public RadioGroup(
        T? groupValue,
        Action<T?> onChanged,
        Widget child,
        Key? key = null) : base(key)
    {
        GroupValue = groupValue;
        OnChanged = onChanged ?? throw new ArgumentNullException(nameof(onChanged));
        Child = child ?? throw new ArgumentNullException(nameof(child));
    }

    public T? GroupValue { get; }

    public Action<T?> OnChanged { get; }

    public Widget Child { get; }

    public static RadioGroupRegistry<T>? MaybeOf(BuildContext context)
    {
        return context.DependOnInheritedWidgetOfExactType<RadioGroupStateScope<T>>()?.Registry;
    }

    public override State CreateState()
    {
        return new RadioGroupState();
    }

    private sealed class RadioGroupState : State<RadioGroup<T>>, RadioGroupRegistry<T>
    {
        private readonly RadioGroupShortcutManager _radioGroupShortcutManager;
        private readonly HashSet<RadioClient<T>> _radios = [];
        private bool _debugHasScheduledSingleSelectionCheck;

        public RadioGroupState()
        {
            _radioGroupShortcutManager = new RadioGroupShortcutManager(
                new Dictionary<ShortcutActivator, Intent>
                {
                    [new SingleActivator(LogicalKeyboardKey.ArrowLeft)] = new VoidCallbackIntent(SelectPreviousRadio),
                    [new SingleActivator(LogicalKeyboardKey.ArrowRight)] = new VoidCallbackIntent(SelectNextRadio),
                    [new SingleActivator(LogicalKeyboardKey.ArrowDown)] = new VoidCallbackIntent(SelectNextRadio),
                    [new SingleActivator(LogicalKeyboardKey.ArrowUp)] = new VoidCallbackIntent(SelectPreviousRadio),
                    [new SingleActivator(LogicalKeyboardKey.Space)] = new VoidCallbackIntent(ToggleFocusedRadio),
                },
                this);
        }

        /// <summary>Schedules a check for the end of the frame, when every radio has its new value.</summary>
        private void DebugScheduleSingleSelectionCheck()
        {
            if (!Constants.KDebugMode || _debugHasScheduledSingleSelectionCheck)
            {
                return;
            }

            SchedulerBinding.Instance.AddPostFrameCallback(
                _ =>
                {
                    _debugHasScheduledSingleSelectionCheck = false;
                    if (!Mounted || DebugCheckOnlySingleSelection())
                    {
                        return;
                    }

                    throw new FlutterError(
                        "RadioGroupPolicy can't be used for a radio group that allows multiple selection.");
                },
                debugLabel: "RadioGroup.singleSelectionCheck");
            _debugHasScheduledSingleSelectionCheck = true;
        }

        private bool DebugCheckOnlySingleSelection() => _radios.Count(radio => IsSelected(radio, GroupValue)) < 2;

        public T? GroupValue => Widget.GroupValue;

        public Action<T?> OnChanged => Widget.OnChanged;

        public override void Dispose()
        {
            _radioGroupShortcutManager.Dispose();
            base.Dispose();
        }

        public void RegisterClient(RadioClient<T> radio)
        {
            ArgumentNullException.ThrowIfNull(radio);
            _radios.Add(radio);
            DebugScheduleSingleSelectionCheck();
        }

        public void UnregisterClient(RadioClient<T> radio) => _radios.Remove(radio);

        private void ToggleFocusedRadio()
        {
            RadioClient<T>? radio = _radios.FirstOrDefault(candidate => candidate.FocusNode.HasFocus);
            if (radio == null)
            {
                return;
            }

            if (!IsSelected(radio, Widget.GroupValue))
            {
                OnChanged(radio.RadioValue);
                return;
            }

            if (radio.Tristate)
            {
                OnChanged(default);
            }
        }

        private void SelectNextRadio() => SelectRadioInDirection(forward: true);

        private void SelectPreviousRadio() => SelectRadioInDirection(forward: false);

        private void SelectRadioInDirection(bool forward)
        {
            if (_radios.Count < 2)
            {
                return;
            }

            FocusNode? currentFocus = _radios.FirstOrDefault(radio => radio.FocusNode.HasFocus)?.FocusNode;
            if (currentFocus == null)
            {
                // The focused node is either a non interactive radio or other controls.
                return;
            }

            List<FocusNode> nodesInEffectiveOrder = ReadingOrderTraversalPolicy.Sort(
                _radios.Where(radio => radio.Enabled).Select(radio => radio.FocusNode)).ToList();
            DebugAssertions.Assert(nodesInEffectiveOrder.Count > 0);
            if (!forward)
            {
                nodesInEffectiveOrder.Reverse();
            }

            // When the current focus is at the end, the next focus should wrap around.
            int currentIndex = nodesInEffectiveOrder.IndexOf(currentFocus);
            FocusNode nextFocus = currentIndex >= 0 && currentIndex + 1 < nodesInEffectiveOrder.Count
                ? nodesInEffectiveOrder[currentIndex + 1]
                : nodesInEffectiveOrder[0];
            RadioClient<T> radioToSelect = _radios.First(radio => ReferenceEquals(radio.FocusNode, nextFocus));
            OnChanged(radioToSelect.RadioValue);
            nextFocus.RequestFocus();
        }

        public override Widget Build(BuildContext context)
        {
            DebugScheduleSingleSelectionCheck();

            return new Semantics(
                container: true,
                role: SemanticsRole.RadioGroup,
                child: new Shortcuts(
                    manager: _radioGroupShortcutManager,
                    child: new FocusTraversalGroup(
                        policy: new SkipUnselectedRadioPolicy(_radios, Widget.GroupValue),
                        child: new RadioGroupStateScope<T>(
                            registry: this,
                            groupValue: Widget.GroupValue,
                            child: Widget.Child))));
        }

        private static bool IsSelected(RadioClient<T> radio, T? groupValue) =>
            EqualityComparer<T?>.Default.Equals(radio.RadioValue, groupValue);

        private sealed class RadioGroupShortcutManager : ShortcutManager
        {
            private readonly RadioGroupState _state;

            public RadioGroupShortcutManager(
                IReadOnlyDictionary<ShortcutActivator, Intent> shortcuts,
                RadioGroupState state) : base(shortcuts)
            {
                _state = state;
            }

            public override KeyEventResult HandleKeypress(BuildContext context, KeyEvent @event)
            {
                bool radioHasFocus = _state._radios.Any(radio => radio.FocusNode.HasFocus);
                // Ignore the event if no radio is focused. This prevents this handler from unintentionally
                // consuming an event meant for a non-radio widget that currently has focus.
                return radioHasFocus ? base.HandleKeypress(context, @event) : KeyEventResult.Ignored;
            }
        }

        private sealed class SkipUnselectedRadioPolicy : ReadingOrderTraversalPolicy
        {
            private readonly IReadOnlyCollection<RadioClient<T>> _radios;
            private readonly T? _groupValue;

            public SkipUnselectedRadioPolicy(
                IReadOnlyCollection<RadioClient<T>> radios,
                T? groupValue)
            {
                _radios = radios;
                _groupValue = groupValue;
            }

            public override IEnumerable<FocusNode> SortDescendants(
                IEnumerable<FocusNode> descendants,
                FocusNode currentNode)
            {
                List<FocusNode> nodesInReadingOrder =
                    base.SortDescendants(descendants, currentNode).ToList();
                RadioClient<T>? selected = _radios.FirstOrDefault(radio => IsSelected(radio, _groupValue));

                if (selected == null)
                {
                    var radiosByFocusNode = _radios.ToDictionary(radio => radio.FocusNode);
                    foreach (FocusNode node in nodesInReadingOrder)
                    {
                        if (radiosByFocusNode.TryGetValue(node, out selected))
                        {
                            break;
                        }
                    }
                }

                if (selected == null)
                {
                    return nodesInReadingOrder;
                }

                var nodesToSkip = _radios
                    .Where(radio => !ReferenceEquals(selected, radio)
                                    && !ReferenceEquals(radio.FocusNode, currentNode))
                    .Select(radio => radio.FocusNode)
                    .ToHashSet();
                return base.SortDescendants(
                    descendants.Where(node => !nodesToSkip.Contains(node)),
                    currentNode);
            }
        }
    }
}

/// <summary>
/// An interface for registering a group of radios: <see cref="RadioGroup{T}"/> implements it and hands it to its
/// descendant radios.
/// </summary>
public interface RadioGroupRegistry<T>
{
    /// <summary>The group value.</summary>
    T? GroupValue { get; }

    /// <summary>Registers a radio client.</summary>
    void RegisterClient(RadioClient<T> radio);

    /// <summary>Unregisters a radio client.</summary>
    void UnregisterClient(RadioClient<T> radio);

    /// <summary>The callback when the value changes.</summary>
    Action<T?> OnChanged { get; }
}

public interface RadioClient<T>
{
    bool Tristate { get; }

    T RadioValue { get; }

    bool Enabled { get; }

    FocusNode FocusNode { get; }
}

internal sealed class RadioGroupStateScope<T> : InheritedWidget
{
    public RadioGroupStateScope(
        RadioGroupRegistry<T> registry,
        T? groupValue,
        Widget child) : base(child)
    {
        Registry = registry;
        GroupValue = groupValue;
    }

    public RadioGroupRegistry<T> Registry { get; }

    public T? GroupValue { get; }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        var oldScope = (RadioGroupStateScope<T>)oldWidget;
        return !ReferenceEquals(oldScope.Registry, Registry)
               || !EqualityComparer<T?>.Default.Equals(oldScope.GroupValue, GroupValue);
    }
}
