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

// Dart parity source: flutter/packages/flutter/test/rendering/paint_error_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class PaintErrorUpstreamDartParityTests : UpstreamDartTestBase
{
    [DebugOnlyFact(DisplayName = "reentrant paint error")]
    public void ReentrantPaintError()
    {
        FlutterErrorDetails errorDetails = null!;
        RenderBox root = new TestReentrantPaintingErrorRenderBox();
        Layout(root, onErrors: () => errorDetails = TestRenderingFlutterBinding.Instance.TakeFlutterErrorDetails()!);
        PumpFrame(phase: EnginePhase.Paint);

        Assert.NotNull(errorDetails);
        Assert.NotNull(errorDetails.Stack);
        // Check the ErrorDetails without the stack trace
        List<string> lines = errorDetails.ToString().Split("\n").ToList();
        // The lines in the middle of the error message contain the stack trace
        // which will change depending on where the test is run.
        Assert.True(lines.Count > 12);
        Assert.Equal(
            "══╡ EXCEPTION CAUGHT BY RENDERING LIBRARY "
                + "╞══════════════════════\n"
                + "The following assertion was thrown during paint():\n"
                + "Tried to paint a RenderObject reentrantly.\n"
                + "The following RenderObject was already being painted when it was painted again:\n"
                + "  TestReentrantPaintingErrorRenderBox#00000:\n"
                + "  parentData: <none>\n"
                + "  constraints: BoxConstraints(w=800.0, h=600.0)\n"
                + "  size: Size(100.0, 100.0)\n"
                + "Since this typically indicates an infinite recursion, it is\n"
                + "disallowed.\n"
                + "\n"
                + "When the exception was thrown, this was the stack:",
            FrameworkDartTester.IgnoringHashCodes(string.Join("\n", lines.Take(12))));

        Assert.Equal(
            "The following RenderObject was being processed when the exception was fired:\n"
                + "  TestReentrantPaintingErrorRenderBox#00000:\n"
                + "  parentData: <none>\n"
                + "  constraints: BoxConstraints(w=800.0, h=600.0)\n"
                + "  size: Size(100.0, 100.0)\n"
                + "This RenderObject has no descendants.\n"
                + "════════════════════════════════"
                + "════════════════"
                + "═════════════════\n",
            FrameworkDartTester.IgnoringHashCodes(string.Join("\n", lines.GetRange(lines.Count - 8, 8))));
    }

    [DebugOnlyFact(DisplayName = "needsCompositingBitsUpdate paint error")]
    public void NeedsCompositingBitsUpdatePaintError()
    {
        FlutterError flutterError = null!;
        RenderBox root = new RenderRepaintBoundary(child: new RenderSizedBox(new Size(100.0, 100.0)));
        try
        {
            Layout(root);
            PaintingContext.RepaintCompositedChild(root, debugAlsoPaintedParent: true);
        }
        catch (FlutterError exception)
        {
            flutterError = exception;
        }

        Assert.NotNull(flutterError);
        // The lines in the middle of the error message contain the stack trace
        // which will change depending on where the test is run.
        Assert.Equal(
            "FlutterError\n"
                + "   Tried to paint a RenderObject before its compositing bits were\n"
                + "   updated.\n"
                + "   The following RenderObject was marked as having dirty compositing bits at the time that it "
                + "was painted:\n"
                + "     RenderRepaintBoundary#00000 NEEDS-PAINT NEEDS-COMPOSITING-BITS-UPDATE:\n"
                + "     needs compositing\n"
                + "     parentData: <none>\n"
                + "     constraints: BoxConstraints(w=800.0, h=600.0)\n"
                + "     layer: OffsetLayer#00000 DETACHED\n"
                + "     size: Size(800.0, 600.0)\n"
                + "     metrics: 0.0% useful (1 bad vs 0 good)\n"
                + "     diagnosis: insufficient data to draw conclusion (less than five\n"
                + "       repaints)\n"
                + "   A RenderObject that still has dirty compositing bits cannot be\n"
                + "   painted because this indicates that the tree has not yet been\n"
                + "   properly configured for creating the layer tree.\n"
                + "   This usually indicates an error in the Plumix framework itself.\n",
            FrameworkDartTester.IgnoringHashCodes(flutterError.ToStringDeep()));
        Assert.Equal(
            "This usually indicates an error in the Plumix framework itself.",
            flutterError.Diagnostics.Single(node => node.Level == DiagnosticLevel.Hint).ToString());
    }

    private sealed class TestReentrantPaintingErrorRenderBox : RenderBox
    {
        public override void Paint(PaintingContext context, Offset offset)
        {
            // Cause a reentrant painting bug that would show up as a stack overflow if
            // it was not for debugging checks in RenderObject.
            context.PaintChild(this, offset);
        }

        protected override void PerformLayout()
        {
            Size = new Size(100.0, 100.0);
        }
    }
}
