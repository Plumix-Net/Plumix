using System.Text.RegularExpressions;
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

// Dart parity source: material_ui/test/navigation_rail_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class NavigationRailUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Renders at the correct default width - [labelType]=none (default)")]
    public void RendersAtTheCorrectDefaultWidthLabelTypeNoneDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpNavigationRail(
            tester,
            navigationRail: new NavigationRail(selectedIndex: 0, destinations: Destinations()));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<NavigationRail>());
        Assert.Equal(80.0, renderBox.Size.Width);
    }

    [Fact(DisplayName = "Renders at the correct default width - [labelType]=selected")]
    public void RendersAtTheCorrectDefaultWidthLabelTypeSelected()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpNavigationRail(
            tester,
            navigationRail: new NavigationRail(
                selectedIndex: 0,
                labelType: NavigationRailLabelType.Selected,
                destinations: Destinations()));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<NavigationRail>());
        Assert.Equal(80.0, renderBox.Size.Width);
    }

    [Fact(DisplayName = "Renders at the correct default width - [labelType]=all")]
    public void RendersAtTheCorrectDefaultWidthLabelTypeAll()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpNavigationRail(
            tester,
            navigationRail: new NavigationRail(
                selectedIndex: 0,
                labelType: NavigationRailLabelType.All,
                destinations: Destinations()));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<NavigationRail>());
        Assert.Equal(80.0, renderBox.Size.Width);
    }

    [Fact(DisplayName = "Leading and trailing spacing is correct with 0~2 destinations")]
    public void LeadingAndTrailingSpacingIsCorrectWith02Destinations()
    {
        using FrameworkDartTester tester = CreateTester();
        // Padding at the top of the rail.
        double topPadding = 8.0;
        // Padding at after the leading widget.
        double spacerPadding = 8.0;
        // Width of a destination.
        double destinationWidth = 80.0;
        // Height of a destination indicator with icon.
        double destinationHeight = 32.0;
        // Space between destinations.
        double destinationSpacing = 12.0;
        // Height of the leading and trailing widgets.
        double fabHeight = 56.0;

        StateSetter stateSetter = null!;
        List<NavigationRailDestination> destinations = [];
        Widget? leadingWidget = null;
        Widget? trailingWidget = null;

        var leadingWidgetKey = new ValueKey<string>("leadingWidget");
        var trailingWidgetKey = new ValueKey<string>("trailingWidget");

        void MatchExpect(RenderBox renderBox, double nextDestinationY)
        {
            Assert.Equal(
                new Offset(
                    (destinationWidth - renderBox.Size.Width) / 2.0,
                    nextDestinationY + (destinationHeight - renderBox.Size.Height) / 2.0),
                renderBox.LocalToGlobal(Offset.Zero));
        }

        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (_, setState) =>
        {
            stateSetter = setState;
            return new Scaffold(body: new Row(children: [
                new NavigationRail(
                    destinations: destinations,
                    selectedIndex: null,
                    leading: leadingWidget,
                    trailing: trailingWidget),
                new Expanded(child: new Text("body"))
            ]));
        })));

        // empty destinations and leading widget
        stateSetter(() =>
        {
            destinations = [];
            leadingWidget = new FloatingActionButton(key: leadingWidgetKey, onPressed: () => { });
            trailingWidget = null;
        });
        tester.PumpAndSettle();
        RenderBox leadingWidgetRenderBox = tester.RenderObject<RenderBox>(Find.ByKey(leadingWidgetKey));
        Assert.Equal(new Offset(0.0, topPadding), leadingWidgetRenderBox.LocalToGlobal(Offset.Zero));

        // one destination and leading widget
        stateSetter(() =>
        {
            destinations = [
                new NavigationRailDestination(
                    icon: new Icon(Icons.FavoriteBorder),
                    selectedIcon: new Icon(Icons.Favorite),
                    label: new Text("Abc"))
            ];
        });
        tester.PumpAndSettle();
        double nextDestinationY = topPadding;
        leadingWidgetRenderBox = tester.RenderObject<RenderBox>(Find.ByKey(leadingWidgetKey));
        Assert.Equal(
            new Offset((destinationWidth - leadingWidgetRenderBox.Size.Width) / 2.0, nextDestinationY),
            leadingWidgetRenderBox.LocalToGlobal(Offset.Zero));

        nextDestinationY += fabHeight + spacerPadding + destinationSpacing / 2;
        RenderBox firstIconRenderBox = IconRenderBox(tester, Icons.FavoriteBorder);
        MatchExpect(firstIconRenderBox, nextDestinationY);

        // two destinations and leading widget
        stateSetter(() =>
        {
            destinations = [
                new NavigationRailDestination(
                    icon: new Icon(Icons.FavoriteBorder),
                    selectedIcon: new Icon(Icons.Favorite),
                    label: new Text("Abc")),
                new NavigationRailDestination(
                    icon: new Icon(Icons.BookmarkBorder),
                    selectedIcon: new Icon(Icons.Bookmark),
                    label: new Text("Longer Label"))
            ];
        });
        tester.PumpAndSettle();
        nextDestinationY = topPadding;
        leadingWidgetRenderBox = tester.RenderObject<RenderBox>(Find.ByKey(leadingWidgetKey));
        Assert.Equal(
            new Offset((destinationWidth - leadingWidgetRenderBox.Size.Width) / 2.0, nextDestinationY),
            leadingWidgetRenderBox.LocalToGlobal(Offset.Zero));

        nextDestinationY += fabHeight + spacerPadding + destinationSpacing / 2;
        firstIconRenderBox = IconRenderBox(tester, Icons.FavoriteBorder);
        MatchExpect(firstIconRenderBox, nextDestinationY);

        nextDestinationY += destinationHeight + destinationSpacing;
        RenderBox secondIconRenderBox = IconRenderBox(tester, Icons.BookmarkBorder);
        MatchExpect(secondIconRenderBox, nextDestinationY);

        // empty destinations and trailing widget
        stateSetter(() =>
        {
            destinations = [];
            leadingWidget = null;
            trailingWidget = new FloatingActionButton(key: trailingWidgetKey, onPressed: () => { });
        });
        tester.PumpAndSettle();
        RenderBox trailingWidgetRenderBox = tester.RenderObject<RenderBox>(Find.ByKey(trailingWidgetKey));
        Assert.Equal(new Offset(0.0, topPadding), trailingWidgetRenderBox.LocalToGlobal(Offset.Zero));

        // one destination and trailing widget
        stateSetter(() =>
        {
            destinations = [
                new NavigationRailDestination(
                    icon: new Icon(Icons.FavoriteBorder),
                    selectedIcon: new Icon(Icons.Favorite),
                    label: new Text("Abc"))
            ];
        });
        tester.PumpAndSettle();
        nextDestinationY = topPadding + destinationSpacing / 2;
        firstIconRenderBox = IconRenderBox(tester, Icons.FavoriteBorder);
        MatchExpect(firstIconRenderBox, nextDestinationY);

        nextDestinationY += destinationHeight + destinationSpacing / 2;
        trailingWidgetRenderBox = tester.RenderObject<RenderBox>(Find.ByKey(trailingWidgetKey));
        Assert.Equal(
            new Offset((destinationWidth - trailingWidgetRenderBox.Size.Width) / 2.0, nextDestinationY),
            trailingWidgetRenderBox.LocalToGlobal(Offset.Zero));

        // two destinations and trailing widget
        stateSetter(() =>
        {
            destinations = [
                new NavigationRailDestination(
                    icon: new Icon(Icons.FavoriteBorder),
                    selectedIcon: new Icon(Icons.Favorite),
                    label: new Text("Abc")),
                new NavigationRailDestination(
                    icon: new Icon(Icons.BookmarkBorder),
                    selectedIcon: new Icon(Icons.Bookmark),
                    label: new Text("Longer Label"))
            ];
        });
        tester.PumpAndSettle();
        nextDestinationY = topPadding + destinationSpacing / 2;
        firstIconRenderBox = IconRenderBox(tester, Icons.FavoriteBorder);
        MatchExpect(firstIconRenderBox, nextDestinationY);

        nextDestinationY += destinationHeight + destinationSpacing;
        secondIconRenderBox = IconRenderBox(tester, Icons.BookmarkBorder);
        MatchExpect(secondIconRenderBox, nextDestinationY);

        nextDestinationY += destinationHeight + destinationSpacing / 2.0;
        trailingWidgetRenderBox = tester.RenderObject<RenderBox>(Find.ByKey(trailingWidgetKey));
        Assert.Equal(
            new Offset((destinationWidth - trailingWidgetRenderBox.Size.Width) / 2.0, nextDestinationY),
            trailingWidgetRenderBox.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "Renders only icons - [labelType]=none (default)")]
    public void RendersOnlyIconsLabelTypeNoneDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpNavigationRail(
            tester,
            navigationRail: new NavigationRail(selectedIndex: 0, destinations: Destinations()));

        Finds.OneWidget(Find.ByIcon(Icons.Favorite));
        Finds.OneWidget(Find.ByIcon(Icons.BookmarkBorder));
        Finds.OneWidget(Find.ByIcon(Icons.StarBorder));
        Finds.OneWidget(Find.ByIcon(Icons.Hotel));

        // When there are no labels, a 0 opacity label is still shown for semantics.
        Assert.Equal(0.0, LabelOpacity(tester, "Abc"));
        Assert.Equal(0.0, LabelOpacity(tester, "Def"));
        Assert.Equal(0.0, LabelOpacity(tester, "Ghi"));
        Assert.Equal(0.0, LabelOpacity(tester, "Jkl"));
    }

    [Fact(DisplayName = "Destination spacing is correct - [labelType]=none (default), [textScaleFactor]=1.0 (default)")]
    public void DestinationSpacingIsCorrectLabelTypeNoneDefaultTextScaleFactor10Default()
    {
        using FrameworkDartTester tester = CreateTester();
        // Padding at the top of the rail.
        double topPadding = 8.0;
        // Width of a destination.
        double destinationWidth = 80.0;
        // Height of a destination indicator with icon.
        double destinationHeight = 32.0;
        // Space between destinations.
        double destinationPadding = 12.0;

        PumpNavigationRail(
            tester,
            navigationRail: new NavigationRail(selectedIndex: 0, destinations: Destinations()));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<NavigationRail>());
        Assert.Equal(destinationWidth, renderBox.Size.Width);

        // The first destination below the rail top by some padding.
        double nextDestinationY = topPadding + destinationPadding / 2;
        RenderBox firstIconRenderBox = IconRenderBox(tester, Icons.Favorite);
        Assert.Equal(
            new Offset(
                (destinationWidth - firstIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - firstIconRenderBox.Size.Height) / 2.0),
            firstIconRenderBox.LocalToGlobal(Offset.Zero));

        // The second destination is one height below the first destination.
        nextDestinationY += destinationHeight + destinationPadding;
        RenderBox secondIconRenderBox = IconRenderBox(tester, Icons.BookmarkBorder);
        Assert.Equal(
            new Offset(
                (destinationWidth - secondIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - secondIconRenderBox.Size.Height) / 2.0),
            secondIconRenderBox.LocalToGlobal(Offset.Zero));

        // The third destination is one height below the second destination.
        nextDestinationY += destinationHeight + destinationPadding;
        RenderBox thirdIconRenderBox = IconRenderBox(tester, Icons.StarBorder);
        Assert.Equal(
            new Offset(
                (destinationWidth - thirdIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - thirdIconRenderBox.Size.Height) / 2.0),
            thirdIconRenderBox.LocalToGlobal(Offset.Zero));

        // The fourth destination is one height below the third destination.
        nextDestinationY += destinationHeight + destinationPadding;
        RenderBox fourthIconRenderBox = IconRenderBox(tester, Icons.Hotel);
        Assert.Equal(
            new Offset(
                (destinationWidth - fourthIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - fourthIconRenderBox.Size.Height) / 2.0),
            fourthIconRenderBox.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "Destination spacing is correct - [labelType]=none (default), [textScaleFactor]=3.0")]
    public void DestinationSpacingIsCorrectLabelTypeNoneDefaultTextScaleFactor30()
    {
        using FrameworkDartTester tester = CreateTester();
        // Since the rail is icon only, its destinations should not be affected by
        // textScaleFactor.
        // Padding at the top of the rail.
        double topPadding = 8.0;
        // Width of a destination.
        double destinationWidth = 80.0;
        // Height of a destination indicator with icon.
        double destinationHeight = 32.0;
        // Space between destinations.
        double destinationPadding = 12.0;

        PumpNavigationRail(
            tester,
            textScaleFactor: 3.0,
            navigationRail: new NavigationRail(selectedIndex: 0, destinations: Destinations()));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<NavigationRail>());
        Assert.Equal(destinationWidth, renderBox.Size.Width);

        // The first destination below the rail top by some padding.
        double nextDestinationY = topPadding + destinationPadding / 2;
        RenderBox firstIconRenderBox = IconRenderBox(tester, Icons.Favorite);
        Assert.Equal(
            new Offset(
                (destinationWidth - firstIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - firstIconRenderBox.Size.Height) / 2.0),
            firstIconRenderBox.LocalToGlobal(Offset.Zero));

        // The second destination is one height below the first destination.
        nextDestinationY += destinationHeight + destinationPadding;
        RenderBox secondIconRenderBox = IconRenderBox(tester, Icons.BookmarkBorder);
        Assert.Equal(
            new Offset(
                (destinationWidth - secondIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - secondIconRenderBox.Size.Height) / 2.0),
            secondIconRenderBox.LocalToGlobal(Offset.Zero));

        // The third destination is one height below the second destination.
        nextDestinationY += destinationHeight + destinationPadding;
        RenderBox thirdIconRenderBox = IconRenderBox(tester, Icons.StarBorder);
        Assert.Equal(
            new Offset(
                (destinationWidth - thirdIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - thirdIconRenderBox.Size.Height) / 2.0),
            thirdIconRenderBox.LocalToGlobal(Offset.Zero));

        // The fourth destination is one height below the third destination.
        nextDestinationY += destinationHeight + destinationPadding;
        RenderBox fourthIconRenderBox = IconRenderBox(tester, Icons.Hotel);
        Assert.Equal(
            new Offset(
                (destinationWidth - fourthIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - fourthIconRenderBox.Size.Height) / 2.0),
            fourthIconRenderBox.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "Destination spacing is correct - [labelType]=none (default), [textScaleFactor]=0.75")]
    public void DestinationSpacingIsCorrectLabelTypeNoneDefaultTextScaleFactor075()
    {
        using FrameworkDartTester tester = CreateTester();
        // Since the rail is icon only, its destinations should not be affected by
        // textScaleFactor.
        // Padding at the top of the rail.
        double topPadding = 8.0;
        // Width of a destination.
        double destinationWidth = 80.0;
        // Height of a destination indicator with icon.
        double destinationHeight = 32.0;
        // Space between destinations.
        double destinationPadding = 12.0;

        PumpNavigationRail(
            tester,
            textScaleFactor: 0.75,
            navigationRail: new NavigationRail(selectedIndex: 0, destinations: Destinations()));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<NavigationRail>());
        Assert.Equal(destinationWidth, renderBox.Size.Width);

        // The first destination below the rail top by some padding.
        double nextDestinationY = topPadding + destinationPadding / 2;
        RenderBox firstIconRenderBox = IconRenderBox(tester, Icons.Favorite);
        Assert.Equal(
            new Offset(
                (destinationWidth - firstIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - firstIconRenderBox.Size.Height) / 2.0),
            firstIconRenderBox.LocalToGlobal(Offset.Zero));

        // The second destination is one height below the first destination.
        nextDestinationY += destinationHeight + destinationPadding;
        RenderBox secondIconRenderBox = IconRenderBox(tester, Icons.BookmarkBorder);
        Assert.Equal(
            new Offset(
                (destinationWidth - secondIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - secondIconRenderBox.Size.Height) / 2.0),
            secondIconRenderBox.LocalToGlobal(Offset.Zero));

        // The third destination is one height below the second destination.
        nextDestinationY += destinationHeight + destinationPadding;
        RenderBox thirdIconRenderBox = IconRenderBox(tester, Icons.StarBorder);
        Assert.Equal(
            new Offset(
                (destinationWidth - thirdIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - thirdIconRenderBox.Size.Height) / 2.0),
            thirdIconRenderBox.LocalToGlobal(Offset.Zero));

        // The fourth destination is one height below the third destination.
        nextDestinationY += destinationHeight + destinationPadding;
        RenderBox fourthIconRenderBox = IconRenderBox(tester, Icons.Hotel);
        Assert.Equal(
            new Offset(
                (destinationWidth - fourthIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - fourthIconRenderBox.Size.Height) / 2.0),
            fourthIconRenderBox.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "Destination spacing is correct - [labelType]=selected, [textScaleFactor]=1.0 (default)")]
    public void DestinationSpacingIsCorrectLabelTypeSelectedTextScaleFactor10Default()
    {
        using FrameworkDartTester tester = CreateTester();
        // Padding at the top of the rail.
        double topPadding = 8.0;
        // Width of a destination.
        double destinationWidth = 80.0;
        // Height of a destination indicator with icon.
        double destinationHeight = 32.0;
        // Space between the indicator and label.
        double destinationLabelSpacing = 4.0;
        // Height of the label.
        double labelHeight = 16.0;
        // Height of a destination with both icon and label.
        double destinationHeightWithLabel = destinationHeight + destinationLabelSpacing + labelHeight;
        // Space between destinations.
        double destinationSpacing = 12.0;

        PumpNavigationRail(
            tester,
            navigationRail: new NavigationRail(
                selectedIndex: 0,
                destinations: Destinations(),
                labelType: NavigationRailLabelType.Selected));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<NavigationRail>());
        Assert.Equal(destinationWidth, renderBox.Size.Width);

        // The first destination is topPadding below the rail top.
        double nextDestinationY = topPadding;
        RenderBox firstIconRenderBox = IconRenderBox(tester, Icons.Favorite);
        RenderBox firstLabelRenderBox = LabelRenderBox(tester, "Abc");
        Assert.Equal(
            new Offset(
                (destinationWidth - firstIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - firstIconRenderBox.Size.Height) / 2.0),
            firstIconRenderBox.LocalToGlobal(Offset.Zero));
        Assert.Equal(
            new Offset(
                (destinationWidth - firstLabelRenderBox.Size.Width) / 2.0,
                nextDestinationY + destinationHeight + destinationLabelSpacing),
            firstLabelRenderBox.LocalToGlobal(Offset.Zero));

        // The second destination is below the first with some spacing.
        nextDestinationY += destinationHeightWithLabel + destinationSpacing;
        RenderBox secondIconRenderBox = IconRenderBox(tester, Icons.BookmarkBorder);
        Assert.Equal(
            new Offset(
                (destinationWidth - secondIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - secondIconRenderBox.Size.Height) / 2.0),
            secondIconRenderBox.LocalToGlobal(Offset.Zero));

        // The third destination is below the second with some spacing.
        nextDestinationY += destinationHeight + destinationSpacing;
        RenderBox thirdIconRenderBox = IconRenderBox(tester, Icons.StarBorder);
        Assert.Equal(
            new Offset(
                (destinationWidth - thirdIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - thirdIconRenderBox.Size.Height) / 2.0),
            thirdIconRenderBox.LocalToGlobal(Offset.Zero));

        // The fourth destination is below the third with some spacing.
        nextDestinationY += destinationHeight + destinationSpacing;
        RenderBox fourthIconRenderBox = IconRenderBox(tester, Icons.Hotel);
        Assert.Equal(
            new Offset(
                (destinationWidth - fourthIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - fourthIconRenderBox.Size.Height) / 2.0),
            fourthIconRenderBox.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "Destination spacing is correct - [labelType]=selected, [textScaleFactor]=3.0")]
    public void DestinationSpacingIsCorrectLabelTypeSelectedTextScaleFactor30()
    {
        using FrameworkDartTester tester = CreateTester();
        // Padding at the top of the rail.
        double topPadding = 8.0;
        // Width of a destination.
        double destinationWidth = 125.5;
        // Height of a destination indicator with icon.
        double destinationHeight = 32.0;
        // Space between the indicator and label.
        double destinationLabelSpacing = 4.0;
        // Height of the label.
        double labelHeight = 16.0 * 3.0;
        // Height of a destination with both icon and label.
        double destinationHeightWithLabel = destinationHeight + destinationLabelSpacing + labelHeight;
        // Space between destinations.
        double destinationSpacing = 12.0;

        PumpNavigationRail(
            tester,
            textScaleFactor: 3.0,
            navigationRail: new NavigationRail(
                selectedIndex: 0,
                destinations: Destinations(),
                labelType: NavigationRailLabelType.Selected));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<NavigationRail>());
        Assert.Equal(destinationWidth, renderBox.Size.Width);

        // The first destination topPadding below the rail top.
        double nextDestinationY = topPadding;
        RenderBox firstIconRenderBox = IconRenderBox(tester, Icons.Favorite);
        RenderBox firstLabelRenderBox = LabelRenderBox(tester, "Abc");
        Assert.Equal(
            new Offset(
                (destinationWidth - firstIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - firstIconRenderBox.Size.Height) / 2.0),
            firstIconRenderBox.LocalToGlobal(Offset.Zero));
        Assert.Equal(
            new Offset(
                (destinationWidth - firstLabelRenderBox.Size.Width) / 2.0,
                nextDestinationY + destinationHeight + destinationLabelSpacing),
            firstLabelRenderBox.LocalToGlobal(Offset.Zero));

        // The second destination is below the first with some spacing.
        nextDestinationY += destinationHeightWithLabel + destinationSpacing;
        RenderBox secondIconRenderBox = IconRenderBox(tester, Icons.BookmarkBorder);
        Assert.Equal(
            new Offset(
                (destinationWidth - secondIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - secondIconRenderBox.Size.Height) / 2.0),
            secondIconRenderBox.LocalToGlobal(Offset.Zero));

        // The third destination is below the second with some spacing.
        nextDestinationY += destinationHeight + destinationSpacing;
        RenderBox thirdIconRenderBox = IconRenderBox(tester, Icons.StarBorder);
        Assert.Equal(
            new Offset(
                (destinationWidth - thirdIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - thirdIconRenderBox.Size.Height) / 2.0),
            thirdIconRenderBox.LocalToGlobal(Offset.Zero));

        // The fourth destination is below the third with some spacing.
        nextDestinationY += destinationHeight + destinationSpacing;
        RenderBox fourthIconRenderBox = IconRenderBox(tester, Icons.Hotel);
        Assert.Equal(
            new Offset(
                (destinationWidth - fourthIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - fourthIconRenderBox.Size.Height) / 2.0),
            fourthIconRenderBox.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "Destination spacing is correct - [labelType]=selected, [textScaleFactor]=0.75")]
    public void DestinationSpacingIsCorrectLabelTypeSelectedTextScaleFactor075()
    {
        using FrameworkDartTester tester = CreateTester();
        // Padding at the top of the rail.
        double topPadding = 8.0;
        // Width of a destination.
        double destinationWidth = 80.0;
        // Height of a destination indicator with icon.
        double destinationHeight = 32.0;
        // Space between the indicator and label.
        double destinationLabelSpacing = 4.0;
        // Height of the label.
        double labelHeight = 16.0 * 0.75;
        // Height of a destination with both icon and label.
        double destinationHeightWithLabel = destinationHeight + destinationLabelSpacing + labelHeight;
        // Space between destinations.
        double destinationSpacing = 12.0;

        PumpNavigationRail(
            tester,
            textScaleFactor: 0.75,
            navigationRail: new NavigationRail(
                selectedIndex: 0,
                destinations: Destinations(),
                labelType: NavigationRailLabelType.Selected));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<NavigationRail>());
        Assert.Equal(destinationWidth, renderBox.Size.Width);

        // The first destination topPadding below the rail top.
        double nextDestinationY = topPadding;
        RenderBox firstIconRenderBox = IconRenderBox(tester, Icons.Favorite);
        RenderBox firstLabelRenderBox = LabelRenderBox(tester, "Abc");
        Assert.Equal(
            new Offset(
                (destinationWidth - firstIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - firstIconRenderBox.Size.Height) / 2.0),
            firstIconRenderBox.LocalToGlobal(Offset.Zero));
        Assert.Equal(
            new Offset(
                (destinationWidth - firstLabelRenderBox.Size.Width) / 2.0,
                nextDestinationY + destinationHeight + destinationLabelSpacing),
            firstLabelRenderBox.LocalToGlobal(Offset.Zero));

        // The second destination is below the first with some spacing.
        nextDestinationY += destinationHeightWithLabel + destinationSpacing;
        RenderBox secondIconRenderBox = IconRenderBox(tester, Icons.BookmarkBorder);
        Assert.Equal(
            new Offset(
                (destinationWidth - secondIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - secondIconRenderBox.Size.Height) / 2.0),
            secondIconRenderBox.LocalToGlobal(Offset.Zero));

        // The third destination is below the second with some spacing.
        nextDestinationY += destinationHeight + destinationSpacing;
        RenderBox thirdIconRenderBox = IconRenderBox(tester, Icons.StarBorder);
        Assert.Equal(
            new Offset(
                (destinationWidth - thirdIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - thirdIconRenderBox.Size.Height) / 2.0),
            thirdIconRenderBox.LocalToGlobal(Offset.Zero));

        // The fourth destination is below the third with some spacing.
        nextDestinationY += destinationHeight + destinationSpacing;
        RenderBox fourthIconRenderBox = IconRenderBox(tester, Icons.Hotel);
        Assert.Equal(
            new Offset(
                (destinationWidth - fourthIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - fourthIconRenderBox.Size.Height) / 2.0),
            fourthIconRenderBox.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "Destination spacing is correct - [labelType]=all, [textScaleFactor]=1.0 (default)")]
    public void DestinationSpacingIsCorrectLabelTypeAllTextScaleFactor10Default()
    {
        using FrameworkDartTester tester = CreateTester();
        // Padding at the top of the rail.
        double topPadding = 8.0;
        // Width of a destination.
        double destinationWidth = 80.0;
        // Height of a destination indicator with icon.
        double destinationHeight = 32.0;
        // Space between the indicator and label.
        double destinationLabelSpacing = 4.0;
        // Height of the label.
        double labelHeight = 16.0;
        // Height of a destination with both icon and label.
        double destinationHeightWithLabel = destinationHeight + destinationLabelSpacing + labelHeight;
        // Space between destinations.
        double destinationSpacing = 12.0;

        PumpNavigationRail(
            tester,
            navigationRail: new NavigationRail(
                selectedIndex: 0,
                destinations: Destinations(),
                labelType: NavigationRailLabelType.All));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<NavigationRail>());
        Assert.Equal(destinationWidth, renderBox.Size.Width);

        // The first destination topPadding below the rail top.
        double nextDestinationY = topPadding;
        RenderBox firstIconRenderBox = IconRenderBox(tester, Icons.Favorite);
        RenderBox firstLabelRenderBox = LabelRenderBox(tester, "Abc");
        Assert.Equal(
            new Offset(
                (destinationWidth - firstIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - firstIconRenderBox.Size.Height) / 2.0),
            firstIconRenderBox.LocalToGlobal(Offset.Zero));
        Assert.Equal(
            new Offset(
                (destinationWidth - firstLabelRenderBox.Size.Width) / 2.0,
                nextDestinationY + destinationHeight + destinationLabelSpacing),
            firstLabelRenderBox.LocalToGlobal(Offset.Zero));

        // The second destination is below the first with some spacing.
        nextDestinationY += destinationHeightWithLabel + destinationSpacing;
        RenderBox secondIconRenderBox = IconRenderBox(tester, Icons.BookmarkBorder);
        Assert.Equal(
            new Offset(
                (destinationWidth - secondIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - secondIconRenderBox.Size.Height) / 2.0),
            secondIconRenderBox.LocalToGlobal(Offset.Zero));

        // The third destination is below the second with some spacing.
        nextDestinationY += destinationHeightWithLabel + destinationSpacing;
        RenderBox thirdIconRenderBox = IconRenderBox(tester, Icons.StarBorder);
        Assert.Equal(
            new Offset(
                (destinationWidth - thirdIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - thirdIconRenderBox.Size.Height) / 2.0),
            thirdIconRenderBox.LocalToGlobal(Offset.Zero));

        // The fourth destination is below the third with some spacing.
        nextDestinationY += destinationHeightWithLabel + destinationSpacing;
        RenderBox fourthIconRenderBox = IconRenderBox(tester, Icons.Hotel);
        Assert.Equal(
            new Offset(
                (destinationWidth - fourthIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - fourthIconRenderBox.Size.Height) / 2.0),
            fourthIconRenderBox.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "Destination spacing is correct - [labelType]=all, [textScaleFactor]=3.0")]
    public void DestinationSpacingIsCorrectLabelTypeAllTextScaleFactor30()
    {
        using FrameworkDartTester tester = CreateTester();
        // Padding at the top of the rail.
        double topPadding = 8.0;
        // Width of a destination.
        double destinationWidth = 125.5;
        // Height of a destination indicator with icon.
        double destinationHeight = 32.0;
        // Space between the indicator and label.
        double destinationLabelSpacing = 4.0;
        // Height of the label.
        double labelHeight = 16.0 * 3.0;
        // Height of a destination with both icon and label.
        double destinationHeightWithLabel = destinationHeight + destinationLabelSpacing + labelHeight;
        // Space between destinations.
        double destinationSpacing = 12.0;

        PumpNavigationRail(
            tester,
            textScaleFactor: 3.0,
            navigationRail: new NavigationRail(
                selectedIndex: 0,
                destinations: Destinations(),
                labelType: NavigationRailLabelType.All));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<NavigationRail>());
        Assert.Equal(destinationWidth, renderBox.Size.Width);

        // The first destination topPadding below the rail top.
        double nextDestinationY = topPadding;
        RenderBox firstIconRenderBox = IconRenderBox(tester, Icons.Favorite);
        RenderBox firstLabelRenderBox = LabelRenderBox(tester, "Abc");
        Assert.Equal(
            new Offset(
                (destinationWidth - firstIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - firstIconRenderBox.Size.Height) / 2.0),
            firstIconRenderBox.LocalToGlobal(Offset.Zero));
        Assert.Equal(
            new Offset(
                (destinationWidth - firstLabelRenderBox.Size.Width) / 2.0,
                nextDestinationY + destinationHeight + destinationLabelSpacing),
            firstLabelRenderBox.LocalToGlobal(Offset.Zero));

        // The second destination is below the first with some spacing.
        nextDestinationY += destinationHeightWithLabel + destinationSpacing;
        RenderBox secondIconRenderBox = IconRenderBox(tester, Icons.BookmarkBorder);
        Assert.Equal(
            new Offset(
                (destinationWidth - secondIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - secondIconRenderBox.Size.Height) / 2.0),
            secondIconRenderBox.LocalToGlobal(Offset.Zero));

        // The third destination is below the second with some spacing.
        nextDestinationY += destinationHeightWithLabel + destinationSpacing;
        RenderBox thirdIconRenderBox = IconRenderBox(tester, Icons.StarBorder);
        Assert.Equal(
            new Offset(
                (destinationWidth - thirdIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - thirdIconRenderBox.Size.Height) / 2.0),
            thirdIconRenderBox.LocalToGlobal(Offset.Zero));

        // The fourth destination is below the third with some spacing.
        nextDestinationY += destinationHeightWithLabel + destinationSpacing;
        RenderBox fourthIconRenderBox = IconRenderBox(tester, Icons.Hotel);
        Assert.Equal(
            new Offset(
                (destinationWidth - fourthIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - fourthIconRenderBox.Size.Height) / 2.0),
            fourthIconRenderBox.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "Destination spacing is correct - [labelType]=all, [textScaleFactor]=0.75")]
    public void DestinationSpacingIsCorrectLabelTypeAllTextScaleFactor075()
    {
        using FrameworkDartTester tester = CreateTester();
        // Padding at the top of the rail.
        double topPadding = 8.0;
        // Width of a destination.
        double destinationWidth = 80.0;
        // Height of a destination indicator with icon.
        double destinationHeight = 32.0;
        // Space between the indicator and label.
        double destinationLabelSpacing = 4.0;
        // Height of the label.
        double labelHeight = 16.0 * 0.75;
        // Height of a destination with both icon and label.
        double destinationHeightWithLabel = destinationHeight + destinationLabelSpacing + labelHeight;
        // Space between destinations.
        double destinationSpacing = 12.0;

        PumpNavigationRail(
            tester,
            textScaleFactor: 0.75,
            navigationRail: new NavigationRail(
                selectedIndex: 0,
                destinations: Destinations(),
                labelType: NavigationRailLabelType.All));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<NavigationRail>());
        Assert.Equal(destinationWidth, renderBox.Size.Width);

        // The first destination topPadding below the rail top.
        double nextDestinationY = topPadding;
        RenderBox firstIconRenderBox = IconRenderBox(tester, Icons.Favorite);
        RenderBox firstLabelRenderBox = LabelRenderBox(tester, "Abc");
        Assert.Equal(
            new Offset(
                (destinationWidth - firstIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - firstIconRenderBox.Size.Height) / 2.0),
            firstIconRenderBox.LocalToGlobal(Offset.Zero));
        Assert.Equal(
            new Offset(
                (destinationWidth - firstLabelRenderBox.Size.Width) / 2.0,
                nextDestinationY + destinationHeight + destinationLabelSpacing),
            firstLabelRenderBox.LocalToGlobal(Offset.Zero));

        // The second destination is below the first with some spacing.
        nextDestinationY += destinationHeightWithLabel + destinationSpacing;
        RenderBox secondIconRenderBox = IconRenderBox(tester, Icons.BookmarkBorder);
        Assert.Equal(
            new Offset(
                (destinationWidth - secondIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - secondIconRenderBox.Size.Height) / 2.0),
            secondIconRenderBox.LocalToGlobal(Offset.Zero));

        // The third destination is below the second with some spacing.
        nextDestinationY += destinationHeightWithLabel + destinationSpacing;
        RenderBox thirdIconRenderBox = IconRenderBox(tester, Icons.StarBorder);
        Assert.Equal(
            new Offset(
                (destinationWidth - thirdIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - thirdIconRenderBox.Size.Height) / 2.0),
            thirdIconRenderBox.LocalToGlobal(Offset.Zero));

        // The fourth destination is below the third with some spacing.
        nextDestinationY += destinationHeightWithLabel + destinationSpacing;
        RenderBox fourthIconRenderBox = IconRenderBox(tester, Icons.Hotel);
        Assert.Equal(
            new Offset(
                (destinationWidth - fourthIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - fourthIconRenderBox.Size.Height) / 2.0),
            fourthIconRenderBox.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName =
        "Destination spacing is correct for a compact rail - [preferredWidth]=56, [textScaleFactor]=1.0 (default)")]
    public void DestinationSpacingIsCorrectForACompactRailPreferredWidth56TextScaleFactor10Default()
    {
        using FrameworkDartTester tester = CreateTester();
        // Padding at the top of the rail.
        double topPadding = 8.0;
        // Width of a destination.
        double compactWidth = 56.0;
        // Height of a destination indicator with icon.
        double destinationHeight = 32.0;
        // Space between destinations.
        double destinationSpacing = 12.0;

        PumpNavigationRail(
            tester,
            navigationRail: new NavigationRail(selectedIndex: 0, minWidth: 56.0, destinations: Destinations()));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<NavigationRail>());
        Assert.Equal(56.0, renderBox.Size.Width);

        // The first destination below the rail top by some padding.
        double nextDestinationY = topPadding + destinationSpacing / 2;
        RenderBox firstIconRenderBox = IconRenderBox(tester, Icons.Favorite);
        Assert.Equal(
            new Offset(
                (compactWidth - firstIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - firstIconRenderBox.Size.Height) / 2.0),
            firstIconRenderBox.LocalToGlobal(Offset.Zero));

        // The second destination is row below the first destination.
        nextDestinationY += destinationHeight + destinationSpacing;
        RenderBox secondIconRenderBox = IconRenderBox(tester, Icons.BookmarkBorder);
        Assert.Equal(
            new Offset(
                (compactWidth - secondIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - secondIconRenderBox.Size.Height) / 2.0),
            secondIconRenderBox.LocalToGlobal(Offset.Zero));

        // The third destination is a row below the second destination.
        nextDestinationY += destinationHeight + destinationSpacing;
        RenderBox thirdIconRenderBox = IconRenderBox(tester, Icons.StarBorder);
        Assert.Equal(
            new Offset(
                (compactWidth - thirdIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - thirdIconRenderBox.Size.Height) / 2.0),
            thirdIconRenderBox.LocalToGlobal(Offset.Zero));

        // The fourth destination is a row below the third destination.
        nextDestinationY += destinationHeight + destinationSpacing;
        RenderBox fourthIconRenderBox = IconRenderBox(tester, Icons.Hotel);
        Assert.Equal(
            new Offset(
                (compactWidth - fourthIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - fourthIconRenderBox.Size.Height) / 2.0),
            fourthIconRenderBox.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName =
        "Destination spacing is correct for a compact rail - [preferredWidth]=56, [textScaleFactor]=3.0")]
    public void DestinationSpacingIsCorrectForACompactRailPreferredWidth56TextScaleFactor30()
    {
        using FrameworkDartTester tester = CreateTester();
        // Padding at the top of the rail.
        double topPadding = 8.0;
        // Width of a destination.
        double compactWidth = 56.0;
        // Height of a destination indicator with icon.
        double destinationHeight = 32.0;
        // Space between destinations.
        double destinationSpacing = 12.0;

        PumpNavigationRail(
            tester,
            textScaleFactor: 3.0,
            navigationRail: new NavigationRail(selectedIndex: 0, minWidth: 56.0, destinations: Destinations()));

        // Since the rail is icon only, its preferred width should not be affected
        // by textScaleFactor.
        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<NavigationRail>());
        Assert.Equal(compactWidth, renderBox.Size.Width);

        // The first destination below the rail top by some padding.
        double nextDestinationY = topPadding + destinationSpacing / 2;
        RenderBox firstIconRenderBox = IconRenderBox(tester, Icons.Favorite);
        Assert.Equal(
            new Offset(
                (compactWidth - firstIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - firstIconRenderBox.Size.Height) / 2.0),
            firstIconRenderBox.LocalToGlobal(Offset.Zero));

        // The second destination is row below the first destination.
        nextDestinationY += destinationHeight + destinationSpacing;
        RenderBox secondIconRenderBox = IconRenderBox(tester, Icons.BookmarkBorder);
        Assert.Equal(
            new Offset(
                (compactWidth - secondIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - secondIconRenderBox.Size.Height) / 2.0),
            secondIconRenderBox.LocalToGlobal(Offset.Zero));

        // The third destination is a row below the second destination.
        nextDestinationY += destinationHeight + destinationSpacing;
        RenderBox thirdIconRenderBox = IconRenderBox(tester, Icons.StarBorder);
        Assert.Equal(
            new Offset(
                (compactWidth - thirdIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - thirdIconRenderBox.Size.Height) / 2.0),
            thirdIconRenderBox.LocalToGlobal(Offset.Zero));

        // The fourth destination is a row below the third destination.
        nextDestinationY += destinationHeight + destinationSpacing;
        RenderBox fourthIconRenderBox = IconRenderBox(tester, Icons.Hotel);
        Assert.Equal(
            new Offset(
                (compactWidth - fourthIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - fourthIconRenderBox.Size.Height) / 2.0),
            fourthIconRenderBox.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName =
        "Destination spacing is correct for a compact rail - [preferredWidth]=56, [textScaleFactor]=0.75")]
    public void DestinationSpacingIsCorrectForACompactRailPreferredWidth56TextScaleFactor075()
    {
        using FrameworkDartTester tester = CreateTester();
        // Padding at the top of the rail.
        double topPadding = 8.0;
        // Width of a destination.
        double compactWidth = 56.0;
        // Height of a destination indicator with icon.
        double destinationHeight = 32.0;
        // Space between destinations.
        double destinationSpacing = 12.0;

        PumpNavigationRail(
            tester,
            textScaleFactor: 0.75,
            navigationRail: new NavigationRail(selectedIndex: 0, minWidth: 56.0, destinations: Destinations()));

        // Since the rail is icon only, its preferred width should not be affected
        // by textScaleFactor.
        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<NavigationRail>());
        Assert.Equal(compactWidth, renderBox.Size.Width);

        // The first destination below the rail top by some padding.
        double nextDestinationY = topPadding + destinationSpacing / 2;
        RenderBox firstIconRenderBox = IconRenderBox(tester, Icons.Favorite);
        Assert.Equal(
            new Offset(
                (compactWidth - firstIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - firstIconRenderBox.Size.Height) / 2.0),
            firstIconRenderBox.LocalToGlobal(Offset.Zero));

        // The second destination is row below the first destination.
        nextDestinationY += destinationHeight + destinationSpacing;
        RenderBox secondIconRenderBox = IconRenderBox(tester, Icons.BookmarkBorder);
        Assert.Equal(
            new Offset(
                (compactWidth - secondIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - secondIconRenderBox.Size.Height) / 2.0),
            secondIconRenderBox.LocalToGlobal(Offset.Zero));

        // The third destination is a row below the second destination.
        nextDestinationY += destinationHeight + destinationSpacing;
        RenderBox thirdIconRenderBox = IconRenderBox(tester, Icons.StarBorder);
        Assert.Equal(
            new Offset(
                (compactWidth - thirdIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - thirdIconRenderBox.Size.Height) / 2.0),
            thirdIconRenderBox.LocalToGlobal(Offset.Zero));

        // The fourth destination is a row below the third destination.
        nextDestinationY += destinationHeight + destinationSpacing;
        RenderBox fourthIconRenderBox = IconRenderBox(tester, Icons.Hotel);
        Assert.Equal(
            new Offset(
                (compactWidth - fourthIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - fourthIconRenderBox.Size.Height) / 2.0),
            fourthIconRenderBox.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "Group alignment works - [groupAlignment]=-1.0 (default)")]
    public void GroupAlignmentWorksGroupAlignment10Default()
    {
        using FrameworkDartTester tester = CreateTester();
        // Padding at the top of the rail.
        double topPadding = 8.0;
        // Width of a destination.
        double destinationWidth = 80.0;
        // Height of a destination indicator with icon.
        double destinationHeight = 32.0;
        // Space between destinations.
        double destinationPadding = 12.0;

        PumpNavigationRail(
            tester,
            navigationRail: new NavigationRail(selectedIndex: 0, destinations: Destinations()));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<NavigationRail>());
        Assert.Equal(destinationWidth, renderBox.Size.Width);

        // The first destination below the rail top by some padding.
        double nextDestinationY = topPadding + destinationPadding / 2;
        RenderBox firstIconRenderBox = IconRenderBox(tester, Icons.Favorite);
        Assert.Equal(
            new Offset(
                (destinationWidth - firstIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - firstIconRenderBox.Size.Height) / 2.0),
            firstIconRenderBox.LocalToGlobal(Offset.Zero));

        // The second destination is one height below the first destination.
        nextDestinationY += destinationHeight + destinationPadding;
        RenderBox secondIconRenderBox = IconRenderBox(tester, Icons.BookmarkBorder);
        Assert.Equal(
            new Offset(
                (destinationWidth - secondIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - secondIconRenderBox.Size.Height) / 2.0),
            secondIconRenderBox.LocalToGlobal(Offset.Zero));

        // The third destination is one height below the second destination.
        nextDestinationY += destinationHeight + destinationPadding;
        RenderBox thirdIconRenderBox = IconRenderBox(tester, Icons.StarBorder);
        Assert.Equal(
            new Offset(
                (destinationWidth - thirdIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - thirdIconRenderBox.Size.Height) / 2.0),
            thirdIconRenderBox.LocalToGlobal(Offset.Zero));

        // The fourth destination is one height below the third destination.
        nextDestinationY += destinationHeight + destinationPadding;
        RenderBox fourthIconRenderBox = IconRenderBox(tester, Icons.Hotel);
        Assert.Equal(
            new Offset(
                (destinationWidth - fourthIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (destinationHeight - fourthIconRenderBox.Size.Height) / 2.0),
            fourthIconRenderBox.LocalToGlobal(Offset.Zero));
    }

    /// Regression test for https://github.com/flutter/flutter/issues/65657
    [Fact(DisplayName = "Extended rail transition does not jump from the beginning")]
    public void ExtendedRailTransitionDoesNotJumpFromTheBeginning()
    {
        using FrameworkDartTester tester = CreateTester();
        bool extended = false;
        StateSetter stateSetter = null!;

        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (_, setState) =>
        {
            stateSetter = setState;
            return new Scaffold(body: new Row(children: [
                new NavigationRail(
                    selectedIndex: 0,
                    destinations: [
                        new NavigationRailDestination(
                            icon: new Icon(Icons.FavoriteBorder),
                            selectedIcon: new Icon(Icons.Favorite),
                            label: new Text("Abc")),
                        new NavigationRailDestination(
                            icon: new Icon(Icons.BookmarkBorder),
                            selectedIcon: new Icon(Icons.Bookmark),
                            label: new Text("Longer Label"))
                    ],
                    extended: extended),
                new Expanded(child: new Text("body"))
            ]));
        })));

        Finder rail = Find.ByType<NavigationRail>();

        // Before starting the animation, the rail has a width of 80.
        Assert.Equal(80.0, tester.GetSize(rail).Width);

        stateSetter(() =>
        {
            extended = true;
        });

        tester.Pump();
        // Create very close to 0, but non-zero, animation value.
        tester.Pump(Ms(1));
        // Expect that it has started to extend.
        Assert.True(tester.GetSize(rail).Width > 80.0);
        // Expect that it has only extended by a small amount, or that the first
        // frame does not jump. This helps verify that it is a smooth animation.
        Near(80.0, tester.GetSize(rail).Width, 1.0);
    }

    [Fact(DisplayName = "Changing destinations animate when [labelType]=selected")]
    public void ChangingDestinationsAnimateWhenLabelTypeSelected()
    {
        using FrameworkDartTester tester = CreateTester();
        int selectedIndex = 0;

        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (_, setState) =>
        {
            return new Scaffold(body: new Row(children: [
                new NavigationRail(
                    destinations: Destinations(),
                    selectedIndex: selectedIndex,
                    labelType: NavigationRailLabelType.Selected,
                    onDestinationSelected: index =>
                    {
                        setState(() =>
                        {
                            selectedIndex = index;
                        });
                    }),
                new Expanded(child: new Text("body"))
            ]));
        })));

        // Tap the second destination.
        tester.Tap(Find.ByIcon(Icons.BookmarkBorder));
        Assert.Equal(1, selectedIndex);

        // The second destination animates in.
        Assert.Equal(0.0, LabelOpacity(tester, "Def"));
        tester.Pump();
        tester.Pump(Ms(100));
        Assert.Equal(0.5, LabelOpacity(tester, "Def"));
        tester.PumpAndSettle();
        Assert.Equal(1.0, LabelOpacity(tester, "Def"));

        // Tap the third destination.
        tester.Tap(Find.ByIcon(Icons.StarBorder));
        Assert.Equal(2, selectedIndex);

        // The second destination animates out quickly and the third destination
        // animates in.
        Assert.Equal(0.0, LabelOpacity(tester, "Ghi"));
        tester.Pump();
        tester.Pump(Ms(25));
        Assert.Equal(0.5, LabelOpacity(tester, "Def"));
        Assert.Equal(0.0, LabelOpacity(tester, "Ghi"));
        tester.Pump();
        tester.Pump(Ms(25));
        Assert.Equal(0.0, LabelOpacity(tester, "Def"));
        Assert.Equal(0.0, LabelOpacity(tester, "Ghi"));
        tester.Pump();
        tester.Pump(Ms(50));
        Assert.Equal(0.5, LabelOpacity(tester, "Ghi"));
        tester.PumpAndSettle();
        Assert.Equal(1.0, LabelOpacity(tester, "Ghi"));
    }

    [Fact(DisplayName = "Changing destinations animate when selectedIndex=null during transition")]
    public void ChangingDestinationsAnimateWhenSelectedIndexNullDuringTransition()
    {
        using FrameworkDartTester tester = CreateTester();
        int? selectedIndex = 0;
        StateSetter stateSetter = null!;

        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (_, setState) =>
        {
            stateSetter = setState;
            return new Scaffold(body: new Row(children: [
                new NavigationRail(
                    destinations: Destinations(),
                    selectedIndex: selectedIndex,
                    labelType: NavigationRailLabelType.Selected),
                new Expanded(child: new Text("body"))
            ]));
        })));

        stateSetter(() =>
        {
            selectedIndex = 1;
        });

        tester.Pump();
        tester.Pump(Ms(175));

        // Interrupt while animating from index 0 to 1.
        stateSetter(() =>
        {
            selectedIndex = null;
        });

        Assert.Equal(0.0, LabelOpacity(tester, "Abc"));
        Assert.Equal(1.0, LabelOpacity(tester, "Def"));

        tester.Pump();
        // Create very close to 0, but non-zero, animation value.
        tester.Pump(Ms(1));
        // Ensure the opacity is animated back towards 0.
        Assert.True(LabelOpacity(tester, "Def") < 0.5);
        Near(0.5, LabelOpacity(tester, "Def"), 0.03);

        tester.PumpAndSettle();
        Assert.Equal(0.0, LabelOpacity(tester, "Abc"));
        Assert.Equal(0.0, LabelOpacity(tester, "Def"));
    }

    [Fact(DisplayName = "Semantics - extended")]
    public void SemanticsExtended()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        PumpLocalizedTestRail(tester, extended: true);

        semantics.ExpectHasSemantics(ExpectedSemantics(), ignoreId: true, ignoreTransform: true, ignoreRect: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Semantics - scrollable")]
    public void SemanticsScrollable()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        PumpLocalizedTestRail(tester, scrollable: true);

        semantics.ExpectHasSemantics(
            ExpectedSemantics(scrollable: true),
            ignoreId: true,
            ignoreTransform: true,
            ignoreRect: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "NavigationRailDestination adds indicator by default when ThemeData.useMaterial3 is true")]
    public void NavigationRailDestinationAddsIndicatorByDefaultWhenThemeDataUseMaterial3IsTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpNavigationRail(
            tester,
            navigationRail: new NavigationRail(
                labelType: NavigationRailLabelType.Selected,
                selectedIndex: 0,
                destinations: [
                    new NavigationRailDestination(
                        icon: new Icon(Icons.FavoriteBorder),
                        selectedIcon: new Icon(Icons.Favorite),
                        label: new Text("Abc")),
                    new NavigationRailDestination(
                        icon: new Icon(Icons.BookmarkBorder),
                        selectedIcon: new Icon(Icons.Bookmark),
                        label: new Text("Def")),
                    new NavigationRailDestination(
                        icon: new Icon(Icons.StarBorder),
                        selectedIcon: new Icon(Icons.Star),
                        label: new Text("Ghi"))
                ]));

        Finds.Widgets(Find.ByType<NavigationIndicator>());
    }

    [Fact(DisplayName = "NavigationRailDestination does not add indicator when useIndicator is false")]
    public void NavigationRailDestinationDoesNotAddIndicatorWhenUseIndicatorIsFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpNavigationRail(
            tester,
            navigationRail: new NavigationRail(
                useIndicator: false,
                labelType: NavigationRailLabelType.Selected,
                selectedIndex: 0,
                destinations: [
                    new NavigationRailDestination(
                        icon: new Icon(Icons.FavoriteBorder),
                        selectedIcon: new Icon(Icons.Favorite),
                        label: new Text("Abc")),
                    new NavigationRailDestination(
                        icon: new Icon(Icons.BookmarkBorder),
                        selectedIcon: new Icon(Icons.Bookmark),
                        label: new Text("Def")),
                    new NavigationRailDestination(
                        icon: new Icon(Icons.StarBorder),
                        selectedIcon: new Icon(Icons.Star),
                        label: new Text("Ghi"))
                ]));

        Finds.Nothing(Find.ByType<NavigationIndicator>());
    }

    [Fact(DisplayName = "NavigationRailDestination adds an oval indicator when no labels are present")]
    public void NavigationRailDestinationAddsAnOvalIndicatorWhenNoLabelsArePresent()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpNavigationRail(
            tester,
            navigationRail: new NavigationRail(
                useIndicator: true,
                labelType: NavigationRailLabelType.None,
                selectedIndex: 0,
                destinations: [
                    new NavigationRailDestination(
                        icon: new Icon(Icons.FavoriteBorder),
                        selectedIcon: new Icon(Icons.Favorite),
                        label: new Text("Abc")),
                    new NavigationRailDestination(
                        icon: new Icon(Icons.BookmarkBorder),
                        selectedIcon: new Icon(Icons.Bookmark),
                        label: new Text("Def")),
                    new NavigationRailDestination(
                        icon: new Icon(Icons.StarBorder),
                        selectedIcon: new Icon(Icons.Star),
                        label: new Text("Ghi"))
                ]));

        NavigationIndicator indicator = tester.Widget<NavigationIndicator>(Find.ByType<NavigationIndicator>().First);

        Assert.Equal(56.0, indicator.Width);
        Assert.Equal(32.0, indicator.Height);
    }

    [Fact(DisplayName = "NavigationRailDestination adds an oval indicator when selected labels are present")]
    public void NavigationRailDestinationAddsAnOvalIndicatorWhenSelectedLabelsArePresent()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpNavigationRail(
            tester,
            navigationRail: new NavigationRail(
                useIndicator: true,
                labelType: NavigationRailLabelType.Selected,
                selectedIndex: 0,
                destinations: [
                    new NavigationRailDestination(
                        icon: new Icon(Icons.FavoriteBorder),
                        selectedIcon: new Icon(Icons.Favorite),
                        label: new Text("Abc")),
                    new NavigationRailDestination(
                        icon: new Icon(Icons.BookmarkBorder),
                        selectedIcon: new Icon(Icons.Bookmark),
                        label: new Text("Def")),
                    new NavigationRailDestination(
                        icon: new Icon(Icons.StarBorder),
                        selectedIcon: new Icon(Icons.Star),
                        label: new Text("Ghi"))
                ]));

        NavigationIndicator indicator = tester.Widget<NavigationIndicator>(Find.ByType<NavigationIndicator>().First);

        Assert.Equal(56.0, indicator.Width);
        Assert.Equal(32.0, indicator.Height);
    }

    [Fact(DisplayName = "NavigationRailDestination adds an oval indicator when all labels are present")]
    public void NavigationRailDestinationAddsAnOvalIndicatorWhenAllLabelsArePresent()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpNavigationRail(
            tester,
            navigationRail: new NavigationRail(
                useIndicator: true,
                labelType: NavigationRailLabelType.All,
                selectedIndex: 0,
                destinations: [
                    new NavigationRailDestination(
                        icon: new Icon(Icons.FavoriteBorder),
                        selectedIcon: new Icon(Icons.Favorite),
                        label: new Text("Abc")),
                    new NavigationRailDestination(
                        icon: new Icon(Icons.BookmarkBorder),
                        selectedIcon: new Icon(Icons.Bookmark),
                        label: new Text("Def")),
                    new NavigationRailDestination(
                        icon: new Icon(Icons.StarBorder),
                        selectedIcon: new Icon(Icons.Star),
                        label: new Text("Ghi"))
                ]));

        NavigationIndicator indicator = tester.Widget<NavigationIndicator>(Find.ByType<NavigationIndicator>().First);

        Assert.Equal(56.0, indicator.Width);
        Assert.Equal(32.0, indicator.Height);
    }

    [Fact(DisplayName = "NavigationRail indicator renders properly when padding is applied")]
    public void NavigationRailIndicatorRendersProperlyWhenPaddingIsApplied()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/117126
        PumpNavigationRail(
            tester,
            navigationRail: new NavigationRail(
                selectedIndex: 1,
                extended: true,
                destinations: [
                    new NavigationRailDestination(
                        padding: EdgeInsets.All(10),
                        icon: new Icon(Icons.FavoriteBorder),
                        selectedIcon: new Icon(Icons.Favorite),
                        label: new Text("Abc")),
                    new NavigationRailDestination(
                        padding: EdgeInsets.All(18),
                        icon: new Icon(Icons.BookmarkBorder),
                        selectedIcon: new Icon(Icons.Bookmark),
                        label: new Text("Def"))
                ],
                labelType: NavigationRailLabelType.None));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByIcon(Icons.FavoriteBorder)));
        tester.PumpAndSettle();

        RenderObject inkFeatures = tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);
        var indicatorRect = Rect.FromLTRB(22.0, 16.0, 78.0, 48.0);
        var includedRect = indicatorRect;
        Rect excludedRect = includedRect.Inflate(10);

        PaintAssert.Paints(
            inkFeatures,
            PaintPattern.Paints
                .ClipPath(
                    includes: [
                        includedRect.CenterLeft,
                        includedRect.TopCenter,
                        includedRect.CenterRight,
                        includedRect.BottomCenter
                    ],
                    excludes: [
                        excludedRect.CenterLeft,
                        excludedRect.TopCenter,
                        excludedRect.CenterRight,
                        excludedRect.BottomCenter
                    ])
                .Rect(rect: indicatorRect, color: new Color(0x0a6750a4))
                .RRect(
                    rrect: RRect.FromLTRBR(30.0, 24.0, 86.0, 56.0, Radius.Circular(16)),
                    color: new Color(0xffe8def8)));
    }

    [Fact(DisplayName = "Indicator renders properly when NavigationRai.minWidth < default minWidth")]
    public void IndicatorRendersProperlyWhenNavigationRaiMinWidthDefaultMinWidth()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/117126
        PumpNavigationRail(
            tester,
            navigationRail: new NavigationRail(
                minWidth: 50,
                selectedIndex: 1,
                extended: true,
                destinations: [
                    new NavigationRailDestination(
                        icon: new Icon(Icons.FavoriteBorder),
                        selectedIcon: new Icon(Icons.Favorite),
                        label: new Text("Abc")),
                    new NavigationRailDestination(
                        icon: new Icon(Icons.BookmarkBorder),
                        selectedIcon: new Icon(Icons.Bookmark),
                        label: new Text("Def"))
                ],
                labelType: NavigationRailLabelType.None));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByIcon(Icons.FavoriteBorder)));
        tester.PumpAndSettle();

        RenderObject inkFeatures = tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);
        var indicatorRect = Rect.FromLTRB(-3.0, 6.0, 53.0, 38.0);
        var includedRect = indicatorRect;
        Rect excludedRect = includedRect.Inflate(10);

        PaintAssert.Paints(
            inkFeatures,
            PaintPattern.Paints
                .ClipPath(
                    includes: [
                        includedRect.CenterLeft,
                        includedRect.TopCenter,
                        includedRect.CenterRight,
                        includedRect.BottomCenter
                    ],
                    excludes: [
                        excludedRect.CenterLeft,
                        excludedRect.TopCenter,
                        excludedRect.CenterRight,
                        excludedRect.BottomCenter
                    ])
                .Rect(rect: indicatorRect, color: new Color(0x0a6750a4))
                .RRect(
                    rrect: RRect.FromLTRBR(0.0, 6.0, 50.0, 38.0, Radius.Circular(16)),
                    color: new Color(0xffe8def8)));
    }

    [Fact(DisplayName = "NavigationRail indicator renders properly with custom padding and minWidth")]
    public void NavigationRailIndicatorRendersProperlyWithCustomPaddingAndMinWidth()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/117126
        PumpNavigationRail(
            tester,
            navigationRail: new NavigationRail(
                minWidth: 300,
                selectedIndex: 1,
                extended: true,
                destinations: [
                    new NavigationRailDestination(
                        padding: EdgeInsets.All(10),
                        icon: new Icon(Icons.FavoriteBorder),
                        selectedIcon: new Icon(Icons.Favorite),
                        label: new Text("Abc")),
                    new NavigationRailDestination(
                        padding: EdgeInsets.All(18),
                        icon: new Icon(Icons.BookmarkBorder),
                        selectedIcon: new Icon(Icons.Bookmark),
                        label: new Text("Def"))
                ],
                labelType: NavigationRailLabelType.None));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByIcon(Icons.FavoriteBorder)));
        tester.PumpAndSettle();

        RenderObject inkFeatures = tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);
        var indicatorRect = Rect.FromLTRB(132.0, 16.0, 188.0, 48.0);
        var includedRect = indicatorRect;
        Rect excludedRect = includedRect.Inflate(10);

        PaintAssert.Paints(
            inkFeatures,
            PaintPattern.Paints
                .ClipPath(
                    includes: [
                        includedRect.CenterLeft,
                        includedRect.TopCenter,
                        includedRect.CenterRight,
                        includedRect.BottomCenter
                    ],
                    excludes: [
                        excludedRect.CenterLeft,
                        excludedRect.TopCenter,
                        excludedRect.CenterRight,
                        excludedRect.BottomCenter
                    ])
                .Rect(rect: indicatorRect, color: new Color(0x0a6750a4))
                .RRect(
                    rrect: RRect.FromLTRBR(140.0, 24.0, 196.0, 56.0, Radius.Circular(16)),
                    color: new Color(0xffe8def8)));
    }

    [Fact(DisplayName = "NavigationRail indicator renders properly with long labels")]
    public void NavigationRailIndicatorRendersProperlyWithLongLabels()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/128005.
        PumpNavigationRail(
            tester,
            navigationRail: new NavigationRail(
                selectedIndex: 1,
                destinations: [
                    new NavigationRailDestination(
                        icon: new Icon(Icons.FavoriteBorder),
                        selectedIcon: new Icon(Icons.Favorite),
                        label: new Text("ABCDEFGHIJKLMNOPQRSTUVWXYZ")),
                    new NavigationRailDestination(
                        icon: new Icon(Icons.BookmarkBorder),
                        selectedIcon: new Icon(Icons.Bookmark),
                        label: new Text("ABC"))
                ],
                labelType: NavigationRailLabelType.All));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByIcon(Icons.FavoriteBorder)));
        tester.PumpAndSettle();

        RenderObject inkFeatures = tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);

        // Default values from M3 specification.
        double railMinWidth = 80.0;
        double indicatorHeight = 32.0;
        double destinationWidth = 72.0;
        double destinationHorizontalPadding = 8.0;
        double indicatorWidth = destinationWidth - 2 * destinationHorizontalPadding; // 56.0

        // The navigation rail width is larger than default because of the first destination long label.
        double railWidth = tester.GetSize(Find.ByType<NavigationRail>()).Width;

        // Expected indicator position.
        double indicatorLeft = (railWidth - indicatorWidth) / 2;
        double indicatorRight = (railWidth + indicatorWidth) / 2;
        var indicatorRect = Rect.FromLTRB(indicatorLeft, 0.0, indicatorRight, indicatorHeight);
        var includedRect = indicatorRect;
        Rect excludedRect = includedRect.Inflate(10);
        double indicatorHorizontalPadding = (railMinWidth - indicatorWidth) / 2; // 12.0

        PaintAssert.Paints(
            inkFeatures,
            PaintPattern.Paints
                .ClipPath(
                    includes: [
                        includedRect.CenterLeft,
                        includedRect.TopCenter,
                        includedRect.CenterRight,
                        includedRect.BottomCenter
                    ],
                    excludes: [
                        excludedRect.CenterLeft,
                        excludedRect.TopCenter,
                        excludedRect.CenterRight,
                        excludedRect.BottomCenter
                    ])
                .Rect(rect: indicatorRect, color: new Color(0x0a6750a4))
                .RRect(
                    rrect: RRect.FromLTRBR(
                        indicatorHorizontalPadding,
                        0.0,
                        indicatorHorizontalPadding + indicatorWidth,
                        indicatorHeight,
                        Radius.Circular(16)),
                    color: new Color(0xffe8def8)));
    }

    [Fact(DisplayName = "NavigationRail indicator renders properly with large icon")]
    public void NavigationRailIndicatorRendersProperlyWithLargeIcon()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/133799.
        double iconSize = 50;
        PumpNavigationRail(
            tester,
            navigationRailTheme: new NavigationRailThemeData(
                SelectedIconTheme: new IconThemeData(Size: iconSize),
                UnselectedIconTheme: new IconThemeData(Size: iconSize)),
            navigationRail: new NavigationRail(
                selectedIndex: 1,
                destinations: [
                    new NavigationRailDestination(
                        icon: new Icon(Icons.FavoriteBorder),
                        selectedIcon: new Icon(Icons.Favorite),
                        label: new Text("ABC")),
                    new NavigationRailDestination(
                        icon: new Icon(Icons.BookmarkBorder),
                        selectedIcon: new Icon(Icons.Bookmark),
                        label: new Text("DEF"))
                ],
                labelType: NavigationRailLabelType.All));

        // Hover the first destination.
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByIcon(Icons.FavoriteBorder)));
        tester.PumpAndSettle();

        RenderObject inkFeatures = tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);

        // Default values from M3 specification.
        double railMinWidth = 80.0;
        double indicatorHeight = 32.0;
        double destinationWidth = 72.0;
        double destinationHorizontalPadding = 8.0;
        double indicatorWidth = destinationWidth - 2 * destinationHorizontalPadding; // 56.0

        // The navigation rail width is the default one because labels are short.
        double railWidth = tester.GetSize(Find.ByType<NavigationRail>()).Width;
        Assert.Equal(railMinWidth, railWidth);

        // Expected indicator position.
        double indicatorLeft = (railWidth - indicatorWidth) / 2;
        double indicatorRight = (railWidth + indicatorWidth) / 2;
        double indicatorTop = (iconSize - indicatorHeight) / 2;
        double indicatorBottom = (iconSize + indicatorHeight) / 2;
        var indicatorRect = Rect.FromLTRB(indicatorLeft, indicatorTop, indicatorRight, indicatorBottom);
        var includedRect = indicatorRect;
        Rect excludedRect = includedRect.Inflate(10);

        // Icon height is greater than indicator height so the indicator has a vertical offset.
        double secondIndicatorVerticalOffset = (iconSize - indicatorHeight) / 2;

        PaintAssert.Paints(
            inkFeatures,
            PaintPattern.Paints
                .ClipPath(
                    includes: [
                        includedRect.CenterLeft,
                        includedRect.TopCenter,
                        includedRect.CenterRight,
                        includedRect.BottomCenter
                    ],
                    excludes: [
                        excludedRect.CenterLeft,
                        excludedRect.TopCenter,
                        excludedRect.CenterRight,
                        excludedRect.BottomCenter
                    ])
                .Rect(rect: indicatorRect, color: new Color(0x0a6750a4))
                .RRect(
                    rrect: RRect.FromLTRBR(
                        indicatorLeft,
                        secondIndicatorVerticalOffset,
                        indicatorRight,
                        secondIndicatorVerticalOffset + indicatorHeight,
                        Radius.Circular(16)),
                    color: new Color(0xffe8def8)));
    }

    [Fact(DisplayName = "NavigationRail indicator renders properly when text direction is rtl")]
    public void NavigationRailIndicatorRendersProperlyWhenTextDirectionIsRtl()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/134361.
        tester.PumpWidget(BuildWidget(
            new NavigationRail(
                selectedIndex: 1,
                extended: true,
                destinations: [
                    new NavigationRailDestination(
                        icon: new Icon(Icons.FavoriteBorder),
                        selectedIcon: new Icon(Icons.Favorite),
                        label: new Text("ABC")),
                    new NavigationRailDestination(
                        icon: new Icon(Icons.BookmarkBorder),
                        selectedIcon: new Icon(Icons.Bookmark),
                        label: new Text("DEF"))
                ]),
            isRTL: true));

        // Hover the first destination.
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByIcon(Icons.FavoriteBorder)));
        tester.PumpAndSettle();

        RenderObject inkFeatures = tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);

        // Default values from M3 specification.
        double railMinExtendedWidth = 256.0;
        double indicatorHeight = 32.0;
        double destinationWidth = 72.0;
        double destinationHorizontalPadding = 8.0;
        double indicatorWidth = destinationWidth - 2 * destinationHorizontalPadding; // 56.0
        double verticalDestinationSpacingM3 = 12.0;

        // The navigation rail width is the default one because labels are short.
        double railWidth = tester.GetSize(Find.ByType<NavigationRail>()).Width;
        Assert.Equal(railMinExtendedWidth, railWidth);

        // Expected indicator position.
        double indicatorLeft = railWidth - (destinationWidth - destinationHorizontalPadding / 2);
        double indicatorRight = indicatorLeft + indicatorWidth;
        var indicatorRect = Rect.FromLTRB(
            indicatorLeft,
            verticalDestinationSpacingM3 / 2,
            indicatorRight,
            verticalDestinationSpacingM3 / 2 + indicatorHeight);
        var includedRect = indicatorRect;
        Rect excludedRect = includedRect.Inflate(10);

        // Compute the vertical position for the selected destination (the one with 'bookmark' icon).
        double secondIndicatorVerticalOffset = verticalDestinationSpacingM3 / 2;

        PaintAssert.Paints(
            inkFeatures,
            PaintPattern.Paints
                .ClipPath(
                    includes: [
                        includedRect.CenterLeft,
                        includedRect.TopCenter,
                        includedRect.CenterRight,
                        includedRect.BottomCenter
                    ],
                    excludes: [
                        excludedRect.CenterLeft,
                        excludedRect.TopCenter,
                        excludedRect.CenterRight,
                        excludedRect.BottomCenter
                    ])
                .Rect(rect: indicatorRect, color: new Color(0x0a6750a4))
                .RRect(
                    rrect: RRect.FromLTRBR(
                        indicatorLeft,
                        secondIndicatorVerticalOffset,
                        indicatorRight,
                        secondIndicatorVerticalOffset + indicatorHeight,
                        Radius.Circular(16)),
                    color: new Color(0xffe8def8)));
    }

    [Fact(DisplayName = "Destination's respect their disabled state")]
    public void DestinationSRespectTheirDisabledState()
    {
        using FrameworkDartTester tester = CreateTester();
        int selectedIndex = default;
        PumpNavigationRail(
            tester,
            navigationRail: new NavigationRail(
                selectedIndex: 0,
                destinations: [
                    new NavigationRailDestination(
                        icon: new Icon(Icons.FavoriteBorder),
                        selectedIcon: new Icon(Icons.Favorite),
                        label: new Text("Abc")),
                    new NavigationRailDestination(
                        icon: new Icon(Icons.StarBorder),
                        selectedIcon: new Icon(Icons.Star),
                        label: new Text("Bcd")),
                    new NavigationRailDestination(
                        icon: new Icon(Icons.BookmarkBorder),
                        selectedIcon: new Icon(Icons.Bookmark),
                        label: new Text("Cde"),
                        disabled: true)
                ],
                onDestinationSelected: index =>
                {
                    selectedIndex = index;
                },
                labelType: NavigationRailLabelType.All));

        tester.Tap(Find.Text("Abc"));
        Assert.Equal(0, selectedIndex);

        tester.Tap(Find.Text("Bcd"));
        Assert.Equal(1, selectedIndex);

        tester.Tap(Find.Text("Cde"));
        Assert.Equal(1, selectedIndex);

        // Wait for any pending shader compilation.
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "NavigationRail labels shall not overflow if longer texts provided - extended")]
    public void NavigationRailLabelsShallNotOverflowIfLongerTextsProvidedExtended()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/110901.
        // The navigation rail has a narrow width constraint. The text should wrap.
        string normalLabel = "Abc";
        string longLabel = "Very long bookmark text for navigation destination";
        tester.PumpWidget(new MaterialApp(home: new Builder(builder: _ =>
        {
            return new Scaffold(body: new Row(children: [
                new SizedBox(
                    width: 140.0,
                    child: new NavigationRail(
                        selectedIndex: 1,
                        extended: true,
                        destinations: [
                            new NavigationRailDestination(
                                icon: new Icon(Icons.FavoriteBorder),
                                selectedIcon: new Icon(Icons.Favorite),
                                label: new Text(normalLabel)),
                            new NavigationRailDestination(
                                icon: new Icon(Icons.BookmarkBorder),
                                selectedIcon: new Icon(Icons.Bookmark),
                                label: new Text(longLabel))
                        ])),
                new Expanded(child: new Text("body"))
            ]));
        })));

        Finds.OneWidget(Find.ByType<NavigationRail>());
        Finds.OneWidget(Find.Text(normalLabel));
        Finds.OneWidget(Find.Text(longLabel));

        // If the widget manages to layout without throwing an overflow exception,
        // the test passes.
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName =
        "NavigationRail leading widget is at top and trailing widget is at last destination (defaults)")]
    public void NavigationRailLeadingWidgetIsAtTopAndTrailingWidgetIsAtLastDestinationDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var leadingKey = new ValueKey<string>("leading");
        var trailingKey = new ValueKey<string>("trailing");
        tester.View.PhysicalSize = new Size(800, 600);
        tester.View.DevicePixelRatio = 1.0;
        tester.PumpWidget(new MaterialApp(home: new Builder(builder: _ =>
        {
            return new Scaffold(body: new Row(children: [
                new SizedBox(
                    width: 140.0,
                    child: new NavigationRail(
                        selectedIndex: 0,
                        extended: true,
                        groupAlignment: 0.0,
                        leading: new SizedBox(key: leadingKey, height: 50),
                        trailing: new SizedBox(key: trailingKey, height: 50),
                        destinations: [
                            new NavigationRailDestination(icon: new Icon(Icons.Favorite), label: new Text("Abc")),
                            new NavigationRailDestination(icon: new Icon(Icons.Bookmark), label: new Text("Def")),
                            new NavigationRailDestination(icon: new Icon(Icons.Star), label: new Text("Ghi"))
                        ])),
                new Expanded(child: new Text("body"))
            ]));
        })));

        Rect leadingRect = tester.GetRect(Find.ByKey(leadingKey));
        Rect trailingRect = tester.GetRect(Find.ByKey(trailingKey));
        Rect firstDestRect = tester.GetRect(Find.Ancestor(
            of: Find.ByIcon(Icons.Favorite),
            matching: Find.ByType<Semantics>()).First);
        Rect lastDestRect = tester.GetRect(Find.Ancestor(
            of: Find.ByIcon(Icons.Star),
            matching: Find.ByType<Semantics>()).First);

        Assert.Equal(8.0, leadingRect.Top);
        Assert.True(firstDestRect.Top - leadingRect.Bottom > 100);
        Assert.Equal(0.0, trailingRect.Top - lastDestRect.Bottom);
        Assert.True(trailingRect.Bottom < 500);
    }

    [Fact(DisplayName = "NavigationRail leadingAtTop set to false and trailingAtBottom to true")]
    public void NavigationRailLeadingAtTopSetToFalseAndTrailingAtBottomToTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        var leadingKey = new ValueKey<string>("leading");
        var trailingKey = new ValueKey<string>("trailing");
        tester.View.PhysicalSize = new Size(800, 600);
        tester.View.DevicePixelRatio = 1.0;
        tester.PumpWidget(new MaterialApp(home: new Builder(builder: _ =>
        {
            return new Scaffold(body: new Row(children: [
                new SizedBox(
                    width: 140.0,
                    child: new NavigationRail(
                        selectedIndex: 0,
                        extended: true,
                        groupAlignment: 0.0,
                        leadingAtTop: false,
                        trailingAtBottom: true,
                        leading: new SizedBox(key: leadingKey, height: 50),
                        trailing: new SizedBox(key: trailingKey, height: 50),
                        destinations: [
                            new NavigationRailDestination(icon: new Icon(Icons.Favorite), label: new Text("Abc")),
                            new NavigationRailDestination(icon: new Icon(Icons.Bookmark), label: new Text("Def")),
                            new NavigationRailDestination(icon: new Icon(Icons.Star), label: new Text("Ghi"))
                        ])),
                new Expanded(child: new Text("body"))
            ]));
        })));

        Rect leadingRect = tester.GetRect(Find.ByKey(leadingKey));
        Rect trailingRect = tester.GetRect(Find.ByKey(trailingKey));
        Rect firstDestRect = tester.GetRect(Find.Ancestor(
            of: Find.ByIcon(Icons.Favorite),
            matching: Find.ByType<Semantics>()).First);
        Rect lastDestRect = tester.GetRect(Find.Ancestor(
            of: Find.ByIcon(Icons.Star),
            matching: Find.ByType<Semantics>()).First);

        Assert.True(leadingRect.Top > 100);
        Assert.Equal(8.0, firstDestRect.Top - leadingRect.Bottom);
        Assert.True(trailingRect.Top - lastDestRect.Bottom > 100);
        Assert.Equal(600.0, trailingRect.Bottom);
    }

    // These tests are only relevant for Material 2. Once Material 2
    // support is deprecated and the APIs are removed, these tests
    // can be deleted.
    [Fact(DisplayName = "Renders at the correct default width - [labelType]=none (default)")]
    public void RendersAtTheCorrectDefaultWidthLabelTypeNoneDefault2()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpNavigationRail(
            tester,
            useMaterial3: false,
            navigationRail: new NavigationRail(selectedIndex: 0, destinations: Destinations()));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<NavigationRail>());
        Assert.Equal(72.0, renderBox.Size.Width);
    }

    [Fact(DisplayName = "Renders at the correct default width - [labelType]=selected")]
    public void RendersAtTheCorrectDefaultWidthLabelTypeSelected2()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpNavigationRail(
            tester,
            useMaterial3: false,
            navigationRail: new NavigationRail(
                selectedIndex: 0,
                labelType: NavigationRailLabelType.Selected,
                destinations: Destinations()));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<NavigationRail>());
        Assert.Equal(72.0, renderBox.Size.Width);
    }

    [Fact(DisplayName = "Renders at the correct default width - [labelType]=all")]
    public void RendersAtTheCorrectDefaultWidthLabelTypeAll2()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpNavigationRail(
            tester,
            useMaterial3: false,
            navigationRail: new NavigationRail(
                selectedIndex: 0,
                labelType: NavigationRailLabelType.All,
                destinations: Destinations()));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<NavigationRail>());
        Assert.Equal(72.0, renderBox.Size.Width);
    }

    [Fact(DisplayName = "Leading and trailing spacing is correct with 0~2 destinations")]
    public void LeadingAndTrailingSpacingIsCorrectWith02Destinations2()
    {
        using FrameworkDartTester tester = CreateTester();
        StateSetter stateSetter = null!;
        List<NavigationRailDestination> destinations = [];
        Widget? leadingWidget = null;
        Widget? trailingWidget = null;

        var leadingWidgetKey = new ValueKey<string>("leadingWidget");
        var trailingWidgetKey = new ValueKey<string>("trailingWidget");

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new StatefulBuilder(builder: (_, setState) =>
            {
                stateSetter = setState;
                return new Scaffold(body: new Row(children: [
                    new NavigationRail(
                        destinations: destinations,
                        selectedIndex: null,
                        leading: leadingWidget,
                        trailing: trailingWidget),
                    new Expanded(child: new Text("body"))
                ]));
            })));

        // empty destinations and leading widget
        stateSetter(() =>
        {
            destinations = [];
            leadingWidget = new FloatingActionButton(key: leadingWidgetKey, onPressed: () => { });
            trailingWidget = null;
        });
        tester.PumpAndSettle();
        Assert.Equal(
            new Offset(0, 8.0),
            tester.RenderObject<RenderBox>(Find.ByKey(leadingWidgetKey)).LocalToGlobal(Offset.Zero));

        // one destination and leading widget
        stateSetter(() =>
        {
            destinations = [
                new NavigationRailDestination(
                    icon: new Icon(Icons.FavoriteBorder),
                    selectedIcon: new Icon(Icons.Favorite),
                    label: new Text("Abc"))
            ];
        });
        tester.PumpAndSettle();
        Assert.Equal(new Offset(24.0, 96.0), IconRenderBox(tester, Icons.FavoriteBorder).LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 72.0), LabelRenderBox(tester, "Abc").LocalToGlobal(Offset.Zero));
        Assert.Equal(
            new Offset(8.0, 8.0),
            tester.RenderObject<RenderBox>(Find.ByKey(leadingWidgetKey)).LocalToGlobal(Offset.Zero));

        // two destinations and leading widget
        stateSetter(() =>
        {
            destinations = [
                new NavigationRailDestination(
                    icon: new Icon(Icons.FavoriteBorder),
                    selectedIcon: new Icon(Icons.Favorite),
                    label: new Text("Abc")),
                new NavigationRailDestination(
                    icon: new Icon(Icons.BookmarkBorder),
                    selectedIcon: new Icon(Icons.Bookmark),
                    label: new Text("Longer Label"))
            ];
        });
        tester.PumpAndSettle();
        Assert.Equal(new Offset(24.0, 96.0), IconRenderBox(tester, Icons.FavoriteBorder).LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 72.0), LabelRenderBox(tester, "Abc").LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(24.0, 168.0), IconRenderBox(tester, Icons.BookmarkBorder).LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 144.0), LabelRenderBox(tester, "Longer Label").LocalToGlobal(Offset.Zero));
        Assert.Equal(
            new Offset(8.0, 8.0),
            tester.RenderObject<RenderBox>(Find.ByKey(leadingWidgetKey)).LocalToGlobal(Offset.Zero));

        // empty destinations and trailing widget
        stateSetter(() =>
        {
            destinations = [];
            leadingWidget = null;
            trailingWidget = new FloatingActionButton(key: trailingWidgetKey, onPressed: () => { });
        });
        tester.PumpAndSettle();
        Assert.Equal(
            new Offset(0, 8.0),
            tester.RenderObject<RenderBox>(Find.ByKey(trailingWidgetKey)).LocalToGlobal(Offset.Zero));

        // one destination and trailing widget
        stateSetter(() =>
        {
            destinations = [
                new NavigationRailDestination(
                    icon: new Icon(Icons.FavoriteBorder),
                    selectedIcon: new Icon(Icons.Favorite),
                    label: new Text("Abc"))
            ];
        });
        tester.PumpAndSettle();
        Assert.Equal(new Offset(24.0, 32.0), IconRenderBox(tester, Icons.FavoriteBorder).LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 8.0), LabelRenderBox(tester, "Abc").LocalToGlobal(Offset.Zero));
        Assert.Equal(
            new Offset(8.0, 80.0),
            tester.RenderObject<RenderBox>(Find.ByKey(trailingWidgetKey)).LocalToGlobal(Offset.Zero));

        // two destinations and trailing widget
        stateSetter(() =>
        {
            destinations = [
                new NavigationRailDestination(
                    icon: new Icon(Icons.FavoriteBorder),
                    selectedIcon: new Icon(Icons.Favorite),
                    label: new Text("Abc")),
                new NavigationRailDestination(
                    icon: new Icon(Icons.BookmarkBorder),
                    selectedIcon: new Icon(Icons.Bookmark),
                    label: new Text("Longer Label"))
            ];
        });
        tester.PumpAndSettle();
        Assert.Equal(new Offset(24.0, 32.0), IconRenderBox(tester, Icons.FavoriteBorder).LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 8.0), LabelRenderBox(tester, "Abc").LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(24.0, 104.0), IconRenderBox(tester, Icons.BookmarkBorder).LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 80.0), LabelRenderBox(tester, "Longer Label").LocalToGlobal(Offset.Zero));
        Assert.Equal(
            new Offset(8.0, 152.0),
            tester.RenderObject<RenderBox>(Find.ByKey(trailingWidgetKey)).LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "Destination spacing is correct - [labelType]=none (default), [textScaleFactor]=1.0 (default)")]
    public void DestinationSpacingIsCorrectLabelTypeNoneDefaultTextScaleFactor10Default2()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpNavigationRail(
            tester,
            useMaterial3: false,
            navigationRail: new NavigationRail(selectedIndex: 0, destinations: Destinations()));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<NavigationRail>());
        Assert.Equal(72.0, renderBox.Size.Width);

        // The first destination is 8 from the top because of the default vertical
        // padding at the to of the rail.
        double nextDestinationY = 8.0;
        RenderBox firstIconRenderBox = IconRenderBox(tester, Icons.Favorite);
        Assert.Equal(
            new Offset(
                (72.0 - firstIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (72.0 - firstIconRenderBox.Size.Height) / 2.0),
            firstIconRenderBox.LocalToGlobal(Offset.Zero));

        // The second destination is 72 below the first destination.
        nextDestinationY += 72.0;
        RenderBox secondIconRenderBox = IconRenderBox(tester, Icons.BookmarkBorder);
        Assert.Equal(
            new Offset(
                (72.0 - secondIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (72.0 - secondIconRenderBox.Size.Height) / 2.0),
            secondIconRenderBox.LocalToGlobal(Offset.Zero));

        // The third destination is 72 below the second destination.
        nextDestinationY += 72.0;
        RenderBox thirdIconRenderBox = IconRenderBox(tester, Icons.StarBorder);
        Assert.Equal(
            new Offset(
                (72.0 - thirdIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (72.0 - thirdIconRenderBox.Size.Height) / 2.0),
            thirdIconRenderBox.LocalToGlobal(Offset.Zero));

        // The fourth destination is 72 below the third destination.
        nextDestinationY += 72.0;
        RenderBox fourthIconRenderBox = IconRenderBox(tester, Icons.Hotel);
        Assert.Equal(
            new Offset(
                (72.0 - fourthIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (72.0 - fourthIconRenderBox.Size.Height) / 2.0),
            fourthIconRenderBox.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "Destination spacing is correct - [labelType]=none (default), [textScaleFactor]=3.0")]
    public void DestinationSpacingIsCorrectLabelTypeNoneDefaultTextScaleFactor302()
    {
        using FrameworkDartTester tester = CreateTester();
        // Since the rail is icon only, its destinations should not be affected by
        // textScaleFactor.
        PumpNavigationRail(
            tester,
            useMaterial3: false,
            textScaleFactor: 3.0,
            navigationRail: new NavigationRail(selectedIndex: 0, destinations: Destinations()));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<NavigationRail>());
        Assert.Equal(72.0, renderBox.Size.Width);

        // The first destination is 8 from the top because of the default vertical
        // padding at the to of the rail.
        double nextDestinationY = 8.0;
        RenderBox firstIconRenderBox = IconRenderBox(tester, Icons.Favorite);
        Assert.Equal(
            new Offset(
                (72.0 - firstIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (72.0 - firstIconRenderBox.Size.Height) / 2.0),
            firstIconRenderBox.LocalToGlobal(Offset.Zero));

        // The second destination is 72 below the first destination.
        nextDestinationY += 72.0;
        RenderBox secondIconRenderBox = IconRenderBox(tester, Icons.BookmarkBorder);
        Assert.Equal(
            new Offset(
                (72.0 - secondIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (72.0 - secondIconRenderBox.Size.Height) / 2.0),
            secondIconRenderBox.LocalToGlobal(Offset.Zero));

        // The third destination is 72 below the second destination.
        nextDestinationY += 72.0;
        RenderBox thirdIconRenderBox = IconRenderBox(tester, Icons.StarBorder);
        Assert.Equal(
            new Offset(
                (72.0 - thirdIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (72.0 - thirdIconRenderBox.Size.Height) / 2.0),
            thirdIconRenderBox.LocalToGlobal(Offset.Zero));

        // The fourth destination is 72 below the third destination.
        nextDestinationY += 72.0;
        RenderBox fourthIconRenderBox = IconRenderBox(tester, Icons.Hotel);
        Assert.Equal(
            new Offset(
                (72.0 - fourthIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (72.0 - fourthIconRenderBox.Size.Height) / 2.0),
            fourthIconRenderBox.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "Destination spacing is correct - [labelType]=none (default), [textScaleFactor]=0.75")]
    public void DestinationSpacingIsCorrectLabelTypeNoneDefaultTextScaleFactor0752()
    {
        using FrameworkDartTester tester = CreateTester();
        // Since the rail is icon only, its destinations should not be affected by
        // textScaleFactor.
        PumpNavigationRail(
            tester,
            useMaterial3: false,
            textScaleFactor: 0.75,
            navigationRail: new NavigationRail(selectedIndex: 0, destinations: Destinations()));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<NavigationRail>());
        Assert.Equal(72.0, renderBox.Size.Width);

        // The first destination is 8 from the top because of the default vertical
        // padding at the to of the rail.
        double nextDestinationY = 8.0;
        RenderBox firstIconRenderBox = IconRenderBox(tester, Icons.Favorite);
        Assert.Equal(
            new Offset(
                (72.0 - firstIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (72.0 - firstIconRenderBox.Size.Height) / 2.0),
            firstIconRenderBox.LocalToGlobal(Offset.Zero));

        // The second destination is 72 below the first destination.
        nextDestinationY += 72.0;
        RenderBox secondIconRenderBox = IconRenderBox(tester, Icons.BookmarkBorder);
        Assert.Equal(
            new Offset(
                (72.0 - secondIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (72.0 - secondIconRenderBox.Size.Height) / 2.0),
            secondIconRenderBox.LocalToGlobal(Offset.Zero));

        // The third destination is 72 below the second destination.
        nextDestinationY += 72.0;
        RenderBox thirdIconRenderBox = IconRenderBox(tester, Icons.StarBorder);
        Assert.Equal(
            new Offset(
                (72.0 - thirdIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (72.0 - thirdIconRenderBox.Size.Height) / 2.0),
            thirdIconRenderBox.LocalToGlobal(Offset.Zero));

        // The fourth destination is 72 below the third destination.
        nextDestinationY += 72.0;
        RenderBox fourthIconRenderBox = IconRenderBox(tester, Icons.Hotel);
        Assert.Equal(
            new Offset(
                (72.0 - fourthIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (72.0 - fourthIconRenderBox.Size.Height) / 2.0),
            fourthIconRenderBox.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "Destination spacing is correct - [labelType]=selected, [textScaleFactor]=1.0 (default)")]
    public void DestinationSpacingIsCorrectLabelTypeSelectedTextScaleFactor10Default2()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpNavigationRail(
            tester,
            useMaterial3: false,
            navigationRail: new NavigationRail(
                selectedIndex: 0,
                destinations: Destinations(),
                labelType: NavigationRailLabelType.Selected));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<NavigationRail>());
        Assert.Equal(72.0, renderBox.Size.Width);

        // The first destination is 8 from the top because of the default vertical
        // padding at the to of the rail.
        double nextDestinationY = 8.0;
        RenderBox firstIconRenderBox = IconRenderBox(tester, Icons.Favorite);
        RenderBox firstLabelRenderBox = LabelRenderBox(tester, "Abc");
        Assert.Equal(
            new Offset(
                (72.0 - firstIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (72.0 - firstIconRenderBox.Size.Height - firstLabelRenderBox.Size.Height) / 2.0),
            firstIconRenderBox.LocalToGlobal(Offset.Zero));
        Assert.Equal(
            new Offset(
                (72.0 - firstLabelRenderBox.Size.Width) / 2.0,
                nextDestinationY + (72.0 + firstIconRenderBox.Size.Height - firstLabelRenderBox.Size.Height) / 2.0),
            firstLabelRenderBox.LocalToGlobal(Offset.Zero));

        // The second destination is 72 below the first destination.
        nextDestinationY += 72.0;
        RenderBox secondIconRenderBox = IconRenderBox(tester, Icons.BookmarkBorder);
        Assert.Equal(
            new Offset(
                (72.0 - secondIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (72.0 - secondIconRenderBox.Size.Height) / 2.0),
            secondIconRenderBox.LocalToGlobal(Offset.Zero));

        // The third destination is 72 below the second destination.
        nextDestinationY += 72.0;
        RenderBox thirdIconRenderBox = IconRenderBox(tester, Icons.StarBorder);
        Assert.Equal(
            new Offset(
                (72.0 - thirdIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (72.0 - thirdIconRenderBox.Size.Height) / 2.0),
            thirdIconRenderBox.LocalToGlobal(Offset.Zero));

        // The fourth destination is 72 below the third destination.
        nextDestinationY += 72.0;
        RenderBox fourthIconRenderBox = IconRenderBox(tester, Icons.Hotel);
        Assert.Equal(
            new Offset(
                (72.0 - fourthIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (72.0 - fourthIconRenderBox.Size.Height) / 2.0),
            fourthIconRenderBox.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "Destination spacing is correct - [labelType]=selected, [textScaleFactor]=3.0")]
    public void DestinationSpacingIsCorrectLabelTypeSelectedTextScaleFactor302()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpNavigationRail(
            tester,
            useMaterial3: false,
            textScaleFactor: 3.0,
            navigationRail: new NavigationRail(
                selectedIndex: 0,
                destinations: Destinations(),
                labelType: NavigationRailLabelType.Selected));

        // The rail and destinations sizes grow to fit the larger text labels.
        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<NavigationRail>());
        Assert.Equal(142.0, renderBox.Size.Width);

        // The first destination is 8 from the top because of the default vertical
        // padding at the to of the rail.
        double nextDestinationY = 8.0;
        RenderBox firstIconRenderBox = IconRenderBox(tester, Icons.Favorite);
        Assert.Equal(
            new Offset((142.0 - firstIconRenderBox.Size.Width) / 2.0, nextDestinationY + 16.0),
            firstIconRenderBox.LocalToGlobal(Offset.Zero));

        // The first label sits right below the first icon.
        RenderBox firstLabelRenderBox = LabelRenderBox(tester, "Abc");
        Assert.Equal(
            new Offset(
                (142.0 - firstLabelRenderBox.Size.Width) / 2.0,
                nextDestinationY + 16.0 + firstIconRenderBox.Size.Height),
            firstLabelRenderBox.LocalToGlobal(Offset.Zero));

        nextDestinationY += 16.0 + firstIconRenderBox.Size.Height + firstLabelRenderBox.Size.Height + 16.0;
        RenderBox secondIconRenderBox = IconRenderBox(tester, Icons.BookmarkBorder);
        Assert.Equal(
            new Offset((142.0 - secondIconRenderBox.Size.Width) / 2.0, nextDestinationY + 24.0),
            secondIconRenderBox.LocalToGlobal(Offset.Zero));

        nextDestinationY += 72.0;
        RenderBox thirdIconRenderBox = IconRenderBox(tester, Icons.StarBorder);
        Assert.Equal(
            new Offset((142.0 - thirdIconRenderBox.Size.Width) / 2.0, nextDestinationY + 24.0),
            thirdIconRenderBox.LocalToGlobal(Offset.Zero));

        nextDestinationY += 72.0;
        RenderBox fourthIconRenderBox = IconRenderBox(tester, Icons.Hotel);
        Assert.Equal(
            new Offset((142.0 - fourthIconRenderBox.Size.Width) / 2.0, nextDestinationY + 24.0),
            fourthIconRenderBox.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "Destination spacing is correct - [labelType]=selected, [textScaleFactor]=0.75")]
    public void DestinationSpacingIsCorrectLabelTypeSelectedTextScaleFactor0752()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpNavigationRail(
            tester,
            useMaterial3: false,
            textScaleFactor: 0.75,
            navigationRail: new NavigationRail(
                selectedIndex: 0,
                destinations: Destinations(),
                labelType: NavigationRailLabelType.Selected));

        // A smaller textScaleFactor will not reduce the default width of the rail
        // since there is a minWidth.
        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<NavigationRail>());
        Assert.Equal(72.0, renderBox.Size.Width);

        // The first destination is 8 from the top because of the default vertical
        // padding at the to of the rail.
        double nextDestinationY = 8.0;
        RenderBox firstIconRenderBox = IconRenderBox(tester, Icons.Favorite);
        RenderBox firstLabelRenderBox = LabelRenderBox(tester, "Abc");
        Assert.Equal(
            new Offset(
                (72.0 - firstIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (72.0 - firstIconRenderBox.Size.Height - firstLabelRenderBox.Size.Height) / 2.0),
            firstIconRenderBox.LocalToGlobal(Offset.Zero));
        Assert.Equal(
            new Offset(
                (72.0 - firstLabelRenderBox.Size.Width) / 2.0,
                nextDestinationY + (72.0 + firstIconRenderBox.Size.Height - firstLabelRenderBox.Size.Height) / 2.0),
            firstLabelRenderBox.LocalToGlobal(Offset.Zero));

        // The second destination is 72 below the first destination.
        nextDestinationY += 72.0;
        RenderBox secondIconRenderBox = IconRenderBox(tester, Icons.BookmarkBorder);
        Assert.Equal(
            new Offset(
                (72.0 - secondIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (72.0 - secondIconRenderBox.Size.Height) / 2.0),
            secondIconRenderBox.LocalToGlobal(Offset.Zero));

        // The third destination is 72 below the second destination.
        nextDestinationY += 72.0;
        RenderBox thirdIconRenderBox = IconRenderBox(tester, Icons.StarBorder);
        Assert.Equal(
            new Offset(
                (72.0 - thirdIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (72.0 - thirdIconRenderBox.Size.Height) / 2.0),
            thirdIconRenderBox.LocalToGlobal(Offset.Zero));

        // The fourth destination is 72 below the third destination.
        nextDestinationY += 72.0;
        RenderBox fourthIconRenderBox = IconRenderBox(tester, Icons.Hotel);
        Assert.Equal(
            new Offset(
                (72.0 - fourthIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (72.0 - fourthIconRenderBox.Size.Height) / 2.0),
            fourthIconRenderBox.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "Destination spacing is correct - [labelType]=all, [textScaleFactor]=1.0 (default)")]
    public void DestinationSpacingIsCorrectLabelTypeAllTextScaleFactor10Default2()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpNavigationRail(
            tester,
            useMaterial3: false,
            navigationRail: new NavigationRail(
                selectedIndex: 0,
                destinations: Destinations(),
                labelType: NavigationRailLabelType.All));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<NavigationRail>());
        Assert.Equal(72.0, renderBox.Size.Width);

        // The first destination is 8 from the top because of the default vertical
        // padding at the to of the rail.
        double nextDestinationY = 8.0;
        RenderBox firstIconRenderBox = IconRenderBox(tester, Icons.Favorite);
        RenderBox firstLabelRenderBox = LabelRenderBox(tester, "Abc");
        Assert.Equal(
            new Offset((72.0 - firstIconRenderBox.Size.Width) / 2.0, nextDestinationY + 16.0),
            firstIconRenderBox.LocalToGlobal(Offset.Zero));
        Assert.Equal(
            new Offset(
                (72.0 - firstLabelRenderBox.Size.Width) / 2.0,
                nextDestinationY + 16.0 + firstIconRenderBox.Size.Height),
            firstLabelRenderBox.LocalToGlobal(Offset.Zero));

        // The second destination is 72 below the first destination.
        nextDestinationY += 72.0;
        RenderBox secondIconRenderBox = IconRenderBox(tester, Icons.BookmarkBorder);
        RenderBox secondLabelRenderBox = LabelRenderBox(tester, "Def");
        Assert.Equal(
            new Offset((72.0 - secondIconRenderBox.Size.Width) / 2.0, nextDestinationY + 16.0),
            secondIconRenderBox.LocalToGlobal(Offset.Zero));
        Assert.Equal(
            new Offset(
                (72.0 - secondLabelRenderBox.Size.Width) / 2.0,
                nextDestinationY + 16.0 + secondIconRenderBox.Size.Height),
            secondLabelRenderBox.LocalToGlobal(Offset.Zero));

        // The third destination is 72 below the second destination.
        nextDestinationY += 72.0;
        RenderBox thirdIconRenderBox = IconRenderBox(tester, Icons.StarBorder);
        RenderBox thirdLabelRenderBox = LabelRenderBox(tester, "Ghi");
        Assert.Equal(
            new Offset((72.0 - thirdIconRenderBox.Size.Width) / 2.0, nextDestinationY + 16.0),
            thirdIconRenderBox.LocalToGlobal(Offset.Zero));
        Assert.Equal(
            new Offset(
                (72.0 - thirdLabelRenderBox.Size.Width) / 2.0,
                nextDestinationY + 16.0 + thirdIconRenderBox.Size.Height),
            thirdLabelRenderBox.LocalToGlobal(Offset.Zero));

        // The fourth destination is 72 below the third destination.
        nextDestinationY += 72.0;
        RenderBox fourthIconRenderBox = IconRenderBox(tester, Icons.Hotel);
        RenderBox fourthLabelRenderBox = LabelRenderBox(tester, "Jkl");
        Assert.Equal(
            new Offset((72.0 - fourthIconRenderBox.Size.Width) / 2.0, nextDestinationY + 16.0),
            fourthIconRenderBox.LocalToGlobal(Offset.Zero));
        Assert.Equal(
            new Offset(
                (72.0 - fourthLabelRenderBox.Size.Width) / 2.0,
                nextDestinationY + 16.0 + fourthIconRenderBox.Size.Height),
            fourthLabelRenderBox.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "Destination spacing is correct - [labelType]=all, [textScaleFactor]=3.0")]
    public void DestinationSpacingIsCorrectLabelTypeAllTextScaleFactor302()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpNavigationRail(
            tester,
            useMaterial3: false,
            textScaleFactor: 3.0,
            navigationRail: new NavigationRail(
                selectedIndex: 0,
                destinations: Destinations(),
                labelType: NavigationRailLabelType.All));

        // The rail and destinations sizes grow to fit the larger text labels.
        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<NavigationRail>());
        Assert.Equal(142.0, renderBox.Size.Width);

        // The first destination is 8 from the top because of the default vertical
        // padding at the to of the rail.
        double nextDestinationY = 8.0;
        RenderBox firstIconRenderBox = IconRenderBox(tester, Icons.Favorite);
        RenderBox firstLabelRenderBox = LabelRenderBox(tester, "Abc");
        Assert.Equal(
            new Offset((142.0 - firstIconRenderBox.Size.Width) / 2.0, nextDestinationY + 16.0),
            firstIconRenderBox.LocalToGlobal(Offset.Zero));
        Assert.Equal(
            new Offset(
                (142.0 - firstLabelRenderBox.Size.Width) / 2.0,
                nextDestinationY + 16.0 + firstIconRenderBox.Size.Height),
            firstLabelRenderBox.LocalToGlobal(Offset.Zero));

        nextDestinationY += 16.0 + firstIconRenderBox.Size.Height + firstLabelRenderBox.Size.Height + 16.0;
        RenderBox secondIconRenderBox = IconRenderBox(tester, Icons.BookmarkBorder);
        RenderBox secondLabelRenderBox = LabelRenderBox(tester, "Def");
        Assert.Equal(
            new Offset((142.0 - secondIconRenderBox.Size.Width) / 2.0, nextDestinationY + 16.0),
            secondIconRenderBox.LocalToGlobal(Offset.Zero));
        Assert.Equal(
            new Offset(
                (142.0 - secondLabelRenderBox.Size.Width) / 2.0,
                nextDestinationY + 16.0 + secondIconRenderBox.Size.Height),
            secondLabelRenderBox.LocalToGlobal(Offset.Zero));

        nextDestinationY += 16.0 + secondIconRenderBox.Size.Height + secondLabelRenderBox.Size.Height + 16.0;
        RenderBox thirdIconRenderBox = IconRenderBox(tester, Icons.StarBorder);
        RenderBox thirdLabelRenderBox = LabelRenderBox(tester, "Ghi");
        Assert.Equal(
            new Offset((142.0 - thirdIconRenderBox.Size.Width) / 2.0, nextDestinationY + 16.0),
            thirdIconRenderBox.LocalToGlobal(Offset.Zero));
        Assert.Equal(
            new Offset(
                (142.0 - thirdLabelRenderBox.Size.Width) / 2.0,
                nextDestinationY + 16.0 + thirdIconRenderBox.Size.Height),
            thirdLabelRenderBox.LocalToGlobal(Offset.Zero));

        nextDestinationY += 16.0 + thirdIconRenderBox.Size.Height + thirdLabelRenderBox.Size.Height + 16.0;
        RenderBox fourthIconRenderBox = IconRenderBox(tester, Icons.Hotel);
        RenderBox fourthLabelRenderBox = LabelRenderBox(tester, "Jkl");
        Assert.Equal(
            new Offset((142.0 - fourthIconRenderBox.Size.Width) / 2.0, nextDestinationY + 16.0),
            fourthIconRenderBox.LocalToGlobal(Offset.Zero));
        Assert.Equal(
            new Offset(
                (142.0 - fourthLabelRenderBox.Size.Width) / 2.0,
                nextDestinationY + 16.0 + fourthIconRenderBox.Size.Height),
            fourthLabelRenderBox.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "Destination spacing is correct - [labelType]=all, [textScaleFactor]=0.75")]
    public void DestinationSpacingIsCorrectLabelTypeAllTextScaleFactor0752()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpNavigationRail(
            tester,
            useMaterial3: false,
            textScaleFactor: 0.75,
            navigationRail: new NavigationRail(
                selectedIndex: 0,
                destinations: Destinations(),
                labelType: NavigationRailLabelType.All));

        // A smaller textScaleFactor will not reduce the default size of the rail.
        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<NavigationRail>());
        Assert.Equal(72.0, renderBox.Size.Width);

        // The first destination is 8 from the top because of the default vertical
        // padding at the to of the rail.
        double nextDestinationY = 8.0;
        RenderBox firstIconRenderBox = IconRenderBox(tester, Icons.Favorite);
        RenderBox firstLabelRenderBox = LabelRenderBox(tester, "Abc");
        Assert.Equal(
            new Offset((72.0 - firstIconRenderBox.Size.Width) / 2.0, nextDestinationY + 16.0),
            firstIconRenderBox.LocalToGlobal(Offset.Zero));
        Assert.Equal(
            new Offset(
                (72.0 - firstLabelRenderBox.Size.Width) / 2.0,
                nextDestinationY + 16.0 + firstIconRenderBox.Size.Height),
            firstLabelRenderBox.LocalToGlobal(Offset.Zero));

        // The second destination is 72 below the first destination.
        nextDestinationY += 72.0;
        RenderBox secondIconRenderBox = IconRenderBox(tester, Icons.BookmarkBorder);
        RenderBox secondLabelRenderBox = LabelRenderBox(tester, "Def");
        Assert.Equal(
            new Offset((72.0 - secondIconRenderBox.Size.Width) / 2.0, nextDestinationY + 16.0),
            secondIconRenderBox.LocalToGlobal(Offset.Zero));
        Assert.Equal(
            new Offset(
                (72.0 - secondLabelRenderBox.Size.Width) / 2.0,
                nextDestinationY + 16.0 + secondIconRenderBox.Size.Height),
            secondLabelRenderBox.LocalToGlobal(Offset.Zero));

        // The third destination is 72 below the second destination.
        nextDestinationY += 72.0;
        RenderBox thirdIconRenderBox = IconRenderBox(tester, Icons.StarBorder);
        RenderBox thirdLabelRenderBox = LabelRenderBox(tester, "Ghi");
        Assert.Equal(
            new Offset((72.0 - thirdIconRenderBox.Size.Width) / 2.0, nextDestinationY + 16.0),
            thirdIconRenderBox.LocalToGlobal(Offset.Zero));
        Assert.Equal(
            new Offset(
                (72.0 - thirdLabelRenderBox.Size.Width) / 2.0,
                nextDestinationY + 16.0 + thirdIconRenderBox.Size.Height),
            thirdLabelRenderBox.LocalToGlobal(Offset.Zero));

        // The fourth destination is 72 below the third destination.
        nextDestinationY += 72.0;
        RenderBox fourthIconRenderBox = IconRenderBox(tester, Icons.Hotel);
        RenderBox fourthLabelRenderBox = LabelRenderBox(tester, "Jkl");
        Assert.Equal(
            new Offset((72.0 - fourthIconRenderBox.Size.Width) / 2.0, nextDestinationY + 16.0),
            fourthIconRenderBox.LocalToGlobal(Offset.Zero));
        Assert.Equal(
            new Offset(
                (72.0 - fourthLabelRenderBox.Size.Width) / 2.0,
                nextDestinationY + 16.0 + fourthIconRenderBox.Size.Height),
            fourthLabelRenderBox.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName =
        "Destination spacing is correct for a compact rail - [preferredWidth]=56, [textScaleFactor]=1.0 (default)")]
    public void DestinationSpacingIsCorrectForACompactRailPreferredWidth56TextScaleFactor10Default2()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpNavigationRail(
            tester,
            useMaterial3: false,
            navigationRail: new NavigationRail(selectedIndex: 0, minWidth: 56.0, destinations: Destinations()));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<NavigationRail>());
        Assert.Equal(56.0, renderBox.Size.Width);

        // The first destination is 8 from the top because of the default vertical
        // padding at the to of the rail.
        double nextDestinationY = 8.0;
        RenderBox firstIconRenderBox = IconRenderBox(tester, Icons.Favorite);
        Assert.Equal(
            new Offset(
                (56.0 - firstIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (56.0 - firstIconRenderBox.Size.Height) / 2.0),
            firstIconRenderBox.LocalToGlobal(Offset.Zero));

        // The second destination is 56 below the first destination.
        nextDestinationY += 56.0;
        RenderBox secondIconRenderBox = IconRenderBox(tester, Icons.BookmarkBorder);
        Assert.Equal(
            new Offset(
                (56.0 - secondIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (56.0 - secondIconRenderBox.Size.Height) / 2.0),
            secondIconRenderBox.LocalToGlobal(Offset.Zero));

        // The third destination is 56 below the second destination.
        nextDestinationY += 56.0;
        RenderBox thirdIconRenderBox = IconRenderBox(tester, Icons.StarBorder);
        Assert.Equal(
            new Offset(
                (56.0 - thirdIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (56.0 - thirdIconRenderBox.Size.Height) / 2.0),
            thirdIconRenderBox.LocalToGlobal(Offset.Zero));

        // The fourth destination is 56 below the third destination.
        nextDestinationY += 56.0;
        RenderBox fourthIconRenderBox = IconRenderBox(tester, Icons.Hotel);
        Assert.Equal(
            new Offset(
                (56.0 - fourthIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (56.0 - fourthIconRenderBox.Size.Height) / 2.0),
            fourthIconRenderBox.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName =
        "Destination spacing is correct for a compact rail - [preferredWidth]=56, [textScaleFactor]=3.0")]
    public void DestinationSpacingIsCorrectForACompactRailPreferredWidth56TextScaleFactor302()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpNavigationRail(
            tester,
            useMaterial3: false,
            textScaleFactor: 3.0,
            navigationRail: new NavigationRail(selectedIndex: 0, minWidth: 56.0, destinations: Destinations()));

        // Since the rail is icon only, its preferred width should not be affected
        // by textScaleFactor.
        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<NavigationRail>());
        Assert.Equal(56.0, renderBox.Size.Width);

        // The first destination is 8 from the top because of the default vertical
        // padding at the to of the rail.
        double nextDestinationY = 8.0;
        RenderBox firstIconRenderBox = IconRenderBox(tester, Icons.Favorite);
        Assert.Equal(
            new Offset(
                (56.0 - firstIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (56.0 - firstIconRenderBox.Size.Height) / 2.0),
            firstIconRenderBox.LocalToGlobal(Offset.Zero));

        // The second destination is 56 below the first destination.
        nextDestinationY += 56.0;
        RenderBox secondIconRenderBox = IconRenderBox(tester, Icons.BookmarkBorder);
        Assert.Equal(
            new Offset(
                (56.0 - secondIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (56.0 - secondIconRenderBox.Size.Height) / 2.0),
            secondIconRenderBox.LocalToGlobal(Offset.Zero));

        // The third destination is 56 below the second destination.
        nextDestinationY += 56.0;
        RenderBox thirdIconRenderBox = IconRenderBox(tester, Icons.StarBorder);
        Assert.Equal(
            new Offset(
                (56.0 - thirdIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (56.0 - thirdIconRenderBox.Size.Height) / 2.0),
            thirdIconRenderBox.LocalToGlobal(Offset.Zero));

        // The fourth destination is 56 below the third destination.
        nextDestinationY += 56.0;
        RenderBox fourthIconRenderBox = IconRenderBox(tester, Icons.Hotel);
        Assert.Equal(
            new Offset(
                (56.0 - fourthIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (56.0 - fourthIconRenderBox.Size.Height) / 2.0),
            fourthIconRenderBox.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName =
        "Destination spacing is correct for a compact rail - [preferredWidth]=56, [textScaleFactor]=0.75")]
    public void DestinationSpacingIsCorrectForACompactRailPreferredWidth56TextScaleFactor0752()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpNavigationRail(
            tester,
            useMaterial3: false,
            textScaleFactor: 3.0,
            navigationRail: new NavigationRail(selectedIndex: 0, minWidth: 56.0, destinations: Destinations()));

        // Since the rail is icon only, its preferred width should not be affected
        // by textScaleFactor.
        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<NavigationRail>());
        Assert.Equal(56.0, renderBox.Size.Width);

        // The first destination is 8 from the top because of the default vertical
        // padding at the to of the rail.
        double nextDestinationY = 8.0;
        RenderBox firstIconRenderBox = IconRenderBox(tester, Icons.Favorite);
        Assert.Equal(
            new Offset(
                (56.0 - firstIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (56.0 - firstIconRenderBox.Size.Height) / 2.0),
            firstIconRenderBox.LocalToGlobal(Offset.Zero));

        // The second destination is 56 below the first destination.
        nextDestinationY += 56.0;
        RenderBox secondIconRenderBox = IconRenderBox(tester, Icons.BookmarkBorder);
        Assert.Equal(
            new Offset(
                (56.0 - secondIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (56.0 - secondIconRenderBox.Size.Height) / 2.0),
            secondIconRenderBox.LocalToGlobal(Offset.Zero));

        // The third destination is 56 below the second destination.
        nextDestinationY += 56.0;
        RenderBox thirdIconRenderBox = IconRenderBox(tester, Icons.StarBorder);
        Assert.Equal(
            new Offset(
                (56.0 - thirdIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (56.0 - thirdIconRenderBox.Size.Height) / 2.0),
            thirdIconRenderBox.LocalToGlobal(Offset.Zero));

        // The fourth destination is 56 below the third destination.
        nextDestinationY += 56.0;
        RenderBox fourthIconRenderBox = IconRenderBox(tester, Icons.Hotel);
        Assert.Equal(
            new Offset(
                (56.0 - fourthIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (56.0 - fourthIconRenderBox.Size.Height) / 2.0),
            fourthIconRenderBox.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "Group alignment works - [groupAlignment]=-1.0 (default)")]
    public void GroupAlignmentWorksGroupAlignment10Default2()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpNavigationRail(
            tester,
            useMaterial3: false,
            navigationRail: new NavigationRail(selectedIndex: 0, destinations: Destinations()));

        // The first destination is 8 from the top because of the default vertical
        // padding at the to of the rail.
        double nextDestinationY = 8.0;
        RenderBox firstIconRenderBox = IconRenderBox(tester, Icons.Favorite);
        Assert.Equal(
            new Offset(
                (72.0 - firstIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (72.0 - firstIconRenderBox.Size.Height) / 2.0),
            firstIconRenderBox.LocalToGlobal(Offset.Zero));

        // The second destination is 72 below the first destination.
        nextDestinationY += 72.0;
        RenderBox secondIconRenderBox = IconRenderBox(tester, Icons.BookmarkBorder);
        Assert.Equal(
            new Offset(
                (72.0 - secondIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (72.0 - secondIconRenderBox.Size.Height) / 2.0),
            secondIconRenderBox.LocalToGlobal(Offset.Zero));

        // The third destination is 72 below the second destination.
        nextDestinationY += 72.0;
        RenderBox thirdIconRenderBox = IconRenderBox(tester, Icons.StarBorder);
        Assert.Equal(
            new Offset(
                (72.0 - thirdIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (72.0 - thirdIconRenderBox.Size.Height) / 2.0),
            thirdIconRenderBox.LocalToGlobal(Offset.Zero));

        // The fourth destination is 72 below the third destination.
        nextDestinationY += 72.0;
        RenderBox fourthIconRenderBox = IconRenderBox(tester, Icons.Hotel);
        Assert.Equal(
            new Offset(
                (72.0 - fourthIconRenderBox.Size.Width) / 2.0,
                nextDestinationY + (72.0 - fourthIconRenderBox.Size.Height) / 2.0),
            fourthIconRenderBox.LocalToGlobal(Offset.Zero));
    }

    /// Regression test for https://github.com/flutter/flutter/issues/65657
    [Fact(DisplayName = "Extended rail transition does not jump from the beginning")]
    public void ExtendedRailTransitionDoesNotJumpFromTheBeginning2()
    {
        using FrameworkDartTester tester = CreateTester();
        bool extended = false;
        StateSetter stateSetter = null!;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new StatefulBuilder(builder: (_, setState) =>
            {
                stateSetter = setState;
                return new Scaffold(body: new Row(children: [
                    new NavigationRail(
                        selectedIndex: 0,
                        destinations: [
                            new NavigationRailDestination(
                                icon: new Icon(Icons.FavoriteBorder),
                                selectedIcon: new Icon(Icons.Favorite),
                                label: new Text("Abc")),
                            new NavigationRailDestination(
                                icon: new Icon(Icons.BookmarkBorder),
                                selectedIcon: new Icon(Icons.Bookmark),
                                label: new Text("Longer Label"))
                        ],
                        extended: extended),
                    new Expanded(child: new Text("body"))
                ]));
            })));

        Finder rail = Find.ByType<NavigationRail>();

        // Before starting the animation, the rail has a width of 72.
        Assert.Equal(72.0, tester.GetSize(rail).Width);

        stateSetter(() =>
        {
            extended = true;
        });

        tester.Pump();
        // Create very close to 0, but non-zero, animation value.
        tester.Pump(Ms(1));
        // Expect that it has started to extend.
        Assert.True(tester.GetSize(rail).Width > 72.0);
        // Expect that it has only extended by a small amount, or that the first
        // frame does not jump. This helps verify that it is a smooth animation.
        Near(72.0, tester.GetSize(rail).Width, 1.0);
    }

    [Fact(DisplayName = "NavigationRailDestination adds circular indicator when no labels are present")]
    public void NavigationRailDestinationAddsCircularIndicatorWhenNoLabelsArePresent()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpNavigationRail(
            tester,
            useMaterial3: false,
            navigationRail: new NavigationRail(
                useIndicator: true,
                labelType: NavigationRailLabelType.None,
                selectedIndex: 0,
                destinations: [
                    new NavigationRailDestination(
                        icon: new Icon(Icons.FavoriteBorder),
                        selectedIcon: new Icon(Icons.Favorite),
                        label: new Text("Abc")),
                    new NavigationRailDestination(
                        icon: new Icon(Icons.BookmarkBorder),
                        selectedIcon: new Icon(Icons.Bookmark),
                        label: new Text("Def")),
                    new NavigationRailDestination(
                        icon: new Icon(Icons.StarBorder),
                        selectedIcon: new Icon(Icons.Star),
                        label: new Text("Ghi"))
                ]));

        NavigationIndicator indicator = tester.Widget<NavigationIndicator>(Find.ByType<NavigationIndicator>().First);

        Assert.Equal(56.0, indicator.Width);
        Assert.Equal(56.0, indicator.Height);
    }

    private static TestSemantics ExpectedSemantics(bool scrollable = false)
    {
        List<TestSemantics> destinations = [
            new TestSemantics(
                role: SemanticsRole.TabBar,
                children: [
                    new TestSemantics(
                        role: SemanticsRole.Tab,
                        flags: SemanticsFlags.HasSelectedState
                        | SemanticsFlags.IsSelected
                        | SemanticsFlags.IsFocusable,
                        actions: SemanticsActions.Tap | SemanticsActions.Focus,
                        label: $"Abc{(false ? "" : "\nTab 1 of 4")}",
                        textDirection: TextDirection.Ltr),
                    new TestSemantics(
                        role: SemanticsRole.Tab,
                        flags: SemanticsFlags.IsFocusable | SemanticsFlags.HasSelectedState,
                        actions: SemanticsActions.Tap | SemanticsActions.Focus,
                        label: $"Def{(false ? "" : "\nTab 2 of 4")}",
                        textDirection: TextDirection.Ltr),
                    new TestSemantics(
                        role: SemanticsRole.Tab,
                        flags: SemanticsFlags.IsFocusable | SemanticsFlags.HasSelectedState,
                        actions: SemanticsActions.Tap | SemanticsActions.Focus,
                        label: $"Ghi{(false ? "" : "\nTab 3 of 4")}",
                        textDirection: TextDirection.Ltr),
                    new TestSemantics(
                        role: SemanticsRole.Tab,
                        flags: SemanticsFlags.IsFocusable | SemanticsFlags.HasSelectedState,
                        actions: SemanticsActions.Tap | SemanticsActions.Focus,
                        label: $"Jkl{(false ? "" : "\nTab 4 of 4")}",
                        textDirection: TextDirection.Ltr)
                ])
        ];

        if (scrollable)
        {
            destinations = [new TestSemantics(flags: SemanticsFlags.HasImplicitScrolling, children: destinations)];
        }

        return TestSemantics.Root(children: [
            new TestSemantics(
                textDirection: TextDirection.Ltr,
                children: [
                    new TestSemantics(children: [
                        new TestSemantics(children: [
                            new TestSemantics(
                                flags: SemanticsFlags.ScopesRoute,
                                children: [
                                    new TestSemantics(children: destinations),
                                    new TestSemantics(label: "body", textDirection: TextDirection.Ltr)
                                ])
                        ])
                    ])
                ])
        ]);
    }

    private static List<NavigationRailDestination> Destinations()
    {
        return [
            new NavigationRailDestination(
                icon: new Icon(Icons.FavoriteBorder),
                selectedIcon: new Icon(Icons.Favorite),
                label: new Text("Abc")),
            new NavigationRailDestination(
                icon: new Icon(Icons.BookmarkBorder),
                selectedIcon: new Icon(Icons.Bookmark),
                label: new Text("Def")),
            new NavigationRailDestination(
                icon: new Icon(Icons.StarBorder),
                selectedIcon: new Icon(Icons.Star),
                label: new Text("Ghi")),
            new NavigationRailDestination(
                icon: new Icon(Icons.Hotel),
                selectedIcon: new Icon(Icons.Home),
                label: new Text("Jkl"))
        ];
    }

    private static void PumpNavigationRail(
        FrameworkDartTester tester,
        NavigationRail navigationRail,
        double textScaleFactor = 1.0,
        bool useMaterial3 = true,
        NavigationRailThemeData? navigationRailTheme = null)
    {
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: useMaterial3, navigationRailTheme: navigationRailTheme),
            home: new Builder(builder: _ =>
            {
                return MediaQuery.WithClampedTextScaling(
                    minScaleFactor: textScaleFactor,
                    maxScaleFactor: textScaleFactor,
                    child: new Scaffold(body: new Row(children: [
                        navigationRail,
                        new Expanded(child: new Text("body"))
                    ])));
            })));
    }

    private static void PumpLocalizedTestRail(
        FrameworkDartTester tester,
        NavigationRailLabelType? labelType = null,
        bool extended = false,
        bool scrollable = false)
    {
        tester.PumpWidget(new Localizations(
            locale: new Locale("en", "US"),
            delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
            child: new MaterialApp(home: new Scaffold(body: new Row(children: [
                new NavigationRail(
                    selectedIndex: 0,
                    extended: extended,
                    destinations: Destinations(),
                    labelType: labelType,
                    scrollable: scrollable),
                new Expanded(child: new Text("body"))
            ])))));
    }

    private static RenderBox IconRenderBox(FrameworkDartTester tester, IconData iconData)
    {
        return tester.FirstRenderObject<RenderBox>(Find.Descendant(
            of: Find.ByIcon(iconData),
            matching: Find.ByType<RichText>()));
    }

    private static RenderBox LabelRenderBox(FrameworkDartTester tester, string text)
    {
        return tester.FirstRenderObject<RenderBox>(Find.Descendant(
            of: Find.Text(text),
            matching: Find.ByType<RichText>()));
    }

    private static double? LabelOpacity(FrameworkDartTester tester, string text)
    {
        // We search for both Visibility and FadeTransition since in some
        // cases opacity is animated, in other it's not.
        IEnumerable<Visibility> visibilityWidgets = tester.WidgetList<Visibility>(Find.Ancestor(
            of: Find.Text(text),
            matching: Find.ByType<Visibility>()));
        if (visibilityWidgets.Any())
        {
            return visibilityWidgets.Single().Visible ? 1.0 : 0.0;
        }

        FadeTransition fadeTransitionWidget = tester.Widget<FadeTransition>(Find.Ancestor(
            of: Find.Text(text),
            matching: Find.ByType<FadeTransition>()).First);
        return fadeTransitionWidget.Opacity.Value;
    }

    private static Widget BuildWidget(Widget child, bool useMaterial3 = true, bool isRTL = false)
    {
        return new MaterialApp(
            theme: new ThemeData(useMaterial3: useMaterial3),
            home: new Directionality(
                textDirection: isRTL ? TextDirection.Rtl : TextDirection.Ltr,
                child: new Scaffold(body: new Row(children: [child, new Expanded(child: new Text("body"))]))));
    }
}
