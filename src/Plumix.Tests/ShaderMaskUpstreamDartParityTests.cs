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

// Dart parity source: flutter/packages/flutter/test/widgets/shader_mask_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ShaderMaskUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Can be constructed")]
    public void CanBeConstructed()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget child = new SizedBox(width: 100.0, height: 100.0);
        tester.PumpWidget(new ShaderMask(shaderCallback: CreateShader, child: child));
    }

    [Fact(DisplayName = "Bounds rect includes offset")]
    public void BoundsRectIncludesOffset()
    {
        using FrameworkDartTester tester = CreateTester();
        Rect shaderBounds = default;
        Shader RecordShaderBounds(Rect bounds)
        {
            shaderBounds = bounds;
            return CreateShader(bounds);
        }

        Widget widget = new Align(child: SizedBox.Square(
            dimension: 400.0,
            child: new ShaderMask(shaderCallback: RecordShaderBounds, child: SizedBox.Square(dimension: 100.0))));
        tester.PumpWidget(widget);

        // The shader bounds rectangle should reflect the position of the centered SizedBox.
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 400.0, 400.0), shaderBounds);
    }

    private static Shader CreateShader(Rect bounds)
    {
        return new LinearGradient(
            begin: Alignment.TopCenter,
            end: Alignment.BottomCenter,
            colors: [new Color(0x00FFFFFF), new Color(0xFFFFFFFF)],
            stops: [0.1, 0.35]).CreateShader(bounds);
    }
}
