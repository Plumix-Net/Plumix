using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.NavigationTestHelpers;
using static Plumix.Tests.SemanticsMatchers;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/toggle_buttons_test.dart (material_ui 1.11.1). The golden-file comparisons
// are replaced by path checks.

[Collection(SchedulerTestCollection.Name)]
public sealed class ToggleButtonsDartParityTests
{
    private const double DefaultBorderWidth = 1.0;

    private static readonly Color CustomColor = new(0xffcddc39);
    private static readonly Color CustomSelectedColor = new(0xff4caf50);
    private static readonly Color CustomDisabledColor = new(0xffffeb3b);

    private readonly ThemeData _theme = new();

    private static readonly Action<int> DoNothing = static _ => { };

    private static Widget Boilerplate(
        Widget child,
        ThemeData? theme = null,
        MaterialTapTargetSize? tapTargetSize = null) => new Theme(
        data: theme ?? new ThemeData(materialTapTargetSize: tapTargetSize),
        child: new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new Material.Material(child: child))));

    private static Widget[] Texts(params string[] texts) => [.. texts.Select(text => new Text(text))];

    private static Widget[] ThreeIcons() =>
        [new Icon(Icons.Check), new Icon(Icons.AccessAlarm), new Icon(Icons.Cake)];

    private static Widget TextAndIcon() =>
        new Row(children: [new Text("First child"), new Icon(Icons.Check)]);

    private static TextStyle ButtonTextStyle(FrameworkDartTester tester, string text) =>
        tester.Widget<DefaultTextStyle>(Find.Descendant(
            of: Find.WidgetWithText<TextButton>(text),
            matching: Find.ByType<DefaultTextStyle>())).Style;

    private static Color? CheckIconColor(FrameworkDartTester tester) =>
        tester.Widget<IconTheme>(Find.Descendant(
            of: Find.WidgetWithIcon<TextButton>(Icons.Check),
            matching: Find.ByType<IconTheme>()).Last).Data.Color;

    private static Material.Material ButtonMaterial(FrameworkDartTester tester, string text) =>
        tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<TextButton>(),
            matching: Find.WidgetWithText<Material.Material>(text)));

    private static List<RenderObject> Borders(FrameworkDartTester tester) =>
        [.. tester.AllRenderObjects.Where(renderObject => renderObject is SelectToggleButtonRenderObject).Distinct()];

    [Fact]
    public void InitialToggleStateIsReflectedAndOnPressedIsTriggeredOnButtonTap()
    {
        using var tester = new FrameworkDartTester();
        bool[] isSelected = [false, true];
        Color unselected = _theme.ColorScheme.OnSurface.WithOpacity(0.87);
        tester.PumpWidget(new StatefulBuilder(builder: (_, setState) => Boilerplate(new ToggleButtons(
            onPressed: index => setState(() => isSelected[index] = !isSelected[index]),
            isSelected: isSelected,
            children: Texts("First child", "Second child")))));
        Assert.Equal(unselected, ButtonTextStyle(tester, "First child").Color);
        Assert.Equal(_theme.ColorScheme.Primary, ButtonTextStyle(tester, "Second child").Color);

        tester.Tap(Find.Text("Second child"));
        tester.PumpAndSettle();
        Assert.Equal([false, false], isSelected);
        Assert.Equal(unselected, ButtonTextStyle(tester, "First child").Color);
        Assert.Equal(unselected, ButtonTextStyle(tester, "Second child").Color);
    }

    [Fact]
    public void OnPressedThatIsNullDisablesButtons()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Boilerplate(new ToggleButtons(
            isSelected: [false, true],
            children: Texts("First child", "Second child"))));
        Color disabled = _theme.ColorScheme.OnSurface.WithOpacity(0.38);
        Assert.Equal(disabled, ButtonTextStyle(tester, "First child").Color);
        Assert.Equal(disabled, ButtonTextStyle(tester, "Second child").Color);
        tester.Tap(Find.Text("Second child"));
        tester.PumpAndSettle();
        Assert.Equal(disabled, ButtonTextStyle(tester, "Second child").Color);
    }

    [DebugOnlyFact]
    public void ChildrenIsSelectedAndFocusNodesHaveToBeTheSameLength()
    {
        using var tester = new FrameworkDartTester();
        AssertionError error = Assert.Throws<AssertionError>(
            () => new ToggleButtons(isSelected: [false], children: Texts("First child", "Second child")));
        Assert.Contains("children.length", error.ToString());
        Assert.Contains("isSelected.length", error.ToString());

        tester.PumpWidget(Boilerplate(new ToggleButtons(
            isSelected: [false],
            focusNodes: [],
            children: Texts("First child"))));
        Assert.Contains("focusNodes.length must match children.length", tester.TakeException()!.ToString());
    }

    [Fact]
    public void TextStyleIsApplied()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Boilerplate(new ToggleButtons(
            isSelected: [false, true],
            onPressed: DoNothing,
            children: Texts("First child", "Second child"))));
        foreach (string text in new[] { "First child", "Second child" })
        {
            TextStyle style = ButtonTextStyle(tester, text);
            Assert.Equal(_theme.TextTheme.BodyMedium!.FontFamily, style.FontFamily);
            Assert.Equal(_theme.TextTheme.BodyMedium.Decoration, style.Decoration);
        }

        // Everything but the color of a custom style is applied.
        tester.PumpWidget(Boilerplate(new ToggleButtons(
            key: new UniqueKey(),
            isSelected: [false, true],
            onPressed: DoNothing,
            textStyle: new TextStyle(
                TextBaseline: TextBaseline.Ideographic,
                FontSize: 20.0,
                Color: MaterialColors.Orange),
            children: Texts("First child", "Second child"))));
        tester.PumpAndSettle();
        foreach (string text in new[] { "First child", "Second child" })
        {
            TextStyle style = ButtonTextStyle(tester, text);
            Assert.Equal(TextBaseline.Ideographic, style.TextBaseline);
            Assert.Equal(20.0, style.FontSize);
            Assert.NotEqual<Color?>(MaterialColors.Orange, style.Color);
        }
    }

    [Fact]
    public void BoxConstraintsApplyToTheButtons()
    {
        using var tester = new FrameworkDartTester();
        void Check(Size expected, BoxConstraints? constraints, MaterialTapTargetSize? tapTargetSize = null)
        {
            tester.PumpWidget(Boilerplate(new ToggleButtons(
                tapTargetSize: tapTargetSize,
                constraints: constraints,
                isSelected: [false, false, false],
                onPressed: DoNothing,
                children: ThreeIcons())));
            for (int i = 0; i < 3; i++)
            {
                Assert.Equal(expected, tester.GetSize(Find.ByType<TextButton>().At(i)));
            }
        }

        Check(new Size(48.0, 48.0), null);
        Check(new Size(50.0, 60.0), new BoxConstraints(MinWidth: 50.0, MinHeight: 60.0));
        Check(
            new Size(20.0, 10.0),
            new BoxConstraints(MaxWidth: 20.0, MaxHeight: 10.0),
            MaterialTapTargetSize.ShrinkWrap);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TextAndIconColorsForEnabledSelectedAndDisabledStates(bool custom)
    {
        using var tester = new FrameworkDartTester();
        void Check(bool selected, bool enabled, Color customColor, Color defaultColor)
        {
            tester.PumpWidget(Boilerplate(new ToggleButtons(
                color: custom ? CustomColor : null,
                selectedColor: custom ? CustomSelectedColor : null,
                disabledColor: custom ? CustomDisabledColor : null,
                isSelected: [selected],
                onPressed: enabled ? DoNothing : null,
                children: [TextAndIcon()])));
            tester.PumpAndSettle();
            Color expected = custom ? customColor : defaultColor;
            Assert.Equal<Color?>(expected, ButtonTextStyle(tester, "First child").Color);
            Assert.Equal<Color?>(expected, CheckIconColor(tester));
        }

        ColorScheme colors = _theme.ColorScheme;
        Check(selected: false, enabled: true, CustomColor, colors.OnSurface.WithOpacity(0.87));
        Check(selected: true, enabled: true, CustomSelectedColor, colors.Primary);
        Check(selected: true, enabled: false, CustomDisabledColor, colors.OnSurface.WithOpacity(0.38));
    }

    [Fact]
    public void ButtonFillColor()
    {
        using var tester = new FrameworkDartTester();
        void Check(Color? fillColor, bool enabled, Color first, Color second)
        {
            tester.PumpWidget(Boilerplate(new ToggleButtons(
                fillColor: fillColor,
                isSelected: [false, true],
                onPressed: enabled ? DoNothing : null,
                children: Texts("First child", "Second child"))));
            tester.PumpAndSettle();
            Material.Material material = ButtonMaterial(tester, "First child");
            Assert.Equal(MaterialType.Button, material.Type);
            Assert.Equal<Color?>(first, material.Color);
            Assert.Equal<Color?>(second, ButtonMaterial(tester, "Second child").Color);
        }

        Color none = _theme.ColorScheme.Surface.WithOpacity(0.0);
        Check(null, enabled: true, none, _theme.ColorScheme.Primary.WithOpacity(0.12));
        Check(null, enabled: false, none, none);

        // A plain color only fills selected, enabled buttons.
        Check(MaterialColors.Yellow, enabled: true, none, MaterialColors.Yellow);
        Check(MaterialColors.Yellow, enabled: false, none, none);

        // A WidgetStateColor is resolved for every state.
        Color stateful = WidgetStateColor.ResolveWith(states =>
            states.Contains(WidgetState.Selected) ? MaterialColors.Orange : MaterialColors.Blue);
        Check(stateful, enabled: true, MaterialColors.Blue, MaterialColors.Orange);
        Check(stateful, enabled: false, MaterialColors.Blue, MaterialColors.Blue);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void InkWellColors(bool selected, bool custom)
    {
        using var tester = new FrameworkDartTester();
        using var focusNode = new FocusNode();
        var splashColor = new Color(0xff4caf50);
        var hoverColor = new Color(0xffffeb3b);
        var focusColor = new Color(0xffffff00);
        Color state = selected ? _theme.ColorScheme.Primary : _theme.ColorScheme.OnSurface;
        tester.PumpWidget(Boilerplate(new ToggleButtons(
            splashColor: custom ? splashColor : null,
            highlightColor: custom ? new Color(0xffcddc39) : null,
            hoverColor: custom ? hoverColor : null,
            focusColor: custom ? focusColor : null,
            isSelected: [selected],
            onPressed: DoNothing,
            focusNodes: [focusNode],
            children: Texts("First child"))));
        Offset center = tester.GetCenter(Find.Text("First child"));

        // splashColor
        TestGesture touch = tester.CreateGesture();
        touch.Down(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(
            InkFeatures(tester),
            PaintPattern.Paints.Circle(color: custom ? splashColor : state.WithOpacity(0.16)));
        touch.Up();
        tester.PumpAndSettle();

        // hoverColor
        TestGesture hover = tester.CreateGesture(PointerDeviceKind.Mouse);
        hover.AddPointer();
        hover.MoveTo(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(
            InkFeatures(tester),
            PaintPattern.Paints.Rect(color: custom ? hoverColor : state.WithOpacity(0.04)));
        hover.MoveTo(new Offset(0, 50));
        tester.PumpAndSettle();

        // focusColor
        using var scope = new HighlightStrategyScope();
        focusNode.RequestFocus();
        tester.PumpAndSettle();
        PaintAssert.Paints(
            InkFeatures(tester),
            PaintPattern.Paints.Rect(color: custom ? focusColor : state.WithOpacity(0.12)));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void BorderWidthAndColorsForEnabledSelectedAndDisabledStates(bool custom)
    {
        using var tester = new FrameworkDartTester();
        void Check(bool selected, bool enabled, Color customColor)
        {
            tester.PumpWidget(Boilerplate(new ToggleButtons(
                borderColor: custom ? MaterialColors.Green : null,
                selectedBorderColor: custom ? MaterialColors.Lime : null,
                disabledBorderColor: custom ? MaterialColors.Yellow : null,
                borderWidth: custom ? 2.0 : null,
                isSelected: [selected],
                onPressed: enabled ? DoNothing : null,
                children: Texts("First child"))));
            PaintAssert.Paints(Borders(tester).Single(), PaintPattern.Paints
                .Path() // The physical model.
                .Path(
                    style: PaintingStyle.Stroke,
                    color: custom ? customColor : _theme.ColorScheme.OnSurface.WithOpacity(0.12),
                    strokeWidth: custom ? 2.0 : DefaultBorderWidth));
        }

        Check(selected: false, enabled: true, MaterialColors.Green);
        Check(selected: true, enabled: true, MaterialColors.Lime);
        Check(selected: false, enabled: false, MaterialColors.Yellow);
    }

    [Fact]
    public void HeightOfSegmentedControlIsDeterminedByTallestWidget()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Boilerplate(new ToggleButtons(
            isSelected: [false, true, false],
            children:
            [
                new Container(constraints: BoxConstraints.TightFor(height: 100.0)),
                new Container(constraints: BoxConstraints.TightFor(height: 400.0)),
                new Container(constraints: BoxConstraints.TightFor(height: 200.0)),
            ])));
        Assert.All(
            Borders(tester),
            border => Assert.Equal(400.0 + 2 * DefaultBorderWidth, ((RenderBox)border).Size.Height));
    }

    [Fact]
    public void SizesOfToggleButtonsRebuildsWithTheCorrectDimensions()
    {
        using var tester = new FrameworkDartTester();
        void Check(double dimension, double? borderWidth)
        {
            tester.PumpWidget(Boilerplate(new ToggleButtons(
                borderWidth: borderWidth,
                isSelected: [false, true, false],
                children:
                [
                    .. Enumerable.Range(0, 3).Select(_ => new Container(
                        constraints: BoxConstraints.TightFor(width: dimension, height: dimension))),
                ])));
            double border = borderWidth ?? DefaultBorderWidth;
            Assert.Equal(
                [
                    new Size(dimension + border, dimension + 2 * border),
                    new Size(dimension + border, dimension + 2 * border),
                    new Size(dimension + 2 * border, dimension + 2 * border),
                ],
                Borders(tester).Select(renderObject => ((RenderBox)renderObject).Size));
        }

        Check(100.0, null);
        Check(200.0, 5.0);
    }

    [Theory]
    [InlineData(Axis.Horizontal, VerticalDirection.Down)]
    [InlineData(Axis.Vertical, VerticalDirection.Down)]
    [InlineData(Axis.Vertical, VerticalDirection.Up)]
    public void TextBaselineAlignment(Axis direction, VerticalDirection verticalDirection)
    {
        // The upstream expectations are font metrics of the Material 2/3 text themes; here the baselines must
        // coincide, which is what they check.
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Boilerplate(new Row(
            crossAxisAlignment: CrossAxisAlignment.Baseline,
            textBaseline: TextBaseline.Alphabetic,
            children:
            [
                new ToggleButtons(
                    borderWidth: 5.0,
                    direction: direction,
                    verticalDirection: verticalDirection,
                    isSelected: [false],
                    children: [new Text("First child", style: new TextStyle(FontSize: 8.0))]),
                new Text("Text", style: new TextStyle(FontSize: 28.0)),
            ])));
        double Baseline(string text)
        {
            var paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
                of: Find.Text(text),
                matching: Find.ByType<RichText>()));
            return tester.GetTopLeft(Find.Text(text)).Dy + paragraph.GetDryBaseline(
                paragraph.Constraints,
                TextBaseline.Alphabetic)!.Value;
        }

        Assert.Equal(Baseline("Text"), Baseline("First child"), 0.01);
    }

    [Theory]
    [InlineData(TextDirection.Ltr)]
    [InlineData(TextDirection.Rtl)]
    public void DirectionalityTest(TextDirection textDirection)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Material.Material(child: new Directionality(
            textDirection: textDirection,
            child: new Center(child: new ToggleButtons(
                onPressed: DoNothing,
                isSelected: [false, true],
                children: Texts("First child", "Second child"))))));
        double first = tester.GetTopRight(Find.Text("First child")).Dx;
        double second = tester.GetTopRight(Find.Text("Second child")).Dx;
        Assert.Equal(textDirection == TextDirection.Ltr, first < second);
    }

    [Theory]
    [InlineData(Axis.Horizontal, TextDirection.Ltr, VerticalDirection.Down)]
    [InlineData(Axis.Horizontal, TextDirection.Rtl, VerticalDirection.Down)]
    [InlineData(Axis.Vertical, TextDirection.Ltr, VerticalDirection.Down)]
    [InlineData(Axis.Vertical, TextDirection.Ltr, VerticalDirection.Up)]
    public void ProperlyDrawsBordersBasedOnState(
        Axis direction,
        TextDirection textDirection,
        VerticalDirection verticalDirection)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Boilerplate(new Directionality(
            textDirection: textDirection,
            child: new ToggleButtons(
                direction: direction,
                verticalDirection: verticalDirection,
                isSelected: [false, true, false],
                onPressed: DoNothing,
                children: Texts("First child", "Second child", "Third child")))));
        if (direction == Axis.Vertical)
        {
            double[] centers = verticalDirection == VerticalDirection.Down
                ? [251.0, 300.0, 349.0]
                : [349.0, 300.0, 251.0];
            Assert.Equal(new Offset(400.0, centers[0]), tester.GetCenter(Find.Text("First child")));
            Assert.Equal(new Offset(400.0, centers[1]), tester.GetCenter(Find.Text("Second child")));
            Assert.Equal(new Offset(400.0, centers[2]), tester.GetCenter(Find.Text("Third child")));
        }

        List<RenderObject> borders = Borders(tester);
        Assert.Equal(3, borders.Count);
        for (int i = 0; i < 3; i++)
        {
            // The first button paints one path, the others their leading border and the rest.
            Color color = _theme.ColorScheme.OnSurface.WithOpacity(0.12);
            List<CanvasCall> strokes =
            [
                .. PaintRecording.Record(borders[i])
                    .Where(call => call.Method == "drawPath" && call.Style == PaintingStyle.Stroke),
            ];
            Assert.Equal(i == 0 ? 1 : 2, strokes.Count);
            Assert.All(strokes, call =>
            {
                Assert.Equal<Color?>(color, call.Color);
                Assert.Equal(DefaultBorderWidth, call.StrokeWidth);
            });
        }
    }

    [Theory]
    [InlineData(MaterialTapTargetSize.Padded, true, 48.0)]
    [InlineData(MaterialTapTargetSize.ShrinkWrap, true, 34.0)]
    [InlineData(MaterialTapTargetSize.Padded, false, 48.0)]
    [InlineData(MaterialTapTargetSize.ShrinkWrap, false, 34.0)]
    public void TapTargetSizeIsConfigurable(MaterialTapTargetSize tapTargetSize, bool byTheme, double crossSize)
    {
        using var tester = new FrameworkDartTester();
        Size Pump(Axis direction)
        {
            tester.PumpWidget(Boilerplate(
                new ToggleButtons(
                    tapTargetSize: byTheme ? null : tapTargetSize,
                    constraints: new BoxConstraints(MinWidth: 32.0, MinHeight: 32.0),
                    direction: direction,
                    isSelected: [false, true, false],
                    onPressed: DoNothing,
                    children: Texts("1", "2", "3")),
                tapTargetSize: byTheme ? tapTargetSize : null));
            return tester.GetSize(Find.ByType<ToggleButtons>());
        }

        Assert.Equal(crossSize, Pump(Axis.Horizontal).Height);
        Assert.Equal(new Size(crossSize, 100.0), Pump(Axis.Vertical));
    }

    [Fact]
    public void BorderRadiusPaintTestWhenThereIsOnlyOneButton()
    {
        using var tester = new FrameworkDartTester();
        Plumix.UI.Path Pump(BorderRadius radius)
        {
            tester.PumpWidget(Boilerplate(new ToggleButtons(
                borderRadius: radius,
                isSelected: [true],
                onPressed: DoNothing,
                children: Texts("First child"))));
            Assert.Equal(new Offset(400.0, 300.0), tester.GetCenter(Find.Text("First child")));
            RenderObject border = Borders(tester).Single();
            PaintAssert.Paints(border, PaintPattern.Paints
                .Path()
                .Path(
                    style: PaintingStyle.Stroke,
                    color: _theme.ColorScheme.OnSurface.WithOpacity(0.12),
                    strokeWidth: DefaultBorderWidth));
            return PaintRecording.Record(border)
                .Last(call => call.Method == "drawPath" && call.Style == PaintingStyle.Stroke)
                .Path!;
        }

        Plumix.UI.Path rounded = Pump(BorderRadius.Circular(7.0));
        Size size = tester.GetSize(Find.ByType<ToggleButtons>());
        Assert.Equal(Rect.FromLTWH(0.5, 0.5, size.Width - 1.0, size.Height - 1.0), rounded.GetBounds());
        Assert.False(rounded.Contains(new Offset(1.0, 1.0)));

        // A corner with a zero radius on one axis is square.
        Plumix.UI.Path square = Pump(new BorderRadius(
            Radius.Elliptical(0, 10),
            Radius.Elliptical(10, 0),
            Radius.Elliptical(0, 10),
            Radius.Elliptical(10, 0)));
        Assert.True(square.Contains(new Offset(1.0, 1.0)));
    }

    [DebugOnlyFact]
    public void ToggleButtonsImplementsDebugFillProperties()
    {
        var builder = new DiagnosticPropertiesBuilder();
        new ToggleButtons(
            direction: Axis.Vertical,
            verticalDirection: VerticalDirection.Up,
            borderWidth: 3.0,
            color: MaterialColors.Green,
            selectedBorderColor: MaterialColors.Pink,
            disabledColor: MaterialColors.Blue,
            disabledBorderColor: MaterialColors.Yellow,
            borderRadius: BorderRadius.Circular(7.0),
            isSelected: [false, true, false],
            onPressed: DoNothing,
            children: Texts("First child", "Second child", "Third child")).DebugFillProperties(builder);
        Assert.Equal(
            [
                "Buttons are enabled",
                "color",
                "disabledColor",
                "selectedBorderColor",
                "disabledBorderColor",
                "borderRadius",
                "borderWidth",
                "direction",
                "verticalDirection",
            ],
            builder.Properties
                .Where(node => !node.IsFiltered(DiagnosticLevel.Info))
                .Select(node => node.ToString().Split(": ")[0]));
        Assert.Contains(builder.Properties, node => node.ToString() == "borderWidth: 3.0");
    }

    [DebugOnlyFact]
    public void ToggleButtonsChangesMouseCursorWhenTheButtonIsHovered()
    {
        using var tester = new FrameworkDartTester();
        void Pump(MouseCursor? cursor, bool enabled = true) => tester.PumpWidget(Boilerplate(new MouseRegion(
            cursor: SystemMouseCursors.Forbidden,
            child: new ToggleButtons(
                mouseCursor: cursor,
                onPressed: enabled ? DoNothing : null,
                isSelected: [false, true],
                children: Texts("First child", "Second child")))));

        Pump(SystemMouseCursors.Text);
        TestGesture gesture = tester.CreateGesture(PointerDeviceKind.Mouse);
        gesture.AddPointer(tester.GetCenter(Find.Text("First child")));
        tester.Pump();
        MouseCursor? ActiveCursor() =>
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer);
        Assert.Equal(SystemMouseCursors.Text, ActiveCursor());

        Pump(null);
        Assert.Equal(Constants.KIsWeb ? SystemMouseCursors.Click : SystemMouseCursors.Basic, ActiveCursor());

        Pump(null, enabled: false);
        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor());
    }

    [Fact]
    public void ToggleButtonsFocusAndHoverElevationsAreZero()
    {
        using var tester = new FrameworkDartTester();
        using var one = new FocusNode();
        using var two = new FocusNode();
        tester.PumpWidget(Boilerplate(new ToggleButtons(
            isSelected: [true, false],
            onPressed: DoNothing,
            focusNodes: [one, two],
            children: Texts("one", "two"))));
        Assert.Equal(0.0, ButtonMaterial(tester, "one").Elevation);
        Assert.Equal(0.0, ButtonMaterial(tester, "two").Elevation);

        TestGesture hover = tester.CreateGesture(PointerDeviceKind.Mouse);
        hover.AddPointer();
        foreach (string text in new[] { "one", "two" })
        {
            hover.MoveTo(tester.GetCenter(Find.Text(text)));
            tester.PumpAndSettle();
            Assert.Equal(0.0, ButtonMaterial(tester, text).Elevation);
        }

        one.RequestFocus();
        tester.PumpAndSettle();
        Assert.Equal((true, false), (one.HasFocus, two.HasFocus));
        Assert.Equal(0.0, ButtonMaterial(tester, "one").Elevation);
        two.RequestFocus();
        tester.PumpAndSettle();
        Assert.Equal((false, true), (one.HasFocus, two.HasFocus));
        Assert.Equal(0.0, ButtonMaterial(tester, "two").Elevation);
    }

    [Fact]
    public void ToggleButtonsSemantics()
    {
        using var tester = new FrameworkDartTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        tester.PumpWidget(Boilerplate(new ToggleButtons(
            isSelected: [false, true],
            onPressed: DoNothing,
            constraints: BoxConstraints.TightFor(width: 86, height: 32),
            children: [new Icon(Icons.Check), new Icon(Icons.AccessAlarm)])));
        for (int i = 0; i < 2; i++)
        {
            // The constraints do not affect the minimum input padding.
            Assert.Equal(32.0, tester.GetSize(Find.ByType<TextButton>().At(i)).Height);
            ExpectSemantics(tester.GetSemantics(Find.ByType<TextButton>().At(i)), MatchesSemantics(
                isButton: true,
                hasEnabledState: true,
                isEnabled: true,
                hasCheckedState: true,
                isChecked: i == 1,
                isFocusable: true,
                hasTapAction: true,
                hasFocusAction: true,
                size: new Size(i == 0 ? 87.0 : 88.0, 48.0)));
        }

        tester.PumpWidget(Boilerplate(new ToggleButtons(isSelected: [true], children: Texts("X"))));
        ExpectSemantics(tester.GetSemantics(Find.ByType<TextButton>()), MatchesSemantics(
            label: "X",
            isButton: true,
            hasEnabledState: true,
            hasCheckedState: true,
            isChecked: true));
        handle.Dispose();
    }

    [Fact]
    public void ToggleButtonsDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Boilerplate(new Center(child: SizedBox.Shrink(
            child: new ToggleButtons(isSelected: [true], children: Texts("X"))))));
        Assert.Equal(default, tester.GetSize(Find.ByType<ToggleButtons>()));
    }
}
