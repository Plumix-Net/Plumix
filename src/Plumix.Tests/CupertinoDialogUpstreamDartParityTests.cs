using Plumix.Cupertino;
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

// Dart parity source: cupertino_ui/test/dialog_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoDialogUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Actions section height for 2 side-by-side buttons is height of tallest button.")]
    public void ActionsSectionHeightFor2SideBySideButtonsIsHeightOfTallestButton()
    {
        using FrameworkDartTester tester = CreateTester();
        var scrollController = new ScrollController();
        AddTearDown(() => scrollController.Dispose());
        // Will be set when the dialog builder runs. Needs a BuildContext.
        double dividerWidth = default;
        tester.PumpWidget(CreateAppWithButtonThatLaunchesDialog(dialogBuilder: _ =>
        {
            dividerWidth = 0.3;
            return new CupertinoAlertDialog(
                title: new Text("The Title"),
                content: new Text("The message"),
                actions: [
                    new CupertinoDialogAction(child: new Text("OK")),
                    new CupertinoDialogAction(isDestructiveAction: true, child: new Text("Cancel"))
                ],
                scrollController: scrollController);
        }));

        tester.Tap(Find.Text("Go"));
        tester.Pump();

        RenderBox okButtonBox = FindActionButtonRenderBoxByTitle(tester, "OK");
        RenderBox cancelButtonBox = FindActionButtonRenderBoxByTitle(tester, "Cancel");
        RenderBox actionsSectionBox = FindScrollableActionsSectionRenderBox(tester);

        Assert.Equal(cancelButtonBox.Size.Width, okButtonBox.Size.Width);

        Assert.Equal(
            okButtonBox.Size.Width + cancelButtonBox.Size.Width + dividerWidth,
            actionsSectionBox.Size.Width);

        Assert.Equal(Math.Max(okButtonBox.Size.Height, cancelButtonBox.Size.Height), actionsSectionBox.Size.Height);
    }

    [Fact(DisplayName =
        "Actions section height for 2 stacked buttons without enough room and large accessibility font is 50% "
        + "of dialog height.")]
    public void ActionsSectionHeightFor2StackedButtonsWithoutEnoughRoomAndLargeAccessibilityFontIs50OfDial()
    {
        using FrameworkDartTester tester = CreateTester();
        var scrollController = new ScrollController();
        AddTearDown(() => scrollController.Dispose());
        tester.PumpWidget(CreateAppWithButtonThatLaunchesDialog(dialogBuilder: _ =>
        {
            return MediaQuery.WithClampedTextScaling(
                minScaleFactor: 3.0,
                maxScaleFactor: 3.0,
                child: new CupertinoAlertDialog(
                    title: new Text("The Title"),
                    content: new Text(string.Concat(Enumerable.Repeat("The message\n", 20))),
                    actions: [
                        new CupertinoDialogAction(child: new Text("This button is multi line")),
                        new CupertinoDialogAction(
                            isDestructiveAction: true,
                            child: new Text("This button is multi line"))
                    ],
                    scrollController: scrollController));
        }));

        tester.Tap(Find.Text("Go"));
        tester.PumpAndSettle();

        RenderBox actionsSectionBox = FindScrollableActionsSectionRenderBox(tester);

        // The two multiline buttons with large text are taller than 50% of the
        // dialog height, but with the accessibility layout policy, the 2 buttons
        // should be in a scrollable area equal to half the dialog height.
        Assert.Equal(280.0 - 24.0, actionsSectionBox.Size.Height);
    }

    [Fact(DisplayName = "CupertinoAlertDialog scrollbars controllers should be different")]
    public void CupertinoAlertDialogScrollbarsControllersShouldBeDifferent()
    {
        using FrameworkDartTester tester = CreateTester();
        // https://github.com/flutter/flutter/pull/81278
        tester.PumpWidget(new CupertinoApp(home: new MediaQuery(
            data: new MediaQueryData(),
            child: new CupertinoAlertDialog(
                actions: [new CupertinoDialogAction(child: new Text("OK"))],
                content: new Placeholder(fallbackHeight: 200.0)))));

        List<CupertinoScrollbar> scrollbars = Find.Descendant(
            of: Find.ByType<CupertinoAlertDialog>(),
            matching: Find.ByType<CupertinoScrollbar>()).Evaluate().Select(
                e => ((CupertinoScrollbar)e.Widget)).ToList();

        Assert.Equal(2, scrollbars.Count);
        Assert.True(!Equals(scrollbars[0].Controller, scrollbars[1].Controller));
    }

    [Fact(DisplayName = "positioning using Directionality")]
    public void PositioningUsingDirectionality()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(
            builder: (_, child) =>
            {
                return new MediaQuery(
                    data: new MediaQueryData(
                        Size: new Size(800, 600),
                        DisplayFeatures: [
                            new DisplayFeature(
                                Bounds: Rect.FromLTRB(390, 0, 410, 600),
                                Type: DisplayFeatureType.Hinge,
                                State: DisplayFeatureState.Unknown)
                        ]),
                    child: new Directionality(textDirection: TextDirection.Rtl, child: child!));
            },
            home: new Center(child: new Text("Test"))));

        BuildContext context = tester.Element(Find.Text("Test"));
        CupertinoDialogs.ShowCupertinoDialog<object?>(
            context: context,
            builder: _ =>
            {
                return new Placeholder();
            });
        tester.PumpAndSettle();

        // Should take the right side of the screen
        Assert.Equal(new Offset(410.0, 0.0), tester.GetTopLeft(Find.ByType<Placeholder>()));
        Assert.Equal(new Offset(800.0, 600.0), tester.GetBottomRight(Find.ByType<Placeholder>()));
    }

    private static RenderBox FindActionButtonRenderBoxByTitle(FrameworkDartTester tester, string title)
    {
        RenderObject buttonBox = tester.RenderObject<RenderObject>(Find.WidgetWithText<CupertinoDialogAction>(title));
        Assert.True(buttonBox is RenderBox);
        return ((RenderBox)buttonBox);
    }

    private static RenderBox FindScrollableActionsSectionRenderBox(FrameworkDartTester tester)
    {
        RenderObject actionsSection = tester.RenderObject<RenderObject>(Find.ByElementPredicate(element =>
        {
            return element.Widget is CupertinoAlertActionSection;
        }));
        Assert.True(actionsSection is RenderBox);
        return ((RenderBox)actionsSection);
    }

    private static Widget CreateAppWithButtonThatLaunchesDialog(WidgetBuilder dialogBuilder)
    {
        return new CupertinoApp(home: new Center(child: new Builder(builder: context =>
        {
            return new CupertinoButton(
                onPressed: () =>
                {
                    CupertinoDialogs.ShowCupertinoDialog<object?>(context: context, builder: dialogBuilder);
                },
                child: new Text("Go"));
        })));
    }

    private sealed class TestScaffoldApp : StatefulWidget
    {
        public TestScaffoldApp(CupertinoThemeData theme, Widget dialog, Key? key = null) : base(key: key)
        {
            Theme = theme;
            Dialog = dialog;
        }

        public CupertinoThemeData Theme { get; }

        public Widget Dialog { get; }

        public override TestScaffoldAppState CreateState() => new TestScaffoldAppState();
    }

    private sealed class TestScaffoldAppState : State<TestScaffoldApp>
    {
        private bool _pressedButton = false;

        public override Widget Build(BuildContext context)
        {
            return new CupertinoApp(
                debugShowCheckedModeBanner: false,
                theme: Widget.Theme,
                home: new Builder(builder: context => new CupertinoPageScaffold(child: new Center(child: _pressedButton
                    ? new Container()
                    : new CupertinoButton(
                        onPressed: () =>
                        {
                            SetState(() =>
                            {
                                _pressedButton = true;
                            });
                            CupertinoDialogs.ShowCupertinoDialog<object?>(
                                context: context,
                                builder: _ =>
                                {
                                    return Widget.Dialog;
                                });
                        },
                        child: new Text("Go"))))));
        }
    }
}
