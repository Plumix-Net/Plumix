using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/app_title_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class AppTitleUpstreamDartParityTests
{
    private static readonly Color KTitleColor = new Color(0xFF333333);

    private const string KTitleString = "Hello World";

    [Fact(DisplayName = "Specified title and color are used to build a Title")]
    public void SpecifiedTitleAndColorAreUsedToBuildATitle()
    {
        using var tester = new FrameworkDartTester();
        PumpApp(tester);
        Assert.Equal(KTitleString, tester.Widget<Title>(Find.ByType<Title>()).TitleText);
        Assert.Equal(KTitleColor, tester.Widget<Title>(Find.ByType<Title>()).Color);
    }

    [Fact(DisplayName = "Specified color is made opaque for Title")]
    public void SpecifiedColorIsMadeOpaqueForTitle()
    {
        using var tester = new FrameworkDartTester();
        // The Title widget can only handle fully opaque colors, the WidgetApp should
        // ensure it only uses a fully opaque version of its color for the title.
        var transparentBlue = new Color(0xDD0000ff);
        var opaqueBlue = new Color(0xFF0000ff);
        PumpApp(tester, color: transparentBlue);
        Assert.Equal(opaqueBlue, tester.Widget<Title>(Find.ByType<Title>()).Color);
    }

    [Fact(DisplayName = "onGenerateTitle handles changing locales")]
    public void OnGenerateTitleHandlesChangingLocales()
    {
        using var tester = new FrameworkDartTester();
        string GenerateTitle(BuildContext context)
        {
            return Localizations.LocaleOf(context).ToString()!;
        }

        PumpApp(tester, onGenerateTitle: GenerateTitle);
        Assert.Equal("en_US", tester.Widget<Title>(Find.ByType<Title>()).TitleText);
        Assert.Equal(KTitleColor, tester.Widget<Title>(Find.ByType<Title>()).Color);

        tester.Binding.SetLocale("en", "GB");
        tester.Pump();
        Assert.Equal("en_GB", tester.Widget<Title>(Find.ByType<Title>()).TitleText);
        Assert.Equal(KTitleColor, tester.Widget<Title>(Find.ByType<Title>()).Color);

        // Not a supported locale, so we switch to supportedLocales[0], en_US
        tester.Binding.SetLocale("fr", "CA");
        tester.Pump();
        Assert.Equal("en_US", tester.Widget<Title>(Find.ByType<Title>()).TitleText);
        Assert.Equal(KTitleColor, tester.Widget<Title>(Find.ByType<Title>()).Color);
    }

    private static void PumpApp(
        FrameworkDartTester tester,
        GenerateAppTitle? onGenerateTitle = null,
        Color? color = null)
    {
        tester.PumpWidget(new WidgetsApp(
            supportedLocales: [new Locale("en", "US"), new Locale("en", "GB")],
            title: KTitleString,
            color: color ?? KTitleColor,
            onGenerateTitle: onGenerateTitle,
            onGenerateRoute: settings => new PageRouteBuilder(
                pageBuilder: (context, animation, secondaryAnimation) => new Container())));
    }
}
