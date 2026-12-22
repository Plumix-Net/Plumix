using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using MaterialWidget = Plumix.Material.Material;

namespace Plumix.Tests;

// Dart parity source: material_ui/lib/src/input_decorator.dart
// Mirrors material-ui-src/test/input_decorator_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class InputDecoratorSupportingTextDartParityTests : IDisposable
{
    public InputDecoratorSupportingTextDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
        // flutter_test: defaultTargetPlatform == android.
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.Android;
    }

    public void Dispose()
    {
        PlatformDefaults.DebugTargetPlatformOverride = null;
        FocusManager.Instance.ResetForTests();
    }

    private static FrameworkDartTester CreateTester() =>
        new(fakeGestureTimers: true, semanticsEnabled: true, registerTestTextInput: true);

    private const double InputWidth = 300.0;
    private const double InputGap = 4.0; // _kInputExtraPadding in Material 3 filled field.

    private static void PumpDecorator(
        FrameworkDartTester tester,
        InputDecoration decoration,
        TextDirection direction = TextDirection.Ltr,
        ThemeData? theme = null)
    {
        tester.PumpWidget(new MaterialApp(
            theme: theme ?? new ThemeData(useMaterial3: true),
            home: new Scaffold(
                body: new Directionality(
                    direction,
                    new SizedBox(width: InputWidth, child: new InputDecorator(decoration: decoration))))));
        tester.PumpAndSettle();
    }

    private static InputDecoration Decoration(
        string? errorText = null,
        string? helperText = null,
        EdgeInsetsGeometry? supportingTextPadding = null,
        Widget? icon = null) => new(
        filled: true,
        icon: icon,
        errorText: errorText,
        helperText: helperText,
        counterText: "counter",
        supportingTextPadding: supportingTextPadding);

    // Flutter: 'supportingTextPadding defined in InputDecoration is used for supporting text'
    [Fact]
    public void SupportingTextPaddingDefinedInInputDecorationIsUsedForSupportingText()
    {
        const double start = 32.0;
        const double end = 24.0;
        using FrameworkDartTester tester = CreateTester();
        Finder counter = Find.Text("counter");

        // Calculate default vertical bounds first to ensure new vertical padding shifts correctly.
        PumpDecorator(tester, Decoration(errorText: "error"));
        double defaultErrorDy = tester.GetTopLeft(Find.Text("error")).Dy;
        double defaultTotalHeight = tester.GetSize(Find.ByType<InputDecorator>()).Height;

        // LTR with custom supportingTextPadding (error).
        PumpDecorator(tester, Decoration(
            errorText: "error",
            supportingTextPadding: EdgeInsetsGeometry.DirectionalOnly(
                start: start, top: 16.0, end: end, bottom: 12.0)));
        Assert.Equal(start + InputGap, tester.GetTopLeft(Find.Text("error")).Dx);
        Assert.Equal(InputWidth - end - InputGap, tester.GetTopRight(counter).Dx);

        // Verify vertical padding shift.
        Assert.Equal(defaultErrorDy + 12.0, tester.GetTopLeft(Find.Text("error")).Dy, 6);
        Assert.Equal(
            defaultTotalHeight + 24.0,
            tester.GetSize(Find.ByType<InputDecorator>()).Height,
            6);

        EdgeInsetsGeometry horizontal = EdgeInsetsGeometry.DirectionalOnly(start: start, end: end);
        foreach (string text in new[] { "error", "helper" })
        {
            InputDecoration decoration = Decoration(
                errorText: text == "error" ? text : null,
                helperText: text == "helper" ? text : null,
                supportingTextPadding: horizontal);

            // In RTL, "start" is from the right and "end" is from the left.
            PumpDecorator(tester, decoration, TextDirection.Rtl);
            Assert.Equal(InputWidth - start - InputGap, tester.GetTopRight(Find.Text(text)).Dx);
            Assert.Equal(end + InputGap, tester.GetTopLeft(counter).Dx);

            PumpDecorator(tester, decoration);
            Assert.Equal(start + InputGap, tester.GetTopLeft(Find.Text(text)).Dx);
            Assert.Equal(InputWidth - end - InputGap, tester.GetTopRight(counter).Dx);
        }
    }

    // `_RenderDecoration` lays the input out from `contentPadding.start`, which is on the right in RTL. Without
    // a `supportingTextPadding` the supporting text follows the same padding.
    [Fact]
    public void AsymmetricContentPaddingIsNotMirroredTwiceInRtl()
    {
        using FrameworkDartTester tester = CreateTester();
        Key inputKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Directionality(
                    TextDirection.Rtl,
                    new SizedBox(
                        width: InputWidth,
                        child: new InputDecorator(
                            decoration: new InputDecoration(
                                helperText: "helper",
                                contentPadding: EdgeInsetsGeometry.DirectionalOnly(start: 32.0, end: 24.0)),
                            child: new SizedBox(key: inputKey, height: 20.0)))))));

        Assert.Equal(InputWidth - 32.0, tester.GetTopRight(Find.ByKey(inputKey)).Dx);
        Assert.Equal(24.0, tester.GetTopLeft(Find.ByKey(inputKey)).Dx);
        Assert.Equal(InputWidth - 32.0, tester.GetTopRight(Find.Text("helper")).Dx);
    }

    // Flutter: 'supportingTextPadding defined in InputDecorationTheme is used for supporting text'
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SupportingTextPaddingDefinedInInputDecorationThemeIsUsedForSupportingText(bool isError)
    {
        const double start = 40.0;
        const double end = 20.0;
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(
            useMaterial3: true,
            inputDecorationTheme: new InputDecorationThemeData(
                supportingTextPadding: EdgeInsetsGeometry.DirectionalOnly(start: start, end: end)));
        InputDecoration decoration = Decoration(
            errorText: isError ? "text" : null,
            helperText: isError ? null : "text");

        PumpDecorator(tester, decoration, TextDirection.Ltr, theme);
        Assert.Equal(start + InputGap, tester.GetTopLeft(Find.Text("text")).Dx);
        Assert.Equal(InputWidth - end - InputGap, tester.GetTopRight(Find.Text("counter")).Dx);

        PumpDecorator(tester, decoration, TextDirection.Rtl, theme);
        Assert.Equal(InputWidth - start - InputGap, tester.GetTopRight(Find.Text("text")).Dx);
        Assert.Equal(end + InputGap, tester.GetTopLeft(Find.Text("counter")).Dx);
    }

    // Flutter: 'supportingTextPadding with an icon positions supporting text correctly in LTR and RTL'
    [Fact]
    public void SupportingTextPaddingWithAnIconPositionsSupportingTextCorrectlyInLtrAndRtl()
    {
        using FrameworkDartTester tester = CreateTester();
        Finder error = Find.Text("error");
        Finder counter = Find.Text("counter");

        void Build(TextDirection direction, bool withIcon) => PumpDecorator(
            tester,
            Decoration(
                errorText: "error",
                icon: withIcon ? new SizedBox(width: 24, height: 24) : null,
                supportingTextPadding: EdgeInsetsGeometry.DirectionalOnly(start: 32.0, end: 24.0)),
            direction);

        Build(TextDirection.Ltr, withIcon: false);
        double ltrStartWithoutIcon = tester.GetTopLeft(error).Dx;
        double ltrEndWithoutIcon = tester.GetTopRight(counter).Dx;

        // With icon in LTR: start offset increases by the icon box's width; end is unaffected.
        Build(TextDirection.Ltr, withIcon: true);
        double iconBoxWidth = tester.GetTopLeft(error).Dx - ltrStartWithoutIcon;
        Assert.True(iconBoxWidth > 0.0); // Icon shifts start offset right in LTR.
        Assert.Equal(ltrEndWithoutIcon, tester.GetTopRight(counter).Dx); // End (counter) is unaffected by icon.

        Build(TextDirection.Rtl, withIcon: false);
        double rtlStartWithoutIcon = tester.GetTopRight(error).Dx;
        double rtlEndWithoutIcon = tester.GetTopLeft(counter).Dx;

        // In RTL the icon is on the right, so it reduces the start offset from the right.
        Build(TextDirection.Rtl, withIcon: true);
        Assert.Equal(iconBoxWidth, rtlStartWithoutIcon - tester.GetTopRight(error).Dx);
        Assert.Equal(rtlEndWithoutIcon, tester.GetTopLeft(counter).Dx); // End (counter) is unaffected by icon.
    }

    // Flutter: 'supportingTextPadding in Material 2 (the 8.0 gap)'
    [Fact]
    public void SupportingTextPaddingInMaterial2()
    {
        using FrameworkDartTester tester = CreateTester();

        double Gap(string? errorText = null, string? helperText = null, EdgeInsetsGeometry? padding = null)
        {
            tester.PumpWidget(new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new Scaffold(
                    body: new Align(
                        alignment: Alignment.TopLeft,
                        child: new SizedBox(
                            width: InputWidth,
                            child: new InputDecorator(
                                decoration: new InputDecoration(
                                    filled: true,
                                    errorText: errorText,
                                    helperText: helperText,
                                    supportingTextPadding: padding)))))));
            tester.PumpAndSettle();
            RenderDecoration decorator =
                tester.AllRenderObjects.OfType<RenderDecoration>().Single();
            double containerBottom = decorator.LocalToGlobal(default).Dy + decorator.ContainerBox!.Size.Height;
            return tester.GetTopLeft(Find.Text(errorText ?? helperText!)).Dy - containerBottom;
        }

        // Default Material 2 behavior: gap between container bottom and helper or error text is 8.0.
        Assert.Equal(8.0, Gap(helperText: "helper"), 6);
        Assert.Equal(8.0, Gap(errorText: "error"), 6);

        // Custom supportingTextPadding with explicit top overrides the 8.0 gap.
        Assert.Equal(
            16.0,
            Gap(helperText: "helper", padding: EdgeInsetsGeometry.DirectionalOnly(top: 16.0)),
            6);

        // Custom supportingTextPadding with only horizontal padding removes the 8.0 gap (top defaults to 0.0).
        Assert.Equal(
            0.0,
            Gap(helperText: "helper", padding: EdgeInsetsGeometry.DirectionalOnly(start: 24.0)),
            6);
    }

    // Flutter: 'InputDecorator respects individual text directions for label and hint'
    [Fact]
    public void RespectsIndividualTextDirectionsForLabelAndHint()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Directionality(
                    TextDirection.Ltr,
                    new Center(
                        child: new InputDecorator(
                            decoration: new InputDecoration(
                                hintText: "Hint Text",
                                labelText: "Label Text",
                                labelTextDirection: TextDirection.Rtl,
                                hintTextDirection: TextDirection.Rtl),
                            isEmpty: true,
                            child: new SizedBox(width: 0.0, height: 0.0)))))));

        Assert.Equal(TextDirection.Rtl, tester.Widget<Text>(Find.Text("Hint Text")).TextDirection);
        Assert.Equal(TextDirection.Rtl, tester.Widget<Text>(Find.Text("Label Text")).TextDirection);
    }

    // Flutter: 'Floating label hit test matches its painted position ($textDirection)'
    [Theory]
    [InlineData(TextDirection.Ltr)]
    [InlineData(TextDirection.Rtl)]
    public void FloatingLabelHitTestMatchesItsPaintedPosition(TextDirection textDirection)
    {
        // Regression test for https://github.com/flutter/flutter/issues/145324.
        using FrameworkDartTester tester = CreateTester();
        int tapCount = 0;
        Key labelKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            home: new MaterialWidget(
                child: new Directionality(
                    textDirection,
                    new Align(
                        alignment: Alignment.TopLeft,
                        child: new InputDecorator(
                            decoration: new InputDecoration(
                                border: new OutlineInputBorder(),
                                label: new GestureDetector(
                                    key: labelKey,
                                    behavior: HitTestBehavior.Opaque,
                                    onTap: () => tapCount++,
                                    child: new SizedBox(width: 100.0, height: 20.0))),
                            child: new Text("text")))))));

        // The label floats (isEmpty is false), so it is painted scaled and moved up onto the border, above
        // its layout position.
        Rect labelRect = tester.GetRect(Find.ByKey(labelKey));
        Assert.Equal(75.0, labelRect.Width, 6);

        // Taps at the painted label hit the label.
        tester.TapAt(labelRect.Center);
        tester.TapAt(new Offset(labelRect.Left + 1.0, labelRect.Bottom - 1.0));
        Assert.Equal(2, tapCount);

        // A tap below the painted label, inside its layout position, misses the label.
        tester.TapAt(new Offset(labelRect.Center.Dx, labelRect.Bottom + 10.0));
        Assert.Equal(2, tapCount);
    }

    public static TheoryData<string, bool> IntrinsicHeightCases()
    {
        var data = new TheoryData<string, bool>();
        foreach (string name in new[] { "dense collapsed", "dense zero padding", "isCollapsed", "Collapsed" })
        {
            data.Add(name, false);
            data.Add(name, true);
        }

        return data;
    }

    // Flutter: group 'Min intrinsic height matches the laid out height'
    [Theory]
    [MemberData(nameof(IntrinsicHeightCases))]
    public void MinIntrinsicHeightMatchesTheLaidOutHeight(string name, bool compact)
    {
        // Regression tests for https://github.com/flutter/flutter/issues/190536.
        InputDecoration decoration = name switch
        {
            "dense collapsed" => new InputDecoration(
                isDense: true,
                isCollapsed: true,
                contentPadding: EdgeInsetsGeometry.Zero,
                border: InputBorder.None,
                hintText: "hint"),
            "dense zero padding" => new InputDecoration(
                isDense: true,
                contentPadding: EdgeInsetsGeometry.Zero,
                hintText: "hint"),
            "isCollapsed" => new InputDecoration(isCollapsed: true, hintText: "hint"),
            _ => InputDecoration.Collapsed("hint"),
        };
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(visualDensity: compact ? VisualDensity.Compact : VisualDensity.Standard),
            home: new MaterialWidget(
                child: new Center(
                    child: new SizedBox(width: 200.0, child: new TextField(decoration: decoration))))));

        RenderBox decorator = tester.RenderObject<RenderBox>(Find.ByType<InputDecorator>());
        Assert.Equal(decorator.Size.Height, decorator.GetMinIntrinsicHeight(200.0));
        Assert.Equal(decorator.Size.Height, decorator.GetMaxIntrinsicHeight(200.0));
    }

    // Flutter: 'IntrinsicHeight does not overflow with a dense collapsed TextField'
    [Fact]
    public void IntrinsicHeightDoesNotOverflowWithADenseCollapsedTextField()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(visualDensity: VisualDensity.Compact),
            home: new Scaffold(
                body: new IntrinsicHeight(
                    child: new Row(
                        crossAxisAlignment: CrossAxisAlignment.Stretch,
                        children:
                        [
                            new Expanded(
                                child: new Column(
                                    mainAxisSize: MainAxisSize.Min,
                                    children:
                                    [
                                        new Text("Text"),
                                        new TextField(
                                            decoration: new InputDecoration(
                                                isDense: true,
                                                isCollapsed: true,
                                                contentPadding: EdgeInsetsGeometry.Zero,
                                                border: InputBorder.None,
                                                hintText: "hint")),
                                    ])),
                            new Text("Right text"),
                        ])))));

        Assert.Null(tester.TakeException());
    }

    // `supportingTextPadding` in applyDefaults, copyWith, merge, equality and the debug string.
    [Fact]
    public void SupportingTextPaddingIsCarriedByTheDecorationAndTheThemeData()
    {
        EdgeInsetsGeometry padding = EdgeInsetsGeometry.All(3.0);
        var theme = new InputDecorationThemeData(supportingTextPadding: padding);
        Assert.Equal(padding, new InputDecoration().ApplyDefaults(theme).SupportingTextPadding);
        Assert.Equal(
            EdgeInsetsGeometry.Zero,
            new InputDecoration(supportingTextPadding: EdgeInsetsGeometry.Zero)
                .ApplyDefaults(theme)
                .SupportingTextPadding);
        Assert.Equal(theme, new InputDecorationThemeData().CopyWith(supportingTextPadding: padding));
        Assert.Equal(padding, new InputDecorationThemeData().Merge(theme).SupportingTextPadding);
        Assert.NotEqual(theme, new InputDecorationThemeData());

        InputDecoration decoration = new InputDecoration().CopyWith(
            supportingTextPadding: padding,
            labelTextDirection: TextDirection.Rtl);
        Assert.Equal(padding, decoration.SupportingTextPadding);
        Assert.Equal(TextDirection.Rtl, decoration.LabelTextDirection);
        Assert.NotEqual(new InputDecoration(), decoration);
        Assert.Contains("supportingTextPadding: ", decoration.ToString());
        Assert.Null(InputDecoration.Collapsed("hint").SupportingTextPadding);
    }
}
