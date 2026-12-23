using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/divider_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class DividerThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    private static DividerThemeData GetDividerTheme() => new DividerThemeData(
        Color: MaterialColors.Orange,
        Space: 12.0,
        Thickness: 2.0,
        Indent: 7.0,
        EndIndent: 5.0,
        Radius: BorderRadiusGeometry.Only(
            topLeft: Radius.Circular(1),
            topRight: Radius.Circular(2),
            bottomLeft: Radius.Circular(3),
            bottomRight: Radius.Circular(4)));

    [Fact(DisplayName = "DividerThemeData copyWith, ==, hashCode basics")]
    public void DividerThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new DividerThemeData().CopyWith(), new DividerThemeData());
        Assert.Equal(new DividerThemeData().CopyWith().GetHashCode(), new DividerThemeData().GetHashCode());
    }

    [Fact(DisplayName = "DividerThemeData null fields by default")]
    public void DividerThemeDataNullFieldsByDefault()
    {
        var dividerTheme = new DividerThemeData();
        Assert.Null(dividerTheme.Color);
        Assert.Null(dividerTheme.Space);
        Assert.Null(dividerTheme.Thickness);
        Assert.Null(dividerTheme.Indent);
        Assert.Null(dividerTheme.EndIndent);
        Assert.Null(dividerTheme.Radius);
    }

    [DebugOnlyFact(DisplayName = "Default DividerThemeData debugFillProperties")]
    public void DefaultDividerThemeDataDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new DividerThemeData().DebugFillProperties(builder);

        List<string> description = DescriptionOf(builder);

        Assert.Empty(description);
    }

    [DebugOnlyFact(DisplayName = "DividerThemeData implements debugFillProperties")]
    public void DividerThemeDataImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new DividerThemeData(
            Color: new Color(0xFFFFFFFF),
            Space: 5.0,
            Thickness: 4.0,
            Indent: 3.0,
            EndIndent: 2.0,
            Radius: BorderRadius.All(Radius.Circular(20))).DebugFillProperties(
            builder);

        List<string> description = DescriptionOf(builder);

        Assert.Equal(
            new string[]
            {
                $"color: {new Color(0xffffffff)}",
                "space: 5.0",
                "thickness: 4.0",
                "indent: 3.0",
                "endIndent: 2.0",
                "radius: BorderRadius.circular(20.0)",
            },
            description);
    }

    [Fact(DisplayName = "Material3 - Horizontal Divider Passing no DividerThemeData returns defaults")]
    public void Material3HorizontalDividerPassingNoDividerThemeDataReturnsDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        tester.PumpWidget(new MaterialApp(theme: theme, home: new Scaffold(body: new Divider())));

        RenderBox box = tester.FirstRenderObject<RenderBox>(Find.ByType<Divider>());
        Assert.Equal(16.0, box.Size.Height);

        Container container = tester.Widget<Container>(Find.ByType<Container>());
        var decoration = (BoxDecoration)container.Decoration!;
        Assert.Equal(1.0, decoration.Border!.Bottom.Width);

        Assert.Equal(theme.ColorScheme.OutlineVariant, decoration.Border!.Bottom.Color);

        Rect dividerRect = tester.GetRect(Find.ByType<Divider>());
        Rect lineRect = tester.GetRect(Find.ByType<DecoratedBox>());
        Assert.Equal(dividerRect.Left, lineRect.Left);
        Assert.Equal(dividerRect.Right, lineRect.Right);
    }

    [Fact(DisplayName = "Material3 - Horizontal Divider Uses values from DividerThemeData")]
    public void Material3HorizontalDividerUsesValuesFromDividerThemeData()
    {
        using FrameworkDartTester tester = CreateTester();
        DividerThemeData dividerTheme = GetDividerTheme();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(dividerTheme: dividerTheme),
            home: new Scaffold(body: new Divider())));

        RenderBox box = tester.FirstRenderObject<RenderBox>(Find.ByType<Divider>());
        Assert.Equal(dividerTheme.Space, box.Size.Height);

        Container container = tester.Widget<Container>(Find.ByType<Container>());
        var decoration = (BoxDecoration)container.Decoration!;
        Assert.Equal(dividerTheme.Thickness, decoration.Border!.Bottom.Width);
        Assert.Equal(dividerTheme.Color, decoration.Border!.Bottom.Color);

        Rect dividerRect = tester.GetRect(Find.ByType<Divider>());
        Rect lineRect = tester.GetRect(Find.ByType<DecoratedBox>());
        Assert.Equal(dividerRect.Left + dividerTheme.Indent!.Value, lineRect.Left);
        Assert.Equal(dividerRect.Right - dividerTheme.EndIndent!.Value, lineRect.Right);

        BorderRadius borderRadius = decoration.BorderRadius!.Value.Resolve(TextDirection.Ltr);
        Assert.Equal(Radius.Circular(1), borderRadius.TopLeft);
        Assert.Equal(Radius.Circular(2), borderRadius.TopRight);
        Assert.Equal(Radius.Circular(3), borderRadius.BottomLeft);
        Assert.Equal(Radius.Circular(4), borderRadius.BottomRight);
    }

    [Fact(DisplayName = "Material3 - Horizontal Divider DividerTheme overrides defaults")]
    public void Material3HorizontalDividerDividerThemeOverridesDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        DividerThemeData dividerTheme = GetDividerTheme();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(body: new DividerTheme(data: dividerTheme, child: new Divider()))));

        Container container = tester.Widget<Container>(Find.ByType<Container>());
        var decoration = (BoxDecoration)container.Decoration!;
        Assert.Equal(dividerTheme.Thickness, decoration.Border!.Bottom.Width);
        Assert.Equal(dividerTheme.Color, decoration.Border!.Bottom.Color);
    }

    [Fact(DisplayName = "Material3 - Horizontal Divider Widget properties take priority over theme")]
    public void Material3HorizontalDividerWidgetPropertiesTakePriorityOverTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        Color color = MaterialColors.Purple;
        const double height = 10.0;
        const double thickness = 5.0;
        const double indent = 8.0;
        const double endIndent = 9.0;

        DividerThemeData dividerTheme = GetDividerTheme();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(dividerTheme: dividerTheme),
            home: new Scaffold(
                body: new Divider(
                    color: color,
                    height: height,
                    thickness: thickness,
                    indent: indent,
                    endIndent: endIndent,
                    radius: BorderRadiusGeometry.All(Radius.Circular(5))))));

        RenderBox box = tester.FirstRenderObject<RenderBox>(Find.ByType<Divider>());
        Assert.Equal(height, box.Size.Height);

        Container container = tester.Widget<Container>(Find.ByType<Container>());
        var decoration = (BoxDecoration)container.Decoration!;
        Assert.Equal(thickness, decoration.Border!.Bottom.Width);
        Assert.Equal(color, decoration.Border!.Bottom.Color);

        Rect dividerRect = tester.GetRect(Find.ByType<Divider>());
        Rect lineRect = tester.GetRect(Find.ByType<DecoratedBox>());
        Assert.Equal(dividerRect.Left + indent, lineRect.Left);
        Assert.Equal(dividerRect.Right - endIndent, lineRect.Right);

        BorderRadius borderRadius = decoration.BorderRadius!.Value.Resolve(TextDirection.Ltr);
        Assert.Equal(Radius.Circular(5), borderRadius.TopLeft);
        Assert.Equal(Radius.Circular(5), borderRadius.TopRight);
        Assert.Equal(Radius.Circular(5), borderRadius.BottomLeft);
        Assert.Equal(Radius.Circular(5), borderRadius.BottomRight);
    }

    [Fact(DisplayName = "Material3 - Vertical Divider Passing no DividerThemeData returns defaults")]
    public void Material3VerticalDividerPassingNoDividerThemeDataReturnsDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        tester.PumpWidget(new MaterialApp(theme: theme, home: new Scaffold(body: new VerticalDivider())));

        RenderBox box = tester.FirstRenderObject<RenderBox>(Find.ByType<VerticalDivider>());
        Assert.Equal(16.0, box.Size.Width);

        Container container = tester.Widget<Container>(Find.ByType<Container>());
        var decoration = (BoxDecoration)container.Decoration!;
        var border = (Border)decoration.Border!;
        Assert.Equal(1.0, border.Left.Width);

        Assert.Equal(theme.ColorScheme.OutlineVariant, border.Left.Color);

        Rect dividerRect = tester.GetRect(Find.ByType<VerticalDivider>());
        Rect lineRect = tester.GetRect(Find.ByType<DecoratedBox>());
        Assert.Equal(dividerRect.Top, lineRect.Top);
        Assert.Equal(dividerRect.Bottom, lineRect.Bottom);
    }

    [Fact(DisplayName = "Material3 - Vertical Divider Uses values from DividerThemeData")]
    public void Material3VerticalDividerUsesValuesFromDividerThemeData()
    {
        using FrameworkDartTester tester = CreateTester();
        DividerThemeData dividerTheme = GetDividerTheme();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(dividerTheme: dividerTheme),
            home: new Scaffold(body: new VerticalDivider())));

        RenderBox box = tester.FirstRenderObject<RenderBox>(Find.ByType<VerticalDivider>());
        Assert.Equal(dividerTheme.Space, box.Size.Width);

        Container container = tester.Widget<Container>(Find.ByType<Container>());
        var decoration = (BoxDecoration)container.Decoration!;
        var border = (Border)decoration.Border!;
        Assert.Equal(dividerTheme.Thickness, border.Left.Width);
        Assert.Equal(dividerTheme.Color, border.Left.Color);

        Rect dividerRect = tester.GetRect(Find.ByType<VerticalDivider>());
        Rect lineRect = tester.GetRect(Find.ByType<DecoratedBox>());
        Assert.Equal(dividerRect.Top + dividerTheme.Indent!.Value, lineRect.Top);
        Assert.Equal(dividerRect.Bottom - dividerTheme.EndIndent!.Value, lineRect.Bottom);

        BorderRadius borderRadius = decoration.BorderRadius!.Value.Resolve(TextDirection.Ltr);
        Assert.Equal(Radius.Circular(1), borderRadius.TopLeft);
        Assert.Equal(Radius.Circular(2), borderRadius.TopRight);
        Assert.Equal(Radius.Circular(3), borderRadius.BottomLeft);
        Assert.Equal(Radius.Circular(4), borderRadius.BottomRight);
    }

    [Fact(DisplayName = "Material3 - Vertical Divider DividerTheme overrides defaults")]
    public void Material3VerticalDividerDividerThemeOverridesDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        DividerThemeData dividerTheme = GetDividerTheme();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(body: new DividerTheme(data: dividerTheme, child: new VerticalDivider()))));

        Container container = tester.Widget<Container>(Find.ByType<Container>());
        var decoration = (BoxDecoration)container.Decoration!;
        var border = (Border)decoration.Border!;
        Assert.Equal(dividerTheme.Thickness, border.Left.Width);
        Assert.Equal(dividerTheme.Color, border.Left.Color);
    }

    [Fact(DisplayName = "Material3 - Vertical Divider Widget properties take priority over theme")]
    public void Material3VerticalDividerWidgetPropertiesTakePriorityOverTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        Color color = MaterialColors.Purple;
        const double width = 10.0;
        const double thickness = 5.0;
        const double indent = 8.0;
        const double endIndent = 9.0;

        DividerThemeData dividerTheme = GetDividerTheme();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(dividerTheme: dividerTheme),
            home: new Scaffold(
                body: new VerticalDivider(
                    color: color,
                    width: width,
                    thickness: thickness,
                    indent: indent,
                    endIndent: endIndent,
                    radius: BorderRadiusGeometry.All(Radius.Circular(5))))));

        RenderBox box = tester.FirstRenderObject<RenderBox>(Find.ByType<VerticalDivider>());
        Assert.Equal(width, box.Size.Width);

        Container container = tester.Widget<Container>(Find.ByType<Container>());
        var decoration = (BoxDecoration)container.Decoration!;
        var border = (Border)decoration.Border!;
        Assert.Equal(thickness, border.Left.Width);
        Assert.Equal(color, border.Left.Color);

        Rect dividerRect = tester.GetRect(Find.ByType<VerticalDivider>());
        Rect lineRect = tester.GetRect(Find.ByType<DecoratedBox>());
        Assert.Equal(dividerRect.Top + indent, lineRect.Top);
        Assert.Equal(dividerRect.Bottom - endIndent, lineRect.Bottom);

        BorderRadius borderRadius = decoration.BorderRadius!.Value.Resolve(TextDirection.Ltr);
        Assert.Equal(Radius.Circular(5), borderRadius.TopLeft);
        Assert.Equal(Radius.Circular(5), borderRadius.TopRight);
        Assert.Equal(Radius.Circular(5), borderRadius.BottomLeft);
        Assert.Equal(Radius.Circular(5), borderRadius.BottomRight);
    }

    [Fact(DisplayName = "Material 2 Material2 - Horizontal Divider Passing no DividerThemeData returns defaults")]
    public void Material2Material2HorizontalDividerPassingNoDividerThemeDataReturnsDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(body: new Divider())));

        RenderBox box = tester.FirstRenderObject<RenderBox>(Find.ByType<Divider>());
        Assert.Equal(16.0, box.Size.Height);

        Container container = tester.Widget<Container>(Find.ByType<Container>());
        var decoration = (BoxDecoration)container.Decoration!;
        Assert.Equal(0.0, decoration.Border!.Bottom.Width);

        var theme = new ThemeData(useMaterial3: false);
        Assert.Equal(theme.DividerColor, decoration.Border!.Bottom.Color);

        Rect dividerRect = tester.GetRect(Find.ByType<Divider>());
        Rect lineRect = tester.GetRect(Find.ByType<DecoratedBox>());
        Assert.Equal(dividerRect.Left, lineRect.Left);
        Assert.Equal(dividerRect.Right, lineRect.Right);
    }

    [Fact(DisplayName = "Material 2 Material2 - Horizontal Divider DividerTheme overrides defaults")]
    public void Material2Material2HorizontalDividerDividerThemeOverridesDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        DividerThemeData theme = GetDividerTheme();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(body: new DividerTheme(data: theme, child: new Divider()))));

        Container container = tester.Widget<Container>(Find.ByType<Container>());
        var decoration = (BoxDecoration)container.Decoration!;
        Assert.Equal(theme.Thickness, decoration.Border!.Bottom.Width);
        Assert.Equal(theme.Color, decoration.Border!.Bottom.Color);

        BorderRadius borderRadius = decoration.BorderRadius!.Value.Resolve(TextDirection.Ltr);
        Assert.Equal(Radius.Circular(1), borderRadius.TopLeft);
        Assert.Equal(Radius.Circular(2), borderRadius.TopRight);
        Assert.Equal(Radius.Circular(3), borderRadius.BottomLeft);
        Assert.Equal(Radius.Circular(4), borderRadius.BottomRight);
    }

    [Fact(DisplayName = "Material 2 Material2 - Vertical Divider Passing no DividerThemeData returns defaults")]
    public void Material2Material2VerticalDividerPassingNoDividerThemeDataReturnsDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(body: new VerticalDivider())));

        RenderBox box = tester.FirstRenderObject<RenderBox>(Find.ByType<VerticalDivider>());
        Assert.Equal(16.0, box.Size.Width);

        Container container = tester.Widget<Container>(Find.ByType<Container>());
        var decoration = (BoxDecoration)container.Decoration!;
        var border = (Border)decoration.Border!;
        Assert.Equal(0.0, border.Left.Width);

        var theme = new ThemeData(useMaterial3: false);
        Assert.Equal(theme.DividerColor, border.Left.Color);

        Rect dividerRect = tester.GetRect(Find.ByType<VerticalDivider>());
        Rect lineRect = tester.GetRect(Find.ByType<DecoratedBox>());
        Assert.Equal(dividerRect.Top, lineRect.Top);
        Assert.Equal(dividerRect.Bottom, lineRect.Bottom);
    }
}
