using System.Runtime.CompilerServices;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/overlay_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class OverlayUpstreamDartParityTests
{
    [DebugOnlyFact(DisplayName = "OverflowEntries context contains Overlay")]
    public void OverflowEntriesContextContainsOverlay()
    {
        using var tester = new FrameworkDartTester();
        var overlayKey = new LabeledGlobalKey<State>(null);
        bool didBuild = false;
        OverlayEntry overlayEntry1 = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry1,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        OverlayEntry overlayEntry2 = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry2,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                key: overlayKey,
                initialEntries:
                [
                    overlayEntry1 = new OverlayEntry(builder: context =>
                    {
                        didBuild = true;
                        Overlay overlay = context.FindAncestorWidgetOfExactType<Overlay>()!;
                        Assert.Equal(overlayKey, overlay.Key);
                        return new Container();
                    }),
                    overlayEntry2 = new OverlayEntry(builder: context => new Container()),
                ])));
        Assert.True(didBuild);
        RenderObject theater = overlayKey.CurrentContext!.FindRenderObject()!;
        Assert.Equal(
            "RenderOverlayTheater#00000\n"
                + " │ parentData: <none>\n"
                + " │ constraints: BoxConstraints(w=800.0, h=600.0)\n"
                + " │ size: Size(800.0, 600.0)\n"
                + " │ skipCount: 0\n"
                + " │ textDirection: ltr\n"
                + " │\n"
                + " ├─onstage 1: RenderLimitedBox#00000\n"
                + " │ │ parentData: not positioned; offset=Offset(0.0, 0.0) (can use\n"
                + " │ │   size)\n"
                + " │ │ constraints: BoxConstraints(w=800.0, h=600.0)\n"
                + " │ │ size: Size(800.0, 600.0)\n"
                + " │ │ maxWidth: 0.0\n"
                + " │ │ maxHeight: 0.0\n"
                + " │ │\n"
                + " │ └─child: RenderConstrainedBox#00000\n"
                + " │     parentData: <none> (can use size)\n"
                + " │     constraints: BoxConstraints(w=800.0, h=600.0)\n"
                + " │     size: Size(800.0, 600.0)\n"
                + " │     additionalConstraints: BoxConstraints(biggest)\n"
                + " │\n"
                + " ├─onstage 2: RenderLimitedBox#00000\n"
                + " ╎ │ parentData: not positioned; offset=Offset(0.0, 0.0) (can use\n"
                + " ╎ │   size)\n"
                + " ╎ │ constraints: BoxConstraints(w=800.0, h=600.0)\n"
                + " ╎ │ size: Size(800.0, 600.0)\n"
                + " ╎ │ maxWidth: 0.0\n"
                + " ╎ │ maxHeight: 0.0\n"
                + " ╎ │\n"
                + " ╎ └─child: RenderConstrainedBox#00000\n"
                + " ╎     parentData: <none> (can use size)\n"
                + " ╎     constraints: BoxConstraints(w=800.0, h=600.0)\n"
                + " ╎     size: Size(800.0, 600.0)\n"
                + " ╎     additionalConstraints: BoxConstraints(biggest)\n"
                + " ╎\n"
                + " └╌no offstage children\n",
            FrameworkDartTester.IgnoringHashCodes(theater.ToStringDeep(minLevel: DiagnosticLevel.Info)));
    }

    [DebugOnlyFact(DisplayName = "Offstage overlay")]
    public void OffstageOverlay()
    {
        using var tester = new FrameworkDartTester();
        var overlayKey = new LabeledGlobalKey<State>(null);
        OverlayEntry overlayEntry1 = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry1,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        OverlayEntry overlayEntry2 = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry2,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        OverlayEntry overlayEntry3 = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry3,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                key: overlayKey,
                initialEntries:
                [
                    overlayEntry1 = new OverlayEntry(
                        opaque: true,
                        maintainState: true,
                        builder: context => new Container()),
                    overlayEntry2 = new OverlayEntry(
                        opaque: true,
                        maintainState: true,
                        builder: context => new Container()),
                    overlayEntry3 = new OverlayEntry(
                        opaque: true,
                        maintainState: true,
                        builder: context => new Container()),
                ])));
        RenderObject theater = overlayKey.CurrentContext!.FindRenderObject()!;
        Assert.Equal(
            "RenderOverlayTheater#00000\n"
                + " │ parentData: <none>\n"
                + " │ constraints: BoxConstraints(w=800.0, h=600.0)\n"
                + " │ size: Size(800.0, 600.0)\n"
                + " │ skipCount: 2\n"
                + " │ textDirection: ltr\n"
                + " │\n"
                + " ├─onstage 1: RenderLimitedBox#00000\n"
                + " ╎ │ parentData: not positioned; offset=Offset(0.0, 0.0) (can use\n"
                + " ╎ │   size)\n"
                + " ╎ │ constraints: BoxConstraints(w=800.0, h=600.0)\n"
                + " ╎ │ size: Size(800.0, 600.0)\n"
                + " ╎ │ maxWidth: 0.0\n"
                + " ╎ │ maxHeight: 0.0\n"
                + " ╎ │\n"
                + " ╎ └─child: RenderConstrainedBox#00000\n"
                + " ╎     parentData: <none> (can use size)\n"
                + " ╎     constraints: BoxConstraints(w=800.0, h=600.0)\n"
                + " ╎     size: Size(800.0, 600.0)\n"
                + " ╎     additionalConstraints: BoxConstraints(biggest)\n"
                + " ╎\n"
                + " ╎╌offstage 1: RenderLimitedBox#00000 NEEDS-LAYOUT NEEDS-PAINT\n"
                + " ╎ │ parentData: not positioned; offset=Offset(0.0, 0.0)\n"
                + " ╎ │ constraints: MISSING\n"
                + " ╎ │ size: MISSING\n"
                + " ╎ │ maxWidth: 0.0\n"
                + " ╎ │ maxHeight: 0.0\n"
                + " ╎ │\n"
                + " ╎ └─child: RenderConstrainedBox#00000 NEEDS-LAYOUT NEEDS-PAINT\n"
                + " ╎     parentData: <none>\n"
                + " ╎     constraints: MISSING\n"
                + " ╎     size: MISSING\n"
                + " ╎     additionalConstraints: BoxConstraints(biggest)\n"
                + " ╎\n"
                + " └╌offstage 2: RenderLimitedBox#00000 NEEDS-LAYOUT NEEDS-PAINT\n"
                + "   │ parentData: not positioned; offset=Offset(0.0, 0.0)\n"
                + "   │ constraints: MISSING\n"
                + "   │ size: MISSING\n"
                + "   │ maxWidth: 0.0\n"
                + "   │ maxHeight: 0.0\n"
                + "   │\n"
                + "   └─child: RenderConstrainedBox#00000 NEEDS-LAYOUT NEEDS-PAINT\n"
                + "       parentData: <none>\n"
                + "       constraints: MISSING\n"
                + "       size: MISSING\n"
                + "       additionalConstraints: BoxConstraints(biggest)\n",
            FrameworkDartTester.IgnoringHashCodes(theater.ToStringDeep(minLevel: DiagnosticLevel.Info)));
    }

    [Fact(DisplayName = "of method calls getElementForInheritedWidgetOfExactType")]
    public void OfMethodCallsGetElementForInheritedWidgetOfExactType()
    {
        var context = new FakeBuildContext();
        Assert.False(context.Called);
        Assert.Null(Overlay.MaybeOf(context));
        Assert.True(context.Called);
    }

    [Fact(DisplayName = "insert top")]
    public void InsertTop()
    {
        using var tester = new FrameworkDartTester();
        var overlayKey = new LabeledGlobalKey<State>(null);
        List<string> buildOrder = [];
        OverlayEntry baseEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            baseEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                key: overlayKey,
                initialEntries:
                [
                    baseEntry = new OverlayEntry(builder: context =>
                    {
                        buildOrder.Add("Base");
                        return new Container();
                    }),
                ])));

        Assert.Equal((string[])["Base"], buildOrder);

        buildOrder.Clear();
        var overlay = (OverlayState)overlayKey.CurrentState!;
        OverlayEntry newEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            newEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        overlay.Insert(newEntry = new OverlayEntry(builder: context =>
        {
            buildOrder.Add("New");
            return new Container();
        }));
        tester.Pump();

        Assert.Equal((string[])["Base", "New"], buildOrder);
    }

    [Fact(DisplayName = "insert below")]
    public void InsertBelow()
    {
        using var tester = new FrameworkDartTester();
        var overlayKey = new LabeledGlobalKey<State>(null);
        OverlayEntry baseEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            baseEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        List<string> buildOrder = [];

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                key: overlayKey,
                initialEntries:
                [
                    baseEntry = new OverlayEntry(builder: context =>
                    {
                        buildOrder.Add("Base");
                        return new Container();
                    }),
                ])));

        Assert.Equal((string[])["Base"], buildOrder);

        buildOrder.Clear();
        var overlay = (OverlayState)overlayKey.CurrentState!;
        OverlayEntry newEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            newEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        overlay.Insert(
            newEntry = new OverlayEntry(builder: context =>
            {
                buildOrder.Add("New");
                return new Container();
            }),
            below: baseEntry);
        tester.Pump();

        Assert.Equal((string[])["New", "Base"], buildOrder);
    }

    [Fact(DisplayName = "insert above")]
    public void InsertAbove()
    {
        using var tester = new FrameworkDartTester();
        var overlayKey = new LabeledGlobalKey<State>(null);
        OverlayEntry baseEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            baseEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        OverlayEntry topEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            topEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        List<string> buildOrder = [];

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                key: overlayKey,
                initialEntries:
                [
                    baseEntry = new OverlayEntry(builder: context =>
                    {
                        buildOrder.Add("Base");
                        return new Container();
                    }),
                    topEntry = new OverlayEntry(builder: context =>
                    {
                        buildOrder.Add("Top");
                        return new Container();
                    }),
                ])));

        Assert.Equal((string[])["Base", "Top"], buildOrder);

        buildOrder.Clear();
        var overlay = (OverlayState)overlayKey.CurrentState!;
        OverlayEntry newEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            newEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        overlay.Insert(
            newEntry = new OverlayEntry(builder: context =>
            {
                buildOrder.Add("New");
                return new Container();
            }),
            above: baseEntry);
        tester.Pump();

        Assert.Equal((string[])["Base", "New", "Top"], buildOrder);
    }

    [Fact(DisplayName = "insertAll top")]
    public void InsertAllTop()
    {
        using var tester = new FrameworkDartTester();
        var overlayKey = new LabeledGlobalKey<State>(null);
        List<string> buildOrder = [];
        OverlayEntry baseEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            baseEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                key: overlayKey,
                initialEntries:
                [
                    baseEntry = new OverlayEntry(builder: context =>
                    {
                        buildOrder.Add("Base");
                        return new Container();
                    }),
                ])));

        Assert.Equal((string[])["Base"], buildOrder);

        List<OverlayEntry> entries =
        [
            new OverlayEntry(builder: context =>
            {
                buildOrder.Add("New1");
                return new Container();
            }),
            new OverlayEntry(builder: context =>
            {
                buildOrder.Add("New2");
                return new Container();
            }),
        ];
        tester.AddTearDown(() =>
        {
            foreach (var entry in entries)
            {
                entry.Remove();
                entry.Dispose();
            }
        });

        buildOrder.Clear();
        var overlay = (OverlayState)overlayKey.CurrentState!;
        overlay.InsertAll(entries);
        tester.Pump();

        Assert.Equal((string[])["Base", "New1", "New2"], buildOrder);
    }

    [Fact(DisplayName = "insertAll below")]
    public void InsertAllBelow()
    {
        using var tester = new FrameworkDartTester();
        var overlayKey = new LabeledGlobalKey<State>(null);
        OverlayEntry baseEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            baseEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        List<string> buildOrder = [];

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                key: overlayKey,
                initialEntries:
                [
                    baseEntry = new OverlayEntry(builder: context =>
                    {
                        buildOrder.Add("Base");
                        return new Container();
                    }),
                ])));

        Assert.Equal((string[])["Base"], buildOrder);

        List<OverlayEntry> entries =
        [
            new OverlayEntry(builder: context =>
            {
                buildOrder.Add("New1");
                return new Container();
            }),
            new OverlayEntry(builder: context =>
            {
                buildOrder.Add("New2");
                return new Container();
            }),
        ];
        tester.AddTearDown(() =>
        {
            foreach (var entry in entries)
            {
                entry.Remove();
                entry.Dispose();
            }
        });

        buildOrder.Clear();
        var overlay = (OverlayState)overlayKey.CurrentState!;
        overlay.InsertAll(entries, below: baseEntry);
        tester.Pump();

        Assert.Equal((string[])["New1", "New2", "Base"], buildOrder);
    }

    [Fact(DisplayName = "insertAll above")]
    public void InsertAllAbove()
    {
        using var tester = new FrameworkDartTester();
        var overlayKey = new LabeledGlobalKey<State>(null);
        List<string> buildOrder = [];
        OverlayEntry baseEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            baseEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        OverlayEntry topEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            topEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                key: overlayKey,
                initialEntries:
                [
                    baseEntry = new OverlayEntry(builder: context =>
                    {
                        buildOrder.Add("Base");
                        return new Container();
                    }),
                    topEntry = new OverlayEntry(builder: context =>
                    {
                        buildOrder.Add("Top");
                        return new Container();
                    }),
                ])));

        Assert.Equal((string[])["Base", "Top"], buildOrder);

        List<OverlayEntry> entries =
        [
            new OverlayEntry(builder: context =>
            {
                buildOrder.Add("New1");
                return new Container();
            }),
            new OverlayEntry(builder: context =>
            {
                buildOrder.Add("New2");
                return new Container();
            }),
        ];
        tester.AddTearDown(() =>
        {
            foreach (var entry in entries)
            {
                entry.Remove();
                entry.Dispose();
            }
        });

        buildOrder.Clear();
        var overlay = (OverlayState)overlayKey.CurrentState!;
        overlay.InsertAll(entries, above: baseEntry);
        tester.Pump();

        Assert.Equal((string[])["Base", "New1", "New2", "Top"], buildOrder);
    }

    [Fact(DisplayName = "rearrange")]
    public void Rearrange()
    {
        using var tester = new FrameworkDartTester();
        var overlayKey = new LabeledGlobalKey<State>(null);
        List<int> buildOrder = [];
        List<OverlayEntry> initialEntries =
        [
            new OverlayEntry(builder: context =>
            {
                buildOrder.Add(0);
                return new Container();
            }),
            new OverlayEntry(builder: context =>
            {
                buildOrder.Add(1);
                return new Container();
            }),
            new OverlayEntry(builder: context =>
            {
                buildOrder.Add(2);
                return new Container();
            }),
            new OverlayEntry(builder: context =>
            {
                buildOrder.Add(3);
                return new Container();
            }),
        ];
        tester.AddTearDown(() =>
        {
            foreach (var entry in initialEntries)
            {
                entry.Remove();
                entry.Dispose();
            }
        });

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(key: overlayKey, initialEntries: initialEntries)));

        Assert.Equal((int[])[0, 1, 2, 3], buildOrder);

        OverlayEntry newEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            newEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        List<OverlayEntry> rearranged =
        [
            initialEntries[3],
            newEntry = new OverlayEntry(builder: context =>
            {
                buildOrder.Add(4);
                return new Container();
            }),
            initialEntries[2],
            initialEntries[0],
        ];

        buildOrder.Clear();
        var overlay = (OverlayState)overlayKey.CurrentState!;
        overlay.Rearrange(rearranged);
        tester.Pump();

        Assert.Equal((int[])[3, 4, 2, 0, 1], buildOrder);
    }

    [Fact(DisplayName = "rearrange above")]
    public void RearrangeAbove()
    {
        using var tester = new FrameworkDartTester();
        var overlayKey = new LabeledGlobalKey<State>(null);
        List<int> buildOrder = [];

        List<OverlayEntry> initialEntries =
        [
            new OverlayEntry(builder: context =>
            {
                buildOrder.Add(0);
                return new Container();
            }),
            new OverlayEntry(builder: context =>
            {
                buildOrder.Add(1);
                return new Container();
            }),
            new OverlayEntry(builder: context =>
            {
                buildOrder.Add(2);
                return new Container();
            }),
            new OverlayEntry(builder: context =>
            {
                buildOrder.Add(3);
                return new Container();
            }),
        ];
        tester.AddTearDown(() =>
        {
            foreach (var entry in initialEntries)
            {
                entry.Remove();
                entry.Dispose();
            }
        });

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(key: overlayKey, initialEntries: initialEntries)));

        Assert.Equal((int[])[0, 1, 2, 3], buildOrder);

        OverlayEntry newEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            newEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        List<OverlayEntry> rearranged =
        [
            initialEntries[3],
            newEntry = new OverlayEntry(builder: context =>
            {
                buildOrder.Add(4);
                return new Container();
            }),
            initialEntries[2],
            initialEntries[0],
        ];

        buildOrder.Clear();
        var overlay = (OverlayState)overlayKey.CurrentState!;
        overlay.Rearrange(rearranged, above: initialEntries[2]);
        tester.Pump();

        Assert.Equal((int[])[3, 4, 2, 1, 0], buildOrder);
    }

    [Fact(DisplayName = "rearrange below")]
    public void RearrangeBelow()
    {
        using var tester = new FrameworkDartTester();
        var overlayKey = new LabeledGlobalKey<State>(null);
        List<int> buildOrder = [];
        List<OverlayEntry> initialEntries =
        [
            new OverlayEntry(builder: context =>
            {
                buildOrder.Add(0);
                return new Container();
            }),
            new OverlayEntry(builder: context =>
            {
                buildOrder.Add(1);
                return new Container();
            }),
            new OverlayEntry(builder: context =>
            {
                buildOrder.Add(2);
                return new Container();
            }),
            new OverlayEntry(builder: context =>
            {
                buildOrder.Add(3);
                return new Container();
            }),
        ];
        tester.AddTearDown(() =>
        {
            foreach (var entry in initialEntries)
            {
                entry.Remove();
                entry.Dispose();
            }
        });

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(key: overlayKey, initialEntries: initialEntries)));

        Assert.Equal((int[])[0, 1, 2, 3], buildOrder);

        OverlayEntry newEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            newEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        List<OverlayEntry> rearranged =
        [
            initialEntries[3],
            newEntry = new OverlayEntry(builder: context =>
            {
                buildOrder.Add(4);
                return new Container();
            }),
            initialEntries[2],
            initialEntries[0],
        ];

        buildOrder.Clear();
        var overlay = (OverlayState)overlayKey.CurrentState!;
        overlay.Rearrange(rearranged, below: initialEntries[2]);
        tester.Pump();

        Assert.Equal((int[])[3, 4, 1, 2, 0], buildOrder);
    }

    [DebugOnlyFact(DisplayName = "debugVerifyInsertPosition")]
    public void DebugVerifyInsertPosition()
    {
        using var tester = new FrameworkDartTester();
        var overlayKey = new LabeledGlobalKey<State>(null);
        OverlayEntry @base = null!;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                key: overlayKey,
                initialEntries: [@base = BuildOverlayEntry(context => new Container())])));

        var overlay = (OverlayState)overlayKey.CurrentState!;

        try
        {
            overlay.Insert(
                BuildOverlayEntry(context => new Container()),
                above: BuildOverlayEntry(context => new Container()),
                below: BuildOverlayEntry(context => new Container()));
        }
        catch (AssertionError e)
        {
            Assert.Equal("Only one of `above` and `below` may be specified.", e.Message);
        }

        Assert.Null(Record.Exception(() => overlay.Insert(
            BuildOverlayEntry(context => new Container()),
            above: @base)));

        try
        {
            overlay.Insert(
                BuildOverlayEntry(context => new Container()),
                above: BuildOverlayEntry(context => new Container()));
        }
        catch (AssertionError e)
        {
            Assert.Equal("The provided entry used for `above` must be present in the Overlay.", e.Message);
        }

        try
        {
            overlay.Rearrange([@base], above: BuildOverlayEntry(context => new Container()));
        }
        catch (AssertionError e)
        {
            Assert.Equal(
                "The provided entry used for `above` must be present in the Overlay and in the `newEntriesList`.",
                e.Message);
        }

        tester.Pump();
    }

    [DebugOnlyFact(DisplayName = "OverlayState.of() throws when called if an Overlay does not exist")]
    public void OverlayStateOfThrowsWhenCalledIfAnOverlayDoesNotExist()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Builder(builder: context =>
            {
                FlutterError error = null!;
                Widget debugRequiredFor = new Container();
                try
                {
                    Overlay.Of(context, debugRequiredFor: debugRequiredFor);
                }
                catch (FlutterError e)
                {
                    error = e;
                }
                finally
                {
                    Assert.NotNull(error);
                    Assert.Equal(5, error.Diagnostics.Count);
                    Assert.Equal(DiagnosticLevel.Hint, error.Diagnostics[2].Level);
                    Assert.Equal(
                        "The most common way to add an Overlay to an application is to\n"
                            + "include a MaterialApp, CupertinoApp or Navigator widget in the\n"
                            + "runApp() call.\n",
                        FrameworkDartTester.IgnoringHashCodes(error.Diagnostics[2].ToStringDeep()));
                    Assert.IsAssignableFrom<DiagnosticsProperty<Widget>>(error.Diagnostics[3]);
                    Assert.Equal(debugRequiredFor, error.Diagnostics[3].Value);
                    Assert.IsAssignableFrom<DiagnosticsProperty<Element>>(error.Diagnostics[4]);
                    Assert.Equal(
                        "FlutterError\n"
                            + "   No Overlay widget found.\n"
                            + "   Container widgets require an Overlay widget ancestor for correct\n"
                            + "   operation.\n"
                            + "   The most common way to add an Overlay to an application is to\n"
                            + "   include a MaterialApp, CupertinoApp or Navigator widget in the\n"
                            + "   runApp() call.\n"
                            + "   The specific widget that failed to find an overlay was:\n"
                            + "     Container\n"
                            + "   The context from which that widget was searching for an overlay\n"
                            + "   was:\n"
                            + "     Builder\n",
                        FrameworkDartTester.IgnoringHashCodes(error.ToStringDeep()));
                }
                return new Container();
            })));
    }

    [Fact(DisplayName = "OverlayState.maybeOf() works when an Overlay does and doesn't exist")]
    public void OverlayStateMaybeOfWorksWhenAnOverlayDoesAndDoesntExist()
    {
        using var tester = new FrameworkDartTester();
        var overlayKey = new LabeledGlobalKey<State>(null);
        OverlayState? foundState = null;
        OverlayEntry baseEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            baseEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                key: overlayKey,
                initialEntries:
                [
                    baseEntry = new OverlayEntry(builder: context =>
                    {
                        foundState = Overlay.MaybeOf(context);
                        return new Container();
                    }),
                ])));

        Assert.Null(tester.TakeException());
        Assert.NotNull(foundState);
        foundState = null;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Builder(builder: context =>
            {
                foundState = Overlay.MaybeOf(context);
                return new SizedBox();
            })));

        Assert.Null(tester.TakeException());
        Assert.Null(foundState);
    }

    [Fact(DisplayName = "OverlayEntry.opaque can be changed when OverlayEntry is not part of an Overlay (yet)")]
    public void OverlayEntryOpaqueCanBeChangedWhenOverlayEntryIsNotPartOfAnOverlayYet()
    {
        using var tester = new FrameworkDartTester();
        var overlayKey = new LabeledGlobalKey<OverlayState>(null);
        Key root = new UniqueKey();
        Key top = new UniqueKey();
        var rootEntry = new OverlayEntry(builder: context => new Container(key: root));
        tester.AddTearDown(() => DartMatchers.Also(
            rootEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(key: overlayKey, initialEntries: [rootEntry])));

        Finds.OneWidget(Find.ByKey(root));

        var newEntry = new OverlayEntry(builder: context => new Container(key: top));
        tester.AddTearDown(() => DartMatchers.Also(
            newEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        Assert.False(newEntry.Opaque);
        newEntry.Opaque = true;
        // Does neither trigger an assert nor throw.
        Assert.True(newEntry.Opaque);

        // The new opaqueness is honored when inserted into an overlay.
        overlayKey.CurrentState!.Insert(newEntry);
        tester.PumpAndSettle();

        Finds.Nothing(Find.ByKey(root));
        Finds.OneWidget(Find.ByKey(top));
    }

    [Fact(DisplayName = "OverlayEntries do not rebuild when opaqueness changes")]
    public void OverlayEntriesDoNotRebuildWhenOpaquenessChanges()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/45797.
        var overlayKey = new LabeledGlobalKey<OverlayState>(null);
        Key bottom = new UniqueKey();
        Key middle = new UniqueKey();
        Key top = new UniqueKey();
        Widget bottomWidget = new StatefulTestWidget(key: bottom);
        Widget middleWidget = new StatefulTestWidget(key: middle);
        Widget topWidget = new StatefulTestWidget(key: top);

        var bottomEntry = new OverlayEntry(maintainState: true, builder: context => bottomWidget);
        tester.AddTearDown(() => DartMatchers.Also(
            bottomEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        var middleEntry = new OverlayEntry(maintainState: true, builder: context => middleWidget);
        tester.AddTearDown(() => DartMatchers.Also(
            middleEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        var topEntry = new OverlayEntry(maintainState: true, builder: context => topWidget);
        tester.AddTearDown(() => DartMatchers.Also(
            topEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(key: overlayKey, initialEntries: [bottomEntry, middleEntry, topEntry])));

        // All widgets are onstage.
        Assert.Equal(1, tester.State<StatefulTestState>(Find.ByKey(bottom)).RebuildCount);
        Assert.Equal(1, tester.State<StatefulTestState>(Find.ByKey(middle)).RebuildCount);
        Assert.Equal(1, tester.State<StatefulTestState>(Find.ByKey(top)).RebuildCount);

        middleEntry.Opaque = true;
        tester.Pump();

        // Bottom widget is offstage and did not rebuild.
        Finds.Nothing(Find.ByKey(bottom));
        Assert.Equal(1, tester.State<StatefulTestState>(Find.ByKey(bottom, skipOffstage: false)).RebuildCount);
        Assert.Equal(1, tester.State<StatefulTestState>(Find.ByKey(middle)).RebuildCount);
        Assert.Equal(1, tester.State<StatefulTestState>(Find.ByKey(top)).RebuildCount);
    }

    [Fact(DisplayName = "OverlayEntries do not rebuild when opaque entry is added")]
    public void OverlayEntriesDoNotRebuildWhenOpaqueEntryIsAdded()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/45797.
        var overlayKey = new LabeledGlobalKey<OverlayState>(null);
        Key bottom = new UniqueKey();
        Key middle = new UniqueKey();
        Key top = new UniqueKey();
        Widget bottomWidget = new StatefulTestWidget(key: bottom);
        Widget middleWidget = new StatefulTestWidget(key: middle);
        Widget topWidget = new StatefulTestWidget(key: top);

        var bottomEntry = new OverlayEntry(maintainState: true, builder: context => bottomWidget);
        tester.AddTearDown(() => DartMatchers.Also(
            bottomEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        var middleEntry = new OverlayEntry(opaque: true, maintainState: true, builder: context => middleWidget);
        tester.AddTearDown(() => DartMatchers.Also(
            middleEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        var topEntry = new OverlayEntry(maintainState: true, builder: context => topWidget);
        tester.AddTearDown(() => DartMatchers.Also(
            topEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(key: overlayKey, initialEntries: [bottomEntry, topEntry])));

        // Both widgets are onstage.
        Assert.Equal(1, tester.State<StatefulTestState>(Find.ByKey(bottom)).RebuildCount);
        Assert.Equal(1, tester.State<StatefulTestState>(Find.ByKey(top)).RebuildCount);

        overlayKey.CurrentState!.Rearrange([bottomEntry, middleEntry, topEntry]);
        tester.Pump();

        // Bottom widget is offstage and did not rebuild.
        Finds.Nothing(Find.ByKey(bottom));
        Assert.Equal(1, tester.State<StatefulTestState>(Find.ByKey(bottom, skipOffstage: false)).RebuildCount);
        Assert.Equal(1, tester.State<StatefulTestState>(Find.ByKey(middle)).RebuildCount);
        Assert.Equal(1, tester.State<StatefulTestState>(Find.ByKey(top)).RebuildCount);
    }

    [Fact(DisplayName = "entries below opaque entries are ignored for hit testing")]
    public void EntriesBelowOpaqueEntriesAreIgnoredForHitTesting()
    {
        using var tester = new FrameworkDartTester();
        var overlayKey = new LabeledGlobalKey<OverlayState>(null);
        int bottomTapCount = 0;
        OverlayEntry baseEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            baseEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                key: overlayKey,
                initialEntries:
                [
                    baseEntry = new OverlayEntry(
                        maintainState: true,
                        builder: context => new GestureDetector(onTap: () => bottomTapCount++)),
                ])));

        Assert.Equal(0, bottomTapCount);
        tester.Tap(Find.ByKey(overlayKey));
        // gesture detector is translucent; no hit is registered between it and the render view
        Assert.Equal(1, bottomTapCount);

        OverlayEntry newEntry1 = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            newEntry1,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        overlayKey.CurrentState!.Insert(newEntry1 = new OverlayEntry(
            maintainState: true,
            opaque: true,
            builder: context => new Container()));
        tester.Pump();

        // Bottom is offstage and does not receive tap events.
        Finds.Nothing(Find.ByType<GestureDetector>());
        Finds.OneWidget(Find.ByType<GestureDetector>(skipOffstage: false));
        tester.Tap(Find.ByKey(overlayKey));
        // gesture detector is translucent; no hit is registered between it and the render view
        Assert.Equal(1, bottomTapCount);

        int topTapCount = 0;
        OverlayEntry newEntry2 = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            newEntry2,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        overlayKey.CurrentState!.Insert(newEntry2 = new OverlayEntry(
            maintainState: true,
            opaque: true,
            builder: context => new GestureDetector(onTap: () => topTapCount++)));
        tester.Pump();

        Assert.Equal(0, topTapCount);
        tester.Tap(Find.ByKey(overlayKey));
        // gesture detector is translucent; no hit is registered between it and the render view
        Assert.Equal(1, topTapCount);
        Assert.Equal(1, bottomTapCount);
    }

    [Fact(DisplayName = "Semantics of entries below opaque entries are ignored")]
    public void SemanticsOfEntriesBelowOpaqueEntriesAreIgnored()
    {
        using var tester = new FrameworkDartTester();
        var semantics = new SemanticsTester(tester);
        var overlayKey = new LabeledGlobalKey<OverlayState>(null);
        OverlayEntry bottomEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            bottomEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        OverlayEntry topEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            topEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                key: overlayKey,
                initialEntries:
                [
                    bottomEntry = new OverlayEntry(maintainState: true, builder: context => new Text("bottom")),
                    topEntry = new OverlayEntry(maintainState: true, opaque: true, builder: context => new Text("top")),
                ])));
        Finds.Nothing(Find.Text("bottom"));
        Finds.OneWidget(Find.Text("bottom", skipOffstage: false));
        Finds.OneWidget(Find.Text("top"));
        semantics.ExpectIncludesNodeWith(label: "top");
        Assert.False(semantics.IncludesNodeWith(label: "bottom"));

        semantics.Dispose();
    }

    [Fact(DisplayName = "Can use Positioned within OverlayEntry")]
    public void CanUsePositionedWithinOverlayEntry()
    {
        using var tester = new FrameworkDartTester();
        OverlayEntry baseEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            baseEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    baseEntry = new OverlayEntry(builder: context => new Positioned(
                        left: 145.0,
                        top: 123.0,
                        child: new Text("positioned child"))),
                ])));

        Assert.Equal(new Offset(145.0, 123.0), tester.GetTopLeft(Find.Text("positioned child")));
    }

    [UnsafeAccessor(UnsafeAccessorKind.Method)]
    private static extern Rect? DescribeApproximatePaintClip(RenderObject renderObject, RenderObject? child);

    [Fact(DisplayName = "Overlay can set and update clipBehavior")]
    public void OverlayCanSetAndUpdateClipBehavior()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    BuildOverlayEntry(context => new Positioned(left: 2000.0, right: 2500.0, child: new Container())),
                ])));

        // By default, clipBehavior should be Clip.hardEdge
        RenderOverlayTheater renderObject = tester.RenderObject<RenderOverlayTheater>(Find.ByType<Overlay>());
        Assert.Equal(Clip.HardEdge, renderObject.ClipBehavior);

        foreach (Clip clip in Enum.GetValues<Clip>())
        {
            tester.PumpWidget(new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Overlay(
                    initialEntries: [BuildOverlayEntry(context => new Container())],
                    clipBehavior: clip)));

            Assert.Equal(clip, renderObject.ClipBehavior);
            bool visited = false;
            renderObject.VisitChildren(child =>
            {
                visited = true;
                switch (clip)
                {
                    case Clip.None:
                    {
                        Assert.Null(DescribeApproximatePaintClip(renderObject, child));
                        break;
                    }
                    case Clip.HardEdge:
                    case Clip.AntiAlias:
                    case Clip.AntiAliasWithSaveLayer:
                    {
                        Assert.Equal(
                            Rect.FromLTRB(0.0, 0.0, 800.0, 600.0),
                            DescribeApproximatePaintClip(renderObject, child));
                        break;
                    }
                }
            });
            Assert.True(visited);
        }
    }

    [Fact(DisplayName = "Overlay always applies clip")]
    public void OverlayAlwaysAppliesClip()
    {
        using var tester = new FrameworkDartTester();
        OverlayEntry baseEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            baseEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    baseEntry = new OverlayEntry(builder: context => new Positioned(
                        left: 10.0,
                        right: 10.0,
                        child: new Container())),
                ])));
        RenderObject renderObject = tester.RenderObject<RenderObject>(Find.ByType<Overlay>());
        PaintAssert.Paints(
            renderObject,
            PaintPattern.Paints.Save().ClipRect(rect: Rect.FromLTWH(0.0, 0.0, 800.0, 600.0)).Restore());
    }

    [DebugOnlyFact(DisplayName = "OverlayEntry throws if inserted to an invalid Overlay")]
    public void OverlayEntryThrowsIfInsertedToAnInvalidOverlay()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(textDirection: TextDirection.Ltr, child: new Overlay()));
        OverlayState overlay = tester.State<OverlayState>(Find.ByType<Overlay>());
        var entry = new OverlayEntry(builder: context => new SizedBox());
        tester.AddTearDown(() => DartMatchers.Also(
            entry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        Assert.Null(Record.Exception(() => overlay.Insert(entry)));

        // Throws when inserted to the same Overlay.
        Assert.ThrowsAny<FlutterError>(() => overlay.Insert(entry));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new SizedBox(child: new Overlay())));

        // Throws if inserted to an already disposed Overlay.
        Assert.ThrowsAny<FlutterError>(() => overlay.Insert(entry));

        OverlayState newOverlay = tester.State<OverlayState>(Find.ByType<Overlay>());
        // Throws when inserted to a different Overlay without calling remove.
        Assert.ThrowsAny<FlutterError>(() => newOverlay.Insert(entry));
    }

    private static readonly GlobalKey<State> OverlayKey = new LabeledGlobalKey<State>(null);

    private readonly Widget _emptyOverlay = new Directionality(
        textDirection: TextDirection.Ltr,
        child: new Overlay(key: OverlayKey));

    [Fact(DisplayName = "OverlayEntry listenable mounted state can be listened")]
    public void MountedStateCanBeListened()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(_emptyOverlay);
        var overlay = (OverlayState)OverlayKey.CurrentState!;
        List<bool> mountedLog = [];
        var entry = new OverlayEntry(builder: context => new Container());
        tester.AddTearDown(() => entry.Dispose());

        entry.AddListener(() => mountedLog.Add(entry.Mounted));

        overlay.Insert(entry);
        Assert.Empty(mountedLog);

        // Pump a frame. The Overlay entry will be mounted.
        tester.Pump();
        Assert.Equal((bool[])[true], mountedLog);

        entry.Remove();
        Assert.Equal((bool[])[true], mountedLog);
        tester.Pump();
        Assert.Equal((bool[])[true, false], mountedLog);

        // Insert & remove again.
        overlay.Insert(entry);
        tester.Pump();
        entry.Remove();
        tester.Pump();

        Assert.Equal((bool[])[true, false, true, false], mountedLog);
    }

    [DebugOnlyFact(DisplayName = "OverlayEntry listenable throw if disposed before removal")]
    public void ThrowIfDisposedBeforeRemoval()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(_emptyOverlay);
        var overlay = (OverlayState)OverlayKey.CurrentState!;
        var entry = new OverlayEntry(builder: context => new Container());
        tester.AddTearDown(() => DartMatchers.Also(
            entry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        overlay.Insert(entry);
        object? error = null;
        try
        {
            entry.Dispose();
        }
        catch (Exception e)
        {
            error = e;
        }

        Assert.IsAssignableFrom<AssertionError>(error);
    }

    [DebugOnlyFact(DisplayName = "OverlayEntry listenable dispose works")]
    public void DisposeWorks()
    {
        var entry = new OverlayEntry(builder: context => new Container());

        entry.Dispose();
        Assert.ThrowsAny<AssertionError>(() => entry.AddListener(() => { }));
    }

    [DebugOnlyFact(DisplayName = "OverlayEntry listenable delayed dispose")]
    public void DelayedDispose()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(_emptyOverlay);
        var overlay = (OverlayState)OverlayKey.CurrentState!;
        List<bool> mountedLog = [];
        var entry = new OverlayEntry(builder: context => new Container());
        entry.AddListener(() => mountedLog.Add(entry.Mounted));

        overlay.Insert(entry);
        tester.Pump();
        Assert.Equal((bool[])[true], mountedLog);

        entry.Remove();
        // Call dispose on the entry. The listeners should be notified for one
        // last time after this.
        entry.Dispose();
        Assert.Equal((bool[])[true], mountedLog);
        tester.Pump();
        Assert.Equal((bool[])[true, false], mountedLog);
        Assert.Null(tester.TakeException());

        Assert.ThrowsAny<AssertionError>(() => entry.AddListener(() => { }));
    }

    [DebugOnlyFact(DisplayName = "OverlayEntry listenable asserts when remove is called twice")]
    public void AssertsWhenRemoveIsCalledTwice()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(_emptyOverlay);
        var overlay = (OverlayState)OverlayKey.CurrentState!;
        var entry = new OverlayEntry(builder: context => new Container());
        tester.AddTearDown(() => entry.Dispose());

        overlay.Insert(entry);

        Assert.ThrowsAny<AssertionError>(() =>
        {
            entry.Remove();
            entry.Remove();
        });
    }

    [Fact(DisplayName = "LookupBoundary hides Overlay from Overlay.maybeOf")]
    public void HidesOverlayFromOverlayMaybeOf()
    {
        using var tester = new FrameworkDartTester();
        OverlayState? overlay = null;
        OverlayEntry baseEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            baseEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    baseEntry =
                        new OverlayEntry(builder: context => new LookupBoundary(child: new Builder(builder: context =>
                    {
                        overlay = Overlay.MaybeOf(context);
                        return new Container();
                    }))),
                ])));

        Assert.Null(overlay);
    }

    [DebugOnlyFact(DisplayName = "LookupBoundary hides Overlay from Overlay.of")]
    public void HidesOverlayFromOverlayOf()
    {
        using var tester = new FrameworkDartTester();
        OverlayEntry baseEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            baseEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    baseEntry =
                        new OverlayEntry(builder: context => new LookupBoundary(child: new Builder(builder: context =>
                    {
                        Overlay.Of(context);
                        return new Container();
                    }))),
                ])));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;

        Assert.Equal(
            "FlutterError\n"
                + "   No Overlay widget found within the closest LookupBoundary.\n"
                + "   There is an ancestor Overlay widget, but it is hidden by a\n"
                + "   LookupBoundary.\n"
                + "   Some widgets require an Overlay widget ancestor for correct\n"
                + "   operation.\n"
                + "   The most common way to add an Overlay to an application is to\n"
                + "   include a MaterialApp, CupertinoApp or Navigator widget in the\n"
                + "   runApp() call.\n"
                + "   The context from which that widget was searching for an overlay\n"
                + "   was:\n"
                + "     Builder\n",
            error.ToStringDeep());
    }

    [DebugOnlyFact(DisplayName = "LookupBoundary hides Overlay from debugCheckHasOverlay")]
    public void HidesOverlayFromDebugCheckHasOverlay()
    {
        using var tester = new FrameworkDartTester();
        OverlayEntry baseEntry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            baseEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    baseEntry =
                        new OverlayEntry(builder: context => new LookupBoundary(child: new Builder(builder: context =>
                    {
                        WidgetsDebug.DebugCheckHasOverlay(context);
                        return new Container();
                    }))),
                ])));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;

        Assert.StartsWith(
            "FlutterError\n"
                + "   No Overlay widget found within the closest LookupBoundary.\n"
                + "   There is an ancestor Overlay widget, but it is hidden by a\n"
                + "   LookupBoundary.\n"
                + "   Builder widgets require an Overlay widget ancestor within the\n"
                + "   closest LookupBoundary.\n"
                + "   An overlay lets widgets float on top of other widget children.\n"
                + "   To introduce an Overlay widget, you can either directly include\n"
                + "   one, or use a widget that contains an Overlay itself, such as a\n"
                + "   Navigator, WidgetApp, MaterialApp, or CupertinoApp.\n"
                + "   The specific widget that could not find a Overlay ancestor was:\n"
                + "     Builder\n"
                + "   The ancestors of this widget were:\n"
                + "     LookupBoundary\n",
            error.ToStringDeep());
    }

    [Fact(DisplayName = "Overlay.wrap")]
    public void OverlayWrap()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: Overlay.Wrap(child: new Center(child: new Text("Hello World")))));

        State overlayState = tester.State<State>(Find.ByType<Overlay>());
        Finds.OneWidget(Find.Text("Hello World"));
        Finds.Nothing(Find.Text("Bye, bye"));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: Overlay.Wrap(child: new Center(child: new Text("Bye, bye")))));

        Finds.Nothing(Find.Text("Hello World"));
        Finds.OneWidget(Find.Text("Bye, bye"));
        Assert.Same(overlayState, tester.State<State>(Find.ByType<Overlay>()));
    }

    [Fact(DisplayName = "Overlay.wrap is sized by child in an unconstrained environment")]
    public void OverlayWrapIsSizedByChildInAnUnconstrainedEnvironment()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new UnconstrainedBox(child: Overlay.Wrap(child: new Center(child: new SizedBox(
                width: 123.0,
                height: 456.0))))));

        Assert.Equal(new Size(123.0, 456.0), tester.GetSize(Find.ByType<Overlay>()));
    }

    [Fact(DisplayName = "Overlay is sized by child in an unconstrained environment")]
    public void OverlayIsSizedByChildInAnUnconstrainedEnvironment()
    {
        using var tester = new FrameworkDartTester();
        var initialEntry = new OverlayEntry(
            opaque: true,
            canSizeOverlay: true,
            builder: context => new SizedBox(width: 123.0, height: 456.0));
        tester.AddTearDown(() => DartMatchers.Also(
            initialEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new UnconstrainedBox(child: new Overlay(initialEntries: [initialEntry]))));

        Assert.Equal(new Size(123.0, 456.0), tester.GetSize(Find.ByType<Overlay>()));

        OverlayState overlay = tester.State<OverlayState>(Find.ByType<Overlay>());

        var nonSizingEntry = new OverlayEntry(builder: context => new SizedBox(
            width: 600.0,
            height: 600.0,
            child: new Center(child: new Text("Hello"))));
        tester.AddTearDown(() => nonSizingEntry.Dispose());

        overlay.Insert(nonSizingEntry);
        tester.Pump();
        Assert.Equal(new Size(123.0, 456.0), tester.GetSize(Find.ByType<Overlay>()));
        Finds.OneWidget(Find.Text("Hello"));

        var sizingEntry = new OverlayEntry(
            canSizeOverlay: true,
            builder: context => new SizedBox(
                width: 222.0,
                height: 111.0,
                child: new Center(child: new Text("World"))));
        tester.AddTearDown(() => sizingEntry.Dispose());

        overlay.Insert(sizingEntry);
        tester.Pump();
        Assert.Equal(new Size(222.0, 111.0), tester.GetSize(Find.ByType<Overlay>()));
        Finds.OneWidget(Find.Text("Hello"));
        Finds.OneWidget(Find.Text("World"));

        nonSizingEntry.Remove();
        tester.Pump();
        Assert.Equal(new Size(222.0, 111.0), tester.GetSize(Find.ByType<Overlay>()));
        Finds.Nothing(Find.Text("Hello"));
        Finds.OneWidget(Find.Text("World"));

        sizingEntry.Remove();
        tester.Pump();
        Assert.Equal(new Size(123.0, 456.0), tester.GetSize(Find.ByType<Overlay>()));
        Finds.Nothing(Find.Text("Hello"));
        Finds.Nothing(Find.Text("World"));
    }

    [DebugOnlyFact(DisplayName = "Overlay throws if unconstrained and has no child")]
    public void OverlayThrowsIfUnconstrainedAndHasNoChild()
    {
        using var tester = new FrameworkDartTester();
        List<FlutterErrorDetails> errors = [];
        FlutterExceptionHandler? oldHandler = FlutterError.OnError;
        FlutterError.OnError = errors.Add;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new UnconstrainedBox(child: new Overlay())));
        FlutterError.OnError = oldHandler;

        Assert.Contains(
            "Overlay was given infinite constraints and cannot be sized by a suitable child.",
            errors[0].ToString()!.Replace("\n", " "));
    }

    [DebugOnlyFact(DisplayName = "Overlay throws if unconstrained and only positioned child")]
    public void OverlayThrowsIfUnconstrainedAndOnlyPositionedChild()
    {
        using var tester = new FrameworkDartTester();
        List<FlutterErrorDetails> errors = [];
        FlutterExceptionHandler? oldHandler = FlutterError.OnError;
        FlutterError.OnError = errors.Add;

        var entry = new OverlayEntry(
            canSizeOverlay: true,
            builder: context => new Positioned(top: 100.0, child: new SizedBox(width: 600.0, height: 600.0)));
        tester.AddTearDown(() => DartMatchers.Also(
            entry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new UnconstrainedBox(child: new Overlay(initialEntries: [entry]))));
        FlutterError.OnError = oldHandler;

        Assert.Contains(
            "Overlay was given infinite constraints and cannot be sized by a suitable child.",
            errors[0].ToString()!.Replace("\n", " "));
    }

    [DebugOnlyFact(DisplayName = "Overlay throws if unconstrained and no canSizeOverlay child")]
    public void OverlayThrowsIfUnconstrainedAndNoCanSizeOverlayChild()
    {
        using var tester = new FrameworkDartTester();
        List<FlutterErrorDetails> errors = [];
        FlutterExceptionHandler? oldHandler = FlutterError.OnError;
        FlutterError.OnError = errors.Add;

        var entry = new OverlayEntry(builder: context => new SizedBox(width: 600.0, height: 600.0));
        tester.AddTearDown(() => DartMatchers.Also(
            entry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new UnconstrainedBox(child: new Overlay(initialEntries: [entry]))));
        FlutterError.OnError = oldHandler;

        Assert.Contains(
            "Overlay was given infinite constraints and cannot be sized by a suitable child.",
            errors[0].ToString()!.Replace("\n", " "));
    }

    [Fact(DisplayName = "Overlay.wrap with alwaysSizeToContent is sized by child in loose constraint environment")]
    public void OverlayWrapWithAlwaysSizeToContentIsSizedByChildInLooseConstraintEnvironment()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new UnconstrainedBox(child: new ConstrainedBox(
                constraints: BoxConstraints.Loose(new Size(800.0, 600.0)),
                child: Overlay.Wrap(alwaysSizeToContent: true, child: new SizedBox(width: 123.0, height: 456.0))))));

        Assert.Equal(new Size(123.0, 456.0), tester.GetSize(Find.ByType<Overlay>()));
    }

    [DebugOnlyFact(DisplayName = "Overlay with alwaysSizeToContent throws without sizing child")]
    public void OverlayWithAlwaysSizeToContentThrowsWithoutSizingChild()
    {
        using var tester = new FrameworkDartTester();
        List<FlutterErrorDetails> errors = [];
        FlutterExceptionHandler? oldHandler = FlutterError.OnError;
        FlutterError.OnError = errors.Add;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new UnconstrainedBox(child: new ConstrainedBox(
                constraints: BoxConstraints.Loose(new Size(800.0, 600.0)),
                child: new Overlay(alwaysSizeToContent: true)))));
        FlutterError.OnError = oldHandler;

        Assert.Contains(
            "Overlay was asked to size itself to content but does not have a suitable child.",
            errors[0].ToString()!.Replace("\n", " "));
    }

    [Fact(DisplayName = "Overlay is not visible from sub-views")]
    public void OverlayIsNotVisibleFromSubViews()
    {
        using var tester = new FrameworkDartTester();
        OverlayState? outsideView = null;
        OverlayState? insideView = null;
        OverlayState? outsideViewAnchor = null;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: Overlay.Wrap(child: new Builder(builder: context =>
            {
                outsideViewAnchor = Overlay.MaybeOf(context);
                return new ViewAnchor(
                    view: new Builder(builder: context =>
                    {
                        outsideView = Overlay.MaybeOf(context);
                        return new View(
                            view: FakeView.Create(tester.View),
                            child: new Builder(builder: context =>
                            {
                                insideView = Overlay.MaybeOf(context);
                                return new SizedBox();
                            }));
                    }),
                    child: new SizedBox());
            }))));

        Assert.NotNull(outsideViewAnchor);
        Assert.Null(outsideView);
        Assert.Null(insideView);
    }

    [Fact(DisplayName = "Overlay does not crash at zero area")]
    public void OverlayDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        var overlayEntry1 = new OverlayEntry(builder: _ => new Text("X"));
        var overlayEntry2 = new OverlayEntry(builder: _ => new Text("Y"));
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry1,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        tester.AddTearDown(() => DartMatchers.Also(
            overlayEntry2,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Shrink(child: new Overlay(
                initialEntries: [overlayEntry1, overlayEntry2])))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<Overlay>()));
    }

    private sealed class StatefulTestWidget : StatefulWidget
    {
        public StatefulTestWidget(Key? key = null) : base(key: key)
        {
        }

        public override State CreateState() => new StatefulTestState();
    }

    private sealed class StatefulTestState : State<StatefulTestWidget>
    {
        public int RebuildCount { get; set; } = 0;

        public override Widget Build(BuildContext context)
        {
            RebuildCount += 1;
            return new Container();
        }
    }

    private sealed class FakeBuildContext : BuildContext
    {
        public bool Called { get; set; } = false;

        public bool DebugDoingBuild => throw new NotImplementedException();

        public InheritedWidget DependOnInheritedElement(InheritedElement ancestor, object? aspect = null)
        {
            throw new NotImplementedException();
        }

        public T? DependOnInheritedWidgetOfExactType<T>(object? aspect = null) where T : InheritedWidget
        {
            throw new NotImplementedException();
        }

        public DiagnosticsNode DescribeElement(
            string name,
            DiagnosticsTreeStyle style = DiagnosticsTreeStyle.ErrorProperty)
        {
            throw new NotImplementedException();
        }

        public List<DiagnosticsNode> DescribeMissingAncestor(Type expectedAncestorType)
        {
            throw new NotImplementedException();
        }

        public DiagnosticsNode DescribeOwnershipChain(string name)
        {
            throw new NotImplementedException();
        }

        public DiagnosticsNode DescribeWidget(
            string name,
            DiagnosticsTreeStyle style = DiagnosticsTreeStyle.ErrorProperty)
        {
            throw new NotImplementedException();
        }

        public void DispatchNotification(Notification notification)
        {
        }

        public T? FindAncestorRenderObjectOfType<T>() where T : RenderObject
        {
            throw new NotImplementedException();
        }

        public T? FindAncestorStateOfType<T>() where T : State
        {
            throw new NotImplementedException();
        }

        public T? FindAncestorWidgetOfExactType<T>() where T : Widget
        {
            throw new NotImplementedException();
        }

        public RenderObject? FindRenderObject()
        {
            throw new NotImplementedException();
        }

        public T? FindRootAncestorStateOfType<T>() where T : State
        {
            throw new NotImplementedException();
        }

        public InheritedElement? GetElementForInheritedWidgetOfExactType<T>() where T : InheritedWidget
        {
            Called = true;
            return null;
        }

        public T? GetInheritedWidgetOfExactType<T>() where T : InheritedWidget
        {
            throw new NotImplementedException();
        }

        public bool Mounted => throw new NotImplementedException();

        public BuildOwner? Owner => throw new NotImplementedException();

        public Size? Size => throw new NotImplementedException();

        public void VisitAncestorElements(Func<Element, bool> visitor)
        {
        }

        public void VisitChildElements(Action<Element> visitor)
        {
        }

        public Widget Widget => throw new NotImplementedException();
    }

    private static OverlayEntry BuildOverlayEntry(WidgetBuilder builder) => new OverlayEntry(builder: builder);
}
