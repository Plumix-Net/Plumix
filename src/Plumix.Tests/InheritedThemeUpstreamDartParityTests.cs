using System.Text.RegularExpressions;
using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.SemanticsMatchers;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/inherited_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class InheritedThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Theme.wrap()")]
    public void ThemeWrap()
    {
        using FrameworkDartTester tester = CreateTester();
        var primaryColor = new Color(0xFF00FF00);
        Key primaryContainerKey = new UniqueKey();

        // Effectively the same as a StatelessWidget subclass.
        Widget primaryBox = new Builder(builder: context =>
        {
            return new Container(key: primaryContainerKey, color: Theme.Of(context).PrimaryColor);
        });

        BuildContext navigatorContext = null!;

        Widget BuildFrame()
        {
            return new MaterialApp(home: new Scaffold(body: new Builder(builder: context =>
            {
                navigatorContext = context;
                return new Theme(
                    data: (Theme.Of(context) with { PrimaryColor = primaryColor }),
                    child: new Builder(builder: context =>
                    {
                        return new Center(child: new Column(
                            mainAxisSize: MainAxisSize.Min,
                            children: [
                                new ElevatedButton(
                                    child: new Text("push unwrapped"),
                                    onPressed: () =>
                                    {
                                        Navigator.Of(context).Push(
                                            new MaterialPageRoute<object?>(builder: _ => primaryBox));
                                    }),
                                new ElevatedButton(
                                    child: new Text("push wrapped"),
                                    onPressed: () =>
                                    {
                                        Navigator.Of(context).Push(new MaterialPageRoute<object?>(
                                            builder: _ => InheritedTheme.CaptureAll(
                                            context,
                                            primaryBox)));
                                    })
                            ]));
                    }));
            })));
        }

        Color ContainerColor()
        {
            return tester.Widget<Container>(Find.ByKey(primaryContainerKey)).Color!;
        }

        tester.PumpWidget(BuildFrame());

        // Show the route which contains primaryBox which was wrapped with
        // InheritedTheme.captureAll().
        tester.Tap(Find.Text("push wrapped"));
        tester.PumpAndSettle(); // route animation
        Assert.Equal(primaryColor, ContainerColor());

        Navigator.Of(navigatorContext).Pop();
        tester.PumpAndSettle(); // route animation

        // Show the route which contains primaryBox
        tester.Tap(Find.Text("push unwrapped"));
        tester.PumpAndSettle(); // route animation
        Assert.NotEqual(primaryColor, ContainerColor());
    }

    [Fact(DisplayName = "Material2 - PopupMenuTheme.wrap()")]
    public void Material2PopupMenuThemeWrap()
    {
        using FrameworkDartTester tester = CreateTester();
        double menuFontSize = 24;
        var menuTextColor = new Color(0xFF0000FF);

        Widget BuildFrame()
        {
            return new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new Scaffold(body: new PopupMenuTheme(
                    data: new PopupMenuThemeData(TextStyle: new TextStyle(
                        FontSize: menuFontSize,
                        Color: menuTextColor)),
                    child: new Center(child: new PopupMenuButton<int>(
                        child: new Text("show popupmenu"),
                        onSelected: _ => { },
                        itemBuilder: _ =>
                        {
                            return [
                                new PopupMenuItem<int>(value: 1, child: new Text("One")),
                                new PopupMenuItem<int>(value: 2, child: new Text("Two"))
                            ];
                        })))));
        }

        TextStyle ItemTextStyle(string text)
        {
            return tester.Widget<RichText>(Find.Descendant(
                of: Find.Text(text),
                matching: Find.ByType<RichText>())).Text.Style!;
        }

        tester.PumpWidget(BuildFrame());

        tester.Tap(Find.Text("show popupmenu"));
        tester.PumpAndSettle(); // menu route animation
        Assert.Equal(menuFontSize, ItemTextStyle("One").FontSize);
        Assert.Equal(menuTextColor, ItemTextStyle("One").Color);
        Assert.Equal(menuFontSize, ItemTextStyle("Two").FontSize);
        Assert.Equal(menuTextColor, ItemTextStyle("Two").Color);

        // Dismiss the menu
        tester.Tap(Find.Text("One"));
        tester.PumpAndSettle(); // menu route animation
    }

    [Fact(DisplayName = "Material3 - PopupMenuTheme.wrap()")]
    public void Material3PopupMenuThemeWrap()
    {
        using FrameworkDartTester tester = CreateTester();
        var textStyle = new TextStyle(FontSize: 24.0, Color: new Color(0xFF0000FF));

        Widget BuildFrame()
        {
            return new MaterialApp(home: new Scaffold(body: new PopupMenuTheme(
                data: new PopupMenuThemeData(LabelTextStyle: new WidgetStatePropertyAll<TextStyle?>(textStyle)),
                child: new Center(child: new PopupMenuButton<int>(
                    child: new Text("show popupmenu"),
                    onSelected: _ => { },
                    itemBuilder: _ =>
                    {
                        return [
                            new PopupMenuItem<int>(value: 1, child: new Text("One")),
                            new PopupMenuItem<int>(value: 2, child: new Text("Two"))
                        ];
                    })))));
        }

        TextStyle ItemTextStyle(string text)
        {
            return tester.Widget<RichText>(Find.Descendant(
                of: Find.Text(text),
                matching: Find.ByType<RichText>())).Text.Style!;
        }

        tester.PumpWidget(BuildFrame());

        tester.Tap(Find.Text("show popupmenu"));
        tester.PumpAndSettle(); // menu route animation
        Assert.Equal(textStyle.FontSize, ItemTextStyle("One").FontSize);
        Assert.Equal(textStyle.Color, ItemTextStyle("One").Color);
        Assert.Equal(textStyle.FontSize, ItemTextStyle("Two").FontSize);
        Assert.Equal(textStyle.Color, ItemTextStyle("Two").Color);

        // Dismiss the menu
        tester.Tap(Find.Text("One"));
        tester.PumpAndSettle(); // menu route animation
    }

    [Fact(DisplayName = "BannerTheme.wrap()")]
    public void BannerThemeWrap()
    {
        using FrameworkDartTester tester = CreateTester();
        var bannerBackgroundColor = new Color(0xFF0000FF);
        double bannerFontSize = 48;
        var bannerTextColor = new Color(0xFF00FF00);

        Widget banner = new MaterialBanner(
            content: new Text("hello"),
            actions: [new TextButton(child: new Text("action"), onPressed: () => { })]);

        BuildContext navigatorContext = null!;

        Widget BuildFrame()
        {
            return new MaterialApp(home: new Scaffold(body: new MaterialBannerTheme(
                data: new MaterialBannerThemeData(
                    BackgroundColor: bannerBackgroundColor,
                    ContentTextStyle: new TextStyle(FontSize: bannerFontSize, Color: bannerTextColor)),
                child: new Builder(builder: context =>
                {
                    navigatorContext = context;
                    return new Center(child: new Column(
                        mainAxisSize: MainAxisSize.Min,
                        children: [
                            new ElevatedButton(
                                child: new Text("push unwrapped"),
                                onPressed: () =>
                                {
                                    Navigator.Of(context).Push(new MaterialPageRoute<object?>(builder: _ => banner));
                                }),
                            new ElevatedButton(
                                child: new Text("push wrapped"),
                                onPressed: () =>
                                {
                                    Navigator.Of(context).Push(new MaterialPageRoute<object?>(
                                        builder: _ => InheritedTheme.CaptureAll(
                                        context,
                                        banner)));
                                })
                        ]));
                }))));
        }

        Color BannerColor()
        {
            return tester.Widget<Material.Material>(Find.Descendant(
                of: Find.ByType<MaterialBanner>(),
                matching: Find.ByType<Material.Material>()).First).Color!;
        }

        TextStyle GetTextStyle(string text)
        {
            return tester.Widget<RichText>(Find.Descendant(
                of: Find.Text(text),
                matching: Find.ByType<RichText>())).Text.Style!;
        }

        tester.PumpWidget(BuildFrame());

        // Show the route which contains the banner.
        tester.Tap(Find.Text("push wrapped"));
        tester.PumpAndSettle(); // route animation
        Assert.Equal(bannerBackgroundColor, BannerColor());
        Assert.Equal(bannerFontSize, GetTextStyle("hello").FontSize);
        Assert.Equal(bannerTextColor, GetTextStyle("hello").Color);

        Navigator.Of(navigatorContext).Pop();
        tester.PumpAndSettle(); // route animation

        tester.Tap(Find.Text("push unwrapped"));
        tester.PumpAndSettle(); // route animation
        Assert.NotEqual(bannerBackgroundColor, BannerColor());
        Assert.NotEqual(bannerFontSize, GetTextStyle("hello").FontSize);
        Assert.NotEqual(bannerTextColor, GetTextStyle("hello").Color);
    }

    [Fact(DisplayName = "DividerTheme.wrap()")]
    public void DividerThemeWrap()
    {
        using FrameworkDartTester tester = CreateTester();
        var dividerColor = new Color(0xFF0000FF);
        double dividerSpace = 13;
        double dividerThickness = 7;
        Widget divider = new Center(child: new Divider());

        BuildContext navigatorContext = null!;

        Widget BuildFrame()
        {
            return new MaterialApp(home: new Scaffold(body: new DividerTheme(
                data: new DividerThemeData(Color: dividerColor, Space: dividerSpace, Thickness: dividerThickness),
                child: new Builder(builder: context =>
                {
                    navigatorContext = context;
                    return new Center(child: new Column(
                        mainAxisSize: MainAxisSize.Min,
                        children: [
                            new ElevatedButton(
                                child: new Text("push unwrapped"),
                                onPressed: () =>
                                {
                                    Navigator.Of(context).Push(new MaterialPageRoute<object?>(builder: _ => divider));
                                }),
                            new ElevatedButton(
                                child: new Text("push wrapped"),
                                onPressed: () =>
                                {
                                    Navigator.Of(context).Push(new MaterialPageRoute<object?>(
                                        builder: _ => InheritedTheme.CaptureAll(
                                        context,
                                        divider)));
                                })
                        ]));
                }))));
        }

        BorderSide DividerBorder()
        {
            var decoration = ((BoxDecoration)tester.Widget<Container>(Find.Descendant(
                of: Find.ByType<Divider>(),
                matching: Find.ByType<Container>()).First).Decoration!);
            return decoration.Border!.Bottom;
        }

        tester.PumpWidget(BuildFrame());

        // Show a route which contains a divider.
        tester.Tap(Find.Text("push wrapped"));
        tester.PumpAndSettle(); // route animation
        Assert.Equal(dividerSpace, tester.GetSize(Find.ByType<Divider>()).Height);
        Assert.Equal(dividerColor, DividerBorder().Color);
        Assert.Equal(dividerThickness, DividerBorder().Width);

        Navigator.Of(navigatorContext).Pop();
        tester.PumpAndSettle(); // route animation

        tester.Tap(Find.Text("push unwrapped"));
        tester.PumpAndSettle(); // route animation
        Assert.NotEqual(dividerSpace, tester.GetSize(Find.ByType<Divider>()).Height);
        Assert.NotEqual(dividerColor, DividerBorder().Color);
        Assert.NotEqual(dividerThickness, DividerBorder().Width);
    }

    [Fact(DisplayName = "ListTileTheme.wrap()")]
    public void ListTileThemeWrap()
    {
        using FrameworkDartTester tester = CreateTester();
        var tileSelectedColor = new Color(0xFF00FF00);
        var tileIconColor = new Color(0xFF0000FF);
        var tileTextColor = new Color(0xFFFF0000);

        Key selectedIconKey = new UniqueKey();
        Key unselectedIconKey = new UniqueKey();

        Widget listTiles = new Scaffold(body: new Center(child: new Column(
            mainAxisSize: MainAxisSize.Min,
            children: [
                new ListTile(
                    leading: new Icon(Icons.Computer, key: selectedIconKey),
                    title: new Text("selected"),
                    selected: true),
                new ListTile(leading: new Icon(Icons.Add, key: unselectedIconKey), title: new Text("unselected"))
            ])));

        BuildContext navigatorContext = null!;

        Widget BuildFrame()
        {
            return new MaterialApp(home: new Scaffold(body: new ListTileTheme(
                selectedColor: tileSelectedColor,
                textColor: tileTextColor,
                iconColor: tileIconColor,
                child: new Builder(builder: context =>
                {
                    navigatorContext = context;
                    return new Center(child: new Column(
                        mainAxisSize: MainAxisSize.Min,
                        children: [
                            new ElevatedButton(
                                child: new Text("push unwrapped"),
                                onPressed: () =>
                                {
                                    Navigator.Of(context).Push(new MaterialPageRoute<object?>(builder: _ => listTiles));
                                }),
                            new ElevatedButton(
                                child: new Text("push wrapped"),
                                onPressed: () =>
                                {
                                    Navigator.Of(context).Push(new MaterialPageRoute<object?>(
                                        builder: _ => InheritedTheme.CaptureAll(
                                        context,
                                        listTiles)));
                                })
                        ]));
                }))));
        }

        TextStyle GetTextStyle(string text)
        {
            return tester.Widget<RichText>(Find.Descendant(
                of: Find.Text(text),
                matching: Find.ByType<RichText>())).Text.Style!;
        }

        TextStyle GetIconStyle(Key key)
        {
            return tester.Widget<RichText>(Find.Descendant(
                of: Find.ByKey(key),
                matching: Find.ByType<RichText>())).Text.Style!;
        }

        tester.PumpWidget(BuildFrame());

        // Show a route which contains listTiles.
        tester.Tap(Find.Text("push wrapped"));
        tester.PumpAndSettle(); // route animation
        Assert.Equal(tileTextColor, GetTextStyle("unselected").Color);
        Assert.Equal(tileSelectedColor, GetTextStyle("selected").Color);
        Assert.Equal(tileSelectedColor, GetIconStyle(selectedIconKey).Color);
        Assert.Equal(tileIconColor, GetIconStyle(unselectedIconKey).Color);

        Navigator.Of(navigatorContext).Pop();
        tester.PumpAndSettle(); // route animation

        tester.Tap(Find.Text("push unwrapped"));
        tester.PumpAndSettle(); // route animation
        Assert.NotEqual(tileTextColor, GetTextStyle("unselected").Color);
        Assert.NotEqual(tileSelectedColor, GetTextStyle("selected").Color);
        Assert.NotEqual(tileSelectedColor, GetIconStyle(selectedIconKey).Color);
        Assert.NotEqual(tileIconColor, GetIconStyle(unselectedIconKey).Color);
    }

    [Fact(DisplayName = "SliderTheme.wrap()")]
    public void SliderThemeWrap()
    {
        using FrameworkDartTester tester = CreateTester();
        var activeTrackColor = new Color(0xFF00FF00);
        var inactiveTrackColor = new Color(0xFF0000FF);
        var thumbColor = new Color(0xFFFF0000);

        Widget slider = new Scaffold(body: new Center(child: new Slider(value: 0.5, onChanged: _ => { })));

        BuildContext navigatorContext = null!;

        Widget BuildFrame()
        {
            return new MaterialApp(home: new Scaffold(body: new SliderTheme(
                data: new SliderThemeData(
                    ActiveTrackColor: activeTrackColor,
                    InactiveTrackColor: inactiveTrackColor,
                    ThumbColor: thumbColor),
                child: new Builder(builder: context =>
                {
                    navigatorContext = context;
                    return new Center(child: new Column(
                        mainAxisSize: MainAxisSize.Min,
                        children: [
                            new ElevatedButton(
                                child: new Text("push unwrapped"),
                                onPressed: () =>
                                {
                                    Navigator.Of(context).Push(new MaterialPageRoute<object?>(builder: _ => slider));
                                }),
                            new ElevatedButton(
                                child: new Text("push wrapped"),
                                onPressed: () =>
                                {
                                    Navigator.Of(context).Push(new MaterialPageRoute<object?>(
                                        builder: _ => InheritedTheme.CaptureAll(
                                        context,
                                        slider)));
                                })
                        ]));
                }))));
        }

        tester.PumpWidget(BuildFrame());

        // Show a route which contains listTiles.
        tester.Tap(Find.Text("push wrapped"));
        tester.PumpAndSettle(); // route animation
        RenderBox sliderBox = tester.FirstRenderObject<RenderBox>(Find.ByType<Slider>());
        PaintAssert.Paints(
            sliderBox,
            PaintPattern.Paints
                .RRect(color: inactiveTrackColor)
                .RRect(color: activeTrackColor));
        PaintAssert.Paints(sliderBox, PaintPattern.Paints.Circle(color: thumbColor));

        Navigator.Of(navigatorContext).Pop();
        tester.PumpAndSettle(); // route animation

        tester.Tap(Find.Text("push unwrapped"));
        tester.PumpAndSettle(); // route animation
        sliderBox = tester.FirstRenderObject<RenderBox>(Find.ByType<Slider>());
        PaintAssert.DoesNotPaint(
            sliderBox,
            PaintPattern.Paints
                .RRect(color: inactiveTrackColor)
                .RRect(color: activeTrackColor));
        PaintAssert.DoesNotPaint(sliderBox, PaintPattern.Paints.Circle(color: thumbColor));
    }

    [Fact(DisplayName = "ToggleButtonsTheme.wrap()")]
    public void ToggleButtonsThemeWrap()
    {
        using FrameworkDartTester tester = CreateTester();
        var buttonColor = new Color(0xFF00FF00);
        var selectedButtonColor = new Color(0xFFFF0000);

        Widget toggleButtons = new Scaffold(body: new Center(child: new ToggleButtons(
            isSelected: [true, false],
            children: [new Text("selected"), new Text("unselected")],
            onPressed: _ => { })));

        BuildContext navigatorContext = null!;

        Widget BuildFrame()
        {
            return new MaterialApp(home: new Scaffold(body: new ToggleButtonsTheme(
                data: new ToggleButtonsThemeData(Color: buttonColor, SelectedColor: selectedButtonColor),
                child: new Builder(builder: context =>
                {
                    navigatorContext = context;
                    return new Center(child: new Column(
                        mainAxisSize: MainAxisSize.Min,
                        children: [
                            new ElevatedButton(
                                child: new Text("push unwrapped"),
                                onPressed: () =>
                                {
                                    Navigator.Of(context).Push(
                                        new MaterialPageRoute<object?>(builder: _ => toggleButtons));
                                }),
                            new ElevatedButton(
                                child: new Text("push wrapped"),
                                onPressed: () =>
                                {
                                    Navigator.Of(context).Push(new MaterialPageRoute<object?>(
                                        builder: _ => InheritedTheme.CaptureAll(
                                        context,
                                        toggleButtons)));
                                })
                        ]));
                }))));
        }

        Color GetTextColor(string text)
        {
            return tester.Widget<RichText>(Find.Descendant(
                of: Find.Text(text),
                matching: Find.ByType<RichText>())).Text.Style!.Color!;
        }

        tester.PumpWidget(BuildFrame());

        // Show a route which contains toggleButtons.
        tester.Tap(Find.Text("push wrapped"));
        tester.PumpAndSettle(); // route animation
        Assert.Equal(selectedButtonColor, GetTextColor("selected"));
        Assert.Equal(buttonColor, GetTextColor("unselected"));

        Navigator.Of(navigatorContext).Pop();
        tester.PumpAndSettle(); // route animation

        tester.Tap(Find.Text("push unwrapped"));
        tester.PumpAndSettle(); // route animation
        Assert.NotEqual(selectedButtonColor, GetTextColor("selected"));
        Assert.NotEqual(buttonColor, GetTextColor("unselected"));
    }
}
