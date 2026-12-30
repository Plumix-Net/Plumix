using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/text_selection_toolbar_text_button.dart

/// <summary>A button styled like a Material native Android text selection menu button.</summary>
public class TextSelectionToolbarTextButton : StatelessWidget
{
    // These values were eyeballed to match the native text selection menu on a Pixel 2 running Android 10.
    private const double MiddlePadding = 9.5;
    private const double EndPadding = 14.5;

    // These colors were taken from a screenshot of a Pixel 6 emulator running Android API level 34.
    private static readonly Color DefaultForegroundColorLight = new(0xFF000000);
    private static readonly Color DefaultForegroundColorDark = new(0xFFFFFFFF);

    // The background color is hardcoded to transparent by default so the buttons are the color of the container behind
    // them. For example TextSelectionToolbar hardcodes the color value, and TextSelectionToolbarTextButtons that are
    // its children become that color.
    private static readonly Color DefaultBackgroundColorTransparent = new(0x00000000);

    public TextSelectionToolbarTextButton(
        Widget child,
        EdgeInsetsGeometry padding,
        Action? onPressed = null,
        AlignmentGeometry? alignment = null,
        Key? key = null) : base(key)
    {
        Child = child ?? throw new ArgumentNullException(nameof(child));
        Padding = padding;
        OnPressed = onPressed;
        Alignment = alignment;
    }

    // Describes the position of a text button in its toolbar.
    private enum TextSelectionToolbarItemPosition
    {
        // The first item among multiple in the menu.
        First,

        // One of several items, not the first or last.
        Middle,

        // The last item among multiple in the menu.
        Last,

        // The only item in the menu.
        Only,
    }

    /// <summary>The child of this button, usually a <see cref="Text"/>.</summary>
    public Widget Child { get; }

    /// <summary>Called when the button is tapped; when null, the button is disabled.</summary>
    public Action? OnPressed { get; }

    /// <summary>
    /// The padding between the button's edge and its child. In a standard Material <see cref="TextSelectionToolbar"/>,
    /// the padding depends on the button's position: see <see cref="GetPadding"/>.
    /// </summary>
    public EdgeInsetsGeometry Padding { get; }

    /// <summary>The alignment of the button's child; by default, it is centered.</summary>
    public AlignmentGeometry? Alignment { get; }

    /// <summary>
    /// Returns the standard padding for a button at <paramref name="index"/> out of a <paramref name="total"/> number
    /// of buttons.
    /// </summary>
    public static EdgeInsetsGeometry GetPadding(int index, int total)
    {
        DebugAssertions.Assert(total > 0 && index >= 0 && index < total);
        TextSelectionToolbarItemPosition position = GetPosition(index, total);
        return EdgeInsetsGeometry.Directional(
            start: GetStartPadding(position),
            end: GetEndPadding(position));
    }

    private static double GetStartPadding(TextSelectionToolbarItemPosition position) =>
        position is TextSelectionToolbarItemPosition.First or TextSelectionToolbarItemPosition.Only
            ? EndPadding
            : MiddlePadding;

    private static double GetEndPadding(TextSelectionToolbarItemPosition position) =>
        position is TextSelectionToolbarItemPosition.Last or TextSelectionToolbarItemPosition.Only
            ? EndPadding
            : MiddlePadding;

    private static TextSelectionToolbarItemPosition GetPosition(int index, int total)
    {
        if (index == 0)
        {
            return total == 1 ? TextSelectionToolbarItemPosition.Only : TextSelectionToolbarItemPosition.First;
        }

        return index == total - 1 ? TextSelectionToolbarItemPosition.Last : TextSelectionToolbarItemPosition.Middle;
    }

    /// <summary>
    /// Returns a copy of the current button with specific properties replaced.
    /// </summary>
    public TextSelectionToolbarTextButton CopyWith(
        Widget? child = null,
        Action? onPressed = null,
        EdgeInsetsGeometry? padding = null,
        AlignmentGeometry? alignment = null)
    {
        return new TextSelectionToolbarTextButton(
            onPressed: onPressed ?? OnPressed,
            padding: padding ?? Padding,
            alignment: alignment ?? Alignment,
            child: child ?? Child);
    }

    private static Color GetForegroundColor(ColorScheme colorScheme)
    {
        bool isDark = colorScheme.Brightness == Brightness.Dark;
        // The same instance, as in Dart: only the default color scheme's own onSurface is replaced.
        bool isDefaultOnSurface = ReferenceEquals(
            (isDark ? ThemeData.Dark : ThemeData.Light).ColorScheme.OnSurface,
            colorScheme.OnSurface);
        if (!isDefaultOnSurface)
        {
            return colorScheme.OnSurface;
        }

        return isDark ? DefaultForegroundColorDark : DefaultForegroundColorLight;
    }

    public override Widget Build(BuildContext context)
    {
        ColorScheme colorScheme = Theme.Of(context).ColorScheme;
        return new TextButtonTheme(
            // TextSelectionToolbarTextButton is not part of the Material 3 Expressive update, so preserve its
            // Material 3 style.
            data: new TextButtonThemeData(TextButtonTheme.Of(context).Style, StyleVariant.Material3),
            child: new TextButton(
                style: TextButton.StyleFrom(
                    backgroundColor: DefaultBackgroundColorTransparent,
                    foregroundColor: GetForegroundColor(colorScheme),
                    shape: new RoundedRectangleBorder(),
                    minimumSize: new Size(
                        WidgetConstants.MinInteractiveDimension,
                        WidgetConstants.MinInteractiveDimension),
                    padding: Padding,
                    alignment: Alignment,
                    // This value was eyeballed from a screenshot of a Pixel 6 emulator running Android API level 34.
                    textStyle: new TextStyle(FontWeight: FontWeight.W400)),
                onPressed: OnPressed,
                child: Child));
    }
}
