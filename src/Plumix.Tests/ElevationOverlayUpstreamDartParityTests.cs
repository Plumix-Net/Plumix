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

// Dart parity source: material_ui/test/elevation_overlay_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ElevationOverlayUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "applySurfaceTint with null surface tint returns given color")]
    public void ApplySurfaceTintWithNullSurfaceTintReturnsGivenColor()
    {
        Color result = ElevationOverlay.ApplySurfaceTint(new Color(0xff888888), null, 42.0);

        Assert.Equal(new Color(0xFF888888), result);
    }

    [Fact(DisplayName = "applySurfaceTint with exact elevation levels uses the right opacity overlay")]
    public void ApplySurfaceTintWithExactElevationLevelsUsesTheRightOpacityOverlay()
    {
        var baseColor = new Color(0xff888888);
        var surfaceTintColor = new Color(0xff44CCFF);

        Color OverlayWithOpacity(double opacity)
        {
            return Color.AlphaBlend(surfaceTintColor.WithOpacity(opacity), baseColor);
        }

        // Based on values from the spec:
        //   https://m3.material.io/styles/color/the-color-system/color-roles
        // Elevation level 0 (0.0) - should have opacity 0.0.
        Assert.Equal(OverlayWithOpacity(0.0), ElevationOverlay.ApplySurfaceTint(baseColor, surfaceTintColor, 0.0));

        // Elevation level 1 (1.0) - should have opacity 0.05.
        Assert.Equal(OverlayWithOpacity(0.05), ElevationOverlay.ApplySurfaceTint(baseColor, surfaceTintColor, 1.0));

        // Elevation level 2 (3.0) - should have opacity 0.08.
        Assert.Equal(OverlayWithOpacity(0.08), ElevationOverlay.ApplySurfaceTint(baseColor, surfaceTintColor, 3.0));

        // Elevation level 3 (6.0) - should have opacity 0.11`.
        Assert.Equal(OverlayWithOpacity(0.11), ElevationOverlay.ApplySurfaceTint(baseColor, surfaceTintColor, 6.0));

        // Elevation level 4 (8.0) - should have opacity 0.12.
        Assert.Equal(OverlayWithOpacity(0.12), ElevationOverlay.ApplySurfaceTint(baseColor, surfaceTintColor, 8.0));

        // Elevation level 5 (12.0) - should have opacity 0.14.
        Assert.Equal(OverlayWithOpacity(0.14), ElevationOverlay.ApplySurfaceTint(baseColor, surfaceTintColor, 12.0));
    }

    [Fact(DisplayName = "applySurfaceTint with elevation lower than level 0 should have no overlay")]
    public void ApplySurfaceTintWithElevationLowerThanLevel0ShouldHaveNoOverlay()
    {
        var baseColor = new Color(0xff888888);
        var surfaceTintColor = new Color(0xff44CCFF);

        Color OverlayWithOpacity(double opacity)
        {
            return Color.AlphaBlend(surfaceTintColor.WithOpacity(opacity), baseColor);
        }

        Assert.Equal(OverlayWithOpacity(0.0), ElevationOverlay.ApplySurfaceTint(baseColor, surfaceTintColor, -42.0));
    }

    [Fact(DisplayName = "applySurfaceTint with elevation higher than level 5 should have no level 5 overlay")]
    public void ApplySurfaceTintWithElevationHigherThanLevel5ShouldHaveNoLevel5Overlay()
    {
        var baseColor = new Color(0xff888888);
        var surfaceTintColor = new Color(0xff44CCFF);

        Color OverlayWithOpacity(double opacity)
        {
            return Color.AlphaBlend(surfaceTintColor.WithOpacity(opacity), baseColor);
        }

        // Elevation level 5 (12.0) - should have opacity 0.14.
        Assert.Equal(OverlayWithOpacity(0.14), ElevationOverlay.ApplySurfaceTint(baseColor, surfaceTintColor, 42.0));
    }

    [Fact(DisplayName = "applySurfaceTint with elevation between two levels should interpolate the opacity")]
    public void ApplySurfaceTintWithElevationBetweenTwoLevelsShouldInterpolateTheOpacity()
    {
        var baseColor = new Color(0xff888888);
        var surfaceTintColor = new Color(0xff44CCFF);

        Color OverlayWithOpacity(double opacity)
        {
            return Color.AlphaBlend(surfaceTintColor.WithOpacity(opacity), baseColor);
        }

        // Elevation between level 4 (8.0) and level 5 (12.0) should be interpolated
        // between the opacities 0.12 and 0.14.
        // One third (0.3): (elevation 9.2) -> (opacity 0.126)
        Assert.Equal(OverlayWithOpacity(0.126), ElevationOverlay.ApplySurfaceTint(baseColor, surfaceTintColor, 9.2));

        // Half way (0.5): (elevation 10.0) -> (opacity 0.13)
        Assert.Equal(OverlayWithOpacity(0.13), ElevationOverlay.ApplySurfaceTint(baseColor, surfaceTintColor, 10.0));

        // Two thirds (0.6): (elevation 10.4) -> (opacity 0.132)
        Assert.Equal(OverlayWithOpacity(0.132), ElevationOverlay.ApplySurfaceTint(baseColor, surfaceTintColor, 10.4));
    }
}
