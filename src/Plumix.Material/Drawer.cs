using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/drawer.dart

public class Drawer : StatelessWidget
{
    private const double DefaultWidth = 304.0;
    private const double DefaultM2Elevation = 16.0;
    private const double DefaultM3Elevation = 1.0;
    private const double DefaultM3Radius = 16.0;

    public Drawer(
        Color? backgroundColor = null,
        double? elevation = null,
        Color? shadowColor = null,
        Color? surfaceTintColor = null,
        ShapeBorder? shape = null,
        double? width = null,
        Widget? child = null,
        string? semanticLabel = null,
        Clip? clipBehavior = null,
        Key? key = null) : base(key)
    {
        if (elevation.HasValue && (double.IsNaN(elevation.Value) || elevation.Value < 0.0))
        {
            throw new ArgumentOutOfRangeException(nameof(elevation), "Drawer elevation must be non-negative.");
        }

        BackgroundColor = backgroundColor;
        Elevation = elevation;
        ShadowColor = shadowColor;
        SurfaceTintColor = surfaceTintColor;
        Shape = shape;
        Width = width;
        Child = child;
        SemanticLabel = semanticLabel;
        ClipBehavior = clipBehavior;
    }

    public Color? BackgroundColor { get; }

    public double? Elevation { get; }

    public Color? ShadowColor { get; }

    public Color? SurfaceTintColor { get; }

    public ShapeBorder? Shape { get; }

    public double? Width { get; }

    public Widget? Child { get; }

    /// <summary>
    /// The semantic label of the drawer, used by accessibility frameworks to announce screen transitions when the
    /// drawer is opened and closed.
    /// </summary>
    /// <remarks>
    /// Defaults to <see cref="MaterialLocalizations.DrawerLabel"/>, except on native iOS and macOS, which do not
    /// announce a drawer label. On the web the label is always applied, because it is also the drawer's accessible
    /// name.
    /// </remarks>
    public string? SemanticLabel { get; }

    public Clip? ClipBehavior { get; }

    public override Widget Build(BuildContext context)
    {
        DebugAssertions.Assert(MaterialDebug.DebugCheckHasMaterialLocalizations(context));
        var theme = Theme.Of(context);
        var drawerTheme = DrawerTheme.Of(context);
        bool useMaterial3 = theme.UseMaterial3;
        bool isDrawerStart = DrawerController.MaybeOf(context)?.Alignment != DrawerAlignment.End;
        TextDirection direction = Directionality.Of(context);
        Color? effectiveBackground = BackgroundColor
                                     ?? drawerTheme.BackgroundColor
                                     ?? (useMaterial3 ? theme.ColorScheme.SurfaceContainerLow : null);
        double effectiveElevation = Elevation
                                    ?? drawerTheme.Elevation
                                    ?? (useMaterial3 ? DefaultM3Elevation : DefaultM2Elevation);
        double effectiveWidth = Width ?? drawerTheme.Width ?? DefaultWidth;
        Color? effectiveShadowColor = ShadowColor
                                      ?? drawerTheme.ShadowColor
                                      ?? (useMaterial3 ? Colors.Transparent : theme.ShadowColor);
        Color? effectiveSurfaceTintColor = SurfaceTintColor
                                           ?? drawerTheme.SurfaceTintColor
                                           ?? (useMaterial3 ? Colors.Transparent : null);
        ShapeBorder? effectiveShape = Shape
                                      ?? (isDrawerStart ? drawerTheme.Shape : drawerTheme.EndShape)
                                      ?? ResolveDefaultShape(useMaterial3, isDrawerStart, direction);
        Clip effectiveClip = effectiveShape is null
            ? Clip.None
            : ClipBehavior ?? drawerTheme.ClipBehavior ?? Clip.HardEdge;
        // On the web the label is also the drawer's accessible name, which a modal drawer exposed as a dialog needs, so
        // apply it whatever the OS.
        bool omitDefaultLabel = !PlatformDefaults.IsWeb
                                && PlatformDefaults.TargetPlatform is TargetPlatform.IOS or TargetPlatform.MacOS;
        string? label = omitDefaultLabel
            ? SemanticLabel
            : SemanticLabel ?? MaterialLocalizations.Of(context).DrawerLabel;

        return new Semantics(
            scopesRoute: true,
            namesRoute: true,
            explicitChildNodes: true,
            // A drawer shown by a DrawerController is modal, so expose it as a dialog rather than a plain named route.
            role: DrawerController.MaybeOf(context) is not null ? SemanticsRole.Dialog : null,
            label: label,
            child: new ConstrainedBox(
                constraints: BoxConstraints.Expand(width: effectiveWidth),
                child: new Material(
                    color: effectiveBackground,
                    elevation: effectiveElevation,
                    shadowColor: effectiveShadowColor,
                    surfaceTintColor: effectiveSurfaceTintColor,
                    shape: effectiveShape,
                    clipBehavior: effectiveClip,
                    child: Child)));
    }

    /// <summary>Dart's <c>_DrawerDefaultsM3.scrimColor</c>.</summary>
    internal static Color DefaultM3ScrimColor(ThemeData theme) => theme.ColorScheme.Scrim.WithOpacity(0.32);

    private static ShapeBorder? ResolveDefaultShape(
        bool useMaterial3,
        bool isDrawerStart,
        TextDirection direction)
    {
        if (!useMaterial3)
        {
            return null;
        }

        bool isDrawerOnLeft = isDrawerStart == (direction == TextDirection.Ltr);
        BorderRadius radius = isDrawerOnLeft
            ? BorderRadius.Only(topRight: DefaultM3Radius, bottomRight: DefaultM3Radius)
            : BorderRadius.Only(topLeft: DefaultM3Radius, bottomLeft: DefaultM3Radius);
        return new RoundedRectangleBorder(borderRadius: radius);
    }
}
