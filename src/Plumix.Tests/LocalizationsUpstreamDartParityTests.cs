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

// Dart parity source: material_ui/test/localizations_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class LocalizationsUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "English translations exist for all MaterialLocalizations properties")]
    public void EnglishTranslationsExistForAllMaterialLocalizationsProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        MaterialLocalizations localizations = new DefaultMaterialLocalizations();

        Assert.NotNull(localizations.OpenAppDrawerTooltip);
        Assert.NotNull(localizations.BackButtonTooltip);
        Assert.NotNull(localizations.ClearButtonTooltip);
        Assert.NotNull(localizations.CloseButtonTooltip);
        Assert.NotNull(localizations.DeleteButtonTooltip);
        Assert.NotNull(localizations.MoreButtonTooltip);
        Assert.NotNull(localizations.NextMonthTooltip);
        Assert.NotNull(localizations.PreviousMonthTooltip);
        Assert.NotNull(localizations.NextPageTooltip);
        Assert.NotNull(localizations.PreviousPageTooltip);
        Assert.NotNull(localizations.FirstPageTooltip);
        Assert.NotNull(localizations.LastPageTooltip);
        Assert.NotNull(localizations.ShowMenuTooltip);
        Assert.NotNull(localizations.LicensesPageTitle);
        Assert.NotNull(localizations.RowsPerPageTitle);
        Assert.NotNull(localizations.CancelButtonLabel);
        Assert.NotNull(localizations.CloseButtonLabel);
        Assert.NotNull(localizations.ContinueButtonLabel);
        Assert.NotNull(localizations.CopyButtonLabel);
        Assert.NotNull(localizations.CutButtonLabel);
        Assert.NotNull(localizations.ScanTextButtonLabel);
        Assert.NotNull(localizations.LookUpButtonLabel);
        Assert.NotNull(localizations.SearchWebButtonLabel);
        Assert.NotNull(localizations.ShareButtonLabel);
        Assert.NotNull(localizations.OkButtonLabel);
        Assert.NotNull(localizations.PasteButtonLabel);
        Assert.NotNull(localizations.SelectAllButtonLabel);
        Assert.NotNull(localizations.ViewLicensesButtonLabel);
        Assert.NotNull(localizations.AnteMeridiemAbbreviation);
        Assert.NotNull(localizations.PostMeridiemAbbreviation);
        Assert.NotNull(localizations.TimePickerHourModeAnnouncement);
        Assert.NotNull(localizations.TimePickerMinuteModeAnnouncement);
        Assert.NotNull(localizations.ModalBarrierDismissLabel);
        Assert.NotNull(localizations.MenuDismissLabel);
        Assert.NotNull(localizations.DrawerLabel);
        Assert.NotNull(localizations.MenuBarMenuLabel);
        Assert.NotNull(localizations.PopupMenuLabel);
        Assert.NotNull(localizations.DialogLabel);
        Assert.NotNull(localizations.AlertDialogLabel);
        Assert.NotNull(localizations.SearchFieldLabel);
        Assert.NotNull(localizations.DateSeparator);
        Assert.NotNull(localizations.DateHelpText);
        Assert.NotNull(localizations.SelectYearSemanticsLabel);
        Assert.NotNull(localizations.UnspecifiedDate);
        Assert.NotNull(localizations.UnspecifiedDateRange);
        Assert.NotNull(localizations.DateInputLabel);
        Assert.NotNull(localizations.DateRangeStartLabel);
        Assert.NotNull(localizations.DateRangeEndLabel);
        Assert.NotNull(localizations.InvalidDateFormatLabel);
        Assert.NotNull(localizations.InvalidDateRangeLabel);
        Assert.NotNull(localizations.DateOutOfRangeLabel);
        Assert.NotNull(localizations.SaveButtonLabel);
        Assert.NotNull(localizations.DatePickerHelpText);
        Assert.NotNull(localizations.DateRangePickerHelpText);
        Assert.NotNull(localizations.CalendarModeButtonLabel);
        Assert.NotNull(localizations.InputDateModeButtonLabel);
        Assert.NotNull(localizations.TimePickerDialHelpText);
        Assert.NotNull(localizations.TimePickerInputHelpText);
        Assert.NotNull(localizations.TimePickerHourLabel);
        Assert.NotNull(localizations.TimePickerMinuteLabel);
        Assert.NotNull(localizations.InvalidTimeLabel);
        Assert.NotNull(localizations.DialModeButtonLabel);
        Assert.NotNull(localizations.InputTimeModeButtonLabel);
        Assert.NotNull(localizations.SignedInLabel);
        Assert.NotNull(localizations.HideAccountsLabel);
        Assert.NotNull(localizations.ShowAccountsLabel);
        Assert.NotNull(localizations.ReorderItemToStart);
        Assert.NotNull(localizations.ReorderItemToEnd);
        Assert.NotNull(localizations.ReorderItemUp);
        Assert.NotNull(localizations.ReorderItemDown);
        Assert.NotNull(localizations.ReorderItemLeft);
        Assert.NotNull(localizations.ReorderItemRight);
        Assert.NotNull(localizations.ExpandedIconTapHint);
        Assert.NotNull(localizations.CollapsedIconTapHint);
        Assert.NotNull(localizations.ExpansionTileExpandedHint);
        Assert.NotNull(localizations.ExpansionTileCollapsedHint);
        Assert.NotNull(localizations.ExpansionTileExpandedTapHint);
        Assert.NotNull(localizations.ExpansionTileCollapsedTapHint);
        Assert.NotNull(localizations.ExpandedHint);
        Assert.NotNull(localizations.CollapsedHint);
        Assert.NotNull(localizations.KeyboardKeyAlt);
        Assert.NotNull(localizations.KeyboardKeyAltGraph);
        Assert.NotNull(localizations.KeyboardKeyBackspace);
        Assert.NotNull(localizations.KeyboardKeyCapsLock);
        Assert.NotNull(localizations.KeyboardKeyChannelDown);
        Assert.NotNull(localizations.KeyboardKeyChannelUp);
        Assert.NotNull(localizations.KeyboardKeyControl);
        Assert.NotNull(localizations.KeyboardKeyDelete);
        Assert.NotNull(localizations.KeyboardKeyEject);
        Assert.NotNull(localizations.KeyboardKeyEnd);
        Assert.NotNull(localizations.KeyboardKeyEscape);
        Assert.NotNull(localizations.KeyboardKeyFn);
        Assert.NotNull(localizations.KeyboardKeyHome);
        Assert.NotNull(localizations.KeyboardKeyInsert);
        Assert.NotNull(localizations.KeyboardKeyMeta);
        Assert.NotNull(localizations.KeyboardKeyMetaMacOs);
        Assert.NotNull(localizations.KeyboardKeyMetaWindows);
        Assert.NotNull(localizations.KeyboardKeyNumLock);
        Assert.NotNull(localizations.KeyboardKeyNumpad1);
        Assert.NotNull(localizations.KeyboardKeyNumpad2);
        Assert.NotNull(localizations.KeyboardKeyNumpad3);
        Assert.NotNull(localizations.KeyboardKeyNumpad4);
        Assert.NotNull(localizations.KeyboardKeyNumpad5);
        Assert.NotNull(localizations.KeyboardKeyNumpad6);
        Assert.NotNull(localizations.KeyboardKeyNumpad7);
        Assert.NotNull(localizations.KeyboardKeyNumpad8);
        Assert.NotNull(localizations.KeyboardKeyNumpad9);
        Assert.NotNull(localizations.KeyboardKeyNumpad0);
        Assert.NotNull(localizations.KeyboardKeyNumpadAdd);
        Assert.NotNull(localizations.KeyboardKeyNumpadComma);
        Assert.NotNull(localizations.KeyboardKeyNumpadDecimal);
        Assert.NotNull(localizations.KeyboardKeyNumpadDivide);
        Assert.NotNull(localizations.KeyboardKeyNumpadEnter);
        Assert.NotNull(localizations.KeyboardKeyNumpadEqual);
        Assert.NotNull(localizations.KeyboardKeyNumpadMultiply);
        Assert.NotNull(localizations.KeyboardKeyNumpadParenLeft);
        Assert.NotNull(localizations.KeyboardKeyNumpadParenRight);
        Assert.NotNull(localizations.KeyboardKeyNumpadSubtract);
        Assert.NotNull(localizations.KeyboardKeyPageDown);
        Assert.NotNull(localizations.KeyboardKeyPageUp);
        Assert.NotNull(localizations.KeyboardKeyPower);
        Assert.NotNull(localizations.KeyboardKeyPowerOff);
        Assert.NotNull(localizations.KeyboardKeyPrintScreen);
        Assert.NotNull(localizations.KeyboardKeyScrollLock);
        Assert.NotNull(localizations.KeyboardKeySelect);
        Assert.NotNull(localizations.KeyboardKeyShift);
        Assert.NotNull(localizations.KeyboardKeySpace);
        Assert.NotNull(localizations.CurrentDateLabel);
        Assert.NotNull(localizations.ScrimLabel);
        Assert.NotNull(localizations.BottomSheetLabel);
        Assert.NotNull(localizations.SelectedDateLabel);

        Assert.Contains("FOO", localizations.ScrimOnTapHint("FOO"));

        Assert.NotNull(localizations.AboutListTileTitle("FOO"));
        Assert.Contains("FOO", localizations.AboutListTileTitle("FOO"));

        Assert.NotNull(localizations.SelectedRowCountTitle(0));
        Assert.NotNull(localizations.SelectedRowCountTitle(1));
        Assert.NotNull(localizations.SelectedRowCountTitle(2));
        Assert.NotNull(localizations.SelectedRowCountTitle(100));
        Assert.DoesNotContain("$selectedRowCount", localizations.SelectedRowCountTitle(0));
        Assert.DoesNotContain("$selectedRowCount", localizations.SelectedRowCountTitle(1));
        Assert.DoesNotContain("$selectedRowCount", localizations.SelectedRowCountTitle(2));
        Assert.DoesNotContain("$selectedRowCount", localizations.SelectedRowCountTitle(100));

        Assert.NotNull(localizations.PageRowsInfoTitle(1, 10, 100, true));
        Assert.NotNull(localizations.PageRowsInfoTitle(1, 10, 100, false));
        Assert.DoesNotContain("$firstRow", localizations.PageRowsInfoTitle(1, 10, 100, true));
        Assert.DoesNotContain("$lastRow", localizations.PageRowsInfoTitle(1, 10, 100, true));
        Assert.DoesNotContain("$rowCount", localizations.PageRowsInfoTitle(1, 10, 100, true));
        Assert.DoesNotContain("$firstRow", localizations.PageRowsInfoTitle(1, 10, 100, false));
        Assert.DoesNotContain("$lastRow", localizations.PageRowsInfoTitle(1, 10, 100, false));
        Assert.DoesNotContain("$rowCount", localizations.PageRowsInfoTitle(1, 10, 100, false));

        Assert.NotNull(localizations.LicensesPackageDetailText(0));
        Assert.NotNull(localizations.LicensesPackageDetailText(1));
        Assert.NotNull(localizations.LicensesPackageDetailText(2));
        Assert.NotNull(localizations.LicensesPackageDetailText(100));
        Assert.DoesNotContain("$licensesCount", localizations.LicensesPackageDetailText(1));
        Assert.DoesNotContain("$licensesCount", localizations.LicensesPackageDetailText(2));
        Assert.DoesNotContain("$licensesCount", localizations.LicensesPackageDetailText(100));
    }
}
