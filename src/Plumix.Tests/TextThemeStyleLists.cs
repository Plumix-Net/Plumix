using Plumix.Material;
using Plumix.Painting;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Tests;

// Dart parity source: `_baselineStyles` and `_emphasizedStyles` of material_ui/test/text_theme_test.dart and
// material_ui/test/typography_test.dart (material_ui 1.14.0)

internal static class TextThemeStyleLists
{
    public static List<TextStyle?> Baseline(TextTheme theme) =>
    [
        theme.DisplayLarge,
        theme.DisplayMedium,
        theme.DisplaySmall,
        theme.HeadlineLarge,
        theme.HeadlineMedium,
        theme.HeadlineSmall,
        theme.TitleLarge,
        theme.TitleMedium,
        theme.TitleSmall,
        theme.BodyLarge,
        theme.BodyMedium,
        theme.BodySmall,
        theme.LabelLarge,
        theme.LabelMedium,
        theme.LabelSmall,
    ];

    public static List<TextStyle?> Emphasized(TextTheme theme) =>
    [
        theme.DisplayLargeEmphasized,
        theme.DisplayMediumEmphasized,
        theme.DisplaySmallEmphasized,
        theme.HeadlineLargeEmphasized,
        theme.HeadlineMediumEmphasized,
        theme.HeadlineSmallEmphasized,
        theme.TitleLargeEmphasized,
        theme.TitleMediumEmphasized,
        theme.TitleSmallEmphasized,
        theme.BodyLargeEmphasized,
        theme.BodyMediumEmphasized,
        theme.BodySmallEmphasized,
        theme.LabelLargeEmphasized,
        theme.LabelMediumEmphasized,
        theme.LabelSmallEmphasized,
    ];
}
