using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity sources: the "BEGIN GENERATED TOKEN PROPERTIES" sections of
// material_ui/lib/src/chip.dart
// material_ui/lib/src/action_chip.dart
// material_ui/lib/src/choice_chip.dart
// material_ui/lib/src/filter_chip.dart
// material_ui/lib/src/input_chip.dart

/// <summary>Dart's <c>_ChipDefaultsM3</c>.</summary>
internal static class ChipDefaultsM3
{
    internal static readonly OutlinedBorder Shape =
        new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(8.0)));

    public static ChipThemeData Of(BuildContext context, bool isEnabled)
    {
        ColorScheme colors = Theme.Of(context).ColorScheme;
        TextStyle labelStyle = Theme.Of(context).TextTheme.LabelLarge!.CopyWith(
            color: isEnabled ? colors.OnSurfaceVariant : colors.OnSurface);
        return new ChipThemeData(
            Elevation: 0.0,
            Shape: Shape,
            ShowCheckmark: true,
            LabelStyle: labelStyle,
            ShadowColor: Colors.Transparent,
            SurfaceTintColor: Colors.Transparent,
            DeleteIconColor: isEnabled ? colors.OnSurfaceVariant : colors.OnSurface,
            Side: isEnabled
                ? new BorderSide(color: colors.OutlineVariant)
                : new BorderSide(color: colors.OnSurface.WithOpacity(0.12)),
            IconTheme: IconTheme(context, isEnabled),
            Padding: EdgeInsets.All(8.0),
            LabelPadding: LabelPadding(context, labelStyle));
    }

    /// <summary>Dart's <c>_ChipDefaultsM3.iconTheme</c>, which the delete icon also reads on its own.</summary>
    public static IconThemeData IconTheme(BuildContext context, bool isEnabled)
    {
        ColorScheme colors = Theme.Of(context).ColorScheme;
        return new IconThemeData(Color: isEnabled ? colors.Primary : colors.OnSurface, Size: 18.0);
    }

    // The chip at text scale 1 starts with 8px on each side and as text scaling
    // gets closer to 2 the label padding is linearly interpolated from 8px to 4px.
    // Once the widget has a text scaling of 2 or higher than the label padding
    // remains 4px. Dart repeats this getter in every generated class.
    internal static EdgeInsetsGeometry LabelPadding(BuildContext context, TextStyle labelStyle)
    {
        double fontSize = labelStyle.FontSize ?? 14.0;
        double fontSizeRatio = MediaQuery.TextScalerOf(context).Scale(fontSize) / 14.0;
        return EdgeInsets.Lerp(
            EdgeInsets.Symmetric(horizontal: 8.0),
            EdgeInsets.Symmetric(horizontal: 4.0),
            BoxConstraints.ClampDouble(fontSizeRatio - 1.0, 0.0, 1.0))!.Value;
    }
}

/// <summary>Dart's <c>_ActionChipDefaultsM3</c>.</summary>
internal static class ActionChipDefaultsM3
{
    public static ChipThemeData Of(BuildContext context, bool isEnabled, ChipVariant chipVariant)
    {
        ColorScheme colors = Theme.Of(context).ColorScheme;
        bool isFlat = chipVariant == ChipVariant.Flat;
        TextStyle labelStyle = Theme.Of(context).TextTheme.LabelLarge!.CopyWith(color: colors.OnSurface);
        return new ChipThemeData(
            Shape: ChipDefaultsM3.Shape,
            ShowCheckmark: true,
            Elevation: !isFlat && isEnabled ? 1.0 : 0.0,
            PressElevation: 1.0,
            LabelStyle: labelStyle,
            Color: WidgetStateProperty<Color?>.ResolveWith(states =>
            {
                if (states.Contains(WidgetState.Disabled))
                {
                    return isFlat ? null : colors.OnSurface.WithOpacity(0.12);
                }

                return isFlat ? null : colors.SurfaceContainerLow;
            }),
            ShadowColor: isFlat ? Colors.Transparent : colors.Shadow,
            SurfaceTintColor: Colors.Transparent,
            Side: isFlat
                ? isEnabled
                    ? new BorderSide(color: colors.OutlineVariant)
                    : new BorderSide(color: colors.OnSurface.WithOpacity(0.12))
                : new BorderSide(color: Colors.Transparent),
            IconTheme: new IconThemeData(Color: isEnabled ? colors.Primary : colors.OnSurface, Size: 18.0),
            Padding: EdgeInsets.All(8.0),
            LabelPadding: ChipDefaultsM3.LabelPadding(context, labelStyle));
    }
}

/// <summary>Dart's <c>_ChoiceChipDefaultsM3</c>.</summary>
internal static class ChoiceChipDefaultsM3
{
    public static ChipThemeData Of(BuildContext context, bool isEnabled, bool isSelected, ChipVariant chipVariant)
    {
        ColorScheme colors = Theme.Of(context).ColorScheme;
        bool isFlat = chipVariant == ChipVariant.Flat;
        Color SelectColor(Color selected, Color unselected) =>
            isEnabled ? isSelected ? selected : unselected : colors.OnSurface;

        TextStyle labelStyle = Theme.Of(context).TextTheme.LabelLarge!.CopyWith(
            color: SelectColor(colors.OnSecondaryContainer, colors.OnSurfaceVariant));
        return new ChipThemeData(
            Shape: ChipDefaultsM3.Shape,
            ShowCheckmark: true,
            Elevation: !isFlat && isEnabled ? 1.0 : 0.0,
            PressElevation: 1.0,
            LabelStyle: labelStyle,
            Color: WidgetStateProperty<Color?>.ResolveWith(states =>
            {
                if (states.Contains(WidgetState.Selected) && states.Contains(WidgetState.Disabled))
                {
                    return colors.OnSurface.WithOpacity(0.12);
                }

                if (states.Contains(WidgetState.Disabled))
                {
                    return isFlat ? null : colors.OnSurface.WithOpacity(0.12);
                }

                if (states.Contains(WidgetState.Selected))
                {
                    return colors.SecondaryContainer;
                }

                return isFlat ? null : colors.SurfaceContainerLow;
            }),
            ShadowColor: isFlat ? Colors.Transparent : colors.Shadow,
            SurfaceTintColor: Colors.Transparent,
            CheckmarkColor: SelectColor(colors.OnSecondaryContainer, colors.Primary),
            DeleteIconColor: SelectColor(colors.OnSecondaryContainer, colors.OnSurfaceVariant),
            Side: isFlat && !isSelected
                ? isEnabled
                    ? new BorderSide(color: colors.OutlineVariant)
                    : new BorderSide(color: colors.OnSurface.WithOpacity(0.12))
                : new BorderSide(color: Colors.Transparent),
            IconTheme: new IconThemeData(Color: SelectColor(colors.OnSecondaryContainer, colors.Primary), Size: 18.0),
            Padding: EdgeInsets.All(8.0),
            LabelPadding: ChipDefaultsM3.LabelPadding(context, labelStyle));
    }
}

/// <summary>Dart's <c>_FilterChipDefaultsM3</c>.</summary>
internal static class FilterChipDefaultsM3
{
    public static ChipThemeData Of(BuildContext context, bool isEnabled, bool isSelected, ChipVariant chipVariant)
    {
        ColorScheme colors = Theme.Of(context).ColorScheme;
        bool isFlat = chipVariant == ChipVariant.Flat;
        Color SelectColor(Color selected, Color unselected) =>
            isEnabled ? isSelected ? selected : unselected : colors.OnSurface;

        TextStyle labelStyle = Theme.Of(context).TextTheme.LabelLarge!.CopyWith(
            color: SelectColor(colors.OnSecondaryContainer, colors.OnSurfaceVariant));
        return new ChipThemeData(
            Shape: ChipDefaultsM3.Shape,
            ShowCheckmark: true,
            Elevation: !isFlat && isEnabled ? 1.0 : 0.0,
            PressElevation: 1.0,
            LabelStyle: labelStyle,
            Color: WidgetStateProperty<Color?>.ResolveWith(states =>
            {
                if (states.Contains(WidgetState.Selected) && states.Contains(WidgetState.Disabled))
                {
                    return colors.OnSurface.WithOpacity(0.12);
                }

                if (states.Contains(WidgetState.Disabled))
                {
                    return isFlat ? null : colors.OnSurface.WithOpacity(0.12);
                }

                if (states.Contains(WidgetState.Selected))
                {
                    return colors.SecondaryContainer;
                }

                return isFlat ? null : colors.SurfaceContainerLow;
            }),
            ShadowColor: isFlat ? Colors.Transparent : colors.Shadow,
            SurfaceTintColor: Colors.Transparent,
            CheckmarkColor: SelectColor(colors.OnSecondaryContainer, colors.Primary),
            DeleteIconColor: SelectColor(colors.OnSecondaryContainer, colors.OnSurfaceVariant),
            Side: isFlat && !isSelected
                ? isEnabled
                    ? new BorderSide(color: colors.OutlineVariant)
                    : new BorderSide(color: colors.OnSurface.WithOpacity(0.12))
                : new BorderSide(color: Colors.Transparent),
            IconTheme: new IconThemeData(Color: SelectColor(colors.OnSecondaryContainer, colors.Primary), Size: 18.0),
            Padding: EdgeInsets.All(8.0),
            LabelPadding: ChipDefaultsM3.LabelPadding(context, labelStyle));
    }
}

/// <summary>Dart's <c>_InputChipDefaultsM3</c>.</summary>
internal static class InputChipDefaultsM3
{
    public static ChipThemeData Of(BuildContext context, bool isEnabled, bool isSelected)
    {
        ColorScheme colors = Theme.Of(context).ColorScheme;
        Color SelectColor(Color selected, Color unselected) =>
            isEnabled ? isSelected ? selected : unselected : colors.OnSurface;

        TextStyle labelStyle = Theme.Of(context).TextTheme.LabelLarge!.CopyWith(
            color: SelectColor(colors.OnSecondaryContainer, colors.OnSurfaceVariant));
        return new ChipThemeData(
            Shape: ChipDefaultsM3.Shape,
            ShowCheckmark: true,
            Elevation: 0.0,
            LabelStyle: labelStyle,
            Color: WidgetStateProperty<Color?>.ResolveWith(states =>
            {
                if (states.Contains(WidgetState.Selected) && states.Contains(WidgetState.Disabled))
                {
                    return colors.OnSurface.WithOpacity(0.12);
                }

                if (states.Contains(WidgetState.Disabled))
                {
                    return null;
                }

                if (states.Contains(WidgetState.Selected))
                {
                    return colors.SecondaryContainer;
                }

                return null;
            }),
            ShadowColor: Colors.Transparent,
            SurfaceTintColor: Colors.Transparent,
            CheckmarkColor: SelectColor(colors.Primary, colors.OnSurfaceVariant),
            DeleteIconColor: SelectColor(colors.OnSecondaryContainer, colors.OnSurfaceVariant),
            Side: !isSelected
                ? isEnabled
                    ? new BorderSide(color: colors.OutlineVariant)
                    : new BorderSide(color: colors.OnSurface.WithOpacity(0.12))
                : new BorderSide(color: Colors.Transparent),
            IconTheme: new IconThemeData(Color: SelectColor(colors.Primary, colors.OnSurfaceVariant), Size: 18.0),
            Padding: EdgeInsets.All(8.0),
            LabelPadding: ChipDefaultsM3.LabelPadding(context, labelStyle));
    }
}
