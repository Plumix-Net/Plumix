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

// Dart parity source: material_ui/test/action_icons_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ActionIconsThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "ActionIconThemeData copyWith, ==, hashCode basics")]
    public void ActionIconThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new ActionIconThemeData().CopyWith(), new ActionIconThemeData());
        Assert.Equal(new ActionIconThemeData().CopyWith().GetHashCode(), new ActionIconThemeData().GetHashCode());
    }

    [Fact(DisplayName = "ActionIconThemeData copyWith overrides all properties")]
    public void ActionIconThemeDataCopyWithOverridesAllProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/126762.
        Widget OriginalButtonBuilder(BuildContext context)
        {
            return new SizedBox();
        }

        Widget NewButtonBuilder(BuildContext context)
        {
            return new Icon(Icons.Add);
        }

        // Create a ActionIconThemeData with all properties set.
        var original = new ActionIconThemeData(
            BackButtonIconBuilder: OriginalButtonBuilder,
            CloseButtonIconBuilder: OriginalButtonBuilder,
            DrawerButtonIconBuilder: OriginalButtonBuilder,
            EndDrawerButtonIconBuilder: OriginalButtonBuilder);
        // Check if the all properties are copied.
        ActionIconThemeData copy = original.CopyWith();
        Assert.Equal(OriginalButtonBuilder, copy.BackButtonIconBuilder);
        Assert.Equal(OriginalButtonBuilder, copy.CloseButtonIconBuilder);
        Assert.Equal(OriginalButtonBuilder, copy.DrawerButtonIconBuilder);
        Assert.Equal(OriginalButtonBuilder, copy.EndDrawerButtonIconBuilder);

        // Check if the properties are overridden.
        ActionIconThemeData overridden = original.CopyWith(
            backButtonIconBuilder: NewButtonBuilder,
            closeButtonIconBuilder: NewButtonBuilder,
            drawerButtonIconBuilder: NewButtonBuilder,
            endDrawerButtonIconBuilder: NewButtonBuilder);
        Assert.Equal(NewButtonBuilder, overridden.BackButtonIconBuilder);
        Assert.Equal(NewButtonBuilder, overridden.CloseButtonIconBuilder);
        Assert.Equal(NewButtonBuilder, overridden.DrawerButtonIconBuilder);
        Assert.Equal(NewButtonBuilder, overridden.EndDrawerButtonIconBuilder);
    }

    [Fact(DisplayName = "ActionIconThemeData defaults")]
    public void ActionIconThemeDataDefaults()
    {
        var themeData = new ActionIconThemeData();
        Assert.Null(themeData.BackButtonIconBuilder);
        Assert.Null(themeData.CloseButtonIconBuilder);
        Assert.Null(themeData.DrawerButtonIconBuilder);
        Assert.Null(themeData.EndDrawerButtonIconBuilder);
    }

    [DebugOnlyFact(DisplayName = "Default ActionIconThemeData debugFillProperties")]
    public void DefaultActionIconThemeDataDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new ActionIconThemeData().DebugFillProperties(builder);

        List<string> description = builder.Properties
            .Where(node => !node.IsFiltered(DiagnosticLevel.Info))
            .Select(node => node.ToString())
            .ToList();

        Assert.Equal(new List<string>(), description);
    }

    [DebugOnlyFact(DisplayName = "ActionIconThemeData implements debugFillProperties")]
    public void ActionIconThemeDataImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget ActionButtonIconBuilder(BuildContext context)
        {
            return new Icon(new IconData(0));
        }

        var builder = new DiagnosticPropertiesBuilder();
        new ActionIconThemeData(
            BackButtonIconBuilder: ActionButtonIconBuilder,
            CloseButtonIconBuilder: ActionButtonIconBuilder,
            DrawerButtonIconBuilder: ActionButtonIconBuilder,
            EndDrawerButtonIconBuilder: ActionButtonIconBuilder).DebugFillProperties(builder);

        List<string> description = builder.Properties
            .Where(node => !node.IsFiltered(DiagnosticLevel.Info))
            .Select(node => node.ToString())
            .ToList();

        string[] names =
        [
            "backButtonIconBuilder", "closeButtonIconBuilder", "drawerButtonIconBuilder", "endDrawerButtonIconBuilder",
        ];
        Assert.Equal(names.Length, description.Count);
        Assert.All(names.Zip(description), pair => Assert.StartsWith($"{pair.First}: ", pair.Second));
    }

    [Fact(DisplayName = "Action buttons use ThemeData action icon theme")]
    public void ActionButtonsUseThemeDataActionIconTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var green = new Color(0xff00ff00);
        var icon = new IconData(0);

        Widget BuildSampleIcon(BuildContext context)
        {
            return new Icon(icon, size: 20, color: green);
        }

        var actionIconTheme = new ActionIconThemeData(
            BackButtonIconBuilder: BuildSampleIcon,
            CloseButtonIconBuilder: BuildSampleIcon,
            DrawerButtonIconBuilder: BuildSampleIcon,
            EndDrawerButtonIconBuilder: BuildSampleIcon);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(actionIconTheme: actionIconTheme),
            home: new Material.Material(child: new Column(children: [
                new BackButton(),
                new CloseButton(),
                new DrawerButton(),
                new EndDrawerButton()
            ]))));

        Icon backButtonIcon = tester.Widget<Icon>(Find.Descendant(
            of: Find.ByType<BackButton>(),
            matching: Find.ByType<Icon>()));
        Icon closeButtonIcon = tester.Widget<Icon>(Find.Descendant(
            of: Find.ByType<CloseButton>(),
            matching: Find.ByType<Icon>()));
        Icon drawerButtonIcon = tester.Widget<Icon>(Find.Descendant(
            of: Find.ByType<DrawerButton>(),
            matching: Find.ByType<Icon>()));
        Icon endDrawerButtonIcon = tester.Widget<Icon>(Find.Descendant(
            of: Find.ByType<EndDrawerButton>(),
            matching: Find.ByType<Icon>()));

        Assert.True(Equals(backButtonIcon.IconData, icon));
        Assert.True(Equals(closeButtonIcon.IconData, icon));
        Assert.True(Equals(drawerButtonIcon.IconData, icon));
        Assert.True(Equals(endDrawerButtonIcon.IconData, icon));

        RichText backButtonIconText = tester.Widget<RichText>(Find.Descendant(
            of: Find.ByType<BackButton>(),
            matching: Find.ByType<RichText>()));
        RichText closeButtonIconText = tester.Widget<RichText>(Find.Descendant(
            of: Find.ByType<CloseButton>(),
            matching: Find.ByType<RichText>()));
        RichText drawerButtonIconText = tester.Widget<RichText>(Find.Descendant(
            of: Find.ByType<DrawerButton>(),
            matching: Find.ByType<RichText>()));
        RichText endDrawerButtonIconText = tester.Widget<RichText>(Find.Descendant(
            of: Find.ByType<EndDrawerButton>(),
            matching: Find.ByType<RichText>()));

        Assert.Equal(green, backButtonIconText.Text.Style!.Color);
        Assert.Equal(green, closeButtonIconText.Text.Style!.Color);
        Assert.Equal(green, drawerButtonIconText.Text.Style!.Color);
        Assert.Equal(green, endDrawerButtonIconText.Text.Style!.Color);
    }

    // This test is essentially the same as 'Action buttons use ThemeData action icon theme'. In
    // this case the theme is introduced with the ActionIconTheme widget instead of
    // ThemeData.actionIconTheme.
    [Fact(DisplayName = "Action buttons use ActionIconTheme")]
    public void ActionButtonsUseActionIconTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var green = new Color(0xff00ff00);
        var icon = new IconData(0);

        Widget BuildSampleIcon(BuildContext context)
        {
            return new Icon(icon, size: 20, color: green);
        }

        var actionIconTheme = new ActionIconThemeData(
            BackButtonIconBuilder: BuildSampleIcon,
            CloseButtonIconBuilder: BuildSampleIcon,
            DrawerButtonIconBuilder: BuildSampleIcon,
            EndDrawerButtonIconBuilder: BuildSampleIcon);

        tester.PumpWidget(new MaterialApp(home: new ActionIconTheme(
            data: actionIconTheme,
            child: new Material.Material(child: new Column(children: [
                new BackButton(),
                new CloseButton(),
                new DrawerButton(),
                new EndDrawerButton()
            ])))));

        Icon backButtonIcon = tester.Widget<Icon>(Find.Descendant(
            of: Find.ByType<BackButton>(),
            matching: Find.ByType<Icon>()));
        Icon closeButtonIcon = tester.Widget<Icon>(Find.Descendant(
            of: Find.ByType<CloseButton>(),
            matching: Find.ByType<Icon>()));
        Icon drawerButtonIcon = tester.Widget<Icon>(Find.Descendant(
            of: Find.ByType<DrawerButton>(),
            matching: Find.ByType<Icon>()));
        Icon endDrawerButtonIcon = tester.Widget<Icon>(Find.Descendant(
            of: Find.ByType<EndDrawerButton>(),
            matching: Find.ByType<Icon>()));

        Assert.True(Equals(backButtonIcon.IconData, icon));
        Assert.True(Equals(closeButtonIcon.IconData, icon));
        Assert.True(Equals(drawerButtonIcon.IconData, icon));
        Assert.True(Equals(endDrawerButtonIcon.IconData, icon));

        RichText backButtonIconText = tester.Widget<RichText>(Find.Descendant(
            of: Find.ByType<BackButton>(),
            matching: Find.ByType<RichText>()));
        RichText closeButtonIconText = tester.Widget<RichText>(Find.Descendant(
            of: Find.ByType<CloseButton>(),
            matching: Find.ByType<RichText>()));
        RichText drawerButtonIconText = tester.Widget<RichText>(Find.Descendant(
            of: Find.ByType<DrawerButton>(),
            matching: Find.ByType<RichText>()));
        RichText endDrawerButtonIconText = tester.Widget<RichText>(Find.Descendant(
            of: Find.ByType<EndDrawerButton>(),
            matching: Find.ByType<RichText>()));

        Assert.Equal(green, backButtonIconText.Text.Style!.Color);
        Assert.Equal(green, closeButtonIconText.Text.Style!.Color);
        Assert.Equal(green, drawerButtonIconText.Text.Style!.Color);
        Assert.Equal(green, endDrawerButtonIconText.Text.Style!.Color);
    }
}
