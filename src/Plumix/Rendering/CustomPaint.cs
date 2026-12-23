using System.Diagnostics;
using Plumix.Foundation;
using Plumix.UI;

namespace Plumix.Rendering;

// Dart parity source: flutter/packages/flutter/lib/src/rendering/custom_paint.dart

/// <summary>Signature of the function returned by <see cref="CustomPainter.SemanticsBuilder"/>.</summary>
/// <remarks>Builds semantics information describing the picture drawn by a <see cref="CustomPainter"/>.</remarks>
public delegate IReadOnlyList<CustomPainterSemantics> SemanticsBuilderCallback(Size size);

public abstract class CustomPainter : IListenable, IDisposable
{
    protected CustomPainter() : this(null)
    {
    }

    protected CustomPainter(IListenable? repaint)
    {
        Repaint = repaint;
    }

    internal IListenable? Repaint { get; }

    /// <inheritdoc />
    /// <remarks>Dart's <c>CustomPainter.toString</c>: the identity, then the repaint listenable.</remarks>
    public override string ToString() => $"{Diagnostics.DescribeIdentity(this)}({Repaint?.ToString() ?? ""})";

    /// <summary>Registers a closure to be notified when it is time to repaint.</summary>
    public virtual void AddListener(Action listener) => Repaint?.AddListener(listener);

    /// <summary>Removes a previously registered closure from the list the object notifies.</summary>
    public virtual void RemoveListener(Action listener) => Repaint?.RemoveListener(listener);

    public abstract void Paint(Canvas canvas, Size size);

    /// <summary>
    /// Returns a function that builds semantic information for the picture drawn by this painter, or null when the
    /// painter contributes no semantics.
    /// </summary>
    /// <remarks>
    /// The rectangles of the returned list are in the coordinate space of the size passed to the function. A
    /// <see cref="CustomPainterSemantics.Key"/> lets a node keep its identity when the list changes.
    /// </remarks>
    public virtual SemanticsBuilderCallback? SemanticsBuilder => null;

    /// <summary>
    /// Called whenever a new instance of the painter is provided, to check whether it would generate different
    /// semantics. By default this delegates to <see cref="ShouldRepaint"/>.
    /// </summary>
    public virtual bool ShouldRebuildSemantics(CustomPainter oldDelegate) => ShouldRepaint(oldDelegate);

    public abstract bool ShouldRepaint(CustomPainter oldDelegate);

    public virtual bool? HitTest(Offset position) => null;

    public virtual void Dispose()
    {
    }
}

/// <summary>
/// Contains properties describing information drawn in a rectangle contained by the canvas used by a
/// <see cref="CustomPainter"/>.
/// </summary>
public class CustomPainterSemantics
{
    public CustomPainterSemantics(
        Rect rect,
        SemanticsProperties properties,
        Key? key = null,
        Matrix4? transform = null,
        IReadOnlyCollection<SemanticsTag>? tags = null)
    {
        ArgumentNullException.ThrowIfNull(properties);
        Key = key;
        Rect = rect;
        Properties = properties;
        Transform = transform;
        Tags = tags;
    }

    /// <summary>Identifies this object in a list of siblings; keys must be unique within the list.</summary>
    public Key? Key { get; }

    /// <summary>The location and size of the box on the canvas that this information describes.</summary>
    public Rect Rect { get; }

    /// <summary>
    /// The transform from the canvas' coordinate system to its parent's, or null for the identity transform.
    /// </summary>
    public Matrix4? Transform { get; }

    /// <summary>Contains properties that are assigned to the created or updated semantics node.</summary>
    public SemanticsProperties Properties { get; }

    /// <summary>Tags used by the parent node to determine the layout of the semantics tree.</summary>
    public IReadOnlyCollection<SemanticsTag>? Tags { get; }
}

/// <summary>Provides a canvas on which to draw during the paint phase.</summary>
public class RenderCustomPaint : RenderProxyBox
{
    private CustomPainter? _painter;
    private CustomPainter? _foregroundPainter;
    private Size _preferredSize;
    private SemanticsBuilderCallback? _backgroundSemanticsBuilder;
    private SemanticsBuilderCallback? _foregroundSemanticsBuilder;
    private IReadOnlyList<SemanticsNode>? _backgroundSemanticsNodes;
    private IReadOnlyList<SemanticsNode>? _foregroundSemanticsNodes;

    public RenderCustomPaint(
        CustomPainter? painter = null,
        CustomPainter? foregroundPainter = null,
        Size preferredSize = default,
        bool isComplex = false,
        bool willChange = false,
        RenderBox? child = null)
    {
        _painter = painter;
        _foregroundPainter = foregroundPainter;
        _preferredSize = preferredSize;
        IsComplex = isComplex;
        WillChange = willChange;
        Child = child;
    }

    /// <summary>The background custom paint delegate, painted behind the child.</summary>
    public CustomPainter? Painter
    {
        get => _painter;
        set
        {
            if (Equals(_painter, value))
            {
                return;
            }

            CustomPainter? oldPainter = _painter;
            _painter = value;
            DidUpdatePainter(_painter, oldPainter);
        }
    }

    /// <summary>The foreground custom paint delegate, painted in front of the child.</summary>
    public CustomPainter? ForegroundPainter
    {
        get => _foregroundPainter;
        set
        {
            if (Equals(_foregroundPainter, value))
            {
                return;
            }

            CustomPainter? oldPainter = _foregroundPainter;
            _foregroundPainter = value;
            DidUpdatePainter(_foregroundPainter, oldPainter);
        }
    }

    private void DidUpdatePainter(CustomPainter? newPainter, CustomPainter? oldPainter)
    {
        // Check if we need to repaint.
        if (newPainter is null)
        {
            DebugAssertions.Assert(oldPainter is not null); // We should be called only for changes.
            MarkNeedsPaint();
        }
        else if (oldPainter is null
                 || newPainter.GetType() != oldPainter.GetType()
                 || newPainter.ShouldRepaint(oldPainter))
        {
            MarkNeedsPaint();
        }

        if (Attached)
        {
            oldPainter?.RemoveListener(MarkNeedsPaint);
            newPainter?.AddListener(MarkNeedsPaint);
        }

        // Check if we need to rebuild semantics.
        if (newPainter is null)
        {
            DebugAssertions.Assert(oldPainter is not null); // We should be called only for changes.
            if (Attached)
            {
                MarkNeedsSemanticsUpdate();
            }
        }
        else if (oldPainter is null
                 || newPainter.GetType() != oldPainter.GetType()
                 || newPainter.ShouldRebuildSemantics(oldPainter))
        {
            MarkNeedsSemanticsUpdate();
        }
    }

    /// <summary>
    /// The size that this object should aim for, given the layout constraints, if there is no child.
    /// </summary>
    public Size PreferredSize
    {
        get => _preferredSize;
        set
        {
            if (_preferredSize == value)
            {
                return;
            }

            _preferredSize = value;
            MarkNeedsLayout();
        }
    }

    /// <summary>Whether to hint that this layer's painting should be cached.</summary>
    public bool IsComplex { get; set; }

    /// <summary>Whether to hint that this layer's painting is likely to change in the next frame.</summary>
    public bool WillChange { get; set; }

    protected override double ComputeMinIntrinsicWidth(double height) =>
        Child is null ? FiniteOrZero(PreferredSize.Width) : base.ComputeMinIntrinsicWidth(height);

    protected override double ComputeMaxIntrinsicWidth(double height) =>
        Child is null ? FiniteOrZero(PreferredSize.Width) : base.ComputeMaxIntrinsicWidth(height);

    protected override double ComputeMinIntrinsicHeight(double width) =>
        Child is null ? FiniteOrZero(PreferredSize.Height) : base.ComputeMinIntrinsicHeight(width);

    protected override double ComputeMaxIntrinsicHeight(double width) =>
        Child is null ? FiniteOrZero(PreferredSize.Height) : base.ComputeMaxIntrinsicHeight(width);

    private static double FiniteOrZero(double value) => double.IsFinite(value) ? value : 0.0;

    protected override void OnAttach()
    {
        base.OnAttach();
        _painter?.AddListener(MarkNeedsPaint);
        _foregroundPainter?.AddListener(MarkNeedsPaint);
    }

    protected override void OnDetach()
    {
        _painter?.RemoveListener(MarkNeedsPaint);
        _foregroundPainter?.RemoveListener(MarkNeedsPaint);
        base.OnDetach();
    }

    protected override bool HitTestChildren(BoxHitTestResult result, Offset position)
    {
        if (_foregroundPainter is not null && (_foregroundPainter.HitTest(position) ?? false))
        {
            return true;
        }

        return base.HitTestChildren(result, position);
    }

    protected override bool HitTestSelf(Offset position) =>
        _painter is not null && (_painter.HitTest(position) ?? true);

    protected override void PerformLayout()
    {
        base.PerformLayout();
        MarkNeedsSemanticsUpdate();
    }

    public override Size ComputeSizeForNoChild(BoxConstraints constraints) => constraints.Constrain(PreferredSize);

    private void PaintWithPainter(PaintingContext context, Offset offset, CustomPainter painter)
    {
        Canvas canvas = context.Canvas;
        canvas.Save();
        int debugPreviousCanvasSaveCount = canvas.GetSaveCount();
        if (offset != default)
        {
            canvas.Translate(offset.Dx, offset.Dy);
        }

        painter.Paint(context.Canvas, Size);
        if (Constants.KDebugMode && ReferenceEquals(canvas, context.Canvas))
        {
            DebugCheckSaveCount(painter, debugPreviousCanvasSaveCount, canvas.GetSaveCount());
        }

        context.Canvas.Restore();
    }

    private static void DebugCheckSaveCount(CustomPainter painter, int previous, int current)
    {
        // This isn't perfect. For example, we can't catch the case of someone first restoring, then setting a
        // transform or whatnot, then saving.
        if (current > previous)
        {
            int extra = current - previous;
            throw new FlutterError(
            [
                new ErrorSummary(
                    $"The {painter} custom painter called canvas.save() or canvas.saveLayer() at least "
                    + $"{extra} more time{(extra == 1 ? "" : "s")} than it called canvas.restore()."),
                new ErrorDescription(
                    "This leaves the canvas in an inconsistent state and will probably result in a broken display."),
                new ErrorHint(
                    "You must pair each call to save()/saveLayer() with a later matching call to restore()."),
            ]);
        }

        if (current < previous)
        {
            int extra = previous - current;
            throw new FlutterError(
            [
                new ErrorSummary(
                    $"The {painter} custom painter called canvas.restore() "
                    + $"{extra} more time{(extra == 1 ? "" : "s")} "
                    + "than it called canvas.save() or canvas.saveLayer()."),
                new ErrorDescription(
                    "This leaves the canvas in an inconsistent state and will result in a broken display."),
                new ErrorHint("You should only call restore() if you first called save() or saveLayer()."),
            ]);
        }
    }

    public override void Paint(PaintingContext context, Offset offset)
    {
        if (_painter is not null)
        {
            PaintWithPainter(context, offset, _painter);
            SetRasterCacheHints(context);
        }

        base.Paint(context, offset);
        if (_foregroundPainter is not null)
        {
            PaintWithPainter(context, offset, _foregroundPainter);
            SetRasterCacheHints(context);
        }
    }

    private void SetRasterCacheHints(PaintingContext context)
    {
        if (IsComplex)
        {
            context.SetIsComplexHint();
        }

        if (WillChange)
        {
            context.SetWillChangeHint();
        }
    }

    protected override void DescribeSemanticsConfiguration(SemanticsConfiguration config)
    {
        base.DescribeSemanticsConfiguration(config);
        _backgroundSemanticsBuilder = Painter?.SemanticsBuilder;
        _foregroundSemanticsBuilder = ForegroundPainter?.SemanticsBuilder;
        config.IsSemanticBoundary = _backgroundSemanticsBuilder is not null || _foregroundSemanticsBuilder is not null;
    }

    protected override void AssembleSemanticsNode(
        SemanticsNode node,
        SemanticsConfiguration config,
        IReadOnlyList<SemanticsNode> children)
    {
        if (Constants.KDebugMode && Child is null && children.Count > 0)
        {
            throw new FlutterError(
            [
                new ErrorSummary(
                    $"{GetType().Name} does not have a child widget but received a non-empty list of child "
                    + $"SemanticsNode:\n{string.Join('\n', children)}"),
            ]);
        }

        _backgroundSemanticsNodes = UpdateSemanticsChildren(
            _backgroundSemanticsNodes ?? [],
            _backgroundSemanticsBuilder?.Invoke(Size) ?? []);
        _foregroundSemanticsNodes = UpdateSemanticsChildren(
            _foregroundSemanticsNodes ?? [],
            _foregroundSemanticsBuilder?.Invoke(Size) ?? []);
        base.AssembleSemanticsNode(
            node,
            config,
            [.. _backgroundSemanticsNodes, .. children, .. _foregroundSemanticsNodes]);
    }

    private protected override void ClearOwnSemantics()
    {
        base.ClearOwnSemantics();
        _backgroundSemanticsNodes = null;
        _foregroundSemanticsNodes = null;
    }

    /// <summary>
    /// Updates the nodes of <paramref name="oldSemantics"/> using data in <paramref name="newChildSemantics"/>, and
    /// returns a new list containing child nodes sorted according to the order specified by the latter.
    /// </summary>
    /// <remarks>
    /// Nodes match by <see cref="Key"/>; unkeyed ones match by their position from either end of the list.
    /// </remarks>
    private static IReadOnlyList<SemanticsNode> UpdateSemanticsChildren(
        IReadOnlyList<SemanticsNode> oldSemantics,
        IReadOnlyList<CustomPainterSemantics> newChildSemantics)
    {
        DebugCheckUniqueKeys(newChildSemantics);

        int newChildrenTop = 0;
        int oldChildrenTop = 0;
        int newChildrenBottom = newChildSemantics.Count - 1;
        int oldChildrenBottom = oldSemantics.Count - 1;
        var newChildren = new SemanticsNode[newChildSemantics.Count];

        // Update the top of the list.
        while (oldChildrenTop <= oldChildrenBottom && newChildrenTop <= newChildrenBottom)
        {
            SemanticsNode oldChild = oldSemantics[oldChildrenTop];
            CustomPainterSemantics newSemantics = newChildSemantics[newChildrenTop];
            if (!CanUpdateSemanticsChild(oldChild, newSemantics))
            {
                break;
            }

            newChildren[newChildrenTop] = UpdateSemanticsChild(oldChild, newSemantics);
            newChildrenTop += 1;
            oldChildrenTop += 1;
        }

        // Scan the bottom of the list.
        while (oldChildrenTop <= oldChildrenBottom && newChildrenTop <= newChildrenBottom)
        {
            if (!CanUpdateSemanticsChild(oldSemantics[oldChildrenBottom], newChildSemantics[newChildrenBottom]))
            {
                break;
            }

            oldChildrenBottom -= 1;
            newChildrenBottom -= 1;
        }

        // Scan the old children in the middle of the list.
        var oldKeyedChildren = new Dictionary<Key, SemanticsNode>();
        while (oldChildrenTop <= oldChildrenBottom)
        {
            SemanticsNode oldChild = oldSemantics[oldChildrenTop];
            if (oldChild.Key is { } oldKey)
            {
                oldKeyedChildren[oldKey] = oldChild;
            }

            oldChildrenTop += 1;
        }

        // Update the middle of the list.
        while (newChildrenTop <= newChildrenBottom)
        {
            CustomPainterSemantics newSemantics = newChildSemantics[newChildrenTop];
            SemanticsNode? oldChild = null;
            if (newSemantics.Key is { } key)
            {
                oldKeyedChildren.Remove(key, out oldChild);
            }

            newChildren[newChildrenTop] = UpdateSemanticsChild(oldChild, newSemantics);
            newChildrenTop += 1;
        }

        // We've scanned the whole list.
        DebugAssertions.Assert(oldChildrenTop == oldChildrenBottom + 1);
        DebugAssertions.Assert(newChildrenTop == newChildrenBottom + 1);
        DebugAssertions.Assert(newChildSemantics.Count - newChildrenTop == oldSemantics.Count - oldChildrenTop);

        // Update the bottom of the list.
        while (newChildrenTop < newChildSemantics.Count)
        {
            newChildren[newChildrenTop] = UpdateSemanticsChild(
                oldSemantics[oldChildrenTop],
                newChildSemantics[newChildrenTop]);
            newChildrenTop += 1;
            oldChildrenTop += 1;
        }

        return newChildren;
    }

    private static void DebugCheckUniqueKeys(IReadOnlyList<CustomPainterSemantics> newChildSemantics)
    {
        if (!Constants.KDebugMode)
        {
            return;
        }

        var keys = new HashSet<Key>();
        var information = new List<DiagnosticsNode>();
        for (int i = 0; i < newChildSemantics.Count; i += 1)
        {
            if (newChildSemantics[i].Key is { } key && !keys.Add(key))
            {
                information.Add(new ErrorDescription($"- duplicate key {key} found at position {i}"));
            }
        }

        if (information.Count > 0)
        {
            information.Insert(0, new ErrorSummary("Failed to update the list of CustomPainterSemantics:"));
            throw new FlutterError(information);
        }
    }

    private static bool CanUpdateSemanticsChild(SemanticsNode oldChild, CustomPainterSemantics newSemantics) =>
        Equals(oldChild.Key, newSemantics.Key);

    private static SemanticsNode UpdateSemanticsChild(SemanticsNode? oldChild, CustomPainterSemantics newSemantics)
    {
        DebugAssertions.Assert(oldChild is null || CanUpdateSemanticsChild(oldChild, newSemantics));

        SemanticsNode newChild = oldChild ?? new SemanticsNode(key: newSemantics.Key);
        newChild.UpdateWith(
            CreateConfiguration(newSemantics.Properties),
            // As of now CustomPainter does not support multiple tree levels.
            childrenInInversePaintOrder: []);
        newChild.Rect = newSemantics.Rect;
        newChild.Transform = newSemantics.Transform;
        newChild.ReplaceTags(newSemantics.Tags);
        return newChild;
    }

    private static SemanticsConfiguration CreateConfiguration(SemanticsProperties properties)
    {
        var config = new SemanticsConfiguration();
        if (properties.Role is not null)
        {
            config.Role = properties.Role.Value;
        }

        if (properties.SortKey is not null)
        {
            config.SortKey = properties.SortKey;
        }

        if (properties.Checked is not null)
        {
            config.IsChecked = properties.Checked;
        }

        if (properties.Mixed is not null)
        {
            config.IsCheckStateMixed = properties.Mixed;
        }

        if (properties.Selected is not null)
        {
            config.IsSelected = properties.Selected.Value;
        }

        if (properties.Button is not null)
        {
            config.IsButton = properties.Button.Value;
        }

        if (properties.Expanded is not null)
        {
            config.IsExpanded = properties.Expanded;
        }

        if (properties.Link is not null)
        {
            config.IsLink = properties.Link.Value;
        }

        if (properties.LinkUrl is not null)
        {
            config.LinkUrl = properties.LinkUrl;
        }

        if (properties.TextField is not null)
        {
            config.IsTextField = properties.TextField.Value;
        }

        if (properties.Slider is not null)
        {
            config.IsSlider = properties.Slider.Value;
        }

        if (properties.KeyboardKey is not null)
        {
            config.IsKeyboardKey = properties.KeyboardKey.Value;
        }

        if (properties.ReadOnly is not null)
        {
            config.IsReadOnly = properties.ReadOnly.Value;
        }

        if (properties.Focusable is not null)
        {
            config.IsFocusable = properties.Focusable.Value;
        }

        if (properties.Focused is not null)
        {
            config.IsFocused = properties.Focused;
        }

        if (properties.AccessibilityFocusBlockType is not null)
        {
            config.AccessibilityFocusBlockType = properties.AccessibilityFocusBlockType.Value;
        }

        if (properties.Enabled is not null)
        {
            config.IsEnabled = properties.Enabled;
        }

        if (properties.InMutuallyExclusiveGroup is not null)
        {
            config.IsInMutuallyExclusiveGroup = properties.InMutuallyExclusiveGroup.Value;
        }

        if (properties.Obscured is not null)
        {
            config.IsObscured = properties.Obscured.Value;
        }

        if (properties.Multiline is not null)
        {
            config.IsMultiline = properties.Multiline.Value;
        }

        if (properties.Hidden is not null)
        {
            config.IsHidden = properties.Hidden.Value;
        }

        if (properties.Header is not null)
        {
            config.IsHeader = properties.Header.Value;
        }

        if (properties.HeadingLevel is not null)
        {
            config.HeadingLevel = properties.HeadingLevel.Value;
        }

        if (properties.ScopesRoute is not null)
        {
            config.ScopesRoute = properties.ScopesRoute.Value;
        }

        if (properties.NamesRoute is not null)
        {
            config.NamesRoute = properties.NamesRoute.Value;
        }

        if (properties.LiveRegion is not null)
        {
            config.LiveRegion = properties.LiveRegion.Value;
        }

        if (properties.IsRequired is not null)
        {
            config.IsRequired = properties.IsRequired;
        }

        if (properties.MaxValueLength is not null)
        {
            config.MaxValueLength = properties.MaxValueLength;
        }

        if (properties.CurrentValueLength is not null)
        {
            config.CurrentValueLength = properties.CurrentValueLength;
        }

        if (properties.Toggled is not null)
        {
            config.IsToggled = properties.Toggled;
        }

        if (properties.Image is not null)
        {
            config.IsImage = properties.Image.Value;
        }

        if (properties.Label is not null)
        {
            config.Label = properties.Label;
        }

        if (properties.Value is not null)
        {
            config.Value = properties.Value;
        }

        if (properties.IncreasedValue is not null)
        {
            config.IncreasedValue = properties.IncreasedValue;
        }

        if (properties.DecreasedValue is not null)
        {
            config.DecreasedValue = properties.DecreasedValue;
        }

        if (properties.Hint is not null)
        {
            config.Hint = properties.Hint;
        }

        if (properties.Identifier is not null)
        {
            config.Identifier = properties.Identifier;
        }

        if (properties.TraversalParentIdentifier is not null)
        {
            config.TraversalParentIdentifier = properties.TraversalParentIdentifier;
        }

        if (properties.TraversalChildIdentifier is not null)
        {
            config.TraversalChildIdentifier = properties.TraversalChildIdentifier;
        }

        if (properties.Tooltip is not null)
        {
            config.Tooltip = properties.Tooltip;
        }

        if (properties.HintOverrides is not null)
        {
            config.HintOverrides = properties.HintOverrides;
        }

        if (properties.TagForChildren is not null)
        {
            config.AddTagForChildren(properties.TagForChildren);
        }

        if (properties.ControlsNodes is not null)
        {
            config.ControlsNodes = properties.ControlsNodes;
        }

        if (properties.Hint is not null)
        {
            config.Hint = properties.Hint;
        }

        if (properties.TextDirection is not null)
        {
            config.TextDirection = properties.TextDirection;
        }

        if (config.ValidationResult != properties.ValidationResult)
        {
            config.ValidationResult = properties.ValidationResult;
        }

        if (properties.HitTestBehavior is not null)
        {
            config.HitTestBehavior = properties.HitTestBehavior.Value;
        }

        if (properties.InputType is not null)
        {
            config.InputType = properties.InputType.Value;
        }

        if (properties.MinValue is not null)
        {
            config.MinValue = properties.MinValue;
        }

        if (properties.MaxValue is not null)
        {
            config.MaxValue = properties.MaxValue;
        }

        if (properties.OnTap is not null)
        {
            config.OnTap = properties.OnTap;
        }

        if (properties.OnLongPress is not null)
        {
            config.OnLongPress = properties.OnLongPress;
        }

        if (properties.OnScrollLeft is not null)
        {
            config.OnScrollLeft = properties.OnScrollLeft;
        }

        if (properties.OnScrollRight is not null)
        {
            config.OnScrollRight = properties.OnScrollRight;
        }

        if (properties.OnScrollUp is not null)
        {
            config.OnScrollUp = properties.OnScrollUp;
        }

        if (properties.OnScrollDown is not null)
        {
            config.OnScrollDown = properties.OnScrollDown;
        }

        if (properties.OnIncrease is not null)
        {
            config.OnIncrease = properties.OnIncrease;
        }

        if (properties.OnDecrease is not null)
        {
            config.OnDecrease = properties.OnDecrease;
        }

        if (properties.OnCopy is not null)
        {
            config.OnCopy = properties.OnCopy;
        }

        if (properties.OnCut is not null)
        {
            config.OnCut = properties.OnCut;
        }

        if (properties.OnPaste is not null)
        {
            config.OnPaste = properties.OnPaste;
        }

        if (properties.OnMoveCursorForwardByCharacter is not null)
        {
            config.OnMoveCursorForwardByCharacter = properties.OnMoveCursorForwardByCharacter;
        }

        if (properties.OnMoveCursorBackwardByCharacter is not null)
        {
            config.OnMoveCursorBackwardByCharacter = properties.OnMoveCursorBackwardByCharacter;
        }

        if (properties.OnMoveCursorForwardByWord is not null)
        {
            config.OnMoveCursorForwardByWord = properties.OnMoveCursorForwardByWord;
        }

        if (properties.OnMoveCursorBackwardByWord is not null)
        {
            config.OnMoveCursorBackwardByWord = properties.OnMoveCursorBackwardByWord;
        }

        if (properties.OnSetSelection is not null)
        {
            config.OnSetSelection = properties.OnSetSelection;
        }

        if (properties.OnSetText is not null)
        {
            config.OnSetText = properties.OnSetText;
        }

        if (properties.OnDidGainAccessibilityFocus is not null)
        {
            config.OnDidGainAccessibilityFocus = properties.OnDidGainAccessibilityFocus;
        }

        if (properties.OnDidLoseAccessibilityFocus is not null)
        {
            config.OnDidLoseAccessibilityFocus = properties.OnDidLoseAccessibilityFocus;
        }

        if (properties.OnFocus is not null)
        {
            config.OnFocus = properties.OnFocus;
        }

        if (properties.OnDismiss is not null)
        {
            config.OnDismiss = properties.OnDismiss;
        }

        if (properties.OnExpand is not null)
        {
            config.OnExpand = properties.OnExpand;
        }

        if (properties.OnCollapse is not null)
        {
            config.OnCollapse = properties.OnCollapse;
        }

        return config;
    }

    /// <inheritdoc />
    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new MessageProperty("painter", Painter?.ToString() ?? "null"));
        properties.Add(new MessageProperty(
            "foregroundPainter",
            ForegroundPainter?.ToString() ?? "null",
            level: ForegroundPainter is not null ? DiagnosticLevel.Info : DiagnosticLevel.Fine));
        properties.Add(new DiagnosticsProperty<Size>("preferredSize", PreferredSize, defaultValue: default(Size)));
        properties.Add(new DiagnosticsProperty<bool>("isComplex", IsComplex, defaultValue: false));
        properties.Add(new DiagnosticsProperty<bool>("willChange", WillChange, defaultValue: false));
    }
}
