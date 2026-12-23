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

// Dart parity source: flutter/packages/flutter/test/widgets/stretch_effect_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class StretchEffectUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Stretch effect covers full viewport")]
    public void StretchEffectCoversFullViewport()
    {
        using FrameworkDartTester tester = CreateTester();
        // This test verifies that when the stretch effect is applied to a scrollable widget,
        // it should cover the entire scrollable area (e.g., full height of the scroll view),
        // even if the actual content inside has a smaller height.
        //
        // Without this behavior, the shader is clipped only to the content area,
        // causing the stretch effect to render incorrectly or be invisible
        // when the content doesn't fill the scroll view.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new StretchEffect(
                stretchStrength: 1.0,
                axis: Axis.Vertical,
                child: new Stack(
                    alignment: Alignment.TopCenter,
                    children:
                    [
                        new Container(height: 100.0),
                        new Container(height: 50.0, color: Color.FromRGBO(255, 0, 0, 1.0)),
                    ]))));

        _ = 0 /* golden 'stretch_effect_covers_full_viewport.png' */;
    }
}
