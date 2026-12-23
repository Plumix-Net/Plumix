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

// Dart parity source: flutter/packages/flutter/test/widgets/list_view_semantics_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ListViewSemanticsUpstreamDartParityTests : UpstreamDartTestBase
{
    private const int ItemCount = 10;

    private const double ItemHeight = 150.0;

    [Fact(DisplayName = "Available semantic scroll actions forward vertical")]
    public void ForwardVertical()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var controller = new ScrollController();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: ListView.Builder(
                controller: controller,
                itemCount: ItemCount,
                itemBuilder: (context, index) => new SizedBox(height: ItemHeight, child: new Text($"Tile {index}")))));

        semantics.ExpectIncludesNodeWith(actions: SemanticsActions.ScrollUp | SemanticsActions.ScrollToOffset);

        // Jump to the end.
        controller.JumpTo(ItemCount * ItemHeight);
        tester.PumpAndSettle();
        semantics.ExpectIncludesNodeWith(actions: SemanticsActions.ScrollDown | SemanticsActions.ScrollToOffset);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Available semantic scroll actions reverse vertical")]
    public void ReverseVertical()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var controller = new ScrollController();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: ListView.Builder(
                reverse: true,
                controller: controller,
                itemCount: ItemCount,
                itemBuilder: (context, index) => new SizedBox(height: ItemHeight, child: new Text($"Tile {index}")))));

        semantics.ExpectIncludesNodeWith(actions: SemanticsActions.ScrollDown | SemanticsActions.ScrollToOffset);

        // Jump to the end.
        controller.JumpTo(ItemCount * ItemHeight);
        tester.PumpAndSettle();
        semantics.ExpectIncludesNodeWith(actions: SemanticsActions.ScrollUp | SemanticsActions.ScrollToOffset);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Available semantic scroll actions forward horizontal")]
    public void ForwardHorizontal()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var controller = new ScrollController();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: ListView.Builder(
                scrollDirection: Axis.Horizontal,
                controller: controller,
                itemCount: ItemCount,
                itemBuilder: (context, index) => new SizedBox(height: ItemHeight, child: new Text($"Tile {index}")))));

        semantics.ExpectIncludesNodeWith(actions: SemanticsActions.ScrollLeft | SemanticsActions.ScrollToOffset);

        // Jump to the end.
        controller.JumpTo(ItemCount * ItemHeight);
        tester.PumpAndSettle();
        semantics.ExpectIncludesNodeWith(actions: SemanticsActions.ScrollRight | SemanticsActions.ScrollToOffset);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Available semantic scroll actions reverse horizontal")]
    public void ReverseHorizontal()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var controller = new ScrollController();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: ListView.Builder(
                scrollDirection: Axis.Horizontal,
                reverse: true,
                controller: controller,
                itemCount: ItemCount,
                itemBuilder: (context, index) => new SizedBox(height: ItemHeight, child: new Text($"Tile {index}")))));

        semantics.ExpectIncludesNodeWith(actions: SemanticsActions.ScrollRight | SemanticsActions.ScrollToOffset);

        // Jump to the end.
        controller.JumpTo(ItemCount * ItemHeight);
        tester.PumpAndSettle();
        semantics.ExpectIncludesNodeWith(actions: SemanticsActions.ScrollLeft | SemanticsActions.ScrollToOffset);

        semantics.Dispose();
    }
}
