using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: the helper libraries of Flutter's own tests, one member per Dart declaration:
//   flutter/packages/flutter/test/widgets/button_tester.dart
//   flutter/packages/flutter/test/widgets/checkbox_tester.dart
//   flutter/packages/flutter/test/widgets/radio_tester.dart
//   flutter/packages/flutter/test/widgets/radio_group_tester.dart
//   flutter/packages/flutter/test/widgets/slider_tester.dart

namespace Plumix.Tests;

internal static partial class DartTestKit
{
    internal sealed class TestCheckbox : StatelessWidget
    {
        public bool? Value { get; }

        public Action<bool?>? OnChanged { get; }

        public bool Tristate { get; }

        private static double _tapTargetSize = 48.0;

        private static double _boxSize = 18.0;

        public TestCheckbox(bool? value, Action<bool?>? onChanged, Key? key = null,
            bool tristate = false) : base(key: key)
        {
            Value = value;
            OnChanged = onChanged;
            Tristate = tristate;
        }

        private bool Enabled => OnChanged != null;

        private void HandleTap()
        {
            if (!Enabled)
            {
                return;
            }
            switch (Value)
            {
                case false:
                {
                    OnChanged!(true);
                    break;
                }
                case true:
                {
                    OnChanged!(Tristate ? null : false);
                    break;
                }
                case null:
                {
                    OnChanged!(false);
                    break;
                }
            }
        }

        public override Widget Build(BuildContext context)
        {
            return new GestureDetector(
                behavior: HitTestBehavior.Opaque,
                onTap: Enabled ? HandleTap : null,
                child: new Semantics(
                    @checked: Value ?? false,
                    mixed: Tristate && Value == null,
                    enabled: Enabled,
                    child: new SizedBox(
                        width: _tapTargetSize,
                        height: _tapTargetSize,
                        child: new Center(child: new SizedBox(
                            width: _boxSize,
                            height: _boxSize,
                            child: new DecoratedBox(decoration: new BoxDecoration(
                                Border: Border.All(),
                                Color: Value ?? false ? new Color(0xFF000000) : new Color(0xFFFFFFFF))))))));
        }
    }

    internal sealed class TestRadio<T> : StatefulWidget
    {
        public T Value { get; }

        public FocusNode? FocusNode { get; }

        public bool Enabled { get; }

        public TestRadio(T value, Key? key = null, FocusNode? focusNode = null, bool enabled = true) : base(key: key)
        {
            Value = value;
            FocusNode = focusNode;
            Enabled = enabled;
        }

        public override State CreateState() => new TestRadioState<T>();
    }

    internal sealed class TestRadioState<T> : State<TestRadio<T>>
    {
        private FocusNode? _internalFocusNode;

        private FocusNode EffectiveFocusNode => Widget.FocusNode ?? (_internalFocusNode ??= new FocusNode());

        public override void Dispose()
        {
            _internalFocusNode?.Dispose();
            base.Dispose();
        }

        public override Widget Build(BuildContext context)
        {
            return new RawRadio<T>(
                value: Widget.Value,
                mouseCursor: WidgetStateProperty<MouseCursor>.All(SystemMouseCursors.Click),
                toggleable: false,
                focusNode: EffectiveFocusNode,
                autofocus: false,
                groupRegistry: Widget.Enabled ? RadioGroup<T>.MaybeOf(context) : null,
                enabled: Widget.Enabled,
                builder: (context, state) => new SizedBox(
                    width: 18.0,
                    height: 18.0,
                    child: new Center(child: new Container(
                        width: 10.0,
                        height: 10.0,
                        decoration: new BoxDecoration(
                            Shape: BoxShape.Circle,
                            Color: state.Value ?? false ? new Color(0xFF000000) : new Color(0x00000000))))));
        }
    }

    internal sealed class TestRadioGroup<T> : StatefulWidget
    {
        public Widget Child { get; }

        public TestRadioGroup(Widget child, Key? key = null) : base(key: key)
        {
            Child = child;
        }

        public override State CreateState() => new TestRadioGroupState<T>();
    }

    internal sealed class TestRadioGroupState<T> : State<TestRadioGroup<T>>
    {
        public T? GroupValue { get; set; }

        public override Widget Build(BuildContext context)
        {
            return new RadioGroup<T>(
                onChanged: newValue => SetState(() => GroupValue = newValue),
                groupValue: GroupValue,
                child: Widget.Child);
        }
    }

    internal sealed class TestSlider : StatelessWidget
    {
        public double Value { get; }

        public Action<double> OnChanged { get; }

        public TestSlider(double value, Action<double> onChanged, Key? key = null) : base(key: key)
        {
            Value = value;
            OnChanged = onChanged;
        }

        public override Widget Build(BuildContext context)
        {
            return new Semantics(
                value: $"{(int)Math.Round((Value * 100.0))}%",
                increasedValue: $"{(int)Math.Round((Math.Clamp((Value + 0.1), 0.0, 1.0) * 100.0))}%",
                decreasedValue: $"{(int)Math.Round((Math.Clamp((Value - 0.1), 0.0, 1.0) * 100.0))}%",
                onIncrease: () => OnChanged(Math.Clamp((Value + 0.1), 0.0, 1.0)),
                onDecrease: () => OnChanged(Math.Clamp((Value - 0.1), 0.0, 1.0)),
                child: new SizedBox(width: 200.0, height: 36.0));
        }
    }
}
