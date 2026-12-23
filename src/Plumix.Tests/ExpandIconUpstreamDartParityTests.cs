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

// Dart parity source: material_ui/test/expand_icon_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ExpandIconUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "ExpandIcon test")]
    public void ExpandIconTest()
    {
        using FrameworkDartTester tester = CreateTester();
        bool expanded = false;
        IconTheme iconTheme = null!;

        // Light mode tests
        tester.PumpWidget(Wrap(child: new ExpandIcon(onPressed: _ =>
        {
            expanded = !expanded;
        })));
        tester.PumpAndSettle();

        Assert.False(expanded);
        iconTheme = tester.FirstWidget<IconTheme>(Find.ByType<IconTheme>().Last);
        Assert.Equal(MaterialColors.Black54, iconTheme.Data.Color);

        tester.Tap(Find.ByType<ExpandIcon>());
        tester.PumpAndSettle();
        Assert.True(expanded);
        iconTheme = tester.FirstWidget<IconTheme>(Find.ByType<IconTheme>().Last);
        Assert.Equal(MaterialColors.Black54, iconTheme.Data.Color);

        tester.Tap(Find.ByType<ExpandIcon>());
        tester.PumpAndSettle();
        Assert.False(expanded);
        iconTheme = tester.FirstWidget<IconTheme>(Find.ByType<IconTheme>().Last);
        Assert.Equal(MaterialColors.Black54, iconTheme.Data.Color);

        // Dark mode tests
        tester.PumpWidget(Wrap(
            child: new ExpandIcon(onPressed: _ =>
            {
                expanded = !expanded;
            }),
            theme: new ThemeData(brightness: Brightness.Dark)));
        tester.PumpAndSettle();

        Assert.False(expanded);
        iconTheme = tester.FirstWidget<IconTheme>(Find.ByType<IconTheme>().Last);
        Assert.Equal(MaterialColors.White60, iconTheme.Data.Color);

        tester.Tap(Find.ByType<ExpandIcon>());
        tester.PumpAndSettle();
        Assert.True(expanded);
        iconTheme = tester.FirstWidget<IconTheme>(Find.ByType<IconTheme>().Last);
        Assert.Equal(MaterialColors.White60, iconTheme.Data.Color);

        tester.Tap(Find.ByType<ExpandIcon>());
        tester.PumpAndSettle();
        Assert.False(expanded);
        iconTheme = tester.FirstWidget<IconTheme>(Find.ByType<IconTheme>().Last);
        Assert.Equal(MaterialColors.White60, iconTheme.Data.Color);
    }

    [Fact(DisplayName = "Material2 - ExpandIcon disabled")]
    public void Material2ExpandIconDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        IconTheme iconTheme = null!;
        // Test light mode.
        tester.PumpWidget(Wrap(theme: new ThemeData(useMaterial3: false), child: new ExpandIcon(onPressed: null)));
        tester.PumpAndSettle();

        iconTheme = tester.FirstWidget<IconTheme>(Find.ByType<IconTheme>().Last);
        Assert.Equal(MaterialColors.Black38, iconTheme.Data.Color);

        // Test dark mode.
        tester.PumpWidget(Wrap(
            child: new ExpandIcon(onPressed: null),
            theme: new ThemeData(useMaterial3: false, brightness: Brightness.Dark)));
        tester.PumpAndSettle();

        iconTheme = tester.FirstWidget<IconTheme>(Find.ByType<IconTheme>().Last);
        Assert.Equal(MaterialColors.White38, iconTheme.Data.Color);
    }

    [Fact(DisplayName = "Material3 - ExpandIcon disabled")]
    public void Material3ExpandIconDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        IconTheme iconTheme = null!;
        // Test light mode.
        tester.PumpWidget(Wrap(theme: theme, child: new ExpandIcon(onPressed: null)));
        tester.PumpAndSettle();

        iconTheme = tester.FirstWidget<IconTheme>(Find.ByType<IconTheme>().Last);
        Assert.Equal(theme.ColorScheme.OnSurface.WithOpacity(0.38), iconTheme.Data.Color);

        theme = new ThemeData(brightness: Brightness.Dark);
        // Test dark mode.
        tester.PumpWidget(Wrap(theme: theme, child: new ExpandIcon(onPressed: null)));
        tester.PumpAndSettle();

        iconTheme = tester.FirstWidget<IconTheme>(Find.ByType<IconTheme>().Last);
        Assert.Equal(theme.ColorScheme.OnSurface.WithOpacity(0.38), iconTheme.Data.Color);
    }

    [Fact(DisplayName = "ExpandIcon test isExpanded does not trigger callback")]
    public void ExpandIconTestIsExpandedDoesNotTriggerCallback()
    {
        using FrameworkDartTester tester = CreateTester();
        bool expanded = false;

        tester.PumpWidget(Wrap(child: new ExpandIcon(onPressed: _ =>
        {
            expanded = !expanded;
        })));

        tester.PumpWidget(Wrap(child: new ExpandIcon(
            isExpanded: true,
            onPressed: _ =>
            {
                expanded = !expanded;
            })));

        Assert.False(expanded);
    }

    [Fact(DisplayName = "ExpandIcon is rotated initially if isExpanded is true on first build")]
    public void ExpandIconIsRotatedInitiallyIfIsExpandedIsTrueOnFirstBuild()
    {
        using FrameworkDartTester tester = CreateTester();
        bool expanded = true;

        tester.PumpWidget(Wrap(child: new ExpandIcon(
            isExpanded: expanded,
            onPressed: isExpanded =>
            {
                expanded = !isExpanded;
            })));
        RotationTransition rotation = tester.FirstWidget<RotationTransition>(Find.ByType<RotationTransition>());
        Assert.Equal(0.5, rotation.Turns.Value);
    }

    [Fact(DisplayName = "ExpandIcon default size is 24")]
    public void ExpandIconDefaultSizeIs24()
    {
        using FrameworkDartTester tester = CreateTester();
        var expandIcon = new ExpandIcon(onPressed: _ => { });

        tester.PumpWidget(Wrap(child: expandIcon));

        ExpandIcon icon = tester.FirstWidget<ExpandIcon>(Find.ByWidget(expandIcon));
        Assert.Equal(24.0, icon.Size);
    }

    [Fact(DisplayName = "ExpandIcon has the correct given size")]
    public void ExpandIconHasTheCorrectGivenSize()
    {
        using FrameworkDartTester tester = CreateTester();
        var expandIcon = new ExpandIcon(size: 36, onPressed: _ => { });

        tester.PumpWidget(Wrap(child: expandIcon));

        ExpandIcon icon = tester.FirstWidget<ExpandIcon>(Find.ByWidget(expandIcon));
        Assert.Equal(36.0, icon.Size);

        expandIcon = new ExpandIcon(size: 48, onPressed: _ => { });

        tester.PumpWidget(Wrap(child: expandIcon));

        icon = tester.FirstWidget<ExpandIcon>(Find.ByWidget(expandIcon));
        Assert.Equal(48.0, icon.Size);
    }

    [Fact(DisplayName = "Material2 - ExpandIcon has correct semantic hints")]
    public void Material2ExpandIconHasCorrectSemanticHints()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        var localizations = new DefaultMaterialLocalizations();
        tester.PumpWidget(Wrap(
            theme: new ThemeData(useMaterial3: false),
            child: new ExpandIcon(isExpanded: true, onPressed: _ => { })));

        ExpectSemantics(
            tester.GetSemantics(Find.ByType<ExpandIcon>()),
            MatchesSemantics(
                hasTapAction: true,
                hasFocusAction: true,
                hasEnabledState: true,
                isEnabled: true,
                isFocusable: true,
                isButton: true,
                onTapHint: localizations.ExpandedIconTapHint));

        tester.PumpWidget(Wrap(
            theme: new ThemeData(useMaterial3: false),
            child: new ExpandIcon(onPressed: _ => { })));

        ExpectSemantics(
            tester.GetSemantics(Find.ByType<ExpandIcon>()),
            MatchesSemantics(
                hasTapAction: true,
                hasFocusAction: true,
                hasEnabledState: true,
                isEnabled: true,
                isFocusable: true,
                isButton: true,
                onTapHint: localizations.CollapsedIconTapHint));
        handle.Dispose();
    }

    [Fact(DisplayName = "Material3 - ExpandIcon has correct semantic hints")]
    public void Material3ExpandIconHasCorrectSemanticHints()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        var localizations = new DefaultMaterialLocalizations();

        tester.PumpWidget(Wrap(child: new ExpandIcon(isExpanded: true, onPressed: _ => { })));

        ExpectSemantics(
            tester.GetSemantics(Find.ByType<ExpandIcon>()),
            MatchesSemantics(
                onTapHint: localizations.ExpandedIconTapHint,
                children: [
                    MatchesSemantics(
                        hasTapAction: true,
                        hasFocusAction: true,
                        hasEnabledState: true,
                        isEnabled: true,
                        isFocusable: true,
                        isButton: true)
                ]));

        tester.PumpWidget(Wrap(child: new ExpandIcon(onPressed: _ => { })));

        ExpectSemantics(
            tester.GetSemantics(Find.ByType<ExpandIcon>()),
            MatchesSemantics(
                onTapHint: localizations.CollapsedIconTapHint,
                children: [
                    MatchesSemantics(
                        hasTapAction: true,
                        hasFocusAction: true,
                        hasEnabledState: true,
                        isEnabled: true,
                        isFocusable: true,
                        isButton: true)
                ]));

        handle.Dispose();
    }

    [Fact(DisplayName = "ExpandIcon uses custom icon color and expanded icon color")]
    public void ExpandIconUsesCustomIconColorAndExpandedIconColor()
    {
        using FrameworkDartTester tester = CreateTester();
        bool expanded = false;
        IconTheme iconTheme = null!;

        tester.PumpWidget(Wrap(child: new StatefulBuilder(builder: (_, setState) =>
        {
            return new ExpandIcon(
                isExpanded: expanded,
                onPressed: isExpanded =>
                {
                    setState(() =>
                    {
                        expanded = !isExpanded;
                    });
                },
                color: MaterialColors.Indigo);
        })));
        tester.PumpAndSettle();
        iconTheme = tester.FirstWidget<IconTheme>(Find.ByType<IconTheme>().Last);
        Assert.Equal(MaterialColors.Indigo, iconTheme.Data.Color);

        tester.Tap(Find.ByType<ExpandIcon>());
        tester.PumpAndSettle();
        iconTheme = tester.FirstWidget<IconTheme>(Find.ByType<IconTheme>().Last);
        Assert.Equal(MaterialColors.Indigo, iconTheme.Data.Color);

        expanded = false;

        tester.PumpWidget(Wrap(child: new StatefulBuilder(builder: (_, setState) =>
        {
            return new ExpandIcon(
                isExpanded: expanded,
                onPressed: isExpanded =>
                {
                    setState(() =>
                    {
                        expanded = !isExpanded;
                    });
                },
                color: MaterialColors.Indigo,
                expandedColor: MaterialColors.Teal);
        })));
        tester.PumpAndSettle();
        iconTheme = tester.FirstWidget<IconTheme>(Find.ByType<IconTheme>().Last);
        Assert.Equal(MaterialColors.Indigo, iconTheme.Data.Color);

        tester.Tap(Find.ByType<ExpandIcon>());
        tester.PumpAndSettle();
        iconTheme = tester.FirstWidget<IconTheme>(Find.ByType<IconTheme>().Last);
        Assert.Equal(MaterialColors.Teal, iconTheme.Data.Color);

        tester.Tap(Find.ByType<ExpandIcon>());
        tester.PumpAndSettle();
        iconTheme = tester.FirstWidget<IconTheme>(Find.ByType<IconTheme>().Last);
        Assert.Equal(MaterialColors.Indigo, iconTheme.Data.Color);
    }

    [Fact(DisplayName = "ExpandIcon uses custom disabled icon color")]
    public void ExpandIconUsesCustomDisabledIconColor()
    {
        using FrameworkDartTester tester = CreateTester();
        IconTheme iconTheme = null!;

        tester.PumpWidget(Wrap(child: new ExpandIcon(onPressed: null, disabledColor: MaterialColors.Cyan)));
        tester.PumpAndSettle();
        iconTheme = tester.FirstWidget<IconTheme>(Find.ByType<IconTheme>().Last);
        Assert.Equal(MaterialColors.Cyan, iconTheme.Data.Color);

        tester.PumpWidget(Wrap(child: new ExpandIcon(
            onPressed: null,
            color: MaterialColors.Indigo,
            disabledColor: MaterialColors.Cyan)));
        tester.PumpAndSettle();
        iconTheme = tester.FirstWidget<IconTheme>(Find.ByType<IconTheme>().Last);
        Assert.Equal(MaterialColors.Cyan, iconTheme.Data.Color);

        tester.PumpWidget(Wrap(child: new ExpandIcon(
            isExpanded: true,
            onPressed: null,
            disabledColor: MaterialColors.Cyan)));
        tester.PumpWidget(Wrap(child: new ExpandIcon(
            isExpanded: true,
            onPressed: null,
            expandedColor: MaterialColors.Teal,
            disabledColor: MaterialColors.Cyan)));
        tester.PumpAndSettle();
        iconTheme = tester.FirstWidget<IconTheme>(Find.ByType<IconTheme>().Last);
        Assert.Equal(MaterialColors.Cyan, iconTheme.Data.Color);
    }

    [Fact(DisplayName = "Expand icon does not crash at zero area")]
    public void ExpandIconDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new Center(child: SizedBox.Shrink(child: new ExpandIcon(onPressed: _ => { }))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<ExpandIcon>()));
    }

    private static Widget Wrap(Widget child, ThemeData? theme = null)
    {
        return new MaterialApp(theme: theme, home: new Center(child: new Material.Material(child: child)));
    }
}
