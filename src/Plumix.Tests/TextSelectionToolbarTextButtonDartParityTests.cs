using Plumix.Material;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/text_selection_toolbar_text_button_test.dart (material_ui 1.14.0)

[Collection(SchedulerTestCollection.Name)]
public sealed class TextSelectionToolbarTextButtonDartParityTests
{
    private static readonly Finder TheButton = Find.ByType<TextSelectionToolbarTextButton>();

    private static ColorScheme DefaultScheme(bool dark) => (dark ? ThemeData.Dark : ThemeData.Light).ColorScheme;

    private static ButtonStyle PumpStyle(
        FrameworkDartTester tester,
        ColorScheme colorScheme,
        TextButtonThemeData? textButtonTheme = null)
    {
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(colorScheme: colorScheme, textButtonTheme: textButtonTheme),
            home: new Scaffold(body: new Center(child: new TextSelectionToolbarTextButton(
                padding: TextSelectionToolbarTextButton.GetPadding(0, 1),
                child: new Text("button"))))));
        return tester.Widget<TextButton>(Find.ByType<TextButton>()).Style!;
    }

    [Fact]
    public void PositionInTheToolbarChangesWidth()
    {
        using var tester = new FrameworkDartTester();
        double PumpWidth(int index, int total)
        {
            tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(
                child: new TextSelectionToolbarTextButton(
                    padding: TextSelectionToolbarTextButton.GetPadding(index, total),
                    child: new Text("button"))))));
            return tester.GetSize(TheButton).Width;
        }

        double middle = PumpWidth(1, 3);
        double first = PumpWidth(0, 3);
        double last = PumpWidth(2, 3);
        double only = PumpWidth(0, 1);

        Assert.True(first > middle);
        Assert.True(last > middle);
        Assert.Equal(first, last);
        Assert.True(only > first);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ForegroundColor(bool dark)
    {
        // The foreground color is hardcoded to black or white by default, not the default value from
        // ColorScheme.OnSurface.
        using (var tester = new FrameworkDartTester())
        {
            ButtonStyle style = PumpStyle(tester, DefaultScheme(dark));
            Assert.Equal(
                dark ? new Color(0xFFFFFFFF) : new Color(0xFF000000),
                style.ForegroundColor!.Resolve(new HashSet<WidgetState>()));
        }

        using (var tester = new FrameworkDartTester())
        {
            ButtonStyle style = PumpStyle(tester, DefaultScheme(dark).CopyWith(onSurface: MaterialColors.Red));
            Assert.Equal(MaterialColors.Red, style.ForegroundColor!.Resolve(new HashSet<WidgetState>()));
        }
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void BackgroundColorIsTransparent_WhateverTheTextButtonTheme(bool dark, bool themed)
    {
        // Regression test for https://github.com/flutter/flutter/issues/133027
        using var tester = new FrameworkDartTester();
        ButtonStyle style = PumpStyle(
            tester,
            DefaultScheme(dark),
            themed
                ? new TextButtonThemeData(
                    new ButtonStyle(BackgroundColor: WidgetStateProperty<Color?>.All(MaterialColors.Blue)))
                : null);
        Assert.Equal(MaterialColors.Transparent, style.BackgroundColor!.Resolve(new HashSet<WidgetState>()));
    }

    [DebugOnlyFact]
    public void GetPadding_AssertsAnIndexInRange()
    {
        Assert.ThrowsAny<Exception>(() => TextSelectionToolbarTextButton.GetPadding(1, 1));
        Assert.ThrowsAny<Exception>(() => TextSelectionToolbarTextButton.GetPadding(0, 0));
        Assert.ThrowsAny<Exception>(() => TextSelectionToolbarTextButton.GetPadding(-1, 1));
    }

    [Fact]
    public void DoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox.Shrink(
            child: new TextSelectionToolbarTextButton(padding: EdgeInsets.All(5.0), child: new Text("X"))))));
        Assert.Equal(Size.Zero, tester.GetSize(TheButton));
    }

    // Flutter: "TextSelectionToolbarTextButton keeps Material 3 TextButton defaults when text buttons use Material 3
    // Expressive"
    [Fact]
    public void KeepsMaterial3TextButtonDefaults_WhenTextButtonsUseMaterial3Expressive()
    {
        using var tester = new FrameworkDartTester();
        Size MeasureButton(bool expressive)
        {
            tester.PumpWidget(new MaterialApp(
                theme: new ThemeData(
                    platform: TargetPlatform.MacOS,
                    visualDensity: VisualDensity.Compact,
                    textButtonTheme: new TextButtonThemeData(
                        variant: expressive ? StyleVariant.Material3Expressive : null)),
                home: new Scaffold(body: new Center(child: new TextSelectionToolbarTextButton(
                    padding: TextSelectionToolbarTextButton.GetPadding(0, 1),
                    onPressed: () => { },
                    child: new Text("Copy"))))));
            // Let the theme change animation finish.
            tester.PumpAndSettle();
            return tester.GetSize(TheButton);
        }

        Size material3 = MeasureButton(expressive: false);
        Assert.True(material3.Height < 48.0);
        Assert.Equal(material3, MeasureButton(expressive: true));
    }
}
