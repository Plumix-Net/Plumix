using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartMatchers;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/toggle_buttons_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ToggleButtonsUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Default BoxConstraints")]
    public void DefaultBoxConstraints()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(Boilerplate(child: new ToggleButtons(
            isSelected: [false, false, false],
            onPressed: _ => { },
            children: [new Icon(Icons.Check), new Icon(Icons.AccessAlarm), new Icon(Icons.Cake)])));

        Rect firstRect = tester.GetRect(Find.ByType<TextButton>().At(0));
        Assert.Equal(48.0, firstRect.Width);
        Assert.Equal(48.0, firstRect.Height);
        Rect secondRect = tester.GetRect(Find.ByType<TextButton>().At(1));
        Assert.Equal(48.0, secondRect.Width);
        Assert.Equal(48.0, secondRect.Height);
        Rect thirdRect = tester.GetRect(Find.ByType<TextButton>().At(2));
        Assert.Equal(48.0, thirdRect.Width);
        Assert.Equal(48.0, thirdRect.Height);
    }

    [Fact(DisplayName = "Custom BoxConstraints")]
    public void CustomBoxConstraints()
    {
        using FrameworkDartTester tester = CreateTester();
        // Test for minimum constraints
        tester.PumpWidget(Boilerplate(child: new ToggleButtons(
            constraints: new BoxConstraints(MinWidth: 50.0, MinHeight: 60.0),
            isSelected: [false, false, false],
            onPressed: _ => { },
            children: [new Icon(Icons.Check), new Icon(Icons.AccessAlarm), new Icon(Icons.Cake)])));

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
        tester.PumpWidget(Boilerplate(child: new ToggleButtons(
            tapTargetSize: MaterialTapTargetSize.ShrinkWrap,
            constraints: new BoxConstraints(MaxWidth: 20.0, MaxHeight: 10.0),
            isSelected: [false, false, false],
            onPressed: _ => { },
            children: [new Icon(Icons.Check), new Icon(Icons.AccessAlarm), new Icon(Icons.Cake)])));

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

    [Fact(DisplayName = "Custom button fillColor - Non WidgetState")]
    public void CustomButtonFillColorNonWidgetState()
    {
        using FrameworkDartTester tester = CreateTester();
        Material.Material ButtonColor(string text)
        {
            return tester.Widget<Material.Material>(Find.Descendant(
                of: Find.ByType<TextButton>(),
                matching: Find.WidgetWithText<Material.Material>(text)));
        }

        var theme = new ThemeData();
        Color selectedFillColor = MaterialColors.Yellow;

        tester.PumpWidget(Boilerplate(child: new ToggleButtons(
            fillColor: selectedFillColor,
            isSelected: [false, true],
            onPressed: _ => { },
            children: [new Text("First child"), new Text("Second child")])));

        tester.PumpAndSettle();

        Assert.Equal(theme.ColorScheme.Surface.WithOpacity(0.0), ButtonColor("First child").Color);
        Assert.Equal(selectedFillColor, ButtonColor("Second child").Color);

        tester.PumpWidget(Boilerplate(child: new ToggleButtons(
            fillColor: selectedFillColor,
            isSelected: [false, true],
            children: [new Text("First child"), new Text("Second child")])));

        tester.PumpAndSettle();

        Assert.Equal(theme.ColorScheme.Surface.WithOpacity(0.0), ButtonColor("First child").Color);
        Assert.Equal(theme.ColorScheme.Surface.WithOpacity(0.0), ButtonColor("Second child").Color);
    }

    [Fact(DisplayName = "Material2 - ToggleButtons text baseline alignment")]
    public void Material2ToggleButtonsTextBaselineAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        // The font size must be a multiple of 4 until
        // https://github.com/flutter/flutter/issues/122066 is resolved.
        tester.PumpWidget(Boilerplate(
            theme: new ThemeData(useMaterial3: false),
            child: new Row(
                crossAxisAlignment: CrossAxisAlignment.Baseline,
                textBaseline: TextBaseline.Alphabetic,
                children: [
                    new ToggleButtons(
                        borderWidth: 5.0,
                        isSelected: [false, true],
                        children: [
                            new Text("First child", style: new TextStyle(FontFamily: "FlutterTest", FontSize: 8.0)),
                            new Text("Second child", style: new TextStyle(FontFamily: "FlutterTest", FontSize: 8.0))
                        ]),
                    new ElevatedButton(
                        onPressed: null,
                        style: ElevatedButton.StyleFrom(textStyle: new TextStyle(
                            FontFamily: "FlutterTest",
                            FontSize: 20.0)),
                        child: new Text("Elevated Button")),
                    new Text("Text", style: new TextStyle(FontFamily: "FlutterTest", FontSize: 28.0))
                ])));

        // The test font extends 0.25 * fontSize below the baseline.
        // So the three row elements line up like this:
        //
        //  ToggleButton  MaterialButton  Text
        //  ------------------------------------   baseline
        //  2.0           5.0             7.0      space below the baseline = 0.25 * fontSize
        //  ------------------------------------   widget text dy values
        double firstToggleButtonDy = tester.GetBottomLeft(Find.Text("First child")).Dy;
        double secondToggleButtonDy = tester.GetBottomLeft(Find.Text("Second child")).Dy;
        double elevatedButtonDy = tester.GetBottomLeft(Find.Text("Elevated Button")).Dy;
        double textDy = tester.GetBottomLeft(Find.Text("Text")).Dy;

        Assert.Equal(secondToggleButtonDy, firstToggleButtonDy);
        Assert.Equal(elevatedButtonDy - 3.0, firstToggleButtonDy);
        Assert.Equal(textDy - 5.0, firstToggleButtonDy);
    }

    [Fact(DisplayName = "Material3 - ToggleButtons text baseline alignment")]
    public void Material3ToggleButtonsTextBaselineAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        // The point size of the fonts must be a multiple of 4 until
        // https://github.com/flutter/flutter/issues/122066 is resolved.
        tester.PumpWidget(Boilerplate(child: new Row(
            crossAxisAlignment: CrossAxisAlignment.Baseline,
            textBaseline: TextBaseline.Alphabetic,
            children: [
                new ToggleButtons(
                    borderWidth: 5.0,
                    isSelected: [false, true],
                    children: [
                        new Text("First child", style: new TextStyle(FontFamily: "FlutterTest", FontSize: 8.0)),
                        new Text("Second child", style: new TextStyle(FontFamily: "FlutterTest", FontSize: 8.0))
                    ]),
                new ElevatedButton(
                    onPressed: null,
                    style: ElevatedButton.StyleFrom(textStyle: new TextStyle(
                        FontFamily: "FlutterTest",
                        FontSize: 20.0)),
                    child: new Text("Elevated Button")),
                new Text("Text", style: new TextStyle(FontFamily: "FlutterTest", FontSize: 28.0))
            ])));

        // The test font extends 0.25 * fontSize below the baseline.
        // So the three row elements line up like this:
        //
        //  ToggleButton  MaterialButton  Text
        //  ------------------------------------   baseline
        //  2.0           5.0             7.0      space below the baseline = 0.25 * fontSize
        //  ------------------------------------   widget text dy values
        double firstToggleButtonDy = tester.GetBottomLeft(Find.Text("First child")).Dy;
        double secondToggleButtonDy = tester.GetBottomLeft(Find.Text("Second child")).Dy;
        double elevatedButtonDy = tester.GetBottomLeft(Find.Text("Elevated Button")).Dy;
        double textDy = tester.GetBottomLeft(Find.Text("Text")).Dy;

        Assert.Equal(secondToggleButtonDy, firstToggleButtonDy);
        Near(elevatedButtonDy - 1.7, firstToggleButtonDy, 0.1);
        Near(textDy - 9.7, firstToggleButtonDy, 0.1);
    }

    [Fact(DisplayName = "VerticalDirection test when direction is vertical.")]
    public void VerticalDirectionTestWhenDirectionIsVertical()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(Boilerplate(child: new ToggleButtons(
            direction: Axis.Vertical,
            verticalDirection: VerticalDirection.Up,
            isSelected: [false, true, false],
            onPressed: _ => { },
            children: [new Text("First child"), new Text("Second child"), new Text("Third child")])));

        // The children should be laid out along vertical and the last child at top.
        Assert.Equal(new Offset(400.0, 251.0), tester.GetCenter(Find.Text("Third child")));
        Assert.Equal(new Offset(400.0, 300.0), tester.GetCenter(Find.Text("Second child")));
        Assert.Equal(new Offset(400.0, 349.0), tester.GetCenter(Find.Text("First child")));
    }

    [Fact(DisplayName = "Toggle buttons height matches MaterialTapTargetSize.padded height")]
    public void ToggleButtonsHeightMatchesMaterialTapTargetSizePaddedHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(Boilerplate(child: new ToggleButtons(
            isSelected: [false, false, false],
            onPressed: _ => { },
            children: [new Icon(Icons.Check), new Icon(Icons.AccessAlarm), new Icon(Icons.Cake)])));

        Rect firstRect = tester.GetRect(Find.ByType<TextButton>().At(0));
        Assert.Equal(48.0, firstRect.Height);
        Rect secondRect = tester.GetRect(Find.ByType<TextButton>().At(1));
        Assert.Equal(48.0, secondRect.Height);
        Rect thirdRect = tester.GetRect(Find.ByType<TextButton>().At(2));
        Assert.Equal(48.0, thirdRect.Height);
    }

    [Fact(DisplayName = "Toggle buttons constraints size does not affect minimum input padding")]
    public void ToggleButtonsConstraintsSizeDoesNotAffectMinimumInputPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/97302
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(Boilerplate(child: new ToggleButtons(
            isSelected: [false, false, false],
            onPressed: _ => { },
            constraints: BoxConstraints.TightFor(width: 86, height: 32),
            children: [new Icon(Icons.Check), new Icon(Icons.AccessAlarm), new Icon(Icons.Cake)])));

        // Button's height is constrained to `32.0`.
        Rect firstRect = tester.GetRect(Find.ByType<TextButton>().At(0));
        Assert.Equal(32.0, firstRect.Height);
        Rect secondRect = tester.GetRect(Find.ByType<TextButton>().At(1));
        Assert.Equal(32.0, secondRect.Height);
        Rect thirdRect = tester.GetRect(Find.ByType<TextButton>().At(2));
        Assert.Equal(32.0, thirdRect.Height);

        // While button's height is constrained to `32.0`, semantic node height
        // should remain `48.0`, matching `MaterialTapTargetSize.padded` height (default).
        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                new TestSemantics(
                    flags: SemanticsFlags.IsButton
                    | SemanticsFlags.IsEnabled
                    | SemanticsFlags.HasEnabledState
                    | SemanticsFlags.HasCheckedState
                    | SemanticsFlags.IsFocusable,
                    actions: SemanticsActions.Tap | SemanticsActions.Focus,
                    rect: Rect.FromLTRB(0.0, 0.0, 87.0, 48.0)),
                new TestSemantics(
                    flags: SemanticsFlags.IsButton
                    | SemanticsFlags.IsEnabled
                    | SemanticsFlags.HasEnabledState
                    | SemanticsFlags.HasCheckedState
                    | SemanticsFlags.IsFocusable,
                    actions: SemanticsActions.Tap | SemanticsActions.Focus,
                    rect: Rect.FromLTRB(0.0, 0.0, 88.0, 48.0)),
                new TestSemantics(
                    flags: SemanticsFlags.IsButton
                    | SemanticsFlags.IsEnabled
                    | SemanticsFlags.HasEnabledState
                    | SemanticsFlags.HasCheckedState
                    | SemanticsFlags.IsFocusable,
                    actions: SemanticsActions.Tap | SemanticsActions.Focus,
                    rect: Rect.FromLTRB(0.0, 0.0, 88.0, 48.0))
            ]),
            ignoreId: true,
            ignoreRect: true,
            ignoreTransform: true);

        semantics.Dispose();
    }

    private static Widget Boilerplate(
        Widget child,
        ThemeData? theme = null,
        MaterialTapTargetSize? tapTargetSize = null)
    {
        return new Theme(
            data: theme ?? new ThemeData(materialTapTargetSize: tapTargetSize),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new Material.Material(child: child))));
    }
}
