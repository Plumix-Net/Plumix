using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;

namespace Plumix.Widgets;

// Dart parity source:
// flutter/packages/flutter/lib/src/widgets/image_icon.dart

public class ImageIcon : StatelessWidget
{
    private const double DefaultIconSize = 24.0;

    public ImageIcon(
        ImageProvider? image,
        double? size = null,
        Color? color = null,
        string? semanticLabel = null,
        bool useOriginalColors = false,
        Key? key = null) : base(key)
    {
        DebugAssertions.Assert(
            !useOriginalColors || color is null,
            "Cannot provide a color while useOriginalColors is true. To use a specific color, "
            + "set useOriginalColors to false or omit it.");
        Image = image;
        Size = size;
        Color = color;
        SemanticLabel = semanticLabel;
        UseOriginalColors = useOriginalColors;
    }

    public ImageProvider? Image { get; }

    public double? Size { get; }

    public Color? Color { get; }

    public string? SemanticLabel { get; }

    /// Whether the image is rendered with its original colors instead of being tinted by
    /// [Color] or the ambient [IconTheme]. If this is true, [Color] must be null.
    public bool UseOriginalColors { get; }

    public override Widget Build(BuildContext context)
    {
        IconThemeData iconTheme = IconTheme.Of(context);
        double iconSize = Size ?? iconTheme.Size ?? DefaultIconSize;

        if (Image is null)
        {
            return new Semantics(
                label: SemanticLabel,
                child: new SizedBox(width: iconSize, height: iconSize));
        }

        double iconOpacity = iconTheme.Opacity ?? 1.0;
        Color iconColor = Color ?? iconTheme.Color ?? new Color(0xFF000000);
        if (iconOpacity != 1.0)
        {
            iconColor = iconColor.WithOpacity(iconColor.Opacity * iconOpacity);
        }

        return new Semantics(
            label: SemanticLabel,
            child: new Plumix.Widgets.Image(
                image: Image,
                width: iconSize,
                height: iconSize,
                color: UseOriginalColors ? null : iconColor,
                fit: BoxFit.ScaleDown,
                excludeFromSemantics: true));
    }

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new DiagnosticsProperty<ImageProvider?>("image", Image, ifNull: "<empty>", showName: false));
        properties.Add(new DoubleProperty("size", Size, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty("color", Color, defaultValue: DiagnosticsDefaults.NullValue));
    }
}
