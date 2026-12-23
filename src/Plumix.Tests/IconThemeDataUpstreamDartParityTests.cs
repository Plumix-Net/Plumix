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

// Dart parity source: flutter/packages/flutter/test/widgets/icon_theme_data_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class IconThemeDataUpstreamDartParityTests : UpstreamDartTestBase
{
    private IconThemeData _data = new IconThemeData(
        Size: 16.0,
        Fill: 0.5,
        Weight: 600.0,
        Grade: 25.0,
        OpticalSize: 45.0,
        Color: new Color(0xFFFFFFFF),
        Opacity: 1.0,
        Shadows: [new Shadow(color: new Color(0xFFFFFFFF), blurRadius: 1.0, offset: new Offset(1.0, 1.0))]);

    [Fact(DisplayName = "IconThemeData lerp with first null")]
    public void WithFirstNull()
    {
        IconThemeData lerped = IconThemeData.Lerp(null, _data, 0.25);

        Assert.Equal(4.0, lerped.Size);
        Assert.Equal(0.125, lerped.Fill);
        Assert.Equal(150.0, lerped.Weight);
        Assert.Equal(6.25, lerped.Grade);
        Assert.Equal(11.25, lerped.OpticalSize);
        AssertSameColor(new Color(0x40FFFFFF), lerped.Color);
        Assert.Equal(0.25, lerped.Opacity);
        Assert.Equal(
            (Shadow[])[new Shadow(color: new Color(0xFFFFFFFF), blurRadius: 0.25, offset: new Offset(0.25, 0.25))],
            lerped.Shadows);
    }

    [Fact(DisplayName = "IconThemeData lerp IconThemeData lerp special cases")]
    public void IconThemeDataLerpSpecialCases()
    {
        Assert.Equal(new IconThemeData(), IconThemeData.Lerp(null, null, 0.0));
        var data = new IconThemeData();
        Assert.True(ReferenceEquals(IconThemeData.Lerp(data, data, 0.5), data));
    }

    [Fact(DisplayName = "IconThemeData lerp with second null")]
    public void WithSecondNull()
    {
        IconThemeData lerped = IconThemeData.Lerp(_data, null, 0.25);

        Assert.Equal(12.0, lerped.Size);
        Assert.Equal(0.375, lerped.Fill);
        Assert.Equal(450.0, lerped.Weight);
        Assert.Equal(18.75, lerped.Grade);
        Assert.Equal(33.75, lerped.OpticalSize);
        AssertSameColor(new Color(0xBFFFFFFF), lerped.Color);
        Assert.Equal(0.75, lerped.Opacity);
        Assert.Equal(
            (Shadow[])[new Shadow(color: new Color(0xFFFFFFFF), blurRadius: 0.75, offset: new Offset(0.75, 0.75))],
            lerped.Shadows);
    }

    [Fact(DisplayName = "IconThemeData lerp with both null")]
    public void WithBothNull()
    {
        IconThemeData lerped = IconThemeData.Lerp(null, null, 0.25);

        Assert.Null(lerped.Size);
        Assert.Null(lerped.Fill);
        Assert.Null(lerped.Weight);
        Assert.Null(lerped.Grade);
        Assert.Null(lerped.OpticalSize);
        Assert.Null(lerped.Color);
        Assert.Null(lerped.Opacity);
        Assert.Null(lerped.Shadows);
    }

    [DebugOnlyFact(DisplayName = "Throws if given invalid values")]
    public void ThrowsIfGivenInvalidValues()
    {
        Assert.ThrowsAny<AssertionError>(() => new IconThemeData(Fill: -0.1));
        Assert.ThrowsAny<AssertionError>(() => new IconThemeData(Fill: 1.1));
        Assert.ThrowsAny<AssertionError>(() => new IconThemeData(Weight: -0.1));
        Assert.ThrowsAny<AssertionError>(() => new IconThemeData(Weight: 0.0));
        Assert.ThrowsAny<AssertionError>(() => new IconThemeData(OpticalSize: -0.1));
        Assert.ThrowsAny<AssertionError>(() => new IconThemeData(OpticalSize: 0.0));
    }
}
