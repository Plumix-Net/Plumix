using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/divider_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class DividerUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Material3 - Divider control test")]
    public void Material3DividerControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: new Divider())));
        RenderBox box = tester.FirstRenderObject<RenderBox>(Find.ByType<Divider>());
        Assert.Equal(16.0, box.Size.Height);
        Container container = tester.Widget<Container>(Find.ByType<Container>());
        var decoration = (BoxDecoration)container.Decoration!;
        Assert.Equal(1.0, decoration.Border!.Bottom.Width);
    }

    [Fact(DisplayName = "Material2 - Divider control test")]
    public void Material2DividerControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Center(child: new Divider())));
        RenderBox box = tester.FirstRenderObject<RenderBox>(Find.ByType<Divider>());
        Assert.Equal(16.0, box.Size.Height);
        Container container = tester.Widget<Container>(Find.ByType<Container>());
        var decoration = (BoxDecoration)container.Decoration!;
        Assert.Equal(0.0, decoration.Border!.Bottom.Width);
    }

    [Fact(DisplayName = "Divider custom thickness")]
    public void DividerCustomThickness()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new Divider(thickness: 5.0))));
        Container container = tester.Widget<Container>(Find.ByType<Container>());
        var decoration = (BoxDecoration)container.Decoration!;
        Assert.Equal(5.0, decoration.Border!.Bottom.Width);
    }

    [Fact(DisplayName = "Divider custom radius")]
    public void DividerCustomRadius()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new Divider(radius: BorderRadius.All(Radius.Circular(5))))));
        Container container = tester.Widget<Container>(Find.ByType<Container>());
        var decoration = (BoxDecoration)container.Decoration!;
        BorderRadius borderRadius = decoration.BorderRadius!.Value.Resolve(TextDirection.Ltr);
        Assert.Equal(Radius.Circular(5), borderRadius.BottomLeft);
        Assert.Equal(Radius.Circular(5), borderRadius.BottomRight);
        Assert.Equal(Radius.Circular(5), borderRadius.TopLeft);
        Assert.Equal(Radius.Circular(5), borderRadius.TopRight);
    }

    [Fact(DisplayName = "Horizontal divider custom indentation")]
    public void HorizontalDividerCustomIndentation()
    {
        using FrameworkDartTester tester = CreateTester();
        const double customIndent = 10.0;
        Rect dividerRect = default;
        Rect lineRect = default;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new Divider(indent: customIndent))));
        // The divider line is drawn with a DecoratedBox with a border
        dividerRect = tester.GetRect(Find.ByType<Divider>());
        lineRect = tester.GetRect(Find.ByType<DecoratedBox>());
        Assert.Equal(dividerRect.Left + customIndent, lineRect.Left);
        Assert.Equal(dividerRect.Right, lineRect.Right);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new Divider(endIndent: customIndent))));
        dividerRect = tester.GetRect(Find.ByType<Divider>());
        lineRect = tester.GetRect(Find.ByType<DecoratedBox>());
        Assert.Equal(dividerRect.Left, lineRect.Left);
        Assert.Equal(dividerRect.Right - customIndent, lineRect.Right);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new Divider(indent: customIndent, endIndent: customIndent))));
        dividerRect = tester.GetRect(Find.ByType<Divider>());
        lineRect = tester.GetRect(Find.ByType<DecoratedBox>());
        Assert.Equal(dividerRect.Left + customIndent, lineRect.Left);
        Assert.Equal(dividerRect.Right - customIndent, lineRect.Right);
    }

    [Fact(DisplayName = "Material3 - Vertical Divider Test")]
    public void Material3VerticalDividerTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: new VerticalDivider())));
        RenderBox box = tester.FirstRenderObject<RenderBox>(Find.ByType<VerticalDivider>());
        Assert.Equal(16.0, box.Size.Width);
        Container container = tester.Widget<Container>(Find.ByType<Container>());
        var decoration = (BoxDecoration)container.Decoration!;
        var border = (Border)decoration.Border!;
        Assert.Equal(1.0, border.Left.Width);
    }

    [Fact(DisplayName = "Material2 - Vertical Divider Test")]
    public void Material2VerticalDividerTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Center(child: new VerticalDivider())));
        RenderBox box = tester.FirstRenderObject<RenderBox>(Find.ByType<VerticalDivider>());
        Assert.Equal(16.0, box.Size.Width);
        Container container = tester.Widget<Container>(Find.ByType<Container>());
        var decoration = (BoxDecoration)container.Decoration!;
        var border = (Border)decoration.Border!;
        Assert.Equal(0.0, border.Left.Width);
    }

    [Fact(DisplayName = "Divider custom thickness")]
    public void DividerCustomThickness2()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new VerticalDivider(thickness: 5.0))));
        Container container = tester.Widget<Container>(Find.ByType<Container>());
        var decoration = (BoxDecoration)container.Decoration!;
        var border = (Border)decoration.Border!;
        Assert.Equal(5.0, border.Left.Width);
    }

    [Fact(DisplayName = "Vertical Divider Test 2")]
    public void VerticalDividerTest2()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new SizedBox(
                    height: 24.0,
                    child: new Row(children: [new Text("Hey."), new VerticalDivider()])))));
        RenderBox box = tester.FirstRenderObject<RenderBox>(Find.ByType<VerticalDivider>());
        RenderBox containerBox = tester.FirstRenderObject<RenderBox>(Find.ByType<Container>().Last);

        Assert.Equal(16.0, box.Size.Width);
        Assert.Equal(600.0, containerBox.Size.Height);
        PaintAssert.Paints(Find.ByType<VerticalDivider>(), PaintPattern.Paints.Path(strokeWidth: 0.0));
    }

    [Fact(DisplayName = "Vertical divider custom indentation")]
    public void VerticalDividerCustomIndentation()
    {
        using FrameworkDartTester tester = CreateTester();
        const double customIndent = 10.0;
        Rect dividerRect = default;
        Rect lineRect = default;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new VerticalDivider(indent: customIndent))));
        // The divider line is drawn with a DecoratedBox with a border
        dividerRect = tester.GetRect(Find.ByType<VerticalDivider>());
        lineRect = tester.GetRect(Find.ByType<DecoratedBox>());
        Assert.Equal(dividerRect.Top + customIndent, lineRect.Top);
        Assert.Equal(dividerRect.Bottom, lineRect.Bottom);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new VerticalDivider(endIndent: customIndent))));
        dividerRect = tester.GetRect(Find.ByType<VerticalDivider>());
        lineRect = tester.GetRect(Find.ByType<DecoratedBox>());
        Assert.Equal(dividerRect.Top, lineRect.Top);
        Assert.Equal(dividerRect.Bottom - customIndent, lineRect.Bottom);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new VerticalDivider(indent: customIndent, endIndent: customIndent))));
        dividerRect = tester.GetRect(Find.ByType<VerticalDivider>());
        lineRect = tester.GetRect(Find.ByType<DecoratedBox>());
        Assert.Equal(dividerRect.Top + customIndent, lineRect.Top);
        Assert.Equal(dividerRect.Bottom - customIndent, lineRect.Bottom);
    }

    [Fact(DisplayName = "VerticalDivider custom radius")]
    public void VerticalDividerCustomRadius()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new VerticalDivider(radius: BorderRadius.All(Radius.Circular(5))))));
        Container container = tester.Widget<Container>(Find.ByType<Container>());
        var decoration = (BoxDecoration)container.Decoration!;
        BorderRadius borderRadius = decoration.BorderRadius!.Value.Resolve(TextDirection.Ltr);
        Assert.Equal(Radius.Circular(5), borderRadius.BottomLeft);
        Assert.Equal(Radius.Circular(5), borderRadius.BottomRight);
        Assert.Equal(Radius.Circular(5), borderRadius.TopLeft);
        Assert.Equal(Radius.Circular(5), borderRadius.TopRight);
    }

    // Regression test for https://github.com/flutter/flutter/issues/39533
    [Fact(DisplayName = "createBorderSide does not throw exception with null context")]
    public void CreateBorderSideDoesNotThrowExceptionWithNullContext()
    {
        using FrameworkDartTester tester = CreateTester();
        // Passing a null context used to throw an exception but no longer does.
        Divider.CreateBorderSide(null);
    }

    [Fact(DisplayName = "Divider does not crash at zero area")]
    public void DividerDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox.Shrink(child: new Divider()))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<Divider>()));
    }

    [Fact(DisplayName = "VerticalDivider does not crash at zero area")]
    public void VerticalDividerDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox.Shrink(child: new VerticalDivider()))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<VerticalDivider>()));
    }
}
