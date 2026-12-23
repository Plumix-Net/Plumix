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

// Dart parity source: cupertino_ui/test/localizations_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoLocalizationsUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "English translations exist for all CupertinoLocalization properties")]
    public void EnglishTranslationsExistForAllCupertinoLocalizationProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        CupertinoLocalizations localizations = new DefaultCupertinoLocalizations();

        Assert.NotNull(localizations.DatePickerYear(2018));
        Assert.NotNull(localizations.DatePickerMonth(1));
        Assert.NotNull(localizations.DatePickerDayOfMonth(1));
        Assert.NotNull(localizations.DatePickerDayOfMonth(1, 1));
        Assert.NotNull(localizations.DatePickerHour(0));
        Assert.NotNull(localizations.DatePickerHourSemanticsLabel(0));
        Assert.NotNull(localizations.DatePickerMinute(0));
        Assert.NotNull(localizations.DatePickerMinuteSemanticsLabel(0));
        Assert.NotNull(localizations.DatePickerMediumDate(DateTime.Now));
        _ = localizations.DatePickerDateOrder;
        _ = localizations.DatePickerDateTimeOrder;

        Assert.NotNull(localizations.AnteMeridiemAbbreviation);
        Assert.NotNull(localizations.PostMeridiemAbbreviation);

        Assert.NotNull(localizations.TimerPickerHour(0));
        Assert.NotNull(localizations.TimerPickerMinute(0));
        Assert.NotNull(localizations.TimerPickerSecond(0));
        Assert.NotNull(localizations.TimerPickerHourLabel(0));
        Assert.NotNull(localizations.TimerPickerMinuteLabel(0));
        Assert.NotNull(localizations.TimerPickerSecondLabel(0));

        Assert.NotNull(localizations.ModalBarrierDismissLabel);
        Assert.NotNull(localizations.SearchTextFieldPlaceholderLabel);
        Assert.NotNull(localizations.NoSpellCheckReplacementsLabel);
        Assert.NotNull(localizations.ClearButtonLabel);
        Assert.NotNull(localizations.CancelButtonLabel);
        Assert.NotNull(localizations.BackButtonLabel);

        Assert.NotNull(localizations.ExpansionTileExpandedHint);
        Assert.NotNull(localizations.ExpansionTileCollapsedHint);
        Assert.NotNull(localizations.ExpansionTileExpandedTapHint);
        Assert.NotNull(localizations.ExpansionTileCollapsedTapHint);
        Assert.NotNull(localizations.ExpandedHint);
        Assert.NotNull(localizations.CollapsedHint);
    }
}
