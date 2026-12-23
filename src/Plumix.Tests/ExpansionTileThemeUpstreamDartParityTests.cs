using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/expansion_tile_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ExpansionTileThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    private Material.Material GetMaterial(FrameworkDartTester tester) =>
        tester.Widget<Material.Material>(Find.Descendant(
        of: Find.ByType<ExpansionTile>(),
        matching: Find.ByType<Material.Material>()));

    [Fact(DisplayName = "ExpansionTileThemeData copyWith, ==, hashCode basics")]
    public void ExpansionTileThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new ExpansionTileThemeData().CopyWith(), new ExpansionTileThemeData());
        Assert.Equal(
            new ExpansionTileThemeData().CopyWith().GetHashCode(),
            new ExpansionTileThemeData().GetHashCode());
    }

    [Fact(DisplayName = "ExpansionTileThemeData lerp special cases")]
    public void ExpansionTileThemeDataLerpSpecialCases()
    {
        Assert.Null(ExpansionTileThemeData.Lerp(null, null, 0));
        var data = new ExpansionTileThemeData();
        Assert.Same(data, ExpansionTileThemeData.Lerp(data, data, 0.5));
    }

    [Fact(DisplayName = "ExpansionTileThemeData defaults")]
    public void ExpansionTileThemeDataDefaults()
    {
        var theme = new ExpansionTileThemeData();
        Assert.Null(theme.BackgroundColor);
        Assert.Null(theme.CollapsedBackgroundColor);
        Assert.Null(theme.TilePadding);
        Assert.Null(theme.ExpandedAlignment);
        Assert.Null(theme.ChildrenPadding);
        Assert.Null(theme.IconColor);
        Assert.Null(theme.CollapsedIconColor);
        Assert.Null(theme.TextColor);
        Assert.Null(theme.CollapsedTextColor);
        Assert.Null(theme.Shape);
        Assert.Null(theme.CollapsedShape);
        Assert.Null(theme.ClipBehavior);
        Assert.Null(theme.ExpansionAnimationStyle);
    }

    [DebugOnlyFact(DisplayName = "Default ExpansionTileThemeData debugFillProperties")]
    public void DefaultExpansionTileThemeDataDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new TooltipThemeData().DebugFillProperties(builder);

        List<string> description = DescriptionOf(builder);

        Assert.Empty(description);
    }

    [DebugOnlyFact(DisplayName = "ExpansionTileThemeData implements debugFillProperties")]
    public void ExpansionTileThemeDataImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new ExpansionTileThemeData(
            BackgroundColor: new Color(0xff000000),
            CollapsedBackgroundColor: new Color(0xff6f83fc),
            TilePadding: EdgeInsets.All(20.0),
            ExpandedAlignment: Alignment.BottomCenter,
            ChildrenPadding: EdgeInsets.All(10.0),
            IconColor: new Color(0xffa7c61c),
            CollapsedIconColor: new Color(0xffdd0b1f),
            TextColor: new Color(0xffffffff),
            CollapsedTextColor: new Color(0xff522bab),
            Shape: new Border(),
            CollapsedShape: new Border(),
            ClipBehavior: Clip.AntiAlias,
            ExpansionAnimationStyle: new AnimationStyle(Curve: Curves.EaseInOut)).DebugFillProperties(
            builder);

        List<string> description = DescriptionOf(builder);

        Assert.Equal(
            [
                $"backgroundColor: {new Color(0xff000000)}",
                $"collapsedBackgroundColor: {new Color(0xff6f83fc)}",
                "tilePadding: EdgeInsets.all(20.0)",
                "expandedAlignment: Alignment.bottomCenter",
                "childrenPadding: EdgeInsets.all(10.0)",
                $"iconColor: {new Color(0xffa7c61c)}",
                $"collapsedIconColor: {new Color(0xffdd0b1f)}",
                $"textColor: {new Color(0xffffffff)}",
                $"collapsedTextColor: {new Color(0xff522bab)}",
                "shape: Border.all(BorderSide(width: 0.0, style: none))",
                "collapsedShape: Border.all(BorderSide(width: 0.0, style: none))",
                "clipBehavior: Clip.antiAlias",
                "expansionAnimationStyle: AnimationStyle#00000(curve: Cubic(0.42, 0.00, 0.58, 1.00))",
            ],
            description.Select(FrameworkDartTester.IgnoringHashCodes).ToList());
    }

    [Fact(DisplayName = "ExpansionTileTheme - collapsed")]
    public void ExpansionTileThemeCollapsed()
    {
        using FrameworkDartTester tester = CreateTester();
        Key tileKey = new UniqueKey();
        Key titleKey = new UniqueKey();
        Key iconKey = new UniqueKey();
        Color backgroundColor = MaterialColors.Orange;
        Color collapsedBackgroundColor = MaterialColors.Red;
        Color iconColor = MaterialColors.Green;
        Color collapsedIconColor = MaterialColors.Blue;
        Color textColor = MaterialColors.Black;
        Color collapsedTextColor = MaterialColors.White;
        ShapeBorder shape = new Border(
            top: new BorderSide(color: MaterialColors.Red),
            bottom: new BorderSide(color: MaterialColors.Red));
        ShapeBorder collapsedShape = new Border(
            top: new BorderSide(color: MaterialColors.Green),
            bottom: new BorderSide(color: MaterialColors.Green));
        Clip clipBehavior = Clip.AntiAlias;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                expansionTileTheme: new ExpansionTileThemeData(
                    BackgroundColor: backgroundColor,
                    CollapsedBackgroundColor: collapsedBackgroundColor,
                    TilePadding: EdgeInsets.FromLTRB(8, 12, 4, 10),
                    ExpandedAlignment: Alignment.CenterRight,
                    ChildrenPadding: EdgeInsets.All(20.0),
                    IconColor: iconColor,
                    CollapsedIconColor: collapsedIconColor,
                    TextColor: textColor,
                    CollapsedTextColor: collapsedTextColor,
                    Shape: shape,
                    CollapsedShape: collapsedShape,
                    ClipBehavior: clipBehavior)),
            home: new Material.Material(
                child: new Center(
                    child: new ExpansionTile(
                        key: tileKey,
                        title: new TestText("Collapsed Tile", key: titleKey),
                        trailing: new TestIcon(key: iconKey),
                        children: [new Text("Tile 1")])))));

        // When a custom shape is provided, ExpansionTile will use the
        // Material widget to draw the shape and background color
        // instead of a Container.
        Material.Material material = GetMaterial(tester);

        // ExpansionTile should have Clip.antiAlias as clipBehavior.
        Assert.Equal(clipBehavior, material.ClipBehavior);

        // Check the tile's collapsed background color when collapsedBackgroundColor is applied.
        Assert.Equal(collapsedBackgroundColor, material.Color);

        Rect titleRect = tester.GetRect(Find.Text("Collapsed Tile"));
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

        Color GetIconColor() => tester.State<TestIconState>(Find.ByType<TestIcon>()).IconTheme.Color!;
        Color GetTextColor() => tester.State<TestTextState>(Find.ByType<TestText>()).TextStyle.Color!;

        // Check the collapsed icon color when iconColor is applied.
        Assert.Equal(collapsedIconColor, GetIconColor());
        // Check the collapsed text color when textColor is applied.
        Assert.Equal(collapsedTextColor, GetTextColor());
        // Check the collapsed ShapeBorder when shape is applied.
        Assert.Equal(collapsedShape, material.Shape);
    }

    [Fact(DisplayName = "ExpansionTileTheme - expanded")]
    public void ExpansionTileThemeExpanded()
    {
        using FrameworkDartTester tester = CreateTester();
        Key tileKey = new UniqueKey();
        Key titleKey = new UniqueKey();
        Key iconKey = new UniqueKey();
        Color backgroundColor = MaterialColors.Orange;
        Color collapsedBackgroundColor = MaterialColors.Red;
        Color iconColor = MaterialColors.Green;
        Color collapsedIconColor = MaterialColors.Blue;
        Color textColor = MaterialColors.Black;
        Color collapsedTextColor = MaterialColors.White;
        ShapeBorder shape = new Border(
            top: new BorderSide(color: MaterialColors.Red),
            bottom: new BorderSide(color: MaterialColors.Red));
        ShapeBorder collapsedShape = new Border(
            top: new BorderSide(color: MaterialColors.Green),
            bottom: new BorderSide(color: MaterialColors.Green));
        Clip clipBehavior = Clip.None;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                expansionTileTheme: new ExpansionTileThemeData(
                    BackgroundColor: backgroundColor,
                    CollapsedBackgroundColor: collapsedBackgroundColor,
                    TilePadding: EdgeInsets.FromLTRB(8, 12, 4, 10),
                    ExpandedAlignment: Alignment.CenterRight,
                    ChildrenPadding: EdgeInsets.All(20.0),
                    IconColor: iconColor,
                    CollapsedIconColor: collapsedIconColor,
                    TextColor: textColor,
                    CollapsedTextColor: collapsedTextColor,
                    Shape: shape,
                    CollapsedShape: collapsedShape,
                    ClipBehavior: clipBehavior)),
            home: new Material.Material(
                child: new Center(
                    child: new ExpansionTile(
                        key: tileKey,
                        initiallyExpanded: true,
                        title: new TestText("Expanded Tile", key: titleKey),
                        trailing: new TestIcon(key: iconKey),
                        children: [new Text("Tile 1")])))));

        // When a custom shape is provided, ExpansionTile will use the
        // Material widget to draw the shape and background color
        // instead of a Container.
        Material.Material material = GetMaterial(tester);
        // Check the tile's background color when backgroundColor is applied.
        Assert.Equal(backgroundColor, material.Color);

        Rect titleRect = tester.GetRect(Find.Text("Expanded Tile"));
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

        Color GetIconColor() => tester.State<TestIconState>(Find.ByType<TestIcon>()).IconTheme.Color!;
        Color GetTextColor() => tester.State<TestTextState>(Find.ByType<TestText>()).TextStyle.Color!;

        // Check the expanded icon color when iconColor is applied.
        Assert.Equal(iconColor, GetIconColor());
        // Check the expanded text color when textColor is applied.
        Assert.Equal(textColor, GetTextColor());
        // Check the expanded ShapeBorder when shape is applied.
        Assert.Equal(shape, material.Shape);
        // Check the clipBehavior when shape is applied.
        Assert.Equal(clipBehavior, material.ClipBehavior);

        // Check the child position when expandedAlignment is applied.
        Rect childRect = tester.GetRect(Find.Text("Tile 1"));
        Assert.Equal(800 - 20, childRect.Right);
        Assert.Equal(800 - childRect.Width - 20, childRect.Left);

        // Check the child padding when childrenPadding is applied.
        Rect paddingRect = tester.GetRect(Find.ByType<Padding>().Last);
        Assert.Equal(paddingRect.Top + 20, childRect.Top);
        Assert.Equal(paddingRect.Left + 20, childRect.Left);
        Assert.Equal(paddingRect.Right - 20, childRect.Right);
        Assert.Equal(paddingRect.Bottom - 20, childRect.Bottom);
    }

    [Fact(DisplayName = "Override ExpansionTile animation using ExpansionTileThemeData.AnimationStyle")]
    public void OverrideExpansionTileAnimationUsingExpansionTileThemeDataAnimationStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        var expansionTileKey = new ValueKey<string>("expansionTileKey");

        Widget BuildExpansionTile(AnimationStyle? animationStyle = null) => new MaterialApp(
            theme: new ThemeData(
                expansionTileTheme: new ExpansionTileThemeData(ExpansionAnimationStyle: animationStyle)),
            home: new Material.Material(
                child: new Center(
                    child: new ExpansionTile(
                        key: expansionTileKey,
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
            animationStyle: new AnimationStyle(Curve: Easing.EmphasizedDecelerate)));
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

        // Tap to collapse the ExpansionTile.
        tester.Tap(Find.Text("title"));

        // Test no animation.
        tester.PumpWidget(BuildExpansionTile(animationStyle: AnimationStyle.NoAnimation));

        // Tap to expand the ExpansionTile.
        tester.Tap(Find.Text("title"));
        tester.Pump();

        Assert.Equal(158.0, GetHeight(expansionTileKey));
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
