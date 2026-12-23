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

// Dart parity source: cupertino_ui/test/button_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoButtonUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "button is disabled if onLongPress and onPressed are both null")]
    public void ButtonIsDisabledIfOnLongPressAndOnPressedAreBothNull()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(Boilerplate(child: new CupertinoButton(
            onPressed: null,
            child: new Text("XXXX", style: TestStyle))));

        Finds.OneWidget(Find.ByType<CupertinoButton>());
        CupertinoButton button = tester.Widget<CupertinoButton>(Find.ByType<CupertinoButton>());
        Assert.False(button.Enabled);
    }

    // TODO(LongCatIsLoong): Uncomment once https://github.com/flutter/flutter/issues/44115
    // is fixed.
    [Fact(DisplayName = "Button child alignment")]
    public void ButtonChildAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new CupertinoButton(
            onPressed: () => { },
            child: new Text("button"))));

        Align align = tester.FirstWidget<Align>(Find.Ancestor(
            of: Find.Text("button"),
            matching: Find.ByType<Align>()));
        Assert.Equal(Alignment.Center, align.Alignment); // default

        tester.PumpWidget(new CupertinoApp(home: new CupertinoButton(
            alignment: Alignment.CenterLeft,
            onPressed: () => { },
            child: new Text("button"))));

        align = tester.FirstWidget<Align>(Find.Ancestor(of: Find.Text("button"), matching: Find.ByType<Align>()));
        Assert.Equal(Alignment.CenterLeft, align.Alignment);
    }

    [Fact(DisplayName = "Button size changes depending on size property")]
    public void ButtonSizeChangesDependingOnSizeProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget child = new Text("X", style: TestStyle);

        tester.PumpWidget(Boilerplate(child: new CupertinoButton(
            onPressed: null,
            sizeStyle: CupertinoButtonSize.Small,
            child: child)));
        RenderBox buttonBox = tester.RenderObject<RenderBox>(Find.ByType<CupertinoButton>());
        Assert.Equal(new Size(34.0, 28.0), buttonBox.Size);

        tester.PumpWidget(Boilerplate(child: new CupertinoButton(
            onPressed: null,
            sizeStyle: CupertinoButtonSize.Medium,
            child: child)));
        Assert.Equal(new Size(40.0, 32.0), buttonBox.Size);

        tester.PumpWidget(Boilerplate(child: new CupertinoButton(onPressed: null, child: child)));
        Assert.Equal(new Size(50.0, 44.0), buttonBox.Size);
    }

    [Fact(DisplayName = "pressedOpacity defaults to 0.1")]
    public void PressedOpacityDefaultsTo01()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(Boilerplate(child: new CupertinoButton(child: new Text("Tap me"), onPressed: () => { })));

        // Keep a "down" gesture on the button
        Offset center = tester.GetCenter(Find.ByType<CupertinoButton>());
        TestGesture gesture = tester.StartGesture(center, PointerDeviceKind.Touch);
        tester.PumpAndSettle();

        // Check opacity
        FadeTransition opacity = tester.Widget<FadeTransition>(Find.Descendant(
            of: Find.ByType<CupertinoButton>(),
            matching: Find.ByType<FadeTransition>()));
        Assert.Equal(0.4, opacity.Opacity.Value);

        // Finish gesture to release resources.
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Cupertino button is semantically a button")]
    public void CupertinoButtonIsSemanticallyAButton()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();

        tester.PumpWidget(Boilerplate(child: new Center(child: new CupertinoButton(
            onPressed: () => { },
            child: new Text("ABC")))));

        ExpectSemantics(
            tester.GetSemantics(Find.Text("ABC")),
            ContainsSemantics(
                label: "ABC",
                isButton: true,
                isFocusable: true,
                hasTapAction: true,
                hasFocusAction: true));

        handle.Dispose();
    }

    [Fact(DisplayName = "Button respects themes")]
    public void ButtonRespectsThemes()
    {
        using FrameworkDartTester tester = CreateTester();
        TextStyle textStyle = null!;

        tester.PumpWidget(new CupertinoApp(home: new CupertinoButton(
            onPressed: () => { },
            child: new Builder(builder: context =>
            {
                textStyle = DefaultTextStyle.Of(context).Style;
                return new Placeholder();
            }))));
        AssertSameColor(CupertinoColors.ActiveBlue, textStyle.Color);

        tester.PumpWidget(new CupertinoApp(home: CupertinoButton.Tinted(
            onPressed: () => { },
            child: new Builder(builder: context =>
            {
                textStyle = DefaultTextStyle.Of(context).Style;
                return new Placeholder();
            }))));
        Assert.Equal(CupertinoColors.ActiveBlue, textStyle.Color);
        var decoration = (ShapeDecoration)tester.Widget<DecoratedBox>(Find.Descendant(
            of: Find.ByType<CupertinoButton>(),
            matching: Find.ByType<DecoratedBox>())).Decoration;
        AssertSameColor(CupertinoColors.ActiveBlue.WithOpacity(0.18), decoration.Color);

        tester.PumpWidget(new CupertinoApp(home: CupertinoButton.Filled(
            onPressed: () => { },
            child: new Builder(builder: context =>
            {
                textStyle = DefaultTextStyle.Of(context).Style;
                return new Placeholder();
            }))));
        AssertSameColor(CupertinoColors.White, textStyle.Color);
        decoration = (ShapeDecoration)tester.Widget<DecoratedBox>(Find.Descendant(
            of: Find.ByType<CupertinoButton>(),
            matching: Find.ByType<DecoratedBox>())).Decoration;
        AssertSameColor(CupertinoColors.ActiveBlue, decoration.Color);

        tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(brightness: Brightness.Dark),
            home: new CupertinoButton(
                onPressed: () => { },
                child: new Builder(builder: context =>
                {
                    textStyle = DefaultTextStyle.Of(context).Style;
                    return new Placeholder();
                }))));
        AssertSameColor(CupertinoColors.SystemBlue.DarkColor, textStyle.Color);

        tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(brightness: Brightness.Dark),
            home: CupertinoButton.Tinted(
                onPressed: () => { },
                child: new Builder(builder: context =>
                {
                    textStyle = DefaultTextStyle.Of(context).Style;
                    return new Placeholder();
                }))));
        AssertSameColor(CupertinoColors.SystemBlue.DarkColor, textStyle.Color);
        decoration = (ShapeDecoration)tester.Widget<DecoratedBox>(Find.Descendant(
            of: Find.ByType<CupertinoButton>(),
            matching: Find.ByType<DecoratedBox>())).Decoration;
        AssertSameColor(CupertinoColors.ActiveBlue.DarkColor.WithOpacity(0.26), decoration.Color);

        tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(brightness: Brightness.Dark),
            home: CupertinoButton.Filled(
                onPressed: () => { },
                child: new Builder(builder: context =>
                {
                    textStyle = DefaultTextStyle.Of(context).Style;
                    return new Placeholder();
                }))));
        AssertSameColor(CupertinoColors.White, textStyle.Color);
        decoration = (ShapeDecoration)tester.Widget<DecoratedBox>(Find.Descendant(
            of: Find.ByType<CupertinoButton>(),
            matching: Find.ByType<DecoratedBox>())).Decoration;
        AssertSameColor(CupertinoColors.SystemBlue.DarkColor, decoration.Color);

        tester.PumpWidget(new CupertinoApp(home: CupertinoButton.Filled(
            color: CupertinoColors.SystemRed,
            onPressed: () => { },
            child: new Builder(builder: context =>
            {
                textStyle = DefaultTextStyle.Of(context).Style;
                return new Placeholder();
            }))));

        decoration = (ShapeDecoration)tester.Widget<DecoratedBox>(Find.Descendant(
            of: Find.ByType<CupertinoButton>(),
            matching: Find.ByType<DecoratedBox>())).Decoration;
        AssertSameColor(CupertinoColors.SystemRed, decoration.Color);
    }

    [Fact(DisplayName = "All CupertinoButton const maps keys' match the available style sizes")]
    public void AllCupertinoButtonConstMapsKeysMatchTheAvailableStyleSizes()
    {
        using FrameworkDartTester tester = CreateTester();
        foreach (CupertinoButtonSize size in Enum.GetValues<CupertinoButtonSize>())
        {
            Assert.True(CupertinoConstants.CupertinoButtonPadding.ContainsKey(size));
            Assert.True(CupertinoConstants.CupertinoButtonSizeBorderRadius.ContainsKey(size));
            Assert.True(CupertinoConstants.CupertinoButtonMinSize.ContainsKey(size));
        }
    }

    [Fact(DisplayName = "IconThemeData falls back to default value when the TextStyle has a null size")]
    public void IconThemeDataFallsBackToDefaultValueWhenTheTextStyleHasANullSize()
    {
        using FrameworkDartTester tester = CreateTester();
        var defaultIconTheme = new IconThemeData(Size: CupertinoConstants.CupertinoButtonDefaultIconSize);

        IconThemeData? actualIconTheme = null;

        // Large size.
        tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(textTheme: new CupertinoTextThemeData(actionTextStyle: new TextStyle())),
            home: new Center(child: new CupertinoButton(
                onPressed: () => { },
                child: new Builder(builder: context =>
                {
                    actualIconTheme = IconTheme.Of(context);

                    return new Placeholder();
                })))));
        Assert.Equal(defaultIconTheme.Size, actualIconTheme?.Size);

        // Small size.
        tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(textTheme: new CupertinoTextThemeData(actionSmallTextStyle: new TextStyle())),
            home: new Center(child: new CupertinoButton(
                onPressed: () => { },
                child: new Builder(builder: context =>
                {
                    actualIconTheme = IconTheme.Of(context);

                    return new Placeholder();
                })))));
    }

    [Fact(DisplayName = "CupertinoButton foregroundColor applies to its text")]
    public void CupertinoButtonForegroundColorAppliesToItsText()
    {
        using FrameworkDartTester tester = CreateTester();
        var customForegroundColor = new Color(0xFF5500FF);

        tester.PumpWidget(Boilerplate(child: new CupertinoButton(
            onPressed: () => { },
            foregroundColor: customForegroundColor,
            child: new Text("Button"))));

        // Check that the text has the custom foreground color
        RichText text = tester.Widget<RichText>(Find.Descendant(
            of: Find.ByType<CupertinoButton>(),
            matching: Find.ByType<RichText>()));
        Assert.Equal(customForegroundColor, text.Text.Style?.Color);
    }

    [Fact(DisplayName = "CupertinoButton foregroundColor applies to its icon")]
    public void CupertinoButtonForegroundColorAppliesToItsIcon()
    {
        using FrameworkDartTester tester = CreateTester();
        var customForegroundColor = new Color(0xFF5500FF);

        tester.PumpWidget(Boilerplate(child: new CupertinoButton(
            onPressed: () => { },
            foregroundColor: customForegroundColor,
            child: new Icon(new IconData(0xE000)))));

        // Check that the icon has the custom foreground color
        IconTheme iconTheme = tester.Widget<IconTheme>(Find.Descendant(
            of: Find.ByType<CupertinoButton>(),
            matching: Find.ByType<IconTheme>()));
        Assert.Equal(customForegroundColor, iconTheme.Data.Color);
    }

    [Fact(DisplayName = "CupertinoButton uses the theme's primaryColor when foregroundColor is not specified")]
    public void CupertinoButtonUsesTheThemeSPrimaryColorWhenForegroundColorIsNotSpecified()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoButton(
            onPressed: () => { },
            child: new Text("Button")))));

        // The default color should be the primary color from the theme
        BuildContext context = tester.Element(Find.Text("Button"));
        Color primaryColor = CupertinoTheme.Of(context).PrimaryColor;

        RichText text = tester.Widget<RichText>(Find.ByType<RichText>());
        Assert.Equal(primaryColor, text.Text.Style?.Color);
    }

    [Fact(DisplayName = "CupertinoButton.filled foregroundColor applies to its text")]
    public void CupertinoButtonFilledForegroundColorAppliesToItsText()
    {
        using FrameworkDartTester tester = CreateTester();
        var customForegroundColor = new Color(0xFF5500FF);

        tester.PumpWidget(Boilerplate(child: CupertinoButton.Filled(
            onPressed: () => { },
            foregroundColor: customForegroundColor,
            child: new Text("Button"))));

        // Check that the text has the custom foreground color
        RichText text = tester.Widget<RichText>(Find.Descendant(
            of: Find.ByType<CupertinoButton>(),
            matching: Find.ByType<RichText>()));
        Assert.Equal(customForegroundColor, text.Text.Style?.Color);
    }

    [Fact(DisplayName = "CupertinoButton foregroundColor applies to its text when disabled")]
    public void CupertinoButtonForegroundColorAppliesToItsTextWhenDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        var customForegroundColor = new Color(0xFF5500FF);

        tester.PumpWidget(Boilerplate(child: new CupertinoButton(
            onPressed: null,
            foregroundColor: customForegroundColor,
            child: new Text("Button"))));

        // Check that the text has the custom foreground color even when disabled
        RichText text = tester.Widget<RichText>(Find.Descendant(
            of: Find.ByType<CupertinoButton>(),
            matching: Find.ByType<RichText>()));
        Assert.Equal(customForegroundColor, text.Text.Style?.Color);
    }

    [Fact(DisplayName = "CupertinoButton does not crash at zero area")]
    public void CupertinoButtonDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: SizedBox.Shrink(child: new CupertinoButton(
            child: new Text("X"),
            onPressed: () => { })))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<CupertinoButton>()));
    }

    private static readonly TextStyle TestStyle = new(FontSize: 10.0, LetterSpacing: 0.0);

    private static Widget Boilerplate(Widget child)
    {
        return new Directionality(textDirection: TextDirection.Ltr, child: new Center(child: child));
    }
}
