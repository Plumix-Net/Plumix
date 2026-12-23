using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/widgets/inherited_theme_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class WidgetsInheritedThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "InheritedTheme.captureAll()")]
    public void InheritedThemeCaptureAll()
    {
        using FrameworkDartTester tester = CreateTester();
        const double fontSize = 32.0;
        const double iconSize = 48.0;
        var textColor = new Color(0xFF00FF00);
        var iconColor = new Color(0xFF0000FF);
        bool useCaptureAll = false;
        BuildContext navigatorContext = null!;

        Widget BuildFrame()
        {
            return new WidgetsApp(
                color: new Color(0xFFFFFFFF),
                onGenerateRoute: settings => new TestRoute(new DefaultTextStyle(
                    style: new TextStyle(FontSize: iconSize, Color: iconColor),
                    child: new IconTheme(
                        data: new IconThemeData(Size: fontSize, Color: textColor),
                        child: new DefaultTextStyle(
                            style: new TextStyle(FontSize: fontSize, Color: textColor),
                            child: new IconTheme(
                                data: new IconThemeData(Size: iconSize, Color: iconColor),
                                child: new Builder(builder: context => new GestureDetector(
                                    behavior: HitTestBehavior.Opaque,
                                    onTap: () =>
                                    {
                                        navigatorContext = context;
                                        Navigator.Of(context).Push(new TestRoute(
                                            useCaptureAll
                                                ? InheritedTheme.CaptureAll(context, new IconTextBox("Hello"))
                                                : new IconTextBox("Hello")));
                                    },
                                    child: new IconTextBox("Tap")))))))));
        }

        TextStyle GetIconStyle()
        {
            return tester.Widget<RichText>(Find.Descendant(
                of: Find.ByType<Icon>(),
                matching: Find.ByType<RichText>())).Text.Style!;
        }

        TextStyle GetTextStyle(string text)
        {
            return tester.Widget<RichText>(Find.Descendant(of: Find.Text(text), matching: Find.ByType<RichText>()))
                .Text.Style!;
        }

        useCaptureAll = false;
        tester.PumpWidget(BuildFrame());
        Finds.OneWidget(Find.Text("Tap"));
        Finds.Nothing(Find.Text("Hello"));
        Assert.Equal(textColor, GetTextStyle("Tap").Color);
        Assert.Equal(fontSize, GetTextStyle("Tap").FontSize);
        Assert.Equal(iconColor, GetIconStyle().Color);
        Assert.Equal(iconSize, GetIconStyle().FontSize);

        // Tap to show the TestRoute
        tester.Tap(Find.Text("Tap"));
        tester.PumpAndSettle();
        // route transition
        Finds.Nothing(Find.Text("Tap"));
        Finds.OneWidget(Find.Text("Hello"));
        // The new route's text and icons will NOT inherit the DefaultTextStyle or
        // IconTheme values.
        Assert.NotEqual(textColor, GetTextStyle("Hello").Color);
        Assert.NotEqual(fontSize, GetTextStyle("Hello").FontSize);
        Assert.NotEqual(iconColor, GetIconStyle().Color);
        Assert.NotEqual(iconSize, GetIconStyle().FontSize);

        // Return to the home route
        useCaptureAll = true;
        Navigator.Of(navigatorContext).Pop();
        tester.PumpAndSettle();
        // route transition
        // Verify that all is the same as it was when the test started
        Finds.OneWidget(Find.Text("Tap"));
        Finds.Nothing(Find.Text("Hello"));
        Assert.Equal(textColor, GetTextStyle("Tap").Color);
        Assert.Equal(fontSize, GetTextStyle("Tap").FontSize);
        Assert.Equal(iconColor, GetIconStyle().Color);
        Assert.Equal(iconSize, GetIconStyle().FontSize);

        // Tap to show the TestRoute. The test route's IconTextBox will have been
        // wrapped with InheritedTheme.captureAll().
        tester.Tap(Find.Text("Tap"));
        tester.PumpAndSettle();
        // route transition
        Finds.Nothing(Find.Text("Tap"));
        Finds.OneWidget(Find.Text("Hello"));
        // The new route's text and icons will inherit the DefaultTextStyle or
        // IconTheme values because captureAll.
        Assert.Equal(textColor, GetTextStyle("Hello").Color);
        Assert.Equal(fontSize, GetTextStyle("Hello").FontSize);
        Assert.Equal(iconColor, GetIconStyle().Color);
        Assert.Equal(iconSize, GetIconStyle().FontSize);
    }

    [Fact(DisplayName = "InheritedTheme.captureAll() multiple IconTheme ancestors")]
    public void InheritedThemeCaptureAllMultipleIconThemeAncestors()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/39087
        var outerColor = new Color(0xFF0000FF);
        var innerColor = new Color(0xFF00FF00);
        const double iconSize = 48.0;
        Key icon1 = new UniqueKey();
        Key icon2 = new UniqueKey();

        tester.PumpWidget(new WidgetsApp(
            color: new Color(0xFFFFFFFF),
            onGenerateRoute: settings => new TestRoute(new IconTheme(
                data: new IconThemeData(Color: outerColor),
                child: new IconTheme(
                    data: new IconThemeData(Size: iconSize, Color: innerColor),
                    child: new Center(child: new Row(
                        mainAxisSize: MainAxisSize.Min,
                        children:
                        [
                            new Icon(new IconData(0x41, FontFamily: "Roboto"), key: icon1),
                            new Builder(builder: context =>
                            {
                                // The same IconThemes are visible from this context
                                // and the context that the widget returned by captureAll()
                                // is built in. So only the inner green IconTheme should
                                // apply to the icon, i.e. both icons will be big and green.
                                return InheritedTheme.CaptureAll(
                                    context,
                                    new Icon(new IconData(0x41, FontFamily: "Roboto"), key: icon2));
                            }),
                        ])))))));

        TextStyle GetIconStyle(Key key)
        {
            return tester.Widget<RichText>(Find.Descendant(of: Find.ByKey(key), matching: Find.ByType<RichText>()))
                .Text.Style!;
        }

        Assert.Equal(innerColor, GetIconStyle(icon1).Color);
        Assert.Equal(iconSize, GetIconStyle(icon1).FontSize);
        Assert.Equal(innerColor, GetIconStyle(icon2).Color);
        Assert.Equal(iconSize, GetIconStyle(icon2).FontSize);
    }

    [Fact(DisplayName = "InheritedTheme.captureAll() multiple DefaultTextStyle ancestors")]
    public void InheritedThemeCaptureAllMultipleDefaultTextStyleAncestors()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/39087
        var textColor = new Color(0xFF00FF00);

        tester.PumpWidget(new WidgetsApp(
            color: new Color(0xFFFFFFFF),
            onGenerateRoute: settings => new TestRoute(new DefaultTextStyle(
                style: new TextStyle(FontSize: 48.0),
                child: new DefaultTextStyle(
                    style: new TextStyle(Color: textColor),
                    child: new Row(
                        children:
                        [
                            new Text("Hello"),
                            new Builder(builder: context => InheritedTheme.CaptureAll(context, new Text("World"))),
                        ]))))));

        TextStyle GetTextStyle(string text)
        {
            return tester.Widget<RichText>(Find.Descendant(of: Find.Text(text), matching: Find.ByType<RichText>()))
                .Text.Style!;
        }

        Assert.Null(GetTextStyle("Hello").FontSize);
        Assert.Equal(textColor, GetTextStyle("Hello").Color);
        Assert.Null(GetTextStyle("World").FontSize);
        Assert.Equal(textColor, GetTextStyle("World").Color);
    }

    private sealed class TestRoute : PageRouteBuilder
    {
        public TestRoute(Widget child) : base(pageBuilder: (_, _, _) => child)
        {
        }
    }

    private sealed class IconTextBox : StatelessWidget
    {
        public string Text { get; }

        public IconTextBox(string text, Key? key = null) : base(key: key)
        {
            Text = text;
        }

        public override Widget Build(BuildContext context)
        {
            return new Container(
                alignment: Alignment.Center,
                child: new Row(children: [new Icon(new IconData(0x41, FontFamily: "Roboto")), new Text(Text)]));
        }
    }
}
