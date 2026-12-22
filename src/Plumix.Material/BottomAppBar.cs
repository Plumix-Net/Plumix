using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Path = Plumix.UI.Path;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/bottom_app_bar.dart

public sealed class BottomAppBar : StatefulWidget
{
    public BottomAppBar(
        Widget? child = null,
        Color? color = null,
        double? elevation = null,
        NotchedShape? shape = null,
        Clip clipBehavior = Clip.None,
        double notchMargin = 4.0,
        EdgeInsetsGeometry? padding = null,
        Color? surfaceTintColor = null,
        Color? shadowColor = null,
        double? height = null,
        Key? key = null) : base(key)
    {
        if (elevation < 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(elevation));
        }

        Child = child;
        Color = color;
        Elevation = elevation;
        Shape = shape;
        ClipBehavior = clipBehavior;
        NotchMargin = notchMargin;
        Padding = padding;
        SurfaceTintColor = surfaceTintColor;
        ShadowColor = shadowColor;
        Height = height;
    }

    public Widget? Child { get; }
    public Color? Color { get; }
    public double? Elevation { get; }
    public NotchedShape? Shape { get; }
    public Clip ClipBehavior { get; }
    public double NotchMargin { get; }
    public EdgeInsetsGeometry? Padding { get; }
    public Color? SurfaceTintColor { get; }
    public Color? ShadowColor { get; }
    public double? Height { get; }

    public override State CreateState() => new BottomAppBarState();
}

internal sealed class BottomAppBarState : State<BottomAppBar>
{
    private readonly GlobalKey _materialKey = new LabeledGlobalKey<State>(null);
    private IValueListenable<ScaffoldGeometry> _geometryListenable = null!;

    public override void DidChangeDependencies()
    {
        base.DidChangeDependencies();
        _geometryListenable = Scaffold.GeometryOf(Context);
    }

    public override Widget Build(BuildContext context)
    {
        ThemeData theme = Theme.Of(context);
        bool isMaterial3 = theme.UseMaterial3;
        BottomAppBarThemeData babTheme = BottomAppBarTheme.Of(context);
        BottomAppBarThemeData defaults = isMaterial3 ? DefaultsM3(theme) : DefaultsM2(theme);

        bool hasFab = Scaffold.Of(context).HasFloatingActionButton;
        NotchedShape? notchedShape = Widget.Shape ?? babTheme.Shape ?? defaults.Shape;
        CustomClipper<Path> clipper = notchedShape is not null && hasFab
            ? new BottomAppBarClipper(
                geometry: _geometryListenable,
                shape: notchedShape,
                materialKey: _materialKey,
                notchMargin: Widget.NotchMargin)
            : new ShapeBorderClipper(shape: new RoundedRectangleBorder());
        double elevation = Widget.Elevation ?? babTheme.Elevation ?? defaults.Elevation!.Value;
        double? height = Widget.Height ?? babTheme.Height ?? defaults.Height;
        Color color = Widget.Color ?? babTheme.Color ?? defaults.Color!;
        Color surfaceTintColor =
            Widget.SurfaceTintColor ?? babTheme.SurfaceTintColor ?? defaults.SurfaceTintColor!;
        Color effectiveColor = isMaterial3
            ? ElevationOverlay.ApplySurfaceTint(color, surfaceTintColor, elevation)
            : ElevationOverlay.ApplyOverlay(theme, color, elevation);
        Color shadowColor = Widget.ShadowColor ?? babTheme.ShadowColor ?? defaults.ShadowColor!;

        Widget child = new SizedBox(
            height: height,
            child: new Padding(
                insets: Widget.Padding
                         ?? babTheme.Padding
                         ?? (isMaterial3
                             ? EdgeInsets.Symmetric(vertical: 12.0, horizontal: 16.0)
                             : EdgeInsets.Zero),
                child: Widget.Child));

        var material = new Material(
            key: _materialKey,
            type: MaterialType.Transparency,
            child: new SafeArea(child: child));

        return new PhysicalShape(
            clipper: clipper,
            elevation: elevation,
            shadowColor: shadowColor,
            color: effectiveColor,
            clipBehavior: Widget.ClipBehavior,
            child: material);
    }

    private static BottomAppBarThemeData DefaultsM2(ThemeData theme) => new(
        Elevation: 8.0,
        Color: theme.Brightness == Brightness.Dark ? Colors.Grey[800]! : Colors.White,
        SurfaceTintColor: theme.ColorScheme.SurfaceTint,
        ShadowColor: new Color(0xFF000000));

    private static BottomAppBarThemeData DefaultsM3(ThemeData theme) => new(
        Elevation: 3.0,
        Height: 80.0,
        Shape: new AutomaticNotchedShape(new RoundedRectangleBorder()),
        Color: theme.ColorScheme.SurfaceContainer,
        SurfaceTintColor: Colors.Transparent,
        ShadowColor: Colors.Transparent);
}

internal sealed class BottomAppBarClipper : CustomClipper<Path>
{
    private readonly IValueListenable<ScaffoldGeometry> _geometry;
    private readonly NotchedShape _shape;
    private readonly GlobalKey _materialKey;
    private readonly double _notchMargin;

    public BottomAppBarClipper(
        IValueListenable<ScaffoldGeometry> geometry,
        NotchedShape shape,
        GlobalKey materialKey,
        double notchMargin) : base(reclip: geometry)
    {
        _geometry = geometry;
        _shape = shape;
        _materialKey = materialKey;
        _notchMargin = notchMargin;
    }

    // Returns the top of the BottomAppBar in global coordinates.
    //
    // If the Scaffold's bottomNavigationBar was specified, then we can use its
    // geometry value, otherwise we compute the location based on the AppBar's
    // Material widget.
    private double BottomNavigationBarTop
    {
        get
        {
            if (_geometry.Value.BottomNavigationBarTop is { } bottomNavigationBarTop)
            {
                return bottomNavigationBarTop;
            }

            var box = _materialKey.CurrentContext?.FindRenderObject() as RenderBox;
            return box?.LocalToGlobal(Offset.Zero).Dy ?? 0.0;
        }
    }

    public override Path GetClip(Size size)
    {
        // button is the floating action button's bounding rectangle in the
        // coordinate system whose origin is at the appBar's top left corner,
        // or null if there is no floating action button.
        Rect? button = _geometry.Value.FloatingActionButtonArea?.Translate(0.0, BottomNavigationBarTop * -1.0);
        return _shape.GetOuterPath(Offset.Zero & size, button?.Inflate(_notchMargin));
    }

    public override bool ShouldReclip(CustomClipper<Path> oldClipper)
    {
        var old = (BottomAppBarClipper)oldClipper;
        return !ReferenceEquals(old._geometry, _geometry)
            || !Equals(old._shape, _shape)
            || !old._notchMargin.Equals(_notchMargin);
    }
}
