using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/list_tile_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoListTileUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "shows title")]
    public void ShowsTitle()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget title = new Text("CupertinoListTile");

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoListTile(title: title))));

        Assert.Equal(title, tester.Widget<Text>(Find.ByType<Text>()));
        Finds.OneWidget(Find.Text("CupertinoListTile"));
    }

    [Fact(DisplayName = "shows subtitle")]
    public void ShowsSubtitle()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget subtitle = new Text("CupertinoListTile subtitle");

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoListTile(
            title: new Icon(CupertinoIcons.Add),
            subtitle: subtitle))));

        Assert.Equal(subtitle, tester.Widget<Text>(Find.ByType<Text>()));
        Finds.OneWidget(Find.Text("CupertinoListTile subtitle"));
    }

    [Fact(DisplayName = "shows additionalInfo")]
    public void ShowsAdditionalInfo()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget additionalInfo = new Text("Not Connected");

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoListTile(
            title: new Icon(CupertinoIcons.Add),
            additionalInfo: additionalInfo))));

        Assert.Equal(additionalInfo, tester.Widget<Text>(Find.ByType<Text>()));
        Finds.OneWidget(Find.Text("Not Connected"));
    }

    [Fact(DisplayName = "shows trailing")]
    public void ShowsTrailing()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget trailing = new CupertinoListTileChevron();

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoListTile(
            title: new Icon(CupertinoIcons.Add),
            trailing: trailing))));

        Assert.Equal(trailing, tester.Widget<CupertinoListTileChevron>(Find.ByType<CupertinoListTileChevron>()));
    }

    [Fact(DisplayName = "shows leading")]
    public void ShowsLeading()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget leading = new Icon(CupertinoIcons.Add);

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoListTile(
            leading: leading,
            title: new Text("CupertinoListTile")))));

        Assert.Equal(leading, tester.Widget<Icon>(Find.ByType<Icon>()));
    }

    [Fact(DisplayName = "does not contain GestureDetector if onTap is not provided")]
    public void DoesNotContainGestureDetectorIfOnTapIsNotProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new CupertinoListSection(children: [
                    new CupertinoListTile(title: new Text("CupertinoListTile"))
                ]))));

        Finds.Nothing(Find.ByType<GestureDetector>());
    }

    [Fact(DisplayName = "contains GestureDetector if onTap is provided")]
    public void ContainsGestureDetectorIfOnTapIsProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new CupertinoListSection(children: [
                    new CupertinoListTile(title: new Text("CupertinoListTile"), onTap: () => Task.CompletedTask)
                ]))));

        Finds.OneWidget(Find.ByType<GestureDetector>());
    }

    [Fact(DisplayName = "leading is on the left of title")]
    public void LeadingIsOnTheLeftOfTitle()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget title = new Text("CupertinoListTile");
        Widget leading = new Icon(CupertinoIcons.Add);

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CupertinoListTile(title: title, leading: leading)))));

        Offset foundTitle = tester.GetTopLeft(Find.ByType<Text>());
        Offset foundLeading = tester.GetTopRight(Find.ByType<Icon>());

        Assert.True(foundTitle.Dx > foundLeading.Dx);
    }

    [Fact(DisplayName = "subtitle is placed below title and aligned on left")]
    public void SubtitleIsPlacedBelowTitleAndAlignedOnLeft()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget title = new Text("CupertinoListTile title");
        Widget subtitle = new Text("CupertinoListTile subtitle");

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CupertinoListTile(title: title, subtitle: subtitle)))));

        Offset foundTitle = tester.GetBottomLeft(Find.Text("CupertinoListTile title"));
        Offset foundSubtitle = tester.GetTopLeft(Find.Text("CupertinoListTile subtitle"));

        Assert.Equal(foundSubtitle.Dx, foundTitle.Dx);
        Assert.True(foundTitle.Dy < foundSubtitle.Dy);
    }

    [Fact(DisplayName = "additionalInfo is on the right of title")]
    public void AdditionalInfoIsOnTheRightOfTitle()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget title = new Text("CupertinoListTile");
        Widget additionalInfo = new Text("Not Connected");

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CupertinoListTile(title: title, additionalInfo: additionalInfo)))));

        Offset foundTitle = tester.GetTopRight(Find.Text("CupertinoListTile"));
        Offset foundInfo = tester.GetTopLeft(Find.Text("Not Connected"));

        Assert.True(foundTitle.Dx < foundInfo.Dx);
    }

    [Fact(DisplayName = "trailing is on the right of additionalInfo")]
    public void TrailingIsOnTheRightOfAdditionalInfo()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget title = new Text("CupertinoListTile");
        Widget additionalInfo = new Text("Not Connected");
        Widget trailing = new CupertinoListTileChevron();

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CupertinoListTile(title: title, additionalInfo: additionalInfo, trailing: trailing)))));

        Offset foundInfo = tester.GetTopRight(Find.Text("Not Connected"));
        Offset foundTrailing = tester.GetTopLeft(Find.ByType<CupertinoListTileChevron>());

        Assert.True(foundInfo.Dx < foundTrailing.Dx);
    }

    [Fact(DisplayName = "leading is on the right of title")]
    public void LeadingIsOnTheRightOfTitle()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget title = new Text("CupertinoListTile");
        Widget leading = new Icon(CupertinoIcons.Add);

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new Directionality(
            textDirection: TextDirection.Rtl,
            child: new CupertinoListTile(title: title, leading: leading)))));

        Offset foundTitle = tester.GetTopRight(Find.ByType<Text>());
        Offset foundLeading = tester.GetTopLeft(Find.ByType<Icon>());

        Assert.True(foundTitle.Dx < foundLeading.Dx);
    }

    [Fact(DisplayName = "subtitle is placed below title and aligned on right")]
    public void SubtitleIsPlacedBelowTitleAndAlignedOnRight()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget title = new Text("CupertinoListTile title");
        Widget subtitle = new Text("CupertinoListTile subtitle");

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new Directionality(
            textDirection: TextDirection.Rtl,
            child: new CupertinoListTile(title: title, subtitle: subtitle)))));

        Offset foundTitle = tester.GetBottomRight(Find.Text("CupertinoListTile title"));
        Offset foundSubtitle = tester.GetTopRight(Find.Text("CupertinoListTile subtitle"));

        Assert.Equal(foundSubtitle.Dx, foundTitle.Dx);
        Assert.True(foundTitle.Dy < foundSubtitle.Dy);
    }

    [Fact(DisplayName = "additionalInfo is on the left of title")]
    public void AdditionalInfoIsOnTheLeftOfTitle()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget title = new Text("CupertinoListTile");
        Widget additionalInfo = new Text("Not Connected");

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new Directionality(
            textDirection: TextDirection.Rtl,
            child: new CupertinoListTile(title: title, additionalInfo: additionalInfo)))));

        Offset foundTitle = tester.GetTopLeft(Find.Text("CupertinoListTile"));
        Offset foundInfo = tester.GetTopRight(Find.Text("Not Connected"));

        Assert.True(foundTitle.Dx >= foundInfo.Dx);
    }

    [Fact(DisplayName = "trailing is on the left of additionalInfo")]
    public void TrailingIsOnTheLeftOfAdditionalInfo()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget title = new Text("CupertinoListTile");
        Widget additionalInfo = new Text("Not Connected");
        Widget trailing = new CupertinoListTileChevron();

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new Directionality(
            textDirection: TextDirection.Rtl,
            child: new CupertinoListTile(title: title, additionalInfo: additionalInfo, trailing: trailing)))));

        Offset foundInfo = tester.GetTopLeft(Find.Text("Not Connected"));
        Offset foundTrailing = tester.GetTopRight(Find.ByType<CupertinoListTileChevron>());

        Assert.True(foundInfo.Dx >= foundTrailing.Dx);
    }
}
