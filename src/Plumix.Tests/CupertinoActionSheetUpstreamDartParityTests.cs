using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartMatchers;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/action_sheet_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoActionSheetUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Action sheet text styles are correct when both title and message are included")]
    public void ActionSheetTextStylesAreCorrectWhenBothTitleAndMessageAreIncluded()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(CreateAppWithButtonThatLaunchesActionSheet(new CupertinoActionSheet(
            title: new Text("Action Sheet"),
            message: new Text("An action sheet"))));

        tester.Tap(Find.Text("Go"));
        tester.Pump();

        DefaultTextStyle titleStyle = tester.FirstWidget<DefaultTextStyle>(
            Find.WidgetWithText<DefaultTextStyle>("Action Sheet"));
        DefaultTextStyle messageStyle = tester.FirstWidget<DefaultTextStyle>(
            Find.WidgetWithText<DefaultTextStyle>("An action sheet"));

        Assert.Equal(FontWeight.W600, titleStyle.Style.FontWeight);
        Assert.Equal(FontWeight.W400, messageStyle.Style.FontWeight);
    }

    [Fact(DisplayName = "Action sheet text styles are correct when title but no message is included")]
    public void ActionSheetTextStylesAreCorrectWhenTitleButNoMessageIsIncluded()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            CreateAppWithButtonThatLaunchesActionSheet(new CupertinoActionSheet(title: new Text("Action Sheet"))));

        tester.Tap(Find.Text("Go"));
        tester.Pump();

        DefaultTextStyle titleStyle = tester.FirstWidget<DefaultTextStyle>(
            Find.WidgetWithText<DefaultTextStyle>("Action Sheet"));

        Assert.Equal(FontWeight.W400, titleStyle.Style.FontWeight);
    }

    [Fact(DisplayName = "Action sheet text styles are correct when message but no title is included")]
    public void ActionSheetTextStylesAreCorrectWhenMessageButNoTitleIsIncluded()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            CreateAppWithButtonThatLaunchesActionSheet(new CupertinoActionSheet(message: new Text("An action sheet"))));

        tester.Tap(Find.Text("Go"));
        tester.Pump();

        DefaultTextStyle messageStyle = tester.FirstWidget<DefaultTextStyle>(
            Find.WidgetWithText<DefaultTextStyle>("An action sheet"));

        Assert.Equal(FontWeight.W600, messageStyle.Style.FontWeight);
    }

    [Fact(DisplayName = "Action sheet height is correct when given infinite vertical space")]
    public void ActionSheetHeightIsCorrectWhenGivenInfiniteVerticalSpace()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(CreateAppWithButtonThatLaunchesActionSheet(new Column(children: [
            new CupertinoActionSheet(actions: [
                new CupertinoActionSheetAction(child: new Text("One"), onPressed: () => { }),
                new CupertinoActionSheetAction(child: new Text("Two"), onPressed: () => { })
            ])
        ])));

        tester.Tap(Find.Text("Go"));
        tester.Pump();

        Near(130.64, tester.GetSize(Find.ByType<CupertinoActionSheet>()).Height);
    }

    [Fact(DisplayName = "2 action buttons with cancel button")]
    public void Test2ActionButtonsWithCancelButton()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(CreateAppWithButtonThatLaunchesActionSheet(new CupertinoActionSheet(
            title: new Text("The title"),
            message: new Text(string.Concat(Enumerable.Repeat("Very long content", 200))),
            actions: [
                new CupertinoActionSheetAction(child: new Text("One"), onPressed: () => { }),
                new CupertinoActionSheetAction(child: new Text("Two"), onPressed: () => { })
            ],
            cancelButton: new CupertinoActionSheetAction(child: new Text("Cancel"), onPressed: () => { }))));

        tester.Tap(Find.Text("Go"));
        tester.Pump();

        Near(84.0, FindScrollableActionsSectionRenderBox(tester).Size.Height);
    }

    [Fact(DisplayName = "3 action buttons with cancel button")]
    public void Test3ActionButtonsWithCancelButton()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(CreateAppWithButtonThatLaunchesActionSheet(new CupertinoActionSheet(
            title: new Text("The title"),
            message: new Text(string.Concat(Enumerable.Repeat("Very long content", 200))),
            actions: [
                new CupertinoActionSheetAction(child: new Text("One"), onPressed: () => { }),
                new CupertinoActionSheetAction(child: new Text("Two"), onPressed: () => { }),
                new CupertinoActionSheetAction(child: new Text("Three"), onPressed: () => { })
            ],
            cancelButton: new CupertinoActionSheetAction(child: new Text("Cancel"), onPressed: () => { }))));

        tester.Tap(Find.Text("Go"));
        tester.Pump();

        Near(84.0, FindScrollableActionsSectionRenderBox(tester).Size.Height);
    }

    [Fact(DisplayName = "1 action button without cancel button")]
    public void Test1ActionButtonWithoutCancelButton()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(CreateAppWithButtonThatLaunchesActionSheet(new CupertinoActionSheet(
            title: new Text("The title"),
            message: new Text(string.Concat(Enumerable.Repeat("Very long content", 200))),
            actions: [new CupertinoActionSheetAction(child: new Text("One"), onPressed: () => { })])));

        tester.Tap(Find.Text("Go"));
        tester.Pump();

        Assert.Equal(57.17, FindScrollableActionsSectionRenderBox(tester).Size.Height);
    }

    [Fact(DisplayName = "2+ action buttons without cancel button")]
    public void Test2ActionButtonsWithoutCancelButton()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(CreateAppWithButtonThatLaunchesActionSheet(new CupertinoActionSheet(
            title: new Text("The title"),
            message: new Text(string.Concat(Enumerable.Repeat("Very long content", 200))),
            actions: [
                new CupertinoActionSheetAction(child: new Text("One"), onPressed: () => { }),
                new CupertinoActionSheetAction(child: new Text("Two"), onPressed: () => { })
            ])));

        tester.Tap(Find.Text("Go"));
        tester.Pump();

        Near(84.0, FindScrollableActionsSectionRenderBox(tester).Size.Height);
    }

    [Fact(DisplayName = "Action sheet with just cancel button is correct")]
    public void ActionSheetWithJustCancelButtonIsCorrect()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(CreateAppWithButtonThatLaunchesActionSheet(new CupertinoActionSheet(
            cancelButton: new CupertinoActionSheetAction(
            child: new Text("Cancel"),
            onPressed: () => { }))));

        tester.Tap(Find.Text("Go"));
        tester.Pump();

        // The action sheet consists of only a cancel button, so the height should
        // be cancel button height + padding.
        // top edge padding, since the screen has no top view padding
        double expectedHeight = 57.17 + 8 + 8;
        Assert.Equal(expectedHeight, tester.GetSize(Find.ByType<CupertinoActionSheet>()).Height);
        Assert.Equal(600.0, tester.GetSize(Find.ByType<CupertinoActionSheet>()).Width);
    }

    [Fact(DisplayName = "Layout is correct when cancel button is present")]
    public void LayoutIsCorrectWhenCancelButtonIsPresent()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(CreateAppWithButtonThatLaunchesActionSheet(new CupertinoActionSheet(
            title: new Text("The title"),
            message: new Text("The message"),
            actions: [
                new CupertinoActionSheetAction(child: new Text("One"), onPressed: () => { }),
                new CupertinoActionSheetAction(child: new Text("Two"), onPressed: () => { })
            ],
            cancelButton: new CupertinoActionSheetAction(child: new Text("Cancel"), onPressed: () => { }))));

        tester.Tap(Find.Text("Go"));

        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        Near(592.0, tester.GetBottomLeft(Find.WidgetWithText<CupertinoActionSheetAction>("Cancel")).Dy);
        Near(469.36, tester.GetBottomLeft(Find.WidgetWithText<CupertinoActionSheetAction>("One")).Dy);
        Near(526.83, tester.GetBottomLeft(Find.WidgetWithText<CupertinoActionSheetAction>("Two")).Dy);
    }

    private static void VerifyMaximumSize(
        FrameworkDartTester tester,
        Size viewSize,
        EdgeInsets viewPadding,
        Size expectedSize)
    {
        tester.SetSurfaceSize(viewSize);
        AddTearDown(() => tester.SetSurfaceSize(null));

        tester.PumpWidget(new OverrideMediaQuery(
            transformer: data =>
            {
                return data.CopyWith(size: viewSize, viewPadding: viewPadding, padding: viewPadding);
            },
            child: CreateAppWithButtonThatLaunchesActionSheet(new CupertinoActionSheet(actions: Enumerable.Range(0, 20)
                .Select<int, Widget>(i => new CupertinoActionSheetAction(
                    onPressed: () => { },
                    child: new Text($"Button {i}")))
                .ToList()))));

        tester.Tap(Find.Text("Go"));
        tester.PumpAndSettle();

        Finder mainSheet = Find.ByElementPredicate(element =>
        {
            return element.Widget is ActionSheetMainSheet;
        });
        Assert.Equal(expectedSize, tester.GetSize(mainSheet));
    }

    [Fact(DisplayName = "The maximum size is correct on iPhone SE gen 3")]
    public void TheMaximumSizeIsCorrectOnIPhoneSEGen3()
    {
        using FrameworkDartTester tester = CreateTester();
        double expectedHeight = 667 - 20 - 20 - 8.0; // Bottom edge padding
        VerifyMaximumSize(
            tester,
            viewSize: new Size(375, 667),
            viewPadding: EdgeInsets.FromLTRB(0, 20, 0, 0),
            expectedSize: new Size(359, expectedHeight));
    }

    [Fact(DisplayName = "The maximum size is correct on iPhone 13 Pro")]
    public void TheMaximumSizeIsCorrectOnIPhone13Pro()
    {
        using FrameworkDartTester tester = CreateTester();
        double expectedHeight = 844 - 47 - 47 - 34.0; // Bottom view padding
        VerifyMaximumSize(
            tester,
            viewSize: new Size(390, 844),
            viewPadding: EdgeInsets.FromLTRB(0, 47, 0, 34),
            expectedSize: new Size(374, expectedHeight));
    }

    [Fact(DisplayName = "The maximum size is correct on iPhone 15 Plus")]
    public void TheMaximumSizeIsCorrectOnIPhone15Plus()
    {
        using FrameworkDartTester tester = CreateTester();
        double expectedHeight = 932 - 59 - 54 - 34.0; // Bottom view padding
        VerifyMaximumSize(
            tester,
            viewSize: new Size(430, 932),
            viewPadding: EdgeInsets.FromLTRB(0, 59, 0, 34),
            expectedSize: new Size(414, expectedHeight));
    }

    [Fact(DisplayName = "The maximum size is correct on iPhone 13 Pro landscape")]
    public void TheMaximumSizeIsCorrectOnIPhone13ProLandscape()
    {
        using FrameworkDartTester tester = CreateTester();
        double expectedWidth = 390 - 8 * 2.0; // Edge padding
        double expectedHeight = 390 - 8 - 21.0; // Bottom view padding
        VerifyMaximumSize(
            tester,
            viewSize: new Size(844, 390),
            viewPadding: EdgeInsets.FromLTRB(47, 0, 47, 21),
            expectedSize: new Size(expectedWidth, expectedHeight));
    }

    [DebugOnlyFact(DisplayName = "Hovering over Cupertino action sheet action updates cursor to clickable on Web")]
    public void HoveringOverCupertinoActionSheetActionUpdatesCursorToClickableOnWeb()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(CreateAppWithButtonThatLaunchesActionSheet(new CupertinoActionSheet(
            title: new Text("The title"),
            message: new Text("Message"),
            actions: [new CupertinoActionSheetAction(child: new Text("One"), onPressed: () => { })])));
        tester.Tap(Find.Text("Go"));
        tester.Pump();

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: new Offset(10, 10));
        tester.PumpAndSettle();
        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));

        Offset actionSheetAction = tester.GetCenter(Find.Text("One"));
        gesture.MoveTo(actionSheetAction);
        tester.PumpAndSettle();
        Assert.Equal(
            false ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
            ActiveCursor(gesture));
    }

    [DebugOnlyFact(DisplayName = "CupertinoActionSheet action cursor behavior")]
    public void CupertinoActionSheetActionCursorBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        SystemMouseCursor customCursor = SystemMouseCursors.Grab;

        tester.PumpWidget(CreateAppWithButtonThatLaunchesActionSheet(new CupertinoActionSheet(
            title: new Text("The title"),
            message: new Text("Message"),
            actions: [
                new CupertinoActionSheetAction(
                    mouseCursor: customCursor,
                    onPressed: () => { },
                    child: new Text("One"))
            ])));
        tester.Tap(Find.Text("Go"));
        tester.Pump();

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: new Offset(10, 10));
        tester.PumpAndSettle();
        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));

        Offset actionSheetAction = tester.GetCenter(Find.Text("One"));
        gesture.MoveTo(actionSheetAction);
        tester.PumpAndSettle();
        Assert.Equal(customCursor, ActiveCursor(gesture));
    }

    [Fact(DisplayName = "CupertinoActionSheetAction has correct focused appearance with custom focus color")]
    public void CupertinoActionSheetActionHasCorrectFocusedAppearanceWithCustomFocusColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "CupertinoActionSheetAction");

        AddTearDown(() => focusNode.Dispose());

        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;

        var focusColor = new Color(0xffffaaaa);

        Color defaultDarkFocusColor = HSLColor.FromColor(
            focusColor.WithOpacity(CupertinoConstants.CupertinoButtonTintedOpacityDark)).ToColor();

        tester.PumpWidget(CreateAppWithButtonThatLaunchesActionSheet(
            new CupertinoActionSheet(
                title: new Text("Title"),
                message: new Text("Message"),
                actions: [
                    new CupertinoActionSheetAction(onPressed: () => { }, child: new Text("One")),
                    new CupertinoActionSheetAction(onPressed: () => { }, child: new Text("Two"))
                ],
                cancelButton: new CupertinoActionSheetAction(
                    onPressed: () => { },
                    focusNode: focusNode,
                    focusColor: focusColor,
                    child: new Text("Cancel"))),
            brightness: Brightness.Dark));

        tester.Tap(Find.Text("Go"));
        tester.PumpAndSettle();

        Finder decoratedBoxFinder = Find.Descendant(
            of: Find.ByType<CupertinoActionSheetAction>(),
            matching: Find.ByType<DecoratedBox>());

        Finds.Nothing(decoratedBoxFinder);

        focusNode.RequestFocus();
        tester.PumpAndSettle();

        Finds.OneWidget(decoratedBoxFinder);

        var decoration = (BoxDecoration)tester.Widget<DecoratedBox>(decoratedBoxFinder).Decoration;

        Assert.Equal(defaultDarkFocusColor, decoration.Color);

        focusNode.Unfocus();
        tester.PumpAndSettle();

        Finds.Nothing(decoratedBoxFinder);
    }

    private static RenderBox FindScrollableActionsSectionRenderBox(FrameworkDartTester tester)
    {
        RenderObject actionsSection = tester.RenderObject<RenderObject>(Find.ByElementPredicate(element =>
        {
            return element.Widget is ActionSheetActionSection;
        }));
        Assert.True(actionsSection is RenderBox);
        return ((RenderBox)actionsSection);
    }

    private static Widget CreateAppWithButtonThatLaunchesActionSheet(
        Widget actionSheet,
        Brightness brightness = Brightness.Light)
    {
        return new CupertinoApp(
            theme: new CupertinoThemeData(brightness: brightness),
            home: new Center(child: new Builder(builder: context =>
            {
                return new CupertinoButton(
                    onPressed: () =>
                    {
                        CupertinoDialogs.ShowCupertinoModalPopup<object?>(
                            context: context,
                            builder: _ =>
                            {
                                return actionSheet;
                            });
                    },
                    child: new Text("Go"));
            })));
    }

    private sealed class TestScaffoldApp : StatefulWidget
    {
        public TestScaffoldApp(CupertinoThemeData theme, Widget actionSheet, Key? key = null) : base(key: key)
        {
            Theme = theme;
            ActionSheet = actionSheet;
        }

        public CupertinoThemeData Theme { get; }

        public Widget ActionSheet { get; }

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
                            CupertinoDialogs.ShowCupertinoModalPopup<object?>(
                                context: context,
                                builder: _ =>
                                {
                                    return Widget.ActionSheet;
                                });
                        },
                        child: new Text("Go"))))));
        }
    }

    private sealed class OverrideMediaQuery : StatelessWidget
    {
        public OverrideMediaQuery(
            Func<MediaQueryData, MediaQueryData> transformer,
            Widget child,
            Key? key = null) : base(key: key)
        {
            Transformer = transformer;
            Child = child;
        }

        public Func<MediaQueryData, MediaQueryData> Transformer { get; }

        public Widget Child { get; }

        public override Widget Build(BuildContext context)
        {
            MediaQueryData currentData = MediaQuery.Of(context);
            return new MediaQuery(data: Transformer(currentData), child: Child);
        }
    }
}
