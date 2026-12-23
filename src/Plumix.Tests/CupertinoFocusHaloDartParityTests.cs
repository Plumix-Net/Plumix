using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/cupertino_focus_halo_test.dart (cupertino_ui 1.1.7): the traversal and
// zero-area cases; the programmatic focus cases are in CupertinoFocusHaloTests.

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoFocusHaloDartParityTests : CupertinoDartTestBase
{
    private bool HasBorder(Key groupKey)
    {
        DecoratedBox box = Tester.Widget<DecoratedBox>(
            Find.Descendant(of: Find.ByKey(groupKey), matching: Find.ByType<DecoratedBox>()));
        var shape = Assert.IsType<RoundedRectangleBorder>(Assert.IsType<ShapeDecoration>(box.Decoration).Shape);
        return shape.Side != BorderSide.None;
    }

    [Fact(DisplayName = "CupertinoTraversalGroup appearance changes correctly with default focus color when focus "
        + "is traversed")]
    public void FollowsTraversal()
    {
        AlwaysShowFocusHighlights();
        var group1 = new UniqueKey();
        var group2 = new UniqueKey();
        Widget Box() => new Focus(focusNode: NewFocusNode(), child: new SizedBox(width: 100, height: 100));
        Tester.PumpWidget(new CupertinoApp(home: new Column(children:
        [
            CupertinoFocusHalo.WithRect(key: group1, child: new Column(children: [Box(), Box()])),
            CupertinoFocusHalo.WithRect(key: group2, child: Box()),
        ])));
        Assert.False(HasBorder(group1));
        Assert.False(HasBorder(group2));
        foreach (bool first in new[] { true, true, false })
        {
            Tester.SendKeyEvent(LogicalKeyboardKey.Tab);
            Tester.PumpAndSettle();
            Assert.Equal(first, HasBorder(group1));
            Assert.Equal(!first, HasBorder(group2));
        }
    }

    [Fact(DisplayName = "CupertinoFocusHalo does not crash at zero area")]
    public void ZeroArea()
    {
        FocusNode focusNode = NewFocusNode();
        Tester.PumpWidget(new CupertinoApp(home: new Center(child: SizedBox.Shrink(
            child: CupertinoFocusHalo.WithRect(new Focus(focusNode: focusNode, child: new Text("X")))))));
        focusNode.RequestFocus();
        Tester.PumpAndSettle();
        Assert.Equal(Size.Zero, Tester.GetSize(Find.ByType<CupertinoFocusHalo>()));
    }
}
