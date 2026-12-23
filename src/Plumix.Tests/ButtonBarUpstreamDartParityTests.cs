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

// Dart parity source: material_ui/test/button_bar_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ButtonBarUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "ButtonBar default control smoketest")]
    public void ButtonBarDefaultControlSmoketest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(textDirection: TextDirection.Ltr, child: new ButtonBar()));
    }

    [Fact(DisplayName = "default alignment is MainAxisAlignment.end")]
    public void DefaultAlignmentIsMainAxisAlignmentEnd()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new ButtonBar(children: [new SizedBox(width: 10.0, height: 10.0)])));

        Finder child = Find.ByType<SizedBox>();
        // Should be positioned to the right of the bar,
        Assert.Equal(782.0, tester.GetRect(child).Left); // bar width - default padding - 10
        Assert.Equal(792.0, tester.GetRect(child).Right); // bar width - default padding
    }

    [Fact(DisplayName = "ButtonBarTheme.alignment overrides default")]
    public void ButtonBarThemeAlignmentOverridesDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new ButtonBarTheme(
            data: new ButtonBarThemeData(Alignment: MainAxisAlignment.Center),
            child: new ButtonBar(children: [new SizedBox(width: 10.0, height: 10.0)]))));

        Finder child = Find.ByType<SizedBox>();
        // Should be positioned in the center
        Assert.Equal(395.0, tester.GetRect(child).Left); // (bar width - padding) / 2 - 10 / 2
        Assert.Equal(405.0, tester.GetRect(child).Right); // (bar width - padding) / 2 - 10 / 2 + 10
    }

    [Fact(DisplayName = "ButtonBar.alignment overrides ButtonBarTheme.alignment and default")]
    public void ButtonBarAlignmentOverridesButtonBarThemeAlignmentAndDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new ButtonBarTheme(
            data: new ButtonBarThemeData(Alignment: MainAxisAlignment.Center),
            child: new ButtonBar(
                alignment: MainAxisAlignment.Start,
                children: [new SizedBox(width: 10.0, height: 10.0)]))));

        Finder child = Find.ByType<SizedBox>();
        // Should be positioned on the left
        Assert.Equal(8.0, tester.GetRect(child).Left); // padding
        Assert.Equal(18.0, tester.GetRect(child).Right); // padding + 10
    }

    [Fact(DisplayName = "Default mainAxisSize is MainAxisSize.max")]
    public void DefaultMainAxisSizeIsMainAxisSizeMax()
    {
        using FrameworkDartTester tester = CreateTester();
        var buttonBarKey = new ValueKey<string>("row");
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");
        var child2Key = new ValueKey<string>("child2");

        tester.PumpWidget(new MaterialApp(home: new Center(child: new ButtonBar(
            key: buttonBarKey,
            buttonPadding: EdgeInsets.Zero,
            children: [
                new SizedBox(key: child0Key, width: 100.0, height: 100.0),
                new SizedBox(key: child1Key, width: 100.0, height: 100.0),
                new SizedBox(key: child2Key, width: 100.0, height: 100.0)
            ]))));

        // ButtonBar should take up all the space it is provided by its parent.
        Rect buttonBarRect = tester.GetRect(Find.ByKey(buttonBarKey));
        Assert.Equal(800.0, buttonBarRect.Size.Width);
        Assert.Equal(100.0, buttonBarRect.Size.Height);

        // The children of [ButtonBar] are aligned by [MainAxisAlignment.end] by
        // default.
        Rect childRect = default;
        childRect = tester.GetRect(Find.ByKey(child0Key));
        Assert.Equal(100.0, childRect.Size.Width);
        Assert.Equal(100.0, childRect.Size.Height);
        Assert.Equal(800.0 - 200.0, childRect.Right);

        childRect = tester.GetRect(Find.ByKey(child1Key));
        Assert.Equal(100.0, childRect.Size.Width);
        Assert.Equal(100.0, childRect.Size.Height);
        Assert.Equal(800.0 - 100.0, childRect.Right);

        childRect = tester.GetRect(Find.ByKey(child2Key));
        Assert.Equal(100.0, childRect.Size.Width);
        Assert.Equal(100.0, childRect.Size.Height);
        Assert.Equal(800.0, childRect.Right);
    }

    [Fact(DisplayName = "ButtonBarTheme.mainAxisSize overrides default")]
    public void ButtonBarThemeMainAxisSizeOverridesDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        var buttonBarKey = new ValueKey<string>("row");
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");
        var child2Key = new ValueKey<string>("child2");
        tester.PumpWidget(new MaterialApp(home: new ButtonBarTheme(
            data: new ButtonBarThemeData(MainAxisSize: MainAxisSize.Min),
            child: new Center(child: new ButtonBar(
                key: buttonBarKey,
                buttonPadding: EdgeInsets.Zero,
                children: [
                    new SizedBox(key: child0Key, width: 100.0, height: 100.0),
                    new SizedBox(key: child1Key, width: 100.0, height: 100.0),
                    new SizedBox(key: child2Key, width: 100.0, height: 100.0)
                ])))));

        // ButtonBar should take up minimum space it requires.
        Rect buttonBarRect = tester.GetRect(Find.ByKey(buttonBarKey));
        Assert.Equal(300.0, buttonBarRect.Size.Width);
        Assert.Equal(100.0, buttonBarRect.Size.Height);

        Rect childRect = default;
        childRect = tester.GetRect(Find.ByKey(child0Key));
        Assert.Equal(100.0, childRect.Size.Width);
        Assert.Equal(100.0, childRect.Size.Height);
        // Should be a center aligned because of [Center] widget.
        // First child is on the left side of the button bar.
        Assert.Equal((800.0 - buttonBarRect.Width) / 2.0, childRect.Left);

        childRect = tester.GetRect(Find.ByKey(child1Key));
        Assert.Equal(100.0, childRect.Size.Width);
        Assert.Equal(100.0, childRect.Size.Height);
        // Should be a center aligned because of [Center] widget.
        // Second child is on the center the button bar.
        Assert.Equal(((800.0 - buttonBarRect.Width) / 2.0) + 100.0, childRect.Left);

        childRect = tester.GetRect(Find.ByKey(child2Key));
        Assert.Equal(100.0, childRect.Size.Width);
        Assert.Equal(100.0, childRect.Size.Height);
        // Should be a center aligned because of [Center] widget.
        // Third child is on the right side of the button bar.
        Assert.Equal(((800.0 - buttonBarRect.Width) / 2.0) + 200.0, childRect.Left);
    }

    [Fact(DisplayName = "ButtonBar.mainAxisSize overrides ButtonBarTheme.mainAxisSize and default")]
    public void ButtonBarMainAxisSizeOverridesButtonBarThemeMainAxisSizeAndDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        var buttonBarKey = new ValueKey<string>("row");
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");
        var child2Key = new ValueKey<string>("child2");
        tester.PumpWidget(new MaterialApp(home: new ButtonBarTheme(
            data: new ButtonBarThemeData(MainAxisSize: MainAxisSize.Min),
            child: new Center(child: new ButtonBar(
                key: buttonBarKey,
                buttonPadding: EdgeInsets.Zero,
                mainAxisSize: MainAxisSize.Max,
                children: [
                    new SizedBox(key: child0Key, width: 100.0, height: 100.0),
                    new SizedBox(key: child1Key, width: 100.0, height: 100.0),
                    new SizedBox(key: child2Key, width: 100.0, height: 100.0)
                ])))));

        // ButtonBar should take up all the space it is provided by its parent.
        Rect buttonBarRect = tester.GetRect(Find.ByKey(buttonBarKey));
        Assert.Equal(800.0, buttonBarRect.Size.Width);
        Assert.Equal(100.0, buttonBarRect.Size.Height);

        // The children of [ButtonBar] are aligned by [MainAxisAlignment.end] by
        // default.
        Rect childRect = default;
        childRect = tester.GetRect(Find.ByKey(child0Key));
        Assert.Equal(100.0, childRect.Size.Width);
        Assert.Equal(100.0, childRect.Size.Height);
        Assert.Equal(800.0 - 200.0, childRect.Right);

        childRect = tester.GetRect(Find.ByKey(child1Key));
        Assert.Equal(100.0, childRect.Size.Width);
        Assert.Equal(100.0, childRect.Size.Height);
        Assert.Equal(800.0 - 100.0, childRect.Right);

        childRect = tester.GetRect(Find.ByKey(child2Key));
        Assert.Equal(100.0, childRect.Size.Width);
        Assert.Equal(100.0, childRect.Size.Height);
        Assert.Equal(800.0, childRect.Right);
    }

    [Fact(DisplayName = "default button properties override ButtonTheme properties")]
    public void DefaultButtonPropertiesOverrideButtonThemeProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        BuildContext capturedContext = null!;
        tester.PumpWidget(new MaterialApp(home: new ButtonBar(children: [
            new Builder(builder: context =>
            {
                capturedContext = context;
                return new Container();
            })
        ])));
        ButtonThemeData buttonTheme = ButtonTheme.Of(capturedContext);
        Assert.Equal(ButtonTextTheme.Primary, buttonTheme.TextTheme);
        Assert.Equal(64.0, buttonTheme.MinWidth);
        Assert.Equal(36.0, buttonTheme.Height);
        Assert.Equal(EdgeInsets.Symmetric(horizontal: 8.0), buttonTheme.Padding);
        Assert.False(buttonTheme.AlignedDropdown);
        Assert.Equal(ButtonBarLayoutBehavior.Padded, buttonTheme.LayoutBehavior);
    }

    [Fact(DisplayName = "ButtonBarTheme button properties override defaults and ButtonTheme properties")]
    public void ButtonBarThemeButtonPropertiesOverrideDefaultsAndButtonThemeProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        BuildContext capturedContext = null!;
        tester.PumpWidget(new MaterialApp(home: new ButtonBarTheme(
            data: new ButtonBarThemeData(
                ButtonTextTheme: ButtonTextTheme.Primary,
                ButtonMinWidth: 42.0,
                ButtonHeight: 84.0,
                ButtonPadding: EdgeInsets.FromLTRB(10, 20, 30, 40),
                ButtonAlignedDropdown: true,
                LayoutBehavior: ButtonBarLayoutBehavior.Constrained),
            child: new ButtonBar(children: [
                new Builder(builder: context =>
                {
                    capturedContext = context;
                    return new Container();
                })
            ]))));
        ButtonThemeData buttonTheme = ButtonTheme.Of(capturedContext);
        Assert.Equal(ButtonTextTheme.Primary, buttonTheme.TextTheme);
        Assert.Equal(42.0, buttonTheme.MinWidth);
        Assert.Equal(84.0, buttonTheme.Height);
        Assert.Equal(EdgeInsets.FromLTRB(10, 20, 30, 40), buttonTheme.Padding);
        Assert.True(buttonTheme.AlignedDropdown);
        Assert.Equal(ButtonBarLayoutBehavior.Constrained, buttonTheme.LayoutBehavior);
    }

    [Fact(DisplayName = "ButtonBar button properties override ButtonBarTheme, defaults and ButtonTheme properties")]
    public void ButtonBarButtonPropertiesOverrideButtonBarThemeDefaultsAndButtonThemeProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        BuildContext capturedContext = null!;
        tester.PumpWidget(new MaterialApp(home: new ButtonBarTheme(
            data: new ButtonBarThemeData(
                ButtonTextTheme: ButtonTextTheme.Accent,
                ButtonMinWidth: 4242.0,
                ButtonHeight: 8484.0,
                ButtonPadding: EdgeInsets.FromLTRB(50, 60, 70, 80),
                ButtonAlignedDropdown: false,
                LayoutBehavior: ButtonBarLayoutBehavior.Padded),
            child: new ButtonBar(
                buttonTextTheme: ButtonTextTheme.Primary,
                buttonMinWidth: 42.0,
                buttonHeight: 84.0,
                buttonPadding: EdgeInsets.FromLTRB(10, 20, 30, 40),
                buttonAlignedDropdown: true,
                layoutBehavior: ButtonBarLayoutBehavior.Constrained,
                children: [
                    new Builder(builder: context =>
                    {
                        capturedContext = context;
                        return new Container();
                    })
                ]))));
        ButtonThemeData buttonTheme = ButtonTheme.Of(capturedContext);
        Assert.Equal(ButtonTextTheme.Primary, buttonTheme.TextTheme);
        Assert.Equal(42.0, buttonTheme.MinWidth);
        Assert.Equal(84.0, buttonTheme.Height);
        Assert.Equal(EdgeInsets.FromLTRB(10, 20, 30, 40), buttonTheme.Padding);
        Assert.True(buttonTheme.AlignedDropdown);
        Assert.Equal(ButtonBarLayoutBehavior.Constrained, buttonTheme.LayoutBehavior);
    }

    [Fact(DisplayName = "ButtonBar has a min height of 52 when using ButtonBarLayoutBehavior.constrained")]
    public void ButtonBarHasAMinHeightOf52WhenUsingButtonBarLayoutBehaviorConstrained()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new SingleChildScrollView(child: new ListBody(children: [
            new Directionality(
                textDirection: TextDirection.Ltr,
                child: new ButtonBar(
                    layoutBehavior: ButtonBarLayoutBehavior.Constrained,
                    children: [new SizedBox(width: 10.0, height: 10.0)]))
        ])));

        Finder buttonBar = Find.ByType<ButtonBar>();
        Assert.Equal(52.0, tester.GetBottomRight(buttonBar).Dy - tester.GetTopRight(buttonBar).Dy);
    }

    [Fact(DisplayName = "ButtonBar has padding applied when using ButtonBarLayoutBehavior.padded")]
    public void ButtonBarHasPaddingAppliedWhenUsingButtonBarLayoutBehaviorPadded()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new SingleChildScrollView(child: new ListBody(children: [
            new Directionality(
                textDirection: TextDirection.Ltr,
                child: new ButtonBar(
                    layoutBehavior: ButtonBarLayoutBehavior.Padded,
                    children: [new SizedBox(width: 10.0, height: 10.0)]))
        ])));

        Finder buttonBar = Find.ByType<ButtonBar>();
        Assert.Equal(26.0, tester.GetBottomRight(buttonBar).Dy - tester.GetTopRight(buttonBar).Dy);
    }

    [Fact(DisplayName = "ButtonBar's children wrap when buttons overflow")]
    public void ButtonBarSChildrenWrapWhenButtonsOverflow()
    {
        using FrameworkDartTester tester = CreateTester();
        Key keyOne = new UniqueKey();
        Key keyTwo = new UniqueKey();
        tester.PumpWidget(new MaterialApp(home: new ButtonBar(children: [
            new SizedBox(key: keyOne, height: 50.0, width: 800.0),
            new SizedBox(key: keyTwo, height: 50.0, width: 800.0)
        ])));

        // Second [Container] should wrap around to the next column since
        // they take up max width constraint.
        Rect containerOneRect = tester.GetRect(Find.ByKey(keyOne));
        Rect containerTwoRect = tester.GetRect(Find.ByKey(keyTwo));
        Assert.Equal(containerTwoRect.Top, containerOneRect.Bottom);
        Assert.Equal(containerTwoRect.Left, containerOneRect.Left);
    }

    [Fact(DisplayName = "ButtonBar's children overflow defaults - MainAxisAlignment.end")]
    public void ButtonBarSChildrenOverflowDefaultsMainAxisAlignmentEnd()
    {
        using FrameworkDartTester tester = CreateTester();
        Key keyOne = new UniqueKey();
        Key keyTwo = new UniqueKey();
        tester.PumpWidget(new MaterialApp(home: new ButtonBar(
            buttonPadding: EdgeInsets.Zero,
            children: [
                new SizedBox(key: keyOne, height: 50.0, width: 500.0),
                new SizedBox(key: keyTwo, height: 50.0, width: 500.0)
            ])));

        Rect buttonBarRect = tester.GetRect(Find.ByType<ButtonBar>());
        Rect containerOneRect = tester.GetRect(Find.ByKey(keyOne));
        Rect containerTwoRect = tester.GetRect(Find.ByKey(keyTwo));
        // Second [Container] should wrap around to the next row.
        Assert.Equal(containerTwoRect.Top, containerOneRect.Bottom);
        // Second [Container] should align to the start of the ButtonBar.
        Assert.Equal(containerTwoRect.Right, containerOneRect.Right);
        Assert.Equal(buttonBarRect.Right, containerOneRect.Right);
    }

    [Fact(DisplayName = "ButtonBar's children overflow - MainAxisAlignment.start")]
    public void ButtonBarSChildrenOverflowMainAxisAlignmentStart()
    {
        using FrameworkDartTester tester = CreateTester();
        Key keyOne = new UniqueKey();
        Key keyTwo = new UniqueKey();
        tester.PumpWidget(new MaterialApp(home: new ButtonBar(
            alignment: MainAxisAlignment.Start,
            buttonPadding: EdgeInsets.Zero,
            children: [
                new SizedBox(key: keyOne, height: 50.0, width: 500.0),
                new SizedBox(key: keyTwo, height: 50.0, width: 500.0)
            ])));

        Rect buttonBarRect = tester.GetRect(Find.ByType<ButtonBar>());
        Rect containerOneRect = tester.GetRect(Find.ByKey(keyOne));
        Rect containerTwoRect = tester.GetRect(Find.ByKey(keyTwo));
        // Second [Container] should wrap around to the next row.
        Assert.Equal(containerTwoRect.Top, containerOneRect.Bottom);
        // [Container]s should align to the end of the ButtonBar.
        Assert.Equal(containerTwoRect.Left, containerOneRect.Left);
        Assert.Equal(buttonBarRect.Left, containerOneRect.Left);
    }

    [Fact(DisplayName = "ButtonBar's children overflow - MainAxisAlignment.center")]
    public void ButtonBarSChildrenOverflowMainAxisAlignmentCenter()
    {
        using FrameworkDartTester tester = CreateTester();
        Key keyOne = new UniqueKey();
        Key keyTwo = new UniqueKey();
        tester.PumpWidget(new MaterialApp(home: new ButtonBar(
            alignment: MainAxisAlignment.Center,
            buttonPadding: EdgeInsets.Zero,
            children: [
                new SizedBox(key: keyOne, height: 50.0, width: 500.0),
                new SizedBox(key: keyTwo, height: 50.0, width: 500.0)
            ])));

        Rect buttonBarRect = tester.GetRect(Find.ByType<ButtonBar>());
        Rect containerOneRect = tester.GetRect(Find.ByKey(keyOne));
        Rect containerTwoRect = tester.GetRect(Find.ByKey(keyTwo));
        // Second [Container] should wrap around to the next row.
        Assert.Equal(containerTwoRect.Top, containerOneRect.Bottom);
        // [Container]s should center themselves in the ButtonBar.
        Assert.Equal(containerTwoRect.Center.Dx, containerOneRect.Center.Dx);
        Assert.Equal(buttonBarRect.Center.Dx, containerOneRect.Center.Dx);
    }

    [Fact(DisplayName =
        "ButtonBar's children default to MainAxisAlignment.start for horizontal alignment when overflowing in "
        + "spaceBetween, spaceAround and spaceEvenly cases when overflowing.")]
    public void ButtonBarSChildrenDefaultToMainAxisAlignmentStartForHorizontalAlignmentWhenOverflowingInSp()
    {
        using FrameworkDartTester tester = CreateTester();
        Key keyOne = new UniqueKey();
        Key keyTwo = new UniqueKey();
        tester.PumpWidget(new MaterialApp(home: new ButtonBar(
            alignment: MainAxisAlignment.SpaceEvenly,
            buttonPadding: EdgeInsets.Zero,
            children: [
                new SizedBox(key: keyOne, height: 50.0, width: 500.0),
                new SizedBox(key: keyTwo, height: 50.0, width: 500.0)
            ])));

        Rect buttonBarRect = tester.GetRect(Find.ByType<ButtonBar>());
        Rect containerOneRect = tester.GetRect(Find.ByKey(keyOne));
        Rect containerTwoRect = tester.GetRect(Find.ByKey(keyTwo));
        // Second [Container] should wrap around to the next row.
        Assert.Equal(containerTwoRect.Top, containerOneRect.Bottom);
        // Should align horizontally to the start of the button bar.
        Assert.Equal(containerTwoRect.Left, containerOneRect.Left);
        Assert.Equal(buttonBarRect.Left, containerOneRect.Left);

        tester.PumpWidget(new MaterialApp(home: new ButtonBar(
            alignment: MainAxisAlignment.SpaceAround,
            buttonPadding: EdgeInsets.Zero,
            children: [
                new SizedBox(key: keyOne, height: 50.0, width: 500.0),
                new SizedBox(key: keyTwo, height: 50.0, width: 500.0)
            ])));

        buttonBarRect = tester.GetRect(Find.ByType<ButtonBar>());
        containerOneRect = tester.GetRect(Find.ByKey(keyOne));
        containerTwoRect = tester.GetRect(Find.ByKey(keyTwo));
        // Second [Container] should wrap around to the next row.
        Assert.Equal(containerTwoRect.Top, containerOneRect.Bottom);
        // Should align horizontally to the start of the button bar.
        Assert.Equal(containerTwoRect.Left, containerOneRect.Left);
        Assert.Equal(buttonBarRect.Left, containerOneRect.Left);
    }

    [Fact(DisplayName = "ButtonBar's children respects verticalDirection when overflowing")]
    public void ButtonBarSChildrenRespectsVerticalDirectionWhenOverflowing()
    {
        using FrameworkDartTester tester = CreateTester();
        Key keyOne = new UniqueKey();
        Key keyTwo = new UniqueKey();
        tester.PumpWidget(new MaterialApp(home: new ButtonBar(
            alignment: MainAxisAlignment.Center,
            buttonPadding: EdgeInsets.Zero,
            overflowDirection: VerticalDirection.Up,
            children: [
                new SizedBox(key: keyOne, height: 50.0, width: 500.0),
                new SizedBox(key: keyTwo, height: 50.0, width: 500.0)
            ])));

        Rect containerOneRect = tester.GetRect(Find.ByKey(keyOne));
        Rect containerTwoRect = tester.GetRect(Find.ByKey(keyTwo));
        // Second [Container] should appear above first container.
        Assert.True(containerTwoRect.Bottom <= containerOneRect.Top);
    }

    [Fact(DisplayName = "ButtonBar has no spacing by default when overflowing")]
    public void ButtonBarHasNoSpacingByDefaultWhenOverflowing()
    {
        using FrameworkDartTester tester = CreateTester();
        Key keyOne = new UniqueKey();
        Key keyTwo = new UniqueKey();
        tester.PumpWidget(new MaterialApp(home: new ButtonBar(
            alignment: MainAxisAlignment.Center,
            buttonPadding: EdgeInsets.Zero,
            children: [
                new SizedBox(key: keyOne, height: 50.0, width: 500.0),
                new SizedBox(key: keyTwo, height: 50.0, width: 500.0)
            ])));

        Rect containerOneRect = tester.GetRect(Find.ByKey(keyOne));
        Rect containerTwoRect = tester.GetRect(Find.ByKey(keyTwo));
        Assert.Equal(containerTwoRect.Top, containerOneRect.Bottom);
    }

    [Fact(DisplayName = "ButtonBar's children respects overflowButtonSpacing when overflowing")]
    public void ButtonBarSChildrenRespectsOverflowButtonSpacingWhenOverflowing()
    {
        using FrameworkDartTester tester = CreateTester();
        Key keyOne = new UniqueKey();
        Key keyTwo = new UniqueKey();
        tester.PumpWidget(new MaterialApp(home: new ButtonBar(
            alignment: MainAxisAlignment.Center,
            buttonPadding: EdgeInsets.Zero,
            overflowButtonSpacing: 10.0,
            children: [
                new SizedBox(key: keyOne, height: 50.0, width: 500.0),
                new SizedBox(key: keyTwo, height: 50.0, width: 500.0)
            ])));

        Rect containerOneRect = tester.GetRect(Find.ByKey(keyOne));
        Rect containerTwoRect = tester.GetRect(Find.ByKey(keyTwo));
        Assert.Equal(containerTwoRect.Top - 10.0, containerOneRect.Bottom);
    }

    [DebugOnlyFact(DisplayName = "_RenderButtonBarRow.constraints does not work before layout")]
    public void RenderButtonBarRowConstraintsDoesNotWorkBeforeLayout()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new ButtonBar()), duration: TimeSpan.Zero, phase: EnginePhase.Build);

        Finder buttonBar = Find.ByWidgetPredicate(w => w is ButtonBarRow);
        var renderButtonBar = ((RenderBox)tester.RenderObject<RenderObject>(buttonBar));

        Assert.True(renderButtonBar.DebugNeedsLayout);
        Assert.Throws<InvalidOperationException>(() => renderButtonBar.Constraints);
    }

    [Fact(DisplayName = "ButtonBar does not crash at zero area")]
    public void ButtonBarDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox.Shrink(child: new ButtonBar(children: [
            new TextButton(onPressed: () => { }, child: new Text("X"))
        ])))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<ButtonBar>()));
    }
}
