using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/widgets/scroll_view_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ScrollViewUpstreamDartParityTests : UpstreamDartTestBase
{
    private Color _green = new Color(0xFF00FF00);

    [Fact(DisplayName = "ListView.builder dismiss keyboard onDrag test")]
    public void ListViewBuilderDismissKeyboardOnDragTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNodes = Enumerable.Range(0, 50).Select<int, FocusNode>(i => new FocusNode()).ToList();
        AddTearDown(() =>
        {
            foreach (var node in focusNodes)
            {
                node.Dispose();
            }
        });

        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: ListView.Builder(
            padding: EdgeInsets.Zero,
            keyboardDismissBehavior: ScrollViewKeyboardDismissBehavior.OnDrag,
            itemCount: focusNodes.Count,
            itemBuilder: (context, index) => new Container(
                height: 50.0,
                color: _green,
                child: new TestTextField(
                    focusNode: focusNodes[index],
                    style: new TextStyle(FontSize: 24.0, FontWeight: FontWeight.Bold)))))));

        Finder finder = Find.ByType<EditableText>().First;
        EditableText textField = tester.Widget<EditableText>(finder);
        tester.ShowKeyboard(finder);
        Assert.True(textField.FocusNode.HasFocus);

        tester.Drag(finder, new Offset(0.0, -40.0));
        tester.PumpAndSettle();
        Assert.False(textField.FocusNode.HasFocus);
    }

    [Fact(DisplayName = "ListView.custom dismiss keyboard onDrag test")]
    public void ListViewCustomDismissKeyboardOnDragTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNodes = Enumerable.Range(0, 50).Select<int, FocusNode>(i => new FocusNode()).ToList();
        AddTearDown(() =>
        {
            foreach (var node in focusNodes)
            {
                node.Dispose();
            }
        });

        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: ListView.Custom(
            padding: EdgeInsets.Zero,
            keyboardDismissBehavior: ScrollViewKeyboardDismissBehavior.OnDrag,
            childrenDelegate: new SliverChildBuilderDelegate(
                (context, index) => new Container(
                    height: 50.0,
                    color: _green,
                    child: new TestTextField(
                        focusNode: focusNodes[index],
                        style: new TextStyle(FontSize: 24.0, FontWeight: FontWeight.Bold))),
                childCount: focusNodes.Count)))));

        Finder finder = Find.ByType<EditableText>().First;
        EditableText textField = tester.Widget<EditableText>(finder);
        tester.ShowKeyboard(finder);
        Assert.True(textField.FocusNode.HasFocus);

        tester.Drag(finder, new Offset(0.0, -40.0));
        tester.PumpAndSettle();
        Assert.False(textField.FocusNode.HasFocus);
    }

    [Fact(DisplayName = "ListView.separated dismiss keyboard onDrag test")]
    public void ListViewSeparatedDismissKeyboardOnDragTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNodes = Enumerable.Range(0, 50).Select<int, FocusNode>(i => new FocusNode()).ToList();
        AddTearDown(() =>
        {
            foreach (var node in focusNodes)
            {
                node.Dispose();
            }
        });

        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: ListView.Separated(
            padding: EdgeInsets.Zero,
            keyboardDismissBehavior: ScrollViewKeyboardDismissBehavior.OnDrag,
            itemCount: focusNodes.Count,
            separatorBuilder: (context, index) => new SizedBox(),
            itemBuilder: (context, index) => new Container(
                height: 50.0,
                color: _green,
                child: new TestTextField(
                    focusNode: focusNodes[index],
                    style: new TextStyle(FontSize: 24.0, FontWeight: FontWeight.Bold)))))));

        Finder finder = Find.ByType<EditableText>().First;
        EditableText textField = tester.Widget<EditableText>(finder);
        tester.ShowKeyboard(finder);
        Assert.True(textField.FocusNode.HasFocus);

        tester.Drag(finder, new Offset(0.0, -40.0));
        tester.PumpAndSettle();
        Assert.False(textField.FocusNode.HasFocus);
    }

    [Fact(DisplayName = "GridView.builder dismiss keyboard onDrag test")]
    public void GridViewBuilderDismissKeyboardOnDragTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNodes = Enumerable.Range(0, 50).Select<int, FocusNode>(i => new FocusNode()).ToList();
        AddTearDown(() =>
        {
            foreach (var node in focusNodes)
            {
                node.Dispose();
            }
        });

        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: GridView.Builder(
            padding: EdgeInsets.Zero,
            gridDelegate: new SliverGridDelegateWithFixedCrossAxisCount(crossAxisCount: 2),
            keyboardDismissBehavior: ScrollViewKeyboardDismissBehavior.OnDrag,
            itemCount: focusNodes.Count,
            itemBuilder: (context, index) => new Container(
                height: 50.0,
                color: _green,
                child: new TestTextField(
                    focusNode: focusNodes[index],
                    style: new TextStyle(FontSize: 24.0, FontWeight: FontWeight.Bold)))))));

        Finder finder = Find.ByType<EditableText>().First;
        EditableText textField = tester.Widget<EditableText>(finder);
        tester.ShowKeyboard(finder);
        Assert.True(textField.FocusNode.HasFocus);

        tester.Drag(finder, new Offset(0.0, -40.0));
        tester.PumpAndSettle();
        Assert.False(textField.FocusNode.HasFocus);
    }

    [Fact(DisplayName = "GridView.count dismiss keyboard onDrag test")]
    public void GridViewCountDismissKeyboardOnDragTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNodes = Enumerable.Range(0, 50).Select<int, FocusNode>(i => new FocusNode()).ToList();
        AddTearDown(() =>
        {
            foreach (var node in focusNodes)
            {
                node.Dispose();
            }
        });

        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: GridView.Count(
            padding: EdgeInsets.Zero,
            crossAxisCount: 2,
            keyboardDismissBehavior: ScrollViewKeyboardDismissBehavior.OnDrag,
            children: focusNodes.Select(focusNode => new Container(
                height: 50.0,
                color: _green,
                child: new TestTextField(
                    focusNode: focusNode,
                    style: new TextStyle(FontSize: 24.0, FontWeight: FontWeight.Bold)))).ToList()))));

        Finder finder = Find.ByType<EditableText>().First;
        EditableText textField = tester.Widget<EditableText>(finder);
        tester.ShowKeyboard(finder);
        Assert.True(textField.FocusNode.HasFocus);

        tester.Drag(finder, new Offset(0.0, -40.0));
        tester.PumpAndSettle();
        Assert.False(textField.FocusNode.HasFocus);
    }

    [Fact(DisplayName = "GridView.extent dismiss keyboard onDrag test")]
    public void GridViewExtentDismissKeyboardOnDragTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNodes = Enumerable.Range(0, 50).Select<int, FocusNode>(i => new FocusNode()).ToList();
        AddTearDown(() =>
        {
            foreach (var node in focusNodes)
            {
                node.Dispose();
            }
        });

        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: GridView.Extent(
            padding: EdgeInsets.Zero,
            maxCrossAxisExtent: 300.0,
            keyboardDismissBehavior: ScrollViewKeyboardDismissBehavior.OnDrag,
            children: focusNodes.Select(focusNode => new Container(
                height: 50.0,
                color: _green,
                child: new TestTextField(
                    focusNode: focusNode,
                    style: new TextStyle(FontSize: 24.0, FontWeight: FontWeight.Bold)))).ToList()))));

        Finder finder = Find.ByType<EditableText>().First;
        EditableText textField = tester.Widget<EditableText>(finder);
        tester.ShowKeyboard(finder);
        Assert.True(textField.FocusNode.HasFocus);

        tester.Drag(finder, new Offset(0.0, -40.0));
        tester.PumpAndSettle();
        Assert.False(textField.FocusNode.HasFocus);
    }

    [Fact(DisplayName = "GridView.custom dismiss keyboard onDrag test")]
    public void GridViewCustomDismissKeyboardOnDragTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNodes = Enumerable.Range(0, 50).Select<int, FocusNode>(i => new FocusNode()).ToList();
        AddTearDown(() =>
        {
            foreach (var node in focusNodes)
            {
                node.Dispose();
            }
        });

        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: GridView.Custom(
            padding: EdgeInsets.Zero,
            gridDelegate: new SliverGridDelegateWithFixedCrossAxisCount(crossAxisCount: 2),
            keyboardDismissBehavior: ScrollViewKeyboardDismissBehavior.OnDrag,
            childrenDelegate: new SliverChildBuilderDelegate(
                (context, index) => new Container(
                    height: 50.0,
                    color: _green,
                    child: new TestTextField(
                        focusNode: focusNodes[index],
                        style: new TextStyle(FontSize: 24.0, FontWeight: FontWeight.Bold))),
                childCount: focusNodes.Count)))));

        Finder finder = Find.ByType<EditableText>().First;
        EditableText textField = tester.Widget<EditableText>(finder);
        tester.ShowKeyboard(finder);
        Assert.True(textField.FocusNode.HasFocus);

        tester.Drag(finder, new Offset(0.0, -40.0));
        tester.PumpAndSettle();
        Assert.False(textField.FocusNode.HasFocus);
    }

    [Fact(DisplayName = "ListView dismiss keyboard manual test")]
    public void ListViewDismissKeyboardManualTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNodes = Enumerable.Range(0, 50).Select<int, FocusNode>(i => new FocusNode()).ToList();
        AddTearDown(() =>
        {
            foreach (var node in focusNodes)
            {
                node.Dispose();
            }
        });

        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new ListView(
            padding: EdgeInsets.Zero,
            children: focusNodes.Select(focusNode => new Container(
                height: 50.0,
                color: _green,
                child: new TestTextField(
                    focusNode: focusNode,
                    style: new TextStyle(FontSize: 24.0, FontWeight: FontWeight.Bold)))).ToList()))));

        Finder finder = Find.ByType<EditableText>().First;
        EditableText textField = tester.Widget<EditableText>(finder);
        tester.ShowKeyboard(finder);
        Assert.True(textField.FocusNode.HasFocus);

        tester.Drag(finder, new Offset(0.0, -40.0));
        tester.PumpAndSettle();
        Assert.True(textField.FocusNode.HasFocus);
    }

    [Fact(DisplayName = "ListView.builder dismiss keyboard manual test")]
    public void ListViewBuilderDismissKeyboardManualTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNodes = Enumerable.Range(0, 50).Select<int, FocusNode>(i => new FocusNode()).ToList();
        AddTearDown(() =>
        {
            foreach (var node in focusNodes)
            {
                node.Dispose();
            }
        });

        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: ListView.Builder(
            padding: EdgeInsets.Zero,
            itemCount: focusNodes.Count,
            itemBuilder: (context, index) => new Container(
                height: 50.0,
                color: _green,
                child: new TestTextField(
                    focusNode: focusNodes[index],
                    style: new TextStyle(FontSize: 24.0, FontWeight: FontWeight.Bold)))))));

        Finder finder = Find.ByType<EditableText>().First;
        EditableText textField = tester.Widget<EditableText>(finder);
        tester.ShowKeyboard(finder);
        Assert.True(textField.FocusNode.HasFocus);

        tester.Drag(finder, new Offset(0.0, -40.0));
        tester.PumpAndSettle();
        Assert.True(textField.FocusNode.HasFocus);
    }

    [Fact(DisplayName = "ListView.custom dismiss keyboard manual test")]
    public void ListViewCustomDismissKeyboardManualTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNodes = Enumerable.Range(0, 50).Select<int, FocusNode>(i => new FocusNode()).ToList();
        AddTearDown(() =>
        {
            foreach (var node in focusNodes)
            {
                node.Dispose();
            }
        });

        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: ListView.Custom(
            padding: EdgeInsets.Zero,
            childrenDelegate: new SliverChildBuilderDelegate(
                (context, index) => new Container(
                    height: 50.0,
                    color: _green,
                    child: new TestTextField(
                        focusNode: focusNodes[index],
                        style: new TextStyle(FontSize: 24.0, FontWeight: FontWeight.Bold))),
                childCount: focusNodes.Count)))));

        Finder finder = Find.ByType<EditableText>().First;
        EditableText textField = tester.Widget<EditableText>(finder);
        tester.ShowKeyboard(finder);
        Assert.True(textField.FocusNode.HasFocus);

        tester.Drag(finder, new Offset(0.0, -40.0));
        tester.PumpAndSettle();
        Assert.True(textField.FocusNode.HasFocus);
    }

    [Fact(DisplayName = "ListView.separated dismiss keyboard manual test")]
    public void ListViewSeparatedDismissKeyboardManualTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNodes = Enumerable.Range(0, 50).Select<int, FocusNode>(i => new FocusNode()).ToList();
        AddTearDown(() =>
        {
            foreach (var node in focusNodes)
            {
                node.Dispose();
            }
        });

        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: ListView.Separated(
            padding: EdgeInsets.Zero,
            itemCount: focusNodes.Count,
            separatorBuilder: (context, index) => new SizedBox(),
            itemBuilder: (context, index) => new Container(
                height: 50.0,
                color: _green,
                child: new TestTextField(
                    focusNode: focusNodes[index],
                    style: new TextStyle(FontSize: 24.0, FontWeight: FontWeight.Bold)))))));

        Finder finder = Find.ByType<EditableText>().First;
        EditableText textField = tester.Widget<EditableText>(finder);
        tester.ShowKeyboard(finder);
        Assert.True(textField.FocusNode.HasFocus);

        tester.Drag(finder, new Offset(0.0, -40.0));
        tester.PumpAndSettle();
        Assert.True(textField.FocusNode.HasFocus);
    }

    [Fact(DisplayName = "GridView dismiss keyboard manual test")]
    public void GridViewDismissKeyboardManualTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNodes = Enumerable.Range(0, 50).Select<int, FocusNode>(i => new FocusNode()).ToList();
        AddTearDown(() =>
        {
            foreach (var node in focusNodes)
            {
                node.Dispose();
            }
        });

        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new GridView(
            padding: EdgeInsets.Zero,
            gridDelegate: new SliverGridDelegateWithFixedCrossAxisCount(crossAxisCount: 2),
            children: focusNodes.Select(focusNode => new Container(
                height: 50.0,
                color: _green,
                child: new TestTextField(
                    focusNode: focusNode,
                    style: new TextStyle(FontSize: 24.0, FontWeight: FontWeight.Bold)))).ToList()))));

        Finder finder = Find.ByType<EditableText>().First;
        EditableText textField = tester.Widget<EditableText>(finder);
        tester.ShowKeyboard(finder);
        Assert.True(textField.FocusNode.HasFocus);

        tester.Drag(finder, new Offset(0.0, -40.0));
        tester.PumpAndSettle();
        Assert.True(textField.FocusNode.HasFocus);
    }

    [Fact(DisplayName = "GridView.builder dismiss keyboard manual test")]
    public void GridViewBuilderDismissKeyboardManualTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNodes = Enumerable.Range(0, 50).Select<int, FocusNode>(i => new FocusNode()).ToList();
        AddTearDown(() =>
        {
            foreach (var node in focusNodes)
            {
                node.Dispose();
            }
        });

        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: GridView.Builder(
            padding: EdgeInsets.Zero,
            gridDelegate: new SliverGridDelegateWithFixedCrossAxisCount(crossAxisCount: 2),
            itemCount: focusNodes.Count,
            itemBuilder: (context, index) => new Container(
                height: 50.0,
                color: _green,
                child: new TestTextField(
                    focusNode: focusNodes[index],
                    style: new TextStyle(FontSize: 24.0, FontWeight: FontWeight.Bold)))))));

        Finder finder = Find.ByType<EditableText>().First;
        EditableText textField = tester.Widget<EditableText>(finder);
        tester.ShowKeyboard(finder);
        Assert.True(textField.FocusNode.HasFocus);

        tester.Drag(finder, new Offset(0.0, -40.0));
        tester.PumpAndSettle();
        Assert.True(textField.FocusNode.HasFocus);
    }

    [Fact(DisplayName = "GridView.count dismiss keyboard manual test")]
    public void GridViewCountDismissKeyboardManualTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNodes = Enumerable.Range(0, 50).Select<int, FocusNode>(i => new FocusNode()).ToList();
        AddTearDown(() =>
        {
            foreach (var node in focusNodes)
            {
                node.Dispose();
            }
        });

        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: GridView.Count(
            padding: EdgeInsets.Zero,
            crossAxisCount: 2,
            children: focusNodes.Select(focusNode => new Container(
                height: 50.0,
                color: _green,
                child: new TestTextField(
                    focusNode: focusNode,
                    style: new TextStyle(FontSize: 24.0, FontWeight: FontWeight.Bold)))).ToList()))));

        Finder finder = Find.ByType<EditableText>().First;
        EditableText textField = tester.Widget<EditableText>(finder);
        tester.ShowKeyboard(finder);
        Assert.True(textField.FocusNode.HasFocus);

        tester.Drag(finder, new Offset(0.0, -40.0));
        tester.PumpAndSettle();
        Assert.True(textField.FocusNode.HasFocus);
    }

    [Fact(DisplayName = "GridView.extent dismiss keyboard manual test")]
    public void GridViewExtentDismissKeyboardManualTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNodes = Enumerable.Range(0, 50).Select<int, FocusNode>(i => new FocusNode()).ToList();
        AddTearDown(() =>
        {
            foreach (var node in focusNodes)
            {
                node.Dispose();
            }
        });

        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: GridView.Extent(
            padding: EdgeInsets.Zero,
            maxCrossAxisExtent: 300.0,
            children: focusNodes.Select(focusNode => new Container(
                height: 50.0,
                color: _green,
                child: new TestTextField(
                    focusNode: focusNode,
                    style: new TextStyle(FontSize: 24.0, FontWeight: FontWeight.Bold)))).ToList()))));

        Finder finder = Find.ByType<EditableText>().First;
        EditableText textField = tester.Widget<EditableText>(finder);
        tester.ShowKeyboard(finder);
        Assert.True(textField.FocusNode.HasFocus);

        tester.Drag(finder, new Offset(0.0, -40.0));
        tester.PumpAndSettle();
        Assert.True(textField.FocusNode.HasFocus);
    }

    [Fact(DisplayName = "GridView.custom dismiss keyboard manual test")]
    public void GridViewCustomDismissKeyboardManualTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNodes = Enumerable.Range(0, 50).Select<int, FocusNode>(i => new FocusNode()).ToList();
        AddTearDown(() =>
        {
            foreach (var node in focusNodes)
            {
                node.Dispose();
            }
        });

        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: GridView.Custom(
            padding: EdgeInsets.Zero,
            gridDelegate: new SliverGridDelegateWithFixedCrossAxisCount(crossAxisCount: 2),
            childrenDelegate: new SliverChildBuilderDelegate(
                (context, index) => new Container(
                    height: 50.0,
                    color: _green,
                    child: new TestTextField(
                        focusNode: focusNodes[index],
                        style: new TextStyle(FontSize: 24.0, FontWeight: FontWeight.Bold))),
                childCount: focusNodes.Count)))));

        Finder finder = Find.ByType<EditableText>().First;
        EditableText textField = tester.Widget<EditableText>(finder);
        tester.ShowKeyboard(finder);
        Assert.True(textField.FocusNode.HasFocus);

        tester.Drag(finder, new Offset(0.0, -40.0));
        tester.PumpAndSettle();
        Assert.True(textField.FocusNode.HasFocus);
    }

    [Fact(DisplayName = "ListView restart ballistic activity out of range")]
    public void ListViewRestartBallisticActivityOutOfRange()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildListView(int n)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new ListView(
                    dragStartBehavior: DragStartBehavior.Down,
                    children: KStates.Take(n).Select<string, Widget>(state => new Container(
                        height: 200.0,
                        color: new Color(0xFF0000FF),
                        child: new Text(state))).ToList()));
        }

        tester.PumpWidget(BuildListView(30));
        tester.Fling(Find.ByType<ListView>(), new Offset(0.0, -4000.0), 4000.0);
        tester.PumpWidget(BuildListView(15));
        tester.Pump(TimeSpan.FromMilliseconds(10));
        tester.Pump(TimeSpan.FromMilliseconds(10));
        tester.Pump(TimeSpan.FromMilliseconds(10));
        tester.Pump(TimeSpan.FromMilliseconds(10));
        tester.PumpAndSettle();

        Viewport viewport = tester.Widget<Viewport>(Find.ByType<Viewport>());
        Assert.Equal(2400.0, viewport.Offset.Pixels);
    }

    [Fact(DisplayName = "CustomScrollView control test")]
    public void CustomScrollViewControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> log = [];

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                dragStartBehavior: DragStartBehavior.Down,
                slivers:
                [
                    SliverList.FromChildren(
                        children: KStates.Select<string, Widget>(state => new GestureDetector(
                            dragStartBehavior: DragStartBehavior.Down,
                            onTap: () => log.Add(state),
                            child: new Container(
                                height: 200.0,
                                color: new Color(0xFF0000FF),
                                child: new Text(state)))).ToList()),
                ])));

        tester.Tap(Find.Text("Alabama"));
        Assert.Equal((string[])["Alabama"], log);
        log.Clear();

        Finds.Nothing(Find.Text("Nevada"));

        tester.Drag(Find.Text("Alabama"), new Offset(0.0, -4000.0));
        tester.Pump();

        Finds.Nothing(Find.Text("Alabama"));
        Assert.Equal(new Offset(400.0, 100.0), tester.GetCenter(Find.Text("Massachusetts")));

        tester.Tap(Find.Text("Massachusetts"));
        Assert.Equal((string[])["Massachusetts"], log);
        log.Clear();
    }

    [Fact(DisplayName = "CustomScrollView dismiss keyboard onDrag test")]
    public void CustomScrollViewDismissKeyboardOnDragTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNodes = Enumerable.Range(0, 50).Select<int, FocusNode>(i => new FocusNode()).ToList();
        AddTearDown(() =>
        {
            foreach (var node in focusNodes)
            {
                node.Dispose();
            }
        });

        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new CustomScrollView(
            dragStartBehavior: DragStartBehavior.Down,
            keyboardDismissBehavior: ScrollViewKeyboardDismissBehavior.OnDrag,
            slivers:
            [
                SliverList.FromChildren(
                    children: focusNodes.Select(focusNode => new Container(
                        height: 50.0,
                        color: _green,
                        child: new TestTextField(
                            focusNode: focusNode,
                            style: new TextStyle(FontSize: 24.0, FontWeight: FontWeight.Bold)))).ToList()),
            ]))));

        Finder finder = Find.ByType<EditableText>().First;
        EditableText textField = tester.Widget<EditableText>(finder);
        tester.ShowKeyboard(finder);
        Assert.True(textField.FocusNode.HasFocus);

        tester.Drag(finder, new Offset(0.0, -40.0));
        tester.PumpAndSettle();
        Assert.False(textField.FocusNode.HasFocus);
    }

    [Fact(DisplayName = "Can jumpTo during drag")]
    public void CanJumpToDuringDrag()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Type> log = [];
        var controller = new ScrollController();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new NotificationListener<ScrollNotification>(
                onNotification: notification =>
                {
                    log.Add(notification.GetType());
                    return false;
                },
                child: new ListView(
                    controller: controller,
                    children: KStates.Select<string, Widget>(state => new SizedBox(
                        height: 200.0,
                        child: new Text(state))).ToList()))));

        Assert.Empty(log);

        TestGesture gesture = tester.StartGesture(new Offset(100.0, 100.0), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -100.0));

        Assert.Equal(
            (Type[])[typeof(ScrollStartNotification), typeof(UserScrollNotification), typeof(ScrollUpdateNotification)],
            log);
        log.Clear();

        tester.Pump();

        controller.JumpTo(550.0);

        Assert.Equal(550.0, controller.Offset);
        Assert.Equal(
            (Type[])
            [
                typeof(ScrollEndNotification),
                typeof(UserScrollNotification),
                typeof(ScrollStartNotification),
                typeof(ScrollUpdateNotification),
                typeof(ScrollEndNotification),
            ],
            log);
        log.Clear();

        tester.Pump();
        gesture.MoveBy(new Offset(0.0, -100.0));

        Assert.Equal(550.0, controller.Offset);
        Assert.Empty(log);
    }

    [Fact(DisplayName = "PrimaryScrollController.automaticallyInheritOnPlatforms defaults to all mobile platforms")]
    public void PrimaryScrollControllerAutomaticallyInheritOnPlatformsDefaultsToAllMobilePlatfor()
    {
        var controller = new ScrollController();
        var primaryScrollController = new PrimaryScrollController(controller: controller, child: new SizedBox());
        Assert.Equal(TargetPlatformVariant.Mobile().Values, primaryScrollController.AutomaticallyInheritForPlatforms);
    }

    [Fact(DisplayName = "Vertical CustomScrollViews are not primary by default")]
    public void VerticalCustomScrollViewsAreNotPrimaryByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        var view = new CustomScrollView();
        Assert.Null(view.Primary);
    }

    [Theory(DisplayName = "Vertical CustomScrollViews use PrimaryScrollController by default on mobile")]
    [MemberData(nameof(TargetPlatformVariant.MobileData), MemberType = typeof(TargetPlatformVariant))]
    public void VerticalCustomScrollViewsUsePrimaryScrollControllerByDefaultOnMobile(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        tester.PumpWidget(PrimaryScrollControllerBoilerplate(child: new CustomScrollView(), controller: controller));
        Assert.True(controller.HasClients);
    }

    [Theory(DisplayName = "Vertical CustomScrollViews don't use PrimaryScrollController by default on desktop")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void VerticalCustomScrollViewsDontUsePrimaryScrollControllerByDefaultOnDesktop(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        tester.PumpWidget(PrimaryScrollControllerBoilerplate(child: new CustomScrollView(), controller: controller));
        Assert.False(controller.HasClients);
    }

    [Theory(DisplayName = "Vertical ListViews use PrimaryScrollController by default on mobile")]
    [MemberData(nameof(TargetPlatformVariant.MobileData), MemberType = typeof(TargetPlatformVariant))]
    public void VerticalListViewsUsePrimaryScrollControllerByDefaultOnMobile(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        tester.PumpWidget(PrimaryScrollControllerBoilerplate(child: new ListView(), controller: controller));
        Assert.True(controller.HasClients);
    }

    [Theory(DisplayName = "Vertical ListViews don't use PrimaryScrollController by default on desktop")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void VerticalListViewsDontUsePrimaryScrollControllerByDefaultOnDesktop(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        tester.PumpWidget(PrimaryScrollControllerBoilerplate(child: new ListView(), controller: controller));
        Assert.False(controller.HasClients);
    }

    [Fact(DisplayName = "Vertical GridViews are not primary by default")]
    public void VerticalGridViewsAreNotPrimaryByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        var view = GridView.Count(crossAxisCount: 1);
        Assert.Null(view.Primary);
    }

    [Theory(DisplayName = "Vertical GridViews use PrimaryScrollController by default on mobile")]
    [MemberData(nameof(TargetPlatformVariant.MobileData), MemberType = typeof(TargetPlatformVariant))]
    public void VerticalGridViewsUsePrimaryScrollControllerByDefaultOnMobile(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        tester.PumpWidget(PrimaryScrollControllerBoilerplate(
            child: GridView.Count(crossAxisCount: 1),
            controller: controller));
        Assert.True(controller.HasClients);
    }

    [Theory(DisplayName = "Vertical GridViews don't use PrimaryScrollController by default on desktop")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void VerticalGridViewsDontUsePrimaryScrollControllerByDefaultOnDesktop(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        tester.PumpWidget(PrimaryScrollControllerBoilerplate(
            child: GridView.Count(crossAxisCount: 1),
            controller: controller));
        Assert.False(controller.HasClients);
    }

    [Fact(DisplayName = "Horizontal CustomScrollViews are non-primary by default")]
    public void HorizontalCustomScrollViewsAreNonPrimaryByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller1 = new ScrollController();
        var controller2 = new ScrollController();
        tester.PumpWidget(PrimaryScrollControllerBoilerplate(
            child: new CustomScrollView(scrollDirection: Axis.Horizontal, controller: controller2),
            controller: controller1));
        Assert.False(controller1.HasClients);
    }

    [Fact(DisplayName = "Horizontal ListViews are non-primary by default")]
    public void HorizontalListViewsAreNonPrimaryByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller1 = new ScrollController();
        var controller2 = new ScrollController();
        tester.PumpWidget(PrimaryScrollControllerBoilerplate(
            child: new ListView(scrollDirection: Axis.Horizontal, controller: controller2),
            controller: controller1));
        Assert.False(controller1.HasClients);
    }

    [Fact(DisplayName = "Horizontal GridViews are non-primary by default")]
    public void HorizontalGridViewsAreNonPrimaryByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller1 = new ScrollController();
        var controller2 = new ScrollController();
        tester.PumpWidget(PrimaryScrollControllerBoilerplate(
            child: GridView.Count(scrollDirection: Axis.Horizontal, controller: controller2, crossAxisCount: 1),
            controller: controller1));
        Assert.False(controller1.HasClients);
    }

    [Fact(DisplayName = "CustomScrollViews with controllers are non-primary by default")]
    public void CustomScrollViewsWithControllersAreNonPrimaryByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller1 = new ScrollController();
        var controller2 = new ScrollController();
        tester.PumpWidget(PrimaryScrollControllerBoilerplate(
            child: new CustomScrollView(controller: controller2),
            controller: controller1));
        Assert.False(controller1.HasClients);
    }

    [Fact(DisplayName = "ListViews with controllers are non-primary by default")]
    public void ListViewsWithControllersAreNonPrimaryByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller1 = new ScrollController();
        var controller2 = new ScrollController();
        tester.PumpWidget(PrimaryScrollControllerBoilerplate(
            child: new ListView(controller: controller2),
            controller: controller1));
        Assert.False(controller1.HasClients);
    }

    [Fact(DisplayName = "GridViews with controllers are non-primary by default")]
    public void GridViewsWithControllersAreNonPrimaryByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller1 = new ScrollController();
        var controller2 = new ScrollController();
        tester.PumpWidget(PrimaryScrollControllerBoilerplate(
            child: GridView.Count(controller: controller2, crossAxisCount: 1),
            controller: controller1));
        Assert.False(controller1.HasClients);
    }

    [Fact(DisplayName = "CustomScrollView sets PrimaryScrollController when primary")]
    public void CustomScrollViewSetsPrimaryScrollControllerWhenPrimary()
    {
        using FrameworkDartTester tester = CreateTester();
        var primaryScrollController = new ScrollController();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new PrimaryScrollController(
                controller: primaryScrollController,
                child: new CustomScrollView(primary: true))));
        Scrollable scrollable = tester.Widget<Scrollable>(Find.ByType<Scrollable>());
        Assert.Equal(primaryScrollController, scrollable.Controller);
    }

    [Fact(DisplayName = "GridView sets PrimaryScrollController when primary")]
    public void GridViewSetsPrimaryScrollControllerWhenPrimary()
    {
        using FrameworkDartTester tester = CreateTester();
        var primaryScrollController = new ScrollController();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new PrimaryScrollController(
                controller: primaryScrollController,
                child: GridView.Count(primary: true, crossAxisCount: 1))));
        Scrollable scrollable = tester.Widget<Scrollable>(Find.ByType<Scrollable>());
        Assert.Equal(primaryScrollController, scrollable.Controller);
    }

    [Fact(DisplayName = "Nested scrollables have a null PrimaryScrollController")]
    public void NestedScrollablesHaveANullPrimaryScrollController()
    {
        using FrameworkDartTester tester = CreateTester();
        var innerKey = new ValueKey<string>("inner");
        var primaryScrollController = new ScrollController();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new PrimaryScrollController(
                controller: primaryScrollController,
                child: new ListView(
                    primary: true,
                    children:
                    [
                        new Container(
                            constraints: new BoxConstraints(MaxHeight: 200.0),
                            child: new ListView(key: innerKey, primary: true)),
                    ]))));

        Scrollable innerScrollable = tester.Widget<Scrollable>(Find.Descendant(
            of: Find.ByKey(innerKey),
            matching: Find.ByType<Scrollable>()));
        Assert.Null(innerScrollable.Controller);
    }

    [Fact(DisplayName = "Primary ListViews are always scrollable")]
    public void PrimaryListViewsAreAlwaysScrollable()
    {
        using FrameworkDartTester tester = CreateTester();
        var view = new ListView(primary: true);
        Assert.IsAssignableFrom<AlwaysScrollableScrollPhysics>(view.Physics);
    }

    [Fact(DisplayName = "Non-primary ListViews are not always scrollable")]
    public void NonPrimaryListViewsAreNotAlwaysScrollable()
    {
        using FrameworkDartTester tester = CreateTester();
        var view = new ListView(primary: false);
        Assert.False(view.Physics is AlwaysScrollableScrollPhysics);
    }

    [Fact(DisplayName = "Defaulting-to-primary ListViews are always scrollable")]
    public void DefaultingToPrimaryListViewsAreAlwaysScrollable()
    {
        using FrameworkDartTester tester = CreateTester();
        var view = new ListView();
        Assert.IsAssignableFrom<AlwaysScrollableScrollPhysics>(view.Physics);
    }

    [Fact(DisplayName = "Defaulting-to-not-primary ListViews are not always scrollable")]
    public void DefaultingToNotPrimaryListViewsAreNotAlwaysScrollable()
    {
        using FrameworkDartTester tester = CreateTester();
        var view = new ListView(scrollDirection: Axis.Horizontal);
        Assert.False(view.Physics is AlwaysScrollableScrollPhysics);
    }

    [Fact(DisplayName = "primary:true leads to scrolling")]
    public void PrimaryTrueLeadsToScrolling()
    {
        using FrameworkDartTester tester = CreateTester();
        bool scrolled = false;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new NotificationListener<OverscrollNotification>(
                onNotification: message =>
                {
                    scrolled = true;
                    return false;
                },
                child: new ListView(primary: true))));
        tester.DragFrom(new Offset(100.0, 100.0), new Offset(0.0, 100.0));
        Assert.True(scrolled);
    }

    [Fact(DisplayName = "primary:false leads to no scrolling")]
    public void PrimaryFalseLeadsToNoScrolling()
    {
        using FrameworkDartTester tester = CreateTester();
        bool scrolled = false;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new NotificationListener<OverscrollNotification>(
                onNotification: message =>
                {
                    scrolled = true;
                    return false;
                },
                child: new ListView(primary: false))));
        tester.DragFrom(new Offset(100.0, 100.0), new Offset(0.0, 100.0));
        Assert.False(scrolled);
    }

    [Fact(DisplayName = "physics:AlwaysScrollableScrollPhysics actually overrides primary:false default behavior")]
    public void PhysicsAlwaysScrollableScrollPhysicsActuallyOverridesPrimaryFalseDefaultBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        bool scrolled = false;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new NotificationListener<OverscrollNotification>(
                onNotification: message =>
                {
                    scrolled = true;
                    return false;
                },
                child: new ListView(primary: false, physics: new AlwaysScrollableScrollPhysics()))));
        tester.DragFrom(new Offset(100.0, 100.0), new Offset(0.0, 100.0));
        Assert.True(scrolled);
    }

    [Fact(DisplayName = "physics:ScrollPhysics actually overrides primary:true default behavior")]
    public void PhysicsScrollPhysicsActuallyOverridesPrimaryTrueDefaultBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        bool scrolled = false;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new NotificationListener<OverscrollNotification>(
                onNotification: message =>
                {
                    scrolled = true;
                    return false;
                },
                child: new ListView(primary: true, physics: new ScrollPhysics()))));
        tester.DragFrom(new Offset(100.0, 100.0), new Offset(0.0, 100.0));
        Assert.False(scrolled);
    }

    [Fact(DisplayName = "separatorBuilder must return something")]
    public void SeparatorBuilderMustReturnSomething()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> listOfValues = ["ALPHA", "BETA", "GAMMA", "DELTA"];

        Widget BuildDivider()
        {
            return new Padding(
                insets: EdgeInsets.All(4.0),
                child: new ColoredBox(
                    color: new Color(0xFF000000),
                    child: new SizedBox(height: 4.0, width: double.PositiveInfinity)));
        }

        Widget BuildFrame(Widget firstSeparator)
        {
            return new TestWidgetsApp(home: ListView.Separated(
                itemBuilder: (context, index) => new Text(listOfValues[index]),
                separatorBuilder: (context, index) => index == 0 ? firstSeparator : BuildDivider(),
                itemCount: listOfValues.Count));
        }

        // A separatorBuilder that always returns a divider is fine
        tester.PumpWidget(BuildFrame(BuildDivider()));
        Assert.Null(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "ListView asserts on both non-null itemExtent and prototypeItem")]
    public void ListViewAssertsOnBothNonNullItemExtentAndPrototypeItem()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.ThrowsAny<AssertionError>(() => new ListView(itemExtent: 100.0, prototypeItem: new SizedBox()));
    }

    [DebugOnlyFact(DisplayName = "ListView.custom asserts on both non-null itemExtent and prototypeItem")]
    public void ListViewCustomAssertsOnBothNonNullItemExtentAndPrototypeItem()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.ThrowsAny<AssertionError>(() => ListView.Custom(
            childrenDelegate: new SliverChildBuilderDelegate((context, index) => new SizedBox()),
            itemExtent: 100.0,
            prototypeItem: new SizedBox()));
    }

    [DebugOnlyFact(DisplayName = "Fallback ScrollActions handle too many positions with error message")]
    public void FallbackScrollActionsHandleTooManyPositionsWithErrorMessage()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget GetScrollView()
        {
            return new SizedBox(
                width: 400.0,
                child: new CustomScrollView(
                    primary: true,
                    slivers: Enumerable.Range(0, 20)
                        .Select<int, Widget>(index => new SliverToBoxAdapter(child: new Focus(child: new SizedBox(
                        key: new ValueKey<string>($"Box {index}"),
                        height: 50.0)))).ToList()));
        }

        tester.PumpWidget(new TestWidgetsApp(home: new Row(children: [GetScrollView(), GetScrollView()])));
        tester.PumpAndSettle();
        Assert.Equal(
            Rect.FromLTRB(0.0, 0.0, 400.0, 50.0),
            tester.GetRect(Find.ByKey(new ValueKey<string>("Box 0"), skipOffstage: false).First));
        tester.SendKeyEvent(LogicalKeyboardKey.PageDown);
        var exception = (AssertionError)tester.TakeException()!;
        Assert.IsAssignableFrom<AssertionError>(exception);
        Assert.Contains(
            "A ScrollAction was invoked with the PrimaryScrollController, but "
                + "more than one ScrollPosition is attached.",
            exception.Message);
    }

    [Fact(DisplayName = "if itemExtent is non-null, children have same extent in the scroll direction")]
    public void IfItemExtentIsNonNullChildrenHaveSameExtentInTheScrollDirection()
    {
        using FrameworkDartTester tester = CreateTester();
        List<int> numbers = [0, 1, 2];

        tester.PumpWidget(new TestWidgetsApp(home: new StatefulBuilder(builder: (context, setState) => ListView.Builder(
            itemBuilder: (context, index) => new SizedBox(
                key: new ValueKey<int>(numbers[index]),
                height: 20.0 + numbers[index] * 10.0,
                child: new ReorderableDragStartListener(index: index, child: new Text(numbers[index].ToString()))),
            itemCount: numbers.Count,
            itemExtent: 30.0))));

        double item0Height = tester.GetSize(Find.Text("0").HitTestable()).Height;
        double item1Height = tester.GetSize(Find.Text("1").HitTestable()).Height;
        double item2Height = tester.GetSize(Find.Text("2").HitTestable()).Height;

        Assert.Equal(30.0, item0Height);
        Assert.Equal(30.0, item1Height);
        Assert.Equal(30.0, item2Height);
    }

    [Fact(DisplayName = "if prototypeItem is non-null, children have same extent in the scroll direction")]
    public void IfPrototypeItemIsNonNullChildrenHaveSameExtentInTheScrollDirection()
    {
        using FrameworkDartTester tester = CreateTester();
        List<int> numbers = [0, 1, 2];

        tester.PumpWidget(new TestWidgetsApp(home: new StatefulBuilder(builder: (context, setState) => ListView.Builder(
            itemBuilder: (context, index) => new SizedBox(
                key: new ValueKey<int>(numbers[index]),
                height: 20.0 + numbers[index] * 10.0,
                child: new ReorderableDragStartListener(index: index, child: new Text(numbers[index].ToString()))),
            itemCount: numbers.Count,
            prototypeItem: new SizedBox(height: 30.0, child: new Text("3"))))));

        double item0Height = tester.GetSize(Find.Text("0").HitTestable()).Height;
        double item1Height = tester.GetSize(Find.Text("1").HitTestable()).Height;
        double item2Height = tester.GetSize(Find.Text("2").HitTestable()).Height;

        Assert.Equal(30.0, item0Height);
        Assert.Equal(30.0, item1Height);
        Assert.Equal(30.0, item2Height);
    }

    [Fact(DisplayName = "ListView.separated findItemIndexCallback preserves state correctly")]
    public void ListViewSeparatedFindItemIndexCallbackPreservesStateCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> items = ["A", "B", "C"];

        Widget BuildFrame(List<string> itemList)
        {
            return new TestWidgetsApp(home: ListView.Separated(
                itemCount: itemList.Count,
                findItemIndexCallback: key =>
                {
                    var valueKey = (ValueKey<string>)key;
                    return itemList.IndexOf(valueKey.Value);
                },
                itemBuilder: (context, index) => new ItemWidget(
                    key: new ValueKey<string>(itemList[index]),
                    value: itemList[index]),
                separatorBuilder: (context, index) => new SizedBox()));
        }

        // Build initial frame
        tester.PumpWidget(BuildFrame(items));

        Finder texts = Find.ByType<Text>();
        Finds.NWidgets(texts, 3);

        // Store all text in list
        var textValues = Enumerable.Range(0, 3).Select<int, string?>(
            index => ((Text)tester.Widget<Widget>(texts.At(index))).Data).ToList();

        tester.PumpWidget(BuildFrame(items));
        tester.Pump();

        Finder updatedTexts = Find.ByType<Text>();
        Finds.NWidgets(updatedTexts, 3);

        var updatedTextValues = Enumerable.Range(0, 3).Select<int, string?>(
            index => ((Text)tester.Widget<Widget>(updatedTexts.At(index))).Data).ToList();

        Assert.Equal(updatedTextValues, textValues);
    }

    [Fact(DisplayName = "SliverList.separated findItemIndexCallback preserves state correctly")]
    public void SliverListSeparatedFindItemIndexCallbackPreservesStateCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> items = ["A", "B", "C"];

        Widget BuildFrame(List<string> itemList)
        {
            return new TestWidgetsApp(home: new CustomScrollView(
                slivers:
                [
                    SliverList.Separated(
                        itemCount: itemList.Count,
                        findItemIndexCallback: key =>
                        {
                            var valueKey = (ValueKey<string>)key;
                            return itemList.IndexOf(valueKey.Value);
                        },
                        itemBuilder: (context, index) => new ItemWidget(
                            key: new ValueKey<string>(itemList[index]),
                            value: itemList[index]),
                        separatorBuilder: (context, index) => new SizedBox()),
                ]));
        }

        // Build initial frame
        tester.PumpWidget(BuildFrame(items));

        Finder texts = Find.ByType<Text>();
        Finds.NWidgets(texts, 3);

        // Store all text in list
        var textValues = Enumerable.Range(0, 3).Select<int, string?>(
            index => ((Text)tester.Widget<Widget>(texts.At(index))).Data).ToList();

        tester.PumpWidget(BuildFrame(items));
        tester.Pump();

        Finder updatedTexts = Find.ByType<Text>();
        Finds.NWidgets(updatedTexts, 3);

        var updatedTextValues = Enumerable.Range(0, 3).Select<int, string?>(
            index => ((Text)tester.Widget<Widget>(updatedTexts.At(index))).Data).ToList();

        Assert.Equal(updatedTextValues, textValues);
    }

    private sealed class ItemWidget : StatefulWidget
    {
        public string Value { get; }

        public ItemWidget(string value, Key? key = null) : base(key: key)
        {
            Value = value;
        }

        public override State CreateState() => new ItemWidgetState();
    }

    private sealed class ItemWidgetState : State<ItemWidget>
    {
        public int RandomInt { get; set; } = new Random().Next(1000);

        public override Widget Build(BuildContext context)
        {
            return new Text($"{Widget.Value}: {RandomInt}");
        }
    }

    private static Widget PrimaryScrollControllerBoilerplate(Widget child, ScrollController controller)
    {
        return new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new PrimaryScrollController(controller: controller, child: child)));
    }
}
