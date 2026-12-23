using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/rendering/table_border_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TableBorderUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "TableBorder constructor")]
    public void TableBorderConstructor()
    {
        var border1 = new TableBorder(
            left: new BorderSide(),
            right: new BorderSide(color: new Color(0xFF00FF00)),
            verticalInside: new BorderSide());
        Assert.Equal(BorderSide.None, border1.Top);
        Assert.Equal(new BorderSide(color: new Color(0xFF00FF00)), border1.Right);
        Assert.Equal(BorderSide.None, border1.Bottom);
        Assert.Equal(new BorderSide(), border1.Left);
        Assert.Equal(BorderSide.None, border1.HorizontalInside);
        Assert.Equal(new BorderSide(), border1.VerticalInside);
        Assert.Equal(EdgeInsets.Symmetric(horizontal: 1.0), border1.Dimensions);
        Assert.False(border1.IsUniform);
        Assert.Equal(
            new TableBorder(
                left: new BorderSide(width: 2.0),
                right: new BorderSide(width: 2.0, color: new Color(0xFF00FF00)),
                verticalInside: new BorderSide(width: 2.0)),
            border1.Scale(2.0));
    }

    [Fact(DisplayName = "TableBorder.all constructor")]
    public void TableBorderAllConstructor()
    {
        var border2 = TableBorder.All(width: 2.0, color: new Color(0xFF00FFFF));
        Assert.Equal(new BorderSide(width: 2.0, color: new Color(0xFF00FFFF)), border2.Top);
        Assert.Equal(new BorderSide(width: 2.0, color: new Color(0xFF00FFFF)), border2.Right);
        Assert.Equal(new BorderSide(width: 2.0, color: new Color(0xFF00FFFF)), border2.Bottom);
        Assert.Equal(new BorderSide(width: 2.0, color: new Color(0xFF00FFFF)), border2.Left);
        Assert.Equal(new BorderSide(width: 2.0, color: new Color(0xFF00FFFF)), border2.HorizontalInside);
        Assert.Equal(new BorderSide(width: 2.0, color: new Color(0xFF00FFFF)), border2.VerticalInside);
        Assert.Equal(EdgeInsets.Symmetric(horizontal: 2.0, vertical: 2.0), border2.Dimensions);
        Assert.True(border2.IsUniform);
        Assert.Equal(TableBorder.All(color: new Color(0xFF00FFFF)), border2.Scale(0.5));
    }

    [Fact(DisplayName = "TableBorder.symmetric constructor")]
    public void TableBorderSymmetricConstructor()
    {
        var border3 = TableBorder.Symmetric(
            inside: new BorderSide(width: 3.0),
            outside: new BorderSide(color: new Color(0xFFFF0000)));
        Assert.Equal(new BorderSide(color: new Color(0xFFFF0000)), border3.Top);
        Assert.Equal(new BorderSide(color: new Color(0xFFFF0000)), border3.Right);
        Assert.Equal(new BorderSide(color: new Color(0xFFFF0000)), border3.Bottom);
        Assert.Equal(new BorderSide(color: new Color(0xFFFF0000)), border3.Left);
        Assert.Equal(new BorderSide(width: 3.0), border3.HorizontalInside);
        Assert.Equal(new BorderSide(width: 3.0), border3.VerticalInside);
        Assert.Equal(EdgeInsets.Symmetric(horizontal: 1.0, vertical: 1.0), border3.Dimensions);
        Assert.False(border3.IsUniform);
        Assert.Equal(
            TableBorder.Symmetric(outside: new BorderSide(
                width: 0.0,
                color: new Color(0xFFFF0000),
                style: BorderStyle.None)),
            border3.Scale(0.0));
    }

    [Fact(DisplayName = "TableBorder.lerp")]
    public void TableBorderLerp()
    {
        var side1 = new BorderSide(color: new Color(0x00000001));
        var side2 = new BorderSide(width: 2.0, color: new Color(0x00000002));
        var side3 = new BorderSide(width: 3.0, color: new Color(0x00000003));
        var side4 = new BorderSide(width: 4.0, color: new Color(0x00000004));
        var side5 = new BorderSide(width: 5.0, color: new Color(0x00000005));
        var side6 = new BorderSide(width: 6.0, color: new Color(0x00000006));
        var tableA = new TableBorder(
            top: side1,
            right: side2,
            bottom: side3,
            left: side4,
            horizontalInside: side5,
            verticalInside: side6);
        Assert.False(tableA.IsUniform);
        Assert.Equal(EdgeInsets.FromLTRB(4.0, 1.0, 2.0, 3.0), tableA.Dimensions);
        var tableB = new TableBorder(
            top: side1.Scale(2.0),
            right: side2.Scale(2.0),
            bottom: side3.Scale(2.0),
            left: side4.Scale(2.0),
            horizontalInside: side5.Scale(2.0),
            verticalInside: side6.Scale(2.0));
        Assert.False(tableB.IsUniform);
        Assert.Equal(EdgeInsets.FromLTRB(4.0, 1.0, 2.0, 3.0) * 2.0, tableB.Dimensions);
        var tableC = new TableBorder(
            top: side1.Scale(3.0),
            right: side2.Scale(3.0),
            bottom: side3.Scale(3.0),
            left: side4.Scale(3.0),
            horizontalInside: side5.Scale(3.0),
            verticalInside: side6.Scale(3.0));
        Assert.False(tableC.IsUniform);
        Assert.Equal(EdgeInsets.FromLTRB(4.0, 1.0, 2.0, 3.0) * 3.0, tableC.Dimensions);
        Assert.Equal(tableB, TableBorder.Lerp(tableA, tableC, 0.5));
        Assert.Equal(tableC, TableBorder.Lerp(tableA, tableB, 2.0));
        Assert.Equal(tableA, TableBorder.Lerp(tableB, tableC, -1.0));
        Assert.False(TableBorder.Lerp(tableA, tableC, 0.9195)!.IsUniform);
        Assert.Equal(
            EdgeInsets.Lerp(tableA.Dimensions, tableC.Dimensions, 0.9195).ToString(),
            TableBorder.Lerp(tableA, tableC, 0.9195)!.Dimensions.ToString());
    }

    [Fact(DisplayName = "TableBorder.lerp identical a,b")]
    public void TableBorderLerpIdenticalAB()
    {
        Assert.Null(TableBorder.Lerp(null, null, 0.0));
        var border = new TableBorder();
        Assert.True(ReferenceEquals(TableBorder.Lerp(border, border, 0.5), border));
    }

    [Fact(DisplayName = "TableBorder.lerp with nulls")]
    public void TableBorderLerpWithNulls()
    {
        var table2 = TableBorder.All(width: 2.0);
        var table1 = TableBorder.All();
        Assert.Equal(table1, TableBorder.Lerp(table2, null, 0.5));
        Assert.Equal(table1, TableBorder.Lerp(null, table2, 0.5));
        Assert.Null(TableBorder.Lerp(null, null, 0.5));
    }

    [Fact(DisplayName = "TableBorder Object API")]
    public void TableBorderObjectAPI()
    {
        Assert.NotEqual<object>(1.0, new TableBorder());
        Assert.NotEqual(
            new TableBorder(top: new BorderSide(width: 0.0)).GetHashCode(),
            new TableBorder().GetHashCode());
    }

    [Fact(DisplayName = "TableBorder Object API")]
    public void TableBorderObjectAPI2()
    {
        string none = BorderSide.None.ToString();
        string zeroRadius = BorderRadius.Zero.ToString();
        Assert.Equal(
            $"TableBorder({none}, {none}, {none}, {none}, {none}, {none}, {zeroRadius})",
            new TableBorder().ToString());
    }

    [Fact(DisplayName = "TableBorder.all with a borderRadius")]
    public void TableBorderAllWithABorderRadius()
    {
        var tableA = TableBorder.All(borderRadius: BorderRadius.All(Radius.Circular(8.0)));
        Assert.Equal(BorderRadius.All(Radius.Circular(8.0)), tableA.BorderRadius);
    }

    [Fact(DisplayName = "TableBorder outer border uniformity")]
    public void TableBorderOuterBorderUniformity()
    {
        var uniformOuter = new TableBorder(
            top: new BorderSide(width: 2.0),
            right: new BorderSide(width: 2.0),
            bottom: new BorderSide(width: 2.0),
            left: new BorderSide(width: 2.0),
            horizontalInside: new BorderSide(color: new Color(0xFF0000FF)),
            verticalInside: new BorderSide(color: new Color(0xFF0000FF)));

        Assert.False(uniformOuter.IsUniform);

        BorderSide topSide = uniformOuter.Top;
        Assert.Equal(topSide, uniformOuter.Right);
        Assert.Equal(topSide, uniformOuter.Bottom);
        Assert.Equal(topSide, uniformOuter.Left);

        var nonUniformOuter = new TableBorder(
            top: new BorderSide(width: 2.0),
            right: new BorderSide(color: new Color(0xFF00FF00), width: 2.0),
            bottom: new BorderSide(width: 2.0),
            left: new BorderSide(width: 2.0));

        Assert.NotEqual(nonUniformOuter.Top, nonUniformOuter.Right);
    }

    [Fact(DisplayName = "TableBorder with non-uniform widths but uniform colors applies border radius")]
    public void TableBorderWithNonUniformWidthsButUniformColorsAppliesBorderRadius()
    {
        var borderWithRadius = new TableBorder(
            top: new BorderSide(width: 3.0, color: new Color(0xFF0000FF)),
            right: new BorderSide(color: new Color(0xFF0000FF)),
            bottom: new BorderSide(width: 2.0, color: new Color(0xFF0000FF)),
            left: new BorderSide(width: 1.5, color: new Color(0xFF0000FF)),
            borderRadius: BorderRadius.All(Radius.Circular(8.0)));

        Assert.NotEqual(borderWithRadius.Bottom.Width, borderWithRadius.Top.Width);
        Assert.NotEqual(borderWithRadius.Right.Width, borderWithRadius.Left.Width);

        Color topColor = borderWithRadius.Top.Color;
        Assert.Equal(topColor, borderWithRadius.Right.Color);
        Assert.Equal(topColor, borderWithRadius.Bottom.Color);
        Assert.Equal(topColor, borderWithRadius.Left.Color);

        Assert.Equal(BorderRadius.All(Radius.Circular(8.0)), borderWithRadius.BorderRadius);
    }
}
