using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartMatchers;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/list_section_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoListSectionUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "shows header")]
    public void ShowsHeader()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoListSection(
            header: new Text("Header"),
            children: [new CupertinoListTile(title: new Text("CupertinoListTile"))]))));

        Finds.OneWidget(Find.Text("Header"));
    }

    [Fact(DisplayName = "shows footer")]
    public void ShowsFooter()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoListSection(
            footer: new Text("Footer"),
            children: [new CupertinoListTile(title: new Text("CupertinoListTile"))]))));

        Finds.OneWidget(Find.Text("Footer"));
    }

    [Fact(DisplayName = "shows long dividers in edge-to-edge section part 1")]
    public void ShowsLongDividersInEdgeToEdgeSectionPart1()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoListSection(children: [
            new CupertinoListTile(title: new Text("CupertinoListTile"))
        ]))));

        // Since the children list is reconstructed with dividers in it, the column
        // retrieved should have 3 items for an input [children] param with 1 child.
        Column childrenColumn = tester.Widget<Column>(Find.ByType<Column>().At(1));
        Assert.Equal(3, childrenColumn.Children.Count);
    }

    [Fact(DisplayName = "shows long dividers in edge-to-edge section part 2")]
    public void ShowsLongDividersInEdgeToEdgeSectionPart2()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoListSection(children: [
            new CupertinoListTile(title: new Text("CupertinoListTile")),
            new CupertinoListTile(title: new Text("CupertinoListTile"))
        ]))));

        // Since the children list is reconstructed with dividers in it, the column
        // retrieved should have 5 items for an input [children] param with 2
        // children. Two long dividers, two rows, and one short divider.
        Column childrenColumn = tester.Widget<Column>(Find.ByType<Column>().At(1));
        Assert.Equal(5, childrenColumn.Children.Count);
    }

    [Fact(DisplayName = "does not show long dividers in insetGrouped section part 1")]
    public void DoesNotShowLongDividersInInsetGroupedSectionPart1()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: CupertinoListSection.InsetGrouped(children: [
            new CupertinoListTile(title: new Text("CupertinoListTile"))
        ]))));

        // Since the children list is reconstructed without long dividers in it, the
        // column retrieved should have 1 item for an input [children] param with 1
        // child.
        Column childrenColumn = tester.Widget<Column>(Find.ByType<Column>().At(1));
        Assert.Equal(1, childrenColumn.Children.Count);
    }

    [Fact(DisplayName = "does not show long dividers in insetGrouped section part 2")]
    public void DoesNotShowLongDividersInInsetGroupedSectionPart2()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: CupertinoListSection.InsetGrouped(children: [
            new CupertinoListTile(title: new Text("CupertinoListTile")),
            new CupertinoListTile(title: new Text("CupertinoListTile"))
        ]))));

        // Since the children list is reconstructed with short dividers in it, the
        // column retrieved should have 3 items for an input [children] param with 2
        // children. Two long dividers, two rows, and one short divider.
        Column childrenColumn = tester.Widget<Column>(Find.ByType<Column>().At(1));
        Assert.Equal(3, childrenColumn.Children.Count);
    }

    [Fact(DisplayName = "sets background color for section")]
    public void SetsBackgroundColorForSection()
    {
        using FrameworkDartTester tester = CreateTester();
        Color backgroundColor = CupertinoColors.SystemBlue;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new CupertinoListSection(
                    backgroundColor: backgroundColor,
                    children: [new CupertinoListTile(title: new Text("CupertinoListTile"))]))));

        DecoratedBox decoratedBox = tester.Widget<DecoratedBox>(Find.ByType<DecoratedBox>().First);
        var boxDecoration = ((BoxDecoration)decoratedBox.Decoration);
        Assert.Equal(backgroundColor, boxDecoration.Color);
    }

    [Fact(DisplayName = "setting clipBehavior clips children section")]
    public void SettingClipBehaviorClipsChildrenSection()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoListSection(
            clipBehavior: Clip.AntiAlias,
            children: [new CupertinoListTile(title: new Text("CupertinoListTile"))]))));

        Finds.OneWidget(Find.ByType<ClipRSuperellipse>());
    }

    [Fact(DisplayName = "not setting clipBehavior does not clip children section")]
    public void NotSettingClipBehaviorDoesNotClipChildrenSection()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoListSection(children: [
            new CupertinoListTile(title: new Text("CupertinoListTile"))
        ]))));

        Finds.Nothing(Find.ByType<ClipRSuperellipse>());
    }

    [Fact(DisplayName = "CupertinoListSection respects separatorColor")]
    public void CupertinoListSectionRespectsSeparatorColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoListSection(
            separatorColor: Color.FromARGB(255, 143, 193, 51),
            children: [
                new CupertinoListTile(title: new Text("CupertinoListTile")),
                new CupertinoListTile(title: new Text("CupertinoListTile"))
            ]))));

        Column childrenColumn = tester.Widget<Column>(Find.ByType<Column>().At(1));
        foreach (Widget e in childrenColumn.Children)
        {
            if (e is Container container)
            {
                Assert.Equal(Color.FromARGB(255, 143, 193, 51), container.Color);
            }
        }
    }

    [Fact(DisplayName = "CupertinoListSection.separatorColor defaults CupertinoColors.separator")]
    public void CupertinoListSectionSeparatorColorDefaultsCupertinoColorsSeparator()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoListSection(children: [
            new CupertinoListTile(title: new Text("CupertinoListTile")),
            new CupertinoListTile(title: new Text("CupertinoListTile"))
        ]))));

        BuildContext context = tester.Element(Find.ByType<CupertinoListSection>());
        Column childrenColumn = tester.Widget<Column>(Find.ByType<Column>().At(1));
        foreach (Widget e in childrenColumn.Children)
        {
            if (e is Container container)
            {
                Assert.Equal(CupertinoColors.Separator.ResolveFrom(context), container.Color);
            }
        }
    }

    [Fact(DisplayName = "does not show margin by default")]
    public void DoesNotShowMarginByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget child = new CupertinoListTile(title: new Text("CupertinoListTile"));

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoListSection(
            header: new Text("Header"),
            children: [child]))));

        Near(new Offset(0, 41), tester.GetTopLeft(Find.ByWidget(child)), 1.0);
    }

    [Fact(DisplayName = "shows custom margin")]
    public void ShowsCustomMargin()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget child = new CupertinoListTile(title: new Text("CupertinoListTile"));
        double margin = 10;

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoListSection(
            header: new Text("Header"),
            margin: EdgeInsets.All(margin),
            children: [child]))));

        Near(new Offset(margin, 41 + margin), tester.GetTopLeft(Find.ByWidget(child)), 1.0);
    }

    [Fact(DisplayName = "CupertinoListSection does not crash at zero area")]
    public void CupertinoListSectionDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new CupertinoApp(
                home: new Center(child: SizedBox.Shrink(child: new CupertinoListSection(header: new Text("X"))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<CupertinoListSection>()));
    }
}
