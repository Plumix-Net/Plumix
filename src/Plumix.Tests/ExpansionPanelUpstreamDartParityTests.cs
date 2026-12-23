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

// Dart parity source: material_ui/test/expansion_panel_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ExpansionPanelUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "ExpansionPanelList test")]
    public void ExpansionPanelListTest()
    {
        using FrameworkDartTester tester = CreateTester();
        int capturedIndex = default;
        bool capturedIsExpanded = default;

        tester.PumpWidget(new MaterialApp(home: new SingleChildScrollView(child: new ExpansionPanelList(
            expansionCallback: (index, isExpanded) =>
            {
                capturedIndex = index;
                capturedIsExpanded = isExpanded;
            },
            children: [
                new ExpansionPanel(
                    headerBuilder: (_, isExpanded) =>
                    {
                        return new Text(isExpanded ? "B" : "A");
                    },
                    body: new SizedBox(height: 100.0))
            ]))));

        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));
        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<ExpansionPanelList>());
        double oldHeight = box.Size.Height;
        Finds.OneWidget(Find.ByType<ExpandIcon>());
        tester.Tap(Find.ByType<ExpandIcon>());
        Assert.Equal(0, capturedIndex);
        Assert.True(capturedIsExpanded);
        box = tester.RenderObject<RenderBox>(Find.ByType<ExpansionPanelList>());
        Assert.Equal(oldHeight, box.Size.Height);

        // Now, expand the child panel.
        tester.PumpWidget(new MaterialApp(home: new SingleChildScrollView(child: new ExpansionPanelList(
            expansionCallback: (index, isExpanded) =>
            {
                capturedIndex = index;
                capturedIsExpanded = isExpanded;
            },
            children: [
                new ExpansionPanel(
                    headerBuilder: (_, isExpanded) =>
                    {
                        return new Text(isExpanded ? "B" : "A");
                    },
                    body: new SizedBox(height: 100.0),
                    isExpanded: true)
            ]))));
        tester.Pump(Ms(200));

        Finds.Nothing(Find.Text("A"));
        Finds.OneWidget(Find.Text("B"));
        box = tester.RenderObject<RenderBox>(Find.ByType<ExpansionPanelList>());
        Assert.True(box.Size.Height - oldHeight >= 100.0); // 100 + some margin
    }

    [Fact(DisplayName = "Material2 - ExpansionPanelList does not merge header when canTapOnHeader is false")]
    public void Material2ExpansionPanelListDoesNotMergeHeaderWhenCanTapOnHeaderIsFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        Key headerKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new ExpansionPanelListSemanticsTest(headerKey: headerKey)));

        // Make sure custom gesture detector widget is clickable.
        tester.Tap(Find.Text("head1"));
        tester.Pump();

        ExpansionPanelListSemanticsTestState state = tester.State<ExpansionPanelListSemanticsTestState>(
            Find.ByType<ExpansionPanelListSemanticsTest>());
        Assert.True(state.HeaderTapped);

        // Check the expansion icon semantics does not merged with header widget.
        Finder expansionIcon = Find.Descendant(
            of: Find.Ancestor(of: Find.ByKey(headerKey), matching: Find.ByType<Row>()),
            matching: Find.ByType<ExpandIcon>());
        ExpectSemantics(
            tester.GetSemantics(expansionIcon),
            MatchesSemantics(
                label: "Expand",
                isButton: true,
                hasEnabledState: true,
                isEnabled: true,
                isFocusable: true,
                hasTapAction: true,
                hasFocusAction: true));

        // Check custom header widget semantics is preserved.
        Finder headerWidget = Find.Descendant(of: Find.ByKey(headerKey), matching: Find.ByType<RichText>());
        ExpectSemantics(tester.GetSemantics(headerWidget), MatchesSemantics(label: "head1", hasTapAction: true));

        handle.Dispose();
    }

    [Fact(DisplayName = "Material3 - ExpansionPanelList does not merge header when canTapOnHeader is false")]
    public void Material3ExpansionPanelListDoesNotMergeHeaderWhenCanTapOnHeaderIsFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        Key headerKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(home: new ExpansionPanelListSemanticsTest(headerKey: headerKey)));

        // Make sure custom gesture detector widget is clickable.
        tester.Tap(Find.Text("head1"));
        tester.Pump();

        ExpansionPanelListSemanticsTestState state = tester.State<ExpansionPanelListSemanticsTestState>(
            Find.ByType<ExpansionPanelListSemanticsTest>());
        Assert.True(state.HeaderTapped);

        // Check the expansion icon semantics does not merged with header widget.
        Finder expansionIcon = Find.Descendant(
            of: Find.Ancestor(of: Find.ByKey(headerKey), matching: Find.ByType<Row>()),
            matching: Find.ByType<ExpandIcon>());

        ExpectSemantics(
            tester.GetSemantics(expansionIcon),
            MatchesSemantics(
                label: "Expand",
                children: [
                    MatchesSemantics(
                        isButton: true,
                        hasEnabledState: true,
                        isEnabled: true,
                        isFocusable: true,
                        hasTapAction: true,
                        hasFocusAction: true)
                ]));

        // Check custom header widget semantics is preserved.
        Finder headerWidget = Find.Descendant(of: Find.ByKey(headerKey), matching: Find.ByType<RichText>());
        ExpectSemantics(tester.GetSemantics(headerWidget), MatchesSemantics(label: "head1", hasTapAction: true));

        handle.Dispose();
    }

    [Fact(DisplayName = "Multiple Panel List test")]
    public void MultiplePanelListTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new ListView(children: [
            new ExpansionPanelList(children: [
                new ExpansionPanel(
                    headerBuilder: (_, isExpanded) =>
                    {
                        return new Text(isExpanded ? "B" : "A");
                    },
                    body: new SizedBox(height: 100.0),
                    isExpanded: true)
            ]),
            new ExpansionPanelList(children: [
                new ExpansionPanel(
                    headerBuilder: (_, isExpanded) =>
                    {
                        return new Text(isExpanded ? "D" : "C");
                    },
                    body: new SizedBox(height: 100.0),
                    isExpanded: true)
            ])
        ])));
        tester.Pump(Ms(200));

        Finds.Nothing(Find.Text("A"));
        Finds.OneWidget(Find.Text("B"));
        Finds.Nothing(Find.Text("C"));
        Finds.OneWidget(Find.Text("D"));
    }

    [Fact(DisplayName = "Radio mode calls expansionCallback once if other panels closed")]
    public void RadioModeCallsExpansionCallbackOnceIfOtherPanelsClosed()
    {
        using FrameworkDartTester tester = CreateTester();
        List<ExpansionPanelRadio> demoItemsRadio = [
            new ExpansionPanelRadio(
                headerBuilder: (_, isExpanded) =>
                {
                    return new Text(isExpanded ? "B" : "A");
                },
                body: new SizedBox(height: 100.0),
                value: 0),
            new ExpansionPanelRadio(
                headerBuilder: (_, isExpanded) =>
                {
                    return new Text(isExpanded ? "D" : "C");
                },
                body: new SizedBox(height: 100.0),
                value: 1),
            new ExpansionPanelRadio(
                headerBuilder: (_, isExpanded) =>
                {
                    return new Text(isExpanded ? "F" : "E");
                },
                body: new SizedBox(height: 100.0),
                value: 2)
        ];

        List<Dictionary<string, object?>> callbackHistory = [];
        var expansionListRadio = ExpansionPanelList.Radio(
            expansionCallback: (index, isExpanded) =>
            {
                callbackHistory.Add(new Dictionary<string, object?>
                {
                    ["index"] = index,
                    ["isExpanded"] = isExpanded
                });
            },
            children: demoItemsRadio);

        tester.PumpWidget(new MaterialApp(home: new SingleChildScrollView(child: expansionListRadio)));

        // Initializes with all panels closed
        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));
        Finds.OneWidget(Find.Text("C"));
        Finds.Nothing(Find.Text("D"));
        Finds.OneWidget(Find.Text("E"));
        Finds.Nothing(Find.Text("F"));

        // Open one panel
        tester.Tap(Find.ByType<ExpandIcon>().At(1));
        tester.PumpAndSettle();

        // Callback is invoked once with appropriate arguments
        Assert.Equal(1, callbackHistory.Count);
        Assert.Equal(1, callbackHistory.Last()["index"]);
        Assert.True((bool)callbackHistory.Last()["isExpanded"]!);

        // Close the same panel
        tester.Tap(Find.ByType<ExpandIcon>().At(1));
        tester.PumpAndSettle();

        // Callback is invoked once with appropriate arguments
        Assert.Equal(2, callbackHistory.Count);
        Assert.Equal(1, callbackHistory.Last()["index"]);
        Assert.False((bool)callbackHistory.Last()["isExpanded"]!);
    }

    [Fact(DisplayName = "Radio mode calls expansionCallback twice if other panel open prior")]
    public void RadioModeCallsExpansionCallbackTwiceIfOtherPanelOpenPrior()
    {
        using FrameworkDartTester tester = CreateTester();
        List<ExpansionPanelRadio> demoItemsRadio = [
            new ExpansionPanelRadio(
                headerBuilder: (_, isExpanded) =>
                {
                    return new Text(isExpanded ? "B" : "A");
                },
                body: new SizedBox(height: 100.0),
                value: 0),
            new ExpansionPanelRadio(
                headerBuilder: (_, isExpanded) =>
                {
                    return new Text(isExpanded ? "D" : "C");
                },
                body: new SizedBox(height: 100.0),
                value: 1),
            new ExpansionPanelRadio(
                headerBuilder: (_, isExpanded) =>
                {
                    return new Text(isExpanded ? "F" : "E");
                },
                body: new SizedBox(height: 100.0),
                value: 2)
        ];

        List<Dictionary<string, object?>> callbackHistory = [];
        Dictionary<string, object?> callbackResults = null!;

        var expansionListRadio = ExpansionPanelList.Radio(
            expansionCallback: (index, isExpanded) =>
            {
                callbackHistory.Add(new Dictionary<string, object?>
                {
                    ["index"] = index,
                    ["isExpanded"] = isExpanded
                });
            },
            children: demoItemsRadio);

        tester.PumpWidget(new MaterialApp(home: new SingleChildScrollView(child: expansionListRadio)));

        // Initializes with all panels closed
        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));
        Finds.OneWidget(Find.Text("C"));
        Finds.Nothing(Find.Text("D"));
        Finds.OneWidget(Find.Text("E"));
        Finds.Nothing(Find.Text("F"));

        // Open one panel
        tester.Tap(Find.ByType<ExpandIcon>().At(1));
        tester.PumpAndSettle();

        // Callback is invoked once with appropriate arguments
        Assert.Equal(1, callbackHistory.Count);
        callbackResults = callbackHistory[callbackHistory.Count - 1];
        Assert.Equal(1, callbackResults["index"]);
        Assert.True((bool)callbackResults["isExpanded"]!);

        // Close a different panel
        tester.Tap(Find.ByType<ExpandIcon>().At(2));
        tester.PumpAndSettle();

        // Callback is invoked the first time with correct arguments
        Assert.Equal(3, callbackHistory.Count);
        callbackResults = callbackHistory[callbackHistory.Count - 2];
        Assert.Equal(1, callbackResults["index"]);
        Assert.False((bool)callbackResults["isExpanded"]!);

        // Callback is invoked the second time with correct arguments
        callbackResults = callbackHistory[callbackHistory.Count - 1];
        Assert.Equal(2, callbackResults["index"]);
        Assert.True((bool)callbackResults["isExpanded"]!);
    }

    [Fact(DisplayName =
        "ExpansionPanelList.radio callback displays true or false based on the visibility of a list item")]
    public void ExpansionPanelListRadioCallbackDisplaysTrueOrFalseBasedOnTheVisibilityOfAListItem()
    {
        using FrameworkDartTester tester = CreateTester();
        int lastExpanded = default;
        bool topElementExpanded = false;
        bool bottomElementExpanded = false;

        List<ExpansionPanelRadio> demoItemsRadio = [
            new ExpansionPanelRadio(
                headerBuilder: (_, isExpanded) =>
                {
                    return new Text(isExpanded ? "B" : "A");
                },
                body: new SizedBox(height: 100.0),
                value: 0),
            new ExpansionPanelRadio(
                headerBuilder: (_, isExpanded) =>
                {
                    return new Text(isExpanded ? "D" : "C");
                },
                body: new SizedBox(height: 100.0),
                value: 1)
        ];

        var expansionListRadio = ExpansionPanelList.Radio(
            children: demoItemsRadio,
            expansionCallback: (index, isExpanded) =>
            {
                lastExpanded = index;
                if (index == 0)
                {
                    topElementExpanded = isExpanded;
                    bottomElementExpanded = false;
                }
                else
                {
                    topElementExpanded = false;
                    bottomElementExpanded = isExpanded;
                }
            });

        tester.PumpWidget(new MaterialApp(home: new SingleChildScrollView(child: expansionListRadio)));

        // Initializes with all panels closed.
        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));
        Finds.OneWidget(Find.Text("C"));
        Finds.Nothing(Find.Text("D"));

        tester.Tap(Find.ByType<ExpandIcon>().At(0));
        tester.Pump(Ms(200));
        tester.PumpAndSettle();

        // Now the first panel is open.
        Finds.Nothing(Find.Text("A"));
        Finds.OneWidget(Find.Text("B"));
        Finds.OneWidget(Find.Text("C"));
        Finds.Nothing(Find.Text("D"));

        Assert.Equal(0, lastExpanded);
        Assert.True(topElementExpanded);

        tester.Tap(Find.ByType<ExpandIcon>().At(1));
        tester.Pump(Ms(200));
        tester.PumpAndSettle();

        // Open the other panel and ensure the first is now closed.
        Assert.Equal(1, lastExpanded);
        Assert.True(bottomElementExpanded);
        Assert.False(topElementExpanded);
        Finds.OneWidget(Find.Text("D"));
        Finds.OneWidget(Find.Text("A"));

        tester.Tap(Find.ByType<ExpandIcon>().At(1));
        tester.Pump(Ms(200));
        tester.PumpAndSettle();

        // Close the item that was expanded should now be false.
        Assert.Equal(1, lastExpanded);
        Assert.False(bottomElementExpanded);

        // All panels should be closed.
        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));
        Finds.OneWidget(Find.Text("C"));
        Finds.Nothing(Find.Text("D"));
    }

    [Fact(DisplayName = "didUpdateWidget accounts for toggling between ExpansionPanelList and ExpansionPaneList.radio")]
    public void DidUpdateWidgetAccountsForTogglingBetweenExpansionPanelListAndExpansionPaneListRadio()
    {
        using FrameworkDartTester tester = CreateTester();
        bool isRadioList = false;
        List<bool> panelExpansionState = [false, false, false];

        ExpansionPanelList BuildRadioExpansionPanelList()
        {
            return ExpansionPanelList.Radio(
                initialOpenPanelValue: 2,
                children: [
                    new ExpansionPanelRadio(
                        headerBuilder: (_, isExpanded) =>
                        {
                            return new Text(isExpanded ? "B" : "A");
                        },
                        body: new SizedBox(height: 100.0),
                        value: 0),
                    new ExpansionPanelRadio(
                        headerBuilder: (_, isExpanded) =>
                        {
                            return new Text(isExpanded ? "D" : "C");
                        },
                        body: new SizedBox(height: 100.0),
                        value: 1),
                    new ExpansionPanelRadio(
                        headerBuilder: (_, isExpanded) =>
                        {
                            return new Text(isExpanded ? "F" : "E");
                        },
                        body: new SizedBox(height: 100.0),
                        value: 2)
                ]);
        }

        ExpansionPanelList BuildExpansionPanelList(StateSetter setState)
        {
            return new ExpansionPanelList(
                expansionCallback: (index, _) => setState(() =>
                {
                    panelExpansionState[index] = !panelExpansionState[index];
                }),
                children: [
                    new ExpansionPanel(
                        isExpanded: panelExpansionState[0],
                        headerBuilder: (_, isExpanded) =>
                        {
                            return new Text(isExpanded ? "B" : "A");
                        },
                        body: new SizedBox(height: 100.0)),
                    new ExpansionPanel(
                        isExpanded: panelExpansionState[1],
                        headerBuilder: (_, isExpanded) =>
                        {
                            return new Text(isExpanded ? "D" : "C");
                        },
                        body: new SizedBox(height: 100.0)),
                    new ExpansionPanel(
                        isExpanded: panelExpansionState[2],
                        headerBuilder: (_, isExpanded) =>
                        {
                            return new Text(isExpanded ? "F" : "E");
                        },
                        body: new SizedBox(height: 100.0))
                ]);
        }

        tester.PumpWidget(new StatefulBuilder(builder: (_, setState) =>
        {
            return new MaterialApp(home: new Scaffold(
                body: new SingleChildScrollView(child: isRadioList
                    ? BuildRadioExpansionPanelList()
                    : BuildExpansionPanelList(setState)),
                floatingActionButton: new FloatingActionButton(onPressed: () => setState(() =>
                {
                    isRadioList = !isRadioList;
                }))));
        }));

        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));
        Finds.OneWidget(Find.Text("C"));
        Finds.Nothing(Find.Text("D"));
        Finds.OneWidget(Find.Text("E"));
        Finds.Nothing(Find.Text("F"));

        tester.Tap(Find.ByType<ExpandIcon>().At(0));
        tester.Tap(Find.ByType<ExpandIcon>().At(1));
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("A"));
        Finds.OneWidget(Find.Text("B"));
        Finds.Nothing(Find.Text("C"));
        Finds.OneWidget(Find.Text("D"));
        Finds.OneWidget(Find.Text("E"));
        Finds.Nothing(Find.Text("F"));

        // ExpansionPanelList --> ExpansionPanelList.radio
        tester.Tap(Find.ByType<FloatingActionButton>());
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));
        Finds.OneWidget(Find.Text("C"));
        Finds.Nothing(Find.Text("D"));
        Finds.Nothing(Find.Text("E"));
        Finds.OneWidget(Find.Text("F"));

        // ExpansionPanelList.radio --> ExpansionPanelList
        tester.Tap(Find.ByType<FloatingActionButton>());
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("A"));
        Finds.OneWidget(Find.Text("B"));
        Finds.Nothing(Find.Text("C"));
        Finds.OneWidget(Find.Text("D"));
        Finds.OneWidget(Find.Text("E"));
        Finds.Nothing(Find.Text("F"));
    }

    [Fact(DisplayName = "No duplicate global keys at layout/build time")]
    public void NoDuplicateGlobalKeysAtLayoutBuildTime()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/13780
        tester.PumpWidget(new StatefulBuilder(builder: (_, setState) =>
        {
            return new MaterialApp(home: new LayoutBuilder(builder: (_, _) =>
            {
                return new SingleChildScrollView(child: ExpansionPanelList.Radio(
                    expansionCallback: (_, isExpanded) =>
                    {
                        if (!isExpanded)
                        {
                            // setState invocation required to trigger
                            // _ExpansionPanelListState.didUpdateWidget,
                            // which causes duplicate keys to be
                            // generated in the regression
                            setState(() => { });
                        }
                    },
                    children: [
                        new ExpansionPanelRadio(
                            headerBuilder: (_, isExpanded) =>
                            {
                                return new Text(isExpanded ? "B" : "A");
                            },
                            body: new SizedBox(height: 100.0),
                            value: 0),
                        new ExpansionPanelRadio(
                            headerBuilder: (_, isExpanded) =>
                            {
                                return new Text(isExpanded ? "D" : "C");
                            },
                            body: new SizedBox(height: 100.0),
                            value: 1),
                        new ExpansionPanelRadio(
                            headerBuilder: (_, isExpanded) =>
                            {
                                return new Text(isExpanded ? "F" : "E");
                            },
                            body: new SizedBox(height: 100.0),
                            value: 2)
                    ]));
            }));
        }));

        // Initializes with all panels closed
        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));
        Finds.OneWidget(Find.Text("C"));
        Finds.Nothing(Find.Text("D"));
        Finds.OneWidget(Find.Text("E"));
        Finds.Nothing(Find.Text("F"));

        // Open a panel
        tester.Tap(Find.ByType<ExpandIcon>().At(1));
        tester.PumpAndSettle();

        List<bool> panelExpansionState = [false, false];

        tester.PumpWidget(new StatefulBuilder(builder: (_, setState) =>
        {
            return new MaterialApp(home: new Scaffold(body: new LayoutBuilder(builder: (_, _) =>
            {
                return new SingleChildScrollView(child: new ExpansionPanelList(
                    expansionCallback: (index, isExpanded) =>
                    {
                        // setState invocation required to trigger
                        // _ExpansionPanelListState.didUpdateWidget, which
                        // causes duplicate keys to be generated in the
                        // regression
                        setState(() =>
                        {
                            panelExpansionState[index] = !isExpanded;
                        });
                    },
                    children: [
                        new ExpansionPanel(
                            headerBuilder: (_, isExpanded) =>
                            {
                                return new Text(isExpanded ? "B" : "A");
                            },
                            body: new SizedBox(height: 100.0),
                            isExpanded: panelExpansionState[0]),
                        new ExpansionPanel(
                            headerBuilder: (_, isExpanded) =>
                            {
                                return new Text(isExpanded ? "D" : "C");
                            },
                            body: new SizedBox(height: 100.0),
                            isExpanded: panelExpansionState[1])
                    ]));
            })));
        }));

        // initializes with all panels closed
        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));
        Finds.OneWidget(Find.Text("C"));
        Finds.Nothing(Find.Text("D"));

        // open a panel
        tester.Tap(Find.ByType<ExpandIcon>().At(1));
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Material2 - Panel header has semantics, canTapOnHeader = false")]
    public void Material2PanelHeaderHasSemanticsCanTapOnHeaderFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        var expandedKey = new ValueKey<string>("expanded");
        var collapsedKey = new ValueKey<string>("collapsed");
        var localizations = new DefaultMaterialLocalizations();
        SemanticsHandle handle = tester.EnsureSemantics();
        List<ExpansionPanel> demoItems = [
            new ExpansionPanel(
                headerBuilder: (_, _) =>
                {
                    return new Text("Expanded", key: expandedKey);
                },
                body: new SizedBox(height: 100.0),
                isExpanded: true),
            new ExpansionPanel(
                headerBuilder: (_, _) =>
                {
                    return new Text("Collapsed", key: collapsedKey);
                },
                body: new SizedBox(height: 100.0))
        ];

        var expansionList = new ExpansionPanelList(children: demoItems);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new SingleChildScrollView(child: expansionList)));

        // Check the semantics of [ExpandIcon] for expanded panel.
        Finder expandedIcon = Find.Descendant(
            of: Find.Ancestor(of: Find.ByKey(expandedKey), matching: Find.ByType<Row>()),
            matching: Find.ByType<ExpandIcon>());
        ExpectSemantics(
            tester.GetSemantics(expandedIcon),
            MatchesSemantics(
                label: "Collapse",
                isButton: true,
                hasEnabledState: true,
                isEnabled: true,
                isFocusable: true,
                hasTapAction: true,
                hasFocusAction: true,
                onTapHint: localizations.ExpandedIconTapHint));

        // Check the semantics of the header widget for expanded panel.
        Finder expandedHeader = Find.ByKey(expandedKey);
        ExpectSemantics(tester.GetSemantics(expandedHeader), MatchesSemantics(label: "Expanded"));

        // Check the semantics of [ExpandIcon] for collapsed panel.
        Finder collapsedIcon = Find.Descendant(
            of: Find.Ancestor(of: Find.ByKey(collapsedKey), matching: Find.ByType<Row>()),
            matching: Find.ByType<ExpandIcon>());
        ExpectSemantics(
            tester.GetSemantics(collapsedIcon),
            MatchesSemantics(
                label: "Expand",
                isButton: true,
                hasEnabledState: true,
                isEnabled: true,
                isFocusable: true,
                hasTapAction: true,
                hasFocusAction: true,
                onTapHint: localizations.CollapsedIconTapHint));

        // Check the semantics of the header widget for expanded panel.
        Finder collapsedHeader = Find.ByKey(collapsedKey);
        ExpectSemantics(tester.GetSemantics(collapsedHeader), MatchesSemantics(label: "Collapsed"));

        handle.Dispose();
    }

    [Fact(DisplayName = "Material3 - Panel header has semantics, canTapOnHeader = false")]
    public void Material3PanelHeaderHasSemanticsCanTapOnHeaderFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        var expandedKey = new ValueKey<string>("expanded");
        var collapsedKey = new ValueKey<string>("collapsed");
        var localizations = new DefaultMaterialLocalizations();
        SemanticsHandle handle = tester.EnsureSemantics();
        List<ExpansionPanel> demoItems = [
            new ExpansionPanel(
                headerBuilder: (_, _) =>
                {
                    return new Text("Expanded", key: expandedKey);
                },
                body: new SizedBox(height: 100.0),
                isExpanded: true),
            new ExpansionPanel(
                headerBuilder: (_, _) =>
                {
                    return new Text("Collapsed", key: collapsedKey);
                },
                body: new SizedBox(height: 100.0))
        ];

        var expansionList = new ExpansionPanelList(children: demoItems);

        tester.PumpWidget(new MaterialApp(home: new SingleChildScrollView(child: expansionList)));

        // Check the semantics of [ExpandIcon] for expanded panel.
        Finder expandedIcon = Find.Descendant(
            of: Find.Ancestor(of: Find.ByKey(expandedKey), matching: Find.ByType<Row>()),
            matching: Find.ByType<ExpandIcon>());

        ExpectSemantics(
            tester.GetSemantics(expandedIcon),
            MatchesSemantics(
                label: "Collapse",
                onTapHint: localizations.ExpandedIconTapHint,
                children: [
                    MatchesSemantics(
                        isButton: true,
                        hasEnabledState: true,
                        isEnabled: true,
                        isFocusable: true,
                        hasTapAction: true,
                        hasFocusAction: true)
                ]));

        // Check the semantics of the header widget for expanded panel.
        Finder expandedHeader = Find.ByKey(expandedKey);
        ExpectSemantics(tester.GetSemantics(expandedHeader), MatchesSemantics(label: "Expanded"));

        // Check the semantics of [ExpandIcon] for collapsed panel.
        Finder collapsedIcon = Find.Descendant(
            of: Find.Ancestor(of: Find.ByKey(collapsedKey), matching: Find.ByType<Row>()),
            matching: Find.ByType<ExpandIcon>());
        ExpectSemantics(
            tester.GetSemantics(collapsedIcon),
            MatchesSemantics(
                label: "Expand",
                onTapHint: localizations.CollapsedIconTapHint,
                children: [
                    MatchesSemantics(
                        isButton: true,
                        hasEnabledState: true,
                        isEnabled: true,
                        isFocusable: true,
                        hasTapAction: true,
                        hasFocusAction: true)
                ]));

        // Check the semantics of the header widget for expanded panel.
        Finder collapsedHeader = Find.ByKey(collapsedKey);
        ExpectSemantics(tester.GetSemantics(collapsedHeader), MatchesSemantics(label: "Collapsed"));

        handle.Dispose();
    }

    [Fact(DisplayName = "Panel header has semantics, canTapOnHeader = true")]
    public void PanelHeaderHasSemanticsCanTapOnHeaderTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        var expandedKey = new ValueKey<string>("expanded");
        var collapsedKey = new ValueKey<string>("collapsed");
        SemanticsHandle handle = tester.EnsureSemantics();
        List<ExpansionPanel> demoItems = [
            new ExpansionPanel(
                headerBuilder: (_, _) =>
                {
                    return new Text("Expanded", key: expandedKey);
                },
                canTapOnHeader: true,
                body: new SizedBox(height: 100.0),
                isExpanded: true),
            new ExpansionPanel(
                headerBuilder: (_, _) =>
                {
                    return new Text("Collapsed", key: collapsedKey);
                },
                canTapOnHeader: true,
                body: new SizedBox(height: 100.0))
        ];

        var expansionList = new ExpansionPanelList(children: demoItems);

        tester.PumpWidget(new MaterialApp(home: new SingleChildScrollView(child: expansionList)));

        ExpectSemantics(
            tester.GetSemantics(Find.ByKey(expandedKey)),
            MatchesSemantics(
                label: "Expanded",
                isButton: true,
                isEnabled: true,
                isFocusable: true,
                hasEnabledState: true,
                hasTapAction: true,
                hasFocusAction: true));

        ExpectSemantics(
            tester.GetSemantics(Find.ByKey(collapsedKey)),
            MatchesSemantics(
                label: "Collapsed",
                isButton: true,
                isFocusable: true,
                isEnabled: true,
                hasEnabledState: true,
                hasTapAction: true,
                hasFocusAction: true));

        handle.Dispose();
    }

    [Fact(DisplayName = "Ensure canTapOnHeader is false by default")]
    public void EnsureCanTapOnHeaderIsFalseByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        var expansionPanel = new ExpansionPanel(
            headerBuilder: (_, _) => new Text("Demo"),
            body: new SizedBox(height: 100.0));

        Assert.False(expansionPanel.CanTapOnHeader);
    }

    [Fact(DisplayName = "Toggle ExpansionPanelRadio when tapping header and canTapOnHeader is true")]
    public void ToggleExpansionPanelRadioWhenTappingHeaderAndCanTapOnHeaderIsTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        var firstPanelKey = new ValueKey<string>("firstPanelKey");
        var secondPanelKey = new ValueKey<string>("secondPanelKey");

        List<ExpansionPanelRadio> demoItemsRadio = [
            new ExpansionPanelRadio(
                headerBuilder: (_, isExpanded) =>
                {
                    return new Text(isExpanded ? "B" : "A", key: firstPanelKey);
                },
                body: new SizedBox(height: 100.0),
                value: 0,
                canTapOnHeader: true),
            new ExpansionPanelRadio(
                headerBuilder: (_, isExpanded) =>
                {
                    return new Text(isExpanded ? "D" : "C", key: secondPanelKey);
                },
                body: new SizedBox(height: 100.0),
                value: 1,
                canTapOnHeader: true)
        ];

        var expansionListRadio = ExpansionPanelList.Radio(children: demoItemsRadio);

        tester.PumpWidget(new MaterialApp(home: new SingleChildScrollView(child: expansionListRadio)));

        // Initializes with all panels closed
        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));
        Finds.OneWidget(Find.Text("C"));
        Finds.Nothing(Find.Text("D"));

        tester.Tap(Find.ByKey(firstPanelKey));
        tester.PumpAndSettle();

        // Now the first panel is open
        Finds.Nothing(Find.Text("A"));
        Finds.OneWidget(Find.Text("B"));
        Finds.OneWidget(Find.Text("C"));
        Finds.Nothing(Find.Text("D"));

        tester.Tap(Find.ByKey(secondPanelKey));
        tester.PumpAndSettle();

        // Now the second panel is open
        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));
        Finds.Nothing(Find.Text("C"));
        Finds.OneWidget(Find.Text("D"));
    }

    [Fact(DisplayName = "Toggle ExpansionPanel when tapping header and canTapOnHeader is true")]
    public void ToggleExpansionPanelWhenTappingHeaderAndCanTapOnHeaderIsTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        var firstPanelKey = new ValueKey<string>("firstPanelKey");
        var secondPanelKey = new ValueKey<string>("secondPanelKey");

        tester.PumpWidget(new MaterialApp(home: new SingleChildScrollView(child: new SimpleExpansionPanelListTestWidget(
            firstPanelKey: firstPanelKey,
            secondPanelKey: secondPanelKey,
            canTapOnHeader: true))));

        // Initializes with all panels closed
        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));
        Finds.OneWidget(Find.Text("C"));
        Finds.Nothing(Find.Text("D"));

        tester.Tap(Find.ByKey(firstPanelKey));
        tester.PumpAndSettle();

        // The first panel is open
        Finds.Nothing(Find.Text("A"));
        Finds.OneWidget(Find.Text("B"));
        Finds.OneWidget(Find.Text("C"));
        Finds.Nothing(Find.Text("D"));

        tester.Tap(Find.ByKey(firstPanelKey));
        tester.PumpAndSettle();

        // The first panel is closed
        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));
        Finds.OneWidget(Find.Text("C"));
        Finds.Nothing(Find.Text("D"));

        tester.Tap(Find.ByKey(secondPanelKey));
        tester.PumpAndSettle();

        // The second panel is open
        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));
        Finds.Nothing(Find.Text("C"));
        Finds.OneWidget(Find.Text("D"));

        tester.Tap(Find.ByKey(secondPanelKey));
        tester.PumpAndSettle();

        // The second panel is closed
        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));
        Finds.OneWidget(Find.Text("C"));
        Finds.Nothing(Find.Text("D"));
    }

    [Fact(DisplayName = "Do not toggle ExpansionPanel when tapping header and canTapOnHeader is false")]
    public void DoNotToggleExpansionPanelWhenTappingHeaderAndCanTapOnHeaderIsFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        var firstPanelKey = new ValueKey<string>("firstPanelKey");
        var secondPanelKey = new ValueKey<string>("secondPanelKey");

        tester.PumpWidget(new MaterialApp(home: new SingleChildScrollView(child: new SimpleExpansionPanelListTestWidget(
            firstPanelKey: firstPanelKey,
            secondPanelKey: secondPanelKey))));

        // Initializes with all panels closed
        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));
        Finds.OneWidget(Find.Text("C"));
        Finds.Nothing(Find.Text("D"));

        tester.Tap(Find.ByKey(firstPanelKey));
        tester.PumpAndSettle();

        // The first panel is closed
        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));
        Finds.OneWidget(Find.Text("C"));
        Finds.Nothing(Find.Text("D"));

        tester.Tap(Find.ByKey(secondPanelKey));
        tester.PumpAndSettle();

        // The second panel is closed
        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));
        Finds.OneWidget(Find.Text("C"));
        Finds.Nothing(Find.Text("D"));
    }

    [Fact(DisplayName = "Do not toggle ExpansionPanelRadio when tapping header and canTapOnHeader is false")]
    public void DoNotToggleExpansionPanelRadioWhenTappingHeaderAndCanTapOnHeaderIsFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        var firstPanelKey = new ValueKey<string>("firstPanelKey");
        var secondPanelKey = new ValueKey<string>("secondPanelKey");

        List<ExpansionPanelRadio> demoItemsRadio = [
            new ExpansionPanelRadio(
                headerBuilder: (_, isExpanded) =>
                {
                    return new Text(isExpanded ? "B" : "A", key: firstPanelKey);
                },
                body: new SizedBox(height: 100.0),
                value: 0),
            new ExpansionPanelRadio(
                headerBuilder: (_, isExpanded) =>
                {
                    return new Text(isExpanded ? "D" : "C", key: secondPanelKey);
                },
                body: new SizedBox(height: 100.0),
                value: 1)
        ];

        var expansionListRadio = ExpansionPanelList.Radio(children: demoItemsRadio);

        tester.PumpWidget(new MaterialApp(home: new SingleChildScrollView(child: expansionListRadio)));

        // Initializes with all panels closed
        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));
        Finds.OneWidget(Find.Text("C"));
        Finds.Nothing(Find.Text("D"));

        tester.Tap(Find.ByKey(firstPanelKey));
        tester.PumpAndSettle();

        // The first panel is closed
        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));
        Finds.OneWidget(Find.Text("C"));
        Finds.Nothing(Find.Text("D"));

        tester.Tap(Find.ByKey(secondPanelKey));
        tester.PumpAndSettle();

        // The second panel is closed
        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));
        Finds.OneWidget(Find.Text("C"));
        Finds.Nothing(Find.Text("D"));
    }

    // Regression test for https://github.com/flutter/flutter/issues/5848.
    [Fact(DisplayName = "The AnimatedContainer and IconButton have the same height of 48px")]
    public void TheAnimatedContainerAndIconButtonHaveTheSameHeightOf48px()
    {
        using FrameworkDartTester tester = CreateTester();
        var firstPanelKey = new ValueKey<string>("firstPanelKey");

        tester.PumpWidget(new MaterialApp(home: new SingleChildScrollView(child: new SimpleExpansionPanelListTestWidget(
            firstPanelKey: firstPanelKey,
            canTapOnHeader: true))));

        // The panel is closed.
        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));

        // No padding applied to closed header.
        RenderBox boxOfContainer = tester.RenderObject<RenderBox>(Find.Ancestor(
            of: Find.ByKey(firstPanelKey),
            matching: Find.ByType<AnimatedContainer>()).First);
        RenderBox boxOfIconButton = tester.RenderObject<RenderBox>(Find.ByType<IconButton>().First);
        Assert.Equal(boxOfIconButton.Size.Height, boxOfContainer.Size.Height);
        // Header should have 48px height according to Material 2 Design spec.
        Assert.Equal(48.0, boxOfContainer.Size.Height);
    }

    [Fact(DisplayName = "The AnimatedContainer's height is at least kMinInteractiveDimension")]
    public void TheAnimatedContainerSHeightIsAtLeastKMinInteractiveDimension()
    {
        using FrameworkDartTester tester = CreateTester();
        var firstPanelKey = new ValueKey<string>("firstPanelKey");

        tester.PumpWidget(new MaterialApp(home: new SingleChildScrollView(child: new SimpleExpansionPanelListTestWidget(
            firstPanelKey: firstPanelKey,
            canTapOnHeader: true))));

        // The panel is closed
        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));

        // No padding applied to closed header
        RenderBox box = tester.RenderObject<RenderBox>(Find.Ancestor(
            of: Find.ByKey(firstPanelKey),
            matching: Find.ByType<AnimatedContainer>()).First);
        Assert.True(box.Size.Height >= WidgetConstants.MinInteractiveDimension);
    }

    [Fact(DisplayName = "ExpansionPanelList respects dividerColor")]
    public void ExpansionPanelListRespectsDividerColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color dividerColor = MaterialColors.Red;
        tester.PumpWidget(
            new MaterialApp(
                home: new SingleChildScrollView(
                    child: new SimpleExpansionPanelListTestWidget(dividerColor: dividerColor))));

        DecoratedBox decoratedBox = tester.Widget<DecoratedBox>(Find.ByType<DecoratedBox>().Last);
        var decoration = ((BoxDecoration)decoratedBox.Decoration);

        // For the last DecoratedBox, we will have a Border.top with the provided dividerColor.
        Assert.Equal(dividerColor, decoration.Border!.Top.Color);
    }

    [Fact(DisplayName = "ExpansionPanelList.radio respects DividerColor")]
    public void ExpansionPanelListRadioRespectsDividerColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color dividerColor = MaterialColors.Red;
        tester.PumpWidget(new MaterialApp(home: new SingleChildScrollView(child: ExpansionPanelList.Radio(
            dividerColor: dividerColor,
            children: [
                new ExpansionPanelRadio(
                    headerBuilder: (_, isExpanded) =>
                    {
                        return new Text(isExpanded ? "B" : "A", key: new ValueKey<string>("firstKey"));
                    },
                    body: new SizedBox(height: 100.0),
                    value: 0),
                new ExpansionPanelRadio(
                    headerBuilder: (_, isExpanded) =>
                    {
                        return new Text(isExpanded ? "D" : "C", key: new ValueKey<string>("secondKey"));
                    },
                    body: new SizedBox(height: 100.0),
                    value: 1)
            ]))));

        DecoratedBox decoratedBox = tester.Widget<DecoratedBox>(Find.ByType<DecoratedBox>().Last);
        var boxDecoration = ((BoxDecoration)decoratedBox.Decoration);

        // For the last DecoratedBox, we will have a Border.top with the provided dividerColor.
        Assert.Equal(dividerColor, boxDecoration.Border!.Top.Color);
    }

    [Fact(DisplayName = "ExpansionPanelList respects expandIconColor")]
    public void ExpansionPanelListRespectsExpandIconColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color expandIconColor = MaterialColors.Blue;
        tester.PumpWidget(new MaterialApp(home: new SingleChildScrollView(child: new ExpansionPanelList(
            expandIconColor: expandIconColor,
            children: [
                new ExpansionPanel(
                    canTapOnHeader: true,
                    body: SizedBox.Shrink(),
                    headerBuilder: (_, _) =>
                    {
                        return SizedBox.Shrink();
                    })
            ]))));

        ExpandIcon expandIcon = tester.Widget<ExpandIcon>(Find.ByType<ExpandIcon>());

        Assert.Equal(expandIconColor, expandIcon.Color);
    }

    [Fact(DisplayName = "ExpansionPanelList.radio respects expandIconColor")]
    public void ExpansionPanelListRadioRespectsExpandIconColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color expandIconColor = MaterialColors.Blue;
        tester.PumpWidget(new MaterialApp(home: new SingleChildScrollView(child: ExpansionPanelList.Radio(
            expandIconColor: expandIconColor,
            children: [
                new ExpansionPanelRadio(
                    canTapOnHeader: true,
                    body: SizedBox.Shrink(),
                    headerBuilder: (_, _) =>
                    {
                        return SizedBox.Shrink();
                    },
                    value: true)
            ]))));

        ExpandIcon expandIcon = tester.Widget<ExpandIcon>(Find.ByType<ExpandIcon>());

        Assert.Equal(expandIconColor, expandIcon.Color);
    }

    [Fact(DisplayName = "elevation is propagated properly to MergeableMaterial")]
    public void ElevationIsPropagatedProperlyToMergeableMaterial()
    {
        using FrameworkDartTester tester = CreateTester();
        double elevation = 8;

        // Test for ExpansionPanelList.
        tester.PumpWidget(
            new MaterialApp(
                home: new SingleChildScrollView(child: new SimpleExpansionPanelListTestWidget(elevation: elevation))));

        Assert.Equal(elevation, tester.Widget<MergeableMaterial>(Find.ByType<MergeableMaterial>()).Elevation);

        // Test for ExpansionPanelList.radio.
        tester.PumpWidget(new MaterialApp(home: new SingleChildScrollView(child: ExpansionPanelList.Radio(
            elevation: elevation,
            children: [
                new ExpansionPanelRadio(
                    headerBuilder: (_, isExpanded) =>
                    {
                        return new Text(isExpanded ? "B" : "A", key: new ValueKey<string>("firstKey"));
                    },
                    body: new SizedBox(height: 100.0),
                    value: 0),
                new ExpansionPanelRadio(
                    headerBuilder: (_, isExpanded) =>
                    {
                        return new Text(isExpanded ? "D" : "C", key: new ValueKey<string>("secondKey"));
                    },
                    body: new SizedBox(height: 100.0),
                    value: 1)
            ]))));

        Assert.Equal(elevation, tester.Widget<MergeableMaterial>(Find.ByType<MergeableMaterial>()).Elevation);
    }

    [DebugOnlyFact(DisplayName = "Using a value non defined value throws assertion error")]
    public void UsingAValueNonDefinedValueThrowsAssertionError()
    {
        using FrameworkDartTester tester = CreateTester();
        // It should throw an AssertionError since, 19 is not defined in kElevationToShadow.
        tester.PumpWidget(
            new MaterialApp(
                home: new SingleChildScrollView(child: new SimpleExpansionPanelListTestWidget(elevation: 19))));

        object? exception = tester.TakeException();
        Assert.IsType<AssertionError>(exception);
        Assert.Contains(
            "Invalid value for elevation. See the kElevationToShadow constant for" + " possible elevation values.",
            (((AssertionError)exception!)).ToString());
    }

    [Fact(DisplayName = "ExpansionPanel.panelColor test")]
    public void ExpansionPanelPanelColorTest()
    {
        using FrameworkDartTester tester = CreateTester();
        Color firstPanelColor = MaterialColors.Red;
        Color secondPanelColor = MaterialColors.Brown;

        tester.PumpWidget(new MaterialApp(home: new SingleChildScrollView(child: new ExpansionPanelList(
            expansionCallback: (_, _) => { },
            children: [
                new ExpansionPanel(
                    backgroundColor: firstPanelColor,
                    headerBuilder: (_, _) =>
                    {
                        return new Text("A");
                    },
                    body: new SizedBox(height: 100.0)),
                new ExpansionPanel(
                    backgroundColor: secondPanelColor,
                    headerBuilder: (_, _) =>
                    {
                        return new Text("B");
                    },
                    body: new SizedBox(height: 100.0))
            ]))));

        MergeableMaterial mergeableMaterial = tester.Widget<MergeableMaterial>(Find.ByType<MergeableMaterial>());

        Assert.Equal(firstPanelColor, (((MaterialSlice)mergeableMaterial.Children.First())).Color);
        Assert.Equal(secondPanelColor, (((MaterialSlice)mergeableMaterial.Children.Last())).Color);
    }

    [Fact(DisplayName = "ExpansionPanelRadio.backgroundColor test")]
    public void ExpansionPanelRadioBackgroundColorTest()
    {
        using FrameworkDartTester tester = CreateTester();
        Color firstPanelColor = MaterialColors.Red;
        Color secondPanelColor = MaterialColors.Brown;

        tester.PumpWidget(new MaterialApp(home: new SingleChildScrollView(child: ExpansionPanelList.Radio(children: [
            new ExpansionPanelRadio(
                backgroundColor: firstPanelColor,
                headerBuilder: (_, _) =>
                {
                    return new Text("A");
                },
                body: new SizedBox(height: 100.0),
                value: 0),
            new ExpansionPanelRadio(
                backgroundColor: secondPanelColor,
                headerBuilder: (_, _) =>
                {
                    return new Text("B");
                },
                body: new SizedBox(height: 100.0),
                value: 1)
        ]))));

        MergeableMaterial mergeableMaterial = tester.Widget<MergeableMaterial>(Find.ByType<MergeableMaterial>());

        Assert.Equal(firstPanelColor, (((MaterialSlice)mergeableMaterial.Children.First())).Color);
        Assert.Equal(secondPanelColor, (((MaterialSlice)mergeableMaterial.Children.Last())).Color);
    }

    [Fact(DisplayName = "ExpansionPanelList.materialGapSize defaults to 16.0")]
    public void ExpansionPanelListMaterialGapSizeDefaultsTo160()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new SingleChildScrollView(child: new ExpansionPanelList(children: [
            new ExpansionPanel(
                canTapOnHeader: true,
                body: SizedBox.Shrink(),
                headerBuilder: (_, _) =>
                {
                    return SizedBox.Shrink();
                })
        ]))));

        ExpansionPanelList expansionPanelList = tester.Widget<ExpansionPanelList>(Find.ByType<ExpansionPanelList>());
        Assert.Equal(16.0, expansionPanelList.MaterialGapSize);
    }

    [Fact(DisplayName = "ExpansionPanelList respects materialGapSize")]
    public void ExpansionPanelListRespectsMaterialGapSize()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildWidgetForTest(double materialGapSize = 16)
        {
            return new MaterialApp(home: new SingleChildScrollView(child: new ExpansionPanelList(
                materialGapSize: materialGapSize,
                children: [
                    new ExpansionPanel(
                        isExpanded: true,
                        canTapOnHeader: true,
                        body: SizedBox.Shrink(),
                        headerBuilder: (_, _) =>
                        {
                            return SizedBox.Shrink();
                        }),
                    new ExpansionPanel(
                        canTapOnHeader: true,
                        body: SizedBox.Shrink(),
                        headerBuilder: (_, _) =>
                        {
                            return SizedBox.Shrink();
                        })
                ])));
        }

        tester.PumpWidget(BuildWidgetForTest(materialGapSize: 0));
        tester.PumpAndSettle();
        MergeableMaterial mergeableMaterial = tester.Widget<MergeableMaterial>(Find.ByType<MergeableMaterial>());
        Assert.Equal(3, mergeableMaterial.Children.Count);
        Assert.Equal(1, mergeableMaterial.Children.OfType<MaterialGap>().Count());
        Assert.Equal(2, mergeableMaterial.Children.OfType<MaterialSlice>().Count());
        foreach (MergeableMaterialItem e in mergeableMaterial.Children)
        {
            if (e is MaterialGap)
            {
                Assert.Equal(0.0, ((MaterialGap)e).Size);
            }
        }

        tester.PumpWidget(BuildWidgetForTest(materialGapSize: 20));
        tester.PumpAndSettle();
        MergeableMaterial mergeableMaterial2 = tester.Widget<MergeableMaterial>(Find.ByType<MergeableMaterial>());
        Assert.Equal(3, mergeableMaterial2.Children.Count);
        Assert.Equal(1, mergeableMaterial2.Children.OfType<MaterialGap>().Count());
        Assert.Equal(2, mergeableMaterial2.Children.OfType<MaterialSlice>().Count());
        foreach (MergeableMaterialItem e in mergeableMaterial2.Children)
        {
            if (e is MaterialGap)
            {
                Assert.Equal(20.0, ((MaterialGap)e).Size);
            }
        }

        tester.PumpWidget(BuildWidgetForTest());
        tester.PumpAndSettle();
        MergeableMaterial mergeableMaterial3 = tester.Widget<MergeableMaterial>(Find.ByType<MergeableMaterial>());
        Assert.Equal(3, mergeableMaterial3.Children.Count);
        Assert.Equal(1, mergeableMaterial3.Children.OfType<MaterialGap>().Count());
        Assert.Equal(2, mergeableMaterial3.Children.OfType<MaterialSlice>().Count());
        foreach (MergeableMaterialItem e in mergeableMaterial3.Children)
        {
            if (e is MaterialGap)
            {
                Assert.Equal(16.0, ((MaterialGap)e).Size);
            }
        }
    }

    [Fact(DisplayName =
        "Ensure IconButton splashColor and highlightColor are correctly set when canTapOnHeader is false")]
    public void EnsureIconButtonSplashColorAndHighlightColorAreCorrectlySetWhenCanTapOnHeaderIsFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        Color expectedSplashColor = MaterialColors.Green;
        Color expectedHighlightColor = MaterialColors.Yellow;

        tester.PumpWidget(new MaterialApp(home: new SingleChildScrollView(child: new ExpansionPanelList(children: [
            new ExpansionPanel(
                headerBuilder: (_, _) =>
                {
                    return new ListTile(title: new Text("Panel 1"));
                },
                body: new ListTile(title: new Text("Content for Panel 1")),
                splashColor: expectedSplashColor,
                highlightColor: expectedHighlightColor)
        ]))));

        tester.Tap(Find.Text("Panel 1"));
        tester.PumpAndSettle();

        IconButton iconButton = tester.Widget<IconButton>(Find.ByType<IconButton>().First);
        Assert.Equal(expectedSplashColor, iconButton.SplashColor);
        Assert.Equal(expectedHighlightColor, iconButton.HighlightColor);
    }

    [Fact(DisplayName = "Ensure InkWell splashColor and highlightColor are correctly set when canTapOnHeader is true")]
    public void EnsureInkWellSplashColorAndHighlightColorAreCorrectlySetWhenCanTapOnHeaderIsTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        Color expectedSplashColor = MaterialColors.Green;
        Color expectedHighlightColor = MaterialColors.Yellow;

        tester.PumpWidget(new MaterialApp(home: new SingleChildScrollView(child: new ExpansionPanelList(children: [
            new ExpansionPanel(
                canTapOnHeader: true,
                headerBuilder: (_, _) =>
                {
                    return new Container(
                        padding: EdgeInsets.All(16),
                        alignment: Alignment.CenterLeft,
                        child: new Text("Panel 1"));
                },
                body: new ListTile(title: new Text("Content for Panel 1")),
                splashColor: expectedSplashColor,
                highlightColor: expectedHighlightColor)
        ]))));

        tester.PumpAndSettle();

        Finder inkWellFinder = Find.Descendant(
            of: Find.ByType<ExpansionPanelList>(),
            matching: Find.ByWidgetPredicate(widget => widget is InkWell inkWell && inkWell.OnTap is not null));

        InkWell inkWell = tester.Widget<InkWell>(inkWellFinder.First);
        Assert.Equal(expectedSplashColor, inkWell.SplashColor);
        Assert.Equal(expectedHighlightColor, inkWell.HighlightColor);
    }

    [Fact(DisplayName = "ExpandIcon ignores pointer/tap events when canTapOnHeader is true")]
    public void ExpandIconIgnoresPointerTapEventsWhenCanTapOnHeaderIsTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildWidget(bool canTapOnHeader = false)
        {
            return new MaterialApp(home: new SingleChildScrollView(child: new ExpansionPanelList(children: [
                new ExpansionPanel(
                    canTapOnHeader: canTapOnHeader,
                    headerBuilder: (_, _) =>
                    {
                        return new ListTile(title: new Text("Panel"));
                    },
                    body: new ListTile(title: new Text("Content for Panel")))
            ])));
        }

        tester.PumpWidget(BuildWidget());

        Finder ignorePointerFinder = Find.Descendant(
            of: Find.ByType<ExpansionPanelList>(),
            matching: Find.ByType<IgnorePointer>()).First;

        IgnorePointer ignorePointerFalse = tester.Widget<IgnorePointer>(ignorePointerFinder);
        Assert.False(ignorePointerFalse.Ignoring);

        tester.PumpWidget(BuildWidget(canTapOnHeader: true));
        tester.PumpAndSettle();

        IgnorePointer ignorePointerTrue = tester.Widget<IgnorePointer>(ignorePointerFinder);
        Assert.True(ignorePointerTrue.Ignoring);
    }

    private sealed class SimpleExpansionPanelListTestWidget : StatefulWidget
    {
        public SimpleExpansionPanelListTestWidget(
            Key? key = null,
            Key? firstPanelKey = null,
            Key? secondPanelKey = null,
            bool canTapOnHeader = false,
            EdgeInsets? expandedHeaderPadding = null,
            Color? dividerColor = null,
            double elevation = 2) : base(key: key)
        {
            FirstPanelKey = firstPanelKey;
            SecondPanelKey = secondPanelKey;
            CanTapOnHeader = canTapOnHeader;
            ExpandedHeaderPadding = expandedHeaderPadding;
            DividerColor = dividerColor;
            Elevation = elevation;
        }

        public Key? FirstPanelKey { get; }

        public Key? SecondPanelKey { get; }

        public bool CanTapOnHeader { get; }

        public Color? DividerColor { get; }

        public double Elevation { get; }

        public EdgeInsets? ExpandedHeaderPadding { get; }

        public static EdgeInsets DefaultExpandedHeaderPadding()
        {
            return new ExpansionPanelList().ExpandedHeaderPadding;
        }

        public override State<SimpleExpansionPanelListTestWidget> CreateState() =>
            new SimpleExpansionPanelListTestWidgetState();
    }

    private sealed class SimpleExpansionPanelListTestWidgetState : State<SimpleExpansionPanelListTestWidget>
    {
        public List<bool> ExtendedState { get; set; } = [false, false];

        public override Widget Build(BuildContext context)
        {
            return new ExpansionPanelList(
                expandedHeaderPadding: Widget.ExpandedHeaderPadding
                    ?? SimpleExpansionPanelListTestWidget.DefaultExpandedHeaderPadding(),
                expansionCallback: (index, _) =>
                {
                    SetState(() =>
                    {
                        ExtendedState[index] = !ExtendedState[index];
                    });
                },
                dividerColor: Widget.DividerColor,
                elevation: Widget.Elevation,
                children: [
                    new ExpansionPanel(
                        headerBuilder: (_, isExpanded) =>
                        {
                            return new Text(isExpanded ? "B" : "A", key: Widget.FirstPanelKey);
                        },
                        body: new SizedBox(height: 100.0),
                        canTapOnHeader: Widget.CanTapOnHeader,
                        isExpanded: ExtendedState[0]),
                    new ExpansionPanel(
                        headerBuilder: (_, isExpanded) =>
                        {
                            return new Text(isExpanded ? "D" : "C", key: Widget.SecondPanelKey);
                        },
                        body: new SizedBox(height: 100.0),
                        canTapOnHeader: Widget.CanTapOnHeader,
                        isExpanded: ExtendedState[1])
                ]);
        }
    }

    private sealed class ExpansionPanelListSemanticsTest : StatefulWidget
    {
        public ExpansionPanelListSemanticsTest(Key headerKey, Key? key = null) : base(key: key)
        {
            HeaderKey = headerKey;
        }

        public Key HeaderKey { get; }

        public override ExpansionPanelListSemanticsTestState CreateState() =>
            new ExpansionPanelListSemanticsTestState();
    }

    private sealed class ExpansionPanelListSemanticsTestState : State<ExpansionPanelListSemanticsTest>
    {
        public bool HeaderTapped { get; set; } = false;

        public override Widget Build(BuildContext context)
        {
            return new ListView(children: [
                new ExpansionPanelList(children: [
                    new ExpansionPanel(
                        headerBuilder: (_, _) =>
                        {
                            return new MergeSemantics(
                                key: Widget.HeaderKey,
                                child: new GestureDetector(
                                    onTap: () => HeaderTapped = true,
                                    child: Text.Rich(new TextSpan(text: "head1"))));
                        },
                        body: new Placeholder())
                ])
            ]);
        }
    }
}
