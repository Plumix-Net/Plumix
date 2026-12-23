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

// Dart parity source: material_ui/test/persistent_bottom_sheet_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class PersistentBottomSheetUpstreamDartParityTests : UpstreamDartTestBase
{
    private static void CheckNonLinearAnimation(FrameworkDartTester tester)
    {
        Offset firstPosition = tester.GetCenter(Find.Text("One"));
        tester.Pump(Ms(30));
        Offset secondPosition = tester.GetCenter(Find.Text("One"));
        tester.Pump(Ms(30));
        Offset thirdPosition = tester.GetCenter(Find.Text("One"));

        double dyDelta1 = secondPosition.Dy - firstPosition.Dy;
        double dyDelta2 = thirdPosition.Dy - secondPosition.Dy;

        // If the animation were linear, these two values would be the same.
        NotNear(dyDelta2, dyDelta1, 0.1);
    }

    [Fact(DisplayName = "Persistent draggableScrollableSheet localHistoryEntries test")]
    public void PersistentDraggableScrollableSheetLocalHistoryEntriesTest()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/110123
        Widget BuildFrame(Widget? bottomSheet)
        {
            return new MaterialApp(home: new Scaffold(
                appBar: new AppBar(),
                body: new Center(child: new Text("body")),
                bottomSheet: bottomSheet,
                floatingActionButton: new FloatingActionButton(onPressed: null, child: new Text("fab"))));
        }

        Widget draggableScrollableSheet = new DraggableScrollableSheet(
            expand: false,
            snap: true,
            initialChildSize: 0.3,
            minChildSize: 0.3,
            builder: (_, controller) =>
            {
                return ListView.Builder(
                    itemExtent: 50.0,
                    itemCount: 50,
                    itemBuilder: (_, index) => new Text($"Item {index}"),
                    controller: controller);
            });

        tester.PumpWidget(BuildFrame(draggableScrollableSheet));
        tester.PumpAndSettle();

        Finds.Nothing(Find.ByType<BackButton>().HitTestable());

        tester.Drag(Find.Text("Item 2"), new Offset(0, -200.0));
        tester.PumpAndSettle();
        // We've started to drag up, we should have a back button now for a11y
        Finds.OneWidget(Find.ByType<BackButton>().HitTestable());

        tester.Fling(Find.Text("Item 2"), new Offset(0, 200.0), 2000.0);
        tester.PumpAndSettle();
        // BackButton should be hidden
        Finds.Nothing(Find.ByType<BackButton>().HitTestable());

        // Show the back button again
        tester.Drag(Find.Text("Item 2"), new Offset(0, -200.0));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByType<BackButton>().HitTestable());

        // Remove the draggableScrollableSheet should hide the back button
        tester.PumpWidget(BuildFrame(null));
        Finds.Nothing(Find.ByType<BackButton>().HitTestable());
    }

    [Fact(DisplayName = "Verify that a BottomSheet can be rebuilt with ScaffoldFeatureController.setState()")]
    public void VerifyThatABottomSheetCanBeRebuiltWithScaffoldFeatureControllerSetState()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        int buildCount = 0;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: scaffoldKey,
            body: new Center(child: new Text("body")))));

        PersistentBottomSheetController bottomSheet = scaffoldKey.CurrentState!.ShowBottomSheet(_ =>
        {
            return new Builder(builder: _ =>
            {
                buildCount += 1;
                return new Container(height: 200.0);
            });
        });

        tester.Pump();
        Assert.Equal(1, buildCount);
        bottomSheet.SetState!(() => { });
        tester.Pump();
        Assert.Equal(2, buildCount);
    }

    [Fact(DisplayName = "Verify that a persistent BottomSheet cannot be dismissed")]
    public void VerifyThatAPersistentBottomSheetCannotBeDismissed()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            body: new Center(child: new Text("body")),
            bottomSheet: new DraggableScrollableSheet(
                expand: false,
                builder: (_, controller) =>
                {
                    return new ListView(
                        controller: controller,
                        shrinkWrap: true,
                        children: [
                            new SizedBox(height: 100.0, child: new Text("One")),
                            new SizedBox(height: 100.0, child: new Text("Two")),
                            new SizedBox(height: 100.0, child: new Text("Three"))
                        ]);
                }))));

        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Two"));

        tester.Drag(Find.Text("Two"), new Offset(0.0, 400.0));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Two"));
    }

    [Fact(DisplayName = "Verify that a scrollable BottomSheet can be dismissed")]
    public void VerifyThatAScrollableBottomSheetCanBeDismissed()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: scaffoldKey,
            body: new Center(child: new Text("body")))));

        scaffoldKey.CurrentState!.ShowBottomSheet(_ =>
        {
            return new ListView(
                shrinkWrap: true,
                primary: false,
                children: [
                    new SizedBox(height: 100.0, child: new Text("One")),
                    new SizedBox(height: 100.0, child: new Text("Two")),
                    new SizedBox(height: 100.0, child: new Text("Three"))
                ]);
        });

        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Two"));

        tester.Drag(Find.Text("Two"), new Offset(0.0, 400.0));
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("Two"));
    }

    [Fact(DisplayName = "Verify DraggableScrollableSheet.shouldCloseOnMinExtent == false prevents dismissal")]
    public void VerifyDraggableScrollableSheetShouldCloseOnMinExtentFalsePreventsDismissal()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: scaffoldKey,
            body: new Center(child: new Text("body")))));

        scaffoldKey.CurrentState!.ShowBottomSheet(_ =>
        {
            return new DraggableScrollableSheet(
                expand: false,
                shouldCloseOnMinExtent: false,
                builder: (_, controller) =>
                {
                    return new ListView(
                        controller: controller,
                        shrinkWrap: true,
                        children: [
                            new SizedBox(height: 100.0, child: new Text("One")),
                            new SizedBox(height: 100.0, child: new Text("Two")),
                            new SizedBox(height: 100.0, child: new Text("Three"))
                        ]);
                });
        });

        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Two"));

        tester.Drag(Find.Text("Two"), new Offset(0.0, 400.0));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Two"));
    }

    [Fact(DisplayName = "Verify that a BottomSheet animates non-linearly")]
    public void VerifyThatABottomSheetAnimatesNonLinearly()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: scaffoldKey,
            body: new Center(child: new Text("body")))));

        scaffoldKey.CurrentState!.ShowBottomSheet(_ =>
        {
            return new ListView(
                shrinkWrap: true,
                primary: false,
                children: [
                    new SizedBox(height: 100.0, child: new Text("One")),
                    new SizedBox(height: 100.0, child: new Text("Two")),
                    new SizedBox(height: 100.0, child: new Text("Three"))
                ]);
        });
        tester.Pump();
        CheckNonLinearAnimation(tester);

        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Two"));

        tester.Drag(Find.Text("Two"), new Offset(0.0, 200.0));
        CheckNonLinearAnimation(tester);
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("Two"));
    }

    [Fact(DisplayName = "Verify that a scrollControlled BottomSheet can be dismissed")]
    public void VerifyThatAScrollControlledBottomSheetCanBeDismissed()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: scaffoldKey,
            body: new Center(child: new Text("body")))));

        scaffoldKey.CurrentState!.ShowBottomSheet(_ =>
        {
            return new DraggableScrollableSheet(
                expand: false,
                builder: (_, controller) =>
                {
                    return new ListView(
                        shrinkWrap: true,
                        controller: controller,
                        children: [
                            new SizedBox(height: 100.0, child: new Text("One")),
                            new SizedBox(height: 100.0, child: new Text("Two")),
                            new SizedBox(height: 100.0, child: new Text("Three"))
                        ]);
                });
        });

        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Two"));

        tester.Drag(Find.Text("Two"), new Offset(0.0, 400.0));
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("Two"));
    }

    [Fact(DisplayName = "Verify that a persistent BottomSheet can fling up and hide the fab")]
    public void VerifyThatAPersistentBottomSheetCanFlingUpAndHideTheFab()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            appBar: new AppBar(),
            body: new Center(child: new Text("body")),
            bottomSheet: new DraggableScrollableSheet(
                expand: false,
                builder: (_, controller) =>
                {
                    return ListView.Builder(
                        itemExtent: 50.0,
                        itemCount: 50,
                        itemBuilder: (_, index) => new Text($"Item {index}"),
                        controller: controller);
                }),
            floatingActionButton: new FloatingActionButton(onPressed: null, child: new Text("fab")))));

        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Item 2"));
        Finds.Nothing(Find.Text("Item 22"));
        Finds.OneWidget(Find.ByType<FloatingActionButton>());
        Finds.OneWidget(Find.ByType<FloatingActionButton>().HitTestable());
        Finds.Nothing(Find.ByType<BackButton>().HitTestable());

        tester.Drag(Find.Text("Item 2"), new Offset(0, -20.0));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Item 2"));
        Finds.Nothing(Find.Text("Item 22"));
        Finds.OneWidget(Find.ByType<FloatingActionButton>());
        Finds.OneWidget(Find.ByType<FloatingActionButton>().HitTestable());

        tester.Fling(Find.Text("Item 2"), new Offset(0.0, -600.0), 2000.0);
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("Item 2"));
        Finds.OneWidget(Find.Text("Item 22"));
        Finds.OneWidget(Find.ByType<FloatingActionButton>());
        Finds.Nothing(Find.ByType<FloatingActionButton>().HitTestable());
    }

    [Fact(DisplayName = "Verify that a back button resets a persistent BottomSheet")]
    public void VerifyThatABackButtonResetsAPersistentBottomSheet()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            appBar: new AppBar(),
            body: new Center(child: new Text("body")),
            bottomSheet: new DraggableScrollableSheet(
                expand: false,
                builder: (_, controller) =>
                {
                    return ListView.Builder(
                        itemExtent: 50.0,
                        itemCount: 50,
                        itemBuilder: (_, index) => new Text($"Item {index}"),
                        controller: controller);
                }),
            floatingActionButton: new FloatingActionButton(onPressed: null, child: new Text("fab")))));

        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Item 2"));
        Finds.Nothing(Find.Text("Item 22"));
        Finds.Nothing(Find.ByType<BackButton>().HitTestable());

        tester.Drag(Find.Text("Item 2"), new Offset(0, -20.0));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Item 2"));
        Finds.Nothing(Find.Text("Item 22"));
        // We've started to drag up, we should have a back button now for a11y
        Finds.OneWidget(Find.ByType<BackButton>().HitTestable());

        tester.Tap(Find.ByType<BackButton>());
        tester.PumpAndSettle();

        Finds.Nothing(Find.ByType<BackButton>().HitTestable());
        Finds.OneWidget(Find.Text("Item 2"));
        Finds.Nothing(Find.Text("Item 22"));

        tester.Fling(Find.Text("Item 2"), new Offset(0.0, -600.0), 2000.0);
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("Item 2"));
        Finds.OneWidget(Find.Text("Item 22"));
        Finds.OneWidget(Find.ByType<BackButton>().HitTestable());

        tester.Tap(Find.ByType<BackButton>());
        tester.PumpAndSettle();

        Finds.Nothing(Find.ByType<BackButton>().HitTestable());
        Finds.OneWidget(Find.Text("Item 2"));
        Finds.Nothing(Find.Text("Item 22"));
    }

    [Fact(DisplayName = "Verify that a scrollable BottomSheet hides the fab when scrolled up")]
    public void VerifyThatAScrollableBottomSheetHidesTheFabWhenScrolledUp()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: scaffoldKey,
            body: new Center(child: new Text("body")),
            floatingActionButton: new FloatingActionButton(onPressed: null, child: new Text("fab")))));

        scaffoldKey.CurrentState!.ShowBottomSheet(_ =>
        {
            return new DraggableScrollableSheet(
                expand: false,
                builder: (_, controller) =>
                {
                    return new ListView(
                        controller: controller,
                        shrinkWrap: true,
                        children: [
                            new SizedBox(height: 100.0, child: new Text("One")),
                            new SizedBox(height: 100.0, child: new Text("Two")),
                            new SizedBox(height: 100.0, child: new Text("Three")),
                            new SizedBox(height: 100.0, child: new Text("Three")),
                            new SizedBox(height: 100.0, child: new Text("Three")),
                            new SizedBox(height: 100.0, child: new Text("Three")),
                            new SizedBox(height: 100.0, child: new Text("Three")),
                            new SizedBox(height: 100.0, child: new Text("Three")),
                            new SizedBox(height: 100.0, child: new Text("Three")),
                            new SizedBox(height: 100.0, child: new Text("Three")),
                            new SizedBox(height: 100.0, child: new Text("Three"))
                        ]);
                });
        });

        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Two"));
        Finds.OneWidget(Find.ByType<FloatingActionButton>().HitTestable());

        tester.Drag(Find.Text("Two"), new Offset(0.0, -600.0));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Two"));
        Finds.OneWidget(Find.ByType<FloatingActionButton>());
        Finds.Nothing(Find.ByType<FloatingActionButton>().HitTestable());
    }

    [Fact(DisplayName = "Scaffold removes top MediaQuery padding")]
    public void ScaffoldRemovesTopMediaQueryPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        BuildContext scaffoldContext = null!;
        BuildContext bottomSheetContext = null!;

        tester.PumpWidget(new MaterialApp(home: new MediaQuery(
            data: new MediaQueryData(Padding: EdgeInsets.All(50.0)),
            child: new Scaffold(
                resizeToAvoidBottomInset: false,
                body: new Builder(builder: context =>
                {
                    scaffoldContext = context;
                    return new Container();
                })))));

        tester.Pump();

        MaterialBottomSheets.ShowBottomSheet(
            context: scaffoldContext,
            builder: context =>
            {
                bottomSheetContext = context;
                return new Container();
            });

        tester.Pump();

        Assert.Equal(
            EdgeInsets.Only(bottom: 50.0, left: 50.0, right: 50.0),
            MediaQuery.Of(bottomSheetContext).Padding);
    }

    // Regression test for https://github.com/flutter/flutter/issues/71435
    [Fact(DisplayName =
        "Scaffold.bottomSheet should be updated without creating a new RO when the new widget has the same key "
        + "and type.")]
    public void ScaffoldBottomSheetShouldBeUpdatedWithoutCreatingANewROWhenTheNewWidgetHasTheSameKeyAndTyp()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(string text)
        {
            return new MaterialApp(home: new Scaffold(body: new Placeholder(), bottomSheet: new Text(text)));
        }

        tester.PumpWidget(BuildFrame("I love Flutter!"));
        RenderParagraph renderBeforeUpdate = tester.RenderObject<RenderParagraph>(Find.Text("I love Flutter!"));

        tester.PumpWidget(BuildFrame("Flutter is the best!"));
        tester.PumpAndSettle();
        RenderParagraph renderAfterUpdate = tester.RenderObject<RenderParagraph>(Find.Text("Flutter is the best!"));

        Assert.Equal(renderAfterUpdate, renderBeforeUpdate);
    }

    [Fact(DisplayName = "Verify that visual properties are passed through")]
    public void VerifyThatVisualPropertiesArePassedThrough()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        Color color = MaterialColors.Pink;
        double elevation = 9.0;
        ShapeBorder shape = new BeveledRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(12)));
        Clip clipBehavior = Clip.AntiAlias;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: scaffoldKey,
            body: new Center(child: new Text("body")))));

        scaffoldKey.CurrentState!.ShowBottomSheet(
            _ =>
            {
                return new ListView(
                    shrinkWrap: true,
                    primary: false,
                    children: [
                        new SizedBox(height: 100.0, child: new Text("One")),
                        new SizedBox(height: 100.0, child: new Text("Two")),
                        new SizedBox(height: 100.0, child: new Text("Three"))
                    ]);
            },
            backgroundColor: color,
            elevation: elevation,
            shape: shape,
            clipBehavior: clipBehavior);

        tester.PumpAndSettle();

        BottomSheet bottomSheet = tester.Widget<BottomSheet>(Find.ByType<BottomSheet>());
        Assert.Equal(color, bottomSheet.BackgroundColor);
        Assert.Equal(elevation, bottomSheet.Elevation);
        Assert.Equal(shape, bottomSheet.Shape);
        Assert.Equal(clipBehavior, bottomSheet.ClipBehavior);
    }

    // Regression test for https://github.com/flutter/flutter/issues/6451
    [Theory(DisplayName = "Check back gesture with a persistent bottom sheet showing")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void CheckBackGestureWithAPersistentBottomSheetShowing(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var containerKey1 = new LabeledGlobalKey<ScaffoldState>(null);
        var containerKey2 = new LabeledGlobalKey<PersistentBottomSheetTestState>(null);
        var routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = _ => new Scaffold(key: containerKey1, body: new Text("Home")),
            ["/sheet"] = _ => new PersistentBottomSheetTest(key: containerKey2)
        };

        tester.PumpWidget(new MaterialApp(routes: routes));

        Navigator.PushNamed(containerKey1.CurrentContext!, "/sheet");

        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        Finds.Nothing(Find.Text("Home"));
        ExpectOnstage(Find.Text("Sheet"));

        // Drag from left edge to invoke the gesture. We should go back.
        TestGesture gesture = tester.StartGesture(new Offset(5.0, 100.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(500.0, 0.0));
        gesture.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        Navigator.PushNamed(containerKey1.CurrentContext!, "/sheet");

        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        Finds.Nothing(Find.Text("Home"));
        ExpectOnstage(Find.Text("Sheet"));

        // Show the bottom sheet.
        PersistentBottomSheetTestState sheet = containerKey2.CurrentState!;
        sheet.ShowBottomSheet();

        tester.Pump(TimeSpan.FromSeconds(1));

        // Drag from left edge to invoke the gesture. Nothing should happen.
        gesture = tester.StartGesture(new Offset(5.0, 100.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(500.0, 0.0));
        gesture.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        Finds.Nothing(Find.Text("Home"));
        ExpectOnstage(Find.Text("Sheet"));

        // Sheet did not call setState (since the gesture did nothing).
        Assert.False(sheet.SetStateCalled);
    }

    private sealed class PersistentBottomSheetTest : StatefulWidget
    {
        public PersistentBottomSheetTest(Key? key = null) : base(key: key)
        {
        }

        public override PersistentBottomSheetTestState CreateState() => new PersistentBottomSheetTestState();
    }

    private sealed class PersistentBottomSheetTestState : State<PersistentBottomSheetTest>
    {
        private readonly GlobalKey<ScaffoldState> _scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);

        public bool SetStateCalled { get; set; } = false;

        public void ShowBottomSheet()
        {
            _scaffoldKey.CurrentState!.ShowBottomSheet(_ =>
            {
                return new Text("bottomSheet");
            }).Closed.WhenComplete(() =>
            {
                SetState(() =>
                {
                    SetStateCalled = true;
                });
            });
        }

        public override Widget Build(BuildContext context)
        {
            return new Scaffold(key: _scaffoldKey, body: new Text("Sheet"));
        }
    }
}
