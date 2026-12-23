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

// Dart parity source: material_ui/test/toggle_buttons_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ToggleButtonsThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    private static Widget Boilerplate(Widget child)
    {
        return new Directionality(textDirection: TextDirection.Ltr, child: new Center(child: child));
    }

    private static TextStyle IconStyle(FrameworkDartTester tester, IconData icon)
    {
        RichText iconRichText = tester.Widget<RichText>(Find.Descendant(
            of: Find.ByIcon(icon),
            matching: Find.ByType<RichText>()));
        return iconRichText.Text.Style!;
    }

    [Fact(DisplayName = "ToggleButtonsThemeData copyWith, ==, hashCode basics")]
    public void ToggleButtonsThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new ToggleButtonsThemeData().CopyWith(), new ToggleButtonsThemeData());
        Assert.Equal(
            new ToggleButtonsThemeData().CopyWith().GetHashCode(),
            new ToggleButtonsThemeData().GetHashCode());
    }

    [Fact(DisplayName = "ToggleButtonsThemeData lerp special cases")]
    public void ToggleButtonsThemeDataLerpSpecialCases()
    {
        Assert.Null(ToggleButtonsThemeData.Lerp(null, null, 0));
        var data = new ToggleButtonsThemeData();
        Assert.True(ReferenceEquals(ToggleButtonsThemeData.Lerp(data, data, 0.5), data));
    }

    [Fact(DisplayName = "ToggleButtonsThemeData defaults")]
    public void ToggleButtonsThemeDataDefaults()
    {
        var themeData = new ToggleButtonsThemeData();
        Assert.Null(themeData.TextStyle);
        Assert.Null(themeData.Constraints);
        Assert.Null(themeData.Color);
        Assert.Null(themeData.SelectedColor);
        Assert.Null(themeData.DisabledColor);
        Assert.Null(themeData.FillColor);
        Assert.Null(themeData.FocusColor);
        Assert.Null(themeData.HighlightColor);
        Assert.Null(themeData.HoverColor);
        Assert.Null(themeData.SplashColor);
        Assert.Null(themeData.BorderColor);
        Assert.Null(themeData.SelectedBorderColor);
        Assert.Null(themeData.DisabledBorderColor);
        Assert.Null(themeData.BorderRadius);
        Assert.Null(themeData.BorderWidth);

        var theme = new ToggleButtonsTheme(data: new ToggleButtonsThemeData(), child: new SizedBox());
        Assert.Null(theme.Data.TextStyle);
        Assert.Null(theme.Data.Constraints);
        Assert.Null(theme.Data.Color);
        Assert.Null(theme.Data.SelectedColor);
        Assert.Null(theme.Data.DisabledColor);
        Assert.Null(theme.Data.FillColor);
        Assert.Null(theme.Data.FocusColor);
        Assert.Null(theme.Data.HighlightColor);
        Assert.Null(theme.Data.HoverColor);
        Assert.Null(theme.Data.SplashColor);
        Assert.Null(theme.Data.BorderColor);
        Assert.Null(theme.Data.SelectedBorderColor);
        Assert.Null(theme.Data.DisabledBorderColor);
        Assert.Null(theme.Data.BorderRadius);
        Assert.Null(theme.Data.BorderWidth);
    }

    [DebugOnlyFact(DisplayName = "Default ToggleButtonsThemeData debugFillProperties")]
    public void DefaultToggleButtonsThemeDataDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new ToggleButtonsThemeData().DebugFillProperties(builder);

        List<string> description = DescriptionOf(builder);

        Assert.Equal(new List<string>(), description);
    }

    [DebugOnlyFact(DisplayName = "ToggleButtonsThemeData implements debugFillProperties")]
    public void ToggleButtonsThemeDataImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new ToggleButtonsThemeData(
            TextStyle: new TextStyle(FontSize: 10),
            Constraints: new BoxConstraints(MinHeight: 10.0, MaxHeight: 20.0),
            Color: new Color(0xfffffff0),
            SelectedColor: new Color(0xfffffff1),
            DisabledColor: new Color(0xfffffff2),
            FillColor: new Color(0xfffffff3),
            FocusColor: new Color(0xfffffff4),
            HighlightColor: new Color(0xfffffff5),
            HoverColor: new Color(0xfffffff6),
            SplashColor: new Color(0xfffffff7),
            BorderColor: new Color(0xfffffff8),
            SelectedBorderColor: new Color(0xfffffff9),
            DisabledBorderColor: new Color(0xfffffffa),
            BorderRadius: BorderRadius.All(Radius.Circular(4.0)),
            BorderWidth: 2.0).DebugFillProperties(builder);

        List<string> description = DescriptionOf(builder);

        Assert.Equal(
            new List<string> {
                "textStyle.inherit: true",
                "textStyle.size: 10.0",
                "constraints: BoxConstraints(0.0<=w<=Infinity, 10.0<=h<=20.0)",
                $"color: {new Color(0xfffffff0)}",
                $"selectedColor: {new Color(0xfffffff1)}",
                $"disabledColor: {new Color(0xfffffff2)}",
                $"fillColor: {new Color(0xfffffff3)}",
                $"focusColor: {new Color(0xfffffff4)}",
                $"highlightColor: {new Color(0xfffffff5)}",
                $"hoverColor: {new Color(0xfffffff6)}",
                $"splashColor: {new Color(0xfffffff7)}",
                $"borderColor: {new Color(0xfffffff8)}",
                $"selectedBorderColor: {new Color(0xfffffff9)}",
                $"disabledBorderColor: {new Color(0xfffffffa)}",
                "borderRadius: BorderRadius.circular(4.0)",
                "borderWidth: 2.0"
             },
            description);
    }

    [Fact(DisplayName = "Theme text style, except color, is applied")]
    public void ThemeTextStyleExceptColorIsApplied()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Material.Material(child: Boilerplate(child: new ToggleButtonsTheme(
            data: new ToggleButtonsThemeData(TextStyle: new TextStyle(
                Color: MaterialColors.Orange,
                TextBaseline: TextBaseline.Ideographic,
                FontSize: 20.0)),
            child: new ToggleButtons(
                isSelected: [false, true],
                onPressed: _ => { },
                children: [new Text("First child"), new Text("Second child")])))));

        TextStyle textStyle = null!;
        textStyle = tester.Widget<DefaultTextStyle>(Find.Descendant(
            of: Find.WidgetWithText<TextButton>("First child"),
            matching: Find.ByType<DefaultTextStyle>())).Style;
        Assert.Equal(TextBaseline.Ideographic, textStyle.TextBaseline);
        Assert.Equal(20.0, textStyle.FontSize);
        Assert.NotEqual(MaterialColors.Orange, textStyle.Color);

        textStyle = tester.Widget<DefaultTextStyle>(Find.Descendant(
            of: Find.WidgetWithText<TextButton>("Second child"),
            matching: Find.ByType<DefaultTextStyle>())).Style;
        Assert.Equal(TextBaseline.Ideographic, textStyle.TextBaseline);
        Assert.Equal(20.0, textStyle.FontSize);
        Assert.NotEqual(MaterialColors.Orange, textStyle.Color);
    }

    [Fact(DisplayName = "Custom BoxConstraints")]
    public void CustomBoxConstraints()
    {
        using FrameworkDartTester tester = CreateTester();
        // Test for minimum constraints
        tester.PumpWidget(new Material.Material(child: Boilerplate(child: new ToggleButtonsTheme(
            data: new ToggleButtonsThemeData(Constraints: new BoxConstraints(MinWidth: 50.0, MinHeight: 60.0)),
            child: new ToggleButtons(
                tapTargetSize: MaterialTapTargetSize.ShrinkWrap,
                isSelected: [false, false, false],
                onPressed: _ => { },
                children: [new Icon(Icons.Check), new Icon(Icons.AccessAlarm), new Icon(Icons.Cake)])))));

        Rect firstRect = tester.GetRect(Find.ByType<TextButton>().At(0));
        Assert.Equal(50.0, firstRect.Width);
        Assert.Equal(60.0, firstRect.Height);
        Rect secondRect = tester.GetRect(Find.ByType<TextButton>().At(1));
        Assert.Equal(50.0, secondRect.Width);
        Assert.Equal(60.0, secondRect.Height);
        Rect thirdRect = tester.GetRect(Find.ByType<TextButton>().At(2));
        Assert.Equal(50.0, thirdRect.Width);
        Assert.Equal(60.0, thirdRect.Height);

        // Test for maximum constraints
        tester.PumpWidget(new Material.Material(child: Boilerplate(child: new ToggleButtonsTheme(
            data: new ToggleButtonsThemeData(Constraints: new BoxConstraints(MaxWidth: 20.0, MaxHeight: 10.0)),
            child: new ToggleButtons(
                tapTargetSize: MaterialTapTargetSize.ShrinkWrap,
                isSelected: [false, false, false],
                onPressed: _ => { },
                children: [new Icon(Icons.Check), new Icon(Icons.AccessAlarm), new Icon(Icons.Cake)])))));

        firstRect = tester.GetRect(Find.ByType<TextButton>().At(0));
        Assert.Equal(20.0, firstRect.Width);
        Assert.Equal(10.0, firstRect.Height);
        secondRect = tester.GetRect(Find.ByType<TextButton>().At(1));
        Assert.Equal(20.0, secondRect.Width);
        Assert.Equal(10.0, secondRect.Height);
        thirdRect = tester.GetRect(Find.ByType<TextButton>().At(2));
        Assert.Equal(20.0, thirdRect.Width);
        Assert.Equal(10.0, thirdRect.Height);
    }

    [Fact(DisplayName = "Theme text/icon colors for enabled, selected and disabled states")]
    public void ThemeTextIconColorsForEnabledSelectedAndDisabledStates()
    {
        using FrameworkDartTester tester = CreateTester();
        TextStyle ButtonTextStyle(string text)
        {
            return tester.Widget<DefaultTextStyle>(Find.Descendant(
                of: Find.WidgetWithText<TextButton>(text),
                matching: Find.ByType<DefaultTextStyle>())).Style;
        }

        var theme = new ThemeData();
        Color enabledColor = MaterialColors.Lime;
        Color selectedColor = MaterialColors.Green;
        Color disabledColor = MaterialColors.Yellow;

        tester.PumpWidget(new Material.Material(child: Boilerplate(child: new ToggleButtonsTheme(
            data: new ToggleButtonsThemeData(),
            child: new ToggleButtons(
                color: enabledColor,
                isSelected: [false],
                onPressed: _ => { },
                children: [new Row(children: [new Text("First child"), new Icon(Icons.Check)])])))));
        // Custom theme enabled color
        Assert.NotEqual(enabledColor, theme.ColorScheme.OnSurface);
        Assert.Equal(enabledColor, ButtonTextStyle("First child").Color);
        Assert.Equal(enabledColor, IconStyle(tester, Icons.Check).Color);

        tester.PumpWidget(new Material.Material(child: Boilerplate(child: new ToggleButtonsTheme(
            data: new ToggleButtonsThemeData(SelectedColor: selectedColor),
            child: new ToggleButtons(
                color: enabledColor,
                isSelected: [true],
                onPressed: _ => { },
                children: [new Row(children: [new Text("First child"), new Icon(Icons.Check)])])))));
        tester.PumpAndSettle();
        // Custom theme selected color
        Assert.NotEqual(selectedColor, theme.ColorScheme.Primary);
        Assert.Equal(selectedColor, ButtonTextStyle("First child").Color);
        Assert.Equal(selectedColor, IconStyle(tester, Icons.Check).Color);

        tester.PumpWidget(new Material.Material(child: Boilerplate(child: new ToggleButtonsTheme(
            data: new ToggleButtonsThemeData(DisabledColor: disabledColor),
            child: new ToggleButtons(
                color: enabledColor,
                isSelected: [false],
                children: [new Row(children: [new Text("First child"), new Icon(Icons.Check)])])))));
        tester.PumpAndSettle();
        // Custom theme disabled color
        Assert.NotEqual(disabledColor, theme.DisabledColor);
        Assert.Equal(disabledColor, ButtonTextStyle("First child").Color);
        Assert.Equal(disabledColor, IconStyle(tester, Icons.Check).Color);
    }

    [Fact(DisplayName = "Theme button fillColor")]
    public void ThemeButtonFillColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color customFillColor = MaterialColors.Green;
        tester.PumpWidget(new Material.Material(child: Boilerplate(child: new ToggleButtonsTheme(
            data: new ToggleButtonsThemeData(FillColor: customFillColor),
            child: new ToggleButtons(
                isSelected: [true],
                onPressed: _ => { },
                children: [new Row(children: [new Text("First child")])])))));

        Material.Material material = tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<TextButton>(),
            matching: Find.ByType<Material.Material>()));
        Assert.Equal(customFillColor, material.Color);
        Assert.Equal(MaterialType.Button, material.Type);
    }

    [Fact(DisplayName = "Custom Theme button fillColor in different states")]
    public void CustomThemeButtonFillColorInDifferentStates()
    {
        using FrameworkDartTester tester = CreateTester();
        Material.Material ButtonColor(string text)
        {
            return tester.Widget<Material.Material>(Find.Descendant(
                of: Find.ByType<TextButton>(),
                matching: Find.WidgetWithText<Material.Material>(text)));
        }

        Color enabledFillColor = MaterialColors.Green;
        Color selectedFillColor = MaterialColors.Blue;
        Color disabledFillColor = MaterialColors.Yellow;

        Color GetColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Selected))
            {
                return selectedFillColor;
            }
            else if (states.Contains(WidgetState.Disabled))
            {
                return disabledFillColor;
            }
            return enabledFillColor;
        }

        tester.PumpWidget(new Material.Material(child: Boilerplate(child: new ToggleButtonsTheme(
            data: new ToggleButtonsThemeData(FillColor: WidgetStateColor.ResolveWith(GetColor)),
            child: new ToggleButtons(
                isSelected: [true, false],
                onPressed: _ => { },
                children: [new Text("First child"), new Text("Second child")])))));

        tester.PumpAndSettle();

        Assert.Equal(selectedFillColor, ButtonColor("First child").Color);
        Assert.Equal(enabledFillColor, ButtonColor("Second child").Color);

        tester.PumpWidget(new Material.Material(child: Boilerplate(child: new ToggleButtonsTheme(
            data: new ToggleButtonsThemeData(FillColor: WidgetStateColor.ResolveWith(GetColor)),
            child: new ToggleButtons(
                isSelected: [true, false],
                children: [new Text("First child"), new Text("Second child")])))));

        Assert.Equal(disabledFillColor, ButtonColor("First child").Color);
        Assert.Equal(disabledFillColor, ButtonColor("Second child").Color);
    }

    [Fact(DisplayName = "Theme InkWell colors")]
    public void ThemeInkWellColors()
    {
        using FrameworkDartTester tester = CreateTester();
        var splashColor = new Color(0xff4caf50);
        var highlightColor = new Color(0xffcddc39);
        var hoverColor = new Color(0xffffeb3b);
        var focusColor = new Color(0xffffff00);
        var focusNode = new FocusNode();

        tester.PumpWidget(new Material.Material(child: Boilerplate(child: new ToggleButtonsTheme(
            data: new ToggleButtonsThemeData(
                SplashColor: splashColor,
                HighlightColor: highlightColor,
                HoverColor: hoverColor,
                FocusColor: focusColor),
            child: new ToggleButtons(
                isSelected: [true],
                onPressed: _ => { },
                focusNodes: [focusNode],
                children: [new Text("First child")])))));

        Offset center = tester.GetCenter(Find.Text("First child"));

        // splashColor
        // highlightColor
        TestGesture touchGesture = tester.CreateGesture();
        touchGesture.Down(center);
        tester.PumpAndSettle();

        RenderObject inkFeatures = null!;
        inkFeatures = tester.AllRenderObjects.First(@object =>
        {
            return @object is RenderInkFeatures;
        });
        PaintAssert.Paints(inkFeatures, PaintPattern.Paints.Circle(color: splashColor));

        touchGesture.Up();
        tester.PumpAndSettle();

        // hoverColor
        TestGesture hoverGesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        hoverGesture.AddPointer();
        hoverGesture.MoveTo(center);
        tester.PumpAndSettle();

        inkFeatures = tester.AllRenderObjects.First(@object =>
        {
            return @object is RenderInkFeatures;
        });
        PaintAssert.Paints(inkFeatures, PaintPattern.Paints.Rect(color: hoverColor));
        hoverGesture.MoveTo(Offset.Zero);

        // focusColor
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        focusNode.RequestFocus();
        tester.PumpAndSettle();
        inkFeatures = tester.AllRenderObjects.First(@object =>
        {
            return @object is RenderInkFeatures;
        });
        PaintAssert.Paints(inkFeatures, PaintPattern.Paints.Rect(color: focusColor));

        hoverGesture.RemovePointer();

        focusNode.Dispose();
    }

    [Fact(DisplayName = "Theme border width and border colors for enabled, selected and disabled states")]
    public void ThemeBorderWidthAndBorderColorsForEnabledSelectedAndDisabledStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var borderColor = new Color(0xff4caf50);
        var selectedBorderColor = new Color(0xffcddc39);
        var disabledBorderColor = new Color(0xffffeb3b);
        double customWidth = 2.0;

        tester.PumpWidget(new Material.Material(child: Boilerplate(child: new ToggleButtonsTheme(
            data: new ToggleButtonsThemeData(BorderColor: borderColor, BorderWidth: customWidth),
            child: new ToggleButtons(
                isSelected: [false],
                onPressed: _ => { },
                children: [new Text("First child")])))));

        RenderObject toggleButtonRenderObject = null!;
        toggleButtonRenderObject = tester.AllRenderObjects.First(@object =>
        {
            return @object is SelectToggleButtonRenderObject;
        });
        PaintAssert.Paints(
            toggleButtonRenderObject,
            PaintPattern.Paints
                .Path()
                .Path(style: PaintingStyle.Stroke, color: borderColor, strokeWidth: customWidth));

        tester.PumpWidget(new Material.Material(child: Boilerplate(child: new ToggleButtonsTheme(
            data: new ToggleButtonsThemeData(SelectedBorderColor: selectedBorderColor, BorderWidth: customWidth),
            child: new ToggleButtons(
                isSelected: [true],
                onPressed: _ => { },
                children: [new Text("First child")])))));

        toggleButtonRenderObject = tester.AllRenderObjects.First(@object =>
        {
            return @object is SelectToggleButtonRenderObject;
        });
        PaintAssert.Paints(
            toggleButtonRenderObject,
            PaintPattern.Paints
                .Path()
                .Path(style: PaintingStyle.Stroke, color: selectedBorderColor, strokeWidth: customWidth));

        tester.PumpWidget(new Material.Material(child: Boilerplate(child: new ToggleButtonsTheme(
            data: new ToggleButtonsThemeData(DisabledBorderColor: disabledBorderColor, BorderWidth: customWidth),
            child: new ToggleButtons(isSelected: [false], children: [new Text("First child")])))));

        toggleButtonRenderObject = tester.AllRenderObjects.First(@object =>
        {
            return @object is SelectToggleButtonRenderObject;
        });
        PaintAssert.Paints(
            toggleButtonRenderObject,
            PaintPattern.Paints
                .Path()
                .Path(style: PaintingStyle.Stroke, color: disabledBorderColor, strokeWidth: customWidth));
    }
}
