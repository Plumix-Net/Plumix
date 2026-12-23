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

// Dart parity source: cupertino_ui/test/form_row_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoFormRowUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Shows prefix")]
    public void ShowsPrefix()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget prefix = new Text("Enter Value");

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoFormRow(
            prefix: prefix,
            child: new CupertinoTextField()))));

        Assert.Equal(tester.Widget<Widget>(Find.ByType<Text>()), prefix);
    }

    [Fact(DisplayName = "Shows child")]
    public void ShowsChild()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget child = new CupertinoTextField();

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoFormRow(child: child))));

        Assert.Equal(tester.Widget<Widget>(Find.ByType<CupertinoTextField>()), child);
    }

    [Fact(DisplayName = "RTL puts prefix after child")]
    public void RTLPutsPrefixAfterChild()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget prefix = new Text("Enter Value");
        Widget child = new CupertinoTextField();

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new Directionality(
            textDirection: TextDirection.Rtl,
            child: new CupertinoFormRow(prefix: prefix, child: child)))));

        Assert.True(tester.GetTopLeft(Find.ByType<Text>()).Dx
            > tester.GetTopLeft(Find.ByType<CupertinoTextField>()).Dx);
    }

    [Fact(DisplayName = "LTR puts child after prefix")]
    public void LTRPutsChildAfterPrefix()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget prefix = new Text("Enter Value");
        Widget child = new CupertinoTextField();

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CupertinoFormRow(prefix: prefix, child: child)))));

        Assert.False(tester.GetTopLeft(Find.ByType<Text>()).Dx
            > tester.GetTopLeft(Find.ByType<CupertinoTextField>()).Dx);
    }

    [Fact(DisplayName = "Shows error widget")]
    public void ShowsErrorWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget error = new Text("Error");

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoFormRow(
            error: error,
            child: new CupertinoTextField()))));

        Assert.Equal(tester.Widget<Widget>(Find.ByType<Text>()), error);
    }

    [Fact(DisplayName = "Shows helper widget")]
    public void ShowsHelperWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget helper = new Text("Helper");

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoFormRow(
            helper: helper,
            child: new CupertinoTextField()))));

        Assert.Equal(tester.Widget<Widget>(Find.ByType<Text>()), helper);
    }

    [Fact(DisplayName = "Shows helper text above error text")]
    public void ShowsHelperTextAboveErrorText()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget helper = new Text("Helper");
        Widget error = new CupertinoActivityIndicator();

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoFormRow(
            helper: helper,
            error: error,
            child: new CupertinoTextField()))));

        Assert.True(tester.GetTopLeft(Find.ByType<CupertinoActivityIndicator>()).Dy
            > tester.GetTopLeft(Find.ByType<Text>()).Dy);
    }

    [Fact(DisplayName = "Shows helper in label color and error text in red color")]
    public void ShowsHelperInLabelColorAndErrorTextInRedColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget helper = new Text("Helper");
        Widget error = new Text("Error");

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoFormRow(
            helper: helper,
            error: error,
            child: new CupertinoTextField()))));

        DefaultTextStyle helperTextStyle = tester.Widget<DefaultTextStyle>(Find.ByType<DefaultTextStyle>().First);

        Assert.Equal(CupertinoColors.Label, helperTextStyle.Style.Color);

        DefaultTextStyle errorTextStyle = tester.Widget<DefaultTextStyle>(Find.ByType<DefaultTextStyle>().Last);

        Assert.Equal(CupertinoColors.DestructiveRed, errorTextStyle.Style.Color);
    }

    [DebugOnlyFact(DisplayName = "CupertinoFormRow adapts to CupertinoApp dark mode")]
    public void CupertinoFormRowAdaptsToCupertinoAppDarkMode()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget prefix = new Text("Prefix");
        Widget helper = new Text("Helper");

        Widget BuildFormRow(Brightness brightness)
        {
            return new CupertinoApp(
                theme: new CupertinoThemeData(brightness: brightness),
                home: new Center(child: new CupertinoFormRow(
                    prefix: prefix,
                    helper: helper,
                    child: new CupertinoTextField())));
        }

        // CupertinoFormRow with light theme.
        tester.PumpWidget(BuildFormRow(Brightness.Light));
        RenderParagraph helperParagraph = tester.RenderObject<RenderParagraph>(Find.Text("Helper"));
        Color expectedLight = CupertinoColors.Label.ResolveFrom(tester.Element(Find.ByType<CupertinoFormRow>()));
        Assert.Equal(expectedLight, helperParagraph.Text.Style!.Color);
        // Text style should not return unresolved color.
        Assert.DoesNotContain("UNRESOLVED", helperParagraph.Text.Style!.Color!.ToString()!);
        RenderParagraph prefixParagraph = tester.RenderObject<RenderParagraph>(Find.Text("Prefix"));
        Assert.Equal(expectedLight, prefixParagraph.Text.Style!.Color);
        // Text style should not return unresolved color.
        Assert.DoesNotContain("UNRESOLVED", prefixParagraph.Text.Style!.Color!.ToString()!);

        // CupertinoFormRow with light theme.
        tester.PumpWidget(BuildFormRow(Brightness.Dark));
        helperParagraph = tester.RenderObject<RenderParagraph>(Find.Text("Helper"));
        Color expectedDark = CupertinoColors.Label.ResolveFrom(tester.Element(Find.ByType<CupertinoFormRow>()));
        Assert.Equal(expectedDark, helperParagraph.Text.Style!.Color);
        // Text style should not return unresolved color.
        Assert.DoesNotContain("UNRESOLVED", helperParagraph.Text.Style!.Color!.ToString()!);
        prefixParagraph = tester.RenderObject<RenderParagraph>(Find.Text("Prefix"));
        Assert.Equal(expectedDark, prefixParagraph.Text.Style!.Color);
        // Text style should not return unresolved color.
        Assert.DoesNotContain("UNRESOLVED", prefixParagraph.Text.Style!.Color!.ToString()!);
    }

    [Fact(DisplayName = "CupertinoFormRow does not crash at zero area")]
    public void CupertinoFormRowDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new CupertinoApp(
                home: new Center(child: SizedBox.Shrink(child: new CupertinoFormRow(child: new Text("X"))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<CupertinoFormRow>()));
    }
}
