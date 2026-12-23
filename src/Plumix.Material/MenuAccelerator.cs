using System.Globalization;
using System.Text.RegularExpressions;
using Plumix.Foundation;
using Plumix.Painting;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/menu_anchor.dart

public delegate Widget MenuAcceleratorChildBuilder(BuildContext context, string label, int index);

public class MenuAcceleratorCallbackBinding : InheritedWidget
{
    public MenuAcceleratorCallbackBinding(
        Widget child,
        Action? onInvoke = null,
        bool hasSubmenu = false,
        Key? key = null) : base(child, key)
    {
        OnInvoke = onInvoke;
        HasSubmenu = hasSubmenu;
    }

    public Action? OnInvoke { get; }

    public bool HasSubmenu { get; }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        var oldBinding = (MenuAcceleratorCallbackBinding)oldWidget;
        return !Equals(oldBinding.OnInvoke, OnInvoke) || oldBinding.HasSubmenu != HasSubmenu;
    }

    public static MenuAcceleratorCallbackBinding? MaybeOf(BuildContext context)
    {
        return context.DependOnInheritedWidgetOfExactType<MenuAcceleratorCallbackBinding>();
    }

    public static MenuAcceleratorCallbackBinding Of(BuildContext context)
    {
        MenuAcceleratorCallbackBinding? result = MaybeOf(context);
        if (Constants.KDebugMode && result is null)
        {
            throw new FlutterError(
                "MenuAcceleratorWrapper.of() was called with a context that does not "
                + "contain a MenuAcceleratorWrapper in the given context.\n"
                + "No MenuAcceleratorWrapper ancestor could be found in the context that "
                + "was passed to MenuAcceleratorWrapper.of(). This can happen because "
                + "you are using a widget that looks for a MenuAcceleratorWrapper "
                + "ancestor, and do not have a MenuAcceleratorWrapper widget ancestor.\n"
                + "The context used was:\n"
                + $"  {context}");
        }

        return result!;
    }
}

public class MenuAcceleratorLabel : StatefulWidget
{
    public MenuAcceleratorLabel(
        string label,
        MenuAcceleratorChildBuilder? builder = null,
        Key? key = null) : base(key)
    {
        Label = label ?? throw new ArgumentNullException(nameof(label));
        Builder = builder ?? DefaultLabelBuilder;
    }

    public string Label { get; }

    public MenuAcceleratorChildBuilder Builder { get; }

    public string DisplayLabel => StripAcceleratorMarkers(Label);

    /// <summary>Whether <see cref="Label"/> contains an accelerator marker.</summary>
    public bool HasAccelerator => Regex.IsMatch(Label, @"&(?!([&\s]|$))");

    public override State CreateState() => new MenuAcceleratorLabelState();

    public static Widget DefaultLabelBuilder(BuildContext context, string label, int index)
    {
        if (index < 0)
        {
            return new Text(label);
        }

        IReadOnlyList<string> characters = GetTextElements(label);
        TextStyle defaultStyle = DefaultTextStyle.Of(context).Style;
        var children = new List<InlineSpan>(3);
        if (index > 0)
        {
            children.Add(new TextSpan(
                text: string.Concat(characters.Take(index)),
                style: defaultStyle));
        }

        children.Add(new TextSpan(
            text: characters[index],
            style: defaultStyle.CopyWith(decoration: TextDecoration.Underline)));

        if (index < characters.Count - 1)
        {
            children.Add(new TextSpan(
                text: string.Concat(characters.Skip(index + 1)),
                style: defaultStyle));
        }

        return new RichText(new TextSpan(children: children));
    }

    public static string StripAcceleratorMarkers(string label, Action<int>? setIndex = null)
    {
        ArgumentNullException.ThrowIfNull(label);
        IReadOnlyList<string> characters = GetTextElements(label);
        var displayLabel = new System.Text.StringBuilder(label.Length);
        int quotedAmpersands = 0;
        int acceleratorIndex = -1;
        bool lastWasAmpersand = false;

        for (int index = 0; index < characters.Count; index++)
        {
            string character = characters[index];
            if (lastWasAmpersand)
            {
                lastWasAmpersand = false;
                displayLabel.Append(character);
                continue;
            }

            if (!string.Equals(character, "&", StringComparison.Ordinal))
            {
                displayLabel.Append(character);
                continue;
            }

            if (index == characters.Count - 1)
            {
                break;
            }

            lastWasAmpersand = true;
            string acceleratorCharacter = characters[index + 1];
            if (acceleratorIndex == -1
                && !string.Equals(acceleratorCharacter, "&", StringComparison.Ordinal)
                && !string.IsNullOrWhiteSpace(acceleratorCharacter))
            {
                acceleratorIndex = index - quotedAmpersands;
            }

            quotedAmpersands++;
        }

        setIndex?.Invoke(acceleratorIndex);
        return displayLabel.ToString();
    }

    /// <summary>
    /// Dart's `_platformSupportsAccelerators`. On iOS and macOS, pressing the Option key (a.k.a. the Alt key)
    /// causes a different set of characters to be generated, and the native menus don't support accelerators
    /// anyhow, so accelerators are disabled on these platforms.
    /// </summary>
    internal static bool PlatformSupportsAccelerators =>
        PlatformDefaults.TargetPlatform is not (TargetPlatform.IOS or TargetPlatform.MacOS);

    internal static IReadOnlyList<string> GetTextElements(string value)
    {
        var result = new List<string>();
        TextElementEnumerator enumerator = StringInfo.GetTextElementEnumerator(value);
        while (enumerator.MoveNext())
        {
            result.Add(enumerator.GetTextElement());
        }

        return result;
    }

    public override string ToString() => $"{nameof(MenuAcceleratorLabel)}(\"{Label}\")";

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new StringProperty("label", Label));
    }
}

internal sealed class MenuAcceleratorLabelState : State<MenuAcceleratorLabel>
{
    private string _displayLabel = null!;
    private int _acceleratorIndex = -1;
    private MenuAcceleratorCallbackBinding? _binding;
    private MenuController? _menuController;
    private ShortcutRegistry? _shortcutRegistry;
    private ShortcutRegistryEntry? _shortcutRegistryEntry;
    private bool _showAccelerators;

    public override void InitState()
    {
        base.InitState();
        if (MenuAcceleratorLabel.PlatformSupportsAccelerators)
        {
            _showAccelerators = AltIsPressed();
            HardwareKeyboard.Instance.AddHandler(ListenToKeyEvent);
        }

        UpdateDisplayLabel();
    }

    public override void Dispose()
    {
        DebugAssertions.Assert(MenuAcceleratorLabel.PlatformSupportsAccelerators || _shortcutRegistryEntry is null);
        _displayLabel = string.Empty;
        if (MenuAcceleratorLabel.PlatformSupportsAccelerators)
        {
            _shortcutRegistryEntry?.Dispose();
            _shortcutRegistryEntry = null;
            _shortcutRegistry = null;
            _menuController = null;
            HardwareKeyboard.Instance.RemoveHandler(ListenToKeyEvent);
        }

        base.Dispose();
    }

    public override void DidChangeDependencies()
    {
        base.DidChangeDependencies();
        if (!MenuAcceleratorLabel.PlatformSupportsAccelerators)
        {
            return;
        }

        _binding = MenuAcceleratorCallbackBinding.MaybeOf(Context);
        _menuController = MenuController.MaybeOf(Context);
        _shortcutRegistry = ShortcutRegistry.MaybeOf(Context);
        UpdateAcceleratorShortcut();
    }

    public override void DidUpdateWidget(MenuAcceleratorLabel oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        if (Widget.Label != oldWidget.Label)
        {
            UpdateDisplayLabel();
        }
    }

    private static bool AltIsPressed() => HardwareKeyboard.Instance.LogicalKeysPressed.Overlaps(
    [
        LogicalKeyboardKey.AltLeft,
        LogicalKeyboardKey.AltRight,
        LogicalKeyboardKey.Alt,
    ]);

    private bool ListenToKeyEvent(KeyEvent keyEvent)
    {
        DebugAssertions.Assert(MenuAcceleratorLabel.PlatformSupportsAccelerators);
        SetState(() =>
        {
            _showAccelerators = AltIsPressed();
            UpdateAcceleratorShortcut();
        });

        // Just listening, so it doesn't ever handle a key.
        return false;
    }

    private void UpdateAcceleratorShortcut()
    {
        DebugAssertions.Assert(MenuAcceleratorLabel.PlatformSupportsAccelerators);
        _shortcutRegistryEntry?.Dispose();
        _shortcutRegistryEntry = null;

        // Before registering an accelerator as a shortcut it should meet these conditions:
        // 1) Is showing accelerators (i.e. Alt key is down).
        // 2) Has an accelerator marker in the label.
        // 3) Has an associated action callback for the label (from the MenuAcceleratorCallbackBinding).
        // 4) Is part of an anchor that either doesn't have a submenu, or doesn't have any submenus currently open
        //    (only the "deepest" open menu should have accelerator shortcuts registered).
        if (_showAccelerators
            && _acceleratorIndex != -1
            && _binding?.OnInvoke is not null
            && (!_binding.HasSubmenu || !(_menuController?.IsOpen ?? false)))
        {
            string acceleratorCharacter = _displayLabel[_acceleratorIndex].ToString().ToLowerInvariant();
            _shortcutRegistryEntry = _shortcutRegistry?.AddAll(
                new Dictionary<ShortcutActivator, Intent>
                {
                    [new CharacterActivator(acceleratorCharacter, alt: true)] =
                        new VoidCallbackIntent(_binding.OnInvoke),
                });
        }
    }

    private void UpdateDisplayLabel()
    {
        _displayLabel = MenuAcceleratorLabel.StripAcceleratorMarkers(
            Widget.Label,
            setIndex: index => _acceleratorIndex = index);
    }

    public override Widget Build(BuildContext context)
    {
        int index = _showAccelerators ? _acceleratorIndex : -1;
        return Widget.Builder(context, _displayLabel, index);
    }
}
