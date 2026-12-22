using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/search_anchor.dart

public delegate Widget SearchAnchorChildBuilder(BuildContext context, SearchController controller);

public delegate ValueTask<IReadOnlyList<Widget>> SuggestionsBuilder(BuildContext context, SearchController controller);

public delegate Widget ViewBuilder(IReadOnlyList<Widget> suggestions);

internal static class SearchViewChoreography
{
    internal static readonly TimeSpan OpenViewDuration = TimeSpan.FromMilliseconds(600);
    internal static readonly TimeSpan AnchorFadeDuration = TimeSpan.FromMilliseconds(150);
    internal static readonly Curve ViewFadeOnInterval = new Interval(0.0, 1.0 / 2.0);
    internal static readonly Curve ViewIconsFadeOnInterval = new Interval(1.0 / 6.0, 2.0 / 6.0);
    internal static readonly Curve ViewDividerFadeOnInterval = new Interval(0.0, 1.0 / 6.0);
    internal static readonly Curve ViewListFadeOnInterval = new Interval(133.0 / 600.0, 233.0 / 600.0);
    internal const double DisableSearchBarOpacity = 0.38;

    internal static double ClampDouble(double value, double min, double max)
    {
        // Mirrors Dart's clampDouble: no min <= max validation, max wins on conflict.
        if (value < min)
        {
            value = min;
        }

        return value > max ? max : value;
    }
}

public sealed class SearchController : TextEditingController
{
    private SearchAnchor.SearchAnchorState? _anchor;

    public SearchController(string text = "") : base(text)
    {
    }

    public bool IsAttached => _anchor is not null;

    public bool IsOpen
    {
        get
        {
            EnsureAttached();
            return _anchor!.ViewIsOpen;
        }
    }

    public void OpenView()
    {
        EnsureAttached();
        _anchor!.OpenView();
    }

    public void CloseView(string? selectedText)
    {
        EnsureAttached();
        _anchor!.CloseView(selectedText);
    }

    internal void Attach(SearchAnchor.SearchAnchorState anchor)
    {
        _anchor = anchor;
    }

    internal void Detach(SearchAnchor.SearchAnchorState anchor)
    {
        if (ReferenceEquals(_anchor, anchor))
        {
            _anchor = null;
        }
    }

    private void EnsureAttached()
    {
        if (_anchor is null)
        {
            throw new InvalidOperationException("SearchController is not attached to a SearchAnchor.");
        }
    }
}

public class SearchAnchor : StatefulWidget
{
    public SearchAnchor(
        SearchAnchorChildBuilder builder,
        SuggestionsBuilder suggestionsBuilder,
        bool? isFullScreen = null,
        SearchController? searchController = null,
        ViewBuilder? viewBuilder = null,
        Widget? viewLeading = null,
        IReadOnlyList<Widget>? viewTrailing = null,
        string? viewHintText = null,
        Color? viewBackgroundColor = null,
        double? viewElevation = null,
        Color? viewSurfaceTintColor = null,
        BorderSide? viewSide = null,
        OutlinedBorder? viewShape = null,
        EdgeInsetsGeometry? viewBarPadding = null,
        double? headerHeight = null,
        TextStyle? headerTextStyle = null,
        TextStyle? headerHintStyle = null,
        Color? dividerColor = null,
        BoxConstraints? viewConstraints = null,
        EdgeInsetsGeometry? viewPadding = null,
        bool? shrinkWrap = null,
        TextCapitalization? textCapitalization = null,
        Action<string>? viewOnChanged = null,
        Action<string>? viewOnSubmitted = null,
        Action? viewOnClose = null,
        Action? viewOnOpen = null,
        TextInputActionType? textInputAction = null,
        TextInputType? keyboardType = null,
        bool enabled = true,
        SmartDashesType? smartDashesType = null,
        SmartQuotesType? smartQuotesType = null,
        Key? key = null,
        bool enableTapHandling = true) : base(key)
    {
        Builder = builder ?? throw new ArgumentNullException(nameof(builder));
        SuggestionsBuilder = suggestionsBuilder ?? throw new ArgumentNullException(nameof(suggestionsBuilder));
        IsFullScreen = isFullScreen;
        SearchController = searchController;
        ViewBuilder = viewBuilder;
        ViewLeading = viewLeading;
        ViewTrailing = viewTrailing;
        ViewHintText = viewHintText;
        ViewBackgroundColor = viewBackgroundColor;
        ViewElevation = viewElevation;
        ViewSurfaceTintColor = viewSurfaceTintColor;
        ViewSide = viewSide;
        ViewShape = viewShape;
        ViewBarPadding = viewBarPadding;
        HeaderHeight = headerHeight;
        HeaderTextStyle = headerTextStyle;
        HeaderHintStyle = headerHintStyle;
        DividerColor = dividerColor;
        ViewConstraints = viewConstraints;
        ViewPadding = viewPadding;
        ShrinkWrap = shrinkWrap;
        TextCapitalization = textCapitalization;
        ViewOnChanged = viewOnChanged;
        ViewOnSubmitted = viewOnSubmitted;
        ViewOnClose = viewOnClose;
        ViewOnOpen = viewOnOpen;
        TextInputAction = textInputAction;
        KeyboardType = keyboardType;
        Enabled = enabled;
        SmartDashesType = smartDashesType;
        SmartQuotesType = smartQuotesType;
        EnableTapHandling = enableTapHandling;
    }

    public bool? IsFullScreen { get; }
    public SearchController? SearchController { get; }
    public ViewBuilder? ViewBuilder { get; }
    public Widget? ViewLeading { get; }
    public IReadOnlyList<Widget>? ViewTrailing { get; }
    public string? ViewHintText { get; }
    public Color? ViewBackgroundColor { get; }
    public double? ViewElevation { get; }
    public Color? ViewSurfaceTintColor { get; }
    public BorderSide? ViewSide { get; }
    public OutlinedBorder? ViewShape { get; }
    public EdgeInsetsGeometry? ViewBarPadding { get; }
    public double? HeaderHeight { get; }
    public TextStyle? HeaderTextStyle { get; }
    public TextStyle? HeaderHintStyle { get; }
    public Color? DividerColor { get; }
    public BoxConstraints? ViewConstraints { get; }
    public EdgeInsetsGeometry? ViewPadding { get; }
    public bool? ShrinkWrap { get; }
    public TextCapitalization? TextCapitalization { get; }
    public Action<string>? ViewOnChanged { get; }
    public Action<string>? ViewOnSubmitted { get; }
    public Action? ViewOnClose { get; }
    public Action? ViewOnOpen { get; }
    public SearchAnchorChildBuilder Builder { get; }
    public SuggestionsBuilder SuggestionsBuilder { get; }
    public TextInputActionType? TextInputAction { get; }
    public TextInputType? KeyboardType { get; }
    public bool Enabled { get; }
    public SmartDashesType? SmartDashesType { get; }
    public SmartQuotesType? SmartQuotesType { get; }

    /// <summary>
    /// Whether to wrap the widget returned by <see cref="Builder"/> with a <see cref="GestureDetector"/>
    /// that opens the search view route when tapped.
    /// </summary>
    /// <remarks>
    /// Defaults to true. Keep it for a passive widget, such as an <see cref="Icon"/>: the outer detector
    /// handles taps and provides tap semantics. Set it to false if the widget returned by
    /// <see cref="Builder"/> handles its own tap gestures (such as a <see cref="SearchBar"/> or
    /// <see cref="IconButton"/>) to avoid duplicate gestures and semantics actions. <see cref="Bar"/> sets
    /// it to false.
    /// </remarks>
    public bool EnableTapHandling { get; }

    /// <summary>Creates a <see cref="SearchAnchor"/> that has a <see cref="SearchBar"/> which opens a search
    /// view.</summary>
    /// <remarks>
    /// If <c>barFocusNode</c> is non-null, it is passed to the search bar as
    /// <see cref="SearchBar.FocusNode"/>. The search bar does not dispose it, so the caller is responsible
    /// for disposing it when it is no longer needed. If null, the search bar creates and manages its own
    /// focus node. The text field in the search view always uses its own focus node.
    /// </remarks>
    public static SearchAnchor Bar(
        SuggestionsBuilder suggestionsBuilder,
        Widget? barLeading = null,
        IReadOnlyList<Widget>? barTrailing = null,
        string? barHintText = null,
        Action? onTap = null,
        Action<string>? onSubmitted = null,
        Action<string>? onChanged = null,
        Action? onClose = null,
        Action? onOpen = null,
        WidgetStateProperty<double?>? barElevation = null,
        IWidgetStateProperty<Color?>? barBackgroundColor = null,
        IWidgetStateProperty<Color?>? barOverlayColor = null,
        WidgetStateProperty<BorderSide?>? barSide = null,
        WidgetStateProperty<OutlinedBorder?>? barShape = null,
        WidgetStateProperty<EdgeInsetsGeometry?>? barPadding = null,
        EdgeInsetsGeometry? viewBarPadding = null,
        IWidgetStateProperty<TextStyle?>? barTextStyle = null,
        IWidgetStateProperty<TextStyle?>? barHintStyle = null,
        ViewBuilder? viewBuilder = null,
        Widget? viewLeading = null,
        IReadOnlyList<Widget>? viewTrailing = null,
        string? viewHintText = null,
        Color? viewBackgroundColor = null,
        double? viewElevation = null,
        BorderSide? viewSide = null,
        OutlinedBorder? viewShape = null,
        double? viewHeaderHeight = null,
        TextStyle? viewHeaderTextStyle = null,
        TextStyle? viewHeaderHintStyle = null,
        Color? dividerColor = null,
        BoxConstraints? constraints = null,
        BoxConstraints? viewConstraints = null,
        EdgeInsetsGeometry? viewPadding = null,
        bool? shrinkWrap = null,
        bool? isFullScreen = null,
        SearchController? searchController = null,
        TextCapitalization? textCapitalization = null,
        TextInputActionType? textInputAction = null,
        TextInputType? keyboardType = null,
        EdgeInsets? scrollPadding = null,
        EditableTextContextMenuBuilder? contextMenuBuilder = null,
        bool enabled = true,
        SmartDashesType? smartDashesType = null,
        SmartQuotesType? smartQuotesType = null,
        Key? key = null,
        FocusNode? barFocusNode = null)
    {
        return new SearchAnchorWithSearchBar(
            suggestionsBuilder: suggestionsBuilder,
            barLeading: barLeading,
            barTrailing: barTrailing,
            barHintText: barHintText,
            onTap: onTap,
            onSubmitted: onSubmitted,
            onChanged: onChanged,
            onClose: onClose,
            onOpen: onOpen,
            barElevation: barElevation,
            barBackgroundColor: barBackgroundColor,
            barOverlayColor: barOverlayColor,
            barSide: barSide,
            barShape: barShape,
            barPadding: barPadding,
            viewBarPadding: viewBarPadding,
            barTextStyle: barTextStyle,
            barHintStyle: barHintStyle,
            viewBuilder: viewBuilder,
            viewLeading: viewLeading,
            viewTrailing: viewTrailing,
            viewHintText: viewHintText,
            viewBackgroundColor: viewBackgroundColor,
            viewElevation: viewElevation,
            viewSide: viewSide,
            viewShape: viewShape,
            viewHeaderHeight: viewHeaderHeight,
            viewHeaderTextStyle: viewHeaderTextStyle,
            viewHeaderHintStyle: viewHeaderHintStyle,
            dividerColor: dividerColor,
            constraints: constraints,
            viewConstraints: viewConstraints,
            viewPadding: viewPadding,
            shrinkWrap: shrinkWrap,
            isFullScreen: isFullScreen,
            searchController: searchController,
            textCapitalization: textCapitalization,
            textInputAction: textInputAction,
            keyboardType: keyboardType,
            scrollPadding: scrollPadding,
            contextMenuBuilder: contextMenuBuilder,
            enabled: enabled,
            smartDashesType: smartDashesType,
            smartQuotesType: smartQuotesType,
            key: key,
            barFocusNode: barFocusNode);
    }

    public override State CreateState()
    {
        return new SearchAnchorState();
    }

    public sealed class SearchAnchorState : State<SearchAnchor>
    {
        private readonly GlobalKey _anchorKey = new GlobalObjectKey<State>(new object());
        private bool _anchorIsVisible = true;
        private SearchController? _internalSearchController;
        private SearchViewRoute? _route;
        private Size? _screenSize;

                internal bool ViewIsOpen => !_anchorIsVisible;

        private SearchController ControllerInstance =>
            Widget.SearchController ?? (_internalSearchController ??= new SearchController());

        public override void InitState()
        {
            base.InitState();
            ControllerInstance.Attach(this);
        }

        public override void DidChangeDependencies()
        {
            base.DidChangeDependencies();
            Size updatedScreenSize = MediaQuery.Of(Context).Size;
            if (_screenSize is not null && _screenSize != updatedScreenSize
                && ControllerInstance.IsOpen && !GetShowFullScreenView())
            {
                CloseView(null);
            }

            _screenSize = updatedScreenSize;
        }

        public override void DidUpdateWidget(SearchAnchor oldWidget)
        {
            base.DidUpdateWidget(oldWidget);
            if (!ReferenceEquals(oldWidget.SearchController, Widget.SearchController))
            {
                oldWidget.SearchController?.Detach(this);
                ControllerInstance.Attach(this);
            }
        }

        public override void Dispose()
        {
            Widget.SearchController?.Detach(this);
            _internalSearchController?.Detach(this);
            bool usingExternalController = Widget.SearchController is not null;
            if (_route is not null && _route.Navigator is not null)
            {
                _route.Dismiss(disposeController: !usingExternalController);
                if (usingExternalController)
                {
                    _internalSearchController?.Dispose();
                }
            }
            else
            {
                _internalSearchController?.Dispose();
            }

            base.Dispose();
        }

        public override Widget Build(BuildContext context)
        {
            Widget child = Widget.Builder(context, ControllerInstance);
            if (Widget.EnableTapHandling)
            {
                child = new GestureDetector(onTap: OpenView, child: child);
            }

            return new AnimatedOpacity(
                opacity: GetOpacity(),
                duration: SearchViewChoreography.AnchorFadeDuration,
                key: _anchorKey,
                child: new IgnorePointer(ignoring: !Widget.Enabled, child: child));
        }

        internal void OpenView()
        {
            NavigatorState navigator = Navigator.Of(Context);
            _route = new SearchViewRoute(
                anchorKey: _anchorKey,
                toggleVisibility: ToggleVisibility,
                searchController: ControllerInstance,
                suggestionsBuilder: Widget.SuggestionsBuilder,
                viewBuilder: Widget.ViewBuilder,
                viewLeading: Widget.ViewLeading,
                viewTrailing: Widget.ViewTrailing,
                viewHintText: Widget.ViewHintText,
                viewBackgroundColor: Widget.ViewBackgroundColor,
                viewElevation: Widget.ViewElevation,
                viewSurfaceTintColor: Widget.ViewSurfaceTintColor,
                viewSide: Widget.ViewSide,
                viewShape: Widget.ViewShape,
                viewBarPadding: Widget.ViewBarPadding,
                viewHeaderHeight: Widget.HeaderHeight,
                viewHeaderTextStyle: Widget.HeaderTextStyle,
                viewHeaderHintStyle: Widget.HeaderHintStyle,
                dividerColor: Widget.DividerColor,
                viewConstraints: Widget.ViewConstraints,
                viewPadding: Widget.ViewPadding,
                shrinkWrap: Widget.ShrinkWrap,
                textCapitalization: Widget.TextCapitalization,
                viewOnChanged: Widget.ViewOnChanged,
                viewOnSubmitted: Widget.ViewOnSubmitted,
                viewOnOpen: Widget.ViewOnOpen,
                viewOnClose: Widget.ViewOnClose,
                textInputAction: Widget.TextInputAction,
                keyboardType: Widget.KeyboardType,
                smartDashesType: Widget.SmartDashesType,
                smartQuotesType: Widget.SmartQuotesType,
                capturedThemes: InheritedTheme.Capture(from: Context, to: navigator.Context),
                textDirection: Directionality.Of(Context),
                showFullScreenView: GetShowFullScreenView());
            navigator.Push(_route);
        }

        internal void CloseView(string? selectedText)
        {
            if (selectedText is not null)
            {
                ControllerInstance.Value = new TextEditingValue(selectedText);
            }

            Navigator.Of(Context).Pop();
        }

        internal bool GetShowFullScreenView()
        {
            if (Widget.IsFullScreen.HasValue)
            {
                return Widget.IsFullScreen.Value;
            }

            return Theme.Of(Context).Platform
                is TargetPlatform.IOS or TargetPlatform.Android or TargetPlatform.Fuchsia;
        }

        private double GetOpacity()
        {
            if (!Widget.Enabled)
            {
                return SearchViewChoreography.DisableSearchBarOpacity;
            }

            return _anchorIsVisible ? 1.0 : 0.0;
        }

        private bool ToggleVisibility()
        {
            SetState(() => _anchorIsVisible = !_anchorIsVisible);
            return _anchorIsVisible;
        }
    }

    internal sealed class SearchViewRoute : PopupRoute
    {
        private readonly GlobalKey _anchorKey;
        private readonly Func<bool>? _toggleVisibility;
        private readonly SearchController _searchController;
        private readonly SuggestionsBuilder _suggestionsBuilder;
        private readonly ViewBuilder? _viewBuilder;
        private readonly Widget? _viewLeading;
        private readonly IReadOnlyList<Widget>? _viewTrailing;
        private readonly string? _viewHintText;
        private readonly Color? _viewBackgroundColor;
        private readonly double? _viewElevation;
        private readonly Color? _viewSurfaceTintColor;
        private readonly BorderSide? _viewSide;
        private readonly OutlinedBorder? _viewShape;
        private readonly EdgeInsetsGeometry? _viewBarPadding;
        private readonly double? _viewHeaderHeight;
        private readonly TextStyle? _viewHeaderTextStyle;
        private readonly TextStyle? _viewHeaderHintStyle;
        private readonly Color? _dividerColor;
        private readonly BoxConstraints? _viewConstraints;
        private readonly EdgeInsetsGeometry? _viewPadding;
        private readonly bool? _shrinkWrap;
        private readonly TextCapitalization? _textCapitalization;
        private readonly Action<string>? _viewOnChanged;
        private readonly Action<string>? _viewOnSubmitted;
        private readonly Action? _viewOnOpen;
        private readonly Action? _viewOnClose;
        private readonly TextInputActionType? _textInputAction;
        private readonly TextInputType? _keyboardType;
        private readonly SmartDashesType? _smartDashesType;
        private readonly SmartQuotesType? _smartQuotesType;
        private readonly CapturedThemes _capturedThemes;
        private readonly TextDirection? _textDirection;
        private readonly bool _showFullScreenView;
        private readonly RectTween _rectTween = new();
        private SearchViewThemeData? _viewDefaults;
        private SearchViewThemeData? _viewTheme;
        private CurvedAnimation? _curvedAnimation;
        private CurvedAnimation? _viewFadeOnIntervalCurve;
        private bool _willDisposeSearchController;

        public SearchViewRoute(
            GlobalKey anchorKey,
            Func<bool>? toggleVisibility,
            SearchController searchController,
            SuggestionsBuilder suggestionsBuilder,
            ViewBuilder? viewBuilder,
            Widget? viewLeading,
            IReadOnlyList<Widget>? viewTrailing,
            string? viewHintText,
            Color? viewBackgroundColor,
            double? viewElevation,
            Color? viewSurfaceTintColor,
            BorderSide? viewSide,
            OutlinedBorder? viewShape,
            EdgeInsetsGeometry? viewBarPadding,
            double? viewHeaderHeight,
            TextStyle? viewHeaderTextStyle,
            TextStyle? viewHeaderHintStyle,
            Color? dividerColor,
            BoxConstraints? viewConstraints,
            EdgeInsetsGeometry? viewPadding,
            bool? shrinkWrap,
            TextCapitalization? textCapitalization,
            Action<string>? viewOnChanged,
            Action<string>? viewOnSubmitted,
            Action? viewOnOpen,
            Action? viewOnClose,
            TextInputActionType? textInputAction,
            TextInputType? keyboardType,
            SmartDashesType? smartDashesType,
            SmartQuotesType? smartQuotesType,
            CapturedThemes capturedThemes,
            TextDirection? textDirection,
            bool showFullScreenView) : base()
        {
            _anchorKey = anchorKey;
            _toggleVisibility = toggleVisibility;
            _searchController = searchController;
            _suggestionsBuilder = suggestionsBuilder;
            _viewBuilder = viewBuilder;
            _viewLeading = viewLeading;
            _viewTrailing = viewTrailing;
            _viewHintText = viewHintText;
            _viewBackgroundColor = viewBackgroundColor;
            _viewElevation = viewElevation;
            _viewSurfaceTintColor = viewSurfaceTintColor;
            _viewSide = viewSide;
            _viewShape = viewShape;
            _viewBarPadding = viewBarPadding;
            _viewHeaderHeight = viewHeaderHeight;
            _viewHeaderTextStyle = viewHeaderTextStyle;
            _viewHeaderHintStyle = viewHeaderHintStyle;
            _dividerColor = dividerColor;
            _viewConstraints = viewConstraints;
            _viewPadding = viewPadding;
            _shrinkWrap = shrinkWrap;
            _textCapitalization = textCapitalization;
            _viewOnChanged = viewOnChanged;
            _viewOnSubmitted = viewOnSubmitted;
            _viewOnOpen = viewOnOpen;
            _viewOnClose = viewOnClose;
            _textInputAction = textInputAction;
            _keyboardType = keyboardType;
            _smartDashesType = smartDashesType;
            _smartQuotesType = smartQuotesType;
            _capturedThemes = capturedThemes;
            _textDirection = textDirection;
            _showFullScreenView = showFullScreenView;
        }

        public override Color? BarrierColor => Colors.Transparent;

        public override bool BarrierDismissible => true;

        public override string? BarrierLabel => "Dismiss";

        public override TimeSpan TransitionDuration => SearchViewChoreography.OpenViewDuration;

        public override TickerFuture DidPush()
        {
            DebugAssertions.Assert(_anchorKey.CurrentContext is not null);
            BuildContext anchorContext = _anchorKey.CurrentContext!;
            UpdateViewConfig(anchorContext);
            UpdateTweens(anchorContext);
            _toggleVisibility?.Invoke();
            _viewOnOpen?.Invoke();
            return base.DidPush();
        }

        public override bool DidPop(object? result)
        {
            DebugAssertions.Assert(_anchorKey.CurrentContext is not null);
            UpdateTweens(_anchorKey.CurrentContext!);
            _toggleVisibility?.Invoke();
            _viewOnClose?.Invoke();
            SchedulerBinding.Instance.AddPostFrameCallback(_ =>
            {
                BuildContext? context = _anchorKey.CurrentContext;
                if (context is not null)
                {
                    FocusScope.Of(context).Unfocus();
                }
            });
            return base.DidPop(result);
        }

        internal void Dismiss(bool disposeController)
        {
            _willDisposeSearchController = disposeController;
            if (IsActive)
            {
                Navigator?.RemoveRoute(this);
            }
        }

        public override void Dispose()
        {
            _curvedAnimation?.Dispose();
            _viewFadeOnIntervalCurve?.Dispose();
            if (_willDisposeSearchController)
            {
                _searchController.Dispose();
            }

            base.Dispose();
        }

        public override Widget BuildPage(BuildContext context)
        {
            return new Directionality(
                _textDirection ?? TextDirection.Ltr,
                new AnimatedBuilder(
                    animation: Animation,
                    builder: (builderContext, _) =>
                    {
                        _curvedAnimation ??= new CurvedAnimation(
                            Animation,
                            Curves.EaseInOutCubicEmphasized,
                            new FlippedCurve(Curves.EaseInOutCubicEmphasized));
                        Rect viewRect = _rectTween.Transform(_curvedAnimation.Value)!.Value;
                        double topPadding = _showFullScreenView
                            ? LerpDouble(0.0, MediaQuery.PaddingOf(builderContext).Top, _curvedAnimation.Value)
                            : 0.0;
                        _viewFadeOnIntervalCurve ??= new CurvedAnimation(
                            Animation,
                            SearchViewChoreography.ViewFadeOnInterval,
                            new FlippedCurve(SearchViewChoreography.ViewFadeOnInterval));
                        return new FadeTransition(
                            opacity: _viewFadeOnIntervalCurve,
                            child: _capturedThemes.Wrap(new ViewContent(
                                animation: _curvedAnimation,
                                topPadding: topPadding,
                                viewMaxWidth: _rectTween.End!.Value.Width,
                                viewRect: viewRect,
                                searchController: _searchController,
                                suggestionsBuilder: _suggestionsBuilder,
                                viewBuilder: _viewBuilder,
                                viewLeading: _viewLeading,
                                viewTrailing: _viewTrailing,
                                viewHintText: _viewHintText,
                                viewBackgroundColor: _viewBackgroundColor,
                                viewElevation: _viewElevation,
                                viewSurfaceTintColor: _viewSurfaceTintColor,
                                viewSide: _viewSide,
                                viewShape: _viewShape,
                                viewBarPadding: _viewBarPadding,
                                viewHeaderHeight: _viewHeaderHeight,
                                viewHeaderTextStyle: _viewHeaderTextStyle,
                                viewHeaderHintStyle: _viewHeaderHintStyle,
                                dividerColor: _dividerColor,
                                viewConstraints: _viewConstraints,
                                viewPadding: _viewPadding,
                                shrinkWrap: _shrinkWrap,
                                textCapitalization: _textCapitalization,
                                viewOnChanged: _viewOnChanged,
                                viewOnSubmitted: _viewOnSubmitted,
                                textInputAction: _textInputAction,
                                keyboardType: _keyboardType,
                                smartDashesType: _smartDashesType,
                                smartQuotesType: _smartQuotesType,
                                showFullScreenView: _showFullScreenView)));
                    }));
        }

        internal Rect? GetRect()
        {
            BuildContext? context = _anchorKey.CurrentContext;
            if (context is null)
            {
                return null;
            }

            var searchBarBox = (RenderBox)context.FindRenderObject()!;
            RenderObject? navigatorBox = Navigator!.Context.FindRenderObject();
            Offset boxLocation = searchBarBox.LocalToGlobal(default, ancestor: navigatorBox);
            return boxLocation & searchBarBox.Size;
        }

        private void UpdateViewConfig(BuildContext context)
        {
            _viewDefaults = SearchViewDefaultsM3.Resolve(Theme.Of(context), _showFullScreenView);
            _viewTheme = SearchViewTheme.Of(context);
        }

        private void UpdateTweens(BuildContext context)
        {
            var navigatorBox = (RenderBox)Navigator!.Context.FindRenderObject()!;
            Size screenSize = navigatorBox.Size;
            Rect anchorRect = GetRect() ?? default;
            BoxConstraints effectiveConstraints =
                _viewConstraints ?? _viewTheme!.Constraints ?? _viewDefaults!.Constraints!.Value;
            _rectTween.Begin = anchorRect;

            double viewWidth = SearchViewChoreography.ClampDouble(
                anchorRect.Width, effectiveConstraints.MinWidth, effectiveConstraints.MaxWidth);
            double viewHeight = SearchViewChoreography.ClampDouble(
                screenSize.Height * 2.0 / 3.0, effectiveConstraints.MinHeight, effectiveConstraints.MaxHeight);

            double dx;
            double dy = anchorRect.Top;
            switch (_textDirection ?? TextDirection.Ltr)
            {
                case TextDirection.Ltr:
                    dx = anchorRect.Left;
                    if (screenSize.Width - anchorRect.Left < viewWidth)
                    {
                        dx = screenSize.Width - Math.Min(viewWidth, screenSize.Width);
                    }

                    break;
                default:
                    dx = Math.Max(anchorRect.Right - viewWidth, 0.0);
                    if (anchorRect.Right < viewWidth)
                    {
                        dx = 0.0;
                    }

                    break;
            }

            if (screenSize.Height - anchorRect.Top < viewHeight)
            {
                dy = screenSize.Height - Math.Min(viewHeight, screenSize.Height);
            }

            _rectTween.End = _showFullScreenView
                ? ((default(Offset)) & screenSize)
                : (new Offset(dx, dy) & new Size(viewWidth, viewHeight));
        }

        private static double LerpDouble(double a, double b, double t)
        {
            return a + (b - a) * t;
        }
    }
}

/// <summary>Ports Flutter's private <c>_SearchAnchorWithSearchBar</c>, which <c>SearchAnchor.bar</c> creates.</summary>
internal sealed class SearchAnchorWithSearchBar : SearchAnchor
{
    public SearchAnchorWithSearchBar(
        SuggestionsBuilder suggestionsBuilder,
        Widget? barLeading,
        IReadOnlyList<Widget>? barTrailing,
        string? barHintText,
        Action? onTap,
        Action<string>? onSubmitted,
        Action<string>? onChanged,
        Action? onClose,
        Action? onOpen,
        WidgetStateProperty<double?>? barElevation,
        IWidgetStateProperty<Color?>? barBackgroundColor,
        IWidgetStateProperty<Color?>? barOverlayColor,
        WidgetStateProperty<BorderSide?>? barSide,
        WidgetStateProperty<OutlinedBorder?>? barShape,
        WidgetStateProperty<EdgeInsetsGeometry?>? barPadding,
        EdgeInsetsGeometry? viewBarPadding,
        IWidgetStateProperty<TextStyle?>? barTextStyle,
        IWidgetStateProperty<TextStyle?>? barHintStyle,
        ViewBuilder? viewBuilder,
        Widget? viewLeading,
        IReadOnlyList<Widget>? viewTrailing,
        string? viewHintText,
        Color? viewBackgroundColor,
        double? viewElevation,
        BorderSide? viewSide,
        OutlinedBorder? viewShape,
        double? viewHeaderHeight,
        TextStyle? viewHeaderTextStyle,
        TextStyle? viewHeaderHintStyle,
        Color? dividerColor,
        BoxConstraints? constraints,
        BoxConstraints? viewConstraints,
        EdgeInsetsGeometry? viewPadding,
        bool? shrinkWrap,
        bool? isFullScreen,
        SearchController? searchController,
        TextCapitalization? textCapitalization,
        TextInputActionType? textInputAction,
        TextInputType? keyboardType,
        EdgeInsets? scrollPadding,
        EditableTextContextMenuBuilder? contextMenuBuilder,
        bool enabled,
        SmartDashesType? smartDashesType,
        SmartQuotesType? smartQuotesType,
        Key? key,
        FocusNode? barFocusNode) : base(
            builder: (context, controller) => new SearchBar(
                constraints: constraints,
                controller: controller,
                focusNode: barFocusNode,
                onTap: () =>
                {
                    controller.OpenView();
                    onTap?.Invoke();
                },
                onChanged: _ => controller.OpenView(),
                onSubmitted: onSubmitted,
                hintText: barHintText,
                hintStyle: barHintStyle,
                textStyle: barTextStyle,
                elevation: barElevation,
                backgroundColor: barBackgroundColor,
                overlayColor: barOverlayColor,
                side: barSide,
                shape: barShape,
                padding: barPadding
                         ?? SearchBarTheme.Of(context).Padding
                         ?? WidgetStateProperty<EdgeInsetsGeometry?>.All(
                             EdgeInsetsGeometry.Symmetric(horizontal: 16.0)),
                leading: barLeading ?? new Icon(Icons.Search),
                trailing: barTrailing,
                textCapitalization: textCapitalization,
                textInputAction: textInputAction,
                keyboardType: keyboardType,
                scrollPadding: scrollPadding,
                contextMenuBuilder: contextMenuBuilder,
                smartDashesType: smartDashesType,
                smartQuotesType: smartQuotesType),
            suggestionsBuilder: suggestionsBuilder,
            isFullScreen: isFullScreen,
            searchController: searchController,
            viewBuilder: viewBuilder,
            viewLeading: viewLeading,
            viewTrailing: viewTrailing,
            viewHintText: viewHintText ?? barHintText,
            viewBackgroundColor: viewBackgroundColor,
            viewElevation: viewElevation,
            viewSide: viewSide,
            viewShape: viewShape,
            viewBarPadding: viewBarPadding,
            headerHeight: viewHeaderHeight,
            headerTextStyle: viewHeaderTextStyle,
            headerHintStyle: viewHeaderHintStyle,
            dividerColor: dividerColor,
            viewConstraints: viewConstraints,
            viewPadding: viewPadding,
            shrinkWrap: shrinkWrap,
            textCapitalization: textCapitalization,
            viewOnChanged: onChanged,
            viewOnSubmitted: onSubmitted,
            viewOnClose: onClose,
            viewOnOpen: onOpen,
            textInputAction: textInputAction,
            keyboardType: keyboardType,
            enabled: enabled,
            smartDashesType: smartDashesType,
            smartQuotesType: smartQuotesType,
            enableTapHandling: false,
            key: key)
    {
    }
}

internal sealed class ViewContent : StatefulWidget
{
    public ViewContent(
        Animation<double> animation,
        double topPadding,
        double viewMaxWidth,
        Rect viewRect,
        SearchController searchController,
        SuggestionsBuilder suggestionsBuilder,
        ViewBuilder? viewBuilder,
        Widget? viewLeading,
        IReadOnlyList<Widget>? viewTrailing,
        string? viewHintText,
        Color? viewBackgroundColor,
        double? viewElevation,
        Color? viewSurfaceTintColor,
        BorderSide? viewSide,
        OutlinedBorder? viewShape,
        EdgeInsetsGeometry? viewBarPadding,
        double? viewHeaderHeight,
        TextStyle? viewHeaderTextStyle,
        TextStyle? viewHeaderHintStyle,
        Color? dividerColor,
        BoxConstraints? viewConstraints,
        EdgeInsetsGeometry? viewPadding,
        bool? shrinkWrap,
        TextCapitalization? textCapitalization,
        Action<string>? viewOnChanged,
        Action<string>? viewOnSubmitted,
        TextInputActionType? textInputAction,
        TextInputType? keyboardType,
        SmartDashesType? smartDashesType,
        SmartQuotesType? smartQuotesType,
        bool showFullScreenView)
    {
        Animation = animation;
        TopPadding = topPadding;
        ViewMaxWidth = viewMaxWidth;
        ViewRect = viewRect;
        SearchController = searchController;
        SuggestionsBuilder = suggestionsBuilder;
        ViewBuilder = viewBuilder;
        ViewLeading = viewLeading;
        ViewTrailing = viewTrailing;
        ViewHintText = viewHintText;
        ViewBackgroundColor = viewBackgroundColor;
        ViewElevation = viewElevation;
        ViewSurfaceTintColor = viewSurfaceTintColor;
        ViewSide = viewSide;
        ViewShape = viewShape;
        ViewBarPadding = viewBarPadding;
        ViewHeaderHeight = viewHeaderHeight;
        ViewHeaderTextStyle = viewHeaderTextStyle;
        ViewHeaderHintStyle = viewHeaderHintStyle;
        DividerColor = dividerColor;
        ViewConstraints = viewConstraints;
        ViewPadding = viewPadding;
        ShrinkWrap = shrinkWrap;
        TextCapitalization = textCapitalization;
        ViewOnChanged = viewOnChanged;
        ViewOnSubmitted = viewOnSubmitted;
        TextInputAction = textInputAction;
        KeyboardType = keyboardType;
        SmartDashesType = smartDashesType;
        SmartQuotesType = smartQuotesType;
        ShowFullScreenView = showFullScreenView;
    }

    public Animation<double> Animation { get; }
    public double TopPadding { get; }
    public double ViewMaxWidth { get; }
    public Rect ViewRect { get; }
    public SearchController SearchController { get; }
    public SuggestionsBuilder SuggestionsBuilder { get; }
    public ViewBuilder? ViewBuilder { get; }
    public Widget? ViewLeading { get; }
    public IReadOnlyList<Widget>? ViewTrailing { get; }
    public string? ViewHintText { get; }
    public Color? ViewBackgroundColor { get; }
    public double? ViewElevation { get; }
    public Color? ViewSurfaceTintColor { get; }
    public BorderSide? ViewSide { get; }
    public OutlinedBorder? ViewShape { get; }
    public EdgeInsetsGeometry? ViewBarPadding { get; }
    public double? ViewHeaderHeight { get; }
    public TextStyle? ViewHeaderTextStyle { get; }
    public TextStyle? ViewHeaderHintStyle { get; }
    public Color? DividerColor { get; }
    public BoxConstraints? ViewConstraints { get; }
    public EdgeInsetsGeometry? ViewPadding { get; }
    public bool? ShrinkWrap { get; }
    public TextCapitalization? TextCapitalization { get; }
    public Action<string>? ViewOnChanged { get; }
    public Action<string>? ViewOnSubmitted { get; }
    public TextInputActionType? TextInputAction { get; }
    public TextInputType? KeyboardType { get; }
    public SmartDashesType? SmartDashesType { get; }
    public SmartQuotesType? SmartQuotesType { get; }
    public bool ShowFullScreenView { get; }

    public override State CreateState()
    {
        return new ViewContentState();
    }

    private sealed class ViewContentState : State<ViewContent>
    {
        private Size? _screenSize;
        private Rect _viewRect;
        private SearchController _controller = null!;
        private string? _searchValue;
        private IReadOnlyList<Widget> _result = [];
        private CurvedAnimation? _viewIconsFade;
        private CurvedAnimation? _viewDividerFade;
        private CurvedAnimation? _viewListFade;
        private Timer? _timer;

        // Identifies the latest call so that older async results cannot replace newer ones.
        private int _suggestionsCallId;

                public override void InitState()
        {
            base.InitState();
            _viewRect = Widget.ViewRect;
            _controller = Widget.SearchController;
            _controller.AddListener(UpdateSuggestions);
            _viewIconsFade = new CurvedAnimation(
                Widget.Animation,
                SearchViewChoreography.ViewIconsFadeOnInterval,
                new FlippedCurve(SearchViewChoreography.ViewIconsFadeOnInterval));
            // Upstream quirk: the divider reverses along the whole-view fade interval, not its own.
            _viewDividerFade = new CurvedAnimation(
                Widget.Animation,
                SearchViewChoreography.ViewDividerFadeOnInterval,
                new FlippedCurve(SearchViewChoreography.ViewFadeOnInterval));
            _viewListFade = new CurvedAnimation(
                Widget.Animation,
                SearchViewChoreography.ViewListFadeOnInterval,
                new FlippedCurve(SearchViewChoreography.ViewListFadeOnInterval));
        }

        public override void DidUpdateWidget(ViewContent oldWidget)
        {
            base.DidUpdateWidget(oldWidget);
            if (oldWidget.ViewRect != Widget.ViewRect)
            {
                SetState(() => _viewRect = Widget.ViewRect);
            }
        }

        public override void DidChangeDependencies()
        {
            base.DidChangeDependencies();
            Size updatedScreenSize = MediaQuery.Of(Context).Size;
            if (_screenSize != updatedScreenSize)
            {
                _screenSize = updatedScreenSize;
                if (Widget.ShowFullScreenView)
                {
                    _viewRect = (default(Offset)) & updatedScreenSize;
                }
            }

            if (_searchValue != _controller.Text)
            {
                ScheduleSuggestionsRefresh();
            }
        }

        public override void Dispose()
        {
            _controller.RemoveListener(UpdateSuggestions);
            _viewIconsFade?.Dispose();
            _viewDividerFade?.Dispose();
            _viewListFade?.Dispose();
            _timer?.Cancel();

            base.Dispose();
        }

        public override Widget Build(BuildContext context)
        {
            var theme = Theme.Of(context);
            SearchViewThemeData viewTheme = SearchViewTheme.Of(context);
            SearchViewThemeData viewDefaults = SearchViewDefaultsM3.Resolve(theme, Widget.ShowFullScreenView);

            Color effectiveBackgroundColor =
                Widget.ViewBackgroundColor ?? viewTheme.BackgroundColor ?? viewDefaults.BackgroundColor!;
            Color effectiveSurfaceTint =
                Widget.ViewSurfaceTintColor ?? viewTheme.SurfaceTintColor ?? viewDefaults.SurfaceTintColor!;
            double effectiveElevation = Widget.ViewElevation ?? viewTheme.Elevation ?? viewDefaults.Elevation!.Value;
            BorderSide? effectiveSide = Widget.ViewSide ?? viewTheme.Side ?? viewDefaults.Side;
            OutlinedBorder effectiveShape = Widget.ViewShape ?? viewTheme.Shape ?? viewDefaults.Shape!;
            if (effectiveSide.HasValue)
            {
                effectiveShape = effectiveShape.CopyWith(effectiveSide);
            }

            Color effectiveDividerColor = Widget.DividerColor
                                          ?? viewTheme.DividerColor
                                          ?? DividerTheme.Of(context).Color
                                          ?? viewDefaults.DividerColor!;
            double? effectiveHeaderHeight = Widget.ViewHeaderHeight ?? viewTheme.HeaderHeight;
            BoxConstraints? headerConstraints = effectiveHeaderHeight.HasValue
                ? BoxConstraints.TightFor(height: effectiveHeaderHeight)
                : null;
            TextStyle? effectiveTextStyle =
                Widget.ViewHeaderTextStyle ?? viewTheme.HeaderTextStyle ?? viewDefaults.HeaderTextStyle;
            TextStyle? effectiveHintStyle = Widget.ViewHeaderHintStyle
                                            ?? viewTheme.HeaderHintStyle
                                            ?? Widget.ViewHeaderTextStyle
                                            ?? viewTheme.HeaderTextStyle
                                            ?? viewDefaults.HeaderHintStyle;
            EdgeInsetsGeometry? effectivePadding = Widget.ViewPadding ?? viewTheme.Padding ?? viewDefaults.Padding;
            EdgeInsetsGeometry? effectiveBarPadding =
                Widget.ViewBarPadding ?? viewTheme.BarPadding ?? viewDefaults.BarPadding;
            bool effectiveShrinkWrap = Widget.ShrinkWrap ?? viewTheme.ShrinkWrap ?? viewDefaults.ShrinkWrap!.Value;
            BoxConstraints effectiveConstraints =
                Widget.ViewConstraints ?? viewTheme.Constraints ?? viewDefaults.Constraints!.Value;
            double minWidth = Math.Min(effectiveConstraints.MinWidth, _viewRect.Width);
            double minHeight = Math.Min(effectiveConstraints.MinHeight, _viewRect.Height);

            Widget defaultLeading = new BackButton(
                style: new ButtonStyle(TapTargetSize: MaterialTapTargetSize.ShrinkWrap),
                onPressed: () => Navigator.Of(context).Pop());
            IReadOnlyList<Widget> defaultTrailing = string.IsNullOrEmpty(_controller.Text)
                ? []
                :
                [
                    new IconButton(
                        icon: new Icon(Icons.Close),
                        tooltip: MaterialLocalizations.Of(context).ClearButtonTooltip,
                        onPressed: _controller.Clear),
                ];
            Widget viewDivider = new DividerTheme(
                DividerTheme.Of(context).CopyWith(color: effectiveDividerColor),
                new Divider(height: 1));

            return new LayoutBuilder((layoutContext, constraints) => new Align(
                alignment: Alignment.TopLeft,
                child: Widgets.Transform.Translate(
                    offset: _viewRect.TopLeft,
                    child: new ConstrainedBox(
                        new BoxConstraints(
                            MinWidth: minWidth,
                            MaxWidth: Widget.ShowFullScreenView
                                ? Math.Max(constraints.MaxWidth, minWidth)
                                : _viewRect.Width,
                            MinHeight: minHeight,
                            MaxHeight: Widget.ShowFullScreenView
                                ? Math.Max(constraints.MaxHeight, minHeight)
                                : _viewRect.Height),
                        new Padding(
                            Widget.ShowFullScreenView
                                ? EdgeInsetsGeometry.Zero
                                : effectivePadding ?? EdgeInsetsGeometry.Zero,
                            new Material(
                                clipBehavior: Clip.AntiAlias,
                                shape: effectiveShape,
                                color: effectiveBackgroundColor,
                                surfaceTintColor: effectiveSurfaceTint,
                                elevation: effectiveElevation,
                                child: new OverflowBox(
                                    alignment: Alignment.TopLeft,
                                    maxWidth: Widget.ShowFullScreenView
                                        ? constraints.MaxWidth
                                        : Math.Min(Widget.ViewMaxWidth, constraints.MaxWidth),
                                    minWidth: 0,
                                    fit: OverflowBoxFit.DeferToChild,
                                    child: new FadeTransition(
                                        opacity: _viewIconsFade!,
                                        child: new Column(
                                            mainAxisSize: MainAxisSize.Min,
                                            crossAxisAlignment: CrossAxisAlignment.Stretch,
                                            children:
                                            [
                                                new Padding(
                                                    EdgeInsetsGeometry.Only(top: Widget.TopPadding),
                                                    new SafeArea(top: false, bottom: false, child: BuildHeader())),
                                                .. BuildList(layoutContext),
                                            ])))))))));

            Widget BuildHeader() => new SearchBar(
                autoFocus: true,
                constraints: headerConstraints ?? (Widget.ShowFullScreenView
                    ? new BoxConstraints(MinHeight: SearchViewDefaultsM3.FullScreenBarHeight)
                    : null),
                padding: WidgetStateProperty<EdgeInsetsGeometry?>.All(effectiveBarPadding),
                leading: Widget.ViewLeading ?? defaultLeading,
                trailing: Widget.ViewTrailing ?? defaultTrailing,
                hintText: Widget.ViewHintText,
                backgroundColor: WidgetStateProperty<Color?>.All(Colors.Transparent),
                overlayColor: WidgetStateProperty<Color?>.All(Colors.Transparent),
                elevation: WidgetStateProperty<double?>.All(0.0),
                textStyle: WidgetStateProperty<TextStyle?>.All(effectiveTextStyle),
                hintStyle: WidgetStateProperty<TextStyle?>.All(effectiveHintStyle),
                controller: _controller,
                onChanged: value =>
                {
                    Widget.ViewOnChanged?.Invoke(value);
                    UpdateSuggestions();
                },
                onSubmitted: Widget.ViewOnSubmitted,
                textCapitalization: Widget.TextCapitalization,
                textInputAction: Widget.TextInputAction,
                keyboardType: Widget.KeyboardType,
                smartDashesType: Widget.SmartDashesType,
                smartQuotesType: Widget.SmartQuotesType);

            IReadOnlyList<Widget> BuildList(BuildContext layoutContext)
            {
                if (effectiveShrinkWrap && minHeight <= 0 && !Widget.ShowFullScreenView && _result.Count == 0)
                {
                    return [];
                }

                return
                [
                    new FadeTransition(opacity: _viewDividerFade!, child: viewDivider),
                    new Flexible(
                        fit: effectiveShrinkWrap && !Widget.ShowFullScreenView ? FlexFit.Loose : FlexFit.Tight,
                        child: new FadeTransition(
                            opacity: _viewListFade!,
                            child: Widget.ViewBuilder is { } viewBuilder
                                ? viewBuilder(_result)
                                : MediaQuery.RemovePadding(
                                    context: layoutContext,
                                    removeTop: true,
                                    child: new ListView(
                                        padding: EdgeInsets.Only(
                                            bottom: MediaQuery.ViewInsetsOf(layoutContext).Bottom),
                                        shrinkWrap: effectiveShrinkWrap,
                                        children: _result)))),
                ];
            }
        }

        private async void UpdateSuggestions()
        {
            if (_searchValue == _controller.Text)
            {
                return;
            }

            _searchValue = _controller.Text;
            await BuildSuggestions();
        }

        private async Task BuildSuggestions()
        {
            int callId = ++_suggestionsCallId;
            IReadOnlyList<Widget> suggestions = await Widget.SuggestionsBuilder(Context, _controller);
            if (!Mounted || callId != _suggestionsCallId)
            {
                return;
            }

            SetState(() => _result = suggestions);
        }

        private void ScheduleSuggestionsRefresh()
        {
            _timer?.Cancel();
            _timer = new Timer(TimeSpan.Zero, RunScheduledRefresh);
        }

        private async void RunScheduledRefresh()
        {
            _searchValue = _controller.Text;
            await BuildSuggestions();
            _timer?.Cancel();
            _timer = null;
        }
    }
}

public sealed class SearchBar : StatefulWidget
{
    public SearchBar(
        TextEditingController? controller = null,
        FocusNode? focusNode = null,
        string? hintText = null,
        Widget? leading = null,
        IReadOnlyList<Widget>? trailing = null,
        Action? onTap = null,
        Action<PointerDownEvent>? onTapOutside = null,
        Action<string>? onChanged = null,
        Action<string>? onSubmitted = null,
        BoxConstraints? constraints = null,
        WidgetStateProperty<double?>? elevation = null,
        IWidgetStateProperty<Color?>? backgroundColor = null,
        IWidgetStateProperty<Color?>? shadowColor = null,
        IWidgetStateProperty<Color?>? surfaceTintColor = null,
        IWidgetStateProperty<Color?>? overlayColor = null,
        WidgetStateProperty<BorderSide?>? side = null,
        WidgetStateProperty<OutlinedBorder?>? shape = null,
        WidgetStateProperty<EdgeInsetsGeometry?>? padding = null,
        IWidgetStateProperty<TextStyle?>? textStyle = null,
        IWidgetStateProperty<TextStyle?>? hintStyle = null,
        TextCapitalization? textCapitalization = null,
        bool enabled = true,
        bool autoFocus = false,
        TextInputActionType? textInputAction = null,
        TextInputType? keyboardType = null,
        EdgeInsets? scrollPadding = null,
        EditableTextContextMenuBuilder? contextMenuBuilder = null,
        bool readOnly = false,
        SmartDashesType? smartDashesType = null,
        SmartQuotesType? smartQuotesType = null,
        Key? key = null) : base(key)
    {
        Controller = controller;
        FocusNode = focusNode;
        HintText = hintText;
        Leading = leading;
        Trailing = trailing;
        OnTap = onTap;
        OnTapOutside = onTapOutside;
        OnChanged = onChanged;
        OnSubmitted = onSubmitted;
        Constraints = constraints;
        Elevation = elevation;
        BackgroundColor = backgroundColor;
        ShadowColor = shadowColor;
        SurfaceTintColor = surfaceTintColor;
        OverlayColor = overlayColor;
        Side = side;
        Shape = shape;
        Padding = padding;
        TextStyle = textStyle;
        HintStyle = hintStyle;
        TextCapitalization = textCapitalization;
        Enabled = enabled;
        AutoFocus = autoFocus;
        TextInputAction = textInputAction;
        KeyboardType = keyboardType;
        ScrollPadding = scrollPadding ?? EdgeInsets.All(20);
        ContextMenuBuilder = contextMenuBuilder ?? TextField.DefaultContextMenuBuilder;
        ReadOnly = readOnly;
        SmartDashesType = smartDashesType;
        SmartQuotesType = smartQuotesType;
    }

    public TextEditingController? Controller { get; }
    public FocusNode? FocusNode { get; }
    public string? HintText { get; }
    public Widget? Leading { get; }
    public IReadOnlyList<Widget>? Trailing { get; }
    public Action? OnTap { get; }
    public Action<PointerDownEvent>? OnTapOutside { get; }
    public Action<string>? OnChanged { get; }
    public Action<string>? OnSubmitted { get; }
    public BoxConstraints? Constraints { get; }
    public WidgetStateProperty<double?>? Elevation { get; }
    public IWidgetStateProperty<Color?>? BackgroundColor { get; }
    public IWidgetStateProperty<Color?>? ShadowColor { get; }
    public IWidgetStateProperty<Color?>? SurfaceTintColor { get; }
    public IWidgetStateProperty<Color?>? OverlayColor { get; }
    public WidgetStateProperty<BorderSide?>? Side { get; }
    public WidgetStateProperty<OutlinedBorder?>? Shape { get; }
    public WidgetStateProperty<EdgeInsetsGeometry?>? Padding { get; }
    public IWidgetStateProperty<TextStyle?>? TextStyle { get; }
    public IWidgetStateProperty<TextStyle?>? HintStyle { get; }
    public TextCapitalization? TextCapitalization { get; }
    public bool Enabled { get; }
    public bool AutoFocus { get; }
    public TextInputActionType? TextInputAction { get; }
    public TextInputType? KeyboardType { get; }
    public EdgeInsets ScrollPadding { get; }
    public EditableTextContextMenuBuilder ContextMenuBuilder { get; }
    public bool ReadOnly { get; }
    public SmartDashesType? SmartDashesType { get; }
    public SmartQuotesType? SmartQuotesType { get; }

    public override State CreateState()
    {
        return new SearchBarState();
    }

    private sealed class SearchBarState : State<SearchBar>
    {
        private readonly WidgetStatesController _internalStatesController = new();
        private FocusNode? _internalFocusNode;

                private FocusNode FocusNodeInstance => Widget.FocusNode ?? (_internalFocusNode ??= new FocusNode());

        public override void InitState()
        {
            base.InitState();
            _internalStatesController.AddListener(HandleStatesChanged);
        }

        public override void Dispose()
        {
            _internalStatesController.Dispose();
            _internalFocusNode?.Dispose();
            base.Dispose();
        }

        public override Widget Build(BuildContext context)
        {
            var theme = Theme.Of(context);
            SearchBarThemeData searchBarTheme = SearchBarTheme.Of(context);
            SearchBarThemeData defaults = SearchBarDefaultsM3.Resolve(theme);
            IReadOnlySet<WidgetState> states = _internalStatesController.Value;

            TextStyle? effectiveTextStyle = Resolve(
                Widget.TextStyle, searchBarTheme.TextStyle, defaults.TextStyle, states);
            TextStyle? effectiveHintStyle = ResolveProperty(Widget.HintStyle, states)
                                            ?? ResolveProperty(searchBarTheme.HintStyle, states)
                                            ?? ResolveProperty(Widget.TextStyle, states)
                                            ?? ResolveProperty(searchBarTheme.TextStyle, states)
                                            ?? ResolveProperty(defaults.HintStyle, states);
            double effectiveElevation = Resolve(
                Widget.Elevation, searchBarTheme.Elevation, defaults.Elevation, states)!.Value;
            Color effectiveBackgroundColor = Resolve(
                Widget.BackgroundColor, searchBarTheme.BackgroundColor, defaults.BackgroundColor, states)!;
            Color effectiveShadowColor = Resolve(
                Widget.ShadowColor, searchBarTheme.ShadowColor, defaults.ShadowColor, states)!;
            Color effectiveSurfaceTintColor = Resolve(
                Widget.SurfaceTintColor,
                searchBarTheme.SurfaceTintColor,
                defaults.SurfaceTintColor,
                states)!;
            IWidgetStateProperty<Color?>? effectiveOverlayColor =
                Widget.OverlayColor ?? searchBarTheme.OverlayColor ?? defaults.OverlayColor;
            BorderSide? effectiveSide = Resolve(Widget.Side, searchBarTheme.Side, defaults.Side, states);
            OutlinedBorder? effectiveShape = Resolve(
                Widget.Shape, searchBarTheme.Shape, defaults.Shape, states);
            if (effectiveSide.HasValue)
            {
                effectiveShape = effectiveShape?.CopyWith(effectiveSide);
            }

            EdgeInsetsGeometry? effectivePadding = Resolve(
                Widget.Padding, searchBarTheme.Padding, defaults.Padding, states);
            TextCapitalization effectiveTextCapitalization = Widget.TextCapitalization
                                                             ?? searchBarTheme.TextCapitalization
                                                             ?? defaults.TextCapitalization!.Value;
            BoxConstraints effectiveConstraints =
                Widget.Constraints ?? searchBarTheme.Constraints ?? defaults.Constraints!.Value;

            bool isDark = theme.Brightness == Brightness.Dark;
            Color defaultIconColor = isDark
                ? MaterialConstants.DefaultIconLightColor
                : MaterialConstants.DefaultIconDarkColor;
            IconThemeData ambientIconTheme = IconTheme.Of(context);
            IconThemeData? customIconTheme = ambientIconTheme.Color != defaultIconColor ? ambientIconTheme : null;

            var children = new List<Widget>();
            if (Widget.Leading is not null)
            {
                children.Add(IconTheme.Merge(
                    data: customIconTheme ?? new IconThemeData(Color: theme.ColorScheme.OnSurface),
                    child: Widget.Leading));
            }

            Widget textField = new TextField(
                controller: Widget.Controller,
                focusNode: FocusNodeInstance,
                readOnly: Widget.ReadOnly,
                autofocus: Widget.AutoFocus,
                onTap: Widget.OnTap,
                onTapAlwaysCalled: true,
                onTapOutside: Widget.OnTapOutside,
                onChanged: Widget.OnChanged,
                onSubmitted: Widget.OnSubmitted,
                style: effectiveTextStyle,
                enabled: Widget.Enabled,
                decoration: new InputDecoration(hintText: Widget.HintText).ApplyDefaults(
                    new InputDecorationThemeData(
                        hintStyle: effectiveHintStyle,
                        enabledBorder: InputBorder.None,
                        border: InputBorder.None,
                        focusedBorder: InputBorder.None,
                        contentPadding: EdgeInsetsGeometry.Zero,
                        isDense: true)),
                textCapitalization: effectiveTextCapitalization,
                textInputAction: Widget.TextInputAction,
                keyboardType: Widget.KeyboardType,
                scrollPadding: Widget.ScrollPadding,
                contextMenuBuilder: Widget.ContextMenuBuilder,
                smartDashesType: Widget.SmartDashesType,
                smartQuotesType: Widget.SmartQuotesType);
            children.Add(new Expanded(
                new Padding(
                    effectivePadding!.Value,
                    new Semantics(inputType: SemanticsInputType.Search, child: textField))));

            if (Widget.Trailing is not null)
            {
                foreach (Widget trailing in Widget.Trailing)
                {
                    children.Add(IconTheme.Merge(
                        data: customIconTheme ?? new IconThemeData(Color: theme.ColorScheme.OnSurfaceVariant),
                        child: trailing));
                }
            }

            Widget content = new Row(textDirection: Directionality.Of(context), children: children);
            content = new Padding(effectivePadding.Value, content);
            content = new InkWell(
                // Avoid creating a redundant focus stop and focusable/tappable semantics node on the InkWell,
                // since the inner TextField already handles focus and semantics for the SearchBar.
                canRequestFocus: false,
                excludeFromSemantics: true,
                onTap: () =>
                {
                    Widget.OnTap?.Invoke();
                    if (!FocusNodeInstance.HasFocus)
                    {
                        FocusNodeInstance.RequestFocus();
                    }
                },
                overlayColor: effectiveOverlayColor,
                customBorder: effectiveShape,
                statesController: _internalStatesController,
                child: content);
            content = new IgnorePointer(ignoring: !Widget.Enabled, child: content);
            content = new Material(
                elevation: effectiveElevation,
                shadowColor: effectiveShadowColor,
                color: effectiveBackgroundColor,
                surfaceTintColor: effectiveSurfaceTintColor,
                shape: effectiveShape,
                child: content);
            content = new Opacity(
                Widget.Enabled ? 1.0 : SearchViewChoreography.DisableSearchBarOpacity,
                content);
            return new ConstrainedBox(effectiveConstraints, content);
        }

        private static T? Resolve<T>(
            IWidgetStateProperty<T?>? widgetValue,
            IWidgetStateProperty<T?>? themeValue,
            IWidgetStateProperty<T?>? defaultValue,
            IReadOnlySet<WidgetState> states)
        {
            return ResolveProperty(widgetValue, states)
                   ?? ResolveProperty(themeValue, states)
                   ?? ResolveProperty(defaultValue, states);
        }

        private static T? ResolveProperty<T>(IWidgetStateProperty<T?>? property, IReadOnlySet<WidgetState> states)
        {
            return property is null ? default : property.Resolve(states);
        }

        private void HandleStatesChanged()
        {
            SetState(() => { });
        }
    }
}

internal static class SearchBarDefaultsM3
{
    public static SearchBarThemeData Resolve(ThemeData theme)
    {
        return new SearchBarThemeData(
            Elevation: WidgetStateProperty<double?>.All(6.0),
            BackgroundColor: WidgetStateProperty<Color?>.All(theme.ColorScheme.SurfaceContainerHigh),
            ShadowColor: WidgetStateProperty<Color?>.All(theme.ShadowColor),
            SurfaceTintColor: WidgetStateProperty<Color?>.All(Colors.Transparent),
            OverlayColor: WidgetStateProperty<Color?>.ResolveWith(states =>
            {
                if (states.Contains(WidgetState.Pressed))
                {
                    return theme.ColorScheme.OnSurface.WithOpacity(0.1);
                }

                if (states.Contains(WidgetState.Hovered))
                {
                    return theme.ColorScheme.OnSurface.WithOpacity(0.08);
                }

                if (states.Contains(WidgetState.Focused))
                {
                    return Colors.Transparent;
                }

                return Colors.Transparent;
            }),
            Shape: WidgetStateProperty<OutlinedBorder?>.All(new StadiumBorder()),
            Padding: WidgetStateProperty<EdgeInsetsGeometry?>.All(EdgeInsetsGeometry.Symmetric(horizontal: 8.0)),
            TextStyle: WidgetStateProperty<TextStyle?>.All(
                theme.TextTheme.BodyLarge.CopyWith(color: theme.ColorScheme.OnSurface)),
            HintStyle: WidgetStateProperty<TextStyle?>.All(
                theme.TextTheme.BodyLarge.CopyWith(color: theme.ColorScheme.OnSurfaceVariant)),
            Constraints: new BoxConstraints(MinWidth: 360.0, MaxWidth: 800.0, MinHeight: 56.0),
            TextCapitalization: TextCapitalization.None);
    }
}

internal static class SearchViewDefaultsM3
{
    public const double FullScreenBarHeight = 72.0;

    public static SearchViewThemeData Resolve(ThemeData theme, bool isFullScreen)
    {
        return new SearchViewThemeData(
            BackgroundColor: theme.ColorScheme.SurfaceContainerHigh,
            Elevation: 6.0,
            SurfaceTintColor: Colors.Transparent,
            Shape: isFullScreen
                ? new RoundedRectangleBorder()
                : new RoundedRectangleBorder(borderRadius: BorderRadius.Circular(28.0)),
            HeaderTextStyle: theme.TextTheme.BodyLarge.CopyWith(color: theme.ColorScheme.OnSurface),
            HeaderHintStyle: theme.TextTheme.BodyLarge.CopyWith(color: theme.ColorScheme.OnSurfaceVariant),
            Constraints: new BoxConstraints(MinWidth: 360.0, MinHeight: 240.0),
            BarPadding: EdgeInsetsGeometry.Symmetric(horizontal: 8.0),
            ShrinkWrap: false,
            DividerColor: theme.ColorScheme.Outline);
    }
}
