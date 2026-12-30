using System.Text.RegularExpressions;
using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.SemanticsMatchers;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/input_decorator_test.dart (material_ui 1.14.0)

[Collection(SchedulerTestCollection.Name)]
public sealed class InputDecoratorUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly double ContainerHeight = 56.0;

    private static readonly double DesktopContainerHeight = ContainerHeight - 2 * 4.0;

    [Fact(DisplayName = "for filled text field when field is enabled container has correct height and shape")]
    public void ForFilledTextField_WhenFieldIsEnabled_ContainerHasCorrectHeightAndShape()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            labelText: LabelText,
            helperText: HelperText)));

        Assert.Equal(ContainerHeight, GetContainerRect(tester).Height);
        Assert.IsAssignableFrom<UnderlineInputBorder>(GetBorder(tester));
        Assert.Equal(
            BorderRadius.Only(topLeft: Radius.Circular(4.0), topRight: Radius.Circular(4.0)),
            GetBorderRadius(tester));
    }

    [Fact(DisplayName = "when field is enabled container has correct color")]
    public void WhenFieldIsEnabled_ContainerHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            labelText: LabelText,
            helperText: HelperText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        PaintAssert.Paints(
            FindBorderPainter(),
            PaintPattern.Paints
                .RRect(style: PaintingStyle.Fill, color: theme.ColorScheme.SurfaceContainerHighest));
    }

    [Fact(DisplayName = "when field is enabled active indicator has correct weight and color")]
    public void WhenFieldIsEnabled_ActiveIndicatorHasCorrectWeightAndColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            labelText: LabelText,
            helperText: HelperText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.OnSurfaceVariant, GetBorderColor(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "for filled text field when field is disabled container has correct height and shape")]
    public void ForFilledTextField_WhenFieldIsDisabled_ContainerHasCorrectHeightAndShape()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            enabled: false,
            labelText: LabelText,
            helperText: HelperText)));

        Assert.Equal(ContainerHeight, GetContainerRect(tester).Height);
        Assert.IsAssignableFrom<UnderlineInputBorder>(GetBorder(tester));
        Assert.Equal(
            BorderRadius.Only(topLeft: Radius.Circular(4.0), topRight: Radius.Circular(4.0)),
            GetBorderRadius(tester));
    }

    [Fact(DisplayName = "when field is disabled container has correct color")]
    public void WhenFieldIsDisabled_ContainerHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            enabled: false,
            labelText: LabelText,
            helperText: HelperText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        PaintAssert.Paints(
            FindBorderPainter(),
            PaintPattern.Paints
                .RRect(style: PaintingStyle.Fill, color: theme.ColorScheme.OnSurface.WithOpacity(0.04)));
    }

    [Fact(DisplayName = "when field is disabled active indicator has correct weight and color")]
    public void WhenFieldIsDisabled_ActiveIndicatorHasCorrectWeightAndColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            enabled: false,
            labelText: LabelText,
            helperText: HelperText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.OnSurface.WithOpacity(0.38), GetBorderColor(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "for filled text field when field is hovered container has correct height and shape")]
    public void ForFilledTextField_WhenFieldIsHovered_ContainerHasCorrectHeightAndShape()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(filled: true, labelText: LabelText, helperText: HelperText)));

        Assert.Equal(ContainerHeight, GetContainerRect(tester).Height);
        Assert.IsAssignableFrom<UnderlineInputBorder>(GetBorder(tester));
        Assert.Equal(
            BorderRadius.Only(topLeft: Radius.Circular(4.0), topRight: Radius.Circular(4.0)),
            GetBorderRadius(tester));
    }

    [Fact(DisplayName = "when field is hovered container has correct color")]
    public void WhenFieldIsHovered_ContainerHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(filled: true, labelText: LabelText, helperText: HelperText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(MaterialColors.Black.WithOpacity(0.04), theme.HoverColor);
        PaintAssert.Paints(
            FindBorderPainter(),
            PaintPattern.Paints
                .RRect(
                    style: PaintingStyle.Fill,
                    color: Color.AlphaBlend(theme.HoverColor, theme.ColorScheme.SurfaceContainerHighest)));
    }

    [Fact(DisplayName = "when field is hovered active indicator has correct weight and color")]
    public void WhenFieldIsHovered_ActiveIndicatorHasCorrectWeightAndColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(filled: true, labelText: LabelText, helperText: HelperText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.OnSurface, GetBorderColor(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "for filled text field when field is focused container has correct height and shape")]
    public void ForFilledTextField_WhenFieldIsFocused_ContainerHasCorrectHeightAndShape()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(filled: true, labelText: LabelText, helperText: HelperText)));

        Assert.Equal(ContainerHeight, GetContainerRect(tester).Height);
        Assert.IsAssignableFrom<UnderlineInputBorder>(GetBorder(tester));
        Assert.Equal(
            BorderRadius.Only(topLeft: Radius.Circular(4.0), topRight: Radius.Circular(4.0)),
            GetBorderRadius(tester));
    }

    [Fact(DisplayName = "when field is focused container has correct color")]
    public void WhenFieldIsFocused_ContainerHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(filled: true, labelText: LabelText, helperText: HelperText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        PaintAssert.Paints(
            FindBorderPainter(),
            PaintPattern.Paints
                .RRect(style: PaintingStyle.Fill, color: theme.ColorScheme.SurfaceContainerHighest));
    }

    [Fact(DisplayName = "container has correct color when focused and hovered")]
    public void ContainerHasCorrectColorWhenFocusedAndHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/146573.
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            isHovering: true,
            decoration: new InputDecoration(filled: true, labelText: LabelText, helperText: HelperText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Color focusColor = theme.ColorScheme.SurfaceContainerHighest;
        Color hoverColor = theme.HoverColor;
        PaintAssert.Paints(
            FindBorderPainter(),
            PaintPattern.Paints
                .RRect(style: PaintingStyle.Fill, color: Color.AlphaBlend(hoverColor, focusColor)));
    }

    [Fact(DisplayName = "when field is focused active indicator has correct weight and color")]
    public void WhenFieldIsFocused_ActiveIndicatorHasCorrectWeightAndColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(filled: true, labelText: LabelText, helperText: HelperText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.Primary, GetBorderColor(tester));
        Assert.Equal(2.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "when field is focused active indicator has correct weight and color when focused and hovered")]
    public void WhenFieldIsFocused_ActiveIndicatorHasCorrectWeightAndColorWhenFocusedAndHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/145897.
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            isHovering: true,
            decoration: new InputDecoration(filled: true, labelText: LabelText, helperText: HelperText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.Primary, GetBorderColor(tester));
        Assert.Equal(2.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "for filled text field when field is in error container has correct height and shape")]
    public void ForFilledTextField_WhenFieldIsInError_ContainerHasCorrectHeightAndShape()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            labelText: LabelText,
            errorText: ErrorText)));

        Assert.Equal(ContainerHeight, GetContainerRect(tester).Height);
        Assert.IsAssignableFrom<UnderlineInputBorder>(GetBorder(tester));
        Assert.Equal(
            BorderRadius.Only(topLeft: Radius.Circular(4.0), topRight: Radius.Circular(4.0)),
            GetBorderRadius(tester));
    }

    [Fact(DisplayName = "when field is in error container has correct color")]
    public void WhenFieldIsInError_ContainerHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            labelText: LabelText,
            errorText: ErrorText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        PaintAssert.Paints(
            FindBorderPainter(),
            PaintPattern.Paints
                .RRect(style: PaintingStyle.Fill, color: theme.ColorScheme.SurfaceContainerHighest));
    }

    [Fact(DisplayName = "when field is in error active indicator has correct weight and color")]
    public void WhenFieldIsInError_ActiveIndicatorHasCorrectWeightAndColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            labelText: LabelText,
            errorText: ErrorText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.Error, GetBorderColor(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "active indicator has correct weight and color when focused")]
    public void ActiveIndicatorHasCorrectWeightAndColorWhenFocused()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(filled: true, labelText: LabelText, errorText: ErrorText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.Error, GetBorderColor(tester));
        Assert.Equal(2.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "active indicator has correct weight and color when hovered")]
    public void ActiveIndicatorHasCorrectWeightAndColorWhenHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(filled: true, labelText: LabelText, errorText: ErrorText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.OnErrorContainer, GetBorderColor(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName =
        "when field is in error active indicator has correct weight and color when focused and hovered")]
    public void WhenFieldIsInError_ActiveIndicatorHasCorrectWeightAndColorWhenFocusedAndHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/145897.
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            isHovering: true,
            decoration: new InputDecoration(filled: true, labelText: LabelText, errorText: ErrorText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.Error, GetBorderColor(tester));
        Assert.Equal(2.0, GetBorderWeight(tester));
    }

    [Theory(DisplayName = "default container height is 48dp on desktop")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void DefaultContainerHeightIs48dpOnDesktop(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            labelText: LabelText,
            helperText: HelperText)));

        Assert.Equal(DesktopContainerHeight, GetContainerRect(tester).Height);
    }

    [Theory(DisplayName =
        "default container height is 48dp on all platforms when visual density is VisualDensity.compact")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void DefaultContainerHeightIs48dpOnAllPlatformsWhenVisualDensityIsVisualDensityCompact(
        TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        // Visual density configured at the decoration level.
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            labelText: LabelText,
            helperText: HelperText,
            visualDensity: VisualDensity.Compact)));

        Assert.Equal(48.0, GetContainerRect(tester).Height);

        // Visual density configured at the input decoration theme level.
        tester.PumpWidget(BuildInputDecorator(
            theme: new ThemeData(
                inputDecorationTheme: new InputDecorationThemeData(visualDensity: VisualDensity.Compact)),
            decoration: new InputDecoration(filled: true, labelText: LabelText, helperText: HelperText)));

        Assert.Equal(48.0, GetContainerRect(tester).Height);

        // Visual density configured at the theme level.
        tester.PumpWidget(BuildInputDecorator(
            theme: new ThemeData(visualDensity: VisualDensity.Compact),
            decoration: new InputDecoration(filled: true, labelText: LabelText, helperText: HelperText)));

        Assert.Equal(48.0, GetContainerRect(tester).Height);
    }

    [Theory(DisplayName =
        "default container height is 56dp on all platforms when visual density if VisualDensity.standard")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void DefaultContainerHeightIs56dpOnAllPlatformsWhenVisualDensityIfVisualDensityStandard(
        TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        // Visual density configured at the decoration level.
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            labelText: LabelText,
            helperText: HelperText,
            visualDensity: VisualDensity.Standard)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);

        // Visual density configured at the input decoration theme level.
        tester.PumpWidget(BuildInputDecorator(
            theme: new ThemeData(
                inputDecorationTheme: new InputDecorationThemeData(visualDensity: VisualDensity.Standard)),
            decoration: new InputDecoration(filled: true, labelText: LabelText, helperText: HelperText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);

        // Visual density configured at the theme level.
        tester.PumpWidget(BuildInputDecorator(
            theme: new ThemeData(visualDensity: VisualDensity.Standard),
            decoration: new InputDecoration(filled: true, labelText: LabelText, helperText: HelperText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
    }

    [Fact(DisplayName = "for filled text field Visual density defined at the decoration level takes precedence")]
    public void ForFilledTextField_VisualDensityDefinedAtTheDecorationLevelTakesPrecedence()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            theme: new ThemeData(
                visualDensity: VisualDensity.Compact,
                inputDecorationTheme: new InputDecorationThemeData(visualDensity: VisualDensity.Standard)),
            decoration: new InputDecoration(
                filled: true,
                labelText: LabelText,
                helperText: HelperText,
                visualDensity: VisualDensity.Comfortable)));

        Assert.Equal(52.0, GetContainerRect(tester).Height);
    }

    [Fact(DisplayName =
        "for filled text field Visual density defined at the input decoration theme level takes precedence")]
    public void ForFilledTextField_VisualDensityDefinedAtTheInputDecorationThemeLevelTakesPrecedence()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            theme: new ThemeData(
                visualDensity: VisualDensity.Compact,
                inputDecorationTheme: new InputDecorationThemeData(visualDensity: VisualDensity.Comfortable)),
            decoration: new InputDecoration(filled: true, labelText: LabelText, helperText: HelperText)));

        Assert.Equal(52.0, GetContainerRect(tester).Height);
    }

    [Fact(DisplayName = "Ambient activeIndicatorBorder is used")]
    public void AmbientActiveIndicatorBorderIsUsed()
    {
        using FrameworkDartTester tester = CreateTester();
        var activeIndicatorBorder = new BorderSide(color: MaterialColors.Amber, width: 2.0);
        tester.PumpWidget(BuildInputDecorator(
            inputDecorationTheme: new InputDecorationThemeData(
                filled: true,
                activeIndicatorBorder: activeIndicatorBorder),
            decoration: new InputDecoration(labelText: LabelText)));

        Assert.Equal(activeIndicatorBorder.Color, GetBorderColor(tester));
        Assert.Equal(activeIndicatorBorder.Width, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "for outlined text field when field is enabled container has correct height and shape")]
    public void ForOutlinedTextField_WhenFieldIsEnabled_ContainerHasCorrectHeightAndShape()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            labelText: LabelText,
            helperText: HelperText)));

        Assert.Equal(ContainerHeight, GetContainerRect(tester).Height);
        Assert.IsAssignableFrom<OutlineInputBorder>(GetBorder(tester));
        Assert.Equal(BorderRadius.All(Radius.Circular(4.0)), GetBorderRadius(tester));
    }

    [Fact(DisplayName = "when field is enabled container is painted correctly")]
    public void WhenFieldIsEnabled_ContainerIsPaintedCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            labelText: LabelText,
            helperText: HelperText)));

        // Default outlined text field's container is not filled.
        PaintAssert.Paints(FindBorderPainter(), PaintPattern.Paints.Path(style: PaintingStyle.Stroke));
    }

    [Fact(DisplayName = "when field is enabled outline has correct weight and color")]
    public void WhenFieldIsEnabled_OutlineHasCorrectWeightAndColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            labelText: LabelText,
            helperText: HelperText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.Outline, GetBorderColor(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "for outlined text field when field is disabled container has correct height and shape")]
    public void ForOutlinedTextField_WhenFieldIsDisabled_ContainerHasCorrectHeightAndShape()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            enabled: false,
            labelText: LabelText,
            helperText: HelperText)));

        Assert.Equal(ContainerHeight, GetContainerRect(tester).Height);
        Assert.IsAssignableFrom<OutlineInputBorder>(GetBorder(tester));
        Assert.Equal(BorderRadius.All(Radius.Circular(4.0)), GetBorderRadius(tester));
    }

    [Fact(DisplayName = "when field is disabled container is painted correctly")]
    public void WhenFieldIsDisabled_ContainerIsPaintedCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            enabled: false,
            labelText: LabelText,
            helperText: HelperText)));

        // Default outlined text field's container is not filled.
        PaintAssert.Paints(FindBorderPainter(), PaintPattern.Paints.Path(style: PaintingStyle.Stroke));
    }

    [Fact(DisplayName = "when field is disabled outline has correct weight and color")]
    public void WhenFieldIsDisabled_OutlineHasCorrectWeightAndColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            enabled: false,
            labelText: LabelText,
            helperText: HelperText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.OnSurface.WithOpacity(0.12), GetBorderColor(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "for outlined text field when field is hovered container has correct height and shape")]
    public void ForOutlinedTextField_WhenFieldIsHovered_ContainerHasCorrectHeightAndShape()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                helperText: HelperText)));

        Assert.Equal(ContainerHeight, GetContainerRect(tester).Height);
        Assert.IsAssignableFrom<OutlineInputBorder>(GetBorder(tester));
        Assert.Equal(BorderRadius.All(Radius.Circular(4.0)), GetBorderRadius(tester));
    }

    [Fact(DisplayName = "when field is hovered container is painted correctly")]
    public void WhenFieldIsHovered_ContainerIsPaintedCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                helperText: HelperText)));

        // Default outlined text field's container is not filled.
        PaintAssert.Paints(FindBorderPainter(), PaintPattern.Paints.Path(style: PaintingStyle.Stroke));
    }

    [Fact(DisplayName = "when field is hovered outline has correct weight and color")]
    public void WhenFieldIsHovered_OutlineHasCorrectWeightAndColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                helperText: HelperText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.OnSurface, GetBorderColor(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "for outlined text field when field is focused container has correct height and shape")]
    public void ForOutlinedTextField_WhenFieldIsFocused_ContainerHasCorrectHeightAndShape()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                helperText: HelperText)));

        Assert.Equal(ContainerHeight, GetContainerRect(tester).Height);
        Assert.IsAssignableFrom<OutlineInputBorder>(GetBorder(tester));
        Assert.Equal(BorderRadius.All(Radius.Circular(4.0)), GetBorderRadius(tester));
    }

    [Fact(DisplayName = "when field is focused container is painted correctly")]
    public void WhenFieldIsFocused_ContainerIsPaintedCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                helperText: HelperText)));

        // Default outlined text field's container is not filled.
        PaintAssert.Paints(FindBorderPainter(), PaintPattern.Paints.Path(style: PaintingStyle.Stroke));
    }

    [Fact(DisplayName = "when field is focused outline has correct weight and color")]
    public void WhenFieldIsFocused_OutlineHasCorrectWeightAndColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                helperText: HelperText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.Primary, GetBorderColor(tester));
        Assert.Equal(2.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "when field is focused outline has correct weight and color when focused and hovered")]
    public void WhenFieldIsFocused_OutlineHasCorrectWeightAndColorWhenFocusedAndHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/145897.
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            isHovering: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                helperText: HelperText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.Primary, GetBorderColor(tester));
        Assert.Equal(2.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "for outlined text field when field is in error container has correct height and shape")]
    public void ForOutlinedTextField_WhenFieldIsInError_ContainerHasCorrectHeightAndShape()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            labelText: LabelText,
            errorText: ErrorText)));

        Assert.Equal(ContainerHeight, GetContainerRect(tester).Height);
        Assert.IsAssignableFrom<OutlineInputBorder>(GetBorder(tester));
        Assert.Equal(BorderRadius.All(Radius.Circular(4.0)), GetBorderRadius(tester));
    }

    [Fact(DisplayName = "when field is in error container is painted correctly")]
    public void WhenFieldIsInError_ContainerIsPaintedCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            labelText: LabelText,
            errorText: ErrorText)));

        // Default outlined text field's container is not filled.
        PaintAssert.Paints(FindBorderPainter(), PaintPattern.Paints.Path(style: PaintingStyle.Stroke));
    }

    [Fact(DisplayName = "when field is in error outline has correct weight and color")]
    public void WhenFieldIsInError_OutlineHasCorrectWeightAndColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            labelText: LabelText,
            errorText: ErrorText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.Error, GetBorderColor(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "outline has correct weight and color when focused")]
    public void OutlineHasCorrectWeightAndColorWhenFocused()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                errorText: ErrorText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.Error, GetBorderColor(tester));
        Assert.Equal(2.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "outline has correct weight and color when hovered")]
    public void OutlineHasCorrectWeightAndColorWhenHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                errorText: ErrorText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.OnErrorContainer, GetBorderColor(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "when field is in error outline has correct weight and color when focused and hovered")]
    public void WhenFieldIsInError_OutlineHasCorrectWeightAndColorWhenFocusedAndHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/145897.
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            isHovering: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                errorText: ErrorText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.Error, GetBorderColor(tester));
        Assert.Equal(2.0, GetBorderWeight(tester));
    }

    [Theory(DisplayName = "default container height is 48dp on desktop")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void DefaultContainerHeightIs48dpOnDesktop2(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            labelText: LabelText,
            helperText: HelperText)));

        Assert.Equal(DesktopContainerHeight, GetContainerRect(tester).Height);
    }

    [Theory(DisplayName =
        "default container height is 48dp on all platforms when visual density is VisualDensity.compact")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void DefaultContainerHeightIs48dpOnAllPlatformsWhenVisualDensityIsVisualDensityCompact2(
        TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        // Visual density configured at the decoration level.
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            labelText: LabelText,
            helperText: HelperText,
            visualDensity: VisualDensity.Compact)));

        Assert.Equal(48.0, GetContainerRect(tester).Height);

        // Visual density configured at the input decoration theme level.
        tester.PumpWidget(BuildInputDecorator(
            theme: new ThemeData(
                inputDecorationTheme: new InputDecorationThemeData(visualDensity: VisualDensity.Compact)),
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                helperText: HelperText)));

        Assert.Equal(48.0, GetContainerRect(tester).Height);

        // Visual density configured at the theme level.
        tester.PumpWidget(BuildInputDecorator(
            theme: new ThemeData(visualDensity: VisualDensity.Compact),
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                helperText: HelperText)));

        Assert.Equal(48.0, GetContainerRect(tester).Height);
    }

    [Theory(DisplayName =
        "default container height is 56dp on all platforms when visual density if VisualDensity.standard")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void DefaultContainerHeightIs56dpOnAllPlatformsWhenVisualDensityIfVisualDensityStandard2(
        TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        // Visual density configured at the decoration level.
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            labelText: LabelText,
            helperText: HelperText,
            visualDensity: VisualDensity.Standard)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);

        // Visual density configured at the input decoration theme level.
        tester.PumpWidget(BuildInputDecorator(
            theme: new ThemeData(
                inputDecorationTheme: new InputDecorationThemeData(visualDensity: VisualDensity.Standard)),
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                helperText: HelperText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);

        // Visual density configured at the theme level.
        tester.PumpWidget(BuildInputDecorator(
            theme: new ThemeData(visualDensity: VisualDensity.Standard),
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                helperText: HelperText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
    }

    [Fact(DisplayName = "for outlined text field Visual density defined at the decoration level takes precedence")]
    public void ForOutlinedTextField_VisualDensityDefinedAtTheDecorationLevelTakesPrecedence()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            theme: new ThemeData(
                visualDensity: VisualDensity.Compact,
                inputDecorationTheme: new InputDecorationThemeData(visualDensity: VisualDensity.Standard)),
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                helperText: HelperText,
                visualDensity: VisualDensity.Comfortable)));

        Assert.Equal(52.0, GetContainerRect(tester).Height);
    }

    [Fact(DisplayName =
        "for outlined text field Visual density defined at the input decoration theme level takes precedence")]
    public void ForOutlinedTextField_VisualDensityDefinedAtTheInputDecorationThemeLevelTakesPrecedence()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            theme: new ThemeData(
                visualDensity: VisualDensity.Compact,
                inputDecorationTheme: new InputDecorationThemeData(visualDensity: VisualDensity.Comfortable)),
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                helperText: HelperText)));

        Assert.Equal(52.0, GetContainerRect(tester).Height);
    }

    [Fact(DisplayName = "Material3 - InputDecoration container InputDecorator with no input border")]
    public void M3Container_InputDecoratorWithNoInputBorder()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(border: InputBorder.None)));
        Assert.Equal(0.0, GetBorderWeight(tester));
    }

    // Regression test for OutlineInputBorder appearing straight instead of rounded during the
    // floating label animation.
    [Fact(DisplayName = "OutlineInputBorder with floating label draws rounded corners during animation")]
    public void OutlineInputBorderWithFloatingLabelDrawsRoundedCornersDuringAnimation()
    {
        using FrameworkDartTester tester = CreateTester();
        const double borderRadius = 20.0;
        const string labelText = "Label";

        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(
                filled: true,
                fillColor: new Color(0xFF00FF00),
                labelText: labelText,
                border: new OutlineInputBorder(borderRadius: BorderRadius.Circular(borderRadius)))));

        Finds.OneWidget(Find.Text(labelText));
        Finds.OneWidget(FindBorderPainter());
        // Verify fill via paintInterior (drawRRect), then stroke path (outline with label gap).
        PaintAssert.Paints(
            FindBorderPainter(),
            PaintPattern.Paints
                .Save()
                .RRect(
                    style: PaintingStyle.Fill,
                    color: new Color(0xFF00FF00),
                    rrect: BorderRadius.Circular(borderRadius).ToRRect(Rect.FromLTWH(0, 0, 800.0, 56.0)))
                .Path(style: PaintingStyle.Stroke)
                .Restore());
    }

    // Regression test for https://github.com/flutter/flutter/issues/153387.
    [Fact(DisplayName =
        "OutlineInputBorder resumes the top left arc when the gap ends inside the corner radius")]
    public void OutlineInputBorderResumesTheTopLeftArcWhenTheGapEndsInsideTheCornerRadius()
    {
        var border = new OutlineInputBorder(borderRadius: BorderRadius.All(Radius.Circular(20.0)));

        // With the default gapPadding of 4.0, the gap starts at 4.0 - 4.0 = 0.0 and
        // its extent is (4.0 + 4.0 * 2) * 0.5 = 6.0, so the gap ends at x = 6.0,
        // which is inside the 20.0 top left corner radius.
        Plumix.UI.Path? borderPath = null;
        PaintAssert.Paints(
            (Canvas canvas) => border.Paint(
                canvas,
                Rect.FromLTWH(0, 0, 200, 56),
                gapStart: 4.0,
                gapExtent: 4.0,
                gapPercentage: 0.5,
                textDirection: TextDirection.Ltr),
            PaintPattern.Paints.Something(call =>
            {
                if (call.Method != "drawPath")
                {
                    return false;
                }

                borderPath = call.Path;
                return true;
            }));

        // Sample points along the stroked path.
        List<Offset> samples = [];
        foreach (PathMetric metric in borderPath!.ComputeMetrics())
        {
            for (double d = 0.0; d <= metric.Length; d += 0.25)
            {
                samples.Add(metric.GetTangentForOffset(d)!.Position);
            }
        }

        bool IsOnBorder(Offset point) => samples.Any(sample => (sample - point).Distance < 0.5);

        // The default 1.0 wide border is drawn inside the rect, so the stroke
        // center is a rounded rect deflated by 0.5 with a corner radius of 19.5.
        Offset PointOnTopLeftArc(double degrees) =>
            new Offset(20.0, 20.0) + Offset.FromDirection(degrees * Math.PI / 180.0, 19.5);

        // The gap ends at about 226 degrees on the top left arc. The part of the
        // arc after the gap end must be drawn.
        Assert.True(IsOnBorder(PointOnTopLeftArc(240.0)));
        Assert.True(IsOnBorder(PointOnTopLeftArc(255.0)));
        Assert.True(IsOnBorder(PointOnTopLeftArc(270.0)));
        // The part of the arc inside the gap must not be drawn.
        Assert.False(IsOnBorder(PointOnTopLeftArc(200.0)));
        // The top border must not be a straight line starting at the gap end.
        Assert.False(IsOnBorder(new Offset(12.0, 0.5)));
        // The rest of the top border is still drawn.
        Assert.True(IsOnBorder(new Offset(100.0, 0.5)));
    }

    [Fact(DisplayName = "OutlineInputBorder radius carries over when lerping")]
    public void OutlineInputBorderRadiusCarriesOverWhenLerping()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/23982
        var key = new ValueKey<string>("textField");

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Directionality(
            textDirection: TextDirection.Ltr,
            child: new TextField(
                key: key,
                decoration: new InputDecoration(
                    fillColor: MaterialColors.White,
                    filled: true,
                    border: new UnderlineInputBorder(
                        borderSide: new BorderSide(color: MaterialColors.Blue, width: 2.0),
                        borderRadius: BorderRadius.Zero)))))));

        // TextField has the given border.
        Assert.Equal(BorderRadius.Zero, GetBorderRadius(tester));

        // Focusing does not change the border.
        tester.Tap(Find.ByKey(key));
        tester.Pump();
        Assert.Equal(BorderRadius.Zero, GetBorderRadius(tester));
        tester.Pump(Ms(100));
        Assert.Equal(BorderRadius.Zero, GetBorderRadius(tester));
        tester.Pump(KTransitionDuration);
        Assert.Equal(BorderRadius.Zero, GetBorderRadius(tester));
    }

    [Fact(DisplayName = "OutlineInputBorder async lerp")]
    public void OutlineInputBorderAsyncLerp()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/28724
        var completer = new TaskCompletionSource<object?>();
        bool waitIsOver = false;

        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (_, setState) =>
        {
            return new GestureDetector(
                onTap: async () =>
                {
                    setState(() =>
                    {
                        waitIsOver = true;
                    });
                    await completer.Task;
                    setState(() =>
                    {
                        waitIsOver = false;
                    });
                },
                child: new InputDecorator(decoration: new InputDecoration(
                    labelText: "Test",
                    enabledBorder: !waitIsOver
                        ? null
                        : new OutlineInputBorder(borderSide: new BorderSide(color: MaterialColors.Blue)))));
        })));

        tester.Tap(Find.ByType<StatefulBuilder>());
        tester.Pump(KTransitionDuration);

        completer.SetResult(null);
        tester.Pump(KTransitionDuration);
    }

    [Fact(DisplayName = "InputBorder equality")]
    public void InputBorderEquality()
    {
        // OutlineInputBorder's equality is defined by the borderRadius, borderSide, & gapPadding.
        var outlineInputBorder = new OutlineInputBorder(
            borderRadius: BorderRadius.All(Radius.Circular(9.0)),
            borderSide: new BorderSide(color: MaterialColors.Blue),
            gapPadding: 32.0);
        Assert.Equal(
            new OutlineInputBorder(
                borderSide: new BorderSide(color: MaterialColors.Blue),
                borderRadius: BorderRadius.All(Radius.Circular(9.0)),
                gapPadding: 32.0),
            outlineInputBorder);
        Assert.NotEqual(new OutlineInputBorder(), outlineInputBorder);
        Assert.NotEqual(
            new OutlineInputBorder(
                borderSide: new BorderSide(color: MaterialColors.Red),
                borderRadius: BorderRadius.All(Radius.Circular(9.0)),
                gapPadding: 32.0),
            outlineInputBorder);
        Assert.NotEqual(
            new OutlineInputBorder(
                borderSide: new BorderSide(color: MaterialColors.Blue),
                borderRadius: BorderRadius.All(Radius.Circular(10.0)),
                gapPadding: 32.0),
            outlineInputBorder);
        Assert.NotEqual(
            new OutlineInputBorder(
                borderSide: new BorderSide(color: MaterialColors.Blue),
                borderRadius: BorderRadius.All(Radius.Circular(9.0)),
                gapPadding: 33.0),
            outlineInputBorder);

        // UnderlineInputBorder's equality is defined by the borderSide and borderRadius.
        var underlineInputBorder = new UnderlineInputBorder(
            borderSide: new BorderSide(color: MaterialColors.Blue),
            borderRadius: BorderRadius.Only(topLeft: Radius.Circular(5.0), topRight: Radius.Circular(5.0)));
        Assert.Equal(
            new UnderlineInputBorder(
                borderSide: new BorderSide(color: MaterialColors.Blue),
                borderRadius: BorderRadius.Only(topLeft: Radius.Circular(5.0), topRight: Radius.Circular(5.0))),
            underlineInputBorder);
        Assert.NotEqual(new UnderlineInputBorder(), underlineInputBorder);
        Assert.NotEqual(
            new UnderlineInputBorder(
                borderSide: new BorderSide(color: MaterialColors.Red),
                borderRadius: BorderRadius.Only(topLeft: Radius.Circular(5.0), topRight: Radius.Circular(5.0))),
            underlineInputBorder);
        Assert.NotEqual(
            new UnderlineInputBorder(
                borderSide: new BorderSide(color: MaterialColors.Blue),
                borderRadius: BorderRadius.Only(topLeft: Radius.Circular(6.0), topRight: Radius.Circular(6.0))),
            underlineInputBorder);
    }

    [Fact(DisplayName = "InputBorder hashCodes")]
    public void InputBorderHashCodes()
    {
        // OutlineInputBorder's hashCode is defined by the borderRadius, borderSide, & gapPadding.
        var outlineInputBorder = new OutlineInputBorder(
            borderRadius: BorderRadius.All(Radius.Circular(9.0)),
            borderSide: new BorderSide(color: MaterialColors.Blue),
            gapPadding: 32.0);
        Assert.Equal(
            new OutlineInputBorder(
                borderRadius: BorderRadius.All(Radius.Circular(9.0)),
                borderSide: new BorderSide(color: MaterialColors.Blue),
                gapPadding: 32.0).GetHashCode(),
            outlineInputBorder.GetHashCode());
        Assert.NotEqual(new OutlineInputBorder().GetHashCode(), outlineInputBorder.GetHashCode());
        Assert.NotEqual(
            new OutlineInputBorder(
                borderRadius: BorderRadius.All(Radius.Circular(9.0)),
                borderSide: new BorderSide(color: MaterialColors.Red),
                gapPadding: 32.0).GetHashCode(),
            outlineInputBorder.GetHashCode());
        Assert.NotEqual(
            new OutlineInputBorder(
                borderRadius: BorderRadius.All(Radius.Circular(10.0)),
                borderSide: new BorderSide(color: MaterialColors.Blue),
                gapPadding: 32.0).GetHashCode(),
            outlineInputBorder.GetHashCode());
        Assert.NotEqual(
            new OutlineInputBorder(
                borderRadius: BorderRadius.All(Radius.Circular(9.0)),
                borderSide: new BorderSide(color: MaterialColors.Blue),
                gapPadding: 33.0).GetHashCode(),
            outlineInputBorder.GetHashCode());

        // UnderlineInputBorder's hashCode is defined by the borderSide and borderRadius.
        var underlineInputBorder = new UnderlineInputBorder(
            borderSide: new BorderSide(color: MaterialColors.Blue),
            borderRadius: BorderRadius.Only(topLeft: Radius.Circular(5.0), topRight: Radius.Circular(5.0)));
        Assert.Equal(
            new UnderlineInputBorder(
                borderSide: new BorderSide(color: MaterialColors.Blue),
                borderRadius: BorderRadius.Only(
                    topLeft: Radius.Circular(5.0),
                    topRight: Radius.Circular(5.0))).GetHashCode(),
            underlineInputBorder.GetHashCode());
        Assert.NotEqual(
            new UnderlineInputBorder(
                borderSide: new BorderSide(color: MaterialColors.Red),
                borderRadius: BorderRadius.Only(
                    topLeft: Radius.Circular(5.0),
                    topRight: Radius.Circular(5.0))).GetHashCode(),
            underlineInputBorder.GetHashCode());
        Assert.NotEqual(
            new UnderlineInputBorder(
                borderSide: new BorderSide(color: MaterialColors.Blue),
                borderRadius: BorderRadius.Only(
                    topLeft: Radius.Circular(6.0),
                    topRight: Radius.Circular(6.0))).GetHashCode(),
            underlineInputBorder.GetHashCode());
    }

    [Fact(DisplayName =
        "Material3 - InputDecoration container OutlineInputBorder borders scale down to fit when large values "
        + "are passed in")]
    public void M3Container_OutlineInputBorderBordersScaleDownToFitWhenLargeValuesArePassedIn()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/34327
        double largerBorderRadius = 200.0;
        double smallerBorderRadius = 100.0;
        double inputDecoratorHeight = 56.0;
        double inputDecoratorWidth = 800.0;

        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            fillColor: new Color(0xFF00FF00),
            labelText: "label text",
            border: new OutlineInputBorder(borderRadius: BorderRadius.Only(
                topLeft: Radius.Circular(smallerBorderRadius),
                bottomLeft: Radius.Circular(smallerBorderRadius),
                topRight: Radius.Circular(largerBorderRadius),
                bottomRight: Radius.Circular(largerBorderRadius))))));

        PaintAssert.Paints(
            FindBorderPainter(),
            PaintPattern.Paints
                .Save()
                .RRect(
                    style: PaintingStyle.Fill,
                    color: new Color(0xFF00FF00),
                    rrect: BorderRadius.Only(
                        topLeft: Radius.Circular(smallerBorderRadius),
                        bottomLeft: Radius.Circular(smallerBorderRadius),
                        topRight: Radius.Circular(largerBorderRadius),
                        bottomRight: Radius.Circular(largerBorderRadius)).ToRRect(Rect.FromLTWH(
                        0,
                        0,
                        inputDecoratorWidth,
                        inputDecoratorHeight)))
                .Restore());
    }

    [Fact(DisplayName =
        "Material3 - InputDecoration container rounded OutlineInputBorder with zero padding just wraps the label")]
    public void M3Container_RoundedOutlineInputBorderWithZeroPaddingJustWrapsTheLabel()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/82321
        double borderRadius = 30.0;
        string labelText = "label text";

        double inputDecoratorHeight = 56.0;
        double inputDecoratorWidth = 800.0;

        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            fillColor: new Color(0xFF00FF00),
            labelText: labelText,
            border: new OutlineInputBorder(
                borderRadius: BorderRadius.All(Radius.Circular(borderRadius)),
                gapPadding: 0.0))));

        Finds.OneWidget(Find.Text(labelText));
        PaintAssert.Paints(
            FindBorderPainter(),
            PaintPattern.Paints
                .Save()
                .RRect(
                    style: PaintingStyle.Fill,
                    color: new Color(0xFF00FF00),
                    rrect: BorderRadius.All(Radius.Circular(borderRadius)).ToRRect(Rect.FromLTWH(
                        0,
                        0,
                        inputDecoratorWidth,
                        inputDecoratorHeight)))
                .Restore());
    }

    [Fact(DisplayName =
        "Material3 - InputDecoration container OutlineInputBorder with BorderRadius.zero should draw a "
        + "rectangular border")]
    public void M3Container_OutlineInputBorderWithBorderRadiusZeroShouldDrawARectangularBorder()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/78855.
        string labelText = "Flutter";
        double inputDecoratorHeight = 56.0;
        double inputDecoratorWidth = 800.0;
        double borderWidth = 4.0;

        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(
                filled: false,
                labelText: labelText,
                focusedBorder: new OutlineInputBorder(
                    borderRadius: BorderRadius.Zero,
                    borderSide: new BorderSide(width: borderWidth, color: MaterialColors.Red)))));

        Finds.OneWidget(Find.Text(labelText));
        PaintAssert.Paints(
            FindBorderPainter(),
            PaintPattern.Paints
                .Save()
                .Path(
                    includes: [
                        new Offset(borderWidth / 2, borderWidth / 2),
                        new Offset(inputDecoratorWidth - 1 - borderWidth / 2, borderWidth / 2),
                        new Offset(borderWidth / 2, inputDecoratorHeight - 1 - borderWidth / 2),
                        new Offset(
                            inputDecoratorWidth - 1 - borderWidth / 2,
                            inputDecoratorHeight - 1 - borderWidth / 2)
                    ],
                    excludes: [
                        Offset.Zero,
                        new Offset(inputDecoratorWidth - 1, 0),
                        new Offset(0, inputDecoratorHeight - 1),
                        new Offset(inputDecoratorWidth - 1, inputDecoratorHeight - 1)
                    ])
                .Restore());
    }

    [Fact(DisplayName =
        "Material3 - InputDecoration container InputDecorator OutlineInputBorder fillColor is clipped by border")]
    public void M3Container_InputDecoratorOutlineInputBorderFillColorIsClippedByBorder()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/15742
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            fillColor: new Color(0xFF00FF00),
            border: new OutlineInputBorder(borderRadius: BorderRadius.All(Radius.Circular(12.0))))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<InputDecorator>());

        PaintAssert.Paints(
            box,
            PaintPattern.Paints
                .RRect(
                    style: PaintingStyle.Fill,
                    color: new Color(0xFF00FF00),
                    rrect: BorderRadius.All(Radius.Circular(12.0)).ToRRect(Rect.FromLTWH(0, 0, 800.0, 56.0)))
                .RRect(
                    style: PaintingStyle.Stroke,
                    strokeWidth: 1.0,
                    rrect: RRect.FromLTRBR(0.5, 0.5, 799.5, 55.5, Radius.Circular(11.5))));
    }

    private static readonly double BorderWidth = 4.0;

    private static readonly double TestBorderRadius = 12.0;

    private static readonly double InputDecoratorWidth = 800.0;

    private static readonly double InputDecoratorHeight = 56.0;

    private static void TestStrokeAlign(FrameworkDartTester tester, double strokeAlign, RRect expectedRRect)
    {
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            fillColor: new Color(0xFF00FF00),
            enabledBorder: new OutlineInputBorder(
                borderRadius: BorderRadius.All(Radius.Circular(TestBorderRadius)),
                borderSide: new BorderSide(width: BorderWidth, strokeAlign: strokeAlign)))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<InputDecorator>());

        PaintAssert.Paints(
            box,
            PaintPattern.Paints
                .RRect(
                    style: PaintingStyle.Fill,
                    color: new Color(0xFF00FF00),
                    rrect: RRect.FromLTRBR(
                        0,
                        0,
                        InputDecoratorWidth,
                        InputDecoratorHeight,
                        Radius.Circular(TestBorderRadius)))
                .RRect(style: PaintingStyle.Stroke, strokeWidth: BorderWidth, rrect: expectedRRect));
    }

    [Fact(DisplayName = "strokeAlignOutside should draw border outside bounds")]
    public void StrokeAlignOutsideShouldDrawBorderOutsideBounds()
    {
        using FrameworkDartTester tester = CreateTester();
        TestStrokeAlign(
            tester: tester,
            strokeAlign: BorderSide.StrokeAlignOutside,
            expectedRRect: RRect.FromLTRBR(
                -BorderWidth / 2,
                -BorderWidth / 2,
                InputDecoratorWidth + BorderWidth / 2,
                InputDecoratorHeight + BorderWidth / 2,
                Radius.Circular(TestBorderRadius + BorderWidth / 2)));
    }

    [Fact(DisplayName = "strokeAlignCenter should draw border between bounds")]
    public void StrokeAlignCenterShouldDrawBorderBetweenBounds()
    {
        using FrameworkDartTester tester = CreateTester();
        TestStrokeAlign(
            tester: tester,
            strokeAlign: BorderSide.StrokeAlignCenter,
            expectedRRect: RRect.FromLTRBR(
                0,
                0,
                InputDecoratorWidth,
                InputDecoratorHeight,
                Radius.Circular(TestBorderRadius)));
    }

    [Fact(DisplayName = "strokeAlignInside should draw border inside bounds")]
    public void StrokeAlignInsideShouldDrawBorderInsideBounds()
    {
        using FrameworkDartTester tester = CreateTester();
        TestStrokeAlign(
            tester: tester,
            strokeAlign: BorderSide.StrokeAlignInside,
            expectedRRect: RRect.FromLTRBR(
                BorderWidth / 2,
                BorderWidth / 2,
                InputDecoratorWidth - BorderWidth / 2,
                InputDecoratorHeight - BorderWidth / 2,
                Radius.Circular(TestBorderRadius - BorderWidth / 2)));
    }

    [Fact(DisplayName =
        "Material3 - InputDecoration container InputDecorator UnderlineInputBorder fillColor is clipped by border")]
    public void M3Container_InputDecoratorUnderlineInputBorderFillColorIsClippedByBorder()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            fillColor: new Color(0xFF00FF00),
            border: new UnderlineInputBorder(borderRadius: BorderRadius.Only(
                bottomLeft: Radius.Circular(12.0),
                bottomRight: Radius.Circular(12.0))))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<InputDecorator>());

        // Fill is the border's outer path, a rounded rectangle.
        PaintAssert.Paints(
            box,
            PaintPattern.Paints
                .DRRect(
                    style: PaintingStyle.Fill,
                    inner: RRect.FromLTRBAndCorners(
                        0.0,
                        0.0,
                        800.0,
                        47.0,
                        bottomRight: Radius.Elliptical(12.0, 11.0),
                        bottomLeft: Radius.Elliptical(12.0, 11.0)),
                    outer: RRect.FromLTRBAndCorners(
                        0.0,
                        0.0,
                        800.0,
                        48.0,
                        bottomRight: Radius.Elliptical(12.0, 12.0),
                        bottomLeft: Radius.Elliptical(12.0, 12.0))));
    }

    [Fact(DisplayName = "UnderlineInputBorder clips top border to prevent anti-aliasing glitches")]
    public void UnderlineInputBorderClipsTopBorderToPreventAntiAliasingGlitches()
    {
        using FrameworkDartTester tester = CreateTester();
        var canvasRect = Rect.FromLTWH(0, 0, 100, 100);
        var border = new UnderlineInputBorder(borderRadius: BorderRadius.All(Radius.Circular(12.0)));
        PaintAssert.Paints(
            canvas => border.Paint(canvas, canvasRect),
            PaintPattern.Paints
                .DRRect(
                    outer: RRect.FromLTRBAndCorners(
                        0.0,
                        0.0,
                        100.0,
                        100.0,
                        bottomRight: Radius.Elliptical(12.0, 12.0),
                        bottomLeft: Radius.Elliptical(12.0, 12.0)),
                    inner: RRect.FromLTRBAndCorners(
                        0.0,
                        0.0,
                        100.0,
                        99.0,
                        bottomRight: Radius.Elliptical(12.0, 11.0),
                        bottomLeft: Radius.Elliptical(12.0, 11.0))));

        var border2 = new UnderlineInputBorder(borderRadius: BorderRadius.All(Radius.Circular(60.0)));
        PaintAssert.Paints(
            canvas => border2.Paint(canvas, canvasRect),
            PaintPattern.Paints
                .DRRect(
                    outer: RRect.FromLTRBAndCorners(
                        0.0,
                        0.0,
                        100.0,
                        100.0,
                        bottomRight: Radius.Elliptical(50.0, 50.0),
                        bottomLeft: Radius.Elliptical(50.0, 50.0)),
                    inner: RRect.FromLTRBAndCorners(
                        0.0,
                        0.0,
                        100.0,
                        99.0,
                        bottomRight: Radius.Elliptical(50.0, 49.0),
                        bottomLeft: Radius.Elliptical(50.0, 49.0))));
    }

    [Fact(DisplayName = "UnderlineInputBorder draws bottom border inside container bounds")]
    public void UnderlineInputBorderDrawsBottomBorderInsideContainerBounds()
    {
        using FrameworkDartTester tester = CreateTester();
        var canvasRect = Rect.FromLTWH(0, 0, 100, 100);
        double borderWidth = 2.0;
        var border = new UnderlineInputBorder(borderSide: new BorderSide(width: borderWidth));
        PaintAssert.Paints(
            canvas => border.Paint(canvas, canvasRect),
            PaintPattern.Paints
                .Line(
                    p1: new Offset(0, canvasRect.Height - borderWidth / 2),
                    p2: new Offset(100, canvasRect.Height - borderWidth / 2),
                    strokeWidth: borderWidth));
    }

    // Regression test for https://github.com/flutter/flutter/issues/82321.
    // Regression test for https://github.com/flutter/flutter/issues/150109.
    [Fact(DisplayName =
        "OutlineBorder starts at the right position when border radius is taller than horizontal content padding")]
    public void OutlineBorderStartsAtTheRightPositionWhenBorderRadiusIsTallerThanHorizontalContentPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(TextDirection textDirection)
        {
            return new MaterialApp(home: new Scaffold(body: new Container(
                padding: EdgeInsets.All(16.0),
                alignment: Alignment.Center,
                child: new Directionality(
                    textDirection: textDirection,
                    child: new RepaintBoundary(child: new InputDecorator(
                        isFocused: true,
                        isEmpty: true,
                        decoration: new InputDecoration(
                            labelText: LabelText,
                            border: new OutlineInputBorder(
                                borderRadius: BorderRadius.All(Radius.Circular(30)),
                                gapPadding: 0.0))))))));
        }

        tester.PumpWidget(BuildFrame(TextDirection.Ltr));
        RenderBox borderBox = InputDecorator.ContainerOf(tester.Element(FindBorderPainter()))!;
        // Convert label bottom left offset to border path coordinate system.
        Offset labelBottomLeftLocalToBorder = borderBox.GlobalToLocal(GetLabelRect(tester).BottomLeft);

        PaintAssert.Paints(
            FindBorderPainter(),
            PaintPattern.Paints
                .Save()
                .Path(
                    excludes: [labelBottomLeftLocalToBorder],
                    includes: [
                        labelBottomLeftLocalToBorder + new Offset(-1.0, 0),
                        labelBottomLeftLocalToBorder + new Offset(-1.0, -1.0)
                    ])
                .Restore());

        tester.PumpWidget(BuildFrame(TextDirection.Rtl));
        borderBox = InputDecorator.ContainerOf(tester.Element(FindBorderPainter()))!;
        // Convert label bottom right offset to border path coordinate system.
        Offset labelBottomRightLocalToBorder = borderBox.GlobalToLocal(GetLabelRect(tester).BottomRight);

        PaintAssert.Paints(
            FindBorderPainter(),
            PaintPattern.Paints
                .Save()
                .Path(
                    excludes: [labelBottomRightLocalToBorder],
                    includes: [
                        labelBottomRightLocalToBorder + new Offset(1, 0),
                        labelBottomRightLocalToBorder + new Offset(1, -1.0)
                    ])
                .Restore());
    }

    // Regression test for https://github.com/flutter/flutter/issues/159942.
    [Fact(DisplayName = "OutlineBorder does not overlap with the label at the default radius")]
    public void OutlineBorderDoesNotOverlapWithTheLabelAtTheDefaultRadius()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(TextDirection textDirection)
        {
            return new MaterialApp(home: new Scaffold(body: new Container(
                padding: EdgeInsets.All(16.0),
                alignment: Alignment.Center,
                child: new Directionality(
                    textDirection: textDirection,
                    child: new RepaintBoundary(child: new InputDecorator(
                        isFocused: true,
                        decoration: new InputDecoration(
                            labelText: LabelText,
                            border: new OutlineInputBorder(gapPadding: 0.0))))))));
        }

        tester.PumpWidget(BuildFrame(TextDirection.Ltr));
        Rect labelRect = GetLabelRect(tester);
        RenderBox borderBox = InputDecorator.ContainerOf(tester.Element(FindBorderPainter()))!;
        PaintAssert.Paints(
            FindBorderPainter(),
            PaintPattern.Paints
                .Save()
                .Path(
                    includes: [
                        borderBox.GlobalToLocal(labelRect.CenterLeft),
                        borderBox.GlobalToLocal(labelRect.CenterRight)
                    ],
                    excludes: [
                        borderBox.GlobalToLocal(labelRect.CenterLeft) + new Offset(1, 0),
                        borderBox.GlobalToLocal(labelRect.CenterRight) + new Offset(-1.0, 0)
                    ])
                .Restore());

        tester.PumpWidget(BuildFrame(TextDirection.Rtl));
        labelRect = GetLabelRect(tester);
        borderBox = InputDecorator.ContainerOf(tester.Element(FindBorderPainter()))!;
        PaintAssert.Paints(
            FindBorderPainter(),
            PaintPattern.Paints
                .Save()
                .Path(
                    includes: [
                        borderBox.GlobalToLocal(labelRect.CenterLeft),
                        borderBox.GlobalToLocal(labelRect.CenterRight)
                    ],
                    excludes: [
                        borderBox.GlobalToLocal(labelRect.CenterLeft) + new Offset(1, 0),
                        borderBox.GlobalToLocal(labelRect.CenterRight) + new Offset(-1.0, 0)
                    ])
                .Restore());
    }

    [Fact(DisplayName = "OutlineBorder does not draw over label when input decorator is focused and has an icon")]
    public void OutlineBorderDoesNotDrawOverLabelWhenInputDecoratorIsFocusedAndHasAnIcon()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/18111.
        Widget BuildFrame(TextDirection textDirection)
        {
            return new MaterialApp(home: new Scaffold(body: new Container(
                padding: EdgeInsets.All(16.0),
                alignment: Alignment.Center,
                child: new Directionality(
                    textDirection: textDirection,
                    child: new RepaintBoundary(child: new InputDecorator(
                        isFocused: true,
                        isEmpty: true,
                        decoration: new InputDecoration(
                            icon: new Icon(Icons.InsertLink),
                            labelText: LabelText,
                            border: new OutlineInputBorder())))))));
        }

        tester.PumpWidget(BuildFrame(TextDirection.Ltr));
        RenderBox borderBox = InputDecorator.ContainerOf(tester.Element(FindBorderPainter()))!;
        PaintAssert.Paints(
            FindBorderPainter(),
            PaintPattern.Paints
                .Save()
                .Path(excludes: [
                    borderBox.GlobalToLocal(GetLabelRect(tester).CenterLeft),
                    borderBox.GlobalToLocal(GetLabelRect(tester).CenterRight)
                ])
                .Restore());

        tester.PumpWidget(BuildFrame(TextDirection.Rtl));
        borderBox = InputDecorator.ContainerOf(tester.Element(FindBorderPainter()))!;
        PaintAssert.Paints(
            FindBorderPainter(),
            PaintPattern.Paints
                .Save()
                .Path(excludes: [
                    borderBox.GlobalToLocal(GetLabelRect(tester).CenterLeft),
                    borderBox.GlobalToLocal(GetLabelRect(tester).CenterRight)
                ])
                .Restore());
    }

    [Fact(DisplayName = "for filled text field label and input horizontal positions are M3 compliant in LTR")]
    public void ForFilledTextField_LabelAndInputHorizontalPositionsAreM3CompliantInLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(filled: true, labelText: LabelText)));

        Assert.Equal(new Size(800.0, 56.0), GetDecoratorRect(tester).Size);
        double labelAndInputStart = 12.0 + 4.0; // Content left padding + default input gap.
        Assert.Equal(labelAndInputStart, GetLabelRect(tester).Left);
        Assert.Equal(labelAndInputStart, GetInputRect(tester).Left);
    }

    [Fact(DisplayName = "for filled text field label and input horizontal positions are M3 compliant in RTL")]
    public void ForFilledTextField_LabelAndInputHorizontalPositionsAreM3CompliantInRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            decoration: new InputDecoration(filled: true, labelText: LabelText),
            textDirection: TextDirection.Rtl));

        Assert.Equal(new Size(800.0, 56.0), GetDecoratorRect(tester).Size);
        double labelAndInputStart = 12.0 + 4.0; // Content left padding + default input gap.
        Assert.Equal(800.0 - labelAndInputStart, GetLabelRect(tester).Right);
        Assert.Equal(800.0 - labelAndInputStart, GetInputRect(tester).Right);
    }

    [Fact(DisplayName = "for filled text field when field is enabled label text has correct style")]
    public void ForFilledTextField_WhenFieldIsEnabled_LabelTextHasCorrectStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(filled: true, labelText: LabelText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        // Current input decorator implementation forces line height to 1.0,
        // this is not compliant with M3 spec.
        TextStyle expectedStyle = theme.TextTheme.BodyLarge!.CopyWith(color: expectedColor, height: 1.0);
        Assert.Equal(expectedStyle, GetLabelStyle(tester));
    }

    [Fact(DisplayName = "for filled text field when field is disabled label text has correct color")]
    public void ForFilledTextField_WhenFieldIsDisabled_LabelTextHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            enabled: false,
            labelText: LabelText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.OnSurface.WithOpacity(0.38), GetLabelStyle(tester).Color);
    }

    [Fact(DisplayName = "for filled text field when field is hovered label text has correct color")]
    public void ForFilledTextField_WhenFieldIsHovered_LabelTextHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(filled: true, labelText: LabelText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.OnSurfaceVariant, GetLabelStyle(tester).Color);
    }

    [Fact(DisplayName = "for filled text field when field is focused label text has correct color")]
    public void ForFilledTextField_WhenFieldIsFocused_LabelTextHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(filled: true, labelText: LabelText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.Primary, GetLabelStyle(tester).Color);
    }

    [Fact(DisplayName =
        "for filled text field when field is focused label text has correct color when focused and hovered")]
    public void ForFilledTextField_WhenFieldIsFocused_LabelTextHasCorrectColorWhenFocusedAndHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/146565.
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            isHovering: true,
            decoration: new InputDecoration(filled: true, labelText: LabelText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.Primary, GetLabelStyle(tester).Color);
    }

    [Fact(DisplayName = "for filled text field when field is in error label text has correct color")]
    public void ForFilledTextField_WhenFieldIsInError_LabelTextHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            labelText: LabelText,
            errorText: ErrorText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.Error, GetLabelStyle(tester).Color);
    }

    [Fact(DisplayName = "for filled text field when field is in error label text has correct color when focused")]
    public void ForFilledTextField_WhenFieldIsInError_LabelTextHasCorrectColorWhenFocused()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(filled: true, labelText: LabelText, errorText: ErrorText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.Error, GetLabelStyle(tester).Color);
    }

    [Fact(DisplayName = "label text has correct style when hovered")]
    public void LabelTextHasCorrectStyleWhenHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(filled: true, labelText: LabelText, errorText: ErrorText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.OnErrorContainer, GetLabelStyle(tester).Color);
    }

    [Fact(DisplayName = "label text has correct style when focused and hovered")]
    public void LabelTextHasCorrectStyleWhenFocusedAndHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/146565.
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            isHovering: true,
            decoration: new InputDecoration(filled: true, labelText: LabelText, errorText: ErrorText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.Error, GetLabelStyle(tester).Color);
    }

    [Fact(DisplayName = "for outlined text field label and input horizontal positions are M3 compliant in LTR")]
    public void ForOutlinedTextField_LabelAndInputHorizontalPositionsAreM3CompliantInLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            labelText: LabelText)));

        Assert.Equal(new Size(800.0, 56.0), GetDecoratorRect(tester).Size);
        double labelAndInputStart = 12.0 + 4.0; // Content left padding + default input gap.
        Assert.Equal(labelAndInputStart, GetLabelRect(tester).Left);
        Assert.Equal(labelAndInputStart, GetInputRect(tester).Left);
    }

    [Fact(DisplayName = "for outlined text field label and input horizontal positions are M3 compliant in RTL")]
    public void ForOutlinedTextField_LabelAndInputHorizontalPositionsAreM3CompliantInRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            decoration: new InputDecoration(border: new OutlineInputBorder(), labelText: LabelText),
            textDirection: TextDirection.Rtl));

        Assert.Equal(new Size(800.0, 56.0), GetDecoratorRect(tester).Size);
        double labelAndInputStart = 12.0 + 4.0; // Content left padding + default input gap.
        Assert.Equal(800 - labelAndInputStart, GetLabelRect(tester).Right);
        Assert.Equal(800 - labelAndInputStart, GetInputRect(tester).Right);
    }

    [Fact(DisplayName = "label and input horizontal positions can be adjusted in LTR")]
    public void LabelAndInputHorizontalPositionsCanBeAdjustedInLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        double customGap = 6.0;
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(gapPadding: customGap),
            labelText: LabelText)));

        Assert.Equal(new Size(800.0, 56.0), GetDecoratorRect(tester).Size);
        double labelAndInputStart = 12.0 + customGap; // Content left padding + input gap.
        Assert.Equal(labelAndInputStart, GetLabelRect(tester).Left);
        Assert.Equal(labelAndInputStart, GetInputRect(tester).Left);
    }

    [Fact(DisplayName = "label and input horizontal positions can be adjusted in RTL")]
    public void LabelAndInputHorizontalPositionsCanBeAdjustedInRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        double customGap = 6.0;
        tester.PumpWidget(BuildInputDecorator(
            decoration: new InputDecoration(
                border: new OutlineInputBorder(gapPadding: customGap),
                labelText: LabelText),
            textDirection: TextDirection.Rtl));

        Assert.Equal(new Size(800.0, 56.0), GetDecoratorRect(tester).Size);
        double labelAndInputStart = 12.0 + customGap; // Content left padding + input gap.
        Assert.Equal(800.0 - labelAndInputStart, GetLabelRect(tester).Right);
        Assert.Equal(800.0 - labelAndInputStart, GetInputRect(tester).Right);
    }

    [Fact(DisplayName = "for outlined text field when field is enabled label text has correct style")]
    public void ForOutlinedTextField_WhenFieldIsEnabled_LabelTextHasCorrectStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            labelText: LabelText,
            helperText: HelperText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        // Current input decorator implementation forces line height to 1.0,
        // this is not compliant with M3 spec.
        TextStyle expectedStyle = theme.TextTheme.BodyLarge!.CopyWith(color: expectedColor, height: 1.0);
        Assert.Equal(expectedStyle, GetLabelStyle(tester));
    }

    [Fact(DisplayName = "for outlined text field when field is disabled label text has correct color")]
    public void ForOutlinedTextField_WhenFieldIsDisabled_LabelTextHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            enabled: false,
            labelText: LabelText,
            helperText: HelperText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.OnSurface.WithOpacity(0.38), GetLabelStyle(tester).Color);
    }

    [Fact(DisplayName = "for outlined text field when field is hovered label text has correct color")]
    public void ForOutlinedTextField_WhenFieldIsHovered_LabelTextHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                helperText: HelperText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.OnSurfaceVariant, GetLabelStyle(tester).Color);
    }

    [Fact(DisplayName = "for outlined text field when field is focused label text has correct color")]
    public void ForOutlinedTextField_WhenFieldIsFocused_LabelTextHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                helperText: HelperText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.Primary, GetLabelStyle(tester).Color);
    }

    [Fact(DisplayName =
        "for outlined text field when field is focused label text has correct color when focused and hovered")]
    public void ForOutlinedTextField_WhenFieldIsFocused_LabelTextHasCorrectColorWhenFocusedAndHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/146565.
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            isHovering: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                helperText: HelperText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.Primary, GetLabelStyle(tester).Color);
    }

    [Fact(DisplayName = "for outlined text field when field is in error label text has correct color")]
    public void ForOutlinedTextField_WhenFieldIsInError_LabelTextHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            labelText: LabelText,
            errorText: ErrorText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.Error, GetLabelStyle(tester).Color);
    }

    [Fact(DisplayName = "for outlined text field when field is in error label text has correct color when focused")]
    public void ForOutlinedTextField_WhenFieldIsInError_LabelTextHasCorrectColorWhenFocused()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                errorText: ErrorText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.Error, GetLabelStyle(tester).Color);
    }

    [Fact(DisplayName = "label text has correct color when hovered")]
    public void LabelTextHasCorrectColorWhenHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                errorText: ErrorText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.OnErrorContainer, GetLabelStyle(tester).Color);
    }

    [Fact(DisplayName =
        "for outlined text field when field is in error label text has correct color when focused and hovered")]
    public void ForOutlinedTextField_WhenFieldIsInError_LabelTextHasCorrectColorWhenFocusedAndHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/146565.
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            isHovering: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                errorText: ErrorText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Assert.Equal(theme.ColorScheme.Error, GetLabelStyle(tester).Color);
    }

    [Fact(DisplayName = "Label and input for non-filled and non-outlined text field have no horizontal padding in LTR")]
    public void LabelAndInputForNonFilledAndNonOutlinedTextFieldHaveNoHorizontalPaddingInLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(labelText: LabelText)));

        Assert.Equal(new Size(800.0, 56.0), GetDecoratorRect(tester).Size);
        Assert.Equal(0.0, GetLabelRect(tester).Left);
        Assert.Equal(0.0, GetInputRect(tester).Left);
    }

    [Fact(DisplayName = "Label and input for non-filled and non-outlined text field have no horizontal padding in RTL")]
    public void LabelAndInputForNonFilledAndNonOutlinedTextFieldHaveNoHorizontalPaddingInRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            decoration: new InputDecoration(labelText: LabelText),
            textDirection: TextDirection.Rtl));

        Assert.Equal(new Size(800.0, 56.0), GetDecoratorRect(tester).Size);
        Assert.Equal(800.0, GetLabelRect(tester).Right);
        Assert.Equal(800.0, GetInputRect(tester).Right);
    }

    [Fact(DisplayName = "floatingLabelStyle defaults to labelStyle")]
    public void FloatingLabelStyleDefaultsToLabelStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        var labelStyle = new TextStyle(Color: MaterialColors.Amber, FontSize: 16.0);

        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            isFocused: true,
            decoration: new InputDecoration(labelText: LabelText, labelStyle: labelStyle)));

        Assert.Equal(labelStyle.Color, GetLabelStyle(tester).Color);
        Assert.Equal(labelStyle.FontSize, GetLabelStyle(tester).FontSize);
    }

    [Fact(DisplayName = "floatingLabelStyle takes precedence over labelStyle")]
    public void FloatingLabelStyleTakesPrecedenceOverLabelStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        var labelStyle = new TextStyle(Color: MaterialColors.Amber, FontSize: 16.0);
        var floatingLabelStyle = new TextStyle(Color: MaterialColors.Indigo, FontSize: 16.0);

        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            isFocused: true,
            decoration: new InputDecoration(
                labelText: LabelText,
                labelStyle: labelStyle,
                floatingLabelStyle: floatingLabelStyle)));

        Assert.Equal(floatingLabelStyle.Color, GetLabelStyle(tester).Color);
        Assert.Equal(floatingLabelStyle.FontSize, GetLabelStyle(tester).FontSize);
    }

    [Fact(DisplayName = "InputDecorationThemeData.labelStyle overrides default style")]
    public void ThemeLabelStyleOverridesDefaultStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        var labelStyle = new TextStyle(Color: MaterialColors.Amber, FontSize: 16.0);

        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            inputDecorationTheme: new InputDecorationThemeData(labelStyle: labelStyle),
            decoration: new InputDecoration(labelText: LabelText)));

        Assert.Equal(labelStyle.Color, GetLabelStyle(tester).Color);
    }

    [Fact(DisplayName = "InputDecorationThemeData.floatingLabelStyle overrides default style")]
    public void ThemeFloatingLabelStyleOverridesDefaultStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        var floatingLabelStyle = new TextStyle(Color: MaterialColors.Indigo, FontSize: 16.0);

        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            isFocused: true,
            inputDecorationTheme: new InputDecorationThemeData(floatingLabelStyle: floatingLabelStyle),
            decoration: new InputDecoration(labelText: LabelText)));

        Assert.Equal(floatingLabelStyle.Color, GetLabelStyle(tester).Color);
    }

    [Fact(DisplayName = "floatingLabelStyle is always used when FloatingLabelBehavior.always")]
    public void FloatingLabelStyleIsAlwaysUsedWhenFloatingLabelBehaviorAlways()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/147231.
        var labelStyle = new TextStyle(Color: MaterialColors.Amber, FontSize: 16.0);
        var floatingLabelStyle = new TextStyle(Color: MaterialColors.Indigo, FontSize: 16.0);

        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(
                labelText: LabelText,
                labelStyle: labelStyle,
                floatingLabelStyle: floatingLabelStyle,
                floatingLabelBehavior: FloatingLabelBehavior.Always)));

        Assert.Equal(floatingLabelStyle.Color, GetLabelStyle(tester).Color);
        Assert.Equal(floatingLabelStyle.FontSize, GetLabelStyle(tester).FontSize);

        // Focus the input decorator.
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            isFocused: true,
            decoration: new InputDecoration(
                labelText: LabelText,
                labelStyle: labelStyle,
                floatingLabelStyle: floatingLabelStyle,
                floatingLabelBehavior: FloatingLabelBehavior.Always)));

        Assert.Equal(floatingLabelStyle.Color, GetLabelStyle(tester).Color);
        Assert.Equal(floatingLabelStyle.FontSize, GetLabelStyle(tester).FontSize);
    }

    [Fact(DisplayName = "Material3 - InputDecoration labelText layout The label appears above input")]
    public void M3LabelTextLayout_TheLabelAppearsAboveInput()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(labelText: LabelText)));

        // Overall height for this InputDecorator is 56dp on mobile:
        //    8 - top padding
        //   12 - floating label (font size = 16 * 0.75, line height is forced to 1.0)
        //    4 - gap between label and input (this is not part of the M3 spec)
        //   24 - input text (font size = 16, line height = 1.5)
        //    8 - bottom padding
        // TODO(bleroux): fix input decorator to not rely on a 4 pixels gap between the label and the
        // input,
        // this gap is not compliant with the M3 spec (M3 spec uses line height for this purpose).
        Assert.Equal(new Size(800.0, 56.0), GetDecoratorRect(tester).Size);
        Assert.Equal(8.0, GetLabelRect(tester).Top);
        Assert.Equal(20.0, GetLabelRect(tester).Bottom);
        Assert.Equal(24.0, GetInputRect(tester).Top);
        Assert.Equal(48.0, GetInputRect(tester).Bottom);
    }

    [Fact(DisplayName =
        "Material3 - InputDecoration labelText layout The label appears within the input when there is no text "
        + "content")]
    public void M3LabelTextLayout_LabelIsWithinInputWhenThereIsNoTextContent()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(isEmpty: true, decoration: new InputDecoration(labelText: LabelText)));

        Assert.Equal(new Size(800.0, 56.0), GetDecoratorRect(tester).Size);
        // Label line height is forced to 1.0 and font size is 16.0,
        // the label should be vertically centered (20 pixels above and below).
        Assert.Equal(20.0, GetLabelRect(tester).Top);
        Assert.Equal(36.0, GetLabelRect(tester).Bottom);
    }

    [Fact(DisplayName = "When the label appears within the input its padding is correct")]
    public void WhenTheLabelAppearsWithinTheInputItsPaddingIsCorrect()
    {
        using FrameworkDartTester tester = CreateTester();
        // Define a label larger than the available decorator, the label will fill
        // all the available space (decorator width minus padding and affixes).
        Widget largeLabel = new SizedBox(key: CustomLabelKey, width: 1000, height: 16);
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(filled: true, label: largeLabel)));

        // For filled and/or outlined decoration, the horizontal padding is 16.
        double horizontalPadding = 16.0;
        Assert.Equal(horizontalPadding, GetCustomLabelRect(tester).Left);
        Assert.Equal(800 - horizontalPadding, GetCustomLabelRect(tester).Right);

        // Outlined decorator.
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(border: new OutlineInputBorder(), label: largeLabel)));

        Assert.Equal(horizontalPadding, GetCustomLabelRect(tester).Left);
        Assert.Equal(800 - horizontalPadding, GetCustomLabelRect(tester).Right);

        // Rebuild with affixes.
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(
                filled: true,
                label: largeLabel,
                suffixIcon: new Icon(Icons.AlignHorizontalLeftSharp),
                prefixIcon: new Icon(Icons.AlignHorizontalRightSharp))));

        // When suffixIcon and/or prefixIcon are set, the corresponding horizontal
        // padding is 52 (48 for the icon + 4 input gap based on M3 spec).
        double affixesHorizontalPadding = 52.0;
        Assert.Equal(affixesHorizontalPadding, GetCustomLabelRect(tester).Left);
        Assert.Equal(800 - affixesHorizontalPadding, GetCustomLabelRect(tester).Right);

        // Outlined decorator.
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                label: largeLabel,
                suffixIcon: new Icon(Icons.AlignHorizontalLeftSharp),
                prefixIcon: new Icon(Icons.AlignHorizontalRightSharp))));

        Assert.Equal(affixesHorizontalPadding, GetCustomLabelRect(tester).Left);
        Assert.Equal(800 - affixesHorizontalPadding, GetCustomLabelRect(tester).Right);
    }

    [Fact(DisplayName =
        "Material3 - InputDecoration labelText layout The label appears above the input when there is no "
        + "content and floatingLabelBehavior is always")]
    public void M3LabelTextLayout_LabelIsAboveInputWhenThereIsNoContentAndFloatingLabelBehaviorIsAlways()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(
                labelText: LabelText,
                floatingLabelBehavior: FloatingLabelBehavior.Always)));

        Assert.Equal(new Size(800.0, 56.0), GetDecoratorRect(tester).Size);
        Assert.Equal(8.0, GetLabelRect(tester).Top);
        Assert.Equal(20.0, GetLabelRect(tester).Bottom);
    }

    [Fact(DisplayName =
        "Material3 - InputDecoration labelText layout The label appears within the input text when there is "
        + "content and floatingLabelBehavior is never")]
    public void M3LabelTextLayout_LabelIsWithinInputTextWhenThereIsContentAndFloatingLabelBehaviorIsNever()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            labelText: LabelText,
            floatingLabelBehavior: FloatingLabelBehavior.Never)));

        Assert.Equal(new Size(800.0, 56.0), GetDecoratorRect(tester).Size);
        // Label line height is forced to 1.0 and font size is 16.0,
        // the label should be vertically centered (20 pixels above and below).
        Assert.Equal(20.0, GetLabelRect(tester).Top);
        Assert.Equal(36.0, GetLabelRect(tester).Bottom);
    }

    // Regression test for https://github.com/flutter/flutter/issues/71813.
    [Fact(DisplayName = "Ambient theme floatingLabelBehavior is used")]
    public void AmbientThemeFloatingLabelBehaviorIsUsed()
    {
        using FrameworkDartTester tester = CreateTester();
        FloatingLabelBehavior floatingLabelBehavior = FloatingLabelBehavior.Never;
        tester.PumpWidget(BuildInputDecorator(
            inputDecorationTheme: new InputDecorationThemeData(floatingLabelBehavior: floatingLabelBehavior),
            decoration: new InputDecoration(label: CustomLabel)));

        Assert.Equal(new Size(800.0, 56.0), GetDecoratorRect(tester).Size);
        // Label line height is forced to 1.0 and font size is 16.0,
        // the label should be vertically centered (20 pixels above and below).
        Assert.Equal(20.0, GetCustomLabelRect(tester).Top);
        Assert.Equal(36.0, GetCustomLabelRect(tester).Bottom);
    }

    [Fact(DisplayName = "Material3 - InputDecoration labelText layout Floating label animation duration and curve")]
    public void M3LabelTextLayout_FloatingLabelAnimationDurationAndCurve()
    {
        using FrameworkDartTester tester = CreateTester();
        void PumpInputDecorator(bool isFocused)
        {
            tester.PumpWidget(BuildInputDecorator(
                isEmpty: true,
                isFocused: isFocused,
                decoration: new InputDecoration(
                    labelText: LabelText,
                    floatingLabelBehavior: FloatingLabelBehavior.Auto)));
        }

        PumpInputDecorator(isFocused: false);
        Assert.Equal(20.0, GetLabelRect(tester).Top);

        // The label animates upwards and scales down.
        // The animation duration is 167ms and the curve is fastOutSlowIn.
        PumpInputDecorator(isFocused: true);
        tester.Pump(Ms(42));
        Near(17.09, GetLabelRect(tester).Top, 0.5);
        tester.Pump(Ms(42));
        Near(10.66, GetLabelRect(tester).Top, 0.5);
        tester.Pump(Ms(42));
        Near(8.47, GetLabelRect(tester).Top, 0.5);
        tester.Pump(Ms(41));
        Assert.Equal(8.0, GetLabelRect(tester).Top);

        // If the animation changes direction without first reaching the
        // AnimationStatus.completed or AnimationStatus.dismissed status,
        // the CurvedAnimation stays on the same curve in the opposite direction.
        // The pumpAndSettle is used to prevent this behavior.
        tester.PumpAndSettle();

        // The label animates downwards and scales up.
        // The animation duration is 167ms and the curve is fastOutSlowIn.
        PumpInputDecorator(isFocused: false);
        tester.Pump(Ms(42));
        Near(10.90, GetLabelRect(tester).Top, 0.5);
        tester.Pump(Ms(42));
        Near(17.34, GetLabelRect(tester).Top, 0.5);
        tester.Pump(Ms(42));
        Near(19.69, GetLabelRect(tester).Top, 0.5);
        tester.Pump(Ms(41));
        Assert.Equal(20.0, GetLabelRect(tester).Top);
    }

    [Fact(DisplayName =
        "Material3 - InputDecoration labelText layout InputDecorator withdraws label when not empty or focused")]
    public void M3LabelTextLayout_InputDecoratorWithdrawsLabelWhenNotEmptyOrFocused()
    {
        using FrameworkDartTester tester = CreateTester();
        void PumpDecorator(
            bool focused,
            bool enabled = true,
            bool filled = false,
            bool empty = true,
            bool directional = false)
        {
            tester.PumpWidget(BuildInputDecorator(
                isEmpty: empty,
                isFocused: focused,
                decoration: new InputDecoration(
                    labelText: "Label",
                    enabled: enabled,
                    filled: filled,
                    focusedBorder: new OutlineInputBorder(),
                    disabledBorder: new OutlineInputBorder(),
                    border: new OutlineInputBorder())));
        }

        PumpDecorator(focused: false);
        tester.Pump(KTransitionDuration);
        var labelSize = new Size(82.5, 16);
        Assert.Equal(new Offset(16, 20), GetLabelRect(tester).TopLeft);
        Assert.Equal(labelSize, GetLabelRect(tester).Size);

        PumpDecorator(focused: false, empty: false);
        tester.Pump(KTransitionDuration);
        Assert.Equal(new Offset(16, -5.5), GetLabelRect(tester).TopLeft);
        Assert.Equal(labelSize * 0.75, GetLabelRect(tester).Size);

        PumpDecorator(focused: true);
        tester.Pump(KTransitionDuration);
        Assert.Equal(new Offset(16, -5.5), GetLabelRect(tester).TopLeft);
        Assert.Equal(labelSize * 0.75, GetLabelRect(tester).Size);

        PumpDecorator(focused: true, empty: false);
        tester.Pump(KTransitionDuration);
        Assert.Equal(new Offset(16, -5.5), GetLabelRect(tester).TopLeft);
        Assert.Equal(labelSize * 0.75, GetLabelRect(tester).Size);

        PumpDecorator(focused: false, enabled: false);
        tester.Pump(KTransitionDuration);
        Assert.Equal(new Offset(16, 20), GetLabelRect(tester).TopLeft);
        Assert.Equal(labelSize, GetLabelRect(tester).Size);

        PumpDecorator(focused: false, empty: false, enabled: false);
        tester.Pump(KTransitionDuration);
        Assert.Equal(new Offset(16, -5.5), GetLabelRect(tester).TopLeft);
        Assert.Equal(labelSize * 0.75, GetLabelRect(tester).Size);

        // Focused and disabled happens with NavigationMode.directional.
        PumpDecorator(focused: true, enabled: false);
        tester.Pump(KTransitionDuration);
        Assert.Equal(new Offset(16, 20), GetLabelRect(tester).TopLeft);
        Assert.Equal(labelSize, GetLabelRect(tester).Size);

        PumpDecorator(focused: true, empty: false, enabled: false);
        tester.Pump(KTransitionDuration);
        Assert.Equal(new Offset(16, -5.5), GetLabelRect(tester).TopLeft);
        Assert.Equal(labelSize * 0.75, GetLabelRect(tester).Size);
    }

    [Fact(DisplayName =
        "Material3 - InputDecoration labelText layout InputDecorator floating label width scales when focused")]
    public void M3LabelTextLayout_InputDecoratorFloatingLabelWidthScalesWhenFocused()
    {
        using FrameworkDartTester tester = CreateTester();
        string longStringA = new string('A', 200);
        string longStringB = new string('B', 200);

        tester.PumpWidget(new Center(child: SizedBox.Square(
            dimension: 100,
            child: BuildInputDecorator(isEmpty: true, decoration: new InputDecoration(labelText: longStringA)))));

        PaintAssert.Paints(
            Find.Text(longStringA),
            PaintPattern.Paints
                .ClipRect(rect: Rect.FromLTWH(0, 0, 100.0, 16.0)));

        tester.PumpWidget(new Center(child: SizedBox.Square(
            dimension: 100,
            child: BuildInputDecorator(
                isFocused: true,
                isEmpty: true,
                decoration: new InputDecoration(labelText: longStringB)))));

        tester.Pump(KTransitionDuration);

        PaintAssert.Paints(
            Find.Text(longStringB),
            PaintPattern.Paints
                .Something(call =>
                {
                    if (call.Method != "clipRect")
                    {
                        return false;
                    }
                    var clipRect = call.Rect!.Value;
                    // _kFinalLabelScale = 0.75
                    Near(Rect.FromLTWH(0, 0, 100 / 0.75, 16.0), clipRect, 1e-5);
                    return true;
                }));
    }

    [Fact(DisplayName = "Material3 - InputDecoration labelText layout InputDecorator floating label Y coordinate")]
    public void M3LabelTextLayout_InputDecoratorFloatingLabelYCoordinate()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/54028
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(
                labelText: LabelText,
                enabledBorder: new OutlineInputBorder(borderSide: new BorderSide(width: 4)),
                floatingLabelBehavior: FloatingLabelBehavior.Always)));

        tester.Pump(KTransitionDuration);

        // floatingLabelHeight = 12 (font size 16dps * 0.75 = 12)
        // labelY = -floatingLabelHeight/2 + borderWidth/2
        Assert.Equal(-4.0, GetLabelRect(tester).Top);
    }

    [Fact(DisplayName =
        "Material3 - InputDecoration labelText layout InputDecorator respects reduced theme visualDensity")]
    public void M3LabelTextLayout_InputDecoratorRespectsReducedThemeVisualDensity()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            visualDensity: VisualDensity.Compact,
            decoration: new InputDecoration(labelText: LabelText, hintText: HintText)));

        // Overall height for this InputDecorator is 48dp:
        //    4 - top padding (8 minus 4 due to reduced visual density)
        //   12 - floating label (font size = 16 * 0.75, line height is forced to 1.0)
        //    4 - gap between label and input (this is not part of the M3 spec)
        //   24 - input text (font size = 16, line height = 1.5)
        //    4 - bottom padding (8 minus 4 due to reduced visual density)
        Assert.Equal(new Size(800.0, 48.0), GetDecoratorRect(tester).Size);

        // The decorator is empty, label is not floating and is vertically centered.
        Assert.Equal(16.0, GetLabelRect(tester).Top);
        Assert.Equal(32.0, GetLabelRect(tester).Bottom);
        Assert.Equal(0.0, GetHintOpacity(tester));
        Assert.Equal(48.0, GetBorderBottom(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));

        // When the decorator is focused, label moves upwards, hint is visible (opacity 1.0).
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            isFocused: true,
            visualDensity: VisualDensity.Compact,
            decoration: new InputDecoration(labelText: LabelText, hintText: HintText)));
        tester.Pump(KTransitionDuration);

        // The decorator is empty and focused, label and hint are visible.
        Assert.Equal(new Size(800.0, 48.0), GetDecoratorRect(tester).Size);
        Assert.Equal(4.0, GetLabelRect(tester).Top);
        Assert.Equal(16.0, GetLabelRect(tester).Bottom);
        Assert.Equal(20.0, GetHintRect(tester).Top);
        Assert.Equal(44.0, GetHintRect(tester).Bottom);
        Assert.Equal(1.0, GetHintOpacity(tester));
        Assert.Equal(48.0, GetBorderBottom(tester));
        Assert.Equal(2.0, GetBorderWeight(tester));

        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            visualDensity: VisualDensity.Compact,
            decoration: new InputDecoration(labelText: LabelText, hintText: HintText)));
        tester.Pump(KTransitionDuration);

        // The decorator is focused and not empty, label and input are visible.
        Assert.Equal(new Size(800.0, 48.0), GetDecoratorRect(tester).Size);
        Assert.Equal(4.0, GetLabelRect(tester).Top);
        Assert.Equal(16.0, GetLabelRect(tester).Bottom);
        Assert.Equal(20.0, GetInputRect(tester).Top);
        Assert.Equal(44.0, GetInputRect(tester).Bottom);
        Assert.Equal(0.0, GetHintOpacity(tester));
        Assert.Equal(48.0, GetBorderBottom(tester));
        Assert.Equal(2.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName =
        "Material3 - InputDecoration labelText layout InputDecorator respects increased theme visualDensity")]
    public void M3LabelTextLayout_InputDecoratorRespectsIncreasedThemeVisualDensity()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            visualDensity: new VisualDensity(horizontal: 2.0, vertical: 2.0),
            decoration: new InputDecoration(labelText: LabelText, hintText: HintText)));

        // Overall height for this InputDecorator is 64dp:
        //   12 - top padding (8 plus 4 due to increased visual density)
        //   12 - floating label (font size = 16 * 0.75, line height is forced to 1.0)
        //    4 - gap between label and input (this is not part of the M3 spec)
        //   24 - input text (font size = 16, line height = 1.5)
        //   12 - bottom padding (8 plus 4 due to increased visual density)
        Assert.Equal(new Size(800.0, 64.0), GetDecoratorRect(tester).Size);

        // The decorator is empty, label is not floating and is vertically centered.
        Assert.Equal(24.0, GetLabelRect(tester).Top);
        Assert.Equal(40.0, GetLabelRect(tester).Bottom);
        Assert.Equal(0.0, GetHintOpacity(tester));
        Assert.Equal(64.0, GetBorderBottom(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));

        // When the decorator is focused, label moves upwards, hint is visible (opacity 1.0).
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            isFocused: true,
            visualDensity: new VisualDensity(horizontal: 2.0, vertical: 2.0),
            decoration: new InputDecoration(labelText: LabelText, hintText: HintText)));
        tester.Pump(KTransitionDuration);

        // The decorator is empty and focused, label and hint are visible.
        Assert.Equal(new Size(800.0, 64.0), GetDecoratorRect(tester).Size);
        Assert.Equal(12.0, GetLabelRect(tester).Top);
        Assert.Equal(24.0, GetLabelRect(tester).Bottom);
        Assert.Equal(28.0, GetHintRect(tester).Top);
        Assert.Equal(52.0, GetHintRect(tester).Bottom);
        Assert.Equal(1.0, GetHintOpacity(tester));
        Assert.Equal(64.0, GetBorderBottom(tester));
        Assert.Equal(2.0, GetBorderWeight(tester));

        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            visualDensity: new VisualDensity(horizontal: 2.0, vertical: 2.0),
            decoration: new InputDecoration(labelText: LabelText, hintText: HintText)));
        tester.Pump(KTransitionDuration);

        // The decorator is focused and not empty, label and input are visible.
        Assert.Equal(new Size(800.0, 64.0), GetDecoratorRect(tester).Size);
        Assert.Equal(12.0, GetLabelRect(tester).Top);
        Assert.Equal(24.0, GetLabelRect(tester).Bottom);
        Assert.Equal(28.0, GetInputRect(tester).Top);
        Assert.Equal(52.0, GetInputRect(tester).Bottom);
        Assert.Equal(0.0, GetHintOpacity(tester));
        Assert.Equal(64.0, GetBorderBottom(tester));
        Assert.Equal(2.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "Material3 - InputDecoration label layout The label appears above input")]
    public void M3LabelLayout_TheLabelAppearsAboveInput()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(label: CustomLabel)));

        // Overall height for this InputDecorator is 56dp on mobile:
        //    8 - top padding
        //   12 - floating label (font size = 16 * 0.75, line height is forced to 1.0)
        //    4 - gap between label and input (this is not part of the M3 spec)
        //   24 - input text (font size = 16, line height = 1.5)
        //    8 - bottom padding
        Assert.Equal(new Size(800.0, 56.0), GetDecoratorRect(tester).Size);
        Assert.Equal(8.0, GetCustomLabelRect(tester).Top);
        Assert.Equal(20.0, GetCustomLabelRect(tester).Bottom);
        Assert.Equal(24.0, GetInputRect(tester).Top);
        Assert.Equal(48.0, GetInputRect(tester).Bottom);
    }

    [Fact(DisplayName =
        "Material3 - InputDecoration label layout The label appears within the input when there is no text content")]
    public void M3LabelLayout_LabelIsWithinInputWhenThereIsNoTextContent()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(isEmpty: true, decoration: new InputDecoration(label: CustomLabel)));

        Assert.Equal(new Size(800.0, 56.0), GetDecoratorRect(tester).Size);
        // Label line height is forced to 1.0 and font size is 16.0,
        // the label should be vertically centered (20 pixels above and below).
        Assert.Equal(20.0, GetCustomLabelRect(tester).Top);
        Assert.Equal(36.0, GetCustomLabelRect(tester).Bottom);
    }

    [Fact(DisplayName =
        "Material3 - InputDecoration label layout The label appears above the input when there is no content "
        + "and floatingLabelBehavior is always")]
    public void M3LabelLayout_LabelIsAboveInputWhenThereIsNoContentAndFloatingLabelBehaviorIsAlways()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(
                label: CustomLabel,
                floatingLabelBehavior: FloatingLabelBehavior.Always)));

        Assert.Equal(new Size(800.0, 56.0), GetDecoratorRect(tester).Size);
        //  8 - top padding
        // 12 - floating label height (font size = 16 * 0.75, line height is forced to 1.0)
        Assert.Equal(8.0, GetCustomLabelRect(tester).Top);
        Assert.Equal(20.0, GetCustomLabelRect(tester).Bottom);
    }

    [Fact(DisplayName =
        "Material3 - InputDecoration label layout The label appears within the input text when there is "
        + "content and floatingLabelBehavior is never")]
    public void M3LabelLayout_LabelIsWithinInputTextWhenThereIsContentAndFloatingLabelBehaviorIsNever()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            label: CustomLabel,
            floatingLabelBehavior: FloatingLabelBehavior.Never)));

        Assert.Equal(new Size(800.0, 56.0), GetDecoratorRect(tester).Size);
        // Label line height is forced to 1.0 and font size is 16.0,
        // the label should be vertically centered (20 pixels above and below).
        Assert.Equal(20.0, GetCustomLabelRect(tester).Top);
        Assert.Equal(36.0, GetCustomLabelRect(tester).Bottom);
    }

    [Fact(DisplayName = "Material3 - InputDecoration label layout Floating label animation duration and curve")]
    public void M3LabelLayout_FloatingLabelAnimationDurationAndCurve()
    {
        using FrameworkDartTester tester = CreateTester();
        void PumpInputDecorator(bool isFocused)
        {
            tester.PumpWidget(BuildInputDecorator(
                isEmpty: true,
                isFocused: isFocused,
                decoration: new InputDecoration(
                    label: CustomLabel,
                    floatingLabelBehavior: FloatingLabelBehavior.Auto)));
        }

        PumpInputDecorator(isFocused: false);
        // Label line height is forced to 1.0 and font size is 16.0,
        // the label should be vertically centered (20 pixels above and below).
        Assert.Equal(20.0, GetCustomLabelRect(tester).Top);

        // The label animates upwards and scales down.
        // The animation duration is 167ms and the curve is fastOutSlowIn.
        PumpInputDecorator(isFocused: true);
        tester.Pump(Ms(42));
        Near(17.09, GetCustomLabelRect(tester).Top, 0.5);
        tester.Pump(Ms(42));
        Near(10.66, GetCustomLabelRect(tester).Top, 0.5);
        tester.Pump(Ms(42));
        Near(8.47, GetCustomLabelRect(tester).Top, 0.5);
        tester.Pump(Ms(41));
        Assert.Equal(8.0, GetCustomLabelRect(tester).Top);

        // If the animation changes direction without first reaching the
        // AnimationStatus.completed or AnimationStatus.dismissed status,
        // the CurvedAnimation stays on the same curve in the opposite direction.
        // The pumpAndSettle is used to prevent this behavior.
        tester.PumpAndSettle();

        // The label animates downwards and scales up.
        // The animation duration is 167ms and the curve is fastOutSlowIn.
        PumpInputDecorator(isFocused: false);
        tester.Pump(Ms(42));
        Near(10.90, GetCustomLabelRect(tester).Top, 0.5);
        tester.Pump(Ms(42));
        Near(17.34, GetCustomLabelRect(tester).Top, 0.5);
        tester.Pump(Ms(42));
        Near(19.69, GetCustomLabelRect(tester).Top, 0.5);
        tester.Pump(Ms(41));
        Assert.Equal(20.0, GetCustomLabelRect(tester).Top);
    }

    [Fact(DisplayName =
        "Material3 - InputDecoration label layout InputDecorationThemeData.floatingLabelStyle overrides label "
        + "widget styles when the widget is a text widget (focused)")]
    public void M3LabelLayout_ThemeFloatingLabelStyleOverridesTheStylesOfALabelTextWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        var style16 = new TextStyle(FontSize: 16.0);
        TextStyle floatingLabelStyle = style16.Merge(new TextStyle(Color: MaterialColors.Indigo));

        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            isFocused: true,
            inputDecorationTheme: new InputDecorationThemeData(floatingLabelStyle: floatingLabelStyle),
            decoration: new InputDecoration(label: Text.Rich(new TextSpan(text: "label")))));

        // Verify that the styles were passed along.
        Assert.Equal(floatingLabelStyle.Color, GetLabelStyle(tester).Color);
    }

    [Fact(DisplayName =
        "Material3 - InputDecoration label layout InputDecorationThemeData.labelStyle overrides label widget "
        + "styles when the widget is a text widget")]
    public void M3LabelLayout_ThemeLabelStyleOverridesTheStylesOfALabelTextWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        var styleDefaultSize = new TextStyle(FontSize: 16.0);
        TextStyle labelStyle = styleDefaultSize.Merge(new TextStyle(Color: MaterialColors.Purple));

        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            inputDecorationTheme: new InputDecorationThemeData(labelStyle: labelStyle),
            decoration: new InputDecoration(label: Text.Rich(new TextSpan(text: "label")))));

        // Verify that the styles were passed along.
        Assert.Equal(labelStyle.Color, GetLabelStyle(tester).Color);
    }

    [Fact(DisplayName =
        "for filled text field without label when field is enabled hint and input align vertically when "
        + "decorator is empty")]
    public void ForFilledTextFieldWithoutLabel_WhenFieldIsEnabled_HintAndInputAlignVerticallyWhenDecoratorIsEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(filled: true, hintText: HintText)));

        Assert.Equal(48.0, GetContainerRect(tester).Height);
        Assert.Equal(12.0, GetInputRect(tester).Top);
        Assert.Equal(36.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is visible because decorator is empty and there is no label.
        Assert.Equal(1.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for filled text field without label when field is enabled hint and input align vertically when "
        + "decorator is not empty")]
    public void ForFilledTextFieldWithoutLabel_WhenFieldIsEnabled_HintAndInputAlignVerticallyWhenDecoratorIsNotEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(filled: true, hintText: HintText)));

        Assert.Equal(48.0, GetContainerRect(tester).Height);
        Assert.Equal(12.0, GetInputRect(tester).Top);
        Assert.Equal(36.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is not visible because decorator is not empty.
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for filled text field without label when field is enabled hint has correct style when visible")]
    public void ForFilledTextFieldWithoutLabel_WhenFieldIsEnabled_HintHasCorrectStyleWhenVisible()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(filled: true, hintText: HintText)));

        // Hint is visible because decorator is empty.
        Assert.Equal(1.0, GetHintOpacity(tester));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        TextStyle expectedStyle = theme.TextTheme.BodyLarge!.CopyWith(color: expectedColor);
        Assert.Equal(expectedStyle, GetHintStyle(tester));
    }

    [Fact(DisplayName =
        "for filled text field without label when field is disabled hint and input align vertically when "
        + "decorator is empty")]
    public void ForFilledTextFieldWithoutLabel_WhenFieldIsDisabled_HintAndInputAlignVerticallyWhenDecoratorIsEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(enabled: false, filled: true, hintText: HintText)));

        Assert.Equal(48.0, GetContainerRect(tester).Height);
        Assert.Equal(12.0, GetInputRect(tester).Top);
        Assert.Equal(36.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is visible because decorator is empty and there is no label.
        Assert.Equal(1.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for filled text field without label when field is disabled hint and input align vertically when "
        + "decorator is not empty")]
    public void ForFilledTextFieldWithoutLabel_WhenFieldIsDisabled_HintAndInputAlignVerticallyWhenDecoratorIsNotEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            enabled: false,
            filled: true,
            hintText: HintText)));

        Assert.Equal(48.0, GetContainerRect(tester).Height);
        Assert.Equal(12.0, GetInputRect(tester).Top);
        Assert.Equal(36.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is not visible because decorator is not empty.
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for filled text field without label when field is disabled hint has correct style when visible")]
    public void ForFilledTextFieldWithoutLabel_WhenFieldIsDisabled_HintHasCorrectStyleWhenVisible()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(enabled: false, filled: true, hintText: HintText)));

        // Hint is visible because decorator is empty.
        Assert.Equal(1.0, GetHintOpacity(tester));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Color expectedColor = theme.ColorScheme.OnSurface.WithOpacity(0.38);
        TextStyle expectedStyle = theme.TextTheme.BodyLarge!.CopyWith(color: expectedColor);
        Assert.Equal(expectedStyle, GetHintStyle(tester));
    }

    [Fact(DisplayName =
        "for filled text field without label when field is hovered hint and input align vertically when "
        + "decorator is empty")]
    public void ForFilledTextFieldWithoutLabel_WhenFieldIsHovered_HintAndInputAlignVerticallyWhenDecoratorIsEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            isEmpty: true,
            decoration: new InputDecoration(filled: true, hintText: HintText)));

        Assert.Equal(48.0, GetContainerRect(tester).Height);
        Assert.Equal(12.0, GetInputRect(tester).Top);
        Assert.Equal(36.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is visible because decorator is empty and there is no label.
        Assert.Equal(1.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for filled text field without label when field is hovered hint and input align vertically when "
        + "decorator is not empty")]
    public void ForFilledTextFieldWithoutLabel_WhenFieldIsHovered_HintAndInputAlignVerticallyWhenDecoratorIsNotEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(filled: true, hintText: HintText)));

        Assert.Equal(48.0, GetContainerRect(tester).Height);
        Assert.Equal(12.0, GetInputRect(tester).Top);
        Assert.Equal(36.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is not visible because decorator is not empty.
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for filled text field without label when field is hovered hint has correct style when visible")]
    public void ForFilledTextFieldWithoutLabel_WhenFieldIsHovered_HintHasCorrectStyleWhenVisible()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            isEmpty: true,
            decoration: new InputDecoration(filled: true, hintText: HintText)));

        // Hint is visible because decorator is empty.
        Assert.Equal(1.0, GetHintOpacity(tester));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        TextStyle expectedStyle = theme.TextTheme.BodyLarge!.CopyWith(color: expectedColor);
        Assert.Equal(expectedStyle, GetHintStyle(tester));
    }

    [Fact(DisplayName =
        "for filled text field without label when field is focused hint and input align vertically when "
        + "decorator is empty")]
    public void ForFilledTextFieldWithoutLabel_WhenFieldIsFocused_HintAndInputAlignVerticallyWhenDecoratorIsEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            isEmpty: true,
            decoration: new InputDecoration(filled: true, hintText: HintText)));

        Assert.Equal(48.0, GetContainerRect(tester).Height);
        Assert.Equal(12.0, GetInputRect(tester).Top);
        Assert.Equal(36.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is visible because decorator is empty and focused.
        Assert.Equal(1.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for filled text field without label when field is focused hint and input align vertically when "
        + "decorator is not empty")]
    public void ForFilledTextFieldWithoutLabel_WhenFieldIsFocused_HintAndInputAlignVerticallyWhenDecoratorIsNotEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(filled: true, hintText: HintText)));

        Assert.Equal(48.0, GetContainerRect(tester).Height);
        Assert.Equal(12.0, GetInputRect(tester).Top);
        Assert.Equal(36.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is not visible because decorator is not empty.
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for filled text field without label when field is focused hint has correct style when visible")]
    public void ForFilledTextFieldWithoutLabel_WhenFieldIsFocused_HintHasCorrectStyleWhenVisible()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            isEmpty: true,
            decoration: new InputDecoration(filled: true, hintText: HintText)));

        // Hint is visible because decorator is empty.
        Assert.Equal(1.0, GetHintOpacity(tester));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        TextStyle expectedStyle = theme.TextTheme.BodyLarge!.CopyWith(color: expectedColor);
        Assert.Equal(expectedStyle, GetHintStyle(tester));
    }

    [Fact(DisplayName =
        "for filled text field without label when field is in error hint and input align vertically when "
        + "decorator is empty")]
    public void ForFilledTextFieldWithoutLabel_WhenFieldIsInError_HintAndInputAlignVerticallyWhenDecoratorIsEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(filled: true, hintText: HintText, errorText: ErrorText)));

        Assert.Equal(48.0, GetContainerRect(tester).Height);
        Assert.Equal(12.0, GetInputRect(tester).Top);
        Assert.Equal(36.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is visible because decorator is empty and there is no label.
        Assert.Equal(1.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for filled text field without label when field is in error hint and input align vertically when "
        + "decorator is not empty")]
    public void ForFilledTextFieldWithoutLabel_WhenFieldIsInError_HintAndInputAlignVerticallyWhenDecoratorIsNotEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            hintText: HintText,
            errorText: ErrorText)));

        Assert.Equal(48.0, GetContainerRect(tester).Height);
        Assert.Equal(12.0, GetInputRect(tester).Top);
        Assert.Equal(36.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is not visible because decorator is not empty.
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for filled text field without label when field is in error hint has correct style when visible")]
    public void ForFilledTextFieldWithoutLabel_WhenFieldIsInError_HintHasCorrectStyleWhenVisible()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(filled: true, hintText: HintText, errorText: ErrorText)));

        // Hint is visible because decorator is empty.
        Assert.Equal(1.0, GetHintOpacity(tester));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        TextStyle expectedStyle = theme.TextTheme.BodyLarge!.CopyWith(color: expectedColor);
        Assert.Equal(expectedStyle, GetHintStyle(tester));
    }

    [Fact(DisplayName =
        "for filled text field with label when field is enabled hint and input align vertically when decorator "
        + "is empty")]
    public void ForFilledTextFieldWithLabel_WhenFieldIsEnabled_HintAndInputAlignVerticallyWhenDecoratorIsEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(filled: true, labelText: LabelText, hintText: HintText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
        Assert.Equal(24.0, GetInputRect(tester).Top);
        Assert.Equal(48.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is not visible because decorator is not focused (label is visible).
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for filled text field with label when field is enabled hint and input align vertically when decorator "
        + "is not empty")]
    public void ForFilledTextFieldWithLabel_WhenFieldIsEnabled_HintAndInputAlignVerticallyWhenDecoratorIsNotEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            labelText: LabelText,
            hintText: HintText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
        Assert.Equal(24.0, GetInputRect(tester).Top);
        Assert.Equal(48.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is not visible because decorator is not empty.
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for filled text field with label when field is disabled hint and input align vertically when "
        + "decorator is empty")]
    public void ForFilledTextFieldWithLabel_WhenFieldIsDisabled_HintAndInputAlignVerticallyWhenDecoratorIsEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(enabled: false, filled: true, labelText: LabelText, hintText: HintText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
        Assert.Equal(24.0, GetInputRect(tester).Top);
        Assert.Equal(48.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is not visible because decorator is not focused (label is visible).
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for filled text field with label when field is disabled hint and input align vertically when "
        + "decorator is not empty")]
    public void ForFilledTextFieldWithLabel_WhenFieldIsDisabled_HintAndInputAlignVerticallyWhenDecoratorIsNotEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            enabled: false,
            filled: true,
            labelText: LabelText,
            hintText: HintText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
        Assert.Equal(24.0, GetInputRect(tester).Top);
        Assert.Equal(48.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is not visible because decorator is not empty.
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for filled text field with label when field is hovered hint and input align vertically when decorator "
        + "is empty")]
    public void ForFilledTextFieldWithLabel_WhenFieldIsHovered_HintAndInputAlignVerticallyWhenDecoratorIsEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            isEmpty: true,
            decoration: new InputDecoration(filled: true, labelText: LabelText, hintText: HintText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
        Assert.Equal(24.0, GetInputRect(tester).Top);
        Assert.Equal(48.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is not visible because decorator is not focused (label is visible).
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for filled text field with label when field is hovered hint and input align vertically when decorator "
        + "is not empty")]
    public void ForFilledTextFieldWithLabel_WhenFieldIsHovered_HintAndInputAlignVerticallyWhenDecoratorIsNotEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(filled: true, labelText: LabelText, hintText: HintText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
        Assert.Equal(24.0, GetInputRect(tester).Top);
        Assert.Equal(48.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is not visible because decorator is not empty.
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for filled text field with label when field is focused hint and input align vertically when decorator "
        + "is empty")]
    public void ForFilledTextFieldWithLabel_WhenFieldIsFocused_HintAndInputAlignVerticallyWhenDecoratorIsEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            isEmpty: true,
            decoration: new InputDecoration(filled: true, labelText: LabelText, hintText: HintText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
        Assert.Equal(24.0, GetInputRect(tester).Top);
        Assert.Equal(48.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is visible because decorator is empty and focused.
        Assert.Equal(1.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for filled text field with label when field is focused hint and input align vertically when decorator "
        + "is not empty")]
    public void ForFilledTextFieldWithLabel_WhenFieldIsFocused_HintAndInputAlignVerticallyWhenDecoratorIsNotEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(filled: true, labelText: LabelText, hintText: HintText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
        Assert.Equal(24.0, GetInputRect(tester).Top);
        Assert.Equal(48.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is not visible because decorator is not empty.
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName = "for filled text field with label when field is focused hint has correct style when visible")]
    public void ForFilledTextFieldWithLabel_WhenFieldIsFocused_HintHasCorrectStyleWhenVisible()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            isEmpty: true,
            decoration: new InputDecoration(filled: true, labelText: LabelText, hintText: HintText)));

        // Hint is visible because decorator is empty.
        Assert.Equal(1.0, GetHintOpacity(tester));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        TextStyle expectedStyle = theme.TextTheme.BodyLarge!.CopyWith(color: expectedColor);
        Assert.Equal(expectedStyle, GetHintStyle(tester));
    }

    [Fact(DisplayName =
        "for filled text field with label when field is in error hint and input align vertically when "
        + "decorator is empty")]
    public void ForFilledTextFieldWithLabel_WhenFieldIsInError_HintAndInputAlignVerticallyWhenDecoratorIsEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(
                filled: true,
                labelText: LabelText,
                hintText: HintText,
                errorText: ErrorText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
        Assert.Equal(24.0, GetInputRect(tester).Top);
        Assert.Equal(48.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is not visible because decorator is not focused (label is visible).
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for filled text field with label when field is in error hint and input align vertically when "
        + "decorator is not empty")]
    public void ForFilledTextFieldWithLabel_WhenFieldIsInError_HintAndInputAlignVerticallyWhenDecoratorIsNotEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            labelText: LabelText,
            hintText: HintText,
            errorText: ErrorText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
        Assert.Equal(24.0, GetInputRect(tester).Top);
        Assert.Equal(48.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is not visible because decorator is not empty.
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for outlined text field without label when field is enabled hint and input align vertically when "
        + "decorator is empty")]
    public void OutlinedWithoutLabel_WhenFieldIsEnabled_HintAndInputAlignVerticallyWhenDecoratorIsEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(border: new OutlineInputBorder(), hintText: HintText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
        Assert.Equal(16.0, GetInputRect(tester).Top);
        Assert.Equal(40.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is visible because decorator is empty.
        Assert.Equal(1.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for outlined text field without label when field is enabled hint and input align vertically when "
        + "decorator is not empty")]
    public void OutlinedWithoutLabel_WhenFieldIsEnabled_HintAndInputAlignVerticallyWhenDecoratorIsNotEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            hintText: HintText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
        Assert.Equal(16.0, GetInputRect(tester).Top);
        Assert.Equal(40.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is not visible because decorator is not empty.
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for outlined text field without label when field is enabled hint has correct style when visible")]
    public void OutlinedWithoutLabel_WhenFieldIsEnabled_HintHasCorrectStyleWhenVisible()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(border: new OutlineInputBorder(), hintText: HintText)));

        // Hint is visible because decorator is empty.
        Assert.Equal(1.0, GetHintOpacity(tester));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        TextStyle expectedStyle = theme.TextTheme.BodyLarge!.CopyWith(color: expectedColor);
        Assert.Equal(expectedStyle, GetHintStyle(tester));
    }

    [Fact(DisplayName =
        "for outlined text field without label when field is disabled hint and input align vertically when "
        + "decorator is empty")]
    public void OutlinedWithoutLabel_WhenFieldIsDisabled_HintAndInputAlignVerticallyWhenDecoratorIsEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(enabled: false, border: new OutlineInputBorder(), hintText: HintText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
        Assert.Equal(16.0, GetInputRect(tester).Top);
        Assert.Equal(40.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is visible because decorator is empty.
        Assert.Equal(1.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for outlined text field without label when field is disabled hint and input align vertically when "
        + "decorator is not empty")]
    public void OutlinedWithoutLabel_WhenFieldIsDisabled_HintAndInputAlignVerticallyWhenDecoratorIsNotEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            enabled: false,
            border: new OutlineInputBorder(),
            hintText: HintText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
        Assert.Equal(16.0, GetInputRect(tester).Top);
        Assert.Equal(40.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is not visible because decorator is not empty.
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for outlined text field without label when field is disabled hint has correct style when visible")]
    public void OutlinedWithoutLabel_WhenFieldIsDisabled_HintHasCorrectStyleWhenVisible()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(enabled: false, border: new OutlineInputBorder(), hintText: HintText)));

        // Hint is visible because decorator is empty.
        Assert.Equal(1.0, GetHintOpacity(tester));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Color expectedColor = theme.ColorScheme.OnSurface.WithOpacity(0.38);
        TextStyle expectedStyle = theme.TextTheme.BodyLarge!.CopyWith(color: expectedColor);
        Assert.Equal(expectedStyle, GetHintStyle(tester));
    }

    [Fact(DisplayName =
        "for outlined text field without label when field is hovered hint and input align vertically when "
        + "decorator is empty")]
    public void OutlinedWithoutLabel_WhenFieldIsHovered_HintAndInputAlignVerticallyWhenDecoratorIsEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            isEmpty: true,
            decoration: new InputDecoration(border: new OutlineInputBorder(), hintText: HintText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
        Assert.Equal(16.0, GetInputRect(tester).Top);
        Assert.Equal(40.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is visible because decorator is empty.
        Assert.Equal(1.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for outlined text field without label when field is hovered hint and input align vertically when "
        + "decorator is not empty")]
    public void OutlinedWithoutLabel_WhenFieldIsHovered_HintAndInputAlignVerticallyWhenDecoratorIsNotEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(border: new OutlineInputBorder(), hintText: HintText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
        Assert.Equal(16.0, GetInputRect(tester).Top);
        Assert.Equal(40.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is not visible because decorator is not empty.
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for outlined text field without label when field is hovered hint has correct style when visible")]
    public void OutlinedWithoutLabel_WhenFieldIsHovered_HintHasCorrectStyleWhenVisible()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            isEmpty: true,
            decoration: new InputDecoration(border: new OutlineInputBorder(), hintText: HintText)));

        // Hint is visible because decorator is empty.
        Assert.Equal(1.0, GetHintOpacity(tester));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        TextStyle expectedStyle = theme.TextTheme.BodyLarge!.CopyWith(color: expectedColor);
        Assert.Equal(expectedStyle, GetHintStyle(tester));
    }

    [Fact(DisplayName =
        "for outlined text field without label when field is focused hint and input align vertically when "
        + "decorator is empty")]
    public void OutlinedWithoutLabel_WhenFieldIsFocused_HintAndInputAlignVerticallyWhenDecoratorIsEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            isEmpty: true,
            decoration: new InputDecoration(border: new OutlineInputBorder(), hintText: HintText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
        Assert.Equal(16.0, GetInputRect(tester).Top);
        Assert.Equal(40.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is visible because decorator is empty.
        Assert.Equal(1.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for outlined text field without label when field is focused hint and input align vertically when "
        + "decorator is not empty")]
    public void OutlinedWithoutLabel_WhenFieldIsFocused_HintAndInputAlignVerticallyWhenDecoratorIsNotEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(border: new OutlineInputBorder(), hintText: HintText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
        Assert.Equal(16.0, GetInputRect(tester).Top);
        Assert.Equal(40.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is not visible because decorator is not empty.
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for outlined text field without label when field is focused hint has correct style when visible")]
    public void OutlinedWithoutLabel_WhenFieldIsFocused_HintHasCorrectStyleWhenVisible()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            isEmpty: true,
            decoration: new InputDecoration(border: new OutlineInputBorder(), hintText: HintText)));

        // Hint is visible because decorator is empty.
        Assert.Equal(1.0, GetHintOpacity(tester));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        TextStyle expectedStyle = theme.TextTheme.BodyLarge!.CopyWith(color: expectedColor);
        Assert.Equal(expectedStyle, GetHintStyle(tester));
    }

    [Fact(DisplayName =
        "for outlined text field without label when field is in error hint and input align vertically when "
        + "decorator is empty")]
    public void OutlinedWithoutLabel_WhenFieldIsInError_HintAndInputAlignVerticallyWhenDecoratorIsEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                hintText: HintText,
                errorText: ErrorText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
        Assert.Equal(16.0, GetInputRect(tester).Top);
        Assert.Equal(40.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is visible because decorator is empty.
        Assert.Equal(1.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for outlined text field without label when field is in error hint and input align vertically when "
        + "decorator is not empty")]
    public void OutlinedWithoutLabel_WhenFieldIsInError_HintAndInputAlignVerticallyWhenDecoratorIsNotEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            hintText: HintText,
            errorText: ErrorText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
        Assert.Equal(16.0, GetInputRect(tester).Top);
        Assert.Equal(40.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is not visible because decorator is not empty.
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for outlined text field without label when field is in error hint has correct style when visible")]
    public void OutlinedWithoutLabel_WhenFieldIsInError_HintHasCorrectStyleWhenVisible()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                hintText: HintText,
                errorText: ErrorText)));

        // Hint is visible because decorator is empty.
        Assert.Equal(1.0, GetHintOpacity(tester));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        TextStyle expectedStyle = theme.TextTheme.BodyLarge!.CopyWith(color: expectedColor);
        Assert.Equal(expectedStyle, GetHintStyle(tester));
    }

    [Fact(DisplayName =
        "for outlined text field with label when field is enabled hint and input align vertically when "
        + "decorator is empty")]
    public void ForOutlinedTextFieldWithLabel_WhenFieldIsEnabled_HintAndInputAlignVerticallyWhenDecoratorIsEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                hintText: HintText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
        Assert.Equal(16.0, GetInputRect(tester).Top);
        Assert.Equal(40.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is not visible because decorator is not focused (label is visible).
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for outlined text field with label when field is enabled hint and input align vertically when "
        + "decorator is not empty")]
    public void ForOutlinedTextFieldWithLabel_WhenFieldIsEnabled_HintAndInputAlignVerticallyWhenDecoratorIsNotEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            labelText: LabelText,
            hintText: HintText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
        Assert.Equal(16.0, GetInputRect(tester).Top);
        Assert.Equal(40.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is not visible because decorator is not empty.
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for outlined text field with label when field is disabled hint and input align vertically when "
        + "decorator is empty")]
    public void ForOutlinedTextFieldWithLabel_WhenFieldIsDisabled_HintAndInputAlignVerticallyWhenDecoratorIsEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(
                enabled: false,
                border: new OutlineInputBorder(),
                labelText: LabelText,
                hintText: HintText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
        Assert.Equal(16.0, GetInputRect(tester).Top);
        Assert.Equal(40.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is not visible because decorator is not focused (label is visible).
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for outlined text field with label when field is disabled hint and input align vertically when "
        + "decorator is not empty")]
    public void ForOutlinedTextFieldWithLabel_WhenFieldIsDisabled_HintAndInputAlignVerticallyWhenDecoratorIsNotEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            enabled: false,
            border: new OutlineInputBorder(),
            labelText: LabelText,
            hintText: HintText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
        Assert.Equal(16.0, GetInputRect(tester).Top);
        Assert.Equal(40.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is not visible because decorator is not empty.
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for outlined text field with label when field is hovered hint and input align vertically when "
        + "decorator is empty")]
    public void ForOutlinedTextFieldWithLabel_WhenFieldIsHovered_HintAndInputAlignVerticallyWhenDecoratorIsEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            isEmpty: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                hintText: HintText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
        Assert.Equal(16.0, GetInputRect(tester).Top);
        Assert.Equal(40.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is not visible because decorator is not focused (label is visible).
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for outlined text field with label when field is hovered hint and input align vertically when "
        + "decorator is not empty")]
    public void ForOutlinedTextFieldWithLabel_WhenFieldIsHovered_HintAndInputAlignVerticallyWhenDecoratorIsNotEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                hintText: HintText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
        Assert.Equal(16.0, GetInputRect(tester).Top);
        Assert.Equal(40.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is not visible because decorator is not empty.
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for outlined text field with label when field is focused hint and input align vertically when "
        + "decorator is empty")]
    public void ForOutlinedTextFieldWithLabel_WhenFieldIsFocused_HintAndInputAlignVerticallyWhenDecoratorIsEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            isEmpty: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                hintText: HintText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
        Assert.Equal(16.0, GetInputRect(tester).Top);
        Assert.Equal(40.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is visible because decorator is empty.
        Assert.Equal(1.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for outlined text field with label when field is focused hint and input align vertically when "
        + "decorator is not empty")]
    public void ForOutlinedTextFieldWithLabel_WhenFieldIsFocused_HintAndInputAlignVerticallyWhenDecoratorIsNotEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                hintText: HintText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
        Assert.Equal(16.0, GetInputRect(tester).Top);
        Assert.Equal(40.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is not visible because decorator is not empty.
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName = "for outlined text field with label when field is focused hint has correct style when visible")]
    public void ForOutlinedTextFieldWithLabel_WhenFieldIsFocused_HintHasCorrectStyleWhenVisible()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            isEmpty: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                hintText: HintText)));

        // Hint is visible because decorator is empty.
        Assert.Equal(1.0, GetHintOpacity(tester));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        TextStyle expectedStyle = theme.TextTheme.BodyLarge!.CopyWith(color: expectedColor);
        Assert.Equal(expectedStyle, GetHintStyle(tester));
    }

    [Fact(DisplayName =
        "for outlined text field with label when field is in error hint and input align vertically when "
        + "decorator is empty")]
    public void ForOutlinedTextFieldWithLabel_WhenFieldIsInError_HintAndInputAlignVerticallyWhenDecoratorIsEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                hintText: HintText,
                errorText: ErrorText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
        Assert.Equal(16.0, GetInputRect(tester).Top);
        Assert.Equal(40.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is not visible because decorator is not focused (label is visible).
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName =
        "for outlined text field with label when field is in error hint and input align vertically when "
        + "decorator is not empty")]
    public void ForOutlinedTextFieldWithLabel_WhenFieldIsInError_HintAndInputAlignVerticallyWhenDecoratorIsNotEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            labelText: LabelText,
            hintText: HintText,
            errorText: ErrorText)));

        Assert.Equal(56.0, GetContainerRect(tester).Height);
        Assert.Equal(16.0, GetInputRect(tester).Top);
        Assert.Equal(40.0, GetInputRect(tester).Bottom);
        Assert.Equal(GetInputRect(tester).Top, GetHintRect(tester).Top);
        Assert.Equal(GetInputRect(tester).Bottom, GetHintRect(tester).Bottom);
        // Hint is not visible because decorator is not empty.
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName = "positions InputDecoration.labelText vertically aligned with the hint")]
    public void PositionsInputDecorationLabelTextVerticallyAlignedWithTheHint()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(labelText: LabelText, alignLabelWithHint: true, hintText: HintText)));

        // Label and hint should be vertically aligned.
        Assert.Equal(GetHintCenter(tester).Dy, GetLabelCenter(tester).Dy);
    }

    [Fact(DisplayName = "positions InputDecoration.label vertically aligned with the hint")]
    public void PositionsInputDecorationLabelVerticallyAlignedWithTheHint()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(label: CustomLabel, alignLabelWithHint: true, hintText: HintText)));

        // Label and hint should be vertically aligned.
        Assert.Equal(GetHintCenter(tester).Dy, GetCustomLabelCenter(tester).Dy);
    }

    [Fact(DisplayName = "positions the label correctly when strut is disabled")]
    public void PositionsTheLabelCorrectlyWhenStrutIsDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        var controller = new TextEditingController();
        AddTearDown(() =>
        {
            focusNode.Dispose();
            controller.Dispose();
        });

        Widget BuildFrame(bool alignLabelWithHint)
        {
            return new MaterialApp(home: new Material.Material(child: new Align(
                alignment: Alignment.TopLeft,
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new TextField(
                        controller: controller,
                        focusNode: focusNode,
                        maxLines: 8,
                        decoration: new InputDecoration(
                            labelText: LabelText,
                            alignLabelWithHint: alignLabelWithHint,
                            hintText: HintText),
                        strutStyle: StrutStyle.Disabled)))));
        }

        // `alignLabelWithHint: false` centers the label vertically in the TextField.
        tester.PumpWidget(BuildFrame(false));
        tester.Pump(KTransitionDuration);
        Assert.Equal(GetDecoratorCenter(tester).Dy, GetLabelCenter(tester).Dy);

        // Entering text still happens at the top.
        tester.EnterText(Find.ByType<TextField>(), InputText);
        Assert.Equal(24.0, GetInputRect(tester).Top);
        controller.Clear();
        focusNode.Unfocus();

        // `alignLabelWithHint: true` aligns the label vertically with the hint.
        tester.PumpWidget(BuildFrame(true));
        tester.Pump(KTransitionDuration);
        Assert.Equal(GetHintCenter(tester).Dy, GetLabelCenter(tester).Dy);

        // Entering text still happens at the top.
        tester.EnterText(Find.ByType<TextField>(), InputText);
        Assert.Equal(24.0, GetInputRect(tester).Top);
        controller.Clear();
        focusNode.Unfocus();
    }

    [Fact(DisplayName = "positions the label correctly when strut style is set to default")]
    public void PositionsTheLabelCorrectlyWhenStrutStyleIsSetToDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        var controller = new TextEditingController();
        AddTearDown(() =>
        {
            focusNode.Dispose();
            controller.Dispose();
        });

        Widget BuildFrame(bool alignLabelWithHint)
        {
            return new MaterialApp(home: new Material.Material(child: new Align(
                alignment: Alignment.TopLeft,
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new TextField(
                        controller: controller,
                        focusNode: focusNode,
                        maxLines: 8,
                        decoration: new InputDecoration(
                            labelText: LabelText,
                            alignLabelWithHint: alignLabelWithHint,
                            hintText: HintText))))));
        }

        // `alignLabelWithHint: false` centers the label vertically in the TextField.
        tester.PumpWidget(BuildFrame(false));
        tester.Pump(KTransitionDuration);
        Assert.Equal(GetDecoratorCenter(tester).Dy, GetLabelCenter(tester).Dy);

        // Entering text still happens at the top.
        tester.EnterText(Find.ByType<InputDecorator>(), InputText);
        Assert.Equal(24.0, GetInputRect(tester).Top);
        controller.Clear();
        focusNode.Unfocus();

        // `alignLabelWithHint: true` aligns the label vertically with the hint.
        tester.PumpWidget(BuildFrame(true));
        tester.Pump(KTransitionDuration);
        Assert.Equal(GetHintCenter(tester).Dy, GetLabelCenter(tester).Dy);

        // Entering text still happens at the top.
        tester.EnterText(Find.ByType<InputDecorator>(), InputText);
        Assert.Equal(24.0, GetInputRect(tester).Top);
        controller.Clear();
        focusNode.Unfocus();
    }

    [Fact(DisplayName = "positions the label correctly")]
    public void PositionsTheLabelCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        var controller = new TextEditingController();
        AddTearDown(() =>
        {
            focusNode.Dispose();
            controller.Dispose();
        });

        Widget BuildFrame(bool alignLabelWithHint)
        {
            return new MaterialApp(home: new Material.Material(child: new Align(
                alignment: Alignment.TopLeft,
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new TextField(
                        controller: controller,
                        focusNode: focusNode,
                        maxLines: null,
                        expands: true,
                        decoration: new InputDecoration(
                            labelText: LabelText,
                            alignLabelWithHint: alignLabelWithHint,
                            hintText: HintText))))));
        }

        // `alignLabelWithHint: false` centers the label vertically in the TextField.
        tester.PumpWidget(BuildFrame(false));
        tester.Pump(KTransitionDuration);
        Assert.Equal(GetDecoratorCenter(tester).Dy, GetLabelCenter(tester).Dy);

        // Entering text still happens at the top.
        tester.EnterText(Find.ByType<InputDecorator>(), InputText);
        Assert.Equal(24.0, GetInputRect(tester).Top);
        controller.Clear();
        focusNode.Unfocus();

        // alignLabelWithHint: true aligns the label vertically with the hint at the top.
        tester.PumpWidget(BuildFrame(true));
        tester.Pump(KTransitionDuration);
        Assert.Equal(GetHintCenter(tester).Dy, GetLabelCenter(tester).Dy);

        // Entering text still happens at the top.
        tester.EnterText(Find.ByType<InputDecorator>(), InputText);
        Assert.Equal(24.0, GetInputRect(tester).Top);
        controller.Clear();
        focusNode.Unfocus();
    }

    [Fact(DisplayName = "positions the label correctly when border is outlined")]
    public void PositionsTheLabelCorrectlyWhenBorderIsOutlined()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        var controller = new TextEditingController();
        AddTearDown(() =>
        {
            focusNode.Dispose();
            controller.Dispose();
        });

        Widget BuildFrame(bool alignLabelWithHint)
        {
            return new MaterialApp(home: new Material.Material(child: new Align(
                alignment: Alignment.TopLeft,
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new TextField(
                        controller: controller,
                        focusNode: focusNode,
                        maxLines: null,
                        expands: true,
                        decoration: new InputDecoration(
                            labelText: LabelText,
                            alignLabelWithHint: alignLabelWithHint,
                            hintText: HintText,
                            border: new OutlineInputBorder(borderRadius: BorderRadius.Zero)))))));
        }

        // `alignLabelWithHint: false` centers the label vertically in the TextField.
        tester.PumpWidget(BuildFrame(false));
        tester.Pump(KTransitionDuration);
        Assert.Equal(GetDecoratorCenter(tester).Dy, GetLabelCenter(tester).Dy);

        // Entering text happens in the center as well.
        tester.EnterText(Find.ByType<InputDecorator>(), InputText);
        Assert.Equal(GetDecoratorCenter(tester).Dy, GetInputCenter(tester).Dy);
        controller.Clear();
        focusNode.Unfocus();

        // `alignLabelWithHint: true` aligns keeps the label in the center because
        // that's where the hint is.
        tester.PumpWidget(BuildFrame(true));
        tester.Pump(KTransitionDuration);

        // On M3, hint centering is slightly wrong.
        // TODO(bleroux): remove closeTo usage when this is fixed.
        Near(GetDecoratorCenter(tester).Dy, GetHintCenter(tester).Dy, 2.0);
        Assert.Equal(GetHintCenter(tester).Dy, GetLabelCenter(tester).Dy);

        // Entering text still happens in the center.
        tester.EnterText(Find.ByType<InputDecorator>(), InputText);
        Assert.Equal(GetDecoratorCenter(tester).Dy, GetInputCenter(tester).Dy);
        controller.Clear();
        focusNode.Unfocus();
    }

    [Fact(DisplayName = "Label for outlined decoration aligns horizontally with prefixIcon by default")]
    public void LabelForOutlinedDecorationAlignsHorizontallyWithPrefixIconByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/113537.
        tester.PumpWidget(BuildInputDecorator(
            decoration: new InputDecoration(
                prefixIcon: new Icon(Icons.AcUnit),
                labelText: LabelText,
                border: new OutlineInputBorder()),
            isFocused: true));

        // Label left padding is 16.0 (12.0 right padding for a decoration with icons + 4.0 extra
        // padding for the floating label)
        Assert.Equal(16.0, GetLabelRect(tester).Left);
        // Based on M3 spec, the expected horizontal position is 52 (12 padding, 24 icon, 16 gap between
        // icon and input).
        // See https://m3.material.io/components/text-fields/specs#1ad2798c-ab41-4f0c-9a97-295ab9b37f33
        // (Note that the diagrams on the spec for outlined text field are wrong but the table for
        // outlined text fields and the diagrams for filled text field point to these values).
        Assert.Equal(52.0, GetInputRect(tester).Left);
    }

    [Fact(DisplayName = "Label for outlined decoration aligns horizontally with input when alignLabelWithHint is true")]
    public void LabelForOutlinedDecorationAlignsHorizontallyWithInputWhenAlignLabelWithHintIsTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/113537.
        tester.PumpWidget(BuildInputDecorator(
            decoration: new InputDecoration(
                prefixIcon: new Icon(Icons.AcUnit),
                labelText: LabelText,
                border: new OutlineInputBorder(),
                alignLabelWithHint: true),
            isFocused: true));

        Assert.Equal(GetInputRect(tester).Left, GetLabelRect(tester).Left);
    }

    [Fact(DisplayName = "Label for filled decoration is horizontally aligned with text by default")]
    public void LabelForFilledDecorationIsHorizontallyAlignedWithTextByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/113537.
        // See https://github.com/flutter/flutter/pull/115540.
        tester.PumpWidget(BuildInputDecorator(
            decoration: new InputDecoration(prefixIcon: new Icon(Icons.AcUnit), labelText: LabelText, filled: true),
            isFocused: true));

        // Label and input are horizontally aligned despite `alignLabelWithHint` being false (default
        // value).
        // The reason is that `alignLabelWithHint` was initially intended for vertical alignment only.
        // See https://github.com/flutter/flutter/pull/24993 which introduced `alignLabelWithHint`
        // parameter.
        // See https://github.com/flutter/flutter/pull/115409 which used `alignLabelWithHint` for
        // horizontal alignment in outlined text field.
        Assert.Equal(GetInputRect(tester).Left, GetLabelRect(tester).Left);
    }

    [Fact(DisplayName = "default duration")]
    public void DefaultDuration()
    {
        using FrameworkDartTester tester = CreateTester();
        // Build once without focus.
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(labelText: LabelText, hintText: HintText)));

        // Hint is not visible (opacity 0.0).
        Assert.Equal(0.0, GetHintOpacity(tester));

        // Focus the decorator to trigger the animation.
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            isFocused: true,
            decoration: new InputDecoration(labelText: LabelText, hintText: HintText)));

        // The hint's opacity animates from 0.0 to 1.0.
        // The animation's default duration is 20ms.
        tester.Pump(Ms(9));
        double hintOpacity9ms = GetHintOpacity(tester);
        InExclusiveRange(0.0, 1.0, hintOpacity9ms);
        tester.Pump(Ms(9));
        double hintOpacity18ms = GetHintOpacity(tester);
        InExclusiveRange(hintOpacity9ms, 1.0, hintOpacity18ms);

        tester.Pump(KTransitionDuration);
        // Hint is fully visible (opacity 1.0).
        Assert.Equal(1.0, GetHintOpacity(tester));

        // Unfocus the decorator to trigger the reversed animation.
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(labelText: LabelText, hintText: HintText)));

        // The hint's opacity animates from 1.0 to 0.0.
        // The animation's default duration is 20ms.
        tester.Pump(Ms(9));
        hintOpacity9ms = GetHintOpacity(tester);
        InExclusiveRange(0.0, 1.0, hintOpacity9ms);
        tester.Pump(Ms(9));
        hintOpacity18ms = GetHintOpacity(tester);
        InExclusiveRange(0.0, hintOpacity9ms, hintOpacity18ms);
    }

    [Fact(DisplayName = "custom duration")]
    public void CustomDuration()
    {
        using FrameworkDartTester tester = CreateTester();
        // Build once without focus.
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(labelText: LabelText, hintText: HintText, hintFadeDuration: Ms(120))));

        // Hint is not visible (opacity 0.0).
        Assert.Equal(0.0, GetHintOpacity(tester));

        // Focus the decorator to trigger the animation.
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            isFocused: true,
            decoration: new InputDecoration(labelText: LabelText, hintText: HintText, hintFadeDuration: Ms(120))));

        // The hint's opacity animates from 0.0 to 1.0.
        // The animation's duration is set to 120ms.
        tester.Pump(Ms(50));
        double hintOpacity50ms = GetHintOpacity(tester);
        InExclusiveRange(0.0, 1.0, hintOpacity50ms);
        tester.Pump(Ms(50));
        double hintOpacity100ms = GetHintOpacity(tester);
        InExclusiveRange(hintOpacity50ms, 1.0, hintOpacity100ms);
        tester.Pump(Ms(50));
        Assert.Equal(1.0, GetHintOpacity(tester));

        // Unfocus the decorator to trigger the reversed animation.
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(labelText: LabelText, hintText: HintText, hintFadeDuration: Ms(120))));

        // The hint's opacity animates from 1.0 to 0.0.
        // The animation's default duration is 20ms.
        tester.Pump(Ms(50));
        hintOpacity50ms = GetHintOpacity(tester);
        InExclusiveRange(0.0, 1.0, hintOpacity50ms);
        tester.Pump(Ms(50));
        hintOpacity100ms = GetHintOpacity(tester);
        InExclusiveRange(0.0, hintOpacity50ms, hintOpacity100ms);
        tester.Pump(Ms(50));
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName = "duration from theme")]
    public void DurationFromTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        // Build once without focus.
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(labelText: LabelText, hintText: HintText),
            inputDecorationTheme: new InputDecorationThemeData(hintFadeDuration: Ms(120))));

        // Hint is not visible (opacity 0.0).
        Assert.Equal(0.0, GetHintOpacity(tester));

        // Focus the decorator to trigger the animation.
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            isFocused: true,
            decoration: new InputDecoration(labelText: LabelText, hintText: HintText),
            inputDecorationTheme: new InputDecorationThemeData(hintFadeDuration: Ms(120))));

        // The hint's opacity animates from 0.0 to 1.0.
        // The animation's duration is set to 120ms.
        tester.Pump(Ms(50));
        double hintOpacity50ms = GetHintOpacity(tester);
        InExclusiveRange(0.0, 1.0, hintOpacity50ms);
        tester.Pump(Ms(50));
        double hintOpacity100ms = GetHintOpacity(tester);
        InExclusiveRange(hintOpacity50ms, 1.0, hintOpacity100ms);
        tester.Pump(Ms(50));
        Assert.Equal(1.0, GetHintOpacity(tester));

        // Unfocus the decorator to trigger the reversed animation.
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(labelText: LabelText, hintText: HintText),
            inputDecorationTheme: new InputDecorationThemeData(hintFadeDuration: Ms(120))));

        // The hint's opacity animates from 1.0 to 0.0.
        // The animation's default duration is 20ms.
        tester.Pump(Ms(50));
        hintOpacity50ms = GetHintOpacity(tester);
        InExclusiveRange(0.0, 1.0, hintOpacity50ms);
        tester.Pump(Ms(50));
        hintOpacity100ms = GetHintOpacity(tester);
        InExclusiveRange(0.0, hintOpacity50ms, hintOpacity100ms);
        tester.Pump(Ms(50));
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [DebugOnlyFact(DisplayName = "InputDecorator throws Assertion Error when hint and hintText are provided")]
    public void InputDecoratorThrowsAssertionErrorWhenHintAndHintTextAreProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.Throws<AssertionError>(() =>
        {
            BuildInputDecorator(decoration: new InputDecoration(
                hintText: "Enter text here",
                hint: new Text("Enter text here", style: new TextStyle(FontSize: 20.0))));
        });
    }

    [Fact(DisplayName = "InputDecorator shows hint widget")]
    public void InputDecoratorShowsHintWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(hint: new Text("hint"))));
        Finds.OneWidget(Find.Text("hint"));
    }

    [Fact(DisplayName = "Material3 - InputDecoration hint hint style overflow works")]
    public void M3Hint_HintStyleOverflowWorks()
    {
        using FrameworkDartTester tester = CreateTester();
        string hintText = string.Concat(Enumerable.Repeat("hint text", 20));
        var hintStyle = new TextStyle(FontSize: 14.0, Overflow: TextOverflow.Fade);
        var decoration = new InputDecoration(hintText: hintText, hintStyle: hintStyle);

        tester.PumpWidget(BuildInputDecorator(decoration: decoration));
        tester.Pump(KTransitionDuration);

        Finder hintTextFinder = Find.Text(hintText);
        Text hintTextWidget = tester.Widget<Text>(hintTextFinder);
        Assert.Equal(decoration.HintStyle!.Overflow, hintTextWidget.Style!.Overflow);
    }

    [Fact(DisplayName = "Widget height collapses from hint height when maintainHintSize is false")]
    public void WidgetHeightCollapsesFromHintHeightWhenMaintainHintSizeIsFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        string hintText = string.Concat(Enumerable.Repeat("hint", 20));
        var decoration = new InputDecoration(hintText: hintText, hintMaxLines: 3, maintainHintSize: false);

        tester.PumpWidget(BuildInputDecorator(decoration: decoration));
        Assert.Equal(48.0, tester.GetSize(Find.ByType<InputDecorator>()).Height);
    }

    [Fact(DisplayName = "Widget height stays at hint height by default")]
    public void WidgetHeightStaysAtHintHeightByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        string hintText = string.Concat(Enumerable.Repeat("hint", 20));
        var decoration = new InputDecoration(hintMaxLines: 3, hintText: hintText);

        tester.PumpWidget(BuildInputDecorator(decoration: decoration));
        double hintHeight = tester.GetSize(Find.Text(hintText)).Height;
        double inputHeight = tester.GetSize(Find.ByType<InputDecorator>()).Height;
        Assert.Equal(hintHeight + 16.0, inputHeight);
    }

    [Fact(DisplayName = "hintFadeDuration applies to hint fade-out when maintainHintSize is false")]
    public void HintFadeDurationAppliesToHintFadeOutWhenMaintainHintSizeIsFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        var decoration = new InputDecoration(
            hintText: HintText,
            hintMaxLines: 3,
            hintFadeDuration: Ms(120),
            maintainHintSize: false);

        // Build once with empty content.
        tester.PumpWidget(BuildInputDecorator(isEmpty: true, decoration: decoration));

        // Hint is visible (opacity 1.0).
        Assert.Equal(1.0, GetHintOpacity(tester));

        // Rebuild with non-empty content.
        tester.PumpWidget(BuildInputDecorator(decoration: decoration));

        // The hint's opacity animates from 1.0 to 0.0.
        // The animation's default duration is 20ms.
        tester.Pump(Ms(50));
        double hintOpacity50ms = GetHintOpacity(tester);
        InExclusiveRange(0.0, 1.0, hintOpacity50ms);
        tester.Pump(Ms(50));
        double hintOpacity100ms = GetHintOpacity(tester);
        InExclusiveRange(0.0, hintOpacity50ms, hintOpacity100ms);
        tester.Pump(Ms(20));
        double hintOpacity120ms = GetHintOpacity(tester);
        Assert.Equal(0.0, hintOpacity120ms);
        tester.Pump(Ms(1));
        // The hintText replaced with SizeBox.
        Finds.Nothing(Find.Text(HintText));
    }

    [Fact(DisplayName = "Hint does not change position when maintainHintSize is false - LTR")]
    public void HintDoesNotChangePositionWhenMaintainHintSizeIsFalseLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(isEmpty: true, decoration: new InputDecoration(hintText: HintText)));
        double expectedHintLeft = GetHintRect(tester).Left;

        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(hintText: HintText, maintainHintSize: false)));
        Assert.Equal(expectedHintLeft, GetHintRect(tester).Left);
    }

    [Fact(DisplayName = "Hint does not change position when maintainHintSize is false - RTL")]
    public void HintDoesNotChangePositionWhenMaintainHintSizeIsFalseRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(hintText: HintText),
            textDirection: TextDirection.Rtl));
        double expectedHintRight = GetHintRect(tester).Right;

        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(hintText: HintText, maintainHintSize: false),
            textDirection: TextDirection.Rtl));
        Assert.Equal(expectedHintRight, GetHintRect(tester).Right);
    }

    private static readonly double TopPadding = 8.0;

    private static readonly double FloatingLabelHeight = 12.0;

    private static readonly double LabelInputGap = 4.0;

    private static readonly double InputHeight = 24.0;

    private static readonly double BottomPadding = 8.0;

    private static readonly double HelperGap = 4.0;

    private static readonly double HelperHeight = 16.0;

    private static readonly double ContainerHeight2 = TopPadding + FloatingLabelHeight + LabelInputGap + InputHeight
        + BottomPadding;

    private static readonly double FullHeight = ContainerHeight2 + HelperGap + HelperHeight;

    private static readonly double ErrorHeight = HelperHeight;

    private static readonly double HintHeight = InputHeight;

    private static readonly double HelperStartPadding = 16.0;

    private static readonly double CounterEndPadding = 16.0;

    [Fact(DisplayName = "for filled text field when field is enabled Helper and counter are correctly positioned")]
    public void ForFilledTextField_WhenFieldIsEnabled_HelperAndCounterAreCorrectlyPositioned()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            labelText: LabelText,
            helperText: HelperText,
            counterText: CounterText)));

        Assert.Equal(FullHeight, GetDecoratorRect(tester).Height);
        Assert.Equal(ContainerHeight2, GetBorderBottom(tester));
        Assert.Equal(ContainerHeight2 + HelperGap, GetHelperRect(tester).Top);
        Assert.Equal(HelperHeight, GetHelperRect(tester).Height);
        Assert.Equal(HelperStartPadding, GetHelperRect(tester).Left);
        Assert.Equal(ContainerHeight2 + HelperGap, GetCounterRect(tester).Top);
        Assert.Equal(HelperHeight, GetCounterRect(tester).Height);
        Assert.Equal(800 - CounterEndPadding, GetCounterRect(tester).Right);
    }

    [Fact(DisplayName = "for filled text field when field is enabled Helper and counter are correctly styled")]
    public void ForFilledTextField_WhenFieldIsEnabled_HelperAndCounterAreCorrectlyStyled()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            labelText: LabelText,
            helperText: HelperText,
            counterText: CounterText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        TextStyle expectedStyle = theme.TextTheme.BodySmall!.CopyWith(color: expectedColor);
        Assert.Equal(expectedStyle, GetHelperStyle(tester));
        Assert.Equal(expectedStyle, GetCounterStyle(tester));
    }

    [Fact(DisplayName = "for filled text field when field is disabled Helper and counter are correctly positioned")]
    public void ForFilledTextField_WhenFieldIsDisabled_HelperAndCounterAreCorrectlyPositioned()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            enabled: false,
            labelText: LabelText,
            helperText: HelperText,
            counterText: CounterText)));

        Assert.Equal(FullHeight, GetDecoratorRect(tester).Height);
        Assert.Equal(ContainerHeight2, GetBorderBottom(tester));
        Assert.Equal(ContainerHeight2 + HelperGap, GetHelperRect(tester).Top);
        Assert.Equal(HelperHeight, GetHelperRect(tester).Height);
        Assert.Equal(HelperStartPadding, GetHelperRect(tester).Left);
        Assert.Equal(ContainerHeight2 + HelperGap, GetCounterRect(tester).Top);
        Assert.Equal(HelperHeight, GetCounterRect(tester).Height);
        Assert.Equal(800 - CounterEndPadding, GetCounterRect(tester).Right);
    }

    [Fact(DisplayName = "for filled text field when field is disabled Helper and counter are correctly styled")]
    public void ForFilledTextField_WhenFieldIsDisabled_HelperAndCounterAreCorrectlyStyled()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            enabled: false,
            labelText: LabelText,
            helperText: HelperText,
            counterText: CounterText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Color expectedColor = theme.ColorScheme.OnSurface.WithOpacity(0.38);
        TextStyle expectedStyle = theme.TextTheme.BodySmall!.CopyWith(color: expectedColor);
        Assert.Equal(expectedStyle, GetHelperStyle(tester));
        Assert.Equal(expectedStyle, GetCounterStyle(tester));
    }

    [Fact(DisplayName = "for filled text field when field is hovered Helper and counter are correctly positioned")]
    public void ForFilledTextField_WhenFieldIsHovered_HelperAndCounterAreCorrectlyPositioned()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(
                filled: true,
                labelText: LabelText,
                helperText: HelperText,
                counterText: CounterText)));

        Assert.Equal(FullHeight, GetDecoratorRect(tester).Height);
        Assert.Equal(ContainerHeight2, GetBorderBottom(tester));
        Assert.Equal(ContainerHeight2 + HelperGap, GetHelperRect(tester).Top);
        Assert.Equal(HelperHeight, GetHelperRect(tester).Height);
        Assert.Equal(HelperStartPadding, GetHelperRect(tester).Left);
        Assert.Equal(ContainerHeight2 + HelperGap, GetCounterRect(tester).Top);
        Assert.Equal(HelperHeight, GetCounterRect(tester).Height);
        Assert.Equal(800 - CounterEndPadding, GetCounterRect(tester).Right);
    }

    [Fact(DisplayName = "for filled text field when field is hovered Helper and counter are correctly styled")]
    public void ForFilledTextField_WhenFieldIsHovered_HelperAndCounterAreCorrectlyStyled()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(
                filled: true,
                labelText: LabelText,
                helperText: HelperText,
                counterText: CounterText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        TextStyle expectedStyle = theme.TextTheme.BodySmall!.CopyWith(color: expectedColor);
        Assert.Equal(expectedStyle, GetHelperStyle(tester));
        Assert.Equal(expectedStyle, GetCounterStyle(tester));
    }

    [Fact(DisplayName = "for filled text field when field is focused Helper and counter are correctly positioned")]
    public void ForFilledTextField_WhenFieldIsFocused_HelperAndCounterAreCorrectlyPositioned()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(
                filled: true,
                labelText: LabelText,
                helperText: HelperText,
                counterText: CounterText)));

        Assert.Equal(FullHeight, GetDecoratorRect(tester).Height);
        Assert.Equal(ContainerHeight2, GetBorderBottom(tester));
        Assert.Equal(ContainerHeight2 + HelperGap, GetHelperRect(tester).Top);
        Assert.Equal(HelperHeight, GetHelperRect(tester).Height);
        Assert.Equal(HelperStartPadding, GetHelperRect(tester).Left);
        Assert.Equal(ContainerHeight2 + HelperGap, GetCounterRect(tester).Top);
        Assert.Equal(HelperHeight, GetCounterRect(tester).Height);
        Assert.Equal(800 - CounterEndPadding, GetCounterRect(tester).Right);
    }

    [Fact(DisplayName = "for filled text field when field is focused Helper and counter are correctly styled")]
    public void ForFilledTextField_WhenFieldIsFocused_HelperAndCounterAreCorrectlyStyled()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(
                filled: true,
                labelText: LabelText,
                helperText: HelperText,
                counterText: CounterText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        TextStyle expectedStyle = theme.TextTheme.BodySmall!.CopyWith(color: expectedColor);
        Assert.Equal(expectedStyle, GetHelperStyle(tester));
        Assert.Equal(expectedStyle, GetCounterStyle(tester));
    }

    [Fact(DisplayName =
        "for filled text field when field is in error Error and counter are visible, helper is not visible")]
    public void ForFilledTextField_WhenFieldIsInError_ErrorAndCounterAreVisibleHelperIsNotVisible()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(
                filled: true,
                labelText: LabelText,
                helperText: HelperText,
                counterText: CounterText,
                errorText: ErrorText)));

        Finds.OneWidget(FindError());
        Finds.OneWidget(FindCounter());
        Finds.Nothing(FindHelper());
    }

    [Fact(DisplayName = "for filled text field when field is in error Error and counter are correctly positioned")]
    public void ForFilledTextField_WhenFieldIsInError_ErrorAndCounterAreCorrectlyPositioned()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(
                filled: true,
                labelText: LabelText,
                helperText: HelperText,
                counterText: CounterText,
                errorText: ErrorText)));

        Assert.Equal(FullHeight, GetDecoratorRect(tester).Height);
        Assert.Equal(ContainerHeight2, GetBorderBottom(tester));
        Assert.Equal(ContainerHeight2 + HelperGap, GetErrorRect(tester).Top);
        Assert.Equal(ErrorHeight, GetErrorRect(tester).Height);
        Assert.Equal(HelperStartPadding, GetErrorRect(tester).Left);
        Assert.Equal(ContainerHeight2 + HelperGap, GetCounterRect(tester).Top);
        Assert.Equal(ErrorHeight, GetCounterRect(tester).Height);
        Assert.Equal(800 - CounterEndPadding, GetCounterRect(tester).Right);
    }

    [Fact(DisplayName = "for filled text field when field is in error Error and counter are correctly styled")]
    public void ForFilledTextField_WhenFieldIsInError_ErrorAndCounterAreCorrectlyStyled()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(
                filled: true,
                labelText: LabelText,
                helperText: HelperText,
                counterText: CounterText,
                errorText: ErrorText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Color expectedColor = theme.ColorScheme.Error;
        TextStyle expectedStyle = theme.TextTheme.BodySmall!.CopyWith(color: expectedColor);
        Assert.Equal(expectedStyle, GetErrorStyle(tester));
        Color expectedCounterColor = theme.ColorScheme.OnSurfaceVariant;
        TextStyle expectedCounterStyle = theme.TextTheme.BodySmall!.CopyWith(color: expectedCounterColor);
        Assert.Equal(expectedCounterStyle, GetCounterStyle(tester));
    }

    [Fact(DisplayName = "for outlined text field when field is enabled Helper and counter are correctly positioned")]
    public void ForOutlinedTextField_WhenFieldIsEnabled_HelperAndCounterAreCorrectlyPositioned()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            labelText: LabelText,
            helperText: HelperText,
            counterText: CounterText)));

        Assert.Equal(FullHeight, GetDecoratorRect(tester).Height);
        Assert.Equal(ContainerHeight2, GetBorderBottom(tester));
        Assert.Equal(ContainerHeight2 + HelperGap, GetHelperRect(tester).Top);
        Assert.Equal(HelperHeight, GetHelperRect(tester).Height);
        Assert.Equal(HelperStartPadding, GetHelperRect(tester).Left);
        Assert.Equal(ContainerHeight2 + HelperGap, GetCounterRect(tester).Top);
        Assert.Equal(HelperHeight, GetCounterRect(tester).Height);
        Assert.Equal(800 - CounterEndPadding, GetCounterRect(tester).Right);
    }

    [Fact(DisplayName = "for outlined text field when field is enabled Helper and counter are correctly styled")]
    public void ForOutlinedTextField_WhenFieldIsEnabled_HelperAndCounterAreCorrectlyStyled()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            labelText: LabelText,
            helperText: HelperText,
            counterText: CounterText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        TextStyle expectedStyle = theme.TextTheme.BodySmall!.CopyWith(color: expectedColor);
        Assert.Equal(expectedStyle, GetHelperStyle(tester));
        Assert.Equal(expectedStyle, GetCounterStyle(tester));
    }

    [Fact(DisplayName = "for outlined text field when field is disabled Helper and counter are correctly positioned")]
    public void ForOutlinedTextField_WhenFieldIsDisabled_HelperAndCounterAreCorrectlyPositioned()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            enabled: false,
            labelText: LabelText,
            helperText: HelperText,
            counterText: CounterText)));

        Assert.Equal(FullHeight, GetDecoratorRect(tester).Height);
        Assert.Equal(ContainerHeight2, GetBorderBottom(tester));
        Assert.Equal(ContainerHeight2 + HelperGap, GetHelperRect(tester).Top);
        Assert.Equal(HelperHeight, GetHelperRect(tester).Height);
        Assert.Equal(HelperStartPadding, GetHelperRect(tester).Left);
        Assert.Equal(ContainerHeight2 + HelperGap, GetCounterRect(tester).Top);
        Assert.Equal(HelperHeight, GetCounterRect(tester).Height);
        Assert.Equal(800 - CounterEndPadding, GetCounterRect(tester).Right);
    }

    [Fact(DisplayName = "for outlined text field when field is disabled Helper and counter are correctly styled")]
    public void ForOutlinedTextField_WhenFieldIsDisabled_HelperAndCounterAreCorrectlyStyled()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            enabled: false,
            labelText: LabelText,
            helperText: HelperText,
            counterText: CounterText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Color expectedColor = theme.ColorScheme.OnSurface.WithOpacity(0.38);
        TextStyle expectedStyle = theme.TextTheme.BodySmall!.CopyWith(color: expectedColor);
        Assert.Equal(expectedStyle, GetHelperStyle(tester));
        Assert.Equal(expectedStyle, GetCounterStyle(tester));
    }

    [Fact(DisplayName = "for outlined text field when field is hovered Helper and counter are correctly positioned")]
    public void ForOutlinedTextField_WhenFieldIsHovered_HelperAndCounterAreCorrectlyPositioned()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                helperText: HelperText,
                counterText: CounterText)));

        Assert.Equal(FullHeight, GetDecoratorRect(tester).Height);
        Assert.Equal(ContainerHeight2, GetBorderBottom(tester));
        Assert.Equal(ContainerHeight2 + HelperGap, GetHelperRect(tester).Top);
        Assert.Equal(HelperHeight, GetHelperRect(tester).Height);
        Assert.Equal(HelperStartPadding, GetHelperRect(tester).Left);
        Assert.Equal(ContainerHeight2 + HelperGap, GetCounterRect(tester).Top);
        Assert.Equal(HelperHeight, GetCounterRect(tester).Height);
        Assert.Equal(800 - CounterEndPadding, GetCounterRect(tester).Right);
    }

    [Fact(DisplayName = "for outlined text field when field is hovered Helper and counter are correctly styled")]
    public void ForOutlinedTextField_WhenFieldIsHovered_HelperAndCounterAreCorrectlyStyled()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                helperText: HelperText,
                counterText: CounterText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        TextStyle expectedStyle = theme.TextTheme.BodySmall!.CopyWith(color: expectedColor);
        Assert.Equal(expectedStyle, GetHelperStyle(tester));
        Assert.Equal(expectedStyle, GetCounterStyle(tester));
    }

    [Fact(DisplayName = "for outlined text field when field is focused Helper and counter are correctly positioned")]
    public void ForOutlinedTextField_WhenFieldIsFocused_HelperAndCounterAreCorrectlyPositioned()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                helperText: HelperText,
                counterText: CounterText)));

        Assert.Equal(FullHeight, GetDecoratorRect(tester).Height);
        Assert.Equal(ContainerHeight2, GetBorderBottom(tester));
        Assert.Equal(ContainerHeight2 + HelperGap, GetHelperRect(tester).Top);
        Assert.Equal(HelperHeight, GetHelperRect(tester).Height);
        Assert.Equal(HelperStartPadding, GetHelperRect(tester).Left);
        Assert.Equal(ContainerHeight2 + HelperGap, GetCounterRect(tester).Top);
        Assert.Equal(HelperHeight, GetCounterRect(tester).Height);
        Assert.Equal(800 - CounterEndPadding, GetCounterRect(tester).Right);
    }

    [Fact(DisplayName = "for outlined text field when field is focused Helper and counter are correctly styled")]
    public void ForOutlinedTextField_WhenFieldIsFocused_HelperAndCounterAreCorrectlyStyled()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                helperText: HelperText,
                counterText: CounterText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        TextStyle expectedStyle = theme.TextTheme.BodySmall!.CopyWith(color: expectedColor);
        Assert.Equal(expectedStyle, GetHelperStyle(tester));
        Assert.Equal(expectedStyle, GetCounterStyle(tester));
    }

    [Fact(DisplayName =
        "for outlined text field when field is in error Error and counter are visible, helper is not visible")]
    public void ForOutlinedTextField_WhenFieldIsInError_ErrorAndCounterAreVisibleHelperIsNotVisible()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                helperText: HelperText,
                counterText: CounterText,
                errorText: ErrorText)));

        Finds.Nothing(FindHelper());
        Finds.OneWidget(FindError());
        Finds.OneWidget(FindCounter());
    }

    [Fact(DisplayName = "for outlined text field when field is in error Error and counter are correctly positioned")]
    public void ForOutlinedTextField_WhenFieldIsInError_ErrorAndCounterAreCorrectlyPositioned()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                helperText: HelperText,
                counterText: CounterText,
                errorText: ErrorText)));

        Assert.Equal(FullHeight, GetDecoratorRect(tester).Height);
        Assert.Equal(ContainerHeight2, GetBorderBottom(tester));
        Assert.Equal(ContainerHeight2 + HelperGap, GetErrorRect(tester).Top);
        Assert.Equal(ErrorHeight, GetErrorRect(tester).Height);
        Assert.Equal(HelperStartPadding, GetErrorRect(tester).Left);
        Assert.Equal(ContainerHeight2 + HelperGap, GetCounterRect(tester).Top);
        Assert.Equal(ErrorHeight, GetCounterRect(tester).Height);
        Assert.Equal(800 - CounterEndPadding, GetCounterRect(tester).Right);
    }

    [Fact(DisplayName = "for outlined text field when field is in error Error and counter are correctly styled")]
    public void ForOutlinedTextField_WhenFieldIsInError_ErrorAndCounterAreCorrectlyStyled()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                helperText: HelperText,
                counterText: CounterText,
                errorText: ErrorText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Color expectedColor = theme.ColorScheme.Error;
        TextStyle expectedStyle = theme.TextTheme.BodySmall!.CopyWith(color: expectedColor);
        Assert.Equal(expectedStyle, GetErrorStyle(tester));
        Color expectedCounterColor = theme.ColorScheme.OnSurfaceVariant;
        TextStyle expectedCounterStyle = theme.TextTheme.BodySmall!.CopyWith(color: expectedCounterColor);
        Assert.Equal(expectedCounterStyle, GetCounterStyle(tester));
    }

    [Fact(DisplayName = "Error height grows to accommodate error text")]
    public void ErrorHeightGrowsToAccommodateErrorText()
    {
        using FrameworkDartTester tester = CreateTester();
        int maxLines = 3;
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            labelText: "label",
            errorText: ThreeLines,
            errorMaxLines: maxLines,
            filled: true)));

        Rect errorRect = tester.GetRect(Find.Text(ThreeLines));
        Near(ErrorHeight * maxLines, errorRect.Height, 0.25);
        Near(ContainerHeight2 + HelperGap + ErrorHeight * maxLines, GetDecoratorRect(tester).Height, 0.25);
    }

    [Fact(DisplayName = "Error height is correct when errorMaxLines is restricted")]
    public void ErrorHeightIsCorrectWhenErrorMaxLinesIsRestricted()
    {
        using FrameworkDartTester tester = CreateTester();
        int maxLines = 2;
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            labelText: "label",
            errorText: ThreeLines,
            errorMaxLines: maxLines,
            filled: true)));

        Rect errorRect = tester.GetRect(Find.Text(ThreeLines));
        Near(ErrorHeight * maxLines, errorRect.Height, 0.25);
        Near(ContainerHeight2 + HelperGap + ErrorHeight * maxLines, GetDecoratorRect(tester).Height, 0.25);
    }

    [Fact(DisplayName = "Error height is correct when errorMaxLines is bigger than the number of lines in errorText")]
    public void ErrorHeightIsCorrectWhenErrorMaxLinesIsBiggerThanTheNumberOfLinesInErrorText()
    {
        using FrameworkDartTester tester = CreateTester();
        int numberOfLines = 2;
        int maxLines = 3;
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            labelText: "label",
            errorText: TwoLines,
            errorMaxLines: maxLines,
            filled: true)));

        Rect errorRect = tester.GetRect(Find.Text(TwoLines));
        Near(ErrorHeight * numberOfLines, errorRect.Height, 0.25);
        Near(ContainerHeight2 + HelperGap + ErrorHeight * numberOfLines, GetDecoratorRect(tester).Height, 0.25);
    }

    [Fact(DisplayName = "Error height is not limited by default")]
    public void ErrorHeightIsNotLimitedByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        int numberOfLines = 3;
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            labelText: "label",
            errorText: ThreeLines,
            filled: true)));

        Rect errorRect = tester.GetRect(Find.Text(ThreeLines));
        Near(ErrorHeight * numberOfLines, errorRect.Height, 0.25);
        Near(ContainerHeight2 + HelperGap + ErrorHeight * numberOfLines, GetDecoratorRect(tester).Height, 0.25);
    }

    [Fact(DisplayName = "InputDecorationThemeData.hintMaxLines behaves as default value")]
    public void InputDecorationThemeDataHintMaxLinesBehavesAsDefaultValue()
    {
        using FrameworkDartTester tester = CreateTester();
        int numberOfLines = 2;
        tester.PumpWidget(BuildInputDecorator(
            inputDecorationTheme: new InputDecorationThemeData(hintMaxLines: numberOfLines),
            decoration: new InputDecoration(hintText: ThreeLines)));

        Rect hintRect = tester.GetRect(Find.Text(ThreeLines));
        Near(HintHeight * numberOfLines, hintRect.Height, 0.25);
        Near(TopPadding + HintHeight * numberOfLines + BottomPadding, GetDecoratorRect(tester).Height, 0.25);
    }

    [Fact(DisplayName = "InputDecoration hintMaxLines default expands with hintText")]
    public void InputDecorationHintMaxLinesDefaultExpandsWithHintText()
    {
        using FrameworkDartTester tester = CreateTester();
        int numberOfLines = 3;
        tester.PumpWidget(BuildInputDecorator(
            inputDecorationTheme: new InputDecorationThemeData(),
            decoration: new InputDecoration(hintText: ThreeLines)));

        Size hintSize = tester.GetSize(Find.ByType<InputDecorator>());
        Assert.Equal(TopPadding + HintHeight * numberOfLines + BottomPadding, hintSize.Height);
    }

    [Fact(DisplayName = "Helper height grows to accommodate helper text")]
    public void HelperHeightGrowsToAccommodateHelperText()
    {
        using FrameworkDartTester tester = CreateTester();
        int maxLines = 3;
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            labelText: "label",
            helperText: ThreeLines,
            helperMaxLines: maxLines,
            filled: true)));

        Rect helperRect = tester.GetRect(Find.Text(ThreeLines));
        Near(HelperHeight * maxLines, helperRect.Height, 0.25);
        Near(ContainerHeight2 + HelperGap + HelperHeight * maxLines, GetDecoratorRect(tester).Height, 0.25);
    }

    [Fact(DisplayName = "Helper height is correct when maxLines is restricted")]
    public void HelperHeightIsCorrectWhenMaxLinesIsRestricted()
    {
        using FrameworkDartTester tester = CreateTester();
        int maxLines = 2;
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            labelText: "label",
            helperText: ThreeLines,
            helperMaxLines: maxLines,
            filled: true)));

        Rect helperRect = tester.GetRect(Find.Text(ThreeLines));
        Near(HelperHeight * maxLines, helperRect.Height, 0.25);
        Near(ContainerHeight2 + HelperGap + HelperHeight * maxLines, GetDecoratorRect(tester).Height, 0.25);
    }

    [Fact(DisplayName =
        "Helper height is correct when helperMaxLines is bigger than the number of lines in helperText")]
    public void HelperHeightIsCorrectWhenHelperMaxLinesIsBiggerThanTheNumberOfLinesInHelperText()
    {
        using FrameworkDartTester tester = CreateTester();
        int numberOfLines = 2;
        int maxLines = 3;
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            labelText: "label",
            helperText: TwoLines,
            helperMaxLines: maxLines,
            filled: true)));

        Rect helperRect = tester.GetRect(Find.Text(TwoLines));
        Near(HelperHeight * numberOfLines, helperRect.Height, 0.25);
        Near(ContainerHeight2 + HelperGap + HelperHeight * numberOfLines, GetDecoratorRect(tester).Height, 0.25);
    }

    [Fact(DisplayName = "Helper height is not limited by default")]
    public void HelperHeightIsNotLimitedByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        int numberOfLines = 3;
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            labelText: "label",
            helperText: ThreeLines,
            filled: true)));

        Rect helperRect = tester.GetRect(Find.Text(ThreeLines));
        Near(HelperHeight * numberOfLines, helperRect.Height, 0.25);
        Near(ContainerHeight2 + HelperGap + HelperHeight * numberOfLines, GetDecoratorRect(tester).Height, 0.25);
    }

    [Fact(DisplayName = "Helper widget InputDecorator shows helper widget")]
    public void HelperWidget_InputDecoratorShowsHelperWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(helper: new Text(
            "helper",
            style: new TextStyle(FontSize: 20.0)))));

        Finds.OneWidget(Find.Text("helper"));
    }

    [DebugOnlyFact(DisplayName = "Helper widget InputDecorator throws when helper text and helper widget are provided")]
    public void HelperWidget_InputDecoratorThrowsWhenHelperTextAndHelperWidgetAreProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.Throws<AssertionError>(() =>
        {
            BuildInputDecorator(decoration: new InputDecoration(
                helperText: "helperText",
                helper: new Text("helper", style: new TextStyle(FontSize: 20.0))));
        });
    }

    [Fact(DisplayName = "Error widget InputDecorator shows error widget")]
    public void ErrorWidget_InputDecoratorShowsErrorWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(error: new Text(
            "error",
            style: new TextStyle(FontSize: 20.0)))));

        Finds.OneWidget(Find.Text("error"));
    }

    [DebugOnlyFact(DisplayName = "Error widget InputDecorator throws when error text and error widget are provided")]
    public void ErrorWidget_InputDecoratorThrowsWhenErrorTextAndErrorWidgetAreProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.Throws<AssertionError>(() =>
        {
            BuildInputDecorator(decoration: new InputDecoration(
                errorText: "errorText",
                error: new Text("error", style: new TextStyle(FontSize: 20.0))));
        });
    }

    // Regression test for https://github.com/flutter/flutter/issues/174784.
    [Fact(DisplayName = "InputDecorator error widget text style defaults to errorStyle")]
    public void InputDecoratorErrorWidgetTextStyleDefaultsToErrorStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(error: new Text(ErrorText))));

        Finds.OneWidget(FindError());
        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Color expectedColor = theme.ColorScheme.Error;
        TextStyle expectedStyle = theme.TextTheme.BodySmall!.CopyWith(color: expectedColor);
        Assert.Equal(expectedStyle, GetErrorStyle(tester));
    }

    [Fact(DisplayName =
        "Material3 - InputDecoration helper/counter/error InputDecorator with counter does not crash when "
        + "given a 0 size")]
    public void M3HelperCounterError_InputDecoratorWithCounterDoesNotCrashWhenGivenA0Size()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/129611
        tester.PumpWidget(new Center(child: SizedBox.Square(
            dimension: 0.0,
            child: BuildInputDecorator(decoration: new InputDecoration(
                contentPadding: EdgeInsetsDirectional.All(99),
                prefixIcon: new Focus(child: new Icon(Icons.Search)),
                counter: new Text("COUNTER"))))));
        tester.Pump(KTransitionDuration);

        Finds.OneWidget(Find.ByType<InputDecorator>());
        Assert.Equal(Size.Zero, tester.RenderObject<RenderBox>(Find.Text("COUNTER")).Size);
    }

    [Fact(DisplayName = "Material3 - InputDecoration constraints No InputDecorator constraints")]
    public void M3Constraints_NoInputDecoratorConstraints()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator());

        // Should fill the screen width and be default height.
        Assert.Equal(new Size(800, WidgetConstants.MinInteractiveDimension), GetDecoratorRect(tester).Size);
    }

    [Fact(DisplayName = "Material3 - InputDecoration constraints InputDecoratorThemeData constraints")]
    public void M3Constraints_InputDecoratorThemeDataConstraints()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(theme: new ThemeData(
            inputDecorationTheme: new InputDecorationThemeData(constraints: new BoxConstraints(
            MaxWidth: 300,
            MaxHeight: 40)))));

        // Theme settings should make it 300x40 pixels.
        Assert.Equal(new Size(300, 40), GetDecoratorRect(tester).Size);
    }

    [Fact(DisplayName = "Material3 - InputDecoration constraints InputDecorator constraints")]
    public void M3Constraints_InputDecoratorConstraints()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            theme: new ThemeData(inputDecorationTheme: new InputDecorationThemeData(constraints: new BoxConstraints(
                MaxWidth: 300,
                MaxHeight: 40))),
            decoration: new InputDecoration(constraints: new BoxConstraints(MaxWidth: 200, MaxHeight: 32))));

        // InputDecoration.constraints should override the theme. It should be
        // only 200x32 pixels.
        Assert.Equal(new Size(200, 32), GetDecoratorRect(tester).Size);
    }

    private static readonly IconData PrefixIcon = Icons.Search;

    private static readonly IconData SuffixIcon = Icons.CancelOutlined;

    private static Finder FindPrefixIcon()
    {
        return Find.ByIcon(PrefixIcon);
    }

    private static Rect GetPrefixIconRect(FrameworkDartTester tester)
    {
        return tester.GetRect(FindPrefixIcon());
    }

    private static Finder FindPrefixIconInnerRichText()
    {
        return Find.Descendant(of: FindPrefixIcon(), matching: Find.ByType<RichText>());
    }

    private static TextStyle GetPrefixIconStyle(FrameworkDartTester tester)
    {
        return tester.Widget<RichText>(FindPrefixIconInnerRichText()).Text.Style!;
    }

    private static Finder FindSuffixIcon()
    {
        return Find.ByIcon(SuffixIcon);
    }

    private static Rect GetSuffixIconRect(FrameworkDartTester tester)
    {
        return tester.GetRect(FindSuffixIcon());
    }

    private static Finder FindSuffixIconInnerRichText()
    {
        return Find.Descendant(of: FindSuffixIcon(), matching: Find.ByType<RichText>());
    }

    private static TextStyle GetSuffixIconStyle(FrameworkDartTester tester)
    {
        return tester.Widget<RichText>(FindSuffixIconInnerRichText()).Text.Style!;
    }

    [Fact(DisplayName = "prefixIcon is correctly positioned - LTR")]
    public void PrefixIconIsCorrectlyPositionedLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            labelText: LabelText,
            prefixIcon: new Icon(PrefixIcon))));

        // By default, the prefix icon is rendered inside a 48x48 constrained box.
        Assert.Equal(new Size(48.0, 48.0), GetPrefixIconRect(tester).Size);
        // The icon size is 24 per Material 3 spec.
        Assert.Equal(24.0, GetPrefixIconStyle(tester).FontSize);
        // Prefix icon is vertically centered inside the container.
        Assert.Equal(GetContainerRect(tester).Center.Dy, GetPrefixIconRect(tester).Center.Dy);
        // Left padding is 12 per Material 3 spec.
        Assert.Equal(12.0, tester.GetRect(FindPrefixIconInnerRichText()).Left);
        // Check the padding between the prefix icon and the input.
        // The gap between the icon and the input should be 16 based on M3 specification.
        Assert.Equal(16.0, GetInputRect(tester).Left - tester.GetRect(FindPrefixIconInnerRichText()).Right);
    }

    [Fact(DisplayName = "prefixIcon is correctly positioned - RTL")]
    public void PrefixIconIsCorrectlyPositionedRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            textDirection: TextDirection.Rtl,
            decoration: new InputDecoration(filled: true, labelText: LabelText, prefixIcon: new Icon(PrefixIcon))));

        // By default, the prefix icon is rendered inside a 48x48 constrained box.
        Assert.Equal(new Size(48.0, 48.0), GetPrefixIconRect(tester).Size);
        // The icon size is 24 per Material 3 spec.
        Assert.Equal(24.0, GetPrefixIconStyle(tester).FontSize);
        // Prefix icon is vertically centered inside the container.
        Assert.Equal(GetContainerRect(tester).Center.Dy, GetPrefixIconRect(tester).Center.Dy);
        // Right padding is 12 per Material 3 spec.
        Assert.Equal(12.0, GetDecoratorRect(tester).Right - tester.GetRect(FindPrefixIconInnerRichText()).Right);
        // Check the padding between the prefix icon and the input.
        // The gap between the icon and the input should be 16 based on M3 specification.
        Assert.Equal(16.0, tester.GetRect(FindPrefixIconInnerRichText()).Left - GetInputRect(tester).Right);
    }

    [Fact(DisplayName = "for filled text field when field is enabled prefixIcon has correct color")]
    public void ForFilledTextField_WhenFieldIsEnabled_PrefixIconHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            labelText: LabelText,
            prefixIcon: new Icon(PrefixIcon))));

        ThemeData theme = Theme.Of(tester.Element(FindPrefixIcon()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        Assert.Equal(expectedColor, GetPrefixIconStyle(tester).Color);
    }

    [Fact(DisplayName = "suffixIcon is correctly positioned - LTR")]
    public void SuffixIconIsCorrectlyPositionedLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            labelText: LabelText,
            suffixIcon: new Icon(SuffixIcon))));

        // By default, the suffix icon is rendered inside a 48x48 constrained box.
        Assert.Equal(new Size(48.0, 48.0), GetSuffixIconRect(tester).Size);
        // The icon size is 24 per Material 3 spec.
        Assert.Equal(24.0, GetSuffixIconStyle(tester).FontSize);
        // Suffix icon is vertically centered inside the container.
        Assert.Equal(GetContainerRect(tester).Center.Dy, GetSuffixIconRect(tester).Center.Dy);
        // Right padding is 12 per Material 3 spec.
        Assert.Equal(12.0, GetDecoratorRect(tester).Right - tester.GetRect(FindSuffixIconInnerRichText()).Right);
        // Check the padding between the suffix icon and the input.
        // The gap between the icon and the input should be 16 based on M3 specification.
        Assert.Equal(16.0, tester.GetRect(FindSuffixIconInnerRichText()).Left - GetInputRect(tester).Right);
    }

    [Fact(DisplayName = "suffixIcon is correctly positioned - RTL")]
    public void SuffixIconIsCorrectlyPositionedRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            textDirection: TextDirection.Rtl,
            decoration: new InputDecoration(filled: true, labelText: LabelText, suffixIcon: new Icon(SuffixIcon))));

        // By default, the suffix icon is rendered inside a 48x48 constrained box.
        Assert.Equal(new Size(48.0, 48.0), GetSuffixIconRect(tester).Size);
        // The icon size is 24 per Material 3 spec.
        Assert.Equal(24.0, GetSuffixIconStyle(tester).FontSize);
        // Suffix icon is vertically centered inside the container.
        Assert.Equal(GetContainerRect(tester).Center.Dy, GetSuffixIconRect(tester).Center.Dy);
        // Left padding is 12 per Material 3 spec.
        Assert.Equal(12.0, tester.GetRect(FindSuffixIconInnerRichText()).Left);
        // Check the padding between the suffix icon and the input.
        // The gap between the icon and the input should be 16 based on M3 specification.
        Assert.Equal(16.0, GetInputRect(tester).Left - tester.GetRect(FindSuffixIconInnerRichText()).Right);
    }

    [Fact(DisplayName = "for filled text field when field is enabled suffixIcon has correct color")]
    public void ForFilledTextField_WhenFieldIsEnabled_SuffixIconHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            labelText: LabelText,
            suffixIcon: new Icon(SuffixIcon))));

        ThemeData theme = Theme.Of(tester.Element(FindSuffixIcon()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        Assert.Equal(expectedColor, GetSuffixIconStyle(tester).Color);
    }

    [Fact(DisplayName = "for filled text field when field is disabled prefixIcon is correctly positioned")]
    public void ForFilledTextField_WhenFieldIsDisabled_PrefixIconIsCorrectlyPositioned()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            enabled: false,
            prefixIcon: new Icon(PrefixIcon),
            labelText: LabelText)));

        // By default, the prefix icon is rendered inside a 48x48 constrained box.
        Assert.Equal(new Size(48.0, 48.0), GetPrefixIconRect(tester).Size);
        // The icon size is 24 per Material 3 spec.
        Assert.Equal(24.0, GetPrefixIconStyle(tester).FontSize);
        // Prefix icon is vertically centered inside the container.
        Assert.Equal(GetContainerRect(tester).Center.Dy, GetPrefixIconRect(tester).Center.Dy);
        // Left padding is 12 per Material 3 spec.
        Assert.Equal(12.0, tester.GetRect(FindPrefixIconInnerRichText()).Left);
        // Check the padding between the prefix icon and the input.
        // The gap between the icon and the input should be 16 based on M3 specification.
        Assert.Equal(16.0, GetInputRect(tester).Left - tester.GetRect(FindPrefixIconInnerRichText()).Right);
    }

    [Fact(DisplayName = "for filled text field when field is disabled prefixIcon has correct color")]
    public void ForFilledTextField_WhenFieldIsDisabled_PrefixIconHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            enabled: false,
            labelText: LabelText,
            prefixIcon: new Icon(PrefixIcon))));

        ThemeData theme = Theme.Of(tester.Element(FindPrefixIcon()));
        Color expectedColor = theme.ColorScheme.OnSurface.WithOpacity(0.38);
        Assert.Equal(expectedColor, GetPrefixIconStyle(tester).Color);
    }

    [Fact(DisplayName = "for filled text field when field is disabled suffixIcon is correctly positioned")]
    public void ForFilledTextField_WhenFieldIsDisabled_SuffixIconIsCorrectlyPositioned()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            enabled: false,
            labelText: LabelText,
            suffixIcon: new Icon(SuffixIcon))));

        // By default, the suffix icon is rendered inside a 48x48 constrained box.
        Assert.Equal(new Size(48.0, 48.0), GetSuffixIconRect(tester).Size);
        // The icon size is 24 per Material 3 spec.
        Assert.Equal(24.0, GetSuffixIconStyle(tester).FontSize);
        // Suffix icon is vertically centered inside the container.
        Assert.Equal(GetContainerRect(tester).Center.Dy, GetSuffixIconRect(tester).Center.Dy);
        // Right padding is 12 per Material 3 spec.
        Assert.Equal(12.0, GetDecoratorRect(tester).Right - tester.GetRect(FindSuffixIconInnerRichText()).Right);
        // Check the padding between the suffix icon and the input.
        // The gap between the icon and the input should be 16 based on M3 specification.
        Assert.Equal(16.0, tester.GetRect(FindSuffixIconInnerRichText()).Left - GetInputRect(tester).Right);
    }

    [Fact(DisplayName = "for filled text field when field is disabled suffixIcon has correct color")]
    public void ForFilledTextField_WhenFieldIsDisabled_SuffixIconHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            enabled: false,
            labelText: LabelText,
            suffixIcon: new Icon(SuffixIcon))));

        ThemeData theme = Theme.Of(tester.Element(FindSuffixIcon()));
        Color expectedColor = theme.ColorScheme.OnSurface.WithOpacity(0.38);
        Assert.Equal(expectedColor, GetSuffixIconStyle(tester).Color);
    }

    [Fact(DisplayName = "for filled text field when field is hovered prefixIcon is correctly positioned")]
    public void ForFilledTextField_WhenFieldIsHovered_PrefixIconIsCorrectlyPositioned()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(filled: true, labelText: LabelText, prefixIcon: new Icon(PrefixIcon))));

        // By default, the prefix icon is rendered inside a 48x48 constrained box.
        Assert.Equal(new Size(48.0, 48.0), GetPrefixIconRect(tester).Size);
        // The icon size is 24 per Material 3 spec.
        Assert.Equal(24.0, GetPrefixIconStyle(tester).FontSize);
        // Prefix icon is vertically centered inside the container.
        Assert.Equal(GetContainerRect(tester).Center.Dy, GetPrefixIconRect(tester).Center.Dy);
        // Left padding is 12 per Material 3 spec.
        Assert.Equal(12.0, tester.GetRect(FindPrefixIconInnerRichText()).Left);
        // Check the padding between the prefix icon and the input.
        // The gap between the icon and the input should be 16 based on M3 specification.
        Assert.Equal(16.0, GetInputRect(tester).Left - tester.GetRect(FindPrefixIconInnerRichText()).Right);
    }

    [Fact(DisplayName = "for filled text field when field is hovered prefixIcon has correct color")]
    public void ForFilledTextField_WhenFieldIsHovered_PrefixIconHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(filled: true, labelText: LabelText, prefixIcon: new Icon(PrefixIcon))));

        ThemeData theme = Theme.Of(tester.Element(FindPrefixIcon()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        Assert.Equal(expectedColor, GetPrefixIconStyle(tester).Color);
    }

    [Fact(DisplayName = "for filled text field when field is hovered suffixIcon is correctly positioned")]
    public void ForFilledTextField_WhenFieldIsHovered_SuffixIconIsCorrectlyPositioned()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(filled: true, labelText: LabelText, suffixIcon: new Icon(SuffixIcon))));

        // By default, the suffix icon is rendered inside a 48x48 constrained box.
        Assert.Equal(new Size(48.0, 48.0), GetSuffixIconRect(tester).Size);
        // The icon size is 24 per Material 3 spec.
        Assert.Equal(24.0, GetSuffixIconStyle(tester).FontSize);
        // Suffix icon is vertically centered inside the container.
        Assert.Equal(GetContainerRect(tester).Center.Dy, GetSuffixIconRect(tester).Center.Dy);
        // Right padding is 12 per Material 3 spec.
        Assert.Equal(12.0, GetDecoratorRect(tester).Right - tester.GetRect(FindSuffixIconInnerRichText()).Right);
        // Check the padding between the suffix icon and the input.
        // The gap between the icon and the input should be 16 based on M3 specification.
        Assert.Equal(16.0, tester.GetRect(FindSuffixIconInnerRichText()).Left - GetInputRect(tester).Right);
    }

    [Fact(DisplayName = "for filled text field when field is hovered suffixIcon has correct color")]
    public void ForFilledTextField_WhenFieldIsHovered_SuffixIconHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(filled: true, labelText: LabelText, suffixIcon: new Icon(SuffixIcon))));

        ThemeData theme = Theme.Of(tester.Element(FindSuffixIcon()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        Assert.Equal(expectedColor, GetSuffixIconStyle(tester).Color);
    }

    [Fact(DisplayName = "for filled text field when field is focused prefixIcon is correctly positioned")]
    public void ForFilledTextField_WhenFieldIsFocused_PrefixIconIsCorrectlyPositioned()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(filled: true, labelText: LabelText, prefixIcon: new Icon(PrefixIcon))));

        // By default, the prefix icon is rendered inside a 48x48 constrained box.
        Assert.Equal(new Size(48.0, 48.0), GetPrefixIconRect(tester).Size);
        // The icon size is 24 per Material 3 spec.
        Assert.Equal(24.0, GetPrefixIconStyle(tester).FontSize);
        // Prefix icon is vertically centered inside the container.
        Assert.Equal(GetContainerRect(tester).Center.Dy, GetPrefixIconRect(tester).Center.Dy);
        // Left padding is 12 per Material 3 spec.
        Assert.Equal(12.0, tester.GetRect(FindPrefixIconInnerRichText()).Left);
        // Check the padding between the prefix icon and the input.
        // The gap between the icon and the input should be 16 based on M3 specification.
        Assert.Equal(16.0, GetInputRect(tester).Left - tester.GetRect(FindPrefixIconInnerRichText()).Right);
    }

    [Fact(DisplayName = "for filled text field when field is focused prefixIcon has correct color")]
    public void ForFilledTextField_WhenFieldIsFocused_PrefixIconHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(filled: true, labelText: LabelText, prefixIcon: new Icon(PrefixIcon))));

        ThemeData theme = Theme.Of(tester.Element(FindPrefixIcon()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        Assert.Equal(expectedColor, GetPrefixIconStyle(tester).Color);
    }

    [Fact(DisplayName = "for filled text field when field is focused suffixIcon is correctly positioned")]
    public void ForFilledTextField_WhenFieldIsFocused_SuffixIconIsCorrectlyPositioned()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(filled: true, labelText: LabelText, suffixIcon: new Icon(SuffixIcon))));

        // By default, the suffix icon is rendered inside a 48x48 constrained box.
        Assert.Equal(new Size(48.0, 48.0), GetSuffixIconRect(tester).Size);
        // The icon size is 24 per Material 3 spec.
        Assert.Equal(24.0, GetSuffixIconStyle(tester).FontSize);
        // Suffix icon is vertically centered inside the container.
        Assert.Equal(GetContainerRect(tester).Center.Dy, GetSuffixIconRect(tester).Center.Dy);
        // Right padding is 12 per Material 3 spec.
        Assert.Equal(12.0, GetDecoratorRect(tester).Right - tester.GetRect(FindSuffixIconInnerRichText()).Right);
        // Check the padding between the suffix icon and the input.
        // The gap between the icon and the input should be 16 based on M3 specification.
        Assert.Equal(16.0, tester.GetRect(FindSuffixIconInnerRichText()).Left - GetInputRect(tester).Right);
    }

    [Fact(DisplayName = "for filled text field when field is focused suffixIcon has correct color")]
    public void ForFilledTextField_WhenFieldIsFocused_SuffixIconHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(filled: true, labelText: LabelText, suffixIcon: new Icon(SuffixIcon))));

        ThemeData theme = Theme.Of(tester.Element(FindSuffixIcon()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        Assert.Equal(expectedColor, GetSuffixIconStyle(tester).Color);
    }

    [Fact(DisplayName = "for filled text field when field is in error prefixIcon is correctly positioned")]
    public void ForFilledTextField_WhenFieldIsInError_PrefixIconIsCorrectlyPositioned()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            labelText: LabelText,
            errorText: ErrorText,
            prefixIcon: new Icon(PrefixIcon))));

        // By default, the prefix icon is rendered inside a 48x48 constrained box.
        Assert.Equal(new Size(48.0, 48.0), GetPrefixIconRect(tester).Size);
        // The icon size is 24 per Material 3 spec.
        Assert.Equal(24.0, GetPrefixIconStyle(tester).FontSize);
        // Suffix icon is vertically centered inside the container.
        Assert.Equal(GetContainerRect(tester).Center.Dy, GetPrefixIconRect(tester).Center.Dy);
        // Left padding is 12 per Material 3 spec.
        Assert.Equal(12.0, tester.GetRect(FindPrefixIconInnerRichText()).Left);
        // Check the padding between the prefix icon and the input.
        // The gap between the icon and the input should be 16 based on M3 specification.
        Assert.Equal(16.0, GetInputRect(tester).Left - tester.GetRect(FindPrefixIconInnerRichText()).Right);
    }

    [Fact(DisplayName = "for filled text field when field is in error prefixIcon has correct color")]
    public void ForFilledTextField_WhenFieldIsInError_PrefixIconHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            labelText: LabelText,
            errorText: ErrorText,
            prefixIcon: new Icon(PrefixIcon))));

        ThemeData theme = Theme.Of(tester.Element(FindPrefixIcon()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        Assert.Equal(expectedColor, GetPrefixIconStyle(tester).Color);
    }

    [Fact(DisplayName = "for filled text field when field is in error prefixIcon has correct color when hovered")]
    public void ForFilledTextField_WhenFieldIsInError_PrefixIconHasCorrectColorWhenHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(
                filled: true,
                labelText: LabelText,
                errorText: ErrorText,
                prefixIcon: new Icon(PrefixIcon))));

        ThemeData theme = Theme.Of(tester.Element(FindPrefixIcon()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        Assert.Equal(expectedColor, GetPrefixIconStyle(tester).Color);
    }

    [Fact(DisplayName = "for filled text field when field is in error suffixIcon is correctly positioned")]
    public void ForFilledTextField_WhenFieldIsInError_SuffixIconIsCorrectlyPositioned()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            labelText: LabelText,
            errorText: ErrorText,
            suffixIcon: new Icon(SuffixIcon))));

        // By default, the suffix icon is rendered inside a 48x48 constrained box.
        Assert.Equal(new Size(48.0, 48.0), GetSuffixIconRect(tester).Size);
        // The icon size is 24 per Material 3 spec.
        Assert.Equal(24.0, GetSuffixIconStyle(tester).FontSize);
        // Suffix icon is vertically centered inside the container.
        Assert.Equal(GetContainerRect(tester).Center.Dy, GetSuffixIconRect(tester).Center.Dy);
        // Right padding is 12 per Material 3 spec.
        Assert.Equal(12.0, GetDecoratorRect(tester).Right - tester.GetRect(FindSuffixIconInnerRichText()).Right);
        // Check the padding between the suffix icon and the input.
        // The gap between the icon and the input should be 16 based on M3 specification.
        Assert.Equal(16.0, tester.GetRect(FindSuffixIconInnerRichText()).Left - GetInputRect(tester).Right);
    }

    [Fact(DisplayName = "for filled text field when field is in error suffixIcon has correct color")]
    public void ForFilledTextField_WhenFieldIsInError_SuffixIconHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            labelText: LabelText,
            errorText: ErrorText,
            suffixIcon: new Icon(SuffixIcon))));

        ThemeData theme = Theme.Of(tester.Element(FindSuffixIcon()));
        Color expectedColor = theme.ColorScheme.Error;
        Assert.Equal(expectedColor, GetSuffixIconStyle(tester).Color);
    }

    [Fact(DisplayName = "for filled text field when field is in error suffixIcon has correct color when hovered")]
    public void ForFilledTextField_WhenFieldIsInError_SuffixIconHasCorrectColorWhenHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(
                filled: true,
                labelText: LabelText,
                errorText: ErrorText,
                suffixIcon: new Icon(SuffixIcon))));

        ThemeData theme = Theme.Of(tester.Element(FindSuffixIcon()));
        Color expectedColor = theme.ColorScheme.OnErrorContainer;
        Assert.Equal(expectedColor, GetSuffixIconStyle(tester).Color);
    }

    [Fact(DisplayName = "for outlined text field when field is enabled prefixIcon is correctly positioned")]
    public void ForOutlinedTextField_WhenFieldIsEnabled_PrefixIconIsCorrectlyPositioned()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            labelText: LabelText,
            prefixIcon: new Icon(PrefixIcon))));

        // By default, the prefix icon is rendered inside a 48x48 constrained box.
        Assert.Equal(new Size(48.0, 48.0), GetPrefixIconRect(tester).Size);
        // The icon size is 24 per Material 3 spec.
        Assert.Equal(24.0, GetPrefixIconStyle(tester).FontSize);
        // Prefix icon is vertically centered inside the container.
        Assert.Equal(GetContainerRect(tester).Center.Dy, GetPrefixIconRect(tester).Center.Dy);
        // Left padding is 12 per Material 3 spec.
        Assert.Equal(12.0, tester.GetRect(FindPrefixIconInnerRichText()).Left);
        // Check the padding between the prefix icon and the input.
        // The gap between the icon and the input should be 16 based on M3 specification.
        Assert.Equal(16.0, GetInputRect(tester).Left - tester.GetRect(FindPrefixIconInnerRichText()).Right);
    }

    [Fact(DisplayName = "for outlined text field when field is enabled prefixIcon has correct color")]
    public void ForOutlinedTextField_WhenFieldIsEnabled_PrefixIconHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            labelText: LabelText,
            prefixIcon: new Icon(PrefixIcon))));

        ThemeData theme = Theme.Of(tester.Element(FindPrefixIcon()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        Assert.Equal(expectedColor, GetPrefixIconStyle(tester).Color);
    }

    [Fact(DisplayName = "for outlined text field when field is enabled suffixIcon is correctly positioned")]
    public void ForOutlinedTextField_WhenFieldIsEnabled_SuffixIconIsCorrectlyPositioned()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            labelText: LabelText,
            suffixIcon: new Icon(SuffixIcon))));

        // By default, the suffix icon is rendered inside a 48x48 constrained box.
        Assert.Equal(new Size(48.0, 48.0), GetSuffixIconRect(tester).Size);
        // The icon size is 24 per Material 3 spec.
        Assert.Equal(24.0, GetSuffixIconStyle(tester).FontSize);
        // Suffix icon is vertically centered inside the container.
        Assert.Equal(GetContainerRect(tester).Center.Dy, GetSuffixIconRect(tester).Center.Dy);
        // Right padding is 12 per Material 3 spec.
        Assert.Equal(12.0, GetDecoratorRect(tester).Right - tester.GetRect(FindSuffixIconInnerRichText()).Right);
        // Check the padding between the suffix icon and the input.
        // The gap between the icon and the input should be 16 based on M3 specification.
        Assert.Equal(16.0, tester.GetRect(FindSuffixIconInnerRichText()).Left - GetInputRect(tester).Right);
    }

    [Fact(DisplayName = "for outlined text field when field is enabled suffixIcon has correct color")]
    public void ForOutlinedTextField_WhenFieldIsEnabled_SuffixIconHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            labelText: LabelText,
            suffixIcon: new Icon(SuffixIcon))));

        ThemeData theme = Theme.Of(tester.Element(FindSuffixIcon()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        Assert.Equal(expectedColor, GetSuffixIconStyle(tester).Color);
    }

    [Fact(DisplayName = "for outlined text field when field is disabled prefixIcon is correctly positioned")]
    public void ForOutlinedTextField_WhenFieldIsDisabled_PrefixIconIsCorrectlyPositioned()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            enabled: false,
            prefixIcon: new Icon(PrefixIcon),
            labelText: LabelText)));

        // By default, the prefix icon is rendered inside a 48x48 constrained box.
        Assert.Equal(new Size(48.0, 48.0), GetPrefixIconRect(tester).Size);
        // The icon size is 24 per Material 3 spec.
        Assert.Equal(24.0, GetPrefixIconStyle(tester).FontSize);
        // Prefix icon is vertically centered inside the container.
        Assert.Equal(GetContainerRect(tester).Center.Dy, GetPrefixIconRect(tester).Center.Dy);
        // Left padding is 12 per Material 3 spec.
        Assert.Equal(12.0, tester.GetRect(FindPrefixIconInnerRichText()).Left);
        // Check the padding between the prefix icon and the input.
        // The gap between the icon and the input should be 16 based on M3 specification.
        Assert.Equal(16.0, GetInputRect(tester).Left - tester.GetRect(FindPrefixIconInnerRichText()).Right);
    }

    [Fact(DisplayName = "for outlined text field when field is disabled prefixIcon has correct color")]
    public void ForOutlinedTextField_WhenFieldIsDisabled_PrefixIconHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            enabled: false,
            labelText: LabelText,
            prefixIcon: new Icon(PrefixIcon))));

        ThemeData theme = Theme.Of(tester.Element(FindPrefixIcon()));
        Color expectedColor = theme.ColorScheme.OnSurface.WithOpacity(0.38);
        Assert.Equal(expectedColor, GetPrefixIconStyle(tester).Color);
    }

    [Fact(DisplayName = "for outlined text field when field is disabled suffixIcon is correctly positioned")]
    public void ForOutlinedTextField_WhenFieldIsDisabled_SuffixIconIsCorrectlyPositioned()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            enabled: false,
            labelText: LabelText,
            suffixIcon: new Icon(SuffixIcon))));

        // By default, the suffix icon is rendered inside a 48x48 constrained box.
        Assert.Equal(new Size(48.0, 48.0), GetSuffixIconRect(tester).Size);
        // The icon size is 24 per Material 3 spec.
        Assert.Equal(24.0, GetSuffixIconStyle(tester).FontSize);
        // Suffix icon is vertically centered inside the container.
        Assert.Equal(GetContainerRect(tester).Center.Dy, GetSuffixIconRect(tester).Center.Dy);
        // Right padding is 12 per Material 3 spec.
        Assert.Equal(12.0, GetDecoratorRect(tester).Right - tester.GetRect(FindSuffixIconInnerRichText()).Right);
        // Check the padding between the suffix icon and the input.
        // The gap between the icon and the input should be 16 based on M3 specification.
        Assert.Equal(16.0, tester.GetRect(FindSuffixIconInnerRichText()).Left - GetInputRect(tester).Right);
    }

    [Fact(DisplayName = "for outlined text field when field is disabled suffixIcon has correct color")]
    public void ForOutlinedTextField_WhenFieldIsDisabled_SuffixIconHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            enabled: false,
            labelText: LabelText,
            suffixIcon: new Icon(SuffixIcon))));

        ThemeData theme = Theme.Of(tester.Element(FindSuffixIcon()));
        Color expectedColor = theme.ColorScheme.OnSurface.WithOpacity(0.38);
        Assert.Equal(expectedColor, GetSuffixIconStyle(tester).Color);
    }

    [Fact(DisplayName = "for outlined text field when field is hovered prefixIcon is correctly positioned")]
    public void ForOutlinedTextField_WhenFieldIsHovered_PrefixIconIsCorrectlyPositioned()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                prefixIcon: new Icon(PrefixIcon))));

        // By default, the prefix icon is rendered inside a 48x48 constrained box.
        Assert.Equal(new Size(48.0, 48.0), GetPrefixIconRect(tester).Size);
        // The icon size is 24 per Material 3 spec.
        Assert.Equal(24.0, GetPrefixIconStyle(tester).FontSize);
        // Prefix icon is vertically centered inside the container.
        Assert.Equal(GetContainerRect(tester).Center.Dy, GetPrefixIconRect(tester).Center.Dy);
        // Left padding is 12 per Material 3 spec.
        Assert.Equal(12.0, tester.GetRect(FindPrefixIconInnerRichText()).Left);
        // Check the padding between the prefix icon and the input.
        // The gap between the icon and the input should be 16 based on M3 specification.
        Assert.Equal(16.0, GetInputRect(tester).Left - tester.GetRect(FindPrefixIconInnerRichText()).Right);
    }

    [Fact(DisplayName = "for outlined text field when field is hovered prefixIcon has correct color")]
    public void ForOutlinedTextField_WhenFieldIsHovered_PrefixIconHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                prefixIcon: new Icon(PrefixIcon))));

        ThemeData theme = Theme.Of(tester.Element(FindPrefixIcon()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        Assert.Equal(expectedColor, GetPrefixIconStyle(tester).Color);
    }

    [Fact(DisplayName = "for outlined text field when field is hovered suffixIcon is correctly positioned")]
    public void ForOutlinedTextField_WhenFieldIsHovered_SuffixIconIsCorrectlyPositioned()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                suffixIcon: new Icon(SuffixIcon))));

        // By default, the suffix icon is rendered inside a 48x48 constrained box.
        Assert.Equal(new Size(48.0, 48.0), GetSuffixIconRect(tester).Size);
        // The icon size is 24 per Material 3 spec.
        Assert.Equal(24.0, GetSuffixIconStyle(tester).FontSize);
        // Suffix icon is vertically centered inside the container.
        Assert.Equal(GetContainerRect(tester).Center.Dy, GetSuffixIconRect(tester).Center.Dy);
        // Right padding is 12 per Material 3 spec.
        Assert.Equal(12.0, GetDecoratorRect(tester).Right - tester.GetRect(FindSuffixIconInnerRichText()).Right);
        // Check the padding between the suffix icon and the input.
        // The gap between the icon and the input should be 16 based on M3 specification.
        Assert.Equal(16.0, tester.GetRect(FindSuffixIconInnerRichText()).Left - GetInputRect(tester).Right);
    }

    [Fact(DisplayName = "for outlined text field when field is hovered suffixIcon has correct color")]
    public void ForOutlinedTextField_WhenFieldIsHovered_SuffixIconHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                suffixIcon: new Icon(SuffixIcon))));

        ThemeData theme = Theme.Of(tester.Element(FindSuffixIcon()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        Assert.Equal(expectedColor, GetSuffixIconStyle(tester).Color);
    }

    [Fact(DisplayName = "for outlined text field when field is focused prefixIcon is correctly positioned")]
    public void ForOutlinedTextField_WhenFieldIsFocused_PrefixIconIsCorrectlyPositioned()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                prefixIcon: new Icon(PrefixIcon))));

        // By default, the prefix icon is rendered inside a 48x48 constrained box.
        Assert.Equal(new Size(48.0, 48.0), GetPrefixIconRect(tester).Size);
        // The icon size is 24 per Material 3 spec.
        Assert.Equal(24.0, GetPrefixIconStyle(tester).FontSize);
        // Prefix icon is vertically centered inside the container.
        Assert.Equal(GetContainerRect(tester).Center.Dy, GetPrefixIconRect(tester).Center.Dy);
        // Left padding is 12 per Material 3 spec.
        Assert.Equal(12.0, tester.GetRect(FindPrefixIconInnerRichText()).Left);
        // Check the padding between the prefix icon and the input.
        // The gap between the icon and the input should be 16 based on M3 specification.
        Assert.Equal(16.0, GetInputRect(tester).Left - tester.GetRect(FindPrefixIconInnerRichText()).Right);
    }

    [Fact(DisplayName = "for outlined text field when field is focused prefixIcon has correct color")]
    public void ForOutlinedTextField_WhenFieldIsFocused_PrefixIconHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                prefixIcon: new Icon(PrefixIcon))));

        ThemeData theme = Theme.Of(tester.Element(FindPrefixIcon()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        Assert.Equal(expectedColor, GetPrefixIconStyle(tester).Color);
    }

    [Fact(DisplayName = "for outlined text field when field is focused suffixIcon is correctly positioned")]
    public void ForOutlinedTextField_WhenFieldIsFocused_SuffixIconIsCorrectlyPositioned()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                suffixIcon: new Icon(SuffixIcon))));

        // By default, the suffix icon is rendered inside a 48x48 constrained box.
        Assert.Equal(new Size(48.0, 48.0), GetSuffixIconRect(tester).Size);
        // The icon size is 24 per Material 3 spec.
        Assert.Equal(24.0, GetSuffixIconStyle(tester).FontSize);
        // Suffix icon is vertically centered inside the container.
        Assert.Equal(GetContainerRect(tester).Center.Dy, GetSuffixIconRect(tester).Center.Dy);
        // Right padding is 12 per Material 3 spec.
        Assert.Equal(12.0, GetDecoratorRect(tester).Right - tester.GetRect(FindSuffixIconInnerRichText()).Right);
        // Check the padding between the suffix icon and the input.
        // The gap between the icon and the input should be 16 based on M3 specification.
        Assert.Equal(16.0, tester.GetRect(FindSuffixIconInnerRichText()).Left - GetInputRect(tester).Right);
    }

    [Fact(DisplayName = "for outlined text field when field is focused suffixIcon has correct color")]
    public void ForOutlinedTextField_WhenFieldIsFocused_SuffixIconHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                suffixIcon: new Icon(SuffixIcon))));

        ThemeData theme = Theme.Of(tester.Element(FindSuffixIcon()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        Assert.Equal(expectedColor, GetSuffixIconStyle(tester).Color);
    }

    [Fact(DisplayName = "for outlined text field when field is in error prefixIcon is correctly positioned")]
    public void ForOutlinedTextField_WhenFieldIsInError_PrefixIconIsCorrectlyPositioned()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            labelText: LabelText,
            errorText: ErrorText,
            prefixIcon: new Icon(PrefixIcon))));

        // By default, the prefix icon is rendered inside a 48x48 constrained box.
        Assert.Equal(new Size(48.0, 48.0), GetPrefixIconRect(tester).Size);
        // The icon size is 24 per Material 3 spec.
        Assert.Equal(24.0, GetPrefixIconStyle(tester).FontSize);
        // Suffix icon is vertically centered inside the container.
        Assert.Equal(GetContainerRect(tester).Center.Dy, GetPrefixIconRect(tester).Center.Dy);
        // Left padding is 12 per Material 3 spec.
        Assert.Equal(12.0, tester.GetRect(FindPrefixIconInnerRichText()).Left);
        // Check the padding between the prefix icon and the input.
        // The gap between the icon and the input should be 16 based on M3 specification.
        Assert.Equal(16.0, GetInputRect(tester).Left - tester.GetRect(FindPrefixIconInnerRichText()).Right);
    }

    [Fact(DisplayName = "for outlined text field when field is in error prefixIcon has correct color")]
    public void ForOutlinedTextField_WhenFieldIsInError_PrefixIconHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            labelText: LabelText,
            errorText: ErrorText,
            prefixIcon: new Icon(PrefixIcon))));

        ThemeData theme = Theme.Of(tester.Element(FindPrefixIcon()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        Assert.Equal(expectedColor, GetPrefixIconStyle(tester).Color);
    }

    [Fact(DisplayName = "for outlined text field when field is in error prefixIcon has correct color when hovered")]
    public void ForOutlinedTextField_WhenFieldIsInError_PrefixIconHasCorrectColorWhenHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                errorText: ErrorText,
                prefixIcon: new Icon(PrefixIcon))));

        ThemeData theme = Theme.Of(tester.Element(FindPrefixIcon()));
        Color expectedColor = theme.ColorScheme.OnSurfaceVariant;
        Assert.Equal(expectedColor, GetPrefixIconStyle(tester).Color);
    }

    [Fact(DisplayName = "for outlined text field when field is in error suffixIcon is correctly positioned")]
    public void ForOutlinedTextField_WhenFieldIsInError_SuffixIconIsCorrectlyPositioned()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            labelText: LabelText,
            errorText: ErrorText,
            suffixIcon: new Icon(SuffixIcon))));

        // By default, the suffix icon is rendered inside a 48x48 constrained box.
        Assert.Equal(new Size(48.0, 48.0), GetSuffixIconRect(tester).Size);
        // The icon size is 24 per Material 3 spec.
        Assert.Equal(24.0, GetSuffixIconStyle(tester).FontSize);
        // Suffix icon is vertically centered inside the container.
        Assert.Equal(GetContainerRect(tester).Center.Dy, GetSuffixIconRect(tester).Center.Dy);
        // Right padding is 12 per Material 3 spec.
        Assert.Equal(12.0, GetDecoratorRect(tester).Right - tester.GetRect(FindSuffixIconInnerRichText()).Right);
        // Check the padding between the suffix icon and the input.
        // The gap between the icon and the input should be 16 based on M3 specification.
        Assert.Equal(16.0, tester.GetRect(FindSuffixIconInnerRichText()).Left - GetInputRect(tester).Right);
    }

    [Fact(DisplayName = "for outlined text field when field is in error suffixIcon has correct color")]
    public void ForOutlinedTextField_WhenFieldIsInError_SuffixIconHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            labelText: LabelText,
            errorText: ErrorText,
            suffixIcon: new Icon(SuffixIcon))));

        ThemeData theme = Theme.Of(tester.Element(FindSuffixIcon()));
        Color expectedColor = theme.ColorScheme.Error;
        Assert.Equal(expectedColor, GetSuffixIconStyle(tester).Color);
    }

    [Fact(DisplayName = "for outlined text field when field is in error suffixIcon has correct color when hovered")]
    public void ForOutlinedTextField_WhenFieldIsInError_SuffixIconHasCorrectColorWhenHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isHovering: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                labelText: LabelText,
                errorText: ErrorText,
                suffixIcon: new Icon(SuffixIcon))));

        ThemeData theme = Theme.Of(tester.Element(FindSuffixIcon()));
        Color expectedColor = theme.ColorScheme.OnErrorContainer;
        Assert.Equal(expectedColor, GetSuffixIconStyle(tester).Color);
    }

    [Fact(DisplayName = "InputDecorator iconColor/prefixIconColor/suffixIconColor")]
    public void InputDecoratorIconColorPrefixIconColorSuffixIconColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new TextField(
            decoration: new InputDecoration(
            icon: new Icon(Icons.Cabin),
            prefixIcon: new Icon(Icons.Sailing),
            suffixIcon: new Icon(Icons.Close),
            iconColor: MaterialColors.Amber,
            prefixIconColor: MaterialColors.Green,
            suffixIconColor: MaterialColors.Red,
            filled: true)))));

        Assert.Equal(
            MaterialColors.Amber,
            tester.Widget<IconTheme>(Find.WidgetWithIcon<IconTheme>(Icons.Cabin).First).Data.Color);
        Assert.Equal(
            MaterialColors.Green,
            tester.Widget<IconTheme>(Find.WidgetWithIcon<IconTheme>(Icons.Sailing).First).Data.Color);
        Assert.Equal(
            MaterialColors.Red,
            tester.Widget<IconTheme>(Find.WidgetWithIcon<IconTheme>(Icons.Close).First).Data.Color);
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/139916.
    [Fact(DisplayName = "Prefix ignores pointer when hidden")]
    public void PrefixIgnoresPointerWhenHidden()
    {
        using FrameworkDartTester tester = CreateTester();
        bool tapped = false;

        tester.PumpWidget(new MaterialApp(home: new Material
            .Material(child: new StatefulBuilder(builder: (_, setState) =>
        {
            return new TextField(decoration: new InputDecoration(
                labelText: "label",
                prefix: new GestureDetector(
                    onTap: () =>
                    {
                        setState(() =>
                        {
                            tapped = true;
                        });
                    },
                    child: new Icon(Icons.Search))));
        }))));

        Assert.False(tapped);

        double prefixOpacity = tester.Widget<AnimatedOpacity>(Find.Ancestor(
            of: Find.ByType<Icon>(),
            matching: Find.ByType<AnimatedOpacity>())).Opacity;

        // Initially the prefix icon should be hidden.
        Assert.Equal(0.0, prefixOpacity);

        tester.Tap(Find.ByType<Icon>()); // Not expected to find the target.
        tester.Pump();

        // The suffix icon should ignore pointer events when hidden.
        Assert.False(tapped);

        // Tap the text field to show the prefix icon.
        tester.Tap(Find.ByType<TextField>());
        tester.Pump();

        prefixOpacity = tester.Widget<AnimatedOpacity>(Find.Ancestor(
            of: Find.ByType<Icon>(),
            matching: Find.ByType<AnimatedOpacity>())).Opacity;

        // The prefix icon should be visible.
        Assert.Equal(1.0, prefixOpacity);

        // Tap the prefix icon.
        tester.Tap(Find.ByType<Icon>());
        tester.Pump();

        // The prefix icon should be tapped.
        Assert.True(tapped);
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/139916.
    [Fact(DisplayName = "Suffix ignores pointer when hidden")]
    public void SuffixIgnoresPointerWhenHidden()
    {
        using FrameworkDartTester tester = CreateTester();
        bool tapped = false;

        tester.PumpWidget(new MaterialApp(home: new Material
            .Material(child: new StatefulBuilder(builder: (_, setState) =>
        {
            return new TextField(decoration: new InputDecoration(
                labelText: "label",
                suffix: new GestureDetector(
                    onTap: () =>
                    {
                        setState(() =>
                        {
                            tapped = true;
                        });
                    },
                    child: new Icon(Icons.Search))));
        }))));

        Assert.False(tapped);

        double suffixOpacity = tester.Widget<AnimatedOpacity>(Find.Ancestor(
            of: Find.ByType<Icon>(),
            matching: Find.ByType<AnimatedOpacity>())).Opacity;

        // Initially the suffix icon should be hidden.
        Assert.Equal(0.0, suffixOpacity);

        tester.Tap(Find.ByType<Icon>()); // Not expected to find the target.
        tester.Pump();

        // The suffix icon should ignore pointer events when hidden.
        Assert.False(tapped);

        // Tap the text field to show the suffix icon.
        tester.Tap(Find.ByType<TextField>());
        tester.Pump();

        suffixOpacity = tester.Widget<AnimatedOpacity>(Find.Ancestor(
            of: Find.ByType<Icon>(),
            matching: Find.ByType<AnimatedOpacity>())).Opacity;

        // The suffix icon should be visible.
        Assert.Equal(1.0, suffixOpacity);

        // Tap the suffix icon.
        tester.Tap(Find.ByType<Icon>());
        tester.Pump();

        // The suffix icon should be tapped.
        Assert.True(tapped);
    }

    private static readonly double InputHeight2 = 24.0;

    [Theory(DisplayName = "Decoration height is set to input height on mobile")]
    [MemberData(nameof(TargetPlatformVariant.MobileData), MemberType = typeof(TargetPlatformVariant))]
    public void DecorationHeightIsSetToInputHeightOnMobile(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: InputDecoration.Collapsed(hintText: HintText)));

        Assert.Equal(new Size(800.0, InputHeight2), GetDecoratorRect(tester).Size);
        Assert.Equal(InputHeight2, GetInputRect(tester).Height);
        Assert.Equal(0.0, GetInputRect(tester).Top);
        Assert.Equal(0.0, GetHintOpacity(tester));

        // The hint should appear.
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            isFocused: true,
            decoration: InputDecoration.Collapsed(hintText: HintText)));
        tester.PumpAndSettle();

        Assert.Equal(new Size(800.0, InputHeight2), GetDecoratorRect(tester).Size);
        Assert.Equal(InputHeight2, GetInputRect(tester).Height);
        Assert.Equal(0.0, GetInputRect(tester).Top);
        Assert.Equal(1.0, GetHintOpacity(tester));
        Assert.Equal(InputHeight2, GetHintRect(tester).Height);
        Assert.Equal(0.0, GetHintRect(tester).Top);
    }

    [Theory(DisplayName = "Decoration height is set to input height on desktop")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void DecorationHeightIsSetToInputHeightOnDesktop(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/150763.
        tester.PumpWidget(BuildInputDecorator(decoration: InputDecoration.Collapsed(hintText: HintText)));

        Assert.Equal(new Size(800.0, InputHeight2), GetDecoratorRect(tester).Size);
        Assert.Equal(InputHeight2, GetInputRect(tester).Height);
        Assert.Equal(0.0, GetInputRect(tester).Top);
        Assert.Equal(0.0, GetHintOpacity(tester));

        // The hint should appear.
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            isFocused: true,
            decoration: InputDecoration.Collapsed(hintText: HintText)));
        tester.PumpAndSettle();

        Assert.Equal(new Size(800.0, InputHeight2), GetDecoratorRect(tester).Size);
        Assert.Equal(InputHeight2, GetInputRect(tester).Height);
        Assert.Equal(0.0, GetInputRect(tester).Top);
        Assert.Equal(1.0, GetHintOpacity(tester));
        Assert.Equal(InputHeight2, GetHintRect(tester).Height);
        Assert.Equal(0.0, GetHintRect(tester).Top);
    }

    [Fact(DisplayName = "InputDecoration.collapsed defaults to no border")]
    public void InputDecorationCollapsedDefaultsToNoBorder()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: InputDecoration.Collapsed(hintText: HintText)));

        Assert.Equal(0.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "InputDecoration.collapsed accepts constraints")]
    public void InputDecorationCollapsedAcceptsConstraints()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: InputDecoration.Collapsed(
            hintText: HintText,
            constraints: BoxConstraints.TightFor(width: 200.0, height: 32.0))));

        Assert.Equal(new Size(200.0, 32.0), GetDecoratorRect(tester).Size);
    }

    [Fact(DisplayName = "InputDecoration.collapsed accepts hintMaxLines")]
    public void InputDecorationCollapsedAcceptsHintMaxLines()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: InputDecoration.Collapsed(
            hintText: ThreeLines,
            hintMaxLines: 2)));

        double hintLineHeight = 24.0; // font size = 16 and font height = 1.5.
        Assert.Equal(new Size(800.0, 2 * hintLineHeight), GetDecoratorRect(tester).Size);
    }

    [Fact(DisplayName = "InputDecoration.collapsed accepts hintFadeDuration")]
    public void InputDecorationCollapsedAcceptsHintFadeDuration()
    {
        using FrameworkDartTester tester = CreateTester();
        // Build once with empty content.
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: InputDecoration.Collapsed(hintText: HintText, hintFadeDuration: Ms(120))));

        // Hint is visible (opacity 1.0).
        Assert.Equal(1.0, GetHintOpacity(tester));

        // Rebuild with non-empty content.
        tester.PumpWidget(BuildInputDecorator(decoration: InputDecoration.Collapsed(
            hintText: HintText,
            hintFadeDuration: Ms(120))));

        // The hint's opacity animates from 1.0 to 0.0.
        // The animation's default duration is 20ms.
        tester.Pump(Ms(50));
        double hintOpacity50ms = GetHintOpacity(tester);
        InExclusiveRange(0.0, 1.0, hintOpacity50ms);
        tester.Pump(Ms(50));
        double hintOpacity100ms = GetHintOpacity(tester);
        InExclusiveRange(0.0, hintOpacity50ms, hintOpacity100ms);
        tester.Pump(Ms(50));
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName = "InputDecorationThemeData.isCollapsed is applied")]
    public void InputDecorationThemeDataIsCollapsedIsApplied()
    {
        InputDecoration decoration = new InputDecoration(hintText: "Hello, Flutter!").ApplyDefaults(
            new InputDecorationThemeData(isCollapsed: true));

        Assert.True(decoration.IsCollapsed);
    }

    [Fact(DisplayName = "InputDecorationThemeData.isCollapsed defaults to false")]
    public void InputDecorationThemeDataIsCollapsedDefaultsToFalse()
    {
        InputDecoration decoration = new InputDecoration(hintText: "Hello, Flutter!").ApplyDefaults(
            new InputDecorationThemeData());

        Assert.False(decoration.IsCollapsed);
    }

    [Fact(DisplayName = "InputDecorationThemeData.isCollapsed can be overridden")]
    public void InputDecorationThemeDataIsCollapsedCanBeOverridden()
    {
        InputDecoration decoration = new InputDecoration(
            isCollapsed: true,
            hintText: "Hello, Flutter!").ApplyDefaults(new InputDecorationThemeData());

        Assert.True(decoration.IsCollapsed);
    }

    [Fact(DisplayName = "Material3 - InputDecoration floatingLabelAlignment LTR with icon aligned start")]
    public void M3FloatingLabelAlignment_LTRWithIconAligned_Start()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel(
            textDirection: TextDirection.Ltr,
            hasIcon: true,
            alignment: FloatingLabelAlignment.Start));
        // icon (40) + contentPadding (40) + _kInputExtraPadding
        Assert.Equal(84.0, GetLabelRect(tester).Left);

        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel(
            textDirection: TextDirection.Ltr,
            hasIcon: true,
            alignment: FloatingLabelAlignment.Start,
            borderIsOutline: true));
        // icon (40) + contentPadding (40) + _kInputExtraPadding
        Assert.Equal(84.0, GetLabelRect(tester).Left);
    }

    [Fact(DisplayName = "Material3 - InputDecoration floatingLabelAlignment LTR with icon aligned center")]
    public void M3FloatingLabelAlignment_LTRWithIconAligned_Center()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel(
            textDirection: TextDirection.Ltr,
            hasIcon: true,
            alignment: FloatingLabelAlignment.Center));
        // icon (40) + (decorator (800) - icon (40)) / 2
        Assert.Equal(420.0, GetLabelCenter(tester).Dx);

        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel(
            textDirection: TextDirection.Ltr,
            hasIcon: true,
            alignment: FloatingLabelAlignment.Center,
            borderIsOutline: true));
        // icon (40) + (decorator (800) - icon (40)) / 2
        Assert.Equal(420.0, GetLabelCenter(tester).Dx);
    }

    [Fact(DisplayName = "Material3 - InputDecoration floatingLabelAlignment LTR without icon aligned start")]
    public void M3FloatingLabelAlignment_LTRWithoutIconAligned_Start()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel(
            textDirection: TextDirection.Ltr,
            hasIcon: false,
            alignment: FloatingLabelAlignment.Start));
        // contentPadding (40) + _kInputExtraPadding
        Assert.Equal(44.0, GetLabelRect(tester).Left);

        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel(
            textDirection: TextDirection.Ltr,
            hasIcon: false,
            alignment: FloatingLabelAlignment.Start,
            borderIsOutline: true));
        // contentPadding (40) + _kInputExtraPadding
        Assert.Equal(44.0, GetLabelRect(tester).Left);
    }

    [Fact(DisplayName = "Material3 - InputDecoration floatingLabelAlignment LTR without icon aligned center")]
    public void M3FloatingLabelAlignment_LTRWithoutIconAligned_Center()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel(
            textDirection: TextDirection.Ltr,
            hasIcon: false,
            alignment: FloatingLabelAlignment.Center));
        // decorator (800) / 2
        Assert.Equal(400.0, GetLabelCenter(tester).Dx);

        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel(
            textDirection: TextDirection.Ltr,
            hasIcon: false,
            alignment: FloatingLabelAlignment.Center,
            borderIsOutline: true));
        // decorator (800) / 2
        Assert.Equal(400.0, GetLabelCenter(tester).Dx);
    }

    [Fact(DisplayName = "Material3 - InputDecoration floatingLabelAlignment RTL with icon aligned start")]
    public void M3FloatingLabelAlignment_RTLWithIconAligned_Start()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel(
            textDirection: TextDirection.Rtl,
            hasIcon: true,
            alignment: FloatingLabelAlignment.Start));
        // decorator (800) - icon (40) - contentPadding (40) - _kInputExtraPadding
        Assert.Equal(716.0, GetLabelRect(tester).Right);

        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel(
            textDirection: TextDirection.Rtl,
            hasIcon: true,
            alignment: FloatingLabelAlignment.Start,
            borderIsOutline: true));
        // decorator (800) - icon (40) - contentPadding (40) - _kInputExtraPadding
        Assert.Equal(716.0, GetLabelRect(tester).Right);
    }

    [Fact(DisplayName = "Material3 - InputDecoration floatingLabelAlignment RTL with icon aligned center")]
    public void M3FloatingLabelAlignment_RTLWithIconAligned_Center()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel(
            textDirection: TextDirection.Rtl,
            hasIcon: true,
            alignment: FloatingLabelAlignment.Center));
        // (decorator (800) - icon (40)) / 2
        Assert.Equal(380.0, GetLabelCenter(tester).Dx);

        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel(
            textDirection: TextDirection.Rtl,
            hasIcon: true,
            alignment: FloatingLabelAlignment.Center,
            borderIsOutline: true));
        // (decorator (800) - icon (40)) / 2
        Assert.Equal(380.0, GetLabelCenter(tester).Dx);
    }

    [Fact(DisplayName = "Material3 - InputDecoration floatingLabelAlignment RTL without icon aligned start")]
    public void M3FloatingLabelAlignment_RTLWithoutIconAligned_Start()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel(
            textDirection: TextDirection.Rtl,
            hasIcon: false,
            alignment: FloatingLabelAlignment.Start));
        // decorator (800) - contentPadding (40) - _kInputExtraPadding
        Assert.Equal(756.0, GetLabelRect(tester).Right);

        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel(
            textDirection: TextDirection.Rtl,
            hasIcon: false,
            alignment: FloatingLabelAlignment.Start,
            borderIsOutline: true));
        // decorator (800) - contentPadding (40) - _kInputExtraPadding
        Assert.Equal(756.0, GetLabelRect(tester).Right);
    }

    [Fact(DisplayName = "Material3 - InputDecoration floatingLabelAlignment RTL without icon aligned center")]
    public void M3FloatingLabelAlignment_RTLWithoutIconAligned_Center()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel(
            textDirection: TextDirection.Rtl,
            hasIcon: false,
            alignment: FloatingLabelAlignment.Center));
        // decorator (800) / 2
        Assert.Equal(400.0, GetLabelCenter(tester).Dx);

        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel(
            textDirection: TextDirection.Rtl,
            hasIcon: false,
            alignment: FloatingLabelAlignment.Center,
            borderIsOutline: true));
        // decorator (800) / 2
        Assert.Equal(400.0, GetLabelCenter(tester).Dx);
    }

    private static readonly double KInputExtraPadding = 4.0;

    [Fact(DisplayName = "Dense layout for an outlined decoration")]
    public void DenseLayoutForAnOutlinedDecoration()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            labelText: LabelText,
            isDense: true)));

        Rect containerRect = GetContainerRect(tester);
        Rect inputRect = GetInputRect(tester);

        // Content padding is EdgeInsetsDirectional.fromSTEB(12.0, 16.0, 12.0, 8.0).
        // Vertical padding affects the container height not the input vertical
        // position as the input is centered.
        Assert.Equal(48.0, containerRect.Height);
        Assert.Equal(containerRect.Center.Dy, inputRect.Center.Dy);
        Assert.Equal(containerRect.Left + 12.0 + KInputExtraPadding, inputRect.Left);
        Assert.Equal(containerRect.Right - 12.0 - KInputExtraPadding, inputRect.Right);
    }

    [Fact(DisplayName = "Dense layout for a filled and non-outlined decoration")]
    public void DenseLayoutForAFilledAndNonOutlinedDecoration()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            filled: true,
            labelText: LabelText,
            isDense: true)));

        Rect containerRect = GetContainerRect(tester);
        Rect inputRect = GetInputRect(tester);
        Rect labelRect = GetLabelRect(tester);

        // Content padding is EdgeInsetsDirectional.fromSTEB(12.0, 4.0, 12.0, 4.0).
        Assert.Equal(48.0, containerRect.Height);
        Assert.Equal(containerRect.Top + 4.0, labelRect.Top);
        Assert.Equal(containerRect.Bottom - 4.0, inputRect.Bottom);
        Assert.Equal(containerRect.Left + 12.0 + KInputExtraPadding, inputRect.Left);
        Assert.Equal(containerRect.Right - 12.0 - KInputExtraPadding, inputRect.Right);
    }

    [Fact(DisplayName = "Dense layout for a non-filled and non-outlined decoration")]
    public void DenseLayoutForANonFilledAndNonOutlinedDecoration()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(labelText: LabelText, isDense: true)));

        Rect containerRect = GetContainerRect(tester);
        Rect inputRect = GetInputRect(tester);
        Rect labelRect = GetLabelRect(tester);

        // Content padding is EdgeInsetsDirectional.fromSTEB(0.0, 4.0, 0.0, 4.0).
        Assert.Equal(48.0, containerRect.Height);
        Assert.Equal(containerRect.Top + 4.0, labelRect.Top);
        Assert.Equal(containerRect.Bottom - 4.0, inputRect.Bottom);
        Assert.Equal(containerRect.Left, inputRect.Left);
        Assert.Equal(containerRect.Right, inputRect.Right);
    }

    [Fact(DisplayName = "Ambient theme is used")]
    public void AmbientThemeIsUsed()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            inputDecorationTheme: new InputDecorationThemeData(isDense: true),
            decoration: new InputDecoration(labelText: LabelText)));

        Assert.Equal(48.0, GetContainerRect(tester).Height);
    }

    [Fact(DisplayName = "InputDecorator counter text, widget, and null")]
    public void InputDecoratorCounterTextWidgetAndNull()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(
            InputCounterWidgetBuilder? buildCounter = null,
            string? counterText = null,
            Widget? counter = null,
            int? maxLength = null)
        {
            return new MaterialApp(home: new Scaffold(body: new Center(child: new Column(
                mainAxisAlignment: MainAxisAlignment.Center,
                children: [
                    new TextFormField(
                        buildCounter: buildCounter,
                        maxLength: maxLength,
                        decoration: new InputDecoration(counterText: counterText, counter: counter))
                ]))));
        }

        // When counter, counterText, and buildCounter are null, defaults to showing
        // the built-in counter.
        int? maxLength = 10;
        tester.PumpWidget(BuildFrame(maxLength: maxLength));
        Finder counterFinder = Find.ByType<Text>();
        Finds.OneWidget(counterFinder);
        Text counterWidget = tester.Widget<Text>(counterFinder);
        Assert.Equal($"0/{maxLength}", counterWidget.Data);

        // When counter, counterText, and buildCounter are set, shows the counter
        // widget.
        Key counterKey = new UniqueKey();
        Key buildCounterKey = new UniqueKey();
        string counterText = "I show instead of count";
        Widget counter = new Text("hello", key: counterKey);
        Widget BuildCounter(BuildContext context, int currentLength, int? maxLength, bool isFocused)
        {
            return new Text($"{currentLength} of {maxLength}", key: buildCounterKey);
        }

        tester.PumpWidget(BuildFrame(
            counterText: counterText,
            counter: counter,
            buildCounter: BuildCounter,
            maxLength: maxLength));
        counterFinder = Find.ByKey(counterKey);
        Finds.OneWidget(counterFinder);
        Finds.Nothing(Find.Text(counterText));
        Finds.Nothing(Find.ByKey(buildCounterKey));

        // When counter is null but counterText and buildCounter are set, shows the
        // counterText.
        tester.PumpWidget(BuildFrame(counterText: counterText, buildCounter: BuildCounter, maxLength: maxLength));
        Finds.OneWidget(Find.Text(counterText));
        counterFinder = Find.ByKey(counterKey);
        Finds.Nothing(counterFinder);
        Finds.Nothing(Find.ByKey(buildCounterKey));

        // When counter and counterText are null but buildCounter is set, shows the
        // generated widget.
        tester.PumpWidget(BuildFrame(buildCounter: BuildCounter, maxLength: maxLength));
        Finds.OneWidget(Find.ByKey(buildCounterKey));
        Finds.Nothing(counterFinder);
        Finds.Nothing(Find.Text(counterText));

        // When counterText is empty string and counter and buildCounter are null,
        // shows nothing.
        tester.PumpWidget(BuildFrame(counterText: "", maxLength: maxLength));
        Finds.Nothing(Find.ByType<Text>());

        // When no maxLength, can still show a counter
        maxLength = null;
        tester.PumpWidget(BuildFrame(buildCounter: BuildCounter, maxLength: maxLength));
        Finds.OneWidget(Find.ByKey(buildCounterKey));
    }

    [Fact(DisplayName = "FloatingLabelAlignment.toString()")]
    public void FloatingLabelAlignmentToString()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.Equal("FloatingLabelAlignment.start", FloatingLabelAlignment.Start.ToString());
        Assert.Equal("FloatingLabelAlignment.center", FloatingLabelAlignment.Center.ToString());
    }

    [DebugOnlyFact(DisplayName = "InputDecorator.toString()")]
    public void InputDecoratorToString()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget child = new InputDecorator(
            key: new ValueKey<string>("key"),
            decoration: new InputDecoration(),
            baseStyle: new TextStyle(),
            textAlign: TextAlign.Center,
            child: new Placeholder());
        Assert.Equal(
            "InputDecorator-[<'key'>](decoration: InputDecoration(), baseStyle: TextStyle(<all styles "
                + "inherited>), isFocused: false, isEmpty: false)",
            child.ToString());
    }

    [DebugOnlyFact(DisplayName = "InputDecorator.debugDescribeChildren")]
    public void InputDecoratorDebugDescribeChildren()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            decoration: new InputDecoration(
                icon: new Text("icon"),
                labelText: "label",
                hintText: "hint",
                prefixText: "prefix",
                suffixText: "suffix",
                prefixIcon: new Text("prefixIcon"),
                suffixIcon: new Text("suffixIcon"),
                helperText: "helper",
                counterText: "counter"),
            child: new Text("text")));

        // Find the _RenderDecoration render object (which may be wrapped by Semantics)
        RenderObject renderer = tester.RenderObject<RenderObject>(Find.ByType<InputDecorator>());
        // If wrapped by Semantics, walk down to find the actual _RenderDecoration
        while (renderer.DebugDescribeChildren().Count == 1
            && renderer.DebugDescribeChildren().First().Name == "child")
        {
            renderer = ((RenderObject)renderer.DebugDescribeChildren().First().Value!);
        }
        IEnumerable<string> nodeNames = renderer.DebugDescribeChildren().Select<DiagnosticsNode, string>(
            node => node.Name!);
        UnorderedEquals(
            [
                "container",
                "counter",
                "helperError",
                "hint",
                "icon",
                "input",
                "label",
                "prefix",
                "prefixIcon",
                "suffix",
                "suffixIcon"
            ],
            nodeNames);

        var nodeValues = renderer.DebugDescribeChildren().Select<DiagnosticsNode, object>(
            node => node.Value!).ToHashSet();
        Assert.Equal(11, nodeValues.Count);
    }

    [Fact(DisplayName = "InputDecoration.applyDefaults initializes empty field")]
    public void InputDecorationApplyDefaultsInitializesEmptyField()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeStyle = new TextStyle(Color: new Color(0xFF00FFFF));
        var themeColor = new Color(0xFF00FF00);
        InputBorder themeInputBorder = new OutlineInputBorder(borderSide: new BorderSide(color: new Color(0xFF0000FF)));

        InputDecoration decoration = new InputDecoration().ApplyDefaults(new InputDecorationThemeData(
            labelStyle: themeStyle,
            floatingLabelStyle: themeStyle,
            helperStyle: themeStyle,
            helperMaxLines: 2,
            hintStyle: themeStyle,
            errorStyle: themeStyle,
            errorMaxLines: 2,
            floatingLabelBehavior: FloatingLabelBehavior.Never,
            floatingLabelAlignment: FloatingLabelAlignment.Center,
            isDense: true,
            contentPadding: EdgeInsets.All(1.0),
            iconColor: themeColor,
            prefixStyle: themeStyle,
            prefixIconColor: themeColor,
            prefixIconConstraints: new BoxConstraints(MinWidth: 10, MaxWidth: 10, MinHeight: 30, MaxHeight: 30),
            suffixStyle: themeStyle,
            suffixIconColor: themeColor,
            suffixIconConstraints: new BoxConstraints(MinWidth: 20, MaxWidth: 20, MinHeight: 40, MaxHeight: 40),
            counterStyle: themeStyle,
            filled: true,
            fillColor: themeColor,
            focusColor: themeColor,
            hoverColor: themeColor,
            errorBorder: themeInputBorder,
            focusedBorder: themeInputBorder,
            focusedErrorBorder: themeInputBorder,
            disabledBorder: themeInputBorder,
            enabledBorder: themeInputBorder,
            border: InputBorder.None,
            alignLabelWithHint: true,
            constraints: new BoxConstraints(MinWidth: 10, MaxWidth: 20, MinHeight: 30, MaxHeight: 40)));

        Assert.Equal(themeStyle, decoration.LabelStyle);
        Assert.Equal(themeStyle, decoration.FloatingLabelStyle);
        Assert.Equal(themeStyle, decoration.HelperStyle);
        Assert.Equal(2, decoration.HelperMaxLines);
        Assert.Equal(themeStyle, decoration.HintStyle);
        Assert.Equal(themeStyle, decoration.ErrorStyle);
        Assert.Equal(2, decoration.ErrorMaxLines);
        Assert.Equal(FloatingLabelBehavior.Never, decoration.FloatingLabelBehavior);
        Assert.Equal(FloatingLabelAlignment.Center, decoration.FloatingLabelAlignment);
        Assert.True(decoration.IsDense);
        Assert.Equal(EdgeInsets.All(1.0), decoration.ContentPadding);
        Assert.Equal(themeColor, decoration.IconColor);
        Assert.Equal(themeStyle, decoration.PrefixStyle);
        Assert.Equal(themeColor, decoration.PrefixIconColor);
        Assert.Equal(
            new BoxConstraints(MinWidth: 10, MaxWidth: 10, MinHeight: 30, MaxHeight: 30),
            decoration.PrefixIconConstraints);
        Assert.Equal(themeStyle, decoration.SuffixStyle);
        Assert.Equal(themeColor, decoration.SuffixIconColor);
        Assert.Equal(
            new BoxConstraints(MinWidth: 20, MaxWidth: 20, MinHeight: 40, MaxHeight: 40),
            decoration.SuffixIconConstraints);
        Assert.Equal(themeStyle, decoration.CounterStyle);
        Assert.True(decoration.Filled);
        Assert.Equal(themeColor, decoration.FillColor);
        Assert.Equal(themeColor, decoration.FocusColor);
        Assert.Equal(themeColor, decoration.HoverColor);
        Assert.Equal(themeInputBorder, decoration.ErrorBorder);
        Assert.Equal(themeInputBorder, decoration.FocusedBorder);
        Assert.Equal(themeInputBorder, decoration.FocusedErrorBorder);
        Assert.Equal(themeInputBorder, decoration.DisabledBorder);
        Assert.Equal(themeInputBorder, decoration.EnabledBorder);
        Assert.Equal(InputBorder.None, decoration.Border);
        Assert.True(decoration.AlignLabelWithHint);
        Assert.Equal(
            new BoxConstraints(MinWidth: 10, MaxWidth: 20, MinHeight: 30, MaxHeight: 40),
            decoration.Constraints);
    }

    [Fact(DisplayName = "InputDecoration.applyDefaults does not override non-null fields")]
    public void InputDecorationApplyDefaultsDoesNotOverrideNonNullFields()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeStyle = new TextStyle(Color: new Color(0xFF00FFFF));
        var themeColor = new Color(0xFF00FF00);
        InputBorder themeInputBorder = new OutlineInputBorder(borderSide: new BorderSide(color: new Color(0xFF0000FF)));
        var decorationStyle = new TextStyle(Color: new Color(0xFFFFFF00));
        var decorationColor = new Color(0xFF0000FF);
        InputBorder decorationInputBorder = new OutlineInputBorder(
            borderSide: new BorderSide(color: new Color(0xFFFF00FF)));
        var decorationConstraints = new BoxConstraints(MinWidth: 40, MaxWidth: 50, MinHeight: 60, MaxHeight: 70);

        InputDecoration decoration = new InputDecoration(
            labelStyle: decorationStyle,
            floatingLabelStyle: decorationStyle,
            helperStyle: decorationStyle,
            helperMaxLines: 3,
            hintStyle: decorationStyle,
            errorStyle: decorationStyle,
            errorMaxLines: 3,
            floatingLabelBehavior: FloatingLabelBehavior.Always,
            floatingLabelAlignment: FloatingLabelAlignment.Start,
            isDense: false,
            contentPadding: EdgeInsets.All(4.0),
            iconColor: decorationColor,
            prefixStyle: decorationStyle,
            prefixIconColor: decorationColor,
            prefixIconConstraints: decorationConstraints,
            suffixStyle: decorationStyle,
            suffixIconColor: decorationColor,
            suffixIconConstraints: decorationConstraints,
            counterStyle: decorationStyle,
            filled: false,
            fillColor: decorationColor,
            focusColor: decorationColor,
            hoverColor: decorationColor,
            errorBorder: decorationInputBorder,
            focusedBorder: decorationInputBorder,
            focusedErrorBorder: decorationInputBorder,
            disabledBorder: decorationInputBorder,
            enabledBorder: decorationInputBorder,
            border: new OutlineInputBorder(),
            alignLabelWithHint: false,
            constraints: decorationConstraints).ApplyDefaults(new InputDecorationThemeData(
            labelStyle: themeStyle,
            floatingLabelStyle: themeStyle,
            helperStyle: themeStyle,
            helperMaxLines: 2,
            hintStyle: themeStyle,
            errorStyle: themeStyle,
            errorMaxLines: 2,
            floatingLabelBehavior: FloatingLabelBehavior.Never,
            floatingLabelAlignment: FloatingLabelAlignment.Center,
            isDense: true,
            contentPadding: EdgeInsets.All(1.0),
            iconColor: themeColor,
            prefixStyle: themeStyle,
            prefixIconColor: themeColor,
            suffixStyle: themeStyle,
            suffixIconColor: themeColor,
            counterStyle: themeStyle,
            filled: true,
            fillColor: themeColor,
            focusColor: themeColor,
            hoverColor: themeColor,
            errorBorder: themeInputBorder,
            focusedBorder: themeInputBorder,
            focusedErrorBorder: themeInputBorder,
            disabledBorder: themeInputBorder,
            enabledBorder: themeInputBorder,
            border: InputBorder.None,
            alignLabelWithHint: true,
            constraints: new BoxConstraints(MinWidth: 10, MaxWidth: 20, MinHeight: 30, MaxHeight: 40)));

        Assert.Equal(decorationStyle, decoration.LabelStyle);
        Assert.Equal(decorationStyle, decoration.FloatingLabelStyle);
        Assert.Equal(decorationStyle, decoration.HelperStyle);
        Assert.Equal(3, decoration.HelperMaxLines);
        Assert.Equal(decorationStyle, decoration.HintStyle);
        Assert.Equal(decorationStyle, decoration.ErrorStyle);
        Assert.Equal(3, decoration.ErrorMaxLines);
        Assert.Equal(FloatingLabelBehavior.Always, decoration.FloatingLabelBehavior);
        Assert.Equal(FloatingLabelAlignment.Start, decoration.FloatingLabelAlignment);
        Assert.False(decoration.IsDense);
        Assert.Equal(EdgeInsets.All(4.0), decoration.ContentPadding);
        Assert.Equal(decorationColor, decoration.IconColor);
        Assert.Equal(decorationStyle, decoration.PrefixStyle);
        Assert.Equal(decorationColor, decoration.PrefixIconColor);
        Assert.Equal(decorationConstraints, decoration.PrefixIconConstraints);
        Assert.Equal(decorationStyle, decoration.SuffixStyle);
        Assert.Equal(decorationColor, decoration.SuffixIconColor);
        Assert.Equal(decorationConstraints, decoration.SuffixIconConstraints);
        Assert.Equal(decorationStyle, decoration.CounterStyle);
        Assert.False(decoration.Filled);
        Assert.Equal(decorationColor, decoration.FillColor);
        Assert.Equal(decorationColor, decoration.FocusColor);
        Assert.Equal(decorationColor, decoration.HoverColor);
        Assert.Equal(decorationInputBorder, decoration.ErrorBorder);
        Assert.Equal(decorationInputBorder, decoration.FocusedBorder);
        Assert.Equal(decorationInputBorder, decoration.FocusedErrorBorder);
        Assert.Equal(decorationInputBorder, decoration.DisabledBorder);
        Assert.Equal(decorationInputBorder, decoration.EnabledBorder);
        Assert.Equal(new OutlineInputBorder(), decoration.Border);
        Assert.False(decoration.AlignLabelWithHint);
        Assert.Equal(decorationConstraints, decoration.Constraints);
    }

    [Fact(DisplayName =
        "InputDecoration.applyDefaults accepts only a InputDecorationTheme or a InputDecorationThemeData")]
    public void InputDecorationApplyDefaultsAcceptsOnlyAInputDecorationThemeOrAInputDecorationThemeData()
    {
        using FrameworkDartTester tester = CreateTester();
        new InputDecoration().ApplyDefaults(new InputDecorationThemeData());
        Assert.Null(tester.TakeException());

        new InputDecoration().ApplyDefaults(new InputDecorationThemeData());
        Assert.Null(tester.TakeException());

    }

    [Fact(DisplayName = "InputDecorationThemeData.inputDecoration with WidgetState")]
    public void InputDecorationThemeDataInputDecorationWithWidgetState()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeStyle = WidgetStateTextStyle.ResolveWith(_ =>
        {
            return new TextStyle(Color: MaterialColors.Green);
        });

        var decorationStyle = WidgetStateTextStyle.ResolveWith(_ =>
        {
            return new TextStyle(Color: MaterialColors.Blue);
        });

        // InputDecorationThemeData arguments define InputDecoration properties.
        InputDecoration decoration = new InputDecoration().ApplyDefaults(new InputDecorationThemeData(
            labelStyle: themeStyle,
            helperStyle: themeStyle,
            hintStyle: themeStyle,
            errorStyle: themeStyle,
            isDense: true,
            contentPadding: EdgeInsets.All(1.0),
            prefixStyle: themeStyle,
            suffixStyle: themeStyle,
            counterStyle: themeStyle,
            filled: true,
            fillColor: MaterialColors.Red,
            focusColor: MaterialColors.Blue,
            border: InputBorder.None,
            alignLabelWithHint: true,
            constraints: new BoxConstraints(MinWidth: 10, MaxWidth: 20, MinHeight: 30, MaxHeight: 40)));

        Assert.Equal(themeStyle, decoration.LabelStyle);
        Assert.Equal(themeStyle, decoration.HelperStyle);
        Assert.Equal(themeStyle, decoration.HintStyle);
        Assert.Equal(themeStyle, decoration.ErrorStyle);
        Assert.True(decoration.IsDense);
        Assert.Equal(EdgeInsets.All(1.0), decoration.ContentPadding);
        Assert.Equal(themeStyle, decoration.PrefixStyle);
        Assert.Equal(themeStyle, decoration.SuffixStyle);
        Assert.Equal(themeStyle, decoration.CounterStyle);
        Assert.True(decoration.Filled);
        Assert.Equal(MaterialColors.Red, decoration.FillColor);
        Assert.Equal(InputBorder.None, decoration.Border);
        Assert.True(decoration.AlignLabelWithHint);
        Assert.Equal(
            new BoxConstraints(MinWidth: 10, MaxWidth: 20, MinHeight: 30, MaxHeight: 40),
            decoration.Constraints);

        // InputDecoration (baseDecoration) defines InputDecoration properties
        var border = WidgetStateInputBorder.ResolveWith(_ =>
        {
            return new OutlineInputBorder();
        });
        decoration = new InputDecoration(
            labelStyle: decorationStyle,
            helperStyle: decorationStyle,
            hintStyle: decorationStyle,
            errorStyle: decorationStyle,
            isDense: false,
            contentPadding: EdgeInsets.All(4.0),
            prefixStyle: decorationStyle,
            suffixStyle: decorationStyle,
            counterStyle: decorationStyle,
            filled: false,
            fillColor: MaterialColors.Blue,
            border: border,
            alignLabelWithHint: false,
            constraints: new BoxConstraints(
                MinWidth: 10,
                MaxWidth: 20,
                MinHeight: 30,
                MaxHeight: 40)).ApplyDefaults(new InputDecorationThemeData(
            labelStyle: themeStyle,
            helperStyle: themeStyle,
            helperMaxLines: 5,
            hintStyle: themeStyle,
            errorStyle: themeStyle,
            errorMaxLines: 4,
            isDense: true,
            contentPadding: EdgeInsets.All(1.0),
            prefixStyle: themeStyle,
            suffixStyle: themeStyle,
            counterStyle: themeStyle,
            filled: true,
            fillColor: MaterialColors.Red,
            focusColor: MaterialColors.Blue,
            border: InputBorder.None,
            alignLabelWithHint: true,
            constraints: new BoxConstraints(MinWidth: 40, MaxWidth: 30, MinHeight: 20, MaxHeight: 10)));

        Assert.Equal(decorationStyle, decoration.LabelStyle);
        Assert.Equal(decorationStyle, decoration.HelperStyle);
        Assert.Equal(5, decoration.HelperMaxLines);
        Assert.Equal(decorationStyle, decoration.HintStyle);
        Assert.Equal(decorationStyle, decoration.ErrorStyle);
        Assert.Equal(4, decoration.ErrorMaxLines);
        Assert.False(decoration.IsDense);
        Assert.Equal(EdgeInsets.All(4.0), decoration.ContentPadding);
        Assert.Equal(decorationStyle, decoration.PrefixStyle);
        Assert.Equal(decorationStyle, decoration.SuffixStyle);
        Assert.Equal(decorationStyle, decoration.CounterStyle);
        Assert.False(decoration.Filled);
        Assert.Equal(MaterialColors.Blue, decoration.FillColor);
        Assert.IsAssignableFrom<WidgetStateInputBorder>(decoration.Border);
        Assert.False(decoration.AlignLabelWithHint);
        Assert.Equal(
            new BoxConstraints(MinWidth: 10, MaxWidth: 20, MinHeight: 30, MaxHeight: 40),
            decoration.Constraints);
    }

    [Fact(DisplayName = "InputDecoration with WidgetStateInputBorder")]
    public void InputDecorationWithWidgetStateInputBorder()
    {
        using FrameworkDartTester tester = CreateTester();
        var outlineInputBorder = WidgetStateInputBorder.FromMap(
        [
            new(
                WidgetState.Focused,
                new OutlineInputBorder(borderSide: new BorderSide(color: MaterialColors.Blue, width: 4.0))),
            new(
                WidgetState.Hovered,
                new OutlineInputBorder(borderSide: new BorderSide(color: MaterialColors.Cyan, width: 8.0))),
            new(WidgetStatesConstraint.Any, new OutlineInputBorder()),
        ]);

        RenderObject GetBorder()
        {
            return tester.RenderObject<RenderObject>(Find.Descendant(
                of: Find.ByType<TextField>(),
                matching: Find.ByType<CustomPaint>()));
        }

        var focusNode = new FocusNode();

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new TextField(
            focusNode: focusNode,
            decoration: new InputDecoration(border: outlineInputBorder)))));
        PaintAssert.Paints(GetBorder(), PaintPattern.Paints.RRect(strokeWidth: 1.0));

        focusNode.RequestFocus();
        tester.PumpAndSettle();
        PaintAssert.Paints(GetBorder(), PaintPattern.Paints.RRect(color: MaterialColors.Blue, strokeWidth: 4.0));

        focusNode.Unfocus();
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.ByType<TextField>()));
        tester.PumpAndSettle();
        PaintAssert.Paints(GetBorder(), PaintPattern.Paints.RRect(color: MaterialColors.Cyan, strokeWidth: 8.0));

        focusNode.Dispose();
    }

    [Fact(DisplayName = "InputDecorator constrained to 0x0")]
    public void InputDecoratorConstrainedTo0x0()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/17710
        tester.PumpWidget(new Material.Material(child: new Directionality(
            textDirection: TextDirection.Ltr,
            child: new UnconstrainedBox(child: new ConstrainedBox(
                constraints: BoxConstraints.Tight(Size.Zero),
                child: new InputDecorator(decoration: new InputDecoration(
                    labelText: "XP",
                    border: new OutlineInputBorder())))))));
    }

    [DebugOnlyFact(DisplayName = "InputDecorationThemeData implements debugFillDescription")]
    public void InputDecorationThemeDataImplementsDebugFillDescription()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        var constraints = new BoxConstraints(MinWidth: 10, MaxWidth: 10, MinHeight: 30, MaxHeight: 30);
        new InputDecorationThemeData(
            labelStyle: new TextStyle(),
            floatingLabelStyle: new TextStyle(),
            helperStyle: new TextStyle(),
            helperMaxLines: 6,
            hintStyle: new TextStyle(),
            errorStyle: new TextStyle(),
            errorMaxLines: 5,
            floatingLabelBehavior: FloatingLabelBehavior.Never,
            floatingLabelAlignment: FloatingLabelAlignment.Center,
            isDense: true,
            contentPadding: EdgeInsetsDirectional.Only(start: 40.0, top: 12.0, bottom: 12.0),
            isCollapsed: true,
            iconColor: MaterialColors.Red,
            prefixIconColor: MaterialColors.Blue,
            prefixIconConstraints: constraints,
            prefixStyle: new TextStyle(),
            suffixIconColor: MaterialColors.Blue,
            suffixIconConstraints: constraints,
            suffixStyle: new TextStyle(),
            counterStyle: new TextStyle(),
            filled: true,
            fillColor: MaterialColors.Red,
            activeIndicatorBorder: new BorderSide(),
            outlineBorder: new BorderSide(),
            focusColor: MaterialColors.Blue,
            hoverColor: MaterialColors.Green,
            errorBorder: new UnderlineInputBorder(),
            focusedBorder: new UnderlineInputBorder(),
            focusedErrorBorder: new UnderlineInputBorder(),
            disabledBorder: new UnderlineInputBorder(),
            enabledBorder: new UnderlineInputBorder(),
            border: new UnderlineInputBorder(),
            alignLabelWithHint: true,
            constraints: constraints).DebugFillProperties(builder);
        List<string> description = builder.Properties.Where(
            n => !n.IsFiltered(DiagnosticLevel.Info)).Select<DiagnosticsNode, string>(n => n.ToString()).ToList();
        Assert.Equal(
            new List<string> {
                "labelStyle: TextStyle(<all styles inherited>)",
                "floatingLabelStyle: TextStyle(<all styles inherited>)",
                "helperStyle: TextStyle(<all styles inherited>)",
                "helperMaxLines: 6",
                "hintStyle: TextStyle(<all styles inherited>)",
                "errorStyle: TextStyle(<all styles inherited>)",
                "errorMaxLines: 5",
                "floatingLabelBehavior: FloatingLabelBehavior.never",
                "floatingLabelAlignment: FloatingLabelAlignment.center",
                "isDense: true",
                "contentPadding: EdgeInsetsDirectional(40.0, 12.0, 0.0, 12.0)",
                "isCollapsed: true",
                $"iconColor: MaterialColor(primary value: {new Color(0xfff44336)})",
                $"prefixIconColor: MaterialColor(primary value: {new Color(0xff2196f3)})",
                "prefixIconConstraints: BoxConstraints(w=10.0, h=30.0)",
                "prefixStyle: TextStyle(<all styles inherited>)",
                $"suffixIconColor: MaterialColor(primary value: {new Color(0xff2196f3)})",
                "suffixIconConstraints: BoxConstraints(w=10.0, h=30.0)",
                "suffixStyle: TextStyle(<all styles inherited>)",
                "counterStyle: TextStyle(<all styles inherited>)",
                "filled: true",
                $"fillColor: MaterialColor(primary value: {new Color(0xfff44336)})",
                "activeIndicatorBorder: BorderSide",
                "outlineBorder: BorderSide",
                $"focusColor: MaterialColor(primary value: {new Color(0xff2196f3)})",
                $"hoverColor: MaterialColor(primary value: {new Color(0xff4caf50)})",
                "errorBorder: UnderlineInputBorder()",
                "focusedBorder: UnderlineInputBorder()",
                "focusedErrorBorder: UnderlineInputBorder()",
                "disabledBorder: UnderlineInputBorder()",
                "enabledBorder: UnderlineInputBorder()",
                "border: UnderlineInputBorder()",
                "alignLabelWithHint: true",
                "constraints: BoxConstraints(w=10.0, h=30.0)"
             },
            description);
    }

    [Fact(DisplayName = "InputDecorator label width isn't affected by prefix or suffix")]
    public void InputDecoratorLabelWidthIsnTAffectedByPrefixOrSuffix()
    {
        using FrameworkDartTester tester = CreateTester();
        string labelText = "My Label";
        string prefixText = "The five boxing wizards jump quickly.";
        string suffixText = "Suffix";

        Widget GetLabeledInputDecorator(bool showFix)
        {
            return new MaterialApp(home: new Material.Material(child: new Builder(builder: context =>
            {
                return new Theme(
                    data: Theme.Of(context),
                    child: new Align(
                        alignment: Alignment.TopLeft,
                        child: new TextField(decoration: new InputDecoration(
                            icon: new Icon(Icons.Assistant),
                            prefixText: showFix ? prefixText : null,
                            suffixText: showFix ? suffixText : null,
                            suffixIcon: new Icon(Icons.Threesixty),
                            labelText: labelText))));
            })));
        }

        // Build with no prefix or suffix.
        tester.PumpWidget(GetLabeledInputDecorator(false));

        // Get the width of the label when there is no prefix/suffix.
        Finds.Nothing(Find.Text(prefixText));
        Finds.Nothing(Find.Text(suffixText));
        double labelWidth = tester.GetSize(Find.Text(labelText)).Width;

        // Build with a prefix and suffix.
        tester.PumpWidget(GetLabeledInputDecorator(true));

        // The prefix and suffix exist but aren't visible. They have not affected
        // the width of the label.
        Finds.OneWidget(Find.Text(prefixText));
        Assert.Equal(0.0, GetOpacity(tester, prefixText));
        Finds.OneWidget(Find.Text(suffixText));
        Assert.Equal(0.0, GetOpacity(tester, suffixText));
        Assert.Equal(labelWidth, tester.GetSize(Find.Text(labelText)).Width);

        // Tap to focus.
        tester.Tap(Find.ByType<TextField>());
        // TODO(bleroux): investigate why this pumpAndSettle is required.
        tester.PumpAndSettle();

        // The prefix and suffix are visible, and the label is floating and still
        // hasn't had its width affected.
        Assert.Equal(labelWidth, tester.GetSize(Find.Text(labelText)).Width);
        Assert.Equal(1.0, GetOpacity(tester, prefixText));
    }

    [Fact(DisplayName = "Prefix and suffix are not visible when decorator is empty")]
    public void PrefixAndSuffixAreNotVisibleWhenDecoratorIsEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        string prefixText = "Prefix";
        string suffixText = "Suffix";

        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(
                filled: true,
                labelText: LabelText,
                prefixText: prefixText,
                suffixText: suffixText)));

        // Prefix and suffix are hidden.
        Assert.Equal(0.0, GetOpacity(tester, prefixText));
        Assert.Equal(0.0, GetOpacity(tester, suffixText));
    }

    [Fact(DisplayName =
        "Prefix and suffix are visible when decorator is empty and floating behavior is FloatingBehavior.always")]
    public void PrefixAndSuffixAreVisibleWhenDecoratorIsEmptyAndFloatingBehaviorIsFloatingBehaviorAlways()
    {
        using FrameworkDartTester tester = CreateTester();
        string prefixText = "Prefix";
        string suffixText = "Suffix";

        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            decoration: new InputDecoration(
                filled: true,
                labelText: LabelText,
                prefixText: prefixText,
                suffixText: suffixText,
                floatingLabelBehavior: FloatingLabelBehavior.Always)));

        // Prefix and suffix are visible.
        Assert.Equal(1.0, GetOpacity(tester, prefixText));
        Assert.Equal(1.0, GetOpacity(tester, suffixText));
    }

    [Fact(DisplayName =
        "OutlineInputBorder and InputDecorator long labels and in Floating, the width should ignore the icon width")]
    public void OutlineInputBorderAndInputDecoratorLongLabelsAndInFloatingTheWidthShouldIgnoreTheIconWidth()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/64427.
        string labelText = "Flutter is Google’s UI toolkit for building beautiful, natively compiled applications "
            + "for mobile, web, and desktop from a single codebase.";

        Widget GetLabeledInputDecorator(FloatingLabelBehavior floatingLabelBehavior) =>
            new MaterialApp(home: new MaterialApp(home: new Scaffold(body: new SizedBox(
                width: 300,
                child: new TextField(decoration: new InputDecoration(
                    border: new OutlineInputBorder(borderSide: new BorderSide(color: MaterialColors.GreenAccent)),
                    suffixIcon: new Icon(Icons.ArrowDropDown),
                    floatingLabelBehavior: floatingLabelBehavior,
                    labelText: labelText))))));

        tester.PumpWidget(GetLabeledInputDecorator(FloatingLabelBehavior.Never));

        double labelWidth = GetLabelRect(tester).Width;

        tester.PumpWidget(GetLabeledInputDecorator(FloatingLabelBehavior.Always));
        tester.Pump(KTransitionDuration);

        double floatedLabelWidth = GetLabelRect(tester).Width;

        Assert.True(floatedLabelWidth > labelWidth);

        Widget target = GetLabeledInputDecorator(FloatingLabelBehavior.Auto);
        tester.PumpWidget(target);
        tester.Pump(KTransitionDuration);

        Assert.Equal(labelWidth, GetLabelRect(tester).Width);

        // Click for Focus.
        tester.Tap(Find.ByType<TextField>());
        // Default animation duration is 167ms.
        tester.PumpFrames(target, Ms(80));

        Assert.True(GetLabelRect(tester).Width > labelWidth);
        Assert.True(GetLabelRect(tester).Width <= floatedLabelWidth);

        tester.Pump(KTransitionDuration);

        Assert.Equal(floatedLabelWidth, GetLabelRect(tester).Width);
    }

    [Fact(DisplayName = "given enough space, constrained and unconstrained heights result in the same size widget")]
    public void GivenEnoughSpaceConstrainedAndUnconstrainedHeightsResultInTheSameSizeWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/65572.
        var keyUnconstrained = new UniqueKey();
        var keyConstrained = new UniqueKey();

        Widget GetInputDecorator(VisualDensity visualDensity)
        {
            return new MaterialApp(home: new Material.Material(child: new Builder(builder: context =>
            {
                return new Theme(
                    data: (Theme.Of(context) with { VisualDensity = visualDensity }),
                    child: new Center(child: new Row(children: [
                        new SizedBox(width: 35.0, child: new TextField(key: keyUnconstrained)),
                        new SizedBox(width: 35.0, height: 48.0, child: new TextField(key: keyConstrained))
                    ])));
            })));
        }

        tester.PumpWidget(GetInputDecorator(VisualDensity.Standard));
        double constrainedHeight = tester.GetSize(Find.ByKey(keyConstrained)).Height;
        double unConstrainedHeight = tester.GetSize(Find.ByKey(keyUnconstrained)).Height;
        Assert.Equal(unConstrainedHeight, constrainedHeight);

        tester.PumpWidget(GetInputDecorator(VisualDensity.Compact));
        double constrainedHeightCompact = tester.GetSize(Find.ByKey(keyConstrained)).Height;
        double unConstrainedHeightCompact = tester.GetSize(Find.ByKey(keyUnconstrained)).Height;
        Assert.Equal(unConstrainedHeightCompact, constrainedHeightCompact);
    }

    [Fact(DisplayName = "A vertically constrained TextField still positions its text inside of itself")]
    public void AVerticallyConstrainedTextFieldStillPositionsItsTextInsideOfItself()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new TextEditingController(text: "A");
        AddTearDown(() => controller.Dispose());
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: new SizedBox(
            width: 200,
            height: 28,
            child: new TextField(controller: controller))))));

        double textFieldTop = tester.GetTopLeft(Find.ByType<TextField>()).Dy;
        double textFieldBottom = tester.GetBottomLeft(Find.ByType<TextField>()).Dy;
        double textTop = tester.GetTopLeft(Find.Text("A")).Dy;

        // The text is inside the field.
        Assert.True(tester.GetSize(Find.Text("A")).Height < textFieldBottom - textFieldTop);
        Assert.True(textTop > textFieldTop);
        Assert.True(textTop < textFieldBottom);
    }

    [Fact(DisplayName = "Visual density is included in the intrinsic height calculation")]
    public void VisualDensityIsIncludedInTheIntrinsicHeightCalculation()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new UniqueKey();
        var intrinsicHeightKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Builder(builder: context =>
        {
            return new Theme(
                data: (Theme.Of(context) with { VisualDensity = VisualDensity.Compact }),
                child: new Center(child: new Row(children: [
                    new SizedBox(width: 35.0, child: new TextField(key: key)),
                    new SizedBox(
                        width: 35.0,
                        child: new IntrinsicHeight(child: new TextField(key: intrinsicHeightKey)))
                ])));
        }))));

        double height = tester.GetSize(Find.ByKey(key)).Height;
        double intrinsicHeight = tester.GetSize(Find.ByKey(intrinsicHeightKey)).Height;
        Assert.Equal(height, intrinsicHeight);
    }

    [Fact(DisplayName = "Min intrinsic height for TextField with no content padding")]
    public void MinIntrinsicHeightForTextFieldWithNoContentPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for: https://github.com/flutter/flutter/issues/75509
        tester.PumpWidget(new MaterialApp(home: new Material
            .Material(child: new Center(child: new IntrinsicHeight(child: new Column(children: [
            new TextField(decoration: new InputDecoration(
                labelText: "Label Text",
                helperText: "Helper Text",
                contentPadding: EdgeInsets.Zero))
        ]))))));

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Min intrinsic height for TextField with prefix icon")]
    public void MinIntrinsicHeightForTextFieldWithPrefixIcon()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new TextEditingController(text: "input");
        AddTearDown(() => controller.Dispose());

        // Regression test for: https://github.com/flutter/flutter/issues/87403
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: new SizedBox(
            width: 100.0,
            child: new IntrinsicHeight(child: new Column(children: [
                new TextField(
                    controller: controller,
                    maxLines: null,
                    decoration: new InputDecoration(prefixIcon: new Icon(Icons.Search)))
            ])))))));

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Min intrinsic height for TextField with suffix icon")]
    public void MinIntrinsicHeightForTextFieldWithSuffixIcon()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new TextEditingController(text: "input");
        AddTearDown(() => controller.Dispose());

        // Regression test for: https://github.com/flutter/flutter/issues/87403
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: new SizedBox(
            width: 100.0,
            child: new IntrinsicHeight(child: new Column(children: [
                new TextField(
                    controller: controller,
                    maxLines: null,
                    decoration: new InputDecoration(suffixIcon: new Icon(Icons.Search)))
            ])))))));

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Min intrinsic height for TextField with prefix")]
    public void MinIntrinsicHeightForTextFieldWithPrefix()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new TextEditingController(text: "input");
        AddTearDown(() => controller.Dispose());

        // Regression test for: https://github.com/flutter/flutter/issues/87403
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: new SizedBox(
            width: 100.0,
            child: new IntrinsicHeight(child: new Column(children: [
                new TextField(
                    controller: controller,
                    maxLines: null,
                    decoration: new InputDecoration(prefix: new Text("prefix")))
            ])))))));

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Min intrinsic height for TextField with suffix")]
    public void MinIntrinsicHeightForTextFieldWithSuffix()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new TextEditingController(text: "input");
        AddTearDown(() => controller.Dispose());

        // Regression test for: https://github.com/flutter/flutter/issues/87403
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: new SizedBox(
            width: 100.0,
            child: new IntrinsicHeight(child: new Column(children: [
                new TextField(
                    controller: controller,
                    maxLines: null,
                    decoration: new InputDecoration(suffix: new Text("suffix")))
            ])))))));

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Min intrinsic height for TextField with icon")]
    public void MinIntrinsicHeightForTextFieldWithIcon()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new TextEditingController(text: "input");
        AddTearDown(() => controller.Dispose());

        // Regression test for: https://github.com/flutter/flutter/issues/87403
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: new SizedBox(
            width: 100.0,
            child: new IntrinsicHeight(child: new Column(children: [
                new TextField(
                    controller: controller,
                    maxLines: null,
                    decoration: new InputDecoration(icon: new Icon(Icons.Search)))
            ])))))));

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Min intrinsic height calculation should not impact the container height")]
    public void MinIntrinsicHeightCalculationShouldNotImpactTheContainerHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        string helperText = "0123456789";

        Widget BuildDecoration(double width)
        {
            return new MaterialApp(home: new Scaffold(body: new SizedBox(
                width: width,
                child: new IntrinsicHeight(child: new InputDecorator(decoration: new InputDecoration(
                    filled: true,
                    labelText: LabelText,
                    helperText: helperText,
                    helperMaxLines: 2))))));
        }

        // Build once with enough width for the helper to fit in one line.
        tester.PumpWidget(BuildDecoration(width: 300));
        double defaultContainerHeight = GetContainerRect(tester).Height;

        // Build once with a smaller width that will force the helper text to wrap.
        tester.PumpWidget(BuildDecoration(width: 150));

        // The container height should be the same as before.
        Assert.Equal(defaultContainerHeight, GetContainerRect(tester).Height);
    }

    private static readonly Dictionary<string, InputDecoration> Decorations = new Dictionary<string, InputDecoration>
    {
        ["isDense and isCollapsed"] = new InputDecoration(
            isDense: true,
            isCollapsed: true,
            contentPadding: EdgeInsets.Zero,
            border: InputBorder.None,
            hintText: HintText),
        ["isDense with zero content padding"] = new InputDecoration(
            isDense: true,
            contentPadding: EdgeInsets.Zero,
            hintText: HintText),
        ["isCollapsed"] = new InputDecoration(isCollapsed: true, hintText: HintText),
        ["InputDecoration.collapsed"] = InputDecoration.Collapsed(hintText: HintText)
    };

    private static readonly Dictionary<string, VisualDensity> VisualDensities = new Dictionary<string, VisualDensity>
    {
        ["standard"] = VisualDensity.Standard,
        ["compact"] = VisualDensity.Compact
    };

    [Fact(DisplayName = "${entry.key} with ${density.key} visual density")]
    public void WithVisualDensity()
    {
        foreach (KeyValuePair<string, VisualDensity> density in VisualDensities.AsEnumerable())
        {
            foreach (KeyValuePair<string, InputDecoration> entry in Decorations.AsEnumerable())
            {
                using FrameworkDartTester tester = CreateTester();
                tester.PumpWidget(new MaterialApp(
                    theme: new ThemeData(visualDensity: density.Value),
                    home: new Material.Material(child: new Center(child: new SizedBox(
                        width: 200.0,
                        child: new TextField(decoration: entry.Value))))));

                RenderBox decorator = tester.RenderObject<RenderBox>(Find.ByType<InputDecorator>());
                Assert.Equal(decorator.Size.Height, decorator.GetMinIntrinsicHeight(200.0));
                Assert.Equal(decorator.Size.Height, decorator.GetMaxIntrinsicHeight(200.0));
            }
        }
    }

    private static readonly EdgeInsetsGeometry Padding = EdgeInsetsDirectional.Only(end: 24, start: 12);

    private static readonly InputDecoration DecorationWithoutIcons = new InputDecoration(contentPadding: Padding);

    private static readonly InputDecoration DecorationWithPrefix = new InputDecoration(
        contentPadding: Padding,
        prefixIcon: new Icon(Icons.Search));

    private static readonly InputDecoration DecorationWithSuffix = new InputDecoration(
        contentPadding: Padding,
        suffixIcon: new Icon(Icons.Search));

    private static readonly InputDecoration DecorationWithAffixes = new InputDecoration(
        contentPadding: Padding,
        prefixIcon: new Icon(Icons.Search),
        suffixIcon: new Icon(Icons.Search));

    private static Size MeasureText(FrameworkDartTester tester, InputDecoration decoration, TextDirection direction)
    {
        tester.PumpWidget(BuildInputDecorator(
            decoration: decoration,
            useIntrinsicWidth: true,
            textDirection: direction));
        return tester.RenderObject<RenderBox>(FindInputText()).Size;
    }

    [Fact(DisplayName = "with prefixIcon in LTR")]
    public void WithPrefixIconInLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        Size textSizeWithoutIcon = MeasureText(tester, DecorationWithoutIcons, TextDirection.Ltr);
        Size textSizeWithPrefixIcon = MeasureText(tester, DecorationWithPrefix, TextDirection.Ltr);

        Assert.Equal(textSizeWithoutIcon.Width, textSizeWithPrefixIcon.Width);
    }

    [Fact(DisplayName = "with suffixIcon in LTR")]
    public void WithSuffixIconInLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        Size textSizeWithoutIcon = MeasureText(tester, DecorationWithoutIcons, TextDirection.Ltr);
        Size textSizeWithSuffixIcon = MeasureText(tester, DecorationWithSuffix, TextDirection.Ltr);

        Assert.Equal(textSizeWithoutIcon.Width, textSizeWithSuffixIcon.Width);
    }

    [Fact(DisplayName = "with prefixIcon and suffixIcon in LTR")]
    public void WithPrefixIconAndSuffixIconInLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        Size textSizeWithoutIcon = MeasureText(tester, DecorationWithoutIcons, TextDirection.Ltr);
        Size textSizeWithIcons = MeasureText(tester, DecorationWithAffixes, TextDirection.Ltr);

        Assert.Equal(textSizeWithoutIcon.Width, textSizeWithIcons.Width);
    }

    [Fact(DisplayName = "with prefixIcon in RTL")]
    public void WithPrefixIconInRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        Size textSizeWithoutIcon = MeasureText(tester, DecorationWithoutIcons, TextDirection.Rtl);
        Size textSizeWithPrefixIcon = MeasureText(tester, DecorationWithPrefix, TextDirection.Rtl);

        Assert.Equal(textSizeWithoutIcon.Width, textSizeWithPrefixIcon.Width);
    }

    [Fact(DisplayName = "with suffixIcon in RTL")]
    public void WithSuffixIconInRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        Size textSizeWithoutIcon = MeasureText(tester, DecorationWithoutIcons, TextDirection.Rtl);
        Size textSizeWithSuffixIcon = MeasureText(tester, DecorationWithSuffix, TextDirection.Rtl);

        Assert.Equal(textSizeWithoutIcon.Width, textSizeWithSuffixIcon.Width);
    }

    [Fact(DisplayName = "with prefixIcon and suffixIcon in RTL")]
    public void WithPrefixIconAndSuffixIconInRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        Size textSizeWithoutIcon = MeasureText(tester, DecorationWithoutIcons, TextDirection.Rtl);
        Size textSizeWithIcons = MeasureText(tester, DecorationWithAffixes, TextDirection.Rtl);

        Assert.Equal(textSizeWithoutIcon.Width, textSizeWithIcons.Width);
    }

    [Fact(DisplayName = "depends on hint width and content width when decorator is empty")]
    public void DependsOnHintWidthAndContentWidthWhenDecoratorIsEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        var decorationWithHint = new InputDecoration(contentPadding: EdgeInsets.Zero, hintText: "Hint");
        double hintTextWidth = 66.0;
        double smallContentWidth = 20.0;
        double largeContentWidth = 80.0;

        tester.PumpWidget(BuildInputDecorator(
            decoration: decorationWithHint,
            useIntrinsicWidth: true,
            isEmpty: true,
            child: new SizedBox(width: smallContentWidth)));

        // Decorator width depends on the hint because the hint is larger than the content.
        Assert.Equal(hintTextWidth, GetDecoratorRect(tester).Width);

        tester.PumpWidget(BuildInputDecorator(
            decoration: decorationWithHint,
            useIntrinsicWidth: true,
            isEmpty: true,
            child: new SizedBox(width: largeContentWidth)));

        // Decorator width depends on the content because the content is larger than the hint.
        Assert.Equal(largeContentWidth, GetDecoratorRect(tester).Width);
    }

    // Regression test for https://github.com/flutter/flutter/issues/93337.
    [Fact(DisplayName = "depends on content width when decorator is not empty and maintainHintSize is false")]
    public void DependsOnContentWidthWhenDecoratorIsNotEmptyAndMaintainHintSizeIsFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        var decorationWithHint = new InputDecoration(
            contentPadding: EdgeInsets.Zero,
            hintText: "Hint",
            maintainHintSize: false);
        double contentWidth = 20.0;

        tester.PumpWidget(BuildInputDecorator(
            decoration: decorationWithHint,
            useIntrinsicWidth: true,
            child: new SizedBox(width: contentWidth)));

        // The hint width is ignored even if larger than the content width.
        Assert.Equal(contentWidth, GetDecoratorRect(tester).Width);
    }

    // Regression test for https://github.com/flutter/flutter/issues/93337.
    [Fact(DisplayName = "depends on hint width when decorator is not empty and maintainHintSize is true")]
    public void DependsOnHintWidthWhenDecoratorIsNotEmptyAndMaintainHintSizeIsTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        var decorationWithHint = new InputDecoration(contentPadding: EdgeInsets.Zero, hintText: "Hint");
        double contentWidth = 20.0;

        tester.PumpWidget(BuildInputDecorator(
            decoration: decorationWithHint,
            useIntrinsicWidth: true,
            child: new SizedBox(width: contentWidth)));

        double hintTextWidth = 66.0;
        Assert.Equal(hintTextWidth, GetDecoratorRect(tester).Width);
    }

    [Fact(DisplayName = "does not depend on label width when decorator is empty and maintainLabelSize is false")]
    public void DoesNotDependOnLabelWidthWhenDecoratorIsEmptyAndMaintainLabelSizeIsFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        double labelWidth = 30;
        var decorationWithLabel = new InputDecoration(
            contentPadding: EdgeInsets.Zero,
            label: new SizedBox(width: labelWidth));

        tester.PumpWidget(BuildInputDecorator(
            decoration: decorationWithLabel,
            useIntrinsicWidth: true,
            isEmpty: true,
            child: SizedBox.Shrink()));

        // The label width is ignored even if larger than the content width.
        Assert.Equal(0.0, GetDecoratorRect(tester).Width);
    }

    [Fact(DisplayName = "depends on label width when decorator is empty and maintainLabelSize is true")]
    public void DependsOnLabelWidthWhenDecoratorIsEmptyAndMaintainLabelSizeIsTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        double labelWidth = 30;
        var decorationWithLabel = new InputDecoration(
            contentPadding: EdgeInsets.Zero,
            label: new SizedBox(width: labelWidth),
            maintainLabelSize: true);

        tester.PumpWidget(BuildInputDecorator(
            decoration: decorationWithLabel,
            useIntrinsicWidth: true,
            isEmpty: true,
            child: SizedBox.Shrink()));

        Assert.Equal(labelWidth, GetDecoratorRect(tester).Width);
    }

    [Fact(DisplayName = "does not depend on label width when decorator is not empty and maintainLabelSize is false")]
    public void DoesNotDependOnLabelWidthWhenDecoratorIsNotEmptyAndMaintainLabelSizeIsFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        double contentWidth = 20.0;
        double labelWidth = 30;
        var decorationWithLabel = new InputDecoration(
            contentPadding: EdgeInsets.Zero,
            label: new SizedBox(width: labelWidth));

        tester.PumpWidget(BuildInputDecorator(
            decoration: decorationWithLabel,
            useIntrinsicWidth: true,
            child: new SizedBox(width: contentWidth)));

        // The label width is ignored even if larger than the content width.
        Assert.Equal(contentWidth, GetDecoratorRect(tester).Width);
    }

    [Fact(DisplayName = "depends on label width when decorator is not empty and maintainLabelSize is true")]
    public void DependsOnLabelWidthWhenDecoratorIsNotEmptyAndMaintainLabelSizeIsTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        double contentWidth = 20.0;
        double labelWidth = 30;
        var decorationWithLabel = new InputDecoration(
            contentPadding: EdgeInsets.Zero,
            label: new SizedBox(width: labelWidth),
            maintainLabelSize: true);

        tester.PumpWidget(BuildInputDecorator(
            decoration: decorationWithLabel,
            useIntrinsicWidth: true,
            child: new SizedBox(width: contentWidth)));

        Assert.Equal(labelWidth, GetDecoratorRect(tester).Width);
    }

    [Fact(DisplayName = "Ensure the height of labelStyle remains unchanged when TextField is focused")]
    public void EnsureTheHeightOfLabelStyleRemainsUnchangedWhenTextFieldIsFocused()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/141448.
        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new TextField(
            focusNode: focusNode,
            decoration: new InputDecoration(labelText: "label")))));
        TextStyle beforeStyle = GetLabelStyle(tester);
        // Focused.
        focusNode.RequestFocus();
        tester.Pump(KTransitionDuration);

        Assert.Equal(beforeStyle.Height, GetLabelStyle(tester).Height);
    }

    [Fact(DisplayName = "InputDecorationThemeData.copyWith keeps original iconColor")]
    public void InputDecorationThemeDataCopyWithKeepsOriginalIconColor()
    {
        var original = new InputDecorationThemeData(iconColor: new Color(0xDEADBEEF));
        Assert.Equal(new Color(0xDEADBEEF), original.IconColor);
        Assert.NotEqual(new Color(0xDEADCAFE), original.FillColor);
        InputDecorationThemeData copy1 = original.CopyWith(fillColor: new Color(0xDEADCAFE));
        Assert.Equal(new Color(0xDEADBEEF), copy1.IconColor);
        Assert.Equal(new Color(0xDEADCAFE), copy1.FillColor);
        InputDecorationThemeData copy2 = original.CopyWith(iconColor: new Color(0xDEADCAFE));
        Assert.Equal(new Color(0xDEADCAFE), copy2.IconColor);
        Assert.NotEqual(new Color(0xDEADCAFE), copy2.FillColor);
    }

    [Fact(DisplayName = "InputDecorationThemeData copyWith, ==, hashCode basics")]
    public void InputDecorationThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new InputDecorationThemeData().CopyWith(), new InputDecorationThemeData());
        Assert.Equal(
            new InputDecorationThemeData().CopyWith().GetHashCode(),
            new InputDecorationThemeData().GetHashCode());
    }

    [Fact(DisplayName = "InputDecorationThemeData copyWith correctly copies and replaces values")]
    public void InputDecorationThemeDataCopyWithCorrectlyCopiesAndReplacesValues()
    {
        var original = new InputDecorationThemeData(
            focusColor: MaterialColors.Orange,
            fillColor: MaterialColors.Green);
        InputDecorationThemeData copy = original.CopyWith(
            focusColor: MaterialColors.Yellow,
            fillColor: MaterialColors.Blue);

        Assert.Equal(MaterialColors.Orange, original.FocusColor);
        Assert.Equal(MaterialColors.Green, original.FillColor);
        Assert.Equal(MaterialColors.Yellow, copy.FocusColor);
        Assert.Equal(MaterialColors.Blue, copy.FillColor);
    }

    [Fact(DisplayName = "labelStyle")]
    public void LabelStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        var labelStyle = new TextStyle(Color: MaterialColors.Indigo);
        tester.PumpWidget(BuildInputDecorator(
            localInputDecorationTheme: new InputDecorationThemeData(labelStyle: labelStyle),
            decoration: new InputDecoration(labelText: LabelText)));

        Assert.Equal(labelStyle.Color, GetLabelStyle(tester).Color);
    }

    [Fact(DisplayName = "floatingLabelStyle")]
    public void FloatingLabelStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        var floatingLabelStyle = new TextStyle(Color: MaterialColors.Indigo);
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            localInputDecorationTheme: new InputDecorationThemeData(floatingLabelStyle: floatingLabelStyle),
            decoration: new InputDecoration(labelText: LabelText)));

        Assert.Equal(floatingLabelStyle.Color, GetLabelStyle(tester).Color);
    }

    [Fact(DisplayName = "helperStyle")]
    public void HelperStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        var helperStyle = new TextStyle(Color: MaterialColors.Indigo);
        tester.PumpWidget(BuildInputDecorator(
            localInputDecorationTheme: new InputDecorationThemeData(helperStyle: helperStyle),
            decoration: new InputDecoration(labelText: LabelText, helperText: HelperText)));

        Assert.Equal(helperStyle.Color, GetHelperStyle(tester).Color);
    }

    [Fact(DisplayName = "helperMaxLines")]
    public void HelperMaxLines()
    {
        using FrameworkDartTester tester = CreateTester();
        int helperMaxLines = 2;
        tester.PumpWidget(BuildInputDecorator(
            localInputDecorationTheme: new InputDecorationThemeData(helperMaxLines: helperMaxLines),
            decoration: new InputDecoration(labelText: LabelText, helperText: ThreeLines)));

        double helperGap = 4.0;
        double helperHeight = 16.0;
        double containerHeight = 56.0;
        Rect helperRect = tester.GetRect(Find.Text(ThreeLines));
        Near(helperHeight * helperMaxLines, helperRect.Height, 0.25);
        Near(containerHeight + helperGap + helperHeight * helperMaxLines, GetDecoratorRect(tester).Height, 0.25);
    }

    [Fact(DisplayName = "hintStyle")]
    public void HintStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        var hintStyle = new TextStyle(Color: MaterialColors.Indigo);
        tester.PumpWidget(BuildInputDecorator(
            localInputDecorationTheme: new InputDecorationThemeData(hintStyle: hintStyle),
            decoration: new InputDecoration(labelText: LabelText, hintText: HintText)));

        Assert.Equal(hintStyle.Color, GetHintStyle(tester).Color);
    }

    [Fact(DisplayName = "hintFadeDuration")]
    public void HintFadeDuration()
    {
        using FrameworkDartTester tester = CreateTester();
        var hintFadeDuration = Ms(404);

        // Build once with empty content.
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            localInputDecorationTheme: new InputDecorationThemeData(hintFadeDuration: hintFadeDuration),
            decoration: new InputDecoration(hintText: HintText)));

        // Hint is visible (opacity 1.0).
        Assert.Equal(1.0, GetHintOpacity(tester));

        // Rebuild with non-empty content.
        tester.PumpWidget(BuildInputDecorator(
            localInputDecorationTheme: new InputDecorationThemeData(hintFadeDuration: hintFadeDuration),
            decoration: new InputDecoration(hintText: HintText)));

        // The hint's opacity animates from 1.0 to 0.0.
        // The animation's default duration is 20ms.
        tester.Pump(Ms(200));
        double hintOpacity200ms = GetHintOpacity(tester);
        InExclusiveRange(0.0, 1.0, hintOpacity200ms);
        tester.Pump(Ms(200));
        double hintOpacity400ms = GetHintOpacity(tester);
        InExclusiveRange(0.0, hintOpacity200ms, hintOpacity400ms);
        tester.Pump(Ms(4));
        Assert.Equal(0.0, GetHintOpacity(tester));
    }

    [Fact(DisplayName = "hintMaxLines")]
    public void HintMaxLines()
    {
        using FrameworkDartTester tester = CreateTester();
        int hintMaxLines = 2;
        tester.PumpWidget(BuildInputDecorator(
            localInputDecorationTheme: new InputDecorationThemeData(hintMaxLines: hintMaxLines),
            decoration: InputDecoration.Collapsed(hintText: ThreeLines)));

        double hintLineHeight = 24.0; // Font size = 16 and font height = 1.5.
        Assert.Equal(new Size(800.0, hintMaxLines * hintLineHeight), GetDecoratorRect(tester).Size);
    }

    [Fact(DisplayName = "errorStyle")]
    public void ErrorStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        var errorStyle = new TextStyle(Color: MaterialColors.Indigo);
        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            localInputDecorationTheme: new InputDecorationThemeData(errorStyle: errorStyle),
            decoration: new InputDecoration(labelText: LabelText, errorText: ErrorText)));

        Assert.Equal(errorStyle.Color, GetErrorStyle(tester).Color);
    }

    [Fact(DisplayName = "errorMaxLines")]
    public void ErrorMaxLines()
    {
        using FrameworkDartTester tester = CreateTester();
        int errorMaxLines = 2;
        tester.PumpWidget(BuildInputDecorator(
            localInputDecorationTheme: new InputDecorationThemeData(errorMaxLines: errorMaxLines),
            decoration: new InputDecoration(errorText: ThreeLines, labelText: "label", filled: true)));

        double helperGap = 4.0;
        double containerHeight = 56.0;
        double errorHeight = 16.0;

        Rect errorRect = tester.GetRect(Find.Text(ThreeLines));
        Near(errorHeight * errorMaxLines, errorRect.Height, 0.25);
        Near(containerHeight + helperGap + errorHeight * errorMaxLines, GetDecoratorRect(tester).Height, 0.25);
    }

    [Fact(DisplayName = "isDense")]
    public void IsDense()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            localInputDecorationTheme: new InputDecorationThemeData(isDense: true),
            decoration: new InputDecoration(labelText: LabelText)));

        Assert.Equal(48.0, GetContainerRect(tester).Height);
    }

    [Fact(DisplayName = "contentPadding")]
    public void ContentPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        double start = 11;
        double top = 13;
        double end = 15;
        double bottom = 17;

        tester.PumpWidget(BuildInputDecorator(
            localInputDecorationTheme: new InputDecorationThemeData(contentPadding: EdgeInsetsDirectional.Only(
                start: start,
                top: top,
                end: end,
                bottom: bottom)),
            decoration: new InputDecoration(labelText: LabelText)));

        double labelHeight = 16.0;
        double inputHeight = 24.0;
        Assert.Equal(top + labelHeight + inputHeight + bottom, GetContainerRect(tester).Height);
        Assert.Equal(start, GetInputRect(tester).Left);
        Assert.Equal(800 - end, GetInputRect(tester).Right);
    }

    [Fact(DisplayName = "isCollapsed")]
    public void IsCollapsed()
    {
        using FrameworkDartTester tester = CreateTester();
        // Overall height for a collapsed InputDecorator is 24dp which is the input
        // height (font size = 16, line height = 1.5).
        double inputHeight = 24.0;

        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            localInputDecorationTheme: new InputDecorationThemeData(isCollapsed: true),
            decoration: new InputDecoration(labelText: LabelText)));

        Assert.Equal(new Size(800.0, inputHeight), GetDecoratorRect(tester).Size);
    }

    [Fact(DisplayName = "iconColor")]
    public void IconColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color iconColor = MaterialColors.Indigo;
        tester.PumpWidget(BuildInputDecorator(
            localInputDecorationTheme: new InputDecorationThemeData(iconColor: iconColor),
            decoration: new InputDecoration(icon: new Icon(Icons.Cabin))));

        Assert.Equal(
            iconColor,
            tester.Widget<IconTheme>(Find.WidgetWithIcon<IconTheme>(Icons.Cabin).First).Data.Color);
    }

    [Fact(DisplayName = "prefixStyle")]
    public void PrefixStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        var prefixStyle = new TextStyle(Color: MaterialColors.Indigo);
        string prefixLabel = "prefix";

        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            localInputDecorationTheme: new InputDecorationThemeData(prefixStyle: prefixStyle),
            decoration: new InputDecoration(prefix: new Text(prefixLabel))));
        TextStyle effectivePrefixStyle = tester.Widget<RichText>(Find.Descendant(
            of: Find.Text(prefixLabel),
            matching: Find.ByType<RichText>())).Text.Style!;
        Assert.Equal(prefixStyle.Color, effectivePrefixStyle.Color);
    }

    [Fact(DisplayName = "suffixStyle")]
    public void SuffixStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        var suffixStyle = new TextStyle(Color: MaterialColors.Indigo);
        string suffixLabel = "suffix";

        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            localInputDecorationTheme: new InputDecorationThemeData(suffixStyle: suffixStyle),
            decoration: new InputDecoration(suffix: new Text(suffixLabel))));
        TextStyle effectiveSuffixStyle = tester.Widget<RichText>(Find.Descendant(
            of: Find.Text(suffixLabel),
            matching: Find.ByType<RichText>())).Text.Style!;
        Assert.Equal(suffixStyle.Color, effectiveSuffixStyle.Color);
    }

    [Fact(DisplayName = "counterStyle")]
    public void CounterStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        var counterStyle = new TextStyle(Color: MaterialColors.Indigo);
        tester.PumpWidget(BuildInputDecorator(
            localInputDecorationTheme: new InputDecorationThemeData(counterStyle: counterStyle),
            decoration: new InputDecoration(labelText: LabelText, counterText: CounterText)));

        Assert.Equal(counterStyle.Color, GetCounterStyle(tester).Color);
    }

    [Fact(DisplayName = "filled and fillColor")]
    public void FilledAndFillColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color fillColor = MaterialColors.Indigo;
        tester.PumpWidget(BuildInputDecorator(
            localInputDecorationTheme: new InputDecorationThemeData(filled: true, fillColor: fillColor),
            decoration: new InputDecoration(labelText: LabelText, counterText: CounterText)));

        PaintAssert.Paints(
            FindBorderPainter(),
            PaintPattern.Paints
                .RRect(style: PaintingStyle.Fill, color: fillColor));
    }

    [Fact(DisplayName = "activeIndicatorBorder")]
    public void ActiveIndicatorBorder()
    {
        using FrameworkDartTester tester = CreateTester();
        var activeIndicatorBorder = new BorderSide(color: MaterialColors.Amber, width: 2.0);
        tester.PumpWidget(BuildInputDecorator(
            localInputDecorationTheme: new InputDecorationThemeData(
                filled: true,
                activeIndicatorBorder: activeIndicatorBorder),
            decoration: new InputDecoration(labelText: LabelText)));

        Assert.Equal(activeIndicatorBorder.Color, GetBorderColor(tester));
        Assert.Equal(activeIndicatorBorder.Width, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "hoverColor")]
    public void HoverColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color hoverColor = MaterialColors.Indigo;
        tester.PumpWidget(BuildInputDecorator(
            localInputDecorationTheme: new InputDecorationThemeData(filled: true, hoverColor: hoverColor),
            isFocused: true,
            isHovering: true,
            decoration: new InputDecoration(labelText: LabelText, helperText: HelperText)));

        ThemeData theme = Theme.Of(tester.Element(FindDecorator()));
        Color focusColor = theme.ColorScheme.SurfaceContainerHighest;
        PaintAssert.Paints(
            FindBorderPainter(),
            PaintPattern.Paints
                .RRect(style: PaintingStyle.Fill, color: Color.AlphaBlend(hoverColor, focusColor)));
    }

    [Fact(DisplayName = "errorBorder")]
    public void ErrorBorder()
    {
        using FrameworkDartTester tester = CreateTester();
        InputBorder errorBorder = new OutlineInputBorder(borderSide: new BorderSide(
            color: MaterialColors.Red,
            width: 1.5));

        tester.PumpWidget(BuildInputDecorator(
            localInputDecorationTheme: new InputDecorationThemeData(errorBorder: errorBorder),
            decoration: new InputDecoration(errorText: "error")));
        tester.PumpAndSettle(); // Border changes are animated.
        Assert.Equal(errorBorder, GetBorder(tester));
    }

    [Fact(DisplayName = "focusedBorder")]
    public void FocusedBorder()
    {
        using FrameworkDartTester tester = CreateTester();
        InputBorder focusedBorder = new OutlineInputBorder(borderSide: new BorderSide(
            color: MaterialColors.Green,
            width: 1.5));

        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            localInputDecorationTheme: new InputDecorationThemeData(focusedBorder: focusedBorder)));
        tester.PumpAndSettle(); // Border changes are animated.
        Assert.Equal(focusedBorder, GetBorder(tester));
    }

    [Fact(DisplayName = "enabledBorder")]
    public void EnabledBorder()
    {
        using FrameworkDartTester tester = CreateTester();
        InputBorder enabledBorder = new OutlineInputBorder(borderSide: new BorderSide(
            color: MaterialColors.Teal,
            width: 5.0));

        tester.PumpWidget(
            BuildInputDecorator(localInputDecorationTheme: new InputDecorationThemeData(enabledBorder: enabledBorder)));
        tester.PumpAndSettle(); // Border changes are animated.
        Assert.Equal(enabledBorder, GetBorder(tester));
    }

    [Fact(DisplayName = "disabledBorder")]
    public void DisabledBorder()
    {
        using FrameworkDartTester tester = CreateTester();
        InputBorder disabledBorder = new OutlineInputBorder(borderSide: new BorderSide(
            color: MaterialColors.Teal,
            width: 3.0));

        tester.PumpWidget(BuildInputDecorator(
            localInputDecorationTheme: new InputDecorationThemeData(disabledBorder: disabledBorder),
            decoration: new InputDecoration(enabled: false)));
        tester.PumpAndSettle(); // Border changes are animated.
        Assert.Equal(disabledBorder, GetBorder(tester));
    }

    [Fact(DisplayName = "border")]
    public void BorderIsApplied()
    {
        using FrameworkDartTester tester = CreateTester();
        var borderRadius = BorderRadius.All(Radius.Circular(6.0));
        InputBorder border = new OutlineInputBorder(borderRadius: borderRadius);
        tester.PumpWidget(BuildInputDecorator(localInputDecorationTheme: new InputDecorationThemeData(border: border)));

        // The real instance of border is created based on the given border.
        // The type and the borderRadius should be the same as the given border.
        Assert.IsAssignableFrom<OutlineInputBorder>(GetBorder(tester));
        Assert.Equal(borderRadius, GetBorderRadius(tester));
    }

    [Fact(DisplayName = "constraints")]
    public void ConstraintsAreApplied()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            localInputDecorationTheme: new InputDecorationThemeData(constraints: new BoxConstraints(
                MaxWidth: 300,
                MaxHeight: 40)),
            decoration: new InputDecoration(labelText: LabelText)));

        // Theme settings should make it 300x40 pixels.
        Assert.Equal(new Size(300, 40), GetDecoratorRect(tester).Size);
    }

    [Fact(DisplayName = "visualDensity")]
    public void VisualDensityIsApplied()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecorator(
            isEmpty: true,
            localInputDecorationTheme: new InputDecorationThemeData(visualDensity: new VisualDensity(
                horizontal: 2.0,
                vertical: 2.0)),
            decoration: new InputDecoration(labelText: LabelText, hintText: HintText)));

        // Overall height for this InputDecorator is 64dp:
        //   12 - top padding (8 plus 4 due to increased visual density)
        //   12 - floating label (font size = 16 * 0.75, line height is forced to 1.0)
        //    4 - gap between label and input (this is not part of the M3 spec)
        //   24 - input text (font size = 16, line height = 1.5)
        //   12 - bottom padding (8 plus 4 due to increased visual density)
        Assert.Equal(64.0, GetDecoratorRect(tester).Size.Height);
    }

    [Fact(DisplayName = "Prefix IconButton inherits IconButtonTheme")]
    public void PrefixIconButtonInheritsIconButtonTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        IconData prefixIcon = Icons.Person;
        var backgroundColor = new Color(0xffff0000);
        var foregroundColor = new Color(0xff00ff00);
        var overlayColor = new Color(0xff0000ff);
        var shadowColor = new Color(0xff0ff0ff);
        double elevation = 4.0;
        var shape = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(10.0)));
        var iconButtonStyle = new ButtonStyle(
            BackgroundColor: new WidgetStatePropertyAll<Color?>(backgroundColor),
            ForegroundColor: new WidgetStatePropertyAll<Color?>(foregroundColor),
            OverlayColor: new WidgetStatePropertyAll<Color?>(overlayColor),
            ShadowColor: new WidgetStatePropertyAll<Color?>(shadowColor),
            Elevation: new WidgetStatePropertyAll<double?>(elevation),
            Shape: new WidgetStatePropertyAll<OutlinedBorder?>(shape));

        tester.PumpWidget(new IconButtonTheme(
            data: new IconButtonThemeData(style: iconButtonStyle),
            child: BuildInputDecorator(decoration: new InputDecoration(prefixIcon: new IconButton(
                onPressed: () => { },
                icon: new Icon(prefixIcon))))));

        Finder iconMaterial = Find.Descendant(
            of: Find.WidgetWithIcon<IconButton>(prefixIcon),
            matching: Find.ByType<Material.Material>());
        Material.Material material = tester.Widget<Material.Material>(iconMaterial);
        Assert.Equal(backgroundColor, material.Color);
        Assert.Equal(shadowColor, material.ShadowColor);
        Assert.Equal(elevation, material.Elevation);
        Assert.Equal(shape, material.Shape);

        Assert.Equal(foregroundColor, GetIconStyle(tester, prefixIcon)?.Color);

        Offset center = tester.GetCenter(Find.ByIcon(prefixIcon));
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(GetOverlayColor(tester), PaintPattern.Paints.Rect(color: overlayColor));
    }

    [Fact(DisplayName = "Suffix IconButton inherits IconButtonTheme")]
    public void SuffixIconButtonInheritsIconButtonTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        IconData suffixIcon = Icons.Delete;
        var backgroundColor = new Color(0xffff0000);
        var foregroundColor = new Color(0xff00ff00);
        var overlayColor = new Color(0xff0000ff);
        var shadowColor = new Color(0xff0ff0ff);
        double elevation = 4.0;
        var shape = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(10.0)));
        var iconButtonStyle = new ButtonStyle(
            BackgroundColor: new WidgetStatePropertyAll<Color?>(backgroundColor),
            ForegroundColor: new WidgetStatePropertyAll<Color?>(foregroundColor),
            OverlayColor: new WidgetStatePropertyAll<Color?>(overlayColor),
            ShadowColor: new WidgetStatePropertyAll<Color?>(shadowColor),
            Elevation: new WidgetStatePropertyAll<double?>(elevation),
            Shape: new WidgetStatePropertyAll<OutlinedBorder?>(shape));

        tester.PumpWidget(new IconButtonTheme(
            data: new IconButtonThemeData(style: iconButtonStyle),
            child: BuildInputDecorator(decoration: new InputDecoration(suffixIcon: new IconButton(
                onPressed: () => { },
                icon: new Icon(suffixIcon))))));

        Finder iconMaterial = Find.Descendant(
            of: Find.WidgetWithIcon<IconButton>(suffixIcon),
            matching: Find.ByType<Material.Material>());
        Material.Material material = tester.Widget<Material.Material>(iconMaterial);
        Assert.Equal(backgroundColor, material.Color);
        Assert.Equal(shadowColor, material.ShadowColor);
        Assert.Equal(elevation, material.Elevation);
        Assert.Equal(shape, material.Shape);

        Assert.Equal(foregroundColor, GetIconStyle(tester, suffixIcon)?.Color);

        Offset center = tester.GetCenter(Find.ByIcon(suffixIcon));
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(GetOverlayColor(tester), PaintPattern.Paints.Rect(color: overlayColor));
    }

    [Fact(DisplayName = "Prefix IconButton color respects IconButtonTheme foreground color states")]
    public void PrefixIconButtonColorRespectsIconButtonThemeForegroundColorStates()
    {
        using FrameworkDartTester tester = CreateTester();
        IconData prefixIcon = Icons.Person;
        var iconErrorColor = new Color(0xffff0000);
        var iconColor = new Color(0xff00ff00);
        var iconButtonStyle = new ButtonStyle(ForegroundColor: WidgetStateProperty<Color?>.ResolveWith(states =>
        {
            if (states.Contains(WidgetState.Error))
            {
                return iconErrorColor;
            }
            return iconColor;
        }));

        // Test the prefix IconButton color when there is an error text.
        tester.PumpWidget(BuildInputDecorator(
            iconButtonTheme: new IconButtonThemeData(style: iconButtonStyle),
            decoration: new InputDecoration(
                errorText: "error",
                prefixIcon: new IconButton(onPressed: () => { }, icon: new Icon(prefixIcon)))));

        Assert.Equal(iconErrorColor, GetIconStyle(tester, prefixIcon)?.Color);

        // Test the prefix IconButton color when there is no error text.
        tester.PumpWidget(BuildInputDecorator(
            iconButtonTheme: new IconButtonThemeData(style: iconButtonStyle),
            decoration: new InputDecoration(prefixIcon: new IconButton(
                onPressed: () => { },
                icon: new Icon(prefixIcon)))));
        tester.PumpAndSettle();

        Assert.Equal(iconColor, GetIconStyle(tester, prefixIcon)?.Color);
    }

    [Fact(DisplayName = "Suffix IconButton color respects IconButtonTheme foreground color states")]
    public void SuffixIconButtonColorRespectsIconButtonThemeForegroundColorStates()
    {
        using FrameworkDartTester tester = CreateTester();
        IconData suffixIcon = Icons.Search;
        var iconErrorColor = new Color(0xffff0000);
        var iconColor = new Color(0xff00ff00);
        var iconButtonStyle = new ButtonStyle(ForegroundColor: WidgetStateProperty<Color?>.ResolveWith(states =>
        {
            if (states.Contains(WidgetState.Error))
            {
                return iconErrorColor;
            }
            return iconColor;
        }));

        // Test the prefix IconButton color when there is an error text.
        tester.PumpWidget(BuildInputDecorator(
            iconButtonTheme: new IconButtonThemeData(style: iconButtonStyle),
            decoration: new InputDecoration(
                errorText: "error",
                suffixIcon: new IconButton(onPressed: () => { }, icon: new Icon(suffixIcon)))));

        Assert.Equal(iconErrorColor, GetIconStyle(tester, suffixIcon)?.Color);

        // Test the prefix IconButton color when there is no error text.
        tester.PumpWidget(BuildInputDecorator(
            iconButtonTheme: new IconButtonThemeData(style: iconButtonStyle),
            decoration: new InputDecoration(suffixIcon: new IconButton(
                onPressed: () => { },
                icon: new Icon(suffixIcon)))));
        tester.PumpAndSettle();

        Assert.Equal(iconColor, GetIconStyle(tester, suffixIcon)?.Color);
    }

    [Fact(DisplayName = "InputDecoration shows custom focused border")]
    public void InputDecorationShowsCustomFocusedBorder()
    {
        using FrameworkDartTester tester = CreateTester();
        InputBorder focusedBorder = new OutlineInputBorder(borderSide: new BorderSide(
            color: MaterialColors.Teal,
            width: 5.0));

        tester.PumpWidget(BuildInputDecorator(
            isFocused: true,
            decoration: new InputDecoration(focusedBorder: focusedBorder)));
        tester.PumpAndSettle(); // Border changes are animated.
        Assert.Equal(focusedBorder, GetBorder(tester));
    }

    [Fact(DisplayName = "InputDecoration shows custom error borders")]
    public void InputDecorationShowsCustomErrorBorders()
    {
        using FrameworkDartTester tester = CreateTester();
        InputBorder errorBorder = new OutlineInputBorder(borderSide: new BorderSide(
            color: MaterialColors.Red,
            width: 1.5));
        InputBorder focusedErrorBorder = new OutlineInputBorder(borderSide: new BorderSide(
            color: MaterialColors.Teal,
            width: 5.0));

        void CheckBorders(
            InputBorder expectedBorder,
            bool isFocused = false,
            bool enabled = true,
            string? errorText = null,
            Widget? error = null)
        {
            tester.PumpWidget(BuildInputDecorator(
                isFocused: isFocused,
                decoration: new InputDecoration(
                    errorText: errorText,
                    error: error,
                    enabled: enabled,
                    errorBorder: errorBorder,
                    focusedErrorBorder: focusedErrorBorder)));
            tester.PumpAndSettle(); // Border changes are animated.
            Assert.Equal(expectedBorder, GetBorder(tester));
        }

        // Test with errorText.
        CheckBorders(isFocused: true, errorText: "error", expectedBorder: focusedErrorBorder);
        CheckBorders(errorText: "error", expectedBorder: errorBorder);
        CheckBorders(enabled: false, errorText: "error", expectedBorder: errorBorder);

        // Test with error widget.
        Widget error = new Text("error");
        CheckBorders(isFocused: true, error: error, expectedBorder: focusedErrorBorder);
        CheckBorders(error: error, expectedBorder: errorBorder);
        CheckBorders(enabled: false, error: error, expectedBorder: errorBorder);
    }

    [Fact(DisplayName = "InputDecoration shows custom enabled border")]
    public void InputDecorationShowsCustomEnabledBorder()
    {
        using FrameworkDartTester tester = CreateTester();
        InputBorder enabledBorder = new OutlineInputBorder(borderSide: new BorderSide(
            color: MaterialColors.Teal,
            width: 5.0));

        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(enabledBorder: enabledBorder)));
        tester.PumpAndSettle(); // Border changes are animated.
        Assert.Equal(enabledBorder, GetBorder(tester));
    }

    [Fact(DisplayName = "InputDecoration shows custom disabled border")]
    public void InputDecorationShowsCustomDisabledBorder()
    {
        using FrameworkDartTester tester = CreateTester();
        InputBorder disabledBorder = new OutlineInputBorder(borderSide: new BorderSide(
            color: MaterialColors.Teal,
            width: 3.0));

        tester.PumpWidget(BuildInputDecorator(decoration: new InputDecoration(
            enabled: false,
            disabledBorder: disabledBorder)));
        tester.PumpAndSettle(); // Border changes are animated.
        Assert.Equal(disabledBorder, GetBorder(tester));
    }

    private static Widget BuildInputDecoratorM2(
        InputDecoration? decoration = null,
        ThemeData? theme = null,
        InputDecorationThemeData? inputDecorationTheme = null,
        TextDirection textDirection = TextDirection.Ltr,
        bool expands = false,
        bool isEmpty = false,
        bool isFocused = false,
        bool isHovering = false,
        bool useIntrinsicWidth = false,
        TextStyle? baseStyle = null,
        TextAlignVertical? textAlignVertical = null,
        VisualDensity? visualDensity = null,
        Widget? child = null)
    {
        InputDecoration decorationValue = decoration ?? new InputDecoration();
        Widget childValue = child ?? new Text("text", style: new TextStyle(FontSize: 16.0));
        Widget widget = new InputDecorator(
            expands: expands,
            decoration: decorationValue,
            isEmpty: isEmpty,
            isFocused: isFocused,
            isHovering: isHovering,
            baseStyle: baseStyle,
            textAlignVertical: textAlignVertical,
            child: childValue);

        if (useIntrinsicWidth)
        {
            widget = new IntrinsicWidth(child: widget);
        }

        return new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(child: new Builder(builder: context =>
            {
                return new Theme(
                    data: ((theme ?? Theme.Of(context)) with
                    {
                        InputDecorationTheme = inputDecorationTheme ?? (
                            theme ?? Theme.Of(context)).InputDecorationTheme,
                        VisualDensity = visualDensity ?? (theme ?? Theme.Of(context)).VisualDensity,
                        TextTheme = new TextTheme(bodyLarge: new TextStyle(FontSize: 16.0))
                    }),
                    child: new Align(
                        alignment: Alignment.TopLeft,
                        child: new Directionality(textDirection: textDirection, child: widget)));
            })));
    }

    [Fact(DisplayName = "InputDecorator input/label text layout")]
    public void InputDecoratorInputLabelTextLayout()
    {
        using FrameworkDartTester tester = CreateTester();
        // The label appears above the input text
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(labelText: "label")));
        tester.PumpAndSettle();

        // Overall height for this InputDecorator is 56dps:
        //   12 - top padding
        //   12 - floating label (font size 16dps * 0.75 = 12)
        //    4 - floating label / input text gap
        //   16 - input text (font size 16dps)
        //   12 - bottom padding
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(28.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(44.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(12.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(24.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(56.0, GetBorderBottom(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));

        // The label appears within the input when there is no text content
        tester.PumpWidget(BuildInputDecoratorM2(isEmpty: true, decoration: new InputDecoration(labelText: "label")));
        tester.PumpAndSettle();

        Assert.Equal(20.0, tester.GetTopLeft(Find.Text("label")).Dy);

        // The label appears above the input text when there is no content and floatingLabelBehavior is
        // always
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            decoration: new InputDecoration(
                labelText: "label",
                floatingLabelBehavior: FloatingLabelBehavior.Always)));
        tester.PumpAndSettle();

        Assert.Equal(12.0, tester.GetTopLeft(Find.Text("label")).Dy);

        // The label appears within the input text when there is content and floatingLabelBehavior is
        // never
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            labelText: "label",
            floatingLabelBehavior: FloatingLabelBehavior.Never)));
        tester.PumpAndSettle();

        Assert.Equal(20.0, tester.GetTopLeft(Find.Text("label")).Dy);

        // isFocused: true increases the border's weight from 1.0 to 2.0
        // but does not change the overall height.
        tester.PumpWidget(BuildInputDecoratorM2(
            isFocused: true,
            decoration: new InputDecoration(labelText: "label")));
        tester.PumpAndSettle();
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(28.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(44.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(12.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(24.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(56.0, GetBorderBottom(tester));
        Assert.Equal(2.0, GetBorderWeight(tester));

        // isEmpty: true causes the label to be aligned with the input text
        tester.PumpWidget(BuildInputDecoratorM2(isEmpty: true, decoration: new InputDecoration(labelText: "label")));

        // The label animates downwards from it's initial position
        // above the input text. The animation's duration is 167ms.
        {
            tester.Pump(Ms(50));
            double labelY50ms = tester.GetTopLeft(Find.Text("label")).Dy;
            InExclusiveRange(12.0, 20.0, labelY50ms);
            tester.Pump(Ms(50));
            double labelY100ms = tester.GetTopLeft(Find.Text("label")).Dy;
            InExclusiveRange(labelY50ms, 20.0, labelY100ms);
        }
        tester.PumpAndSettle();
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(28.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(44.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(20.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(36.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(56.0, GetBorderBottom(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));

        // isFocused: true causes the label to move back up above the input text.
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            isFocused: true,
            decoration: new InputDecoration(labelText: "label")));

        // The label animates upwards from it's initial position
        // above the input text. The animation's duration is 167ms.
        {
            tester.Pump(Ms(50));
            double labelY50ms = tester.GetTopLeft(Find.Text("label")).Dy;
            InExclusiveRange(12.0, 28.0, labelY50ms);
            tester.Pump(Ms(50));
            double labelY100ms = tester.GetTopLeft(Find.Text("label")).Dy;
            InExclusiveRange(12.0, labelY50ms, labelY100ms);
        }

        tester.PumpAndSettle();
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(28.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(44.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(12.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(24.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(56.0, GetBorderBottom(tester));
        Assert.Equal(2.0, GetBorderWeight(tester));

        // enabled: false produces a hairline border if filled: false (the default)
        // The widget's size and layout is the same as for enabled: true.
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            decoration: new InputDecoration(labelText: "label", enabled: false)));
        tester.PumpAndSettle();
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(28.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(44.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(20.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(36.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(0.0, GetBorderWeight(tester));

        // enabled: false produces a transparent border if filled: true.
        // The widget's size and layout is the same as for enabled: true.
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            decoration: new InputDecoration(labelText: "label", enabled: false, filled: true)));
        tester.PumpAndSettle();
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(28.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(44.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(20.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(36.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(MaterialColors.Transparent, GetBorderColor(tester));

        // alignLabelWithHint: true positions the label at the text baseline,
        // aligned with the hint.
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            decoration: new InputDecoration(labelText: "label", alignLabelWithHint: true, hintText: "hint")));
        tester.PumpAndSettle();
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(tester.GetTopLeft(Find.Text("hint")).Dy, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(tester.GetBottomLeft(Find.Text("hint")).Dy, tester.GetBottomLeft(Find.Text("label")).Dy);
    }

    [Fact(DisplayName = "InputDecorator input/label widget layout")]
    public void InputDecoratorInputLabelWidgetLayout()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new ValueKey<string>("l");

        // The label appears above the input text.
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(label: Text.Rich(
            new TextSpan(children: [
                new TextSpan(text: "label"),
                new WidgetSpan(child: new Text("*", style: new TextStyle(Color: MaterialColors.Red)))
            ]),
            key: key))));
        tester.PumpAndSettle();

        // Overall height for this InputDecorator is 56dps:
        //   12 - top padding
        //   12 - floating label (font size 16dps * 0.75 = 12)
        //    4 - floating label / input text gap
        //   16 - input text (font size 16dps)
        //   12 - bottom padding
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(28.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(44.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(12.0, tester.GetTopLeft(Find.ByKey(key)).Dy);
        Assert.Equal(24.0, tester.GetBottomLeft(Find.ByKey(key)).Dy);
        Assert.Equal(56.0, GetBorderBottom(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));

        // The label appears within the input when there is no text content.
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            decoration: new InputDecoration(label: Text.Rich(
                new TextSpan(children: [
                    new TextSpan(text: "label"),
                    new WidgetSpan(child: new Text("*", style: new TextStyle(Color: MaterialColors.Red)))
                ]),
                key: key))));
        tester.PumpAndSettle();

        Assert.Equal(20.0, tester.GetTopLeft(Find.ByKey(key)).Dy);

        // The label appears above the input text when there is no content and the
        // floatingLabelBehavior is set to always.
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            decoration: new InputDecoration(
                label: Text.Rich(
                    new TextSpan(children: [
                        new TextSpan(text: "label"),
                        new WidgetSpan(child: new Text("*", style: new TextStyle(Color: MaterialColors.Red)))
                    ]),
                    key: key),
                floatingLabelBehavior: FloatingLabelBehavior.Always)));
        tester.PumpAndSettle();

        Assert.Equal(12.0, tester.GetTopLeft(Find.ByKey(key)).Dy);

        // The label appears within the input text when there is content and
        // the floatingLabelBehavior is set to never.
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            label: Text.Rich(
                new TextSpan(children: [
                    new TextSpan(text: "label"),
                    new WidgetSpan(child: new Text("*", style: new TextStyle(Color: MaterialColors.Red)))
                ]),
                key: key),
            floatingLabelBehavior: FloatingLabelBehavior.Never)));
        tester.PumpAndSettle();

        Assert.Equal(20.0, tester.GetTopLeft(Find.ByKey(key)).Dy);

        // Overall height for this InputDecorator is 56dps:
        //   12 - top padding
        //   12 - floating label (font size 16dps * 0.75 = 12)
        //    4 - floating label / input text gap
        //   16 - input text (font size 16dps)
        //   12 - bottom padding
        Assert.Equal(20.0, tester.GetTopLeft(Find.ByKey(key)).Dy);

        // isFocused: true increases the border's weight from 1.0 to 2.0
        // but does not change the overall height.
        tester.PumpWidget(BuildInputDecoratorM2(
            isFocused: true,
            decoration: new InputDecoration(label: Text.Rich(
                new TextSpan(children: [
                    new TextSpan(text: "label"),
                    new WidgetSpan(child: new Text("*", style: new TextStyle(Color: MaterialColors.Red)))
                ]),
                key: key))));
        tester.PumpAndSettle();
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(28.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(44.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(12.0, tester.GetTopLeft(Find.ByKey(key)).Dy);
        Assert.Equal(24.0, tester.GetBottomLeft(Find.ByKey(key)).Dy);
        Assert.Equal(56.0, GetBorderBottom(tester));
        Assert.Equal(2.0, GetBorderWeight(tester));

        // isEmpty: true causes the label to be aligned with the input text.
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            decoration: new InputDecoration(label: Text.Rich(
                new TextSpan(children: [
                    new TextSpan(text: "label"),
                    new WidgetSpan(child: new Text("*", style: new TextStyle(Color: MaterialColors.Red)))
                ]),
                key: key))));

        // The label animates downwards from it's initial position
        // above the input text. The animation's duration is 167ms.
        {
            tester.Pump(Ms(50));
            double labelY50ms = tester.GetTopLeft(Find.ByKey(key)).Dy;
            InExclusiveRange(12.0, 20.0, labelY50ms);
            tester.Pump(Ms(50));
            double labelY100ms = tester.GetTopLeft(Find.ByKey(key)).Dy;
            InExclusiveRange(labelY50ms, 20.0, labelY100ms);
        }

        tester.PumpAndSettle();
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(28.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(44.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(20.0, tester.GetTopLeft(Find.ByKey(key)).Dy);
        Assert.Equal(36.0, tester.GetBottomLeft(Find.ByKey(key)).Dy);
        Assert.Equal(56.0, GetBorderBottom(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));

        // isFocused: true causes the label to move back up above the input text.
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            isFocused: true,
            decoration: new InputDecoration(label: Text.Rich(
                new TextSpan(children: [
                    new TextSpan(text: "label"),
                    new WidgetSpan(child: new Text("*", style: new TextStyle(Color: MaterialColors.Red)))
                ]),
                key: key))));

        // The label animates upwards from it's initial position
        // above the input text. The animation's duration is 167ms.
        {
            tester.Pump(Ms(50));
            double labelY50ms = tester.GetTopLeft(Find.ByKey(key)).Dy;
            InExclusiveRange(12.0, 28.0, labelY50ms);
            tester.Pump(Ms(50));
            double labelY100ms = tester.GetTopLeft(Find.ByKey(key)).Dy;
            InExclusiveRange(12.0, labelY50ms, labelY100ms);
        }

        tester.PumpAndSettle();
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(28.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(44.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(12.0, tester.GetTopLeft(Find.ByKey(key)).Dy);
        Assert.Equal(24.0, tester.GetBottomLeft(Find.ByKey(key)).Dy);
        Assert.Equal(56.0, GetBorderBottom(tester));
        Assert.Equal(2.0, GetBorderWeight(tester));

        // enabled: false produces a hairline border if filled: false (the default)
        // The widget's size and layout is the same as for enabled: true.
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            decoration: new InputDecoration(
                label: Text.Rich(
                    new TextSpan(children: [
                        new TextSpan(text: "label"),
                        new WidgetSpan(child: new Text("*", style: new TextStyle(Color: MaterialColors.Red)))
                    ]),
                    key: key),
                enabled: false)));
        tester.PumpAndSettle();
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(28.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(44.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(20.0, tester.GetTopLeft(Find.ByKey(key)).Dy);
        Assert.Equal(36.0, tester.GetBottomLeft(Find.ByKey(key)).Dy);
        Assert.Equal(0.0, GetBorderWeight(tester));

        // enabled: false produces a transparent border if filled: true.
        // The widget's size and layout is the same as for enabled: true.
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            decoration: new InputDecoration(
                label: Text.Rich(
                    new TextSpan(children: [
                        new TextSpan(text: "label"),
                        new WidgetSpan(child: new Text("*", style: new TextStyle(Color: MaterialColors.Red)))
                    ]),
                    key: key),
                enabled: false,
                filled: true)));
        tester.PumpAndSettle();
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(28.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(44.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(20.0, tester.GetTopLeft(Find.ByKey(key)).Dy);
        Assert.Equal(36.0, tester.GetBottomLeft(Find.ByKey(key)).Dy);
        Assert.Equal(MaterialColors.Transparent, GetBorderColor(tester));

        // alignLabelWithHint: true positions the label at the text baseline,
        // aligned with the hint.
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            decoration: new InputDecoration(
                label: Text.Rich(
                    new TextSpan(children: [
                        new TextSpan(text: "label"),
                        new WidgetSpan(child: new Text("*", style: new TextStyle(Color: MaterialColors.Red)))
                    ]),
                    key: key),
                alignLabelWithHint: true,
                hintText: "hint")));
        tester.PumpAndSettle();
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(tester.GetTopLeft(Find.Text("hint")).Dy, tester.GetTopLeft(Find.ByKey(key)).Dy);
        Assert.Equal(tester.GetBottomLeft(Find.Text("hint")).Dy, tester.GetBottomLeft(Find.ByKey(key)).Dy);
    }

    [Fact(DisplayName = "InputDecorator floating label animation duration and curve")]
    public void InputDecoratorFloatingLabelAnimationDurationAndCurve()
    {
        using FrameworkDartTester tester = CreateTester();
        void PumpInputDecorator(bool isFocused)
        {
            tester.PumpWidget(BuildInputDecoratorM2(
                isEmpty: true,
                isFocused: isFocused,
                decoration: new InputDecoration(
                    labelText: "label",
                    floatingLabelBehavior: FloatingLabelBehavior.Auto)));
        }

        PumpInputDecorator(isFocused: false);
        Assert.Equal(20.0, tester.GetTopLeft(Find.Text("label")).Dy);

        // The label animates upwards and scales down.
        // The animation duration is 167ms and the curve is fastOutSlowIn.
        PumpInputDecorator(isFocused: true);
        tester.Pump(Ms(42));
        Near(18.06, tester.GetTopLeft(Find.Text("label")).Dy, 0.5);
        tester.Pump(Ms(42));
        Near(13.78, tester.GetTopLeft(Find.Text("label")).Dy, 0.5);
        tester.Pump(Ms(42));
        Near(12.31, tester.GetTopLeft(Find.Text("label")).Dy, 0.5);
        tester.Pump(Ms(41));
        Assert.Equal(12.0, tester.GetTopLeft(Find.Text("label")).Dy);

        // If the animation changes direction without first reaching the
        // AnimationStatus.completed or AnimationStatus.dismissed status,
        // the CurvedAnimation stays on the same curve in the opposite direction.
        // The pumpAndSettle is used to prevent this behavior.
        tester.PumpAndSettle();

        // The label animates downwards and scales up.
        // The animation duration is 167ms and the curve is fastOutSlowIn.
        PumpInputDecorator(isFocused: false);
        tester.Pump(Ms(42));
        Near(13.94, tester.GetTopLeft(Find.Text("label")).Dy, 0.5);
        tester.Pump(Ms(42));
        Near(18.22, tester.GetTopLeft(Find.Text("label")).Dy, 0.5);
        tester.Pump(Ms(42));
        Near(19.69, tester.GetTopLeft(Find.Text("label")).Dy, 0.5);
        tester.Pump(Ms(41));
        Assert.Equal(20.0, tester.GetTopLeft(Find.Text("label")).Dy);
    }

    [Fact(DisplayName = "multiline TextField no-strut")]
    public void MultilineTextFieldNoStrut()
    {
        using FrameworkDartTester tester = CreateTester();
        string text = "text";
        var focusNode = new FocusNode();
        var controller = new TextEditingController();
        AddTearDown(() =>
        {
            focusNode.Dispose();
            controller.Dispose();
        });

        Widget BuildFrame(bool alignLabelWithHint)
        {
            return new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new Material.Material(child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new TextField(
                        controller: controller,
                        focusNode: focusNode,
                        maxLines: 8,
                        decoration: new InputDecoration(
                            labelText: "label",
                            alignLabelWithHint: alignLabelWithHint,
                            hintText: "hint"),
                        strutStyle: StrutStyle.Disabled))));
        }

        // alignLabelWithHint: false centers the label in the TextField.
        tester.PumpWidget(BuildFrame(false));
        tester.PumpAndSettle();
        Assert.Equal(76.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(92.0, tester.GetBottomLeft(Find.Text("label")).Dy);

        // Entering text still happens at the top.
        tester.EnterText(Find.ByType<TextField>(), text);
        Assert.Equal(28.0, tester.GetTopLeft(Find.Text(text)).Dy);
        controller.Clear();
        focusNode.Unfocus();

        // alignLabelWithHint: true aligns the label with the hint.
        tester.PumpWidget(BuildFrame(true));
        tester.PumpAndSettle();
        Assert.Equal(tester.GetTopLeft(Find.Text("hint")).Dy, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(tester.GetBottomLeft(Find.Text("hint")).Dy, tester.GetBottomLeft(Find.Text("label")).Dy);

        // Entering text still happens at the top.
        tester.EnterText(Find.ByType<TextField>(), text);
        Assert.Equal(28.0, tester.GetTopLeft(Find.Text(text)).Dy);
        controller.Clear();
        focusNode.Unfocus();
    }

    [Fact(DisplayName = "expands false multiline TextField")]
    public void ExpandsFalse_MultilineTextField()
    {
        using FrameworkDartTester tester = CreateTester();
        string text = "text";
        var focusNode = new FocusNode();
        var controller = new TextEditingController();
        AddTearDown(() =>
        {
            focusNode.Dispose();
            controller.Dispose();
        });
        Widget BuildFrame(bool alignLabelWithHint)
        {
            return new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new Material.Material(child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new TextField(
                        controller: controller,
                        focusNode: focusNode,
                        maxLines: 8,
                        decoration: new InputDecoration(
                            labelText: "label",
                            alignLabelWithHint: alignLabelWithHint,
                            hintText: "hint")))));
        }

        // alignLabelWithHint: false centers the label in the TextField.
        tester.PumpWidget(BuildFrame(false));
        tester.PumpAndSettle();
        Assert.Equal(76.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(92.0, tester.GetBottomLeft(Find.Text("label")).Dy);

        // Entering text still happens at the top.
        tester.EnterText(Find.ByType<InputDecorator>(), text);
        Assert.Equal(28.0, tester.GetTopLeft(Find.Text(text)).Dy);
        controller.Clear();
        focusNode.Unfocus();

        // alignLabelWithHint: true aligns the label with the hint.
        tester.PumpWidget(BuildFrame(true));
        tester.PumpAndSettle();
        Assert.Equal(tester.GetTopLeft(Find.Text("hint")).Dy, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(tester.GetBottomLeft(Find.Text("hint")).Dy, tester.GetBottomLeft(Find.Text("label")).Dy);

        // Entering text still happens at the top.
        tester.EnterText(Find.ByType<InputDecorator>(), text);
        Assert.Equal(28.0, tester.GetTopLeft(Find.Text(text)).Dy);
        controller.Clear();
        focusNode.Unfocus();
    }

    [Fact(DisplayName = "expands true multiline TextField")]
    public void ExpandsTrue_MultilineTextField()
    {
        using FrameworkDartTester tester = CreateTester();
        string text = "text";
        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());
        var controller = new TextEditingController();
        AddTearDown(() => controller.Dispose());

        Widget BuildFrame(bool alignLabelWithHint)
        {
            return new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new Material.Material(child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new TextField(
                        controller: controller,
                        focusNode: focusNode,
                        maxLines: null,
                        expands: true,
                        decoration: new InputDecoration(
                            labelText: "label",
                            alignLabelWithHint: alignLabelWithHint,
                            hintText: "hint")))));
        }

        // alignLabelWithHint: false centers the label in the TextField.
        tester.PumpWidget(BuildFrame(false));
        tester.PumpAndSettle();
        Assert.Equal(292.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(308.0, tester.GetBottomLeft(Find.Text("label")).Dy);

        // Entering text still happens at the top.
        tester.EnterText(Find.ByType<InputDecorator>(), text);
        Assert.Equal(28.0, tester.GetTopLeft(Find.Text(text)).Dy);
        controller.Clear();
        focusNode.Unfocus();

        // alignLabelWithHint: true aligns the label with the hint at the top.
        tester.PumpWidget(BuildFrame(true));
        tester.PumpAndSettle();
        Assert.Equal(28.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(tester.GetTopLeft(Find.Text("hint")).Dy, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(tester.GetBottomLeft(Find.Text("hint")).Dy, tester.GetBottomLeft(Find.Text("label")).Dy);

        // Entering text still happens at the top.
        tester.EnterText(Find.ByType<InputDecorator>(), text);
        Assert.Equal(28.0, tester.GetTopLeft(Find.Text(text)).Dy);
        controller.Clear();
        focusNode.Unfocus();
    }

    [Fact(DisplayName = "multiline TextField with outline border")]
    public void MultilineTextFieldWithOutlineBorder()
    {
        using FrameworkDartTester tester = CreateTester();
        string text = "text";
        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());
        var controller = new TextEditingController();
        AddTearDown(() => controller.Dispose());

        Widget BuildFrame(bool alignLabelWithHint)
        {
            return new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new Material.Material(child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new TextField(
                        controller: controller,
                        focusNode: focusNode,
                        maxLines: null,
                        expands: true,
                        decoration: new InputDecoration(
                            labelText: "label",
                            alignLabelWithHint: alignLabelWithHint,
                            hintText: "hint",
                            border: new OutlineInputBorder(borderRadius: BorderRadius.Zero))))));
        }

        // alignLabelWithHint: false centers the label in the TextField.
        tester.PumpWidget(BuildFrame(false));
        tester.PumpAndSettle();
        Assert.Equal(292.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(308.0, tester.GetBottomLeft(Find.Text("label")).Dy);

        // Entering text happens in the center as well.
        tester.EnterText(Find.ByType<InputDecorator>(), text);
        Assert.Equal(292.0, tester.GetTopLeft(Find.Text(text)).Dy);
        controller.Clear();
        focusNode.Unfocus();

        // alignLabelWithHint: true aligns keeps the label in the center because
        // that's where the hint is.
        tester.PumpWidget(BuildFrame(true));
        tester.PumpAndSettle();
        Assert.Equal(292.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(tester.GetTopLeft(Find.Text("hint")).Dy, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(tester.GetBottomLeft(Find.Text("hint")).Dy, tester.GetBottomLeft(Find.Text("label")).Dy);

        // Entering text still happens in the center.
        tester.EnterText(Find.ByType<InputDecorator>(), text);
        Assert.Equal(292.0, tester.GetTopLeft(Find.Text(text)).Dy);
        controller.Clear();
        focusNode.Unfocus();
    }

    // Overall height for this InputDecorator is 40.0dps
    //   12 - top padding
    //   16 - input text (font size 16dps)
    //   12 - bottom padding
    [Fact(DisplayName = "InputDecorator input/hint layout")]
    public void InputDecoratorInputHintLayout()
    {
        using FrameworkDartTester tester = CreateTester();
        // The hint aligns with the input text
        tester.PumpWidget(BuildInputDecoratorM2(isEmpty: true, decoration: new InputDecoration(hintText: "hint")));

        Assert.Equal(
            new Size(800.0, WidgetConstants.MinInteractiveDimension),
            tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(16.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(32.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(16.0, tester.GetTopLeft(Find.Text("hint")).Dy);
        Assert.Equal(32.0, tester.GetBottomLeft(Find.Text("hint")).Dy);
        Assert.Equal(48.0, GetBorderBottom(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));

        Assert.Equal(tester.GetSize(Find.Text("text")).Width, tester.GetSize(Find.Text("hint")).Width);
    }

    [Fact(DisplayName = "InputDecorator input/label/hint layout")]
    public void InputDecoratorInputLabelHintLayout()
    {
        using FrameworkDartTester tester = CreateTester();
        // Label is visible, hint is not (opacity 0.0).
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            decoration: new InputDecoration(labelText: "label", hintText: "hint")));

        // Overall height for this InputDecorator is 56dps. When the
        // label is "floating" (empty input or no focus) the layout is:
        //
        //   12 - top padding
        //   12 - floating label (font size 16dps * 0.75 = 12)
        //    4 - floating label / input text gap
        //   16 - input text (font size 16dps)
        //   12 - bottom padding
        //
        // When the label is not floating, it's vertically centered.
        //
        //   20 - top padding
        //   16 - label (font size 16dps)
        //   20 - bottom padding (empty input text still appears here)
        // The label is not floating so it's vertically centered.
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(28.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(44.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(20.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(36.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(0.0, GetOpacity(tester, "hint"));
        Assert.Equal(56.0, GetBorderBottom(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));

        // Label moves upwards, hint is visible (opacity 1.0).
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            isFocused: true,
            decoration: new InputDecoration(labelText: "label", hintText: "hint")));

        // The hint's opacity animates from 0.0 to 1.0.
        // The animation's default duration is 20ms.
        {
            tester.Pump(Ms(9));
            double hintOpacity9ms = GetOpacity(tester, "hint");
            InExclusiveRange(0.0, 1.0, hintOpacity9ms);
            tester.Pump(Ms(9));
            double hintOpacity18ms = GetOpacity(tester, "hint");
            InExclusiveRange(hintOpacity9ms, 1.0, hintOpacity18ms);
        }

        tester.PumpAndSettle();
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(28.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(44.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(12.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(24.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(28.0, tester.GetTopLeft(Find.Text("hint")).Dy);
        Assert.Equal(44.0, tester.GetBottomLeft(Find.Text("hint")).Dy);
        Assert.Equal(1.0, GetOpacity(tester, "hint"));
        Assert.Equal(56.0, GetBorderBottom(tester));
        Assert.Equal(2.0, GetBorderWeight(tester));

        tester.PumpWidget(BuildInputDecoratorM2(
            isFocused: true,
            decoration: new InputDecoration(labelText: "label", hintText: "hint")));

        // The hint's opacity animates from 1.0 to 0.0.
        // The animation's default duration is 20ms.
        {
            tester.Pump(Ms(9));
            double hintOpacity9ms = GetOpacity(tester, "hint");
            InExclusiveRange(0.0, 1.0, hintOpacity9ms);
            tester.Pump(Ms(9));
            double hintOpacity18ms = GetOpacity(tester, "hint");
            InExclusiveRange(0.0, hintOpacity9ms, hintOpacity18ms);
        }

        tester.PumpAndSettle();
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(28.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(44.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(12.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(24.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(28.0, tester.GetTopLeft(Find.Text("hint")).Dy);
        Assert.Equal(44.0, tester.GetBottomLeft(Find.Text("hint")).Dy);
        Assert.Equal(0.0, GetOpacity(tester, "hint"));
        Assert.Equal(56.0, GetBorderBottom(tester));
        Assert.Equal(2.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "InputDecorator input/label/hint dense layout")]
    public void InputDecoratorInputLabelHintDenseLayout()
    {
        using FrameworkDartTester tester = CreateTester();
        // Label is visible, hint is not (opacity 0.0).
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            decoration: new InputDecoration(labelText: "label", hintText: "hint", isDense: true)));

        // Overall height for this InputDecorator is 48dps. When the
        // label is "floating" (empty input or no focus) the layout is:
        //
        //    8 - top padding
        //   12 - floating label (font size 16dps * 0.75 = 12)
        //    4 - floating label / input text gap
        //   16 - input text (font size 16dps)
        //    8 - bottom padding
        //
        // When the label is not floating, it's vertically centered.
        //
        //   16 - top padding
        //   16 - label (font size 16dps)
        //   16 - bottom padding (empty input text still appears here)
        // The label is not floating so it's vertically centered.
        Assert.Equal(new Size(800.0, 48.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(24.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(40.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(16.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(32.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(0.0, GetOpacity(tester, "hint"));
        Assert.Equal(48.0, GetBorderBottom(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));

        // Label is visible, hint is not (opacity 0.0).
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            isFocused: true,
            decoration: new InputDecoration(labelText: "label", hintText: "hint", isDense: true)));
        tester.PumpAndSettle();
        Assert.Equal(new Size(800.0, 48.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(24.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(40.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(8.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(20.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(1.0, GetOpacity(tester, "hint"));
        Assert.Equal(48.0, GetBorderBottom(tester));
        Assert.Equal(2.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "InputDecorator default hint animation duration")]
    public void InputDecoratorDefaultHintAnimationDuration()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            decoration: new InputDecoration(labelText: "label", hintText: "hint")));

        // The hint is not visible (opacity 0.0).
        Assert.Equal(0.0, GetOpacity(tester, "hint"));

        // Focus to show the hint.
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            isFocused: true,
            decoration: new InputDecoration(labelText: "label", hintText: "hint")));

        // The hint's opacity animates from 0.0 to 1.0.
        // The animation's default duration is 20ms.
        {
            tester.Pump(Ms(9));
            double hintOpacity9ms = GetOpacity(tester, "hint");
            InExclusiveRange(0.0, 1.0, hintOpacity9ms);
            tester.Pump(Ms(9));
            double hintOpacity18ms = GetOpacity(tester, "hint");
            InExclusiveRange(hintOpacity9ms, 1.0, hintOpacity18ms);
            tester.Pump(Ms(9));
            Assert.Equal(1.0, GetOpacity(tester, "hint"));
        }

        // Unfocus to hide the hint.
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            decoration: new InputDecoration(labelText: "label", hintText: "hint")));

        // The hint's opacity animates from 1.0 to 0.0.
        // The animation's default duration is 20ms.
        {
            tester.Pump(Ms(9));
            double hintOpacity9ms = GetOpacity(tester, "hint");
            InExclusiveRange(0.0, 1.0, hintOpacity9ms);
            tester.Pump(Ms(9));
            double hintOpacity18ms = GetOpacity(tester, "hint");
            InExclusiveRange(0.0, hintOpacity9ms, hintOpacity18ms);
            tester.Pump(Ms(9));
            Assert.Equal(0.0, GetOpacity(tester, "hint"));
        }
    }

    [Fact(DisplayName = "InputDecorator custom hint animation duration")]
    public void InputDecoratorCustomHintAnimationDuration()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            decoration: new InputDecoration(labelText: "label", hintText: "hint", hintFadeDuration: Ms(120))));

        // The hint is not visible (opacity 0.0).
        Assert.Equal(0.0, GetOpacity(tester, "hint"));

        // Focus to show the hint.
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            isFocused: true,
            decoration: new InputDecoration(labelText: "label", hintText: "hint", hintFadeDuration: Ms(120))));

        // The hint's opacity animates from 0.0 to 1.0.
        // The animation's duration is set to 120ms.
        {
            tester.Pump(Ms(50));
            double hintOpacity50ms = GetOpacity(tester, "hint");
            InExclusiveRange(0.0, 1.0, hintOpacity50ms);
            tester.Pump(Ms(50));
            double hintOpacity100ms = GetOpacity(tester, "hint");
            InExclusiveRange(hintOpacity50ms, 1.0, hintOpacity100ms);
            tester.Pump(Ms(50));
            Assert.Equal(1.0, GetOpacity(tester, "hint"));
        }

        // Unfocus to hide the hint.
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            decoration: new InputDecoration(labelText: "label", hintText: "hint", hintFadeDuration: Ms(120))));

        // The hint's opacity animates from 1.0 to 0.0.
        // The animation's default duration is 20ms.
        {
            tester.Pump(Ms(50));
            double hintOpacity50ms = GetOpacity(tester, "hint");
            InExclusiveRange(0.0, 1.0, hintOpacity50ms);
            tester.Pump(Ms(50));
            double hintOpacity100ms = GetOpacity(tester, "hint");
            InExclusiveRange(0.0, hintOpacity50ms, hintOpacity100ms);
            tester.Pump(Ms(50));
            Assert.Equal(0.0, GetOpacity(tester, "hint"));
        }
    }

    [Fact(DisplayName = "InputDecorator custom hint animation duration from theme")]
    public void InputDecoratorCustomHintAnimationDurationFromTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(
            inputDecorationTheme: new InputDecorationThemeData(hintFadeDuration: Ms(120)),
            isEmpty: true,
            decoration: new InputDecoration(labelText: "label", hintText: "hint")));

        // The hint is not visible (opacity 0.0).
        Assert.Equal(0.0, GetOpacity(tester, "hint"));

        // Focus to show the hint.
        tester.PumpWidget(BuildInputDecoratorM2(
            inputDecorationTheme: new InputDecorationThemeData(hintFadeDuration: Ms(120)),
            isEmpty: true,
            isFocused: true,
            decoration: new InputDecoration(labelText: "label", hintText: "hint")));

        // The hint's opacity animates from 0.0 to 1.0.
        // The animation's duration is set to 120ms.
        {
            tester.Pump(Ms(50));
            double hintOpacity50ms = GetOpacity(tester, "hint");
            InExclusiveRange(0.0, 1.0, hintOpacity50ms);
            tester.Pump(Ms(50));
            double hintOpacity100ms = GetOpacity(tester, "hint");
            InExclusiveRange(hintOpacity50ms, 1.0, hintOpacity100ms);
            tester.Pump(Ms(50));
            Assert.Equal(1.0, GetOpacity(tester, "hint"));
        }

        // Unfocus to hide the hint.
        tester.PumpWidget(BuildInputDecoratorM2(
            inputDecorationTheme: new InputDecorationThemeData(hintFadeDuration: Ms(120)),
            isEmpty: true,
            decoration: new InputDecoration(labelText: "label", hintText: "hint")));

        // The hint's opacity animates from 1.0 to 0.0.
        // The animation's duration is set to 160ms.
        {
            tester.Pump(Ms(50));
            double hintOpacity50ms = GetOpacity(tester, "hint");
            InExclusiveRange(0.0, 1.0, hintOpacity50ms);
            tester.Pump(Ms(50));
            double hintOpacity100ms = GetOpacity(tester, "hint");
            InExclusiveRange(0.0, hintOpacity50ms, hintOpacity100ms);
            tester.Pump(Ms(50));
            Assert.Equal(0.0, GetOpacity(tester, "hint"));
        }
    }

    [Fact(DisplayName = "Material2 InputDecorator with no input border")]
    public void M2_InputDecoratorWithNoInputBorder()
    {
        using FrameworkDartTester tester = CreateTester();
        // Label is visible, hint is not (opacity 0.0).
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            decoration: new InputDecoration(border: InputBorder.None)));
        Assert.Equal(0.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "InputDecorator error/helper/counter layout")]
    public void InputDecoratorErrorHelperCounterLayout()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            decoration: new InputDecoration(
                labelText: "label",
                helperText: "helper",
                counterText: "counter",
                filled: true)));

        // Overall height for this InputDecorator is 76dps. When the label is
        // floating the layout is:
        //
        //   12 - top padding
        //   12 - floating label (font size 16dps * 0.75 = 12)
        //    4 - floating label / input text gap
        //   16 - input text (font size 16dps)
        //   12 - bottom padding
        //    8 - below the border padding
        //   12 - help/error/counter text (font size 12dps)
        //
        // When the label is not floating, it's vertically centered in the space
        // above the supportingText:
        //
        //   20 - top padding
        //   16 - label (font size 16dps)
        //   20 - bottom padding (empty input text still appears here)
        //    8 - below the border padding
        //   12 - help/error/counter text (font size 12dps)
        // isEmpty: true, the label is not floating
        Assert.Equal(new Size(800.0, 76.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(28.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(44.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(20.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(36.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(56.0, GetBorderBottom(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));
        Assert.Equal(new Offset(12.0, 64.0), tester.GetTopLeft(Find.Text("helper")));
        Assert.Equal(new Offset(788.0, 64.0), tester.GetTopRight(Find.Text("counter")));

        // If errorText is specified then the helperText isn't shown
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            labelText: "label",
            errorText: "error",
            helperText: "helper",
            counterText: "counter",
            filled: true)));
        tester.PumpAndSettle();

        // isEmpty: false, the label _is_ floating
        Assert.Equal(new Size(800.0, 76.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(28.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(44.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(12.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(24.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(56.0, GetBorderBottom(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));
        Assert.Equal(new Offset(12.0, 64.0), tester.GetTopLeft(Find.Text("error")));
        Assert.Equal(new Offset(788.0, 64.0), tester.GetTopRight(Find.Text("counter")));
        Finds.Nothing(Find.Text("helper"));

        // Overall height for this dense layout InputDecorator is 68dps. When the
        // label is floating the layout is:
        //
        //    8 - top padding
        //   12 - floating label (font size 16dps * 0.75 = 12)
        //    4 - floating label / input text gap
        //   16 - input text (font size 16dps)
        //    8 - bottom padding
        //    8 - below the border padding
        //   12 - help/error/counter text (font size 12dps)
        //
        // When the label is not floating, it's vertically centered in the space
        // above the supportingText:
        //
        //   16 - top padding
        //   16 - label (font size 16dps)
        //   16 - bottom padding (empty input text still appears here)
        //    8 - below the border padding
        //   12 - help/error/counter text (font size 12dps)
        // The layout of the error/helper/counter supportingText doesn't change for dense layout.
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            isDense: true,
            labelText: "label",
            errorText: "error",
            helperText: "helper",
            counterText: "counter",
            filled: true)));
        tester.PumpAndSettle();

        // isEmpty: false, the label _is_ floating
        Assert.Equal(new Size(800.0, 68.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(24.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(40.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(8.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(20.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(48.0, GetBorderBottom(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));
        Assert.Equal(new Offset(12.0, 56.0), tester.GetTopLeft(Find.Text("error")));
        Assert.Equal(new Offset(788.0, 56.0), tester.GetTopRight(Find.Text("counter")));

        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            decoration: new InputDecoration(
                isDense: true,
                labelText: "label",
                errorText: "error",
                helperText: "helper",
                counterText: "counter",
                filled: true)));
        tester.PumpAndSettle();

        // isEmpty: false, the label is not floating
        Assert.Equal(new Size(800.0, 68.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(24.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(40.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(16.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(32.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(48.0, GetBorderBottom(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));
        Assert.Equal(new Offset(12.0, 56.0), tester.GetTopLeft(Find.Text("error")));
        Assert.Equal(new Offset(788.0, 56.0), tester.GetTopRight(Find.Text("counter")));
    }

    [Fact(DisplayName = "InputDecoration errorMaxLines")]
    public void InputDecorationErrorMaxLines()
    {
        using FrameworkDartTester tester = CreateTester();
        string kError1 = "e0";
        string kError2 = "e0\ne1";
        string kError3 = "e0\ne1\ne2";

        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            decoration: new InputDecoration(
                labelText: "label",
                helperText: "helper",
                errorText: kError3,
                errorMaxLines: 3,
                filled: true)));

        // Overall height for this InputDecorator is 100dps:
        //
        //   12 - top padding
        //   12 - floating label (font size 16dps * 0.75 = 12)
        //    4 - floating label / input text gap
        //   16 - input text (font size 16dps)
        //   12 - bottom padding
        //    8 - below the border padding
        //   36 - error text (3 lines, font size 12dps)
        Assert.Equal(new Size(800.0, 100.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(new Offset(12.0, 64.0), tester.GetTopLeft(Find.Text(kError3)));
        Assert.Equal(new Offset(12.0, 100.0), tester.GetBottomLeft(Find.Text(kError3)));

        // Overall height for this InputDecorator is 12 less than the first
        // one, 88dps, because errorText only occupies two lines.
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            decoration: new InputDecoration(
                labelText: "label",
                helperText: "helper",
                errorText: kError2,
                errorMaxLines: 3,
                filled: true)));

        Assert.Equal(new Size(800.0, 88.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(new Offset(12.0, 64.0), tester.GetTopLeft(Find.Text(kError2)));
        Assert.Equal(new Offset(12.0, 88.0), tester.GetBottomLeft(Find.Text(kError2)));

        // Overall height for this InputDecorator is 24 less than the first
        // one, 88dps, because errorText only occupies one line.
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            decoration: new InputDecoration(
                labelText: "label",
                helperText: "helper",
                errorText: kError1,
                errorMaxLines: 3,
                filled: true)));

        Assert.Equal(new Size(800.0, 76.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(new Offset(12.0, 64.0), tester.GetTopLeft(Find.Text(kError1)));
        Assert.Equal(new Offset(12.0, 76.0), tester.GetBottomLeft(Find.Text(kError1)));
    }

    [Fact(DisplayName = "InputDecorator shows helper text")]
    public void InputDecoratorShowsHelperText()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(helperText: "helperText")));

        Finds.OneWidget(Find.Text("helperText"));
    }

    [Fact(DisplayName = "Material2 InputDecorator shows helper widget")]
    public void M2_InputDecoratorShowsHelperWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(helper: new Text(
            "helper",
            style: new TextStyle(FontSize: 20.0)))));

        Finds.OneWidget(Find.Text("helper"));
    }

    [DebugOnlyFact(DisplayName = "Material2 InputDecorator throws when helper text and helper widget are provided")]
    public void M2_InputDecoratorThrowsWhenHelperTextAndHelperWidgetAreProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.Throws<AssertionError>(() =>
        {
            BuildInputDecoratorM2(decoration: new InputDecoration(
                helperText: "helperText",
                helper: new Text("helper", style: new TextStyle(FontSize: 20.0))));
        });
    }

    [Fact(DisplayName = "InputDecorator shows error text")]
    public void InputDecoratorShowsErrorText()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(errorText: "errorText")));

        Finds.OneWidget(Find.Text("errorText"));
    }

    [Fact(DisplayName = "InputDecoration shows error border for errorText and error widget")]
    public void InputDecorationShowsErrorBorderForErrorTextAndErrorWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        InputBorder errorBorder = new OutlineInputBorder(borderSide: new BorderSide(
            color: MaterialColors.Red,
            width: 1.5));
        InputBorder focusedErrorBorder = new OutlineInputBorder(borderSide: new BorderSide(
            color: MaterialColors.Teal,
            width: 5.0));

        tester.PumpWidget(BuildInputDecoratorM2(
            isFocused: true,
            decoration: new InputDecoration(
                errorText: "error",
                errorBorder: errorBorder,
                focusedErrorBorder: focusedErrorBorder)));
        tester.PumpAndSettle(); // Border changes are animated.
        Assert.Equal(focusedErrorBorder, GetBorder(tester));

        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            errorText: "error",
            errorBorder: errorBorder,
            focusedErrorBorder: focusedErrorBorder)));
        tester.PumpAndSettle(); // Border changes are animated.
        Assert.Equal(errorBorder, GetBorder(tester));

        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            errorText: "error",
            enabled: false,
            errorBorder: errorBorder,
            focusedErrorBorder: focusedErrorBorder)));
        tester.PumpAndSettle(); // Border changes are animated.
        Assert.Equal(errorBorder, GetBorder(tester));

        tester.PumpWidget(BuildInputDecoratorM2(
            isFocused: true,
            decoration: new InputDecoration(
                error: new Text("error"),
                errorBorder: errorBorder,
                focusedErrorBorder: focusedErrorBorder)));
        tester.PumpAndSettle(); // Border changes are animated.
        Assert.Equal(focusedErrorBorder, GetBorder(tester));

        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            error: new Text("error"),
            errorBorder: errorBorder,
            focusedErrorBorder: focusedErrorBorder)));
        tester.PumpAndSettle(); // Border changes are animated.
        Assert.Equal(errorBorder, GetBorder(tester));

        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            error: new Text("error"),
            enabled: false,
            errorBorder: errorBorder,
            focusedErrorBorder: focusedErrorBorder)));
        tester.PumpAndSettle(); // Border changes are animated.
        Assert.Equal(errorBorder, GetBorder(tester));
    }

    [Fact(DisplayName = "Material2 InputDecorator shows error widget")]
    public void M2_InputDecoratorShowsErrorWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(error: new Text(
            "error",
            style: new TextStyle(FontSize: 20.0)))));

        Finds.OneWidget(Find.Text("error"));
    }

    [DebugOnlyFact(DisplayName = "Material2 InputDecorator throws when error text and error widget are provided")]
    public void M2_InputDecoratorThrowsWhenErrorTextAndErrorWidgetAreProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.Throws<AssertionError>(() =>
        {
            BuildInputDecoratorM2(decoration: new InputDecoration(
                errorText: "errorText",
                error: new Text("error", style: new TextStyle(FontSize: 20.0))));
        });
    }

    [Fact(DisplayName = "InputDecorator prefix/suffix texts")]
    public void InputDecoratorPrefixSuffixTexts()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            prefixText: "p",
            suffixText: "s",
            filled: true)));

        // Overall height for this InputDecorator is 40dps:
        //   12 - top padding
        //   16 - input text (font size 16dps)
        //   12 - bottom padding
        //
        // The prefix and suffix wrap the input text and are left and right justified
        // respectively. They should have the same height as the input text (16).
        Assert.Equal(
            new Size(800.0, WidgetConstants.MinInteractiveDimension),
            tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(16.0, tester.GetSize(Find.Text("text")).Height);
        Assert.Equal(16.0, tester.GetSize(Find.Text("p")).Height);
        Assert.Equal(16.0, tester.GetSize(Find.Text("s")).Height);
        Assert.Equal(16.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(16.0, tester.GetTopLeft(Find.Text("p")).Dy);
        Assert.Equal(12.0, tester.GetTopLeft(Find.Text("p")).Dx);
        Assert.Equal(16.0, tester.GetTopLeft(Find.Text("s")).Dy);
        Assert.Equal(788.0, tester.GetTopRight(Find.Text("s")).Dx);

        // layout is a row: [p text s]
        Assert.Equal(12.0, tester.GetTopLeft(Find.Text("p")).Dx);
        Assert.True(tester.GetTopRight(Find.Text("p")).Dx <= tester.GetTopLeft(Find.Text("text")).Dx);
        Assert.True(tester.GetTopRight(Find.Text("text")).Dx <= tester.GetTopLeft(Find.Text("s")).Dx);
    }

    [Fact(DisplayName = "InputDecorator icon/prefix/suffix")]
    public void InputDecoratorIconPrefixSuffix()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            prefixText: "p",
            suffixText: "s",
            icon: new Icon(Icons.Android),
            filled: true)));

        // Overall height for this InputDecorator is 40dps:
        //   12 - top padding
        //   16 - input text (font size 16dps)
        //   12 - bottom padding
        Assert.Equal(
            new Size(800.0, WidgetConstants.MinInteractiveDimension),
            tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(16.0, tester.GetSize(Find.Text("text")).Height);
        Assert.Equal(16.0, tester.GetSize(Find.Text("p")).Height);
        Assert.Equal(16.0, tester.GetSize(Find.Text("s")).Height);
        Assert.Equal(16.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(16.0, tester.GetTopLeft(Find.Text("p")).Dy);
        Assert.Equal(16.0, tester.GetTopLeft(Find.Text("s")).Dy);
        Assert.Equal(788.0, tester.GetTopRight(Find.Text("s")).Dx);
        Assert.Equal(24.0, tester.GetSize(Find.ByType<Icon>()).Height);

        // The 24dps high icon is centered on the 16dps high input line
        Assert.Equal(12.0, tester.GetTopLeft(Find.ByType<Icon>()).Dy);

        // layout is a row: [icon, p text s]
        Assert.Equal(0.0, tester.GetTopLeft(Find.ByType<Icon>()).Dx);
        Assert.True(tester.GetTopRight(Find.ByType<Icon>()).Dx <= tester.GetTopLeft(Find.Text("p")).Dx);
        Assert.True(tester.GetTopRight(Find.Text("p")).Dx <= tester.GetTopLeft(Find.Text("text")).Dx);
        Assert.True(tester.GetTopRight(Find.Text("text")).Dx <= tester.GetTopLeft(Find.Text("s")).Dx);
    }

    [Fact(DisplayName = "InputDecorator prefix/suffix widgets")]
    public void InputDecoratorPrefixSuffixWidgets()
    {
        using FrameworkDartTester tester = CreateTester();
        var pKey = new ValueKey<string>("p");
        var sKey = new ValueKey<string>("s");
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            prefix: new Padding(key: pKey, insets: EdgeInsets.All(4.0), child: new Text("p")),
            suffix: new Padding(key: sKey, insets: EdgeInsets.All(4.0), child: new Text("s")),
            filled: true)));

        // Overall height for this InputDecorator is 48dps because
        // the prefix and the suffix widget is surrounded with padding:
        //   12 - top padding
        //    4 - top prefix/suffix padding
        //   16 - input text (font size 16dps)
        //    4 - bottom prefix/suffix padding
        //   12 - bottom padding
        Assert.Equal(new Size(800.0, 48.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(16.0, tester.GetSize(Find.Text("text")).Height);
        Assert.Equal(24.0, tester.GetSize(Find.ByKey(pKey)).Height);
        Assert.Equal(16.0, tester.GetSize(Find.Text("p")).Height);
        Assert.Equal(24.0, tester.GetSize(Find.ByKey(sKey)).Height);
        Assert.Equal(16.0, tester.GetSize(Find.Text("s")).Height);
        Assert.Equal(16.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(12.0, tester.GetTopLeft(Find.ByKey(pKey)).Dy);
        Assert.Equal(16.0, tester.GetTopLeft(Find.Text("p")).Dy);
        Assert.Equal(12.0, tester.GetTopLeft(Find.ByKey(sKey)).Dy);
        Assert.Equal(16.0, tester.GetTopLeft(Find.Text("s")).Dy);
        Assert.Equal(788.0, tester.GetTopRight(Find.ByKey(sKey)).Dx);
        Assert.Equal(784.0, tester.GetTopRight(Find.Text("s")).Dx);

        // layout is a row: [prefix text suffix]
        Assert.Equal(12.0, tester.GetTopLeft(Find.ByKey(pKey)).Dx);
        Assert.Equal(tester.GetTopLeft(Find.Text("text")).Dx, tester.GetTopRight(Find.ByKey(pKey)).Dx);
        Assert.True(tester.GetTopRight(Find.Text("text")).Dx <= tester.GetTopRight(Find.ByKey(sKey)).Dx);
    }

    [Fact(DisplayName = "InputDecorator tall prefix")]
    public void InputDecoratorTallPrefix()
    {
        using FrameworkDartTester tester = CreateTester();
        var pKey = new ValueKey<string>("p");
        tester.PumpWidget(BuildInputDecoratorM2(
            decoration: new InputDecoration(prefix: new SizedBox(key: pKey, height: 100, width: 10), filled: true),
            child: new Text("text", style: new TextStyle(FontFamily: "FlutterTest", FontSize: 20.0))));

        // Overall height for this InputDecorator is ~127.2dps because
        // the prefix is 100dps tall, but it aligns with the input's baseline,
        // overlapping the input a bit.
        //   12 - top padding
        //  100 - total height of prefix
        //  -15 - input prefix overlap (distance input top to baseline = 20 * 0.75)
        //   20 - input text (font size 16dps)
        //    0 - bottom prefix/suffix padding
        //   12 - bottom padding
        Assert.Equal(800.0, tester.GetSize(Find.ByType<InputDecorator>()).Width);
        Assert.Equal(129.0, tester.GetSize(Find.ByType<InputDecorator>()).Height);
        Assert.Equal(20.0, tester.GetSize(Find.Text("text")).Height);
        Assert.Equal(100.0, tester.GetSize(Find.ByKey(pKey)).Height);
        Assert.Equal(97.0, tester.GetTopLeft(Find.Text("text")).Dy); // 12 + 100 - 15
        Assert.Equal(12.0, tester.GetTopLeft(Find.ByKey(pKey)).Dy);

        // layout is a row: [prefix text suffix]
        Assert.Equal(12.0, tester.GetTopLeft(Find.ByKey(pKey)).Dx);
        Assert.Equal(tester.GetTopLeft(Find.Text("text")).Dx, tester.GetTopRight(Find.ByKey(pKey)).Dx);
    }

    [Fact(DisplayName = "InputDecorator tall prefix with border")]
    public void InputDecoratorTallPrefixWithBorder()
    {
        using FrameworkDartTester tester = CreateTester();
        var pKey = new ValueKey<string>("p");
        tester.PumpWidget(BuildInputDecoratorM2(
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                prefix: new SizedBox(key: pKey, height: 100, width: 10),
                filled: true),
            child: new Text("text", style: new TextStyle(FontFamily: "FlutterTest", FontSize: 20.0))));

        // Overall height for this InputDecorator is ~127.2dps because
        // the prefix is 100dps tall, but it aligns with the input's baseline,
        // overlapping the input a bit.
        //   24 - top padding
        //  100 - total height of prefix
        //  -15 - input prefix overlap (distance input top to baseline, not exact)
        //   20 - input text (font size 16dps)
        //    0 - bottom prefix/suffix padding
        //   16 - bottom padding
        // When a border is present, the input text and prefix/suffix are centered
        // within the input. Here, that will be content of height 106, centered
        // within an input of height 145. That gives 20 pixels of space on each side
        // of the content, so the prefix is positioned at 19, and the text is at
        // 20+100-15=105.
        Assert.Equal(800.0, tester.GetSize(Find.ByType<InputDecorator>()).Width);
        Assert.Equal(145.0, tester.GetSize(Find.ByType<InputDecorator>()).Height);
        Assert.Equal(20.0, tester.GetSize(Find.Text("text")).Height);
        Assert.Equal(100.0, tester.GetSize(Find.ByKey(pKey)).Height);
        Assert.Equal(105.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(20.0, tester.GetTopLeft(Find.ByKey(pKey)).Dy);

        // layout is a row: [prefix text suffix]
        Assert.Equal(12.0, tester.GetTopLeft(Find.ByKey(pKey)).Dx);
        Assert.Equal(tester.GetTopLeft(Find.Text("text")).Dx, tester.GetTopRight(Find.ByKey(pKey)).Dx);
    }

    [Fact(DisplayName = "InputDecorator prefixIcon/suffixIcon")]
    public void InputDecoratorPrefixIconSuffixIcon()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            prefixIcon: new Icon(Icons.Pages),
            suffixIcon: new Icon(Icons.Satellite),
            filled: true)));

        // Overall height for this InputDecorator is 48dps because the prefix icon's minimum size
        // is 48x48 and the rest of the elements only require 40dps:
        //   12 - top padding
        //   16 - input text (font size 16dps)
        //   12 - bottom padding
        Assert.Equal(new Size(800.0, 48.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(16.0, tester.GetSize(Find.Text("text")).Height);
        Assert.Equal(48.0, tester.GetSize(Find.ByIcon(Icons.Pages)).Height);
        Assert.Equal(48.0, tester.GetSize(Find.ByIcon(Icons.Satellite)).Height);
        Assert.Equal(12.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(0.0, tester.GetTopLeft(Find.ByIcon(Icons.Pages)).Dy);
        Assert.Equal(0.0, tester.GetTopLeft(Find.ByIcon(Icons.Satellite)).Dy);
        Assert.Equal(800.0, tester.GetTopRight(Find.ByIcon(Icons.Satellite)).Dx);

        // layout is a row: [icon text icon]
        Assert.Equal(0.0, tester.GetTopLeft(Find.ByIcon(Icons.Pages)).Dx);
        Assert.True(tester.GetTopRight(Find.ByIcon(Icons.Pages)).Dx <= tester.GetTopLeft(Find.Text("text")).Dx);
        Assert.True(tester.GetTopRight(Find.Text("text")).Dx <= tester.GetTopLeft(Find.ByIcon(Icons.Satellite)).Dx);
    }

    [Fact(DisplayName = "Material2 - InputDecorator suffixIcon color in error state")]
    public void Material2InputDecoratorSuffixIconColorInErrorState()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(child: new TextField(decoration: new InputDecoration(
                suffixIcon: new IconButton(icon: new Icon(Icons.Close), onPressed: () => { }),
                errorText: "Error state",
                filled: true)))));

        ThemeData theme = Theme.Of(tester.Element(Find.ByType<TextField>()));
        Assert.Equal(theme.ColorScheme.Error, GetIconStyle(tester, Icons.Close)?.Color);
    }

    [Fact(DisplayName = "InputDecorator prefixIconConstraints/suffixIconConstraints")]
    public void InputDecoratorPrefixIconConstraintsSuffixIconConstraints()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            prefixIcon: new Icon(Icons.Pages),
            prefixIconConstraints: new BoxConstraints(MinWidth: 32, MinHeight: 32),
            suffixIcon: new Icon(Icons.Satellite),
            suffixIconConstraints: new BoxConstraints(MinWidth: 25, MinHeight: 25),
            isDense: true)));

        // Overall height for this InputDecorator is 32px because the prefix icon
        // is now a custom value
        Assert.Equal(new Size(800.0, 32.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(16.0, tester.GetSize(Find.Text("text")).Height);
        Assert.Equal(32.0, tester.GetSize(Find.ByIcon(Icons.Pages)).Height);
        Assert.Equal(25.0, tester.GetSize(Find.ByIcon(Icons.Satellite)).Height);

        // (InputDecorator height - Text widget height) / 2
        Assert.Equal((32.0 - 16.0) / 2, tester.GetTopLeft(Find.Text("text")).Dy);
        // prefixIcon should take up the entire height of InputDecorator
        Assert.Equal(0.0, tester.GetTopLeft(Find.ByIcon(Icons.Pages)).Dy);
        // (InputDecorator height - suffixIcon height) / 2
        Assert.Equal((32.0 - 25.0) / 2, tester.GetTopLeft(Find.ByIcon(Icons.Satellite)).Dy);
        Assert.Equal(800.0, tester.GetTopRight(Find.ByIcon(Icons.Satellite)).Dx);
    }

    [Fact(DisplayName = "prefix/suffix icons are centered when smaller than 48 by 48")]
    public void PrefixSuffixIconsAreCenteredWhenSmallerThan48By48()
    {
        using FrameworkDartTester tester = CreateTester();
        var prefixKey = new ValueKey<string>("prefix");
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            prefixIcon: new Padding(
                EdgeInsets.All(16.0),
                child: new SizedBox(width: 8.0, height: 8.0, key: prefixKey)),
            filled: true)));

        // Overall height for this InputDecorator is 48dps because the prefix icon's minimum size
        // is 48x48 and the rest of the elements only require 40dps:
        //   12 - top padding
        //   16 - input text (font size 16dps)
        //   12 - bottom padding
        Assert.Equal(new Size(800.0, 48.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(16.0, tester.GetSize(Find.ByKey(prefixKey)).Height);
        Assert.Equal(16.0, tester.GetTopLeft(Find.ByKey(prefixKey)).Dy);
    }

    [Fact(DisplayName = "Material2 InputDecorator respects reduced theme visualDensity")]
    public void M2_InputDecoratorRespectsReducedThemeVisualDensity()
    {
        using FrameworkDartTester tester = CreateTester();
        // Label is visible, hint is not (opacity 0.0).
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            visualDensity: VisualDensity.Compact,
            decoration: new InputDecoration(labelText: "label", hintText: "hint")));

        // The label is not floating so it's vertically centered.
        Assert.Equal(new Size(800.0, 48.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(24.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(40.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(16.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(32.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(0.0, GetOpacity(tester, "hint"));
        Assert.Equal(48.0, GetBorderBottom(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));

        // Label moves upwards, hint is visible (opacity 1.0).
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            isFocused: true,
            visualDensity: VisualDensity.Compact,
            decoration: new InputDecoration(labelText: "label", hintText: "hint")));

        // The hint's opacity animates from 0.0 to 1.0.
        // The animation's default duration is 20ms.
        {
            tester.Pump(Ms(9));
            double hintOpacity9ms = GetOpacity(tester, "hint");
            InExclusiveRange(0.0, 1.0, hintOpacity9ms);
            tester.Pump(Ms(9));
            double hintOpacity18ms = GetOpacity(tester, "hint");
            InExclusiveRange(hintOpacity9ms, 1.0, hintOpacity18ms);
        }

        tester.PumpAndSettle();
        Assert.Equal(new Size(800.0, 48.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(24.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(40.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(8.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(20.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(24.0, tester.GetTopLeft(Find.Text("hint")).Dy);
        Assert.Equal(40.0, tester.GetBottomLeft(Find.Text("hint")).Dy);
        Assert.Equal(1.0, GetOpacity(tester, "hint"));
        Assert.Equal(48.0, GetBorderBottom(tester));
        Assert.Equal(2.0, GetBorderWeight(tester));

        tester.PumpWidget(BuildInputDecoratorM2(
            isFocused: true,
            visualDensity: VisualDensity.Compact,
            decoration: new InputDecoration(labelText: "label", hintText: "hint")));

        // The hint's opacity animates from 1.0 to 0.0.
        // The animation's default duration is 20ms.
        {
            tester.Pump(Ms(9));
            double hintOpacity9ms = GetOpacity(tester, "hint");
            InExclusiveRange(0.0, 1.0, hintOpacity9ms);
            tester.Pump(Ms(9));
            double hintOpacity18ms = GetOpacity(tester, "hint");
            InExclusiveRange(0.0, hintOpacity9ms, hintOpacity18ms);
        }

        tester.PumpAndSettle();
        Assert.Equal(new Size(800.0, 48.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(24.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(40.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(8.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(20.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(24.0, tester.GetTopLeft(Find.Text("hint")).Dy);
        Assert.Equal(40.0, tester.GetBottomLeft(Find.Text("hint")).Dy);
        Assert.Equal(0.0, GetOpacity(tester, "hint"));
        Assert.Equal(48.0, GetBorderBottom(tester));
        Assert.Equal(2.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "Material2 InputDecorator respects increased theme visualDensity")]
    public void M2_InputDecoratorRespectsIncreasedThemeVisualDensity()
    {
        using FrameworkDartTester tester = CreateTester();
        // Label is visible, hint is not (opacity 0.0).
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            visualDensity: new VisualDensity(horizontal: 2.0, vertical: 2.0),
            decoration: new InputDecoration(labelText: "label", hintText: "hint")));

        // The label is not floating so it's vertically centered.
        Assert.Equal(new Size(800.0, 64.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(32.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(48.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(24.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(40.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(0.0, GetOpacity(tester, "hint"));
        Assert.Equal(64.0, GetBorderBottom(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));

        // Label moves upwards, hint is visible (opacity 1.0).
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            isFocused: true,
            visualDensity: new VisualDensity(horizontal: 2.0, vertical: 2.0),
            decoration: new InputDecoration(labelText: "label", hintText: "hint")));

        // The hint's opacity animates from 0.0 to 1.0.
        // The animation's default duration is 20ms.
        {
            tester.Pump(Ms(9));
            double hintOpacity9ms = GetOpacity(tester, "hint");
            InExclusiveRange(0.0, 1.0, hintOpacity9ms);
            tester.Pump(Ms(9));
            double hintOpacity18ms = GetOpacity(tester, "hint");
            InExclusiveRange(hintOpacity9ms, 1.0, hintOpacity18ms);
        }

        tester.PumpAndSettle();
        Assert.Equal(new Size(800.0, 64.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(32.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(48.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(16.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(28.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(32.0, tester.GetTopLeft(Find.Text("hint")).Dy);
        Assert.Equal(48.0, tester.GetBottomLeft(Find.Text("hint")).Dy);
        Assert.Equal(1.0, GetOpacity(tester, "hint"));
        Assert.Equal(64.0, GetBorderBottom(tester));
        Assert.Equal(2.0, GetBorderWeight(tester));

        tester.PumpWidget(BuildInputDecoratorM2(
            isFocused: true,
            visualDensity: new VisualDensity(horizontal: 2.0, vertical: 2.0),
            decoration: new InputDecoration(labelText: "label", hintText: "hint")));

        // The hint's opacity animates from 1.0 to 0.0.
        // The animation's default duration is 20ms.
        {
            tester.Pump(Ms(9));
            double hintOpacity9ms = GetOpacity(tester, "hint");
            InExclusiveRange(0.0, 1.0, hintOpacity9ms);
            tester.Pump(Ms(9));
            double hintOpacity18ms = GetOpacity(tester, "hint");
            InExclusiveRange(0.0, hintOpacity9ms, hintOpacity18ms);
        }

        tester.PumpAndSettle();
        Assert.Equal(new Size(800.0, 64.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(32.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(48.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(16.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(28.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(32.0, tester.GetTopLeft(Find.Text("hint")).Dy);
        Assert.Equal(48.0, tester.GetBottomLeft(Find.Text("hint")).Dy);
        Assert.Equal(0.0, GetOpacity(tester, "hint"));
        Assert.Equal(64.0, GetBorderBottom(tester));
        Assert.Equal(2.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "prefix/suffix icons increase height of decoration when larger than 48 by 48")]
    public void PrefixSuffixIconsIncreaseHeightOfDecorationWhenLargerThan48By48()
    {
        using FrameworkDartTester tester = CreateTester();
        var prefixKey = new ValueKey<string>("prefix");
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            prefixIcon: new SizedBox(width: 100.0, height: 100.0, key: prefixKey),
            filled: true)));

        // Overall height for this InputDecorator is 100dps because the prefix icon's size
        // is 100x100 and the rest of the elements only require 40dps:
        //   12 - top padding
        //   16 - input text (font size 16dps)
        //   12 - bottom padding
        Assert.Equal(new Size(800.0, 100.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(100.0, tester.GetSize(Find.ByKey(prefixKey)).Height);
        Assert.Equal(0.0, tester.GetTopLeft(Find.ByKey(prefixKey)).Dy);
    }

    [Fact(DisplayName = "constraints No InputDecorator constraints")]
    public void Constraints_NoInputDecoratorConstraints()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2());

        // Should fill the screen width and be default height
        Assert.Equal(new Size(800, 48), tester.GetSize(Find.ByType<InputDecorator>()));
    }

    [Fact(DisplayName = "constraints InputDecoratorThemeData constraints")]
    public void Constraints_InputDecoratorThemeDataConstraints()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(theme: new ThemeData(
            inputDecorationTheme: new InputDecorationThemeData(constraints: new BoxConstraints(
            MaxWidth: 300,
            MaxHeight: 40)))));

        // Theme settings should make it 300x40 pixels
        Assert.Equal(new Size(300, 40), tester.GetSize(Find.ByType<InputDecorator>()));
    }

    [Fact(DisplayName = "constraints InputDecorator constraints")]
    public void Constraints_InputDecoratorConstraints()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(
            theme: new ThemeData(inputDecorationTheme: new InputDecorationThemeData(constraints: new BoxConstraints(
                MaxWidth: 300,
                MaxHeight: 40))),
            decoration: new InputDecoration(constraints: new BoxConstraints(MaxWidth: 200, MaxHeight: 32))));

        // InputDecoration.constraints should override the theme. It should be
        // only 200x32 pixels
        Assert.Equal(new Size(200, 32), tester.GetSize(Find.ByType<InputDecorator>()));
    }

    [Fact(DisplayName = "simple case align top (default)")]
    public void SimpleCase_AlignTopDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        string text = "text";
        tester.PumpWidget(BuildInputDecoratorM2(
            expands: true,
            decoration: new InputDecoration(filled: true),
            textAlignVertical: TextAlignVertical.Top,
            child: new Text(text, style: new TextStyle(FontFamily: "FlutterTest", FontSize: 20.0))));

        // Same as the default case above.
        Assert.Equal(12.0, tester.GetTopLeft(Find.Text(text)).Dy);
    }

    [Fact(DisplayName = "simple case align center")]
    public void SimpleCase_AlignCenter()
    {
        using FrameworkDartTester tester = CreateTester();
        string text = "text";
        tester.PumpWidget(BuildInputDecoratorM2(
            expands: true,
            decoration: new InputDecoration(filled: true),
            textAlignVertical: TextAlignVertical.Center,
            child: new Text(text, style: new TextStyle(FontFamily: "FlutterTest", FontSize: 20.0))));

        // Below the top aligned case.
        Assert.Equal(290.0, tester.GetTopLeft(Find.Text(text)).Dy);
    }

    [Fact(DisplayName = "simple case align bottom")]
    public void SimpleCase_AlignBottom()
    {
        using FrameworkDartTester tester = CreateTester();
        string text = "text";
        tester.PumpWidget(BuildInputDecoratorM2(
            expands: true,
            decoration: new InputDecoration(filled: true),
            textAlignVertical: TextAlignVertical.Bottom,
            child: new Text(text, style: new TextStyle(FontFamily: "FlutterTest", FontSize: 20.0))));

        // Below the center aligned case.
        Assert.Equal(568.0, tester.GetTopLeft(Find.Text(text)).Dy);
    }

    [Fact(DisplayName = "align as a double")]
    public void AlignAsADouble()
    {
        using FrameworkDartTester tester = CreateTester();
        string text = "text";
        tester.PumpWidget(BuildInputDecoratorM2(
            expands: true,
            decoration: new InputDecoration(filled: true),
            textAlignVertical: new TextAlignVertical(y: 0.75),
            child: new Text(text, style: new TextStyle(FontFamily: "FlutterTest", FontSize: 20.0))));

        // In between the center and bottom aligned cases.
        Assert.Equal(498.5, tester.GetTopLeft(Find.Text(text)).Dy);
    }

    [Fact(DisplayName = "works with density and content padding")]
    public void WorksWithDensityAndContentPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new ValueKey<string>("child");
        var containerKey = new ValueKey<string>("container");
        double totalHeight = 100.0;
        double childHeight = 20.0;
        var visualDensity = new VisualDensity(vertical: VisualDensity.MaximumDensity);
        var contentPadding = EdgeInsets.Only(top: 6, bottom: 14);

        tester.PumpWidget(new Center(child: new SizedBox(
            key: containerKey,
            height: totalHeight,
            child: BuildInputDecoratorM2(
                expands: true,
                decoration: new InputDecoration(border: InputBorder.None, contentPadding: contentPadding),
                textAlignVertical: TextAlignVertical.Center,
                visualDensity: visualDensity,
                child: new SizedBox(key: key, height: childHeight)))));

        // Vertical components: contentPadding.vertical, densityOffset.y, child
        double childVerticalSpaceAffordance = totalHeight - visualDensity.BaseSizeAdjustment.Dy
            - contentPadding.Vertical;

        // TextAlignVertical.center is specified so `child` needs to be centered
        // in the available space.
        double childMargin = (childVerticalSpaceAffordance - childHeight) / 2;
        double childTop = visualDensity.BaseSizeAdjustment.Dy / 2.0 + contentPadding.Top + childMargin;

        Assert.Equal(
            tester.GetTopLeft(Find.ByKey(containerKey)).Dy + childTop,
            tester.GetTopLeft(Find.ByKey(key)).Dy);
    }

    [Fact(DisplayName = "align top")]
    public void AlignTop()
    {
        using FrameworkDartTester tester = CreateTester();
        string text = "text";
        tester.PumpWidget(BuildInputDecoratorM2(
            expands: true,
            decoration: new InputDecoration(filled: true, border: new OutlineInputBorder()),
            textAlignVertical: TextAlignVertical.Top,
            child: new Text(text, style: new TextStyle(FontFamily: "FlutterTest", FontSize: 20.0))));

        // Similar to the case without a border, but with a little extra room at
        // the top to make room for the border.
        Assert.Equal(24.0, tester.GetTopLeft(Find.Text(text)).Dy);
    }

    [Fact(DisplayName = "align center (default)")]
    public void AlignCenterDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        string text = "text";
        tester.PumpWidget(BuildInputDecoratorM2(
            expands: true,
            decoration: new InputDecoration(filled: true, border: new OutlineInputBorder()),
            textAlignVertical: TextAlignVertical.Center,
            child: new Text(text, style: new TextStyle(FontFamily: "FlutterTest", FontSize: 20.0))));

        // Below the top aligned case.
        Assert.Equal(290.0, tester.GetTopLeft(Find.Text(text)).Dy);
    }

    [Fact(DisplayName = "outline border align bottom")]
    public void OutlineBorder_AlignBottom()
    {
        using FrameworkDartTester tester = CreateTester();
        string text = "text";
        tester.PumpWidget(BuildInputDecoratorM2(
            expands: true,
            decoration: new InputDecoration(filled: true, border: new OutlineInputBorder()),
            textAlignVertical: TextAlignVertical.Bottom,
            child: new Text(text, style: new TextStyle(FontFamily: "FlutterTest", FontSize: 20.0))));

        // Below the center aligned case.
        Assert.Equal(564.0, tester.GetTopLeft(Find.Text(text)).Dy);
    }

    [Fact(DisplayName = "InputDecorator tall prefix align top")]
    public void InputDecoratorTallPrefixAlignTop()
    {
        using FrameworkDartTester tester = CreateTester();
        var pKey = new ValueKey<string>("p");
        string text = "text";
        tester.PumpWidget(BuildInputDecoratorM2(
            decoration: new InputDecoration(prefix: new SizedBox(key: pKey, height: 100, width: 10), filled: true),
            textAlignVertical: TextAlignVertical.Top,
            child: new Text(text, style: new TextStyle(FontFamily: "FlutterTest", FontSize: 20.0))));

        // Same as the default case above.
        Assert.Equal(97.0, tester.GetTopLeft(Find.Text(text)).Dy);
        Assert.Equal(12.0, tester.GetTopLeft(Find.ByKey(pKey)).Dy);
    }

    [Fact(DisplayName = "prefix InputDecorator tall prefix align center")]
    public void Prefix_InputDecoratorTallPrefixAlignCenter()
    {
        using FrameworkDartTester tester = CreateTester();
        var pKey = new ValueKey<string>("p");
        string text = "text";
        tester.PumpWidget(BuildInputDecoratorM2(
            decoration: new InputDecoration(prefix: new SizedBox(key: pKey, height: 100, width: 10), filled: true),
            textAlignVertical: TextAlignVertical.Center,
            child: new Text(text, style: new TextStyle(FontFamily: "FlutterTest", FontSize: 20.0))));

        // Same as the default case above.
        Assert.Equal(97.0, tester.GetTopLeft(Find.Text(text)).Dy);
        Assert.Equal(12.0, tester.GetTopLeft(Find.ByKey(pKey)).Dy);
    }

    [Fact(DisplayName = "InputDecorator tall prefix align bottom")]
    public void InputDecoratorTallPrefixAlignBottom()
    {
        using FrameworkDartTester tester = CreateTester();
        var pKey = new ValueKey<string>("p");
        string text = "text";
        tester.PumpWidget(BuildInputDecoratorM2(
            decoration: new InputDecoration(prefix: new SizedBox(key: pKey, height: 100, width: 10), filled: true),
            textAlignVertical: TextAlignVertical.Bottom,
            child: new Text(text, style: new TextStyle(FontFamily: "FlutterTest", FontSize: 20.0))));

        // Top of the input + 100 prefix height - overlap
        Assert.Equal(97.0, tester.GetTopLeft(Find.Text(text)).Dy);
        Assert.Equal(12.0, tester.GetTopLeft(Find.ByKey(pKey)).Dy);
    }

    [Fact(DisplayName = "outline border and prefix InputDecorator tall prefix align center")]
    public void OutlineBorderAndPrefix_InputDecoratorTallPrefixAlignCenter()
    {
        using FrameworkDartTester tester = CreateTester();
        var pKey = new ValueKey<string>("p");
        string text = "text";
        tester.PumpWidget(BuildInputDecoratorM2(
            expands: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                prefix: new SizedBox(key: pKey, height: 100, width: 10),
                filled: true),
            textAlignVertical: TextAlignVertical.Center,
            child: new Text(text, style: new TextStyle(FontFamily: "FlutterTest", FontSize: 20.0))));

        // In the middle of the expanded InputDecorator.
        Assert.Equal(332.5, tester.GetTopLeft(Find.Text(text)).Dy);
        Assert.Equal(247.5, tester.GetTopLeft(Find.ByKey(pKey)).Dy);
    }

    [Fact(DisplayName = "InputDecorator tall prefix with border align top")]
    public void InputDecoratorTallPrefixWithBorderAlignTop()
    {
        using FrameworkDartTester tester = CreateTester();
        var pKey = new ValueKey<string>("p");
        string text = "text";
        tester.PumpWidget(BuildInputDecoratorM2(
            expands: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                prefix: new SizedBox(key: pKey, height: 100, width: 10),
                filled: true),
            textAlignVertical: TextAlignVertical.Top,
            child: new Text(text, style: new TextStyle(FontFamily: "FlutterTest", FontSize: 20.0))));

        // Above the center example.
        Assert.Equal(109.0, tester.GetTopLeft(Find.Text(text)).Dy);
        // The prefix is positioned at the top of the input, so this value is
        // the same as the top aligned test without a prefix.
        Assert.Equal(24.0, tester.GetTopLeft(Find.ByKey(pKey)).Dy);
    }

    [Fact(DisplayName = "InputDecorator tall prefix with border align bottom")]
    public void InputDecoratorTallPrefixWithBorderAlignBottom()
    {
        using FrameworkDartTester tester = CreateTester();
        var pKey = new ValueKey<string>("p");
        string text = "text";
        tester.PumpWidget(BuildInputDecoratorM2(
            expands: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                prefix: new SizedBox(key: pKey, height: 100, width: 10),
                filled: true),
            textAlignVertical: TextAlignVertical.Bottom,
            child: new Text(text, style: new TextStyle(FontFamily: "FlutterTest", FontSize: 20.0))));

        // Below the center example.
        Assert.Equal(564.0, tester.GetTopLeft(Find.Text(text)).Dy);
        Assert.Equal(479.0, tester.GetTopLeft(Find.ByKey(pKey)).Dy);
    }

    [Fact(DisplayName = "InputDecorator tall prefix with border align double")]
    public void InputDecoratorTallPrefixWithBorderAlignDouble()
    {
        using FrameworkDartTester tester = CreateTester();
        var pKey = new ValueKey<string>("p");
        string text = "text";
        tester.PumpWidget(BuildInputDecoratorM2(
            expands: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                prefix: new SizedBox(key: pKey, height: 100, width: 10),
                filled: true),
            textAlignVertical: new TextAlignVertical(y: 0.1),
            child: new Text(text, style: new TextStyle(FontFamily: "FlutterTest", FontSize: 20.0))));

        // Between the top and center examples.
        Assert.Equal(355.65, tester.GetTopLeft(Find.Text(text)).Dy);
        Assert.Equal(270.65, tester.GetTopLeft(Find.ByKey(pKey)).Dy);
    }

    [Fact(DisplayName = "label align top (default)")]
    public void Label_AlignTopDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        string text = "text";
        tester.PumpWidget(BuildInputDecoratorM2(
            expands: true,
            decoration: new InputDecoration(labelText: "label", filled: true),
            textAlignVertical: TextAlignVertical.Top,
            child: new Text(text, style: new TextStyle(FontFamily: "FlutterTest", FontSize: 20.0))));

        // The label causes the text to start slightly lower than it would
        // otherwise.
        Assert.Equal(28.0, tester.GetTopLeft(Find.Text(text)).Dy);
    }

    [Fact(DisplayName = "label align center")]
    public void Label_AlignCenter()
    {
        using FrameworkDartTester tester = CreateTester();
        string text = "text";
        tester.PumpWidget(BuildInputDecoratorM2(
            expands: true,
            decoration: new InputDecoration(labelText: "label", filled: true),
            textAlignVertical: TextAlignVertical.Center,
            child: new Text(text, style: new TextStyle(FontFamily: "FlutterTest", FontSize: 20.0))));

        // The label reduces the amount of space available for text, so the
        // center is slightly lower.
        Assert.Equal(298.0, tester.GetTopLeft(Find.Text(text)).Dy);
    }

    [Fact(DisplayName = "label align bottom")]
    public void Label_AlignBottom()
    {
        using FrameworkDartTester tester = CreateTester();
        string text = "text";
        tester.PumpWidget(BuildInputDecoratorM2(
            expands: true,
            decoration: new InputDecoration(labelText: "label", filled: true),
            textAlignVertical: TextAlignVertical.Bottom,
            child: new Text(text, style: new TextStyle(FontFamily: "FlutterTest", FontSize: 20.0))));

        // The label reduces the amount of space available for text, but the
        // bottom line is still in the same place.
        Assert.Equal(568.0, tester.GetTopLeft(Find.Text(text)).Dy);
    }

    [Fact(DisplayName = "Centers when border")]
    public void CentersWhenBorder()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(border: new OutlineInputBorder())));

        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(20.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(36.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(56.0, GetBorderBottom(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "Centers when border and label")]
    public void CentersWhenBorderAndLabel()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            labelText: "label",
            border: new OutlineInputBorder())));

        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(20.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(36.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(56.0, GetBorderBottom(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "Centers when border and contentPadding")]
    public void CentersWhenBorderAndContentPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            contentPadding: EdgeInsets.FromLTRB(12.0, 14.0, 8.0, 14.0))));

        Assert.Equal(new Size(800.0, 48.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(16.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(32.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(48.0, GetBorderBottom(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "Centers when border and contentPadding and label")]
    public void CentersWhenBorderAndContentPaddingAndLabel()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            labelText: "label",
            border: new OutlineInputBorder(),
            contentPadding: EdgeInsets.FromLTRB(12.0, 14.0, 8.0, 14.0))));
        Assert.Equal(
            new Size(800.0, WidgetConstants.MinInteractiveDimension),
            tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(16.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(32.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(48.0, GetBorderBottom(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "Centers when border and lopsided contentPadding and label")]
    public void CentersWhenBorderAndLopsidedContentPaddingAndLabel()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            labelText: "label",
            border: new OutlineInputBorder(),
            contentPadding: EdgeInsets.FromLTRB(12.0, 104.0, 8.0, 0.0))));

        Assert.Equal(new Size(800.0, 120.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(52.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(68.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(120.0, GetBorderBottom(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "Label aligns horizontally with text")]
    public void LabelAlignsHorizontallyWithText()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(
            decoration: new InputDecoration(
                prefixIcon: new Icon(Icons.AcUnit),
                labelText: "label",
                border: new OutlineInputBorder()),
            isFocused: true));

        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(48.0, tester.GetTopLeft(Find.Text("label")).Dx);
        Assert.Equal(48.0, tester.GetBottomLeft(Find.Text("text")).Dx);
        Assert.Equal(2.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "Floating label for filled input decoration is horizontally aligned with text")]
    public void FloatingLabelForFilledInputDecorationIsHorizontallyAlignedWithText()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test added in https://github.com/flutter/flutter/pull/115540.
        tester.PumpWidget(BuildInputDecoratorM2(
            decoration: new InputDecoration(prefixIcon: new Icon(Icons.AcUnit), labelText: "label", filled: true),
            isFocused: true));

        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(48.0, tester.GetTopLeft(Find.Text("label")).Dx);
        Assert.Equal(48.0, tester.GetBottomLeft(Find.Text("text")).Dx);
        Assert.Equal(2.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "top align includes padding")]
    public void TopAlignIncludesPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(
            expands: true,
            textAlignVertical: TextAlignVertical.Top,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                contentPadding: EdgeInsets.FromLTRB(12.0, 24.0, 8.0, 2.0))));

        Assert.Equal(new Size(800.0, 600.0), tester.GetSize(Find.ByType<InputDecorator>()));
        // Aligned to the top including the 24px padding.
        Assert.Equal(24.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(40.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(600.0, GetBorderBottom(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "center align ignores padding")]
    public void CenterAlignIgnoresPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(
            expands: true,
            textAlignVertical: TextAlignVertical.Center,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                contentPadding: EdgeInsets.FromLTRB(12.0, 24.0, 8.0, 2.0))));

        Assert.Equal(new Size(800.0, 600.0), tester.GetSize(Find.ByType<InputDecorator>()));
        // Baseline is on the center of the 600px high input.
        Assert.Equal(292.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(308.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(600.0, GetBorderBottom(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "bottom align includes padding")]
    public void BottomAlignIncludesPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(
            expands: true,
            textAlignVertical: TextAlignVertical.Bottom,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                contentPadding: EdgeInsets.FromLTRB(12.0, 24.0, 8.0, 2.0))));

        Assert.Equal(new Size(800.0, 600.0), tester.GetSize(Find.ByType<InputDecorator>()));
        // Includes bottom padding of 2px.
        Assert.Equal(582.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(598.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(600.0, GetBorderBottom(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "padding exceeds middle keeps top at middle")]
    public void PaddingExceedsMiddleKeepsTopAtMiddle()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(
            expands: true,
            textAlignVertical: TextAlignVertical.Top,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(),
                contentPadding: EdgeInsets.FromLTRB(12.0, 504.0, 8.0, 0.0))));

        Assert.Equal(new Size(800.0, 600.0), tester.GetSize(Find.ByType<InputDecorator>()));
        // Same position as the center example above.
        Assert.Equal(292.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(308.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(600.0, GetBorderBottom(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "counter text has correct right margin - LTR, not dense")]
    public void CounterTextHasCorrectRightMarginLTRNotDense()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(counterText: "test", filled: true)));

        // Margin for text decoration is 12 when filled
        // (dx) - 12 = (text offset)x.
        Assert.Equal(new Size(800.0, 68.0), tester.GetSize(Find.ByType<InputDecorator>()));
        double dx = tester.GetRect(Find.ByType<InputDecorator>()).Right;
        Assert.Equal(dx - 12.0, tester.GetRect(Find.Text("test")).Right);
    }

    [Fact(DisplayName = "counter text has correct right margin - RTL, not dense")]
    public void CounterTextHasCorrectRightMarginRTLNotDense()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(
            textDirection: TextDirection.Rtl,
            decoration: new InputDecoration(counterText: "test", filled: true)));

        // Margin for text decoration is 12 when filled and top left offset is (0, 0)
        // 0 + 12 = 12.
        Assert.Equal(new Size(800.0, 68.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(12.0, tester.GetRect(Find.Text("test")).Left);
    }

    [Fact(DisplayName = "counter text has correct right margin - LTR, dense")]
    public void CounterTextHasCorrectRightMarginLTRDense()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            counterText: "test",
            filled: true,
            isDense: true)));

        // Margin for text decoration is 12 when filled
        // (dx) - 12 = (text offset)x.
        Assert.Equal(new Size(800.0, 52.0), tester.GetSize(Find.ByType<InputDecorator>()));
        double dx = tester.GetRect(Find.ByType<InputDecorator>()).Right;
        Assert.Equal(dx - 12.0, tester.GetRect(Find.Text("test")).Right);
    }

    [Fact(DisplayName = "counter text has correct right margin - RTL, dense")]
    public void CounterTextHasCorrectRightMarginRTLDense()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(
            textDirection: TextDirection.Rtl,
            decoration: new InputDecoration(counterText: "test", filled: true, isDense: true)));

        // Margin for text decoration is 12 when filled and top left offset is (0, 0)
        // 0 + 12 = 12.
        Assert.Equal(new Size(800.0, 52.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(12.0, tester.GetRect(Find.Text("test")).Left);
    }

    [Fact(DisplayName = "InputDecorator error/helper/counter RTL layout")]
    public void InputDecoratorErrorHelperCounterRTLLayout()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(
            textDirection: TextDirection.Rtl,
            decoration: new InputDecoration(
                labelText: "label",
                helperText: "helper",
                counterText: "counter",
                filled: true)));

        // Overall height for this InputDecorator is 76dps:
        //   12 - top padding
        //   12 - floating label (font size 16dps * 0.75 = 12)
        //    4 - floating label / input text gap
        //   16 - input text (font size 16dps)
        //   12 - bottom padding
        //    8 - below the border padding
        //   12 - [counter helper/error] (font size 12dps)
        Assert.Equal(new Size(800.0, 76.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(28.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(44.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(12.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(24.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(56.0, GetBorderBottom(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));
        Assert.Equal(new Offset(12.0, 64.0), tester.GetTopLeft(Find.Text("counter")));
        Assert.Equal(new Offset(788.0, 64.0), tester.GetTopRight(Find.Text("helper")));

        // If both error and helper are specified, show the error
        tester.PumpWidget(BuildInputDecoratorM2(
            textDirection: TextDirection.Rtl,
            decoration: new InputDecoration(
                labelText: "label",
                helperText: "helper",
                errorText: "error",
                counterText: "counter",
                filled: true)));
        tester.PumpAndSettle();
        Assert.Equal(new Offset(12.0, 64.0), tester.GetTopLeft(Find.Text("counter")));
        Assert.Equal(new Offset(788.0, 64.0), tester.GetTopRight(Find.Text("error")));
        Finds.Nothing(Find.Text("helper"));
    }

    [Fact(DisplayName = "InputDecorator prefix/suffix RTL")]
    public void InputDecoratorPrefixSuffixRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(
            textDirection: TextDirection.Rtl,
            decoration: new InputDecoration(prefixText: "p", suffixText: "s", filled: true)));

        // Overall height for this InputDecorator is 40dps:
        //   12 - top padding
        //   16 - input text (font size 16dps)
        //   12 - bottom padding
        Assert.Equal(
            new Size(800.0, WidgetConstants.MinInteractiveDimension),
            tester.GetSize(Find.ByType<InputDecorator>())); // 40 bumped up to minimum.
        Assert.Equal(16.0, tester.GetSize(Find.Text("text")).Height);
        Assert.Equal(16.0, tester.GetSize(Find.Text("p")).Height);
        Assert.Equal(16.0, tester.GetSize(Find.Text("s")).Height);
        Assert.Equal(16.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(16.0, tester.GetTopLeft(Find.Text("p")).Dy);
        Assert.Equal(16.0, tester.GetTopLeft(Find.Text("s")).Dy);

        // layout is a row: [s text p]
        Assert.Equal(12.0, tester.GetTopLeft(Find.Text("s")).Dx);
        Assert.True(tester.GetTopRight(Find.Text("s")).Dx <= tester.GetTopLeft(Find.Text("text")).Dx);
        Assert.True(tester.GetTopRight(Find.Text("text")).Dx <= tester.GetTopLeft(Find.Text("p")).Dx);
    }

    [Fact(DisplayName = "InputDecorator contentPadding RTL layout")]
    public void InputDecoratorContentPaddingRTLLayout()
    {
        using FrameworkDartTester tester = CreateTester();
        // LTR: content left edge is contentPadding.start: 40.0
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            contentPadding: EdgeInsetsDirectional.Only(start: 40.0, top: 12.0, bottom: 12.0),
            labelText: "label",
            hintText: "hint",
            filled: true)));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(40.0, tester.GetTopLeft(Find.Text("text")).Dx);
        Assert.Equal(40.0, tester.GetTopLeft(Find.Text("label")).Dx);
        Assert.Equal(40.0, tester.GetTopLeft(Find.Text("hint")).Dx);

        // RTL: content right edge is 800 - contentPadding.start: 760.0.
        tester.PumpWidget(BuildInputDecoratorM2(
            isFocused: true,
            textDirection: TextDirection.Rtl,
            decoration: new InputDecoration(
                contentPadding: EdgeInsetsDirectional.Only(start: 40.0, top: 12.0, bottom: 12.0),
                labelText: "label",
                hintText: "hint",
                filled: true)));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(760.0, tester.GetTopRight(Find.Text("text")).Dx);
        Assert.Equal(760.0, tester.GetTopRight(Find.Text("label")).Dx);
        Assert.Equal(760.0, tester.GetTopRight(Find.Text("hint")).Dx);
    }

    [Fact(DisplayName = "outline textField")]
    public void OutlineTextField()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(border: new OutlineInputBorder())));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(12.0, tester.GetTopLeft(Find.Text("text")).Dx);
        Assert.Equal(788.0, tester.GetTopRight(Find.Text("text")).Dx);
    }

    [Fact(DisplayName = "outline textField with prefix and suffix icons")]
    public void OutlineTextFieldWithPrefixAndSuffixIcons()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            border: new OutlineInputBorder(),
            prefixIcon: new Icon(Icons.Visibility),
            suffixIcon: new Icon(Icons.Close))));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(48.0, tester.GetTopLeft(Find.Text("text")).Dx);
        Assert.Equal(752.0, tester.GetTopRight(Find.Text("text")).Dx);
    }

    [Fact(DisplayName = "filled textField")]
    public void FilledTextField()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(filled: true)));
        Assert.Equal(new Size(800.0, 48.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(12.0, tester.GetTopLeft(Find.Text("text")).Dx);
        Assert.Equal(788.0, tester.GetTopRight(Find.Text("text")).Dx);
    }

    [Fact(DisplayName = "filled textField with prefix and suffix icons")]
    public void FilledTextFieldWithPrefixAndSuffixIcons()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            filled: true,
            prefixIcon: new Icon(Icons.Visibility),
            suffixIcon: new Icon(Icons.Close))));
        Assert.Equal(new Size(800.0, 48.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(48.0, tester.GetTopLeft(Find.Text("text")).Dx);
        Assert.Equal(752.0, tester.GetTopRight(Find.Text("text")).Dx);
    }

    private static Widget BuildInputDecoratorWithFloatingLabel2(
        TextDirection textDirection,
        bool hasIcon,
        FloatingLabelAlignment alignment,
        bool borderIsOutline = false)
    {
        return BuildInputDecoratorM2(
            textDirection: textDirection,
            decoration: new InputDecoration(
                contentPadding: EdgeInsetsDirectional.Only(start: 40.0, top: 12.0, bottom: 12.0),
                floatingLabelAlignment: alignment,
                icon: hasIcon ? new Icon(Icons.InsertLink) : null,
                labelText: "label",
                hintText: "hint",
                filled: true,
                border: borderIsOutline ? new OutlineInputBorder() : null));
    }

    [Fact(DisplayName = "floatingLabelAlignment LTR with icon aligned start")]
    public void FloatingLabelAlignment_LTRWithIconAligned_Start()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel2(
            textDirection: TextDirection.Ltr,
            hasIcon: true,
            alignment: FloatingLabelAlignment.Start));
        // icon (40) + contentPadding (40)
        Assert.Equal(80.0, tester.GetTopLeft(Find.Text("label")).Dx);

        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel2(
            textDirection: TextDirection.Ltr,
            hasIcon: true,
            alignment: FloatingLabelAlignment.Start,
            borderIsOutline: true));
        // icon (40) + contentPadding (40)
        Assert.Equal(80.0, tester.GetTopLeft(Find.Text("label")).Dx);
    }

    [Fact(DisplayName = "floatingLabelAlignment LTR with icon aligned center")]
    public void FloatingLabelAlignment_LTRWithIconAligned_Center()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel2(
            textDirection: TextDirection.Ltr,
            hasIcon: true,
            alignment: FloatingLabelAlignment.Center));
        // icon (40) + (decorator (800) - icon (40)) / 2
        Assert.Equal(420.0, tester.GetCenter(Find.Text("label")).Dx);

        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel2(
            textDirection: TextDirection.Ltr,
            hasIcon: true,
            alignment: FloatingLabelAlignment.Center,
            borderIsOutline: true));
        // icon (40) + (decorator (800) - icon (40)) / 2
        Assert.Equal(420.0, tester.GetCenter(Find.Text("label")).Dx);
    }

    [Fact(DisplayName = "floatingLabelAlignment LTR without icon aligned start")]
    public void FloatingLabelAlignment_LTRWithoutIconAligned_Start()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel2(
            textDirection: TextDirection.Ltr,
            hasIcon: false,
            alignment: FloatingLabelAlignment.Start));
        // contentPadding (40)
        Assert.Equal(40.0, tester.GetTopLeft(Find.Text("label")).Dx);

        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel2(
            textDirection: TextDirection.Ltr,
            hasIcon: false,
            alignment: FloatingLabelAlignment.Start,
            borderIsOutline: true));
        // contentPadding (40)
        Assert.Equal(40.0, tester.GetTopLeft(Find.Text("label")).Dx);
    }

    [Fact(DisplayName = "floatingLabelAlignment LTR without icon aligned center")]
    public void FloatingLabelAlignment_LTRWithoutIconAligned_Center()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel2(
            textDirection: TextDirection.Ltr,
            hasIcon: false,
            alignment: FloatingLabelAlignment.Center));
        // decorator (800) / 2
        Assert.Equal(400.0, tester.GetCenter(Find.Text("label")).Dx);

        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel2(
            textDirection: TextDirection.Ltr,
            hasIcon: false,
            alignment: FloatingLabelAlignment.Center,
            borderIsOutline: true));
        // decorator (800) / 2
        Assert.Equal(400.0, tester.GetCenter(Find.Text("label")).Dx);
    }

    [Fact(DisplayName = "floatingLabelAlignment RTL with icon aligned start")]
    public void FloatingLabelAlignment_RTLWithIconAligned_Start()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel2(
            textDirection: TextDirection.Rtl,
            hasIcon: true,
            alignment: FloatingLabelAlignment.Start));
        // decorator (800) - icon (40) - contentPadding (40)
        Assert.Equal(720.0, tester.GetTopRight(Find.Text("label")).Dx);

        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel2(
            textDirection: TextDirection.Rtl,
            hasIcon: true,
            alignment: FloatingLabelAlignment.Start,
            borderIsOutline: true));
        // decorator (800) - icon (40) - contentPadding (40)
        Assert.Equal(720.0, tester.GetTopRight(Find.Text("label")).Dx);
    }

    [Fact(DisplayName = "floatingLabelAlignment RTL with icon aligned center")]
    public void FloatingLabelAlignment_RTLWithIconAligned_Center()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel2(
            textDirection: TextDirection.Rtl,
            hasIcon: true,
            alignment: FloatingLabelAlignment.Center));
        // (decorator (800) / icon (40)) / 2
        Assert.Equal(380.0, tester.GetCenter(Find.Text("label")).Dx);

        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel2(
            textDirection: TextDirection.Rtl,
            hasIcon: true,
            alignment: FloatingLabelAlignment.Center,
            borderIsOutline: true));
        // (decorator (800) / icon (40)) / 2
        Assert.Equal(380.0, tester.GetCenter(Find.Text("label")).Dx);
    }

    [Fact(DisplayName = "floatingLabelAlignment RTL without icon aligned start")]
    public void FloatingLabelAlignment_RTLWithoutIconAligned_Start()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel2(
            textDirection: TextDirection.Rtl,
            hasIcon: false,
            alignment: FloatingLabelAlignment.Start));
        // decorator (800) - contentPadding (40)
        Assert.Equal(760.0, tester.GetTopRight(Find.Text("label")).Dx);

        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel2(
            textDirection: TextDirection.Rtl,
            hasIcon: false,
            alignment: FloatingLabelAlignment.Start,
            borderIsOutline: true));
        // decorator (800) - contentPadding (40)
        Assert.Equal(760.0, tester.GetTopRight(Find.Text("label")).Dx);
    }

    [Fact(DisplayName = "floatingLabelAlignment RTL without icon aligned center")]
    public void FloatingLabelAlignment_RTLWithoutIconAligned_Center()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel2(
            textDirection: TextDirection.Rtl,
            hasIcon: false,
            alignment: FloatingLabelAlignment.Center));
        // decorator (800) / 2
        Assert.Equal(400.0, tester.GetCenter(Find.Text("label")).Dx);

        tester.PumpWidget(BuildInputDecoratorWithFloatingLabel2(
            textDirection: TextDirection.Rtl,
            hasIcon: false,
            alignment: FloatingLabelAlignment.Center,
            borderIsOutline: true));
        // decorator (800) / 2
        Assert.Equal(400.0, tester.GetCenter(Find.Text("label")).Dx);
    }

    [Fact(DisplayName = "InputDecorator prefix/suffix dense layout")]
    public void InputDecoratorPrefixSuffixDenseLayout()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(
            isFocused: true,
            decoration: new InputDecoration(isDense: true, prefixText: "p", suffixText: "s", filled: true)));

        // Overall height for this InputDecorator is 32dps:
        //    8 - top padding
        //   16 - input text (font size 16dps)
        //    8 - bottom padding
        //
        // The only difference from normal layout for this case is that the
        // padding above and below the prefix, input text, suffix, is 8 instead of 12.
        Assert.Equal(new Size(800.0, 32.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(16.0, tester.GetSize(Find.Text("text")).Height);
        Assert.Equal(16.0, tester.GetSize(Find.Text("p")).Height);
        Assert.Equal(16.0, tester.GetSize(Find.Text("s")).Height);
        Assert.Equal(8.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(8.0, tester.GetTopLeft(Find.Text("p")).Dy);
        Assert.Equal(12.0, tester.GetTopLeft(Find.Text("p")).Dx);
        Assert.Equal(8.0, tester.GetTopLeft(Find.Text("s")).Dy);
        Assert.Equal(788.0, tester.GetTopRight(Find.Text("s")).Dx);

        // layout is a row: [p text s]
        Assert.Equal(12.0, tester.GetTopLeft(Find.Text("p")).Dx);
        Assert.True(tester.GetTopRight(Find.Text("p")).Dx <= tester.GetTopLeft(Find.Text("text")).Dx);
        Assert.True(tester.GetTopRight(Find.Text("text")).Dx <= tester.GetTopLeft(Find.Text("s")).Dx);

        Assert.Equal(32.0, GetBorderBottom(tester));
        Assert.Equal(2.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "InputDecorator with empty InputDecoration")]
    public void InputDecoratorWithEmptyInputDecoration()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2());

        // Overall height for this InputDecorator is 40dps:
        //   12 - top padding
        //   16 - input text (font size 16dps)
        //   12 - bottom padding
        Assert.Equal(
            new Size(800.0, WidgetConstants.MinInteractiveDimension),
            tester.GetSize(Find.ByType<InputDecorator>())); // 40 bumped up to minimum.
        Assert.Equal(16.0, tester.GetSize(Find.Text("text")).Height);
        Assert.Equal(16.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(WidgetConstants.MinInteractiveDimension, GetBorderBottom(tester)); // 40 bumped up to minimum.
        Assert.Equal(1.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "contentPadding smaller than kMinInteractiveDimension")]
    public void ContentPaddingSmallerThanKMinInteractiveDimension()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/42449
        double verticalPadding = 1.0;
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            hintText: "hint",
            contentPadding: EdgeInsets.Symmetric(vertical: verticalPadding),
            isDense: true)));

        // The overall height is 18dps. This is shorter than
        // kMinInteractiveDimension, but because isDense is true, the minimum is
        // ignored.
        //   16 - input text (font size 16dps)
        //    2 - total vertical padding
        Assert.Equal(new Size(800.0, 18.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(16.0, tester.GetSize(Find.Text("text")).Height);
        Assert.Equal(1.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(0.0, GetOpacity(tester, "hint"));
        Assert.Equal(1.0, GetBorderWeight(tester));

        tester.PumpWidget(BuildInputDecoratorM2(decoration: InputDecoration.Collapsed(hintText: "hint")));

        // The overall height is 16dps. This is shorter than
        // kMinInteractiveDimension, but because isCollapsed is true, the minimum is
        // ignored. There is no padding at all, because isCollapsed doesn't support
        // contentPadding.
        //   16 - input text (font size 16dps)
        Assert.Equal(new Size(800.0, 16.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(16.0, tester.GetSize(Find.Text("text")).Height);
        Assert.Equal(0.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(0.0, GetOpacity(tester, "hint"));
        Assert.Equal(1.0, GetBorderWeight(tester));

        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            hintText: "hint",
            contentPadding: EdgeInsets.Symmetric(vertical: verticalPadding))));

        // The requested overall height is 18dps, however the minimum height is
        // kMinInteractiveDimension because neither isDense or isCollapsed are true.
        //   16 - input text (font size 16dps)
        //    2 - total vertical padding
        Assert.Equal(
            new Size(800.0, WidgetConstants.MinInteractiveDimension),
            tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(16.0, tester.GetSize(Find.Text("text")).Height);
        Assert.Equal(16.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(0.0, GetOpacity(tester, "hint"));
        Assert.Equal(0.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "InputDecorator.collapsed")]
    public void InputDecoratorCollapsed()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(decoration: InputDecoration.Collapsed(hintText: "hint")));

        // Overall height for this InputDecorator is 16dps. There is no minimum
        // height when InputDecoration.collapsed is used.
        //   16 - input text (font size 16dps)
        Assert.Equal(new Size(800.0, 16.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(16.0, tester.GetSize(Find.Text("text")).Height);
        Assert.Equal(0.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(0.0, GetOpacity(tester, "hint"));
        Assert.Equal(0.0, GetBorderWeight(tester));

        // The hint should appear
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            isFocused: true,
            decoration: InputDecoration.Collapsed(hintText: "hint")));
        tester.PumpAndSettle();

        Assert.Equal(new Size(800.0, 16.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(16.0, tester.GetSize(Find.Text("text")).Height);
        Assert.Equal(0.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(16.0, tester.GetSize(Find.Text("hint")).Height);
        Assert.Equal(0.0, tester.GetTopLeft(Find.Text("hint")).Dy);
        Assert.Equal(0.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "InputDecorator with baseStyle")]
    public void InputDecoratorWithBaseStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        // Setting the baseStyle of the InputDecoration and the style of the input
        // text child to a smaller font reduces the InputDecoration's vertical size.
        var style = new TextStyle(FontSize: 10.0);
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            baseStyle: style,
            decoration: new InputDecoration(hintText: "hint", labelText: "label"),
            child: new Text("text", style: style)));

        // Overall height for this InputDecorator is 45.5dps. When the label is
        // floating the layout is:
        //
        //    12  - top padding
        //    7.5 - floating label (font size 10dps * 0.75 = 7.5)
        //    4   - floating label / input text gap
        //   10   - input text (font size 10dps)
        //   12   - bottom padding
        //
        // When the label is not floating, it's vertically centered.
        //
        //   17.75 - top padding
        //      10 - label (font size 10dps)
        //   17.75 - bottom padding (empty input text still appears here)
        Assert.Equal(
            new Size(800.0, WidgetConstants.MinInteractiveDimension),
            tester.GetSize(Find.ByType<InputDecorator>())); // 45.5 bumped up to minimum.
        Assert.Equal(10.0, tester.GetSize(Find.Text("hint")).Height);
        Assert.Equal(10.0, tester.GetSize(Find.Text("label")).Height);
        Assert.Equal(10.0, tester.GetSize(Find.Text("text")).Height);
        Assert.Equal(24.75, tester.GetTopLeft(Find.Text("hint")).Dy);
        Assert.Equal(19.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(24.75, tester.GetTopLeft(Find.Text("text")).Dy);
    }

    [Fact(DisplayName = "InputDecorator with empty style overrides")]
    public void InputDecoratorWithEmptyStyleOverrides()
    {
        using FrameworkDartTester tester = CreateTester();
        // Same as not specifying any style overrides
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            labelText: "label",
            hintText: "hint",
            helperText: "helper",
            counterText: "counter",
            labelStyle: new TextStyle(),
            hintStyle: new TextStyle(),
            errorStyle: new TextStyle(),
            helperStyle: new TextStyle(),
            filled: true)));

        // Overall height for this InputDecorator is 76dps. When the label is
        // floating the layout is:
        //   12 - top padding
        //   12 - floating label (font size 16dps * 0.75 = 12)
        //    4 - floating label / input text gap
        //   16 - input text (font size 16dps)
        //   12 - bottom padding
        //    8 - below the border padding
        //   12 - help/error/counter text (font size 12dps)
        // Label is floating because isEmpty is false.
        Assert.Equal(new Size(800.0, 76.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(28.0, tester.GetTopLeft(Find.Text("text")).Dy);
        Assert.Equal(44.0, tester.GetBottomLeft(Find.Text("text")).Dy);
        Assert.Equal(12.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(24.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(56.0, GetBorderBottom(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));
        Assert.Equal(new Offset(12.0, 64.0), tester.GetTopLeft(Find.Text("helper")));
        Assert.Equal(new Offset(788.0, 64.0), tester.GetTopRight(Find.Text("counter")));
    }

    [Fact(DisplayName = "InputDecoration outline shape with no border and no floating placeholder")]
    public void InputDecorationOutlineShapeWithNoBorderAndNoFloatingPlaceholder()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            decoration: new InputDecoration(
                border: new OutlineInputBorder(borderSide: BorderSide.None),
                floatingLabelBehavior: FloatingLabelBehavior.Never,
                labelText: "label")));

        // Overall height for this InputDecorator is 56dps. Layout is:
        //   20 - top padding
        //   16 - label (font size 16dps)
        //   20 - bottom padding
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(20.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(36.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(56.0, GetBorderBottom(tester));
        Assert.Equal(0.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "InputDecoration outline shape with no border and no floating placeholder not empty")]
    public void InputDecorationOutlineShapeWithNoBorderAndNoFloatingPlaceholderNotEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            border: new OutlineInputBorder(borderSide: BorderSide.None),
            floatingLabelBehavior: FloatingLabelBehavior.Never,
            labelText: "label")));

        // Overall height for this InputDecorator is 56dps. Layout is:
        //   20 - top padding
        //   16 - label (font size 16dps)
        //   20 - bottom padding
        //    expect(tester.widget<Text>(find.text('prefix')).style.color, prefixStyle.color);
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(20.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(36.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(56.0, GetBorderBottom(tester));
        Assert.Equal(0.0, GetBorderWeight(tester));

        // The label should not be seen.
        Assert.Equal(0.0, GetOpacity(tester, "label"));
    }

    [Fact(DisplayName = "InputDecorationThemeData outline border")]
    public void InputDecorationThemeDataOutlineBorder()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            inputDecorationTheme: new InputDecorationThemeData(border: new OutlineInputBorder()),
            decoration: new InputDecoration(labelText: "label")));

        // Overall height for this InputDecorator is 56dps. Layout is:
        //   20 - top padding
        //   16 - label (font size 16dps)
        //   20 - bottom padding
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(20.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(36.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(56.0, GetBorderBottom(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "InputDecorationThemeData outline border, dense layout")]
    public void InputDecorationThemeDataOutlineBorderDenseLayout()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            inputDecorationTheme: new InputDecorationThemeData(border: new OutlineInputBorder(), isDense: true),
            decoration: new InputDecoration(labelText: "label", hintText: "hint")));

        // Overall height for this InputDecorator is 56dps. Layout is:
        //   16 - top padding
        //   16 - label (font size 16dps)
        //   16 - bottom padding
        Assert.Equal(new Size(800.0, 48.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(16.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(32.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(48.0, GetBorderBottom(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));
    }

    [Fact(DisplayName = "InputDecorationThemeData style overrides")]
    public void InputDecorationThemeDataStyleOverrides()
    {
        using FrameworkDartTester tester = CreateTester();
        var defaultStyle = new TextStyle(FontSize: 16.0);
        TextStyle labelStyle = defaultStyle.Merge(new TextStyle(Color: MaterialColors.Red));
        TextStyle hintStyle = defaultStyle.Merge(new TextStyle(Color: MaterialColors.Green));
        TextStyle prefixStyle = defaultStyle.Merge(new TextStyle(Color: MaterialColors.Blue));
        TextStyle suffixStyle = defaultStyle.Merge(new TextStyle(Color: MaterialColors.Purple));

        var style12 = new TextStyle(FontSize: 12.0);
        TextStyle helperStyle = style12.Merge(new TextStyle(Color: MaterialColors.Orange));
        TextStyle counterStyle = style12.Merge(new TextStyle(Color: MaterialColors.Orange));

        // This test also verifies that the default InputDecorator provides a
        // "small concession to backwards compatibility" by not padding on
        // the left and right. If filled is true or an outline border is
        // provided then the horizontal padding is included.
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            inputDecorationTheme: new InputDecorationThemeData(
                labelStyle: labelStyle,
                hintStyle: hintStyle,
                prefixStyle: prefixStyle,
                suffixStyle: suffixStyle,
                helperStyle: helperStyle,
                counterStyle: counterStyle),
            decoration: new InputDecoration(
                labelText: "label",
                hintText: "hint",
                prefixText: "prefix",
                suffixText: "suffix",
                helperText: "helper",
                counterText: "counter")));

        // Overall height for this InputDecorator is 76dps. Layout is:
        //   12 - top padding
        //   12 - floating label (font size 16dps * 0.75 = 12)
        //    4 - floating label / input text gap
        //   16 - prefix/hint/input/suffix text (font size 16dps)
        //   12 - bottom padding
        //    8 - below the border padding
        //   12 - help/error/counter text (font size 12dps)
        Assert.Equal(new Size(800.0, 76.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(20.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(36.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(56.0, GetBorderBottom(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));
        Assert.Equal(new Offset(0.0, 64.0), tester.GetTopLeft(Find.Text("helper")));
        Assert.Equal(new Offset(800.0, 64.0), tester.GetTopRight(Find.Text("counter")));

        // Verify that the styles were passed along
        Assert.Equal(hintStyle.Color, tester.Widget<Text>(Find.Text("hint")).Style!.Color);
        Assert.Equal(prefixStyle.Color, tester.Widget<Text>(Find.Text("prefix")).Style!.Color);
        Assert.Equal(suffixStyle.Color, tester.Widget<Text>(Find.Text("suffix")).Style!.Color);
        Assert.Equal(helperStyle.Color, tester.Widget<Text>(Find.Text("helper")).Style!.Color);
        Assert.Equal(counterStyle.Color, tester.Widget<Text>(Find.Text("counter")).Style!.Color);
        Assert.Equal(labelStyle.Color, GetLabelStyle(tester).Color);
    }

    [Fact(DisplayName = "InputDecorationThemeData style overrides (focused)")]
    public void InputDecorationThemeDataStyleOverridesFocused()
    {
        using FrameworkDartTester tester = CreateTester();
        var defaultStyle = new TextStyle(FontSize: 16.0);
        TextStyle labelStyle = defaultStyle.Merge(new TextStyle(Color: MaterialColors.Red));
        TextStyle floatingLabelStyle = defaultStyle.Merge(new TextStyle(Color: MaterialColors.Indigo));
        TextStyle hintStyle = defaultStyle.Merge(new TextStyle(Color: MaterialColors.Green));
        TextStyle prefixStyle = defaultStyle.Merge(new TextStyle(Color: MaterialColors.Blue));
        TextStyle suffixStyle = defaultStyle.Merge(new TextStyle(Color: MaterialColors.Purple));

        var style12 = new TextStyle(FontSize: 12.0);
        TextStyle helperStyle = style12.Merge(new TextStyle(Color: MaterialColors.Orange));
        TextStyle counterStyle = style12.Merge(new TextStyle(Color: MaterialColors.Orange));

        // This test also verifies that the default InputDecorator provides a
        // "small concession to backwards compatibility" by not padding on
        // the left and right. If filled is true or an outline border is
        // provided then the horizontal padding is included.
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            isFocused: true,
            inputDecorationTheme: new InputDecorationThemeData(
                labelStyle: labelStyle,
                floatingLabelStyle: floatingLabelStyle,
                hintStyle: hintStyle,
                prefixStyle: prefixStyle,
                suffixStyle: suffixStyle,
                helperStyle: helperStyle,
                counterStyle: counterStyle),
            decoration: new InputDecoration(
                labelText: "label",
                hintText: "hint",
                prefixText: "prefix",
                suffixText: "suffix",
                helperText: "helper",
                counterText: "counter")));

        // Overall height for this InputDecorator is 76dps. Layout is:
        //   12 - top padding
        //   12 - floating label (font size 16dps * 0.75 = 12)
        //    4 - floating label / input text gap
        //   16 - prefix/hint/input/suffix text (font size 16dps)
        //   12 - bottom padding
        //    8 - below the border padding
        //   12 - help/error/counter text (font size 12dps)
        Assert.Equal(new Size(800.0, 76.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(12.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(24.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(56.0, GetBorderBottom(tester));
        Assert.Equal(2.0, GetBorderWeight(tester));
        Assert.Equal(new Offset(0.0, 64.0), tester.GetTopLeft(Find.Text("helper")));
        Assert.Equal(new Offset(800.0, 64.0), tester.GetTopRight(Find.Text("counter")));

        // Verify that the styles were passed along
        Assert.Equal(hintStyle.Color, tester.Widget<Text>(Find.Text("hint")).Style!.Color);
        Assert.Equal(prefixStyle.Color, tester.Widget<Text>(Find.Text("prefix")).Style!.Color);
        Assert.Equal(suffixStyle.Color, tester.Widget<Text>(Find.Text("suffix")).Style!.Color);
        Assert.Equal(helperStyle.Color, tester.Widget<Text>(Find.Text("helper")).Style!.Color);
        Assert.Equal(counterStyle.Color, tester.Widget<Text>(Find.Text("counter")).Style!.Color);
        Assert.Equal(floatingLabelStyle.Color, GetLabelStyle(tester).Color);
    }

    [DebugOnlyFact(DisplayName = "Material2 InputDecorator.debugDescribeChildren")]
    public void M2_InputDecoratorDebugDescribeChildren()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(
            decoration: new InputDecoration(
                icon: new Text("icon"),
                labelText: "label",
                hintText: "hint",
                prefixText: "prefix",
                suffixText: "suffix",
                prefixIcon: new Text("prefixIcon"),
                suffixIcon: new Text("suffixIcon"),
                helperText: "helper",
                counterText: "counter"),
            child: new Text("text")));

        // Find the _RenderDecoration render object (which may be wrapped by Semantics)
        RenderObject renderer = tester.RenderObject<RenderObject>(Find.ByType<InputDecorator>());
        // If wrapped by Semantics, walk down to find the actual _RenderDecoration
        while (renderer.DebugDescribeChildren().Count == 1
            && renderer.DebugDescribeChildren().First().Name == "child")
        {
            renderer = ((RenderObject)renderer.DebugDescribeChildren().First().Value!);
        }
        IEnumerable<string> nodeNames = renderer.DebugDescribeChildren().Select<DiagnosticsNode, string>(
            node => node.Name!);
        UnorderedEquals(
            [
                "container",
                "counter",
                "helperError",
                "hint",
                "icon",
                "input",
                "label",
                "prefix",
                "prefixIcon",
                "suffix",
                "suffixIcon"
            ],
            nodeNames);

        var nodeValues = renderer.DebugDescribeChildren().Select<DiagnosticsNode, object>(
            node => node.Value!).ToHashSet();
        Assert.Equal(11, nodeValues.Count);
    }

    [Fact(DisplayName = "InputDecorator with empty border and label")]
    public void InputDecoratorWithEmptyBorderAndLabel()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/14165
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            labelText: "label",
            border: InputBorder.None)));

        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(0.0, GetBorderWeight(tester));
        Assert.Equal(12.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(24.0, tester.GetBottomLeft(Find.Text("label")).Dy);
    }

    [Fact(DisplayName = "Material2 InputDecorator OutlineInputBorder fillColor is clipped by border")]
    public void M2_InputDecoratorOutlineInputBorderFillColorIsClippedByBorder()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/15742
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            filled: true,
            fillColor: new Color(0xFF00FF00),
            border: new OutlineInputBorder(borderRadius: BorderRadius.All(Radius.Circular(12.0))))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<InputDecorator>());

        PaintAssert.Paints(
            box,
            PaintPattern.Paints
                .RRect(
                    style: PaintingStyle.Fill,
                    color: new Color(0xFF00FF00),
                    rrect: BorderRadius.All(Radius.Circular(12.0)).ToRRect(Rect.FromLTWH(0, 0, 800.0, 56.0)))
                .RRect(
                    style: PaintingStyle.Stroke,
                    strokeWidth: 1.0,
                    rrect: RRect.FromLTRBR(0.5, 0.5, 799.5, 55.5, Radius.Circular(11.5))));
    }

    [Fact(DisplayName = "Material2 InputDecorator UnderlineInputBorder fillColor is clipped by border")]
    public void M2_InputDecoratorUnderlineInputBorderFillColorIsClippedByBorder()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            filled: true,
            fillColor: new Color(0xFF00FF00),
            border: new UnderlineInputBorder(borderRadius: BorderRadius.Only(
                bottomLeft: Radius.Circular(12.0),
                bottomRight: Radius.Circular(12.0))))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<InputDecorator>());

        // Fill is the border's outer path, a rounded rectangle
        PaintAssert.Paints(
            box,
            PaintPattern.Paints
                .DRRect(
                    style: PaintingStyle.Fill,
                    inner: RRect.FromLTRBAndCorners(
                        0.0,
                        0.0,
                        800.0,
                        47.0,
                        bottomRight: Radius.Elliptical(12.0, 11.0),
                        bottomLeft: Radius.Elliptical(12.0, 11.0)),
                    outer: RRect.FromLTRBAndCorners(
                        0.0,
                        0.0,
                        800.0,
                        48.0,
                        bottomRight: Radius.Elliptical(12.0, 12.0),
                        bottomLeft: Radius.Elliptical(12.0, 12.0))));
    }

    [Fact(DisplayName = "Material2 InputDecorator OutlineBorder focused label with icon")]
    public void M2_InputDecoratorOutlineBorderFocusedLabelWithIcon()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/82321
        Widget BuildFrame(TextDirection textDirection)
        {
            return new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new Scaffold(body: new Container(
                    padding: EdgeInsets.All(16.0),
                    alignment: Alignment.Center,
                    child: new Directionality(
                        textDirection: textDirection,
                        child: new RepaintBoundary(child: new InputDecorator(
                            isFocused: true,
                            isEmpty: true,
                            decoration: new InputDecoration(
                                filled: true,
                                fillColor: new Color(0xFF00FF00),
                                labelText: "label text",
                                border: new OutlineInputBorder(
                                    borderRadius: BorderRadius.All(Radius.Circular(30.0)),
                                    gapPadding: 0.0))))))));
        }

        tester.PumpWidget(BuildFrame(TextDirection.Ltr));
        // golden: matchesGoldenFile('m2_input_decorator.outline_label.ltr.png')

        tester.PumpWidget(BuildFrame(TextDirection.Rtl));
        // golden: matchesGoldenFile('m2_input_decorator.outline_label.rtl.png')
    }

    [Fact(DisplayName = "Material2 InputDecorator OutlineBorder focused label with icon")]
    public void M2_InputDecoratorOutlineBorderFocusedLabelWithIcon2()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/18111
        Widget BuildFrame(TextDirection textDirection)
        {
            return new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new Scaffold(body: new Container(
                    padding: EdgeInsets.All(16.0),
                    alignment: Alignment.Center,
                    child: new Directionality(
                        textDirection: textDirection,
                        child: new RepaintBoundary(child: new InputDecorator(
                            isFocused: true,
                            isEmpty: true,
                            decoration: new InputDecoration(
                                icon: new Icon(Icons.InsertLink),
                                labelText: "primaryLink",
                                hintText: "Primary link to story",
                                border: new OutlineInputBorder())))))));
        }

        tester.PumpWidget(BuildFrame(TextDirection.Ltr));
        // golden: matchesGoldenFile('m2_input_decorator.outline_icon_label.ltr.png')

        tester.PumpWidget(BuildFrame(TextDirection.Rtl));
        // golden: matchesGoldenFile('m2_input_decorator.outline_icon_label.rtl.png')
    }

    [Fact(DisplayName = "InputDecorator draws and animates hoverColor")]
    public void InputDecoratorDrawsAndAnimatesHoverColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var fillColor = new Color(0x0A000000);
        var hoverColor = new Color(0xFF00FF00);
        var disabledColor = new Color(0x05000000);
        var enabledBorderColor = new Color(0x61000000);

        void PumpDecorator(bool hovering, bool enabled = true, bool filled = true)
        {
            tester.PumpWidget(BuildInputDecoratorM2(
                isHovering: hovering,
                decoration: new InputDecoration(
                    enabled: enabled,
                    filled: filled,
                    hoverColor: hoverColor,
                    disabledBorder: new OutlineInputBorder(borderSide: new BorderSide(color: disabledColor)),
                    border: new OutlineInputBorder(borderSide: new BorderSide(color: enabledBorderColor)))));
        }

        // Test filled text field.
        PumpDecorator(hovering: false);
        AssertSameColor(fillColor, GetContainerColor(tester));
        tester.Pump(TimeSpan.FromSeconds(10));
        AssertSameColor(fillColor, GetContainerColor(tester));

        PumpDecorator(hovering: true);
        AssertSameColor(fillColor, GetContainerColor(tester));
        tester.Pump(Ms(15));
        AssertSameColor(hoverColor, GetContainerColor(tester));

        PumpDecorator(hovering: false);
        AssertSameColor(hoverColor, GetContainerColor(tester));
        tester.Pump(Ms(15));
        AssertSameColor(fillColor, GetContainerColor(tester));

        // Test that for high refresh rate displays, the color mid-animation is somewhere between
        // the fill color and the hover color.
        PumpDecorator(hovering: true);
        AssertSameColor(fillColor, GetContainerColor(tester));
        tester.Pump(Ms(6));
        Color midHoverColor = Color.Lerp(hoverColor.WithAlpha(0), hoverColor, GetHoverAnimation(tester).Value)!;
        AssertSameColor(Color.AlphaBlend(midHoverColor, fillColor), GetContainerColor(tester));

        PumpDecorator(hovering: false, enabled: false);
        AssertSameColor(disabledColor, GetContainerColor(tester));
        tester.Pump(TimeSpan.FromSeconds(10));
        AssertSameColor(disabledColor, GetContainerColor(tester));

        PumpDecorator(hovering: true, enabled: false);
        AssertSameColor(disabledColor, GetContainerColor(tester));
        tester.Pump(TimeSpan.FromSeconds(10));
        AssertSameColor(disabledColor, GetContainerColor(tester));

        // Test outline text field.
        var blendedHoverColor = new Color(0x74004400);
        PumpDecorator(hovering: false, filled: false);
        tester.PumpAndSettle();
        AssertSameColor(enabledBorderColor, GetBorderColor(tester));
        tester.Pump(TimeSpan.FromSeconds(10));
        AssertSameColor(enabledBorderColor, GetBorderColor(tester));

        PumpDecorator(hovering: true, filled: false);
        AssertSameColor(enabledBorderColor, GetBorderColor(tester));
        tester.Pump(Ms(167));
        AssertSameColor(blendedHoverColor, GetBorderColor(tester));

        PumpDecorator(hovering: false, filled: false);
        AssertSameColor(blendedHoverColor, GetBorderColor(tester));
        tester.Pump(Ms(167));
        AssertSameColor(enabledBorderColor, GetBorderColor(tester));

        PumpDecorator(hovering: false, filled: false, enabled: false);
        AssertSameColor(enabledBorderColor, GetBorderColor(tester));
        tester.Pump(Ms(167));
        AssertSameColor(disabledColor, GetBorderColor(tester));

        PumpDecorator(hovering: true, filled: false, enabled: false);
        AssertSameColor(disabledColor, GetBorderColor(tester));
        tester.Pump(TimeSpan.FromSeconds(10));
        AssertSameColor(disabledColor, GetBorderColor(tester));
    }

    [Fact(DisplayName = "InputDecorator draws and animates focusColor")]
    public void InputDecoratorDrawsAndAnimatesFocusColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusColor = new Color(0xFF0000FF);
        var disabledColor = new Color(0x05000000);
        var enabledBorderColor = new Color(0x61000000);

        void PumpDecorator(bool focused, bool enabled = true, bool filled = true)
        {
            tester.PumpWidget(BuildInputDecoratorM2(
                isFocused: focused,
                decoration: new InputDecoration(
                    enabled: enabled,
                    filled: filled,
                    focusColor: focusColor,
                    focusedBorder: new OutlineInputBorder(borderSide: new BorderSide(color: focusColor)),
                    disabledBorder: new OutlineInputBorder(borderSide: new BorderSide(color: disabledColor)),
                    border: new OutlineInputBorder(borderSide: new BorderSide(color: enabledBorderColor)))));
        }

        // Test outline text field default border.
        PumpDecorator(focused: false, filled: false);
        tester.PumpAndSettle();
        Assert.Equal(enabledBorderColor, GetBorderColor(tester));
        tester.Pump(TimeSpan.FromSeconds(10));
        Assert.Equal(enabledBorderColor, GetBorderColor(tester));

        PumpDecorator(focused: true, filled: false);
        Assert.Equal(enabledBorderColor, GetBorderColor(tester));
        tester.Pump(Ms(167));
        Assert.Equal(focusColor, GetBorderColor(tester));

        PumpDecorator(focused: false, filled: false);
        Assert.Equal(focusColor, GetBorderColor(tester));
        tester.Pump(Ms(167));
        Assert.Equal(enabledBorderColor, GetBorderColor(tester));

        PumpDecorator(focused: false, filled: false, enabled: false);
        Assert.Equal(enabledBorderColor, GetBorderColor(tester));
        tester.Pump(Ms(167));
        Assert.Equal(disabledColor, GetBorderColor(tester));

        PumpDecorator(focused: true, filled: false, enabled: false);
        Assert.Equal(disabledColor, GetBorderColor(tester));
        tester.Pump(TimeSpan.FromSeconds(10));
        Assert.Equal(disabledColor, GetBorderColor(tester));
    }

    [Fact(DisplayName = "Material2 InputDecorator withdraws label when not empty or focused")]
    public void M2_InputDecoratorWithdrawsLabelWhenNotEmptyOrFocused()
    {
        using FrameworkDartTester tester = CreateTester();
        void PumpDecorator(
            bool focused,
            bool enabled = true,
            bool filled = false,
            bool empty = true,
            bool directional = false)
        {
            tester.PumpWidget(BuildInputDecoratorM2(
                isEmpty: empty,
                isFocused: focused,
                decoration: new InputDecoration(
                    labelText: "Label",
                    enabled: enabled,
                    filled: filled,
                    focusedBorder: new OutlineInputBorder(),
                    disabledBorder: new OutlineInputBorder(),
                    border: new OutlineInputBorder())));
        }

        PumpDecorator(focused: false);
        tester.PumpAndSettle();
        var labelSize = new Size(80, 16);
        Assert.Equal(new Offset(12, 20), GetLabelRect(tester).TopLeft);
        Assert.Equal(labelSize, GetLabelRect(tester).Size);

        PumpDecorator(focused: false, empty: false);
        tester.PumpAndSettle();
        Assert.Equal(new Offset(12, -5.5), GetLabelRect(tester).TopLeft);
        Assert.Equal(labelSize * 0.75, GetLabelRect(tester).Size);

        PumpDecorator(focused: true);
        tester.PumpAndSettle();
        Assert.Equal(new Offset(12, -5.5), GetLabelRect(tester).TopLeft);
        Assert.Equal(labelSize * 0.75, GetLabelRect(tester).Size);

        PumpDecorator(focused: true, empty: false);
        tester.PumpAndSettle();
        Assert.Equal(new Offset(12, -5.5), GetLabelRect(tester).TopLeft);
        Assert.Equal(labelSize * 0.75, GetLabelRect(tester).Size);

        PumpDecorator(focused: false, enabled: false);
        tester.PumpAndSettle();
        Assert.Equal(new Offset(12, 20), GetLabelRect(tester).TopLeft);
        Assert.Equal(labelSize, GetLabelRect(tester).Size);

        PumpDecorator(focused: false, empty: false, enabled: false);
        tester.PumpAndSettle();
        Assert.Equal(new Offset(12, -5.5), GetLabelRect(tester).TopLeft);
        Assert.Equal(labelSize * 0.75, GetLabelRect(tester).Size);

        // Focused and disabled happens with NavigationMode.directional.
        PumpDecorator(focused: true, enabled: false);
        tester.PumpAndSettle();
        Assert.Equal(new Offset(12, 20), GetLabelRect(tester).TopLeft);
        Assert.Equal(labelSize, GetLabelRect(tester).Size);

        PumpDecorator(focused: true, empty: false, enabled: false);
        tester.PumpAndSettle();
        Assert.Equal(new Offset(12, -5.5), GetLabelRect(tester).TopLeft);
        Assert.Equal(labelSize * 0.75, GetLabelRect(tester).Size);
    }

    [Fact(DisplayName = "InputDecoration default border uses colorScheme")]
    public void InputDecorationDefaultBorderUsesColorScheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(useMaterial3: false);
        Color enabledColor = theme.ColorScheme.OnSurface.WithOpacity(0.38);
        Color disabledColor = theme.DisabledColor;
        Color hoverColor = Color.AlphaBlend(theme.HoverColor.WithOpacity(0.12), enabledColor);

        // Enabled
        tester.PumpWidget(BuildInputDecoratorM2(theme: theme));
        tester.PumpAndSettle();
        Assert.Equal(enabledColor, GetBorderColor(tester));

        // Filled
        tester.PumpWidget(BuildInputDecoratorM2(theme: theme, decoration: new InputDecoration(filled: true)));
        tester.PumpAndSettle();
        Assert.Equal(theme.HintColor, GetBorderColor(tester));

        // Hovering
        tester.PumpWidget(BuildInputDecoratorM2(theme: theme, isHovering: true));
        tester.PumpAndSettle();
        Assert.Equal(hoverColor, GetBorderColor(tester));

        // Focused
        tester.PumpWidget(BuildInputDecoratorM2(theme: theme, isFocused: true));
        tester.PumpAndSettle();
        Assert.Equal(theme.ColorScheme.Primary, GetBorderColor(tester));

        // Error
        tester.PumpWidget(BuildInputDecoratorM2(theme: theme, decoration: new InputDecoration(errorText: "Nope")));
        tester.PumpAndSettle();
        Assert.Equal(theme.ColorScheme.Error, GetBorderColor(tester));

        // Disabled
        tester.PumpWidget(BuildInputDecoratorM2(theme: theme, decoration: new InputDecoration(enabled: false)));
        tester.PumpAndSettle();
        Assert.Equal(disabledColor, GetBorderColor(tester));

        // Disabled, filled
        tester.PumpWidget(BuildInputDecoratorM2(
            theme: theme,
            decoration: new InputDecoration(enabled: false, filled: true)));
        tester.PumpAndSettle();
        Assert.Equal(MaterialColors.Transparent, GetBorderColor(tester));
    }

    [Fact(DisplayName = "InputDecoration borders")]
    public void InputDecorationBorders()
    {
        using FrameworkDartTester tester = CreateTester();
        InputBorder errorBorder = new OutlineInputBorder(borderSide: new BorderSide(
            color: MaterialColors.Red,
            width: 1.5));
        InputBorder focusedBorder = new OutlineInputBorder(borderSide: new BorderSide(
            color: MaterialColors.Green,
            width: 4.0));
        InputBorder focusedErrorBorder = new OutlineInputBorder(borderSide: new BorderSide(
            color: MaterialColors.Teal,
            width: 5.0));
        InputBorder disabledBorder = new OutlineInputBorder(borderSide: new BorderSide(
            color: MaterialColors.Grey,
            width: 0.0));
        InputBorder enabledBorder = new OutlineInputBorder(borderSide: new BorderSide(
            color: MaterialColors.Blue,
            width: 2.5));

        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            errorBorder: errorBorder,
            focusedBorder: focusedBorder,
            focusedErrorBorder: focusedErrorBorder,
            disabledBorder: disabledBorder,
            enabledBorder: enabledBorder)));
        Assert.Equal(enabledBorder, GetBorder(tester));

        tester.PumpWidget(BuildInputDecoratorM2(
            isFocused: true,
            decoration: new InputDecoration(
                errorBorder: errorBorder,
                focusedBorder: focusedBorder,
                focusedErrorBorder: focusedErrorBorder,
                disabledBorder: disabledBorder,
                enabledBorder: enabledBorder)));
        tester.PumpAndSettle(); // border changes are animated
        Assert.Equal(focusedBorder, GetBorder(tester));

        tester.PumpWidget(BuildInputDecoratorM2(
            isFocused: true,
            decoration: new InputDecoration(
                errorText: "error",
                errorBorder: errorBorder,
                focusedBorder: focusedBorder,
                focusedErrorBorder: focusedErrorBorder,
                disabledBorder: disabledBorder,
                enabledBorder: enabledBorder)));
        tester.PumpAndSettle(); // border changes are animated
        Assert.Equal(focusedErrorBorder, GetBorder(tester));

        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            errorText: "error",
            errorBorder: errorBorder,
            focusedBorder: focusedBorder,
            focusedErrorBorder: focusedErrorBorder,
            disabledBorder: disabledBorder,
            enabledBorder: enabledBorder)));
        tester.PumpAndSettle(); // border changes are animated
        Assert.Equal(errorBorder, GetBorder(tester));

        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            errorText: "error",
            enabled: false,
            errorBorder: errorBorder,
            focusedBorder: focusedBorder,
            focusedErrorBorder: focusedErrorBorder,
            disabledBorder: disabledBorder,
            enabledBorder: enabledBorder)));
        tester.PumpAndSettle(); // border changes are animated
        Assert.Equal(errorBorder, GetBorder(tester));

        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            enabled: false,
            errorBorder: errorBorder,
            focusedBorder: focusedBorder,
            focusedErrorBorder: focusedErrorBorder,
            disabledBorder: disabledBorder,
            enabledBorder: enabledBorder)));
        tester.PumpAndSettle(); // border changes are animated
        Assert.Equal(disabledBorder, GetBorder(tester));

        tester.PumpWidget(BuildInputDecoratorM2(
            isFocused: true,
            decoration: new InputDecoration(
                enabled: false,
                errorBorder: errorBorder,
                focusedBorder: focusedBorder,
                focusedErrorBorder: focusedErrorBorder,
                disabledBorder: disabledBorder,
                enabledBorder: enabledBorder)));
        tester.PumpAndSettle(); // border changes are animated
        Assert.Equal(disabledBorder, GetBorder(tester));
    }

    [Fact(DisplayName = "Material2 OutlineInputBorder borders scale down to fit when large values are passed in")]
    public void M2_OutlineInputBorderBordersScaleDownToFitWhenLargeValuesArePassedIn()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/34327
        double largerBorderRadius = 200.0;
        double smallerBorderRadius = 100.0;

        // Overall height for this InputDecorator is 56dps:
        //   12 - top padding
        //   12 - floating label (font size 16dps * 0.75 = 12)
        //    4 - floating label / input text gap
        //   16 - input text (font size 16dps)
        //   12 - bottom padding
        double inputDecoratorHeight = 56.0;
        double inputDecoratorWidth = 800.0;

        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            filled: true,
            fillColor: new Color(0xFF00FF00),
            labelText: "label text",
            border: new OutlineInputBorder(borderRadius: BorderRadius.Only(
                topLeft: Radius.Circular(smallerBorderRadius),
                bottomLeft: Radius.Circular(smallerBorderRadius),
                topRight: Radius.Circular(largerBorderRadius),
                bottomRight: Radius.Circular(largerBorderRadius))))));

        PaintAssert.Paints(
            FindBorderPainter(),
            PaintPattern.Paints
                .Save()
                .RRect(
                    style: PaintingStyle.Fill,
                    color: new Color(0xFF00FF00),
                    rrect: BorderRadius.Only(
                        topLeft: Radius.Circular(smallerBorderRadius),
                        bottomLeft: Radius.Circular(smallerBorderRadius),
                        topRight: Radius.Circular(largerBorderRadius),
                        bottomRight: Radius.Circular(largerBorderRadius)).ToRRect(Rect.FromLTWH(
                        0,
                        0,
                        inputDecoratorWidth,
                        inputDecoratorHeight)))
                .Restore());
    }

    [Fact(DisplayName = "Material2 rounded OutlineInputBorder with zero padding just wraps the label")]
    public void M2_RoundedOutlineInputBorderWithZeroPaddingJustWrapsTheLabel()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/82321
        double borderRadius = 30.0;
        string labelText = "label text";

        // Overall height for this InputDecorator is 56dps:
        //   12 - top padding
        //   12 - floating label (font size 16dps * 0.75 = 12)
        //    4 - floating label / input text gap
        //   16 - input text (font size 16dps)
        //   12 - bottom padding
        double inputDecoratorHeight = 56.0;
        double inputDecoratorWidth = 800.0;

        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            filled: true,
            fillColor: new Color(0xFF00FF00),
            labelText: labelText,
            border: new OutlineInputBorder(
                borderRadius: BorderRadius.All(Radius.Circular(borderRadius)),
                gapPadding: 0.0))));

        Finds.OneWidget(Find.Text(labelText));
        PaintAssert.Paints(
            FindBorderPainter(),
            PaintPattern.Paints
                .Save()
                .RRect(
                    style: PaintingStyle.Fill,
                    color: new Color(0xFF00FF00),
                    rrect: BorderRadius.All(Radius.Circular(borderRadius)).ToRRect(Rect.FromLTWH(
                        0,
                        0,
                        inputDecoratorWidth,
                        inputDecoratorHeight)))
                .Restore());
    }

    [Fact(DisplayName = "Material2 OutlineInputBorder with BorderRadius.zero should draw a rectangular border")]
    public void M2_OutlineInputBorderWithBorderRadiusZeroShouldDrawARectangularBorder()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/78855
        string labelText = "Flutter";

        // Overall height for this InputDecorator is 56dps:
        //   12 - top padding
        //   12 - floating label (font size 16dps * 0.75 = 12)
        //    4 - floating label / input text gap
        //   16 - input text (font size 16dps)
        //   12 - bottom padding
        double inputDecoratorHeight = 56.0;
        double inputDecoratorWidth = 800.0;
        double borderWidth = 4.0;

        tester.PumpWidget(BuildInputDecoratorM2(
            isFocused: true,
            decoration: new InputDecoration(
                filled: false,
                labelText: labelText,
                focusedBorder: new OutlineInputBorder(
                    borderRadius: BorderRadius.Zero,
                    borderSide: new BorderSide(width: borderWidth, color: MaterialColors.Red)))));

        Finds.OneWidget(Find.Text(labelText));
        PaintAssert.Paints(
            FindBorderPainter(),
            PaintPattern.Paints
                .Save()
                .Path(
                    includes: [
                        new Offset(borderWidth / 2, borderWidth / 2),
                        new Offset(inputDecoratorWidth - 1 - borderWidth / 2, borderWidth / 2),
                        new Offset(borderWidth / 2, inputDecoratorHeight - 1 - borderWidth / 2),
                        new Offset(
                            inputDecoratorWidth - 1 - borderWidth / 2,
                            inputDecoratorHeight - 1 - borderWidth / 2)
                    ],
                    excludes: [
                        Offset.Zero,
                        new Offset(inputDecoratorWidth - 1, 0),
                        new Offset(0, inputDecoratorHeight - 1),
                        new Offset(inputDecoratorWidth - 1, inputDecoratorHeight - 1)
                    ])
                .Restore());
    }

    [Fact(DisplayName = "uses alphabetic baseline for CJK layout")]
    public void UsesAlphabeticBaselineForCJKLayout()
    {
        using FrameworkDartTester tester = CreateTester();
        PlatformDispatcher.Instance.SetLocalesTestValue([new Locale("zh", "CN")]);
        AddTearDown(() => PlatformDispatcher.Instance.SetLocalesTestValue(null));
        var typography = Typography.Material2018();

        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());
        var controller = new TextEditingController();
        AddTearDown(() => controller.Dispose());

        // The dense theme uses ideographic baselines
        Widget BuildFrame(bool alignLabelWithHint)
        {
            return new MaterialApp(
                theme: new ThemeData(useMaterial3: false, textTheme: typography.Dense),
                home: new Material.Material(child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new TextField(
                        controller: controller,
                        focusNode: focusNode,
                        decoration: new InputDecoration(
                            labelText: "label",
                            alignLabelWithHint: alignLabelWithHint,
                            hintText: "hint",
                            hintStyle: new TextStyle(FontFamily: "Cough"))))));
        }

        tester.PumpWidget(BuildFrame(true));
        tester.PumpAndSettle();

        // These numbers should be the values from using alphabetic baselines:
        // Ideographic (incorrect) value is 31.299999713897705
        Assert.Equal(28.75, tester.GetTopLeft(Find.Text("hint")).Dy);

        // Ideographic (incorrect) value is 50.299999713897705
        // The headless paragraph engine has no "Cough" font, like the browser tests Dart gives this value.
        Assert.Equal(45.75, tester.GetBottomLeft(Find.Text("hint")).Dy);
    }

    [Fact(DisplayName = "Material2 InputDecorator floating label Y coordinate")]
    public void M2_InputDecoratorFloatingLabelYCoordinate()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/54028
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            decoration: new InputDecoration(
                labelText: "label",
                enabledBorder: new OutlineInputBorder(borderSide: new BorderSide(width: 4)),
                floatingLabelBehavior: FloatingLabelBehavior.Always)));

        tester.PumpAndSettle();

        // floatingLabelHeight = 12 (font size 16dps * 0.75 = 12)
        // labelY = -floatingLabelHeight/2 + borderWidth/2
        Assert.Equal(-4.0, tester.GetTopLeft(Find.Text("label")).Dy);
    }

    [Fact(DisplayName = "InputDecorator floating label obeys floatingLabelBehavior")]
    public void InputDecoratorFloatingLabelObeysFloatingLabelBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(decoration: new InputDecoration(
            labelText: "label",
            floatingLabelBehavior: FloatingLabelBehavior.Never)));

        // Passing floating behavior never results in a dy offset of 20
        // because the label is not initially floating.
        Assert.Equal(36.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(20.0, tester.GetTopLeft(Find.Text("label")).Dy);
    }

    [Fact(DisplayName = "InputDecorator hint is displayed when floatingLabelBehavior is always")]
    public void InputDecoratorHintIsDisplayedWhenFloatingLabelBehaviorIsAlways()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            decoration: new InputDecoration(
                floatingLabelBehavior: FloatingLabelBehavior.Always,
                hintText: "hint",
                labelText: "label")));
        tester.PumpAndSettle();

        Assert.Equal(1.0, GetOpacity(tester, "hint"));
    }

    [Fact(DisplayName = "Material2 InputDecorator floating label width scales when focused")]
    public void M2_InputDecoratorFloatingLabelWidthScalesWhenFocused()
    {
        using FrameworkDartTester tester = CreateTester();
        string longStringA = new string('A', 200);
        string longStringB = new string('B', 200);

        tester.PumpWidget(new Center(child: SizedBox.Square(
            dimension: 100,
            child: BuildInputDecoratorM2(isEmpty: true, decoration: new InputDecoration(labelText: longStringA)))));

        tester.PumpAndSettle();

        PaintAssert.Paints(
            Find.Text(longStringA),
            PaintPattern.Paints
                .ClipRect(rect: Rect.FromLTWH(0, 0, 100.0, 16.0)));

        tester.PumpWidget(new Center(child: SizedBox.Square(
            dimension: 100,
            child: BuildInputDecoratorM2(
                isFocused: true,
                isEmpty: true,
                decoration: new InputDecoration(labelText: longStringB)))));

        tester.PumpAndSettle();

        PaintAssert.Paints(
            Find.Text(longStringB),
            PaintPattern.Paints
                .Something(call =>
                {
                    if (call.Method != "clipRect")
                    {
                        return false;
                    }
                    var clipRect = call.Rect!.Value;
                    // _kFinalLabelScale = 0.75
                    Near(Rect.FromLTWH(0, 0, 100 / 0.75, 16.0), clipRect, 1e-5);
                    return true;
                }));
    }

    [Fact(DisplayName = "textAlignVertical can be updated")]
    public void TextAlignVerticalCanBeUpdated()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/56933
        string hintText = "hint";
        TextAlignVertical? alignment = TextAlignVertical.Top;
        StateSetter setState = null!;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new StatefulBuilder(builder: (_, setter) =>
            {
                setState = setter;
                return new InputDecorator(
                    textAlignVertical: alignment,
                    decoration: new InputDecoration(hintText: hintText));
            })));

        double topPosition = tester.GetTopLeft(Find.Text(hintText)).Dy;

        setState(() =>
        {
            alignment = TextAlignVertical.Bottom;
        });
        tester.Pump();

        Assert.True(tester.GetTopLeft(Find.Text(hintText)).Dy > topPosition);

        // Setting textAlignVertical back to null works and reverts to the default.
        setState(() =>
        {
            alignment = null;
        });
        tester.Pump();

        Assert.Equal(topPosition, tester.GetTopLeft(Find.Text(hintText)).Dy);
    }

    [Fact(DisplayName =
        "Material2 InputDecorationThemeData.floatingLabelStyle overrides label widget styles when the widget "
        + "is a text widget (focused)")]
    public void M2_ThemeFloatingLabelStyleOverridesTheStylesOfALabelTextWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        var style16 = new TextStyle(FontSize: 16.0);
        TextStyle floatingLabelStyle = style16.Merge(new TextStyle(Color: MaterialColors.Indigo));

        // This test also verifies that the default InputDecorator provides a
        // "small concession to backwards compatibility" by not padding on
        // the left and right. If filled is true or an outline border is
        // provided then the horizontal padding is included.
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            isFocused: true,
            inputDecorationTheme: new InputDecorationThemeData(floatingLabelStyle: floatingLabelStyle),
            decoration: new InputDecoration(label: Text.Rich(new TextSpan(text: "label")))));

        // Overall height for this InputDecorator is 56dps:
        //   12 - top padding
        //   12 - floating label (font size 16dps * 0.75 = 12)
        //    4 - floating label / input text gap
        //   16 - input text (font size 16dps)
        //   12 - bottom padding
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(12.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(24.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(56.0, GetBorderBottom(tester));
        Assert.Equal(2.0, GetBorderWeight(tester));

        // Verify that the styles were passed along
        Assert.Equal(floatingLabelStyle.Color, GetLabelStyle(tester).Color);
    }

    [Fact(DisplayName =
        "Material2 InputDecorationThemeData.labelStyle overrides label widget styles when the widget is a text widget")]
    public void M2_ThemeLabelStyleOverridesTheStylesOfALabelTextWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        var styleDefaultSize = new TextStyle(FontSize: 16.0);
        TextStyle labelStyle = styleDefaultSize.Merge(new TextStyle(Color: MaterialColors.Purple));

        // This test also verifies that the default InputDecorator provides a
        // "small concession to backwards compatibility" by not padding on
        // the left and right. If filled is true or an outline border is
        // provided then the horizontal padding is included.
        tester.PumpWidget(BuildInputDecoratorM2(
            isEmpty: true,
            inputDecorationTheme: new InputDecorationThemeData(labelStyle: labelStyle),
            decoration: new InputDecoration(label: Text.Rich(new TextSpan(text: "label")))));

        // Overall height for this InputDecorator is 56dps:
        //   12 - top padding
        //   12 - floating label (font size 16dps * 0.75 = 12)
        //    4 - floating label / input text gap
        //   16 - input text (font size 16dps)
        //   12 - bottom padding
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<InputDecorator>()));
        Assert.Equal(20.0, tester.GetTopLeft(Find.Text("label")).Dy);
        Assert.Equal(36.0, tester.GetBottomLeft(Find.Text("label")).Dy);
        Assert.Equal(56.0, GetBorderBottom(tester));
        Assert.Equal(1.0, GetBorderWeight(tester));

        // Verify that the styles were passed along
        Assert.Equal(labelStyle.Color, GetLabelStyle(tester).Color);
    }

    [Fact(DisplayName = "Material2 hint style overflow works")]
    public void M2_HintStyleOverflowWorks()
    {
        using FrameworkDartTester tester = CreateTester();
        string hintText = string.Concat(Enumerable.Repeat("hint text", 20));
        var hintStyle = new TextStyle(FontSize: 14.0, Overflow: TextOverflow.Fade);
        var decoration = new InputDecoration(hintText: hintText, hintStyle: hintStyle);

        tester.PumpWidget(BuildInputDecoratorM2(decoration: decoration));
        tester.PumpAndSettle();

        Finder hintTextFinder = Find.Text(hintText);
        Text hintTextWidget = tester.Widget<Text>(hintTextFinder);
        Assert.Equal(decoration.HintStyle!.Overflow, hintTextWidget.Style!.Overflow);
    }

    [Fact(DisplayName = "prefixIcon in RTL with asymmetric padding")]
    public void PrefixIconInRTLWithAsymmetricPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/129591
        var decoration = new InputDecoration(
            contentPadding: EdgeInsetsDirectional.Only(end: 24),
            prefixIcon: new Focus(child: new Icon(Icons.Search)));

        tester.PumpWidget(BuildInputDecoratorM2(decoration: decoration, textDirection: TextDirection.Rtl));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByType<InputDecorator>());
        Finds.OneWidget(Find.ByType<Icon>());

        double decoratorRight = tester.GetTopRight(Find.ByType<InputDecorator>()).Dx;
        double prefixRight = tester.GetTopRight(Find.ByType<Icon>()).Dx;

        // The prefix is inside the decorator.
        Assert.True(decoratorRight <= prefixRight);
    }

    [Fact(DisplayName = "intrinsic width with prefixIcon/suffixIcon")]
    public void IntrinsicWidthWithPrefixIconSuffixIcon()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/137937
        foreach (TextDirection direction in Enum.GetValues<TextDirection>())
        {
            Size MeasureText(InputDecoration decoration)
            {
                tester.PumpWidget(BuildInputDecoratorM2(
                    decoration: decoration,
                    useIntrinsicWidth: true,
                    textDirection: direction));
                tester.PumpAndSettle();

                Finds.OneWidget(Find.Text("text"));

                return tester.RenderObject<RenderBox>(Find.Text("text")).Size;
            }

            EdgeInsetsGeometry padding = EdgeInsetsDirectional.Only(end: 24, start: 12);

            Size textSizeWithoutIcons = MeasureText(new InputDecoration(contentPadding: padding));

            Size textSizeWithPrefixIcon = MeasureText(new InputDecoration(
                contentPadding: padding,
                prefixIcon: new Focus(child: new Icon(Icons.Search))));

            Size textSizeWithSuffixIcon = MeasureText(new InputDecoration(
                contentPadding: padding,
                suffixIcon: new Focus(child: new Icon(Icons.Search))));

            Assert.Equal(textSizeWithoutIcons.Width, textSizeWithPrefixIcon.Width);
            Assert.Equal(textSizeWithoutIcons.Width, textSizeWithSuffixIcon.Width);
        }
    }

    [Fact(DisplayName = "Material2 InputDecorator with counter does not crash when given a 0 size")]
    public void M2_InputDecoratorWithCounterDoesNotCrashWhenGivenA0Size()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/129611
        var decoration = new InputDecoration(
            contentPadding: EdgeInsetsDirectional.All(99),
            prefixIcon: new Focus(child: new Icon(Icons.Search)),
            counter: new Text("COUNTER"));

        tester.PumpWidget(new Center(child: SizedBox.Square(
            dimension: 0.0,
            child: BuildInputDecoratorM2(decoration: decoration))));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByType<InputDecorator>());
        Assert.Equal(Size.Zero, tester.RenderObject<RenderBox>(Find.Text("COUNTER")).Size);
    }

    [Fact(DisplayName = "UnderlineInputBorder with BorderStyle.none should not show anything")]
    public void UnderlineInputBorderWithBorderStyleNoneShouldNotShowAnything()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/143746
        var decoration = new InputDecoration(enabledBorder: new UnderlineInputBorder(
            borderSide: new BorderSide(style: BorderStyle.None),
            borderRadius: BorderRadius.All(Radius.Circular(4))));

        tester.PumpWidget(BuildInputDecorator(decoration: decoration));
        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<InputDecorator>());
        PaintAssert.DoesNotPaint(box, PaintPattern.Paints.DRRect());
    }

    [Fact(DisplayName = "InputDecorator _buildError with errorText correctly updates on BuildContext updates")]
    public void InputDecoratorBuildErrorWithErrorTextCorrectlyUpdatesOnBuildContextUpdates()
    {
        using FrameworkDartTester tester = CreateTester();
        var errorTextNotifier = new ValueNotifier<string?>("initial error");
        string helperTextValue = "helper text";

        AddTearDown(() => errorTextNotifier.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new ValueListenableBuilder<string?>(
            key: new ValueKey<string>("value_listenable_builder_parent"),
            valueListenable: errorTextNotifier,
            builder: (_, value, _) =>
            {
                return BuildInputDecorator(decoration: new InputDecoration(
                    errorText: value,
                    helperText: helperTextValue));
            }))));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("initial error"));
        Finds.Nothing(Find.Text(helperTextValue));

        errorTextNotifier.Value = null;

        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("initial error"));
        Finds.OneWidget(Find.Text(helperTextValue));
    }

    [Fact(DisplayName = "helper text and character counter do not overlap")]
    public void HelperTextAndCharacterCounterDoNotOverlap()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/175591.
        // This test verifies that when both helperText and maxLength are specified,
        // the helper text and character counter do not overlap.
        string longHelperText = "This is a very long helper text that should not overlap with the character "
            + "counter when both are present in the input field";

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new SizedBox(
            width: 300,
            child: new TextFormField(
                maxLength: 200,
                decoration: new InputDecoration(helperText: longHelperText, border: new OutlineInputBorder())))))));

        tester.PumpAndSettle();

        // Find the helper text and counter widgets.
        Finder helperTextFinder = Find.Text(longHelperText);
        Finder counterFinder = Find.Text("0/200");

        Finds.OneWidget(helperTextFinder);
        Finds.OneWidget(counterFinder);

        // Get the positions of both widgets.
        Offset helperTextPosition = tester.GetTopLeft(helperTextFinder);
        Offset counterPosition = tester.GetTopLeft(counterFinder);
        Size helperTextSize = tester.GetSize(helperTextFinder);

        // Calculate the right edge of helper text and left edge of counter.
        double helperTextRight = helperTextPosition.Dx + helperTextSize.Width;
        double counterLeft = counterPosition.Dx;

        // Verify that helper text and counter do not overlap.
        // The gap should be positive (no overlap) and at least 8.0 pixels.
        double actualGap = counterLeft - helperTextRight;
        Assert.True(actualGap > 0.0); // No overlap.
        Assert.Equal(16.0, actualGap); // As per Material 3 specification.
    }

    // Regression test for https://github.com/flutter/flutter/issues/175993.
    [Fact(DisplayName = "helper/error text default padding is correct")]
    public void HelperErrorTextDefaultPaddingIsCorrect()
    {
        using FrameworkDartTester tester = CreateTester();
        double defaultPadding = 16.0; // From M3 spec.
        string longText = "This is a very long text that should wrap and fill the available width";
        double inputWidth = 300;

        void BuildDecorator(TextDirection direction, string? helperText = null, string? errorText = null)
        {
            tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Directionality(
                textDirection: direction,
                child: new SizedBox(
                    width: inputWidth,
                    child: new InputDecorator(decoration: new InputDecoration(
                        filled: true,
                        helperText: helperText,
                        errorText: errorText)))))));
            tester.PumpAndSettle();
        }

        Finder helperFinder = Find.Text(longText);
        Finder errorFinder = Find.Text(longText);

        // Helper in LTR.
        BuildDecorator(direction: TextDirection.Ltr, helperText: longText);

        Assert.Equal(defaultPadding, tester.GetTopLeft(helperFinder).Dx);
        Assert.Equal(inputWidth - defaultPadding, tester.GetTopRight(helperFinder).Dx);

        // Helper in RTL.
        BuildDecorator(direction: TextDirection.Rtl, helperText: longText);

        Assert.Equal(defaultPadding, tester.GetTopLeft(helperFinder).Dx);
        Assert.Equal(inputWidth - defaultPadding, tester.GetTopRight(helperFinder).Dx);

        // Error in LTR.
        BuildDecorator(direction: TextDirection.Ltr, errorText: longText);

        Assert.Equal(defaultPadding, tester.GetTopLeft(errorFinder).Dx);
        Assert.Equal(inputWidth - defaultPadding, tester.GetTopRight(errorFinder).Dx);

        // Error in RTL.
        BuildDecorator(direction: TextDirection.Rtl, errorText: longText);

        Assert.Equal(defaultPadding, tester.GetTopLeft(errorFinder).Dx);
        Assert.Equal(inputWidth - defaultPadding, tester.GetTopRight(errorFinder).Dx);
    }

    [Fact(DisplayName = "InputDecorator does not crash at zero area")]
    public void InputDecoratorDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new Center(
                        child: SizedBox.Shrink(child: new InputDecorator(decoration: new InputDecoration()))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<InputDecorator>()));

        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new Center(
                        child: SizedBox.Shrink(
                            child: new InputDecorator(
                                decoration: new InputDecoration(border: new OutlineInputBorder())))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<InputDecorator>()));
    }

    private static readonly TimeSpan KTransitionDuration = Ms(167);

    private static readonly string HintText = "hint";

    private static readonly string InputText = "text";

    private static readonly string LabelText = "label";

    private static readonly string ErrorText = "error";

    private static readonly string HelperText = "helper";

    private static readonly string CounterText = "counter";

    private static readonly Key CustomLabelKey = new ValueKey<string>("label");

    private static readonly Widget CustomLabel = Text.Rich(
        new TextSpan(children: [
            new TextSpan(text: "label"),
            new WidgetSpan(child: new Text("*", style: new TextStyle(Color: MaterialColors.Red)))
        ]),
        key: CustomLabelKey);

    private static readonly string TwoLines = "line1\nline2";

    private static readonly string ThreeLines = "line1\nline2\nline3";

    private static Widget BuildInputDecorator(
        InputDecoration? decoration = null,
        ThemeData? theme = null,
        InputDecorationThemeData? inputDecorationTheme = null,
        InputDecorationThemeData? localInputDecorationTheme = null,
        IconButtonThemeData? iconButtonTheme = null,
        TextDirection textDirection = TextDirection.Ltr,
        bool expands = false,
        bool isEmpty = false,
        bool isFocused = false,
        bool isHovering = false,
        bool useIntrinsicWidth = false,
        TextStyle? baseStyle = null,
        TextAlignVertical? textAlignVertical = null,
        VisualDensity? visualDensity = null,
        Widget? child = null)
    {
        InputDecoration decorationValue = decoration ?? new InputDecoration();
        Widget childValue = child ?? new Text(
            InputText,
            style: new TextStyle(FontSize: 16.0, FontWeight: FontWeight.W400, LetterSpacing: 0.5, Height: 1.50));
        Widget widget = new InputDecorator(
            expands: expands,
            decoration: decorationValue,
            isEmpty: isEmpty,
            isFocused: isFocused,
            isHovering: isHovering,
            baseStyle: baseStyle,
            textAlignVertical: textAlignVertical,
            child: childValue);

        if (useIntrinsicWidth)
        {
            widget = new IntrinsicWidth(child: widget);
        }

        if (localInputDecorationTheme is not null)
        {
            widget = new InputDecorationTheme(data: localInputDecorationTheme, child: widget);
        }

        return new MaterialApp(home: new Material.Material(child: new Builder(builder: context =>
        {
            return new Theme(
                data: ((theme ?? Theme.Of(context)) with
                {
                    InputDecorationTheme = inputDecorationTheme ?? (theme ?? Theme.Of(context)).InputDecorationTheme,
                    IconButtonTheme = iconButtonTheme ?? (theme ?? Theme.Of(context)).IconButtonTheme,
                    VisualDensity = visualDensity ?? (theme ?? Theme.Of(context)).VisualDensity
                }),
                child: new Align(
                    alignment: Alignment.TopLeft,
                    child: new Directionality(textDirection: textDirection, child: widget)));
        })));
    }

    private static Widget BuildInputDecoratorWithFloatingLabel(
        TextDirection textDirection,
        bool hasIcon,
        FloatingLabelAlignment? alignment = null,
        bool borderIsOutline = false,
        InputDecorationThemeData? localInputDecorationTheme = null)
    {
        return BuildInputDecorator(
            textDirection: textDirection,
            localInputDecorationTheme: localInputDecorationTheme,
            decoration: new InputDecoration(
                contentPadding: EdgeInsetsDirectional.Only(start: 40.0, top: 12.0, bottom: 12.0),
                floatingLabelAlignment: alignment,
                icon: hasIcon ? new Icon(Icons.InsertLink) : null,
                labelText: LabelText,
                hintText: HintText,
                filled: true,
                border: borderIsOutline ? new OutlineInputBorder() : null));
    }

    private static Finder FindBorderPainter()
    {
        return Find.Descendant(
            of: Find.ByWidgetPredicate(w => w is BorderContainer),
            matching: Find.ByWidgetPredicate(w => w is CustomPaint));
    }

    private static double GetBorderBottom(FrameworkDartTester tester)
    {
        RenderBox box = InputDecorator.ContainerOf(tester.Element(FindBorderPainter()))!;
        return box.Size.Height;
    }

    private static Finder FindLabel()
    {
        return Find.Descendant(of: Find.ByType<MatrixTransition>(), matching: Find.ByWidgetPredicate(w => w is Text));
    }

    private static Rect GetLabelRect(FrameworkDartTester tester)
    {
        return tester.GetRect(FindLabel());
    }

    private static Offset GetLabelCenter(FrameworkDartTester tester)
    {
        return GetLabelRect(tester).Center;
    }

    private static TextStyle GetLabelStyle(FrameworkDartTester tester)
    {
        return tester.FirstWidget<AnimatedDefaultTextStyle>(Find.Ancestor(
            of: FindLabel(),
            matching: Find.ByType<AnimatedDefaultTextStyle>())).Style;
    }

    private static Finder FindCustomLabel()
    {
        return Find.ByKey(CustomLabelKey);
    }

    private static Rect GetCustomLabelRect(FrameworkDartTester tester)
    {
        return tester.GetRect(FindCustomLabel());
    }

    private static Offset GetCustomLabelCenter(FrameworkDartTester tester)
    {
        return GetCustomLabelRect(tester).Center;
    }

    private static Finder FindInputText()
    {
        return Find.Text(InputText);
    }

    private static Rect GetInputRect(FrameworkDartTester tester)
    {
        return tester.GetRect(FindInputText());
    }

    private static Offset GetInputCenter(FrameworkDartTester tester)
    {
        return GetInputRect(tester).Center;
    }

    private static Finder FindHint()
    {
        return Find.Text(HintText);
    }

    private static Rect GetHintRect(FrameworkDartTester tester)
    {
        return tester.GetRect(FindHint());
    }

    private static Offset GetHintCenter(FrameworkDartTester tester)
    {
        return GetHintRect(tester).Center;
    }

    private static double GetHintOpacity(FrameworkDartTester tester)
    {
        return GetOpacity(tester, HintText);
    }

    private static Finder FindHelper()
    {
        return Find.Text(HelperText);
    }

    private static TextStyle GetHintStyle(FrameworkDartTester tester)
    {
        return tester.Widget<RichText>(Find.Descendant(
            of: FindHint(),
            matching: Find.ByType<RichText>())).Text.Style!;
    }

    private static Rect GetHelperRect(FrameworkDartTester tester)
    {
        return tester.GetRect(FindHelper());
    }

    private static TextStyle GetHelperStyle(FrameworkDartTester tester)
    {
        return tester.Widget<RichText>(Find.Descendant(
            of: FindHelper(),
            matching: Find.ByType<RichText>())).Text.Style!;
    }

    private static Finder FindError()
    {
        return Find.Text(ErrorText);
    }

    private static Rect GetErrorRect(FrameworkDartTester tester)
    {
        return tester.GetRect(FindError());
    }

    private static TextStyle GetErrorStyle(FrameworkDartTester tester)
    {
        return tester.Widget<RichText>(Find.Descendant(
            of: FindError(),
            matching: Find.ByType<RichText>())).Text.Style!;
    }

    private static Finder FindCounter()
    {
        return Find.Text(CounterText);
    }

    private static Rect GetCounterRect(FrameworkDartTester tester)
    {
        return tester.GetRect(FindCounter());
    }

    private static TextStyle GetCounterStyle(FrameworkDartTester tester)
    {
        return tester.Widget<RichText>(Find.Descendant(
            of: FindCounter(),
            matching: Find.ByType<RichText>())).Text.Style!;
    }

    private static Finder FindDecorator()
    {
        return Find.ByType<InputDecorator>();
    }

    private static Rect GetDecoratorRect(FrameworkDartTester tester)
    {
        return tester.GetRect(FindDecorator());
    }

    private static Offset GetDecoratorCenter(FrameworkDartTester tester)
    {
        return GetDecoratorRect(tester).Center;
    }

    private static Rect GetContainerRect(FrameworkDartTester tester)
    {
        RenderBox box = InputDecorator.ContainerOf(tester.Element(FindBorderPainter()))!;
        return box.PaintBounds;
    }

    private static Animation<double> GetHoverAnimation(FrameworkDartTester tester)
    {
        CustomPaint customPaint = tester.Widget<CustomPaint>(FindBorderPainter());
        var inputBorderPainter = (InputBorderPainter)customPaint.ForegroundPainter!;
        var animation = ((Animation<double>)inputBorderPainter.HoverAnimation);
        return animation;
    }

    private static InputBorder? GetBorder(FrameworkDartTester tester)
    {
        if (!tester.Any(FindBorderPainter()))
        {
            return null;
        }
        CustomPaint customPaint = tester.Widget<CustomPaint>(FindBorderPainter());
        var inputBorderPainter = (InputBorderPainter)customPaint.ForegroundPainter!;
        InputBorderTween inputBorderTween = inputBorderPainter.Border;
        var animation = ((Animation<double>)inputBorderPainter.BorderAnimation);
        var border = ((InputBorder)inputBorderTween.Evaluate(animation));
        return border;
    }

    private static BorderSide? GetBorderSide(FrameworkDartTester tester)
    {
        return GetBorder(tester)!.BorderSide;
    }

    private static BorderRadius? GetBorderRadius(FrameworkDartTester tester)
    {
        switch (GetBorder(tester)!)
        {
            case UnderlineInputBorder { BorderRadius: var borderRadius }:
                return borderRadius;
            case OutlineInputBorder { BorderRadius: var borderRadius }:
                return borderRadius;
        }
        return null;
    }

    private static double GetBorderWeight(FrameworkDartTester tester) => GetBorderSide(tester)!.Value.Width;

    private static Color GetBorderColor(FrameworkDartTester tester) => GetBorderSide(tester)!.Value.Color;

    private static Color GetContainerColor(FrameworkDartTester tester)
    {
        CustomPaint customPaint = tester.Widget<CustomPaint>(FindBorderPainter());
        var inputBorderPainter = (InputBorderPainter)customPaint.ForegroundPainter!;
        return ((Color)inputBorderPainter.BlendedColor);
    }

    private static double GetOpacity(FrameworkDartTester tester, string textValue)
    {
        FadeTransition opacityWidget = tester.Widget<FadeTransition>(Find.Ancestor(
            of: Find.Text(textValue),
            matching: Find.ByType<FadeTransition>()).First);
        return opacityWidget.Opacity.Value;
    }

    private static TextStyle? GetIconStyle(FrameworkDartTester tester, IconData icon)
    {
        RichText iconRichText = tester.Widget<RichText>(Find.Descendant(
            of: Find.ByIcon(icon),
            matching: Find.ByType<RichText>()));
        return iconRichText.Text.Style;
    }

    private static RenderObject GetOverlayColor(FrameworkDartTester tester)
    {
        return tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);
    }
}
