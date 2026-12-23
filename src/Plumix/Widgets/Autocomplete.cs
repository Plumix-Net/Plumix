using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;

namespace Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/autocomplete.dart

public delegate Task<IEnumerable<T>> AutocompleteOptionsBuilder<T>(TextEditingValue textEditingValue);

public delegate void AutocompleteOnSelected<in T>(T option);

public delegate Widget AutocompleteOptionsViewBuilder<T>(
    BuildContext context,
    AutocompleteOnSelected<T> onSelected,
    IEnumerable<T> options);

public delegate Widget AutocompleteFieldViewBuilder(
    BuildContext context,
    TextEditingController textEditingController,
    FocusNode focusNode,
    Action onFieldSubmitted);

public delegate string AutocompleteOptionToString<in T>(T option);

public enum OptionsViewOpenDirection
{
    Up,
    Down,
    MostSpace,
}

public sealed class AutocompletePreviousOptionIntent : Intent
{
}

public sealed class AutocompleteNextOptionIntent : Intent
{
}

public sealed class AutocompleteFirstOptionIntent : Intent
{
}

public sealed class AutocompleteLastOptionIntent : Intent
{
}

public sealed class AutocompleteNextPageOptionIntent : Intent
{
}

public sealed class AutocompletePreviousPageOptionIntent : Intent
{
}

public sealed class RawAutocomplete<T> : StatefulWidget
{
    public RawAutocomplete(
        AutocompleteOptionsViewBuilder<T> optionsViewBuilder,
        Func<TextEditingValue, IEnumerable<T>> optionsBuilder,
        OptionsViewOpenDirection optionsViewOpenDirection = OptionsViewOpenDirection.Down,
        AutocompleteOptionToString<T>? displayStringForOption = null,
        AutocompleteFieldViewBuilder? fieldViewBuilder = null,
        FocusNode? focusNode = null,
        AutocompleteOnSelected<T>? onSelected = null,
        TextEditingController? textEditingController = null,
        TextEditingValue? initialValue = null,
        Key? key = null)
        : this(
            optionsViewBuilder,
            WrapSynchronousBuilder(optionsBuilder),
            optionsViewOpenDirection,
            displayStringForOption,
            fieldViewBuilder,
            focusNode,
            onSelected,
            textEditingController,
            initialValue,
            key)
    {
    }

    public RawAutocomplete(
        AutocompleteOptionsViewBuilder<T> optionsViewBuilder,
        AutocompleteOptionsBuilder<T> optionsBuilder,
        OptionsViewOpenDirection optionsViewOpenDirection = OptionsViewOpenDirection.Down,
        AutocompleteOptionToString<T>? displayStringForOption = null,
        AutocompleteFieldViewBuilder? fieldViewBuilder = null,
        FocusNode? focusNode = null,
        AutocompleteOnSelected<T>? onSelected = null,
        TextEditingController? textEditingController = null,
        TextEditingValue? initialValue = null,
        Key? key = null) : base(key)
    {
        OptionsViewBuilder = optionsViewBuilder ?? throw new ArgumentNullException(nameof(optionsViewBuilder));
        OptionsBuilder = optionsBuilder ?? throw new ArgumentNullException(nameof(optionsBuilder));
        DebugAssertions.Assert(
            fieldViewBuilder is not null
            || (key is not null && focusNode is not null && textEditingController is not null),
            "Pass in a fieldViewBuilder, or otherwise create a separate field and pass in the FocusNode, "
            + "TextEditingController, and a key. Use the key with RawAutocomplete.OnFieldSubmitted.");
        DebugAssertions.Assert((focusNode is null) == (textEditingController is null));
        DebugAssertions.Assert(
            !(textEditingController is not null && initialValue.HasValue),
            "textEditingController and initialValue cannot be simultaneously defined.");
        OptionsViewOpenDirection = optionsViewOpenDirection;
        DisplayStringForOption = displayStringForOption ?? DefaultStringForOption;
        FieldViewBuilder = fieldViewBuilder;
        FocusNode = focusNode;
        OnSelected = onSelected;
        TextEditingController = textEditingController;
        InitialValue = initialValue;
    }

    public AutocompleteFieldViewBuilder? FieldViewBuilder { get; }

    public FocusNode? FocusNode { get; }

    public AutocompleteOptionsViewBuilder<T> OptionsViewBuilder { get; }

    public OptionsViewOpenDirection OptionsViewOpenDirection { get; }

    public AutocompleteOptionToString<T> DisplayStringForOption { get; }

    public AutocompleteOnSelected<T>? OnSelected { get; }

    public AutocompleteOptionsBuilder<T> OptionsBuilder { get; }

    public TextEditingController? TextEditingController { get; }

    public TextEditingValue? InitialValue { get; }

    public static void OnFieldSubmitted(GlobalKey key)
    {
        ArgumentNullException.ThrowIfNull(key);
        if (key.CurrentElement is not StatefulElement element
            || element.State is not RawAutocompleteState<T> state)
        {
            throw new InvalidOperationException("The GlobalKey is not attached to a matching RawAutocomplete.");
        }

        state.OnFieldSubmitted();
    }

    public static string DefaultStringForOption(T option) => option?.ToString() ?? string.Empty;

    public override State CreateState() => new RawAutocompleteState<T>();

    private static AutocompleteOptionsBuilder<T> WrapSynchronousBuilder(
        Func<TextEditingValue, IEnumerable<T>> optionsBuilder)
    {
        ArgumentNullException.ThrowIfNull(optionsBuilder);
        return value => Task.FromResult(optionsBuilder(value));
    }
}

internal sealed class RawAutocompleteState<T> : State<RawAutocomplete<T>>
{
    // The number of options to scroll by "page", such as when using the page
    // up/down keys.
    private const int PageSize = 4;

    // A big enough height for about one item in the default
    // Autocomplete.optionsViewBuilder. The assumption is that the user likely
    // wants the list of options to move to stay on the screen rather than get any
    // smaller than this. Allows Autocomplete to work when it has very little
    // screen height available (as in b/317115348) by positioning itself on top of
    // the field, while in other cases to size itself based on the height under
    // the field.
    private const double MinUsableHeight = 48.0;

    private static readonly IReadOnlyDictionary<ShortcutActivator, Intent> AppleShortcuts = BuildShortcuts(apple: true);
    private static readonly IReadOnlyDictionary<ShortcutActivator, Intent> NonAppleShortcuts =
        BuildShortcuts(apple: false);

    private readonly OverlayPortalController _optionsViewController = new("_RawAutocompleteState");
    private readonly ValueNotifier<int> _highlightedOptionIndex = new(0);

    private bool _hasFocus;
    private bool _selecting;
    private TextEditingController? _internalTextEditingController;
    private FocusNode? _internalFocusNode;
    private Dictionary<Type, FlutterAction>? _actionMap;
    private IReadOnlyList<T> _options = [];

    // C# has no nullable form of an unconstrained T, so "no selection" is a separate flag.
    private T? _selection;
    private bool _hasSelection;

    // Set the initial value to null so when this widget gets focused for the first
    // time it will try to run the options view builder.
    private string? _lastFieldText;

    // Assigning an ID to every call of OnChangedField is necessary to avoid a
    // situation where _options is updated by an older call when multiple
    // OnChangedField calls are running simultaneously.
    private int _onChangedCallId;

    private TextEditingController TextEditingController
    {
        get
        {
            if (Widget.TextEditingController is { } external)
            {
                return external;
            }

            if (_internalTextEditingController is null)
            {
                _internalTextEditingController = new TextEditingController();
                _internalTextEditingController.AddListener(OnChangedField);
            }

            return _internalTextEditingController;
        }
    }

    private FocusNode FocusNode
    {
        get
        {
            if (Widget.FocusNode is { } external)
            {
                return external;
            }

            if (_internalFocusNode is null)
            {
                _internalFocusNode = new FocusNode();
                _internalFocusNode.AddListener(OnFocusChange);
            }

            return _internalFocusNode;
        }
    }

    private Dictionary<Type, FlutterAction> ActionMap => _actionMap ??= new Dictionary<Type, FlutterAction>
    {
        [typeof(AutocompletePreviousOptionIntent)] =
            HighlightAction<AutocompletePreviousOptionIntent>(() => _highlightedOptionIndex.Value - 1),
        [typeof(AutocompleteNextOptionIntent)] =
            HighlightAction<AutocompleteNextOptionIntent>(() => _highlightedOptionIndex.Value + 1),
        [typeof(AutocompleteFirstOptionIntent)] = HighlightAction<AutocompleteFirstOptionIntent>(() => 0),
        [typeof(AutocompleteLastOptionIntent)] =
            HighlightAction<AutocompleteLastOptionIntent>(() => _options.Count - 1),
        [typeof(AutocompleteNextPageOptionIntent)] =
            HighlightAction<AutocompleteNextPageOptionIntent>(() => _highlightedOptionIndex.Value + PageSize),
        [typeof(AutocompletePreviousPageOptionIntent)] =
            HighlightAction<AutocompletePreviousPageOptionIntent>(() => _highlightedOptionIndex.Value - PageSize),
        [typeof(DismissIntent)] = new CallbackAction<DismissIntent>(HideOptions),
    };

    private bool CanShowOptionsView => FocusNode.HasFocus && _options.Count > 0;

    private AutocompleteCallbackAction<TIntent> HighlightAction<TIntent>(Func<int> index) where TIntent : Intent =>
        new(
            _ =>
            {
                HighlightOption(index());
                return null;
            },
            () => CanShowOptionsView);

    private static Dictionary<ShortcutActivator, Intent> BuildShortcuts(bool apple) => new()
    {
        [new SingleActivator(LogicalKeyboardKey.ArrowUp)] = new AutocompletePreviousOptionIntent(),
        [new SingleActivator(LogicalKeyboardKey.ArrowDown)] = new AutocompleteNextOptionIntent(),
        [new SingleActivator(LogicalKeyboardKey.PageUp)] = new AutocompletePreviousPageOptionIntent(),
        [new SingleActivator(LogicalKeyboardKey.PageDown)] = new AutocompleteNextPageOptionIntent(),
        [new SingleActivator(LogicalKeyboardKey.ArrowUp, control: !apple, meta: apple)] =
            new AutocompleteFirstOptionIntent(),
        [new SingleActivator(LogicalKeyboardKey.ArrowDown, control: !apple, meta: apple)] =
            new AutocompleteLastOptionIntent(),
    };

    private void OnFocusChange()
    {
        if (FocusNode.HasFocus != _hasFocus)
        {
            _hasFocus = FocusNode.HasFocus;
            // Gaining focus can open the options view (if there are options). Losing
            // focus always closes it.
            UpdateOptionsViewVisibility();
        }
    }

    private void UpdateOptionsViewVisibility()
    {
        if (CanShowOptionsView)
        {
            _optionsViewController.Show();
        }
        else if (_optionsViewController.IsShowing)
        {
            _optionsViewController.Hide();
        }
    }

    private void AnnounceSemantics(bool resultsAvailable)
    {
        if (!MediaQuery.SupportsAnnounceOf(Context))
        {
            return;
        }

        WidgetsLocalizations localizations = WidgetsLocalizations.Of(Context);
        string optionsHint = resultsAvailable
            ? localizations.SearchResultsFound
            : localizations.NoResultsFound;
        Task announcement = SemanticsService.SendAnnouncement(
            View.Of(Context),
            optionsHint,
            localizations.TextDirection);
        EventLoop.RunAsync(() => ReportAnnouncementError(announcement));
    }

    // Dart's `.catchError` on the announcement future.
    private static async Task ReportAnnouncementError(Task announcement)
    {
        try
        {
            await announcement;
        }
        catch (Exception exception)
        {
            FlutterError.ReportError(new FlutterErrorDetails(
                exception: exception,
                stack: exception.StackTrace,
                library: "widgets library",
                context: new ErrorDescription("while sending semantics announcement")));
        }
    }

    // Called when the text editing controller changes.
    private void OnChangedField() => EventLoop.RunAsync(OnChangedFieldAsync);

    private async Task OnChangedFieldAsync()
    {
        // During a selection, changes to the field text should not trigger
        // options update.
        if (_selecting)
        {
            return;
        }

        TextEditingValue value = TextEditingController.Value;

        // Makes sure that options change only when content of the field changes.
        bool shouldUpdateOptions = false;
        if (value.Text != _lastFieldText)
        {
            shouldUpdateOptions = true;
            _onChangedCallId += 1;
        }

        _lastFieldText = value.Text;
        int callId = _onChangedCallId;
        Task<IEnumerable<T>> pendingOptions = Widget.OptionsBuilder(value);
        if (pendingOptions.IsCompleted)
        {
            // Dart's await always resumes in a later microtask, even for a value that is ready.
            await Task.Yield();
        }

        IEnumerable<T> result = await pendingOptions;

        if (!Mounted)
        {
            return;
        }

        // Makes sure that previous call results do not replace new ones.
        if (callId != _onChangedCallId || !shouldUpdateOptions)
        {
            return;
        }

        IReadOnlyList<T> options = result as IReadOnlyList<T> ?? result.ToArray();
        if (_options.Count == 0 != (options.Count == 0))
        {
            AnnounceSemantics(options.Count > 0);
        }

        _options = options;
        UpdateHighlight(_highlightedOptionIndex.Value);
        if (_hasSelection && value.Text != Widget.DisplayStringForOption(_selection!))
        {
            _selection = default;
            _hasSelection = false;
        }

        UpdateOptionsViewVisibility();
    }

    // Called from fieldViewBuilder when the user submits the field.
    internal void OnFieldSubmitted()
    {
        if (_optionsViewController.IsShowing)
        {
            Select(_options[_highlightedOptionIndex.Value]);
        }
    }

    // Select the given option and update the widget.
    private void Select(T nextSelection)
    {
        if (_hasSelection && EqualityComparer<T>.Default.Equals(nextSelection, _selection))
        {
            return;
        }

        _selecting = true;
        _selection = nextSelection;
        _hasSelection = true;
        string selectionString = Widget.DisplayStringForOption(nextSelection);
        TextEditingController.Value = new TextEditingValue(
            selection: TextSelection.Collapsed(selectionString.Length),
            text: selectionString);
        _lastFieldText = selectionString;
        Widget.OnSelected?.Invoke(nextSelection);
        if (_optionsViewController.IsShowing)
        {
            _optionsViewController.Hide(); // Close the options view after a selection is made.
        }

        _selecting = false;
    }

    private void UpdateHighlight(int nextIndex)
    {
        _highlightedOptionIndex.Value = _options.Count == 0 ? 0 : Math.Clamp(nextIndex, 0, _options.Count - 1);
    }

    private void HighlightOption(int index)
    {
        DebugAssertions.Assert(CanShowOptionsView);
        UpdateOptionsViewVisibility();
        DebugAssertions.Assert(_optionsViewController.IsShowing);
        UpdateHighlight(index);
    }

    private object? HideOptions(DismissIntent intent)
    {
        if (_optionsViewController.IsShowing)
        {
            _optionsViewController.Hide();
            return null;
        }

        return Actions.Invoke(Context, intent);
    }

    private Widget BuildOptionsView(BuildContext context, OverlayChildLayoutInfo layoutInfo)
    {
        if (Matrix4.TryInvert(layoutInfo.ChildPaintTransform) is not { } invertTransform)
        {
            // The child is not visible.
            return SizedBox.Shrink();
        }

        Size fieldSize = layoutInfo.ChildSize;
        EdgeInsets mediaQueryPadding = MediaQuery.PaddingOf(context);
        EdgeInsets viewInsets = MediaQuery.ViewInsetsOf(context);

        Rect overlayRect = mediaQueryPadding.DeflateRect(
            viewInsets.DeflateRect(Offset.Zero & layoutInfo.OverlaySize));

        // This may not work well if the paint transform has rotation in it.
        // MatrixUtils.TransformRect returns the bounding rect of the rotated overlay
        // rect.
        Rect overlayRectInField = MatrixUtils.TransformRect(invertTransform, overlayRect);

        double spaceAbove = -overlayRectInField.Top;
        double spaceBelow = overlayRectInField.Bottom - fieldSize.Height;
        bool opensUp = Widget.OptionsViewOpenDirection switch
        {
            OptionsViewOpenDirection.Up => true,
            OptionsViewOpenDirection.MostSpace => spaceAbove > spaceBelow,
            _ => false,
        };

        double optionsViewMaxHeight = opensUp ? spaceAbove : spaceBelow;
        var optionsViewBoundingBox = new Size(fieldSize.Width, Math.Max(optionsViewMaxHeight, MinUsableHeight));

        double originY = opensUp
            ? overlayRectInField.Top
            : overlayRectInField.Bottom - optionsViewBoundingBox.Height;

        Matrix4 transform = layoutInfo.ChildPaintTransform.Clone();
        transform.TranslateByDouble(0.0, originY, 0, 1);
        return new Transform(
            transform: transform,
            child: new Align(
                alignment: Alignment.TopLeft,
                child: new ConstrainedBox(
                    constraints: BoxConstraints.Tight(optionsViewBoundingBox),
                    child: new Align(
                        alignment: opensUp ? AlignmentDirectional.BottomStart : AlignmentDirectional.TopStart,
                        child: new TextFieldTapRegion(
                            child: new AutocompleteHighlightedOption(
                                highlightIndexNotifier: _highlightedOptionIndex,
                                // Exclude the options overlay from the ambient focus
                                // traversal tree. Autocomplete options are navigated by
                                // arrow keys (via the widget's own shortcuts) and selected
                                // via Enter or tap, so they don't participate in TAB
                                // traversal. Without this, TAB from the field would
                                // detour into focusable items in the options overlay
                                // instead of advancing to the next form field.
                                child: new ExcludeFocus(
                                    child: new Builder(builder: optionsContext => Widget.OptionsViewBuilder(
                                        optionsContext,
                                        Select,
                                        _options)))))))));
    }

    public override void InitState()
    {
        base.InitState();
        TextEditingController initialController = Widget.TextEditingController
            ?? (_internalTextEditingController = TextEditingController.FromValue(Widget.InitialValue));
        initialController.AddListener(OnChangedField);
        _hasFocus = FocusNode.HasFocus;
        Widget.FocusNode?.AddListener(OnFocusChange);
    }

    public override void DidUpdateWidget(RawAutocomplete<T> oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        if (!ReferenceEquals(oldWidget.TextEditingController, Widget.TextEditingController))
        {
            oldWidget.TextEditingController?.RemoveListener(OnChangedField);
            if (oldWidget.TextEditingController is null)
            {
                _internalTextEditingController?.Dispose();
                _internalTextEditingController = null;
            }

            Widget.TextEditingController?.AddListener(OnChangedField);
        }

        // Dart swaps `_updateOptionsViewVisibility` here although initState added `_onFocusChange`, which
        // leaves that listener on the caller's node; one listener does both jobs without the leak.
        if (!ReferenceEquals(oldWidget.FocusNode, Widget.FocusNode))
        {
            oldWidget.FocusNode?.RemoveListener(OnFocusChange);
            if (oldWidget.FocusNode is null)
            {
                _internalFocusNode?.Dispose();
                _internalFocusNode = null;
            }

            Widget.FocusNode?.AddListener(OnFocusChange);
            _hasFocus = FocusNode.HasFocus;
        }
    }

    public override void Dispose()
    {
        Widget.TextEditingController?.RemoveListener(OnChangedField);
        _internalTextEditingController?.Dispose();
        Widget.FocusNode?.RemoveListener(OnFocusChange);
        _internalFocusNode?.Dispose();
        _highlightedOptionIndex.Dispose();
        base.Dispose();
    }

    public override Widget Build(BuildContext context)
    {
        Widget fieldView =
            Widget.FieldViewBuilder?.Invoke(context, TextEditingController, FocusNode, OnFieldSubmitted)
            // Horizontally expand to make sure the options view's width won't be zero.
            ?? new SizedBox(width: double.PositiveInfinity, height: 0.0);
        return OverlayPortal.WithLayoutBuilder(
            controller: _optionsViewController,
            overlayChildBuilder: BuildOptionsView,
            child: new TextFieldTapRegion(
                child: new Shortcuts(
                    shortcuts: PlatformDefaults.TargetPlatform is TargetPlatform.IOS or TargetPlatform.MacOS
                        ? AppleShortcuts
                        : NonAppleShortcuts,
                    child: new Actions(actions: ActionMap, child: fieldView))));
    }

    // The enabled state determines whether the action will consume the
    // key shortcut or let it continue on to the underlying text field.
    // They should only be enabled when the options are showing so shortcuts
    // can be used to navigate them.
    private sealed class AutocompleteCallbackAction<TIntent>(
        Func<TIntent, object?> onInvoke,
        Func<bool> isEnabledCallback) : CallbackAction<TIntent>(onInvoke)
        where TIntent : Intent
    {
        public override bool IsEnabled(TIntent intent) => isEnabledCallback();

        public override bool ConsumesKey(TIntent intent) => IsEnabled(intent);
    }
}

public sealed class AutocompleteHighlightedOption : InheritedNotifier<ValueNotifier<int>>
{
    public AutocompleteHighlightedOption(
        ValueNotifier<int> highlightIndexNotifier,
        Widget child,
        Key? key = null) : base(highlightIndexNotifier, child, key)
    {
    }

    public static int Of(BuildContext context)
    {
        return context.DependOnInheritedWidgetOfExactType<AutocompleteHighlightedOption>()?.Notifier?.Value ?? 0;
    }
}
