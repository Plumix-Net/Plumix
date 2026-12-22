using Plumix;
using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/expansion_panel.dart
/// <summary>Dart's private <c>_SaltedKey&lt;S, V&gt;</c>.</summary>
internal sealed class SaltedKey<TSalt, TValue>(TSalt salt, TValue value) : LocalKey
{
    public TSalt Salt { get; } = salt;

    public TValue Value { get; } = value;

    public override bool Equals(object? obj) =>
        obj is SaltedKey<TSalt, TValue> other
        && EqualityComparer<TSalt>.Default.Equals(other.Salt, Salt)
        && EqualityComparer<TValue>.Default.Equals(other.Value, Value);

    public override int GetHashCode() => HashCode.Combine(GetType(), Salt, Value);

    public override string ToString()
    {
        string saltString = typeof(TSalt) == typeof(string) ? $"<'{Salt}'>" : $"<{Salt}>";
        string valueString = typeof(TValue) == typeof(string) ? $"<'{Value}'>" : $"<{Value}>";
        return $"[{saltString} {valueString}]";
    }
}

public delegate void ExpansionPanelCallback(int panelIndex, bool isExpanded);

public delegate Widget ExpansionPanelHeaderBuilder(BuildContext context, bool isExpanded);

public class ExpansionPanel
{
    public ExpansionPanel(
        ExpansionPanelHeaderBuilder headerBuilder,
        Widget body,
        bool isExpanded = false,
        bool canTapOnHeader = false,
        Color? backgroundColor = null,
        Color? splashColor = null,
        Color? highlightColor = null)
    {
        HeaderBuilder = headerBuilder ?? throw new ArgumentNullException(nameof(headerBuilder));
        Body = body ?? throw new ArgumentNullException(nameof(body));
        IsExpanded = isExpanded;
        SplashColor = splashColor;
        HighlightColor = highlightColor;
        CanTapOnHeader = canTapOnHeader;
        BackgroundColor = backgroundColor;
    }

    public ExpansionPanelHeaderBuilder HeaderBuilder { get; }

    public Widget Body { get; }

    public bool IsExpanded { get; }

    public Color? SplashColor { get; }

    public Color? HighlightColor { get; }

    public bool CanTapOnHeader { get; }

    public Color? BackgroundColor { get; }
}

public class ExpansionPanelRadio : ExpansionPanel
{
    public ExpansionPanelRadio(
        object value,
        ExpansionPanelHeaderBuilder headerBuilder,
        Widget body,
        bool canTapOnHeader = false,
        Color? backgroundColor = null,
        Color? splashColor = null,
        Color? highlightColor = null) : base(
        headerBuilder: headerBuilder,
        body: body,
        splashColor: splashColor,
        highlightColor: highlightColor,
        canTapOnHeader: canTapOnHeader,
        backgroundColor: backgroundColor)
    {
        Value = value ?? throw new ArgumentNullException(nameof(value));
    }

    public object Value { get; }
}

public sealed class ExpansionPanelList : StatefulWidget
{
    private const double PanelHeaderCollapsedHeight = WidgetConstants.MinInteractiveDimension;

    private static readonly EdgeInsets PanelHeaderExpandedDefaultPadding =
        EdgeInsets.Symmetric(vertical: 64.0 - PanelHeaderCollapsedHeight);

    private static readonly EdgeInsets ExpandIconPadding = EdgeInsets.All(12.0);

    public ExpansionPanelList(
        IReadOnlyList<ExpansionPanel>? children = null,
        ExpansionPanelCallback? expansionCallback = null,
        TimeSpan? animationDuration = null,
        EdgeInsets? expandedHeaderPadding = null,
        Color? dividerColor = null,
        double elevation = 2,
        Color? expandIconColor = null,
        double materialGapSize = 16,
        Key? key = null) : this(
        children: children,
        expansionCallback: expansionCallback,
        animationDuration: animationDuration,
        expandedHeaderPadding: expandedHeaderPadding,
        dividerColor: dividerColor,
        elevation: elevation,
        expandIconColor: expandIconColor,
        materialGapSize: materialGapSize,
        allowOnlyOnePanel: false,
        initialOpenPanelValue: null,
        key: key)
    {
    }

    private ExpansionPanelList(
        IReadOnlyList<ExpansionPanel>? children,
        ExpansionPanelCallback? expansionCallback,
        TimeSpan? animationDuration,
        EdgeInsets? expandedHeaderPadding,
        Color? dividerColor,
        double elevation,
        Color? expandIconColor,
        double materialGapSize,
        bool allowOnlyOnePanel,
        object? initialOpenPanelValue,
        Key? key) : base(key)
    {
        TimeSpan effectiveDuration = animationDuration ?? MaterialConstants.ThemeAnimationDuration;
        if (effectiveDuration < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(animationDuration), "Animation duration must be non-negative.");
        }

        if (!double.IsFinite(materialGapSize) || materialGapSize < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(materialGapSize), "Material gap size must be finite and non-negative.");
        }

        Children = children ?? [];
        ExpansionCallback = expansionCallback;
        AnimationDuration = effectiveDuration;
        ExpandedHeaderPadding = expandedHeaderPadding ?? PanelHeaderExpandedDefaultPadding;
        DividerColor = dividerColor;
        Elevation = elevation;
        ExpandIconColor = expandIconColor;
        MaterialGapSize = materialGapSize;
        AllowOnlyOnePanel = allowOnlyOnePanel;
        InitialOpenPanelValue = initialOpenPanelValue;
    }

    public IReadOnlyList<ExpansionPanel> Children { get; }

    public ExpansionPanelCallback? ExpansionCallback { get; }

    public TimeSpan AnimationDuration { get; }

    public EdgeInsets ExpandedHeaderPadding { get; }

    public Color? DividerColor { get; }

    public double Elevation { get; }

    public Color? ExpandIconColor { get; }

    public double MaterialGapSize { get; }

    public object? InitialOpenPanelValue { get; }

    internal bool AllowOnlyOnePanel { get; }

    public static ExpansionPanelList Radio(
        IReadOnlyList<ExpansionPanelRadio>? children = null,
        ExpansionPanelCallback? expansionCallback = null,
        TimeSpan? animationDuration = null,
        object? initialOpenPanelValue = null,
        EdgeInsets? expandedHeaderPadding = null,
        Color? dividerColor = null,
        double elevation = 2,
        Color? expandIconColor = null,
        double materialGapSize = 16,
        Key? key = null)
    {
        return new ExpansionPanelList(
            children: children?.Cast<ExpansionPanel>().ToArray(),
            expansionCallback: expansionCallback,
            animationDuration: animationDuration,
            expandedHeaderPadding: expandedHeaderPadding,
            dividerColor: dividerColor,
            elevation: elevation,
            expandIconColor: expandIconColor,
            materialGapSize: materialGapSize,
            allowOnlyOnePanel: true,
            initialOpenPanelValue: initialOpenPanelValue,
            key: key);
    }

    public override State CreateState() => new ExpansionPanelListState();

    private sealed class ExpansionPanelListState : State<ExpansionPanelList>
    {
        private const string UniqueIdentifiersMessage =
            "All ExpansionPanelRadio identifier values must be unique.";

        private ExpansionPanelRadio? _currentOpenPanel;

        public override void InitState()
        {
            base.InitState();
            if (Widget.AllowOnlyOnePanel)
            {
                DebugAssertions.Assert(AllIdentifiersUnique(), UniqueIdentifiersMessage);
                if (Widget.InitialOpenPanelValue is not null)
                {
                    _currentOpenPanel = SearchPanelByValue(
                        Widget.Children.Cast<ExpansionPanelRadio>(),
                        Widget.InitialOpenPanelValue);
                }
            }
        }

        public override void DidUpdateWidget(ExpansionPanelList oldWidget)
        {
            base.DidUpdateWidget(oldWidget);

            if (Widget.AllowOnlyOnePanel)
            {
                DebugAssertions.Assert(AllIdentifiersUnique(), UniqueIdentifiersMessage);
                // If the previous widget was non-radio ExpansionPanelList, initialize the
                // open panel to widget.initialOpenPanelValue
                if (!oldWidget.AllowOnlyOnePanel)
                {
                    _currentOpenPanel = SearchPanelByValue(
                        Widget.Children.Cast<ExpansionPanelRadio>(),
                        Widget.InitialOpenPanelValue);
                }
            }
            else
            {
                _currentOpenPanel = null;
            }
        }

        private bool AllIdentifiersUnique()
        {
            var identifiers = new HashSet<object>();
            foreach (ExpansionPanelRadio child in Widget.Children.Cast<ExpansionPanelRadio>())
            {
                identifiers.Add(child.Value);
            }

            return identifiers.Count == Widget.Children.Count;
        }

        private bool IsChildExpanded(int index)
        {
            if (Widget.AllowOnlyOnePanel)
            {
                var radioWidget = (ExpansionPanelRadio)Widget.Children[index];
                return Equals(_currentOpenPanel?.Value, radioWidget.Value);
            }

            return Widget.Children[index].IsExpanded;
        }

        private void HandlePressed(bool isExpanded, int index)
        {
            if (Widget.AllowOnlyOnePanel)
            {
                var pressedChild = (ExpansionPanelRadio)Widget.Children[index];

                // If another ExpansionPanelRadio was already open, apply its
                // expansionCallback (if any) to false, because it's closing.
                for (int childIndex = 0; childIndex < Widget.Children.Count; childIndex++)
                {
                    var child = (ExpansionPanelRadio)Widget.Children[childIndex];
                    if (Widget.ExpansionCallback is not null
                        && childIndex != index
                        && Equals(child.Value, _currentOpenPanel?.Value))
                    {
                        Widget.ExpansionCallback(childIndex, false);
                    }
                }

                SetState(() => _currentOpenPanel = isExpanded ? null : pressedChild);
            }

            // !isExpanded is passed because, when HandlePressed, the state of the panel to expand is not yet expanded.
            Widget.ExpansionCallback?.Invoke(index, !isExpanded);
        }

        private static ExpansionPanelRadio? SearchPanelByValue(
            IEnumerable<ExpansionPanelRadio> panels,
            object? value) =>
            panels.FirstOrDefault(panel => Equals(panel.Value, value));

        public override Widget Build(BuildContext context)
        {
            DebugAssertions.Assert(
                MaterialElevation.HasDefinedShadow(Widget.Elevation),
                "Invalid value for elevation. See the kElevationToShadow constant for possible elevation values.");

            var items = new List<MergeableMaterialItem>();
            for (int index = 0; index < Widget.Children.Count; index++)
            {
                if (IsChildExpanded(index)
                    && index != 0
                    && !IsChildExpanded(index - 1))
                {
                    items.Add(new MaterialGap(
                        key: new SaltedKey<BuildContext, int>(context, (index * 2) - 1),
                        size: Widget.MaterialGapSize));
                }

                ExpansionPanel panel = Widget.Children[index];
                bool expanded = IsChildExpanded(index);
                int capturedIndex = index;
                Widget headerWidget = panel.HeaderBuilder(context, expanded);
                Widget expandIconPadded = new Padding(
                    insets: EdgeInsetsDirectional.Only(end: 8.0),
                    child: new IgnorePointer(
                        ignoring: panel.CanTapOnHeader,
                        child: new ExpandIcon(
                            color: Widget.ExpandIconColor,
                            isExpanded: expanded,
                            padding: ExpandIconPadding,
                            splashColor: panel.SplashColor,
                            highlightColor: panel.HighlightColor,
                            onPressed: isExpanded => HandlePressed(isExpanded, capturedIndex))));

                if (!panel.CanTapOnHeader)
                {
                    MaterialLocalizations localizations = MaterialLocalizations.Of(context);
                    expandIconPadded = new Semantics(
                        label: expanded
                            ? localizations.ExpandedIconTapHint
                            : localizations.CollapsedIconTapHint,
                        container: true,
                        child: expandIconPadded);
                }

                Widget header = new Row(
                    children:
                    [
                        new Expanded(
                            new AnimatedContainer(
                                duration: Widget.AnimationDuration,
                                curve: Curves.FastOutSlowIn,
                                margin: expanded ? Widget.ExpandedHeaderPadding : EdgeInsets.Zero,
                                child: new ConstrainedBox(
                                    constraints: new BoxConstraints(MinHeight: PanelHeaderCollapsedHeight),
                                    child: headerWidget))),
                        expandIconPadded,
                    ]);

                if (panel.CanTapOnHeader)
                {
                    header = new MergeSemantics(
                        child: new InkWell(
                            splashColor: panel.SplashColor,
                            highlightColor: panel.HighlightColor,
                            onTap: () => HandlePressed(IsChildExpanded(capturedIndex), capturedIndex),
                            child: header));
                }

                items.Add(new MaterialSlice(
                    key: new SaltedKey<BuildContext, int>(context, index * 2),
                    color: panel.BackgroundColor,
                    child: new Column(
                        children:
                        [
                            header,
                            new AnimatedCrossFade(
                                firstChild: new LimitedBox(
                                    maxWidth: 0.0,
                                    child: new SizedBox(width: double.PositiveInfinity, height: 0.0)),
                                secondChild: panel.Body,
                                firstCurve: new Interval(0.0, 0.6, Curves.FastOutSlowIn),
                                secondCurve: new Interval(0.4, 1.0, Curves.FastOutSlowIn),
                                sizeCurve: Curves.FastOutSlowIn,
                                crossFadeState: expanded ? CrossFadeState.ShowSecond : CrossFadeState.ShowFirst,
                                duration: Widget.AnimationDuration),
                        ])));

                if (expanded && index != Widget.Children.Count - 1)
                {
                    items.Add(new MaterialGap(
                        key: new SaltedKey<BuildContext, int>(context, (index * 2) + 1),
                        size: Widget.MaterialGapSize));
                }
            }

            return new MergeableMaterial(
                children: items,
                elevation: Widget.Elevation,
                hasDividers: true,
                dividerColor: Widget.DividerColor);
        }
    }
}
