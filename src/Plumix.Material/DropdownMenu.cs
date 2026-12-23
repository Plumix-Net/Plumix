using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/dropdown_menu.dart

public delegate IReadOnlyList<DropdownMenuEntry<T>> DropdownMenuFilterCallback<T>(
    IReadOnlyList<DropdownMenuEntry<T>> entries,
    string filter);

public delegate int? DropdownMenuSearchCallback<T>(
    IReadOnlyList<DropdownMenuEntry<T>> entries,
    string query);

public delegate InputDecoration DropdownMenuDecorationBuilder(
    BuildContext context,
    MenuController controller);

/// <summary>Defines a <see cref="DropdownMenu{T}"/> menu entry.</summary>
public class DropdownMenuEntry<T>
{
    public DropdownMenuEntry(
        T value,
        string label,
        Widget? labelWidget = null,
        Widget? leadingIcon = null,
        Widget? trailingIcon = null,
        bool enabled = true,
        ButtonStyle? style = null)
    {
        Value = value;
        Label = label ?? throw new ArgumentNullException(nameof(label));
        LabelWidget = labelWidget;
        LeadingIcon = leadingIcon;
        TrailingIcon = trailingIcon;
        Enabled = enabled;
        Style = style;
    }

    public T Value { get; }
    public string Label { get; }
    public Widget? LabelWidget { get; }
    public Widget? LeadingIcon { get; }
    public Widget? TrailingIcon { get; }
    public bool Enabled { get; }
    public ButtonStyle? Style { get; }
}

/// <summary>Defines which menus a <see cref="DropdownMenu{T}"/> selection closes.</summary>
public enum DropdownMenuCloseBehavior
{
    /// <summary>Closes every open menu in the widget tree.</summary>
    All,

    /// <summary>Closes only this dropdown menu.</summary>
    Self,

    /// <summary>Closes nothing.</summary>
    None,
}

internal sealed class ArrowUpIntent : Intent;

internal sealed class ArrowDownIntent : Intent;

internal sealed class EnterIntent : Intent;

/// <summary>
/// A dropdown menu that can be opened from a <see cref="TextField"/>. The selected menu item is
/// displayed in that field, which allows the user to filter and search the entries.
/// </summary>
public class DropdownMenu<T> : StatefulWidget
{
    public DropdownMenu(
        IReadOnlyList<DropdownMenuEntry<T>> dropdownMenuEntries,
        bool enabled = true,
        double? width = null,
        double? menuHeight = null,
        Widget? leadingIcon = null,
        Widget? trailingIcon = null,
        bool showTrailingIcon = true,
        FocusNode? trailingIconFocusNode = null,
        Widget? label = null,
        string? hintText = null,
        string? helperText = null,
        string? errorText = null,
        Widget? selectedTrailingIcon = null,
        bool enableFilter = false,
        bool enableSearch = true,
        TextInputType? keyboardType = null,
        TextStyle? textStyle = null,
        TextAlign textAlign = TextAlign.Start,
        InputDecorationThemeData? inputDecorationTheme = null,
        DropdownMenuDecorationBuilder? decorationBuilder = null,
        MenuStyle? menuStyle = null,
        TextEditingController? controller = null,
        T? initialSelection = default,
        Action<T?>? onSelected = null,
        FocusNode? focusNode = null,
        bool? requestFocusOnTap = null,
        bool selectOnly = false,
        EdgeInsetsGeometry? expandedInsets = null,
        DropdownMenuFilterCallback<T>? filterCallback = null,
        DropdownMenuSearchCallback<T>? searchCallback = null,
        Offset? alignmentOffset = null,
        IReadOnlyList<TextInputFormatter>? inputFormatters = null,
        DropdownMenuCloseBehavior closeBehavior = DropdownMenuCloseBehavior.All,
        int? maxLines = 1,
        TextInputAction? textInputAction = null,
        double? cursorHeight = null,
        string? restorationId = null,
        MenuController? menuController = null,
        EdgeInsets? scrollPadding = null,
        Key? key = null) : base(key)
    {
        if (dropdownMenuEntries is null) throw new ArgumentNullException(nameof(dropdownMenuEntries));
        if (filterCallback is not null && !enableFilter)
            throw new ArgumentException("filterCallback requires enableFilter=true.", nameof(filterCallback));
        if (trailingIconFocusNode is not null && !showTrailingIcon)
        {
            throw new ArgumentException(
                "trailingIconFocusNode requires showTrailingIcon=true.",
                nameof(trailingIconFocusNode));
        }
        if (decorationBuilder is not null
            && (label is not null || hintText is not null || helperText is not null || errorText is not null))
        {
            throw new ArgumentException(
                "label/hintText/helperText/errorText must be supplied by decorationBuilder when it is set.",
                nameof(decorationBuilder));
        }

        DropdownMenuEntries = dropdownMenuEntries;
        Enabled = enabled;
        Width = width;
        MenuHeight = menuHeight;
        LeadingIcon = leadingIcon;
        TrailingIcon = trailingIcon;
        ShowTrailingIcon = showTrailingIcon;
        TrailingIconFocusNode = trailingIconFocusNode;
        Label = label;
        HintText = hintText;
        HelperText = helperText;
        ErrorText = errorText;
        SelectedTrailingIcon = selectedTrailingIcon;
        EnableFilter = enableFilter;
        EnableSearch = enableSearch;
        KeyboardType = keyboardType;
        TextStyle = textStyle;
        TextAlign = textAlign;
        InputDecorationTheme = inputDecorationTheme;
        DecorationBuilder = decorationBuilder;
        MenuStyle = menuStyle;
        Controller = controller;
        InitialSelection = initialSelection;
        OnSelected = onSelected;
        FocusNode = focusNode;
        RequestFocusOnTap = requestFocusOnTap;
        SelectOnly = selectOnly;
        ExpandedInsets = expandedInsets;
        FilterCallback = filterCallback;
        SearchCallback = searchCallback;
        AlignmentOffset = alignmentOffset;
        InputFormatters = inputFormatters;
        CloseBehavior = closeBehavior;
        MaxLines = maxLines;
        TextInputAction = textInputAction;
        CursorHeight = cursorHeight;
        RestorationId = restorationId;
        MenuController = menuController;
        ScrollPadding = scrollPadding ?? EdgeInsets.All(20);
    }

    public IReadOnlyList<DropdownMenuEntry<T>> DropdownMenuEntries { get; }
    public bool Enabled { get; }
    public double? Width { get; }
    public double? MenuHeight { get; }
    public Widget? LeadingIcon { get; }
    public Widget? TrailingIcon { get; }
    public bool ShowTrailingIcon { get; }
    public FocusNode? TrailingIconFocusNode { get; }
    public Widget? Label { get; }
    public string? HintText { get; }
    public string? HelperText { get; }
    public string? ErrorText { get; }
    public Widget? SelectedTrailingIcon { get; }
    public bool EnableFilter { get; }
    public bool EnableSearch { get; }
    public TextInputType? KeyboardType { get; }
    public TextStyle? TextStyle { get; }
    public TextAlign TextAlign { get; }
    public InputDecorationThemeData? InputDecorationTheme { get; }
    public DropdownMenuDecorationBuilder? DecorationBuilder { get; }
    public MenuStyle? MenuStyle { get; }
    public TextEditingController? Controller { get; }
    public T? InitialSelection { get; }
    public Action<T?>? OnSelected { get; }
    public FocusNode? FocusNode { get; }
    public bool? RequestFocusOnTap { get; }
    public bool SelectOnly { get; }
    public EdgeInsetsGeometry? ExpandedInsets { get; }
    public DropdownMenuFilterCallback<T>? FilterCallback { get; }
    public DropdownMenuSearchCallback<T>? SearchCallback { get; }
    public Offset? AlignmentOffset { get; }
    public IReadOnlyList<TextInputFormatter>? InputFormatters { get; }
    public DropdownMenuCloseBehavior CloseBehavior { get; }
    public int? MaxLines { get; }
    public TextInputAction? TextInputAction { get; }
    public double? CursorHeight { get; }
    public string? RestorationId { get; }
    public MenuController? MenuController { get; }
    public EdgeInsets ScrollPadding { get; }

    public override State CreateState() => new DropdownMenuState<T>();
}

internal sealed class DropdownMenuState<T> : State<DropdownMenu<T>>
{
    private static readonly IReadOnlyDictionary<ShortcutActivator, Intent> EditableShortcuts =
        new Dictionary<ShortcutActivator, Intent>
        {
            [new SingleActivator(LogicalKeyboardKey.ArrowLeft)] =
                new ExtendSelectionByCharacterIntent(forward: false, collapseSelection: true),
            [new SingleActivator(LogicalKeyboardKey.ArrowRight)] =
                new ExtendSelectionByCharacterIntent(forward: true, collapseSelection: true),
            [new SingleActivator(LogicalKeyboardKey.ArrowUp)] = new ArrowUpIntent(),
            [new SingleActivator(LogicalKeyboardKey.ArrowDown)] = new ArrowDownIntent(),
        };

    private static readonly IReadOnlyDictionary<ShortcutActivator, Intent> SelectOnlyShortcuts =
        new Dictionary<ShortcutActivator, Intent>
        {
            [new SingleActivator(LogicalKeyboardKey.ArrowUp)] = new ArrowUpIntent(),
            [new SingleActivator(LogicalKeyboardKey.ArrowDown)] = new ArrowDownIntent(),
            [new SingleActivator(LogicalKeyboardKey.Enter)] = new EnterIntent(),
        };

    private readonly GlobalKey _anchorKey = new GlobalObjectKey<State>(new object());
    private readonly GlobalKey _leadingKey = new GlobalObjectKey<State>(new object());
    private readonly FocusNode _internalFocusNode = new();
    private bool? _focusNodeCanRequestFocus;
    private List<GlobalKey> _buttonItemKeys = [];
    private MenuController _controller = null!;
    private bool _enableFilter;
    private bool _enableSearch;
    private IReadOnlyList<DropdownMenuEntry<T>> _filteredEntries = [];
    private IReadOnlyList<Widget>? _initialMenu;
    private int? _currentHighlight;
    private double? _leadingPadding;
    private bool _menuHasEnabledItem;
    private TextEditingController? _localTextEditingController;
    private WidgetStatesController? _highlightedItemStatesController;
    private FocusNode? _localTrailingIconButtonFocusNode;

    private TextEditingController EffectiveTextEditingController =>
        Widget.Controller ?? (_localTextEditingController ??= new TextEditingController());

    private FocusNode TrailingIconButtonFocusNode =>
        Widget.TrailingIconFocusNode ?? (_localTrailingIconButtonFocusNode ??= new FocusNode());

    /// <summary>The highlighted entry index; exposed for parity tests only.</summary>
    internal int? DebugCurrentHighlight => _currentHighlight;

    /// <summary>The entries the menu is currently showing; exposed for parity tests only.</summary>
    internal IReadOnlyList<DropdownMenuEntry<T>> DebugFilteredEntries => _filteredEntries;

    /// <summary>Flutter's `_DropdownMenuState.selectOnly`.</summary>
    private bool SelectOnly => Widget.SelectOnly;

    /// <summary>Flutter's `_DropdownMenuState.isButton`.</summary>
    private bool IsButton => !CanRequestFocus() || SelectOnly;

    public override void InitState()
    {
        base.InitState();
        _focusNodeCanRequestFocus = Widget.FocusNode?.CanRequestFocus;
        _enableSearch = Widget.EnableSearch;
        _filteredEntries = Widget.DropdownMenuEntries;
        _buttonItemKeys = CreateButtonItemKeys(_filteredEntries.Count);
        _menuHasEnabledItem = _filteredEntries.Any(entry => entry.Enabled);

        int index = IndexOfValue(_filteredEntries, Widget.InitialSelection);
        if (index != -1)
        {
            string label = _filteredEntries[index].Label;
            EffectiveTextEditingController.Value = new TextEditingValue(label, TextSelection.Collapsed(label.Length));
        }

        RefreshLeadingPadding();
        _controller = Widget.MenuController ?? new MenuController();
    }

    public override void Dispose()
    {
        _localTextEditingController?.Dispose();
        _localTextEditingController = null;
        _internalFocusNode.Dispose();
        _localTrailingIconButtonFocusNode?.Dispose();
        _localTrailingIconButtonFocusNode = null;
        _highlightedItemStatesController?.Dispose();
        base.Dispose();
    }

    public override void DidUpdateWidget(DropdownMenu<T> oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        if (!ReferenceEquals(oldWidget.Controller, Widget.Controller))
        {
            _localTextEditingController?.Dispose();
            _localTextEditingController = null;
        }

        if (oldWidget.EnableFilter != Widget.EnableFilter && !Widget.EnableFilter)
        {
            _enableFilter = false;
        }

        if (oldWidget.EnableSearch != Widget.EnableSearch && !Widget.EnableSearch)
        {
            _enableSearch = Widget.EnableSearch;
            _currentHighlight = null;
        }

        if (!ReferenceEquals(oldWidget.DropdownMenuEntries, Widget.DropdownMenuEntries))
        {
            _currentHighlight = null;
            _filteredEntries = Widget.DropdownMenuEntries;
            _buttonItemKeys = CreateButtonItemKeys(_filteredEntries.Count);
            _menuHasEnabledItem = _filteredEntries.Any(entry => entry.Enabled);
        }

        if (!ReferenceEquals(oldWidget.LeadingIcon, Widget.LeadingIcon))
        {
            RefreshLeadingPadding();
        }

        if (!EqualityComparer<T?>.Default.Equals(oldWidget.InitialSelection, Widget.InitialSelection))
        {
            int index = IndexOfValue(_filteredEntries, Widget.InitialSelection);
            if (index != -1)
            {
                string label = _filteredEntries[index].Label;
                EffectiveTextEditingController.Value =
                    new TextEditingValue(label, TextSelection.Collapsed(label.Length));
            }
        }

        if (!ReferenceEquals(oldWidget.MenuController, Widget.MenuController))
        {
            _controller = Widget.MenuController ?? new MenuController();
        }

        if (!ReferenceEquals(Widget.FocusNode, oldWidget.FocusNode))
        {
            _focusNodeCanRequestFocus = Widget.FocusNode?.CanRequestFocus;
        }

        if (oldWidget.Enabled && !Widget.Enabled)
        {
            _focusNodeCanRequestFocus = Widget.FocusNode?.CanRequestFocus;
        }

        if (!oldWidget.Enabled && Widget.Enabled)
        {
            if (Widget.FocusNode != null && _focusNodeCanRequestFocus != null)
            {
                Widget.FocusNode.CanRequestFocus = _focusNodeCanRequestFocus.Value;
            }
        }
    }

    /// <summary>Flutter's `_DropdownMenuState.canRequestFocus`.</summary>
    private bool CanRequestFocus()
    {
        if (Widget.FocusNode is { } node) return node.CanRequestFocus;
        if (Widget.RequestFocusOnTap is { } requested) return requested;
        return Theme.Of(Context).Platform switch
        {
            TargetPlatform.IOS or TargetPlatform.Android or TargetPlatform.Fuchsia => false,
            _ => true,
        };
    }

    private static List<GlobalKey> CreateButtonItemKeys(int count)
    {
        var keys = new List<GlobalKey>(count);
        for (int i = 0; i < count; i++) keys.Add(new GlobalObjectKey<State>(new object()));
        return keys;
    }

    private static int IndexOfValue(IReadOnlyList<DropdownMenuEntry<T>> entries, T? value)
    {
        for (int i = 0; i < entries.Count; i++)
        {
            if (EqualityComparer<T?>.Default.Equals(entries[i].Value, value)) return i;
        }

        return -1;
    }

    private static double? GetWidth(GlobalKey key)
    {
        if (key.CurrentContext is not { } context) return null;
        return context.FindRenderObject() is RenderBox { HasSize: true } box ? box.Size.Width : null;
    }

    private void RefreshLeadingPadding()
    {
        SchedulerBinding.Instance.AddPostFrameCallback(timestamp =>
        {
            if (!Mounted) return;
            SetState(() => _leadingPadding = GetWidth(_leadingKey));
        }, debugLabel: "DropdownMenu.refreshLeadingPadding");
    }

    private void ScrollToHighlight()
    {
        SchedulerBinding.Instance.AddPostFrameCallback(timestamp =>
        {
            if (_buttonItemKeys[_currentHighlight!.Value].CurrentContext is { } highlightContext)
            {
                _ = Scrollable.Of(highlightContext).Position.EnsureVisible(highlightContext.FindRenderObject()!);
            }
        }, debugLabel: "DropdownMenu.scrollToHighlight");
    }

    private static IReadOnlyList<DropdownMenuEntry<T>> Filter(
        IReadOnlyList<DropdownMenuEntry<T>> entries,
        TextEditingController controller)
    {
        string filterText = controller.Text.ToLowerInvariant();
        return entries.Where(entry => entry.Label.ToLowerInvariant().Contains(filterText, StringComparison.Ordinal))
            .ToList();
    }

    private bool ShouldUpdateCurrentHighlight(IReadOnlyList<DropdownMenuEntry<T>> entries)
    {
        string searchText = EffectiveTextEditingController.Value.Text.ToLowerInvariant();
        if (searchText.Length == 0) return true;
        if (_currentHighlight is not { } highlight || highlight >= entries.Count) return true;
        // Keep the current highlight when it still matches the search text.
        return !entries[highlight].Label.ToLowerInvariant().Contains(searchText, StringComparison.Ordinal);
    }

    private static int? Search(IReadOnlyList<DropdownMenuEntry<T>> entries, TextEditingController controller)
    {
        string searchText = controller.Value.Text.ToLowerInvariant();
        if (searchText.Length == 0) return null;
        for (int i = 0; i < entries.Count; i++)
        {
            if (entries[i].Label.ToLowerInvariant().Contains(searchText, StringComparison.Ordinal)) return i;
        }

        return null;
    }

    private List<Widget> BuildButtons(
        IReadOnlyList<DropdownMenuEntry<T>> filteredEntries,
        TextDirection textDirection,
        int? focusedIndex = null,
        bool enableScrollToHighlight = true,
        bool excludeSemantics = false,
        bool useMaterial3 = true)
    {
        var result = new List<Widget>(filteredEntries.Count);
        double effectiveInputStartGap = useMaterial3 ? DropdownMenuMetrics.InputStartGap : 0.0;
        for (int i = 0; i < filteredEntries.Count; i++)
        {
            var entry = filteredEntries[i];
            int index = i;

            // The leading padding is the width of the field's leading icon, so the entry labels line
            // up with the field text; entries with their own leading icon keep the default padding.
            double padding = entry.LeadingIcon is null
                ? _leadingPadding ?? DropdownMenuMetrics.DefaultHorizontalPadding
                : DropdownMenuMetrics.DefaultHorizontalPadding;
            ButtonStyle effectiveStyle = entry.Style
                ?? MenuItemButton.StyleFrom(padding: EdgeInsetsGeometry.Directional(
                    start: padding,
                    end: DropdownMenuMetrics.DefaultHorizontalPadding));

            var themeStyle = MenuButtonTheme.Of(Context).Style;
            var effectiveForegroundColor = entry.Style?.ForegroundColor ?? themeStyle?.ForegroundColor;
            var effectiveIconColor = entry.Style?.IconColor ?? themeStyle?.IconColor;
            var effectiveOverlayColor = entry.Style?.OverlayColor ?? themeStyle?.OverlayColor;
            var effectiveBackgroundColor = entry.Style?.BackgroundColor ?? themeStyle?.BackgroundColor;

            bool entryIsSelected = entry.Enabled && index == focusedIndex;
            if (entryIsSelected)
            {
                // Dart recreates the controller so the highlighted item reports `focused` without
                // owning real focus (focus stays on the text field).
                _highlightedItemStatesController?.Dispose();
                _highlightedItemStatesController = new WidgetStatesController([WidgetState.Focused]);

                var defaultStyle = new MenuItemButton().DefaultStyleOf(Context);

                // Dart's local `resolveFocusedColor`.
                static Color? ResolveFocusedColor(IWidgetStateProperty<Color?>? colorStateProperty) =>
                    colorStateProperty?.Resolve(new HashSet<WidgetState> { WidgetState.Focused });

                Color focusedForegroundColor =
                    ResolveFocusedColor(effectiveForegroundColor ?? defaultStyle.ForegroundColor!)!;
                Color focusedIconColor =
                    ResolveFocusedColor(effectiveIconColor ?? defaultStyle.IconColor!)!;
                Color focusedOverlayColor =
                    ResolveFocusedColor(effectiveOverlayColor ?? defaultStyle.OverlayColor!)!;
                // For the background color Dart cannot rely on the transparent default style, so it
                // falls back to `onSurface` at 0.12.
                Color focusedBackgroundColor = ResolveFocusedColor(effectiveBackgroundColor)
                                               ?? Theme.Of(Context).ColorScheme.OnSurface.WithOpacity(0.12);
                effectiveStyle = effectiveStyle with
                {
                    BackgroundColor = WidgetStateProperty<Color?>.All(focusedBackgroundColor),
                    ForegroundColor = WidgetStateProperty<Color?>.All(focusedForegroundColor),
                    IconColor = WidgetStateProperty<Color?>.All(focusedIconColor),
                    OverlayColor = WidgetStateProperty<Color?>.All(focusedOverlayColor),
                };
            }
            else
            {
                effectiveStyle = effectiveStyle with
                {
                    BackgroundColor = effectiveBackgroundColor ?? effectiveStyle.BackgroundColor,
                    ForegroundColor = effectiveForegroundColor ?? effectiveStyle.ForegroundColor,
                    IconColor = effectiveIconColor ?? effectiveStyle.IconColor,
                    OverlayColor = effectiveOverlayColor ?? effectiveStyle.OverlayColor,
                };
            }

            Widget label = entry.LabelWidget ?? new Text(entry.Label);
            if (Widget.Width is { } menuWidth)
            {
                double horizontalPadding =
                    padding + DropdownMenuMetrics.DefaultHorizontalPadding + effectiveInputStartGap;
                label = new ConstrainedBox(
                    constraints: new BoxConstraints(MaxWidth: menuWidth - horizontalPadding),
                    child: label);
            }

            Widget menuItemButton = new MenuItemButton(
                // A custom `filterCallback` may return more entries than the source list, so the key
                // list is only used while it covers the index.
                key: enableScrollToHighlight ? _buttonItemKeys[index] : null,
                statesController: entryIsSelected ? _highlightedItemStatesController : null,
                style: effectiveStyle,
                leadingIcon: entry.LeadingIcon,
                trailingIcon: entry.TrailingIcon,
                closeOnActivate: Widget.CloseBehavior == DropdownMenuCloseBehavior.All,
                onPressed: entry.Enabled && Widget.Enabled ? () => HandleEntryPressed(entry, index) : null,
                requestFocusOnHover: false,
                child: new Padding(
                    insets: EdgeInsetsGeometry.Directional(start: effectiveInputStartGap),
                    child: label));

            result.Add(new ExcludeFocus(
                child: new ExcludeSemantics(excluding: excludeSemantics, child: menuItemButton)));
        }

        return result;
    }

    private void HandleEntryPressed(DropdownMenuEntry<T> entry, int index)
    {
        if (!Mounted)
        {
            if (Widget.Controller is { } external)
            {
                external.Value = new TextEditingValue(entry.Label, TextSelection.Collapsed(entry.Label.Length));
            }

            Widget.OnSelected?.Invoke(entry.Value);
            return;
        }

        EffectiveTextEditingController.Value =
            new TextEditingValue(entry.Label, TextSelection.Collapsed(entry.Label.Length));
        _currentHighlight = Widget.EnableSearch ? index : null;
        Widget.OnSelected?.Invoke(entry.Value);
        _enableFilter = false;
        if (Widget.CloseBehavior == DropdownMenuCloseBehavior.Self)
        {
            _controller.Close();
        }
    }

    /// <summary>Flutter's `_DropdownMenuState.handleUpKey`.</summary>
    private void HandleUpKey(ArrowUpIntent _) => SetState(() =>
    {
        if (!Widget.Enabled || !_menuHasEnabledItem || !_controller.IsOpen)
        {
            return;
        }

        _enableFilter = false;
        _enableSearch = false;
        int count = _filteredEntries.Count;
        int highlight = _currentHighlight ?? 0;
        do
        {
            // Dart's `%` is never negative.
            highlight = (highlight - 1 + count) % count;
        }
        while (!_filteredEntries[highlight].Enabled);

        HighlightEntry(highlight);
    });

    /// <summary>Flutter's `_DropdownMenuState.handleDownKey`.</summary>
    private void HandleDownKey(ArrowDownIntent _) => SetState(() =>
    {
        if (!Widget.Enabled || !_menuHasEnabledItem || !_controller.IsOpen)
        {
            return;
        }

        _enableFilter = false;
        _enableSearch = false;
        int highlight = _currentHighlight ?? -1;
        do
        {
            highlight = (highlight + 1) % _filteredEntries.Count;
        }
        while (!_filteredEntries[highlight].Enabled);

        HighlightEntry(highlight);
    });

    private void HighlightEntry(int highlight)
    {
        _currentHighlight = highlight;
        string currentLabel = _filteredEntries[highlight].Label;
        EffectiveTextEditingController.Value =
            new TextEditingValue(currentLabel, TextSelection.Collapsed(currentLabel.Length));
    }

    private void HandleEnterKey(EnterIntent _)
    {
        if (SelectOnly && !_controller.IsOpen)
        {
            _controller.Open();
            return;
        }

        HandleSubmitted();
    }

    private void HandlePressed(MenuController controller, bool focusForKeyboard = true)
    {
        if (controller.IsOpen)
        {
            _currentHighlight = null;
            controller.Close();
        }
        else
        {
            _filteredEntries = Widget.DropdownMenuEntries;
            if (EffectiveTextEditingController.Text.Length > 0) _enableFilter = false;
            controller.Open();
            if (focusForKeyboard) _internalFocusNode.RequestFocus();
        }

        SetState(() => { });
    }

    private void HandleSubmitted()
    {
        if (_currentHighlight is { } highlight)
        {
            var entry = _filteredEntries[highlight];
            if (entry.Enabled)
            {
                EffectiveTextEditingController.Value =
                    new TextEditingValue(entry.Label, TextSelection.Collapsed(entry.Label.Length));
                Widget.OnSelected?.Invoke(entry.Value);
            }
        }
        else if (_controller.IsOpen)
        {
            Widget.OnSelected?.Invoke(default);
        }

        if (!Widget.EnableSearch) _currentHighlight = null;
        _controller.Close();
    }

    public override Widget Build(BuildContext context)
    {
        var theme = Theme.Of(context);
        TextDirection textDirection = Directionality.Of(context);
        _initialMenu ??= BuildButtons(
            Widget.DropdownMenuEntries,
            textDirection,
            enableScrollToHighlight: false,
            excludeSemantics: true,
            useMaterial3: theme.UseMaterial3);
        var dropdownMenuTheme = DropdownMenuTheme.Of(context);
        var defaults = DropdownMenuTheme.Defaults(context);
        double? anchorWidth = GetWidth(_anchorKey);

        if (_enableFilter)
        {
            _filteredEntries = Widget.FilterCallback?.Invoke(_filteredEntries, EffectiveTextEditingController.Text)
                               ?? Filter(Widget.DropdownMenuEntries, EffectiveTextEditingController);
        }

        _menuHasEnabledItem = _filteredEntries.Any(entry => entry.Enabled);

        if (_enableSearch)
        {
            if (Widget.SearchCallback is { } searchCallback)
            {
                _currentHighlight = searchCallback(_filteredEntries, EffectiveTextEditingController.Text);
            }
            else if (ShouldUpdateCurrentHighlight(_filteredEntries))
            {
                _currentHighlight = Search(_filteredEntries, EffectiveTextEditingController);
            }

            if (_currentHighlight is not null) ScrollToHighlight();
        }

        List<Widget> menu = BuildButtons(
            _filteredEntries,
            textDirection,
            focusedIndex: _currentHighlight,
            useMaterial3: theme.UseMaterial3);
        var effectiveMenuStyle = Widget.MenuStyle ?? dropdownMenuTheme.MenuStyle ?? defaults.MenuStyle!;
        if (Widget.Width is { } requestedWidth)
        {
            effectiveMenuStyle = WithMinimumWidth(effectiveMenuStyle, requestedWidth);
        }
        else if (anchorWidth is { } resolvedAnchorWidth)
        {
            effectiveMenuStyle = WithMinimumWidth(effectiveMenuStyle, resolvedAnchorWidth);
        }

        if (Widget.MenuHeight is { } menuHeight)
        {
            effectiveMenuStyle = effectiveMenuStyle.CopyWith(
                maximumSize: WidgetStateProperty<Size?>.All(new Size(double.PositiveInfinity, menuHeight)));
        }

        var baseTextStyle = Widget.TextStyle ?? dropdownMenuTheme.TextStyle ?? defaults.TextStyle;
        Color? disabledColor = dropdownMenuTheme.DisabledColor ?? defaults.DisabledColor;
        var effectiveTextStyle = Widget.Enabled
            ? baseTextStyle
            : baseTextStyle?.CopyWith(color: disabledColor) ?? new TextStyle(Color: disabledColor);
        var effectiveInputDecorationTheme = Widget.InputDecorationTheme
                                            ?? dropdownMenuTheme.InputDecorationTheme
                                            ?? defaults.InputDecorationTheme!;

        Widget menuAnchor = new MenuAnchor(
            style: effectiveMenuStyle,
            alignmentOffset: Widget.AlignmentOffset,
            reservedPadding: EdgeInsetsGeometry.Zero,
            controller: _controller,
            menuChildren: menu,
            crossAxisUnconstrained: false,
            builder: (anchorContext, controller, _) =>
                BuildAnchorChild(anchorContext, controller, effectiveTextStyle, effectiveInputDecorationTheme));

        if (Widget.ExpandedInsets is { } expandedInsets)
        {
            // Clamping to zero vertically is what makes `expandedInsets`' top/bottom no-ops.
            var clamped = expandedInsets.Clamp(
                EdgeInsetsGeometry.Zero,
                EdgeInsetsGeometry.Only(left: double.PositiveInfinity, right: double.PositiveInfinity)
                    .Add(EdgeInsetsGeometry.Directional(
                        start: double.PositiveInfinity,
                        end: double.PositiveInfinity)));
            menuAnchor = new Padding(insets: clamped, child: menuAnchor);
        }

        menuAnchor = new Align(
            alignment: AlignmentDirectional.TopStart,
            widthFactor: 1.0,
            heightFactor: 1.0,
            child: menuAnchor);

        return new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(ArrowUpIntent)] =
                    new CallbackAction<ArrowUpIntent>(intent => { HandleUpKey(intent); return null; }),
                [typeof(ArrowDownIntent)] =
                    new CallbackAction<ArrowDownIntent>(intent => { HandleDownKey(intent); return null; }),
                [typeof(EnterIntent)] =
                    new CallbackAction<EnterIntent>(intent => { HandleEnterKey(intent); return null; }),
                [typeof(DismissIntent)] = new DismissMenuAction(_controller),
            },
            child: new Stack(children:
            [
                new Shortcuts(
                    shortcuts: new Dictionary<ShortcutActivator, Intent>
                    {
                        [new SingleActivator(LogicalKeyboardKey.ArrowUp)] = new ArrowUpIntent(),
                        [new SingleActivator(LogicalKeyboardKey.ArrowDown)] = new ArrowDownIntent(),
                        [new SingleActivator(LogicalKeyboardKey.Enter)] = new EnterIntent(),
                        [new SingleActivator(LogicalKeyboardKey.Escape)] = new DismissIntent(),
                    },
                    child: new Focus(
                        focusNode: _internalFocusNode,
                        skipTraversal: true,
                        child: SizedBox.Shrink())),
                menuAnchor,
            ]));
    }

    private static MenuStyle WithMinimumWidth(MenuStyle style, double width)
    {
        MenuStyle? mutated = null;
        mutated = style.CopyWith(minimumSize: WidgetStateProperty<Size?>.ResolveWith(states =>
        {
            double? maxWidth = mutated!.MaximumSize?.Resolve(states)?.Width;
            return new Size(Math.Min(width, maxWidth ?? width), 0.0);
        }));
        return mutated;
    }

    private Widget BuildAnchorChild(
        BuildContext context,
        MenuController controller,
        TextStyle? effectiveTextStyle,
        InputDecorationThemeData effectiveInputDecorationTheme)
    {
        bool isButton = IsButton;
        var decorationBuilder = Widget.DecorationBuilder ?? BuildDefaultDecoration;
        var decoration = decorationBuilder(context, controller);
        if (decoration.SuffixIcon is null)
        {
            decoration = decoration with { SuffixIcon = BuildDefaultSuffixIcon(controller) };
        }

        var effectiveDecoration = decoration.ApplyDefaults(effectiveInputDecorationTheme);
        var textFieldDecoration = effectiveDecoration.PrefixIcon is null
            ? effectiveDecoration
            : effectiveDecoration with
            {
                PrefixIcon = new SizedBox(key: _leadingKey, child: effectiveDecoration.PrefixIcon),
            };
        var localizations = MaterialLocalizations.Of(context);

        Widget textField = new Semantics(
            button: isButton,
            hint: Theme.Of(context).Platform == TargetPlatform.IOS
                ? controller.IsOpen ? localizations.CollapsedHint : localizations.ExpandedHint
                : null,
            expanded: controller.IsOpen,
            onExpand: controller.IsOpen ? null : () => controller.Open(),
            onCollapse: !controller.IsOpen ? null : () => controller.Close(),
            child: new ExcludeSemantics(
                excluding: isButton && PlatformDefaults.IsWeb,
                child: new TextField(
                    key: _anchorKey,
                    enabled: Widget.Enabled,
                    mouseCursor: Widget.Enabled
                        ? isButton ? SystemMouseCursors.Click : SystemMouseCursors.Text
                        : null,
                    focusNode: Widget.FocusNode,
                    canRequestFocus: CanRequestFocus(),
                    enableInteractiveSelection: !isButton,
                    readOnly: isButton,
                    keyboardType: Widget.KeyboardType,
                    textAlign: Widget.TextAlign,
                    textAlignVertical: Plumix.Rendering.TextAlignVertical.Center,
                    maxLines: Widget.MaxLines,
                    textInputAction: Widget.TextInputAction,
                    cursorHeight: Widget.CursorHeight,
                    style: effectiveTextStyle,
                    controller: EffectiveTextEditingController,
                    onSubmitted: _ => HandleSubmitted(),
                    onTap: !Widget.Enabled
                        ? null
                        : () => HandlePressed(controller, focusForKeyboard: !CanRequestFocus()),
                    onChanged: _ =>
                    {
                        controller.Open();
                        SetState(() =>
                        {
                            _filteredEntries = Widget.DropdownMenuEntries;
                            _enableFilter = Widget.EnableFilter;
                            _enableSearch = Widget.EnableSearch;
                        });
                    },
                    inputFormatters: Widget.InputFormatters,
                    decoration: textFieldDecoration,
                    restorationId: Widget.RestorationId,
                    scrollPadding: Widget.ScrollPadding)));

        Widget? effectiveLabel = effectiveDecoration.Label
                                 ?? (effectiveDecoration.LabelText is { } labelText ? new Text(labelText) : null);

        Widget body;
        if (Widget.ExpandedInsets is not null)
        {
            body = textField;
        }
        else
        {
            var children = new List<Widget> { textField };
            children.AddRange(_initialMenu!);
            if (effectiveLabel is not null)
            {
                children.Add(new ExcludeSemantics(child: new Padding(
                    insets: EdgeInsets.Symmetric(horizontal: 4.0),
                    child: new DefaultTextStyle(effectiveTextStyle!, effectiveLabel))));
            }

            children.Add(effectiveDecoration.SuffixIcon ?? SizedBox.Shrink());
            children.Add(new Padding(
                insets: EdgeInsets.All(8.0),
                child: effectiveDecoration.PrefixIcon ?? SizedBox.Shrink()));
            body = new DropdownMenuBody(Widget.Width, children);
        }

        return new Shortcuts(
            shortcuts: SelectOnly ? SelectOnlyShortcuts : EditableShortcuts,
            child: body);
    }

    private InputDecoration BuildDefaultDecoration(BuildContext context, MenuController controller)
    {
        return new InputDecoration
        {
            Label = Widget.Label,
            HintText = Widget.HintText,
            HelperText = Widget.HelperText,
            ErrorText = Widget.ErrorText,
            PrefixIcon = Widget.LeadingIcon,
            SuffixIcon = BuildDefaultSuffixIcon(controller),
        };
    }

    private Widget? BuildDefaultSuffixIcon(MenuController controller)
    {
        if (!Widget.ShowTrailingIcon) return null;
        bool isCollapsed = Widget.InputDecorationTheme?.IsCollapsed ?? false;
        return new Padding(
            insets: isCollapsed ? EdgeInsets.Zero : EdgeInsets.All(4.0),
            child: new ExcludeSemantics(
                excluding: IsButton,
                child: new IconButton(
                    focusNode: TrailingIconButtonFocusNode,
                    isSelected: controller.IsOpen,
                    constraints: Widget.InputDecorationTheme?.SuffixIconConstraints,
                    padding: isCollapsed ? EdgeInsetsGeometry.Zero : null,
                    icon: Widget.TrailingIcon ?? new Icon(Icons.ArrowDropDown),
                    selectedIcon: Widget.SelectedTrailingIcon ?? new Icon(Icons.ArrowDropUp),
                    onPressed: !Widget.Enabled ? null : () => HandlePressed(controller))));
    }
}

/// <summary>
/// Flutter's `_DropdownMenuBody`: lays out every child so the field can be sized from the widest
/// menu entry, but paints and hit-tests only the text field.
/// </summary>
internal sealed class DropdownMenuBody : MultiChildRenderObjectWidget
{
    public DropdownMenuBody(double? width, IReadOnlyList<Widget> children) : base(children)
    {
        Width = width;
    }

    public double? Width { get; }

    public override RenderObject CreateRenderObject(BuildContext context) => new RenderDropdownMenuBody(Width);

    public override void UpdateRenderObject(BuildContext context, RenderObject renderObject) =>
        ((RenderDropdownMenuBody)renderObject).Width = Width;
}

internal sealed class DropdownMenuBodyParentData : ContainerBoxParentData<RenderBox>
{
}

internal sealed class RenderDropdownMenuBody : RenderBox,
    IRenderBoxContainerDefaultsMixin<RenderBox, DropdownMenuBodyParentData>, IRenderObjectContainer
{
    private readonly RenderBoxContainerDefaultsMixin<RenderBox, DropdownMenuBodyParentData> _children;
    private double? _width;

    public RenderDropdownMenuBody(double? width)
    {
        _width = width;
        _children = new RenderBoxContainerDefaultsMixin<RenderBox, DropdownMenuBodyParentData>(this);
    }

    public double? Width
    {
        get => _width;
        set { if (_width != value) { _width = value; MarkNeedsLayout(); } }
    }

    public int ChildCount => _children.ChildCount;
    public RenderBox? FirstChild => _children.FirstChild;
    public RenderBox? LastChild => _children.LastChild;
    public RenderBox? ChildBefore(RenderBox child) => _children.ChildBefore(child);
    public RenderBox? ChildAfter(RenderBox child) => _children.ChildAfter(child);
    public void Add(RenderBox child) => _children.Add(child);

    public void AddAll(List<RenderBox>? children) => _children.AddAll(children);

    public void RemoveAll() => _children.RemoveAll();

    public override void SetupParentData(RenderObject child)
    {
        if (child.parentData is not DropdownMenuBodyParentData) child.parentData = new DropdownMenuBodyParentData();
    }

    protected override void PerformLayout()
    {
        BoxConstraints constraints = Constraints;
        double maxWidth = 0.0;
        double? maxHeight = null;
        RenderBox? child = FirstChild;

        double intrinsicWidth = Width ?? GetMaxIntrinsicWidth(constraints.MaxHeight);
        double widthConstraint = Math.Min(intrinsicWidth, constraints.MaxWidth);
        var innerConstraints = new BoxConstraints(
            MaxWidth: widthConstraint,
            MaxHeight: GetMaxIntrinsicHeight(widthConstraint));

        while (child is not null)
        {
            var childParentData = (DropdownMenuBodyParentData)child.parentData!;
            if (ReferenceEquals(child, FirstChild))
            {
                // The text field's offset stays at its default; only its height feeds the size.
                child.Layout(innerConstraints, parentUsesSize: true);
                maxHeight ??= child.Size.Height;
                child = childParentData.nextSibling as RenderBox;
                continue;
            }

            child.Layout(innerConstraints, parentUsesSize: true);
            childParentData.offset = default;
            maxWidth = Math.Max(maxWidth, child.Size.Width);
            maxHeight ??= child.Size.Height;
            child = childParentData.nextSibling as RenderBox;
        }

        maxWidth = Math.Max(DropdownMenuMetrics.MinimumWidth, maxWidth);
        Size = constraints.Constrain(new Size(Width ?? maxWidth, maxHeight ?? 0.0));
    }

    public override void Paint(PaintingContext context, Offset offset)
    {
        if (FirstChild is not { } child) return;
        var parentData = (DropdownMenuBodyParentData)child.parentData!;
        context.PaintChild(child, offset + parentData.offset);
    }

    protected override Size ComputeDryLayout(BoxConstraints constraints)
    {
        double maxWidth = 0.0;
        double? maxHeight = null;
        RenderBox? child = FirstChild;

        double intrinsicWidth = Width ?? GetMaxIntrinsicWidth(constraints.MaxHeight);
        double widthConstraint = Math.Min(intrinsicWidth, constraints.MaxWidth);
        var innerConstraints = new BoxConstraints(
            MaxWidth: widthConstraint,
            MaxHeight: GetMaxIntrinsicHeight(widthConstraint));

        while (child is not null)
        {
            if (ReferenceEquals(child, FirstChild))
            {
                Size firstChildSize = child.GetDryLayout(innerConstraints);
                maxHeight ??= firstChildSize.Height;
                child = ChildAfter(child);
                continue;
            }

            Size childSize = child.GetDryLayout(innerConstraints);
            maxWidth = Math.Max(maxWidth, childSize.Width);
            maxHeight ??= childSize.Height;
            child = ChildAfter(child);
        }

        maxWidth = Math.Max(DropdownMenuMetrics.MinimumWidth, maxWidth);
        return constraints.Constrain(new Size(Width ?? maxWidth, maxHeight ?? 0.0));
    }

    protected override double ComputeMinIntrinsicWidth(double height) => ComputeIntrinsicWidth(height, max: false);

    protected override double ComputeMaxIntrinsicWidth(double height) => ComputeIntrinsicWidth(height, max: true);

    private double ComputeIntrinsicWidth(double height, bool max)
    {
        RenderBox? child = FirstChild;
        double width = 0.0;
        while (child is not null)
        {
            if (ReferenceEquals(child, FirstChild))
            {
                child = ChildAfter(child);
                continue;
            }

            double childWidth = max ? child.GetMaxIntrinsicWidth(height) : child.GetMinIntrinsicWidth(height);
            // Dart accumulates the trailing suffix icon and the leading icon block, then takes the
            // max against the widest measurement child.
            if (ReferenceEquals(child, LastChild)) width += childWidth;
            if (LastChild is { } last && ReferenceEquals(child, ChildBefore(last))) width += childWidth;
            width = Math.Max(width, childWidth);
            child = ChildAfter(child);
        }

        return Math.Max(width, DropdownMenuMetrics.MinimumWidth);
    }

    protected override double ComputeMinIntrinsicHeight(double width) => ComputeIntrinsicHeight(max: false);

    protected override double ComputeMaxIntrinsicHeight(double width) => ComputeIntrinsicHeight(max: true);

    // Dart shadows the `width` parameter with a local `0.0` here, so the first child is measured
    // against a zero width; ported literally.
    private double ComputeIntrinsicHeight(bool max)
    {
        double width = 0.0;
        if (FirstChild is { } child)
        {
            width = Math.Max(width, max ? child.GetMaxIntrinsicHeight(width) : child.GetMinIntrinsicHeight(width));
        }

        return width;
    }

    protected override bool HitTestChildren(BoxHitTestResult result, Offset position)
    {
        if (FirstChild is not { } child) return false;
        var parentData = (DropdownMenuBodyParentData)child.parentData!;
        return result.AddWithPaintOffset(
            offset: parentData.offset,
            position: position,
            hitTest: (hitResult, transformed) => child.HitTest(hitResult, transformed));
    }

    public override void VisitChildren(Action<RenderObject> visitor)
    {
        for (var child = FirstChild; child is not null; child = ChildAfter(child)) visitor(child);
    }

    public override void VisitChildrenForSemantics(Action<RenderObject> visitor)
    {
        // Only the text field contributes semantics; the measurement-only copies never do.
        if (FirstChild is not null) visitor(FirstChild);
    }

    public void DefaultPaint(PaintingContext ctx, Offset offset) => _children.DefaultPaint(ctx, offset);

    public bool DefaultHitTestChildren(BoxHitTestResult result, Offset position) =>
        _children.DefaultHitTestChildren(result, position);

    public void Insert(RenderBox child, RenderBox? after = null) => _children.Insert(child, after);
    public void Move(RenderBox child, RenderBox? after = null) => _children.Move(child, after);
    public void Remove(RenderBox child) => _children.Remove(child);
    bool IRenderObjectContainer.DebugValidateChild(RenderObject child) =>
        DebugValidateChildType<RenderBox>(this, child);

    void IRenderObjectContainer.Insert(RenderObject child, RenderObject? after) =>
        Insert((RenderBox)child, after as RenderBox);

    void IRenderObjectContainer.Move(RenderObject child, RenderObject? after) =>
        Move((RenderBox)child, after as RenderBox);
    void IRenderObjectContainer.Remove(RenderObject child) => Remove((RenderBox)child);
}

internal static class DropdownMenuMetrics
{
    /// <summary>Dart's `_kMinimumWidth`.</summary>
    public const double MinimumWidth = 112.0;

    /// <summary>Dart's `_kDefaultHorizontalPadding`.</summary>
    public const double DefaultHorizontalPadding = 12.0;

    /// <summary>Dart's `_kInputStartGap`.</summary>
    public const double InputStartGap = 4.0;
}
