using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/list_tile_test.dart (cupertino_ui 1.1.7): the interaction and overflow cases;
// slots, colors, layout and semantics are in CupertinoListTileTests.

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoListTileDartParityTests : CupertinoDartTestBase
{
    private static readonly Color BackgroundColor = CupertinoColors.SystemBlue;
    private static readonly Color BackgroundColorActivated = CupertinoColors.SystemRed;

    private static Finder Tile => Find.ByType<CupertinoListTile>();

    private Color? TileColor =>
        Tester.Widget<ColoredBox>(Find.Descendant(of: Tile, matching: Find.ByType<ColoredBox>())).Color;

    [Theory(DisplayName = "(does not) change(s) backgroundColor when tapped if onTap is (not) provided")]
    [InlineData(false)]
    [InlineData(true)]
    public void BackgroundColorWhenTapped(bool withOnTap)
    {
        var completer = new TaskCompletionSource();
        Tester.PumpWidget(new Directionality(TextDirection.Ltr, new MediaQuery(
            data: new MediaQueryData(),
            child: new CupertinoListSection(children:
            [
                new CupertinoListTile(
                    title: new Text("CupertinoListTile"),
                    backgroundColor: BackgroundColor,
                    backgroundColorActivated: BackgroundColorActivated,
                    onTap: withOnTap ? () => completer.Task : null),
            ]))));
        ColorMatchers.AssertSameColorAs(BackgroundColor, TileColor!);

        Tester.Tap(Tile);
        Tester.Pump();
        ColorMatchers.AssertSameColorAs(withOnTap ? BackgroundColorActivated : BackgroundColor, TileColor!);

        // The tile goes back to its color when the callback's future completes.
        completer.SetResult();
        EventLoopPump.SpinUntil(() => SchedulerBinding.Instance.HasScheduledFrame || !withOnTap);
        Tester.PumpAndSettle();
        ColorMatchers.AssertSameColorAs(BackgroundColor, TileColor!);
    }

    [Fact(DisplayName = "resets the background color when navigated back")]
    public void ResetsBackgroundColorWhenNavigatedBack()
    {
        Tester.PumpWidget(new CupertinoApp(home: new Builder(context => new Center(
            child: new CupertinoListTile(
                title: new Text("CupertinoListTile"),
                backgroundColor: BackgroundColor,
                backgroundColorActivated: BackgroundColorActivated,
                onTap: () => Navigator.Of(context).Push(new CupertinoPageRoute<object?>(
                    builder: _ => new Center(child: new CupertinoButton(
                        child: new Text("Go back"),
                        onPressed: () => Navigator.Of(context).Pop())))))))));

        // Navigate to second page.
        Tester.Tap(Tile);
        Tester.PumpAndSettle();
        // Go back to first page.
        Tester.Tap(Find.ByType<CupertinoButton>());
        Tester.PumpAndSettle();
        ColorMatchers.AssertSameColorAs(BackgroundColor, TileColor!);
    }

    [Fact(DisplayName = "onTap with delay does not throw an exception")]
    public void DelayedOnTapAfterRemoval()
    {
        bool showTile = true;
        var completer = new TaskCompletionSource();
        Widget Build() => new CupertinoApp(home: new CupertinoPageScaffold(child: new Center(child: new Column(
            mainAxisAlignment: MainAxisAlignment.Center,
            children: showTile
                ?
                [
                    new CupertinoListTile(
                        onTap: () =>
                        {
                            showTile = false;
                            return completer.Task;
                        },
                        title: new Text("CupertinoListTile")),
                ]
                : []))));
        Tester.PumpWidget(Build());
        Assert.True(showTile);
        Tester.Tap(Tile);
        Assert.False(showTile);
        Tester.PumpWidget(Build());
        completer.SetResult();
        Tester.PumpAndSettle(Seconds(5));
        Assert.Null(Tester.TakeException());
    }

    [Theory(DisplayName = "title does not overflow / subtitle does not overflow")]
    [InlineData(false)]
    [InlineData(true)]
    public void DoesNotOverflow(bool subtitle)
    {
        var longText = new Text(string.Concat(Enumerable.Repeat("CupertinoListTile", 10)));
        Tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(child: subtitle
            ? new CupertinoListTile(title: new Text(""), subtitle: longText)
            : new CupertinoListTile(title: longText))));
        Assert.Null(Tester.TakeException());
    }

    [Fact(DisplayName = "Leading and trailing animate on listtile long press")]
    public void LeadingAndTrailingAnimateOnLongPress()
    {
        bool value = false;
        Tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(child: new StatefulBuilder((_, setState) =>
            new CupertinoListTile(
                title: new Text(""),
                onTap: () =>
                {
                    setState(() => value = !value);
                    return Task.CompletedTask;
                },
                leading: new CupertinoSwitch(value: value, onChanged: _ => { }),
                trailing: new CupertinoSwitch(value: value, onChanged: _ => { }))))));
        List<Animation<double>> positions = Tester
            .StateList<ToggleableState>(Find.ByType<CupertinoSwitch>())
            .Select(state => (Animation<double>)state.Position)
            .ToList();
        Assert.Equal([0.0, 0.0], positions.Select(position => position.Value));

        Tester.LongPress(Tile);
        Tester.Pump();
        Tester.Pump(Ms(65));
        Assert.All(positions, position => Assert.InRange(position.Value, 1e-9, 1 - 1e-9));
        Tester.PumpAndSettle();
        Assert.Equal([1.0, 1.0], positions.Select(position => position.Value));
    }
}
