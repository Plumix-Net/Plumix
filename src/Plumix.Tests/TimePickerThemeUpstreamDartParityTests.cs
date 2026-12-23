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

// Dart parity source: material_ui/test/time_picker_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class TimePickerThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "TimePickerThemeData copyWith, ==, hashCode basics")]
    public void TimePickerThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new TimePickerThemeData().CopyWith(), new TimePickerThemeData());
        Assert.Equal(new TimePickerThemeData().CopyWith().GetHashCode(), new TimePickerThemeData().GetHashCode());
    }

    [Fact(DisplayName = "TimePickerThemeData lerp special cases")]
    public void TimePickerThemeDataLerpSpecialCases()
    {
        var data = new TimePickerThemeData();
        Assert.True(ReferenceEquals(TimePickerThemeData.Lerp(data, data, 0.5), data));
    }

    [Fact(DisplayName = "TimePickerThemeData has null fields by default")]
    public void TimePickerThemeDataHasNullFieldsByDefault()
    {
        var timePickerTheme = new TimePickerThemeData();
        Assert.Null(timePickerTheme.BackgroundColor);
        Assert.Null(timePickerTheme.CancelButtonStyle);
        Assert.Null(timePickerTheme.ConfirmButtonStyle);
        Assert.Null(timePickerTheme.DayPeriodBorderSide);
        Assert.Null(timePickerTheme.DayPeriodColor);
        Assert.Null(timePickerTheme.DayPeriodShape);
        Assert.Null(timePickerTheme.DayPeriodTextColor);
        Assert.Null(timePickerTheme.DayPeriodTextStyle);
        Assert.Null(timePickerTheme.DialBackgroundColor);
        Assert.Null(timePickerTheme.DialHandColor);
        Assert.Null(timePickerTheme.DialTextColor);
        Assert.Null(timePickerTheme.DialTextStyle);
        Assert.Null(timePickerTheme.Elevation);
        Assert.Null(timePickerTheme.EntryModeIconColor);
        Assert.Null(timePickerTheme.HelpTextStyle);
        Assert.Null(timePickerTheme.HourMinuteColor);
        Assert.Null(timePickerTheme.HourMinuteShape);
        Assert.Null(timePickerTheme.HourMinuteTextColor);
        Assert.Null(timePickerTheme.HourMinuteTextStyle);
        Assert.Null(timePickerTheme.InputDecorationTheme);
        Assert.Null(timePickerTheme.EntryModeIconColor);
        Assert.Null(timePickerTheme.Padding);
        Assert.Null(timePickerTheme.Shape);
        Assert.Null(timePickerTheme.TimeSelectorSeparatorColor);
        Assert.Null(timePickerTheme.TimeSelectorSeparatorTextStyle);
    }

    [DebugOnlyFact(DisplayName = "Default TimePickerThemeData debugFillProperties")]
    public void DefaultTimePickerThemeDataDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new TimePickerThemeData().DebugFillProperties(builder);

        List<string> description = builder.Properties
            .Where(node => !node.IsFiltered(DiagnosticLevel.Info))
            .Select(node => node.ToString())
            .ToList();

        Assert.Equal(new List<string>(), description);
    }

    [DebugOnlyFact(DisplayName = "TimePickerThemeData implements debugFillProperties")]
    public void TimePickerThemeDataImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new TimePickerThemeData(
            BackgroundColor: new Color(0xfffffff0),
            CancelButtonStyle: new ButtonStyle(
                ForegroundColor: new WidgetStatePropertyAll<Color?>(new Color(0xfffffff1))),
            ConfirmButtonStyle: new ButtonStyle(
                ForegroundColor: new WidgetStatePropertyAll<Color?>(new Color(0xfffffff2))),
            DayPeriodBorderSide: new BorderSide(color: new Color(0xfffffff3)),
            DayPeriodColor: new Color(0x00000000),
            DayPeriodShape: new RoundedRectangleBorder(side: new BorderSide(color: new Color(0xfffffff5))),
            DayPeriodTextColor: new Color(0xfffffff6),
            DayPeriodTextStyle: new TextStyle(Color: new Color(0xfffffff7)),
            DialBackgroundColor: new Color(0xfffffff8),
            DialHandColor: new Color(0xfffffff9),
            DialTextColor: new Color(0xfffffffa),
            DialTextStyle: new TextStyle(Color: new Color(0xfffffffb)),
            Elevation: 1.0,
            EntryModeIconColor: new Color(0xfffffffc),
            HelpTextStyle: new TextStyle(Color: new Color(0xfffffffd)),
            HourMinuteColor: new Color(0xfffffffe),
            HourMinuteShape: new RoundedRectangleBorder(side: new BorderSide(color: new Color(0xffffffff))),
            HourMinuteTextColor: new Color(0xfffffff0),
            HourMinuteTextStyle: new TextStyle(Color: new Color(0xfffffff1)),
            InputDecorationTheme: new InputDecorationThemeData(labelStyle: new TextStyle(Color: new Color(0xfffffff2))),
            Padding: EdgeInsets.All(1.0),
            Shape: new RoundedRectangleBorder(side: new BorderSide(color: new Color(0xfffffff3))),
            TimeSelectorSeparatorColor: new WidgetStatePropertyAll<Color?>(new Color(0xfffffff4)),
            TimeSelectorSeparatorTextStyle: new WidgetStatePropertyAll<TextStyle?>(
                new TextStyle(Color: new Color(0xfffffff5)))).DebugFillProperties(builder);

        List<string> description = builder.Properties
            .Where(node => !node.IsFiltered(DiagnosticLevel.Info))
            .Select(node => node.ToString())
            .ToList();

        Assert.Equal(
            [
                $"backgroundColor: {new Color(0xfffffff0)}",
                $"cancelButtonStyle: ButtonStyle#00000(foregroundColor: WidgetStatePropertyAll("
                    + $"{new Color(0xfffffff1)}))",
                $"confirmButtonStyle: ButtonStyle#00000(foregroundColor: WidgetStatePropertyAll("
                    + $"{new Color(0xfffffff2)}))",
                $"dayPeriodBorderSide: BorderSide(color: {new Color(0xfffffff3)})",
                $"dayPeriodColor: {new Color(0x00000000)}",
                $"dayPeriodShape: RoundedRectangleBorder(BorderSide(color: {new Color(0xfffffff5)}), "
                    + "BorderRadius.zero)",
                $"dayPeriodTextColor: {new Color(0xfffffff6)}",
                $"dayPeriodTextStyle: TextStyle(inherit: true, color: {new Color(0xfffffff7)})",
                $"dialBackgroundColor: {new Color(0xfffffff8)}",
                $"dialHandColor: {new Color(0xfffffff9)}",
                $"dialTextColor: {new Color(0xfffffffa)}",
                $"dialTextStyle: TextStyle(inherit: true, color: {new Color(0xfffffffb)})",
                "elevation: 1.0",
                $"entryModeIconColor: {new Color(0xfffffffc)}",
                $"helpTextStyle: TextStyle(inherit: true, color: {new Color(0xfffffffd)})",
                $"hourMinuteColor: {new Color(0xfffffffe)}",
                $"hourMinuteShape: RoundedRectangleBorder(BorderSide(color: {new Color(0xffffffff)}), "
                    + "BorderRadius.zero)",
                $"hourMinuteTextColor: {new Color(0xfffffff0)}",
                $"hourMinuteTextStyle: TextStyle(inherit: true, color: {new Color(0xfffffff1)})",
                $"inputDecorationTheme: InputDecorationThemeData#00000(labelStyle: TextStyle(inherit: true, "
                    + $"color: {new Color(0xfffffff2)}))",
                "padding: EdgeInsets.all(1.0)",
                $"shape: RoundedRectangleBorder(BorderSide(color: {new Color(0xfffffff3)}), BorderRadius.zero)",
                $"timeSelectorSeparatorColor: WidgetStatePropertyAll({new Color(0xfffffff4)})",
                $"timeSelectorSeparatorTextStyle: WidgetStatePropertyAll(TextStyle(inherit: true, color: "
                    + $"{new Color(0xfffffff5)}))"
            ],
            description.Select(FrameworkDartTester.IgnoringHashCodes));
    }

    [Fact(DisplayName = "Material2 - Passing no TimePickerThemeData uses defaults")]
    public void Material2PassingNoTimePickerThemeDataUsesDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var defaultTheme = new ThemeData(useMaterial3: false);
        tester.PumpWidget(new TimePickerLauncher(themeData: defaultTheme));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));

        Material.Material dialogMaterial = DialogMaterial(tester);
        Assert.Equal(defaultTheme.ColorScheme.Surface, dialogMaterial.Color);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(4.0))),
            dialogMaterial.Shape);

        RenderBox dial = DialRenderBox(tester);
        PaintAssert.Paints(
            dial,
            PaintPattern.Paints
                .Circle(color: defaultTheme.ColorScheme.OnSurface.WithOpacity(0.08))
                .Circle(color: new Color(defaultTheme.ColorScheme.Primary.Value)));

        RenderParagraph hourText = TextRenderParagraph(tester, "7");
        Assert.Equal(
            Typography.Material2014().EnglishLike.DisplayMedium!.Merge(
                Typography.Material2014().Black.DisplayMedium).CopyWith(color: defaultTheme.ColorScheme.Primary),
            hourText.Text.Style);

        RenderParagraph minuteText = TextRenderParagraph(tester, "15");
        Assert.Equal(
            Typography.Material2014().EnglishLike.DisplayMedium!.Merge(
                Typography.Material2014().Black.DisplayMedium).CopyWith(color: defaultTheme.ColorScheme.OnSurface),
            minuteText.Text.Style);

        RenderParagraph amText = TextRenderParagraph(tester, "AM");
        Assert.Equal(
            Typography.Material2014().EnglishLike.TitleMedium!.Merge(
                Typography.Material2014().Black.TitleMedium).CopyWith(color: defaultTheme.ColorScheme.Primary),
            amText.Text.Style);

        RenderParagraph pmText = TextRenderParagraph(tester, "PM");
        Assert.Equal(
            Typography.Material2014().EnglishLike.TitleMedium!.Merge(Typography.Material2014().Black.TitleMedium)
                .CopyWith(color: defaultTheme.ColorScheme.OnSurface.WithOpacity(0.6)),
            pmText.Text.Style);

        RenderParagraph helperText = TextRenderParagraph(tester, "SELECT TIME");
        Assert.Equal(
            Typography.Material2014().EnglishLike.LabelSmall!.Merge(Typography.Material2014().Black.LabelSmall),
            helperText.Text.Style);

        CustomPaint dialPaint = tester.Widget<CustomPaint>(FindDialPaint);
        var dialPainter = Assert.IsType<TimeDialPainter>(dialPaint.Painter);
        var primaryLabels = dialPainter.PrimaryLabels;
        Assert.Equal(
            Typography.Material2014().EnglishLike.BodyLarge!.Merge(
                Typography.Material2014().Black.BodyLarge).CopyWith(color: defaultTheme.ColorScheme.OnSurface),
            primaryLabels[0].Painter.Text!.Style);
        var selectedLabels = dialPainter.SelectedLabels;
        Assert.Equal(
            Typography.Material2014().EnglishLike.BodyLarge!.Merge(
                Typography.Material2014().White.BodyLarge).CopyWith(color: defaultTheme.ColorScheme.OnPrimary),
            selectedLabels[0].Painter.Text!.Style);

        Material.Material hourMaterial = TextMaterial(tester, "7");
        Assert.Equal(defaultTheme.ColorScheme.Primary.WithOpacity(0.12), hourMaterial.Color);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(4.0))),
            hourMaterial.Shape);

        Material.Material minuteMaterial = TextMaterial(tester, "15");
        Assert.Equal(defaultTheme.ColorScheme.OnSurface.WithOpacity(0.12), minuteMaterial.Color);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(4.0))),
            minuteMaterial.Shape);

        Material.Material amMaterial = TextMaterial(tester, "AM");
        Assert.Equal(defaultTheme.ColorScheme.Primary.WithOpacity(0.12), amMaterial.Color);

        Material.Material pmMaterial = TextMaterial(tester, "PM");
        Assert.Equal(MaterialColors.Transparent, pmMaterial.Color);

        Color expectedBorderColor = Color.AlphaBlend(
            defaultTheme.ColorScheme.OnSurface.WithOpacity(0.38),
            defaultTheme.ColorScheme.Surface);

        var expectedAmShape = new RoundedRectangleBorder(
            side: new BorderSide(color: expectedBorderColor),
            borderRadius: BorderRadius.Only(topLeft: Radius.Circular(4.0), bottomLeft: Radius.Circular(4.0)));
        Assert.Equal(expectedAmShape, amMaterial.Shape);

        var expectedPmShape = new RoundedRectangleBorder(
            side: new BorderSide(color: expectedBorderColor),
            borderRadius: BorderRadius.Only(topRight: Radius.Circular(4.0), bottomRight: Radius.Circular(4.0)));
        Assert.Equal(expectedPmShape, pmMaterial.Shape);

        Finds.Nothing(Find.Descendant(
            of: Find.ByType<DayPeriodControl>(),
            matching: Find.ByType<Container>()));

        IconButton entryModeIconButton = EntryModeIconButton(tester);
        Assert.Equal(defaultTheme.ColorScheme.OnSurface.WithOpacity(0.6), entryModeIconButton.Color);

        ButtonStyle cancelButtonStyle = ActionButtonStyle(tester, "CANCEL");
        Assert.Equal(
            FrameworkDartTester.IgnoringHashCodes(TextButton.StyleFrom().ToString()),
            FrameworkDartTester.IgnoringHashCodes(cancelButtonStyle.ToString()));

        ButtonStyle confirmButtonStyle = ActionButtonStyle(tester, "OK");
        Assert.Equal(
            FrameworkDartTester.IgnoringHashCodes(TextButton.StyleFrom().ToString()),
            FrameworkDartTester.IgnoringHashCodes(confirmButtonStyle.ToString()));
    }

    [Fact(DisplayName = "Material2 - Passing no TimePickerThemeData uses defaults - input mode")]
    public void Material2PassingNoTimePickerThemeDataUsesDefaultsInputMode()
    {
        using FrameworkDartTester tester = CreateTester();
        var defaultTheme = new ThemeData(useMaterial3: false);
        tester.PumpWidget(new TimePickerLauncher(themeData: defaultTheme, entryMode: TimePickerEntryMode.Input));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));

        InputDecoration hourDecoration = TextField(tester, "7").Decoration!;
        Assert.True(hourDecoration.Filled);
        Assert.Equal(
            WidgetStateColor.ResolveWith(_ => defaultTheme.ColorScheme.OnSurface.WithOpacity(0.12)),
            hourDecoration.FillColor);
        Assert.Equal(
            new OutlineInputBorder(borderSide: new BorderSide(color: MaterialColors.Transparent)),
            hourDecoration.EnabledBorder);
        Assert.Equal(
            new OutlineInputBorder(borderSide: new BorderSide(color: defaultTheme.ColorScheme.Error, width: 2)),
            hourDecoration.ErrorBorder);
        Assert.Equal(
            new OutlineInputBorder(borderSide: new BorderSide(color: defaultTheme.ColorScheme.Primary, width: 2)),
            hourDecoration.FocusedBorder);
        Assert.Equal(
            new OutlineInputBorder(borderSide: new BorderSide(color: defaultTheme.ColorScheme.Error, width: 2)),
            hourDecoration.FocusedErrorBorder);
        Assert.Equal(
            Typography.Material2014().EnglishLike.DisplayMedium!.Merge(
                defaultTheme.TextTheme.DisplayMedium!.CopyWith(
                    color: defaultTheme.ColorScheme.OnSurface.WithOpacity(0.36))),
            hourDecoration.HintStyle);

        ButtonStyle cancelButtonStyle = ActionButtonStyle(tester, "CANCEL");
        Assert.Equal(
            FrameworkDartTester.IgnoringHashCodes(TextButton.StyleFrom().ToString()),
            FrameworkDartTester.IgnoringHashCodes(cancelButtonStyle.ToString()));

        ButtonStyle confirmButtonStyle = ActionButtonStyle(tester, "OK");
        Assert.Equal(
            FrameworkDartTester.IgnoringHashCodes(TextButton.StyleFrom().ToString()),
            FrameworkDartTester.IgnoringHashCodes(confirmButtonStyle.ToString()));
    }

    [Fact(DisplayName = "Material3 - Passing no TimePickerThemeData uses defaults - input mode")]
    public void Material3PassingNoTimePickerThemeDataUsesDefaultsInputMode()
    {
        using FrameworkDartTester tester = CreateTester();
        var defaultTheme = new ThemeData();
        tester.PumpWidget(new TimePickerLauncher(themeData: defaultTheme, entryMode: TimePickerEntryMode.Input));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));

        TextStyle hourTextStyle = TextField(tester, "7").Style!;
        Assert.Equal(
            Typography.Material2021().EnglishLike.DisplayMedium!.Merge(Typography.Material2021(
                ).Black.DisplayMedium).CopyWith(
                color: defaultTheme.ColorScheme.OnSurface,
                decorationColor: defaultTheme.ColorScheme.OnSurface),
            hourTextStyle);

        TextStyle minuteTextStyle = TextField(tester, "15").Style!;
        Assert.Equal(
            Typography.Material2021().EnglishLike.DisplayMedium!.Merge(Typography.Material2021(
                ).Black.DisplayMedium).CopyWith(
                color: defaultTheme.ColorScheme.OnSurface,
                decorationColor: defaultTheme.ColorScheme.OnSurface),
            minuteTextStyle);

        InputDecoration hourDecoration = TextField(tester, "7").Decoration!;
        Assert.True(hourDecoration.Filled);
        Assert.Equal(defaultTheme.ColorScheme.SurfaceContainerHighest, hourDecoration.FillColor);
        Assert.Equal(
            new OutlineInputBorder(
                borderRadius: BorderRadius.All(Radius.Circular(8.0)),
                borderSide: new BorderSide(color: MaterialColors.Transparent)),
            hourDecoration.EnabledBorder);
        Assert.Equal(
            new OutlineInputBorder(
                borderRadius: BorderRadius.All(Radius.Circular(8.0)),
                borderSide: new BorderSide(color: defaultTheme.ColorScheme.Error, width: 2.0)),
            hourDecoration.ErrorBorder);
        Assert.Equal(
            new OutlineInputBorder(
                borderRadius: BorderRadius.All(Radius.Circular(8.0)),
                borderSide: new BorderSide(color: defaultTheme.ColorScheme.Primary, width: 2.0)),
            hourDecoration.FocusedBorder);
        Assert.Equal(
            new OutlineInputBorder(
                borderRadius: BorderRadius.All(Radius.Circular(8.0)),
                borderSide: new BorderSide(color: defaultTheme.ColorScheme.Error, width: 2.0)),
            hourDecoration.FocusedErrorBorder);
        Assert.Equal(
            new TextStyle(Color: defaultTheme.ColorScheme.OnSurface.WithOpacity(0.36)),
            hourDecoration.HintStyle);

        ButtonStyle cancelButtonStyle = ActionButtonStyle(tester, "Cancel");
        Assert.Equal(
            FrameworkDartTester.IgnoringHashCodes(TextButton.StyleFrom().ToString()),
            FrameworkDartTester.IgnoringHashCodes(cancelButtonStyle.ToString()));

        ButtonStyle confirmButtonStyle = ActionButtonStyle(tester, "OK");
        Assert.Equal(
            FrameworkDartTester.IgnoringHashCodes(TextButton.StyleFrom().ToString()),
            FrameworkDartTester.IgnoringHashCodes(confirmButtonStyle.ToString()));
    }

    [Fact(DisplayName = "Material2 - Time picker uses values from TimePickerThemeData")]
    public void Material2TimePickerUsesValuesFromTimePickerThemeData()
    {
        using FrameworkDartTester tester = CreateTester();
        TimePickerThemeData timePickerTheme = TimePickerTheme();
        var theme = new ThemeData(timePickerTheme: timePickerTheme, useMaterial3: false);
        tester.PumpWidget(new TimePickerLauncher(themeData: theme));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));

        Material.Material dialogMaterial = DialogMaterial(tester);
        Assert.Equal(timePickerTheme.BackgroundColor, dialogMaterial.Color);
        Assert.Equal(timePickerTheme.Shape, dialogMaterial.Shape);

        RenderBox dial = DialRenderBox(tester);
        PaintAssert.Paints(
            dial,
            PaintPattern.Paints
                .Circle(color: new Color(timePickerTheme.DialBackgroundColor!.Value))
                .Circle(color: new Color(timePickerTheme.DialHandColor!.Value)));

        RenderParagraph hourText = TextRenderParagraph(tester, "7");
        Assert.Equal(
            Typography.Material2014().EnglishLike.BodyMedium!.Merge(
                Typography.Material2014().Black.BodyMedium).Merge(
                    timePickerTheme.HourMinuteTextStyle).CopyWith(color: SelectedColor),
            hourText.Text.Style);

        RenderParagraph minuteText = TextRenderParagraph(tester, "15");
        Assert.Equal(
            Typography.Material2014().EnglishLike.BodyMedium!.Merge(
                Typography.Material2014().Black.BodyMedium).Merge(
                    timePickerTheme.HourMinuteTextStyle).CopyWith(color: UnselectedColor),
            minuteText.Text.Style);

        RenderParagraph amText = TextRenderParagraph(tester, "AM");
        Assert.Equal(
            Typography.Material2014().EnglishLike.TitleMedium!.Merge(
                Typography.Material2014().Black.TitleMedium).Merge(
                    timePickerTheme.DayPeriodTextStyle).CopyWith(color: SelectedColor),
            amText.Text.Style);

        RenderParagraph pmText = TextRenderParagraph(tester, "PM");
        Assert.Equal(
            Typography.Material2014().EnglishLike.TitleMedium!.Merge(
                Typography.Material2014().Black.TitleMedium).Merge(
                    timePickerTheme.DayPeriodTextStyle).CopyWith(color: UnselectedColor),
            pmText.Text.Style);

        RenderParagraph helperText = TextRenderParagraph(tester, "SELECT TIME");
        Assert.Equal(
            Typography.Material2014().EnglishLike.BodyMedium!.Merge(
                Typography.Material2014().Black.BodyMedium).Merge(timePickerTheme.HelpTextStyle),
            helperText.Text.Style);

        CustomPaint dialPaint = tester.Widget<CustomPaint>(FindDialPaint);
        var dialPainter = Assert.IsType<TimeDialPainter>(dialPaint.Painter);
        var primaryLabels = dialPainter.PrimaryLabels;
        Assert.Equal(
            Typography.Material2014().EnglishLike.BodyLarge!.Merge(
                Typography.Material2014().Black.BodyLarge).CopyWith(color: UnselectedColor),
            primaryLabels[0].Painter.Text!.Style);
        var selectedLabels = dialPainter.SelectedLabels;
        Assert.Equal(
            Typography.Material2014().EnglishLike.BodyLarge!.Merge(
                Typography.Material2014().White.BodyLarge).CopyWith(color: SelectedColor),
            selectedLabels[0].Painter.Text!.Style);

        Material.Material hourMaterial = TextMaterial(tester, "7");
        Assert.Equal(SelectedColor, hourMaterial.Color);
        Assert.Equal(timePickerTheme.HourMinuteShape, hourMaterial.Shape);

        Material.Material minuteMaterial = TextMaterial(tester, "15");
        Assert.Equal(UnselectedColor, minuteMaterial.Color);
        Assert.Equal(timePickerTheme.HourMinuteShape, minuteMaterial.Shape);

        Material.Material amMaterial = TextMaterial(tester, "AM");
        Assert.Equal(SelectedColor, amMaterial.Color);

        Material.Material pmMaterial = TextMaterial(tester, "PM");
        Assert.Equal(UnselectedColor, pmMaterial.Color);

        var dayPeriodShape = ((RoundedRectangleBorder)timePickerTheme.DayPeriodShape!);
        var borderRadius = (BorderRadius)dayPeriodShape.BorderRadius.Resolve(TextDirection.Ltr);

        RoundedRectangleBorder expectedAmShape = dayPeriodShape.CopyWith(
            side: timePickerTheme.DayPeriodBorderSide,
            borderRadius: BorderRadius.Only(topLeft: borderRadius.TopLeft, bottomLeft: borderRadius.TopRight));
        Assert.Equal(expectedAmShape, amMaterial.Shape);

        RoundedRectangleBorder expectedPmShape = dayPeriodShape.CopyWith(
            side: timePickerTheme.DayPeriodBorderSide,
            borderRadius: BorderRadius.Only(topRight: borderRadius.TopLeft, bottomRight: borderRadius.TopRight));
        Assert.Equal(expectedPmShape, pmMaterial.Shape);

        Finds.Nothing(Find.Descendant(
            of: Find.ByType<DayPeriodControl>(),
            matching: Find.ByType<Container>()));

        IconButton entryModeIconButton = EntryModeIconButton(tester);
        Assert.Equal(timePickerTheme.EntryModeIconColor, entryModeIconButton.Color);

        ButtonStyle cancelButtonStyle = ActionButtonStyle(tester, "CANCEL");
        Assert.Equal(
            FrameworkDartTester.IgnoringHashCodes(timePickerTheme.CancelButtonStyle!.ToString()),
            FrameworkDartTester.IgnoringHashCodes(cancelButtonStyle.ToString()));

        ButtonStyle confirmButtonStyle = ActionButtonStyle(tester, "OK");
        Assert.Equal(
            FrameworkDartTester.IgnoringHashCodes(timePickerTheme.ConfirmButtonStyle!.ToString()),
            FrameworkDartTester.IgnoringHashCodes(confirmButtonStyle.ToString()));
    }

    [Fact(DisplayName =
        "Time picker uses values from TimePickerThemeData when TimePickerThemeData.inputDecorationTheme is "
        + "provided - input mode")]
    public void TimePickerUsesValuesFromTimePickerThemeDataWhenTimePickerThemeDataInputDecorationThemeIsPr()
    {
        using FrameworkDartTester tester = CreateTester();
        TimePickerThemeData timePickerTheme = TimePickerTheme(includeInputDecoration: true);
        var theme = new ThemeData(timePickerTheme: timePickerTheme);
        tester.PumpWidget(new TimePickerLauncher(themeData: theme, entryMode: TimePickerEntryMode.Input));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));

        InputDecoration hourDecoration = TextField(tester, "7").Decoration!;
        Assert.Equal(timePickerTheme.InputDecorationTheme!.Filled, hourDecoration.Filled);
        Assert.Equal(timePickerTheme.InputDecorationTheme!.FillColor, hourDecoration.FillColor);
        Assert.Equal(timePickerTheme.InputDecorationTheme!.EnabledBorder, hourDecoration.EnabledBorder);
        Assert.Equal(timePickerTheme.InputDecorationTheme!.ErrorBorder, hourDecoration.ErrorBorder);
        Assert.Equal(timePickerTheme.InputDecorationTheme!.FocusedBorder, hourDecoration.FocusedBorder);
        Assert.Equal(timePickerTheme.InputDecorationTheme!.FocusedErrorBorder, hourDecoration.FocusedErrorBorder);
        Assert.Equal(timePickerTheme.InputDecorationTheme!.HintStyle, hourDecoration.HintStyle);
    }

    [Fact(DisplayName =
        "Time picker uses values from TimePickerThemeData when TimePickerThemeData.inputDecorationTheme is not "
        + "provided - input mode")]
    public void TimePickerUsesValuesFromTimePickerThemeDataWhenTimePickerThemeDataInputDecorationThemeIsNo()
    {
        using FrameworkDartTester tester = CreateTester();
        TimePickerThemeData timePickerTheme = TimePickerTheme();
        var theme = new ThemeData(timePickerTheme: timePickerTheme);
        tester.PumpWidget(new TimePickerLauncher(themeData: theme, entryMode: TimePickerEntryMode.Input));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));

        InputDecoration hourDecoration = TextField(tester, "7").Decoration!;
        Assert.Equal(timePickerTheme.HourMinuteColor?.Value, hourDecoration.FillColor?.Value);
    }

    [Fact(DisplayName = "Time picker dayPeriodColor does the right thing with non-WidgetStateColor")]
    public void TimePickerDayPeriodColorDoesTheRightThingWithNonWidgetStateColor()
    {
        using FrameworkDartTester tester = CreateTester();
        TimePickerThemeData timePickerTheme = TimePickerTheme().CopyWith(dayPeriodColor: MaterialColors.Red);
        var theme = new ThemeData(timePickerTheme: timePickerTheme);
        tester.PumpWidget(new TimePickerLauncher(themeData: theme, entryMode: TimePickerEntryMode.Input));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));

        Material.Material amMaterial = TextMaterial(tester, "AM");
        Assert.Equal(MaterialColors.Red, amMaterial.Color);

        Material.Material pmMaterial = TextMaterial(tester, "PM");
        Assert.Equal(MaterialColors.Transparent, pmMaterial.Color);
    }

    [Fact(DisplayName = "Time picker dayPeriodColor does the right thing with WidgetStateColor")]
    public void TimePickerDayPeriodColorDoesTheRightThingWithWidgetStateColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var testColor = WidgetStateColor.ResolveWith(states =>
        {
            if (states.Contains(WidgetState.Selected))
            {
                return MaterialColors.Green;
            }
            return MaterialColors.Blue;
        });

        TimePickerThemeData timePickerTheme = TimePickerTheme().CopyWith(dayPeriodColor: testColor);
        var theme = new ThemeData(timePickerTheme: timePickerTheme);
        tester.PumpWidget(new TimePickerLauncher(themeData: theme, entryMode: TimePickerEntryMode.Input));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));

        Material.Material amMaterial = TextMaterial(tester, "AM");
        Assert.Equal(MaterialColors.Green, amMaterial.Color);

        Material.Material pmMaterial = TextMaterial(tester, "PM");
        Assert.Equal(MaterialColors.Blue, pmMaterial.Color);
    }

    [Fact(DisplayName = "Time selector separator color uses the timeSelectorSeparatorColor value")]
    public void TimeSelectorSeparatorColorUsesTheTimeSelectorSeparatorColorValue()
    {
        using FrameworkDartTester tester = CreateTester();
        TimePickerThemeData timePickerTheme = TimePickerTheme().CopyWith(
            timeSelectorSeparatorColor: new WidgetStatePropertyAll<Color?>(new Color(0xff00ff00)));
        var theme = new ThemeData(timePickerTheme: timePickerTheme);
        tester.PumpWidget(new TimePickerLauncher(themeData: theme, entryMode: TimePickerEntryMode.Input));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Text(":"));
        Assert.Equal(new Color(0xff00ff00), paragraph.Text.Style!.Color);
    }

    [Fact(DisplayName = "Time selector separator text style uses the timeSelectorSeparatorTextStyle value")]
    public void TimeSelectorSeparatorTextStyleUsesTheTimeSelectorSeparatorTextStyleValue()
    {
        using FrameworkDartTester tester = CreateTester();
        TimePickerThemeData timePickerTheme = TimePickerTheme().CopyWith(
            timeSelectorSeparatorTextStyle: new WidgetStatePropertyAll<TextStyle?>(new TextStyle(
            FontSize: 35.0,
            FontStyle: FontStyle.Italic)));
        var theme = new ThemeData(timePickerTheme: timePickerTheme);
        tester.PumpWidget(new TimePickerLauncher(themeData: theme, entryMode: TimePickerEntryMode.Input));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Text(":"));
        Assert.Equal(35.0, paragraph.Text.Style!.FontSize);
        Assert.Equal(FontStyle.Italic, paragraph.Text.Style!.FontStyle);
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/153549.
    [Fact(DisplayName = "Time picker hour minute does not resize on error")]
    public void TimePickerHourMinuteDoesNotResizeOnError()
    {
        using FrameworkDartTester tester = CreateTester();
        TimePickerThemeData timePickerTheme = TimePickerTheme(includeInputDecoration: true);
        var theme = new ThemeData(timePickerTheme: timePickerTheme);
        tester.PumpWidget(new TimePickerLauncher(themeData: theme, entryMode: TimePickerEntryMode.Input));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));

        Assert.Equal(new Size(96.0, 72.0), tester.GetSize(FindBorderPainter().First));

        // Enter invalid hour.
        tester.EnterText(Find.ByType<TextField>().First, "AB");
        tester.Tap(Find.Text("OK"));

        Assert.Equal(new Size(96.0, 72.0), tester.GetSize(FindBorderPainter().First));
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/153549.
    [Fact(DisplayName = "Material2 - Time picker hour minute does not resize on error")]
    public void Material2TimePickerHourMinuteDoesNotResizeOnError()
    {
        using FrameworkDartTester tester = CreateTester();
        TimePickerThemeData timePickerTheme = TimePickerTheme(includeInputDecoration: true);
        var theme = new ThemeData(timePickerTheme: timePickerTheme, useMaterial3: false);
        tester.PumpWidget(new TimePickerLauncher(themeData: theme, entryMode: TimePickerEntryMode.Input));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));

        Assert.Equal(new Size(96.0, 70.0), tester.GetSize(FindBorderPainter().First));

        // Enter invalid hour.
        tester.EnterText(Find.ByType<TextField>().First, "AB");
        tester.Tap(Find.Text("OK"));

        Assert.Equal(new Size(96.0, 70.0), tester.GetSize(FindBorderPainter().First));
    }

    private static readonly Color SelectedColor = MaterialColors.Green[100]!;

    private static readonly Color UnselectedColor = MaterialColors.Green[200]!;

    private static TimePickerThemeData TimePickerTheme(bool includeInputDecoration = false)
    {
        Color GetColor(IReadOnlySet<WidgetState> states)
        {
            return states.Contains(WidgetState.Selected) ? SelectedColor : UnselectedColor;
        }

        var materialStateColor = WidgetStateColor.ResolveWith(GetColor);
        return new TimePickerThemeData(
            BackgroundColor: MaterialColors.Orange,
            CancelButtonStyle: TextButton.StyleFrom(foregroundColor: MaterialColors.Red),
            ConfirmButtonStyle: TextButton.StyleFrom(foregroundColor: MaterialColors.Green),
            HourMinuteTextColor: materialStateColor,
            HourMinuteColor: materialStateColor,
            DayPeriodTextColor: materialStateColor,
            DayPeriodColor: materialStateColor,
            DialHandColor: MaterialColors.Brown,
            DialBackgroundColor: MaterialColors.PinkAccent,
            DialTextColor: materialStateColor,
            EntryModeIconColor: MaterialColors.Red,
            HourMinuteTextStyle: new TextStyle(FontSize: 8.0),
            DayPeriodTextStyle: new TextStyle(FontSize: 8.0),
            HelpTextStyle: new TextStyle(FontSize: 8.0),
            Shape: new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(16.0))),
            HourMinuteShape: new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(16.0))),
            DayPeriodShape: new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(16.0))),
            DayPeriodBorderSide: new BorderSide(color: MaterialColors.BlueAccent),
            InputDecorationTheme: includeInputDecoration
                ? new InputDecorationThemeData(
                    filled: true,
                    fillColor: MaterialColors.Purple,
                    enabledBorder: new OutlineInputBorder(borderSide: new BorderSide(color: MaterialColors.Blue)),
                    errorBorder: new OutlineInputBorder(borderSide: new BorderSide(color: MaterialColors.Green)),
                    focusedBorder: new OutlineInputBorder(borderSide: new BorderSide(color: MaterialColors.Yellow)),
                    focusedErrorBorder: new OutlineInputBorder(borderSide: new BorderSide(color: MaterialColors.Red)),
                    hintStyle: new TextStyle(FontSize: 8))
                : null);
    }

    private sealed class TimePickerLauncher : StatelessWidget
    {
        public TimePickerLauncher(
            ThemeData? themeData = null,
            TimePickerEntryMode entryMode = TimePickerEntryMode.Dial)
        {
            ThemeData = themeData;
            EntryMode = entryMode;
        }

        public ThemeData? ThemeData { get; }

        public TimePickerEntryMode EntryMode { get; }

        public override Widget Build(BuildContext context)
        {
            return new MaterialApp(
                theme: ThemeData,
                home: new Material.Material(child: new Center(child: new Builder(builder: context =>
                {
                    return new ElevatedButton(
                        child: new Text("X"),
                        onPressed: () =>
                        {
                            MaterialTimePickers.ShowTimePicker(
                                context: context,
                                initialEntryMode: EntryMode,
                                initialTime: new TimeOfDay(hour: 7, minute: 15));
                        });
                }))));
        }
    }

    private static Material.Material DialogMaterial(FrameworkDartTester tester)
    {
        return tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<Dialog>(),
            matching: Find.ByType<Material.Material>()).First);
    }

    private static Material.Material TextMaterial(FrameworkDartTester tester, string text)
    {
        return tester.Widget<Material.Material>(Find.Ancestor(
            of: Find.Text(text),
            matching: Find.ByType<Material.Material>()).First);
    }

    private static TextField TextField(FrameworkDartTester tester, string text)
    {
        return tester.Widget<TextField>(Find.Ancestor(of: Find.Text(text), matching: Find.ByType<TextField>()).First);
    }

    private static IconButton EntryModeIconButton(FrameworkDartTester tester)
    {
        return tester.Widget<IconButton>(Find.Descendant(
            of: Find.ByType<Dialog>(),
            matching: Find.ByType<IconButton>()).First);
    }

    private static RenderParagraph TextRenderParagraph(FrameworkDartTester tester, string text)
    {
        return ((RenderParagraph)tester.Element(Find.Text(text).First).RenderObject!);
    }

    private static readonly Finder FindDialPaint = Find.Descendant(
        of: Find.ByType<Dial>(),
        matching: Find.ByWidgetPredicate(w => w is CustomPaint));

    private static ButtonStyle ActionButtonStyle(FrameworkDartTester tester, string text)
    {
        return tester.Widget<TextButton>(Find.WidgetWithText<TextButton>(text)).Style!;
    }

    private static Finder FindBorderPainter()
    {
        return Find.Descendant(
            of: Find.ByType<BorderContainer>(),
            matching: Find.ByWidgetPredicate(w => w is CustomPaint));
    }

    // Dart takes the first CustomPaint of the app, which is the debug banner's and is absent in release builds.
    private static RenderBox DialRenderBox(FrameworkDartTester tester) =>
        tester.FirstRenderObject<RenderBox>(Find.Descendant(
            of: Find.ByType<Dial>(),
            matching: Find.ByType<CustomPaint>()));
}
