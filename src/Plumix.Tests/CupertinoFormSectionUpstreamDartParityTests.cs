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

// Dart parity source: cupertino_ui/test/form_section_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoFormSectionUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Shows header")]
    public void ShowsHeader()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoFormSection(
            header: new Text("Header"),
            children: [new CupertinoTextFormFieldRow()]))));

        Finds.OneWidget(Find.Text("Header"));
    }

    [Fact(DisplayName = "Shows footer")]
    public void ShowsFooter()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoFormSection(
            footer: new Text("Footer"),
            children: [new CupertinoTextFormFieldRow()]))));

        Finds.OneWidget(Find.Text("Footer"));
    }

    [Fact(DisplayName = "Shows long dividers in edge-to-edge section part 1")]
    public void ShowsLongDividersInEdgeToEdgeSectionPart1()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoFormSection(children: [
            new CupertinoTextFormFieldRow()
        ]))));

        // Since the children list is reconstructed with dividers in it, the column
        // retrieved should have 3 items for an input [children] param with 1 child.
        Column childrenColumn = tester.Widget<Column>(Find.ByType<Column>().At(1));
        Assert.Equal(3, childrenColumn.Children.Count);
    }

    [Fact(DisplayName = "Shows long dividers in edge-to-edge section part 2")]
    public void ShowsLongDividersInEdgeToEdgeSectionPart2()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoFormSection(children: [
            new CupertinoTextFormFieldRow(),
            new CupertinoTextFormFieldRow()
        ]))));

        // Since the children list is reconstructed with dividers in it, the column
        // retrieved should have 5 items for an input [children] param with 2
        // children. Two long dividers, two rows, and one short divider.
        Column childrenColumn = tester.Widget<Column>(Find.ByType<Column>().At(1));
        Assert.Equal(5, childrenColumn.Children.Count);
    }

    [Fact(DisplayName = "Does not show long dividers in insetGrouped section part 1")]
    public void DoesNotShowLongDividersInInsetGroupedSectionPart1()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: CupertinoFormSection.InsetGrouped(children: [
            new CupertinoTextFormFieldRow()
        ]))));

        // Since the children list is reconstructed without long dividers in it, the
        // column retrieved should have 1 item for an input [children] param with 1
        // child.
        Column childrenColumn = tester.Widget<Column>(Find.ByType<Column>().At(1));
        Assert.Equal(1, childrenColumn.Children.Count);
    }

    [Fact(DisplayName = "Does not show long dividers in insetGrouped section part 2")]
    public void DoesNotShowLongDividersInInsetGroupedSectionPart2()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(
            restorationScopeId: "App",
            home: new Center(child: CupertinoFormSection.InsetGrouped(children: [
                new CupertinoTextFormFieldRow(),
                new CupertinoTextFormFieldRow()
            ]))));

        // Since the children list is reconstructed with short dividers in it, the
        // column retrieved should have 3 items for an input [children] param with 2
        // children. Two long dividers, two rows, and one short divider.
        Column childrenColumn = tester.Widget<Column>(Find.ByType<Column>().At(1));
        Assert.Equal(3, childrenColumn.Children.Count);
    }

    [Fact(DisplayName = "Sets background color for section")]
    public void SetsBackgroundColorForSection()
    {
        using FrameworkDartTester tester = CreateTester();
        Color backgroundColor = CupertinoColors.SystemBlue;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new CupertinoFormSection(
                    backgroundColor: backgroundColor,
                    children: [new CupertinoTextFormFieldRow()]))));

        DecoratedBox decoratedBox = tester.Widget<DecoratedBox>(Find.ByType<DecoratedBox>().First);
        var boxDecoration = ((BoxDecoration)decoratedBox.Decoration);
        Assert.Equal(backgroundColor, boxDecoration.Color);
    }

    [Fact(DisplayName = "Setting clipBehavior clips children section")]
    public void SettingClipBehaviorClipsChildrenSection()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoFormSection(
            clipBehavior: Clip.AntiAlias,
            children: [new CupertinoTextFormFieldRow()]))));

        Finds.OneWidget(Find.ByType<ClipRSuperellipse>());
    }

    [Fact(DisplayName = "Not setting clipBehavior does not produce a RenderClipRSuperellipse object")]
    public void NotSettingClipBehaviorDoesNotProduceARenderClipRSuperellipseObject()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoFormSection(children: [
            new CupertinoTextFormFieldRow()
        ]))));

        IEnumerable<RenderClipRSuperellipse> renderClips = tester.AllRenderObjects.OfType<RenderClipRSuperellipse>();
        Assert.Empty(renderClips);
    }

    [Fact(DisplayName = "Does not double up padding on header")]
    public void DoesNotDoubleUpPaddingOnHeader()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget header = new Text("Header");

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoFormSection(
            header: header,
            children: [new CupertinoTextFormFieldRow()]))));

        Assert.Equal(new Offset(20, 22), tester.GetTopLeft(Find.ByWidget(header)));
    }

    [Fact(DisplayName = "Does not double up padding on footer")]
    public void DoesNotDoubleUpPaddingOnFooter()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget footer = new Text("Footer");

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoFormSection(
            footer: footer,
            children: [new CupertinoTextFormFieldRow()]))));

        Near(new Offset(20, 65), tester.GetTopLeft(Find.ByWidget(footer)), 1.0);
    }

    [Fact(DisplayName = "Sets custom margin")]
    public void SetsCustomMargin()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget child = new CupertinoTextFormFieldRow();

        double margin = 35;

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoFormSection(
            margin: EdgeInsets.All(margin),
            children: [child]))));

        Near(new Offset(margin, 22 + margin), tester.GetTopLeft(Find.ByWidget(child)), 1.0);
    }

    [Fact(DisplayName = "CupertinoFormSection does not crash at zero area")]
    public void CupertinoFormSectionDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: SizedBox
            .Shrink(child: new CupertinoFormSection(children: [
            new Text("X"),
            new Text("Y")
        ])))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<CupertinoFormSection>()));
    }
}
