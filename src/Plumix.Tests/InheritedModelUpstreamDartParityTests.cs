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

// Dart parity source: flutter/packages/flutter/test/widgets/inherited_model_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class InheritedModelUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "InheritedModel basics")]
    public void InheritedModelBasics()
    {
        using FrameworkDartTester tester = CreateTester();
        int a = 0;
        int b = 1;
        int c = 2;

        Widget abcPage = new StatefulBuilder(builder: (context, setState) =>
        {
            Widget showA = new ShowABCField(fieldName: "a");
            Widget showB = new ShowABCField(fieldName: "b");
            Widget showC = new ShowABCField(fieldName: "c");

            // Unconditionally depends on the ABCModel: rebuilt when any
            // aspect of the model changes.
            Widget showABC = new Builder(builder: context =>
            {
                ABCModel abc = ABCModel.Of(context)!;
                return new Text($"a: {abc.A} b: {abc.B?.ToString() ?? "null"} c: {abc.C?.ToString() ?? "null"}");
            });

            return new StatefulBuilder(builder: (context, setState) => new ABCModel(
                a: a,
                b: b,
                c: c,
                child: new Center(child: new Column(
                    mainAxisSize: MainAxisSize.Min,
                    children:
                    [
                        showA,
                        showB,
                        showC,
                        showABC,
                        new TestButton(
                            child: new Text("Increment a"),
                            onPressed: () =>
                            {
                                // Rebuilds the ABCModel which triggers a rebuild
                                // of showA because showA depends on the 'a' aspect
                                // of the ABCModel.
                                setState(() => a += 1);
                            }),
                        new TestButton(
                            child: new Text("Increment b"),
                            onPressed: () =>
                            {
                                // Rebuilds the ABCModel which triggers a rebuild
                                // of showB because showB depends on the 'b' aspect
                                // of the ABCModel.
                                setState(() => b += 1);
                            }),
                        new TestButton(
                            child: new Text("Increment c"),
                            onPressed: () =>
                            {
                                // Rebuilds the ABCModel which triggers a rebuild
                                // of showC because showC depends on the 'c' aspect
                                // of the ABCModel.
                                setState(() => c += 1);
                            }),
                    ]))));
        });

        tester.PumpWidget(new TestWidgetsApp(home: abcPage));

        Finds.OneWidget(Find.Text("a: 0 [0]"));
        Finds.OneWidget(Find.Text("b: 1 [0]"));
        Finds.OneWidget(Find.Text("c: 2 [0]"));
        Finds.OneWidget(Find.Text("a: 0 b: 1 c: 2"));

        tester.Tap(Find.Text("Increment a"));
        tester.PumpAndSettle();
        // Verify that field 'a' was incremented, but only the showA
        // and showABC widgets were rebuilt.
        Finds.OneWidget(Find.Text("a: 1 [1]"));
        Finds.OneWidget(Find.Text("b: 1 [0]"));
        Finds.OneWidget(Find.Text("c: 2 [0]"));
        Finds.OneWidget(Find.Text("a: 1 b: 1 c: 2"));

        // Verify that field 'a' was incremented, but only the showA
        // and showABC widgets were rebuilt.
        tester.Tap(Find.Text("Increment a"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("a: 2 [2]"));
        Finds.OneWidget(Find.Text("b: 1 [0]"));
        Finds.OneWidget(Find.Text("c: 2 [0]"));
        Finds.OneWidget(Find.Text("a: 2 b: 1 c: 2"));

        // Verify that field 'b' was incremented, but only the showB
        // and showABC widgets were rebuilt.
        tester.Tap(Find.Text("Increment b"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("a: 2 [2]"));
        Finds.OneWidget(Find.Text("b: 2 [1]"));
        Finds.OneWidget(Find.Text("c: 2 [0]"));
        Finds.OneWidget(Find.Text("a: 2 b: 2 c: 2"));

        // Verify that field 'c' was incremented, but only the showC
        // and showABC widgets were rebuilt.
        tester.Tap(Find.Text("Increment c"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("a: 2 [2]"));
        Finds.OneWidget(Find.Text("b: 2 [1]"));
        Finds.OneWidget(Find.Text("c: 3 [1]"));
        Finds.OneWidget(Find.Text("a: 2 b: 2 c: 3"));
    }

    [Fact(DisplayName = "Looking up an non existent InheritedModel ancestor returns null")]
    public void LookingUpAnNonExistentInheritedModelAncestorReturnsNull()
    {
        using FrameworkDartTester tester = CreateTester();
        ABCModel? inheritedModel = null;

        tester.PumpWidget(new Builder(builder: context =>
        {
            inheritedModel = InheritedModel<string>.InheritFrom<ABCModel>(context);
            return new Container();
        }));
        // Shouldn't crash first of all.
        Assert.Null(inheritedModel);
    }

    [Fact(DisplayName = "Inner InheritedModel shadows the outer one")]
    public void InnerInheritedModelShadowsTheOuterOne()
    {
        using FrameworkDartTester tester = CreateTester();
        int a = 0;
        int b = 1;
        int c = 2;

        // Same as in abcPage in the "InheritedModel basics" test except:
        // there are two ABCModels and the inner model's "a" and "b"
        // properties shadow (override) the outer model. Further complicating
        // matters: the inner model only supports the model's "a" aspect,
        // so showB and showC will depend on the outer model.
        Widget abcPage = new StatefulBuilder(builder: (context, setState) =>
        {
            Widget showA = new ShowABCField(fieldName: "a");
            Widget showB = new ShowABCField(fieldName: "b");
            Widget showC = new ShowABCField(fieldName: "c");

            // Unconditionally depends on the closest ABCModel ancestor.
            // Which is the inner model, for which b,c are null.
            Widget showABC = new Builder(builder: context =>
            {
                ABCModel abc = ABCModel.Of(context)!;
                return new Text($"a: {abc.A} b: {abc.B?.ToString() ?? "null"} c: {abc.C?.ToString() ?? "null"}");
            });

            return new StatefulBuilder(builder: (context, setState) => new ABCModel(
                a: a,
                b: b,
                c: c,
                child: new ABCModel(
                    a: 100 + a,
                    b: 100 + b,
                    aspects: new HashSet<string>((string[])["a"]),
                    child: new Center(child: new Column(
                        mainAxisSize: MainAxisSize.Min,
                        children:
                        [
                            showA,
                            showB,
                            showC,
                            new SizedBox(height: 24.0),
                            showABC,
                            new SizedBox(height: 24.0),
                            new TestButton(child: new Text("Increment a"), onPressed: () => setState(() => a += 1)),
                            new TestButton(child: new Text("Increment b"), onPressed: () => setState(() => b += 1)),
                            new TestButton(child: new Text("Increment c"), onPressed: () => setState(() => c += 1)),
                        ])))));
        });

        tester.PumpWidget(new TestWidgetsApp(home: abcPage));
        Finds.OneWidget(Find.Text("a: 100 [0]"));
        Finds.OneWidget(Find.Text("b: 1 [0]"));
        Finds.OneWidget(Find.Text("c: 2 [0]"));
        Finds.OneWidget(Find.Text("a: 100 b: 101 c: null"));

        tester.Tap(Find.Text("Increment a"));
        tester.PumpAndSettle();
        // Verify that field 'a' was incremented, but only the showA
        // and showABC widgets were rebuilt.
        Finds.OneWidget(Find.Text("a: 101 [1]"));
        Finds.OneWidget(Find.Text("b: 1 [0]"));
        Finds.OneWidget(Find.Text("c: 2 [0]"));
        Finds.OneWidget(Find.Text("a: 101 b: 101 c: null"));

        tester.Tap(Find.Text("Increment a"));
        tester.PumpAndSettle();
        // Verify that field 'a' was incremented, but only the showA
        // and showABC widgets were rebuilt.
        Finds.OneWidget(Find.Text("a: 102 [2]"));
        Finds.OneWidget(Find.Text("b: 1 [0]"));
        Finds.OneWidget(Find.Text("c: 2 [0]"));
        Finds.OneWidget(Find.Text("a: 102 b: 101 c: null"));

        // Verify that field 'b' was incremented, but only the showB
        // and showABC widgets were rebuilt.
        tester.Tap(Find.Text("Increment b"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("a: 102 [2]"));
        Finds.OneWidget(Find.Text("b: 2 [1]"));
        Finds.OneWidget(Find.Text("c: 2 [0]"));
        Finds.OneWidget(Find.Text("a: 102 b: 102 c: null"));

        // Verify that field 'c' was incremented, but only the showC
        // and showABC widgets were rebuilt.
        tester.Tap(Find.Text("Increment c"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("a: 102 [2]"));
        Finds.OneWidget(Find.Text("b: 2 [1]"));
        Finds.OneWidget(Find.Text("c: 3 [1]"));
        Finds.OneWidget(Find.Text("a: 102 b: 102 c: null"));
    }

    [Fact(DisplayName = "InheritedModel inner models supported aspect change")]
    public void InheritedModelInnerModelsSupportedAspectChange()
    {
        using FrameworkDartTester tester = CreateTester();
        int a = 0;
        int b = 1;
        int c = 2;
        HashSet<string>? innerModelAspects = ["a"];

        // Same as in abcPage in the "Inner InheritedModel shadows the outer one"
        // test except: the "Add b aspect" changes adds 'b' to the set of
        // aspects supported by the inner model.
        Widget abcPage = new StatefulBuilder(builder: (context, setState) =>
        {
            Widget showA = new ShowABCField(fieldName: "a");
            Widget showB = new ShowABCField(fieldName: "b");
            Widget showC = new ShowABCField(fieldName: "c");

            // Unconditionally depends on the closest ABCModel ancestor.
            // Which is the inner model, for which b,c are null.
            Widget showABC = new Builder(builder: context =>
            {
                ABCModel abc = ABCModel.Of(context)!;
                return new Text($"a: {abc.A} b: {abc.B?.ToString() ?? "null"} c: {abc.C?.ToString() ?? "null"}");
            });

            return new StatefulBuilder(builder: (context, setState) => new ABCModel(
                a: a,
                b: b,
                c: c,
                child: new ABCModel(
                    a: 100 + a,
                    b: 100 + b,
                    aspects: innerModelAspects,
                    child: new Center(child: new Column(
                        mainAxisSize: MainAxisSize.Min,
                        children:
                        [
                            showA,
                            showB,
                            showC,
                            new SizedBox(height: 24.0),
                            showABC,
                            new SizedBox(height: 24.0),
                            new TestButton(child: new Text("Increment a"), onPressed: () => setState(() => a += 1)),
                            new TestButton(child: new Text("Increment b"), onPressed: () => setState(() => b += 1)),
                            new TestButton(child: new Text("Increment c"), onPressed: () => setState(() => c += 1)),
                            new TestButton(child: new Text("rebuild"), onPressed: () => setState(() => { })),
                        ])))));
        });

        innerModelAspects = ["a"];
        tester.PumpWidget(new TestWidgetsApp(home: abcPage));
        Finds.OneWidget(Find.Text("a: 100 [0]"));
        // showA depends on the inner model
        Finds.OneWidget(Find.Text("b: 1 [0]"));
        // showB depends on the outer model
        Finds.OneWidget(Find.Text("c: 2 [0]"));
        Finds.OneWidget(Find.Text("a: 100 b: 101 c: null"));
        // inner model's a, b, c
        innerModelAspects = ["a", "b"];
        tester.Tap(Find.Text("rebuild"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("a: 100 [1]"));
        // rebuilt showA still depend on the inner model
        Finds.OneWidget(Find.Text("b: 101 [1]"));
        // rebuilt showB now depends on the inner model
        Finds.OneWidget(Find.Text("c: 2 [1]"));
        // rebuilt showC still depends on the outer model
        Finds.OneWidget(Find.Text("a: 100 b: 101 c: null"));
        // inner model's a, b, c
        // Verify that field 'a' was incremented, but only the showA
        // and showABC widgets were rebuilt.
        tester.Tap(Find.Text("Increment a"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("a: 101 [2]"));
        // rebuilt showA still depends on the inner model
        Finds.OneWidget(Find.Text("b: 101 [1]"));
        Finds.OneWidget(Find.Text("c: 2 [1]"));
        Finds.OneWidget(Find.Text("a: 101 b: 101 c: null"));

        // Verify that field 'b' was incremented, but only the showB
        // and showABC widgets were rebuilt.
        tester.Tap(Find.Text("Increment b"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("a: 101 [2]"));
        // rebuilt showB still depends on the inner model
        Finds.OneWidget(Find.Text("b: 102 [2]"));
        Finds.OneWidget(Find.Text("c: 2 [1]"));
        Finds.OneWidget(Find.Text("a: 101 b: 102 c: null"));

        // Verify that field 'c' was incremented, but only the showC
        // and showABC widgets were rebuilt.
        tester.Tap(Find.Text("Increment c"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("a: 101 [2]"));
        Finds.OneWidget(Find.Text("b: 102 [2]"));
        Finds.OneWidget(Find.Text("c: 3 [2]"));
        // rebuilt showC still depends on the outer model
        Finds.OneWidget(Find.Text("a: 101 b: 102 c: null"));

        innerModelAspects = ["a", "b", "c"];
        tester.Tap(Find.Text("rebuild"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("a: 101 [3]"));
        // rebuilt showA still depend on the inner model
        Finds.OneWidget(Find.Text("b: 102 [3]"));
        // rebuilt showB still depends on the inner model
        Finds.OneWidget(Find.Text("c: null [3]"));
        // rebuilt showC now depends on the inner model
        Finds.OneWidget(Find.Text("a: 101 b: 102 c: null"));
        // inner model's a, b, c
        // Now the inner model supports no aspects
        innerModelAspects = [];
        tester.Tap(Find.Text("rebuild"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("a: 1 [4]"));
        // rebuilt showA now depends on the outer model
        Finds.OneWidget(Find.Text("b: 2 [4]"));
        // rebuilt showB now depends on the outer model
        Finds.OneWidget(Find.Text("c: 3 [4]"));
        // rebuilt showC now depends on the outer model
        Finds.OneWidget(Find.Text("a: 101 b: 102 c: null"));
        // inner model's a, b, c
        // Now the inner model supports all aspects
        innerModelAspects = null;
        tester.Tap(Find.Text("rebuild"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("a: 101 [5]"));
        // rebuilt showA now depends on the inner model
        Finds.OneWidget(Find.Text("b: 102 [5]"));
        // rebuilt showB now depends on the inner model
        Finds.OneWidget(Find.Text("c: null [5]"));
        // rebuilt showC now depends on the inner model
        Finds.OneWidget(Find.Text("a: 101 b: 102 c: null"));
    }

    private sealed class ABCModel : InheritedModel<string>
    {
        public int? A { get; }

        public int? B { get; }

        public int? C { get; }

        public HashSet<string>? Aspects { get; }

        public ABCModel(
            Widget child,
            Key? key = null,
            int? a = null,
            int? b = null,
            int? c = null,
            HashSet<string>? aspects = null) : base(key: key, child: child)
        {
            A = a;
            B = b;
            C = c;
            Aspects = aspects;
        }

        protected override bool IsSupportedAspect(object aspect)
        {
            return Aspects == null || Aspects!.Contains(aspect);
        }

        public override bool UpdateShouldNotify(InheritedWidget old)
        {
            return !SetEquals<string>(Aspects, ((ABCModel)old).Aspects)
                || A != ((ABCModel)old).A
                || B != ((ABCModel)old).B
                || C != ((ABCModel)old).C;
        }

        protected override bool UpdateShouldNotifyDependent(
            InheritedModel<string> old, IReadOnlySet<string> dependencies)
        {
            return !SetEquals<string>(Aspects, ((ABCModel)old).Aspects)
                || (A != ((ABCModel)old).A && dependencies.Contains("a"))
                || (B != ((ABCModel)old).B && dependencies.Contains("b"))
                || (C != ((ABCModel)old).C && dependencies.Contains("c"));
        }

        public static ABCModel? Of(BuildContext context, string? fieldName = null)
        {
            return InheritedModel<string>.InheritFrom<ABCModel>(context, aspect: fieldName);
        }
    }

    private sealed class ShowABCField : StatefulWidget
    {
        public string FieldName { get; }

        public ShowABCField(string fieldName, Key? key = null) : base(key: key)
        {
            FieldName = fieldName;
        }

        public override State CreateState() => new ShowABCFieldState();
    }

    private sealed class ShowABCFieldState : State<ShowABCField>
    {
        private int _buildCount = 0;

        public override Widget Build(BuildContext context)
        {
            ABCModel abc = ABCModel.Of(context, fieldName: Widget.FieldName)!;
            int? value = Widget.FieldName == "a" ? abc.A : (Widget.FieldName == "b" ? abc.B : abc.C);
            return new Text($"{Widget.FieldName}: {value?.ToString() ?? "null"} [{_buildCount++}]");
        }
    }
}
