using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/text_selection_toolbar.dart

/// <summary>Builds a toolbar around its content.</summary>
public delegate Widget ToolbarBuilder(BuildContext context, Widget child);

/// <summary>
/// A fully-functional Material-style text selection toolbar.
/// </summary>
/// <remarks>
/// Tries to position itself above <see cref="AnchorAbove"/>, but if it doesn't fit, then it positions itself below
/// <see cref="AnchorBelow"/>. If any children don't fit in the menu, an overflow menu will automatically be created.
/// </remarks>
public class TextSelectionToolbar : StatelessWidget
{
    internal const double ToolbarHeight = 44.0;
    internal const double ToolbarContentDistance = 8.0;
    internal const double ToolbarScreenPadding = 8.0;

    /// <summary>The size of the text selection handles.</summary>
    public const double HandleSize = 22.0;

    /// <summary>Padding between the toolbar and the anchor when the toolbar is below it.</summary>
    public const double ToolbarContentDistanceBelow = HandleSize - 2.0;

    public TextSelectionToolbar(
        Offset anchorAbove,
        Offset anchorBelow,
        IReadOnlyList<Widget> children,
        ToolbarBuilder? toolbarBuilder = null,
        Key? key = null) : base(key)
    {
        ArgumentNullException.ThrowIfNull(children);
        if (children.Count == 0)
        {
            throw new ArgumentException("TextSelectionToolbar children must not be empty.", nameof(children));
        }

        AnchorAbove = anchorAbove;
        AnchorBelow = anchorBelow;
        Children = children;
        ToolbarBuilder = toolbarBuilder ?? DefaultToolbarBuilder;
    }

    /// <summary>
    /// The focal point above which the toolbar attempts to position itself. If there is not enough room above before
    /// reaching the top of the screen, then the toolbar will position itself below <see cref="AnchorBelow"/>.
    /// </summary>
    public Offset AnchorAbove { get; }

    /// <summary>
    /// The focal point below which the toolbar attempts to position itself, if it doesn't fit above
    /// <see cref="AnchorAbove"/>.
    /// </summary>
    public Offset AnchorBelow { get; }

    /// <summary>The children that will be displayed in the text selection toolbar. Must not be empty.</summary>
    public IReadOnlyList<Widget> Children { get; }

    /// <summary>
    /// Builds the toolbar container: given the toolbar's content, it returns the container with that child.
    /// </summary>
    public ToolbarBuilder ToolbarBuilder { get; }

    public override Widget Build(BuildContext context)
    {
        // Incorporate the padding distance between the content and toolbar.
        var anchorAbovePadded = AnchorAbove - new Offset(0.0, ToolbarContentDistance);
        var anchorBelowPadded = AnchorBelow + new Offset(0.0, ToolbarContentDistanceBelow);
        double paddingAbove = MediaQuery.PaddingOf(context).Top + ToolbarScreenPadding;
        double availableHeight = anchorAbovePadded.Dy - ToolbarContentDistance - paddingAbove;
        bool fitsAbove = ToolbarHeight <= availableHeight;
        // Makes up for the Padding above the Stack.
        var localAdjustment = new Offset(ToolbarScreenPadding, paddingAbove);

        return new Padding(
            EdgeInsets.FromLTRB(ToolbarScreenPadding, paddingAbove, ToolbarScreenPadding, ToolbarScreenPadding),
            new CustomSingleChildLayout(
                new TextSelectionToolbarLayoutDelegate(
                    anchorAbove: anchorAbovePadded - localAdjustment,
                    anchorBelow: anchorBelowPadded - localAdjustment,
                    fitsAbove: fitsAbove),
                new TextSelectionToolbarOverflowable(
                    isAbove: fitsAbove,
                    toolbarBuilder: ToolbarBuilder,
                    children: Children)));
    }

    // Build the default Android Material text selection menu toolbar.
    private static Widget DefaultToolbarBuilder(BuildContext context, Widget child) =>
        new TextSelectionToolbarContainer(child: child);
}

// A toolbar containing the given children. If they overflow the width available, then the overflowing children will be
// displayed in an overflow menu.
internal sealed class TextSelectionToolbarOverflowable : StatefulWidget
{
    public TextSelectionToolbarOverflowable(
        bool isAbove,
        ToolbarBuilder toolbarBuilder,
        IReadOnlyList<Widget> children,
        Key? key = null) : base(key)
    {
        DebugAssertions.Assert(children.Count > 0);
        IsAbove = isAbove;
        ToolbarBuilder = toolbarBuilder;
        Children = children;
    }

    // When true, the toolbar fits above its anchor and will be positioned there.
    public bool IsAbove { get; }

    // Builds the toolbar that will be populated with the children and fit inside of the layout that adjusts to
    // overflow.
    public ToolbarBuilder ToolbarBuilder { get; }

    public IReadOnlyList<Widget> Children { get; }

    public override State CreateState() => new TextSelectionToolbarOverflowableState();

    private sealed class TextSelectionToolbarOverflowableState : State<TextSelectionToolbarOverflowable>
    {
        // Whether or not the overflow menu is open. When it is closed, the menu items that don't overflow are shown.
        // When it is open, only the overflowing menu items are shown.
        private bool _overflowOpen;

        // The key for TextSelectionToolbarTrailingEdgeAlign.
        private UniqueKey _containerKey = new();

        // Close the menu and reset layout calculations, as in when the menu has changed and saved values are no longer
        // relevant. This should be called in SetState or another context where a rebuild is happening.
        private void Reset()
        {
            // Change TextSelectionToolbarTrailingEdgeAlign's key when the menu changes in order to cause it to
            // rebuild. This lets it recalculate its saved width for the new set of children, and it prevents
            // AnimatedSize from animating the size change.
            _containerKey = new UniqueKey();
            // If the menu items change, make sure the overflow menu is closed. This prevents getting into a broken
            // state where _overflowOpen is true when there are not enough children to cause overflow.
            _overflowOpen = false;
        }

        public override void DidUpdateWidget(TextSelectionToolbarOverflowable oldWidget)
        {
            base.DidUpdateWidget(oldWidget);
            // If the children are changing at all, the current page should be reset.
            if (!Widget.Children.SequenceEqual(oldWidget.Children))
            {
                Reset();
            }
        }

        public override Widget Build(BuildContext context)
        {
            DebugAssertions.Assert(MaterialDebug.DebugCheckHasMaterialLocalizations(context));
            MaterialLocalizations localizations = MaterialLocalizations.Of(context);
            TextDirection textDirection = Directionality.Of(context);

            return new TextSelectionToolbarTrailingEdgeAlign(
                key: _containerKey,
                overflowOpen: _overflowOpen,
                textDirection: textDirection,
                child: new AnimatedSize(
                    // This duration was eyeballed on a Pixel 2 emulator running Android API 28.
                    duration: TimeSpan.FromMilliseconds(140),
                    child: Widget.ToolbarBuilder(
                        context,
                        new TextSelectionToolbarItemsLayout(
                            isAbove: Widget.IsAbove,
                            overflowOpen: _overflowOpen,
                            textDirection: textDirection,
                            children:
                            [
                                // The nav button that shows and hides the overflow menu is the first child.
                                new TextSelectionToolbarOverflowButton(
                                    key: _overflowOpen
                                        ? StandardComponentType.BackButton.Key()
                                        : StandardComponentType.MoreButton.Key(),
                                    icon: new Icon(_overflowOpen ? Icons.ArrowBack : Icons.MoreVert),
                                    onPressed: () => SetState(() => _overflowOpen = !_overflowOpen),
                                    tooltip: _overflowOpen
                                        ? localizations.BackButtonTooltip
                                        : localizations.MoreButtonTooltip),
                                .. Widget.Children,
                            ]))));
        }
    }
}

// When the overflow menu is open, it tries to align its trailing edge to the trailing edge of the closed menu. This
// widget handles this effect by measuring and maintaining the width of the closed menu and aligning the child to that
// side.
internal sealed class TextSelectionToolbarTrailingEdgeAlign : SingleChildRenderObjectWidget
{
    public TextSelectionToolbarTrailingEdgeAlign(
        bool overflowOpen,
        TextDirection textDirection,
        Widget child,
        Key? key = null) : base(child, key)
    {
        OverflowOpen = overflowOpen;
        TextDirection = textDirection;
    }

    public bool OverflowOpen { get; }

    public TextDirection TextDirection { get; }

    public override RenderObject CreateRenderObject(BuildContext context)
    {
        return new RenderTextSelectionToolbarTrailingEdgeAlign(OverflowOpen, TextDirection);
    }

    public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
    {
        var align = (RenderTextSelectionToolbarTrailingEdgeAlign)renderObject;
        align.OverflowOpen = OverflowOpen;
        align.TextDirection = TextDirection;
    }
}

internal sealed class RenderTextSelectionToolbarTrailingEdgeAlign : RenderProxyBox
{
    private bool _overflowOpen;
    private TextDirection _textDirection;

    // The width of the menu when it was closed. This is used to achieve the behavior where the open menu aligns its
    // trailing edge to the closed menu's trailing edge.
    private double? _closedWidth;

    public RenderTextSelectionToolbarTrailingEdgeAlign(bool overflowOpen, TextDirection textDirection)
    {
        _overflowOpen = overflowOpen;
        _textDirection = textDirection;
    }

    public bool OverflowOpen
    {
        get => _overflowOpen;
        set
        {
            if (_overflowOpen == value)
            {
                return;
            }

            _overflowOpen = value;
            MarkNeedsLayout();
        }
    }

    public TextDirection TextDirection
    {
        get => _textDirection;
        set
        {
            if (_textDirection == value)
            {
                return;
            }

            _textDirection = value;
            MarkNeedsLayout();
        }
    }

    public override void SetupParentData(RenderObject child)
    {
        ArgumentNullException.ThrowIfNull(child);
        if (child.parentData is not ToolbarItemsParentData)
        {
            child.parentData = new ToolbarItemsParentData();
        }
    }

    protected override void PerformLayout()
    {
        RenderBox child = Child!;
        child.Layout(Constraints.Loosen(), parentUsesSize: true);

        // Save the width when the menu is closed. If the menu changes, this width is invalid, so it's important that
        // this RenderBox be recreated in that case. Currently, this is achieved by providing a new key to
        // TextSelectionToolbarTrailingEdgeAlign.
        if (!OverflowOpen && _closedWidth is null)
        {
            _closedWidth = child.Size.Width;
        }

        Size = Constraints.Constrain(new Size(
            // If the open menu is wider than the closed menu, just use its own width and don't worry about aligning
            // the trailing edges. _closedWidth is used even when the menu is closed to allow it to animate its size
            // while keeping the same edge alignment.
            _closedWidth is null || child.Size.Width > _closedWidth.Value
                ? child.Size.Width
                : _closedWidth.Value,
            child.Size.Height));

        // Set the offset in the parent data such that the child will be aligned to the trailing
        // edge, depending on the text direction.
        ((ToolbarItemsParentData)child.parentData!).offset = new Offset(
            TextDirection == TextDirection.Rtl ? 0.0 : Size.Width - child.Size.Width,
            0.0);
    }

    // Paint at the offset set in the parent data.
    public override void Paint(PaintingContext context, Offset offset)
    {
        ArgumentNullException.ThrowIfNull(context);
        RenderBox child = Child!;
        var childParentData = (ToolbarItemsParentData)child.parentData!;
        context.PaintChild(child, childParentData.offset + offset);
    }

    // Include the parent data offset in the hit test.
    protected override bool HitTestChildren(BoxHitTestResult result, Offset position)
    {
        RenderBox child = Child!;
        var childParentData = (ToolbarItemsParentData)child.parentData!;
        return result.AddWithPaintOffset(
            childParentData.offset,
            position,
            (hitResult, transformed) => child.HitTest(hitResult, transformed));
    }

    /// <inheritdoc />
    public override void ApplyPaintTransform(RenderObject child, Matrix4 transform)
    {
        ArgumentNullException.ThrowIfNull(child);
        ArgumentNullException.ThrowIfNull(transform);
        Offset childOffset = ((ToolbarItemsParentData)child.parentData!).offset;
        transform.TranslateByDouble(childOffset.Dx, childOffset.Dy, 0, 1);
        base.ApplyPaintTransform(child, transform);
    }
}

// Renders the menu items in the correct positions in the menu and its overflow submenu based on calculating which item
// would first overflow.
internal sealed class TextSelectionToolbarItemsLayout : MultiChildRenderObjectWidget
{
    public TextSelectionToolbarItemsLayout(
        bool isAbove,
        bool overflowOpen,
        TextDirection textDirection,
        IReadOnlyList<Widget> children,
        Key? key = null) : base(children, key)
    {
        IsAbove = isAbove;
        OverflowOpen = overflowOpen;
        TextDirection = textDirection;
    }

    public bool IsAbove { get; }

    public bool OverflowOpen { get; }

    public TextDirection TextDirection { get; }

    public override RenderObject CreateRenderObject(BuildContext context)
    {
        return new RenderTextSelectionToolbarItemsLayout(IsAbove, OverflowOpen, TextDirection);
    }

    public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
    {
        var layout = (RenderTextSelectionToolbarItemsLayout)renderObject;
        layout.IsAbove = IsAbove;
        layout.TextDirection = TextDirection;
        layout.OverflowOpen = OverflowOpen;
    }

    public override Element CreateElement() => new TextSelectionToolbarItemsLayoutElement(this);
}

internal sealed class TextSelectionToolbarItemsLayoutElement : MultiChildRenderObjectElement
{
    public TextSelectionToolbarItemsLayoutElement(TextSelectionToolbarItemsLayout widget) : base(widget)
    {
    }

    private static bool ShouldPaint(Element child) =>
        ((ToolbarItemsParentData)child.RenderObject!.parentData!).ShouldPaint;

    public override void DebugVisitOnstageChildren(Action<Element> visitor)
    {
        foreach (Element child in Children.Where(ShouldPaint))
        {
            visitor(child);
        }
    }
}

internal sealed class RenderTextSelectionToolbarItemsLayout : RenderBox,
    IRenderBoxContainerDefaultsMixin<RenderBox, ToolbarItemsParentData>,
    IRenderObjectContainer
{
    private readonly RenderBoxContainerDefaultsMixin<RenderBox, ToolbarItemsParentData> _container;
    private bool _isAbove;
    private bool _overflowOpen;
    private TextDirection _textDirection;

    // The index of the last item that doesn't overflow.
    private int _lastIndexThatFits = -1;

    public RenderTextSelectionToolbarItemsLayout(
        bool isAbove,
        bool overflowOpen,
        TextDirection textDirection)
    {
        _container = new RenderBoxContainerDefaultsMixin<RenderBox, ToolbarItemsParentData>(this);
        _isAbove = isAbove;
        _overflowOpen = overflowOpen;
        _textDirection = textDirection;
    }

    public bool IsAbove
    {
        get => _isAbove;
        set
        {
            if (_isAbove == value)
            {
                return;
            }

            _isAbove = value;
            MarkNeedsLayout();
        }
    }

    public bool OverflowOpen
    {
        get => _overflowOpen;
        set
        {
            if (_overflowOpen == value)
            {
                return;
            }

            _overflowOpen = value;
            MarkNeedsLayout();
        }
    }

    public TextDirection TextDirection
    {
        get => _textDirection;
        set
        {
            if (_textDirection == value)
            {
                return;
            }

            _textDirection = value;
            MarkNeedsLayout();
        }
    }

    public int ChildCount => _container.ChildCount;

    public RenderBox? FirstChild => _container.FirstChild;

    public RenderBox? LastChild => _container.LastChild;

    public RenderBox? ChildBefore(RenderBox child) => _container.ChildBefore(child);

    public RenderBox? ChildAfter(RenderBox child) => _container.ChildAfter(child);

    public void Add(RenderBox child) => _container.Add(child);

    public void AddAll(List<RenderBox>? children) => _container.AddAll(children);

    public void RemoveAll() => _container.RemoveAll();

    public override void SetupParentData(RenderObject child)
    {
        if (child.parentData is not ToolbarItemsParentData)
        {
            child.parentData = new ToolbarItemsParentData();
        }
    }

    protected override void PerformLayout()
    {
        _lastIndexThatFits = -1;
        if (FirstChild is null)
        {
            Size = Constraints.Smallest;
            return;
        }

        LayoutChildren();
        PlaceChildren();
        ResizeChildrenWhenOverflow();
    }

    // Decide which children will be painted, set their ShouldPaint, and set the offset that painted children will be
    // placed at.
    private void PlaceChildren() => Size = OverflowOpen ? PlaceChildrenVertically() : PlaceChildrenHorizontally();

    // Layout the necessary children, and figure out where the children first overflow, if at all.
    private void LayoutChildren()
    {
        // When overflow is not open, the toolbar is always a specific height.
        BoxConstraints sizedConstraints = OverflowOpen
            ? Constraints
            : BoxConstraints.Loose(new Size(Constraints.MaxWidth, TextSelectionToolbar.ToolbarHeight));
        BoxConstraints childConstraints = sizedConstraints.Loosen();
        double width = 0.0;
        int index = -1;
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            index++;
            // No need to layout children inside the overflow menu when it's closed. The opposite is not true. It is
            // necessary to layout the children that don't overflow when the overflow menu is open in order to
            // calculate _lastIndexThatFits.
            if (_lastIndexThatFits != -1 && !OverflowOpen)
            {
                continue;
            }

            child.Layout(childConstraints, parentUsesSize: true);
            width += child.Size.Width;
            if (width > sizedConstraints.MaxWidth && _lastIndexThatFits == -1)
            {
                _lastIndexThatFits = index - 1;
            }
        }

        // If the last child overflows, but only because of the width of the overflow button, then just show it and hide
        // the overflow button.
        RenderBox navigationButton = FirstChild!;
        if (_lastIndexThatFits != -1
            && _lastIndexThatFits == ChildCount - 2
            && width - navigationButton.Size.Width <= sizedConstraints.MaxWidth)
        {
            _lastIndexThatFits = -1;
        }
    }

    // Returns true when the child should be painted, false otherwise.
    private bool ShouldPaintChild(RenderBox child, int index)
    {
        // Paint the nav button when there is overflow.
        if (ReferenceEquals(child, FirstChild))
        {
            return _lastIndexThatFits != -1;
        }

        // If there is no overflow, all children besides the nav button are painted.
        if (_lastIndexThatFits == -1)
        {
            return true;
        }

        // When there is overflow, paint if the child is in the part of the menu that is currently open. Overflowing
        // children are painted when the overflow menu is open, and the children that fit are painted when the overflow
        // menu is closed.
        return (index > _lastIndexThatFits) == OverflowOpen;
    }

    private Size PlaceChildrenHorizontally()
    {
        RenderBox navigationButton = FirstChild!;
        bool isRtl = TextDirection == TextDirection.Rtl;
        var contentItems = new List<RenderBox>();
        double totalWidth = 0.0;
        double maxHeight = 0.0;
        int index = -1;
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            index++;
            var parentData = (ToolbarItemsParentData)child.parentData!;
            parentData.ShouldPaint = ShouldPaintChild(child, index);
            if (!parentData.ShouldPaint)
            {
                continue;
            }

            totalWidth += child.Size.Width;
            maxHeight = Math.Max(maxHeight, child.Size.Height);
            if (!ReferenceEquals(child, navigationButton))
            {
                contentItems.Add(child);
            }
        }

        bool showNavigationButton = _lastIndexThatFits >= 0;
        if (isRtl)
        {
            if (showNavigationButton)
            {
                ((ToolbarItemsParentData)navigationButton.parentData!).offset = default;
            }

            double rightEdge = totalWidth;
            foreach (RenderBox item in contentItems)
            {
                rightEdge -= item.Size.Width;
                ((ToolbarItemsParentData)item.parentData!).offset = new Offset(rightEdge, 0.0);
            }
        }
        else
        {
            double currentX = 0.0;
            foreach (RenderBox item in contentItems)
            {
                ((ToolbarItemsParentData)item.parentData!).offset = new Offset(currentX, 0.0);
                currentX += item.Size.Width;
            }

            if (showNavigationButton)
            {
                ((ToolbarItemsParentData)navigationButton.parentData!).offset = new Offset(currentX, 0.0);
            }
        }

        return new Size(totalWidth, maxHeight);
    }

    private Size PlaceChildrenVertically()
    {
        RenderBox navigationButton = FirstChild!;
        var navigationParentData = (ToolbarItemsParentData)navigationButton.parentData!;
        double currentY = 0.0;
        double maxWidth = 0.0;
        navigationParentData.ShouldPaint = ShouldPaintChild(navigationButton, 0);
        if (navigationParentData.ShouldPaint && !IsAbove)
        {
            navigationParentData.offset = default;
            currentY += navigationButton.Size.Height;
            maxWidth = Math.Max(maxWidth, navigationButton.Size.Width);
        }

        int index = -1;
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            index++;
            if (ReferenceEquals(child, navigationButton))
            {
                continue;
            }

            var parentData = (ToolbarItemsParentData)child.parentData!;
            parentData.ShouldPaint = ShouldPaintChild(child, index);
            if (!parentData.ShouldPaint)
            {
                continue;
            }

            parentData.offset = new Offset(0.0, currentY);
            currentY += child.Size.Height;
            maxWidth = Math.Max(maxWidth, child.Size.Width);
        }

        if (IsAbove && navigationParentData.ShouldPaint)
        {
            navigationParentData.offset = new Offset(0.0, currentY);
            currentY += navigationButton.Size.Height;
            maxWidth = Math.Max(maxWidth, navigationButton.Size.Width);
        }

        return new Size(maxWidth, currentY);
    }

    // Horizontally expand the children when the menu overflows so they can react to pointer events into their whole
    // area.
    private void ResizeChildrenWhenOverflow()
    {
        if (!OverflowOpen)
        {
            return;
        }

        RenderBox navigationButton = FirstChild!;
        int index = -1;
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            index++;
            if (ReferenceEquals(child, navigationButton) || !ShouldPaintChild(child, index))
            {
                continue;
            }

            child.Layout(BoxConstraints.TightFor(width: Size.Width), parentUsesSize: true);
        }
    }

    public override void Paint(PaintingContext context, Offset offset)
    {
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            var parentData = (ToolbarItemsParentData)child.parentData!;
            if (parentData.ShouldPaint)
            {
                context.PaintChild(child, parentData.offset + offset);
            }
        }
    }

    protected override bool HitTestChildren(BoxHitTestResult result, Offset position)
    {
        for (RenderBox? child = LastChild; child is not null; child = ChildBefore(child))
        {
            var parentData = (ToolbarItemsParentData)child.parentData!;
            if (!parentData.ShouldPaint)
            {
                continue;
            }

            RenderBox localChild = child;
            bool isHit = result.AddWithPaintOffset(
                parentData.offset,
                position,
                (hitResult, transformed) => localChild.HitTest(hitResult, transformed));
            if (isHit)
            {
                return true;
            }
        }

        return false;
    }

    public override void VisitChildren(Action<RenderObject> visitor)
    {
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            visitor(child);
        }
    }

    public override void VisitChildrenForSemantics(Action<RenderObject> visitor)
    {
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            var parentData = (ToolbarItemsParentData)child.parentData!;
            if (parentData.ShouldPaint)
            {
                visitor(child);
            }
        }
    }

    public void Insert(RenderBox child, RenderBox? after = null) => _container.Insert(child, after);

    public void Move(RenderBox child, RenderBox? after = null) => _container.Move(child, after);

    public void Remove(RenderBox child) => _container.Remove(child);

    public void DefaultPaint(PaintingContext context, Offset offset) => _container.DefaultPaint(context, offset);

    public bool DefaultHitTestChildren(BoxHitTestResult result, Offset position) =>
        _container.DefaultHitTestChildren(result, position);

    bool IRenderObjectContainer.DebugValidateChild(RenderObject child) =>
        DebugValidateChildType<RenderBox>(this, child);

    void IRenderObjectContainer.Insert(RenderObject child, RenderObject? after) =>
        Insert((RenderBox)child, after as RenderBox);

    void IRenderObjectContainer.Move(RenderObject child, RenderObject? after) =>
        Move((RenderBox)child, after as RenderBox);

    void IRenderObjectContainer.Remove(RenderObject child) => Remove((RenderBox)child);
}

// The Material-styled toolbar outline. Fill it with any widgets you want. No overflow ability.
internal sealed class TextSelectionToolbarContainer : StatelessWidget
{
    // These colors were taken from a screenshot of a Pixel 6 emulator running Android API level 34.
    private static readonly Color DefaultColorLight = new(0xFFFFFFFF);
    private static readonly Color DefaultColorDark = new(0xFF424242);

    public TextSelectionToolbarContainer(Widget child)
    {
        Child = child;
    }

    public Widget Child { get; }

    private static Color GetColor(ColorScheme colorScheme)
    {
        bool isDark = colorScheme.Brightness == Brightness.Dark;
        // The same instance, as in Dart: only the default color scheme's own surface is replaced.
        bool isDefaultSurface = ReferenceEquals(
            (isDark ? ThemeData.Dark : ThemeData.Light).ColorScheme.Surface,
            colorScheme.Surface);
        if (!isDefaultSurface)
        {
            return colorScheme.Surface;
        }

        return isDark ? DefaultColorDark : DefaultColorLight;
    }

    public override Widget Build(BuildContext context)
    {
        ThemeData theme = Theme.Of(context);
        return new Material(
            // This value was eyeballed to match the native text selection menu on a Pixel 6 emulator running Android
            // API level 34.
            borderRadius: BorderRadius.Circular(TextSelectionToolbar.ToolbarHeight / 2.0),
            clipBehavior: Clip.AntiAlias,
            color: GetColor(theme.ColorScheme),
            elevation: 1.0,
            type: MaterialType.Card,
            child: Child);
    }
}

// A button styled like a Material native Android text selection overflow menu forward and back controls.
internal sealed class TextSelectionToolbarOverflowButton : StatelessWidget
{
    public TextSelectionToolbarOverflowButton(
        Icon icon,
        Action? onPressed = null,
        string? tooltip = null,
        Key? key = null) : base(key)
    {
        Icon = icon;
        OnPressed = onPressed;
        Tooltip = tooltip;
    }

    public Icon Icon { get; }

    public Action? OnPressed { get; }

    public string? Tooltip { get; }

    public override Widget Build(BuildContext context)
    {
        return new Material(
            type: MaterialType.Card,
            color: new Color(0x00000000),
            child: new IconButton(
                icon: Icon,
                onPressed: OnPressed,
                tooltip: Tooltip));
    }
}
