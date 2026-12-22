using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;

namespace Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/flutter_logo.dart

/// <summary>The Flutter logo, in widget form. This widget respects the <see cref="IconTheme"/>.</summary>
public class FlutterLogo : StatelessWidget
{
    /// <summary>
    /// Creates a widget that paints the Flutter logo. The size defaults to the value given by the current
    /// <see cref="IconTheme"/>.
    /// </summary>
    public FlutterLogo(
        double? size = null,
        Color? textColor = null,
        FlutterLogoStyle style = FlutterLogoStyle.MarkOnly,
        TimeSpan? duration = null,
        Curve? curve = null,
        Key? key = null) : base(key)
    {
        Size = size;
        TextColor = textColor ?? new Color(0xFF757575);
        Style = style;
        Duration = duration ?? TimeSpan.FromMilliseconds(750);
        Curve = curve ?? Curves.FastOutSlowIn;
    }

    /// <summary>The size of the logo in logical pixels.</summary>
    public double? Size { get; }

    /// <summary>The color used to paint the "Flutter" text on the logo, if there is any.</summary>
    public Color TextColor { get; }

    /// <summary>Whether and where to draw the "Flutter" text. By default, only the logo itself is drawn.</summary>
    public FlutterLogoStyle Style { get; }

    /// <summary>The length of time for the animation if the style or text color properties are changed.</summary>
    public TimeSpan Duration { get; }

    /// <summary>The curve for the logo animation if the style or text color change.</summary>
    public Curve Curve { get; }

    public override Widget Build(BuildContext context)
    {
        double? iconSize = Size ?? IconTheme.Of(context).Size;
        return new AnimatedContainer(
            width: iconSize,
            height: iconSize,
            duration: Duration,
            curve: Curve,
            decoration: new FlutterLogoDecoration(style: Style, textColor: TextColor));
    }
}
