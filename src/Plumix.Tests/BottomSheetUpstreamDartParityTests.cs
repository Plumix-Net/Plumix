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

// Dart parity source: material_ui/test/bottom_sheet_test.dart (material_ui 1.14.0)

[Collection(SchedulerTestCollection.Name)]
public sealed class BottomSheetUpstreamDartParityTests : UpstreamDartTestBase
{
    private static void CheckNonLinearAnimation(FrameworkDartTester tester)
    {
        Offset firstPosition = tester.GetCenter(Find.Text("BottomSheet"));
        tester.Pump(Ms(30));
        Offset secondPosition = tester.GetCenter(Find.Text("BottomSheet"));
        tester.Pump(Ms(30));
        Offset thirdPosition = tester.GetCenter(Find.Text("BottomSheet"));

        double dyDelta1 = secondPosition.Dy - firstPosition.Dy;
        double dyDelta2 = thirdPosition.Dy - secondPosition.Dy;

        // If the animation were linear, these two values would be the same.
        NotNear(dyDelta2, dyDelta1, 0.1);
    }

    [Fact(DisplayName = "Disposing app while bottom sheet is disappearing does not crash")]
    public void DisposingAppWhileBottomSheetIsDisappearingDoesNotCrash()
    {
        using FrameworkDartTester tester = CreateTester();
        BuildContext savedContext = null!;

        tester.PumpWidget(new MaterialApp(home: new Builder(builder: context =>
        {
            savedContext = context;
            return new Container();
        })));

        tester.Pump();
        Finds.Nothing(Find.Text("BottomSheet"));

        // Bring up bottom sheet.
        bool showBottomSheetThenCalled = false;
        MaterialBottomSheets.ShowModalBottomSheet<object?>(
            context: savedContext,
            builder: _ => new Text("BottomSheet")).Then(() =>
        {
            showBottomSheetThenCalled = true;
        });
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("BottomSheet"));
        Assert.False(showBottomSheetThenCalled);

        // Start closing animation of Bottom sheet.
        tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        tester.Pump();

        // Dispose app by replacing it with a container. This shouldn't crash.
        tester.PumpWidget(new Container());
    }

    [Fact(DisplayName = "Swiping down a BottomSheet should dismiss it by default")]
    public void SwipingDownABottomSheetShouldDismissItByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        bool showBottomSheetThenCalled = false;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: scaffoldKey,
            body: new Center(child: new Text("body")))));

        tester.Pump();
        Assert.False(showBottomSheetThenCalled);
        Finds.Nothing(Find.Text("BottomSheet"));

        scaffoldKey.CurrentState!.ShowBottomSheet(_ =>
        {
            return new SizedBox(height: 200.0, child: new Text("BottomSheet"));
        }).Closed.WhenComplete(() =>
        {
            showBottomSheetThenCalled = true;
        });

        tester.PumpAndSettle();
        Assert.False(showBottomSheetThenCalled);
        Finds.OneWidget(Find.Text("BottomSheet"));

        // Swipe the bottom sheet to dismiss it.
        tester.Drag(Find.Text("BottomSheet"), new Offset(0.0, 150.0));
        tester.PumpAndSettle(); // Bottom sheet dismiss animation.
        Assert.True(showBottomSheetThenCalled);
        Finds.Nothing(Find.Text("BottomSheet"));
    }

    [Fact(DisplayName = "Swiping down a BottomSheet should not dismiss it when enableDrag is false")]
    public void SwipingDownABottomSheetShouldNotDismissItWhenEnableDragIsFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        bool showBottomSheetThenCalled = false;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: scaffoldKey,
            body: new Center(child: new Text("body")))));

        tester.Pump();
        Assert.False(showBottomSheetThenCalled);
        Finds.Nothing(Find.Text("BottomSheet"));

        scaffoldKey.CurrentState!.ShowBottomSheet(
            _ =>
            {
                return new SizedBox(height: 200.0, child: new Text("BottomSheet"));
            },
            enableDrag: false).Closed.WhenComplete(() =>
        {
            showBottomSheetThenCalled = true;
        });

        tester.PumpAndSettle();
        Assert.False(showBottomSheetThenCalled);
        Finds.OneWidget(Find.Text("BottomSheet"));

        // Swipe the bottom sheet, attempting to dismiss it.
        tester.Drag(Find.Text("BottomSheet"), new Offset(0.0, 150.0));
        tester.PumpAndSettle(); // Bottom sheet should not dismiss.
        Assert.False(showBottomSheetThenCalled);
        Finds.OneWidget(Find.Text("BottomSheet"));
    }

    [Fact(DisplayName = "Swiping down a BottomSheet should dismiss it when enableDrag is true")]
    public void SwipingDownABottomSheetShouldDismissItWhenEnableDragIsTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        bool showBottomSheetThenCalled = false;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: scaffoldKey,
            body: new Center(child: new Text("body")))));

        tester.Pump();
        Assert.False(showBottomSheetThenCalled);
        Finds.Nothing(Find.Text("BottomSheet"));

        scaffoldKey.CurrentState!.ShowBottomSheet(
            _ =>
            {
                return new SizedBox(height: 200.0, child: new Text("BottomSheet"));
            },
            enableDrag: true).Closed.WhenComplete(() =>
        {
            showBottomSheetThenCalled = true;
        });

        tester.PumpAndSettle();
        Assert.False(showBottomSheetThenCalled);
        Finds.OneWidget(Find.Text("BottomSheet"));

        // Swipe the bottom sheet to dismiss it.
        tester.Drag(Find.Text("BottomSheet"), new Offset(0.0, 150.0));
        tester.PumpAndSettle(); // Bottom sheet dismiss animation.
        Assert.True(showBottomSheetThenCalled);
        Finds.Nothing(Find.Text("BottomSheet"));
    }

    [Fact(DisplayName = "Tapping on a BottomSheet should not trigger a rebuild when enableDrag is true")]
    public void TappingOnABottomSheetShouldNotTriggerARebuildWhenEnableDragIsTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/126833.
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        int buildCount = 0;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: scaffoldKey,
            body: new Center(child: new Text("body")))));

        tester.Pump();
        Assert.Equal(0, buildCount);
        Finds.Nothing(Find.Text("BottomSheet"));

        scaffoldKey.CurrentState!.ShowBottomSheet(
            _ =>
            {
                buildCount++;
                return new SizedBox(height: 200.0, child: new Text("BottomSheet"));
            },
            enableDrag: true);

        tester.PumpAndSettle();
        Assert.Equal(1, buildCount);
        Finds.OneWidget(Find.Text("BottomSheet"));

        // Tap on bottom sheet should not trigger a rebuild.
        tester.Tap(Find.Text("BottomSheet"));
        tester.PumpAndSettle();
        Assert.Equal(1, buildCount);
        Finds.OneWidget(Find.Text("BottomSheet"));
    }

    [Fact(DisplayName = "Modal BottomSheet builder should only be called once")]
    public void ModalBottomSheetBuilderShouldOnlyBeCalledOnce()
    {
        using FrameworkDartTester tester = CreateTester();
        BuildContext savedContext = null!;

        tester.PumpWidget(new MaterialApp(home: new Builder(builder: context =>
        {
            savedContext = context;
            return new Container();
        })));

        int numBuilderCalls = 0;
        MaterialBottomSheets.ShowModalBottomSheet<object?>(
            context: savedContext,
            isDismissible: false,
            builder: _ =>
            {
                numBuilderCalls++;
                return new Text("BottomSheet");
            });

        tester.PumpAndSettle();
        Assert.Equal(1, numBuilderCalls);

        // Swipe the bottom sheet to dismiss it.
        tester.Drag(Find.Text("BottomSheet"), new Offset(0.0, 150.0));
        tester.PumpAndSettle(); // Bottom sheet dismiss animation.
        Assert.Equal(1, numBuilderCalls);
    }

    [Fact(DisplayName = "Tapping on a modal BottomSheet should not dismiss it")]
    public void TappingOnAModalBottomSheetShouldNotDismissIt()
    {
        using FrameworkDartTester tester = CreateTester();
        BuildContext savedContext = null!;

        tester.PumpWidget(new MaterialApp(home: new Builder(builder: context =>
        {
            savedContext = context;
            return new Container();
        })));

        tester.Pump();
        Finds.Nothing(Find.Text("BottomSheet"));

        bool showBottomSheetThenCalled = false;
        MaterialBottomSheets.ShowModalBottomSheet<object?>(
            context: savedContext,
            builder: _ => new Text("BottomSheet")).Then(() =>
        {
            showBottomSheetThenCalled = true;
        });

        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("BottomSheet"));
        Assert.False(showBottomSheetThenCalled);

        // Tap on the bottom sheet itself, it should not be dismissed
        tester.Tap(Find.Text("BottomSheet"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("BottomSheet"));
        Assert.False(showBottomSheetThenCalled);
    }

    [Fact(DisplayName = "Tapping outside a modal BottomSheet should dismiss it when isDismissible=true")]
    public void TappingOutsideAModalBottomSheetShouldDismissItWhenIsDismissibleTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        BuildContext savedContext = null!;

        tester.PumpWidget(new MaterialApp(home: new Builder(builder: context =>
        {
            savedContext = context;
            return new Container();
        })));

        tester.Pump();
        Finds.Nothing(Find.Text("BottomSheet"));

        bool showBottomSheetThenCalled = false;
        MaterialBottomSheets.ShowModalBottomSheet<object?>(
            context: savedContext,
            builder: _ => new Text("BottomSheet")).Then(() =>
        {
            showBottomSheetThenCalled = true;
        });

        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("BottomSheet"));
        Assert.False(showBottomSheetThenCalled);

        // Tap above the bottom sheet to dismiss it.
        tester.TapAt(new Offset(20.0, 20.0));
        tester.PumpAndSettle(); // Bottom sheet dismiss animation.
        Assert.True(showBottomSheetThenCalled);
        Finds.Nothing(Find.Text("BottomSheet"));
    }

    // Regression test for https://github.com/flutter/flutter/issues/121098
    [Fact(DisplayName = "Verify that accessibleNavigation has no impact on the BottomSheet animation")]
    public void VerifyThatAccessibleNavigationHasNoImpactOnTheBottomSheetAnimation()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            builder: (_, child) =>
            {
                return new MediaQuery(data: new MediaQueryData(AccessibleNavigation: true), child: child!);
            },
            home: new Center(child: new Text("Test"))));

        tester.Pump();
        Finds.Nothing(Find.Text("BottomSheet"));

        BuildContext homeContext = tester.Element(Find.Text("Test"));
        MaterialBottomSheets.ShowModalBottomSheet<object?>(
            context: homeContext,
            builder: _ => new Text("BottomSheet"));
        tester.Pump();

        CheckNonLinearAnimation(tester);
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Tapping outside a modal BottomSheet should not dismiss it when isDismissible=false")]
    public void TappingOutsideAModalBottomSheetShouldNotDismissItWhenIsDismissibleFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        BuildContext savedContext = null!;

        tester.PumpWidget(new MaterialApp(home: new Builder(builder: context =>
        {
            savedContext = context;
            return new Container();
        })));

        tester.Pump();
        Finds.Nothing(Find.Text("BottomSheet"));

        bool showBottomSheetThenCalled = false;
        MaterialBottomSheets.ShowModalBottomSheet<object?>(
            context: savedContext,
            builder: _ => new Text("BottomSheet"),
            isDismissible: false).Then(() =>
        {
            showBottomSheetThenCalled = true;
        });

        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("BottomSheet"));
        Assert.False(showBottomSheetThenCalled);

        // Tap above the bottom sheet, attempting to dismiss it.
        tester.TapAt(new Offset(20.0, 20.0));
        tester.PumpAndSettle(); // Bottom sheet should not dismiss.
        Assert.False(showBottomSheetThenCalled);
        Finds.OneWidget(Find.Text("BottomSheet"));
    }

    [Fact(DisplayName = "Swiping down a modal BottomSheet should not dismiss it when enableDrag is false")]
    public void SwipingDownAModalBottomSheetShouldNotDismissItWhenEnableDragIsFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        BuildContext savedContext = null!;

        tester.PumpWidget(new MaterialApp(home: new Builder(builder: context =>
        {
            savedContext = context;
            return new Container();
        })));

        tester.Pump();
        Finds.Nothing(Find.Text("BottomSheet"));

        bool showBottomSheetThenCalled = false;
        MaterialBottomSheets.ShowModalBottomSheet<object?>(
            context: savedContext,
            isDismissible: false,
            enableDrag: false,
            builder: _ => new Text("BottomSheet")).Then(() =>
        {
            showBottomSheetThenCalled = true;
        });

        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("BottomSheet"));
        Assert.False(showBottomSheetThenCalled);

        // Swipe the bottom sheet, attempting to dismiss it.
        tester.Drag(Find.Text("BottomSheet"), new Offset(0.0, 150.0));
        tester.PumpAndSettle(); // Bottom sheet should not dismiss.
        Assert.False(showBottomSheetThenCalled);
        Finds.OneWidget(Find.Text("BottomSheet"));
    }

    [Fact(DisplayName = "Swiping down a modal BottomSheet should dismiss it when enableDrag is true")]
    public void SwipingDownAModalBottomSheetShouldDismissItWhenEnableDragIsTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        BuildContext savedContext = null!;

        tester.PumpWidget(new MaterialApp(home: new Builder(builder: context =>
        {
            savedContext = context;
            return new Container();
        })));

        tester.Pump();
        Finds.Nothing(Find.Text("BottomSheet"));

        bool showBottomSheetThenCalled = false;
        MaterialBottomSheets.ShowModalBottomSheet<object?>(
            context: savedContext,
            isDismissible: false,
            builder: _ => new Text("BottomSheet")).Then(() =>
        {
            showBottomSheetThenCalled = true;
        });

        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("BottomSheet"));
        Assert.False(showBottomSheetThenCalled);

        // Swipe the bottom sheet to dismiss it.
        tester.Drag(Find.Text("BottomSheet"), new Offset(0.0, 150.0));
        tester.PumpAndSettle(); // Bottom sheet dismiss animation.
        Assert.True(showBottomSheetThenCalled);
        Finds.Nothing(Find.Text("BottomSheet"));
    }

    [Fact(DisplayName = "Modal BottomSheet builder should only be called once")]
    public void ModalBottomSheetBuilderShouldOnlyBeCalledOnce2()
    {
        using FrameworkDartTester tester = CreateTester();
        BuildContext savedContext = null!;

        tester.PumpWidget(new MaterialApp(home: new Builder(builder: context =>
        {
            savedContext = context;
            return new Container();
        })));

        int numBuilderCalls = 0;
        MaterialBottomSheets.ShowModalBottomSheet<object?>(
            context: savedContext,
            isDismissible: false,
            builder: _ =>
            {
                numBuilderCalls++;
                return new Text("BottomSheet");
            });

        tester.PumpAndSettle();
        Assert.Equal(1, numBuilderCalls);

        // Swipe the bottom sheet to dismiss it.
        tester.Drag(Find.Text("BottomSheet"), new Offset(0.0, 150.0));
        tester.PumpAndSettle(); // Bottom sheet dismiss animation.
        Assert.Equal(1, numBuilderCalls);
    }

    [Fact(DisplayName = "Verify that a downwards fling dismisses a persistent BottomSheet")]
    public void VerifyThatADownwardsFlingDismissesAPersistentBottomSheet()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        bool showBottomSheetThenCalled = false;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: scaffoldKey,
            body: new Center(child: new Text("body")))));

        Assert.False(showBottomSheetThenCalled);
        Finds.Nothing(Find.Text("BottomSheet"));

        scaffoldKey.CurrentState!.ShowBottomSheet(_ =>
        {
            return new Container(margin: EdgeInsets.All(40.0), child: new Text("BottomSheet"));
        }).Closed.WhenComplete(() =>
        {
            showBottomSheetThenCalled = true;
        });

        Assert.False(showBottomSheetThenCalled);
        Finds.Nothing(Find.Text("BottomSheet"));

        tester.Pump(); // bottom sheet show animation starts

        Assert.False(showBottomSheetThenCalled);
        Finds.OneWidget(Find.Text("BottomSheet"));

        tester.Pump(TimeSpan.FromSeconds(1)); // animation done

        Assert.False(showBottomSheetThenCalled);
        Finds.OneWidget(Find.Text("BottomSheet"));

        // The fling below must be such that the velocity estimation examines an
        // offset greater than the kTouchSlop. Too slow or too short a distance, and
        // it won't trigger. Also, it must not be so much that it drags the bottom
        // sheet off the screen, or we won't see it after we pump!
        tester.Fling(Find.Text("BottomSheet"), new Offset(0.0, 50.0), 2000.0);
        tester.Pump(); // drain the microtask queue (Future completion callback)

        Assert.True(showBottomSheetThenCalled);
        Finds.OneWidget(Find.Text("BottomSheet"));

        tester.Pump(); // bottom sheet dismiss animation starts

        Assert.True(showBottomSheetThenCalled);
        Finds.OneWidget(Find.Text("BottomSheet"));

        tester.Pump(TimeSpan.FromSeconds(1)); // animation done

        Assert.True(showBottomSheetThenCalled);
        Finds.Nothing(Find.Text("BottomSheet"));
    }

    [Fact(DisplayName = "Verify that dragging past the bottom dismisses a persistent BottomSheet")]
    public void VerifyThatDraggingPastTheBottomDismissesAPersistentBottomSheet()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/5528
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: scaffoldKey,
            body: new Center(child: new Text("body")))));

        scaffoldKey.CurrentState!.ShowBottomSheet(_ =>
        {
            return new Container(margin: EdgeInsets.All(40.0), child: new Text("BottomSheet"));
        });

        tester.Pump(); // bottom sheet show animation starts
        tester.Pump(TimeSpan.FromSeconds(1)); // animation done
        Finds.OneWidget(Find.Text("BottomSheet"));

        tester.Fling(Find.Text("BottomSheet"), new Offset(0.0, 400.0), 1000.0);
        tester.Pump(); // drain the microtask queue (Future completion callback)
        tester.Pump(); // bottom sheet dismiss animation starts
        tester.Pump(TimeSpan.FromSeconds(1)); // animation done

        Finds.Nothing(Find.Text("BottomSheet"));
    }

    [Fact(DisplayName = "modal BottomSheet has no top MediaQuery")]
    public void ModalBottomSheetHasNoTopMediaQuery()
    {
        using FrameworkDartTester tester = CreateTester();
        BuildContext outerContext = null!;
        BuildContext innerContext = null!;

        tester.PumpWidget(new Localizations(
            locale: new Locale("en", "US"),
            delegates: [DefaultWidgetsLocalizations.Delegate, DefaultMaterialLocalizations.Delegate],
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(Padding: EdgeInsets.All(50.0), Size: new Size(400.0, 600.0)),
                    child: new Navigator(onGenerateRoute: _ =>
                    {
                        return new PageRouteBuilder(pageBuilder: (context, _, _) =>
                        {
                            outerContext = context;
                            return new Container();
                        });
                    })))));

        MaterialBottomSheets.ShowModalBottomSheet<object?>(
            context: outerContext,
            builder: context =>
            {
                innerContext = context;
                return new Container();
            });
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        Assert.Equal(EdgeInsets.All(50.0), MediaQuery.Of(outerContext).Padding);
        Assert.Equal(EdgeInsets.Only(left: 50.0, right: 50.0, bottom: 50.0), MediaQuery.Of(innerContext).Padding);
    }

    [Fact(DisplayName = "Material3 - BottomSheet has transparent shadow")]
    public void Material3BottomSheetHasTransparentShadow()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new BottomSheet(
            onClosing: () => { },
            builder: _ =>
            {
                return new Container();
            }))));

        Material.Material material = tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<BottomSheet>(),
            matching: Find.ByType<Material.Material>()));
        Assert.Equal(MaterialColors.Transparent, material.ShadowColor);
    }

    [Fact(DisplayName = "Material2 - Modal BottomSheet with ScrollController has semantics")]
    public void Material2ModalBottomSheetWithScrollControllerHasSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(key: scaffoldKey, body: new Center(child: new Text("body")))));

        MaterialBottomSheets.ShowModalBottomSheet<object?>(
            context: scaffoldKey.CurrentContext!,
            builder: _ =>
            {
                return new DraggableScrollableSheet(
                    expand: false,
                    builder: (_, controller) =>
                    {
                        return new SingleChildScrollView(controller: controller, child: new Text("BottomSheet"));
                    });
            });

        tester.Pump(); // bottom sheet show animation starts
        tester.Pump(TimeSpan.FromSeconds(1)); // animation done

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(children: [
                    new TestSemantics(children: [
                        new TestSemantics(children: [
                            new TestSemantics(
                                label: "Dialog",
                                textDirection: TextDirection.Ltr,
                                flags: SemanticsFlags.ScopesRoute | SemanticsFlags.NamesRoute,
                                children: [
                                    new TestSemantics(
                                        flags: SemanticsFlags.HasImplicitScrolling,
                                        children: [
                                            new TestSemantics(label: "BottomSheet", textDirection: TextDirection.Ltr)
                                        ])
                                ])
                        ])
                    ]),
                    new TestSemantics(children: [
                        new TestSemantics(
                            actions: SemanticsActions.Tap | SemanticsActions.Dismiss,
                            label: "Scrim",
                            hintOverrides: new SemanticsHintOverrides(onTapHint: "Close Bottom Sheet"),
                            textDirection: TextDirection.Ltr)
                    ])
                ])
            ]),
            ignoreTransform: true,
            ignoreRect: true,
            ignoreId: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "Material3 - Modal BottomSheet with ScrollController has semantics")]
    public void Material3ModalBottomSheetWithScrollControllerHasSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: scaffoldKey,
            body: new Center(child: new Text("body")))));

        MaterialBottomSheets.ShowModalBottomSheet<object?>(
            context: scaffoldKey.CurrentContext!,
            builder: _ =>
            {
                return new DraggableScrollableSheet(
                    expand: false,
                    builder: (_, controller) =>
                    {
                        return new SingleChildScrollView(controller: controller, child: new Text("BottomSheet"));
                    });
            });

        tester.Pump(); // bottom sheet show animation starts
        tester.Pump(TimeSpan.FromSeconds(1)); // animation done

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(children: [
                    new TestSemantics(children: [
                        new TestSemantics(children: [
                            new TestSemantics(
                                label: "Dialog",
                                textDirection: TextDirection.Ltr,
                                flags: SemanticsFlags.ScopesRoute | SemanticsFlags.NamesRoute,
                                children: [
                                    new TestSemantics(
                                        flags: SemanticsFlags.HasImplicitScrolling,
                                        children: [
                                            new TestSemantics(label: "BottomSheet", textDirection: TextDirection.Ltr)
                                        ])
                                ])
                        ])
                    ]),
                    new TestSemantics(children: [
                        new TestSemantics(
                            actions: SemanticsActions.Tap | SemanticsActions.Dismiss,
                            label: "Scrim",
                            hintOverrides: new SemanticsHintOverrides(onTapHint: "Close Bottom Sheet"),
                            textDirection: TextDirection.Ltr)
                    ])
                ])
            ]),
            ignoreTransform: true,
            ignoreRect: true,
            ignoreId: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "Drag handle color can take WidgetStateProperty")]
    public void DragHandleColorCanTakeWidgetStateProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        Color defaultColor = MaterialColors.Blue;
        Color hoveringColor = MaterialColors.Green;

        void CheckDragHandleAndColors()
        {
            tester.Pump(); // bottom sheet show animation starts
            tester.Pump(TimeSpan.FromSeconds(1)); // animation done

            Finder dragHandle = Find.BySemanticsLabel("Dismiss");
            Assert.Equal(new Size(48, 48), tester.GetSize(dragHandle));
            Offset center = tester.GetCenter(dragHandle);
            Offset edge = tester.GetTopLeft(dragHandle) - new Offset(1, 1);

            // Shows default drag handle color
            TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
            gesture.AddPointer(location: edge);
            tester.Pump();
            var boxDecoration = (BoxDecoration)tester.Widget<Container>(Find.Descendant(
                of: dragHandle,
                matching: Find.ByWidgetPredicate(widget => widget is Container container
                    && container.Decoration is not null))).Decoration!;
            Assert.Equal(defaultColor, boxDecoration.Color);

            // Shows hovering drag handle color
            gesture.MoveTo(center);
            tester.Pump();
            boxDecoration = (BoxDecoration)tester.Widget<Container>(Find.Descendant(
                of: dragHandle,
                matching: Find.ByWidgetPredicate(widget => widget is Container container
                    && container.Decoration is not null))).Decoration!;

            Assert.Equal(hoveringColor, boxDecoration.Color);
            gesture.RemovePointer();
        }

        Widget BuildScaffold(GlobalKey<ScaffoldState> scaffoldKey)
        {
            return new MaterialApp(
                theme: new ThemeData(bottomSheetTheme: new BottomSheetThemeData(DragHandleColor: WidgetStateColor
                    .ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Hovered))
                    {
                        return hoveringColor;
                    }
                    return defaultColor;
                }))),
                home: new Scaffold(key: scaffoldKey, body: new Center(child: new Text("body"))));
        }

        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        tester.PumpWidget(BuildScaffold(scaffoldKey));

        MaterialBottomSheets.ShowModalBottomSheet<object?>(
            context: scaffoldKey.CurrentContext!,
            showDragHandle: true,
            builder: _ =>
            {
                return new Text("BottomSheet");
            });

        CheckDragHandleAndColors();

        tester.PumpWidget(new Container()); // Reset
        scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        tester.PumpWidget(BuildScaffold(scaffoldKey));

        scaffoldKey.CurrentState!.ShowBottomSheet(
            _ =>
            {
                return new Builder(builder: _ =>
                {
                    return new SizedBox(height: 200.0, child: new Text("Bottom Sheet"));
                });
            },
            showDragHandle: true);

        CheckDragHandleAndColors();
    }

    [Fact(DisplayName = "showModalBottomSheet does not use root Navigator by default")]
    public void ShowModalBottomSheetDoesNotUseRootNavigatorByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            body: new Navigator(onGenerateRoute: _ => new MaterialPageRoute<object?>(builder: _ =>
            {
                return new TestPage();
            })),
            bottomNavigationBar: new BottomNavigationBar(items: [
                new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "Item 1"),
                new BottomNavigationBarItem(icon: new Icon(Icons.Style), label: "Item 2")
            ]))));

        tester.Tap(Find.Text("Show bottom sheet"));
        tester.PumpAndSettle();

        // Bottom sheet is displayed in correct position within the inner navigator
        // and above the BottomNavigationBar.
        double tabBarHeight = tester.GetSize(Find.ByType<BottomNavigationBar>()).Height;
        Assert.Equal(600 - tabBarHeight, tester.GetBottomLeft(Find.ByType<BottomSheet>()).Dy);
    }

    [Fact(DisplayName = "showModalBottomSheet uses root Navigator when specified")]
    public void ShowModalBottomSheetUsesRootNavigatorWhenSpecified()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            body: new Navigator(onGenerateRoute: _ => new MaterialPageRoute<object?>(builder: _ =>
            {
                return new TestPage(useRootNavigator: true);
            })),
            bottomNavigationBar: new BottomNavigationBar(items: [
                new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "Item 1"),
                new BottomNavigationBarItem(icon: new Icon(Icons.Style), label: "Item 2")
            ]))));

        tester.Tap(Find.Text("Show bottom sheet"));
        tester.PumpAndSettle();

        // Bottom sheet is displayed in correct position above all content including
        // the BottomNavigationBar.
        Assert.Equal(600.0, tester.GetBottomLeft(Find.ByType<BottomSheet>()).Dy);
    }

    [Fact(DisplayName = "Verify that route settings can be set in the showModalBottomSheet")]
    public void VerifyThatRouteSettingsCanBeSetInTheShowModalBottomSheet()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        var routeSettings = new RouteSettings(Name: "route_name", Arguments: "route_argument");

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: scaffoldKey,
            body: new Center(child: new Text("body")))));

        RouteSettings retrievedRouteSettings = null!;

        MaterialBottomSheets.ShowModalBottomSheet<object?>(
            context: scaffoldKey.CurrentContext!,
            routeSettings: routeSettings,
            builder: context =>
            {
                retrievedRouteSettings = ModalRoute.SettingsOf(context)!;
                return new Text("BottomSheet");
            });

        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        Assert.Equal(routeSettings, retrievedRouteSettings);
    }

    [Fact(DisplayName = "Verify showModalBottomSheet use AnimationController if provided.")]
    public void VerifyShowModalBottomSheetUseAnimationControllerIfProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        var tapTarget = new ValueKey<string>("tap-target");
        var controller = new AnimationController(
            vsync: new TestVSync(),
            duration: TimeSpan.FromSeconds(2),
            reverseDuration: TimeSpan.FromSeconds(2));
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Builder(builder: context =>
        {
            return new GestureDetector(
                key: tapTarget,
                onTap: () =>
                {
                    MaterialBottomSheets.ShowModalBottomSheet<object?>(
                        context: context,
                        transitionAnimationController: controller,
                        builder: _ =>
                        {
                            return new Text("BottomSheet");
                        });
                },
                behavior: HitTestBehavior.Opaque,
                child: new SizedBox(height: 100.0, width: 100.0));
        }))));

        Finds.Nothing(Find.Text("BottomSheet"));

        tester.Tap(Find.ByKey(tapTarget)); // Opening animation will start after tapping
        tester.Pump();

        Finds.OneWidget(Find.Text("BottomSheet"));
        tester.Pump(Ms(2000));
        Finds.OneWidget(Find.Text("BottomSheet"));

        // Tapping above the bottom sheet to dismiss it.
        tester.TapAt(new Offset(20.0, 20.0)); // Closing animation will start after tapping
        tester.Pump();

        Finds.OneWidget(Find.Text("BottomSheet"));
        tester.Pump(Ms(2000));
        // The bottom sheet should still be present at the very end of the animation.
        Finds.OneWidget(Find.Text("BottomSheet"));

        tester.Pump(Ms(1));
        // The bottom sheet should not be showing any longer.
        Finds.Nothing(Find.Text("BottomSheet"));
    }

    // Regression test for https://github.com/flutter/flutter/issues/87592
    [Fact(DisplayName = "the framework do not dispose the transitionAnimationController provided by user.")]
    public void TheFrameworkDoNotDisposeTheTransitionAnimationControllerProvidedByUser()
    {
        using FrameworkDartTester tester = CreateTester();
        var tapTarget = new ValueKey<string>("tap-target");
        var controller = new AnimationController(
            vsync: new TestVSync(),
            duration: TimeSpan.FromSeconds(2),
            reverseDuration: TimeSpan.FromSeconds(2));

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Builder(builder: context =>
        {
            return new GestureDetector(
                key: tapTarget,
                onTap: () =>
                {
                    MaterialBottomSheets.ShowModalBottomSheet<object?>(
                        context: context,
                        transitionAnimationController: controller,
                        builder: _ =>
                        {
                            return new Text("BottomSheet");
                        });
                },
                behavior: HitTestBehavior.Opaque,
                child: new SizedBox(height: 100.0, width: 100.0));
        }))));

        Finds.Nothing(Find.Text("BottomSheet"));

        tester.Tap(Find.ByKey(tapTarget)); // Opening animation will start after tapping
        tester.Pump();

        Finds.OneWidget(Find.Text("BottomSheet"));
        tester.Pump(Ms(2000));
        Finds.OneWidget(Find.Text("BottomSheet"));

        // Tapping above the bottom sheet to dismiss it.
        tester.TapAt(new Offset(20.0, 20.0)); // Closing animation will start after tapping
        tester.Pump();

        Finds.OneWidget(Find.Text("BottomSheet"));
        tester.Pump(Ms(2000));
        // The bottom sheet should still be present at the very end of the animation.
        Finds.OneWidget(Find.Text("BottomSheet"));

        tester.Pump(Ms(1));
        // The bottom sheet should not be showing any longer.
        Finds.Nothing(Find.Text("BottomSheet"));

        controller.Dispose();
        // Double disposal will throw.
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Verify persistence BottomSheet use AnimationController if provided.")]
    public void VerifyPersistenceBottomSheetUseAnimationControllerIfProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        var tapTarget = new ValueKey<string>("tap-target");
        var tapTargetToClose = new ValueKey<string>("tap-target-to-close");
        var controller = new AnimationController(
            vsync: new TestVSync(),
            duration: TimeSpan.FromSeconds(2),
            reverseDuration: TimeSpan.FromSeconds(2));
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Builder(builder: context =>
        {
            return new GestureDetector(
                key: tapTarget,
                onTap: () =>
                {
                    MaterialBottomSheets.ShowBottomSheet(
                        context: context,
                        transitionAnimationController: controller,
                        builder: context =>
                        {
                            return new ElevatedButton(
                                key: tapTargetToClose,
                                onPressed: () => Navigator.Pop(context),
                                child: new Text("BottomSheet"));
                        });
                },
                behavior: HitTestBehavior.Opaque,
                child: new SizedBox(height: 100.0, width: 100.0));
        }))));

        Finds.Nothing(Find.Text("BottomSheet"));

        tester.Tap(Find.ByKey(tapTarget)); // Opening animation will start after tapping
        tester.Pump();

        Finds.OneWidget(Find.Text("BottomSheet"));
        tester.Pump(Ms(2000));
        Finds.OneWidget(Find.Text("BottomSheet"));

        // Tapping button on the bottom sheet to dismiss it.
        tester.Tap(Find.ByKey(tapTargetToClose)); // Closing animation will start after tapping
        tester.Pump();

        Finds.OneWidget(Find.Text("BottomSheet"));
        tester.Pump(Ms(2000));
        // The bottom sheet should still be present at the very end of the animation.
        Finds.OneWidget(Find.Text("BottomSheet"));

        tester.Pump(Ms(1));
        // The bottom sheet should not be showing any longer.
        Finds.Nothing(Find.Text("BottomSheet"));
    }

    // Regression test for https://github.com/flutter/flutter/issues/193944
    [DebugOnlyFact(DisplayName = "Modal bottom sheet disposes the CurvedAnimations it creates while dragging")]
    public void ModalBottomSheetDisposesTheCurvedAnimationsItCreatesWhileDragging()
    {
        using FrameworkDartTester tester = CreateTester();
        List<CurvedAnimation> created = [];
        var disposed = new HashSet<CurvedAnimation>();
        void Listener(ObjectEvent @event)
        {
            object @object = @event.Object;
            if (@object is CurvedAnimation animation)
            {
                if (@event is ObjectCreated)
                {
                    created.Add(animation);
                }
                else if (@event is ObjectDisposed)
                {
                    disposed.Add(animation);
                }
            }
        }

        FlutterMemoryAllocations.Instance.AddListener(Listener);
        AddTearDown(() => FlutterMemoryAllocations.Instance.RemoveListener(Listener));

        BuildContext savedContext = null!;
        tester.PumpWidget(new MaterialApp(home: new Builder(builder: context =>
        {
            savedContext = context;
            return new Center(child: new Text("body"));
        })));

        MaterialBottomSheets.ShowModalBottomSheet<object?>(
            context: savedContext,
            builder: _ => new SizedBox(height: 300, child: new Text("BottomSheet")));
        tester.PumpAndSettle();

        // Each non-closing drag rebinds the sheet animation to a new CurvedAnimation
        // in handleDragEnd; these must not accumulate without being disposed.
        for (int i = 0; i < 3; i++)
        {
            tester.Drag(Find.Text("BottomSheet"), new Offset(0.0, 40.0));
            tester.PumpAndSettle();
        }

        // Dismiss the sheet and tear down the tree so all state is disposed.
        tester.PumpWidget(SizedBox.Shrink());
        tester.PumpAndSettle();

        // Every CurvedAnimation created by the sheet must have been disposed; before
        // the fix the drag-end animations leaked their listeners on the route
        // animation.
        Assert.NotEmpty(created);
        Assert.DoesNotContain(created, animation => !disposed.Contains(animation));
    }

    // Regression test for https://github.com/flutter/flutter/issues/99627
    [Fact(DisplayName = "The old route entry should be removed when a new sheet popup")]
    public void TheOldRouteEntryShouldBeRemovedWhenANewSheetPopup()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        PersistentBottomSheetController? sheetController = null;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: scaffoldKey,
            body: new Center(child: new Text("body")))));

        ModalRoute route = ModalRoute.Of(scaffoldKey.CurrentContext!)!;
        Assert.False(route.CanPop);

        scaffoldKey.CurrentState!.ShowBottomSheet(_ =>
        {
            return new Builder(builder: _ =>
            {
                return new Container(height: 200.0);
            });
        });

        tester.Pump();
        Finds.OneWidget(Find.ByType<BottomSheet>());
        Assert.True(route.CanPop);

        // Trigger the second sheet will remove the first sheet from tree.
        sheetController = scaffoldKey.CurrentState!.ShowBottomSheet(_ =>
        {
            return new Builder(builder: _ =>
            {
                return new Container(height: 200.0);
            });
        });
        tester.Pump();
        Finds.OneWidget(Find.ByType<BottomSheet>());
        Assert.True(route.CanPop);

        sheetController.Close();

        Assert.False(route.CanPop);
    }

    // Regression test for https://github.com/flutter/flutter/issues/87708
    [Fact(DisplayName = "The framework does not dispose of the transitionAnimationController provided by user.")]
    public void TheFrameworkDoesNotDisposeOfTheTransitionAnimationControllerProvidedByUser()
    {
        using FrameworkDartTester tester = CreateTester();
        var tapTarget = new ValueKey<string>("tap-target");
        var tapTargetToClose = new ValueKey<string>("tap-target-to-close");
        var controller = new AnimationController(
            vsync: new TestVSync(),
            duration: TimeSpan.FromSeconds(2),
            reverseDuration: TimeSpan.FromSeconds(2));
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Builder(builder: context =>
        {
            return new GestureDetector(
                key: tapTarget,
                onTap: () =>
                {
                    MaterialBottomSheets.ShowBottomSheet(
                        context: context,
                        transitionAnimationController: controller,
                        builder: context =>
                        {
                            return new ElevatedButton(
                                key: tapTargetToClose,
                                onPressed: () => Navigator.Pop(context),
                                child: new Text("BottomSheet"));
                        });
                },
                behavior: HitTestBehavior.Opaque,
                child: new SizedBox(height: 100.0, width: 100.0));
        }))));

        Finds.Nothing(Find.Text("BottomSheet"));

        tester.Tap(Find.ByKey(tapTarget)); // Open the sheet.
        tester.PumpAndSettle(); // Finish the animation.
        Finds.OneWidget(Find.Text("BottomSheet"));

        // Tapping button on the bottom sheet to dismiss it.
        tester.Tap(Find.ByKey(tapTargetToClose)); // Closing the sheet.
        tester.PumpAndSettle(); // Finish the animation.
        Finds.Nothing(Find.Text("BottomSheet"));

        tester.PumpWidget(SizedBox.Shrink());
        controller.Dispose();

        // Double dispose will throw.
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "The framework removes all animation listeners from foreign controllers when disposing.")]
    public void TheFrameworkRemovesAllAnimationListenersFromForeignControllersWhenDisposing()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        var controller = new ListenerCountingController(
            vsync: new TestVSync(),
            duration: TimeSpan.FromSeconds(2),
            reverseDuration: TimeSpan.FromSeconds(2));
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: scaffoldKey,
            body: new Center(child: new Text("body")))));

        tester.Pump();
        Assert.False(controller.IsListening);

        scaffoldKey.CurrentState!.ShowBottomSheet(
            _ =>
            {
                return new SizedBox(height: 200.0, child: new Text("BottomSheet"));
            },
            transitionAnimationController: controller);

        tester.PumpAndSettle();
        Assert.True(controller.IsListening);
        Finds.OneWidget(Find.Text("BottomSheet"));

        // Swipe the bottom sheet to dismiss it.
        tester.Drag(Find.Text("BottomSheet"), new Offset(0.0, 150.0));
        tester.PumpAndSettle(); // Bottom sheet dismiss animation.
        Assert.False(controller.IsListening);
        Finds.Nothing(Find.Text("BottomSheet"));
    }

    [Fact(DisplayName =
        "Calling PersistentBottomSheetController.close does not crash when it is not the current bottom sheet")]
    public void CallingPersistentBottomSheetControllerCloseDoesNotCrashWhenItIsNotTheCurrentBottomSheet()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/93717
        PersistentBottomSheetController? sheetController1 = null;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Builder(builder: context =>
        {
            return new SafeArea(child: new Column(children: [
                new ElevatedButton(
                    child: new Text("show 1"),
                    onPressed: () =>
                    {
                        sheetController1 = Scaffold.Of(context).ShowBottomSheet(_ => new Text("BottomSheet 1"));
                    }),
                new ElevatedButton(
                    child: new Text("show 2"),
                    onPressed: () =>
                    {
                        Scaffold.Of(context).ShowBottomSheet(_ => new Text("BottomSheet 2"));
                    }),
                new ElevatedButton(
                    child: new Text("close 1"),
                    onPressed: () =>
                    {
                        sheetController1!.Close();
                    })
            ]));
        }))));

        tester.Tap(Find.Text("show 1"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("BottomSheet 1"));

        tester.Tap(Find.Text("show 2"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("BottomSheet 2"));

        // This will throw an assertion if regressed
        tester.Tap(Find.Text("close 1"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("BottomSheet 2"));
    }

    [Fact(DisplayName = "positioning using Directionality")]
    public void PositioningUsingDirectionality()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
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
        MaterialBottomSheets.ShowModalBottomSheet<object?>(
            context: context,
            builder: _ =>
            {
                return new Placeholder();
            });
        tester.PumpAndSettle();

        // This is RTL, so it should place the dialog on the right screen
        Assert.Equal(410.0, tester.GetTopLeft(Find.ByType<Placeholder>()).Dx);
        Assert.Equal(800.0, tester.GetBottomRight(Find.ByType<Placeholder>()).Dx);
    }

    [Fact(DisplayName = "default positioning")]
    public void DefaultPositioning()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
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
                    child: child!);
            },
            home: new Center(child: new Text("Test"))));

        BuildContext context = tester.Element(Find.Text("Test"));
        MaterialBottomSheets.ShowModalBottomSheet<object?>(
            context: context,
            builder: _ =>
            {
                return new Placeholder();
            });
        tester.PumpAndSettle();

        // By default it should place the dialog on the left screen
        Assert.Equal(0.0, tester.GetTopLeft(Find.ByType<Placeholder>()).Dx);
        Assert.Equal(390.0, tester.GetBottomRight(Find.ByType<Placeholder>()).Dx);
    }

    [Fact(DisplayName = "No constraints by default for showBottomSheet")]
    public void NoConstraintsByDefaultForShowBottomSheet()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(body: new Builder(builder: context =>
            {
                return new Center(child: new ElevatedButton(
                    child: new Text("Press me"),
                    onPressed: () =>
                    {
                        Scaffold.Of(context).ShowBottomSheet(_ => new Text("BottomSheet"));
                    }));
            }))));
        Finds.Nothing(Find.Text("BottomSheet"));
        tester.Tap(Find.Text("Press me"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("BottomSheet"));
        Assert.Equal(Rect.FromLTRB(0, 586, 154, 600), tester.GetRect(Find.Text("BottomSheet")));
    }

    [Fact(DisplayName = "No constraints by default for showModalBottomSheet")]
    public void NoConstraintsByDefaultForShowModalBottomSheet()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(body: new Builder(builder: context =>
            {
                return new Center(child: new ElevatedButton(
                    child: new Text("Press me"),
                    onPressed: () =>
                    {
                        MaterialBottomSheets.ShowModalBottomSheet<object?>(
                            context: context,
                            builder: _ => new Text("BottomSheet"));
                    }));
            }))));
        Finds.Nothing(Find.Text("BottomSheet"));
        tester.Tap(Find.Text("Press me"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("BottomSheet"));
        Assert.Equal(Rect.FromLTRB(0, 586, 800, 600), tester.GetRect(Find.Text("BottomSheet")));
    }

    [Fact(DisplayName = "Material3 - Theme constraints used for bottomSheet property")]
    public void Material3ThemeConstraintsUsedForBottomSheetProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        double sheetMaxWidth = 80.0;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                bottomSheetTheme: new BottomSheetThemeData(Constraints: new BoxConstraints(MaxWidth: sheetMaxWidth))),
            home: new Scaffold(
                body: new Center(child: new Text("body")),
                bottomSheet: new Text("BottomSheet"),
                floatingActionButton: new FloatingActionButton(onPressed: () => { }, child: new Icon(Icons.Add)))));
        Finds.OneWidget(Find.Text("BottomSheet"));

        // Should be centered and only 80dp wide.
        Rect bottomSheetRect = tester.GetRect(Find.Text("BottomSheet"));
        Assert.Equal(800 / 2.0 - sheetMaxWidth / 2, bottomSheetRect.Left);
        Assert.Equal(sheetMaxWidth, bottomSheetRect.Width);

        // Ensure the FAB is overlapping the top of the sheet.
        Finds.OneWidget(Find.ByIcon(Icons.Add));
        Rect iconRect = tester.GetRect(Find.ByIcon(Icons.Add));
        Assert.Equal(bottomSheetRect.Top - iconRect.Height / 2, iconRect.Top);
    }

    [Fact(DisplayName = "Material2 - Theme constraints used for bottomSheet property")]
    public void Material2ThemeConstraintsUsedForBottomSheetProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                useMaterial3: false,
                bottomSheetTheme: new BottomSheetThemeData(Constraints: new BoxConstraints(MaxWidth: 80))),
            home: new Scaffold(
                body: new Center(child: new Text("body")),
                bottomSheet: new Text("BottomSheet"),
                floatingActionButton: new FloatingActionButton(onPressed: () => { }, child: new Icon(Icons.Add)))));
        Finds.OneWidget(Find.Text("BottomSheet"));
        // Should be centered and only 80dp wide
        Assert.Equal(Rect.FromLTRB(360, 558, 440, 600), tester.GetRect(Find.Text("BottomSheet")));
        // Ensure the FAB is overlapping the top of the sheet
        Finds.OneWidget(Find.ByIcon(Icons.Add));
        Assert.Equal(Rect.FromLTRB(744, 544, 768, 568), tester.GetRect(Find.ByIcon(Icons.Add)));
    }

    [Fact(DisplayName = "Theme constraints used for showBottomSheet")]
    public void ThemeConstraintsUsedForShowBottomSheet()
    {
        using FrameworkDartTester tester = CreateTester();
        double sheetMaxWidth = 80.0;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                bottomSheetTheme: new BottomSheetThemeData(Constraints: new BoxConstraints(MaxWidth: sheetMaxWidth))),
            home: new Scaffold(body: new Builder(builder: context =>
            {
                return new Center(child: new ElevatedButton(
                    child: new Text("Press me"),
                    onPressed: () =>
                    {
                        Scaffold.Of(context).ShowBottomSheet(_ => new Text("BottomSheet"));
                    }));
            }))));
        Finds.Nothing(Find.Text("BottomSheet"));
        tester.Tap(Find.Text("Press me"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("BottomSheet"));

        // Should be centered and only 80dp wide.
        Rect bottomSheetRect = tester.GetRect(Find.Text("BottomSheet"));
        Assert.Equal(800 / 2.0 - sheetMaxWidth / 2, bottomSheetRect.Left);
        Assert.Equal(sheetMaxWidth, bottomSheetRect.Width);
    }

    [Fact(DisplayName = "constraints param overrides theme for showBottomSheet")]
    public void ConstraintsParamOverridesThemeForShowBottomSheet()
    {
        using FrameworkDartTester tester = CreateTester();
        double sheetMaxWidth = 100.0;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                bottomSheetTheme: new BottomSheetThemeData(Constraints: new BoxConstraints(MaxWidth: 80))),
            home: new Scaffold(body: new Builder(builder: context =>
            {
                return new Center(child: new ElevatedButton(
                    child: new Text("Press me"),
                    onPressed: () =>
                    {
                        Scaffold.Of(context).ShowBottomSheet(
                            _ => new Text("BottomSheet"),
                            constraints: new BoxConstraints(MaxWidth: sheetMaxWidth));
                    }));
            }))));
        Finds.Nothing(Find.Text("BottomSheet"));
        tester.Tap(Find.Text("Press me"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("BottomSheet"));

        // Should be centered and only 80dp wide.
        Rect bottomSheetRect = tester.GetRect(Find.Text("BottomSheet"));
        Assert.Equal(800 / 2.0 - sheetMaxWidth / 2, bottomSheetRect.Left);
        Assert.Equal(sheetMaxWidth, bottomSheetRect.Width);
    }

    [Fact(DisplayName = "constraints param overrides theme for showModalBottomSheet")]
    public void ConstraintsParamOverridesThemeForShowModalBottomSheet()
    {
        using FrameworkDartTester tester = CreateTester();
        double sheetMaxWidth = 100.0;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                bottomSheetTheme: new BottomSheetThemeData(Constraints: new BoxConstraints(MaxWidth: 80))),
            home: new Scaffold(body: new Builder(builder: context =>
            {
                return new Center(child: new ElevatedButton(
                    child: new Text("Press me"),
                    onPressed: () =>
                    {
                        MaterialBottomSheets.ShowModalBottomSheet<object?>(
                            context: context,
                            builder: _ => new Text("BottomSheet"),
                            constraints: new BoxConstraints(MaxWidth: sheetMaxWidth));
                    }));
            }))));
        Finds.Nothing(Find.Text("BottomSheet"));
        tester.Tap(Find.Text("Press me"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("BottomSheet"));

        // Should be centered and only 80dp wide.
        Rect bottomSheetRect = tester.GetRect(Find.Text("BottomSheet"));
        Assert.Equal(800 / 2.0 - sheetMaxWidth / 2, bottomSheetRect.Left);
        Assert.Equal(sheetMaxWidth, bottomSheetRect.Width);
    }

    private static void Test(
        FrameworkDartTester tester,
        bool isScrollControlled,
        double scrollControlDisabledMaxHeightRatio)
    {
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Builder(builder: context =>
        {
            return new Center(child: new ElevatedButton(
                child: new Text("Press me"),
                onPressed: () =>
                {
                    MaterialBottomSheets.ShowModalBottomSheet<object?>(
                        context: context,
                        isScrollControlled: isScrollControlled,
                        scrollControlDisabledMaxHeightRatio: scrollControlDisabledMaxHeightRatio,
                        builder: _ => SizedBox.Expand(child: new Text("BottomSheet")));
                }));
        }))));
        tester.Tap(Find.Text("Press me"));
        tester.PumpAndSettle();
        Assert.Equal(
            Rect.FromLTRB(80, 600 * (isScrollControlled ? 0.0 : (1 - scrollControlDisabledMaxHeightRatio)), 720, 600),
            tester.GetRect(Find.Text("BottomSheet")));
    }

    [Fact(DisplayName = "works at 9 / 16")]
    public void WorksAt916()
    {
        using FrameworkDartTester tester = CreateTester();
        Test(tester, false, 9.0 / 16.0);
    }

    [Fact(DisplayName = "works at 8 / 16")]
    public void WorksAt816()
    {
        using FrameworkDartTester tester = CreateTester();
        Test(tester, false, 8.0 / 16.0);
    }

    [Fact(DisplayName = "works at isScrollControlled")]
    public void WorksAtIsScrollControlled()
    {
        using FrameworkDartTester tester = CreateTester();
        Test(tester, true, 8.0 / 16.0);
    }

    [Fact(DisplayName = "Verify that modalBarrierDismissLabel is used if provided")]
    public void VerifyThatModalBarrierDismissLabelIsUsedIfProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        string customLabel = "custom label";
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: scaffoldKey,
            body: new Center(child: new Text("body")))));

        MaterialBottomSheets.ShowModalBottomSheet<object?>(
            barrierLabel: "custom label",
            context: scaffoldKey.CurrentContext!,
            builder: _ =>
            {
                return new Text("BottomSheet");
            });
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        ModalBarrier modalBarrier = tester.Widget<ModalBarrier>(Find.ByType<ModalBarrier>().Last);
        Assert.Equal(customLabel, modalBarrier.SemanticsLabel);
    }

    [Fact(DisplayName = "Verify that modalBarrierDismissLabel from context is used if barrierLabel is not provided")]
    public void VerifyThatModalBarrierDismissLabelFromContextIsUsedIfBarrierLabelIsNotProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: scaffoldKey,
            body: new Center(child: new Text("body")))));

        MaterialBottomSheets.ShowModalBottomSheet<object?>(
            context: scaffoldKey.CurrentContext!,
            builder: _ =>
            {
                return new Text("BottomSheet");
            });
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        ModalBarrier modalBarrier = tester.Widget<ModalBarrier>(Find.ByType<ModalBarrier>().Last);
        Assert.Equal(MaterialLocalizations.Of(scaffoldKey.CurrentContext!).ScrimLabel, modalBarrier.SemanticsLabel);
    }

    [Fact(DisplayName = "Modal bottom sheet animation can be customized")]
    public void ModalBottomSheetAnimationCanBeCustomized()
    {
        using FrameworkDartTester tester = CreateTester();
        Key sheetKey = new UniqueKey();

        Widget BuildWidget(AnimationStyle? sheetAnimationStyle = null)
        {
            return new MaterialApp(home: new Scaffold(body: new Builder(builder: context =>
            {
                return new GestureDetector(
                    onTap: () =>
                    {
                        MaterialBottomSheets.ShowModalBottomSheet<object?>(
                            context: context,
                            sheetAnimationStyle: sheetAnimationStyle,
                            builder: context =>
                            {
                                return SizedBox.Expand(child: new ColoredBox(
                                    key: sheetKey,
                                    color: Theme.Of(context).ColorScheme.Primary,
                                    child: new FilledButton(
                                        onPressed: () =>
                                        {
                                            Navigator.Pop(context);
                                        },
                                        child: new Text("Close"))));
                            });
                    },
                    child: new Text("X"));
            })));
        }

        // Test custom animation style.
        tester.PumpWidget(BuildWidget(sheetAnimationStyle: new AnimationStyle(
            Duration: Ms(800),
            ReverseDuration: Ms(400))));
        tester.Tap(Find.Text("X"));
        tester.Pump();
        // Advance the animation by 1/2 of the custom forward duration.
        tester.Pump(Ms(400));

        // The bottom sheet is partially visible.
        Near(316.7, tester.GetTopLeft(Find.ByKey(sheetKey)).Dy, 0.1);

        // Advance the animation by 1/2 of the custom forward duration.
        tester.Pump(Ms(400));

        // The bottom sheet is fully visible.
        Assert.Equal(262.5, tester.GetTopLeft(Find.ByKey(sheetKey)).Dy);

        // Dismiss the bottom sheet.
        tester.Tap(Find.WidgetWithText<FilledButton>("Close"));
        tester.Pump();
        // Advance the animation by 1/2 of the custom reverse duration.
        tester.Pump(Ms(200));

        // The bottom sheet is partially visible.
        Near(316.7, tester.GetTopLeft(Find.ByKey(sheetKey)).Dy, 0.1);

        // Advance the animation by 1/2 of the custom reverse duration.
        tester.Pump(Ms(200));

        // The bottom sheet is dismissed.
        Assert.Equal(600.0, tester.GetTopLeft(Find.ByKey(sheetKey)).Dy);

        // Test no animation style.
        tester.PumpWidget(BuildWidget(sheetAnimationStyle: AnimationStyle.NoAnimation));
        tester.PumpAndSettle();
        tester.Tap(Find.Text("X"));
        tester.Pump();

        // The bottom sheet is fully visible.
        Assert.Equal(262.5, tester.GetTopLeft(Find.ByKey(sheetKey)).Dy);

        // Dismiss the bottom sheet.
        tester.Tap(Find.WidgetWithText<FilledButton>("Close"));
        tester.Pump();

        // The bottom sheet is dismissed.
        Finds.Nothing(Find.ByKey(sheetKey));
    }

    [Fact(DisplayName =
        "Setting ModalBottomSheetRoute.requestFocus to false does not request focus on the bottom sheet")]
    public void SettingModalBottomSheetRouteRequestFocusToFalseDoesNotRequestFocusOnTheBottomSheet()
    {
        using FrameworkDartTester tester = CreateTester();
        BuildContext savedContext = null!;
        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Builder(builder: context =>
        {
            savedContext = context;
            return new TextField(focusNode: focusNode);
        }))));
        tester.Pump();

        FocusNode? GetTextFieldFocusNode()
        {
            return tester.Widget<Focus>(Find.Descendant(
                of: Find.ByType<TextField>(),
                matching: Find.ByType<Focus>())).FocusNode;
        }

        // Initially, there is no bottom sheet and the text field has no focus.
        Finds.Nothing(Find.ByType<BottomSheet>());
        Assert.False(GetTextFieldFocusNode()?.HasFocus);

        // Request focus on the text field.
        focusNode.RequestFocus();
        tester.Pump();
        Assert.True(GetTextFieldFocusNode()?.HasFocus);

        // Bring up bottom sheet.
        NavigatorState navigator = Navigator.Of(savedContext);
        navigator.Push(new ModalBottomSheetRoute<object?>(isScrollControlled: false, builder: _ => new Container()));
        tester.Pump();

        // The bottom sheet is showing and the text field has lost focus.
        Finds.OneWidget(Find.ByType<BottomSheet>());
        Assert.False(GetTextFieldFocusNode()?.HasFocus);

        // Dismiss the bottom sheet.
        navigator.Pop();
        tester.Pump();

        // The bottom sheet is dismissed and the focus is shifted back to the text field.
        Finds.Nothing(Find.ByType<BottomSheet>());
        Assert.True(GetTextFieldFocusNode()?.HasFocus);

        // Bring up bottom sheet again with requestFocus to false.
        navigator.Push(new ModalBottomSheetRoute<object?>(
            requestFocus: false,
            isScrollControlled: false,
            builder: _ => new Container()));
        tester.Pump();

        // The bottom sheet is showing and the text field still has focus.
        Finds.OneWidget(Find.ByType<BottomSheet>());
        Assert.True(GetTextFieldFocusNode()?.HasFocus);
    }

    [Fact(DisplayName = "requestFocus works correctly in showModalBottomSheet.")]
    public void RequestFocusWorksCorrectlyInShowModalBottomSheet()
    {
        using FrameworkDartTester tester = CreateTester();
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());
        tester.PumpWidget(new MaterialApp(
            navigatorKey: navigatorKey,
            home: new Scaffold(body: new TextField(focusNode: focusNode))));
        focusNode.RequestFocus();
        tester.Pump();
        Assert.True(focusNode.HasFocus);

        MaterialBottomSheets.ShowModalBottomSheet<object?>(
            context: navigatorKey.CurrentContext!,
            requestFocus: true,
            builder: _ => new Text("BottomSheet"));
        tester.PumpAndSettle();
        Assert.True(FocusScope.Of(tester.Element(Find.Text("BottomSheet"))).HasFocus);
        Assert.False(focusNode.HasFocus);

        navigatorKey.CurrentState!.Pop();
        tester.PumpAndSettle();
        Assert.True(focusNode.HasFocus);

        MaterialBottomSheets.ShowModalBottomSheet<object?>(
            context: navigatorKey.CurrentContext!,
            requestFocus: false,
            builder: _ => new Text("BottomSheet"));
        tester.PumpAndSettle();
        Assert.False(FocusScope.Of(tester.Element(Find.Text("BottomSheet"))).HasFocus);
        Assert.True(focusNode.HasFocus);
    }

    [Fact(DisplayName = "BottomSheet does not crash at zero area")]
    public void BottomSheetDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: SizedBox.Shrink(
            child: new BottomSheet(
            onClosing: () => { },
            builder: _ => new Text("X")))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<BottomSheet>()));
    }

    // Regression test for https://github.com/flutter/flutter/issues/177004
    [Theory(DisplayName = "ModalBottomSheet semantics for mismatched platforms")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void ModalBottomSheetSemanticsForMismatchedPlatforms(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var localizations = new DefaultMaterialLocalizations();

        void PumpModalBottomSheetWithTheme(TargetPlatform themePlatform)
        {
            tester.PumpWidget(new MaterialApp(
                theme: new ThemeData(platform: themePlatform),
                home: new Scaffold(body: new Builder(builder: context =>
                {
                    return new OutlinedButton(
                        onPressed: () =>
                        {
                            MaterialBottomSheets.ShowModalBottomSheet<object?>(
                                context: context,
                                showDragHandle: true,
                                builder: _ =>
                                {
                                    return new Text("BottomSheet");
                                });
                        },
                        child: new Text("open"));
                }))));

            tester.Tap(Find.Text("open"));
            tester.PumpAndSettle();

            Finder popupFinder = Find.BySemanticsLabel(localizations.DialogLabel);

            switch (PlatformDefaults.TargetPlatform)
            {
                case TargetPlatform.IOS:
                case TargetPlatform.MacOS:
                    Finds.Nothing(popupFinder);
                    break;
                default:
                    Finds.OneWidget(popupFinder);
                    break;
            }
        }

        // Test with theme.platform = Android on different real platforms.
        PumpModalBottomSheetWithTheme(TargetPlatform.Android);

        // Dismiss the first bottom sheet.
        Navigator.Of(tester.Element(Find.Text("BottomSheet"))).Pop();
        tester.PumpAndSettle();

        // Test with theme.platform = iOS on different real platforms.
        PumpModalBottomSheetWithTheme(TargetPlatform.IOS);
    }

    [Fact(DisplayName = "Modal bottom sheet has hitTestBehavior.opaque to prevent dismissal on empty areas")]
    public void ModalBottomSheetHasHitTestBehaviorOpaqueToPreventDismissalOnEmptyAreas()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        BuildContext savedContext = null!;

        tester.PumpWidget(new MaterialApp(home: new Builder(builder: context =>
        {
            savedContext = context;
            return new Container();
        })));

        tester.Pump();

        MaterialBottomSheets.ShowModalBottomSheet<object?>(
            context: savedContext,
            builder: _ => new Container(
                height: 200,
                color: MaterialColors.Blue,
                child: new Center(child: new Text("Modal Bottom Sheet"))));

        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Modal Bottom Sheet"));

        // Verify the route-level Semantics has opaque hitTestBehavior
        // This prevents clicks inside the bottom sheet from passing through to the barrier
        List<Semantics> allSemantics = tester.WidgetList<Semantics>(Find.Ancestor(
            of: Find.Text("Modal Bottom Sheet"),
            matching: Find.ByType<Semantics>())).ToList();

        Semantics routeSemantics = allSemantics.First(
            s => s.Properties.HitTestBehavior == SemanticsHitTestBehavior.Opaque);

        Assert.Equal(SemanticsHitTestBehavior.Opaque, routeSemantics.Properties.HitTestBehavior);

        Semantics widgetSemantics = allSemantics.First(s => s.Properties.ScopesRoute ?? false);

        Assert.True(widgetSemantics.Properties.ScopesRoute);

        semantics.Dispose();
    }

    [Fact(DisplayName = "ModalBottomSheet uses AnimationStyle curve")]
    public void ModalBottomSheetUsesAnimationStyleCurve()
    {
        using FrameworkDartTester tester = CreateTester();
        Key sheetKey = new UniqueKey();

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Builder(builder: context =>
        {
            return new GestureDetector(
                onTap: () =>
                {
                    MaterialBottomSheets.ShowModalBottomSheet<object?>(
                        context: context,
                        sheetAnimationStyle: new AnimationStyle(Curve: Curves.Linear),
                        builder: context =>
                        {
                            return SizedBox.Expand(
                                key: sheetKey,
                                child: new FilledButton(
                                    onPressed: () =>
                                    {
                                        Navigator.Pop(context);
                                    },
                                    child: new Text("Close")));
                        });
                },
                child: new Text("X"));
        }))));

        tester.Tap(Find.Text("X"));
        tester.Pump();

        // Advance the animation by 50ms.
        tester.Pump(Ms(50));
        double openExtent1 = tester.GetTopLeft(Find.ByKey(sheetKey)).Dy;

        // Advance the animation by an additional 50ms.
        tester.Pump(Ms(50));
        double openExtent2 = tester.GetTopLeft(Find.ByKey(sheetKey)).Dy;

        // Advance the animation by an additional 50ms.
        tester.Pump(Ms(50));
        double openExtent3 = tester.GetTopLeft(Find.ByKey(sheetKey)).Dy;

        // For the linear curve, the distance covered in each time interval should
        // be the same.
        Near(openExtent2 - openExtent3, openExtent1 - openExtent2, 0.1);
        tester.PumpAndSettle();

        // Dismiss the bottom sheet.
        tester.Tap(Find.WidgetWithText<FilledButton>("Close"));
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "ModalBottomSheet uses AnimationStyle reverseCurve")]
    public void ModalBottomSheetUsesAnimationStyleReverseCurve()
    {
        using FrameworkDartTester tester = CreateTester();
        Key sheetKey = new UniqueKey();

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Builder(builder: context =>
        {
            return new GestureDetector(
                onTap: () =>
                {
                    MaterialBottomSheets.ShowModalBottomSheet<object?>(
                        context: context,
                        sheetAnimationStyle: new AnimationStyle(ReverseCurve: Curves.Linear),
                        builder: context =>
                        {
                            return SizedBox.Expand(
                                key: sheetKey,
                                child: new FilledButton(
                                    onPressed: () => Navigator.Pop(context),
                                    child: new Text("Close")));
                        });
                },
                child: new Text("X"));
        }))));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        // Start the dismissal.
        tester.Tap(Find.Text("Close"));
        tester.Pump();

        // Advance the animation by 50ms during the close transition.
        tester.Pump(Ms(50));
        double closeExtent1 = tester.GetTopLeft(Find.ByKey(sheetKey)).Dy;

        // Advance the animation by an additional 50ms.
        tester.Pump(Ms(50));
        double closeExtent2 = tester.GetTopLeft(Find.ByKey(sheetKey)).Dy;

        // Advance the animation by an additional 50ms.
        tester.Pump(Ms(50));
        double closeExtent3 = tester.GetTopLeft(Find.ByKey(sheetKey)).Dy;

        // For the linear curve, the distance covered in each time interval should
        // be the same.
        Near(closeExtent3 - closeExtent2, closeExtent2 - closeExtent1, 0.1);

        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "ModalBottomSheet with AnimationStyle.noAnimation opens and closes immediately")]
    public void ModalBottomSheetWithAnimationStyleNoAnimationOpensAndClosesImmediately()
    {
        using FrameworkDartTester tester = CreateTester();
        Key sheetKey = new UniqueKey();

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Builder(builder: context =>
        {
            return new GestureDetector(
                onTap: () =>
                {
                    MaterialBottomSheets.ShowModalBottomSheet<object?>(
                        context: context,
                        sheetAnimationStyle: AnimationStyle.NoAnimation,
                        builder: context =>
                        {
                            return new SizedBox(
                                key: sheetKey,
                                child: new FilledButton(
                                    onPressed: () => Navigator.Pop(context),
                                    child: new Text("Close")));
                        });
                },
                child: new Text("Open"));
        }))));

        tester.Tap(Find.Text("Open"));
        tester.Pump();

        Finds.OneWidget(Find.ByKey(sheetKey));

        tester.Tap(Find.Text("Close"));
        tester.Pump();

        Finds.Nothing(Find.ByKey(sheetKey));
    }

    // Regression test for https://github.com/flutter/flutter/issues/183299.
    [Fact(DisplayName = "ModalBottomSheet does not jump when drag gesture ends")]
    public void ModalBottomSheetDoesNotJumpWhenDragGestureEnds()
    {
        using FrameworkDartTester tester = CreateTester();
        Key sheetKey = new UniqueKey();

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Builder(builder: context => new ElevatedButton(
            onPressed: () => MaterialBottomSheets.ShowModalBottomSheet<object?>(
                context: context,
                showDragHandle: true,
                builder: _ => SizedBox.Expand(key: sheetKey, child: new SizedBox())),
            child: new Text("Open"))))));

        tester.Tap(Find.Text("Open"));
        tester.PumpAndSettle();

        Finder dragHandle = Find.BySemanticsLabel("Dismiss");

        TestGesture gesture = tester.StartGesture(tester.GetCenter(dragHandle), PointerDeviceKind.Touch);

        gesture.MoveBy(new Offset(0, 50));
        tester.Pump();

        gesture.MoveBy(new Offset(0, 50));
        tester.Pump();

        gesture.MoveBy(new Offset(0, 100));
        tester.Pump();

        double yBeforeUp = tester.GetTopLeft(Find.ByKey(sheetKey)).Dy;

        gesture.Up();
        tester.Pump();

        double yAfterUp = tester.GetTopLeft(Find.ByKey(sheetKey)).Dy;

        // The bottom sheet should not jump when the drag gesture ends.
        // Its position immediately after releasing the gesture should remain
        // approximately the same as the last dragged position, ensuring the
        // animation continues from the current visual offset.
        Near(yBeforeUp, yAfterUp, 0.1);
    }

    /// <summary>A modal sheet with <c>useSafeArea</c> on one side of a hinge of an 800x600 screen.</summary>
    private static Rect ShowOnSubScreen(
        FrameworkDartTester tester,
        Rect hinge,
        DisplayFeatureState state,
        EdgeInsets padding,
        bool isScrollControlled,
        Offset anchorPoint,
        double sheetHeight)
    {
        BuildContext outerContext = null!;
        tester.PumpWidget(new MaterialApp(home: new MediaQuery(
            data: new MediaQueryData(
                Size: new Size(800.0, 600.0),
                Padding: padding,
                DisplayFeatures: [new DisplayFeature(Bounds: hinge, Type: DisplayFeatureType.Hinge, State: state)]),
            child: new Navigator(onGenerateRoute: _ => new PageRouteBuilder(pageBuilder: (context, _, _) =>
            {
                outerContext = context;
                return new SizedBox();
            })))));

        MaterialBottomSheets.ShowModalBottomSheet<object?>(
            context: outerContext,
            useSafeArea: true,
            isScrollControlled: isScrollControlled,
            anchorPoint: anchorPoint,
            builder: _ => new SizedBox(height: sheetHeight));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        Finder sheetFinder = Find.ByType<BottomSheet>();
        Finds.OneWidget(sheetFinder);
        return tester.GetRect(sheetFinder);
    }

    // Regression test for https://github.com/flutter/flutter/issues/195218
    [Fact(DisplayName =
        "showModalBottomSheet(useSafeArea: true) does not apply safe area from opposite sub-screen")]
    public void UseSafeAreaDoesNotApplySafeAreaFromOppositeSubScreen()
    {
        using FrameworkDartTester tester = CreateTester();
        Rect sheetRect = ShowOnSubScreen(
            tester,
            hinge: Rect.FromLTWH(390.0, 0.0, 20.0, 600.0),
            state: DisplayFeatureState.PostureFlat,
            padding: EdgeInsets.FromLTRB(40.0, 20.0, 0.0, 0.0),
            isScrollControlled: false,
            anchorPoint: new Offset(600.0, 300.0),
            sheetHeight: 200.0);

        // Not shifted by the left sub-screen's 40px safe area.
        Assert.Equal(410.0, sheetRect.Left);
        Assert.Equal(800.0, sheetRect.Right);
        Assert.Equal(390.0, sheetRect.Width);
    }

    // Regression test for https://github.com/flutter/flutter/issues/195218
    [Fact(DisplayName =
        "showModalBottomSheet(useSafeArea: true, isScrollControlled: true) in tabletop posture does not apply top "
        + "safe area to lower sub-screen")]
    public void UseSafeAreaInTabletopPostureDoesNotApplyTopSafeAreaToLowerSubScreen()
    {
        using FrameworkDartTester tester = CreateTester();
        Rect sheetRect = ShowOnSubScreen(
            tester,
            hinge: Rect.FromLTWH(0.0, 290.0, 800.0, 20.0),
            state: DisplayFeatureState.PostureHalfOpened,
            padding: EdgeInsets.FromLTRB(0.0, 40.0, 0.0, 0.0),
            isScrollControlled: true,
            anchorPoint: new Offset(400.0, 450.0),
            sheetHeight: 500.0);

        // Not pushed down by the upper sub-screen's 40px top safe area.
        Assert.Equal(310.0, sheetRect.Top);
        Assert.Equal(600.0, sheetRect.Bottom);
        Assert.Equal(290.0, sheetRect.Height);
    }

    [Fact(DisplayName =
        "showModalBottomSheet(useSafeArea: true) still applies safe area on sub-screen that touches the inset")]
    public void UseSafeAreaStillAppliesSafeAreaOnSubScreenThatTouchesTheInset()
    {
        using FrameworkDartTester tester = CreateTester();
        Rect sheetRect = ShowOnSubScreen(
            tester,
            hinge: Rect.FromLTWH(390.0, 0.0, 20.0, 600.0),
            state: DisplayFeatureState.PostureFlat,
            padding: EdgeInsets.FromLTRB(40.0, 20.0, 0.0, 0.0),
            isScrollControlled: false,
            anchorPoint: new Offset(100.0, 300.0),
            sheetHeight: 200.0);

        Assert.Equal(40.0, sheetRect.Left);
        Assert.Equal(390.0, sheetRect.Right);
        Assert.Equal(350.0, sheetRect.Width);
    }

    private static Color? ShownBarrierColor(
        FrameworkDartTester tester,
        Color scrim,
        Color? themeBarrierColor = null,
        Color? barrierColor = null)
    {
        BuildContext savedContext = null!;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                colorScheme: ColorScheme.FromSeed(seedColor: MaterialColors.DeepPurple, scrim: scrim),
                bottomSheetTheme: new BottomSheetThemeData(ModalBarrierColor: themeBarrierColor)),
            home: new Builder(builder: context =>
            {
                savedContext = context;
                return SizedBox.Expand();
            })));

        MaterialBottomSheets.ShowModalBottomSheet<object?>(
            context: savedContext,
            barrierColor: barrierColor,
            builder: _ => new SizedBox(height: 200, child: new Text("BottomSheet")));
        tester.PumpAndSettle();
        return tester.Widget<ModalBarrier>(Find.ByType<ModalBarrier>().Last).Color;
    }

    [Fact(DisplayName = "Modal bottom sheet barrier color uses ColorScheme.scrim")]
    public void ModalBottomSheetBarrierColorUsesColorSchemeScrim()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.Equal(
            MaterialColors.Red.WithAlpha(0x52),
            ShownBarrierColor(tester, scrim: MaterialColors.Red));
    }

    [Fact(DisplayName = "BottomSheetTheme.modalBarrierColor takes precedence over ColorScheme.scrim")]
    public void BottomSheetThemeModalBarrierColorTakesPrecedenceOverColorSchemeScrim()
    {
        using FrameworkDartTester tester = CreateTester();
        Color themeBarrierColor = MaterialColors.Blue;
        Assert.Equal(
            themeBarrierColor,
            ShownBarrierColor(tester, scrim: MaterialColors.Red, themeBarrierColor: themeBarrierColor));
    }

    [Fact(DisplayName = "Explicit barrierColor takes precedence over ColorScheme.scrim for bottom sheets")]
    public void ExplicitBarrierColorTakesPrecedenceOverColorSchemeScrimForBottomSheets()
    {
        using FrameworkDartTester tester = CreateTester();
        Color barrierColor = MaterialColors.Green;
        Assert.Equal(
            barrierColor,
            ShownBarrierColor(
                tester,
                scrim: MaterialColors.Red,
                themeBarrierColor: MaterialColors.Blue,
                barrierColor: barrierColor));
    }

    [Fact(DisplayName = "Bottom sheet Material 3 ColorScheme.scrim uses 32% opacity")]
    public void BottomSheetMaterial3ColorSchemeScrimUses32PercentOpacity()
    {
        using FrameworkDartTester tester = CreateTester();
        Color scrim = MaterialColors.Red.WithValues(alpha: 0.2);
        Assert.Equal(scrim.WithAlpha(0x52), ShownBarrierColor(tester, scrim: scrim));
    }

    // Regression tests for https://github.com/flutter/flutter/issues/152120.

    /// <summary>An 'Open' button that shows <paramref name="sheet"/> as a modal sheet, tapped and settled.</summary>
    private static void OpenModalSheet(
        FrameworkDartTester tester,
        WidgetBuilder sheet,
        AnimationController? transitionAnimationController = null,
        AnimationStyle? sheetAnimationStyle = null,
        bool enableDrag = true,
        bool? showDragHandle = null)
    {
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Builder(builder: context => new ElevatedButton(
            onPressed: () => MaterialBottomSheets.ShowModalBottomSheet<object?>(
                context: context,
                transitionAnimationController: transitionAnimationController,
                sheetAnimationStyle: sheetAnimationStyle,
                enableDrag: enableDrag,
                showDragHandle: showDragHandle,
                builder: sheet),
            child: new Text("Open"))))));

        tester.Tap(Find.Text("Open"));
        tester.PumpAndSettle();
    }

    private static Widget SheetBody(Key? key = null) =>
        new SizedBox(key: key, height: 300, child: new Center(child: new Text("BottomSheet")));

    private static Widget Vetoing(List<bool> popInvocations, Widget child) => new PopScope<object?>(
        canPop: false,
        onPopInvokedWithResult: (didPop, _) => popInvocations.Add(didPop),
        child: child);

    [Fact(DisplayName =
        "ModalBottomSheet drag down respects PopScope(canPop: false) and rebounds without reverse status")]
    public void ModalBottomSheetDragDownRespectsPopScopeAndReboundsWithoutReverseStatus()
    {
        using FrameworkDartTester tester = CreateTester();
        Key sheetKey = new UniqueKey();
        List<bool> popInvocations = [];
        List<AnimationStatus> statuses = [];
        var controller = new AnimationController(
            vsync: new TestVSync(),
            duration: Ms(250),
            reverseDuration: Ms(200));
        AddTearDown(controller.Dispose);

        OpenModalSheet(
            tester,
            _ => Vetoing(popInvocations, SheetBody(sheetKey)),
            transitionAnimationController: controller);

        double openTopY = tester.GetTopLeft(Find.ByKey(sheetKey)).Dy;
        controller.AddStatusListener(statuses.Add);

        // Drag past the 50% close threshold, without dragging fully offscreen.
        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByKey(sheetKey)),
            kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0, 50));
        tester.Pump();
        gesture.MoveBy(new Offset(0, 180));
        tester.Pump();

        double yBeforeUp = tester.GetTopLeft(Find.ByKey(sheetKey)).Dy;
        Assert.True(yBeforeUp > openTopY + 150.0);

        gesture.Up();
        tester.Pump();

        // Should not jump on release.
        Near(yBeforeUp, tester.GetTopLeft(Find.ByKey(sheetKey)).Dy, 0.1);

        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByKey(sheetKey));
        Near(openTopY, tester.GetTopLeft(Find.ByKey(sheetKey)).Dy, 0.1);
        Assert.Equal([false], popInvocations);
        Assert.DoesNotContain(AnimationStatus.Reverse, statuses);
    }

    [Fact(DisplayName = "ModalBottomSheet dragged completely past bottom rebounds when PopScope blocks pop")]
    public void ModalBottomSheetDraggedCompletelyPastBottomReboundsWhenPopScopeBlocksPop()
    {
        using FrameworkDartTester tester = CreateTester();
        Key sheetKey = new UniqueKey();
        List<bool> popInvocations = [];
        OpenModalSheet(tester, _ => Vetoing(popInvocations, SheetBody(sheetKey)));
        double openTopY = tester.GetTopLeft(Find.ByKey(sheetKey)).Dy;

        // Drag further than the sheet height so animationController.value hits 0.0.
        tester.Drag(Find.ByKey(sheetKey), new Offset(0, 400));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByKey(sheetKey));
        Near(openTopY, tester.GetTopLeft(Find.ByKey(sheetKey)).Dy, 0.1);
        Assert.Equal([false], popInvocations);
    }

    [Fact(DisplayName = "ModalBottomSheet downward fling respects PopScope(canPop: false) and rebounds")]
    public void ModalBottomSheetDownwardFlingRespectsPopScopeAndRebounds()
    {
        using FrameworkDartTester tester = CreateTester();
        Key sheetKey = new UniqueKey();
        List<bool> popInvocations = [];
        OpenModalSheet(tester, _ => Vetoing(popInvocations, SheetBody(sheetKey)));
        double openTopY = tester.GetTopLeft(Find.ByKey(sheetKey)).Dy;

        tester.Fling(Find.ByKey(sheetKey), new Offset(0, 50), 2000.0);
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByKey(sheetKey));
        Near(openTopY, tester.GetTopLeft(Find.ByKey(sheetKey)).Dy, 0.1);
        Assert.Equal([false], popInvocations);
    }

    [Fact(DisplayName =
        "ModalBottomSheet with PopScope confirmation dialog rebounds behind dialog and closes when confirmed")]
    public void ModalBottomSheetWithPopScopeConfirmationDialogReboundsBehindDialogAndClosesWhenConfirmed()
    {
        using FrameworkDartTester tester = CreateTester();
        Key sheetKey = new UniqueKey();
        OpenModalSheet(tester, sheetContext => new PopScope<object?>(
            canPop: false,
            onPopInvokedWithResult: (didPop, _) =>
            {
                if (didPop)
                {
                    return;
                }

                EventLoop.RunAsync(async () =>
                {
                    bool shouldDiscard = await MaterialDialogs.ShowDialog<bool>(
                        context: sheetContext,
                        builder: dialogContext => new AlertDialog(
                            title: new Text("Discard changes?"),
                            actions: [
                                new TextButton(
                                    onPressed: () => Navigator.Pop(dialogContext, false),
                                    child: new Text("Cancel")),
                                new TextButton(
                                    onPressed: () => Navigator.Pop(dialogContext, true),
                                    child: new Text("Discard"))
                            ]));
                    if (shouldDiscard && sheetContext.Mounted)
                    {
                        Navigator.Pop(sheetContext);
                    }
                });
            },
            child: SheetBody(sheetKey)));
        double openTopY = tester.GetTopLeft(Find.ByKey(sheetKey)).Dy;

        // Drag down to trigger confirmation dialog, then cancel.
        tester.Drag(Find.ByKey(sheetKey), new Offset(0, 250));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Discard changes?"));
        // Sheet should have rebounded back to open behind the dialog.
        Near(openTopY, tester.GetTopLeft(Find.ByKey(sheetKey)).Dy, 0.1);

        tester.Tap(Find.Text("Cancel"));
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("Discard changes?"));
        Finds.OneWidget(Find.ByKey(sheetKey));
        Near(openTopY, tester.GetTopLeft(Find.ByKey(sheetKey)).Dy, 0.1);

        // Drag down again, then confirm discard.
        tester.Drag(Find.ByKey(sheetKey), new Offset(0, 250));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Discard changes?"));
        tester.Tap(Find.Text("Discard"));
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("Discard changes?"));
        Finds.Nothing(Find.ByKey(sheetKey));
    }

    [Fact(DisplayName = "ModalBottomSheet closes when PopScope synchronously pops in onPopInvokedWithResult")]
    public void ModalBottomSheetClosesWhenPopScopeSynchronouslyPopsInOnPopInvokedWithResult()
    {
        using FrameworkDartTester tester = CreateTester();
        List<bool> popInvocations = [];
        OpenModalSheet(tester, sheetContext => new PopScope<object?>(
            canPop: false,
            onPopInvokedWithResult: (didPop, _) =>
            {
                popInvocations.Add(didPop);
                if (!didPop)
                {
                    Navigator.Pop(sheetContext);
                }
            },
            child: SheetBody()));

        tester.Drag(Find.Text("BottomSheet"), new Offset(0, 250));
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("BottomSheet"));
        Assert.Equal([false, true], popInvocations);
    }

    [Fact(DisplayName = "ModalBottomSheet drag down succeeds after PopScope.canPop toggles to true")]
    public void ModalBottomSheetDragDownSucceedsAfterPopScopeCanPopTogglesToTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        List<bool> popInvocations = [];
        bool canPop = false;
        StateSetter setSheetState = null!;
        OpenModalSheet(tester, _ => new StatefulBuilder(builder: (_, setState) =>
        {
            setSheetState = setState;
            return new PopScope<object?>(
                canPop: canPop,
                onPopInvokedWithResult: (didPop, _) => popInvocations.Add(didPop),
                child: SheetBody());
        }));

        tester.Drag(Find.Text("BottomSheet"), new Offset(0, 250));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("BottomSheet"));
        Assert.Equal([false], popInvocations);

        setSheetState(() => canPop = true);
        tester.Pump();

        tester.Drag(Find.Text("BottomSheet"), new Offset(0, 250));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("BottomSheet"));
        Assert.Equal([false, true], popInvocations);
    }

    [Fact(DisplayName = "ModalBottomSheet drag handle drag and semantics tap respect PopScope(canPop: false)")]
    public void ModalBottomSheetDragHandleDragAndSemanticsTapRespectPopScope()
    {
        using FrameworkDartTester tester = CreateTester();
        Key sheetKey = new UniqueKey();
        List<bool> popInvocations = [];
        using var semantics = new SemanticsTester(tester);
        OpenModalSheet(
            tester,
            _ => Vetoing(popInvocations, SheetBody(sheetKey)),
            enableDrag: false,
            showDragHandle: true);
        double openTopY = tester.GetTopLeft(Find.ByKey(sheetKey)).Dy;

        // Drag via drag handle.
        Finder dragHandle = Find.BySemanticsLabel("Dismiss");
        tester.Drag(dragHandle, new Offset(0, 250));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByKey(sheetKey));
        Near(openTopY, tester.GetTopLeft(Find.ByKey(sheetKey)).Dy, 0.1);
        Assert.Equal([false], popInvocations);

        // Trigger semantics tap on the drag handle.
        SemanticsNode dragHandleNode = tester.GetSemantics(dragHandle);
        semantics.Owner.PerformAction(dragHandleNode.Id, SemanticsActions.Tap);
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByKey(sheetKey));
        Assert.Equal([false, false], popInvocations);
    }

    [Fact(DisplayName = "ModalBottomSheet DraggableScrollableNotification respects PopScope(canPop: false)")]
    public void ModalBottomSheetDraggableScrollableNotificationRespectsPopScope()
    {
        using FrameworkDartTester tester = CreateTester();
        List<bool> popInvocations = [];
        BuildContext notificationContext = null!;
        OpenModalSheet(tester, _ => Vetoing(popInvocations, new Builder(builder: innerContext =>
        {
            notificationContext = innerContext;
            return new SizedBox(height: 300, child: new Text("BottomSheet"));
        })));

        new DraggableScrollableNotification(
            extent: 0.2,
            minExtent: 0.2,
            maxExtent: 1.0,
            initialExtent: 0.5,
            context: notificationContext).Dispatch(notificationContext);
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("BottomSheet"));
        Assert.Equal([false], popInvocations);
    }

    [Fact(DisplayName =
        "ModalBottomSheet with AnimationStyle.noAnimation snaps back on PopScope veto and closes when allowed")]
    public void ModalBottomSheetWithNoAnimationSnapsBackOnPopScopeVetoAndClosesWhenAllowed()
    {
        using FrameworkDartTester tester = CreateTester();
        Key sheetKey = new UniqueKey();
        List<bool> popInvocations = [];
        bool canPop = false;
        StateSetter setSheetState = null!;
        OpenModalSheet(
            tester,
            _ => new StatefulBuilder(builder: (_, setState) =>
            {
                setSheetState = setState;
                return new PopScope<object?>(
                    canPop: canPop,
                    onPopInvokedWithResult: (didPop, _) => popInvocations.Add(didPop),
                    child: SheetBody(sheetKey));
            }),
            sheetAnimationStyle: AnimationStyle.NoAnimation);
        double openTopY = tester.GetTopLeft(Find.ByKey(sheetKey)).Dy;

        tester.Drag(Find.ByKey(sheetKey), new Offset(0, 250));
        tester.Pump();

        Finds.OneWidget(Find.ByKey(sheetKey));
        Near(openTopY, tester.GetTopLeft(Find.ByKey(sheetKey)).Dy, 0.1);
        Assert.Equal([false], popInvocations);

        setSheetState(() => canPop = true);
        tester.Pump();

        tester.Drag(Find.ByKey(sheetKey), new Offset(0, 250));
        tester.Pump();

        Finds.Nothing(Find.ByKey(sheetKey));
        Assert.Equal([false, true], popInvocations);
    }

    [DebugOnlyFact(DisplayName = "ModalBottomSheet repeated blocked drags dispose drag-end CurvedAnimations")]
    public void ModalBottomSheetRepeatedBlockedDragsDisposeDragEndCurvedAnimations()
    {
        using FrameworkDartTester tester = CreateTester();
        List<CurvedAnimation> created = [];
        var disposed = new HashSet<CurvedAnimation>();
        void Listener(ObjectEvent @event)
        {
            if (@event.Object is CurvedAnimation animation)
            {
                if (@event is ObjectCreated)
                {
                    created.Add(animation);
                }
                else if (@event is ObjectDisposed)
                {
                    disposed.Add(animation);
                }
            }
        }

        FlutterMemoryAllocations.Instance.AddListener(Listener);
        AddTearDown(() => FlutterMemoryAllocations.Instance.RemoveListener(Listener));

        OpenModalSheet(tester, _ => new PopScope<object?>(
            canPop: false,
            child: new SizedBox(
                height: 300,
                child: new Align(alignment: Alignment.TopCenter, child: new Text("BottomSheet")))));

        // Repeatedly drag past threshold (vetoed by PopScope) and catch mid-rebound.
        for (int i = 0; i < 3; i++)
        {
            tester.Drag(Find.Text("BottomSheet"), new Offset(0, 200));
            tester.Pump();
            tester.Pump(Ms(100));
        }
        tester.PumpAndSettle();

        tester.PumpWidget(SizedBox.Shrink());
        tester.PumpAndSettle();

        Assert.NotEmpty(created);
        Assert.DoesNotContain(created, animation => !disposed.Contains(animation));
    }

    [Fact(DisplayName =
        "ModalBottomSheet rebound after PopScope veto uses AnimationStyle curve, not reverseCurve")]
    public void ModalBottomSheetReboundAfterPopScopeVetoUsesAnimationStyleCurveNotReverseCurve()
    {
        using FrameworkDartTester tester = CreateTester();
        Key sheetKey = new UniqueKey();
        OpenModalSheet(
            tester,
            _ => new PopScope<object?>(canPop: false, child: SheetBody(sheetKey)),
            sheetAnimationStyle: new AnimationStyle(
                Duration: Ms(200),
                ReverseDuration: Ms(200),
                Curve: Curves.Linear,
                ReverseCurve: Curves.EaseInExpo));

        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByKey(sheetKey)),
            kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0, 50));
        tester.Pump();
        gesture.MoveBy(new Offset(0, 180));
        tester.Pump();
        gesture.Up();
        tester.Pump();

        double y0 = tester.GetTopLeft(Find.ByKey(sheetKey)).Dy;
        tester.Pump(Ms(40));
        double y1 = tester.GetTopLeft(Find.ByKey(sheetKey)).Dy;
        tester.Pump(Ms(40));
        double y2 = tester.GetTopLeft(Find.ByKey(sheetKey)).Dy;

        // With Curves.linear, equal time intervals during rebound cover equal vertical
        // distances (whereas easeInExpo would be strongly non-linear).
        Assert.True(y0 - y1 > 10.0);
        Near(y1 - y2, y0 - y1, 0.5);

        tester.PumpAndSettle();
    }

    private sealed class TestPage : StatelessWidget
    {
        public TestPage(bool? useRootNavigator = null)
        {
            UseRootNavigator = useRootNavigator;
        }

        public bool? UseRootNavigator { get; }

        public override Widget Build(BuildContext context)
        {
            return new Center(child: new TextButton(
                child: new Text("Show bottom sheet"),
                onPressed: () =>
                {
                    if (UseRootNavigator is not null)
                    {
                        MaterialBottomSheets.ShowModalBottomSheet<object?>(
                            useRootNavigator: UseRootNavigator!.Value,
                            context: context,
                            builder: _ => new Text("Modal bottom sheet"));
                    }
                    else
                    {
                        MaterialBottomSheets.ShowModalBottomSheet<object?>(
                            context: context,
                            builder: _ => new Text("Modal bottom sheet"));
                    }
                }));
        }
    }

    /// <summary>Dart's test mixes <c>AnimationLazyListenerMixin</c> in for its <c>isListening</c>.</summary>
    private sealed class ListenerCountingController(
        ITickerProvider vsync,
        TimeSpan duration,
        TimeSpan reverseDuration)
        : AnimationController(vsync: vsync, duration: duration, reverseDuration: reverseDuration)
    {
        private int _count;

        public bool IsListening => _count > 0;

        public override void AddListener(Action listener)
        {
            _count++;
            base.AddListener(listener);
        }

        public override void RemoveListener(Action listener)
        {
            _count--;
            base.RemoveListener(listener);
        }

        public override void AddStatusListener(Action<AnimationStatus> listener)
        {
            _count++;
            base.AddStatusListener(listener);
        }

        public override void RemoveStatusListener(Action<AnimationStatus> listener)
        {
            _count--;
            base.RemoveStatusListener(listener);
        }
    }
}
