using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.SemanticsMatchers;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/list_tile_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ListTileUpstreamDartParityTests : UpstreamDartTestBase
{
    private static RenderParagraph GetTextRenderObject(FrameworkDartTester tester, string text) => tester
        .RenderObject<RenderParagraph>(Find.Descendant(of: Find.ByType<ListTile>(), matching: Find.Text(text)));

    [Fact(DisplayName = "ListTile geometry (LTR)")]
    public void ListTileGeometryLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        // See https://material.io/go/design-lists
        Key leadingKey = new LabeledGlobalKey<State>(null);
        Key trailingKey = new LabeledGlobalKey<State>(null);
        bool hasSubtitle = default;

        const double leftPadding = 10.0;
        const double rightPadding = 20.0;
        Widget BuildFrame(
            bool dense = false,
            bool isTwoLine = false,
            bool isThreeLine = false,
            TextScaler? textScaler = null,
            TextScaler? subtitleScaler = null)
        {
            textScaler ??= TextScaler.NoScaling;
            hasSubtitle = isTwoLine || isThreeLine;
            subtitleScaler ??= textScaler;
            return new MaterialApp(
                home: new MediaQuery(
                    data: new MediaQueryData(
                        Padding: EdgeInsets.Only(left: leftPadding, right: rightPadding),
                        TextScaler: textScaler),
                    child: new Material.Material(
                        child: new Center(
                            child: new ListTile(
                                leading: new SizedBox(key: leadingKey, width: 24.0, height: 24.0),
                                title: new Text("title"),
                                subtitle: hasSubtitle ? new Text("subtitle", textScaler: subtitleScaler) : null,
                                trailing: new SizedBox(key: trailingKey, width: 24.0, height: 24.0),
                                dense: dense,
                                isThreeLine: isThreeLine)))));
        }

        void TestChildren()
        {
            Finds.OneWidget(Find.ByKey(leadingKey));
            Finds.OneWidget(Find.Text("title"));
            if (hasSubtitle)
            {
                Finds.OneWidget(Find.Text("subtitle"));
            }

            Finds.OneWidget(Find.ByKey(trailingKey));
        }

        double Left(string text) => tester.GetTopLeft(Find.Text(text)).Dx;
        double Top(string text) => tester.GetTopLeft(Find.Text(text)).Dy;
        double Bottom(string text) => tester.GetBottomLeft(Find.Text(text)).Dy;
        double Height(string text) => tester.GetRect(Find.Text(text)).Height;

        double LeftKey(Key key) => tester.GetTopLeft(Find.ByKey(key)).Dx;
        double RightKey(Key key) => tester.GetTopRight(Find.ByKey(key)).Dx;
        double WidthKey(Key key) => tester.GetSize(Find.ByKey(key)).Width;
        double HeightKey(Key key) => tester.GetSize(Find.ByKey(key)).Height;

        // ListTiles are contained by a SafeArea defined like this:
        // SafeArea(top: false, bottom: false, minimum: contentPadding)
        // The default contentPadding is 16.0 on the left and 24.0 on the right.
        void TestHorizontalGeometry()
        {
            Assert.Equal(Math.Max(16.0, leftPadding), LeftKey(leadingKey));
            Assert.Equal(40.0 + Math.Max(16.0, leftPadding), Left("title"));
            if (hasSubtitle)
            {
                Assert.Equal(40.0 + Math.Max(16.0, leftPadding), Left("subtitle"));
            }

            Assert.Equal(RightKey(leadingKey) + 16.0, Left("title"));
            Assert.Equal(800.0 - Math.Max(24.0, rightPadding), RightKey(trailingKey));
            Assert.Equal(24.0, WidthKey(trailingKey));
        }

        void TestVerticalGeometry(double expectedHeight)
        {
            Rect tileRect = tester.GetRect(Find.ByType<ListTile>());
            Assert.Equal(new Size(800.0, expectedHeight), tileRect.Size);
            Assert.True(Top("title") >= tileRect.Top);
            if (hasSubtitle)
            {
                Assert.True(Top("subtitle") >= Bottom("title"));
                Assert.True(Bottom("subtitle") < tileRect.Bottom);
            }
            else
            {
                Assert.Equal(tileRect.Top + (tileRect.Height - Height("title")) / 2.0, Top("title"));
            }

            Assert.Equal(24.0, HeightKey(trailingKey));
        }

        tester.PumpWidget(BuildFrame());
        TestChildren();
        TestHorizontalGeometry();
        TestVerticalGeometry(56.0);

        tester.PumpWidget(BuildFrame(isTwoLine: true));
        TestChildren();
        TestHorizontalGeometry();
        TestVerticalGeometry(72.0);

        tester.PumpWidget(BuildFrame(isThreeLine: true));
        TestChildren();
        TestHorizontalGeometry();
        TestVerticalGeometry(88.0);

        tester.PumpWidget(BuildFrame(textScaler: TextScaler.Linear(4.0)));
        TestChildren();
        TestHorizontalGeometry();
        TestVerticalGeometry(112.0);

        tester.PumpWidget(BuildFrame(isTwoLine: true, textScaler: TextScaler.Linear(4.0)));
        TestChildren();
        TestHorizontalGeometry();
        TestVerticalGeometry(192.0);

        // Make sure that the height of a large subtitle is taken into account.
        tester.PumpWidget(BuildFrame(
            isTwoLine: true,
            textScaler: TextScaler.Linear(0.5),
            subtitleScaler: TextScaler.Linear(4.0)));
        TestChildren();
        TestHorizontalGeometry();
        TestVerticalGeometry(108.0);

        tester.PumpWidget(BuildFrame(isThreeLine: true, textScaler: TextScaler.Linear(4.0)));
        TestChildren();
        TestHorizontalGeometry();
        TestVerticalGeometry(192.0);
    }

    [Fact(DisplayName = "ListTile geometry (RTL)")]
    public void ListTileGeometryRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        const double leftPadding = 10.0;
        const double rightPadding = 20.0;
        tester.PumpWidget(new MaterialApp(
            home: new MediaQuery(
                data: new MediaQueryData(Padding: EdgeInsets.Only(left: leftPadding, right: rightPadding)),
                child: new Directionality(
                    textDirection: TextDirection.Rtl,
                    child: new Material.Material(
                        child: new Center(
                            child: new ListTile(
                                leading: new Text("L"),
                                title: new Text("title"),
                                trailing: new Text("T"))))))));

        double Left(string text) => tester.GetTopLeft(Find.Text(text)).Dx;
        double Right(string text) => tester.GetTopRight(Find.Text(text)).Dx;

        void TestHorizontalGeometry()
        {
            Assert.Equal(800.0 - Math.Max(16.0, rightPadding), Right("L"));
            Assert.Equal(800.0 - 40.0 - Math.Max(16.0, rightPadding), Right("title"));
            Assert.Equal(Math.Max(24.0, leftPadding), Left("T"));
        }

        TestHorizontalGeometry();
    }

    [Fact(DisplayName = "ListTile.divideTiles")]
    public void ListTileDivideTiles()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> titles = ["first", "second", "third"];

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Builder(
                    builder: context => new ListView(
                        children: ListTile.DivideTiles(
                            context: context,
                            tiles: titles.Select(
                                Widget (string title) => new ListTile(title: new Text(title)))).ToList())))));

        Finds.OneWidget(Find.Text("first"));
        Finds.OneWidget(Find.Text("second"));
        Finds.OneWidget(Find.Text("third"));
    }

    [Fact(DisplayName = "ListTile.divideTiles with empty list")]
    public void ListTileDivideTilesWithEmptyList()
    {
        using FrameworkDartTester tester = CreateTester();
        IEnumerable<Widget> output = ListTile.DivideTiles(tiles: [], color: MaterialColors.Grey);
        Assert.Empty(output);
    }

    [Fact(DisplayName = "ListTile.divideTiles with single item list")]
    public void ListTileDivideTilesWithSingleItemList()
    {
        using FrameworkDartTester tester = CreateTester();
        IEnumerable<Widget> output = ListTile.DivideTiles(tiles: [new SizedBox()], color: MaterialColors.Grey);
        Assert.IsAssignableFrom<SizedBox>(output.Single());
    }

    // Regression test for https://github.com/flutter/flutter/pull/78879.
    [Fact(DisplayName = "ListTile.divideTiles only runs the generator once")]
    public void ListTileDivideTilesOnlyRunsTheGeneratorOnce()
    {
        int callCount = 0;
        IEnumerable<Widget> Generator()
        {
            callCount += 1;
            yield return new Text("");
            yield return new Text("");
        }

        List<Widget> output = ListTile.DivideTiles(tiles: Generator(), color: MaterialColors.Grey).ToList();
        Assert.Equal(2, output.Count);
        Assert.Equal(1, callCount);
    }

    [Fact(DisplayName = "ListTile semantics")]
    public void ListTileSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new Material.Material(
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new Column(
                        children: [
                            new ListTile(title: new Text("one")),
                            new ListTile(title: new Text("two"), onTap: () => { }),
                            new ListTile(title: new Text("three"), selected: true),
                            new ListTile(title: new Text("four"), enabled: false),
                        ])))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children: [
                    TestSemantics.RootChild(
                        flags: SemanticsFlags.HasEnabledState | SemanticsFlags.IsEnabled
                            | SemanticsFlags.HasSelectedState,
                        label: "one"),
                    TestSemantics.RootChild(
                        flags: SemanticsFlags.IsButton | SemanticsFlags.HasEnabledState | SemanticsFlags.IsEnabled
                            | SemanticsFlags.IsFocusable
                            | SemanticsFlags.HasSelectedState,
                        actions: SemanticsActions.Tap | SemanticsActions.Focus,
                        label: "two"),
                    TestSemantics.RootChild(
                        flags: SemanticsFlags.HasEnabledState | SemanticsFlags.IsEnabled
                            | SemanticsFlags.HasSelectedState
                            | SemanticsFlags.IsSelected,
                        label: "three"),
                    TestSemantics.RootChild(
                        flags: SemanticsFlags.HasEnabledState | SemanticsFlags.HasSelectedState,
                        label: "four"),
                ]),
            ignoreTransform: true,
            ignoreId: true,
            ignoreRect: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "ListTile contentPadding")]
    public void ListTileContentPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(TextDirection textDirection) => new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: textDirection,
                child: new Material.Material(
                    child: new Container(
                        alignment: Alignment.TopLeft,
                        child: new ListTile(
                            contentPadding: EdgeInsetsDirectional.Only(
                                start: 10.0,
                                end: 20.0,
                                top: 30.0,
                                bottom: 40.0),
                            leading: new Text("L"),
                            title: new Text("title"),
                            trailing: new Text("T"))))));

        double Left(string text) => tester.GetTopLeft(Find.Text(text)).Dx;
        double Right(string text) => tester.GetTopRight(Find.Text(text)).Dx;

        tester.PumpWidget(BuildFrame(TextDirection.Ltr));

        Assert.Equal(new Size(800.0, 126.0), tester.GetSize(Find.ByType<ListTile>())); // 126 = 56 + 30 + 40
        Assert.Equal(10.0, Left("L")); // contentPadding.start = 10
        Assert.Equal(780.0, Right("T")); // 800 - contentPadding.end

        tester.PumpWidget(BuildFrame(TextDirection.Rtl));

        Assert.Equal(new Size(800.0, 126.0), tester.GetSize(Find.ByType<ListTile>())); // 126 = 56 + 30 + 40
        Assert.Equal(20.0, Left("T")); // contentPadding.end = 20
        Assert.Equal(790.0, Right("L")); // 800 - contentPadding.start
    }

    [Fact(DisplayName = "ListTile wide leading Widget")]
    public void ListTileWideLeadingWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        Key leadingKey = new ValueKey<string>("L");

        Widget BuildFrame(double leadingWidth, TextDirection textDirection) => new MaterialApp(
            home: new Directionality(
                textDirection: textDirection,
                child: new Material.Material(
                    child: new Container(
                        alignment: Alignment.TopLeft,
                        child: new ListTile(
                            contentPadding: EdgeInsets.Zero,
                            leading: new SizedBox(key: leadingKey, width: leadingWidth, height: 32.0),
                            title: new Text("title"),
                            subtitle: new Text("subtitle"))))));

        double Left(string text) => tester.GetTopLeft(Find.Text(text)).Dx;
        double Right(string text) => tester.GetTopRight(Find.Text(text)).Dx;

        // textDirection = LTR
        // Two-line tile's height = 72, leading 24x32 widget is positioned in the center.
        tester.PumpWidget(BuildFrame(24.0, TextDirection.Ltr));
        Assert.Equal(new Size(800.0, 72.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(new Offset(0.0, 20.0), tester.GetTopLeft(Find.ByKey(leadingKey)));
        Assert.Equal(new Offset(24.0, 20.0 + 32.0), tester.GetBottomRight(Find.ByKey(leadingKey)));

        // Leading widget's width is 20, so default layout: the left edges of the
        // title and subtitle are at 40dps, leading widget width is 24dp and 16dp
        // is horizontalTitleGap (contentPadding is zero).
        Assert.Equal(40.0, Left("title"));
        Assert.Equal(40.0, Left("subtitle"));

        // If the leading widget is wider than 40 it is separated from the
        // title and subtitle by 16.
        tester.PumpWidget(BuildFrame(56.0, TextDirection.Ltr));
        Assert.Equal(new Size(800.0, 72.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(new Offset(0.0, 20.0), tester.GetTopLeft(Find.ByKey(leadingKey)));
        Assert.Equal(new Offset(56.0, 20.0 + 32.0), tester.GetBottomRight(Find.ByKey(leadingKey)));
        Assert.Equal(72.0, Left("title"));
        Assert.Equal(72.0, Left("subtitle"));

        // Same tests, textDirection = RTL
        tester.PumpWidget(BuildFrame(24.0, TextDirection.Rtl));
        Assert.Equal(new Size(800.0, 72.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(new Offset(800.0, 20.0), tester.GetTopRight(Find.ByKey(leadingKey)));
        Assert.Equal(new Offset(800.0 - 24.0, 20.0 + 32.0), tester.GetBottomLeft(Find.ByKey(leadingKey)));
        Assert.Equal(800.0 - 40.0, Right("title"));
        Assert.Equal(800.0 - 40.0, Right("subtitle"));

        tester.PumpWidget(BuildFrame(56.0, TextDirection.Rtl));
        Assert.Equal(new Size(800.0, 72.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(new Offset(800.0, 20.0), tester.GetTopRight(Find.ByKey(leadingKey)));
        Assert.Equal(new Offset(800.0 - 56.0, 20.0 + 32.0), tester.GetBottomLeft(Find.ByKey(leadingKey)));
        Assert.Equal(800.0 - 72.0, Right("title"));
        Assert.Equal(800.0 - 72.0, Right("subtitle"));
    }

    [Fact(DisplayName = "ListTile leading and trailing positions")]
    public void ListTileLeadingAndTrailingPositions()
    {
        using FrameworkDartTester tester = CreateTester();
        // This test is based on the redlines at
        // https://material.io/design/components/lists.html#specs
        // "ONE"-LINE
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(
                            leading: new CircleAvatar(),
                            trailing: new SizedBox(height: 24.0, width: 24.0, child: new Placeholder()),
                            title: new Text("A\nB\nC\nD\nE\nF\nG\nH\nI\nJ\nK\nL\nM")),
                        new ListTile(
                            leading: new CircleAvatar(),
                            trailing: new SizedBox(height: 24.0, width: 24.0, child: new Placeholder()),
                            title: new Text("A")),
                    ]))));
        tester.Pump(TimeSpan.FromSeconds(2)); // the text styles are animated when we change dense
        // LEFT TOP WIDTH HEIGHT
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 800.0, 328.0), tester.GetRect(Find.ByType<ListTile>().At(0)));
        Assert.Equal(Rect.FromLTWH(16.0, 144.0, 40.0, 40.0), tester.GetRect(Find.ByType<CircleAvatar>().At(0)));
        Assert.Equal(
            Rect.FromLTWH(800.0 - 24.0 - 24.0, 152.0, 24.0, 24.0),
            tester.GetRect(Find.ByType<Placeholder>().At(0)));
        Assert.Equal(Rect.FromLTWH(0.0, 328.0, 800.0, 56.0), tester.GetRect(Find.ByType<ListTile>().At(1)));
        Assert.Equal(
            Rect.FromLTWH(16.0, 328.0 + 8.0, 40.0, 40.0),
            tester.GetRect(Find.ByType<CircleAvatar>().At(1)));
        Assert.Equal(
            Rect.FromLTWH(800.0 - 24.0 - 24.0, 328.0 + 16.0, 24.0, 24.0),
            tester.GetRect(Find.ByType<Placeholder>().At(1)));

        // "TWO"-LINE
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(
                            leading: new CircleAvatar(),
                            trailing: new SizedBox(height: 24.0, width: 24.0, child: new Placeholder()),
                            title: new Text("A"),
                            subtitle: new Text("A\nB\nC\nD\nE\nF\nG\nH\nI\nJ\nK\nL\nM")),
                        new ListTile(
                            leading: new CircleAvatar(),
                            trailing: new SizedBox(height: 24.0, width: 24.0, child: new Placeholder()),
                            title: new Text("A"),
                            subtitle: new Text("A")),
                    ]))));

        const double height = 300;
        const double avatarTop = 130.0;
        const double placeholderTop = 138.0;
        // LEFT TOP WIDTH HEIGHT
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 800.0, height), tester.GetRect(Find.ByType<ListTile>().At(0)));
        Assert.Equal(Rect.FromLTWH(16.0, avatarTop, 40.0, 40.0), tester.GetRect(Find.ByType<CircleAvatar>().At(0)));
        Assert.Equal(
            Rect.FromLTWH(800.0 - 24.0 - 24.0, placeholderTop, 24.0, 24.0),
            tester.GetRect(Find.ByType<Placeholder>().At(0)));
        Assert.Equal(Rect.FromLTWH(0.0, height, 800.0, 72.0), tester.GetRect(Find.ByType<ListTile>().At(1)));
        Assert.Equal(
            Rect.FromLTWH(16.0, height + 16.0, 40.0, 40.0),
            tester.GetRect(Find.ByType<CircleAvatar>().At(1)));
        Assert.Equal(
            Rect.FromLTWH(800.0 - 24.0 - 24.0, height + 24.0, 24.0, 24.0),
            tester.GetRect(Find.ByType<Placeholder>().At(1)));

        // THREE-LINE
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(
                            isThreeLine: true,
                            leading: new CircleAvatar(),
                            trailing: new SizedBox(height: 24.0, width: 24.0, child: new Placeholder()),
                            title: new Text("A"),
                            subtitle: new Text("A\nB\nC\nD\nE\nF\nG\nH\nI\nJ\nK\nL\nM")),
                        new ListTile(
                            isThreeLine: true,
                            leading: new CircleAvatar(),
                            trailing: new SizedBox(height: 24.0, width: 24.0, child: new Placeholder()),
                            title: new Text("A"),
                            subtitle: new Text("A")),
                    ]))));
        // LEFT TOP WIDTH HEIGHT
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 800.0, height), tester.GetRect(Find.ByType<ListTile>().At(0)));
        Assert.Equal(Rect.FromLTWH(16.0, 8.0, 40.0, 40.0), tester.GetRect(Find.ByType<CircleAvatar>().At(0)));
        Assert.Equal(
            Rect.FromLTWH(800.0 - 24.0 - 24.0, 8.0, 24.0, 24.0),
            tester.GetRect(Find.ByType<Placeholder>().At(0)));
        Assert.Equal(Rect.FromLTWH(0.0, height, 800.0, 88.0), tester.GetRect(Find.ByType<ListTile>().At(1)));
        Assert.Equal(
            Rect.FromLTWH(16.0, height + 8.0, 40.0, 40.0),
            tester.GetRect(Find.ByType<CircleAvatar>().At(1)));
        Assert.Equal(
            Rect.FromLTWH(800.0 - 24.0 - 24.0, height + 8.0, 24.0, 24.0),
            tester.GetRect(Find.ByType<Placeholder>().At(1)));

        // "ONE-LINE" with Small Leading Widget
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(
                            leading: new SizedBox(height: 12.0, width: 24.0, child: new Placeholder()),
                            trailing: new SizedBox(height: 24.0, width: 24.0, child: new Placeholder()),
                            title: new Text("A\nB\nC\nD\nE\nF\nG\nH\nI\nJ\nK\nL\nM")),
                        new ListTile(
                            leading: new SizedBox(height: 12.0, width: 24.0, child: new Placeholder()),
                            trailing: new SizedBox(height: 24.0, width: 24.0, child: new Placeholder()),
                            title: new Text("A")),
                    ]))));
        tester.Pump(TimeSpan.FromSeconds(2)); // the text styles are animated when we change dense
        // LEFT TOP WIDTH HEIGHT
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 800.0, 328.0), tester.GetRect(Find.ByType<ListTile>().At(0)));
        Assert.Equal(Rect.FromLTWH(16.0, 158.0, 24.0, 12.0), tester.GetRect(Find.ByType<Placeholder>().At(0)));
        Assert.Equal(
            Rect.FromLTWH(800.0 - 24.0 - 24.0, 152.0, 24.0, 24.0),
            tester.GetRect(Find.ByType<Placeholder>().At(1)));
        Assert.Equal(Rect.FromLTWH(0.0, 328.0, 800.0, 56.0), tester.GetRect(Find.ByType<ListTile>().At(1)));
        Assert.Equal(
            Rect.FromLTWH(16.0, 328.0 + 22.0, 24.0, 12.0),
            tester.GetRect(Find.ByType<Placeholder>().At(2)));
        Assert.Equal(
            Rect.FromLTWH(800.0 - 24.0 - 24.0, 328.0 + 16.0, 24.0, 24.0),
            tester.GetRect(Find.ByType<Placeholder>().At(3)));
    }

    [Fact(DisplayName = "ListTile leading icon height does not exceed ListTile height")]
    public void ListTileLeadingIconHeightDoesNotExceedListTileHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        // regression test for https://github.com/flutter/flutter/issues/28765
        var oversizedWidget = new SizedBox(height: 80.0, width: 24.0, child: new Placeholder());

        // One line
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(leading: oversizedWidget, title: new Text("A")),
                        new ListTile(leading: oversizedWidget, title: new Text("B")),
                    ]))));

        Assert.Equal(Rect.FromLTWH(16.0, 0.0, 24.0, 56.0), tester.GetRect(Find.ByType<Placeholder>().At(0)));
        Assert.Equal(Rect.FromLTWH(16.0, 56.0, 24.0, 56.0), tester.GetRect(Find.ByType<Placeholder>().At(1)));

        // Two line
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(leading: oversizedWidget, title: new Text("A"), subtitle: new Text("A")),
                        new ListTile(leading: oversizedWidget, title: new Text("B"), subtitle: new Text("B")),
                    ]))));

        Assert.Equal(Rect.FromLTWH(16.0, 8.0, 24.0, 56.0), tester.GetRect(Find.ByType<Placeholder>().At(0)));
        Assert.Equal(Rect.FromLTWH(16.0, 72.0 + 8.0, 24.0, 56.0), tester.GetRect(Find.ByType<Placeholder>().At(1)));

        // Three line
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(
                            leading: oversizedWidget,
                            title: new Text("A"),
                            subtitle: new Text("A"),
                            isThreeLine: true),
                        new ListTile(
                            leading: oversizedWidget,
                            title: new Text("B"),
                            subtitle: new Text("B"),
                            isThreeLine: true),
                    ]))));

        Assert.Equal(Rect.FromLTWH(16.0, 8.0, 24.0, 56.0), tester.GetRect(Find.ByType<Placeholder>().At(0)));
        Assert.Equal(Rect.FromLTWH(16.0, 88.0 + 8.0, 24.0, 56.0), tester.GetRect(Find.ByType<Placeholder>().At(1)));
    }

    [Fact(DisplayName = "ListTile trailing icon height does not exceed ListTile height")]
    public void ListTileTrailingIconHeightDoesNotExceedListTileHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        // regression test for https://github.com/flutter/flutter/issues/28765
        var oversizedWidget = new SizedBox(height: 80.0, width: 24.0, child: new Placeholder());

        // One line
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(trailing: oversizedWidget, title: new Text("A"), dense: false),
                        new ListTile(trailing: oversizedWidget, title: new Text("B"), dense: false),
                    ]))));

        Assert.Equal(
            Rect.FromLTWH(800.0 - 24.0 - 24.0, 0.0, 24.0, 56.0),
            tester.GetRect(Find.ByType<Placeholder>().At(0)));
        Assert.Equal(
            Rect.FromLTWH(800.0 - 24.0 - 24.0, 56.0, 24.0, 56.0),
            tester.GetRect(Find.ByType<Placeholder>().At(1)));

        // Two line
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(
                            trailing: oversizedWidget,
                            title: new Text("A"),
                            subtitle: new Text("A"),
                            dense: false),
                        new ListTile(
                            trailing: oversizedWidget,
                            title: new Text("B"),
                            subtitle: new Text("B"),
                            dense: false),
                    ]))));

        Assert.Equal(
            Rect.FromLTWH(800.0 - 24.0 - 24.0, 8.0, 24.0, 56.0),
            tester.GetRect(Find.ByType<Placeholder>().At(0)));
        Assert.Equal(
            Rect.FromLTWH(800.0 - 24.0 - 24.0, 72.0 + 8.0, 24.0, 56.0),
            tester.GetRect(Find.ByType<Placeholder>().At(1)));

        // Three line
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(
                            trailing: oversizedWidget,
                            title: new Text("A"),
                            subtitle: new Text("A"),
                            isThreeLine: true,
                            dense: false),
                        new ListTile(
                            trailing: oversizedWidget,
                            title: new Text("B"),
                            subtitle: new Text("B"),
                            isThreeLine: true,
                            dense: false),
                    ]))));

        Assert.Equal(
            Rect.FromLTWH(800.0 - 24.0 - 24.0, 8.0, 24.0, 56.0),
            tester.GetRect(Find.ByType<Placeholder>().At(0)));
        Assert.Equal(
            Rect.FromLTWH(800.0 - 24.0 - 24.0, 88.0 + 8.0, 24.0, 56.0),
            tester.GetRect(Find.ByType<Placeholder>().At(1)));
    }

    [Fact(DisplayName = "ListTile only accepts focus when enabled")]
    public void ListTileOnlyAcceptsFocusWhenEnabled()
    {
        using FrameworkDartTester tester = CreateTester();
        GlobalKey childKey = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(title: new Text("A", key: childKey), dense: true, onTap: () => { }),
                    ]))));
        tester.Pump(); // Let the focus take effect.

        FocusNode tileNode = Focus.Of(childKey.CurrentContext!);
        tileNode.RequestFocus();
        tester.Pump(); // Let the focus take effect.
        Assert.True(Focus.Of(childKey.CurrentContext!).HasPrimaryFocus);

        Assert.True(tileNode.HasPrimaryFocus);
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(
                            title: new Text("A", key: childKey),
                            dense: true,
                            enabled: false,
                            onTap: () => { }),
                    ]))));

        Assert.NotEqual(tileNode, FocusManager.Instance.PrimaryFocus);
        Assert.False(Focus.Of(childKey.CurrentContext!).HasPrimaryFocus);
    }

    [Fact(DisplayName = "ListTile can autofocus unless disabled.")]
    public void ListTileCanAutofocusUnlessDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        GlobalKey childKey = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(
                            title: new Text("A", key: childKey),
                            dense: true,
                            autofocus: true,
                            onTap: () => { }),
                    ]))));

        tester.Pump();
        Assert.True(Focus.Of(childKey.CurrentContext!).HasPrimaryFocus);

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(
                            title: new Text("A", key: childKey),
                            dense: true,
                            enabled: false,
                            autofocus: true,
                            onTap: () => { }),
                    ]))));

        tester.Pump();
        Assert.False(Focus.Of(childKey.CurrentContext!).HasPrimaryFocus);
    }

    [Fact(DisplayName = "ListTile is focusable and has correct focus color")]
    public void ListTileIsFocusableAndHasCorrectFocusColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "ListTile");
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        Widget BuildApp(bool enabled = true) => new MaterialApp(
            home: new Center(
                child: new StatefulBuilder(
                    builder: (context, setState) => new SizedBox(
                        width: 100,
                        height: 100,
                        child: new Material.Material(
                            color: MaterialColors.White,
                            child: new ListTile(
                                onTap: enabled ? () => { } : null,
                                focusColor: MaterialColors.Orange[500],
                                autofocus: true,
                                focusNode: focusNode))))));

        tester.PumpWidget(BuildApp());

        tester.PumpAndSettle();
        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            Find.ByType<Material.Material>(),
            PaintPattern.Paints
                .RRect(rrect: RRect.FromLTRBR(0.0, 0.0, 100.0, 100.0, Radius.Zero), color: new Color(0xffffffff))
                .Rect(color: new Color(0x00000000))
                .Rect(color: MaterialColors.Orange[500], rect: Rect.FromLTRB(0.0, 0.0, 100.0, 100.0)));

        // Check when the list tile is disabled.
        tester.PumpWidget(BuildApp(enabled: false));
        tester.PumpAndSettle();
        Assert.False(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            Find.ByType<Material.Material>(),
            PaintPattern.Paints
                .RRect(rrect: RRect.FromLTRBR(0.0, 0.0, 100.0, 100.0, Radius.Zero), color: new Color(0xffffffff))
                .Rect(color: new Color(0x00000000)));

        focusNode.Dispose();
    }

    [Fact(DisplayName = "ListTile can be hovered and has correct hover color")]
    public void ListTileCanBeHoveredAndHasCorrectHoverColor()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        Widget BuildApp(bool enabled = true) => new MaterialApp(
            home: new Center(
                child: new StatefulBuilder(
                    builder: (context, setState) => new SizedBox(
                        width: 100,
                        height: 100,
                        child: new Material.Material(
                            color: MaterialColors.White,
                            child: new ListTile(
                                onTap: enabled ? () => { } : null,
                                hoverColor: MaterialColors.Orange[500],
                                autofocus: true))))));

        tester.PumpWidget(BuildApp());

        tester.Pump();
        tester.PumpAndSettle();
        PaintAssert.Paints(
            Find.ByType<Material.Material>(),
            PaintPattern.Paints
                .RRect(rrect: RRect.FromLTRBR(0.0, 0.0, 100.0, 100.0, Radius.Zero), color: new Color(0xffffffff))
                .Rect(color: new Color(0x00000000))
                .Rect(color: new Color(0x1f000000), rect: Rect.FromLTRB(0.0, 0.0, 100.0, 100.0)));

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.MoveTo(tester.GetCenter(Find.ByType<ListTile>()));

        tester.PumpWidget(BuildApp());
        tester.Pump();
        tester.PumpAndSettle();
        PaintAssert.Paints(
            Find.ByType<Material.Material>(),
            PaintPattern.Paints
                .RRect(rrect: RRect.FromLTRBR(0.0, 0.0, 100.0, 100.0, Radius.Zero), color: new Color(0xffffffff))
                .Rect(color: new Color(0x00000000))
                .Rect(color: new Color(0x1f000000), rect: Rect.FromLTRB(0.0, 0.0, 100.0, 100.0))
                .Rect(color: MaterialColors.Orange[500], rect: Rect.FromLTRB(0.0, 0.0, 100.0, 100.0)));

        tester.PumpWidget(BuildApp(enabled: false));
        tester.Pump();
        tester.PumpAndSettle();
        PaintAssert.Paints(
            Find.ByType<Material.Material>(),
            PaintPattern.Paints
                .RRect(rrect: RRect.FromLTRBR(0.0, 0.0, 100.0, 100.0, Radius.Zero), color: new Color(0xffffffff))
                .Rect(color: new Color(0x00000000))
                .Rect(
                    color: MaterialColors.Orange[500]!.WithAlpha(0),
                    rect: Rect.FromLTRB(0.0, 0.0, 100.0, 100.0)));
    }

    [Fact(DisplayName = "ListTile can be splashed and has correct splash color")]
    public void ListTileCanBeSplashedAndHasCorrectSplashColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget buildApp = new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new Center(
                    child: SizedBox.Square(
                        dimension: 100,
                        child: new ListTile(onTap: () => { }, splashColor: new Color(0xff88ff88))))));

        tester.PumpWidget(buildApp);
        tester.PumpAndSettle();
        TestGesture gesture = tester.StartGesture(
            tester.GetRect(Find.ByType<ListTile>()).Center,
            PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromMilliseconds(200));
        PaintAssert.Paints(
            Find.ByType<Material.Material>(),
            PaintPattern.Paints.Circle(x: 50, y: 50, color: new Color(0xff88ff88)));
        gesture.Up();
    }

    [Fact(DisplayName = "ListTile can be triggered by keyboard shortcuts")]
    public void ListTileCanBeTriggeredByKeyboardShortcuts()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var tileKey = new ValueKey<string>("ListTile");
        bool tapped = false;
        Widget BuildApp(bool enabled = true) => new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new StatefulBuilder(
                        builder: (context, setState) => new SizedBox(
                            width: 200,
                            height: 100,
                            child: new ListTile(
                                key: tileKey,
                                onTap: enabled ? () => setState(() => tapped = true) : null,
                                hoverColor: MaterialColors.Orange[500],
                                autofocus: true))))));

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();

        tester.SendKeyEvent(LogicalKeyboardKey.Space);
        tester.PumpAndSettle();

        Assert.True(tapped);
    }

    [Fact(DisplayName = "ListTile responds to density changes.")]
    public void ListTileRespondsToDensityChanges()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new ValueKey<string>("test");
        void BuildTest(VisualDensity visualDensity) => tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new ListTile(
                        key: key,
                        onTap: () => { },
                        autofocus: true,
                        visualDensity: visualDensity)))));

        BuildTest(VisualDensity.Standard);
        RenderBox box = tester.RenderObject<RenderBox>(Find.ByKey(key));
        tester.PumpAndSettle();
        Assert.Equal(new Size(800, 56), box.Size);

        BuildTest(new VisualDensity(horizontal: 3.0, vertical: 3.0));
        tester.PumpAndSettle();
        Assert.Equal(new Size(800, 68), box.Size);

        BuildTest(new VisualDensity(horizontal: -3.0, vertical: -3.0));
        tester.PumpAndSettle();
        Assert.Equal(new Size(800, 44), box.Size);

        BuildTest(new VisualDensity(horizontal: 3.0, vertical: -3.0));
        tester.PumpAndSettle();
        Assert.Equal(new Size(800, 44), box.Size);
    }

    [Fact(DisplayName = "ListTile shape is painted correctly")]
    public void ListTileShapeIsPaintedCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/63877
        ShapeBorder rectShape = new RoundedRectangleBorder();
        ShapeBorder stadiumShape = new StadiumBorder();
        Color tileColor = MaterialColors.Red.Shade500;

        Widget BuildListTile(ShapeBorder shape) => new MaterialApp(
            home: new Material.Material(
                child: new Center(child: new ListTile(shape: shape, tileColor: tileColor))));

        // Test rectangle shape
        tester.PumpWidget(BuildListTile(rectShape));
        Rect rect = tester.GetRect(Find.ByType<ListTile>());

        // Check if a rounded rectangle was painted with the correct color and shape
        PaintAssert.Paints(
            Find.ByType<Material.Material>(),
            PaintPattern.Paints.Rect(color: tileColor, rect: rect));

        // Test stadium shape
        tester.PumpWidget(BuildListTile(stadiumShape));
        rect = tester.GetRect(Find.ByType<ListTile>());

        // Check if a rounded rectangle was painted with the correct color and shape
        PaintAssert.Paints(
            Find.ByType<Material.Material>(),
            PaintPattern.Paints
                .ClipRect()
                .RRect(
                    color: tileColor,
                    rrect: RRect.FromRectAndRadius(rect, Radius.Circular(rect.ShortestSide / 2.0))));
    }

    [DebugOnlyFact(DisplayName = "ListTile changes mouse cursor when hovered")]
    public void ListTileChangesMouseCursorWhenHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        // Test ListTile() constructor
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new MouseRegion(
                        cursor: SystemMouseCursors.Forbidden,
                        child: new ListTile(onTap: () => { }, mouseCursor: SystemMouseCursors.Text))))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.ByType<ListTile>()));

        tester.Pump();

        Assert.Equal(SystemMouseCursors.Text, ActiveCursor(gesture));

        // Test default cursor
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new MouseRegion(
                        cursor: SystemMouseCursors.Forbidden,
                        child: new ListTile(onTap: () => { }))))));

        Assert.Equal(SystemMouseCursors.Click, ActiveCursor(gesture));

        // Test default cursor when disabled
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new MouseRegion(
                        cursor: SystemMouseCursors.Forbidden,
                        child: new ListTile(enabled: false))))));

        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));

        // Test default cursor when onTap or onLongPress is null
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new MouseRegion(cursor: SystemMouseCursors.Forbidden, child: new ListTile())))));

        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));
    }

    [Fact(DisplayName = "ListTile onFocusChange callback")]
    public void ListTileOnFocusChangeCallback()
    {
        using FrameworkDartTester tester = CreateTester();
        var node = new FocusNode(debugLabel: "ListTile Focus");
        bool gotFocus = false;
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ListTile(
                    focusNode: node,
                    onFocusChange: focused => gotFocus = focused,
                    onTap: () => { }))));

        node.RequestFocus();
        tester.Pump();
        Assert.True(gotFocus);
        Assert.True(node.HasFocus);

        node.Unfocus();
        tester.Pump();
        Assert.False(gotFocus);
        Assert.False(node.HasFocus);

        node.Dispose();
    }

    [Fact(DisplayName = "ListTile respects tileColor & selectedTileColor")]
    public void ListTileRespectsTileColorSelectedTileColor()
    {
        using FrameworkDartTester tester = CreateTester();
        bool isSelected = false;
        Color tileColor = MaterialColors.Green.Shade500;
        Color selectedTileColor = MaterialColors.Red.Shade500;

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new StatefulBuilder(
                        builder: (context, setState) => new ListTile(
                            selected: isSelected,
                            selectedTileColor: selectedTileColor,
                            tileColor: tileColor,
                            onTap: () => setState(() => isSelected = !isSelected),
                            title: new Text("Title")))))));

        // Initially, when isSelected is false, the ListTile should respect tileColor.
        PaintAssert.Paints(Find.ByType<Material.Material>(), PaintPattern.Paints.Rect(color: tileColor));

        // Tap on tile to change isSelected.
        tester.Tap(Find.ByType<ListTile>());
        tester.PumpAndSettle();

        // When isSelected is true, the ListTile should respect selectedTileColor.
        PaintAssert.Paints(Find.ByType<Material.Material>(), PaintPattern.Paints.Rect(color: selectedTileColor));
    }

    [Fact(DisplayName = "ListTile shows Material ripple effects on top of tileColor")]
    public void ListTileShowsMaterialRippleEffectsOnTopOfTileColor()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/73616
        Color tileColor = MaterialColors.Red.Shade500;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new Center(
                    child: new ListTile(tileColor: tileColor, onTap: () => { }, title: new Text("Title"))))));

        // Before ListTile is tapped, it should be tileColor
        PaintAssert.Paints(Find.ByType<Material.Material>(), PaintPattern.Paints.Rect(color: tileColor));

        // Tap on tile to trigger ink effect and wait for it to be underway.
        tester.Tap(Find.ByType<ListTile>());
        tester.Pump(TimeSpan.FromMilliseconds(200));

        // After tap, the tile could be drawn in tileColor, with the ripple (circle) on top
        PaintAssert.Paints(Find.ByType<Material.Material>(), PaintPattern.Paints.Rect(color: tileColor).Circle());
    }

    [Fact(DisplayName = "ListTile default tile color")]
    public void ListTileDefaultTileColor()
    {
        using FrameworkDartTester tester = CreateTester();
        bool isSelected = false;
        var theme = new ThemeData();
        Color defaultColor = MaterialColors.Transparent;

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(
                child: new Center(
                    child: new StatefulBuilder(
                        builder: (context, setState) => new ListTile(
                            selected: isSelected,
                            onTap: () => setState(() => isSelected = !isSelected),
                            title: new Text("Title")))))));

        PaintAssert.Paints(Find.ByType<Material.Material>(), PaintPattern.Paints.Rect(color: defaultColor));

        // Tap on tile to change isSelected.
        tester.Tap(Find.ByType<ListTile>());
        tester.PumpAndSettle();

        PaintAssert.Paints(Find.ByType<Material.Material>(), PaintPattern.Paints.Rect(color: defaultColor));
    }

    [DebugOnlyFact(DisplayName = "Default tile color when ListTile is wrapped with an elevated widget")]
    public void DefaultTileColorWhenListTileIsWrappedWithAnElevatedWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/117700
        bool isSelected = false;
        var theme = new ThemeData();
        Color defaultColor = MaterialColors.Transparent;

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(
                child: new StatefulBuilder(
                    builder: (context, setState) => new Card(
                        elevation: 8.0,
                        child: new ListTile(
                            selected: isSelected,
                            onTap: () => setState(() => isSelected = !isSelected),
                            title: new Text("Title")))))));

        PaintAssert.Paints(
            Find.ByType<Material.Material>(),
            PaintPattern.Paints
                .Path(color: new Color(0xff000000))
                .Path(color: new Color(0xfff7f2fa))
                .Save()
                .Save());
        PaintAssert.Paints(Find.ByType<Material.Material>(), PaintPattern.Paints.Rect(color: defaultColor));

        // Tap on tile to change isSelected.
        tester.Tap(Find.ByType<ListTile>());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            Find.ByType<Material.Material>(),
            PaintPattern.Paints
                .Path(color: new Color(0xff000000))
                .Path(color: new Color(0xfff7f2fa))
                .Save()
                .Save());
        PaintAssert.Paints(Find.ByType<Material.Material>(), PaintPattern.Paints.Rect(color: defaultColor));
    }

    [Fact(DisplayName = "ListTile layout at zero size")]
    public void ListTileLayoutAtZeroSize()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/66636
        var key = new ValueKey<string>("key");

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: SizedBox.Shrink(child: new ListTile(key: key, tileColor: MaterialColors.Green)))));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByKey(key));
        Assert.Equal(0.0, renderBox.Size.Width);
        Assert.Equal(0.0, renderBox.Size.Height);
    }

    private FeedbackTester _feedback = new();

    [Fact(DisplayName = "feedback ListTile with disabled feedback")]
    public void FeedbackListTileWithDisabledFeedback()
    {
        using FrameworkDartTester tester = CreateTester();
        const bool enableFeedback = false;

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ListTile(title: new Text("Title"), onTap: () => { }, enableFeedback: enableFeedback))));

        tester.Tap(Find.ByType<ListTile>());
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(0, _feedback.ClickSoundCount);
        Assert.Equal(0, _feedback.HapticCount);
    }

    [Fact(DisplayName = "feedback ListTile with enabled feedback")]
    public void FeedbackListTileWithEnabledFeedback()
    {
        using FrameworkDartTester tester = CreateTester();
        const bool enableFeedback = true;

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ListTile(title: new Text("Title"), onTap: () => { }, enableFeedback: enableFeedback))));

        tester.Tap(Find.ByType<ListTile>());
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(1, _feedback.ClickSoundCount);
        Assert.Equal(0, _feedback.HapticCount);
    }

    [Fact(DisplayName = "feedback ListTile with enabled feedback by default")]
    public void FeedbackListTileWithEnabledFeedbackByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(child: new ListTile(title: new Text("Title"), onTap: () => { }))));

        tester.Tap(Find.ByType<ListTile>());
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(1, _feedback.ClickSoundCount);
        Assert.Equal(0, _feedback.HapticCount);
    }

    [Fact(DisplayName = "feedback ListTile with disabled feedback using ListTileTheme")]
    public void FeedbackListTileWithDisabledFeedbackUsingListTileTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        const bool enableFeedbackTheme = false;

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ListTileTheme(
                    data: new ListTileThemeData(EnableFeedback: enableFeedbackTheme),
                    child: new ListTile(title: new Text("Title"), onTap: () => { })))));

        tester.Tap(Find.ByType<ListTile>());
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(0, _feedback.ClickSoundCount);
        Assert.Equal(0, _feedback.HapticCount);
    }

    [Fact(DisplayName = "feedback ListTile.enableFeedback overrides ListTileTheme.enableFeedback")]
    public void FeedbackListTileEnableFeedbackOverridesListTileThemeEnableFeedback()
    {
        using FrameworkDartTester tester = CreateTester();
        const bool enableFeedbackTheme = false;
        const bool enableFeedback = true;

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ListTileTheme(
                    data: new ListTileThemeData(EnableFeedback: enableFeedbackTheme),
                    child: new ListTile(
                        enableFeedback: enableFeedback,
                        title: new Text("Title"),
                        onTap: () => { })))));

        tester.Tap(Find.ByType<ListTile>());
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(1, _feedback.ClickSoundCount);
        Assert.Equal(0, _feedback.HapticCount);
    }

    [DebugOnlyFact(DisplayName = "feedback ListTile.mouseCursor overrides ListTileTheme.mouseCursor")]
    public void FeedbackListTileMouseCursorOverridesListTileThemeMouseCursor()
    {
        using FrameworkDartTester tester = CreateTester();
        Key tileKey = new UniqueKey();

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ListTileTheme(
                    data: new ListTileThemeData(MouseCursor: WidgetStateMouseCursor.Clickable),
                    child: new ListTile(
                        key: tileKey,
                        mouseCursor: WidgetStateMouseCursor.Textable,
                        title: new Text("Title"),
                        onTap: () => { })))));

        Offset listTile = tester.GetCenter(Find.ByKey(tileKey));
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(listTile);
        tester.PumpAndSettle();
        Assert.Equal(SystemMouseCursors.Text, ActiveCursor(gesture));
    }

    [Fact(DisplayName = "ListTile horizontalTitleGap = 0.0")]
    public void ListTileHorizontalTitleGap00()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(
            TextDirection textDirection,
            double? themeHorizontalTitleGap = null,
            double? widgetHorizontalTitleGap = null) => new MaterialApp(
            home: new Directionality(
                textDirection: textDirection,
                child: new Material.Material(
                    child: new ListTileTheme(
                        data: new ListTileThemeData(HorizontalTitleGap: themeHorizontalTitleGap),
                        child: new Container(
                            alignment: Alignment.TopLeft,
                            child: new ListTile(
                                horizontalTitleGap: widgetHorizontalTitleGap,
                                leading: new Text("L"),
                                title: new Text("title"),
                                trailing: new Text("T")))))));

        double Left(string text) => tester.GetTopLeft(Find.Text(text)).Dx;
        double Right(string text) => tester.GetTopRight(Find.Text(text)).Dx;

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, widgetHorizontalTitleGap: 0));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(40.0, Left("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, themeHorizontalTitleGap: 0));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(40.0, Left("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, themeHorizontalTitleGap: 10, widgetHorizontalTitleGap: 0));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(40.0, Left("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl, widgetHorizontalTitleGap: 0));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(760.0, Right("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl, themeHorizontalTitleGap: 0));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(760.0, Right("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl, themeHorizontalTitleGap: 10, widgetHorizontalTitleGap: 0));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(760.0, Right("title"));
    }

    [Fact(DisplayName = "ListTile horizontalTitleGap = (default) && ListTile minLeadingWidth = (default)")]
    public void ListTileHorizontalTitleGapDefaultListTileMinLeadingWidthDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(TextDirection textDirection) => new MaterialApp(
            home: new Directionality(
                textDirection: textDirection,
                child: new Material.Material(
                    child: new Container(
                        alignment: Alignment.TopLeft,
                        child: new ListTile(
                            leading: new Text("L"),
                            title: new Text("title"),
                            trailing: new Text("T"))))));

        double Left(string text) => tester.GetTopLeft(Find.Text(text)).Dx;
        double Right(string text) => tester.GetTopRight(Find.Text(text)).Dx;

        tester.PumpWidget(BuildFrame(TextDirection.Ltr));

        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        // horizontalTitleGap: ListTileDefaultValue.horizontalTitleGap (16.0)
        Assert.Equal(56.0, Left("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl));

        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        // horizontalTitleGap: ListTileDefaultValue.horizontalTitleGap (16.0)
        Assert.Equal(744.0, Right("title"));
    }

    [Fact(DisplayName = "ListTile horizontalTitleGap with visualDensity")]
    public void ListTileHorizontalTitleGapWithVisualDensity()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(double? horizontalTitleGap = null, VisualDensity? visualDensity = null) => new MaterialApp(
            home: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Material.Material(
                    child: new Container(
                        alignment: Alignment.TopLeft,
                        child: new ListTile(
                            visualDensity: visualDensity,
                            horizontalTitleGap: horizontalTitleGap,
                            leading: new Text("L"),
                            title: new Text("title"),
                            trailing: new Text("T"))))));

        double Left(string text) => tester.GetTopLeft(Find.Text(text)).Dx;

        tester.PumpWidget(BuildFrame(
            horizontalTitleGap: 10.0,
            visualDensity: new VisualDensity(horizontal: VisualDensity.MinimumDensity)));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(42.0, Left("title"));

        // Pump another frame of the same widget to ensure the underlying render
        // object did not cache the original horizontalTitleGap calculation based on the
        // visualDensity
        tester.PumpWidget(BuildFrame(
            horizontalTitleGap: 10.0,
            visualDensity: new VisualDensity(horizontal: VisualDensity.MinimumDensity)));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(42.0, Left("title"));
    }

    [Fact(DisplayName = "ListTile minVerticalPadding = 80.0")]
    public void ListTileMinVerticalPadding800()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(
            TextDirection textDirection,
            double? themeMinVerticalPadding = null,
            double? widgetMinVerticalPadding = null) => new MaterialApp(
            home: new Directionality(
                textDirection: textDirection,
                child: new Material.Material(
                    child: new ListTileTheme(
                        data: new ListTileThemeData(MinVerticalPadding: themeMinVerticalPadding),
                        child: new Container(
                            alignment: Alignment.TopLeft,
                            child: new ListTile(
                                minVerticalPadding: widgetMinVerticalPadding,
                                leading: new Text("L"),
                                title: new Text("title"),
                                trailing: new Text("T")))))));

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, widgetMinVerticalPadding: 80));
        // 80 + 80 + 16(Title) = 176
        Assert.Equal(new Size(800.0, 184.0), tester.GetSize(Find.ByType<ListTile>()));

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, themeMinVerticalPadding: 80));
        Assert.Equal(new Size(800.0, 184.0), tester.GetSize(Find.ByType<ListTile>()));

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, themeMinVerticalPadding: 0, widgetMinVerticalPadding: 80));
        Assert.Equal(new Size(800.0, 184.0), tester.GetSize(Find.ByType<ListTile>()));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl, widgetMinVerticalPadding: 80));
        // 80 + 80 + 16(Title) = 176
        Assert.Equal(new Size(800.0, 184.0), tester.GetSize(Find.ByType<ListTile>()));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl, themeMinVerticalPadding: 80));
        Assert.Equal(new Size(800.0, 184.0), tester.GetSize(Find.ByType<ListTile>()));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl, themeMinVerticalPadding: 0, widgetMinVerticalPadding: 80));
        Assert.Equal(new Size(800.0, 184.0), tester.GetSize(Find.ByType<ListTile>()));
    }

    [Fact(DisplayName = "ListTile minLeadingWidth = 60.0")]
    public void ListTileMinLeadingWidth600()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(
            TextDirection textDirection,
            double? themeMinLeadingWidth = null,
            double? widgetMinLeadingWidth = null) => new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: textDirection,
                child: new Material.Material(
                    child: new ListTileTheme(
                        data: new ListTileThemeData(MinLeadingWidth: themeMinLeadingWidth),
                        child: new Container(
                            alignment: Alignment.TopLeft,
                            child: new ListTile(
                                minLeadingWidth: widgetMinLeadingWidth,
                                leading: new Text("L"),
                                title: new Text("title"),
                                trailing: new Text("T")))))));

        double Left(string text) => tester.GetTopLeft(Find.Text(text)).Dx;
        double Right(string text) => tester.GetTopRight(Find.Text(text)).Dx;

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, widgetMinLeadingWidth: 60));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        // 92.0 = 16.0(Default contentPadding) + 16.0(Default horizontalTitleGap) + 60.0
        Assert.Equal(92.0, Left("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, themeMinLeadingWidth: 60));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(92.0, Left("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, themeMinLeadingWidth: 0, widgetMinLeadingWidth: 60));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(92.0, Left("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl, widgetMinLeadingWidth: 60));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        // 708.0 = 800.0 - (16.0(Default contentPadding) + 16.0(Default horizontalTitleGap) + 60.0)
        Assert.Equal(708.0, Right("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl, themeMinLeadingWidth: 60));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(708.0, Right("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl, themeMinLeadingWidth: 0, widgetMinLeadingWidth: 60));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(708.0, Right("title"));
    }

    [Fact(DisplayName = "ListTile minTileHeight")]
    public void ListTileMinTileHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(TextDirection textDirection, double? minTileHeight = null) => new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: textDirection,
                child: new Material.Material(
                    child: new Container(
                        alignment: Alignment.TopLeft,
                        child: new ListTile(minTileHeight: minTileHeight)))));

        // Default list tile with height = 56.0
        tester.PumpWidget(BuildFrame(TextDirection.Ltr));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));

        // Set list tile height = 30.0
        tester.PumpWidget(BuildFrame(TextDirection.Ltr, minTileHeight: 30));
        Assert.Equal(new Size(800.0, 30.0), tester.GetSize(Find.ByType<ListTile>()));

        // Set list tile height = 60.0
        tester.PumpWidget(BuildFrame(TextDirection.Ltr, minTileHeight: 60));
        Assert.Equal(new Size(800.0, 60.0), tester.GetSize(Find.ByType<ListTile>()));
    }

    [Fact(DisplayName = "ListTile computeMinIntrinsicHeight respects minTileHeight and padding")]
    public void ListTileComputeMinIntrinsicHeightRespectsMinTileHeightAndPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(double? minTileHeight = null) => new MaterialApp(
            theme: new ThemeData(listTileTheme: new ListTileThemeData(MinTileHeight: minTileHeight)),
            home: new Material.Material(
                type: MaterialType.Transparency,
                child: new Column(
                    children: [
                        new IntrinsicHeight(
                            child: new Row(
                                children: [
                                    new Expanded(
                                        child: new Column(children: [new ListTile(title: new Text("item.label"))])),
                                    new Expanded(
                                        child: new Column(children: [new ListTile(title: new Text("item.label"))])),
                                ])),
                    ])));

        tester.PumpWidget(BuildFrame(minTileHeight: 30));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "colors are applied to leading and trailing text widgets")]
    public void ColorsAreAppliedToLeadingAndTrailingTextWidgets()
    {
        using FrameworkDartTester tester = CreateTester();
        Key leadingKey = new UniqueKey();
        Key trailingKey = new UniqueKey();

        ThemeData theme = null!;
        Widget BuildFrame(bool enabled = true, bool selected = false) => new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new Center(
                    child: new Builder(builder: context =>
                    {
                        theme = Theme.Of(context);
                        return new ListTile(
                            enabled: enabled,
                            selected: selected,
                            leading: new TestText("leading", key: leadingKey),
                            title: new TestText("title"),
                            trailing: new TestText("trailing", key: trailingKey));
                    }))));

        Color TextColor(Key key) => tester.State<TestTextState>(Find.ByKey(key)).TextStyle.Color!;

        tester.PumpWidget(BuildFrame());
        // Enabled color should be default bodyMedium color.
        Assert.Equal(theme.TextTheme.BodyMedium!.Color, TextColor(leadingKey));
        Assert.Equal(theme.TextTheme.BodyMedium!.Color, TextColor(trailingKey));

        tester.PumpWidget(BuildFrame(selected: true));
        // Wait for text color to animate.
        tester.PumpAndSettle();
        // Selected color should be ThemeData.primaryColor by default.
        Assert.Equal(theme.PrimaryColor, TextColor(leadingKey));
        Assert.Equal(theme.PrimaryColor, TextColor(trailingKey));

        tester.PumpWidget(BuildFrame(enabled: false));
        // Wait for text color to animate.
        tester.PumpAndSettle();
        // Disabled color should be ThemeData.disabledColor by default.
        Assert.Equal(theme.DisabledColor, TextColor(leadingKey));
        Assert.Equal(theme.DisabledColor, TextColor(trailingKey));
    }

    [Fact(DisplayName = "selected, enabled ListTile default icon color")]
    public void SelectedEnabledListTileDefaultIconColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        ColorScheme colorScheme = theme.ColorScheme;
        Key leadingKey = new UniqueKey();
        Key titleKey = new UniqueKey();
        Key subtitleKey = new UniqueKey();
        Key trailingKey = new UniqueKey();

        Widget BuildFrame(bool selected) => new MaterialApp(
            theme: theme,
            home: new Material.Material(
                child: new Center(
                    child: new ListTile(
                        selected: selected,
                        leading: new TestIcon(key: leadingKey),
                        title: new TestIcon(key: titleKey),
                        subtitle: new TestIcon(key: subtitleKey),
                        trailing: new TestIcon(key: trailingKey)))));

        Color IconColor(Key key) => tester.State<TestIconState>(Find.ByKey(key)).IconTheme.Color!;

        tester.PumpWidget(BuildFrame(selected: true));
        Assert.Equal(colorScheme.Primary, IconColor(leadingKey));
        Assert.Equal(colorScheme.Primary, IconColor(titleKey));
        Assert.Equal(colorScheme.Primary, IconColor(subtitleKey));
        Assert.Equal(colorScheme.Primary, IconColor(trailingKey));

        tester.PumpWidget(BuildFrame(selected: false));
        Assert.Equal(colorScheme.OnSurfaceVariant, IconColor(leadingKey));
        Assert.Equal(colorScheme.OnSurfaceVariant, IconColor(titleKey));
        Assert.Equal(colorScheme.OnSurfaceVariant, IconColor(subtitleKey));
        Assert.Equal(colorScheme.OnSurfaceVariant, IconColor(trailingKey));
    }

    [Fact(DisplayName = "ListTile font size")]
    public void ListTileFontSize()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame() => new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new Builder(
                        builder: context => new ListTile(
                            leading: new TestText("leading"),
                            title: new TestText("title"),
                            subtitle: new TestText("subtitle"),
                            trailing: new TestText("trailing"))))));

        // ListTile default text sizes.
        tester.PumpWidget(BuildFrame());
        RenderParagraph leading = GetTextRenderObject(tester, "leading");
        Assert.Equal(11.0, leading.Text.Style!.FontSize);
        RenderParagraph title = GetTextRenderObject(tester, "title");
        Assert.Equal(16.0, title.Text.Style!.FontSize);
        RenderParagraph subtitle = GetTextRenderObject(tester, "subtitle");
        Assert.Equal(14.0, subtitle.Text.Style!.FontSize);
        RenderParagraph trailing = GetTextRenderObject(tester, "trailing");
        Assert.Equal(11.0, trailing.Text.Style!.FontSize);
    }

    [Fact(DisplayName = "ListTile text color")]
    public void ListTileTextColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame() => new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new Builder(
                        builder: context => new ListTile(
                            leading: new TestText("leading"),
                            title: new TestText("title"),
                            subtitle: new TestText("subtitle"),
                            trailing: new TestText("trailing"))))));

        var theme = new ThemeData();

        // ListTile default text colors.
        tester.PumpWidget(BuildFrame());
        RenderParagraph leading = GetTextRenderObject(tester, "leading");
        Assert.Equal(theme.ColorScheme.OnSurfaceVariant, leading.Text.Style!.Color);
        RenderParagraph title = GetTextRenderObject(tester, "title");
        Assert.Equal(theme.ColorScheme.OnSurface, title.Text.Style!.Color);
        RenderParagraph subtitle = GetTextRenderObject(tester, "subtitle");
        Assert.Equal(theme.ColorScheme.OnSurfaceVariant, subtitle.Text.Style!.Color);
        RenderParagraph trailing = GetTextRenderObject(tester, "trailing");
        Assert.Equal(theme.ColorScheme.OnSurfaceVariant, trailing.Text.Style!.Color);
    }

    [DebugOnlyFact(DisplayName = "Default ListTile debugFillProperties")]
    public void DefaultListTileDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new ListTile().DebugFillProperties(builder);

        List<string> description = DescriptionOf(builder);

        Assert.Empty(description);
    }

    [DebugOnlyFact(DisplayName = "ListTile implements debugFillProperties")]
    public void ListTileImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new ListTile(
            leading: new Text("leading"),
            title: new Text("title"),
            subtitle: new Text("trailing"),
            trailing: new Text("trailing"),
            isThreeLine: true,
            dense: true,
            visualDensity: VisualDensity.Standard,
            shape: new RoundedRectangleBorder(),
            style: ListTileStyle.List,
            selectedColor: new Color(0xff0000ff),
            iconColor: new Color(0xff00ff00),
            textColor: new Color(0xffff0000),
            titleTextStyle: new TextStyle(FontSize: 22),
            subtitleTextStyle: new TextStyle(FontSize: 18),
            leadingAndTrailingTextStyle: new TextStyle(FontSize: 16),
            contentPadding: EdgeInsets.Zero,
            enabled: false,
            selected: true,
            focusColor: new Color(0xff00ffff),
            hoverColor: new Color(0xff0000ff),
            autofocus: true,
            tileColor: new Color(0xffffff00),
            selectedTileColor: new Color(0xff123456),
            enableFeedback: false,
            horizontalTitleGap: 4.0,
            minVerticalPadding: 2.0,
            minLeadingWidth: 6.0,
            titleAlignment: ListTileTitleAlignment.Bottom).DebugFillProperties(
            builder);

        List<string> description = DescriptionOf(builder);

        Assert.Equal(
            [
                "isThreeLine: THREE_LINE",
                "dense: true",
                "visualDensity: VisualDensity#00000(h: 0.0, v: 0.0)",
                "shape: RoundedRectangleBorder(BorderSide(width: 0.0, style: none), BorderRadius.zero)",
                "style: ListTileStyle.list",
                $"selectedColor: {new Color(0xff0000ff)}",
                $"iconColor: {new Color(0xff00ff00)}",
                $"textColor: {new Color(0xffff0000)}",
                "titleTextStyle: TextStyle(inherit: true, size: 22.0)",
                "subtitleTextStyle: TextStyle(inherit: true, size: 18.0)",
                "leadingAndTrailingTextStyle: TextStyle(inherit: true, size: 16.0)",
                "contentPadding: EdgeInsets.zero",
                "enabled: false",
                "selected: true",
                $"focusColor: {new Color(0xff00ffff)}",
                $"hoverColor: {new Color(0xff0000ff)}",
                "autofocus: true",
                $"tileColor: {new Color(0xffffff00)}",
                $"selectedTileColor: {new Color(0xff123456)}",
                "enableFeedback: false",
                "horizontalTitleGap: 4.0",
                "minVerticalPadding: 2.0",
                "minLeadingWidth: 6.0",
                "titleAlignment: ListTileTitleAlignment.bottom",
            ],
            description.Select(FrameworkDartTester.IgnoringHashCodes).ToList());
    }

    [Fact(DisplayName = "ListTile.textColor respects WidgetStateColor")]
    public void ListTileTextColorRespectsWidgetStateColor()
    {
        using FrameworkDartTester tester = CreateTester();
        bool enabled = false;
        bool selected = false;
        Color defaultColor = MaterialColors.Blue;
        Color selectedColor = MaterialColors.Green;
        Color disabledColor = MaterialColors.Red;

        Widget BuildFrame() => new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new Builder(
                        builder: context => new ListTile(
                            enabled: enabled,
                            selected: selected,
                            textColor: WidgetStateColor.ResolveWith(states =>
                            {
                                if (states.Contains(WidgetState.Disabled))
                                {
                                    return disabledColor;
                                }

                                if (states.Contains(WidgetState.Selected))
                                {
                                    return selectedColor;
                                }

                                return defaultColor;
                            }),
                            title: new TestText("title"),
                            subtitle: new TestText("subtitle"))))));

        // Test disabled state.
        tester.PumpWidget(BuildFrame());
        RenderParagraph title = GetTextRenderObject(tester, "title");
        Assert.Equal(disabledColor, title.Text.Style!.Color);

        // Test enabled state.
        enabled = true;
        tester.PumpWidget(BuildFrame());
        tester.PumpAndSettle();
        title = GetTextRenderObject(tester, "title");
        Assert.Equal(defaultColor, title.Text.Style!.Color);

        // Test selected state.
        selected = true;
        tester.PumpWidget(BuildFrame());
        tester.PumpAndSettle();
        title = GetTextRenderObject(tester, "title");
        Assert.Equal(selectedColor, title.Text.Style!.Color);
    }

    [Fact(DisplayName = "ListTile.iconColor respects WidgetStateColor")]
    public void ListTileIconColorRespectsWidgetStateColor()
    {
        using FrameworkDartTester tester = CreateTester();
        bool enabled = false;
        bool selected = false;
        Color defaultColor = MaterialColors.Blue;
        Color selectedColor = MaterialColors.Green;
        Color disabledColor = MaterialColors.Red;
        Key leadingKey = new UniqueKey();

        Widget BuildFrame() => new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new Builder(
                        builder: context => new ListTile(
                            enabled: enabled,
                            selected: selected,
                            iconColor: WidgetStateColor.ResolveWith(states =>
                            {
                                if (states.Contains(WidgetState.Disabled))
                                {
                                    return disabledColor;
                                }

                                if (states.Contains(WidgetState.Selected))
                                {
                                    return selectedColor;
                                }

                                return defaultColor;
                            }),
                            leading: new TestIcon(key: leadingKey))))));

        Color IconColor(Key key) => tester.State<TestIconState>(Find.ByKey(key)).IconTheme.Color!;

        // Test disabled state.
        tester.PumpWidget(BuildFrame());
        Assert.Equal(disabledColor, IconColor(leadingKey));

        // Test enabled state.
        enabled = true;
        tester.PumpWidget(BuildFrame());
        tester.PumpAndSettle();
        Assert.Equal(defaultColor, IconColor(leadingKey));

        // Test selected state.
        selected = true;
        tester.PumpWidget(BuildFrame());
        tester.PumpAndSettle();
        Assert.Equal(selectedColor, IconColor(leadingKey));
    }

    [Fact(
        DisplayName = "ListTile.iconColor respects iconColor property with icon buttons Material 3 in presence "
            + "of IconButtonTheme override")]
    public void ListTileIconColorRespectsIconColorPropertyWithIconButtonsMaterial3InPresenceIconButtonThemeOver()
    {
        using FrameworkDartTester tester = CreateTester();
        Color iconButtonThemeColor = MaterialColors.Blue;
        Color listTileIconColor = MaterialColors.Green;
        var leadingIcon = new Icon(Icons.Favorite);
        var trailingIcon = new Icon(Icons.Close);

        Widget BuildFrame() => new MaterialApp(
            theme: new ThemeData(
                iconButtonTheme: new IconButtonThemeData(
                    style: IconButton.StyleFrom(foregroundColor: iconButtonThemeColor))),
            home: new Material.Material(
                child: new Center(
                    child: new Builder(
                        builder: context => new ListTile(
                            iconColor: listTileIconColor,
                            leading: new IconButton(icon: leadingIcon, onPressed: () => { }),
                            trailing: new IconButton(icon: trailingIcon, onPressed: () => { }))))));

        TextStyle? GetIconStyle(FrameworkDartTester tester, IconData icon) => tester.Widget<RichText>(Find.Descendant(
            of: Find.ByIcon(icon),
            matching: Find.ByType<RichText>())).Text.Style;

        tester.PumpWidget(BuildFrame());
        Assert.Equal(listTileIconColor, GetIconStyle(tester, leadingIcon.IconData!)?.Color);
        Assert.Equal(listTileIconColor, GetIconStyle(tester, trailingIcon.IconData!)?.Color);
    }

    [Fact(DisplayName = "IconButtonTheme.style.foregroundColor is preserved in ListTile in non-overriding scenario")]
    public void IconButtonThemeStyleForegroundColorIsPreservedInListTileInNonOverridingScenario()
    {
        using FrameworkDartTester tester = CreateTester();
        Color iconButtonThemeColor = MaterialColors.Blue;
        var leadingIcon = new Icon(Icons.Favorite);
        var trailingIcon = new Icon(Icons.Close);

        Widget BuildFrame() => new MaterialApp(
            theme: new ThemeData(
                iconButtonTheme: new IconButtonThemeData(
                    style: IconButton.StyleFrom(foregroundColor: iconButtonThemeColor))),
            home: new Material.Material(
                child: new Center(
                    child: new Builder(
                        builder: context => new ListTile(
                            leading: new IconButton(icon: leadingIcon, onPressed: () => { }),
                            trailing: new IconButton(icon: trailingIcon, onPressed: () => { }))))));

        TextStyle? GetIconStyle(FrameworkDartTester tester, IconData icon) => tester.Widget<RichText>(Find.Descendant(
            of: Find.ByIcon(icon),
            matching: Find.ByType<RichText>())).Text.Style;

        tester.PumpWidget(BuildFrame());
        Assert.Equal(iconButtonThemeColor, GetIconStyle(tester, leadingIcon.IconData!)?.Color);
        Assert.Equal(iconButtonThemeColor, GetIconStyle(tester, trailingIcon.IconData!)?.Color);
    }

    [Fact(DisplayName = "ListTile respects and combines parent IconButtonThemeData style")]
    public void ListTileRespectsAndCombinesParentIconButtonThemeDataStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        Color customIconColor = MaterialColors.Green;
        var leadingIcon = new Icon(Icons.Favorite);
        var trailingIcon = new Icon(Icons.Close);
        WidgetStateProperty<OutlinedBorder?> customShape = new WidgetStatePropertyAll<OutlinedBorder?>(
            new RoundedRectangleBorder(side: new BorderSide(new Color(0xff000000))));
        // Specially treated in ButtonStyle.merge, thus check these, too.
        WidgetStateProperty<Color?> overlayColor = new WidgetStatePropertyAll<Color?>(MaterialColors.Purple);
        WidgetStateProperty<MouseCursor?> mouseCursor = new WidgetStatePropertyAll<MouseCursor?>(
            SystemMouseCursors.ResizeUpRightDownLeft);

        Widget BuildFrame() => new MaterialApp(
            theme: new ThemeData(
                iconButtonTheme: new IconButtonThemeData(
                    style: new ButtonStyle(
                        OverlayColor: overlayColor,
                        MouseCursor: mouseCursor,
                        Shape: customShape))),
            home: new Scaffold(
                body: new Center(
                    child: new ListTile(
                        iconColor: customIconColor,
                        leading: new IconButton(icon: leadingIcon, onPressed: () => { }),
                        trailing: new IconButton(icon: trailingIcon, onPressed: () => { })))));

        tester.PumpWidget(BuildFrame());

        // Verify that the merged theme retains the parent shape and other critical fields.
        foreach (BuildContext iconButtonContext in Find.ByType<IconButton>().Evaluate())
        {
            IconButtonThemeData mergedTheme = IconButtonTheme.Of(iconButtonContext);
            Assert.Equal(customShape, mergedTheme.Style?.Shape);
            Assert.Equal(overlayColor, mergedTheme.Style?.OverlayColor);
            Assert.Equal(mouseCursor, mergedTheme.Style?.MouseCursor);
        }

        // Verify that ListTile's iconColor overrides the inherited color.
        Color? GetIconColor(IconData iconData)
        {
            RichText richText = tester.Widget<RichText>(Find.Descendant(
                of: Find.ByIcon(iconData),
                matching: Find.ByType<RichText>()));
            return richText.Text.Style?.Color;
        }

        Assert.Equal(customIconColor, GetIconColor(leadingIcon.IconData!));
        Assert.Equal(customIconColor, GetIconColor(trailingIcon.IconData!));
    }

    [Fact(DisplayName = "ListTile.dense does not throw assertion")]
    public void ListTileDenseDoesNotThrowAssertion()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/pull/116908
        Widget BuildFrame(bool useMaterial3) => new MaterialApp(
            theme: new ThemeData(useMaterial3: useMaterial3),
            home: new Material.Material(
                child: new Center(
                    child: new StatefulBuilder(
                        builder: (context, setState) => new ListTile(dense: true, title: new Text("Title"))))));

        tester.PumpWidget(BuildFrame(useMaterial3: false));
        Assert.Null(tester.TakeException());

        tester.PumpWidget(BuildFrame(useMaterial3: true));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "titleAlignment position with title widget")]
    public void TitleAlignmentPositionWithTitleWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        Key leadingKey = new LabeledGlobalKey<State>(null);
        Key trailingKey = new LabeledGlobalKey<State>(null);
        const double leadingHeight = 24.0;
        const double titleHeight = 50.0;
        const double trailingHeight = 24.0;
        const double minVerticalPadding = 10.0;
        double tileHeight = minVerticalPadding * 2 + titleHeight;

        Widget BuildFrame(ListTileTitleAlignment? titleAlignment = null) => new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new ListTile(
                        titleAlignment: titleAlignment,
                        minVerticalPadding: minVerticalPadding,
                        leading: new SizedBox(key: leadingKey, width: 24.0, height: leadingHeight),
                        title: new SizedBox(width: 20.0, height: titleHeight),
                        trailing: new SizedBox(key: trailingKey, width: 24.0, height: trailingHeight)))));

        // If [ThemeData.useMaterial3] is true, the default title alignment is
        // [ListTileTitleAlignment.threeLine], which positions the leading and
        // trailing widgets center vertically in the tile if the [ListTile.isThreeLine]
        // property is false.
        tester.PumpWidget(BuildFrame());
        Offset tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        Offset leadingOffset = tester.GetTopLeft(Find.ByKey(leadingKey));
        Offset trailingOffset = tester.GetTopRight(Find.ByKey(trailingKey));

        // Leading and trailing widgets are centered vertically in the tile.
        double centerPosition = (tileHeight / 2) - (leadingHeight / 2);
        Assert.Equal(centerPosition, leadingOffset.Dy - tileOffset.Dy);
        Assert.Equal(centerPosition, trailingOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.threeLine] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.ThreeLine));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        leadingOffset = tester.GetTopLeft(Find.ByKey(leadingKey));
        trailingOffset = tester.GetTopRight(Find.ByKey(trailingKey));

        // Leading and trailing widgets are centered vertically in the tile,
        // If the [ListTile.isThreeLine] property is false.
        Assert.Equal(centerPosition, leadingOffset.Dy - tileOffset.Dy);
        Assert.Equal(centerPosition, trailingOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.titleHeight] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.TitleHeight));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        leadingOffset = tester.GetTopLeft(Find.ByKey(leadingKey));
        trailingOffset = tester.GetTopRight(Find.ByKey(trailingKey));

        // If the tile height is less than 72.0 pixels, the leading widget is placed
        // 16.0 pixels below the top of the title widget, and the trailing is centered
        // vertically in the tile.
        const double titlePosition = 16.0;
        Assert.Equal(titlePosition, leadingOffset.Dy - tileOffset.Dy);
        Assert.Equal(centerPosition, trailingOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.top] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.Top));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        leadingOffset = tester.GetTopLeft(Find.ByKey(leadingKey));
        trailingOffset = tester.GetTopRight(Find.ByKey(trailingKey));

        // Leading and trailing widgets are placed minVerticalPadding below
        // the top of the title widget.
        double topPosition = minVerticalPadding;
        Assert.Equal(topPosition, leadingOffset.Dy - tileOffset.Dy);
        Assert.Equal(topPosition, trailingOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.center] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.Center));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        leadingOffset = tester.GetTopLeft(Find.ByKey(leadingKey));
        trailingOffset = tester.GetTopRight(Find.ByKey(trailingKey));

        // Leading and trailing widgets are centered vertically in the tile.
        Assert.Equal(centerPosition, leadingOffset.Dy - tileOffset.Dy);
        Assert.Equal(centerPosition, trailingOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.bottom] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.Bottom));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        leadingOffset = tester.GetTopLeft(Find.ByKey(leadingKey));
        trailingOffset = tester.GetTopRight(Find.ByKey(trailingKey));

        // Leading and trailing widgets are placed minVerticalPadding above
        // the bottom of the subtitle widget.
        double bottomPosition = tileHeight - minVerticalPadding - leadingHeight;
        Assert.Equal(bottomPosition, leadingOffset.Dy - tileOffset.Dy);
        Assert.Equal(bottomPosition, trailingOffset.Dy - tileOffset.Dy);
    }

    [Fact(DisplayName = "titleAlignment position with title and subtitle widgets")]
    public void TitleAlignmentPositionWithTitleAndSubtitleWidgets()
    {
        using FrameworkDartTester tester = CreateTester();
        Key leadingKey = new LabeledGlobalKey<State>(null);
        Key trailingKey = new LabeledGlobalKey<State>(null);
        const double leadingHeight = 24.0;
        const double titleHeight = 50.0;
        const double subtitleHeight = 50.0;
        const double trailingHeight = 24.0;
        const double minVerticalPadding = 10.0;
        double tileHeight = minVerticalPadding * 2 + titleHeight + subtitleHeight;

        Widget BuildFrame(ListTileTitleAlignment? titleAlignment = null) => new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new ListTile(
                        titleAlignment: titleAlignment,
                        minVerticalPadding: minVerticalPadding,
                        leading: new SizedBox(key: leadingKey, width: 24.0, height: leadingHeight),
                        title: new SizedBox(width: 20.0, height: titleHeight),
                        subtitle: new SizedBox(width: 20.0, height: subtitleHeight),
                        trailing: new SizedBox(key: trailingKey, width: 24.0, height: trailingHeight)))));

        // If [ThemeData.useMaterial3] is true, the default title alignment is
        // [ListTileTitleAlignment.threeLine], which positions the leading and
        // trailing widgets center vertically in the tile if the [ListTile.isThreeLine]
        // property is false.
        tester.PumpWidget(BuildFrame());
        Offset tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        Offset leadingOffset = tester.GetTopLeft(Find.ByKey(leadingKey));
        Offset trailingOffset = tester.GetTopRight(Find.ByKey(trailingKey));

        // Leading and trailing widgets are centered vertically in the tile.
        double centerPosition = (tileHeight / 2) - (leadingHeight / 2);
        Assert.Equal(centerPosition, leadingOffset.Dy - tileOffset.Dy);
        Assert.Equal(centerPosition, trailingOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.threeLine] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.ThreeLine));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        leadingOffset = tester.GetTopLeft(Find.ByKey(leadingKey));
        trailingOffset = tester.GetTopRight(Find.ByKey(trailingKey));

        // Leading and trailing widgets are centered vertically in the tile,
        // If the [ListTile.isThreeLine] property is false.
        Assert.Equal(centerPosition, leadingOffset.Dy - tileOffset.Dy);
        Assert.Equal(centerPosition, trailingOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.titleHeight] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.TitleHeight));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        leadingOffset = tester.GetTopLeft(Find.ByKey(leadingKey));
        trailingOffset = tester.GetTopRight(Find.ByKey(trailingKey));

        // Leading and trailing widgets are positioned 16.0 pixels below the
        // top of the title widget.
        const double titlePosition = 16.0;
        Assert.Equal(titlePosition, leadingOffset.Dy - tileOffset.Dy);
        Assert.Equal(titlePosition, trailingOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.top] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.Top));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        leadingOffset = tester.GetTopLeft(Find.ByKey(leadingKey));
        trailingOffset = tester.GetTopRight(Find.ByKey(trailingKey));

        // Leading and trailing widgets are placed minVerticalPadding below
        // the top of the title widget.
        double topPosition = minVerticalPadding;
        Assert.Equal(topPosition, leadingOffset.Dy - tileOffset.Dy);
        Assert.Equal(topPosition, trailingOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.center] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.Center));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        leadingOffset = tester.GetTopLeft(Find.ByKey(leadingKey));
        trailingOffset = tester.GetTopRight(Find.ByKey(trailingKey));

        // Leading and trailing widgets are centered vertically in the tile.
        Assert.Equal(centerPosition, leadingOffset.Dy - tileOffset.Dy);
        Assert.Equal(centerPosition, trailingOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.bottom] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.Bottom));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        leadingOffset = tester.GetTopLeft(Find.ByKey(leadingKey));
        trailingOffset = tester.GetTopRight(Find.ByKey(trailingKey));

        // Leading and trailing widgets are placed minVerticalPadding above
        // the bottom of the subtitle widget.
        double bottomPosition = tileHeight - minVerticalPadding - leadingHeight;
        Assert.Equal(bottomPosition, leadingOffset.Dy - tileOffset.Dy);
        Assert.Equal(bottomPosition, trailingOffset.Dy - tileOffset.Dy);
    }

    [Fact(DisplayName = "ListTile.isThreeLine updates ListTileTitleAlignment.threeLine's alignment")]
    public void ListTileIsThreeLineUpdatesListTileTitleAlignmentThreeLinesAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        Key leadingKey = new LabeledGlobalKey<State>(null);
        Key trailingKey = new LabeledGlobalKey<State>(null);
        const double leadingHeight = 24.0;
        const double titleHeight = 50.0;
        const double subtitleHeight = 50.0;
        const double trailingHeight = 24.0;
        const double minVerticalPadding = 10.0;
        double tileHeight = minVerticalPadding * 2 + titleHeight + subtitleHeight;

        Widget BuildFrame(ListTileTitleAlignment? titleAlignment = null, bool isThreeLine = false) => new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new ListTile(
                        titleAlignment: titleAlignment,
                        minVerticalPadding: minVerticalPadding,
                        leading: new SizedBox(key: leadingKey, width: 24.0, height: leadingHeight),
                        title: new SizedBox(width: 20.0, height: titleHeight),
                        subtitle: new SizedBox(width: 20.0, height: subtitleHeight),
                        trailing: new SizedBox(key: trailingKey, width: 24.0, height: trailingHeight),
                        isThreeLine: isThreeLine))));

        // If [ThemeData.useMaterial3] is true, then title alignment should
        // default to [ListTileTitleAlignment.threeLine].
        tester.PumpWidget(BuildFrame());
        Offset tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        Offset leadingOffset = tester.GetTopLeft(Find.ByKey(leadingKey));
        Offset trailingOffset = tester.GetTopRight(Find.ByKey(trailingKey));

        // By default, leading and trailing widgets are centered vertically
        // in the tile.
        double centerPosition = (tileHeight / 2) - (leadingHeight / 2);
        Assert.Equal(centerPosition, leadingOffset.Dy - tileOffset.Dy);
        Assert.Equal(centerPosition, trailingOffset.Dy - tileOffset.Dy);

        // Set [ListTile.isThreeLine] to true to update the alignment.
        tester.PumpWidget(BuildFrame(isThreeLine: true));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        leadingOffset = tester.GetTopLeft(Find.ByKey(leadingKey));
        trailingOffset = tester.GetTopRight(Find.ByKey(trailingKey));

        // The leading and trailing widgets are placed minVerticalPadding
        // to the top of the tile widget.
        double topPosition = minVerticalPadding;
        Assert.Equal(topPosition, leadingOffset.Dy - tileOffset.Dy);
        Assert.Equal(topPosition, trailingOffset.Dy - tileOffset.Dy);
    }

    private readonly List<object> _exceptions = [];

    private static readonly FlutterExceptionHandler? OldHandler = FlutterError.OnError;

    private void OnError(FlutterErrorDetails details) => _exceptions.Add(details.Exception);

    private Widget BuildListTile(Widget? leading = null, Widget? trailing = null) => new MaterialApp(
        home: new Material.Material(
            child: new Center(
                child: new SizedBox(width: 100, child: new ListTile(leading: leading, trailing: trailing)))));

    [DebugOnlyFact(DisplayName = "Leading/Trailing exceeding list tile width throws exception leading")]
    public void LeadingTrailingExceedingListTileWidthThrowsExceptionLeading()
    {
        using FrameworkDartTester tester = CreateTester();
        // Test a leading widget that exceeds the list tile width.
        // 16 (content padding) + 61 (leading width) + 24 (content padding) = 101.
        // List tile width is 100 as a result, an exception should be thrown.
        FlutterError.OnError = OnError;
        tester.PumpWidget(BuildListTile(leading: new SizedBox(width: 61)));
        FlutterError.OnError = OldHandler;

        var error = (FlutterError)_exceptions.First();
        Assert.Equal(3, error.Diagnostics.Count);
        Assert.Equal(
            "Leading widget consumes the entire tile width (including\nListTile.contentPadding).\n",
            error.Diagnostics[0].ToStringDeep());
        Assert.Equal(
            "Either resize the tile width so that the leading widget plus any\ncontent padding do not exceed the "
                + "tile width, or use a sized\nwidget, or consider replacing ListTile with a custom widget.\n",
            error.Diagnostics[1].ToStringDeep());
        Assert.Equal(
            "See also:\nhttps://api.flutter.dev/flutter/material/ListTile-class.html#material.ListTile.4\n",
            error.Diagnostics[2].ToStringDeep());
    }

    [DebugOnlyFact(DisplayName = "Leading/Trailing exceeding list tile width throws exception trailing")]
    public void LeadingTrailingExceedingListTileWidthThrowsExceptionTrailing()
    {
        using FrameworkDartTester tester = CreateTester();
        // Test a trailing widget that exceeds the list tile width.
        // 16 (content padding) + 61 (trailing width) + 24 (content padding) = 101.
        // List tile width is 100 as a result, an exception should be thrown.
        FlutterError.OnError = OnError;
        tester.PumpWidget(BuildListTile(trailing: new SizedBox(width: 61)));
        FlutterError.OnError = OldHandler;

        var error = (FlutterError)_exceptions.First();
        Assert.Equal(3, error.Diagnostics.Count);
        Assert.Equal(
            "Trailing widget consumes the entire tile width (including\nListTile.contentPadding).\n",
            error.Diagnostics[0].ToStringDeep());
        Assert.Equal(
            "Either resize the tile width so that the trailing widget plus any\ncontent padding do not exceed "
                + "the tile width, or use a sized\nwidget, or consider replacing ListTile with a custom widget.\n",
            error.Diagnostics[1].ToStringDeep());
        Assert.Equal(
            "See also:\nhttps://api.flutter.dev/flutter/material/ListTile-class.html#material.ListTile.4\n",
            error.Diagnostics[2].ToStringDeep());
    }

    // These tests are only relevant for Material 2. Once Material 2
    // support is deprecated and the APIs are removed, these tests
    // can be deleted.
    [Fact(DisplayName = "Material 2 ListTile geometry (LTR)")]
    public void Material2ListTileGeometryLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        // See https://material.io/go/design-lists
        Key leadingKey = new LabeledGlobalKey<State>(null);
        Key trailingKey = new LabeledGlobalKey<State>(null);
        bool hasSubtitle = default;

        const double leftPadding = 10.0;
        const double rightPadding = 20.0;
        Widget BuildFrame(
            bool dense = false,
            bool isTwoLine = false,
            bool isThreeLine = false,
            TextScaler? textScaler = null,
            TextScaler? subtitleScaler = null)
        {
            textScaler ??= TextScaler.NoScaling;
            hasSubtitle = isTwoLine || isThreeLine;
            subtitleScaler ??= textScaler;
            return new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new MediaQuery(
                    data: new MediaQueryData(
                        Padding: EdgeInsets.Only(left: leftPadding, right: rightPadding),
                        TextScaler: textScaler),
                    child: new Material.Material(
                        child: new Center(
                            child: new ListTile(
                                leading: new SizedBox(key: leadingKey, width: 24.0, height: 24.0),
                                title: new Text("title"),
                                subtitle: hasSubtitle ? new Text("subtitle", textScaler: subtitleScaler) : null,
                                trailing: new SizedBox(key: trailingKey, width: 24.0, height: 24.0),
                                dense: dense,
                                isThreeLine: isThreeLine)))));
        }

        void TestChildren()
        {
            Finds.OneWidget(Find.ByKey(leadingKey));
            Finds.OneWidget(Find.Text("title"));
            if (hasSubtitle)
            {
                Finds.OneWidget(Find.Text("subtitle"));
            }

            Finds.OneWidget(Find.ByKey(trailingKey));
        }

        double Left(string text) => tester.GetTopLeft(Find.Text(text)).Dx;
        double Top(string text) => tester.GetTopLeft(Find.Text(text)).Dy;
        double Bottom(string text) => tester.GetBottomLeft(Find.Text(text)).Dy;
        double Height(string text) => tester.GetRect(Find.Text(text)).Height;

        double LeftKey(Key key) => tester.GetTopLeft(Find.ByKey(key)).Dx;
        double RightKey(Key key) => tester.GetTopRight(Find.ByKey(key)).Dx;
        double WidthKey(Key key) => tester.GetSize(Find.ByKey(key)).Width;
        double HeightKey(Key key) => tester.GetSize(Find.ByKey(key)).Height;

        // ListTiles are contained by a SafeArea defined like this:
        // SafeArea(top: false, bottom: false, minimum: contentPadding)
        // The default contentPadding is 16.0 on the left and right.
        void TestHorizontalGeometry()
        {
            Assert.Equal(Math.Max(16.0, leftPadding), LeftKey(leadingKey));
            Assert.Equal(56.0 + Math.Max(16.0, leftPadding), Left("title"));
            if (hasSubtitle)
            {
                Assert.Equal(56.0 + Math.Max(16.0, leftPadding), Left("subtitle"));
            }

            Assert.Equal(RightKey(leadingKey) + 32.0, Left("title"));
            Assert.Equal(800.0 - Math.Max(16.0, rightPadding), RightKey(trailingKey));
            Assert.Equal(24.0, WidthKey(trailingKey));
        }

        void TestVerticalGeometry(double expectedHeight)
        {
            Rect tileRect = tester.GetRect(Find.ByType<ListTile>());
            Assert.Equal(new Size(800.0, expectedHeight), tileRect.Size);
            Assert.True(Top("title") >= tileRect.Top);
            if (hasSubtitle)
            {
                Assert.True(Top("subtitle") >= Bottom("title"));
                Assert.True(Bottom("subtitle") < tileRect.Bottom);
            }
            else
            {
                Assert.Equal(tileRect.Top + (tileRect.Height - Height("title")) / 2.0, Top("title"));
            }

            Assert.Equal(24.0, HeightKey(trailingKey));
        }

        tester.PumpWidget(BuildFrame());
        TestChildren();
        TestHorizontalGeometry();
        TestVerticalGeometry(56.0);

        tester.PumpWidget(BuildFrame(dense: true));
        TestChildren();
        TestHorizontalGeometry();
        TestVerticalGeometry(48.0);

        tester.PumpWidget(BuildFrame(isTwoLine: true));
        TestChildren();
        TestHorizontalGeometry();
        TestVerticalGeometry(72.0);

        tester.PumpWidget(BuildFrame(isTwoLine: true, dense: true));
        TestChildren();
        TestHorizontalGeometry();
        TestVerticalGeometry(64.0);

        tester.PumpWidget(BuildFrame(isThreeLine: true));
        TestChildren();
        TestHorizontalGeometry();
        TestVerticalGeometry(88.0);

        tester.PumpWidget(BuildFrame(isThreeLine: true, dense: true));
        TestChildren();
        TestHorizontalGeometry();
        TestVerticalGeometry(76.0);

        tester.PumpWidget(BuildFrame(textScaler: TextScaler.Linear(4.0)));
        TestChildren();
        TestHorizontalGeometry();
        TestVerticalGeometry(72.0);

        tester.PumpWidget(BuildFrame(dense: true, textScaler: TextScaler.Linear(4.0)));
        TestChildren();
        TestHorizontalGeometry();
        TestVerticalGeometry(72.0);

        tester.PumpWidget(BuildFrame(isTwoLine: true, textScaler: TextScaler.Linear(4.0)));
        TestChildren();
        TestHorizontalGeometry();
        TestVerticalGeometry(128.0);

        // Make sure that the height of a large subtitle is taken into account.
        tester.PumpWidget(BuildFrame(
            isTwoLine: true,
            textScaler: TextScaler.Linear(0.5),
            subtitleScaler: TextScaler.Linear(4.0)));
        TestChildren();
        TestHorizontalGeometry();
        TestVerticalGeometry(72.0);

        tester.PumpWidget(BuildFrame(isTwoLine: true, dense: true, textScaler: TextScaler.Linear(4.0)));
        TestChildren();
        TestHorizontalGeometry();
        TestVerticalGeometry(128.0);

        tester.PumpWidget(BuildFrame(isThreeLine: true, textScaler: TextScaler.Linear(4.0)));
        TestChildren();
        TestHorizontalGeometry();
        TestVerticalGeometry(128.0);

        tester.PumpWidget(BuildFrame(isThreeLine: true, dense: true, textScaler: TextScaler.Linear(4.0)));
        TestChildren();
        TestHorizontalGeometry();
        TestVerticalGeometry(128.0);
    }

    [Fact(DisplayName = "Material 2 ListTile geometry (RTL)")]
    public void Material2ListTileGeometryRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        const double leftPadding = 10.0;
        const double rightPadding = 20.0;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new MediaQuery(
                data: new MediaQueryData(Padding: EdgeInsets.Only(left: leftPadding, right: rightPadding)),
                child: new Directionality(
                    textDirection: TextDirection.Rtl,
                    child: new Material.Material(
                        child: new Center(
                            child: new ListTile(
                                leading: new Text("L"),
                                title: new Text("title"),
                                trailing: new Text("T"))))))));

        double Left(string text) => tester.GetTopLeft(Find.Text(text)).Dx;
        double Right(string text) => tester.GetTopRight(Find.Text(text)).Dx;

        void TestHorizontalGeometry()
        {
            Assert.Equal(800.0 - Math.Max(16.0, rightPadding), Right("L"));
            Assert.Equal(800.0 - 56.0 - Math.Max(16.0, rightPadding), Right("title"));
            Assert.Equal(Math.Max(16.0, leftPadding), Left("T"));
        }

        TestHorizontalGeometry();
    }

    [Fact(DisplayName = "Material 2 ListTile leading and trailing positions")]
    public void Material2ListTileLeadingAndTrailingPositions()
    {
        using FrameworkDartTester tester = CreateTester();
        // This test is based on the redlines at
        // https://material.io/design/components/lists.html#specs
        // DENSE "ONE"-LINE
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(
                            dense: true,
                            leading: new CircleAvatar(),
                            trailing: new SizedBox(height: 24.0, width: 24.0, child: new Placeholder()),
                            title: new Text("A\nB\nC\nD\nE\nF\nG\nH\nI\nJ\nK\nL\nM")),
                        new ListTile(
                            dense: true,
                            leading: new CircleAvatar(),
                            trailing: new SizedBox(height: 24.0, width: 24.0, child: new Placeholder()),
                            title: new Text("A")),
                    ]))));
        // LEFT TOP WIDTH HEIGHT
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 800.0, 177.0), tester.GetRect(Find.ByType<ListTile>().At(0)));
        Assert.Equal(Rect.FromLTWH(16.0, 16.0, 40.0, 40.0), tester.GetRect(Find.ByType<CircleAvatar>().At(0)));
        Assert.Equal(
            Rect.FromLTWH(800.0 - 24.0 - 16.0, 16.0, 24.0, 24.0),
            tester.GetRect(Find.ByType<Placeholder>().At(0)));
        Assert.Equal(Rect.FromLTWH(0.0, 177.0, 800.0, 48.0), tester.GetRect(Find.ByType<ListTile>().At(1)));
        Assert.Equal(
            Rect.FromLTWH(16.0, 177.0 + 4.0, 40.0, 40.0),
            tester.GetRect(Find.ByType<CircleAvatar>().At(1)));
        Assert.Equal(
            Rect.FromLTWH(800.0 - 24.0 - 16.0, 177.0 + 12.0, 24.0, 24.0),
            tester.GetRect(Find.ByType<Placeholder>().At(1)));

        // NON-DENSE "ONE"-LINE
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(
                            leading: new CircleAvatar(),
                            trailing: new SizedBox(height: 24.0, width: 24.0, child: new Placeholder()),
                            title: new Text("A\nB\nC\nD\nE\nF\nG\nH\nI\nJ\nK\nL\nM")),
                        new ListTile(
                            leading: new CircleAvatar(),
                            trailing: new SizedBox(height: 24.0, width: 24.0, child: new Placeholder()),
                            title: new Text("A")),
                    ]))));
        tester.Pump(TimeSpan.FromSeconds(2)); // the text styles are animated when we change dense
        // LEFT TOP WIDTH HEIGHT
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 800.0, 216.0), tester.GetRect(Find.ByType<ListTile>().At(0)));
        Assert.Equal(Rect.FromLTWH(16.0, 16.0, 40.0, 40.0), tester.GetRect(Find.ByType<CircleAvatar>().At(0)));
        Assert.Equal(
            Rect.FromLTWH(800.0 - 24.0 - 16.0, 16.0, 24.0, 24.0),
            tester.GetRect(Find.ByType<Placeholder>().At(0)));
        Assert.Equal(Rect.FromLTWH(0.0, 216.0, 800.0, 56.0), tester.GetRect(Find.ByType<ListTile>().At(1)));
        Assert.Equal(
            Rect.FromLTWH(16.0, 216.0 + 8.0, 40.0, 40.0),
            tester.GetRect(Find.ByType<CircleAvatar>().At(1)));
        Assert.Equal(
            Rect.FromLTWH(800.0 - 24.0 - 16.0, 216.0 + 16.0, 24.0, 24.0),
            tester.GetRect(Find.ByType<Placeholder>().At(1)));

        // DENSE "TWO"-LINE
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(
                            dense: true,
                            leading: new CircleAvatar(),
                            trailing: new SizedBox(height: 24.0, width: 24.0, child: new Placeholder()),
                            title: new Text("A"),
                            subtitle: new Text("A\nB\nC\nD\nE\nF\nG\nH\nI\nJ\nK\nL\nM")),
                        new ListTile(
                            dense: true,
                            leading: new CircleAvatar(),
                            trailing: new SizedBox(height: 24.0, width: 24.0, child: new Placeholder()),
                            title: new Text("A"),
                            subtitle: new Text("A")),
                    ]))));
        // LEFT TOP WIDTH HEIGHT
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 800.0, 180.0), tester.GetRect(Find.ByType<ListTile>().At(0)));
        Assert.Equal(Rect.FromLTWH(16.0, 16.0, 40.0, 40.0), tester.GetRect(Find.ByType<CircleAvatar>().At(0)));
        Assert.Equal(
            Rect.FromLTWH(800.0 - 24.0 - 16.0, 16.0, 24.0, 24.0),
            tester.GetRect(Find.ByType<Placeholder>().At(0)));
        Assert.Equal(Rect.FromLTWH(0.0, 180.0, 800.0, 64.0), tester.GetRect(Find.ByType<ListTile>().At(1)));
        Assert.Equal(
            Rect.FromLTWH(16.0, 180.0 + 12.0, 40.0, 40.0),
            tester.GetRect(Find.ByType<CircleAvatar>().At(1)));
        Assert.Equal(
            Rect.FromLTWH(800.0 - 24.0 - 16.0, 180.0 + 20.0, 24.0, 24.0),
            tester.GetRect(Find.ByType<Placeholder>().At(1)));

        // NON-DENSE "TWO"-LINE
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(
                            leading: new CircleAvatar(),
                            trailing: new SizedBox(height: 24.0, width: 24.0, child: new Placeholder()),
                            title: new Text("A"),
                            subtitle: new Text("A\nB\nC\nD\nE\nF\nG\nH\nI\nJ\nK\nL\nM")),
                        new ListTile(
                            leading: new CircleAvatar(),
                            trailing: new SizedBox(height: 24.0, width: 24.0, child: new Placeholder()),
                            title: new Text("A"),
                            subtitle: new Text("A")),
                    ]))));
        // LEFT TOP WIDTH HEIGHT
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 800.0, 180.0), tester.GetRect(Find.ByType<ListTile>().At(0)));
        Assert.Equal(Rect.FromLTWH(16.0, 16.0, 40.0, 40.0), tester.GetRect(Find.ByType<CircleAvatar>().At(0)));
        Assert.Equal(
            Rect.FromLTWH(800.0 - 24.0 - 16.0, 16.0, 24.0, 24.0),
            tester.GetRect(Find.ByType<Placeholder>().At(0)));
        Assert.Equal(Rect.FromLTWH(0.0, 180.0, 800.0, 72.0), tester.GetRect(Find.ByType<ListTile>().At(1)));
        Assert.Equal(
            Rect.FromLTWH(16.0, 180.0 + 16.0, 40.0, 40.0),
            tester.GetRect(Find.ByType<CircleAvatar>().At(1)));
        Assert.Equal(
            Rect.FromLTWH(800.0 - 24.0 - 16.0, 180.0 + 24.0, 24.0, 24.0),
            tester.GetRect(Find.ByType<Placeholder>().At(1)));

        // DENSE "THREE"-LINE
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(
                            dense: true,
                            isThreeLine: true,
                            leading: new CircleAvatar(),
                            trailing: new SizedBox(height: 24.0, width: 24.0, child: new Placeholder()),
                            title: new Text("A"),
                            subtitle: new Text("A\nB\nC\nD\nE\nF\nG\nH\nI\nJ\nK\nL\nM")),
                        new ListTile(
                            dense: true,
                            isThreeLine: true,
                            leading: new CircleAvatar(),
                            trailing: new SizedBox(height: 24.0, width: 24.0, child: new Placeholder()),
                            title: new Text("A"),
                            subtitle: new Text("A")),
                    ]))));
        // LEFT TOP WIDTH HEIGHT
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 800.0, 180.0), tester.GetRect(Find.ByType<ListTile>().At(0)));
        Assert.Equal(Rect.FromLTWH(16.0, 16.0, 40.0, 40.0), tester.GetRect(Find.ByType<CircleAvatar>().At(0)));
        Assert.Equal(
            Rect.FromLTWH(800.0 - 24.0 - 16.0, 16.0, 24.0, 24.0),
            tester.GetRect(Find.ByType<Placeholder>().At(0)));
        Assert.Equal(Rect.FromLTWH(0.0, 180.0, 800.0, 76.0), tester.GetRect(Find.ByType<ListTile>().At(1)));
        Assert.Equal(
            Rect.FromLTWH(16.0, 180.0 + 16.0, 40.0, 40.0),
            tester.GetRect(Find.ByType<CircleAvatar>().At(1)));
        Assert.Equal(
            Rect.FromLTWH(800.0 - 24.0 - 16.0, 180.0 + 16.0, 24.0, 24.0),
            tester.GetRect(Find.ByType<Placeholder>().At(1)));

        // NON-DENSE THREE-LINE
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(
                            isThreeLine: true,
                            leading: new CircleAvatar(),
                            trailing: new SizedBox(height: 24.0, width: 24.0, child: new Placeholder()),
                            title: new Text("A"),
                            subtitle: new Text("A\nB\nC\nD\nE\nF\nG\nH\nI\nJ\nK\nL\nM")),
                        new ListTile(
                            isThreeLine: true,
                            leading: new CircleAvatar(),
                            trailing: new SizedBox(height: 24.0, width: 24.0, child: new Placeholder()),
                            title: new Text("A"),
                            subtitle: new Text("A")),
                    ]))));
        // LEFT TOP WIDTH HEIGHT
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 800.0, 180.0), tester.GetRect(Find.ByType<ListTile>().At(0)));
        Assert.Equal(Rect.FromLTWH(16.0, 16.0, 40.0, 40.0), tester.GetRect(Find.ByType<CircleAvatar>().At(0)));
        Assert.Equal(
            Rect.FromLTWH(800.0 - 24.0 - 16.0, 16.0, 24.0, 24.0),
            tester.GetRect(Find.ByType<Placeholder>().At(0)));
        Assert.Equal(Rect.FromLTWH(0.0, 180.0, 800.0, 88.0), tester.GetRect(Find.ByType<ListTile>().At(1)));
        Assert.Equal(
            Rect.FromLTWH(16.0, 180.0 + 16.0, 40.0, 40.0),
            tester.GetRect(Find.ByType<CircleAvatar>().At(1)));
        Assert.Equal(
            Rect.FromLTWH(800.0 - 24.0 - 16.0, 180.0 + 16.0, 24.0, 24.0),
            tester.GetRect(Find.ByType<Placeholder>().At(1)));

        // "ONE-LINE" with Small Leading Widget
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(
                            leading: new SizedBox(height: 12.0, width: 24.0, child: new Placeholder()),
                            trailing: new SizedBox(height: 24.0, width: 24.0, child: new Placeholder()),
                            title: new Text("A\nB\nC\nD\nE\nF\nG\nH\nI\nJ\nK\nL\nM")),
                        new ListTile(
                            leading: new SizedBox(height: 12.0, width: 24.0, child: new Placeholder()),
                            trailing: new SizedBox(height: 24.0, width: 24.0, child: new Placeholder()),
                            title: new Text("A")),
                    ]))));
        tester.Pump(TimeSpan.FromSeconds(2)); // the text styles are animated when we change dense
        // LEFT TOP WIDTH HEIGHT
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 800.0, 216.0), tester.GetRect(Find.ByType<ListTile>().At(0)));
        Assert.Equal(Rect.FromLTWH(16.0, 16.0, 24.0, 12.0), tester.GetRect(Find.ByType<Placeholder>().At(0)));
        Assert.Equal(
            Rect.FromLTWH(800.0 - 24.0 - 16.0, 16.0, 24.0, 24.0),
            tester.GetRect(Find.ByType<Placeholder>().At(1)));
        Assert.Equal(Rect.FromLTWH(0.0, 216.0, 800.0, 56.0), tester.GetRect(Find.ByType<ListTile>().At(1)));
        Assert.Equal(
            Rect.FromLTWH(16.0, 216.0 + 16.0, 24.0, 12.0),
            tester.GetRect(Find.ByType<Placeholder>().At(2)));
        Assert.Equal(
            Rect.FromLTWH(800.0 - 24.0 - 16.0, 216.0 + 16.0, 24.0, 24.0),
            tester.GetRect(Find.ByType<Placeholder>().At(3)));
    }

    [Fact(DisplayName = "Material 2 ListTile leading icon height does not exceed ListTile height")]
    public void Material2ListTileLeadingIconHeightDoesNotExceedListTileHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        // regression test for https://github.com/flutter/flutter/issues/28765
        var oversizedWidget = new SizedBox(height: 80.0, width: 24.0, child: new Placeholder());

        // Dense One line
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(leading: oversizedWidget, title: new Text("A"), dense: true),
                        new ListTile(leading: oversizedWidget, title: new Text("B"), dense: true),
                    ]))));

        Assert.Equal(Rect.FromLTWH(16.0, 0.0, 24.0, 48.0), tester.GetRect(Find.ByType<Placeholder>().At(0)));
        Assert.Equal(Rect.FromLTWH(16.0, 48.0, 24.0, 48.0), tester.GetRect(Find.ByType<Placeholder>().At(1)));

        // Non-dense One line
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(leading: oversizedWidget, title: new Text("A"), dense: false),
                        new ListTile(leading: oversizedWidget, title: new Text("B"), dense: false),
                    ]))));

        Assert.Equal(Rect.FromLTWH(16.0, 0.0, 24.0, 56.0), tester.GetRect(Find.ByType<Placeholder>().At(0)));
        Assert.Equal(Rect.FromLTWH(16.0, 56.0, 24.0, 56.0), tester.GetRect(Find.ByType<Placeholder>().At(1)));

        // Dense Two line
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(
                            leading: oversizedWidget,
                            title: new Text("A"),
                            subtitle: new Text("A"),
                            dense: true),
                        new ListTile(
                            leading: oversizedWidget,
                            title: new Text("B"),
                            subtitle: new Text("B"),
                            dense: true),
                    ]))));

        Assert.Equal(Rect.FromLTWH(16.0, 8.0, 24.0, 48.0), tester.GetRect(Find.ByType<Placeholder>().At(0)));
        Assert.Equal(Rect.FromLTWH(16.0, 64.0 + 8.0, 24.0, 48.0), tester.GetRect(Find.ByType<Placeholder>().At(1)));

        // Non-dense Two line
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(
                            leading: oversizedWidget,
                            title: new Text("A"),
                            subtitle: new Text("A"),
                            dense: false),
                        new ListTile(
                            leading: oversizedWidget,
                            title: new Text("B"),
                            subtitle: new Text("B"),
                            dense: false),
                    ]))));

        Assert.Equal(Rect.FromLTWH(16.0, 8.0, 24.0, 56.0), tester.GetRect(Find.ByType<Placeholder>().At(0)));
        Assert.Equal(Rect.FromLTWH(16.0, 72.0 + 8.0, 24.0, 56.0), tester.GetRect(Find.ByType<Placeholder>().At(1)));

        // Dense Three line
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(
                            leading: oversizedWidget,
                            title: new Text("A"),
                            subtitle: new Text("A"),
                            isThreeLine: true,
                            dense: true),
                        new ListTile(
                            leading: oversizedWidget,
                            title: new Text("B"),
                            subtitle: new Text("B"),
                            isThreeLine: true,
                            dense: true),
                    ]))));

        Assert.Equal(Rect.FromLTWH(16.0, 16.0, 24.0, 48.0), tester.GetRect(Find.ByType<Placeholder>().At(0)));
        Assert.Equal(
            Rect.FromLTWH(16.0, 76.0 + 16.0, 24.0, 48.0),
            tester.GetRect(Find.ByType<Placeholder>().At(1)));

        // Non-dense Three line
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(
                            leading: oversizedWidget,
                            title: new Text("A"),
                            subtitle: new Text("A"),
                            isThreeLine: true,
                            dense: false),
                        new ListTile(
                            leading: oversizedWidget,
                            title: new Text("B"),
                            subtitle: new Text("B"),
                            isThreeLine: true,
                            dense: false),
                    ]))));

        Assert.Equal(Rect.FromLTWH(16.0, 16.0, 24.0, 56.0), tester.GetRect(Find.ByType<Placeholder>().At(0)));
        Assert.Equal(
            Rect.FromLTWH(16.0, 88.0 + 16.0, 24.0, 56.0),
            tester.GetRect(Find.ByType<Placeholder>().At(1)));
    }

    [Fact(DisplayName = "Material 2 ListTile trailing icon height does not exceed ListTile height")]
    public void Material2ListTileTrailingIconHeightDoesNotExceedListTileHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        // regression test for https://github.com/flutter/flutter/issues/28765
        var oversizedWidget = new SizedBox(height: 80.0, width: 24.0, child: new Placeholder());

        // Dense One line
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(trailing: oversizedWidget, title: new Text("A"), dense: true),
                        new ListTile(trailing: oversizedWidget, title: new Text("B"), dense: true),
                    ]))));

        Assert.Equal(
            Rect.FromLTWH(800.0 - 16.0 - 24.0, 0, 24.0, 48.0),
            tester.GetRect(Find.ByType<Placeholder>().At(0)));
        Assert.Equal(
            Rect.FromLTWH(800.0 - 16.0 - 24.0, 48.0, 24.0, 48.0),
            tester.GetRect(Find.ByType<Placeholder>().At(1)));

        // Non-dense One line
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(trailing: oversizedWidget, title: new Text("A"), dense: false),
                        new ListTile(trailing: oversizedWidget, title: new Text("B"), dense: false),
                    ]))));

        Assert.Equal(
            Rect.FromLTWH(800.0 - 16.0 - 24.0, 0.0, 24.0, 56.0),
            tester.GetRect(Find.ByType<Placeholder>().At(0)));
        Assert.Equal(
            Rect.FromLTWH(800.0 - 16.0 - 24.0, 56.0, 24.0, 56.0),
            tester.GetRect(Find.ByType<Placeholder>().At(1)));

        // Dense Two line
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(
                            trailing: oversizedWidget,
                            title: new Text("A"),
                            subtitle: new Text("A"),
                            dense: true),
                        new ListTile(
                            trailing: oversizedWidget,
                            title: new Text("B"),
                            subtitle: new Text("B"),
                            dense: true),
                    ]))));

        Assert.Equal(
            Rect.FromLTWH(800.0 - 16.0 - 24.0, 8.0, 24.0, 48.0),
            tester.GetRect(Find.ByType<Placeholder>().At(0)));
        Assert.Equal(
            Rect.FromLTWH(800.0 - 16.0 - 24.0, 64.0 + 8.0, 24.0, 48.0),
            tester.GetRect(Find.ByType<Placeholder>().At(1)));

        // Non-dense Two line
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(
                            trailing: oversizedWidget,
                            title: new Text("A"),
                            subtitle: new Text("A"),
                            dense: false),
                        new ListTile(
                            trailing: oversizedWidget,
                            title: new Text("B"),
                            subtitle: new Text("B"),
                            dense: false),
                    ]))));

        Assert.Equal(
            Rect.FromLTWH(800.0 - 16.0 - 24.0, 8.0, 24.0, 56.0),
            tester.GetRect(Find.ByType<Placeholder>().At(0)));
        Assert.Equal(
            Rect.FromLTWH(800.0 - 16.0 - 24.0, 72.0 + 8.0, 24.0, 56.0),
            tester.GetRect(Find.ByType<Placeholder>().At(1)));

        // Dense Three line
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(
                            trailing: oversizedWidget,
                            title: new Text("A"),
                            subtitle: new Text("A"),
                            isThreeLine: true,
                            dense: true),
                        new ListTile(
                            trailing: oversizedWidget,
                            title: new Text("B"),
                            subtitle: new Text("B"),
                            isThreeLine: true,
                            dense: true),
                    ]))));

        Assert.Equal(
            Rect.FromLTWH(800.0 - 16.0 - 24.0, 16.0, 24.0, 48.0),
            tester.GetRect(Find.ByType<Placeholder>().At(0)));
        Assert.Equal(
            Rect.FromLTWH(800.0 - 16.0 - 24.0, 76.0 + 16.0, 24.0, 48.0),
            tester.GetRect(Find.ByType<Placeholder>().At(1)));

        // Non-dense Three line
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new ListTile(
                            trailing: oversizedWidget,
                            title: new Text("A"),
                            subtitle: new Text("A"),
                            isThreeLine: true,
                            dense: false),
                        new ListTile(
                            trailing: oversizedWidget,
                            title: new Text("B"),
                            subtitle: new Text("B"),
                            isThreeLine: true,
                            dense: false),
                    ]))));

        Assert.Equal(
            Rect.FromLTWH(800.0 - 16.0 - 24.0, 16.0, 24.0, 56.0),
            tester.GetRect(Find.ByType<Placeholder>().At(0)));
        Assert.Equal(
            Rect.FromLTWH(800.0 - 16.0 - 24.0, 88.0 + 16.0, 24.0, 56.0),
            tester.GetRect(Find.ByType<Placeholder>().At(1)));
    }

    [Fact(DisplayName = "Material 2 ListTile wide leading Widget")]
    public void Material2ListTileWideLeadingWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        Key leadingKey = new ValueKey<string>("L");

        Widget BuildFrame(double leadingWidth, TextDirection textDirection) => new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Directionality(
                textDirection: textDirection,
                child: new Material.Material(
                    child: new Container(
                        alignment: Alignment.TopLeft,
                        child: new ListTile(
                            contentPadding: EdgeInsets.Zero,
                            leading: new SizedBox(key: leadingKey, width: leadingWidth, height: 32.0),
                            title: new Text("title"),
                            subtitle: new Text("subtitle"))))));

        double Left(string text) => tester.GetTopLeft(Find.Text(text)).Dx;
        double Right(string text) => tester.GetTopRight(Find.Text(text)).Dx;

        // textDirection = LTR
        // Two-line tile's height = 72, leading 24x32 widget is positioned 16.0 pixels from the top.
        tester.PumpWidget(BuildFrame(24.0, TextDirection.Ltr));
        Assert.Equal(new Size(800.0, 72.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(new Offset(0.0, 16.0), tester.GetTopLeft(Find.ByKey(leadingKey)));
        Assert.Equal(new Offset(24.0, 16.0 + 32.0), tester.GetBottomRight(Find.ByKey(leadingKey)));

        // Leading widget's width is 20, so default layout: the left edges of the
        // title and subtitle are at 56dps (contentPadding is zero).
        Assert.Equal(56.0, Left("title"));
        Assert.Equal(56.0, Left("subtitle"));

        // If the leading widget is wider than 40 it is separated from the
        // title and subtitle by 16.
        tester.PumpWidget(BuildFrame(56.0, TextDirection.Ltr));
        Assert.Equal(new Size(800.0, 72.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(new Offset(0.0, 16.0), tester.GetTopLeft(Find.ByKey(leadingKey)));
        Assert.Equal(new Offset(56.0, 16.0 + 32.0), tester.GetBottomRight(Find.ByKey(leadingKey)));
        Assert.Equal(72.0, Left("title"));
        Assert.Equal(72.0, Left("subtitle"));

        // Same tests, textDirection = RTL
        tester.PumpWidget(BuildFrame(24.0, TextDirection.Rtl));
        Assert.Equal(new Size(800.0, 72.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(new Offset(800.0, 16.0), tester.GetTopRight(Find.ByKey(leadingKey)));
        Assert.Equal(new Offset(800.0 - 24.0, 16.0 + 32.0), tester.GetBottomLeft(Find.ByKey(leadingKey)));
        Assert.Equal(800.0 - 56.0, Right("title"));
        Assert.Equal(800.0 - 56.0, Right("subtitle"));

        tester.PumpWidget(BuildFrame(56.0, TextDirection.Rtl));
        Assert.Equal(new Size(800.0, 72.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(new Offset(800.0, 16.0), tester.GetTopRight(Find.ByKey(leadingKey)));
        Assert.Equal(new Offset(800.0 - 56.0, 16.0 + 32.0), tester.GetBottomLeft(Find.ByKey(leadingKey)));
        Assert.Equal(800.0 - 72.0, Right("title"));
        Assert.Equal(800.0 - 72.0, Right("subtitle"));
    }

    [Fact(DisplayName = "Material 2 ListTile horizontalTitleGap = 0.0")]
    public void Material2ListTileHorizontalTitleGap00()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(
            TextDirection textDirection,
            double? themeHorizontalTitleGap = null,
            double? widgetHorizontalTitleGap = null) => new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Directionality(
                textDirection: textDirection,
                child: new Material.Material(
                    child: new ListTileTheme(
                        data: new ListTileThemeData(HorizontalTitleGap: themeHorizontalTitleGap),
                        child: new Container(
                            alignment: Alignment.TopLeft,
                            child: new ListTile(
                                horizontalTitleGap: widgetHorizontalTitleGap,
                                leading: new Text("L"),
                                title: new Text("title"),
                                trailing: new Text("T")))))));

        double Left(string text) => tester.GetTopLeft(Find.Text(text)).Dx;
        double Right(string text) => tester.GetTopRight(Find.Text(text)).Dx;

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, widgetHorizontalTitleGap: 0));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(56.0, Left("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, themeHorizontalTitleGap: 0));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(56.0, Left("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, themeHorizontalTitleGap: 10, widgetHorizontalTitleGap: 0));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(56.0, Left("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl, widgetHorizontalTitleGap: 0));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(744.0, Right("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl, themeHorizontalTitleGap: 0));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(744.0, Right("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl, themeHorizontalTitleGap: 10, widgetHorizontalTitleGap: 0));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(744.0, Right("title"));
    }

    [Fact(DisplayName = "Material 2 ListTile horizontalTitleGap = (default) && ListTile minLeadingWidth = (default)")]
    public void Material2ListTileHorizontalTitleGapDefaultListTileMinLeadingWidthDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(TextDirection textDirection) => new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Directionality(
                textDirection: textDirection,
                child: new Material.Material(
                    child: new Container(
                        alignment: Alignment.TopLeft,
                        child: new ListTile(
                            leading: new Text("L"),
                            title: new Text("title"),
                            trailing: new Text("T"))))));

        double Left(string text) => tester.GetTopLeft(Find.Text(text)).Dx;
        double Right(string text) => tester.GetTopRight(Find.Text(text)).Dx;

        tester.PumpWidget(BuildFrame(TextDirection.Ltr));

        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        // horizontalTitleGap: ListTileDefaultValue.horizontalTitleGap (16.0)
        Assert.Equal(72.0, Left("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl));

        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        // horizontalTitleGap: ListTileDefaultValue.horizontalTitleGap (16.0)
        Assert.Equal(728.0, Right("title"));
    }

    [Fact(DisplayName = "Material 2 ListTile horizontalTitleGap with visualDensity")]
    public void Material2ListTileHorizontalTitleGapWithVisualDensity()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(double? horizontalTitleGap = null, VisualDensity? visualDensity = null) => new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Material.Material(
                    child: new Container(
                        alignment: Alignment.TopLeft,
                        child: new ListTile(
                            visualDensity: visualDensity,
                            horizontalTitleGap: horizontalTitleGap,
                            leading: new Text("L"),
                            title: new Text("title"),
                            trailing: new Text("T"))))));

        double Left(string text) => tester.GetTopLeft(Find.Text(text)).Dx;

        tester.PumpWidget(BuildFrame(
            horizontalTitleGap: 10.0,
            visualDensity: new VisualDensity(horizontal: VisualDensity.MinimumDensity)));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(58.0, Left("title"));

        // Pump another frame of the same widget to ensure the underlying render
        // object did not cache the original horizontalTitleGap calculation based on the
        // visualDensity
        tester.PumpWidget(BuildFrame(
            horizontalTitleGap: 10.0,
            visualDensity: new VisualDensity(horizontal: VisualDensity.MinimumDensity)));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(58.0, Left("title"));
    }

    [Fact(DisplayName = "Material 2 ListTile minVerticalPadding = 80.0")]
    public void Material2ListTileMinVerticalPadding800()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(
            TextDirection textDirection,
            double? themeMinVerticalPadding = null,
            double? widgetMinVerticalPadding = null) => new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Directionality(
                textDirection: textDirection,
                child: new Material.Material(
                    child: new ListTileTheme(
                        data: new ListTileThemeData(MinVerticalPadding: themeMinVerticalPadding),
                        child: new Container(
                            alignment: Alignment.TopLeft,
                            child: new ListTile(
                                minVerticalPadding: widgetMinVerticalPadding,
                                leading: new Text("L"),
                                title: new Text("title"),
                                trailing: new Text("T")))))));

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, widgetMinVerticalPadding: 80));
        // 80 + 80 + 16(Title) = 176
        Assert.Equal(new Size(800.0, 176.0), tester.GetSize(Find.ByType<ListTile>()));

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, themeMinVerticalPadding: 80));
        Assert.Equal(new Size(800.0, 176.0), tester.GetSize(Find.ByType<ListTile>()));

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, themeMinVerticalPadding: 0, widgetMinVerticalPadding: 80));
        Assert.Equal(new Size(800.0, 176.0), tester.GetSize(Find.ByType<ListTile>()));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl, widgetMinVerticalPadding: 80));
        // 80 + 80 + 16(Title) = 176
        Assert.Equal(new Size(800.0, 176.0), tester.GetSize(Find.ByType<ListTile>()));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl, themeMinVerticalPadding: 80));
        Assert.Equal(new Size(800.0, 176.0), tester.GetSize(Find.ByType<ListTile>()));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl, themeMinVerticalPadding: 0, widgetMinVerticalPadding: 80));
        Assert.Equal(new Size(800.0, 176.0), tester.GetSize(Find.ByType<ListTile>()));
    }

    [Fact(DisplayName = "Material 2 ListTile font size")]
    public void Material2ListTileFontSize()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(
            bool dense = false,
            bool enabled = true,
            bool selected = false,
            ListTileStyle? style = null) => new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new Center(
                    child: new Builder(
                        builder: context => new ListTile(
                            dense: dense,
                            enabled: enabled,
                            selected: selected,
                            style: style,
                            leading: new TestText("leading"),
                            title: new TestText("title"),
                            subtitle: new TestText("subtitle"),
                            trailing: new TestText("trailing"))))));

        // ListTile - ListTileStyle.list (default).
        tester.PumpWidget(BuildFrame());
        RenderParagraph leading = GetTextRenderObject(tester, "leading");
        Assert.Equal(14.0, leading.Text.Style!.FontSize);
        RenderParagraph title = GetTextRenderObject(tester, "title");
        Assert.Equal(16.0, title.Text.Style!.FontSize);
        RenderParagraph subtitle = GetTextRenderObject(tester, "subtitle");
        Assert.Equal(14.0, subtitle.Text.Style!.FontSize);
        RenderParagraph trailing = GetTextRenderObject(tester, "trailing");
        Assert.Equal(14.0, trailing.Text.Style!.FontSize);

        // ListTile - Densed - ListTileStyle.list (default).
        tester.PumpWidget(BuildFrame(dense: true));
        tester.PumpAndSettle();
        leading = GetTextRenderObject(tester, "leading");
        Assert.Equal(14.0, leading.Text.Style!.FontSize);
        title = GetTextRenderObject(tester, "title");
        Assert.Equal(13.0, title.Text.Style!.FontSize);
        subtitle = GetTextRenderObject(tester, "subtitle");
        Assert.Equal(12.0, subtitle.Text.Style!.FontSize);
        trailing = GetTextRenderObject(tester, "trailing");
        Assert.Equal(14.0, trailing.Text.Style!.FontSize);

        // ListTile - ListTileStyle.drawer.
        tester.PumpWidget(BuildFrame(style: ListTileStyle.Drawer));
        tester.PumpAndSettle();
        leading = GetTextRenderObject(tester, "leading");
        Assert.Equal(14.0, leading.Text.Style!.FontSize);
        title = GetTextRenderObject(tester, "title");
        Assert.Equal(14.0, title.Text.Style!.FontSize);
        subtitle = GetTextRenderObject(tester, "subtitle");
        Assert.Equal(14.0, subtitle.Text.Style!.FontSize);
        trailing = GetTextRenderObject(tester, "trailing");
        Assert.Equal(14.0, trailing.Text.Style!.FontSize);

        // ListTile - Densed - ListTileStyle.drawer.
        tester.PumpWidget(BuildFrame(dense: true, style: ListTileStyle.Drawer));
        tester.PumpAndSettle();
        leading = GetTextRenderObject(tester, "leading");
        Assert.Equal(14.0, leading.Text.Style!.FontSize);
        title = GetTextRenderObject(tester, "title");
        Assert.Equal(13.0, title.Text.Style!.FontSize);
        subtitle = GetTextRenderObject(tester, "subtitle");
        Assert.Equal(12.0, subtitle.Text.Style!.FontSize);
        trailing = GetTextRenderObject(tester, "trailing");
        Assert.Equal(14.0, trailing.Text.Style!.FontSize);
    }

    [Fact(DisplayName = "Material 2 ListTile text color")]
    public void Material2ListTileTextColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(useMaterial3: false);
        Widget BuildFrame(
            bool dense = false,
            bool enabled = true,
            bool selected = false,
            ListTileStyle? style = null) => new MaterialApp(
            theme: theme,
            home: new Material.Material(
                child: new Center(
                    child: new Builder(
                        builder: context => new ListTile(
                            dense: dense,
                            enabled: enabled,
                            selected: selected,
                            style: style,
                            leading: new TestText("leading"),
                            title: new TestText("title"),
                            subtitle: new TestText("subtitle"),
                            trailing: new TestText("trailing"))))));

        // ListTile - ListTileStyle.list (default).
        tester.PumpWidget(BuildFrame());
        RenderParagraph leading = GetTextRenderObject(tester, "leading");
        Assert.Equal(theme.TextTheme.BodyMedium!.Color, leading.Text.Style!.Color);
        RenderParagraph title = GetTextRenderObject(tester, "title");
        Assert.Equal(theme.TextTheme.TitleMedium!.Color, title.Text.Style!.Color);
        RenderParagraph subtitle = GetTextRenderObject(tester, "subtitle");
        Assert.Equal(theme.TextTheme.BodySmall!.Color, subtitle.Text.Style!.Color);
        RenderParagraph trailing = GetTextRenderObject(tester, "trailing");
        Assert.Equal(theme.TextTheme.BodyMedium!.Color, trailing.Text.Style!.Color);

        // ListTile - ListTileStyle.drawer.
        tester.PumpWidget(BuildFrame(style: ListTileStyle.Drawer));
        tester.PumpAndSettle();
        leading = GetTextRenderObject(tester, "leading");
        Assert.Equal(theme.TextTheme.BodyMedium!.Color, leading.Text.Style!.Color);
        title = GetTextRenderObject(tester, "title");
        Assert.Equal(theme.TextTheme.TitleMedium!.Color, title.Text.Style!.Color);
        subtitle = GetTextRenderObject(tester, "subtitle");
        Assert.Equal(theme.TextTheme.BodySmall!.Color, subtitle.Text.Style!.Color);
        trailing = GetTextRenderObject(tester, "trailing");
        Assert.Equal(theme.TextTheme.BodyMedium!.Color, trailing.Text.Style!.Color);
    }

    [Fact(DisplayName = "Material 2 selected, enabled ListTile default icon color, light and dark themes")]
    public void Material2SelectedEnabledListTileDefaultIconColorLightAndDarkThemes()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/pull/77004
        var lightColorScheme = ColorScheme.Light();
        var darkColorScheme = ColorScheme.Dark();
        Key leadingKey = new UniqueKey();
        Key titleKey = new UniqueKey();
        Key subtitleKey = new UniqueKey();
        Key trailingKey = new UniqueKey();

        Widget BuildFrame(Brightness brightness, bool selected)
        {
            var theme = brightness == Brightness.Light
                ? ThemeData.From(colorScheme: ColorScheme.Light(), useMaterial3: false)
                : ThemeData.From(colorScheme: ColorScheme.Dark(), useMaterial3: false);
            return new MaterialApp(
                theme: theme,
                home: new Material.Material(
                    child: new Center(
                        child: new ListTile(
                            selected: selected,
                            leading: new TestIcon(key: leadingKey),
                            title: new TestIcon(key: titleKey),
                            subtitle: new TestIcon(key: subtitleKey),
                            trailing: new TestIcon(key: trailingKey)))));
        }

        Color IconColor(Key key) => tester.State<TestIconState>(Find.ByKey(key)).IconTheme.Color!;

        tester.PumpWidget(BuildFrame(brightness: Brightness.Light, selected: true));
        Assert.Equal(lightColorScheme.Primary, IconColor(leadingKey));
        Assert.Equal(lightColorScheme.Primary, IconColor(titleKey));
        Assert.Equal(lightColorScheme.Primary, IconColor(subtitleKey));
        Assert.Equal(lightColorScheme.Primary, IconColor(trailingKey));

        tester.PumpWidget(BuildFrame(brightness: Brightness.Light, selected: false));
        Assert.Equal(MaterialColors.Black45, IconColor(leadingKey));
        Assert.Equal(MaterialColors.Black45, IconColor(titleKey));
        Assert.Equal(MaterialColors.Black45, IconColor(subtitleKey));
        Assert.Equal(MaterialColors.Black45, IconColor(trailingKey));

        tester.PumpWidget(BuildFrame(brightness: Brightness.Dark, selected: true));
        tester.PumpAndSettle(); // Animated theme change
        Assert.Equal(darkColorScheme.Primary, IconColor(leadingKey));
        Assert.Equal(darkColorScheme.Primary, IconColor(titleKey));
        Assert.Equal(darkColorScheme.Primary, IconColor(subtitleKey));
        Assert.Equal(darkColorScheme.Primary, IconColor(trailingKey));

        // For this configuration, ListTile defers to the default IconTheme.
        // The default dark theme's IconTheme has color:white
        tester.PumpWidget(BuildFrame(brightness: Brightness.Dark, selected: false));
        Assert.Equal(MaterialColors.White, IconColor(leadingKey));
        Assert.Equal(MaterialColors.White, IconColor(titleKey));
        Assert.Equal(MaterialColors.White, IconColor(subtitleKey));
        Assert.Equal(MaterialColors.White, IconColor(trailingKey));
    }

    [Fact(DisplayName = "Material 2 ListTile default tile color")]
    public void Material2ListTileDefaultTileColor()
    {
        using FrameworkDartTester tester = CreateTester();
        bool isSelected = false;
        Color defaultColor = MaterialColors.Transparent;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new Center(
                    child: new StatefulBuilder(
                        builder: (context, setState) => new ListTile(
                            selected: isSelected,
                            onTap: () => setState(() => isSelected = !isSelected),
                            title: new Text("Title")))))));

        PaintAssert.Paints(Find.ByType<Material.Material>(), PaintPattern.Paints.Rect(color: defaultColor));

        // Tap on tile to change isSelected.
        tester.Tap(Find.ByType<ListTile>());
        tester.PumpAndSettle();

        PaintAssert.Paints(Find.ByType<Material.Material>(), PaintPattern.Paints.Rect(color: defaultColor));
    }

    [Fact(DisplayName = "Material 2 titleAlignment position with title widget")]
    public void Material2TitleAlignmentPositionWithTitleWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        Key leadingKey = new LabeledGlobalKey<State>(null);
        Key trailingKey = new LabeledGlobalKey<State>(null);
        const double leadingHeight = 24.0;
        const double titleHeight = 50.0;
        const double trailingHeight = 24.0;
        const double minVerticalPadding = 10.0;
        double tileHeight = minVerticalPadding * 2 + titleHeight;

        Widget BuildFrame(ListTileTitleAlignment? titleAlignment = null) => new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new Center(
                    child: new ListTile(
                        titleAlignment: titleAlignment,
                        minVerticalPadding: minVerticalPadding,
                        leading: new SizedBox(key: leadingKey, width: 24.0, height: leadingHeight),
                        title: new SizedBox(width: 20.0, height: titleHeight),
                        trailing: new SizedBox(key: trailingKey, width: 24.0, height: trailingHeight)))));

        // If [ThemeData.useMaterial3] is false, the default title alignment is
        // [ListTileTitleAlignment.titleHeight], If the tile height is less than
        // 72.0 pixels, the leading is placed 16.0 pixels below the top of
        // the title widget and the trailing is centered vertically in the tile.
        tester.PumpWidget(BuildFrame());
        Offset tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        Offset leadingOffset = tester.GetTopLeft(Find.ByKey(leadingKey));
        Offset trailingOffset = tester.GetTopRight(Find.ByKey(trailingKey));

        // Leading and trailing widgets are centered vertically in the tile.
        const double titlePosition = 16.0;
        double centerPosition = (tileHeight / 2) - (leadingHeight / 2);
        Assert.Equal(titlePosition, leadingOffset.Dy - tileOffset.Dy);
        Assert.Equal(centerPosition, trailingOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.threeLine] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.ThreeLine));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        leadingOffset = tester.GetTopLeft(Find.ByKey(leadingKey));
        trailingOffset = tester.GetTopRight(Find.ByKey(trailingKey));

        // Leading and trailing widgets are centered vertically in the tile,
        // If the [ListTile.isThreeLine] property is false.
        Assert.Equal(centerPosition, leadingOffset.Dy - tileOffset.Dy);
        Assert.Equal(centerPosition, trailingOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.titleHeight] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.TitleHeight));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        leadingOffset = tester.GetTopLeft(Find.ByKey(leadingKey));
        trailingOffset = tester.GetTopRight(Find.ByKey(trailingKey));

        // If the tile height is less than 72.0 pixels, the leading is placed
        // 16.0 pixels below the top of the tile widget, and the trailing is
        // centered vertically in the tile.
        Assert.Equal(titlePosition, leadingOffset.Dy - tileOffset.Dy);
        Assert.Equal(centerPosition, trailingOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.top] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.Top));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        leadingOffset = tester.GetTopLeft(Find.ByKey(leadingKey));
        trailingOffset = tester.GetTopRight(Find.ByKey(trailingKey));

        // Leading and trailing widgets are placed minVerticalPadding below
        // the top of the title widget.
        double topPosition = minVerticalPadding;
        Assert.Equal(topPosition, leadingOffset.Dy - tileOffset.Dy);
        Assert.Equal(topPosition, trailingOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.center] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.Center));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        leadingOffset = tester.GetTopLeft(Find.ByKey(leadingKey));
        trailingOffset = tester.GetTopRight(Find.ByKey(trailingKey));

        // Leading and trailing widgets are vertically centered in the tile.
        Assert.Equal(centerPosition, leadingOffset.Dy - tileOffset.Dy);
        Assert.Equal(centerPosition, trailingOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.bottom] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.Bottom));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        leadingOffset = tester.GetTopLeft(Find.ByKey(leadingKey));
        trailingOffset = tester.GetTopRight(Find.ByKey(trailingKey));

        // Leading and trailing widgets are placed minVerticalPadding above
        // the bottom of the subtitle widget.
        double bottomPosition = tileHeight - minVerticalPadding - leadingHeight;
        Assert.Equal(bottomPosition, leadingOffset.Dy - tileOffset.Dy);
        Assert.Equal(bottomPosition, trailingOffset.Dy - tileOffset.Dy);
    }

    [Fact(DisplayName = "Material 2 titleAlignment position with title and subtitle widgets")]
    public void Material2TitleAlignmentPositionWithTitleAndSubtitleWidgets()
    {
        using FrameworkDartTester tester = CreateTester();
        Key leadingKey = new LabeledGlobalKey<State>(null);
        Key trailingKey = new LabeledGlobalKey<State>(null);
        const double leadingHeight = 24.0;
        const double titleHeight = 50.0;
        const double subtitleHeight = 50.0;
        const double trailingHeight = 24.0;
        const double minVerticalPadding = 10.0;
        double tileHeight = minVerticalPadding * 2 + titleHeight + subtitleHeight;

        Widget BuildFrame(ListTileTitleAlignment? titleAlignment = null) => new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new Center(
                    child: new ListTile(
                        titleAlignment: titleAlignment,
                        minVerticalPadding: minVerticalPadding,
                        leading: new SizedBox(key: leadingKey, width: 24.0, height: leadingHeight),
                        title: new SizedBox(width: 20.0, height: titleHeight),
                        subtitle: new SizedBox(width: 20.0, height: subtitleHeight),
                        trailing: new SizedBox(key: trailingKey, width: 24.0, height: trailingHeight)))));

        // If [ThemeData.useMaterial3] is false, the default title alignment is
        // [ListTileTitleAlignment.titleHeight], which positions the leading and
        // trailing widgets 16.0 pixels below the top of the tile widget.
        tester.PumpWidget(BuildFrame());
        Offset tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        Offset leadingOffset = tester.GetTopLeft(Find.ByKey(leadingKey));
        Offset trailingOffset = tester.GetTopRight(Find.ByKey(trailingKey));

        // Leading and trailing widgets are positioned 16.0 pixels below the
        // top of the tile widget.
        const double titlePosition = 16.0;
        Assert.Equal(titlePosition, leadingOffset.Dy - tileOffset.Dy);
        Assert.Equal(titlePosition, trailingOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.threeLine] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.ThreeLine));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        leadingOffset = tester.GetTopLeft(Find.ByKey(leadingKey));
        trailingOffset = tester.GetTopRight(Find.ByKey(trailingKey));

        // Leading and trailing widgets are vertically centered in the tile,
        // If the [ListTile.isThreeLine] property is false.
        double centerPosition = (tileHeight / 2) - (leadingHeight / 2);
        Assert.Equal(centerPosition, leadingOffset.Dy - tileOffset.Dy);
        Assert.Equal(centerPosition, trailingOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.titleHeight] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.TitleHeight));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        leadingOffset = tester.GetTopLeft(Find.ByKey(leadingKey));
        trailingOffset = tester.GetTopRight(Find.ByKey(trailingKey));

        // Leading and trailing widgets are positioned 16.0 pixels below the
        // top of the tile widget.
        Assert.Equal(titlePosition, leadingOffset.Dy - tileOffset.Dy);
        Assert.Equal(titlePosition, trailingOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.top] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.Top));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        leadingOffset = tester.GetTopLeft(Find.ByKey(leadingKey));
        trailingOffset = tester.GetTopRight(Find.ByKey(trailingKey));

        // Leading and trailing widgets are placed minVerticalPadding below
        // the top of the tile widget.
        double topPosition = minVerticalPadding;
        Assert.Equal(topPosition, leadingOffset.Dy - tileOffset.Dy);
        Assert.Equal(topPosition, trailingOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.center] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.Center));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        leadingOffset = tester.GetTopLeft(Find.ByKey(leadingKey));
        trailingOffset = tester.GetTopRight(Find.ByKey(trailingKey));

        // Leading and trailing widgets are vertically centered in the tile.
        Assert.Equal(centerPosition, leadingOffset.Dy - tileOffset.Dy);
        Assert.Equal(centerPosition, trailingOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.bottom] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.Bottom));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        leadingOffset = tester.GetTopLeft(Find.ByKey(leadingKey));
        trailingOffset = tester.GetTopRight(Find.ByKey(trailingKey));

        // Leading and trailing widgets are placed minVerticalPadding above
        // the bottom of the subtitle widget.
        double bottomPosition = tileHeight - minVerticalPadding - leadingHeight;
        Assert.Equal(bottomPosition, leadingOffset.Dy - tileOffset.Dy);
        Assert.Equal(bottomPosition, trailingOffset.Dy - tileOffset.Dy);
    }

    [Fact(DisplayName = "Material 2 ListTile.isThreeLine updates ListTileTitleAlignment.threeLine's alignment")]
    public void Material2ListTileIsThreeLineUpdatesListTileTitleAlignmentThreeLinesAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        Key leadingKey = new LabeledGlobalKey<State>(null);
        Key trailingKey = new LabeledGlobalKey<State>(null);
        const double leadingHeight = 24.0;
        const double titleHeight = 50.0;
        const double subtitleHeight = 50.0;
        const double trailingHeight = 24.0;
        const double minVerticalPadding = 10.0;
        double tileHeight = minVerticalPadding * 2 + titleHeight + subtitleHeight;

        Widget BuildFrame(ListTileTitleAlignment? titleAlignment = null, bool isThreeLine = false) => new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new Center(
                    child: new ListTile(
                        titleAlignment: titleAlignment,
                        minVerticalPadding: minVerticalPadding,
                        leading: new SizedBox(key: leadingKey, width: 24.0, height: leadingHeight),
                        title: new SizedBox(width: 20.0, height: titleHeight),
                        subtitle: new SizedBox(width: 20.0, height: subtitleHeight),
                        trailing: new SizedBox(key: trailingKey, width: 24.0, height: trailingHeight),
                        isThreeLine: isThreeLine))));

        // Set title alignment to threeLine.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.ThreeLine));
        Offset tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        Offset leadingOffset = tester.GetTopLeft(Find.ByKey(leadingKey));
        Offset trailingOffset = tester.GetTopRight(Find.ByKey(trailingKey));

        // If title alignment is threeLine and [ListTile.isThreeLine] is false,
        // leading and trailing widgets are centered vertically in the tile.
        double leadingTrailingPosition = (tileHeight / 2) - (leadingHeight / 2);
        Assert.Equal(leadingTrailingPosition, leadingOffset.Dy - tileOffset.Dy);
        Assert.Equal(leadingTrailingPosition, trailingOffset.Dy - tileOffset.Dy);

        // Set [ListTile.isThreeLine] to true to update the alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.ThreeLine, isThreeLine: true));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        leadingOffset = tester.GetTopLeft(Find.ByKey(leadingKey));
        trailingOffset = tester.GetTopRight(Find.ByKey(trailingKey));

        // The leading and trailing widgets are placed minVerticalPadding
        // to the top of the tile widget.
        Assert.Equal(minVerticalPadding, leadingOffset.Dy - tileOffset.Dy);
        Assert.Equal(minVerticalPadding, trailingOffset.Dy - tileOffset.Dy);
    }

    // Regression test for https://github.com/flutter/flutter/issues/165453
    [Fact(DisplayName = "ListTile isThreeLine")]
    public void ListTileIsThreeLine()
    {
        using FrameworkDartTester tester = CreateTester();
        const double height = 300;
        const double avatarTop = 130.0;
        const double placeholderTop = 138.0;

        Widget BuildFrame(
            bool? themeDataIsThreeLine = null,
            bool? themeIsThreeLine = null,
            bool? isThreeLine = null) => new MaterialApp(
            key: new UniqueKey(),
            theme: themeDataIsThreeLine != null
                ? new ThemeData(listTileTheme: new ListTileThemeData(IsThreeLine: themeDataIsThreeLine))
                : null,
            home: new Material.Material(
                child: new ListTileTheme(
                    data: themeIsThreeLine != null ? new ListTileThemeData(IsThreeLine: themeIsThreeLine) : null,
                    child: new ListView(
                        children: [
                            new ListTile(
                                isThreeLine: isThreeLine,
                                leading: new CircleAvatar(),
                                trailing: new SizedBox(height: 24.0, width: 24.0, child: new Placeholder()),
                                title: new Text("A"),
                                subtitle: new Text("A\nB\nC\nD\nE\nF\nG\nH\nI\nJ\nK\nL\nM")),
                            new ListTile(
                                isThreeLine: isThreeLine,
                                leading: new CircleAvatar(),
                                trailing: new SizedBox(height: 24.0, width: 24.0, child: new Placeholder()),
                                title: new Text("A"),
                                subtitle: new Text("A")),
                        ]))));

        void ExpectTwoLine()
        {
            Assert.Equal(Rect.FromLTWH(0.0, 0.0, 800.0, height), tester.GetRect(Find.ByType<ListTile>().At(0)));
            Assert.Equal(
                Rect.FromLTWH(16.0, avatarTop, 40.0, 40.0),
                tester.GetRect(Find.ByType<CircleAvatar>().At(0)));
            Assert.Equal(
                Rect.FromLTWH(800.0 - 24.0 - 24.0, placeholderTop, 24.0, 24.0),
                tester.GetRect(Find.ByType<Placeholder>().At(0)));
            Assert.Equal(Rect.FromLTWH(0.0, height, 800.0, 72.0), tester.GetRect(Find.ByType<ListTile>().At(1)));
            Assert.Equal(
                Rect.FromLTWH(16.0, height + 16.0, 40.0, 40.0),
                tester.GetRect(Find.ByType<CircleAvatar>().At(1)));
            Assert.Equal(
                Rect.FromLTWH(800.0 - 24.0 - 24.0, height + 24.0, 24.0, 24.0),
                tester.GetRect(Find.ByType<Placeholder>().At(1)));
        }

        void ExpectThreeLine()
        {
            Assert.Equal(Rect.FromLTWH(0.0, 0.0, 800.0, height), tester.GetRect(Find.ByType<ListTile>().At(0)));
            Assert.Equal(Rect.FromLTWH(16.0, 8.0, 40.0, 40.0), tester.GetRect(Find.ByType<CircleAvatar>().At(0)));
            Assert.Equal(
                Rect.FromLTWH(800.0 - 24.0 - 24.0, 8.0, 24.0, 24.0),
                tester.GetRect(Find.ByType<Placeholder>().At(0)));
            Assert.Equal(Rect.FromLTWH(0.0, height, 800.0, 88.0), tester.GetRect(Find.ByType<ListTile>().At(1)));
            Assert.Equal(
                Rect.FromLTWH(16.0, height + 8.0, 40.0, 40.0),
                tester.GetRect(Find.ByType<CircleAvatar>().At(1)));
            Assert.Equal(
                Rect.FromLTWH(800.0 - 24.0 - 24.0, height + 8.0, 24.0, 24.0),
                tester.GetRect(Find.ByType<Placeholder>().At(1)));
        }

        tester.PumpWidget(BuildFrame());
        ExpectTwoLine();

        tester.PumpWidget(BuildFrame(themeDataIsThreeLine: true));
        ExpectThreeLine();

        tester.PumpWidget(BuildFrame(themeDataIsThreeLine: false, themeIsThreeLine: true));
        ExpectThreeLine();

        tester.PumpWidget(BuildFrame(themeDataIsThreeLine: true, themeIsThreeLine: false));
        ExpectTwoLine();

        tester.PumpWidget(BuildFrame(isThreeLine: true));
        ExpectThreeLine();

        tester.PumpWidget(BuildFrame(themeIsThreeLine: true, isThreeLine: false));
        ExpectTwoLine();

        tester.PumpWidget(BuildFrame(themeDataIsThreeLine: true, isThreeLine: false));
        ExpectTwoLine();

        tester.PumpWidget(BuildFrame(themeDataIsThreeLine: true, themeIsThreeLine: true, isThreeLine: false));
        ExpectTwoLine();

        tester.PumpWidget(BuildFrame(themeIsThreeLine: false, isThreeLine: true));
        ExpectThreeLine();

        tester.PumpWidget(BuildFrame(themeDataIsThreeLine: false, isThreeLine: true));
        ExpectThreeLine();

        tester.PumpWidget(BuildFrame(themeDataIsThreeLine: false, themeIsThreeLine: false, isThreeLine: true));
        ExpectThreeLine();
    }

    [Fact(DisplayName = "ListTile statesController")]
    public void ListTileStatesController()
    {
        using FrameworkDartTester tester = CreateTester();
        int count = 0;
        void ValueChanged()
        {
            count += 1;
        }

        var controller = new WidgetStatesController();
        AddTearDown(() => controller.Dispose());
        controller.AddListener(ValueChanged);

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Center(
                    child: new ListTile(
                        statesController: controller,
                        onTap: () => { },
                        title: new Text("title"))))));

        Assert.Equal(new HashSet<WidgetState>(), controller.Value);
        Assert.Equal(0, count);

        Offset center = tester.GetCenter(Find.ByType<Text>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();

        Assert.Equal(new HashSet<WidgetState> { WidgetState.Hovered }, controller.Value);
        Assert.Equal(1, count);

        gesture.MoveTo(Offset.Zero);
        tester.PumpAndSettle();

        Assert.Equal(new HashSet<WidgetState>(), controller.Value);
        Assert.Equal(2, count);

        gesture.MoveTo(center);
        tester.PumpAndSettle();

        Assert.Equal(new HashSet<WidgetState> { WidgetState.Hovered }, controller.Value);
        Assert.Equal(3, count);

        gesture.Down(center);
        tester.PumpAndSettle();

        Assert.Equal(new HashSet<WidgetState> { WidgetState.Hovered, WidgetState.Pressed }, controller.Value);
        Assert.Equal(4, count);

        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(new HashSet<WidgetState> { WidgetState.Hovered }, controller.Value);
        Assert.Equal(5, count);

        gesture.MoveTo(Offset.Zero);
        tester.PumpAndSettle();

        Assert.Equal(new HashSet<WidgetState>(), controller.Value);
        Assert.Equal(6, count);

        gesture.Down(center);
        tester.PumpAndSettle();
        Assert.Equal(new HashSet<WidgetState> { WidgetState.Hovered, WidgetState.Pressed }, controller.Value);
        Assert.Equal(8, count); // adds hovered and pressed - two changes

        // If the button is rebuilt disabled, then the pressed state is
        // removed.
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Center(child: new ListTile(statesController: controller, title: new Text("title"))))));
        tester.PumpAndSettle();
        Assert.Equal(new HashSet<WidgetState> { WidgetState.Hovered, WidgetState.Disabled }, controller.Value);
        Assert.Equal(10, count); // removes pressed and adds disabled - two changes
        gesture.MoveTo(Offset.Zero);
        tester.PumpAndSettle();
        Assert.Equal(new HashSet<WidgetState> { WidgetState.Disabled }, controller.Value);
        Assert.Equal(11, count);
        gesture.RemovePointer();
    }

    [Fact(DisplayName = "ListTile does not crash at zero area")]
    public void ListTileDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Center(
                    child: SizedBox.Shrink(
                        child: new ListTile(
                            title: new Text("title"),
                            leading: new Icon(Icons.Add),
                            trailing: new Icon(Icons.Remove),
                            subtitle: new Text("subTitle")))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<ListTile>()));
    }

    [DebugOnlyFact(DisplayName = "ListTile shows warning when a Container with color wraps it")]
    public void ListTileShowsWarningWhenAContainerWithColorWrapsIt()
    {
        using FrameworkDartTester tester = CreateTester();
        List<FlutterErrorDetails> errorDetails = [];
        FlutterExceptionHandler? oldHandler = FlutterError.OnError;
        FlutterError.OnError = details => errorDetails.Add(details);

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Center(
                    child: new Container(
                        color: MaterialColors.Amber,
                        height: 200,
                        child: new ListTile(tileColor: MaterialColors.Red, title: new Text("ListTile")))))));

        FlutterError.OnError = oldHandler;

        Assert.NotEmpty(errorDetails);
        string message = errorDetails.First().ToString();
        Assert.Contains("ListTile background color or ink splashes may be invisible", message);
        Assert.Contains("The ListTile is wrapped in a ColoredBox", message);
        Assert.Contains("ListTile:", message);
        Assert.Contains("tileColor:", message);
        Assert.Contains("ColoredBox:", message);
        Assert.Contains("color:", message);
    }

    [DebugOnlyFact(DisplayName = "ListTile throw exception when wrapped in ColoredBox with non-transparent color")]
    public void ListTileThrowExceptionWhenWrappedInColoredBoxWithNonTransparentColor()
    {
        using FrameworkDartTester tester = CreateTester();
        List<FlutterErrorDetails> errorDetails = [];
        FlutterExceptionHandler? oldHandler = FlutterError.OnError;
        FlutterError.OnError = details => errorDetails.Add(details);

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Center(
                    child: new ColoredBox(
                        color: MaterialColors.Amber,
                        child: new ListTile(tileColor: MaterialColors.Red, title: new Text("ListTile")))))));

        FlutterError.OnError = oldHandler;

        Assert.NotEmpty(errorDetails);
        string message = errorDetails.First().ToString();
        Assert.Contains("ListTile background color or ink splashes may be invisible", message);
        Assert.Contains("The ListTile is wrapped in a ColoredBox", message);
        Assert.Contains("ListTile:", message);
        Assert.Contains("tileColor:", message);
        Assert.Contains("ColoredBox:", message);
        Assert.Contains("color:", message);
    }

    [DebugOnlyFact(DisplayName = "ListTile throw exception when wrapped in DecoratedBox with non-transparent color")]
    public void ListTileThrowExceptionWhenWrappedInDecoratedBoxWithNonTransparentColor()
    {
        using FrameworkDartTester tester = CreateTester();
        List<FlutterErrorDetails> errorDetails = [];
        FlutterExceptionHandler? oldHandler = FlutterError.OnError;
        FlutterError.OnError = details => errorDetails.Add(details);

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Center(
                    child: new DecoratedBox(
                        decoration: new BoxDecoration(Color: MaterialColors.Amber),
                        child: new ListTile(tileColor: MaterialColors.Red, title: new Text("ListTile")))))));

        FlutterError.OnError = oldHandler;

        Assert.NotEmpty(errorDetails);
        string message = errorDetails.First().ToString();
        Assert.Contains("ListTile background color or ink splashes may be invisible", message);
        Assert.Contains("The ListTile is wrapped in a DecoratedBox", message);
        Assert.Contains("ListTile:", message);
        Assert.Contains("tileColor:", message);
        Assert.Contains("DecoratedBox:", message);
        Assert.Contains("bg", message);
    }

    [Fact(DisplayName = "ListTile does not throw exception when parent has no/transparent color")]
    public void ListTileDoesNotThrowExceptionWhenParentHasNoTransparentColor()
    {
        using FrameworkDartTester tester = CreateTester();
        List<FlutterErrorDetails> errorDetails = [];
        FlutterExceptionHandler? oldHandler = FlutterError.OnError;
        FlutterError.OnError = details => errorDetails.Add(details);

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Center(
                    child: new ColoredBox(
                        color: MaterialColors.Transparent,
                        child: new ListTile(
                            tileColor: MaterialColors.Red,
                            title: new Text("Visible ListTile")))))));
        FlutterError.OnError = oldHandler;

        Assert.Empty(errorDetails);
    }

    private sealed class TestIcon : StatefulWidget
    {
        public TestIcon(Key? key = null) : base(key: key)
        {
        }

        public override State CreateState() => new TestIconState();
    }

    private sealed class TestIconState : State<TestIcon>
    {
        public IconThemeData IconTheme { get; set; } = null!;

        public override Widget Build(BuildContext context)
        {
            IconTheme = Plumix.Widgets.IconTheme.Of(context);
            return new Icon(Icons.Add);
        }
    }

    private sealed class TestText : StatefulWidget
    {
        public TestText(string text, Key? key = null) : base(key: key)
        {
            Text = text;
        }

        public string Text { get; }

        public override State CreateState() => new TestTextState();
    }

    private sealed class TestTextState : State<TestText>
    {
        public TextStyle TextStyle { get; set; } = null!;

        public override Widget Build(BuildContext context)
        {
            TextStyle = DefaultTextStyle.Of(context).Style;
            return new Text(Widget.Text);
        }
    }
}
