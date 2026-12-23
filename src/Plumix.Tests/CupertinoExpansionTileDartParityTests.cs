using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/expansion_tile_test.dart (cupertino_ui 1.1.7); the goldens became height and
// chevron checks.

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoExpansionTileDartParityTests : CupertinoDartTestBase
{
    private static readonly TimeSpan ExpansionDuration = TimeSpan.FromMilliseconds(250);
    private static readonly TimeSpan InfinitesimalDuration = TimeSpan.FromMicroseconds(1);

    private ExpansibleController NewController() => Track(new ExpansibleController(), value => value.Dispose());

    private static CupertinoApp Page(Widget child) => new(home: new CupertinoPageScaffold(child: child));

    private void TapAndFinish(string text)
    {
        TapText(text);
        Tester.Pump();
        Tester.Pump(ExpansionDuration + InfinitesimalDuration);
    }

    [Fact(DisplayName = "Toggles expansion on tap")]
    public void TogglesOnTap()
    {
        Tester.PumpWidget(Page(new CupertinoExpansionTile(title: new Text("Title"), child: new Text("Content"))));
        Finds.Nothing(Find.Text("Content"));
        TapText("Title");
        Tester.Pump();
        // Finds the content in the expansion tile and the one in the overlay.
        Finds.NWidgets(Find.Text("Content"), 2);
        TapText("Title");
        Tester.Pump();
        Finds.Nothing(Find.Text("Content"));
    }

    [Fact(DisplayName = "Can be controlled by ExpansibleController")]
    public void ControlledByController()
    {
        ExpansibleController controller = NewController();
        Tester.PumpWidget(Page(new CupertinoExpansionTile(
            controller: controller,
            title: new Text("Title"),
            child: new Text("Content"))));
        Assert.False(controller.IsExpanded);
        Finds.Nothing(Find.Text("Content"));
        controller.Expand();
        Tester.Pump();
        Assert.True(controller.IsExpanded);
        Finds.OneWidget(Find.Text("Content"));
        controller.Collapse();
        Tester.Pump();
        Assert.False(controller.IsExpanded);
        Finds.Nothing(Find.Text("Content"));
    }

    [Fact(DisplayName = "Controller can set the tile to be initially expanded")]
    public void InitiallyExpanded()
    {
        ExpansibleController controller = NewController();
        Tester.PumpWidget(Page(new CupertinoExpansionTile(
            controller: controller,
            title: new Text("Title"),
            child: new Text("Content"))));
        controller.Expand();
        Tester.Pump();
        Assert.True(controller.IsExpanded);
        Finds.OneWidget(Find.Text("Content"));
        TapText("Title");
        Tester.Pump();
        Assert.False(controller.IsExpanded);
        Finds.Nothing(Find.Text("Content"));
    }

    [Fact(DisplayName = "Nested expansion tile")]
    public void Nested()
    {
        Tester.PumpWidget(Page(new CupertinoExpansionTile(
            title: new Text("Outer"),
            child: new CupertinoExpansionTile(title: new Text("Inner"), child: new Text("Content")))));
        Finds.Nothing(Find.Text("Content"));
        (string Title, bool Content)[] taps = [("Outer", false), ("Inner", true), ("Inner", false), ("Outer", false)];
        foreach ((string title, bool content) in taps)
        {
            TapAndFinish(title);
            if (content)
            {
                Finds.OneWidget(Find.Text("Content"));
            }
            else
            {
                Finds.Nothing(Find.Text("Content"));
            }
        }
    }

    [Theory(DisplayName = "Default expansion animation and icon rotation / Expansion animation in scroll mode")]
    [InlineData(ExpansionTileTransitionMode.Fade)]
    [InlineData(ExpansionTileTransitionMode.Scroll)]
    public void ExpansionAnimation(ExpansionTileTransitionMode mode)
    {
        Tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoExpansionTile(
            title: new Text("Title"),
            transitionMode: mode,
            child: new SizedBox(height: 50, child: new ColoredBox(new Color(0xFFFF0000)))))));
        Finder tile = Find.ByType<CupertinoExpansionTile>();
        double collapsed = Tester.GetSize(tile).Height;

        TapText("Title");
        Tester.Pump();
        Tester.Pump(ExpansionDuration / 2);
        Assert.InRange(Tester.GetSize(tile).Height, collapsed + 1, collapsed + 49);
        Tester.PumpAndSettle();
        Close(collapsed + 50, Tester.GetSize(tile).Height);

        TapText("Title");
        Tester.Pump();
        Tester.Pump(ExpansionDuration / 2);
        Assert.InRange(Tester.GetSize(tile).Height, collapsed + 1, collapsed + 49);
        Tester.PumpAndSettle();
        Close(collapsed, Tester.GetSize(tile).Height);
    }

    [Theory(DisplayName = "Nested CupertinoListTile Semantics / Semantics with the onTapHint is an ancestor of "
        + "CupertinoListTile / Semantics hint for iOS and macOS")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void SemanticsHints(TargetPlatform platform)
    {
        SetPlatform(platform);
        ExpansibleController controller = NewController();
        CupertinoLocalizations localizations = new DefaultCupertinoLocalizations();
        Tester.PumpWidget(new CupertinoApp(home: new Column(children:
        [
            new CupertinoExpansionTile(
                title: new Text("First Expansion Tile"),
                child: new SizedBox(width: 100, height: 100)),
            new CupertinoExpansionTile(
                controller: controller,
                title: new Text("Second Expansion Tile"),
                child: new SizedBox(width: 100, height: 100)),
        ])));
        controller.Expand();
        Tester.PumpAndSettle();

        List<Element> tiles = Tester.ElementList(Find.ByType<CupertinoListTile>()).ToList();
        Assert.Equal(2, tiles.Count);
        bool isApple = platform is TargetPlatform.IOS or TargetPlatform.MacOS;
        (string Label, string TapHint, string AppleHint)[] expected =
        [
            (
                "First Expansion Tile",
                localizations.ExpansionTileCollapsedTapHint,
                $"{localizations.ExpandedHint}\n {localizations.ExpansionTileCollapsedHint}"),
            (
                "Second Expansion Tile",
                localizations.ExpansionTileExpandedTapHint,
                $"{localizations.CollapsedHint}\n {localizations.ExpansionTileExpandedHint}"),
        ];
        for (int i = 0; i < tiles.Count; i++)
        {
            SemanticsNode node = Tester.GetSemantics(Find.ByWidget(tiles[i].Widget));
            SemanticsData data = node.GetSemanticsData();
            Assert.Equal(expected[i].Label, data.Label);
            Assert.True(data.HasAction(SemanticsActions.Tap));
            Assert.Equal(expected[i].TapHint, node.HintOverrides?.OnTapHint);
            Assert.Equal(isApple ? expected[i].AppleHint : "", data.Hint);
        }
    }
}
