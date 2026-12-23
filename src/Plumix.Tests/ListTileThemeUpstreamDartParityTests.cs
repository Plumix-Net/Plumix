using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/list_tile_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ListTileThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    private static RenderParagraph GetTextRenderObject(FrameworkDartTester tester, string text) => tester
        .RenderObject<RenderParagraph>(Find.Descendant(of: Find.ByType<ListTile>(), matching: Find.Text(text)));

    [Fact(DisplayName = "ListTileThemeData copyWith, ==, hashCode, basics")]
    public void ListTileThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new ListTileThemeData().CopyWith(), new ListTileThemeData());
        Assert.Equal(new ListTileThemeData().CopyWith().GetHashCode(), new ListTileThemeData().GetHashCode());
    }

    [Fact(DisplayName = "ListTileThemeData lerp special cases")]
    public void ListTileThemeDataLerpSpecialCases()
    {
        Assert.Null(ListTileThemeData.Lerp(null, null, 0));
        var data = new ListTileThemeData();
        Assert.Same(data, ListTileThemeData.Lerp(data, data, 0.5));
    }

    [Fact(DisplayName = "ListTileThemeData defaults")]
    public void ListTileThemeDataDefaults()
    {
        var themeData = new ListTileThemeData();
        Assert.Null(themeData.Dense);
        Assert.Null(themeData.Shape);
        Assert.Null(themeData.Style);
        Assert.Null(themeData.SelectedColor);
        Assert.Null(themeData.IconColor);
        Assert.Null(themeData.TextColor);
        Assert.Null(themeData.TitleTextStyle);
        Assert.Null(themeData.SubtitleTextStyle);
        Assert.Null(themeData.LeadingAndTrailingTextStyle);
        Assert.Null(themeData.ContentPadding);
        Assert.Null(themeData.TileColor);
        Assert.Null(themeData.SelectedTileColor);
        Assert.Null(themeData.HorizontalTitleGap);
        Assert.Null(themeData.MinVerticalPadding);
        Assert.Null(themeData.MinLeadingWidth);
        Assert.Null(themeData.MinTileHeight);
        Assert.Null(themeData.EnableFeedback);
        Assert.Null(themeData.MouseCursor);
        Assert.Null(themeData.VisualDensity);
        Assert.Null(themeData.TitleAlignment);
        Assert.Null(themeData.IsThreeLine);
    }

    [DebugOnlyFact(DisplayName = "Default ListTileThemeData debugFillProperties")]
    public void DefaultListTileThemeDataDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new ListTileThemeData().DebugFillProperties(builder);

        List<string> description = DescriptionOf(builder);

        Assert.Empty(description);
    }

    [DebugOnlyFact(DisplayName = "ListTileThemeData implements debugFillProperties")]
    public void ListTileThemeDataImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new ListTileThemeData(
            Dense: true,
            Shape: new StadiumBorder(),
            Style: ListTileStyle.Drawer,
            SelectedColor: new Color(0x00000001),
            IconColor: new Color(0x00000002),
            TextColor: new Color(0x00000003),
            TitleTextStyle: new TextStyle(Color: new Color(0x00000004)),
            SubtitleTextStyle: new TextStyle(Color: new Color(0x00000005)),
            LeadingAndTrailingTextStyle: new TextStyle(Color: new Color(0x00000006)),
            ContentPadding: EdgeInsets.All(100),
            TileColor: new Color(0x00000007),
            SelectedTileColor: new Color(0x00000008),
            HorizontalTitleGap: 200,
            MinVerticalPadding: 300,
            MinLeadingWidth: 400,
            MinTileHeight: 30,
            EnableFeedback: true,
            MouseCursor: WidgetStateMouseCursor.Clickable,
            VisualDensity: VisualDensity.Comfortable,
            TitleAlignment: ListTileTitleAlignment.Top,
            IsThreeLine: true).DebugFillProperties(
            builder);

        List<string> description = DescriptionOf(builder);

        Assert.Equal(
            [
                "dense: true",
                "shape: StadiumBorder(BorderSide(width: 0.0, style: none))",
                "style: drawer",
                $"selectedColor: {new Color(0x00000001)}",
                $"iconColor: {new Color(0x00000002)}",
                $"textColor: {new Color(0x00000003)}",
                $"titleTextStyle: TextStyle(inherit: true, color: {new Color(0x00000004)})",
                $"subtitleTextStyle: TextStyle(inherit: true, color: {new Color(0x00000005)})",
                $"leadingAndTrailingTextStyle: TextStyle(inherit: true, color: {new Color(0x00000006)})",
                "contentPadding: EdgeInsets.all(100.0)",
                $"tileColor: {new Color(0x00000007)}",
                $"selectedTileColor: {new Color(0x00000008)}",
                "horizontalTitleGap: 200.0",
                "minVerticalPadding: 300.0",
                "minLeadingWidth: 400.0",
                "minTileHeight: 30.0",
                "enableFeedback: true",
                "mouseCursor: WidgetStateMouseCursor(clickable)",
                "visualDensity: VisualDensity#00000(h: -1.0, v: -1.0)(horizontal: -1.0, vertical: -1.0)",
                "titleAlignment: ListTileTitleAlignment.top",
                "isThreeLine: true",
            ],
            description.Select(FrameworkDartTester.IgnoringHashCodes).ToList());
    }

    [Fact(DisplayName = "ListTileTheme backwards compatibility constructor")]
    public void ListTileThemeBackwardsCompatibilityConstructor()
    {
        using FrameworkDartTester tester = CreateTester();
        ListTileThemeData theme = null!;

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ListTileTheme(
                    dense: true,
                    shape: new StadiumBorder(),
                    style: ListTileStyle.Drawer,
                    selectedColor: new Color(0x00000001),
                    iconColor: new Color(0x00000002),
                    textColor: new Color(0x00000003),
                    contentPadding: EdgeInsets.All(100),
                    tileColor: new Color(0x00000004),
                    selectedTileColor: new Color(0x00000005),
                    horizontalTitleGap: 200,
                    minVerticalPadding: 300,
                    minLeadingWidth: 400,
                    enableFeedback: true,
                    mouseCursor: WidgetStateMouseCursor.Clickable,
                    child: new Center(
                        child: new Builder(builder: context =>
                        {
                            theme = ListTileTheme.Of(context);
                            return new Placeholder();
                        }))))));

        Assert.True(theme.Dense);
        Assert.Equal(new StadiumBorder(), theme.Shape);
        Assert.Equal(ListTileStyle.Drawer, theme.Style);
        Assert.Equal(new Color(0x00000001), theme.SelectedColor);
        Assert.Equal(new Color(0x00000002), theme.IconColor);
        Assert.Equal(new Color(0x00000003), theme.TextColor);
        Assert.Equal(EdgeInsets.All(100), theme.ContentPadding);
        Assert.Equal(new Color(0x00000004), theme.TileColor);
        Assert.Equal(new Color(0x00000005), theme.SelectedTileColor);
        Assert.Equal(200, theme.HorizontalTitleGap);
        Assert.Equal(300, theme.MinVerticalPadding);
        Assert.Equal(400, theme.MinLeadingWidth);
        Assert.True(theme.EnableFeedback);
        Assert.Equal(WidgetStateMouseCursor.Clickable, theme.MouseCursor);
    }

    [DebugOnlyFact(DisplayName = "ListTileTheme")]
    public void ListTileThemeTest()
    {
        using FrameworkDartTester tester = CreateTester();
        Key listTileKey = new UniqueKey();
        Key titleKey = new UniqueKey();
        Key subtitleKey = new UniqueKey();
        Key leadingKey = new UniqueKey();
        Key trailingKey = new UniqueKey();
        ThemeData theme = null!;

        Widget BuildFrame(
            bool enabled = true,
            bool dense = false,
            bool selected = false,
            ShapeBorder? shape = null,
            Color? selectedColor = null,
            Color? iconColor = null,
            Color? textColor = null) => new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new Center(
                    child: new ListTileTheme(
                        data: new ListTileThemeData(
                            Dense: dense,
                            Shape: shape,
                            SelectedColor: selectedColor,
                            IconColor: iconColor,
                            TextColor: textColor,
                            MinVerticalPadding: 25.0,
                            MouseCursor: WidgetStateProperty<MouseCursor?>.ResolveWith(states =>
                            {
                                if (states.Contains(WidgetState.Disabled))
                                {
                                    return SystemMouseCursors.Forbidden;
                                }

                                return SystemMouseCursors.Click;
                            }),
                            VisualDensity: VisualDensity.Compact,
                            TitleAlignment: ListTileTitleAlignment.Bottom),
                        child: new Builder(builder: context =>
                        {
                            theme = Theme.Of(context);
                            return new ListTile(
                                key: listTileKey,
                                enabled: enabled,
                                selected: selected,
                                leading: new TestIcon(key: leadingKey),
                                trailing: new TestIcon(key: trailingKey),
                                title: new TestText("title", key: titleKey),
                                subtitle: new TestText("subtitle", key: subtitleKey));
                        })))));

        var green = new Color(0xFF00FF00);
        var red = new Color(0xFFFF0000);
        ShapeBorder roundedShape = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(4.0)));

        Color IconColor(Key key) => tester.State<TestIconState>(Find.ByKey(key)).IconTheme.Color!;
        Color TextColor(Key key) => tester.State<TestTextState>(Find.ByKey(key)).TextStyle.Color!;
        ShapeBorder InkWellBorder() => tester.Widget<InkWell>(Find.Descendant(
            of: Find.ByType<ListTile>(),
            matching: Find.ByType<InkWell>())).CustomBorder!;

        // A selected ListTile's leading, trailing, and text get the primary color by default
        tester.PumpWidget(BuildFrame(selected: true));
        tester.Pump(TimeSpan.FromMilliseconds(300)); // DefaultTextStyle changes animate
        Assert.Equal(theme.PrimaryColor, IconColor(leadingKey));
        Assert.Equal(theme.PrimaryColor, IconColor(trailingKey));
        Assert.Equal(theme.PrimaryColor, TextColor(titleKey));
        Assert.Equal(theme.PrimaryColor, TextColor(subtitleKey));

        // A selected ListTile's leading, trailing, and text get the ListTileTheme's selectedColor
        tester.PumpWidget(BuildFrame(selected: true, selectedColor: green));
        tester.Pump(TimeSpan.FromMilliseconds(300)); // DefaultTextStyle changes animate
        Assert.Equal(green, IconColor(leadingKey));
        Assert.Equal(green, IconColor(trailingKey));
        Assert.Equal(green, TextColor(titleKey));
        Assert.Equal(green, TextColor(subtitleKey));

        // An unselected ListTile's leading and trailing get the ListTileTheme's iconColor
        // An unselected ListTile's title texts get the ListTileTheme's textColor
        tester.PumpWidget(BuildFrame(iconColor: red, textColor: green));
        tester.Pump(TimeSpan.FromMilliseconds(300)); // DefaultTextStyle changes animate
        Assert.Equal(red, IconColor(leadingKey));
        Assert.Equal(red, IconColor(trailingKey));
        Assert.Equal(green, TextColor(titleKey));
        Assert.Equal(green, TextColor(subtitleKey));

        // If the item is disabled it's rendered with the theme's disabled color.
        tester.PumpWidget(BuildFrame(enabled: false));
        tester.Pump(TimeSpan.FromMilliseconds(300)); // DefaultTextStyle changes animate
        Assert.Equal(theme.DisabledColor, IconColor(leadingKey));
        Assert.Equal(theme.DisabledColor, IconColor(trailingKey));
        Assert.Equal(theme.DisabledColor, TextColor(titleKey));
        Assert.Equal(theme.DisabledColor, TextColor(subtitleKey));

        // If the item is disabled it's rendered with the theme's disabled color.
        // Even if it's selected.
        tester.PumpWidget(BuildFrame(enabled: false, selected: true));
        tester.Pump(TimeSpan.FromMilliseconds(300)); // DefaultTextStyle changes animate
        Assert.Equal(theme.DisabledColor, IconColor(leadingKey));
        Assert.Equal(theme.DisabledColor, IconColor(trailingKey));
        Assert.Equal(theme.DisabledColor, TextColor(titleKey));
        Assert.Equal(theme.DisabledColor, TextColor(subtitleKey));

        // A selected ListTile's InkWell gets the ListTileTheme's shape
        tester.PumpWidget(BuildFrame(selected: true, shape: roundedShape));
        Assert.Equal(roundedShape, InkWellBorder());

        // Cursor updates when hovering disabled ListTile
        tester.PumpWidget(BuildFrame(enabled: false));
        Offset listTile = tester.GetCenter(Find.ByKey(titleKey));
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(listTile);
        tester.PumpAndSettle();
        Assert.Equal(
            SystemMouseCursors.Forbidden,
            ActiveCursor(gesture));

        // VisualDensity is respected
        RenderBox box = tester.RenderObject<RenderBox>(Find.ByKey(listTileKey));
        Assert.Equal(new Size(800, 80.0), box.Size);

        // titleAlignment is respected.
        Offset titleOffset = tester.GetTopLeft(Find.Text("title"));
        Offset leadingOffset = tester.GetTopLeft(Find.ByKey(leadingKey));
        Offset trailingOffset = tester.GetTopRight(Find.ByKey(trailingKey));
        Assert.Equal(6, leadingOffset.Dy - titleOffset.Dy);
        Assert.Equal(6, trailingOffset.Dy - titleOffset.Dy);
    }

    [Fact(DisplayName = "ListTileTheme colors are applied to leading and trailing text widgets")]
    public void ListTileThemeColorsAreAppliedToLeadingAndTrailingTextWidgets()
    {
        using FrameworkDartTester tester = CreateTester();
        Key leadingKey = new UniqueKey();
        Key trailingKey = new UniqueKey();

        Color selectedColor = MaterialColors.Orange;
        Color defaultColor = MaterialColors.Black;

        ThemeData theme = null!;
        Widget BuildFrame(bool enabled = true, bool selected = false) => new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new ListTileTheme(
                        data: new ListTileThemeData(SelectedColor: selectedColor, TextColor: defaultColor),
                        child: new Builder(builder: context =>
                        {
                            theme = Theme.Of(context);
                            return new ListTile(
                                enabled: enabled,
                                selected: selected,
                                leading: new TestText("leading", key: leadingKey),
                                title: new TestText("title"),
                                trailing: new TestText("trailing", key: trailingKey));
                        })))));

        Color TextColor(Key key) => tester.State<TestTextState>(Find.ByKey(key)).TextStyle.Color!;

        tester.PumpWidget(BuildFrame());
        // Enabled color should use ListTileTheme.textColor.
        Assert.Equal(defaultColor, TextColor(leadingKey));
        Assert.Equal(defaultColor, TextColor(trailingKey));

        tester.PumpWidget(BuildFrame(selected: true));
        // Wait for text color to animate.
        tester.PumpAndSettle();
        // Selected color should use ListTileTheme.selectedColor.
        Assert.Equal(selectedColor, TextColor(leadingKey));
        Assert.Equal(selectedColor, TextColor(trailingKey));

        tester.PumpWidget(BuildFrame(enabled: false));
        // Wait for text color to animate.
        tester.PumpAndSettle();
        // Disabled color should be ThemeData.disabledColor.
        Assert.Equal(theme.DisabledColor, TextColor(leadingKey));
        Assert.Equal(theme.DisabledColor, TextColor(trailingKey));
    }

    [Fact(
        DisplayName = "Material3 - ListTile respects ListTileTheme's titleTextStyle, subtitleTextStyle & "
            + "leadingAndTrailingTextStyle")]
    public void Material3ListTileRespectsListTileThemesTitleTextStyleSubtitleTextStyleLeadingAndTrailingTextSty()
    {
        using FrameworkDartTester tester = CreateTester();
        var titleTextStyle = new TextStyle(
            FontSize: 23.0,
            Color: new Color(0xffff0000),
            FontStyle: FontStyle.Italic);
        var subtitleTextStyle = new TextStyle(
            FontSize: 20.0,
            Color: new Color(0xff00ff00),
            FontStyle: FontStyle.Italic);
        var leadingAndTrailingTextStyle = new TextStyle(
            FontSize: 18.0,
            Color: new Color(0xff0000ff),
            FontStyle: FontStyle.Italic);

        var theme = new ThemeData(
            listTileTheme: new ListTileThemeData(
                TitleTextStyle: titleTextStyle,
                SubtitleTextStyle: subtitleTextStyle,
                LeadingAndTrailingTextStyle: leadingAndTrailingTextStyle));

        Widget BuildFrame() => new MaterialApp(
            theme: theme,
            home: new Material.Material(
                child: new Center(
                    child: new Builder(
                        builder: context => new ListTile(
                            leading: new TestText("leading"),
                            title: new TestText("title"),
                            subtitle: new TestText("subtitle"),
                            trailing: new TestText("trailing"))))));

        tester.PumpWidget(BuildFrame());
        RenderParagraph leading = GetTextRenderObject(tester, "leading");
        Assert.Equal(leadingAndTrailingTextStyle.FontSize, leading.Text.Style!.FontSize);
        Assert.Equal(leadingAndTrailingTextStyle.Color, leading.Text.Style!.Color);
        Assert.Equal(leadingAndTrailingTextStyle.FontStyle, leading.Text.Style!.FontStyle);
        RenderParagraph title = GetTextRenderObject(tester, "title");
        Assert.Equal(titleTextStyle.FontSize, title.Text.Style!.FontSize);
        Assert.Equal(titleTextStyle.Color, title.Text.Style!.Color);
        Assert.Equal(titleTextStyle.FontStyle, title.Text.Style!.FontStyle);
        RenderParagraph subtitle = GetTextRenderObject(tester, "subtitle");
        Assert.Equal(subtitleTextStyle.FontSize, subtitle.Text.Style!.FontSize);
        Assert.Equal(subtitleTextStyle.Color, subtitle.Text.Style!.Color);
        Assert.Equal(subtitleTextStyle.FontStyle, subtitle.Text.Style!.FontStyle);
        RenderParagraph trailing = GetTextRenderObject(tester, "trailing");
        Assert.Equal(leadingAndTrailingTextStyle.FontSize, trailing.Text.Style!.FontSize);
        Assert.Equal(leadingAndTrailingTextStyle.Color, trailing.Text.Style!.Color);
        Assert.Equal(leadingAndTrailingTextStyle.FontStyle, trailing.Text.Style!.FontStyle);
    }

    [Fact(
        DisplayName = "Material2 - ListTile respects ListTileTheme's titleTextStyle, subtitleTextStyle & "
            + "leadingAndTrailingTextStyle")]
    public void Material2ListTileRespectsListTileThemesTitleTextStyleSubtitleTextStyleLeadingAndTrailingTextSty()
    {
        using FrameworkDartTester tester = CreateTester();
        var titleTextStyle = new TextStyle(
            FontSize: 23.0,
            Color: new Color(0xffff0000),
            FontStyle: FontStyle.Italic);
        var subtitleTextStyle = new TextStyle(
            FontSize: 20.0,
            Color: new Color(0xff00ff00),
            FontStyle: FontStyle.Italic);
        var leadingAndTrailingTextStyle = new TextStyle(
            FontSize: 18.0,
            Color: new Color(0xff0000ff),
            FontStyle: FontStyle.Italic);

        var theme = new ThemeData(
            useMaterial3: false,
            listTileTheme: new ListTileThemeData(
                TitleTextStyle: titleTextStyle,
                SubtitleTextStyle: subtitleTextStyle,
                LeadingAndTrailingTextStyle: leadingAndTrailingTextStyle));

        Widget BuildFrame() => new MaterialApp(
            theme: theme,
            home: new Material.Material(
                child: new Center(
                    child: new Builder(
                        builder: context => new ListTile(
                            leading: new TestText("leading"),
                            title: new TestText("title"),
                            subtitle: new TestText("subtitle"),
                            trailing: new TestText("trailing"))))));

        tester.PumpWidget(BuildFrame());
        RenderParagraph leading = GetTextRenderObject(tester, "leading");
        Assert.Equal(leadingAndTrailingTextStyle.FontSize, leading.Text.Style!.FontSize);
        Assert.Equal(leadingAndTrailingTextStyle.Color, leading.Text.Style!.Color);
        Assert.Equal(leadingAndTrailingTextStyle.FontStyle, leading.Text.Style!.FontStyle);
        RenderParagraph title = GetTextRenderObject(tester, "title");
        Assert.Equal(titleTextStyle.FontSize, title.Text.Style!.FontSize);
        Assert.Equal(titleTextStyle.Color, title.Text.Style!.Color);
        Assert.Equal(titleTextStyle.FontStyle, title.Text.Style!.FontStyle);
        RenderParagraph subtitle = GetTextRenderObject(tester, "subtitle");
        Assert.Equal(subtitleTextStyle.FontSize, subtitle.Text.Style!.FontSize);
        Assert.Equal(subtitleTextStyle.Color, subtitle.Text.Style!.Color);
        Assert.Equal(subtitleTextStyle.FontStyle, subtitle.Text.Style!.FontStyle);
        RenderParagraph trailing = GetTextRenderObject(tester, "trailing");
        Assert.Equal(leadingAndTrailingTextStyle.FontSize, trailing.Text.Style!.FontSize);
        Assert.Equal(leadingAndTrailingTextStyle.Color, trailing.Text.Style!.Color);
        Assert.Equal(leadingAndTrailingTextStyle.FontStyle, trailing.Text.Style!.FontStyle);
    }

    [Fact(
        DisplayName = "Material3 - ListTile's titleTextStyle, subtitleTextStyle & leadingAndTrailingTextStyle "
            + "are overridden by ListTile properties")]
    public void Material3ListTilesTitleTextStyleSubtitleTextStyleLeadingAndTrailingTextStyleOverriddenByListTil()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(
            listTileTheme: new ListTileThemeData(
                TitleTextStyle: new TextStyle(FontSize: 20.0),
                SubtitleTextStyle: new TextStyle(FontSize: 17.5),
                LeadingAndTrailingTextStyle: new TextStyle(FontSize: 15.0)));
        var titleTextStyle = new TextStyle(
            FontSize: 23.0,
            Color: new Color(0xffff0000),
            FontStyle: FontStyle.Italic);
        var subtitleTextStyle = new TextStyle(
            FontSize: 20.0,
            Color: new Color(0xff00ff00),
            FontStyle: FontStyle.Italic);
        var leadingAndTrailingTextStyle = new TextStyle(
            FontSize: 18.0,
            Color: new Color(0xff0000ff),
            FontStyle: FontStyle.Italic);

        Widget BuildFrame() => new MaterialApp(
            theme: theme,
            home: new Material.Material(
                child: new Center(
                    child: new Builder(
                        builder: context => new ListTile(
                            titleTextStyle: titleTextStyle,
                            subtitleTextStyle: subtitleTextStyle,
                            leadingAndTrailingTextStyle: leadingAndTrailingTextStyle,
                            leading: new TestText("leading"),
                            title: new TestText("title"),
                            subtitle: new TestText("subtitle"),
                            trailing: new TestText("trailing"))))));

        tester.PumpWidget(BuildFrame());
        RenderParagraph leading = GetTextRenderObject(tester, "leading");
        Assert.Equal(leadingAndTrailingTextStyle.FontSize, leading.Text.Style!.FontSize);
        Assert.Equal(leadingAndTrailingTextStyle.Color, leading.Text.Style!.Color);
        Assert.Equal(leadingAndTrailingTextStyle.FontStyle, leading.Text.Style!.FontStyle);
        RenderParagraph title = GetTextRenderObject(tester, "title");
        Assert.Equal(titleTextStyle.FontSize, title.Text.Style!.FontSize);
        Assert.Equal(titleTextStyle.Color, title.Text.Style!.Color);
        Assert.Equal(titleTextStyle.FontStyle, title.Text.Style!.FontStyle);
        RenderParagraph subtitle = GetTextRenderObject(tester, "subtitle");
        Assert.Equal(subtitleTextStyle.FontSize, subtitle.Text.Style!.FontSize);
        Assert.Equal(subtitleTextStyle.Color, subtitle.Text.Style!.Color);
        Assert.Equal(subtitleTextStyle.FontStyle, subtitle.Text.Style!.FontStyle);
        RenderParagraph trailing = GetTextRenderObject(tester, "trailing");
        Assert.Equal(leadingAndTrailingTextStyle.FontSize, trailing.Text.Style!.FontSize);
        Assert.Equal(leadingAndTrailingTextStyle.Color, trailing.Text.Style!.Color);
        Assert.Equal(leadingAndTrailingTextStyle.FontStyle, trailing.Text.Style!.FontStyle);
    }

    [Fact(
        DisplayName = "Material2 - ListTile's titleTextStyle, subtitleTextStyle & leadingAndTrailingTextStyle "
            + "are overridden by ListTile properties")]
    public void Material2ListTilesTitleTextStyleSubtitleTextStyleLeadingAndTrailingTextStyleOverriddenByListTil()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(
            useMaterial3: false,
            listTileTheme: new ListTileThemeData(
                TitleTextStyle: new TextStyle(FontSize: 20.0),
                SubtitleTextStyle: new TextStyle(FontSize: 17.5),
                LeadingAndTrailingTextStyle: new TextStyle(FontSize: 15.0)));
        var titleTextStyle = new TextStyle(
            FontSize: 23.0,
            Color: new Color(0xffff0000),
            FontStyle: FontStyle.Italic);
        var subtitleTextStyle = new TextStyle(
            FontSize: 20.0,
            Color: new Color(0xff00ff00),
            FontStyle: FontStyle.Italic);
        var leadingAndTrailingTextStyle = new TextStyle(
            FontSize: 18.0,
            Color: new Color(0xff0000ff),
            FontStyle: FontStyle.Italic);

        Widget BuildFrame() => new MaterialApp(
            theme: theme,
            home: new Material.Material(
                child: new Center(
                    child: new Builder(
                        builder: context => new ListTile(
                            titleTextStyle: titleTextStyle,
                            subtitleTextStyle: subtitleTextStyle,
                            leadingAndTrailingTextStyle: leadingAndTrailingTextStyle,
                            leading: new TestText("leading"),
                            title: new TestText("title"),
                            subtitle: new TestText("subtitle"),
                            trailing: new TestText("trailing"))))));

        tester.PumpWidget(BuildFrame());
        RenderParagraph leading = GetTextRenderObject(tester, "leading");
        Assert.Equal(leadingAndTrailingTextStyle.FontSize, leading.Text.Style!.FontSize);
        Assert.Equal(leadingAndTrailingTextStyle.Color, leading.Text.Style!.Color);
        Assert.Equal(leadingAndTrailingTextStyle.FontStyle, leading.Text.Style!.FontStyle);
        RenderParagraph title = GetTextRenderObject(tester, "title");
        Assert.Equal(titleTextStyle.FontSize, title.Text.Style!.FontSize);
        Assert.Equal(titleTextStyle.Color, title.Text.Style!.Color);
        Assert.Equal(titleTextStyle.FontStyle, title.Text.Style!.FontStyle);
        RenderParagraph subtitle = GetTextRenderObject(tester, "subtitle");
        Assert.Equal(subtitleTextStyle.FontSize, subtitle.Text.Style!.FontSize);
        Assert.Equal(subtitleTextStyle.Color, subtitle.Text.Style!.Color);
        Assert.Equal(subtitleTextStyle.FontStyle, subtitle.Text.Style!.FontStyle);
        RenderParagraph trailing = GetTextRenderObject(tester, "trailing");
        Assert.Equal(leadingAndTrailingTextStyle.FontSize, trailing.Text.Style!.FontSize);
        Assert.Equal(leadingAndTrailingTextStyle.Color, trailing.Text.Style!.Color);
        Assert.Equal(leadingAndTrailingTextStyle.FontStyle, trailing.Text.Style!.FontStyle);
    }

    [Fact(DisplayName = "ListTile respects ListTileTheme's tileColor & selectedTileColor")]
    public void ListTileRespectsListTileThemesTileColorSelectedTileColor()
    {
        using FrameworkDartTester tester = CreateTester();
        ListTileThemeData theme = null!;
        bool isSelected = false;

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ListTileTheme(
                    data: new ListTileThemeData(
                        TileColor: MaterialColors.Green.Shade500,
                        SelectedTileColor: MaterialColors.Red.Shade500),
                    child: new Center(
                        child: new StatefulBuilder(builder: (context, setState) =>
                        {
                            theme = ListTileTheme.Of(context);
                            return new ListTile(
                                selected: isSelected,
                                onTap: () => setState(() => isSelected = !isSelected),
                                title: new Text("Title"));
                        }))))));

        PaintAssert.Paints(Find.ByType<Material.Material>(), PaintPattern.Paints.Rect(color: theme.TileColor));

        // Tap on tile to change isSelected.
        tester.Tap(Find.ByType<ListTile>());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            Find.ByType<Material.Material>(),
            PaintPattern.Paints.Rect(color: theme.SelectedTileColor));
    }

    [Fact(DisplayName = "ListTileTheme's tileColor & selectedTileColor are overridden by ListTile properties")]
    public void ListTileThemesTileColorSelectedTileColorAreOverriddenByListTileProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        bool isSelected = false;
        Color tileColor = MaterialColors.Green.Shade500;
        Color selectedTileColor = MaterialColors.Red.Shade500;

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ListTileTheme(
                    data: new ListTileThemeData(
                        SelectedTileColor: MaterialColors.Green,
                        TileColor: MaterialColors.Red),
                    child: new Center(
                        child: new StatefulBuilder(
                            builder: (context, setState) => new ListTile(
                                tileColor: tileColor,
                                selectedTileColor: selectedTileColor,
                                selected: isSelected,
                                onTap: () => setState(() => isSelected = !isSelected),
                                title: new Text("Title"))))))));

        PaintAssert.Paints(Find.ByType<Material.Material>(), PaintPattern.Paints.Rect(color: tileColor));

        // Tap on tile to change isSelected.
        tester.Tap(Find.ByType<ListTile>());
        tester.PumpAndSettle();

        PaintAssert.Paints(Find.ByType<Material.Material>(), PaintPattern.Paints.Rect(color: selectedTileColor));
    }

    [Fact(DisplayName = "ListTile uses ListTileTheme shape in a drawer")]
    public void ListTileUsesListTileThemeShapeInADrawer()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/106303
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        ShapeBorder shapeBorder = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(20.0)));

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(listTileTheme: new ListTileThemeData(Shape: shapeBorder)),
            home: new Scaffold(
                key: scaffoldKey,
                drawer: new Drawer(child: new ListTile()),
                body: new Container())));
        tester.PumpAndSettle();

        scaffoldKey.CurrentState!.OpenDrawer();
        // Start drawer animation.
        tester.Pump();

        ShapeBorder? inkWellBorder = tester.Widget<InkWell>(Find.Descendant(
            of: Find.ByType<ListTile>(),
            matching: Find.ByType<InkWell>())).CustomBorder;
        // Test shape.
        Assert.Equal(shapeBorder, inkWellBorder);
    }

    [Fact(DisplayName = "ListTile respects WidgetStateColor LisTileTheme.textColor")]
    public void ListTileRespectsWidgetStateColorLisTileThemeTextColor()
    {
        using FrameworkDartTester tester = CreateTester();
        bool enabled = false;
        bool selected = false;
        Color defaultColor = MaterialColors.Blue;
        Color selectedColor = MaterialColors.Green;
        Color disabledColor = MaterialColors.Red;

        var theme = new ThemeData(
            listTileTheme: new ListTileThemeData(
                TextColor: WidgetStateColor.ResolveWith(states =>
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
                })));
        Widget BuildFrame() => new MaterialApp(
            theme: theme,
            home: new Material.Material(
                child: new Center(
                    child: new Builder(
                        builder: context => new ListTile(
                            enabled: enabled,
                            selected: selected,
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

    [Fact(DisplayName = "ListTile respects WidgetStateColor LisTileTheme.iconColor")]
    public void ListTileRespectsWidgetStateColorLisTileThemeIconColor()
    {
        using FrameworkDartTester tester = CreateTester();
        bool enabled = false;
        bool selected = false;
        Color defaultColor = MaterialColors.Blue;
        Color selectedColor = MaterialColors.Green;
        Color disabledColor = MaterialColors.Red;
        Key leadingKey = new UniqueKey();

        var theme = new ThemeData(
            listTileTheme: new ListTileThemeData(
                IconColor: WidgetStateColor.ResolveWith(states =>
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
                })));
        Widget BuildFrame() => new MaterialApp(
            theme: theme,
            home: new Material.Material(
                child: new Center(
                    child: new Builder(
                        builder: context => new ListTile(
                            enabled: enabled,
                            selected: selected,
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

    [Fact(DisplayName = "ListTileThemeData copyWith overrides all properties")]
    public void ListTileThemeDataCopyWithOverridesAllProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/119734
        var original = new ListTileThemeData(
            Dense: true,
            Shape: new StadiumBorder(),
            Style: ListTileStyle.Drawer,
            SelectedColor: new Color(0x00000001),
            IconColor: new Color(0x00000002),
            TextColor: new Color(0x00000003),
            TitleTextStyle: new TextStyle(Color: new Color(0x00000004)),
            SubtitleTextStyle: new TextStyle(Color: new Color(0x00000005)),
            LeadingAndTrailingTextStyle: new TextStyle(Color: new Color(0x00000006)),
            ContentPadding: EdgeInsets.All(100),
            TileColor: new Color(0x00000007),
            SelectedTileColor: new Color(0x00000008),
            HorizontalTitleGap: 200,
            MinVerticalPadding: 300,
            MinLeadingWidth: 400,
            MinTileHeight: 30,
            EnableFeedback: true,
            TitleAlignment: ListTileTitleAlignment.Bottom,
            IsThreeLine: true);

        ListTileThemeData copy = original.CopyWith(
            dense: false,
            shape: new RoundedRectangleBorder(),
            style: ListTileStyle.List,
            selectedColor: new Color(0x00000009),
            iconColor: new Color(0x0000000A),
            textColor: new Color(0x0000000B),
            titleTextStyle: new TextStyle(Color: new Color(0x0000000C)),
            subtitleTextStyle: new TextStyle(Color: new Color(0x0000000D)),
            leadingAndTrailingTextStyle: new TextStyle(Color: new Color(0x0000000E)),
            contentPadding: EdgeInsets.All(500),
            tileColor: new Color(0x0000000F),
            selectedTileColor: new Color(0x00000010),
            horizontalTitleGap: 600,
            minVerticalPadding: 700,
            minLeadingWidth: 800,
            minTileHeight: 80,
            enableFeedback: false,
            titleAlignment: ListTileTitleAlignment.Top,
            isThreeLine: false);

        Assert.False(copy.Dense);
        Assert.Equal(new RoundedRectangleBorder(), copy.Shape);
        Assert.Equal(ListTileStyle.List, copy.Style);
        Assert.Equal(new Color(0x00000009), copy.SelectedColor);
        Assert.Equal(new Color(0x0000000A), copy.IconColor);
        Assert.Equal(new Color(0x0000000B), copy.TextColor);
        Assert.Equal(new TextStyle(Color: new Color(0x0000000C)), copy.TitleTextStyle);
        Assert.Equal(new TextStyle(Color: new Color(0x0000000D)), copy.SubtitleTextStyle);
        Assert.Equal(new TextStyle(Color: new Color(0x0000000E)), copy.LeadingAndTrailingTextStyle);
        Assert.Equal(EdgeInsets.All(500), copy.ContentPadding);
        Assert.Equal(new Color(0x0000000F), copy.TileColor);
        Assert.Equal(new Color(0x00000010), copy.SelectedTileColor);
        Assert.Equal(600, copy.HorizontalTitleGap);
        Assert.Equal(700, copy.MinVerticalPadding);
        Assert.Equal(800, copy.MinLeadingWidth);
        Assert.Equal(80, copy.MinTileHeight);
        Assert.False(copy.EnableFeedback);
        Assert.Equal(ListTileTitleAlignment.Top, copy.TitleAlignment);
        Assert.False(copy.IsThreeLine);
    }

    [Fact(DisplayName = "ListTileTheme.titleAlignment is overridden by ListTile.titleAlignment")]
    public void ListTileThemeTitleAlignmentIsOverriddenByListTileTitleAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        Key leadingKey = new LabeledGlobalKey<State>(null);
        Key trailingKey = new LabeledGlobalKey<State>(null);
        const string titleText = "\nHeadline Text\n";
        const string subtitleText = "\nSupporting Text\n";

        Widget BuildFrame(ListTileTitleAlignment? alignment = null) => new MaterialApp(
            theme: new ThemeData(
                listTileTheme: new ListTileThemeData(TitleAlignment: ListTileTitleAlignment.Center)),
            home: new Material.Material(
                child: new Center(
                    child: new ListTile(
                        titleAlignment: ListTileTitleAlignment.Top,
                        leading: new SizedBox(key: leadingKey, width: 24.0, height: 24.0),
                        title: new Text(titleText),
                        subtitle: new Text(subtitleText),
                        trailing: new SizedBox(key: trailingKey, width: 24.0, height: 24.0)))));

        tester.PumpWidget(BuildFrame());
        Offset tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        Offset leadingOffset = tester.GetTopLeft(Find.ByKey(leadingKey));
        Offset trailingOffset = tester.GetTopRight(Find.ByKey(trailingKey));
        Assert.Equal(8.0, leadingOffset.Dy - tileOffset.Dy);
        Assert.Equal(8.0, trailingOffset.Dy - tileOffset.Dy);
    }

    [Fact(DisplayName = "ListTileTheme.merge supports all properties")]
    public void ListTileThemeMergeSupportsAllProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame() => new MaterialApp(
            theme: new ThemeData(
                listTileTheme: new ListTileThemeData(
                    Dense: true,
                    Shape: new StadiumBorder(),
                    Style: ListTileStyle.Drawer,
                    SelectedColor: new Color(0x00000001),
                    IconColor: new Color(0x00000002),
                    TextColor: new Color(0x00000003),
                    TitleTextStyle: new TextStyle(Color: new Color(0x00000004)),
                    SubtitleTextStyle: new TextStyle(Color: new Color(0x00000005)),
                    LeadingAndTrailingTextStyle: new TextStyle(Color: new Color(0x00000006)),
                    ContentPadding: EdgeInsets.All(100),
                    TileColor: new Color(0x00000007),
                    SelectedTileColor: new Color(0x00000008),
                    HorizontalTitleGap: 200,
                    MinVerticalPadding: 300,
                    MinLeadingWidth: 400,
                    MinTileHeight: 30,
                    EnableFeedback: true,
                    TitleAlignment: ListTileTitleAlignment.Bottom,
                    MouseCursor: WidgetStateMouseCursor.Textable,
                    VisualDensity: VisualDensity.Comfortable,
                    IsThreeLine: true)),
            home: new Material.Material(
                child: new Center(
                    child: new Builder(
                        builder: context => ListTileTheme.Merge(
                            dense: false,
                            shape: new RoundedRectangleBorder(),
                            style: ListTileStyle.List,
                            selectedColor: new Color(0x00000009),
                            iconColor: new Color(0x0000000A),
                            textColor: new Color(0x0000000B),
                            titleTextStyle: new TextStyle(Color: new Color(0x0000000C)),
                            subtitleTextStyle: new TextStyle(Color: new Color(0x0000000D)),
                            leadingAndTrailingTextStyle: new TextStyle(Color: new Color(0x0000000E)),
                            contentPadding: EdgeInsets.All(500),
                            tileColor: new Color(0x0000000F),
                            selectedTileColor: new Color(0x00000010),
                            horizontalTitleGap: 600,
                            minVerticalPadding: 700,
                            minLeadingWidth: 800,
                            minTileHeight: 80,
                            enableFeedback: false,
                            titleAlignment: ListTileTitleAlignment.Top,
                            mouseCursor: WidgetStateMouseCursor.Clickable,
                            visualDensity: VisualDensity.Compact,
                            isThreeLine: false,
                            child: new ListTile())))));

        tester.PumpWidget(BuildFrame());
        ListTileThemeData theme = ListTileTheme.Of(tester.Element(Find.ByType<ListTile>()));
        Assert.False(theme.Dense);
        Assert.Equal(new RoundedRectangleBorder(), theme.Shape);
        Assert.Equal(ListTileStyle.List, theme.Style);
        Assert.Equal(new Color(0x00000009), theme.SelectedColor);
        Assert.Equal(new Color(0x0000000A), theme.IconColor);
        Assert.Equal(new Color(0x0000000B), theme.TextColor);
        Assert.Equal(new TextStyle(Color: new Color(0x0000000C)), theme.TitleTextStyle);
        Assert.Equal(new TextStyle(Color: new Color(0x0000000D)), theme.SubtitleTextStyle);
        Assert.Equal(new TextStyle(Color: new Color(0x0000000E)), theme.LeadingAndTrailingTextStyle);
        Assert.Equal(EdgeInsets.All(500), theme.ContentPadding);
        Assert.Equal(new Color(0x0000000F), theme.TileColor);
        Assert.Equal(new Color(0x00000010), theme.SelectedTileColor);
        Assert.Equal(600, theme.HorizontalTitleGap);
        Assert.Equal(700, theme.MinVerticalPadding);
        Assert.Equal(800, theme.MinLeadingWidth);
        Assert.Equal(80, theme.MinTileHeight);
        Assert.False(theme.EnableFeedback);
        Assert.Equal(ListTileTitleAlignment.Top, theme.TitleAlignment);
        Assert.Equal(WidgetStateMouseCursor.Clickable, theme.MouseCursor);
        Assert.Equal(VisualDensity.Compact, theme.VisualDensity);
        Assert.False(theme.IsThreeLine);
    }

    // Regression test for https://github.com/flutter/flutter/issues/165453
    [Fact(DisplayName = "ListTileThemeData isThreeLine")]
    public void ListTileThemeDataIsThreeLine()
    {
        using FrameworkDartTester tester = CreateTester();
        const double height = 300;
        const double avatarTop = 130.0;
        const double placeholderTop = 138.0;

        Widget BuildFrame(bool? isThreeLine = null) => new MaterialApp(
            key: new UniqueKey(),
            theme: isThreeLine != null
                ? new ThemeData(listTileTheme: new ListTileThemeData(IsThreeLine: isThreeLine))
                : null,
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
                    ])));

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

        tester.PumpWidget(BuildFrame(isThreeLine: false));
        ExpectTwoLine();

        tester.PumpWidget(BuildFrame(isThreeLine: true));
        ExpectThreeLine();
    }

    // Regression test for https://github.com/flutter/flutter/issues/165453
    [Fact(DisplayName = "ListTileTheme isThreeLine")]
    public void ListTileThemeIsThreeLine()
    {
        using FrameworkDartTester tester = CreateTester();
        const double height = 300;
        const double avatarTop = 130.0;
        const double placeholderTop = 138.0;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(listTileTheme: new ListTileThemeData(IsThreeLine: true)),
            home: new Material.Material(
                child: new ListTileTheme(
                    data: new ListTileThemeData(IsThreeLine: false),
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
                        ])))));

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
            key: new UniqueKey(),
            home: new Material.Material(
                child: new ListTileTheme(
                    data: new ListTileThemeData(IsThreeLine: true),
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
                        ])))));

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
