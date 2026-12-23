using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/snack_bar_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class SnackBarThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    private static SnackBarThemeData GetSnackBarTheme(bool? showCloseIcon = null) => new SnackBarThemeData(
        backgroundColor: MaterialColors.Orange,
        actionTextColor: MaterialColors.Green,
        contentTextStyle: new TextStyle(Color: MaterialColors.Blue),
        elevation: 12.0,
        showCloseIcon: showCloseIcon,
        shape: new BeveledRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(12))));

    private static SnackBarThemeData CreateSnackBarTheme(
        Color? backgroundColor = null,
        Color? actionTextColor = null,
        Color? disabledActionTextColor = null,
        TextStyle? contentTextStyle = null,
        double? elevation = null,
        ShapeBorder? shape = null,
        SnackBarBehavior? behavior = null,
        Color? actionBackgroundColor = null,
        Color? disabledActionBackgroundColor = null,
        DismissDirection? dismissDirection = null) => new SnackBarThemeData(
        backgroundColor: backgroundColor,
        actionTextColor: actionTextColor,
        disabledActionTextColor: disabledActionTextColor,
        contentTextStyle: contentTextStyle,
        elevation: elevation,
        shape: shape,
        behavior: behavior,
        actionBackgroundColor: actionBackgroundColor,
        disabledActionBackgroundColor: disabledActionBackgroundColor,
        dismissDirection: dismissDirection);

    private static Material.Material GetSnackBarMaterial(FrameworkDartTester tester) =>
        tester.Widget<Material.Material>(GetSnackBarMaterialFinder(tester).First);

    private static Finder GetSnackBarMaterialFinder(FrameworkDartTester tester) =>
        Find.Descendant(of: Find.ByType<SnackBar>(), matching: Find.ByType<Material.Material>());

    private static RenderParagraph GetSnackBarActionTextRenderObject(FrameworkDartTester tester, string text) => tester
        .RenderObject<RenderParagraph>(Find.Descendant(of: Find.ByType<TextButton>(), matching: Find.Text(text)));

    private static Icon GetSnackBarIcon(FrameworkDartTester tester) =>
        tester.Widget<Icon>(GetSnackBarIconFinder(tester));

    private static Finder GetSnackBarIconFinder(FrameworkDartTester tester) =>
        Find.Descendant(of: Find.ByType<SnackBar>(), matching: Find.ByIcon(Icons.Close));

    private static RenderParagraph GetSnackBarTextRenderObject(FrameworkDartTester tester, string text) => tester
        .RenderObject<RenderParagraph>(Find.Descendant(of: Find.ByType<SnackBar>(), matching: Find.Text(text)));

    [Fact(DisplayName = "SnackBarThemeData copyWith, ==, hashCode basics")]
    public void SnackBarThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new SnackBarThemeData().CopyWith(), new SnackBarThemeData());
        Assert.Equal(new SnackBarThemeData().CopyWith().GetHashCode(), new SnackBarThemeData().GetHashCode());
    }

    [Fact(DisplayName = "SnackBarThemeData lerp special cases")]
    public void SnackBarThemeDataLerpSpecialCases()
    {
        Assert.Equal(new SnackBarThemeData(), SnackBarThemeData.Lerp(null, null, 0));
        var data = new SnackBarThemeData();
        Assert.Same(data, SnackBarThemeData.Lerp(data, data, 0.5));
    }

    [Fact(DisplayName = "SnackBarThemeData lerp keeps showCloseIcon")]
    public void SnackBarThemeDataLerpKeepsShowCloseIcon()
    {
        var a = new SnackBarThemeData(showCloseIcon: true);
        var b = new SnackBarThemeData(showCloseIcon: false);
        Assert.True(SnackBarThemeData.Lerp(a, b, 0.25).ShowCloseIcon);
        Assert.False(SnackBarThemeData.Lerp(a, b, 0.75).ShowCloseIcon);
        Assert.True(SnackBarThemeData.Lerp(a, null, 0.25).ShowCloseIcon);
        Assert.True(SnackBarThemeData.Lerp(null, a, 0.75).ShowCloseIcon);
    }

    [Fact(DisplayName = "SnackBarThemeData null fields by default")]
    public void SnackBarThemeDataNullFieldsByDefault()
    {
        var snackBarTheme = new SnackBarThemeData();
        Assert.Null(snackBarTheme.BackgroundColor);
        Assert.Null(snackBarTheme.ActionTextColor);
        Assert.Null(snackBarTheme.DisabledActionTextColor);
        Assert.Null(snackBarTheme.ContentTextStyle);
        Assert.Null(snackBarTheme.Elevation);
        Assert.Null(snackBarTheme.Shape);
        Assert.Null(snackBarTheme.Behavior);
        Assert.Null(snackBarTheme.Width);
        Assert.Null(snackBarTheme.InsetPadding);
        Assert.Null(snackBarTheme.ShowCloseIcon);
        Assert.Null(snackBarTheme.CloseIconColor);
        Assert.Null(snackBarTheme.ActionOverflowThreshold);
    }

    [DebugOnlyFact(DisplayName = "SnackBarTheme throws assertion if width is provided with fixed behaviour")]
    public void SnackBarThemeThrowsAssertionIfWidthIsProvidedWithFixedBehaviour()
    {
        Assert.ThrowsAny<AssertionError>(
            () => new SnackBarThemeData(behavior: SnackBarBehavior.Fixed, width: 300.0));
    }

    [DebugOnlyFact(DisplayName = "Default SnackBarThemeData debugFillProperties")]
    public void DefaultSnackBarThemeDataDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new SnackBarThemeData().DebugFillProperties(builder);

        List<string> description = DescriptionOf(builder);

        Assert.Empty(description);
    }

    [DebugOnlyFact(DisplayName = "SnackBarThemeData implements debugFillProperties")]
    public void SnackBarThemeDataImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new SnackBarThemeData(
            backgroundColor: new Color(0xFFFFFFFF),
            actionTextColor: new Color(0xFF0000AA),
            disabledActionTextColor: new Color(0xFF00AA00),
            contentTextStyle: new TextStyle(Color: new Color(0xFF123456)),
            elevation: 2.0,
            shape: new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(2.0))),
            behavior: SnackBarBehavior.Floating,
            width: 400.0,
            insetPadding: EdgeInsets.All(10.0),
            showCloseIcon: false,
            closeIconColor: new Color(0xFF0000AA),
            actionOverflowThreshold: 0.5,
            dismissDirection: DismissDirection.Down).DebugFillProperties(
            builder);

        List<string> description = DescriptionOf(builder);

        Assert.Equal(
            new string[]
            {
                $"backgroundColor: {new Color(0xffffffff)}",
                $"actionTextColor: {new Color(0xff0000aa)}",
                $"disabledActionTextColor: {new Color(0xff00aa00)}",
                $"contentTextStyle: TextStyle(inherit: true, color: {new Color(0xff123456)})",
                "elevation: 2.0",
                "shape: RoundedRectangleBorder(BorderSide(width: 0.0, style: none), BorderRadius.circular(2.0))",
                "behavior: SnackBarBehavior.floating",
                "width: 400.0",
                "insetPadding: EdgeInsets.all(10.0)",
                "showCloseIcon: false",
                $"closeIconColor: {new Color(0xff0000aa)}",
                "actionOverflowThreshold: 0.5",
                "dismissDirection: DismissDirection.down",
            },
            description);
    }

    [Fact(DisplayName = "Material2 - Passing no SnackBarThemeData returns defaults")]
    public void Material2PassingNoSnackBarThemeDataReturnsDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        const string text = "I am a snack bar.";
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text(text),
                            duration: TimeSpan.FromSeconds(2),
                            action: new SnackBarAction(label: "ACTION", onPressed: () => { }))),
                        child: new Text("X"))))));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Material.Material material = GetSnackBarMaterial(tester);
        RenderParagraph content = GetSnackBarTextRenderObject(tester, text);

        Assert.Equal(Typography.Material2018().White.TitleMedium, content.Text.Style);
        AssertSameColor(new Color(0xFF333333), material.Color);
        Assert.Equal(6.0, material.Elevation);
        Assert.Null(material.Shape);
    }

    [Fact(DisplayName = "Material3 - Passing no SnackBarThemeData returns defaults")]
    public void Material3PassingNoSnackBarThemeDataReturnsDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        const string text = "I am a snack bar.";
        var theme = new ThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text(text),
                            duration: TimeSpan.FromSeconds(2),
                            action: new SnackBarAction(label: "ACTION", onPressed: () => { }))),
                        child: new Text("X"))))));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Material.Material material = GetSnackBarMaterial(tester);
        RenderParagraph content = GetSnackBarTextRenderObject(tester, text);

        Assert.Equal(
            Typography.Material2021().EnglishLike.BodyMedium?.Merge(
                Typography.Material2021().Black.BodyMedium).CopyWith(
                color: theme.ColorScheme.OnInverseSurface,
                decorationColor: theme.ColorScheme.OnSurface),
            content.Text.Style);
        Assert.Equal(theme.ColorScheme.InverseSurface, material.Color);
        Assert.Equal(6.0, material.Elevation);
        Assert.Null(material.Shape);
    }

    [Fact(DisplayName = "SnackBar uses values from SnackBarThemeData")]
    public void SnackBarUsesValuesFromSnackBarThemeData()
    {
        using FrameworkDartTester tester = CreateTester();
        const string text = "I am a snack bar.";
        const string action = "ACTION";
        SnackBarThemeData snackBarTheme = GetSnackBarTheme(showCloseIcon: true);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(snackBarTheme: snackBarTheme),
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text(text),
                            duration: TimeSpan.FromSeconds(2),
                            action: new SnackBarAction(label: action, onPressed: () => { }))),
                        child: new Text("X"))))));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Material.Material material = GetSnackBarMaterial(tester);
        RenderParagraph button = GetSnackBarActionTextRenderObject(tester, action);
        RenderParagraph content = GetSnackBarTextRenderObject(tester, text);
        Icon icon = GetSnackBarIcon(tester);

        Assert.Equal(snackBarTheme.ContentTextStyle, content.Text.Style);
        Assert.Equal(snackBarTheme.BackgroundColor, material.Color);
        Assert.Equal(snackBarTheme.Elevation, material.Elevation);
        Assert.Equal(snackBarTheme.Shape, material.Shape);
        Assert.Equal(snackBarTheme.ActionTextColor, button.Text.Style!.Color);
        Assert.Equal(Icons.Close, icon.IconData);
    }

    [Fact(DisplayName = "SnackBar widget properties take priority over theme")]
    public void SnackBarWidgetPropertiesTakePriorityOverTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        Color backgroundColor = MaterialColors.Purple;
        Color textColor = MaterialColors.Pink;
        const double elevation = 7.0;
        const string action = "ACTION";
        ShapeBorder shape = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(9.0)));
        const double snackBarWidth = 400.0;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(snackBarTheme: GetSnackBarTheme(showCloseIcon: true)),
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            backgroundColor: backgroundColor,
                            behavior: SnackBarBehavior.Floating,
                            width: snackBarWidth,
                            elevation: elevation,
                            shape: shape,
                            content: new Text("I am a snack bar."),
                            duration: TimeSpan.FromSeconds(2),
                            action: new SnackBarAction(textColor: textColor, label: action, onPressed: () => { }),
                            showCloseIcon: false)),
                        child: new Text("X"))))));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Finder materialFinder = GetSnackBarMaterialFinder(tester);
        Material.Material material = GetSnackBarMaterial(tester);
        RenderParagraph button = GetSnackBarActionTextRenderObject(tester, action);

        Assert.Equal(backgroundColor, material.Color);
        Assert.Equal(elevation, material.Elevation);
        Assert.Equal(shape, material.Shape);
        Assert.Equal(textColor, button.Text.Style!.Color);
        Finds.Nothing(GetSnackBarIconFinder(tester));
        // Assert width.
        Offset snackBarBottomLeft = tester.GetBottomLeft(materialFinder.First);
        Offset snackBarBottomRight = tester.GetBottomRight(materialFinder.First);
        Assert.Equal((800 - snackBarWidth) / 2, snackBarBottomLeft.Dx); // Device width is 800.
        Assert.Equal((800 + snackBarWidth) / 2, snackBarBottomRight.Dx); // Device width is 800.
    }

    [Fact(DisplayName = "Local SnackBarTheme properties are used")]
    public void LocalSnackBarThemePropertiesAreUsed()
    {
        using FrameworkDartTester tester = CreateTester();
        Color backgroundColor = MaterialColors.Purple;
        Color textColor = MaterialColors.Pink;
        const double elevation = 7.0;
        const string action = "ACTION";
        ShapeBorder shape = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(9.0)));
        const double snackBarWidth = 400.0;

        tester.PumpWidget(new MaterialApp(
            home: new SnackBarTheme(
                data: new SnackBarThemeData(
                    backgroundColor: backgroundColor,
                    behavior: SnackBarBehavior.Floating,
                    width: snackBarWidth,
                    elevation: elevation,
                    shape: shape,
                    showCloseIcon: false,
                    actionTextColor: textColor),
                child: new Scaffold(
                    body: new Builder(
                        builder: context => new GestureDetector(
                            onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                content: new Text("I am a snack bar."),
                                duration: TimeSpan.FromSeconds(2),
                                action: new SnackBarAction(label: action, onPressed: () => { }))),
                            child: new Text("X")))))));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Finder materialFinder = GetSnackBarMaterialFinder(tester);
        Material.Material material = GetSnackBarMaterial(tester);
        RenderParagraph button = GetSnackBarActionTextRenderObject(tester, action);

        Assert.Equal(backgroundColor, material.Color);
        Assert.Equal(elevation, material.Elevation);
        Assert.Equal(shape, material.Shape);
        Assert.Equal(textColor, button.Text.Style!.Color);
        Finds.Nothing(GetSnackBarIconFinder(tester));
        // Assert width.
        Offset snackBarBottomLeft = tester.GetBottomLeft(materialFinder.First);
        Offset snackBarBottomRight = tester.GetBottomRight(materialFinder.First);
        Assert.Equal((800 - snackBarWidth) / 2, snackBarBottomLeft.Dx); // Device width is 800.
        Assert.Equal((800 + snackBarWidth) / 2, snackBarBottomRight.Dx); // Device width is 800.
    }

    [Fact(DisplayName = "SnackBar widget properties take priority over local theme")]
    public void SnackBarWidgetPropertiesTakePriorityOverLocalTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        Color backgroundColor = MaterialColors.Purple;
        Color textColor = MaterialColors.Pink;
        const double elevation = 7.0;
        const string action = "ACTION";
        ShapeBorder shape = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(9.0)));
        const double snackBarWidth = 400.0;

        tester.PumpWidget(new MaterialApp(
            home: new SnackBarTheme(
                data: GetSnackBarTheme(showCloseIcon: true),
                child: new Scaffold(
                    body: new Builder(
                        builder: context => new GestureDetector(
                            onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                backgroundColor: backgroundColor,
                                behavior: SnackBarBehavior.Floating,
                                width: snackBarWidth,
                                elevation: elevation,
                                shape: shape,
                                content: new Text("I am a snack bar."),
                                duration: TimeSpan.FromSeconds(2),
                                action: new SnackBarAction(
                                    textColor: textColor,
                                    label: action,
                                    onPressed: () => { }),
                                showCloseIcon: false)),
                            child: new Text("X")))))));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Finder materialFinder = GetSnackBarMaterialFinder(tester);
        Material.Material material = GetSnackBarMaterial(tester);
        RenderParagraph button = GetSnackBarActionTextRenderObject(tester, action);

        Assert.Equal(backgroundColor, material.Color);
        Assert.Equal(elevation, material.Elevation);
        Assert.Equal(shape, material.Shape);
        Assert.Equal(textColor, button.Text.Style!.Color);
        Finds.Nothing(GetSnackBarIconFinder(tester));
        // Assert width.
        Offset snackBarBottomLeft = tester.GetBottomLeft(materialFinder.First);
        Offset snackBarBottomRight = tester.GetBottomRight(materialFinder.First);
        Assert.Equal((800 - snackBarWidth) / 2, snackBarBottomLeft.Dx); // Device width is 800.
        Assert.Equal((800 + snackBarWidth) / 2, snackBarBottomRight.Dx); // Device width is 800.
    }

    [Fact(DisplayName = "SnackBarAction uses actionBackgroundColor")]
    public void SnackBarActionUsesActionBackgroundColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var actionBackgroundColor = WidgetStateColor.ResolveWith(states =>
        {
            if (states.Contains(WidgetState.Disabled))
            {
                return MaterialColors.Blue;
            }

            return MaterialColors.Purple;
        });

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(snackBarTheme: CreateSnackBarTheme(actionBackgroundColor: actionBackgroundColor)),
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("I am a snack bar."),
                            action: new SnackBarAction(label: "ACTION", onPressed: () => { }))),
                        child: new Text("X"))))));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Material.Material materialBeforeDismissed = tester.Widget<Material.Material>(Find.Descendant(
            of: Find.WidgetWithText<TextButton>("ACTION"),
            matching: Find.ByType<Material.Material>()));
        Assert.Equal(MaterialColors.Purple, materialBeforeDismissed.Color);

        tester.Tap(Find.Text("ACTION"));
        tester.Pump();

        Material.Material materialAfterDismissed = tester.Widget<Material.Material>(Find.Descendant(
            of: Find.WidgetWithText<TextButton>("ACTION"),
            matching: Find.ByType<Material.Material>()));
        Assert.Equal(MaterialColors.Blue, materialAfterDismissed.Color);
    }

    [Fact(DisplayName = "SnackBarAction backgroundColor overrides SnackBarThemeData actionBackgroundColor")]
    public void SnackBarActionBackgroundColorOverridesSnackBarThemeDataActionBackgroundColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var snackBarActionBackgroundColor = WidgetStateColor.ResolveWith(states =>
        {
            if (states.Contains(WidgetState.Disabled))
            {
                return MaterialColors.Amber;
            }

            return MaterialColors.Cyan;
        });

        var actionBackgroundColor = WidgetStateColor.ResolveWith(states =>
        {
            if (states.Contains(WidgetState.Disabled))
            {
                return MaterialColors.Blue;
            }

            return MaterialColors.Purple;
        });

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(snackBarTheme: CreateSnackBarTheme(actionBackgroundColor: actionBackgroundColor)),
            home: new Scaffold(
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("I am a snack bar."),
                            action: new SnackBarAction(
                                label: "ACTION",
                                backgroundColor: snackBarActionBackgroundColor,
                                onPressed: () => { }))),
                        child: new Text("X"))))));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Material.Material materialBeforeDismissed = tester.Widget<Material.Material>(Find.Descendant(
            of: Find.WidgetWithText<TextButton>("ACTION"),
            matching: Find.ByType<Material.Material>()));
        Assert.Equal(MaterialColors.Cyan, materialBeforeDismissed.Color);

        tester.Tap(Find.Text("ACTION"));
        tester.Pump();

        Material.Material materialAfterDismissed = tester.Widget<Material.Material>(Find.Descendant(
            of: Find.WidgetWithText<TextButton>("ACTION"),
            matching: Find.ByType<Material.Material>()));
        Assert.Equal(MaterialColors.Amber, materialAfterDismissed.Color);
    }

    [DebugOnlyFact(
        DisplayName = "SnackBarThemeData asserts when actionBackgroundColor is a WidgetStateColor and "
            + "disabledActionBackgroundColor is also provided")]
    public void SnackBarThemeDataAssertsActionBackgroundColorWidgetStateColorDisabledActionBackgroundColorAlsoP()
    {
        using FrameworkDartTester tester = CreateTester();
        var actionBackgroundColor = WidgetStateColor.ResolveWith(states =>
        {
            if (states.Contains(WidgetState.Disabled))
            {
                return MaterialColors.Blue;
            }

            return MaterialColors.Purple;
        });

        Assert.ThrowsAny<AssertionError>(
            () => tester.PumpWidget(new MaterialApp(
                theme: new ThemeData(
                    snackBarTheme: CreateSnackBarTheme(
                        actionBackgroundColor: actionBackgroundColor,
                        disabledActionBackgroundColor: MaterialColors.Amber)),
                home: new Scaffold(
                    body: new Builder(
                        builder: context => new GestureDetector(
                            onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                                content: new Text("I am a snack bar."),
                                action: new SnackBarAction(label: "ACTION", onPressed: () => { }))),
                            child: new Text("X")))))));
    }

    [Fact(DisplayName = "SnackBar theme behavior is correct for floating")]
    public void SnackBarThemeBehaviorIsCorrectForFloating()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(snackBarTheme: new SnackBarThemeData(behavior: SnackBarBehavior.Floating)),
            home: new Scaffold(
                floatingActionButton: new FloatingActionButton(child: new Icon(Icons.Send), onPressed: () => { }),
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("I am a snack bar."),
                            duration: TimeSpan.FromSeconds(2),
                            action: new SnackBarAction(label: "ACTION", onPressed: () => { }))),
                        child: new Text("X"))))));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        RenderBox snackBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<SnackBar>());
        RenderBox floatingActionButtonBox = tester.FirstRenderObject<RenderBox>(Find.ByType<FloatingActionButton>());

        Offset snackBarBottomCenter = snackBarBox.LocalToGlobal(snackBarBox.Size.BottomCenter(Offset.Zero));
        Offset floatingActionButtonTopCenter = floatingActionButtonBox.LocalToGlobal(
            floatingActionButtonBox.Size.TopCenter(Offset.Zero));

        // Since padding and margin is handled inside snackBarBox,
        // the bottom offset of snackbar should equal with top offset of FAB
        Assert.True(snackBarBottomCenter.Dy == floatingActionButtonTopCenter.Dy);
    }

    [Fact(DisplayName = "SnackBar theme behavior is correct for fixed")]
    public void SnackBarThemeBehaviorIsCorrectForFixed()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(snackBarTheme: new SnackBarThemeData(behavior: SnackBarBehavior.Fixed)),
            home: new Scaffold(
                floatingActionButton: new FloatingActionButton(child: new Icon(Icons.Send), onPressed: () => { }),
                body: new Builder(
                    builder: context => new GestureDetector(
                        onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                            content: new Text("I am a snack bar."),
                            duration: TimeSpan.FromSeconds(2),
                            action: new SnackBarAction(label: "ACTION", onPressed: () => { }))),
                        child: new Text("X"))))));

        RenderBox floatingActionButtonOriginBox =
            tester.FirstRenderObject<RenderBox>(Find.ByType<FloatingActionButton>());
        Offset floatingActionButtonOriginBottomCenter = floatingActionButtonOriginBox.LocalToGlobal(
            floatingActionButtonOriginBox.Size.BottomCenter(Offset.Zero));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        RenderBox snackBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<SnackBar>());
        RenderBox floatingActionButtonBox = tester.FirstRenderObject<RenderBox>(Find.ByType<FloatingActionButton>());

        Offset snackBarTopCenter = snackBarBox.LocalToGlobal(snackBarBox.Size.TopCenter(Offset.Zero));
        Offset floatingActionButtonBottomCenter = floatingActionButtonBox.LocalToGlobal(
            floatingActionButtonBox.Size.BottomCenter(Offset.Zero));

        Assert.True(floatingActionButtonOriginBottomCenter.Dy > floatingActionButtonBottomCenter.Dy);
        Assert.True(snackBarTopCenter.Dy > floatingActionButtonBottomCenter.Dy);
    }

    private Widget BuildApp(
        SnackBarBehavior themedBehavior,
        EdgeInsetsGeometry? margin = null,
        double? width = null,
        double? themedActionOverflowThreshold = null) => new MaterialApp(
        theme: new ThemeData(
            snackBarTheme: new SnackBarThemeData(
                behavior: themedBehavior,
                actionOverflowThreshold: themedActionOverflowThreshold)),
        home: new Scaffold(
            floatingActionButton: new FloatingActionButton(child: new Icon(Icons.Send), onPressed: () => { }),
            body: new Builder(
                builder: context => new GestureDetector(
                    onTap: () => ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(
                        margin: margin,
                        width: width,
                        content: new Text("I am a snack bar."),
                        duration: TimeSpan.FromSeconds(2),
                        action: new SnackBarAction(label: "ACTION", onPressed: () => { }))),
                    child: new Text("X")))));

    [DebugOnlyFact(DisplayName = "SnackBar theme behavior will assert properly for margin use")]
    public void SnackBarThemeBehaviorWillAssertProperlyForMarginUse()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/84935
        // SnackBarBehavior.floating set in theme does not assert with margin
        tester.PumpWidget(BuildApp(themedBehavior: SnackBarBehavior.Floating, margin: EdgeInsets.All(8.0)));
        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750));
        AssertionError? exception = (AssertionError?)tester.TakeException();
        Assert.Null(exception);

        // SnackBarBehavior.fixed set in theme will still assert with margin
        tester.PumpWidget(BuildApp(themedBehavior: SnackBarBehavior.Fixed, margin: EdgeInsets.All(8.0)));
        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750));
        exception = (AssertionError)tester.TakeException()!;
        Assert.Equal(
            "Margin can only be used with floating behavior. SnackBarBehavior.fixed was set by the inherited "
                + "SnackBarThemeData.",
            exception.Message);
    }

    [DebugOnlyTheory(DisplayName = "SnackBar theme will assert for actionOverflowThreshold outside of 0-1 range")]
    [InlineData(-1.0)]
    [InlineData(-.0001)]
    [InlineData(1.000001)]
    [InlineData(5)]
    public void SnackBarThemeWillAssertForActionOverflowThresholdOutsideOf01Range(double overflowThreshold)
    {
        Assert.ThrowsAny<AssertionError>(() => new SnackBarThemeData(actionOverflowThreshold: overflowThreshold));
    }

    [DebugOnlyFact(DisplayName = "SnackBar theme behavior will assert properly for width use")]
    public void SnackBarThemeBehaviorWillAssertProperlyForWidthUse()
    {
        using FrameworkDartTester tester = CreateTester();
        // SnackBarBehavior.floating set in theme does not assert with width
        tester.PumpWidget(BuildApp(themedBehavior: SnackBarBehavior.Floating, width: 5.0));
        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750));
        AssertionError? exception = (AssertionError?)tester.TakeException();
        Assert.Null(exception);

        // SnackBarBehavior.fixed set in theme will still assert with width
        tester.PumpWidget(BuildApp(themedBehavior: SnackBarBehavior.Fixed, width: 5.0));
        tester.Tap(Find.Text("X"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(750));
        exception = (AssertionError)tester.TakeException()!;
        Assert.Equal(
            "Width can only be used with floating behavior. SnackBarBehavior.fixed was set by the inherited "
                + "SnackBarThemeData.",
            exception.Message);
    }
}
