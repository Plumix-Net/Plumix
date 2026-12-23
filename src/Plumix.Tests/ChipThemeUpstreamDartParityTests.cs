using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/chip_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ChipThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "ChipThemeData copyWith, ==, hashCode basics")]
    public void ChipThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new ChipThemeData().CopyWith(), new ChipThemeData());
        Assert.Equal(new ChipThemeData().CopyWith().GetHashCode(), new ChipThemeData().GetHashCode());
    }

    [DebugOnlyFact(DisplayName = "Default ChipThemeData debugFillProperties")]
    public void DefaultChipThemeDataDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new ChipThemeData().DebugFillProperties(builder);

        List<string> description = DescriptionOf(builder);

        Assert.Equal(new List<string>(), description);
    }

    [DebugOnlyFact(DisplayName = "ChipThemeData implements debugFillProperties")]
    public void ChipThemeDataImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new ChipThemeData(
            Color: new WidgetStatePropertyAll<Color?>(new Color(0xfffffff0)),
            BackgroundColor: new Color(0xfffffff1),
            DeleteIconColor: new Color(0xfffffff2),
            DisabledColor: new Color(0xfffffff3),
            SelectedColor: new Color(0xfffffff4),
            SecondarySelectedColor: new Color(0xfffffff5),
            ShadowColor: new Color(0xfffffff6),
            SurfaceTintColor: new Color(0xfffffff7),
            SelectedShadowColor: new Color(0xfffffff8),
            ShowCheckmark: true,
            CheckmarkColor: new Color(0xfffffff9),
            LabelPadding: EdgeInsets.All(1),
            Padding: EdgeInsets.All(2),
            Side: new BorderSide(width: 10),
            Shape: new RoundedRectangleBorder(),
            LabelStyle: new TextStyle(FontSize: 10),
            SecondaryLabelStyle: new TextStyle(FontSize: 20),
            Brightness: Brightness.Dark,
            Elevation: 5,
            PressElevation: 6,
            IconTheme: new IconThemeData(Color: new Color(0xffffff10)),
            AvatarBoxConstraints: BoxConstraints.TightForFinite(),
            DeleteIconBoxConstraints: BoxConstraints.TightForFinite()).DebugFillProperties(builder);

        List<string> description = DescriptionOf(builder);

        Assert.Equal(
            [
                $"color: WidgetStatePropertyAll({new Color(0xfffffff0)})",
                $"backgroundColor: {new Color(0xfffffff1)}",
                $"deleteIconColor: {new Color(0xfffffff2)}",
                $"disabledColor: {new Color(0xfffffff3)}",
                $"selectedColor: {new Color(0xfffffff4)}",
                $"secondarySelectedColor: {new Color(0xfffffff5)}",
                $"shadowColor: {new Color(0xfffffff6)}",
                $"surfaceTintColor: {new Color(0xfffffff7)}",
                $"selectedShadowColor: {new Color(0xfffffff8)}",
                "showCheckmark: true",
                $"checkMarkColor: {new Color(0xfffffff9)}",
                "labelPadding: EdgeInsets.all(1.0)",
                "padding: EdgeInsets.all(2.0)",
                "side: BorderSide(width: 10.0)",
                "shape: RoundedRectangleBorder(BorderSide(width: 0.0, style: none), BorderRadius.zero)",
                "labelStyle: TextStyle(inherit: true, size: 10.0)",
                "secondaryLabelStyle: TextStyle(inherit: true, size: 20.0)",
                "brightness: dark",
                "elevation: 5.0",
                "pressElevation: 6.0",
                $"iconTheme: IconThemeData#00000(color: {new Color(0xffffff10)})",
                "avatarBoxConstraints: BoxConstraints(unconstrained)",
                "deleteIconBoxConstraints: BoxConstraints(unconstrained)"
            ],
            description.Select(FrameworkDartTester.IgnoringHashCodes));
    }

    [Fact(DisplayName = "Material3 - Chip uses ThemeData chip theme")]
    public void Material3ChipUsesThemeDataChipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var chipTheme = new ChipThemeData(
            BackgroundColor: new Color(0xff112233),
            Elevation: 4,
            Padding: EdgeInsets.All(50),
            LabelPadding: EdgeInsets.All(25),
            Shape: new RoundedRectangleBorder(),
            LabelStyle: new TextStyle(FontSize: 32),
            IconTheme: new IconThemeData(Color: new Color(0xff332211)));
        var theme = new ThemeData(chipTheme: chipTheme);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(chipTheme: chipTheme),
            home: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Material.Material(child: new Center(child: new RawChip(
                    avatar: new Icon(Icons.Add),
                    label: new SizedBox(width: 100, height: 100),
                    onSelected: _ => { }))))));

        RenderBox materialBox = GetMaterialBox(tester);
        PaintAssert.Paints(materialBox, PaintPattern.Paints.Rect(color: chipTheme.BackgroundColor));
        Assert.Equal(chipTheme.Elevation, GetMaterial(tester).Elevation);
        Assert.Equal(new Size(402, 252), tester.GetSize(Find.ByType<RawChip>())); // label + padding + labelPadding
        Assert.Equal(
            chipTheme.Shape?.CopyWith(side: new BorderSide(color: theme.ColorScheme.OutlineVariant)),
            GetMaterial(tester).Shape);
        Assert.Equal(32.0, GetLabelStyle(tester).Style.FontSize);
        Assert.Equal(chipTheme.IconTheme!.Color, GetIconData(tester).Color);
    }

    [Fact(DisplayName = "Material2 - Chip uses ThemeData chip theme")]
    public void Material2ChipUsesThemeDataChipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var chipTheme = new ChipThemeData(
            BackgroundColor: new Color(0xff112233),
            Elevation: 4,
            Padding: EdgeInsets.All(50),
            LabelPadding: EdgeInsets.All(25),
            Shape: new RoundedRectangleBorder(),
            LabelStyle: new TextStyle(FontSize: 32),
            IconTheme: new IconThemeData(Color: new Color(0xff332211)));

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(chipTheme: chipTheme, useMaterial3: false),
            home: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Material.Material(child: new Center(child: new RawChip(
                    avatar: new Icon(Icons.Add),
                    label: new SizedBox(width: 100, height: 100),
                    onSelected: _ => { }))))));

        RenderBox materialBox = GetMaterialBox(tester);
        PaintAssert.Paints(materialBox, PaintPattern.Paints.Rect(color: chipTheme.BackgroundColor));
        Assert.Equal(chipTheme.Elevation, GetMaterial(tester).Elevation);
        Assert.Equal(new Size(400, 250), tester.GetSize(Find.ByType<RawChip>())); // label + padding + labelPadding
        Assert.Equal(chipTheme.Shape, GetMaterial(tester).Shape);
        Assert.Equal(32.0, GetLabelStyle(tester).Style.FontSize);
        Assert.Equal(chipTheme.IconTheme!.Color, GetIconData(tester).Color);
    }

    [Fact(DisplayName = "Material3 - Chip uses local ChipTheme")]
    public void Material3ChipUsesLocalChipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var chipTheme = new ChipThemeData(
            BackgroundColor: new Color(0xff112233),
            Elevation: 4,
            Padding: EdgeInsets.All(50),
            LabelPadding: EdgeInsets.All(25),
            LabelStyle: new TextStyle(FontSize: 32),
            Shape: new RoundedRectangleBorder(),
            IconTheme: new IconThemeData(Color: new Color(0xff332211)));
        var theme = new ThemeData(chipTheme: new ChipThemeData());

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new ChipTheme(
                data: chipTheme,
                child: new Builder(builder: _ =>
                {
                    return new Directionality(
                        textDirection: TextDirection.Ltr,
                        child: new Material.Material(child: new Center(child: new RawChip(
                            avatar: new Icon(Icons.Add),
                            label: new SizedBox(width: 100, height: 100),
                            onSelected: _ => { }))));
                }))));

        RenderBox materialBox = GetMaterialBox(tester);
        PaintAssert.Paints(materialBox, PaintPattern.Paints.Rect(color: chipTheme.BackgroundColor));
        Assert.Equal(new Size(402, 252), tester.GetSize(Find.ByType<RawChip>())); // label + padding + labelPadding
        Assert.Equal(chipTheme.Elevation, GetMaterial(tester).Elevation);
        Assert.Equal(
            chipTheme.Shape?.CopyWith(side: new BorderSide(color: theme.ColorScheme.OutlineVariant)),
            GetMaterial(tester).Shape);
        Assert.Equal(32.0, GetLabelStyle(tester).Style.FontSize);
        Assert.Equal(chipTheme.IconTheme!.Color, GetIconData(tester).Color);
    }

    [Fact(DisplayName = "Material2 - Chip uses local ChipTheme")]
    public void Material2ChipUsesLocalChipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var chipTheme = new ChipThemeData(
            BackgroundColor: new Color(0xff112233),
            Elevation: 4,
            Padding: EdgeInsets.All(50),
            LabelPadding: EdgeInsets.All(25),
            LabelStyle: new TextStyle(FontSize: 32),
            Shape: new RoundedRectangleBorder(),
            IconTheme: new IconThemeData(Color: new Color(0xff332211)));

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(chipTheme: new ChipThemeData(), useMaterial3: false),
            home: new ChipTheme(
                data: chipTheme,
                child: new Builder(builder: _ =>
                {
                    return new Directionality(
                        textDirection: TextDirection.Ltr,
                        child: new Material.Material(child: new Center(child: new RawChip(
                            avatar: new Icon(Icons.Add),
                            label: new SizedBox(width: 100, height: 100),
                            onSelected: _ => { }))));
                }))));

        RenderBox materialBox = GetMaterialBox(tester);
        PaintAssert.Paints(materialBox, PaintPattern.Paints.Rect(color: chipTheme.BackgroundColor));
        Assert.Equal(new Size(400, 250), tester.GetSize(Find.ByType<RawChip>())); // label + padding + labelPadding
        Assert.Equal(chipTheme.Elevation, GetMaterial(tester).Elevation);
        Assert.Equal(chipTheme.Shape, GetMaterial(tester).Shape);
        Assert.Equal(32.0, GetLabelStyle(tester).Style.FontSize);
        Assert.Equal(chipTheme.IconTheme!.Color, GetIconData(tester).Color);
    }

    [Fact(DisplayName = "Chip properties overrides ChipTheme")]
    public void ChipPropertiesOverridesChipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var chipTheme = new ChipThemeData(
            BackgroundColor: new Color(0xff112233),
            Elevation: 4,
            Padding: EdgeInsets.All(50),
            LabelPadding: EdgeInsets.All(25),
            LabelStyle: new TextStyle(FontSize: 32),
            Shape: new RoundedRectangleBorder(),
            IconTheme: new IconThemeData(Color: new Color(0xff332211)));

        var backgroundColor = new Color(0xff000000);
        double elevation = 6.0;
        var padding = EdgeInsets.All(10);
        var labelPadding = EdgeInsets.All(5);
        var labelStyle = new TextStyle(FontSize: 20);
        var shape = new RoundedRectangleBorder(side: new BorderSide(color: new Color(0xff0000ff)));
        var iconTheme = new IconThemeData(Color: new Color(0xff00ff00));

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(chipTheme: chipTheme),
            home: new Builder(builder: _ =>
            {
                return new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Material.Material(child: new Center(child: new RawChip(
                        backgroundColor: backgroundColor,
                        elevation: elevation,
                        padding: padding,
                        labelPadding: labelPadding,
                        labelStyle: labelStyle,
                        shape: shape,
                        iconTheme: iconTheme,
                        avatar: new Icon(Icons.Add),
                        label: new SizedBox(width: 100, height: 100),
                        onSelected: _ => { }))));
            })));

        RenderBox materialBox = GetMaterialBox(tester);
        PaintAssert.Paints(materialBox, PaintPattern.Paints.Rect(color: backgroundColor));
        Assert.Equal(new Size(242, 132), tester.GetSize(Find.ByType<RawChip>())); // label + padding + labelPadding
        Assert.Equal(elevation, GetMaterial(tester).Elevation);
        Assert.Equal(shape, GetMaterial(tester).Shape);
        Assert.Equal(labelStyle.FontSize, GetLabelStyle(tester).Style.FontSize);
        Assert.Equal(iconTheme.Color, GetIconData(tester).Color);
    }

    [Fact(DisplayName = "Material3 - Chip uses constructor parameters")]
    public void Material3ChipUsesConstructorParameters()
    {
        using FrameworkDartTester tester = CreateTester();
        var backgroundColor = new Color(0xff332211);
        double elevation = 3;
        double fontSize = 32;
        OutlinedBorder shape = new CircleBorder(side: new BorderSide(color: new Color(0xff0000ff)));
        var iconTheme = new IconThemeData(Color: new Color(0xff443322));

        tester.PumpWidget(new MaterialApp(home: new Builder(builder: _ =>
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Material.Material(child: new Center(child: new RawChip(
                    backgroundColor: backgroundColor,
                    elevation: elevation,
                    padding: EdgeInsets.All(50),
                    labelPadding: EdgeInsets.All(25),
                    labelStyle: new TextStyle(FontSize: fontSize),
                    shape: shape,
                    iconTheme: iconTheme,
                    avatar: new Icon(Icons.Add),
                    label: new SizedBox(width: 100, height: 100),
                    onSelected: _ => { }))));
        })));

        RenderBox materialBox = GetMaterialBox(tester);
        PaintAssert.Paints(materialBox, PaintPattern.Paints.Circle(color: backgroundColor));
        Assert.Equal(new Size(402, 252), tester.GetSize(Find.ByType<RawChip>())); // label + padding + labelPadding
        Assert.Equal(elevation, GetMaterial(tester).Elevation);
        Assert.Equal(shape, GetMaterial(tester).Shape);
        Assert.Equal(32.0, GetLabelStyle(tester).Style.FontSize);
        Assert.Equal(iconTheme.Color, GetIconData(tester).Color);
    }

    [Fact(DisplayName = "Material2 - Chip uses constructor parameters")]
    public void Material2ChipUsesConstructorParameters()
    {
        using FrameworkDartTester tester = CreateTester();
        var backgroundColor = new Color(0xff332211);
        double elevation = 3;
        double fontSize = 32;
        OutlinedBorder shape = new CircleBorder();
        var iconTheme = new IconThemeData(Color: new Color(0xff443322));

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Builder(builder: _ =>
            {
                return new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Material.Material(child: new Center(child: new RawChip(
                        backgroundColor: backgroundColor,
                        elevation: elevation,
                        padding: EdgeInsets.All(50),
                        labelPadding: EdgeInsets.All(25),
                        labelStyle: new TextStyle(FontSize: fontSize),
                        shape: shape,
                        iconTheme: iconTheme,
                        avatar: new Icon(Icons.Add),
                        label: new SizedBox(width: 100, height: 100),
                        onSelected: _ => { }))));
            })));

        RenderBox materialBox = GetMaterialBox(tester);
        PaintAssert.Paints(materialBox, PaintPattern.Paints.Circle(color: backgroundColor));
        Assert.Equal(new Size(400, 250), tester.GetSize(Find.ByType<RawChip>())); // label + padding + labelPadding
        Assert.Equal(elevation, GetMaterial(tester).Elevation);
        Assert.Equal(shape, GetMaterial(tester).Shape);
        Assert.Equal(32.0, GetLabelStyle(tester).Style.FontSize);
        Assert.Equal(iconTheme.Color, GetIconData(tester).Color);
    }

    [Fact(DisplayName = "ChipTheme.fromDefaults")]
    public void ChipThemeFromDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var labelStyle = new TextStyle();
        var chipTheme = ChipThemeData.FromDefaults(
            brightness: Brightness.Light,
            secondaryColor: MaterialColors.Red,
            labelStyle: labelStyle);
        Assert.Equal(MaterialColors.Black.WithAlpha(0x1f), chipTheme.BackgroundColor);
        Assert.Equal(MaterialColors.Black.WithAlpha(0xde), chipTheme.DeleteIconColor);
        Assert.Equal(MaterialColors.Black.WithAlpha(0x0c), chipTheme.DisabledColor);
        Assert.Equal(MaterialColors.Black.WithAlpha(0x3d), chipTheme.SelectedColor);
        Assert.Equal(MaterialColors.Red.WithAlpha(0x3d), chipTheme.SecondarySelectedColor);
        Assert.Equal(MaterialColors.Black, chipTheme.ShadowColor);
        Assert.Null(chipTheme.SurfaceTintColor);
        Assert.Equal(MaterialColors.Black, chipTheme.SelectedShadowColor);
        Assert.True(chipTheme.ShowCheckmark);
        Assert.Null(chipTheme.CheckmarkColor);
        Assert.Null(chipTheme.LabelPadding);
        Assert.Equal(EdgeInsets.All(4.0), chipTheme.Padding);
        Assert.Null(chipTheme.Side);
        Assert.Null(chipTheme.Shape);
        Assert.Equal(labelStyle.CopyWith(color: MaterialColors.Black.WithAlpha(0xde)), chipTheme.LabelStyle);
        Assert.Equal(labelStyle.CopyWith(color: MaterialColors.Red.WithAlpha(0xde)), chipTheme.SecondaryLabelStyle);
        Assert.Equal(Brightness.Light, chipTheme.Brightness);
        Assert.Equal(0.0, chipTheme.Elevation);
        Assert.Equal(8.0, chipTheme.PressElevation);

        chipTheme = ChipThemeData.FromDefaults(
            brightness: Brightness.Dark,
            secondaryColor: MaterialColors.TealAccent[200]!,
            labelStyle: new TextStyle());
        Assert.Equal(MaterialColors.White.WithAlpha(0x1f), chipTheme.BackgroundColor);
        Assert.Equal(MaterialColors.White.WithAlpha(0xde), chipTheme.DeleteIconColor);
        Assert.Equal(MaterialColors.White.WithAlpha(0x0c), chipTheme.DisabledColor);
        Assert.Equal(MaterialColors.White.WithAlpha(0x3d), chipTheme.SelectedColor);
        Assert.Equal(MaterialColors.TealAccent[200]!.WithAlpha(0x3d), chipTheme.SecondarySelectedColor);
        Assert.Equal(MaterialColors.Black, chipTheme.ShadowColor);
        Assert.Equal(MaterialColors.Black, chipTheme.SelectedShadowColor);
        Assert.True(chipTheme.ShowCheckmark);
        Assert.Null(chipTheme.CheckmarkColor);
        Assert.Null(chipTheme.LabelPadding);
        Assert.Equal(EdgeInsets.All(4.0), chipTheme.Padding);
        Assert.Null(chipTheme.Side);
        Assert.Null(chipTheme.Shape);
        Assert.Equal(labelStyle.CopyWith(color: MaterialColors.White.WithAlpha(0xde)), chipTheme.LabelStyle);
        Assert.Equal(
            labelStyle.CopyWith(color: MaterialColors.TealAccent[200]!.WithAlpha(0xde)),
            chipTheme.SecondaryLabelStyle);
        Assert.Equal(Brightness.Dark, chipTheme.Brightness);
        Assert.Equal(0.0, chipTheme.Elevation);
        Assert.Equal(8.0, chipTheme.PressElevation);
    }

    [Fact(DisplayName = "ChipThemeData generates correct opacities for defaults")]
    public void ChipThemeDataGeneratesCorrectOpacitiesForDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var customColor1 = new Color(0xcafefeed);
        var customColor2 = new Color(0xdeadbeef);
        TextStyle customStyle = ThemeData.Fallback.TextTheme.BodyLarge!.CopyWith(color: customColor2);

        var lightTheme = ChipThemeData.FromDefaults(
            secondaryColor: customColor1,
            brightness: Brightness.Light,
            labelStyle: customStyle);

        Assert.Equal(MaterialColors.Black.WithAlpha(0x1f), lightTheme.BackgroundColor);
        Assert.Equal(MaterialColors.Black.WithAlpha(0xde), lightTheme.DeleteIconColor);
        Assert.Equal(MaterialColors.Black.WithAlpha(0x0c), lightTheme.DisabledColor);
        Assert.Equal(MaterialColors.Black.WithAlpha(0x3d), lightTheme.SelectedColor);
        Assert.Equal(customColor1.WithAlpha(0x3d), lightTheme.SecondarySelectedColor);
        Assert.Null(lightTheme.LabelPadding);
        Assert.Equal(EdgeInsets.All(4.0), lightTheme.Padding);
        Assert.Null(lightTheme.Side);
        Assert.Null(lightTheme.Shape);
        Assert.Equal(MaterialColors.Black.WithAlpha(0xde), lightTheme.LabelStyle?.Color);
        Assert.Equal(customColor1.WithAlpha(0xde), lightTheme.SecondaryLabelStyle?.Color);
        Assert.Equal(Brightness.Light, lightTheme.Brightness);

        var darkTheme = ChipThemeData.FromDefaults(
            secondaryColor: customColor1,
            brightness: Brightness.Dark,
            labelStyle: customStyle);

        Assert.Equal(MaterialColors.White.WithAlpha(0x1f), darkTheme.BackgroundColor);
        Assert.Equal(MaterialColors.White.WithAlpha(0xde), darkTheme.DeleteIconColor);
        Assert.Equal(MaterialColors.White.WithAlpha(0x0c), darkTheme.DisabledColor);
        Assert.Equal(MaterialColors.White.WithAlpha(0x3d), darkTheme.SelectedColor);
        Assert.Equal(customColor1.WithAlpha(0x3d), darkTheme.SecondarySelectedColor);
        Assert.Null(darkTheme.LabelPadding);
        Assert.Equal(EdgeInsets.All(4.0), darkTheme.Padding);
        Assert.Null(darkTheme.Side);
        Assert.Null(darkTheme.Shape);
        Assert.Equal(MaterialColors.White.WithAlpha(0xde), darkTheme.LabelStyle?.Color);
        Assert.Equal(customColor1.WithAlpha(0xde), darkTheme.SecondaryLabelStyle?.Color);
        Assert.Equal(Brightness.Dark, darkTheme.Brightness);

        var customTheme = ChipThemeData.FromDefaults(
            primaryColor: customColor1,
            secondaryColor: customColor2,
            labelStyle: customStyle);

        //expect(customTheme.backgroundColor, equals(customColor1.withAlpha(0x1f)));
        Assert.Equal(customColor1.WithAlpha(0xde), customTheme.DeleteIconColor);
        Assert.Equal(customColor1.WithAlpha(0x0c), customTheme.DisabledColor);
        Assert.Equal(customColor1.WithAlpha(0x3d), customTheme.SelectedColor);
        Assert.Equal(customColor2.WithAlpha(0x3d), customTheme.SecondarySelectedColor);
        Assert.Null(customTheme.LabelPadding);
        Assert.Equal(EdgeInsets.All(4.0), customTheme.Padding);
        Assert.Null(customTheme.Side);
        Assert.Null(customTheme.Shape);
        Assert.Equal(customColor1.WithAlpha(0xde), customTheme.LabelStyle?.Color);
        Assert.Equal(customColor2.WithAlpha(0xde), customTheme.SecondaryLabelStyle?.Color);
        Assert.Equal(Brightness.Light, customTheme.Brightness);
    }

    [Fact(DisplayName = "Chip uses stateful color from chip theme")]
    public void ChipUsesStatefulColorFromChipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();

        var pressedColor = new Color(0x00000001);
        var hoverColor = new Color(0x00000002);
        var focusedColor = new Color(0x00000003);
        var defaultColor = new Color(0x00000004);
        var selectedColor = new Color(0x00000005);
        var disabledColor = new Color(0x00000006);

        Color GetTextColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Disabled))
            {
                return disabledColor;
            }

            if (states.Contains(WidgetState.Pressed))
            {
                return pressedColor;
            }

            if (states.Contains(WidgetState.Hovered))
            {
                return hoverColor;
            }

            if (states.Contains(WidgetState.Focused))
            {
                return focusedColor;
            }

            if (states.Contains(WidgetState.Selected))
            {
                return selectedColor;
            }

            return defaultColor;
        }

        var labelStyle = new TextStyle(Color: WidgetStateColor.ResolveWith(GetTextColor));
        Widget ChipWidget(bool enabled = true, bool selected = false)
        {
            return new MaterialApp(
                theme: new ThemeData(chipTheme: new ThemeData().ChipTheme.CopyWith(
                    labelStyle: labelStyle,
                    secondaryLabelStyle: labelStyle)),
                home: new Scaffold(body: new Focus(
                    focusNode: focusNode,
                    child: new ChoiceChip(
                        label: new Text("Chip"),
                        selected: selected,
                        onSelected: enabled ? _ => { } : null))));
        }

        Color TextColor()
        {
            return tester.RenderObject<RenderParagraph>(Find.Text("Chip")).Text.Style!.Color!;
        }

        // Default, not disabled.
        tester.PumpWidget(ChipWidget());
        Assert.Equal(defaultColor, TextColor());

        // Selected.
        tester.PumpWidget(ChipWidget(selected: true));
        Assert.Equal(selectedColor, TextColor());

        // Focused.
        FocusNode chipFocusNode = focusNode.Children.First();
        chipFocusNode.RequestFocus();
        tester.PumpAndSettle();
        Assert.Equal(focusedColor, TextColor());

        // Hovered.
        Offset center = tester.GetCenter(Find.ByType<ChoiceChip>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        Assert.Equal(hoverColor, TextColor());

        // Pressed.
        gesture.Down(center);
        tester.PumpAndSettle();
        Assert.Equal(pressedColor, TextColor());

        // Disabled.
        tester.PumpWidget(ChipWidget(enabled: false));
        tester.PumpAndSettle();
        Assert.Equal(disabledColor, TextColor());

        focusNode.Dispose();
    }

    [Fact(DisplayName = "Material2 - Chip uses stateful border side from resolveWith pattern")]
    public void Material2ChipUsesStatefulBorderSideFromResolveWithPattern()
    {
        using FrameworkDartTester tester = CreateTester();
        var selectedColor = new Color(0x00000001);
        var defaultColor = new Color(0x00000002);

        BorderSide? GetBorderSide(IReadOnlySet<WidgetState> states)
        {
            var color = defaultColor;

            if (states.Contains(WidgetState.Selected))
            {
                color = selectedColor;
            }

            return new BorderSide(color: color);
        }

        Widget ChipWidget(bool selected = false)
        {
            return new MaterialApp(
                theme: new ThemeData(
                    useMaterial3: false,
                    chipTheme: new ThemeData().ChipTheme.CopyWith(
                        side: WidgetStateBorderSide.ResolveWith(GetBorderSide))),
                home: new Scaffold(body: new ChoiceChip(
                    label: new Text("Chip"),
                    selected: selected,
                    onSelected: _ => { })));
        }

        // Default.
        tester.PumpWidget(ChipWidget());
        PaintAssert.Paints(
            Find.ByType<RawChip>(),
            PaintPattern.Paints
                .RRect()
                .RRect(color: defaultColor));

        // Selected.
        tester.PumpWidget(ChipWidget(selected: true));
        PaintAssert.Paints(
            Find.ByType<RawChip>(),
            PaintPattern.Paints
                .RRect()
                .RRect(color: selectedColor));
    }

    [Fact(DisplayName = "Material3 - Chip uses stateful border side from resolveWith pattern")]
    public void Material3ChipUsesStatefulBorderSideFromResolveWithPattern()
    {
        using FrameworkDartTester tester = CreateTester();
        var selectedColor = new Color(0x00000001);
        var defaultColor = new Color(0x00000002);

        BorderSide? GetBorderSide(IReadOnlySet<WidgetState> states)
        {
            var color = defaultColor;

            if (states.Contains(WidgetState.Selected))
            {
                color = selectedColor;
            }

            return new BorderSide(color: color);
        }

        Widget ChipWidget(bool selected = false)
        {
            return new MaterialApp(
                theme: new ThemeData(
                    chipTheme: new ChipThemeData(Side: WidgetStateBorderSide.ResolveWith(GetBorderSide))),
                home: new Scaffold(body: new ChoiceChip(
                    label: new Text("Chip"),
                    selected: selected,
                    onSelected: _ => { })));
        }

        // Default.
        tester.PumpWidget(ChipWidget());
        PaintAssert.Paints(Find.ByType<RawChip>(), PaintPattern.Paints.DRRect(color: defaultColor));

        // Selected.
        tester.PumpWidget(ChipWidget(selected: true));
        PaintAssert.Paints(Find.ByType<RawChip>(), PaintPattern.Paints.DRRect(color: selectedColor));
    }

    [Fact(DisplayName = "Material2 - Chip uses stateful border side from chip theme")]
    public void Material2ChipUsesStatefulBorderSideFromChipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var selectedColor = new Color(0x00000001);
        var defaultColor = new Color(0x00000002);

        BorderSide? GetBorderSide(IReadOnlySet<WidgetState> states)
        {
            var color = defaultColor;
            if (states.Contains(WidgetState.Selected))
            {
                color = selectedColor;
            }
            return new BorderSide(color: color);
        }

        ChipThemeData chipTheme = ChipThemeData.FromDefaults(
            brightness: Brightness.Light,
            secondaryColor: MaterialColors.Blue,
            labelStyle: new TextStyle()).CopyWith(side: WidgetStateBorderSide.ResolveWith(GetBorderSide));

        Widget ChipWidget(bool selected = false)
        {
            return new MaterialApp(
                theme: new ThemeData(useMaterial3: false, chipTheme: chipTheme),
                home: new Scaffold(body: new ChoiceChip(
                    label: new Text("Chip"),
                    selected: selected,
                    onSelected: _ => { })));
        }

        // Default.
        tester.PumpWidget(ChipWidget());
        PaintAssert.Paints(
            Find.ByType<RawChip>(),
            PaintPattern.Paints
                .RRect()
                .RRect(color: defaultColor));

        // Selected.
        tester.PumpWidget(ChipWidget(selected: true));
        PaintAssert.Paints(
            Find.ByType<RawChip>(),
            PaintPattern.Paints
                .RRect()
                .RRect(color: selectedColor));
    }

    [Fact(DisplayName = "Material3 - Chip uses stateful border side from chip theme")]
    public void Material3ChipUsesStatefulBorderSideFromChipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var selectedColor = new Color(0x00000001);
        var defaultColor = new Color(0x00000002);

        BorderSide? GetBorderSide(IReadOnlySet<WidgetState> states)
        {
            var color = defaultColor;
            if (states.Contains(WidgetState.Selected))
            {
                color = selectedColor;
            }
            return new BorderSide(color: color);
        }

        var chipTheme = new ChipThemeData(Side: WidgetStateBorderSide.ResolveWith(GetBorderSide));

        Widget ChipWidget(bool selected = false)
        {
            return new MaterialApp(
                theme: new ThemeData(chipTheme: chipTheme),
                home: new Scaffold(body: new ChoiceChip(
                    label: new Text("Chip"),
                    selected: selected,
                    onSelected: _ => { })));
        }

        // Default.
        tester.PumpWidget(ChipWidget());
        PaintAssert.Paints(Find.ByType<RawChip>(), PaintPattern.Paints.DRRect(color: defaultColor));

        // Selected.
        tester.PumpWidget(ChipWidget(selected: true));
        PaintAssert.Paints(Find.ByType<RawChip>(), PaintPattern.Paints.DRRect(color: selectedColor));
    }

    [Fact(DisplayName = "Material2 - Chip uses stateful shape from chip theme")]
    public void Material2ChipUsesStatefulShapeFromChipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        OutlinedBorder? GetShape(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Selected))
            {
                return new RoundedRectangleBorder();
            }
            return null;
        }

        ChipThemeData chipTheme = ChipThemeData.FromDefaults(
            brightness: Brightness.Light,
            secondaryColor: MaterialColors.Blue,
            labelStyle: new TextStyle()).CopyWith(shape: WidgetStateOutlinedBorder.ResolveWith(GetShape));

        Widget ChipWidget(bool selected = false)
        {
            return new MaterialApp(
                theme: new ThemeData(useMaterial3: false, chipTheme: chipTheme),
                home: new Scaffold(body: new ChoiceChip(
                    label: new Text("Chip"),
                    selected: selected,
                    onSelected: _ => { })));
        }

        // Default.
        tester.PumpWidget(ChipWidget());
        Assert.IsAssignableFrom<StadiumBorder>(GetMaterial(tester).Shape);

        // Selected.
        tester.PumpWidget(ChipWidget(selected: true));
        Assert.IsAssignableFrom<RoundedRectangleBorder>(GetMaterial(tester).Shape);
    }

    [Fact(DisplayName = "Material3 - Chip uses stateful shape from chip theme")]
    public void Material3ChipUsesStatefulShapeFromChipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        OutlinedBorder? GetShape(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Selected))
            {
                return new StadiumBorder();
            }
            return null;
        }

        var chipTheme = new ChipThemeData(Shape: WidgetStateOutlinedBorder.ResolveWith(GetShape));

        Widget ChipWidget(bool selected = false)
        {
            return new MaterialApp(
                theme: new ThemeData(chipTheme: chipTheme),
                home: new Scaffold(body: new ChoiceChip(
                    label: new Text("Chip"),
                    selected: selected,
                    onSelected: _ => { })));
        }

        // Default.
        tester.PumpWidget(ChipWidget());
        Assert.IsAssignableFrom<RoundedRectangleBorder>(GetMaterial(tester).Shape);

        // Selected.
        tester.PumpWidget(ChipWidget(selected: true));
        Assert.IsAssignableFrom<StadiumBorder>(GetMaterial(tester).Shape);
    }

    [Fact(DisplayName = "RawChip uses material state color from ChipTheme")]
    public void RawChipUsesMaterialStateColorFromChipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var disabledSelectedColor = new Color(0xffffff00);
        var disabledColor = new Color(0xff00ff00);
        var backgroundColor = new Color(0xff0000ff);
        var selectedColor = new Color(0xffff0000);
        Widget BuildApp(bool enabled, bool selected)
        {
            return new MaterialApp(
                theme: new ThemeData(
                    chipTheme: new ChipThemeData(Color: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Disabled) && states.Contains(WidgetState.Selected))
                    {
                        return disabledSelectedColor;
                    }
                    if (states.Contains(WidgetState.Disabled))
                    {
                        return disabledColor;
                    }
                    if (states.Contains(WidgetState.Selected))
                    {
                        return selectedColor;
                    }
                    return backgroundColor;
                }))),
                home: new Material.Material(child: new RawChip(
                    isEnabled: enabled,
                    selected: selected,
                    label: new Text("RawChip"))));
        }

        // Check theme color for enabled chip.
        tester.PumpWidget(BuildApp(enabled: true, selected: false));
        tester.PumpAndSettle();

        // Enabled chip should have the provided backgroundColor.
        PaintAssert.Paints(GetMaterialBox(tester), PaintPattern.Paints.RRect(color: backgroundColor));

        // Check theme color for disabled chip.
        tester.PumpWidget(BuildApp(enabled: false, selected: false));
        tester.PumpAndSettle();

        // Disabled chip should have the provided disabledColor.
        PaintAssert.Paints(GetMaterialBox(tester), PaintPattern.Paints.RRect(color: disabledColor));

        // Check theme color for enabled and selected chip.
        tester.PumpWidget(BuildApp(enabled: true, selected: true));
        tester.PumpAndSettle();

        // Enabled & selected chip should have the provided selectedColor.
        PaintAssert.Paints(GetMaterialBox(tester), PaintPattern.Paints.RRect(color: selectedColor));

        // Check theme color for disabled & selected chip.
        tester.PumpWidget(BuildApp(enabled: false, selected: true));
        tester.PumpAndSettle();

        // Disabled & selected chip should have the provided disabledSelectedColor.
        PaintAssert.Paints(GetMaterialBox(tester), PaintPattern.Paints.RRect(color: disabledSelectedColor));
    }

    [Fact(DisplayName = "RawChip uses state colors from ChipTheme")]
    public void RawChipUsesStateColorsFromChipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var chipTheme = new ChipThemeData(
            DisabledColor: new Color(0xadfefafe),
            BackgroundColor: new Color(0xcafefeed),
            SelectedColor: new Color(0xbeefcafe));
        Widget BuildApp(bool enabled, bool selected)
        {
            return new MaterialApp(
                theme: new ThemeData(chipTheme: chipTheme),
                home: new Material.Material(child: new RawChip(
                    isEnabled: enabled,
                    selected: selected,
                    label: new Text("RawChip"))));
        }

        // Check theme color for enabled chip.
        tester.PumpWidget(BuildApp(enabled: true, selected: false));
        tester.PumpAndSettle();

        // Enabled chip should have the provided backgroundColor.
        PaintAssert.Paints(GetMaterialBox(tester), PaintPattern.Paints.RRect(color: chipTheme.BackgroundColor));

        // Check theme color for disabled chip.
        tester.PumpWidget(BuildApp(enabled: false, selected: false));
        tester.PumpAndSettle();

        // Disabled chip should have the provided disabledColor.
        PaintAssert.Paints(GetMaterialBox(tester), PaintPattern.Paints.RRect(color: chipTheme.DisabledColor));

        // Check theme color for enabled and selected chip.
        tester.PumpWidget(BuildApp(enabled: true, selected: true));
        tester.PumpAndSettle();

        // Enabled & selected chip should have the provided selectedColor.
        PaintAssert.Paints(GetMaterialBox(tester), PaintPattern.Paints.RRect(color: chipTheme.SelectedColor));
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/119163.
    [Fact(DisplayName = "RawChip respects checkmark properties from ChipTheme")]
    public void RawChipRespectsCheckmarkPropertiesFromChipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildRawChip(ChipThemeData? chipTheme = null)
        {
            return new MaterialApp(
                theme: new ThemeData(chipTheme: chipTheme),
                home: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Material.Material(child: new Center(child: new RawChip(
                        selected: true,
                        label: new SizedBox(width: 100, height: 100),
                        onSelected: _ => { })))));
        }

        // Test that the checkmark is painted.
        tester.PumpWidget(BuildRawChip(chipTheme: new ChipThemeData(CheckmarkColor: new Color(0xffff0000))));

        RenderBox materialBox = GetMaterialBox(tester);
        PaintAssert.Paints(
            materialBox,
            PaintPattern.Paints
                .Path(color: new Color(0xffff0000), style: PaintingStyle.Stroke));

        // Test that the checkmark is not painted when ChipThemeData.showCheckmark is false.
        tester.PumpWidget(BuildRawChip(chipTheme: new ChipThemeData(
            ShowCheckmark: false,
            CheckmarkColor: new Color(0xffff0000))));
        tester.PumpAndSettle();

        materialBox = GetMaterialBox(tester);
        PaintAssert.DoesNotPaint(
            materialBox,
            PaintPattern.Paints
                .Path(color: new Color(0xffff0000), style: PaintingStyle.Stroke));
    }

    [Fact(DisplayName = "Material3 - RawChip.shape's side is used when provided")]
    public void Material3RawChipShapeSSideIsUsedWhenProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildChip(OutlinedBorder? shape = null, BorderSide? side = null)
        {
            return new MaterialApp(
                theme: new ThemeData(chipTheme: new ChipThemeData(Shape: shape, Side: side)),
                home: new Material.Material(child: new Center(child: new RawChip(label: new Text("RawChip")))));
        }

        // Test [RawChip.shape] with a side.
        tester.PumpWidget(BuildChip(shape: new RoundedRectangleBorder(
            side: new BorderSide(color: new Color(0xffff00ff)),
            borderRadius: BorderRadius.All(Radius.Circular(7.0)))));

        // Chip should have the provided shape and the side from [RawChip.shape].
        Assert.Equal(
            new RoundedRectangleBorder(
                side: new BorderSide(color: new Color(0xffff00ff)),
                borderRadius: BorderRadius.All(Radius.Circular(7.0))),
            GetMaterial(tester).Shape);

        // Test [RawChip.shape] with a side and [RawChip.side].
        tester.PumpWidget(BuildChip(
            shape: new RoundedRectangleBorder(
                side: new BorderSide(color: new Color(0xffff00ff)),
                borderRadius: BorderRadius.All(Radius.Circular(7.0))),
            side: new BorderSide(color: new Color(0xfffff000))));
        tester.PumpAndSettle();

        // Chip use shape from [RawChip.shape] and the side from [RawChip.side].
        // [RawChip.shape]'s side should be ignored.
        Assert.Equal(
            new RoundedRectangleBorder(
                side: new BorderSide(color: new Color(0xfffff000)),
                borderRadius: BorderRadius.All(Radius.Circular(7.0))),
            GetMaterial(tester).Shape);
    }

    [Fact(DisplayName = "Material3 - ChipThemeData.iconTheme respects default iconTheme.size")]
    public void Material3ChipThemeDataIconThemeRespectsDefaultIconThemeSize()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildChip(IconThemeData? iconTheme = null)
        {
            return new MaterialApp(
                theme: new ThemeData(chipTheme: new ChipThemeData(IconTheme: iconTheme)),
                home: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Material.Material(child: new Center(child: new RawChip(
                        avatar: new Icon(Icons.Add),
                        label: new SizedBox(width: 100, height: 100),
                        onSelected: _ => { })))));
        }

        tester.PumpWidget(BuildChip(iconTheme: new IconThemeData(Color: new Color(0xff332211))));

        // Icon should have the default chip iconSize.
        Assert.Equal(18.0, GetIconData(tester).Size);
        Assert.Equal(new Color(0xff332211), GetIconData(tester).Color);

        // Icon should have the provided iconSize.
        tester.PumpWidget(BuildChip(iconTheme: new IconThemeData(Color: new Color(0xff112233), Size: 23.0)));
        tester.PumpAndSettle();

        Assert.Equal(23.0, GetIconData(tester).Size);
        Assert.Equal(new Color(0xff112233), GetIconData(tester).Color);
    }

    [Fact(DisplayName = "ChipThemeData.avatarBoxConstraints updates avatar size constraints")]
    public void ChipThemeDataAvatarBoxConstraintsUpdatesAvatarSizeConstraints()
    {
        using FrameworkDartTester tester = CreateTester();
        double border = 1.0;
        double iconSize = 18.0;
        double labelPadding = 8.0;
        double padding = 8.0;
        var labelSize = new Size(75, 75);

        // Test default avatar layout constraints.
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(chipTheme: new ChipThemeData(AvatarBoxConstraints: BoxConstraints.TightForFinite())),
            home: new Material.Material(child: new Center(child: new RawChip(
                avatar: new Icon(Icons.Favorite),
                label: new Container(
                    width: labelSize.Width,
                    height: labelSize.Width,
                    color: new Color(0xFFFF0000)))))));

        Assert.Equal(127.0, tester.GetSize(Find.ByType<RawChip>()).Width);
        Assert.Equal(93.0, tester.GetSize(Find.ByType<RawChip>()).Height);

        // Calculate the distance between avatar and chip edges.
        Offset chipTopLeft = tester.GetTopLeft(Find.ByWidget(GetMaterial(tester)));
        Offset avatarCenter = tester.GetCenter(Find.ByIcon(Icons.Favorite));
        Assert.Equal(avatarCenter.Dx - (iconSize / 2) - padding - border, chipTopLeft.Dx);
        Assert.Equal(avatarCenter.Dy - (labelSize.Width / 2) - padding - border, chipTopLeft.Dy);

        // Calculate the distance between avatar and label.
        Offset labelTopLeft = tester.GetTopLeft(Find.ByType<Container>());
        Assert.Equal(avatarCenter.Dx + (iconSize / 2) + labelPadding, labelTopLeft.Dx);
    }

    [Fact(DisplayName = "ChipThemeData.deleteIconBoxConstraints updates delete icon size constraints")]
    public void ChipThemeDataDeleteIconBoxConstraintsUpdatesDeleteIconSizeConstraints()
    {
        using FrameworkDartTester tester = CreateTester();
        double border = 1.0;
        double iconSize = 18.0;
        double labelPadding = 8.0;
        double padding = 8.0;
        var labelSize = new Size(75, 75);

        // Test custom delete layout constraints.
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                chipTheme: new ChipThemeData(DeleteIconBoxConstraints: BoxConstraints.TightForFinite())),
            home: new Material.Material(child: new Center(child: new RawChip(
                onDeleted: () => { },
                label: new Container(
                    width: labelSize.Width,
                    height: labelSize.Width,
                    color: new Color(0xFFFF0000)))))));

        Assert.Equal(127.0, tester.GetSize(Find.ByType<RawChip>()).Width);
        Assert.Equal(93.0, tester.GetSize(Find.ByType<RawChip>()).Height);

        // Calculate the distance between delete icon and chip edges.
        Offset chipTopRight = tester.GetTopRight(Find.ByWidget(GetMaterial(tester)));
        Offset deleteIconCenter = tester.GetCenter(Find.ByIcon(Icons.Cancel));
        Assert.Equal(deleteIconCenter.Dx + (iconSize / 2) + padding + border, chipTopRight.Dx);
        Assert.Equal(deleteIconCenter.Dy - (labelSize.Width / 2) - padding - border, chipTopRight.Dy);

        // Calculate the distance between delete icon and label.
        Offset labelTopRight = tester.GetTopRight(Find.ByType<Container>());
        Assert.Equal(deleteIconCenter.Dx - (iconSize / 2) - labelPadding, labelTopRight.Dx);
    }

    [Fact(DisplayName = "ChipThemeData.iconTheme updates avatar and delete icons")]
    public void ChipThemeDataIconThemeUpdatesAvatarAndDeleteIcons()
    {
        using FrameworkDartTester tester = CreateTester();
        var iconColor = new Color(0xffff0000);
        double iconSize = 32.0;
        IconData avatarIcon = Icons.Favorite;
        IconData deleteIcon = Icons.Delete;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(chipTheme: new ChipThemeData(IconTheme: new IconThemeData(
                Color: iconColor,
                Size: iconSize))),
            home: new Material.Material(child: new Center(child: new RawChip(
                avatar: new Icon(Icons.Favorite),
                deleteIcon: new Icon(Icons.Delete),
                onDeleted: () => { },
                label: new SizedBox(height: 100))))));

        // Test rendered icon size.
        RenderBox avatarIconBox = tester.RenderObject<RenderBox>(Find.ByIcon(avatarIcon));
        RenderBox deleteIconBox = tester.RenderObject<RenderBox>(Find.ByIcon(deleteIcon));
        Assert.Equal(iconSize, avatarIconBox.Size.Width);
        Assert.Equal(iconSize, deleteIconBox.Size.Width);

        // Test rendered icon color.
        Assert.Equal(iconColor, GetIconStyle(tester, avatarIcon)?.Color);
        Assert.Equal(iconColor, GetIconStyle(tester, deleteIcon)?.Color);
    }

    [Fact(DisplayName = "ChipThemeData.deleteIconColor overrides ChipThemeData.iconTheme color")]
    public void ChipThemeDataDeleteIconColorOverridesChipThemeDataIconThemeColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var iconColor = new Color(0xffff00ff);
        var deleteIconColor = new Color(0xffff00ff);
        IconData deleteIcon = Icons.Delete;

        Widget BuildChip(Color? deleteIconColor = null, Color? iconColor = null)
        {
            return new MaterialApp(
                theme: new ThemeData(chipTheme: new ChipThemeData(
                    DeleteIconColor: deleteIconColor,
                    IconTheme: new IconThemeData(Color: iconColor))),
                home: new Material.Material(child: new Center(child: new RawChip(
                    deleteIcon: new Icon(Icons.Delete),
                    onDeleted: () => { },
                    label: new SizedBox(height: 100)))));
        }

        tester.PumpWidget(BuildChip(iconColor: iconColor));

        // Test rendered icon color.
        Assert.Equal(iconColor, GetIconStyle(tester, deleteIcon)?.Color);

        tester.PumpWidget(BuildChip(deleteIconColor: deleteIconColor, iconColor: iconColor));

        // Test rendered icon color.
        Assert.Equal(deleteIconColor, GetIconStyle(tester, deleteIcon)?.Color);
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/135136.
    [Fact(DisplayName = "WidgetStateBorderSide properly lerp in ChipThemeData.side")]
    public void WidgetStateBorderSideProperlyLerpInChipThemeDataSide()
    {
        using FrameworkDartTester tester = CreateTester();
        ColorScheme colorScheme = null!;

        Widget BuildChip(Color seedColor)
        {
            colorScheme = ColorScheme.FromSeed(seedColor: seedColor);
            return new MaterialApp(
                theme: new ThemeData(
                    colorScheme: colorScheme,
                    chipTheme: new ChipThemeData(Side: WidgetStateBorderSide.ResolveWith(_ =>
                    {
                        return new BorderSide(color: colorScheme.Primary, width: 4.0);
                    }))),
                home: new Scaffold(body: new RawChip(label: new Text("Chip"))));
        }

        tester.PumpWidget(BuildChip(seedColor: MaterialColors.Red));
        tester.PumpAndSettle();

        RenderBox GetChipRenderBox()
        {
            return tester.RenderObject<RenderBox>(Find.ByType<RawChip>());
        }

        PaintAssert.Paints(GetChipRenderBox(), PaintPattern.Paints.DRRect(color: colorScheme.Primary));

        tester.PumpWidget(BuildChip(seedColor: MaterialColors.Blue));
        tester.Pump(GestureConstants.PressTimeout);

        PaintAssert.Paints(GetChipRenderBox(), PaintPattern.Paints.DRRect(color: colorScheme.Primary));
    }

    private static RenderBox GetMaterialBox(FrameworkDartTester tester)
    {
        return tester.FirstRenderObject<RenderBox>(Find.Descendant(
            of: Find.ByType<RawChip>(),
            matching: Find.ByType<CustomPaint>()));
    }

    private static Material.Material GetMaterial(FrameworkDartTester tester)
    {
        return tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<RawChip>(),
            matching: Find.ByType<Material.Material>()));
    }

    private static IconThemeData GetIconData(FrameworkDartTester tester)
    {
        IconTheme iconTheme = tester.FirstWidget<IconTheme>(Find.Descendant(
            of: Find.ByType<RawChip>(),
            matching: Find.ByType<IconTheme>()));
        return iconTheme.Data;
    }

    private static DefaultTextStyle GetLabelStyle(FrameworkDartTester tester)
    {
        return tester.Widget<DefaultTextStyle>(Find.Descendant(
            of: Find.ByType<RawChip>(),
            matching: Find.ByType<DefaultTextStyle>()).Last);
    }

    private static TextStyle? GetIconStyle(FrameworkDartTester tester, IconData icon)
    {
        RichText iconRichText = tester.Widget<RichText>(Find.Descendant(
            of: Find.ByIcon(icon).First,
            matching: Find.ByType<RichText>()));
        return iconRichText.Text.Style;
    }
}
