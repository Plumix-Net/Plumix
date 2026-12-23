using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/search.dart

/// <summary>Dart's top-level <c>showSearch</c>.</summary>
public static class MaterialSearch
{
    /// <summary>
    /// Shows a full screen search page and returns the search result selected by the user when the page is
    /// closed.
    /// </summary>
    public static Task<T?> ShowSearch<T>(
        BuildContext context,
        SearchDelegate<T> searchDelegate,
        string? query = "",
        bool useRootNavigator = false,
        bool maintainState = false)
    {
        searchDelegate.Query = query ?? searchDelegate.Query;
        searchDelegate.CurrentBody = SearchBody.Suggestions;
        var route = new SearchPageRoute<T>(searchDelegate, maintainState);
        Navigator.Of(context, rootNavigator: useRootNavigator).Push(route);
        return route.Popped;
    }
}

/// <summary>
/// Delegate for <see cref="MaterialSearch.ShowSearch{T}"/> to define the content of the search page.
/// </summary>
/// <remarks>
/// A delegate can serve one active search at a time. Call <see cref="Dispose"/> when it is no longer needed.
/// </remarks>
public abstract class SearchDelegate<T> : IDisposable
{
    private readonly ProxyAnimation _proxyAnimation = new(AnimationConstants.KAlwaysDismissedAnimation);

    protected SearchDelegate(
        string? searchFieldLabel = null,
        TextStyle? searchFieldStyle = null,
        InputDecorationThemeData? searchFieldDecorationTheme = null,
        TextInputType? keyboardType = null,
        TextInputAction textInputAction = TextInputAction.Search,
        bool autocorrect = true,
        bool enableSuggestions = true)
    {
        DebugAssertions.Assert(searchFieldStyle is null || searchFieldDecorationTheme is null);
        SearchFieldLabel = searchFieldLabel;
        SearchFieldStyle = searchFieldStyle;
        SearchFieldDecorationTheme = searchFieldDecorationTheme;
        KeyboardType = keyboardType;
        TextInputAction = textInputAction;
        Autocorrect = autocorrect;
        EnableSuggestions = enableSuggestions;
    }

    /// <summary>
    /// Suggestions shown in the body of the search page while the user types a query into the search field.
    /// </summary>
    public abstract Widget BuildSuggestions(BuildContext context);

    /// <summary>The results shown after the user submits a search from the search page.</summary>
    public abstract Widget BuildResults(BuildContext context);

    /// <summary>A widget to display before the current query in the app bar.</summary>
    public abstract Widget? BuildLeading(BuildContext context);

    /// <summary>Controls whether to imply the leading widget if <see cref="BuildLeading"/> returns null.</summary>
    public virtual bool? AutomaticallyImplyLeading { get; set; }

    /// <summary>The width of the leading widget in the app bar.</summary>
    public virtual double? LeadingWidth { get; set; }

    /// <summary>Widgets to display after the search query in the app bar.</summary>
    public abstract IReadOnlyList<Widget>? BuildActions(BuildContext context);

    /// <summary>Widget to display across the bottom of the app bar.</summary>
    public virtual IPreferredSizeWidget? BuildBottom(BuildContext context) => null;

    /// <summary>Widget to display a flexible space in the app bar.</summary>
    public virtual Widget? BuildFlexibleSpace(BuildContext context) => null;

    /// <summary>The theme used to configure the search page.</summary>
    public virtual ThemeData AppBarTheme(BuildContext context)
    {
        ThemeData theme = Theme.Of(context);
        ColorScheme colorScheme = theme.ColorScheme;
        return theme with
        {
            AppBarTheme = new AppBarThemeData
            {
                SystemOverlayStyle = colorScheme.Brightness == Brightness.Dark
                    ? SystemUiOverlayStyle.Light
                    : SystemUiOverlayStyle.Dark,
                BackgroundColor = colorScheme.Brightness == Brightness.Dark
                    ? Colors.Grey.Shade900
                    : Colors.White,
                IconTheme = theme.PrimaryIconTheme.CopyWith(color: Colors.Grey),
                TitleTextStyle = theme.TextTheme.TitleLarge,
                ToolbarTextStyle = theme.TextTheme.BodyMedium,
            },
            InputDecorationTheme = SearchFieldDecorationTheme
                ?? new InputDecorationThemeData(
                    hintStyle: SearchFieldStyle ?? theme.InputDecorationTheme.HintStyle,
                    border: InputBorder.None),
        };
    }

    /// <summary>
    /// The current query string shown in the app bar. Setting it programmatically moves the cursor to its end.
    /// </summary>
    public string Query
    {
        get => QueryTextController.Text;
        set => QueryTextController.Value = new TextEditingValue(
            text: value,
            selection: TextSelection.Collapsed(value.Length));
    }

    /// <summary>
    /// Transition from the suggestions returned by <see cref="BuildSuggestions"/> to the
    /// <see cref="Query"/> results returned by <see cref="BuildResults"/>.
    /// </summary>
    public virtual void ShowResults(BuildContext context)
    {
        FocusNode?.Unfocus();
        CurrentBody = SearchBody.Results;
    }

    /// <summary>
    /// Transition from showing the results returned by <see cref="BuildResults"/> to showing the suggestions
    /// returned by <see cref="BuildSuggestions"/>.
    /// </summary>
    public virtual void ShowSuggestions(BuildContext context)
    {
        DebugAssertions.Assert(
            FocusNode is not null,
            "_focusNode must be set by route before showSuggestions is called.");
        FocusNode!.RequestFocus();
        CurrentBody = SearchBody.Suggestions;
    }

    /// <summary>
    /// Closes the search page and returns to the underlying route. <paramref name="result"/> is what
    /// <see cref="MaterialSearch.ShowSearch{T}"/> returns.
    /// </summary>
    public virtual void Close(BuildContext context, T result)
    {
        CurrentBody = null;
        FocusNode?.Unfocus();
        NavigatorState navigator = Navigator.Of(context);
        navigator.PopUntil(route => ReferenceEquals(route, Route));
        navigator.Pop(result);
    }

    // Dart's `_pop`: closes the search page without a result.
    internal void Pop(BuildContext context)
    {
        CurrentBody = null;
        FocusNode?.Unfocus();
        NavigatorState navigator = Navigator.Of(context);
        navigator.PopUntil(route => ReferenceEquals(route, Route));
        navigator.Pop();
    }

    /// <summary>The hint text shown in the search field when it is empty.</summary>
    public virtual string? SearchFieldLabel { get; }

    /// <summary>The style of <see cref="SearchFieldLabel"/>.</summary>
    public virtual TextStyle? SearchFieldStyle { get; }

    /// <summary>The input decoration theme of the search field.</summary>
    public virtual InputDecorationThemeData? SearchFieldDecorationTheme { get; }

    /// <summary>The type of action button to use for the keyboard.</summary>
    public virtual TextInputType? KeyboardType { get; }

    /// <summary>Whether to enable autocorrection.</summary>
    public virtual bool Autocorrect { get; }

    /// <summary>Whether to show input suggestions as the user types.</summary>
    public virtual bool EnableSuggestions { get; }

    /// <summary>The text input action configuring the soft keyboard to a particular action button.</summary>
    public virtual TextInputAction TextInputAction { get; }

    /// <summary>
    /// Triggered when the search pages fades in or out. Usually passed to an icon of the app bar.
    /// </summary>
    public virtual Animation<double> TransitionAnimation => _proxyAnimation;

    // The focus node to use for manipulating focus on the search page. It is managed, owned and set by the
    // search page using this delegate.
    internal FocusNode? FocusNode { get; set; }

    internal TextEditingController QueryTextController { get; } = new();

    internal ProxyAnimation ProxyAnimation => _proxyAnimation;

    internal ValueNotifier<SearchBody?> CurrentBodyNotifier { get; } = new(null);

    internal SearchBody? CurrentBody
    {
        get => CurrentBodyNotifier.Value;
        set => CurrentBodyNotifier.Value = value;
    }

    internal SearchPageRoute<T>? Route { get; set; }

    /// <summary>Releases the resources. An override must call the base method.</summary>
    public virtual void Dispose()
    {
        CurrentBodyNotifier.Dispose();
        FocusNode?.Dispose();
        QueryTextController.Dispose();
        _proxyAnimation.Parent = null;
        GC.SuppressFinalize(this);
    }
}

/// <summary>Describes the body that is currently shown under the app bar in the search page.</summary>
internal enum SearchBody
{
    /// <summary>Suggested queries are shown in the body.</summary>
    Suggestions,

    /// <summary>Search results are currently shown in the body.</summary>
    Results,
}

internal sealed class SearchPageRoute<T> : PageRoute
{
    internal override Type ResultType => typeof(T);

    private Task<T?>? _typedCompleted;
    private Task<T?>? _typedPopped;

    public SearchPageRoute(SearchDelegate<T> searchDelegate, bool maintainState)
        : base(maintainState: maintainState)
    {
        SearchDelegate = searchDelegate;
        DebugAssertions.Assert(
            searchDelegate.Route is null,
            $"The {searchDelegate.GetType()} instance is currently used by another active "
            + "search. Please close that search by calling close() on the SearchDelegate "
            + "before opening another search with the same delegate instance.");
        searchDelegate.Route = this;
    }

    public SearchDelegate<T> SearchDelegate { get; }

    /// <summary>Completes after the reverse transition and overlay disposal.</summary>
    public new Task<T?> Completed => _typedCompleted ??= CompletedAs<T>();

    public new Task<T?> Popped => _typedPopped ??= PoppedAs<T>();

    public override Color? BarrierColor => null;

    public override string? BarrierLabel => null;

    public override TimeSpan TransitionDuration => TimeSpan.FromMilliseconds(300);

    public override Widget BuildTransitions(
        BuildContext context,
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        Widget child)
    {
        return new FadeTransition(opacity: animation, child: child);
    }

    protected override Animation<double> CreateAnimation()
    {
        Animation<double> animation = base.CreateAnimation();
        SearchDelegate.ProxyAnimation.Parent = animation;
        return animation;
    }

    public override Widget BuildPage(BuildContext context)
    {
        return new SearchPage<T>(searchDelegate: SearchDelegate, animation: Animation);
    }

    public override void DidComplete(object? result)
    {
        base.DidComplete(result);
        DebugAssertions.Assert(ReferenceEquals(SearchDelegate.Route, this));
        SearchDelegate.Route = null;
        SearchDelegate.CurrentBody = null;
    }
}

internal sealed class SearchPage<T>(SearchDelegate<T> searchDelegate, Animation<double> animation) : StatefulWidget
{
    public SearchDelegate<T> SearchDelegate { get; } = searchDelegate;

    public Animation<double> Animation { get; } = animation;

    public override State CreateState() => new SearchPageState<T>();
}

internal sealed class SearchPageState<T> : State<SearchPage<T>>
{
    // This node is owned, but not hosted by, the search page. Hosting is done by the text field.
    private readonly FocusNode _focusNode;

    public SearchPageState()
    {
        _focusNode = new FocusNode(onKeyEvent: (_, @event) =>
        {
            // When the user presses the escape key, close the search page.
            if (@event is KeyDownEvent && @event.LogicalKey.Equals(LogicalKeyboardKey.Escape))
            {
                Widget.SearchDelegate.Pop(Context);
                return KeyEventResult.Handled;
            }

            return KeyEventResult.Ignored;
        });
    }

    public override void InitState()
    {
        base.InitState();
        Widget.SearchDelegate.QueryTextController.AddListener(OnQueryChanged);
        Widget.Animation.AddStatusListener(OnAnimationStatusChanged);
        Widget.SearchDelegate.CurrentBodyNotifier.AddListener(OnSearchBodyChanged);
        _focusNode.AddListener(OnFocusChanged);
        Widget.SearchDelegate.FocusNode = _focusNode;
    }

    public override void Dispose()
    {
        base.Dispose();
        Widget.SearchDelegate.QueryTextController.RemoveListener(OnQueryChanged);
        Widget.Animation.RemoveStatusListener(OnAnimationStatusChanged);
        Widget.SearchDelegate.CurrentBodyNotifier.RemoveListener(OnSearchBodyChanged);
        Widget.SearchDelegate.FocusNode = null;
        _focusNode.Dispose();
    }

    private void OnAnimationStatusChanged(AnimationStatus status)
    {
        if (status != AnimationStatus.Completed)
        {
            return;
        }

        Widget.Animation.RemoveStatusListener(OnAnimationStatusChanged);
        if (Widget.SearchDelegate.CurrentBody == SearchBody.Suggestions)
        {
            _focusNode.RequestFocus();
        }
    }

    public override void DidUpdateWidget(SearchPage<T> oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        SearchDelegate<T> oldDelegate = oldWidget.SearchDelegate;
        SearchDelegate<T> searchDelegate = Widget.SearchDelegate;
        if (!ReferenceEquals(searchDelegate, oldDelegate))
        {
            oldDelegate.QueryTextController.RemoveListener(OnQueryChanged);
            searchDelegate.QueryTextController.AddListener(OnQueryChanged);
            oldDelegate.CurrentBodyNotifier.RemoveListener(OnSearchBodyChanged);
            searchDelegate.CurrentBodyNotifier.AddListener(OnSearchBodyChanged);
            oldDelegate.FocusNode = null;
            searchDelegate.FocusNode = _focusNode;
        }
    }

    private void OnFocusChanged()
    {
        if (_focusNode.HasFocus && Widget.SearchDelegate.CurrentBody != SearchBody.Suggestions)
        {
            Widget.SearchDelegate.ShowSuggestions(Context);
        }
    }

    private void OnQueryChanged()
    {
        SetState(static () =>
        {
            // rebuild ourselves because query changed.
        });
    }

    private void OnSearchBodyChanged()
    {
        SetState(static () =>
        {
            // rebuild ourselves because search body changed.
        });
    }

    public override Widget Build(BuildContext context)
    {
        DebugAssertions.Assert(MaterialDebug.DebugCheckHasMaterialLocalizations(context));
        SearchDelegate<T> searchDelegate = Widget.SearchDelegate;
        ThemeData theme = searchDelegate.AppBarTheme(context);
        string searchFieldLabel = searchDelegate.SearchFieldLabel
            ?? MaterialLocalizations.Of(context).SearchFieldLabel;
        Widget? body = searchDelegate.CurrentBody switch
        {
            SearchBody.Suggestions => new KeyedSubtree(
                key: new ValueKey<SearchBody>(SearchBody.Suggestions),
                child: searchDelegate.BuildSuggestions(context)),
            SearchBody.Results => new KeyedSubtree(
                key: new ValueKey<SearchBody>(SearchBody.Results),
                child: searchDelegate.BuildResults(context)),
            _ => null,
        };

        string routeName = theme.Platform is TargetPlatform.IOS or TargetPlatform.MacOS
            ? string.Empty
            : searchFieldLabel;

        return new Semantics(
            explicitChildNodes: true,
            scopesRoute: true,
            namesRoute: true,
            label: routeName,
            child: new Theme(
                data: theme,
                child: new Scaffold(
                    appBar: new AppBar(
                        leadingWidth: searchDelegate.LeadingWidth,
                        automaticallyImplyLeading: searchDelegate.AutomaticallyImplyLeading ?? true,
                        leading: searchDelegate.BuildLeading(context),
                        title: new Semantics(
                            inputType: SemanticsInputType.Search,
                            child: new TextField(
                                controller: searchDelegate.QueryTextController,
                                focusNode: _focusNode,
                                style: searchDelegate.SearchFieldStyle ?? theme.TextTheme.TitleLarge,
                                textInputAction: searchDelegate.TextInputAction,
                                autocorrect: searchDelegate.Autocorrect,
                                enableSuggestions: searchDelegate.EnableSuggestions,
                                keyboardType: searchDelegate.KeyboardType,
                                onSubmitted: _ => Widget.SearchDelegate.ShowResults(context),
                                decoration: new InputDecoration(hintText: searchFieldLabel))),
                        flexibleSpace: searchDelegate.BuildFlexibleSpace(context),
                        actions: searchDelegate.BuildActions(context),
                        bottom: searchDelegate.BuildBottom(context)),
                    body: new AnimatedSwitcher(duration: TimeSpan.FromMilliseconds(300), child: body))));
    }
}
