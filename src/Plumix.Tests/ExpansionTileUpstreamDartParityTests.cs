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

// Dart parity source: material_ui/test/expansion_tile_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ExpansionTileUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly Color DividerColor = new Color(0x1f333333);

    private static readonly Color ForegroundColor = MaterialColors.BlueAccent;

    private static readonly Color UnselectedWidgetColor = MaterialColors.Black54;

    private static readonly Color HeaderColor = MaterialColors.Black45;

    private Material.Material GetMaterial(FrameworkDartTester tester) =>
        tester.Widget<Material.Material>(Find.Descendant(
        of: Find.ByType<ExpansionTile>(),
        matching: Find.ByType<Material.Material>()));

    [Theory(DisplayName = "ExpansionTile initial state")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void ExpansionTileInitialState(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        Key topKey = new UniqueKey();
        Key tileKey = new UniqueKey();
        Key expandedKey = new PageStorageKey<string>("expanded");
        Key collapsedKey = new PageStorageKey<string>("collapsed");
        Key defaultKey = new PageStorageKey<string>("default");

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(dividerColor: DividerColor),
            home: new Material.Material(
                child: new SingleChildScrollView(
                    child: new Column(
                        children: [
                            new ListTile(title: new Text("Top"), key: topKey),
                            new ExpansionTile(
                                key: expandedKey,
                                initiallyExpanded: true,
                                title: new Text("Expanded"),
                                backgroundColor: MaterialColors.Red,
                                children: [new ListTile(key: tileKey, title: new Text("0"))]),
                            new ExpansionTile(
                                key: collapsedKey,
                                title: new Text("Collapsed"),
                                children: [new ListTile(key: tileKey, title: new Text("0"))]),
                            new ExpansionTile(
                                key: defaultKey,
                                title: new Text("Default"),
                                children: [new ListTile(title: new Text("0"))]),
                        ])))));

        double GetHeight(Key key) => tester.GetSize(Find.ByKey(key)).Height;
        DecoratedBox GetDecoratedBox(Key key) => tester.FirstWidget<DecoratedBox>(Find.Descendant(
            of: Find.ByKey(key),
            matching: Find.ByType<DecoratedBox>()));

        Assert.Equal(GetHeight(expandedKey) - GetHeight(tileKey) - 2.0, GetHeight(topKey));
        Assert.Equal(GetHeight(collapsedKey) - 2.0, GetHeight(topKey));
        Assert.Equal(GetHeight(defaultKey) - 2.0, GetHeight(topKey));

        var expandedContainerDecoration = (ShapeDecoration)GetDecoratedBox(expandedKey).Decoration;
        Assert.Equal(MaterialColors.Red, expandedContainerDecoration.Color);
        Assert.Equal(DividerColor, ((Border)expandedContainerDecoration.Shape).Top.Color);
        Assert.Equal(DividerColor, ((Border)expandedContainerDecoration.Shape).Bottom.Color);

        var collapsedContainerDecoration = (ShapeDecoration)GetDecoratedBox(collapsedKey).Decoration;
        Assert.Equal(MaterialColors.Transparent, collapsedContainerDecoration.Color);
        Assert.Equal(MaterialColors.Transparent, ((Border)collapsedContainerDecoration.Shape).Top.Color);
        Assert.Equal(MaterialColors.Transparent, ((Border)collapsedContainerDecoration.Shape).Bottom.Color);

        tester.Tap(Find.Text("Expanded"));
        tester.Tap(Find.Text("Collapsed"));
        tester.Tap(Find.Text("Default"));

        tester.Pump();

        // Pump to the middle of the animation for expansion.
        tester.Pump(TimeSpan.FromMilliseconds(100));
        var collapsingContainerDecoration = (ShapeDecoration)GetDecoratedBox(collapsedKey).Decoration;
        Assert.Equal(MaterialColors.Transparent, collapsingContainerDecoration.Color);
        AssertSameColor(new Color(0x15222222), ((Border)collapsingContainerDecoration.Shape).Top.Color);
        AssertSameColor(new Color(0x15222222), ((Border)collapsingContainerDecoration.Shape).Bottom.Color);

        // Pump all the way to the end now.
        tester.Pump(TimeSpan.FromSeconds(1));

        Assert.Equal(GetHeight(expandedKey) - 2.0, GetHeight(topKey));
        Assert.Equal(GetHeight(collapsedKey) - GetHeight(tileKey) - 2.0, GetHeight(topKey));
        Assert.Equal(GetHeight(defaultKey) - GetHeight(tileKey) - 2.0, GetHeight(topKey));

        // Expanded should be collapsed now.
        expandedContainerDecoration = (ShapeDecoration)GetDecoratedBox(expandedKey).Decoration;
        Assert.Equal(MaterialColors.Transparent, expandedContainerDecoration.Color);
        Assert.Equal(MaterialColors.Transparent, ((Border)expandedContainerDecoration.Shape).Top.Color);
        Assert.Equal(MaterialColors.Transparent, ((Border)expandedContainerDecoration.Shape).Bottom.Color);

        // Collapsed should be expanded now.
        collapsedContainerDecoration = (ShapeDecoration)GetDecoratedBox(collapsedKey).Decoration;
        Assert.Equal(MaterialColors.Transparent, collapsedContainerDecoration.Color);
        Assert.Equal(DividerColor, ((Border)collapsedContainerDecoration.Shape).Top.Color);
        Assert.Equal(DividerColor, ((Border)collapsedContainerDecoration.Shape).Bottom.Color);
    }

    [Theory(DisplayName = "ExpansionTile Theme dependencies")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void ExpansionTileThemeDependencies(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        Key expandedTitleKey = new UniqueKey();
        Key collapsedTitleKey = new UniqueKey();
        Key expandedIconKey = new UniqueKey();
        Key collapsedIconKey = new UniqueKey();

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                useMaterial3: false,
                colorScheme: ColorScheme.FromSwatch().CopyWith(primary: ForegroundColor),
                unselectedWidgetColor: UnselectedWidgetColor,
                textTheme: new TextTheme(titleMedium: new TextStyle(Color: HeaderColor))),
            home: new Material.Material(
                child: new SingleChildScrollView(
                    child: new Column(
                        children: [
                            new ListTile(title: new Text("Top")),
                            new ExpansionTile(
                                initiallyExpanded: true,
                                title: new TestText("Expanded", key: expandedTitleKey),
                                backgroundColor: MaterialColors.Red,
                                trailing: new TestIcon(key: expandedIconKey),
                                children: [new ListTile(title: new Text("0"))]),
                            new ExpansionTile(
                                title: new TestText("Collapsed", key: collapsedTitleKey),
                                trailing: new TestIcon(key: collapsedIconKey),
                                children: [new ListTile(title: new Text("0"))]),
                        ])))));

        Color IconColor(Key key) => tester.State<TestIconState>(Find.ByKey(key)).IconTheme.Color!;
        Color TextColor(Key key) => tester.State<TestTextState>(Find.ByKey(key)).TextStyle.Color!;

        Assert.Equal(ForegroundColor, TextColor(expandedTitleKey));
        Assert.Equal(HeaderColor, TextColor(collapsedTitleKey));
        Assert.Equal(ForegroundColor, IconColor(expandedIconKey));
        Assert.Equal(UnselectedWidgetColor, IconColor(collapsedIconKey));

        // Tap both tiles to change their state: collapse and extend respectively
        tester.Tap(Find.Text("Expanded"));
        tester.Tap(Find.Text("Collapsed"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));

        Assert.Equal(HeaderColor, TextColor(expandedTitleKey));
        Assert.Equal(ForegroundColor, TextColor(collapsedTitleKey));
        Assert.Equal(UnselectedWidgetColor, IconColor(expandedIconKey));
        Assert.Equal(ForegroundColor, IconColor(collapsedIconKey));
    }

    [Fact(DisplayName = "ExpansionTile subtitle")]
    public void ExpansionTileSubtitle()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new ExpansionTile(
                    title: new Text("Title"),
                    subtitle: new Text("Subtitle"),
                    children: [new ListTile(title: new Text("0"))]))));

        Finds.OneWidget(Find.Text("Subtitle"));
    }

    [Fact(DisplayName = "ExpansionTile maintainState")]
    public void ExpansionTileMaintainState()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: TargetPlatform.IOS, dividerColor: DividerColor),
            home: new Material.Material(
                child: new SingleChildScrollView(
                    child: new Column(
                        children: [
                            new ExpansionTile(
                                title: new Text("Tile 1"),
                                maintainState: true,
                                children: [new Text("Maintaining State")]),
                            new ExpansionTile(title: new Text("Title 2"), children: [new Text("Discarding State")]),
                        ])))));

        // This text should be offstage while ExpansionTile collapsed
        Finds.OneWidget(Find.Text("Maintaining State", skipOffstage: false));
        Finds.Nothing(Find.Text("Maintaining State"));
        // This text shouldn't be there while ExpansionTile collapsed
        Finds.Nothing(Find.Text("Discarding State"));
    }

    [Fact(DisplayName = "ExpansionTile padding test")]
    public void ExpansionTilePaddingTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new ExpansionTile(
                        title: new Text("Hello"),
                        tilePadding: EdgeInsets.FromLTRB(8, 12, 4, 10))))));

        Rect titleRect = tester.GetRect(Find.Text("Hello"));
        Rect trailingRect = tester.GetRect(Find.ByIcon(Icons.ExpandMore));
        Rect listTileRect = tester.GetRect(Find.ByType<ListTile>());
        var tallerWidget = titleRect.Height > trailingRect.Height ? titleRect : trailingRect;

        // Check the positions of title and trailing Widgets, after padding is applied.
        Assert.Equal(titleRect.Left - 8, listTileRect.Left);
        Assert.Equal(trailingRect.Right + 4, listTileRect.Right);

        // Calculate the remaining height of ListTile from the default height.
        double remainingHeight = 56 - tallerWidget.Height;
        Assert.Equal(tallerWidget.Top - remainingHeight / 2 - 12, listTileRect.Top);
        Assert.Equal(tallerWidget.Bottom + remainingHeight / 2 + 10, listTileRect.Bottom);
    }

    [Fact(DisplayName = "ExpansionTile expandedAlignment test")]
    public void ExpansionTileExpandedAlignmentTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new ExpansionTile(
                        title: new Text("title"),
                        expandedAlignment: Alignment.CenterLeft,
                        children: [
                            new SizedBox(height: 100, width: 100),
                            new SizedBox(height: 100, width: 80),
                        ])))));

        tester.Tap(Find.Text("title"));
        tester.PumpAndSettle();

        Rect columnRect = tester.GetRect(Find.ByType<Column>().Last);

        // The expandedAlignment is used to define the alignment of the Column widget in
        // expanded tile, not the alignment of the children inside the Column.
        Assert.Equal(0.0, columnRect.Left);
        // The width of the Column is the width of the largest child. The largest width
        // being 100.0, the offset of the right edge of Column from X-axis should be 100.0.
        Assert.Equal(100.0, columnRect.Right);
    }

    [Fact(DisplayName = "ExpansionTile expandedAlignment with directional test")]
    public void ExpansionTileExpandedAlignmentWithDirectionalTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new Material.Material(
                    child: new Center(
                        child: new ExpansionTile(
                            title: new Text("title"),
                            expandedAlignment: AlignmentDirectional.TopEnd,
                            children: [
                                new SizedBox(height: 100, width: 100),
                                new SizedBox(height: 100, width: 80),
                            ]))))));

        tester.Tap(Find.Text("title"));
        tester.PumpAndSettle();

        Rect columnRect = tester.GetRect(Find.ByType<Column>().Last);

        // The expandedAlignment is used to define the alignment of the Column widget in
        // expanded tile, not the alignment of the children inside the Column.
        Assert.Equal(0.0, columnRect.Left);
        // The width of the Column is the width of the largest child. The largest width
        // being 100.0, the offset of the right edge of Column from X-axis should be 100.0.
        Assert.Equal(100.0, columnRect.Right);
    }

    [Fact(DisplayName = "ExpansionTile expandedCrossAxisAlignment test")]
    public void ExpansionTileExpandedCrossAxisAlignmentTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new ExpansionTile(
                        title: new Text("title"),
                        // Set the column's alignment to Alignment.centerRight to test CrossAxisAlignment
                        // of children widgets. This helps distinguish the effect of expandedAlignment
                        // and expandedCrossAxisAlignment later in the test.
                        expandedAlignment: Alignment.CenterRight,
                        expandedCrossAxisAlignment: CrossAxisAlignment.Start,
                        children: [
                            new SizedBox(height: 100, width: 100, key: child0Key),
                            new SizedBox(height: 100, width: 80, key: child1Key),
                        ])))));

        tester.Tap(Find.Text("title"));
        tester.PumpAndSettle();

        Rect columnRect = tester.GetRect(Find.ByType<Column>().Last);
        Rect child0Rect = tester.GetRect(Find.ByKey(child0Key));
        Rect child1Rect = tester.GetRect(Find.ByKey(child1Key));

        // Since expandedAlignment is set to Alignment.centerRight, the column of children
        // should be aligned to the center right of the expanded tile. This provides confirmation
        // that the expandedCrossAxisAlignment.start is 700.0, where columnRect.left is.
        Assert.Equal(800.0, columnRect.Right);
        // The width of the Column is the width of the largest child. The largest width
        // being 100.0, the offset of the left edge of Column from X-axis should be 700.0.
        Assert.Equal(700.0, columnRect.Left);

        // Considering the value of expandedCrossAxisAlignment is CrossAxisAlignment.start,
        // the offset of the left edge of both the children from X-axis should be 700.0.
        Assert.Equal(700.0, child0Rect.Left);
        Assert.Equal(700.0, child1Rect.Left);
    }

    [Fact(DisplayName = "ExpansionTile expandedCrossAxisAlignment with directional expandedAlignment test")]
    public void ExpansionTileExpandedCrossAxisAlignmentWithDirectionalExpandedAlignmentTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");

        tester.PumpWidget(new MaterialApp(
            home: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new Material.Material(
                    child: new Center(
                        child: new ExpansionTile(
                            title: new Text("title"),
                            // Set the column's alignment to AlignmentDirectional.centerStart to test CrossAxisAlignment
                            // of children widgets. This helps distinguish the effect of expandedAlignment
                            // and expandedCrossAxisAlignment later in the test.
                            expandedAlignment: AlignmentDirectional.CenterStart,
                            expandedCrossAxisAlignment: CrossAxisAlignment.End,
                            children: [
                                new SizedBox(height: 100, width: 100, key: child0Key),
                                new SizedBox(height: 100, width: 80, key: child1Key),
                            ]))))));

        tester.Tap(Find.Text("title"));
        tester.PumpAndSettle();

        Rect columnRect = tester.GetRect(Find.ByType<Column>().Last);
        Rect child0Rect = tester.GetRect(Find.ByKey(child0Key));
        Rect child1Rect = tester.GetRect(Find.ByKey(child1Key));

        // With `textDirection` set to `TextDirection.rtl`, `AlignmentDirectional.centerStart`
        // resolves to `Alignment.centerRight`. The column of children should be aligned to the
        // center right of the expanded tile.
        Assert.Equal(800.0, columnRect.Right);
        // The width of the Column is the width of the largest child. The largest width
        // being 100.0, the offset of the left edge of Column from X-axis should be 700.0.
        Assert.Equal(700.0, columnRect.Left);

        // With `textDirection` set to `TextDirection.rtl`, `CrossAxisAlignment.end` aligns children to the left.
        // The offset of the left edge of both children from the X-axis should be 700.0.
        Assert.Equal(700.0, child0Rect.Left);
        Assert.Equal(700.0, child1Rect.Left);
    }

    [DebugOnlyFact(DisplayName = "CrossAxisAlignment.baseline is not allowed")]
    public void CrossAxisAlignmentBaselineIsNotAllowed()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.ThrowsAny<AssertionError>(
            () => new MaterialApp(
                home: new Material.Material(
                    child: new ExpansionTile(
                        initiallyExpanded: true,
                        title: new Text("title"),
                        expandedCrossAxisAlignment: CrossAxisAlignment.Baseline))));
    }

    [Fact(DisplayName = "expandedCrossAxisAlignment and expandedAlignment default values")]
    public void ExpandedCrossAxisAlignmentAndExpandedAlignmentDefaultValues()
    {
        using FrameworkDartTester tester = CreateTester();
        var child1Key = new ValueKey<string>("child1");

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new ExpansionTile(
                        title: new Text("title"),
                        children: [
                            new SizedBox(height: 100, width: 100),
                            new SizedBox(height: 100, width: 80, key: child1Key),
                        ])))));

        tester.Tap(Find.Text("title"));
        tester.PumpAndSettle();

        Rect columnRect = tester.GetRect(Find.ByType<Column>().Last);
        Rect child1Rect = tester.GetRect(Find.ByKey(child1Key));

        // The default viewport size is Size(800, 600).
        // By default the value of extendedAlignment is Alignment.center, hence the offset
        // of left and right edges from x axis should be equal.
        Assert.Equal(800 - columnRect.Right, columnRect.Left);

        // By default the value of extendedCrossAxisAlignment is CrossAxisAlignment.center, hence
        // the offset of left and right edges from Column should be equal.
        Assert.Equal(columnRect.Right - child1Rect.Right, child1Rect.Left - columnRect.Left);
    }

    [Fact(DisplayName = "childrenPadding default value")]
    public void ChildrenPaddingDefaultValue()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new ExpansionTile(
                        title: new Text("title"),
                        children: [new SizedBox(height: 100, width: 100)])))));

        tester.Tap(Find.Text("title"));
        tester.PumpAndSettle();

        Rect columnRect = tester.GetRect(Find.ByType<Column>().Last);
        Rect paddingRect = tester.GetRect(Find.ByType<Padding>().Last);

        // By default, the value of childrenPadding is EdgeInsets.zero, hence offset
        // of all the edges from x-axis and y-axis should be equal for Padding and Column.
        Assert.Equal(paddingRect.Top, columnRect.Top);
        Assert.Equal(paddingRect.Left, columnRect.Left);
        Assert.Equal(paddingRect.Right, columnRect.Right);
        Assert.Equal(paddingRect.Bottom, columnRect.Bottom);
    }

    [Fact(DisplayName = "ExpansionTile childrenPadding test")]
    public void ExpansionTileChildrenPaddingTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new ExpansionTile(
                        title: new Text("title"),
                        childrenPadding: EdgeInsets.FromLTRB(10, 8, 12, 4),
                        children: [new SizedBox(height: 100, width: 100)])))));

        tester.Tap(Find.Text("title"));
        tester.PumpAndSettle();

        Rect columnRect = tester.GetRect(Find.ByType<Column>().Last);
        Rect paddingRect = tester.GetRect(Find.ByType<Padding>().Last);

        // Check the offset of all the edges from x-axis and y-axis after childrenPadding
        // is applied.
        Assert.Equal(paddingRect.Left + 10, columnRect.Left);
        Assert.Equal(paddingRect.Top + 8, columnRect.Top);
        Assert.Equal(paddingRect.Right - 12, columnRect.Right);
        Assert.Equal(paddingRect.Bottom - 4, columnRect.Bottom);
    }

    [Fact(DisplayName = "ExpansionTile.collapsedBackgroundColor")]
    public void ExpansionTileCollapsedBackgroundColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var expansionTileKey = new ValueKey<string>("expansionTileKey");
        Color backgroundColor = MaterialColors.Red;
        Color collapsedBackgroundColor = MaterialColors.Brown;

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ExpansionTile(
                    key: expansionTileKey,
                    title: new Text("Title"),
                    backgroundColor: backgroundColor,
                    collapsedBackgroundColor: collapsedBackgroundColor,
                    children: [new SizedBox(height: 100, width: 100)]))));

        var shapeDecoration = (ShapeDecoration)tester.FirstWidget<DecoratedBox>(Find.Descendant(
            of: Find.ByKey(expansionTileKey),
            matching: Find.ByType<DecoratedBox>())).Decoration;

        Assert.Equal(collapsedBackgroundColor, shapeDecoration.Color);

        tester.Tap(Find.Text("Title"));
        tester.PumpAndSettle();

        shapeDecoration = (ShapeDecoration)tester.FirstWidget<DecoratedBox>(Find.Descendant(
            of: Find.ByKey(expansionTileKey),
            matching: Find.ByType<DecoratedBox>())).Decoration;

        Assert.Equal(backgroundColor, shapeDecoration.Color);
    }

    [Fact(DisplayName = "ExpansionTile default iconColor, textColor")]
    public void ExpansionTileDefaultIconColorTextColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(
                child: new ExpansionTile(
                    title: new TestText("title"),
                    trailing: new TestIcon(),
                    children: [new SizedBox(height: 100, width: 100)]))));

        Color GetIconColor() => tester.State<TestIconState>(Find.ByType<TestIcon>()).IconTheme.Color!;
        Color GetTextColor() => tester.State<TestTextState>(Find.ByType<TestText>()).TextStyle.Color!;

        Assert.Equal(theme.ColorScheme.OnSurfaceVariant, GetIconColor());
        Assert.Equal(theme.ColorScheme.OnSurface, GetTextColor());

        tester.Tap(Find.Text("title"));
        tester.PumpAndSettle();

        Assert.Equal(theme.ColorScheme.Primary, GetIconColor());
        Assert.Equal(theme.ColorScheme.OnSurface, GetTextColor());
    }

    [Fact(DisplayName = "ExpansionTile iconColor, textColor")]
    public void ExpansionTileIconColorTextColor()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/pull/78281
        var iconColor = new Color(0xff00ff00);
        var collapsedIconColor = new Color(0xff0000ff);
        var textColor = new Color(0xff00ffff);
        var collapsedTextColor = new Color(0xffff00ff);

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ExpansionTile(
                    iconColor: iconColor,
                    collapsedIconColor: collapsedIconColor,
                    textColor: textColor,
                    collapsedTextColor: collapsedTextColor,
                    title: new TestText("title"),
                    trailing: new TestIcon(),
                    children: [new SizedBox(height: 100, width: 100)]))));

        Color GetIconColor() => tester.State<TestIconState>(Find.ByType<TestIcon>()).IconTheme.Color!;
        Color GetTextColor() => tester.State<TestTextState>(Find.ByType<TestText>()).TextStyle.Color!;

        Assert.Equal(collapsedIconColor, GetIconColor());
        Assert.Equal(collapsedTextColor, GetTextColor());

        tester.Tap(Find.Text("title"));
        tester.PumpAndSettle();

        Assert.Equal(iconColor, GetIconColor());
        Assert.Equal(textColor, GetTextColor());
    }

    [Fact(DisplayName = "ExpansionTile shows hover color with opaque backgroundColor")]
    public void ExpansionTileShowsHoverColorWithOpaqueBackgroundColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color hoverColor = MaterialColors.Green; // Green
        Color backgroundColor = MaterialColors.Blue; // Blue

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(hoverColor: hoverColor),
            home: new Material.Material(
                child: new ExpansionTile(title: new Text("Title"), collapsedBackgroundColor: backgroundColor))));

        Finder materialFinder = Find.Descendant(
            of: Find.ByType<ExpansionTile>(),
            matching: Find.ByType<Material.Material>());

        // Hover the tile.
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: Offset.Zero);
        tester.Pump();
        gesture.MoveTo(tester.GetCenter(Find.Text("Title")));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            materialFinder,
            PaintPattern.Paints.Rect(color: MaterialColors.Transparent).Rect(color: hoverColor));
    }

    [Fact(DisplayName = "ExpansionTile shows focus color with opaque backgroundColor")]
    public void ExpansionTileShowsFocusColorWithOpaqueBackgroundColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color focusColor = MaterialColors.Pink; // Green
        Color backgroundColor = MaterialColors.Amber; // Blue

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(focusColor: focusColor),
            home: new Material.Material(
                child: new ExpansionTile(title: new Text("Title"), collapsedBackgroundColor: backgroundColor))));

        Finder materialFinder = Find.Descendant(
            of: Find.ByType<ExpansionTile>(),
            matching: Find.ByType<Material.Material>());

        // Focus the tile.
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.PumpAndSettle();

        PaintAssert.Paints(
            materialFinder,
            PaintPattern.Paints.Rect(color: MaterialColors.Transparent).Rect(color: focusColor));
    }

    [Fact(DisplayName = "ExpansionTile Border")]
    public void ExpansionTileBorder()
    {
        using FrameworkDartTester tester = CreateTester();
        Key expansionTileKey = new PageStorageKey<string>("expansionTile");

        var collapsedShape = new Border(
            top: new BorderSide(color: MaterialColors.Blue),
            bottom: new BorderSide(color: MaterialColors.Green));
        var shape = Border.All(color: MaterialColors.Red);

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ExpansionTile(
                    key: expansionTileKey,
                    title: new Text("ExpansionTile"),
                    collapsedShape: collapsedShape,
                    shape: shape,
                    children: [new ListTile(title: new Text("0"))]))));

        // When a custom shape is provided, ExpansionTile will use the
        // Material widget to draw the shape and background color
        // instead of a Container.
        Material.Material material = GetMaterial(tester);
        // ExpansionTile should be collapsed initially.
        Assert.Equal(collapsedShape, material.Shape);
        Assert.Equal(Clip.AntiAlias, material.ClipBehavior);

        tester.Tap(Find.Text("ExpansionTile"));
        tester.PumpAndSettle();

        // ExpansionTile should be Expanded now.
        material = GetMaterial(tester);
        Assert.Equal(shape, material.Shape);
        Assert.Equal(Clip.AntiAlias, material.ClipBehavior);
    }

    [Fact(DisplayName = "ExpansionTile platform controlAffinity test")]
    public void ExpansionTilePlatformControlAffinityTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(child: new ExpansionTile(title: new Text("Title")))));

        ListTile listTile = tester.Widget<ListTile>(Find.ByType<ListTile>());
        Assert.Null(listTile.Leading);
        Assert.IsType<RotationTransition>(listTile.Trailing);
    }

    [Fact(DisplayName = "ExpansionTile trailing controlAffinity test")]
    public void ExpansionTileTrailingControlAffinityTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ExpansionTile(
                    title: new Text("Title"),
                    controlAffinity: ListTileControlAffinity.Trailing))));

        ListTile listTile = tester.Widget<ListTile>(Find.ByType<ListTile>());
        Assert.Null(listTile.Leading);
        Assert.IsType<RotationTransition>(listTile.Trailing);
    }

    [Fact(DisplayName = "ExpansionTile leading controlAffinity test")]
    public void ExpansionTileLeadingControlAffinityTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ExpansionTile(
                    title: new Text("Title"),
                    controlAffinity: ListTileControlAffinity.Leading))));

        ListTile listTile = tester.Widget<ListTile>(Find.ByType<ListTile>());
        Assert.IsType<RotationTransition>(listTile.Leading);
        Assert.Null(listTile.Trailing);
    }

    [Fact(DisplayName = "ExpansionTile override rotating icon test")]
    public void ExpansionTileOverrideRotatingIconTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ExpansionTile(
                    title: new Text("Title"),
                    leading: new Icon(Icons.Info),
                    controlAffinity: ListTileControlAffinity.Leading))));

        ListTile listTile = tester.Widget<ListTile>(Find.ByType<ListTile>());
        Assert.IsType<Icon>(listTile.Leading);
        Assert.Null(listTile.Trailing);
    }

    [Fact(DisplayName = "Nested ListTile Semantics")]
    public void NestedListTileSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        SemanticsHandle handle = tester.EnsureSemantics();

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Column(
                    children: [
                        new ExpansionTile(
                            title: new Text("First Expansion Tile"),
                            internalAddSemanticForOnTap: true),
                        new ExpansionTile(
                            initiallyExpanded: true,
                            title: new Text("Second Expansion Tile"),
                            internalAddSemanticForOnTap: true),
                    ]))));

        tester.PumpAndSettle();

        // Focus the first ExpansionTile.
        FocusManager.Instance.PrimaryFocus?.NextFocus();
        tester.PumpAndSettle();

        // The first list tile is focused.
        ExpectSemantics(
            tester.GetSemantics(Find.ByType<ListTile>().First),
            MatchesSemantics(
                isButton: true,
                hasTapAction: true,
                hasFocusAction: true,
                hasEnabledState: true,
                hasSelectedState: true,
                isEnabled: true,
                isFocused: true,
                isFocusable: true,
                label: "First Expansion Tile",
                textDirection: TextDirection.Ltr));

        // The first list tile is not focused.
        ExpectSemantics(
            tester.GetSemantics(Find.ByType<ListTile>().Last),
            MatchesSemantics(
                isButton: true,
                hasTapAction: true,
                hasFocusAction: true,
                hasEnabledState: true,
                hasSelectedState: true,
                isEnabled: true,
                isFocusable: true,
                label: "Second Expansion Tile",
                textDirection: TextDirection.Ltr));
        handle.Dispose();
    }

    [Fact(DisplayName = "ExpansionTile Semantics announcement")]
    public void ExpansionTileSemanticsAnnouncement()
    {
        // Upstream skips iOS (flutter#122101) and Android (flutter#165510).
        using IDisposable variant = TargetPlatformVariant.Override(TargetPlatform.Linux);
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        var localizations = new DefaultMaterialLocalizations();
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ExpansionTile(
                    title: new Text("Title"),
                    children: [new SizedBox(height: 100, width: 100)]))));

        // There is no semantics announcement without tap action.
        Assert.Empty(tester.TakeAnnouncements());

        // Tap the title to expand ExpansionTile.
        tester.Tap(Find.Text("Title"));
        tester.PumpAndSettle();

        // The announcement should be the opposite of the current state.
        // The ExpansionTile is expanded, so the announcement should be
        // "Expanded".
        Assert.Equal(localizations.CollapsedHint, tester.TakeAnnouncements().First().Message);

        // Tap the title to collapse ExpansionTile.
        tester.Tap(Find.Text("Title"));
        tester.PumpAndSettle();

        // The announcement should be the opposite of the current state.
        // The ExpansionTile is collapsed, so the announcement should be
        // "Collapsed".
        Assert.Equal(localizations.ExpandedHint, tester.TakeAnnouncements().First().Message);
        handle.Dispose();
    }

    [Fact(DisplayName = "ExpansionTile reports error when SemanticsService.sendAnnouncement fails")]
    public void ExpansionTileReportsErrorWhenSemanticsServiceSendAnnouncementFails()
    {
        using FrameworkDartTester tester = CreateTester();
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.MacOS;
        try
        {
            List<FlutterErrorDetails> errors = [];
            FlutterExceptionHandler? originalOnError = FlutterError.OnError;
            FlutterError.OnError = details =>
            {
                string contextStr = details.Context?.ToString() ?? "";
                if (contextStr.Contains("while sending semantics announcement"))
                {
                    errors.Add(details);
                    return;
                }

                originalOnError?.Invoke(details);
            };
            AddTearDown(() =>
            {
                FlutterError.OnError = originalOnError;
                tester.Binding.SetMockMessageHandler(
                    SystemChannels.Accessibility.Name,
                    null);
            });

            tester.Binding.SetMockMessageHandler(
                SystemChannels.Accessibility.Name,
                message =>
                {
                    var codec = new StandardMessageCodec();
                    object? decoded = codec.DecodeMessage(message);
                    if (decoded is System.Collections.IDictionary map && Equals(map["type"], "announce"))
                    {
                        var data = new ByteData(1);
                        data.SetUint8(0, 255); // Invalid type byte
                        return Task.FromResult<ByteData?>(data);
                    }

                    return null; // Success for other events
                });

            tester.PumpWidget(new MaterialApp(
                home: new Material.Material(
                    child: new ExpansionTile(
                        title: new Text("Title"),
                        children: [new SizedBox(height: 100, width: 100)]))));

            tester.Tap(Find.Text("Title"));
            tester.Pump();

            Assert.NotEmpty(errors);
            bool hasAnnouncementError = errors.Any(
                e => e.Exception.ToString()!.Contains("FormatException")
                    && e.Context!.ToString().Contains("while sending semantics announcement"));
            Assert.True(hasAnnouncementError);
        }
        finally
        {
            PlatformDefaults.DebugTargetPlatformOverride = null;
        }
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/132264.
    [Fact(DisplayName = "ExpansionTile Semantics announcement is delayed on iOS")]
    public void ExpansionTileSemanticsAnnouncementIsDelayedOnIOS()
    {
        using IDisposable variant = TargetPlatformVariant.Override(TargetPlatform.IOS);
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        var localizations = new DefaultMaterialLocalizations();
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ExpansionTile(
                    title: new Text("Title"),
                    children: [new SizedBox(height: 100, width: 100)]))));

        // There is no semantics announcement without tap action.
        Assert.Empty(tester.TakeAnnouncements());

        // Tap the title to expand ExpansionTile.
        tester.Tap(Find.Text("Title"));
        tester.Pump(TimeSpan.FromSeconds(1)); // Wait for the announcement to be made.

        Assert.Equal(localizations.CollapsedHint, tester.TakeAnnouncements().First().Message);

        // Tap the title to collapse ExpansionTile.
        tester.Tap(Find.Text("Title"));
        tester.Pump(TimeSpan.FromSeconds(1)); // Wait for the announcement to be made.

        Assert.Equal(localizations.ExpandedHint, tester.TakeAnnouncements().First().Message);
        handle.Dispose();
    }

    [Fact(DisplayName = "Semantics with the onTapHint is an ancestor of ListTile")]
    public void SemanticsWithTheOnTapHintIsAnAncestorOfListTile()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/pull/121624
        SemanticsHandle handle = tester.EnsureSemantics();
        var localizations = new DefaultMaterialLocalizations();

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Column(
                    children: [
                        new ExpansionTile(title: new Text("First Expansion Tile")),
                        new ExpansionTile(initiallyExpanded: true, title: new Text("Second Expansion Tile")),
                    ]))));

        SemanticsNode semantics = tester.GetSemantics(
            Find.Ancestor(of: Find.ByType<ListTile>().First, matching: Find.ByType<Semantics>()).First);
        Assert.NotNull(semantics);
        // The onTapHint is passed to semantics properties's hintOverrides.
        Assert.NotNull(semantics.HintOverrides);
        // The hint should be the opposite of the current state.
        // The first ExpansionTile is collapsed, so the hint should be
        // "double tap to expand".
        Assert.Equal(localizations.ExpansionTileCollapsedTapHint, semantics.HintOverrides!.OnTapHint);

        semantics = tester.GetSemantics(
            Find.Ancestor(of: Find.ByType<ListTile>().Last, matching: Find.ByType<Semantics>()).First);

        Assert.NotNull(semantics);
        // The onTapHint is passed to semantics properties's hintOverrides.
        Assert.NotNull(semantics.HintOverrides);
        // The hint should be the opposite of the current state.
        // The second ExpansionTile is expanded, so the hint should be
        // "double tap to collapse".
        Assert.Equal(localizations.ExpansionTileExpandedTapHint, semantics.HintOverrides!.OnTapHint);
        handle.Dispose();
    }

    [Theory(DisplayName = "Semantics hint for iOS and macOS")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void SemanticsHintForIOSAndMacOS(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        var localizations = new DefaultMaterialLocalizations();

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Column(
                    children: [
                        new ExpansionTile(title: new Text("First Expansion Tile")),
                        new ExpansionTile(initiallyExpanded: true, title: new Text("Second Expansion Tile")),
                    ]))));

        SemanticsNode semantics = tester.GetSemantics(
            Find.Ancestor(of: Find.ByType<ListTile>().First, matching: Find.ByType<Semantics>()).First);

        Assert.NotNull(semantics);
        Assert.Equal($"{localizations.ExpandedHint}\n {localizations.ExpansionTileCollapsedHint}", semantics.Hint);

        semantics = tester.GetSemantics(
            Find.Ancestor(of: Find.ByType<ListTile>().Last, matching: Find.ByType<Semantics>()).First);

        Assert.NotNull(semantics);
        Assert.Equal($"{localizations.CollapsedHint}\n {localizations.ExpansionTileExpandedHint}", semantics.Hint);
        handle.Dispose();
    }

    [Fact(DisplayName = "Collapsed ExpansionTile properties can be updated with setState")]
    public void CollapsedExpansionTilePropertiesCanBeUpdatedWithSetState()
    {
        using FrameworkDartTester tester = CreateTester();
        var expansionTileKey = new ValueKey<string>("expansionTileKey");
        ShapeBorder collapsedShape = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(4)));
        var collapsedTextColor = new Color(0xffffffff);
        var collapsedBackgroundColor = new Color(0xffff0000);
        var collapsedIconColor = new Color(0xffffffff);

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new StatefulBuilder(
                    builder: (context, setState) => new Column(
                        children: [
                            new ExpansionTile(
                                key: expansionTileKey,
                                collapsedShape: collapsedShape,
                                collapsedTextColor: collapsedTextColor,
                                collapsedBackgroundColor: collapsedBackgroundColor,
                                collapsedIconColor: collapsedIconColor,
                                title: new TestText("title"),
                                trailing: new TestIcon(),
                                children: [new SizedBox(height: 100, width: 100)]),
                            // This button is used to update the ExpansionTile properties.
                            new FilledButton(
                                onPressed: () => setState(() =>
                                {
                                    collapsedShape = new RoundedRectangleBorder(
                                        borderRadius: BorderRadius.All(Radius.Circular(16)));
                                    collapsedTextColor = new Color(0xff000000);
                                    collapsedBackgroundColor = new Color(0xffffff00);
                                    collapsedIconColor = new Color(0xff000000);
                                }),
                                child: new Text("Update collapsed properties")),
                        ])))));

        // When a custom shape is provided, ExpansionTile will use the
        // Material widget to draw the shape and background color
        // instead of a Container.
        Material.Material material = GetMaterial(tester);

        // Test initial ExpansionTile properties.
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(4))),
            material.Shape);
        Assert.Equal(new Color(0xffff0000), material.Color);
        Assert.Equal(Clip.AntiAlias, material.ClipBehavior);
        Assert.Equal(new Color(0xffffffff), tester.State<TestIconState>(Find.ByType<TestIcon>()).IconTheme.Color);
        Assert.Equal(new Color(0xffffffff), tester.State<TestTextState>(Find.ByType<TestText>()).TextStyle.Color);

        // Tap the button to update the ExpansionTile properties.
        tester.Tap(Find.Text("Update collapsed properties"));
        tester.PumpAndSettle();

        material = GetMaterial(tester);

        // Test updated ExpansionTile properties.
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(16))),
            material.Shape);
        Assert.Equal(new Color(0xffffff00), material.Color);
        Assert.Equal(Clip.AntiAlias, material.ClipBehavior);
        Assert.Equal(new Color(0xff000000), tester.State<TestIconState>(Find.ByType<TestIcon>()).IconTheme.Color);
        Assert.Equal(new Color(0xff000000), tester.State<TestTextState>(Find.ByType<TestText>()).TextStyle.Color);
    }

    [Fact(DisplayName = "Expanded ExpansionTile properties can be updated with setState")]
    public void ExpandedExpansionTilePropertiesCanBeUpdatedWithSetState()
    {
        using FrameworkDartTester tester = CreateTester();
        var expansionTileKey = new ValueKey<string>("expansionTileKey");
        ShapeBorder shape = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(12)));
        var textColor = new Color(0xff00ffff);
        var backgroundColor = new Color(0xff0000ff);
        var iconColor = new Color(0xff00ffff);

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new StatefulBuilder(
                    builder: (context, setState) => new Column(
                        children: [
                            new ExpansionTile(
                                key: expansionTileKey,
                                shape: shape,
                                textColor: textColor,
                                backgroundColor: backgroundColor,
                                iconColor: iconColor,
                                title: new TestText("title"),
                                trailing: new TestIcon(),
                                children: [new SizedBox(height: 100, width: 100)]),
                            // This button is used to update the ExpansionTile properties.
                            new FilledButton(
                                onPressed: () => setState(() =>
                                {
                                    shape = new RoundedRectangleBorder(
                                        borderRadius: BorderRadius.All(Radius.Circular(6)));
                                    textColor = new Color(0xffffffff);
                                    backgroundColor = new Color(0xff123456);
                                    iconColor = new Color(0xffffffff);
                                }),
                                child: new Text("Update collapsed properties")),
                        ])))));

        // Tap to expand the ExpansionTile.
        tester.Tap(Find.Text("title"));
        tester.PumpAndSettle();

        // When a custom shape is provided, ExpansionTile will use the
        // Material widget to draw the shape and background color
        // instead of a Container.
        Material.Material material = GetMaterial(tester);

        // Test initial ExpansionTile properties.
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(12))),
            material.Shape);
        Assert.Equal(new Color(0xff0000ff), material.Color);
        Assert.Equal(Clip.AntiAlias, material.ClipBehavior);
        Assert.Equal(new Color(0xff00ffff), tester.State<TestIconState>(Find.ByType<TestIcon>()).IconTheme.Color);
        Assert.Equal(new Color(0xff00ffff), tester.State<TestTextState>(Find.ByType<TestText>()).TextStyle.Color);

        // Tap the button to update the ExpansionTile properties.
        tester.Tap(Find.Text("Update collapsed properties"));
        tester.PumpAndSettle();

        material = GetMaterial(tester);
        iconColor = tester.State<TestIconState>(Find.ByType<TestIcon>()).IconTheme.Color!;
        textColor = tester.State<TestTextState>(Find.ByType<TestText>()).TextStyle.Color!;

        // Test updated ExpansionTile properties.
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(6))),
            material.Shape);
        Assert.Equal(new Color(0xff123456), material.Color);
        Assert.Equal(Clip.AntiAlias, material.ClipBehavior);
        Assert.Equal(new Color(0xffffffff), tester.State<TestIconState>(Find.ByType<TestIcon>()).IconTheme.Color);
        Assert.Equal(new Color(0xffffffff), tester.State<TestTextState>(Find.ByType<TestText>()).TextStyle.Color);
    }

    [Fact(DisplayName = "Override ExpansionTile animation using AnimationStyle")]
    public void OverrideExpansionTileAnimationUsingAnimationStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        var expansionTileKey = new ValueKey<string>("expansionTileKey");

        Widget BuildExpansionTile(AnimationStyle? animationStyle = null) => new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new ExpansionTile(
                        key: expansionTileKey,
                        expansionAnimationStyle: animationStyle,
                        title: new TestText("title"),
                        children: [new SizedBox(height: 100, width: 100)]))));

        tester.PumpWidget(BuildExpansionTile());

        double GetHeight(Key key) => tester.GetSize(Find.ByKey(key)).Height;

        // Test initial ExpansionTile height.
        Assert.Equal(58.0, GetHeight(expansionTileKey));

        // Test the default expansion animation.
        tester.Tap(Find.Text("title"));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(50)); // Advance the animation by 1/4 of its duration.

        Assert.Equal(67.4, GetHeight(expansionTileKey), 0.1);

        tester.Pump(TimeSpan.FromMilliseconds(50)); // Advance the animation by 2/4 of its duration.

        Assert.Equal(89.6, GetHeight(expansionTileKey), 0.1);

        tester.PumpAndSettle(); // Advance the animation to the end.

        Assert.Equal(158.0, GetHeight(expansionTileKey));

        // Tap to collapse the ExpansionTile.
        tester.Tap(Find.Text("title"));
        tester.PumpAndSettle();

        // Override the animation duration.
        tester.PumpWidget(BuildExpansionTile(
            animationStyle: new AnimationStyle(Duration: TimeSpan.FromMilliseconds(800))));
        tester.PumpAndSettle();

        // Test the overridden animation duration.
        tester.Tap(Find.Text("title"));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200)); // Advance the animation by 1/4 of its duration.

        Assert.Equal(67.4, GetHeight(expansionTileKey), 0.1);

        tester.Pump(TimeSpan.FromMilliseconds(200)); // Advance the animation by 2/4 of its duration.

        Assert.Equal(89.6, GetHeight(expansionTileKey), 0.1);

        tester.PumpAndSettle(); // Advance the animation to the end.

        Assert.Equal(158.0, GetHeight(expansionTileKey));

        // Tap to collapse the ExpansionTile.
        tester.Tap(Find.Text("title"));
        tester.PumpAndSettle();

        // Override the animation curve.
        tester.PumpWidget(BuildExpansionTile(
            animationStyle: new AnimationStyle(
                Curve: Easing.EmphasizedDecelerate,
                ReverseCurve: Easing.EmphasizedAccelerate)));
        tester.PumpAndSettle();

        // Test the overridden animation curve.
        tester.Tap(Find.Text("title"));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(50)); // Advance the animation by 1/4 of its duration.

        Assert.Equal(141.2, GetHeight(expansionTileKey), 0.1);

        tester.Pump(TimeSpan.FromMilliseconds(50)); // Advance the animation by 2/4 of its duration.

        Assert.Equal(153, GetHeight(expansionTileKey), 0.1);

        tester.PumpAndSettle(); // Advance the animation to the end.

        Assert.Equal(158.0, GetHeight(expansionTileKey));

        // Test the overridden reverse (collapse) animation curve.
        tester.Tap(Find.Text("title"));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(50)); // Advance the animation by 1/4 of its duration.

        Assert.Equal(98.6, GetHeight(expansionTileKey), 0.1);

        tester.Pump(TimeSpan.FromMilliseconds(50)); // Advance the animation by 2/4 of its duration.

        Assert.Equal(73.4, GetHeight(expansionTileKey), 0.1);

        tester.PumpAndSettle(); // Advance the animation to the end.

        Assert.Equal(58.0, GetHeight(expansionTileKey));

        // Test no animation.
        tester.PumpWidget(BuildExpansionTile(animationStyle: AnimationStyle.NoAnimation));

        // Tap to expand the ExpansionTile.
        tester.Tap(Find.Text("title"));
        tester.Pump();

        Assert.Equal(158.0, GetHeight(expansionTileKey));
    }

    [Fact(DisplayName = "Default clipBehavior when a shape is provided")]
    public void DefaultClipBehaviorWhenAShapeIsProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new ExpansionTile(
                    title: new Text("Title"),
                    subtitle: new Text("Subtitle"),
                    shape: new StadiumBorder(),
                    children: [new ListTile(title: new Text("0"))]))));

        Assert.Equal(Clip.AntiAlias, GetMaterial(tester).ClipBehavior);
    }

    [Fact(DisplayName = "Can override clipBehavior when a shape is provided")]
    public void CanOverrideClipBehaviorWhenAShapeIsProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new ExpansionTile(
                    title: new Text("Title"),
                    subtitle: new Text("Subtitle"),
                    shape: new StadiumBorder(),
                    clipBehavior: Clip.None,
                    children: [new ListTile(title: new Text("0"))]))));

        Assert.Equal(Clip.None, GetMaterial(tester).ClipBehavior);
    }

    // These tests are only relevant for Material 2. Once Material 2
    // support is deprecated and the APIs are removed, these tests
    // can be deleted.
    [Fact(DisplayName = "Material 2 ExpansionTile default iconColor, textColor")]
    public void Material2ExpansionTileDefaultIconColorTextColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(useMaterial3: false);

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(
                child: new ExpansionTile(
                    title: new TestText("title"),
                    trailing: new TestIcon(),
                    children: [new SizedBox(height: 100, width: 100)]))));

        Color GetIconColor() => tester.State<TestIconState>(Find.ByType<TestIcon>()).IconTheme.Color!;
        Color GetTextColor() => tester.State<TestTextState>(Find.ByType<TestText>()).TextStyle.Color!;

        Assert.Equal(theme.UnselectedWidgetColor, GetIconColor());
        Assert.Equal(theme.TextTheme.TitleMedium!.Color, GetTextColor());

        tester.Tap(Find.Text("title"));
        tester.PumpAndSettle();

        Assert.Equal(theme.ColorScheme.Primary, GetIconColor());
        Assert.Equal(theme.ColorScheme.Primary, GetTextColor());
    }

    [Fact(DisplayName = "Material 2 Material2 - ExpansionTile draws inkwell splash on top of background color")]
    public void Material2Material2ExpansionTileDrawsInkwellSplashOnTopOfBackgroundColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var expansionTileKey = new ValueKey<string>("expansionTileKey");
        var theme = new ThemeData(useMaterial3: false);
        ShapeBorder shape = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(16)));
        ShapeBorder collapsedShape = new RoundedRectangleBorder(
            borderRadius: BorderRadius.All(Radius.Circular(16)));
        var collapsedBackgroundColor = new Color(0xff00ff00);
        var backgroundColor = new Color(0xffff0000);

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(
                child: new Center(
                    child: new Padding(
                        insets: EdgeInsets.Symmetric(horizontal: 24.0),
                        child: new ExpansionTile(
                            key: expansionTileKey,
                            shape: shape,
                            collapsedBackgroundColor: collapsedBackgroundColor,
                            backgroundColor: backgroundColor,
                            collapsedShape: collapsedShape,
                            title: new TestText("title"),
                            trailing: new TestIcon(),
                            children: [new SizedBox(height: 100, width: 100)]))))));

        // Tap and hold the ExpansionTile to trigger ink splash.
        Offset center = tester.GetCenter(Find.ByKey(expansionTileKey));
        TestGesture gesture = tester.StartGesture(center, PointerDeviceKind.Touch);
        tester.Pump(); // Start the splash animation.
        tester.Pump(TimeSpan.FromMilliseconds(100)); // Splash is underway.

        RenderObject inkFeatures = tester.AllRenderObjects.First(
            @object => @object is RenderInkFeatures);
        // Check if the ink splash is drawn on top of the background color.
        PaintAssert.Paints(
            inkFeatures,
            PaintPattern.Paints.Path(color: collapsedBackgroundColor).Circle(color: theme.SplashColor));

        // Finish gesture to release resources.
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "ExpansionTileController isExpanded, expand() and collapse()")]
    public void ExpansionTileControllerIsExpandedExpandAndCollapse()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ExpansionTileController();

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ExpansionTile(
                    controller: controller,
                    title: new Text("Title"),
                    children: [new Text("Child 0")]))));

        Finds.Nothing(Find.Text("Child 0"));
        Assert.False(controller.IsExpanded);
        controller.Expand();
        Assert.True(controller.IsExpanded);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Child 0"));
        Assert.True(controller.IsExpanded);
        controller.Collapse();
        Assert.False(controller.IsExpanded);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Child 0"));

        controller.Dispose();
    }

    [Fact(
        DisplayName = "Calling ExpansionTileController.expand/collapsed has no effect if it is already "
            + "expanded/collapsed")]
    public void CallingExpansionTileControllerExpandCollapsedHasNoEffectIfItIsAlreadyExpandedCollapsed()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ExpansionTileController();

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ExpansionTile(
                    controller: controller,
                    title: new Text("Title"),
                    initiallyExpanded: true,
                    children: [new Text("Child 0")]))));

        Finds.OneWidget(Find.Text("Child 0"));
        Assert.True(controller.IsExpanded);
        controller.Expand();
        Assert.True(controller.IsExpanded);
        tester.Pump();
        Assert.False(tester.HasRunningAnimations);
        Finds.OneWidget(Find.Text("Child 0"));
        controller.Collapse();
        Assert.False(controller.IsExpanded);
        tester.Pump();
        Assert.True(tester.HasRunningAnimations);
        tester.PumpAndSettle();
        Assert.False(controller.IsExpanded);
        Finds.Nothing(Find.Text("Child 0"));
        controller.Collapse();
        Assert.False(controller.IsExpanded);
        tester.Pump();
        Assert.False(tester.HasRunningAnimations);

        controller.Dispose();
    }

    [Fact(DisplayName = "Call to ExpansionTileController.of()")]
    public void CallToExpansionTileControllerOf()
    {
        using FrameworkDartTester tester = CreateTester();
        GlobalKey titleKey = new LabeledGlobalKey<State>(null);
        GlobalKey childKey = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ExpansionTile(
                    initiallyExpanded: true,
                    title: new Text("Title", key: titleKey),
                    children: [new Text("Child 0", key: childKey)]))));

        ExpansibleController controller1 = ExpansibleController.Of(childKey.CurrentContext!);
        Assert.True(controller1.IsExpanded);

        ExpansibleController controller2 = ExpansibleController.Of(titleKey.CurrentContext!);
        Assert.True(controller2.IsExpanded);

        Assert.Equal(controller2, controller1);
    }

    [Fact(DisplayName = "Call to ExpansionTile.maybeOf()")]
    public void CallToExpansionTileMaybeOf()
    {
        using FrameworkDartTester tester = CreateTester();
        GlobalKey titleKey = new LabeledGlobalKey<State>(null);
        GlobalKey nonDescendantKey = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Column(
                    children: [
                        new ExpansionTile(title: new Text("Title", key: titleKey), children: [new Text("Child 0")]),
                        new Text("Non descendant", key: nonDescendantKey),
                    ]))));

        ExpansibleController? controller1 = ExpansibleController.MaybeOf(titleKey.CurrentContext!);
        Assert.NotNull(controller1);
        Assert.False(controller1?.IsExpanded);

        ExpansibleController? controller2 = ExpansibleController.MaybeOf(nonDescendantKey.CurrentContext!);
        Assert.Null(controller2);
    }

    [Fact(DisplayName = "Check if dense, splashColor, enableFeedback, visualDensity parameter is working")]
    public void CheckIfDenseSplashColorEnableFeedbackVisualDensityParameterIsWorking()
    {
        using FrameworkDartTester tester = CreateTester();
        GlobalKey titleKey = new LabeledGlobalKey<State>(null);
        GlobalKey nonDescendantKey = new LabeledGlobalKey<State>(null);

        const bool dense = true;
        Color splashColor = MaterialColors.Blue;
        const bool enableFeedback = false;
        VisualDensity visualDensity = VisualDensity.Compact;

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Column(
                    children: [
                        new ExpansionTile(
                            dense: dense,
                            splashColor: splashColor,
                            enableFeedback: enableFeedback,
                            visualDensity: visualDensity,
                            title: new Text("Title", key: titleKey),
                            children: [new Text("Child 0")]),
                        new Text("Non descendant", key: nonDescendantKey),
                    ]))));

        Finder tileFinder = Find.ByType<ListTile>();
        ListTile tileWidget = tester.Widget<ListTile>(tileFinder);
        Assert.Equal(dense, tileWidget.Dense);
        Assert.Equal(splashColor, tileWidget.SplashColor);
        Assert.Equal(enableFeedback, tileWidget.EnableFeedback);
        Assert.Equal(visualDensity, tileWidget.VisualDensity);
    }

    [Fact(DisplayName = "ExpansionTileController should not toggle if disabled")]
    public void ExpansionTileControllerShouldNotToggleIfDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ExpansionTileController();

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ExpansionTile(
                    enabled: false,
                    controller: controller,
                    title: new Text("Title"),
                    children: [new Text("Child 0")]))));

        Finds.Nothing(Find.Text("Child 0"));
        Assert.False(controller.IsExpanded);
        tester.Tap(Find.WidgetWithText<ExpansionTile>("Title"));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Child 0"));
        Assert.False(controller.IsExpanded);
        controller.Expand();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Child 0"));
        Assert.True(controller.IsExpanded);
        tester.Tap(Find.WidgetWithText<ExpansionTile>("Title"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Child 0"));
        Assert.True(controller.IsExpanded);

        controller.Dispose();
    }

    [Fact(
        DisplayName = "ExpansionTile does not include the default trailing icon when showTrailingIcon: false "
            + "(#145268)")]
    public void ExpansionTileDoesNotIncludeTheDefaultTrailingIconWhenShowTrailingIconFalse145268()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ExpansionTile(
                    enabled: false,
                    tilePadding: EdgeInsets.Zero,
                    title: new ColoredBox(color: MaterialColors.Red, child: new Text("Title")),
                    showTrailingIcon: false))));

        Size materialAppSize = tester.GetSize(Find.ByType<MaterialApp>());
        Size titleSize = tester.GetSize(Find.Descendant(
            of: Find.ByType<ExpansionTile>(),
            matching: Find.ByType<ColoredBox>()));

        Assert.Equal(materialAppSize.Width, titleSize.Width);
    }

    [Fact(
        DisplayName = "ExpansionTile with smaller trailing widget allocates at least 32.0 units of space "
            + "(preserves original behavior) (#145268)")]
    public void ExpansionTileWithSmallerTrailingWidgetAllocatesAtLeast320UnitsSpacePreservesOriginalBehavior145()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ExpansionTile(
                    enabled: false,
                    tilePadding: EdgeInsets.Zero,
                    title: new ColoredBox(color: MaterialColors.Red, child: new Text("Title")),
                    trailing: SizedBox.Shrink()))));

        Size materialAppSize = tester.GetSize(Find.ByType<MaterialApp>());
        Size titleSize = tester.GetSize(Find.Descendant(
            of: Find.ByType<ExpansionTile>(),
            matching: Find.ByType<ColoredBox>()));

        Assert.Equal(materialAppSize.Width - 32.0, titleSize.Width);
    }

    [Fact(DisplayName = "ExpansionTile uses ListTileTheme controlAffinity")]
    public void ExpansionTileUsesListTileThemeControlAffinity()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildView(ListTileControlAffinity controlAffinity) => new MaterialApp(
            home: new ListTileTheme(
                data: new ListTileThemeData(ControlAffinity: controlAffinity),
                child: new Material.Material(child: new ExpansionTile(title: new Text("ExpansionTile")))));

        tester.PumpWidget(BuildView(ListTileControlAffinity.Leading));
        Finder leading = Find.Text("ExpansionTile");
        Offset offsetLeading = tester.GetTopLeft(leading);
        Assert.Equal(new Offset(56.0, 17.0), offsetLeading);

        tester.PumpWidget(BuildView(ListTileControlAffinity.Trailing));
        Finder trailing = Find.Text("ExpansionTile");
        Offset offsetTrailing = tester.GetTopLeft(trailing);
        Assert.Equal(new Offset(16.0, 17.0), offsetTrailing);

        tester.PumpWidget(BuildView(ListTileControlAffinity.Platform));
        Finder platform = Find.Text("ExpansionTile");
        Offset offsetPlatform = tester.GetTopLeft(platform);
        Assert.Equal(new Offset(16.0, 17.0), offsetPlatform);
    }

    [Fact(DisplayName = "ExpansionTile can accept a new controller")]
    public void ExpansionTileCanAcceptANewController()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller1 = new ExpansibleController();
        var controller2 = new ExpansibleController();
        AddTearDown(() =>
        {
            controller1.Dispose();
            controller2.Dispose();
        });

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ExpansionTile(
                    controller: controller1,
                    title: new Text("Title"),
                    initiallyExpanded: true,
                    children: [new Text("Child 0")]))));

        Finds.OneWidget(Find.Text("Child 0"));
        Assert.True(controller1.IsExpanded);
        controller1.Collapse();
        Assert.False(controller1.IsExpanded);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Child 0"));

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ExpansionTile(
                    controller: controller2,
                    title: new Text("Title"),
                    initiallyExpanded: true,
                    children: [new Text("Child 0")]))));

        Finds.Nothing(Find.Text("Child 0"));
        controller2.Expand();
        Assert.True(controller2.IsExpanded);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Child 0"));
    }

    [Fact(DisplayName = "ExpansionTile can accept a new controller with a different state")]
    public void ExpansionTileCanAcceptANewControllerWithADifferentState()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller1 = new ExpansibleController();
        var controller2 = new ExpansibleController();
        AddTearDown(() =>
        {
            controller1.Dispose();
            controller2.Dispose();
        });

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ExpansionTile(
                    controller: controller1,
                    title: new Text("Title"),
                    children: [new Text("Child 0")]))));

        Finds.Nothing(Find.Text("Child 0"));
        Assert.False(controller1.IsExpanded);
        controller1.Expand();
        Assert.True(controller1.IsExpanded);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Child 0"));

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ExpansionTile(
                    controller: controller2,
                    title: new Text("Title"),
                    children: [new Text("Child 0")]))));

        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("Child 0"));
        controller2.Expand();
        Assert.True(controller2.IsExpanded);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Child 0"));
    }

    // Regression test for https://github.com/flutter/flutter/issues/176566
    [Theory(
        DisplayName = "ExpansionTile semantics hint uses defaultTargetPlatform for VoiceOver regardless of "
            + "theme platform")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void ExpansionTileSemanticsHintUsesDefaultTargetPlatformForVoiceOverRegardlessOfThem(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        // Regression test for VoiceOver accessibility when theme platform differs from device platform.
        // When someone sets theme.platform to TargetPlatform.android on an iOS device,
        // VoiceOver should still work correctly by using the actual device platform for semantics hints.
        SemanticsHandle handle = tester.EnsureSemantics();
        var localizations = new DefaultMaterialLocalizations();

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: TargetPlatform.Android),
            home: new Material.Material(
                child: new Column(
                    children: [
                        new ExpansionTile(title: new Text("First Expansion Tile")),
                        new ExpansionTile(initiallyExpanded: true, title: new Text("Second Expansion Tile")),
                    ]))));

        SemanticsNode semantics = tester.GetSemantics(
            Find.Ancestor(of: Find.ByType<ListTile>().First, matching: Find.ByType<Semantics>()).First);

        Assert.NotNull(semantics);
        // On iOS/macOS platform, the semantics hint should include expanded/collapsed state guidance
        // even theme platform is set to Android.
        Assert.Equal($"{localizations.ExpandedHint}\n {localizations.ExpansionTileCollapsedHint}", semantics.Hint);

        semantics = tester.GetSemantics(
            Find.Ancestor(of: Find.ByType<ListTile>().Last, matching: Find.ByType<Semantics>()).First);

        Assert.NotNull(semantics);
        Assert.Equal($"{localizations.CollapsedHint}\n {localizations.ExpansionTileExpandedHint}", semantics.Hint);
        handle.Dispose();
    }

    [Theory(
        DisplayName = "Semantics tests for non-iOS/macOS/android platforms Semantics hint should show current "
            + "state")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    public void SemanticsTestsForNonIOSMacOSAndroidPlatformsSemanticsHintShouldShowCurrentState(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        var localizations = new DefaultMaterialLocalizations();
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Column(
                    children: [
                        new ExpansionTile(title: new Text("First Expansion Tile")),
                        new ExpansionTile(initiallyExpanded: true, title: new Text("Second Expansion Tile")),
                    ]))));

        // Test collapsed tile - should show "Collapsed" hint.
        SemanticsNode semantics = tester.GetSemantics(
            Find.Ancestor(of: Find.ByType<ListTile>().First, matching: Find.ByType<Semantics>()).First);
        Assert.NotNull(semantics);
        Assert.Equal(localizations.ExpandedHint, semantics.Hint);

        // Test expanded tile - should show "Expanded" hint.
        semantics = tester.GetSemantics(
            Find.Ancestor(of: Find.ByType<ListTile>().Last, matching: Find.ByType<Semantics>()).First);
        Assert.NotNull(semantics);
        Assert.Equal(localizations.CollapsedHint, semantics.Hint);

        handle.Dispose();
    }

    [Theory(
        DisplayName = "Semantics tests for non-iOS/macOS/android platforms Semantics hint updates when "
            + "expansion state changes")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    public void SemanticsTestsForNonIOSMacOSAndroidPlatformsSemanticsHintUpdatesWhenExpansionSt(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        var localizations = new DefaultMaterialLocalizations();
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ExpansionTile(title: new Text("Test Tile"), children: [new Text("Child")]))));

        // Initially collapsed - should show "Collapsed".
        SemanticsNode semantics = tester.GetSemantics(
            Find.Ancestor(of: Find.ByType<ListTile>(), matching: Find.ByType<Semantics>()).First);
        Assert.Equal(localizations.ExpandedHint, semantics.Hint);

        // Tap to expand.
        tester.Tap(Find.Text("Test Tile"));
        tester.PumpAndSettle();

        // Now expanded - should show "Expanded".
        semantics = tester.GetSemantics(
            Find.Ancestor(of: Find.ByType<ListTile>(), matching: Find.ByType<Semantics>()).First);
        Assert.Equal(localizations.CollapsedHint, semantics.Hint);

        // Tap to collapse.
        tester.Tap(Find.Text("Test Tile"));
        tester.PumpAndSettle();

        // Back to collapsed - should show "Collapsed" again.
        semantics = tester.GetSemantics(
            Find.Ancestor(of: Find.ByType<ListTile>(), matching: Find.ByType<Semantics>()).First);
        Assert.Equal(localizations.ExpandedHint, semantics.Hint);

        handle.Dispose();
    }

    // Regression test for https://github.com/flutter/flutter/issues/188298.
    [Fact(DisplayName = "Semantics tests for android platform ExpansionTile supports being embedded in a WidgetSpan")]
    public void SemanticsTestsForAndroidPlatformExpansionTileSupportsBeingEmbeddedInAWidgetSpan()
    {
        // material_ui's tests run without debugCheckIntrinsicSizes; with it Flutter asserts here as well, because
        // the dry layout of the tile is infinitely wide.
        RenderingDebug.CheckIntrinsicSizes = false;
        using IDisposable variant = TargetPlatformVariant.Override(TargetPlatform.Android);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: Text.Rich(new TextSpan(
                    children: [
                        new WidgetSpan(
                            child: new ExpansionTile(title: new Text("Header"), children: [new Text("Details")])),
                    ])))));
        Finds.OneWidget(Find.Text("Header"));
    }

    [Fact(
        DisplayName = "Semantics tests for android platform Semantics liveregion updates when expansion state "
            + "changes")]
    public void SemanticsTestsForAndroidPlatformSemanticsLiveregionUpdatesWhenExpansionStateChanges()
    {
        using IDisposable variant = TargetPlatformVariant.Override(TargetPlatform.Android);
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        var localizations = new DefaultMaterialLocalizations();
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ExpansionTile(title: new Text("Test Tile"), children: [new Text("Child")]))));

        // Initially collapsed - live region label is "Collapsed".
        SemanticsNode liveRegionSemantics = tester.GetSemantics(Find.Ancestor(
            of: Find.ByType<ListTile>(),
            matching: Find.ByWidgetPredicate(
                widget => widget is Semantics semantics && (semantics.Properties.LiveRegion ?? false))));
        Assert.Equal(localizations.ExpandedHint, liveRegionSemantics.Label);

        // Tap to expand.
        tester.Tap(Find.Text("Test Tile"));
        tester.PumpAndSettle();

        // Now expanded - should show "Expanded".
        liveRegionSemantics = tester.GetSemantics(Find.Ancestor(
            of: Find.ByType<ListTile>(),
            matching: Find.ByWidgetPredicate(
                widget => widget is Semantics semantics && (semantics.Properties.LiveRegion ?? false))));
        Assert.Equal(localizations.CollapsedHint, liveRegionSemantics.Label);

        // Tap to collapse.
        tester.Tap(Find.Text("Test Tile"));
        tester.PumpAndSettle();

        // Back to collapsed - should show "Collapsed" again.
        liveRegionSemantics = tester.GetSemantics(Find.Ancestor(
            of: Find.ByType<ListTile>(),
            matching: Find.ByWidgetPredicate(
                widget => widget is Semantics semantics && (semantics.Properties.LiveRegion ?? false))));
        Assert.Equal(localizations.ExpandedHint, liveRegionSemantics.Label);

        handle.Dispose();
    }

    [Fact(DisplayName = "ExpansionTile forwards statesController to ListTile")]
    public void ExpansionTileForwardsStatesControllerToListTile()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new WidgetStatesController();
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ExpansionTile(title: new Text("Tile"), statesController: controller))));

        ListTile listTile = tester.Widget<ListTile>(Find.ByType<ListTile>());
        Assert.Equal(controller, listTile.StatesController);
    }

    [Fact(DisplayName = "ExpansionTile forwards null statesController to ListTile")]
    public void ExpansionTileForwardsNullStatesControllerToListTile()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(child: new ExpansionTile(title: new Text("Tile")))));

        ListTile listTile = tester.Widget<ListTile>(Find.ByType<ListTile>());
        Assert.Null(listTile.StatesController);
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
            return new Icon(Icons.ExpandMore);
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
