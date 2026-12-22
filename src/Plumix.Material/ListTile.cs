using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/list_tile.dart

public sealed class ListTile : StatelessWidget
{
    private static readonly TimeSpan ThemeChangeDuration = TimeSpan.FromMilliseconds(200);
    private static readonly Color M2LightDefaultIconColor = Color.FromARGB(0x73, 0x00, 0x00, 0x00);

    public ListTile(
        Widget? leading = null,
        Widget? title = null,
        Widget? subtitle = null,
        Widget? trailing = null,
        bool? isThreeLine = null,
        bool? dense = null,
        VisualDensity? visualDensity = null,
        ShapeBorder? shape = null,
        ListTileStyle? style = null,
        Color? selectedColor = null,
        Color? iconColor = null,
        Color? textColor = null,
        TextStyle? titleTextStyle = null,
        TextStyle? subtitleTextStyle = null,
        TextStyle? leadingAndTrailingTextStyle = null,
        EdgeInsetsGeometry? contentPadding = null,
        bool enabled = true,
        Action? onTap = null,
        Action? onLongPress = null,
        Action<bool>? onFocusChange = null,
        MouseCursor? mouseCursor = null,
        bool selected = false,
        Color? focusColor = null,
        Color? hoverColor = null,
        Color? splashColor = null,
        FocusNode? focusNode = null,
        bool autofocus = false,
        Color? tileColor = null,
        Color? selectedTileColor = null,
        bool? enableFeedback = null,
        double? horizontalTitleGap = null,
        double? minVerticalPadding = null,
        double? minLeadingWidth = null,
        double? minTileHeight = null,
        ListTileTitleAlignment? titleAlignment = null,
        bool internalAddSemanticForOnTap = true,
        WidgetStatesController? statesController = null,
        Key? key = null) : base(key)
    {
        if (isThreeLine == true && subtitle is null)
        {
            throw new ArgumentException("ListTile with isThreeLine=true requires a non-null subtitle.", nameof(isThreeLine));
        }

        Leading = leading;
        Title = title;
        Subtitle = subtitle;
        Trailing = trailing;
        IsThreeLine = isThreeLine;
        Dense = dense;
        VisualDensity = visualDensity;
        Shape = shape;
        Style = style;
        SelectedColor = selectedColor;
        IconColor = iconColor;
        TextColor = textColor;
        TitleTextStyle = titleTextStyle;
        SubtitleTextStyle = subtitleTextStyle;
        LeadingAndTrailingTextStyle = leadingAndTrailingTextStyle;
        ContentPadding = contentPadding;
        Enabled = enabled;
        OnTap = onTap;
        OnLongPress = onLongPress;
        OnFocusChange = onFocusChange;
        MouseCursor = mouseCursor;
        Selected = selected;
        FocusColor = focusColor;
        HoverColor = hoverColor;
        SplashColor = splashColor;
        FocusNode = focusNode;
        Autofocus = autofocus;
        TileColor = tileColor;
        SelectedTileColor = selectedTileColor;
        EnableFeedback = enableFeedback;
        HorizontalTitleGap = horizontalTitleGap;
        MinVerticalPadding = minVerticalPadding;
        MinLeadingWidth = minLeadingWidth;
        MinTileHeight = minTileHeight;
        TitleAlignment = titleAlignment;
        InternalAddSemanticForOnTap = internalAddSemanticForOnTap;
        StatesController = statesController;
    }

    public Widget? Leading { get; }
    public Widget? Title { get; }
    public Widget? Subtitle { get; }
    public Widget? Trailing { get; }
    public bool? IsThreeLine { get; }
    public bool? Dense { get; }
    public VisualDensity? VisualDensity { get; }
    public ShapeBorder? Shape { get; }
    public ListTileStyle? Style { get; }
    public Color? SelectedColor { get; }
    public Color? IconColor { get; }
    public Color? TextColor { get; }
    public TextStyle? TitleTextStyle { get; }
    public TextStyle? SubtitleTextStyle { get; }
    public TextStyle? LeadingAndTrailingTextStyle { get; }
    public EdgeInsetsGeometry? ContentPadding { get; }
    public bool Enabled { get; }
    public Action? OnTap { get; }
    public Action? OnLongPress { get; }
    public Action<bool>? OnFocusChange { get; }
    public MouseCursor? MouseCursor { get; }
    public bool Selected { get; }
    public Color? FocusColor { get; }
    public Color? HoverColor { get; }
    public Color? SplashColor { get; }
    public FocusNode? FocusNode { get; }
    public bool Autofocus { get; }
    public Color? TileColor { get; }
    public Color? SelectedTileColor { get; }
    public bool? EnableFeedback { get; }
    public double? HorizontalTitleGap { get; }
    public double? MinVerticalPadding { get; }
    public double? MinLeadingWidth { get; }
    public double? MinTileHeight { get; }
    public ListTileTitleAlignment? TitleAlignment { get; }
    public bool InternalAddSemanticForOnTap { get; }
    public WidgetStatesController? StatesController { get; }

    public static IReadOnlyList<Widget> DivideTiles(
        IEnumerable<Widget> tiles,
        BuildContext? context = null,
        Color? color = null)
    {
        ArgumentNullException.ThrowIfNull(tiles);
        if (color == null && context is null)
        {
            throw new ArgumentException("ListTile.DivideTiles requires either a context or an explicit color.");
        }

        List<Widget> tileList = tiles.ToList();
        if (tileList.Count <= 1)
        {
            return tileList;
        }

        var result = new List<Widget>(tileList.Count);
        for (int index = 0; index < tileList.Count - 1; index++)
        {
            result.Add(new DecoratedBox(
                position: DecorationPosition.Foreground,
                decoration: new BoxDecoration(
                    Border: new Plumix.Rendering.Border(
                        bottom: Divider.CreateBorderSide(context, color: color))),
                child: tileList[index]));
        }

        result.Add(tileList[^1]);
        return result;
    }

    // Dart's `_debugCheckBackgroundIsHidden`.
    private void DebugCheckBackgroundIsHidden(BuildContext context)
    {
        Widget? intermediateWidget = FindIntermediateWidget(context);
        if (intermediateWidget is null)
        {
            return;
        }

        string typeName = intermediateWidget.GetType().Name;
        FlutterError.ReportError(new FlutterErrorDetails(
            exception: new FlutterError(
            [
                new ErrorSummary("ListTile background color or ink splashes may be invisible."),
                new ErrorDescription(
                    $"The ListTile is wrapped in a {typeName} that has a background color. "
                    + "Because ListTile paints its background and ink splashes on the nearest Material ancestor, "
                    + $"this {typeName} will hide those effects."),
                new ErrorHint(
                    "To fix this, wrap the ListTile in its own Material widget, "
                    + $"or remove the background color from the intermediate {typeName}."),
            ]),
            informationCollector: () =>
            [
                new DiagnosticsProperty<ListTile>("ListTile", this, expandableValue: true),
                new DiagnosticsProperty<Widget>(typeName, intermediateWidget, expandableValue: true),
            ]));
    }

    // Dart's `_findIntermediateWidget`: the nearest colored box between the tile and its Material.
    private static Widget? FindIntermediateWidget(BuildContext context)
    {
        Widget? intermediateWidget = null;
        ((Element)context).VisitAncestorElements(ancestor =>
        {
            if (ancestor.Widget is Material)
            {
                return false;
            }

            Widget widget = ancestor.Widget;
            Color? color = widget switch
            {
                ColoredBox coloredBox => coloredBox.Color,
                DecoratedBox { Decoration: BoxDecoration boxDecoration } => boxDecoration.Color,
                DecoratedBox { Decoration: ShapeDecoration shapeDecoration } => shapeDecoration.Color,
                _ => null,
            };
            if (color is not null && color.A > 0)
            {
                intermediateWidget = widget;
                return false;
            }

            return true;
        });
        return intermediateWidget;
    }

    public override Widget Build(BuildContext context)
    {
        ThemeData theme = Theme.Of(context);
        IconButtonThemeData iconButtonTheme = IconButtonTheme.Of(context);
        ListTileThemeData tileTheme = ListTileTheme.Of(context);
        ListTileStyle listTileStyle = Style
                                      ?? tileTheme.Style
                                      ?? theme.ListTileTheme.Style
                                      ?? ListTileStyle.List;
        ListTileThemeData defaults = ResolveDefaults(theme, listTileStyle);

        Color backgroundColor = TileColor
                                ?? tileTheme.TileColor
                                ?? theme.ListTileTheme.TileColor
                                ?? defaults.TileColor!;
        Color selectedBackgroundColor = SelectedTileColor
                                        ?? tileTheme.SelectedTileColor
                                        ?? theme.ListTileTheme.SelectedTileColor
                                        ?? defaults.TileColor!;
        Color effectiveTileColor = Selected ? selectedBackgroundColor : backgroundColor;
        bool hasOpaqueBackground = backgroundColor.Alpha > 0 || selectedBackgroundColor.Alpha > 0;
        if (Constants.KDebugMode && (OnTap is not null || OnLongPress is not null || hasOpaqueBackground))
        {
            DebugCheckBackgroundIsHidden(context);
        }

        var states = new HashSet<WidgetState>();
        if (!Enabled)
        {
            states.Add(WidgetState.Disabled);
        }

        if (Selected)
        {
            states.Add(WidgetState.Selected);
        }

        Color? ResolveColor(
            Color? explicitColor,
            Color? selectedColor,
            Color? enabledColor,
            Color? disabledColor = null) =>
            new IndividualOverrides(
                explicitColor: explicitColor,
                selectedColor: selectedColor,
                enabledColor: enabledColor,
                disabledColor: disabledColor).Resolve(states);

        Color? effectiveIconColor = ResolveColor(IconColor, SelectedColor, IconColor)
                                    ?? ResolveColor(tileTheme.IconColor, tileTheme.SelectedColor, tileTheme.IconColor)
                                    ?? ResolveColor(
                                        theme.ListTileTheme.IconColor,
                                        theme.ListTileTheme.SelectedColor,
                                        theme.ListTileTheme.IconColor);

        Color? defaultEffectiveIconColor = ResolveColor(
            defaults.IconColor,
            defaults.SelectedColor,
            defaults.IconColor,
            theme.DisabledColor);

        Color? effectiveIconButtonColor = effectiveIconColor
                                          ?? iconButtonTheme.Style?.ForegroundColor?.Resolve(states)
                                          ?? defaultEffectiveIconColor;

        effectiveIconColor ??= defaultEffectiveIconColor;

        Color? effectiveTextColor = ResolveColor(TextColor, SelectedColor, TextColor)
                                    ?? ResolveColor(tileTheme.TextColor, tileTheme.SelectedColor, tileTheme.TextColor)
                                    ?? ResolveColor(
                                        theme.ListTileTheme.TextColor,
                                        theme.ListTileTheme.SelectedColor,
                                        theme.ListTileTheme.TextColor)
                                    ?? ResolveColor(
                                        defaults.TextColor,
                                        defaults.SelectedColor,
                                        defaults.TextColor,
                                        theme.DisabledColor);

        bool isDense = Dense ?? tileTheme.Dense ?? theme.ListTileTheme.Dense ?? false;
        TextStyle leadingAndTrailingStyle = (LeadingAndTrailingTextStyle
                                             ?? tileTheme.LeadingAndTrailingTextStyle
                                             ?? defaults.LeadingAndTrailingTextStyle!)
            .CopyWith(color: effectiveTextColor);
        TextStyle titleStyle = (TitleTextStyle ?? tileTheme.TitleTextStyle ?? defaults.TitleTextStyle!)
            .CopyWith(color: effectiveTextColor, fontSize: isDense ? 13.0 : null);
        TextStyle subtitleStyle = (SubtitleTextStyle ?? tileTheme.SubtitleTextStyle ?? defaults.SubtitleTextStyle!)
            .CopyWith(color: effectiveTextColor, fontSize: isDense ? 12.0 : null);

        Widget? leading = WrapSlot(Leading, leadingAndTrailingStyle);
        Widget title = new AnimatedDefaultTextStyle(
            style: titleStyle,
            duration: ThemeChangeDuration,
            child: Title ?? new SizedBox());
        Widget? subtitle = Subtitle is null
            ? null
            : new AnimatedDefaultTextStyle(
                style: subtitleStyle,
                duration: ThemeChangeDuration,
                child: Subtitle);
        Widget? trailing = WrapSlot(Trailing, leadingAndTrailingStyle);

        TextDirection textDirection = Directionality.Of(context);
        EdgeInsets resolvedContentPadding = (ContentPadding
                                            ?? tileTheme.ContentPadding
                                            ?? defaults.ContentPadding!.Value)
            .Resolve(textDirection);
        IReadOnlySet<WidgetState> mouseStates = !Enabled || (OnTap is null && OnLongPress is null)
            ? new HashSet<WidgetState> { WidgetState.Disabled }
            : new HashSet<WidgetState>();
        MouseCursor effectiveMouseCursor = MouseCursor
                                           ?? tileTheme.MouseCursor?.Resolve(mouseStates)
                                           ?? (mouseStates.Contains(WidgetState.Disabled)
                                               ? SystemMouseCursors.Basic
                                               : SystemMouseCursors.Click);
        ListTileTitleAlignment effectiveTitleAlignment = TitleAlignment
                                                         ?? tileTheme.TitleAlignment
                                                         ?? (theme.UseMaterial3
                                                             ? ListTileTitleAlignment.ThreeLine
                                                             : ListTileTitleAlignment.TitleHeight);
        ShapeBorder effectiveShape = Shape ?? tileTheme.Shape ?? new RoundedRectangleBorder(borderRadius:
            Plumix.Rendering.BorderRadius.Circular(0.0));
        ButtonStyle effectiveIconButtonStyle = iconButtonTheme.Style is null
            ? new ButtonStyle(
                ForegroundColor: WidgetStateProperty<Color?>.All(effectiveIconButtonColor))
            : iconButtonTheme.Style with
            {
                ForegroundColor = WidgetStateProperty<Color?>.All(effectiveIconButtonColor)
            };

        Widget content = new ListTileRenderWidget(
            leading: leading,
            title: title,
            subtitle: subtitle,
            trailing: trailing,
            isThreeLine: IsThreeLine
                         ?? tileTheme.IsThreeLine
                         ?? theme.ListTileTheme.IsThreeLine
                         ?? false,
            isDense: isDense,
            visualDensity: VisualDensity ?? tileTheme.VisualDensity ?? theme.VisualDensity,
            textDirection: textDirection,
            titleBaselineType: titleStyle.TextBaseline ?? defaults.TitleTextStyle!.TextBaseline!.Value,
            subtitleBaselineType: subtitleStyle.TextBaseline ?? defaults.SubtitleTextStyle!.TextBaseline,
            horizontalTitleGap: HorizontalTitleGap ?? tileTheme.HorizontalTitleGap ?? 16.0,
            minVerticalPadding: MinVerticalPadding
                                ?? tileTheme.MinVerticalPadding
                                ?? defaults.MinVerticalPadding!.Value,
            minLeadingWidth: MinLeadingWidth ?? tileTheme.MinLeadingWidth ?? defaults.MinLeadingWidth!.Value,
            minTileHeight: MinTileHeight ?? tileTheme.MinTileHeight,
            titleAlignment: effectiveTitleAlignment);
        content = IconTheme.Merge(
            new IconThemeData(Color: effectiveIconColor),
            new IconButtonTheme(
                data: new IconButtonThemeData(effectiveIconButtonStyle),
                child: content));
        content = new SafeArea(
            top: false,
            bottom: false,
            minimum: EdgeInsets.FromLTRB(
                resolvedContentPadding.Left,
                resolvedContentPadding.Top,
                resolvedContentPadding.Right,
                resolvedContentPadding.Bottom),
            child: content);
        content = new Ink(
            decoration: new ShapeDecoration(effectiveShape, effectiveTileColor),
            child: content);
        content = new Semantics(
            enabled: Enabled ? true : null,
            button: InternalAddSemanticForOnTap && (OnTap is not null || OnLongPress is not null)
                ? true
                : null,
            selected: Selected,
            child: content);

        return new InkWell(
            customBorder: Shape ?? tileTheme.Shape,
            onTap: Enabled ? OnTap : null,
            onLongPress: Enabled ? OnLongPress : null,
            onFocusChange: OnFocusChange,
            mouseCursor: effectiveMouseCursor,
            canRequestFocus: Enabled,
            focusNode: FocusNode,
            focusColor: FocusColor,
            hoverColor: HoverColor,
            splashColor: SplashColor,
            autofocus: Autofocus,
            enableFeedback: EnableFeedback ?? tileTheme.EnableFeedback ?? true,
            excludeFromSemantics: false,
            statesController: StatesController,
            child: content);
    }

    // Dart's `_IndividualOverrides`.
    private sealed class IndividualOverrides(
        Color? explicitColor,
        Color? enabledColor,
        Color? selectedColor,
        Color? disabledColor) : WidgetStateProperty<Color?>
    {
        public override Color? Resolve(IReadOnlySet<WidgetState> states)
        {
            if (explicitColor is WidgetStateColor)
            {
                return WidgetStateProperty<Color?>.ResolveAs(explicitColor, states);
            }

            if (states.Contains(WidgetState.Disabled))
            {
                return disabledColor;
            }

            if (states.Contains(WidgetState.Selected))
            {
                return selectedColor;
            }

            return enabledColor;
        }
    }

    private static Widget? WrapSlot(Widget? child, TextStyle style)
    {
        return child is null
            ? null
            : new AnimatedDefaultTextStyle(
                style: style,
                duration: ThemeChangeDuration,
                child: child);
    }

    private static ListTileThemeData ResolveDefaults(ThemeData theme, ListTileStyle style)
    {
        if (theme.UseMaterial3)
        {
            return new ListTileThemeData(
                Shape: new RoundedRectangleBorder(borderRadius: Plumix.Rendering.BorderRadius.Circular(0.0)),
                SelectedColor: theme.ColorScheme.Primary,
                IconColor: theme.ColorScheme.OnSurfaceVariant,
                TitleTextStyle: theme.TextTheme.BodyLarge.CopyWith(color: theme.ColorScheme.OnSurface),
                SubtitleTextStyle: theme.TextTheme.BodyMedium.CopyWith(color: theme.ColorScheme.OnSurfaceVariant),
                LeadingAndTrailingTextStyle:
                    theme.TextTheme.LabelSmall.CopyWith(color: theme.ColorScheme.OnSurfaceVariant),
                ContentPadding: EdgeInsetsGeometry.DirectionalOnly(start: 16.0, end: 24.0),
                TileColor: Colors.Transparent,
                MinLeadingWidth: 24.0,
                MinVerticalPadding: 8.0);
        }

        TextStyle titleStyle = style == ListTileStyle.Drawer
            ? theme.TextTheme.BodyLarge
            : theme.TextTheme.TitleMedium;
        return new ListTileThemeData(
            Shape: new RoundedRectangleBorder(borderRadius: Plumix.Rendering.BorderRadius.Circular(0.0)),
            SelectedColor: theme.ColorScheme.Primary,
            IconColor: theme.Brightness == Brightness.Light
                ? M2LightDefaultIconColor
                : null,
            TitleTextStyle: titleStyle,
            SubtitleTextStyle: theme.TextTheme.BodyMedium.CopyWith(color: theme.TextTheme.BodySmall.Color),
            LeadingAndTrailingTextStyle: theme.TextTheme.BodyMedium,
            ContentPadding: EdgeInsetsGeometry.Symmetric(horizontal: 16.0),
            TileColor: Colors.Transparent,
            MinLeadingWidth: 40.0,
            MinVerticalPadding: 4.0,
            Style: style);
    }

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new FlagProperty(
            "isThreeLine", value: IsThreeLine, ifTrue: "THREE_LINE", ifFalse: "TWO_LINE", showName: true));
        properties.Add(new FlagProperty("dense", value: Dense, ifTrue: "true", ifFalse: "false", showName: true));
        properties.Add(new DiagnosticsProperty<VisualDensity?>(
            "visualDensity", VisualDensity, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<ShapeBorder?>(
            "shape", Shape, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<ListTileStyle?>(
            "style", Style, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "selectedColor", SelectedColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty("iconColor", IconColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty("textColor", TextColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<TextStyle?>(
            "titleTextStyle", TitleTextStyle, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<TextStyle?>(
            "subtitleTextStyle", SubtitleTextStyle, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<TextStyle?>(
            "leadingAndTrailingTextStyle", LeadingAndTrailingTextStyle, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<EdgeInsetsGeometry?>(
            "contentPadding", ContentPadding, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new FlagProperty(
            "enabled", value: Enabled, ifTrue: "true", ifFalse: "false", showName: true, defaultValue: true));
        properties.Add(new DiagnosticsProperty<Action?>(
            "onTap", OnTap, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<Action?>(
            "onLongPress", OnLongPress, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<MouseCursor?>(
            "mouseCursor", MouseCursor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new FlagProperty(
            "selected", value: Selected, ifTrue: "true", ifFalse: "false", showName: true, defaultValue: false));
        properties.Add(new ColorProperty("focusColor", FocusColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty("hoverColor", HoverColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<FocusNode?>(
            "focusNode", FocusNode, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new FlagProperty(
            "autofocus", value: Autofocus, ifTrue: "true", ifFalse: "false", showName: true, defaultValue: false));
        properties.Add(new ColorProperty("tileColor", TileColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "selectedTileColor", SelectedTileColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new FlagProperty(
            "enableFeedback", value: EnableFeedback, ifTrue: "true", ifFalse: "false", showName: true));
        properties.Add(new DoubleProperty(
            "horizontalTitleGap", HorizontalTitleGap, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty(
            "minVerticalPadding", MinVerticalPadding, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty(
            "minLeadingWidth", MinLeadingWidth, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<ListTileTitleAlignment?>(
            "titleAlignment", TitleAlignment, defaultValue: DiagnosticsDefaults.NullValue));
    }
}
