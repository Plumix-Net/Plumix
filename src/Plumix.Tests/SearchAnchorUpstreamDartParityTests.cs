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

// Dart parity source: material_ui/test/search_anchor_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class SearchAnchorUpstreamDartParityTests : UpstreamDartTestBase
{
    private static RenderEditable FindRenderEditable(FrameworkDartTester tester, int index = 0)
    {
        RenderObject root = tester.RenderObject<RenderObject>(Find.ByType<EditableText>().At(index));
        Assert.NotNull(root);

        RenderEditable renderEditable = null!;
        void RecursiveFinder(RenderObject child)
        {
            if (child is RenderEditable editable)
            {
                renderEditable = editable;
                return;
            }
            child.VisitChildren(RecursiveFinder);
        }

        root.VisitChildren(RecursiveFinder);
        Assert.NotNull(renderEditable);
        return renderEditable;
    }

    private static List<TextSelectionPoint> Globalize(IEnumerable<TextSelectionPoint> points, RenderBox box)
    {
        return points.Select<TextSelectionPoint, TextSelectionPoint>(point =>
        {
            return new TextSelectionPoint(box.LocalToGlobal(point.Point), point.Direction);
        }).ToList();
    }

    private static Offset TextOffsetToPosition(FrameworkDartTester tester, int offset, int index = 0)
    {
        RenderEditable renderEditable = FindRenderEditable(tester, index: index);
        List<TextSelectionPoint> endpoints = Globalize(
            renderEditable.GetEndpointsForSelection(TextSelection.Collapsed(offset: offset)),
            renderEditable);
        Assert.Equal(1, endpoints.Count);
        return endpoints[0].Point + new Offset(false ? 1.0 : 0.0, -2.0);
    }

    [Fact(DisplayName = "SearchBar respects controller property")]
    public void SearchBarRespectsControllerProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        string defaultText = "default text";
        var controller = new TextEditingController(text: defaultText);
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new SearchBar(controller: controller))));

        Assert.Equal(defaultText, controller.Value.Text);
        Finds.OneWidget(Find.Text(defaultText));

        string updatedText = "updated text";
        tester.EnterText(Find.ByType<SearchBar>(), updatedText);
        Assert.Equal(updatedText, controller.Value.Text);
        Finds.Nothing(Find.Text(defaultText));
        Finds.OneWidget(Find.Text(updatedText));
    }

    [Fact(DisplayName = "SearchBar respects focusNode property")]
    public void SearchBarRespectsFocusNodeProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        var node = new FocusNode();
        AddTearDown(() => node.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new SearchBar(focusNode: node))));

        Assert.False(node.HasFocus);

        node.RequestFocus();
        tester.Pump();
        Assert.True(node.HasFocus);

        node.Unfocus();
        tester.Pump();
        Assert.False(node.HasFocus);
    }

    [Fact(DisplayName = "SearchBar has correct default layout and padding LTR")]
    public void SearchBarHasCorrectDefaultLayoutAndPaddingLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: new SearchBar(
            leading: new IconButton(icon: new Icon(Icons.Search), onPressed: () => { }),
            trailing: [new IconButton(icon: new Icon(Icons.Menu), onPressed: () => { })]))));

        Rect barRect = tester.GetRect(Find.ByType<SearchBar>());
        Assert.Equal(new Size(800.0, 56.0), barRect.Size);
        Assert.Equal(Rect.FromLTRB(0.0, 272.0, 800.0, 328.0), barRect);

        Rect leadingIcon = tester.GetRect(Find.WidgetWithIcon<IconButton>(Icons.Search));
        // Default left padding is 8.0, and icon button has 8.0 padding, so in total the padding between
        // the edge of the bar and the icon of the button is 16.0, which matches the spec.
        Assert.Equal(barRect.Left + 8.0, leadingIcon.Left);

        Rect textField = tester.GetRect(Find.ByType<TextField>());
        Assert.Equal(leadingIcon.Right + 8.0, textField.Left);

        Rect trailingIcon = tester.GetRect(Find.WidgetWithIcon<IconButton>(Icons.Menu));
        Assert.Equal(textField.Right + 8.0, trailingIcon.Left);
        Assert.Equal(barRect.Right - 8.0, trailingIcon.Right);
    }

    [Fact(DisplayName = "SearchBar has correct default layout and padding - RTL")]
    public void SearchBarHasCorrectDefaultLayoutAndPaddingRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Center(child: new SearchBar(
                leading: new IconButton(icon: new Icon(Icons.Search), onPressed: () => { }),
                trailing: [new IconButton(icon: new Icon(Icons.Menu), onPressed: () => { })])))));

        Rect barRect = tester.GetRect(Find.ByType<SearchBar>());
        Assert.Equal(new Size(800.0, 56.0), barRect.Size);
        Assert.Equal(Rect.FromLTRB(0.0, 272.0, 800.0, 328.0), barRect);

        // The default padding is set to 8.0 so the distance between the icon of the button
        // and the edge of the bar is 16.0, which matches the spec.
        Rect leadingIcon = tester.GetRect(Find.WidgetWithIcon<IconButton>(Icons.Search));
        Assert.Equal(barRect.Right - 8.0, leadingIcon.Right);

        Rect textField = tester.GetRect(Find.ByType<TextField>());
        Assert.Equal(leadingIcon.Left - 8.0, textField.Right);

        Rect trailingIcon = tester.GetRect(Find.WidgetWithIcon<IconButton>(Icons.Menu));
        Assert.Equal(textField.Left - 8.0, trailingIcon.Right);
        Assert.Equal(barRect.Left + 8.0, trailingIcon.Left);
    }

    [Fact(DisplayName = "SearchBar respects hintText property")]
    public void SearchBarRespectsHintTextProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        string hintText = "hint text";
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new SearchBar(hintText: hintText))));

        Finds.OneWidget(Find.Text(hintText));
    }

    [Fact(DisplayName = "SearchBar respects leading property")]
    public void SearchBarRespectsLeadingProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        ColorScheme colorScheme = theme.ColorScheme;
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new SearchBar(leading: new IconButton(
            icon: new Icon(Icons.Search),
            onPressed: () => { })))));

        Finds.OneWidget(Find.WidgetWithIcon<IconButton>(Icons.Search));
        Color? iconColor = IconStyle(tester, Icons.Search)?.Color;
        Assert.Equal(colorScheme.OnSurface, iconColor); // Default icon color.
    }

    [Fact(DisplayName = "SearchBar respects trailing property")]
    public void SearchBarRespectsTrailingProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        ColorScheme colorScheme = theme.ColorScheme;
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new SearchBar(trailing: [
            new IconButton(icon: new Icon(Icons.Menu), onPressed: () => { })
        ]))));

        Finds.OneWidget(Find.WidgetWithIcon<IconButton>(Icons.Menu));
        Color? iconColor = IconStyle(tester, Icons.Menu)?.Color;
        Assert.Equal(colorScheme.OnSurfaceVariant, iconColor); // Default icon color.
    }

    [Fact(DisplayName = "SearchBar respects onTap property")]
    public void SearchBarRespectsOnTapProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        int tapCount = 0;
        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (_, setState) =>
        {
            return new Material.Material(child: new SearchBar(onTap: () =>
            {
                setState(() =>
                {
                    tapCount++;
                });
            }));
        })));
        Assert.Equal(0, tapCount);
        tester.Tap(Find.ByType<SearchBar>());
        Assert.Equal(1, tapCount);
        tester.Tap(Find.ByType<SearchBar>());
        Assert.Equal(2, tapCount);
    }

    [Fact(DisplayName = "SearchBar respects onChanged property")]
    public void SearchBarRespectsOnChangedProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        int changeCount = 0;
        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (_, setState) =>
        {
            return new Material.Material(child: new SearchBar(onChanged: _ =>
            {
                setState(() =>
                {
                    changeCount++;
                });
            }));
        })));

        Assert.Equal(0, changeCount);
        tester.EnterText(Find.ByType<SearchBar>(), "a");
        Assert.Equal(1, changeCount);
        tester.EnterText(Find.ByType<SearchBar>(), "b");
        Assert.Equal(2, changeCount);
    }

    [Fact(DisplayName = "SearchBar respects onSubmitted property")]
    public void SearchBarRespectsOnSubmittedProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        string submittedQuery = "";
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new SearchBar(onSubmitted: text =>
        {
            submittedQuery = text;
        }))));

        tester.EnterText(Find.ByType<SearchBar>(), "query");
        tester.TestTextInput.ReceiveAction(TextInputAction.Done);

        Assert.Equal("query", submittedQuery);
    }

    [Fact(DisplayName = "SearchBar respects constraints property")]
    public void SearchBarRespectsConstraintsProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        var constraints = new BoxConstraints(MaxWidth: 350.0, MinHeight: 80);
        tester.PumpWidget(
            new MaterialApp(
                home: new Center(child: new Material.Material(child: new SearchBar(constraints: constraints)))));

        Rect barRect = tester.GetRect(Find.ByType<SearchBar>());
        Assert.Equal(new Size(350.0, 80.0), barRect.Size);
    }

    [Fact(DisplayName = "SearchBar respects elevation property")]
    public void SearchBarRespectsElevationProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        double pressedElevation = 0.0;
        double hoveredElevation = 1.0;
        double focusedElevation = 2.0;
        double defaultElevation = 3.0;
        double? GetElevation(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Pressed))
            {
                return pressedElevation;
            }
            if (states.Contains(WidgetState.Hovered))
            {
                return hoveredElevation;
            }
            if (states.Contains(WidgetState.Focused))
            {
                return focusedElevation;
            }
            return defaultElevation;
        }

        tester.PumpWidget(
            new MaterialApp(
                home: new Center(
                    child: new Material.Material(
                        child: new SearchBar(elevation: WidgetStateProperty<double?>.ResolveWith(GetElevation))))));

        Finder searchBarMaterial = Find.Descendant(
            of: Find.ByType<SearchBar>(),
            matching: Find.ByType<Material.Material>());
        Material.Material material = tester.Widget<Material.Material>(searchBarMaterial);

        // On hovered.
        TestGesture gesture = PointGestureToSearchBar(tester);
        tester.Pump();
        material = tester.Widget<Material.Material>(searchBarMaterial);
        Assert.Equal(hoveredElevation, material.Elevation);

        // On pressed.
        gesture.Down(tester.GetCenter(Find.ByType<SearchBar>()));
        tester.PumpAndSettle();

        material = tester.Widget<Material.Material>(searchBarMaterial);
        Assert.Equal(pressedElevation, material.Elevation);

        // On focused.
        gesture.Up();
        tester.Pump();
        // Remove the pointer so we are no longer hovering.
        gesture.RemovePointer();
        tester.Pump();
        material = tester.Widget<Material.Material>(searchBarMaterial);
        Assert.Equal(focusedElevation, material.Elevation);
    }

    [Fact(DisplayName = "SearchBar respects backgroundColor property")]
    public void SearchBarRespectsBackgroundColorProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Center(
                    child: new Material.Material(
                        child: new SearchBar(backgroundColor: WidgetStateProperty<Color?>.ResolveWith(GetColor))))));

        Finder searchBarMaterial = Find.Descendant(
            of: Find.ByType<SearchBar>(),
            matching: Find.ByType<Material.Material>());
        Material.Material material = tester.Widget<Material.Material>(searchBarMaterial);

        // On hovered.
        TestGesture gesture = PointGestureToSearchBar(tester);
        tester.Pump();
        material = tester.Widget<Material.Material>(searchBarMaterial);
        Assert.Equal(HoveredColor, material.Color);

        // On pressed.
        gesture.Down(tester.GetCenter(Find.ByType<SearchBar>()));
        tester.PumpAndSettle();

        material = tester.Widget<Material.Material>(searchBarMaterial);
        Assert.Equal(PressedColor, material.Color);

        // On focused.
        gesture.Up();
        tester.Pump();
        // Remove the pointer so we are no longer hovering.
        gesture.RemovePointer();
        tester.Pump();
        material = tester.Widget<Material.Material>(searchBarMaterial);
        Assert.Equal(FocusedColor, material.Color);
    }

    [Fact(DisplayName = "SearchBar respects shadowColor property")]
    public void SearchBarRespectsShadowColorProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Center(
                    child: new Material.Material(
                        child: new SearchBar(shadowColor: WidgetStateProperty<Color?>.ResolveWith(GetColor))))));

        Finder searchBarMaterial = Find.Descendant(
            of: Find.ByType<SearchBar>(),
            matching: Find.ByType<Material.Material>());
        Material.Material material = tester.Widget<Material.Material>(searchBarMaterial);

        // On hovered.
        TestGesture gesture = PointGestureToSearchBar(tester);
        tester.Pump();
        material = tester.Widget<Material.Material>(searchBarMaterial);
        Assert.Equal(HoveredColor, material.ShadowColor);

        // On pressed.
        gesture.Down(tester.GetCenter(Find.ByType<SearchBar>()));
        tester.PumpAndSettle();

        material = tester.Widget<Material.Material>(searchBarMaterial);
        Assert.Equal(PressedColor, material.ShadowColor);

        // On focused.
        gesture.Up();
        tester.Pump();
        // Remove the pointer so we are no longer hovering.
        gesture.RemovePointer();
        tester.Pump();
        material = tester.Widget<Material.Material>(searchBarMaterial);
        Assert.Equal(FocusedColor, material.ShadowColor);
    }

    [Fact(DisplayName = "SearchBar respects surfaceTintColor property")]
    public void SearchBarRespectsSurfaceTintColorProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Center(
                    child: new Material.Material(
                        child: new SearchBar(surfaceTintColor: WidgetStateProperty<Color?>.ResolveWith(GetColor))))));

        Finder searchBarMaterial = Find.Descendant(
            of: Find.ByType<SearchBar>(),
            matching: Find.ByType<Material.Material>());
        Material.Material material = tester.Widget<Material.Material>(searchBarMaterial);

        // On hovered.
        TestGesture gesture = PointGestureToSearchBar(tester);
        tester.Pump();
        material = tester.Widget<Material.Material>(searchBarMaterial);
        Assert.Equal(HoveredColor, material.SurfaceTintColor);

        // On pressed.
        gesture.Down(tester.GetCenter(Find.ByType<SearchBar>()));
        tester.PumpAndSettle();

        material = tester.Widget<Material.Material>(searchBarMaterial);
        Assert.Equal(PressedColor, material.SurfaceTintColor);

        // On focused.
        gesture.Up();
        tester.Pump();
        // Remove the pointer so we are no longer hovering.
        gesture.RemovePointer();
        tester.Pump();
        material = tester.Widget<Material.Material>(searchBarMaterial);
        Assert.Equal(FocusedColor, material.SurfaceTintColor);
    }

    [Fact(DisplayName = "SearchBar respects overlayColor property")]
    public void SearchBarRespectsOverlayColorProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Center(child: new Material.Material(child: new SearchBar(
            focusNode: focusNode,
            overlayColor: WidgetStateProperty<Color?>.ResolveWith(GetColor))))));

        RenderObject inkFeatures = tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);

        // On hovered.
        TestGesture gesture = PointGestureToSearchBar(tester);
        tester.PumpAndSettle();
        PaintAssert.Paints(inkFeatures, PaintPattern.Paints.Rect(color: HoveredColor.WithOpacity(1.0)));

        // On pressed.
        tester.PumpAndSettle();
        gesture.Down(tester.GetCenter(Find.ByType<SearchBar>()));
        tester.PumpAndSettle();
        inkFeatures = tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);
        PaintAssert.Paints(
            inkFeatures,
            PaintPattern.Paints
                .Rect()
                .Rect(color: PressedColor.WithOpacity(1.0)));

        // On focused.
        tester.PumpAndSettle();
        gesture.Up();
        tester.PumpAndSettle();
        // Remove the pointer so we are no longer hovering.
        gesture.RemovePointer();
        tester.Pump();
        inkFeatures = tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);
        PaintAssert.Paints(
            inkFeatures,
            PaintPattern.Paints
                .Rect()
                .Rect(color: FocusedColor.WithOpacity(1.0)));
    }

    [Fact(DisplayName = "SearchBar respects side and shape properties")]
    public void SearchBarRespectsSideAndShapeProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var pressedSide = new BorderSide(width: 2.0);
        var hoveredSide = new BorderSide(width: 3.0);
        var focusedSide = new BorderSide(width: 4.0);
        var defaultSide = new BorderSide(width: 5.0);

        OutlinedBorder pressedShape = new RoundedRectangleBorder();
        OutlinedBorder hoveredShape = new ContinuousRectangleBorder();
        OutlinedBorder focusedShape = new CircleBorder();
        OutlinedBorder defaultShape = new StadiumBorder();
        BorderSide? GetSide(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Pressed))
            {
                return pressedSide;
            }
            if (states.Contains(WidgetState.Hovered))
            {
                return hoveredSide;
            }
            if (states.Contains(WidgetState.Focused))
            {
                return focusedSide;
            }
            return defaultSide;
        }

        OutlinedBorder GetShape(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Pressed))
            {
                return pressedShape;
            }
            if (states.Contains(WidgetState.Hovered))
            {
                return hoveredShape;
            }
            if (states.Contains(WidgetState.Focused))
            {
                return focusedShape;
            }
            return defaultShape;
        }

        tester.PumpWidget(new MaterialApp(home: new Center(child: new Material.Material(child: new SearchBar(
            side: WidgetStateProperty<BorderSide?>.ResolveWith(GetSide),
            shape: WidgetStateProperty<OutlinedBorder?>.ResolveWith(GetShape))))));

        Finder searchBarMaterial = Find.Descendant(
            of: Find.ByType<SearchBar>(),
            matching: Find.ByType<Material.Material>());
        Material.Material material = tester.Widget<Material.Material>(searchBarMaterial);

        // On hovered.
        TestGesture gesture = PointGestureToSearchBar(tester);
        tester.Pump();
        material = tester.Widget<Material.Material>(searchBarMaterial);
        Assert.Equal(hoveredShape.CopyWith(side: hoveredSide), material.Shape);

        // On pressed.
        gesture.Down(tester.GetCenter(Find.ByType<SearchBar>()));
        tester.PumpAndSettle();

        material = tester.Widget<Material.Material>(searchBarMaterial);
        Assert.Equal(pressedShape.CopyWith(side: pressedSide), material.Shape);

        // On focused.
        gesture.Up();
        tester.Pump();
        // Remove the pointer so we are no longer hovering.
        gesture.RemovePointer();
        tester.Pump();
        material = tester.Widget<Material.Material>(searchBarMaterial);
        Assert.Equal(focusedShape.CopyWith(side: focusedSide), material.Shape);
    }

    [Fact(DisplayName = "SearchBar respects padding property")]
    public void SearchBarRespectsPaddingProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: new Material.Material(child: new SearchBar(
            leading: new Icon(Icons.Search),
            padding: new WidgetStatePropertyAll<EdgeInsetsGeometry?>(EdgeInsets.All(16.0)),
            trailing: [new Icon(Icons.Menu)])))));

        Rect barRect = tester.GetRect(Find.ByType<SearchBar>());
        Rect leadingRect = tester.GetRect(Find.ByIcon(Icons.Search));
        Rect textFieldRect = tester.GetRect(Find.ByType<TextField>());
        Rect trailingRect = tester.GetRect(Find.ByIcon(Icons.Menu));

        Assert.Equal(leadingRect.Left - 16.0, barRect.Left);
        Assert.Equal(textFieldRect.Left - 16.0, leadingRect.Right);
        Assert.Equal(trailingRect.Left - 16.0, textFieldRect.Right);
        Assert.Equal(barRect.Right - 16.0, trailingRect.Right);
    }

    [Fact(DisplayName = "SearchBar respects hintStyle property")]
    public void SearchBarRespectsHintStyleProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: new Material.Material(child: new SearchBar(
            hintText: "hint text",
            hintStyle: WidgetStateProperty<TextStyle?>.ResolveWith(GetTextStyle))))));

        // On hovered.
        TestGesture gesture = PointGestureToSearchBar(tester);
        tester.Pump();
        Text helperText = tester.Widget<Text>(Find.Text("hint text"));
        Assert.Equal(HoveredColor, helperText.Style?.Color);

        // On pressed.
        gesture.Down(tester.GetCenter(Find.ByType<SearchBar>()));
        tester.PumpAndSettle();
        helperText = tester.Widget<Text>(Find.Text("hint text"));
        Assert.Equal(PressedColor, helperText.Style?.Color);

        // On focused.
        gesture.Up();
        tester.Pump();
        // Remove the pointer so we are no longer hovering.
        gesture.RemovePointer();
        tester.Pump();
        helperText = tester.Widget<Text>(Find.Text("hint text"));
        Assert.Equal(FocusedColor, helperText.Style?.Color);
    }

    [Fact(DisplayName = "SearchBar respects textStyle property")]
    public void SearchBarRespectsTextStyleProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new TextEditingController(text: "input text");
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Center(child: new Material.Material(child: new SearchBar(
            controller: controller,
            textStyle: WidgetStateProperty<TextStyle?>.ResolveWith(GetTextStyle))))));

        // On hovered.
        TestGesture gesture = PointGestureToSearchBar(tester);
        tester.Pump();
        EditableText inputText = tester.Widget<EditableText>(Find.Text("input text"));
        Assert.Equal(HoveredColor, inputText.Style.Color);

        // On pressed.
        gesture.Down(tester.GetCenter(Find.ByType<SearchBar>()));
        tester.PumpAndSettle();
        inputText = tester.Widget<EditableText>(Find.Text("input text"));
        Assert.Equal(PressedColor, inputText.Style.Color);

        // On focused.
        gesture.Up();
        tester.Pump();
        // Remove the pointer so we are no longer hovering.
        gesture.RemovePointer();
        tester.Pump();
        inputText = tester.Widget<EditableText>(Find.Text("input text"));
        Assert.Equal(FocusedColor, inputText.Style.Color);
    }

    [Fact(DisplayName = "SearchBar respects textCapitalization property")]
    public void SearchBarRespectsTextCapitalizationProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildSearchBar(TextCapitalization textCapitalization)
        {
            return new MaterialApp(
                home: new Center(
                    child: new Material.Material(child: new SearchBar(textCapitalization: textCapitalization))));
        }

        tester.PumpWidget(BuildSearchBar(TextCapitalization.Characters));
        tester.Pump();
        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(TextCapitalization.Characters, textField.TextCapitalization);

        tester.PumpWidget(BuildSearchBar(TextCapitalization.Sentences));
        tester.Pump();
        textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(TextCapitalization.Sentences, textField.TextCapitalization);

        tester.PumpWidget(BuildSearchBar(TextCapitalization.Words));
        tester.Pump();
        textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(TextCapitalization.Words, textField.TextCapitalization);

        tester.PumpWidget(BuildSearchBar(TextCapitalization.None));
        tester.Pump();
        textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(TextCapitalization.None, textField.TextCapitalization);
    }

    [Fact(DisplayName = "SearchAnchor respects textCapitalization property")]
    public void SearchAnchorRespectsTextCapitalizationProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildSearchAnchor(TextCapitalization textCapitalization)
        {
            return new MaterialApp(home: new Center(child: new Material.Material(child: new SearchAnchor(
                textCapitalization: textCapitalization,
                builder: (_, controller) =>
                {
                    return new IconButton(
                        icon: new Icon(Icons.AcUnit),
                        onPressed: () =>
                        {
                            controller.OpenView();
                        });
                },
                suggestionsBuilder: (_, _) =>
                {
                    return new([]);
                }))));
        }

        tester.PumpWidget(BuildSearchAnchor(TextCapitalization.Characters));
        tester.Pump();
        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.AcUnit));
        tester.PumpAndSettle();
        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(TextCapitalization.Characters, textField.TextCapitalization);
        tester.Tap(Find.ByKey(StandardComponentType.BackButton.Key()));
        tester.Pump();

        tester.PumpWidget(BuildSearchAnchor(TextCapitalization.None));
        tester.Pump();
        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.AcUnit));
        tester.PumpAndSettle();
        textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(TextCapitalization.None, textField.TextCapitalization);
    }

    [Fact(DisplayName = "SearchAnchor respects viewOnChanged and viewOnSubmitted properties")]
    public void SearchAnchorRespectsViewOnChangedAndViewOnSubmittedProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new SearchController();
        AddTearDown(() => controller.Dispose());
        int onChangedCalled = 0;
        int onSubmittedCalled = 0;
        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (_, setState) =>
        {
            return new Center(child: new Material.Material(child: new SearchAnchor(
                searchController: controller,
                viewOnChanged: _ =>
                {
                    setState(() =>
                    {
                        onChangedCalled = onChangedCalled + 1;
                    });
                },
                viewOnSubmitted: value =>
                {
                    setState(() =>
                    {
                        onSubmittedCalled = onSubmittedCalled + 1;
                    });
                    controller.CloseView(value);
                },
                builder: (_, controller) =>
                {
                    return new SearchBar(onTap: () =>
                    {
                        if (!controller.IsOpen)
                        {
                            controller.OpenView();
                        }
                    });
                },
                suggestionsBuilder: (_, _) =>
                {
                    return new([]);
                })));
        })));
        tester.Tap(Find.ByType<SearchBar>()); // Open search view.
        tester.PumpAndSettle();
        Assert.True(controller.IsOpen);

        Finder barOnView = Find.Descendant(of: FindViewContent(), matching: Find.ByType<TextField>());
        tester.EnterText(barOnView, "a");
        Assert.Equal(1, onChangedCalled);
        tester.EnterText(barOnView, "abc");
        Assert.Equal(2, onChangedCalled);

        tester.TestTextInput.ReceiveAction(TextInputAction.Done);
        Assert.Equal(1, onSubmittedCalled);
        Assert.False(controller.IsOpen);
    }

    [Fact(DisplayName = "SearchAnchor.bar respects textCapitalization property")]
    public void SearchAnchorBarRespectsTextCapitalizationProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildSearchAnchor(TextCapitalization textCapitalization)
        {
            return new MaterialApp(home: new Center(child: new Material.Material(child: SearchAnchor.Bar(
                textCapitalization: textCapitalization,
                suggestionsBuilder: (_, _) =>
                {
                    return new([]);
                }))));
        }

        tester.PumpWidget(BuildSearchAnchor(TextCapitalization.Characters));
        tester.Pump();
        tester.Tap(Find.ByType<SearchBar>()); // Open search view.
        tester.PumpAndSettle();
        Finder textFieldFinder = Find.Descendant(of: FindViewContent(), matching: Find.ByType<TextField>());
        TextField textFieldInView = tester.Widget<TextField>(textFieldFinder);
        Assert.Equal(TextCapitalization.Characters, textFieldInView.TextCapitalization);
        // Close search view.
        tester.Tap(Find.ByKey(StandardComponentType.BackButton.Key()));
        tester.PumpAndSettle();
        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(TextCapitalization.Characters, textField.TextCapitalization);
    }

    [Fact(DisplayName = "SearchAnchor.bar respects onChanged and onSubmitted properties")]
    public void SearchAnchorBarRespectsOnChangedAndOnSubmittedProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new SearchController();
        AddTearDown(() => controller.Dispose());
        int onChangedCalled = 0;
        int onSubmittedCalled = 0;
        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (_, setState) =>
        {
            return new Center(child: new Material.Material(child: SearchAnchor.Bar(
                searchController: controller,
                onSubmitted: value =>
                {
                    setState(() =>
                    {
                        onSubmittedCalled = onSubmittedCalled + 1;
                    });
                    controller.CloseView(value);
                },
                onChanged: _ =>
                {
                    setState(() =>
                    {
                        onChangedCalled = onChangedCalled + 1;
                    });
                },
                suggestionsBuilder: (_, _) =>
                {
                    return new([]);
                })));
        })));
        tester.Tap(Find.ByType<SearchBar>()); // Open search view.
        tester.PumpAndSettle();
        Assert.True(controller.IsOpen);

        Finder barOnView = Find.Descendant(of: FindViewContent(), matching: Find.ByType<TextField>());
        tester.EnterText(barOnView, "a");
        Assert.Equal(1, onChangedCalled);
        tester.EnterText(barOnView, "abc");
        Assert.Equal(2, onChangedCalled);

        tester.TestTextInput.ReceiveAction(TextInputAction.Done);
        Assert.Equal(1, onSubmittedCalled);
        Assert.False(controller.IsOpen);
    }

    [Fact(DisplayName = "hintStyle can override textStyle for hintText")]
    public void HintStyleCanOverrideTextStyleForHintText()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: new Material.Material(child: new SearchBar(
            hintText: "hint text",
            hintStyle: WidgetStateProperty<TextStyle?>.ResolveWith(GetTextStyle),
            textStyle: new WidgetStatePropertyAll<TextStyle?>(new TextStyle(Color: MaterialColors.Pink)))))));

        // On hovered.
        TestGesture gesture = PointGestureToSearchBar(tester);
        tester.Pump();
        Text helperText = tester.Widget<Text>(Find.Text("hint text"));
        Assert.Equal(HoveredColor, helperText.Style?.Color);

        // On pressed.
        gesture.Down(tester.GetCenter(Find.ByType<SearchBar>()));
        tester.PumpAndSettle();
        helperText = tester.Widget<Text>(Find.Text("hint text"));
        Assert.Equal(PressedColor, helperText.Style?.Color);

        // On focused.
        gesture.Up();
        tester.Pump();
        // Remove the pointer so we are no longer hovering.
        gesture.RemovePointer();
        tester.Pump();
        helperText = tester.Widget<Text>(Find.Text("hint text"));
        Assert.Equal(FocusedColor, helperText.Style?.Color);
    }

    [Fact(DisplayName = "The search view default size on different platforms")]
    public void TheSearchViewDefaultSizeOnDifferentPlatforms()
    {
        using FrameworkDartTester tester = CreateTester();
        // The search view should be is full-screen on mobile platforms,
        // and have a size of (360, 2/3 screen height) on other platforms
        Widget BuildSearchAnchor(TargetPlatform platform)
        {
            return new MaterialApp(
                theme: new ThemeData(platform: platform),
                home: new Scaffold(body: new SafeArea(child: new Material.Material(child: new Align(
                    alignment: Alignment.TopLeft,
                    child: new SearchAnchor(
                        builder: (_, _) =>
                        {
                            return new Icon(Icons.Search);
                        },
                        suggestionsBuilder: (_, _) =>
                        {
                            return new([]);
                        }))))));
        }

        foreach (var platform in ((TargetPlatform[])[
            TargetPlatform.IOS,
            TargetPlatform.Android,
            TargetPlatform.Fuchsia
        ]))
        {
            tester.PumpWidget(new Container());
            tester.PumpWidget(BuildSearchAnchor(platform));
            tester.Tap(Find.ByIcon(Icons.Search));
            tester.PumpAndSettle();
            Size size = tester.GetSize(Find.Descendant(
                of: FindViewContent(),
                matching: Find.ByType<ConstrainedBox>()).First);
            Assert.Equal(800.0, size.Width);
            Assert.Equal(600.0, size.Height);
        }

        foreach (var platform in ((TargetPlatform[])[TargetPlatform.Linux, TargetPlatform.Windows]))
        {
            tester.PumpWidget(new Container());
            tester.PumpWidget(BuildSearchAnchor(platform));
            tester.Tap(Find.ByIcon(Icons.Search));
            tester.PumpAndSettle();
            Size size = tester.GetSize(Find.Descendant(
                of: FindViewContent(),
                matching: Find.ByType<ConstrainedBox>()).First);
            Assert.Equal(360.0, size.Width);
            Assert.Equal(400.0, size.Height);
        }
    }

    [Fact(DisplayName = "SearchAnchor respects isFullScreen property")]
    public void SearchAnchorRespectsIsFullScreenProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildSearchAnchor(TargetPlatform platform)
        {
            return new MaterialApp(
                theme: new ThemeData(platform: platform),
                home: new Scaffold(body: new SafeArea(child: new Material.Material(child: new Align(
                    alignment: Alignment.TopLeft,
                    child: new SearchAnchor(
                        isFullScreen: true,
                        builder: (_, _) =>
                        {
                            return new Icon(Icons.Search);
                        },
                        suggestionsBuilder: (_, _) =>
                        {
                            return new([]);
                        }))))));
        }

        foreach (var platform in ((TargetPlatform[])[TargetPlatform.Linux, TargetPlatform.Windows]))
        {
            tester.PumpWidget(new Container());
            tester.PumpWidget(BuildSearchAnchor(platform));
            tester.Tap(Find.ByIcon(Icons.Search));
            tester.PumpAndSettle();
            Size size = tester.GetSize(Find.Descendant(
                of: FindViewContent(),
                matching: Find.ByType<ConstrainedBox>()).First);
            Assert.Equal(800.0, size.Width);
            Assert.Equal(600.0, size.Height);
        }
    }

    [Fact(DisplayName = "SearchAnchor respects controller property")]
    public void SearchAnchorRespectsControllerProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        string defaultText = "initial text";
        var controller = new SearchController();
        AddTearDown(() => controller.Dispose());
        controller.Text = defaultText;

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new SearchAnchor(
            searchController: controller,
            builder: (_, controller) =>
            {
                return new IconButton(
                    icon: new Icon(Icons.Search),
                    onPressed: () =>
                    {
                        controller.OpenView();
                    });
            },
            suggestionsBuilder: (_, _) =>
            {
                return new([]);
            }))));

        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.Search));
        tester.PumpAndSettle();
        Assert.Equal(defaultText, controller.Value.Text);
        Finds.OneWidget(Find.Text(defaultText));

        string updatedText = "updated text";
        tester.EnterText(Find.ByType<SearchBar>(), updatedText);
        Assert.Equal(updatedText, controller.Value.Text);
        Finds.Nothing(Find.Text(defaultText));
        Finds.OneWidget(Find.Text(updatedText));
    }

    [Fact(DisplayName = "SearchAnchor attaches and detaches controllers property")]
    public void SearchAnchorAttachesAndDetachesControllersProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget Builder(BuildContext context, SearchController controller)
        {
            return new Icon(Icons.Search);
        }

        ValueTask<IReadOnlyList<Widget>> SuggestionsBuilder(BuildContext context, SearchController controller)
        {
            return new([]);
        }

        var controller1 = new SearchController();
        AddTearDown(() => controller1.Dispose());

        Assert.False(controller1.IsAttached);

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new SearchAnchor(
            searchController: controller1,
            builder: Builder,
            suggestionsBuilder: SuggestionsBuilder))));

        Assert.True(controller1.IsAttached);

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new SearchAnchor(
            builder: Builder,
            suggestionsBuilder: SuggestionsBuilder))));

        Assert.False(controller1.IsAttached);

        var controller2 = new SearchController();
        AddTearDown(() => controller2.Dispose());

        Assert.False(controller2.IsAttached);

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new SearchAnchor(
            searchController: controller2,
            builder: Builder,
            suggestionsBuilder: SuggestionsBuilder))));

        Assert.False(controller1.IsAttached);
        Assert.True(controller2.IsAttached);

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new SearchAnchor(
            builder: Builder,
            suggestionsBuilder: SuggestionsBuilder))));

        Assert.False(controller1.IsAttached);
        Assert.False(controller2.IsAttached);
    }

    [Fact(DisplayName = "SearchAnchor respects viewBuilder property")]
    public void SearchAnchorRespectsViewBuilderProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildAnchor(ViewBuilder? viewBuilder = null)
        {
            return new MaterialApp(home: new Material.Material(child: new SearchAnchor(
                viewBuilder: viewBuilder,
                builder: (_, controller) =>
                {
                    return new IconButton(
                        icon: new Icon(Icons.Search),
                        onPressed: () =>
                        {
                            controller.OpenView();
                        });
                },
                suggestionsBuilder: (_, _) =>
                {
                    return new([]);
                })));
        }

        tester.PumpWidget(BuildAnchor());
        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.Search));
        tester.PumpAndSettle();
        // Default is a ListView.
        Finds.OneWidget(Find.ByType<ListView>());

        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildAnchor(viewBuilder: suggestions => GridView.Count(
            crossAxisCount: 5,
            children: suggestions.ToList())));
        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.Search));
        tester.PumpAndSettle();
        Finds.Nothing(Find.ByType<ListView>());
        Finds.OneWidget(Find.ByType<GridView>());
    }

    [Fact(DisplayName = "SearchAnchor.bar respects viewBuilder property")]
    public void SearchAnchorBarRespectsViewBuilderProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildAnchor(ViewBuilder? viewBuilder = null)
        {
            return new MaterialApp(home: new Material.Material(child: SearchAnchor.Bar(
                viewBuilder: viewBuilder,
                suggestionsBuilder: (_, _) =>
                {
                    return new([]);
                })));
        }

        tester.PumpWidget(BuildAnchor());
        tester.Tap(Find.ByIcon(Icons.Search));
        tester.PumpAndSettle();
        // Default is a ListView.
        Finds.OneWidget(Find.ByType<ListView>());

        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildAnchor(viewBuilder: suggestions => GridView.Count(
            crossAxisCount: 5,
            children: suggestions.ToList())));
        tester.Tap(Find.ByIcon(Icons.Search));
        tester.PumpAndSettle();
        Finds.Nothing(Find.ByType<ListView>());
        Finds.OneWidget(Find.ByType<GridView>());
    }

    [Fact(DisplayName = "SearchAnchor respects viewLeading property")]
    public void SearchAnchorRespectsViewLeadingProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildAnchor(Widget? viewLeading = null)
        {
            return new MaterialApp(home: new Material.Material(child: new SearchAnchor(
                viewLeading: viewLeading,
                builder: (_, controller) =>
                {
                    return new IconButton(
                        icon: new Icon(Icons.Search),
                        onPressed: () =>
                        {
                            controller.OpenView();
                        });
                },
                suggestionsBuilder: (_, _) =>
                {
                    return new([]);
                })));
        }

        tester.PumpWidget(BuildAnchor());
        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.Search));
        tester.PumpAndSettle();
        // Default is a icon button with arrow_back.
        Finds.OneWidget(Find.ByKey(StandardComponentType.BackButton.Key()));

        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildAnchor(viewLeading: new Icon(Icons.History)));
        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.Search));
        tester.PumpAndSettle();
        Finds.Nothing(Find.ByKey(StandardComponentType.BackButton.Key()));
        Finds.OneWidget(Find.ByIcon(Icons.History));
    }

    [Fact(DisplayName = "SearchAnchor respects viewTrailing property")]
    public void SearchAnchorRespectsViewTrailingProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildAnchor(IReadOnlyList<Widget>? viewTrailing = null)
        {
            return new MaterialApp(home: new Material.Material(child: new SearchAnchor(
                viewTrailing: viewTrailing,
                builder: (_, controller) =>
                {
                    return new IconButton(
                        icon: new Icon(Icons.Search),
                        onPressed: () =>
                        {
                            controller.OpenView();
                        });
                },
                suggestionsBuilder: (_, _) =>
                {
                    return new([]);
                })));
        }

        tester.PumpWidget(BuildAnchor());
        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.Search));
        tester.PumpAndSettle();
        // Default is a icon button with close icon when input is not empty.
        tester.EnterText(FindTextField(), "a");
        tester.Pump();
        Finds.OneWidget(Find.WidgetWithIcon<IconButton>(Icons.Close));

        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildAnchor(viewTrailing: [new Icon(Icons.History)]));
        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.Search));
        tester.PumpAndSettle();
        Finds.Nothing(Find.ByIcon(Icons.Close));
        Finds.OneWidget(Find.ByIcon(Icons.History));
    }

    [Fact(DisplayName = "SearchAnchor respects viewHintText property")]
    public void SearchAnchorRespectsViewHintTextProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new SearchAnchor(
            viewHintText: "hint text",
            builder: (_, controller) =>
            {
                return new IconButton(
                    icon: new Icon(Icons.Search),
                    onPressed: () =>
                    {
                        controller.OpenView();
                    });
            },
            suggestionsBuilder: (_, _) =>
            {
                return new([]);
            }))));
        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.Search));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("hint text"));
    }

    [Fact(DisplayName = "SearchAnchor respects viewBackgroundColor property")]
    public void SearchAnchorRespectsViewBackgroundColorProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new SearchAnchor(
            viewBackgroundColor: MaterialColors.Purple,
            builder: (_, controller) =>
            {
                return new IconButton(
                    icon: new Icon(Icons.Search),
                    onPressed: () =>
                    {
                        controller.OpenView();
                    });
            },
            suggestionsBuilder: (_, _) =>
            {
                return new([]);
            }))));

        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.Search));
        tester.PumpAndSettle();
        Assert.Equal(MaterialColors.Purple, GetSearchViewMaterial(tester).Color);
    }

    [Fact(DisplayName = "SearchAnchor respects viewElevation property")]
    public void SearchAnchorRespectsViewElevationProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new SearchAnchor(
            viewElevation: 3.0,
            builder: (_, controller) =>
            {
                return new IconButton(
                    icon: new Icon(Icons.Search),
                    onPressed: () =>
                    {
                        controller.OpenView();
                    });
            },
            suggestionsBuilder: (_, _) =>
            {
                return new([]);
            }))));

        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.Search));
        tester.PumpAndSettle();
        Assert.Equal(3.0, GetSearchViewMaterial(tester).Elevation);
    }

    [Fact(DisplayName = "SearchAnchor respects viewSurfaceTint property")]
    public void SearchAnchorRespectsViewSurfaceTintProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new SearchAnchor(
            viewSurfaceTintColor: MaterialColors.Purple,
            builder: (_, controller) =>
            {
                return new IconButton(
                    icon: new Icon(Icons.Search),
                    onPressed: () =>
                    {
                        controller.OpenView();
                    });
            },
            suggestionsBuilder: (_, _) =>
            {
                return new([]);
            }))));

        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.Search));
        tester.PumpAndSettle();
        Assert.Equal(MaterialColors.Purple, GetSearchViewMaterial(tester).SurfaceTintColor);
    }

    [Fact(DisplayName = "SearchAnchor respects viewSide property")]
    public void SearchAnchorRespectsViewSideProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        var side = new BorderSide(color: MaterialColors.Purple, width: 5.0);
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new SearchAnchor(
            isFullScreen: false,
            viewSide: side,
            builder: (_, controller) =>
            {
                return new IconButton(
                    icon: new Icon(Icons.Search),
                    onPressed: () =>
                    {
                        controller.OpenView();
                    });
            },
            suggestionsBuilder: (_, _) =>
            {
                return new([]);
            }))));

        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.Search));
        tester.PumpAndSettle();
        Assert.Equal(
            new RoundedRectangleBorder(side: side, borderRadius: BorderRadius.All(Radius.Circular(28.0))),
            GetSearchViewMaterial(tester).Shape);
    }

    [Fact(DisplayName = "SearchAnchor respects viewShape property")]
    public void SearchAnchorRespectsViewShapeProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        var side = new BorderSide(color: MaterialColors.Purple, width: 5.0);
        OutlinedBorder shape = new StadiumBorder(side: side);

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new SearchAnchor(
            isFullScreen: false,
            viewShape: shape,
            builder: (_, controller) =>
            {
                return new IconButton(
                    icon: new Icon(Icons.Search),
                    onPressed: () =>
                    {
                        controller.OpenView();
                    });
            },
            suggestionsBuilder: (_, _) =>
            {
                return new([]);
            }))));

        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.Search));
        tester.PumpAndSettle();
        Assert.Equal(shape, GetSearchViewMaterial(tester).Shape);
    }

    [Fact(DisplayName = "SearchAnchor respects headerTextStyle property")]
    public void SearchAnchorRespectsHeaderTextStyleProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new SearchAnchor(
            headerTextStyle: Theme.TextTheme.BodyLarge?.CopyWith(color: MaterialColors.Red),
            builder: (_, controller) =>
            {
                return new IconButton(
                    icon: new Icon(Icons.Search),
                    onPressed: () =>
                    {
                        controller.OpenView();
                    });
            },
            suggestionsBuilder: (_, _) =>
            {
                return new([]);
            }))));

        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.Search));
        tester.PumpAndSettle();
        tester.EnterText(Find.ByType<SearchBar>(), "input text");
        tester.PumpAndSettle();

        EditableText inputText = tester.Widget<EditableText>(Find.Text("input text"));
        Assert.Equal(MaterialColors.Red, inputText.Style.Color);
    }

    [Fact(DisplayName = "SearchAnchor respects headerHintStyle property")]
    public void SearchAnchorRespectsHeaderHintStyleProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new SearchAnchor(
            viewHintText: "hint text",
            headerHintStyle: Theme.TextTheme.BodyLarge?.CopyWith(color: MaterialColors.Orange),
            builder: (_, controller) =>
            {
                return new IconButton(
                    icon: new Icon(Icons.Search),
                    onPressed: () =>
                    {
                        controller.OpenView();
                    });
            },
            suggestionsBuilder: (_, _) =>
            {
                return new([]);
            }))));

        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.Search));
        tester.PumpAndSettle();

        Text inputText = tester.Widget<Text>(Find.Text("hint text"));
        Assert.Equal(MaterialColors.Orange, inputText.Style?.Color);
    }

    [Fact(DisplayName = "SearchAnchor respects viewPadding property")]
    public void SearchAnchorRespectsViewPaddingProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new SearchAnchor(
            isFullScreen: false,
            viewPadding: EdgeInsets.All(16.0),
            builder: (_, controller) =>
            {
                return new IconButton(
                    icon: new Icon(Icons.Search),
                    onPressed: () =>
                    {
                        controller.OpenView();
                    });
            },
            suggestionsBuilder: (_, _) =>
            {
                return new([]);
            }))));

        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.Search));
        tester.PumpAndSettle();

        Padding padding = tester.Widget<Padding>(Find.Descendant(
            of: FindViewContent(),
            matching: Find.ByType<Padding>()).First);
        Assert.Equal(EdgeInsets.All(16.0), padding.Insets);
    }

    [Fact(DisplayName = "SearchAnchor ignores viewPadding property if full screen")]
    public void SearchAnchorIgnoresViewPaddingPropertyIfFullScreen()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new SearchAnchor(
            isFullScreen: true,
            viewPadding: EdgeInsets.All(16.0),
            builder: (_, controller) =>
            {
                return new IconButton(
                    icon: new Icon(Icons.Search),
                    onPressed: () =>
                    {
                        controller.OpenView();
                    });
            },
            suggestionsBuilder: (_, _) =>
            {
                return new([]);
            }))));

        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.Search));
        tester.PumpAndSettle();

        Padding padding = tester.Widget<Padding>(Find.Descendant(
            of: FindViewContent(),
            matching: Find.ByType<Padding>()).First);
        Assert.Equal(EdgeInsets.Zero, padding.Insets);
    }

    [Fact(DisplayName = "SearchAnchor respects shrinkWrap property")]
    public void SearchAnchorRespectsShrinkWrapProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new SearchAnchor(
            isFullScreen: false,
            shrinkWrap: true,
            viewConstraints: BoxConstraints.Unbounded,
            builder: (_, controller) =>
            {
                return new IconButton(
                    icon: new Icon(Icons.Search),
                    onPressed: () =>
                    {
                        controller.OpenView();
                    });
            },
            suggestionsBuilder: (_, controller) =>
            {
                return new(Enumerable.Range(0, controller.Text.Length)
                    .Select<int, Widget>(index => new ListTile(title: new Text($"Item {index}")))
                    .ToList());
            }))));

        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.Search));
        tester.PumpAndSettle();

        Finder findDivider = Find.Descendant(of: FindViewContent(), matching: Find.ByType<Divider>());

        // Divider should not be shown if there are no suggestions
        Finds.Nothing(findDivider);

        Finder findMaterial = Find.Descendant(
            of: FindViewContent(),
            matching: Find.ByType<Material.Material>()).First;
        Rect materialRectWithoutSuggestions = tester.GetRect(findMaterial);
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 800.0, 56.0), materialRectWithoutSuggestions);

        tester.EnterText(Find.ByType<SearchBar>(), "a");
        tester.PumpAndSettle();

        Finds.OneWidget(findDivider);

        Rect materialRectWithSuggestions = tester.GetRect(findMaterial);
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 800.0, 113.0), materialRectWithSuggestions);
    }

    [Fact(DisplayName = "SearchAnchor respects dividerColor property")]
    public void SearchAnchorRespectsDividerColorProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new SearchAnchor(
            dividerColor: MaterialColors.Red,
            builder: (_, controller) =>
            {
                return new IconButton(
                    icon: new Icon(Icons.Search),
                    onPressed: () =>
                    {
                        controller.OpenView();
                    });
            },
            suggestionsBuilder: (_, _) =>
            {
                return new([]);
            }))));

        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.Search));
        tester.PumpAndSettle();

        Finder findDivider = Find.ByType<Divider>();
        Container dividerContainer = tester.Widget<Container>(Find.Descendant(
            of: findDivider,
            matching: Find.ByType<Container>()).First);
        var decoration = ((BoxDecoration)dividerContainer.Decoration!);
        Assert.Equal(MaterialColors.Red, decoration.Border!.Bottom.Color);
    }

    [Fact(DisplayName = "SearchAnchor respects viewConstraints property")]
    public void SearchAnchorRespectsViewConstraintsProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: new SearchAnchor(
            isFullScreen: false,
            viewConstraints: BoxConstraints.Tight(new Size(280.0, 390.0)),
            builder: (_, controller) =>
            {
                return new IconButton(
                    icon: new Icon(Icons.Search),
                    onPressed: () =>
                    {
                        controller.OpenView();
                    });
            },
            suggestionsBuilder: (_, _) =>
            {
                return new([]);
            })))));

        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.Search));
        tester.PumpAndSettle();

        Size size = tester.GetSize(Find.Descendant(
            of: FindViewContent(),
            matching: Find.ByType<ConstrainedBox>()).First);
        Assert.Equal(280.0, size.Width);
        Assert.Equal(390.0, size.Height);
    }

    [Fact(DisplayName = "SearchAnchor respects viewBarPadding property")]
    public void SearchAnchorRespectsViewBarPaddingProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: new SearchAnchor(
            viewBarPadding: EdgeInsets.Symmetric(horizontal: 16.0),
            builder: (_, controller) =>
            {
                return new IconButton(
                    icon: new Icon(Icons.Search),
                    onPressed: () =>
                    {
                        controller.OpenView();
                    });
            },
            suggestionsBuilder: (_, _) =>
            {
                return new([]);
            })))));

        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.Search));
        tester.PumpAndSettle();

        Finder findSearchBar = Find.Descendant(of: FindViewContent(), matching: Find.ByType<SearchBar>()).First;
        Padding padding = tester.Widget<Padding>(Find.Descendant(
            of: findSearchBar,
            matching: Find.ByType<Padding>()).First);
        Assert.Equal(EdgeInsets.Symmetric(horizontal: 16.0), padding.Insets);
    }

    [Fact(DisplayName = "SearchAnchor respects builder property - LTR")]
    public void SearchAnchorRespectsBuilderPropertyLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildAnchor(SearchAnchorChildBuilder builder)
        {
            return new MaterialApp(home: new Material.Material(child: new Align(
                alignment: Alignment.TopCenter,
                child: new SearchAnchor(
                    isFullScreen: false,
                    builder: builder,
                    suggestionsBuilder: (_, _) =>
                    {
                        return new([]);
                    }))));
        }

        tester.PumpWidget(BuildAnchor(builder: (_, _) => new Icon(Icons.Search)));
        Rect anchorRect = tester.GetRect(Find.ByIcon(Icons.Search));
        Assert.Equal(new Size(24.0, 24.0), anchorRect.Size);
        Assert.Equal(Rect.FromLTRB(388.0, 0.0, 412.0, 24.0), anchorRect);

        tester.Tap(Find.ByIcon(Icons.Search));
        tester.PumpAndSettle();

        Rect searchViewRect = tester.GetRect(Find.Descendant(
            of: FindViewContent(),
            matching: Find.ByType<ConstrainedBox>()).First);
        Assert.Equal(Rect.FromLTRB(388.0, 0.0, 748.0, 400.0), searchViewRect);

        // Search view top left should be the same as the anchor top left
        Assert.Equal(anchorRect.TopLeft, searchViewRect.TopLeft);
    }

    [Fact(DisplayName = "SearchAnchor respects builder property - RTL")]
    public void SearchAnchorRespectsBuilderPropertyRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildAnchor(SearchAnchorChildBuilder builder)
        {
            return new MaterialApp(home: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new Material.Material(child: new Align(
                    alignment: Alignment.TopCenter,
                    child: new SearchAnchor(
                        isFullScreen: false,
                        builder: builder,
                        suggestionsBuilder: (_, _) =>
                        {
                            return new([]);
                        })))));
        }

        tester.PumpWidget(BuildAnchor(builder: (_, _) => new Icon(Icons.Search)));
        Rect anchorRect = tester.GetRect(Find.ByIcon(Icons.Search));
        Assert.Equal(new Size(24.0, 24.0), anchorRect.Size);
        Assert.Equal(Rect.FromLTRB(388.0, 0.0, 412.0, 24.0), anchorRect);

        tester.Tap(Find.ByIcon(Icons.Search));
        tester.PumpAndSettle();

        Rect searchViewRect = tester.GetRect(Find.Descendant(
            of: FindViewContent(),
            matching: Find.ByType<ConstrainedBox>()).First);
        Assert.Equal(Rect.FromLTRB(52.0, 0.0, 412.0, 400.0), searchViewRect);

        // Search view top right should be the same as the anchor top right
        Assert.Equal(anchorRect.TopRight, searchViewRect.TopRight);
    }

    [Fact(DisplayName = "SearchAnchor respects suggestionsBuilder property")]
    public void SearchAnchorRespectsSuggestionsBuilderProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new SearchController();
        AddTearDown(() => controller.Dispose());
        string suggestion = "suggestion text";

        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (_, setState) =>
        {
            return new Material.Material(child: new Align(
                alignment: Alignment.TopCenter,
                child: new SearchAnchor(
                    searchController: controller,
                    builder: (_, _) =>
                    {
                        return new Icon(Icons.Search);
                    },
                    suggestionsBuilder: (_, controller) =>
                    {
                        return new([
                            new ListTile(
                                title: new Text(suggestion),
                                onTap: () =>
                                {
                                    setState(() =>
                                    {
                                        controller.CloseView(suggestion);
                                    });
                                })
                        ]);
                    })));
        })));
        tester.Tap(Find.ByIcon(Icons.Search));
        tester.PumpAndSettle();

        Finder listTile = Find.WidgetWithText<ListTile>(suggestion);
        Finds.OneWidget(listTile);
        tester.Tap(listTile);
        tester.PumpAndSettle();

        Assert.False(controller.IsOpen);
        Assert.Equal(suggestion, controller.Value.Text);
    }

    [Fact(DisplayName = "SearchAnchor should update suggestions on changes to search controller")]
    public void SearchAnchorShouldUpdateSuggestionsOnChangesToSearchController()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new SearchController();
        List<string> suggestions = ["foo", "far", "bim"];
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (_, _) =>
        {
            return new Material.Material(child: new Align(
                alignment: Alignment.TopCenter,
                child: new SearchAnchor(
                    searchController: controller,
                    builder: (_, _) =>
                    {
                        return new Icon(Icons.Search);
                    },
                    suggestionsBuilder: (_, controller) =>
                    {
                        string searchText = controller.Text.ToLowerInvariant();
                        if (searchText.Length == 0)
                        {
                            return new([new Center(child: new Text("No Search"))]);
                        }
                        IEnumerable<string> filterSuggestions = suggestions.Where(
                            suggestion => suggestion.ToLowerInvariant().Contains(searchText));
                        return new(filterSuggestions.Select<string, ListTile>(suggestion =>
                        {
                            return new ListTile(
                                title: new Text(suggestion),
                                trailing: new IconButton(
                                    icon: new Icon(Icons.CallMissed),
                                    onPressed: () =>
                                    {
                                        controller.Text = suggestion;
                                    }),
                                onTap: () =>
                                {
                                    controller.CloseView(suggestion);
                                });
                        }).ToList());
                    })));
        })));

        tester.Tap(Find.ByIcon(Icons.Search));
        tester.PumpAndSettle();

        Finder listTile1 = Find.WidgetWithText<ListTile>("foo");
        Finder listTile2 = Find.WidgetWithText<ListTile>("far");
        Finder listTile3 = Find.WidgetWithText<ListTile>("bim");
        Finder textWidget = Find.WidgetWithText<Center>("No Search");
        Finder iconInListTile1 = Find.Descendant(of: listTile1, matching: Find.ByIcon(Icons.CallMissed));

        Finds.OneWidget(textWidget);
        Finds.Nothing(listTile1);
        Finds.Nothing(listTile2);
        Finds.Nothing(listTile3);

        tester.EnterText(Find.ByType<SearchBar>(), "f");
        tester.PumpAndSettle();
        Finds.Nothing(textWidget);
        Finds.OneWidget(listTile1);
        Finds.OneWidget(listTile2);
        Finds.Nothing(listTile3);

        tester.Tap(iconInListTile1);
        tester.PumpAndSettle();
        Assert.Equal("foo", controller.Value.Text);
        Finds.Nothing(textWidget);
        Finds.OneWidget(listTile1);
        Finds.Nothing(listTile2);
        Finds.Nothing(listTile3);

        tester.Tap(listTile1);
        tester.PumpAndSettle();
        Assert.False(controller.IsOpen);
        Assert.Equal("foo", controller.Value.Text);
        Finds.Nothing(textWidget);
        Finds.Nothing(listTile1);
        Finds.Nothing(listTile2);
        Finds.Nothing(listTile3);
    }

    [Fact(DisplayName = "SearchAnchor suggestionsBuilder property could be async")]
    public void SearchAnchorSuggestionsBuilderPropertyCouldBeAsync()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new SearchController();
        AddTearDown(() => controller.Dispose());
        string suggestion = "suggestion text";

        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (_, setState) =>
        {
            return new Material.Material(child: new Align(
                alignment: Alignment.TopCenter,
                child: new SearchAnchor(
                    searchController: controller,
                    builder: (_, _) =>
                    {
                        return new Icon(Icons.Search);
                    },
                    suggestionsBuilder: (_, controller) =>
                    {
                        return new([
                            new ListTile(
                                title: new Text(suggestion),
                                onTap: () =>
                                {
                                    setState(() =>
                                    {
                                        controller.CloseView(suggestion);
                                    });
                                })
                        ]);
                    })));
        })));
        tester.Tap(Find.ByIcon(Icons.Search));
        tester.PumpAndSettle();

        Finder text = Find.Text(suggestion);
        Finds.OneWidget(text);
        tester.Tap(text);
        tester.PumpAndSettle();

        Assert.False(controller.IsOpen);
        Assert.Equal(suggestion, controller.Value.Text);
    }

    [Fact(DisplayName = "SearchController can open/close view")]
    public void SearchControllerCanOpenCloseView()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new SearchController();
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: SearchAnchor.Bar(
            searchController: controller,
            isFullScreen: false,
            suggestionsBuilder: (_, controller) =>
            {
                return new([
                    new ListTile(
                        title: new Text("item 0"),
                        onTap: () =>
                        {
                            controller.CloseView("item 0");
                        })
                ]);
            }))));

        Assert.False(controller.IsOpen);
        tester.Tap(Find.ByType<SearchBar>());
        tester.PumpAndSettle();

        Assert.True(controller.IsOpen);
        tester.Tap(Find.WidgetWithText<ListTile>("item 0"));
        tester.PumpAndSettle();
        Assert.False(controller.IsOpen);
        controller.OpenView();
        Assert.True(controller.IsOpen);
    }

    [Fact(DisplayName = "Search view does not go off the screen - LTR")]
    public void SearchViewDoesNotGoOffTheScreenLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Align(
            alignment: Alignment.BottomRight,
            child: new SearchAnchor(
                isFullScreen: false,
                builder: (_, controller) =>
                {
                    return new IconButton(
                        icon: new Icon(Icons.Search),
                        onPressed: () =>
                        {
                            controller.OpenView();
                        });
                },
                suggestionsBuilder: (_, _) =>
                {
                    return new([]);
                })))));

        Finder findIconButton = Find.WidgetWithIcon<IconButton>(Icons.Search);
        Rect iconButton = tester.GetRect(findIconButton);
        // Icon button has a size of (48.0, 48.0) and the screen size is (800.0, 600.0).
        Assert.Equal(Rect.FromLTRB(752.0, 552.0, 800.0, 600.0), iconButton);

        tester.Tap(Find.ByIcon(Icons.Search));
        tester.PumpAndSettle();

        Rect searchViewRect = tester.GetRect(Find.Descendant(
            of: FindViewContent(),
            matching: Find.ByType<ConstrainedBox>()).First);
        Assert.Equal(Rect.FromLTRB(440.0, 200.0, 800.0, 600.0), searchViewRect);
    }

    [Fact(DisplayName = "Search view does not go off the screen - RTL")]
    public void SearchViewDoesNotGoOffTheScreenRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Material.Material(child: new Align(
                alignment: Alignment.BottomLeft,
                child: new SearchAnchor(
                    isFullScreen: false,
                    builder: (_, controller) =>
                    {
                        return new IconButton(
                            icon: new Icon(Icons.Search),
                            onPressed: () =>
                            {
                                controller.OpenView();
                            });
                    },
                    suggestionsBuilder: (_, _) =>
                    {
                        return new([]);
                    }))))));

        Finder findIconButton = Find.WidgetWithIcon<IconButton>(Icons.Search);
        Rect iconButton = tester.GetRect(findIconButton);
        Assert.Equal(Rect.FromLTRB(0.0, 552.0, 48.0, 600.0), iconButton);

        tester.Tap(Find.ByIcon(Icons.Search));
        tester.PumpAndSettle();

        Rect searchViewRect = tester.GetRect(Find.Descendant(
            of: FindViewContent(),
            matching: Find.ByType<ConstrainedBox>()).First);
        Assert.Equal(Rect.FromLTRB(0.0, 200.0, 360.0, 600.0), searchViewRect);
    }

    [Fact(DisplayName = "Search view becomes smaller if the window size is smaller than the view size")]
    public void SearchViewBecomesSmallerIfTheWindowSizeIsSmallerThanTheViewSize()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.View.PhysicalSize = new Size(200.0, 200.0);
        tester.View.DevicePixelRatio = 1.0;

        Widget BuildSearchAnchor(TextDirection textDirection = TextDirection.Ltr)
        {
            return new MaterialApp(home: new Directionality(
                textDirection: textDirection,
                child: new Material.Material(child: new SearchAnchor(
                    isFullScreen: false,
                    builder: (_, controller) =>
                    {
                        return new Align(
                            alignment: Alignment.BottomRight,
                            child: new IconButton(
                                icon: new Icon(Icons.Search),
                                onPressed: () =>
                                {
                                    controller.OpenView();
                                }));
                    },
                    suggestionsBuilder: (_, _) =>
                    {
                        return new([]);
                    }))));
        }

        // Test LTR text direction.
        tester.PumpWidget(BuildSearchAnchor());

        Finder findIconButton = Find.WidgetWithIcon<IconButton>(Icons.Search);
        Rect iconButton = tester.GetRect(findIconButton);
        // The icon button size is (48.0, 48.0), and the screen size is (200.0, 200.0)
        Assert.Equal(Rect.FromLTRB(152.0, 152.0, 200.0, 200.0), iconButton);

        tester.Tap(Find.ByIcon(Icons.Search));
        tester.PumpAndSettle();

        Rect searchViewRect = tester.GetRect(Find.Descendant(
            of: FindViewContent(),
            matching: Find.ByType<ConstrainedBox>()).First);
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 200.0, 200.0), searchViewRect);

        // Test RTL text direction.
        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildSearchAnchor(textDirection: TextDirection.Rtl));

        Finder findIconButtonRTL = Find.WidgetWithIcon<IconButton>(Icons.Search);
        Rect iconButtonRTL = tester.GetRect(findIconButtonRTL);
        // The icon button size is (48.0, 48.0), and the screen size is (200.0, 200.0)
        Assert.Equal(Rect.FromLTRB(152.0, 152.0, 200.0, 200.0), iconButtonRTL);

        tester.Tap(Find.ByIcon(Icons.Search));
        tester.PumpAndSettle();

        Rect searchViewRectRTL = tester.GetRect(Find.Descendant(
            of: FindViewContent(),
            matching: Find.ByType<ConstrainedBox>()).First);
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 200.0, 200.0), searchViewRectRTL);
    }

    [Fact(DisplayName = "Full-screen search view route should stay if the window size changes")]
    public void FullScreenSearchViewRouteShouldStayIfTheWindowSizeChanges()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.View.PhysicalSize = new Size(500.0, 600.0);
        tester.View.DevicePixelRatio = 1.0;

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new SearchAnchor(
            isFullScreen: true,
            builder: (_, controller) =>
            {
                return new Align(
                    alignment: Alignment.BottomRight,
                    child: new IconButton(
                        icon: new Icon(Icons.Search),
                        onPressed: () =>
                        {
                            controller.OpenView();
                        }));
            },
            suggestionsBuilder: (_, _) =>
            {
                return new([]);
            }))));

        // Open a full-screen search view
        tester.Tap(Find.ByIcon(Icons.Search));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByKey(StandardComponentType.BackButton.Key()));

        // Change window size
        tester.View.PhysicalSize = new Size(250.0, 200.0);
        tester.View.DevicePixelRatio = 1.0;
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByKey(StandardComponentType.BackButton.Key()));
    }

    [Fact(DisplayName = "Search view route does not throw exception during pop animation")]
    public void SearchViewRouteDoesNotThrowExceptionDuringPopAnimation()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/126590.
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: new SearchAnchor(
            builder: (_, controller) =>
            {
                return new IconButton(
                    icon: new Icon(Icons.Search),
                    onPressed: () =>
                    {
                        controller.OpenView();
                    });
            },
            suggestionsBuilder: (_, _) =>
            {
                return new(Enumerable.Range(0, 5)
                    .Select<int, Widget>(index =>
                    {
                        string item = $"item {index}";
                        return new ListTile(
                            leading: new Icon(Icons.History),
                            title: new Text(item),
                            trailing: new Icon(Icons.ChevronRight),
                            onTap: () => { });
                    })
                    .ToList());
            })))));

        // Open search view
        tester.Tap(Find.ByIcon(Icons.Search));
        tester.PumpAndSettle();

        // Pop search view route
        tester.Tap(Find.ByKey(StandardComponentType.BackButton.Key()));
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Docked search should position itself correctly based on closest navigator")]
    public void DockedSearchShouldPositionItselfCorrectlyBasedOnClosestNavigator()
    {
        using FrameworkDartTester tester = CreateTester();
        double rootSpacing = 100.0;

        tester.PumpWidget(new MaterialApp(
            builder: (_, child) =>
            {
                return new Scaffold(body: new Padding(EdgeInsets.All(rootSpacing), child: child));
            },
            home: new Material.Material(child: new SearchAnchor(
                isFullScreen: false,
                builder: (_, controller) =>
                {
                    return new IconButton(
                        icon: new Icon(Icons.Search),
                        onPressed: () =>
                        {
                            controller.OpenView();
                        });
                },
                suggestionsBuilder: (_, _) =>
                {
                    return new([]);
                }))));

        tester.Tap(Find.ByIcon(Icons.Search));
        tester.PumpAndSettle();

        Rect searchViewRect = tester.GetRect(Find.Descendant(
            of: FindViewContent(),
            matching: Find.ByType<ConstrainedBox>()).First);
        Assert.Equal(new Offset(rootSpacing, rootSpacing), searchViewRect.TopLeft);
    }

    [Fact(DisplayName = "can right-click to select word")]
    public void CanRightClickToSelectWord()
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.MacOS);
        using FrameworkDartTester tester = CreateTester();
        string defaultText = "initial text";
        var controller = new SearchController();
        AddTearDown(() => controller.Dispose());
        controller.Text = defaultText;

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: SearchAnchor.Bar(
            searchController: controller,
            suggestionsBuilder: (_, _) =>
            {
                return new([]);
            }))));

        Assert.Equal(defaultText, controller.Value.Text);
        Finds.OneWidget(Find.Text(defaultText));

        TestGesture gesture = tester.StartGesture(
            TextOffsetToPosition(tester, 4) + new Offset(0.0, -9.0),
            kind: PointerDeviceKind.Mouse,
            buttons: PointerButtons.Secondary);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), controller.Value.Selection);
        gesture.RemovePointer();
    }

    [Theory(DisplayName = "can click to set position")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void CanClickToSetPosition(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        string defaultText = "initial text";
        var controller = new SearchController();
        AddTearDown(() => controller.Dispose());
        controller.Text = defaultText;

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: SearchAnchor.Bar(
            searchController: controller,
            suggestionsBuilder: (_, _) =>
            {
                return new([]);
            }))));

        Assert.Equal(defaultText, controller.Value.Text);
        Finds.OneWidget(Find.Text(defaultText));

        TestGesture gesture = PointGestureToSearchBar(tester);
        gesture.Down(TextOffsetToPosition(tester, 2) + new Offset(0.0, -9.0));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        Assert.Equal(TextSelection.Collapsed(offset: 2), controller.Value.Selection);

        gesture.Down(TextOffsetToPosition(tester, 9, index: 1) + new Offset(0.0, -9.0));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(TextSelection.Collapsed(offset: 9), controller.Value.Selection);
        gesture.RemovePointer();
    }

    [Theory(DisplayName = "can double-click to select word")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void CanDoubleClickToSelectWord(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        string defaultText = "initial text";
        var controller = new SearchController();
        AddTearDown(() => controller.Dispose());
        controller.Text = defaultText;

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: SearchAnchor.Bar(
            searchController: controller,
            suggestionsBuilder: (_, _) =>
            {
                return new([]);
            }))));

        Assert.Equal(defaultText, controller.Value.Text);
        Finds.OneWidget(Find.Text(defaultText));

        TestGesture gesture = PointGestureToSearchBar(tester);
        Offset targetPosition = TextOffsetToPosition(tester, 4) + new Offset(0.0, -9.0);
        gesture.Down(targetPosition);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);

        Offset targetPositionAfterViewOpened = TextOffsetToPosition(tester, 4, index: 1) + new Offset(0.0, -9.0);
        gesture.Down(targetPositionAfterViewOpened);
        tester.PumpAndSettle();
        gesture.Up();
        tester.Pump();

        gesture.Down(targetPositionAfterViewOpened);
        tester.Pump();
        gesture.Up();
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), controller.Value.Selection);
        gesture.RemovePointer();
    }

    [Theory(DisplayName = "can triple-click to select field")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void CanTripleClickToSelectField(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        string defaultText = "initial text";
        var controller = new SearchController();
        AddTearDown(() => controller.Dispose());
        controller.Text = defaultText;

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: SearchAnchor.Bar(
            searchController: controller,
            suggestionsBuilder: (_, _) =>
            {
                return new([]);
            }))));

        Assert.Equal(defaultText, controller.Value.Text);
        Finds.OneWidget(Find.Text(defaultText));

        TestGesture gesture = PointGestureToSearchBar(tester);
        Offset targetPosition = TextOffsetToPosition(tester, 4) + new Offset(0.0, -9.0);
        gesture.Down(targetPosition);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);

        Offset targetPositionAfterViewOpened = TextOffsetToPosition(tester, 4, index: 1) + new Offset(0.0, -9.0);
        gesture.Down(targetPositionAfterViewOpened);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        gesture.Down(targetPositionAfterViewOpened);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        gesture.Down(targetPositionAfterViewOpened);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 12), controller.Value.Selection);
        gesture.RemovePointer();
    }

    private static readonly InputDecorationThemeData InputDecorationTheme = new InputDecorationThemeData(
        focusColor: MaterialColors.Green,
        hoverColor: MaterialColors.Blue,
        outlineBorder: new BorderSide(color: MaterialColors.Pink, width: 10),
        isDense: true,
        contentPadding: EdgeInsets.Symmetric(horizontal: 20),
        hintStyle: new TextStyle(Color: MaterialColors.PurpleAccent),
        fillColor: MaterialColors.TealAccent,
        filled: true,
        isCollapsed: true,
        border: new OutlineInputBorder(),
        focusedBorder: new UnderlineInputBorder(),
        enabledBorder: new UnderlineInputBorder(),
        errorBorder: new UnderlineInputBorder(),
        focusedErrorBorder: new UnderlineInputBorder(),
        disabledBorder: new UnderlineInputBorder(),
        constraints: new BoxConstraints(MaxWidth: 300));

    private static ThemeData Theme2 => new ThemeData(inputDecorationTheme: InputDecorationTheme);

    private static void CheckDecorationInSearchBar(FrameworkDartTester tester)
    {
        Finder textField = FindTextField();
        InputDecoration? decoration = tester.Widget<TextField>(textField).Decoration;

        Assert.Equal(InputBorder.None, decoration?.Border);
        Assert.Equal(InputBorder.None, decoration?.FocusedBorder);
        Assert.Equal(InputBorder.None, decoration?.EnabledBorder);
        Assert.Null(decoration?.ErrorBorder);
        Assert.Null(decoration?.FocusedErrorBorder);
        Assert.Null(decoration?.DisabledBorder);
        Assert.Null(decoration?.Constraints);
        Assert.False(decoration?.IsCollapsed);
        Assert.False(decoration?.Filled);
        Assert.Null(decoration?.FillColor);
        Assert.Null(decoration?.FocusColor);
        Assert.Null(decoration?.HoverColor);
        Assert.Equal(EdgeInsets.Zero, decoration?.ContentPadding);
        Assert.Equal(Theme2.ColorScheme.OnSurfaceVariant, decoration?.HintStyle?.Color);
    }

    [Fact(DisplayName = "Overall InputDecorationThemeData does not override text field style in the search view route")]
    public void OverallInputDecorationThemeDataDoesNotOverrideTextFieldStyleInTheSearchViewRoute()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: Theme2,
            home: new Scaffold(body: new Material.Material(child: new Align(
                alignment: Alignment.TopLeft,
                child: new SearchAnchor(
                    viewHintText: "hint text",
                    builder: (_, _) =>
                    {
                        return new Icon(Icons.Search);
                    },
                    suggestionsBuilder: (_, _) =>
                    {
                        return new([]);
                    }))))));

        tester.Tap(Find.ByIcon(Icons.Search));
        tester.PumpAndSettle();

        // Check input decoration in `SearchBar`
        CheckDecorationInSearchBar(tester);

        // Check search bar defaults in search view route.
        Finder searchBarMaterial = Find.Descendant(
            of: Find.Descendant(of: FindViewContent(), matching: Find.ByType<SearchBar>()),
            matching: Find.ByType<Material.Material>()).First;

        Material.Material material = tester.Widget<Material.Material>(searchBarMaterial);
        Assert.Equal(MaterialColors.Transparent, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Text hintText = tester.Widget<Text>(Find.Text("hint text"));
        Assert.Equal(Theme2.ColorScheme.OnSurfaceVariant, hintText.Style?.Color);

        string input = "entered text";
        tester.EnterText(Find.ByType<SearchBar>(), input);
        EditableText inputText = tester.Widget<EditableText>(Find.Text(input));
        Assert.Equal(Theme2.ColorScheme.OnSurface, inputText.Style.Color);
    }

    [Fact(DisplayName = "SearchBar respects keyboardType property")]
    public void SearchBarRespectsKeyboardTypeProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildSearchBar(TextInputType keyboardType)
        {
            return new MaterialApp(
                home: new Center(child: new Material.Material(child: new SearchBar(keyboardType: keyboardType))));
        }

        tester.PumpWidget(BuildSearchBar(TextInputType.Number));
        tester.Pump();
        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(TextInputType.Number, textField.KeyboardType);

        tester.PumpWidget(BuildSearchBar(TextInputType.Phone));
        tester.Pump();
        textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(TextInputType.Phone, textField.KeyboardType);
    }

    [Fact(DisplayName = "SearchAnchor respects keyboardType property")]
    public void SearchAnchorRespectsKeyboardTypeProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildSearchAnchor(TextInputType keyboardType)
        {
            return new MaterialApp(home: new Center(child: new Material.Material(child: new SearchAnchor(
                keyboardType: keyboardType,
                builder: (_, controller) =>
                {
                    return new IconButton(
                        icon: new Icon(Icons.AcUnit),
                        onPressed: () =>
                        {
                            controller.OpenView();
                        });
                },
                suggestionsBuilder: (_, _) =>
                {
                    return new([]);
                }))));
        }

        tester.PumpWidget(BuildSearchAnchor(TextInputType.Number));
        tester.Pump();
        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.AcUnit));
        tester.PumpAndSettle();
        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(TextInputType.Number, textField.KeyboardType);
        tester.Tap(Find.ByKey(StandardComponentType.BackButton.Key()));
        tester.Pump();

        tester.PumpWidget(BuildSearchAnchor(TextInputType.Phone));
        tester.Pump();
        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.AcUnit));
        tester.PumpAndSettle();
        textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(TextInputType.Phone, textField.KeyboardType);
    }

    [Fact(DisplayName = "SearchAnchor.bar respects keyboardType property")]
    public void SearchAnchorBarRespectsKeyboardTypeProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildSearchAnchor(TextInputType keyboardType)
        {
            return new MaterialApp(home: new Center(child: new Material.Material(child: SearchAnchor.Bar(
                keyboardType: keyboardType,
                suggestionsBuilder: (_, _) =>
                {
                    return new([]);
                }))));
        }

        tester.PumpWidget(BuildSearchAnchor(TextInputType.Number));
        tester.Pump();
        tester.Tap(Find.ByType<SearchBar>()); // Open search view.
        tester.PumpAndSettle();
        Finder textFieldFinder = Find.Descendant(of: FindViewContent(), matching: Find.ByType<TextField>());
        TextField textFieldInView = tester.Widget<TextField>(textFieldFinder);
        Assert.Equal(TextInputType.Number, textFieldInView.KeyboardType);
        // Close search view.
        tester.Tap(Find.ByKey(StandardComponentType.BackButton.Key()));
        tester.PumpAndSettle();
        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(TextInputType.Number, textField.KeyboardType);
    }

    [Fact(DisplayName = "SearchBar respects textInputAction property")]
    public void SearchBarRespectsTextInputActionProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildSearchBar(TextInputAction textInputAction)
        {
            return new MaterialApp(
                home: new Center(child: new Material.Material(child: new SearchBar(textInputAction: textInputAction))));
        }

        tester.PumpWidget(BuildSearchBar(TextInputAction.Previous));
        tester.Pump();
        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(TextInputAction.Previous, textField.TextInputAction);

        tester.PumpWidget(BuildSearchBar(TextInputAction.Send));
        tester.Pump();
        textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(TextInputAction.Send, textField.TextInputAction);
    }

    [Fact(DisplayName = "SearchAnchor respects textInputAction property")]
    public void SearchAnchorRespectsTextInputActionProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildSearchAnchor(TextInputAction textInputAction)
        {
            return new MaterialApp(home: new Center(child: new Material.Material(child: new SearchAnchor(
                textInputAction: textInputAction,
                builder: (_, controller) =>
                {
                    return new IconButton(
                        icon: new Icon(Icons.AcUnit),
                        onPressed: () =>
                        {
                            controller.OpenView();
                        });
                },
                suggestionsBuilder: (_, _) =>
                {
                    return new([]);
                }))));
        }

        tester.PumpWidget(BuildSearchAnchor(TextInputAction.Previous));
        tester.Pump();
        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.AcUnit));
        tester.PumpAndSettle();
        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(TextInputAction.Previous, textField.TextInputAction);
        tester.Tap(Find.ByKey(StandardComponentType.BackButton.Key()));
        tester.Pump();

        tester.PumpWidget(BuildSearchAnchor(TextInputAction.Send));
        tester.Pump();
        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.AcUnit));
        tester.PumpAndSettle();
        textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(TextInputAction.Send, textField.TextInputAction);
    }

    [Fact(DisplayName = "SearchAnchor.bar respects textInputAction property")]
    public void SearchAnchorBarRespectsTextInputActionProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildSearchAnchor(TextInputAction textInputAction)
        {
            return new MaterialApp(home: new Center(child: new Material.Material(child: SearchAnchor.Bar(
                textInputAction: textInputAction,
                suggestionsBuilder: (_, _) =>
                {
                    return new([]);
                }))));
        }

        tester.PumpWidget(BuildSearchAnchor(TextInputAction.Previous));
        tester.Pump();
        tester.Tap(Find.ByType<SearchBar>()); // Open search view.
        tester.PumpAndSettle();
        Finder textFieldFinder = Find.Descendant(of: FindViewContent(), matching: Find.ByType<TextField>());
        TextField textFieldInView = tester.Widget<TextField>(textFieldFinder);
        Assert.Equal(TextInputAction.Previous, textFieldInView.TextInputAction);
        // Close search view.
        tester.Tap(Find.ByKey(StandardComponentType.BackButton.Key()));
        tester.PumpAndSettle();
        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(TextInputAction.Previous, textField.TextInputAction);
    }

    [Fact(DisplayName = "Block entering text on disabled widget")]
    public void BlockEnteringTextOnDisabledWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        string initValue = "init";
        var controller = new TextEditingController(text: initValue);
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: new SearchBar(
            controller: controller,
            enabled: false)))));

        string testValue = "abcdefghi";
        tester.EnterText(Find.ByType<SearchBar>(), testValue);
        Assert.Equal(initValue, controller.Value.Text);
    }

    [Fact(DisplayName = "Block entering text on disabled widget with SearchAnchor.bar")]
    public void BlockEnteringTextOnDisabledWidgetWithSearchAnchorBar()
    {
        using FrameworkDartTester tester = CreateTester();
        string initValue = "init";
        var controller = new TextEditingController(text: initValue);
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: SearchAnchor.Bar(
            suggestionsBuilder: (_, _) =>
            {
                return new([]);
            },
            enabled: false)))));

        string testValue = "abcdefghi";
        tester.EnterText(Find.ByType<SearchBar>(), testValue);
        Assert.Equal(initValue, controller.Value.Text);
    }

    [Fact(DisplayName = "Disabled SearchBar semantics node still contains value and inputType")]
    public void DisabledSearchBarSemanticsNodeStillContainsValueAndInputType()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var controller = new TextEditingController(text: "text");
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: new SearchBar(
            controller: controller,
            enabled: false)))));

        Assert.NotEmpty(semantics.NodesWith(
            actions: SemanticsActions.None,
            value: "text",
            inputType: SemanticsInputType.Search));
        semantics.Dispose();
    }

    [Fact(DisplayName = "Check SearchBar opacity when disabled")]
    public void CheckSearchBarOpacityWhenDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(home: new Material.Material(child: new Center(child: new SearchBar(enabled: false)))));

        Finder searchBarFinder = Find.ByType<SearchBar>();
        Finds.OneWidget(searchBarFinder);
        Finder opacityFinder = Find.Descendant(of: searchBarFinder, matching: Find.ByType<Opacity>());
        Finds.OneWidget(opacityFinder);
        Opacity opacityWidget = tester.Widget<Opacity>(opacityFinder);
        Assert.Equal(0.38, opacityWidget.Value);
    }

    [Fact(DisplayName = "Check SearchAnchor opacity when disabled")]
    public void CheckSearchAnchorOpacityWhenDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: new Material.Material(child: new SearchAnchor(
            enabled: false,
            builder: (_, _) =>
            {
                return new Icon(Icons.Search);
            },
            suggestionsBuilder: (_, _) =>
            {
                return new([]);
            })))));

        Finder searchBarFinder = Find.ByType<SearchAnchor>();
        Finds.OneWidget(searchBarFinder);
        Finder opacityFinder = Find.Descendant(of: searchBarFinder, matching: Find.ByType<AnimatedOpacity>());
        Finds.OneWidget(opacityFinder);
        AnimatedOpacity opacityWidget = tester.Widget<AnimatedOpacity>(opacityFinder);
        Assert.Equal(0.38, opacityWidget.Opacity);
    }

    [Fact(DisplayName = "SearchAnchor tap failed when disabled")]
    public void SearchAnchorTapFailedWhenDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: new Material.Material(child: new SearchAnchor(
            enabled: false,
            builder: (_, _) =>
            {
                return new Icon(Icons.Search);
            },
            suggestionsBuilder: (_, _) =>
            {
                return new([]);
            })))));

        Finder searchBarFinder = Find.ByType<SearchAnchor>();
        Finds.OneWidget(searchBarFinder);
        Finds.Nothing(searchBarFinder.HitTestable());
    }

    [Fact(DisplayName = "SearchAnchor.bar respects viewHeaderHeight")]
    public void SearchAnchorBarRespectsViewHeaderHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: new Material.Material(child: SearchAnchor.Bar(
            isFullScreen: true,
            viewHeaderHeight: 32,
            suggestionsBuilder: (_, _) =>
            {
                return new([]);
            })))));
        tester.Pump();
        tester.Tap(Find.ByType<SearchBar>()); // Open search view.
        tester.PumpAndSettle();
        Finder findHeader = Find.Descendant(of: FindViewContent(), matching: Find.ByType<SearchBar>());
        RenderBox box = tester.RenderObject<RenderBox>(findHeader);
        Assert.Equal(32.0, box.Size.Height);
    }

    [Theory(DisplayName = "Tapping outside searchbar should unfocus the searchbar on mobile")]
    [MemberData(nameof(TargetPlatformVariant.MobileData), MemberType = typeof(TargetPlatformVariant))]
    public void TappingOutsideSearchbarShouldUnfocusTheSearchbarOnMobile(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "Test Node");
        AddTearDown(() => focusNode.Dispose());
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new SearchAnchor(
            builder: (_, controller) =>
            {
                return new SearchBar(
                    controller: controller,
                    onTap: () =>
                    {
                        controller.OpenView();
                    },
                    onTapOutside: _ =>
                    {
                        focusNode.Unfocus();
                    },
                    onChanged: _ =>
                    {
                        controller.OpenView();
                    },
                    autoFocus: true,
                    focusNode: focusNode);
            },
            suggestionsBuilder: (_, _) =>
            {
                return new(Enumerable.Range(0, 5)
                    .Select<int, ListTile>(index =>
                    {
                        string item = $"item {index}";
                        return new ListTile(title: new Text(item));
                    })
                    .ToList());
            }))));
        tester.Pump();
        Assert.True(focusNode.HasPrimaryFocus);

        tester.TapAt(new Offset(50, 50));
        tester.Pump();

        Assert.False(focusNode.HasPrimaryFocus);
    }

    [Fact(DisplayName = "The default clear button only shows when text input is not empty on the search view")]
    public void TheDefaultClearButtonOnlyShowsWhenTextInputIsNotEmptyOnTheSearchView()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: new Material.Material(child: new SearchAnchor(
            builder: (_, _) =>
            {
                return new Icon(Icons.Search);
            },
            suggestionsBuilder: (_, _) =>
            {
                return new([]);
            })))));
        tester.Pump();
        tester.Tap(Find.ByIcon(Icons.Search)); // Open search view.
        tester.PumpAndSettle();

        Finds.Nothing(Find.WidgetWithIcon<IconButton>(Icons.Close));
        tester.EnterText(FindTextField(), "a");
        tester.Pump();
        Finds.OneWidget(Find.WidgetWithIcon<IconButton>(Icons.Close));
        tester.EnterText(FindTextField(), "");
        tester.Pump();
        Finds.Nothing(Find.WidgetWithIcon<IconButton>(Icons.Close));
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/139880.
    [Fact(DisplayName = "suggestionsBuilder with Future is not called twice on layout resize")]
    public void SuggestionsBuilderWithFutureIsNotCalledTwiceOnLayoutResize()
    {
        using FrameworkDartTester tester = CreateTester();
        int suggestionsLoadingCount = 0;

        List<string> CreateListData()
        {
            return Enumerable.Range(0, 1000)
                .Select<int, string>(index =>
                {
                    return $"Hello World - {index}";
                })
                .ToList();
        }

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new SearchAnchor(
            builder: (_, _) =>
            {
                return new Icon(Icons.Search);
            },
            suggestionsBuilder: (_, _) =>
            {
                return new([
                    new FutureBuilder<List<string>>(
                        future: Task.FromResult(CreateListData()),
                        builder: (_, snapshot) =>
                        {
                            if (snapshot.ConnectionState != ConnectionState.Done)
                            {
                                return new LinearProgressIndicator();
                            }
                            List<string>? result = snapshot.Data;
                            if (result is null)
                            {
                                return new LinearProgressIndicator();
                            }
                            suggestionsLoadingCount++;
                            return new SingleChildScrollView(
                                child: new Column(children: result.Select<string, ListTile>(text =>
                            {
                                return new ListTile(title: new Text(text));
                            }).ToList()));
                        })
                ]);
            })))));
        tester.Pump();
        tester.Tap(Find.ByIcon(Icons.Search)); // Open search view.
        tester.PumpAndSettle();

        // Simulate the keyboard opening resizing the view.
        tester.View.ViewInsets = FakeViewPadding.Create(bottom: 500.0);
        tester.PumpAndSettle();

        Assert.Equal(1, suggestionsLoadingCount);
    }

    [Fact(DisplayName = "SearchBar.scrollPadding is passed through to EditableText")]
    public void SearchBarScrollPaddingIsPassedThroughToEditableText()
    {
        using FrameworkDartTester tester = CreateTester();
        EdgeInsets scrollPadding = EdgeInsets.Zero;
        tester.PumpWidget(
            new MaterialApp(home: new Material.Material(child: new SearchBar(scrollPadding: scrollPadding))));

        Finds.OneWidget(Find.ByType<EditableText>());
        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(scrollPadding, editableText.ScrollPadding);
    }

    [Fact(DisplayName = "SearchAnchor.bar.scrollPadding is passed through to EditableText")]
    public void SearchAnchorBarScrollPaddingIsPassedThroughToEditableText()
    {
        using FrameworkDartTester tester = CreateTester();
        EdgeInsets scrollPadding = EdgeInsets.Zero;
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: SearchAnchor.Bar(
            suggestionsBuilder: (_, _) =>
            {
                return new([]);
            },
            scrollPadding: scrollPadding))));

        Finds.OneWidget(Find.ByType<EditableText>());
        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(scrollPadding, editableText.ScrollPadding);
    }

    [Fact(DisplayName = "SearchAnchor.bar.contextMenuBuilder is passed through to EditableText")]
    public void SearchAnchorBarContextMenuBuilderIsPassedThroughToEditableText()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget ContextMenuBuilder(BuildContext context, EditableText.EditableTextState editableTextState)
        {
            return new Placeholder();
        }

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: SearchAnchor.Bar(
            suggestionsBuilder: (_, _) =>
            {
                return new([]);
            },
            contextMenuBuilder: ContextMenuBuilder))));

        Finds.OneWidget(Find.ByType<EditableText>());
        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(ContextMenuBuilder, editableText.ContextMenuBuilder);

        Finds.Nothing(Find.ByType<Placeholder>());

        tester.Tap(Find.ByType<SearchBar>(), buttons: PointerButtons.Secondary);
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByType<Placeholder>());
    }

    // skip: kIsWeb
    [Fact(DisplayName = "iOS uses the system context menu by default if supported")]
    public void IOSUsesTheSystemContextMenuByDefaultIfSupported()
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.IOS);
        using FrameworkDartTester tester = CreateTester();
        tester.PlatformDispatcher.SupportsShowingSystemContextMenu = true;
        AddTearDown(() =>
        {
            tester.PlatformDispatcher.ResetSupportsShowingSystemContextMenu();
            tester.View.Reset();
        });

        var controller = new TextEditingController(text: "one two three");
        AddTearDown(() => controller.Dispose());
        tester.PumpWidget(
            new View(
                view: tester.View,
                child: new MaterialApp(home: new Material.Material(child: new TextField(controller: controller)))),
            wrapWithView: false);

        // No context menu shown.
        Finds.Nothing(Find.ByType<AdaptiveTextSelectionToolbar>());
        Finds.Nothing(Find.ByType<SystemContextMenu>());

        // Double tap to select the first word and show the menu.
        tester.TapAt(TextOffsetToPosition(tester, 1));
        tester.Pump(Ms(50));
        tester.TapAt(TextOffsetToPosition(tester, 1));
        tester.Pump(SelectionOverlay.FadeDuration);

        Finds.Nothing(Find.ByType<AdaptiveTextSelectionToolbar>());
        Finds.OneWidget(Find.ByType<SystemContextMenu>());
    }

    [Fact(DisplayName = "SearchAnchor viewOnClose function test")]
    public void SearchAnchorViewOnCloseFunctionTest()
    {
        using FrameworkDartTester tester = CreateTester();
        string name = "silva";
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: new SearchAnchor(
            viewOnClose: () =>
            {
                name = "Pedro";
            },
            builder: (_, controller) =>
            {
                return new IconButton(
                    icon: new Icon(Icons.Search),
                    onPressed: () =>
                    {
                        controller.OpenView();
                    });
            },
            suggestionsBuilder: (_, _) =>
            {
                return new(Enumerable.Range(0, 5)
                    .Select<int, Widget>(index =>
                    {
                        string item = $"item {index}";
                        return new ListTile(
                            leading: new Icon(Icons.History),
                            title: new Text(item),
                            trailing: new Icon(Icons.ChevronRight),
                            onTap: () => { });
                    })
                    .ToList());
            })))));

        // Open search view
        tester.Tap(Find.ByIcon(Icons.Search));
        tester.PumpAndSettle();
        Assert.Equal("silva", name);

        // Pop search view route
        tester.Tap(Find.ByKey(StandardComponentType.BackButton.Key()));
        tester.PumpAndSettle();
        Assert.Equal("Pedro", name);
    }

    [Fact(DisplayName = "SearchAnchor.bar viewOnClose function test")]
    public void SearchAnchorBarViewOnCloseFunctionTest()
    {
        using FrameworkDartTester tester = CreateTester();
        string name = "silva";

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: SearchAnchor.Bar(
            onClose: () =>
            {
                name = "Pedro";
            },
            suggestionsBuilder: (_, controller) =>
            {
                return new([
                    new ListTile(
                        title: new Text("item 0"),
                        onTap: () =>
                        {
                            controller.CloseView("item 0");
                        })
                ]);
            }))));

        // Open search view
        tester.Tap(Find.ByType<SearchBar>());
        tester.PumpAndSettle();
        Assert.Equal("silva", name);

        // Pop search view route
        tester.Tap(Find.ByKey(StandardComponentType.BackButton.Key()));
        tester.PumpAndSettle();
        Assert.Equal("Pedro", name);
    }

    [Fact(DisplayName = "SearchAnchor viewOnOpen is called when the search view is opened")]
    public void SearchAnchorViewOnOpenIsCalledWhenTheSearchViewIsOpened()
    {
        using FrameworkDartTester tester = CreateTester();
        string searchViewState = "Idle";
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: new SearchAnchor(
            viewOnClose: () =>
            {
                searchViewState = "Closed";
            },
            viewOnOpen: () =>
            {
                searchViewState = "Opened";
            },
            builder: (_, controller) =>
            {
                return new IconButton(
                    icon: new Icon(Icons.Search),
                    onPressed: () =>
                    {
                        controller.OpenView();
                    });
            },
            suggestionsBuilder: (_, _) =>
            {
                return new(Enumerable.Range(0, 5)
                    .Select<int, Widget>(index =>
                    {
                        string item = $"item {index}";
                        return new ListTile(
                            leading: new Icon(Icons.History),
                            title: new Text(item),
                            trailing: new Icon(Icons.ChevronRight),
                            onTap: () => { });
                    })
                    .ToList());
            })))));

        Finds.OneWidget(Find.ByIcon(Icons.Search));
        // Open search view.
        tester.Tap(Find.ByIcon(Icons.Search));
        tester.Pump();
        Assert.Equal("Opened", searchViewState);

        // Pop search view route.
        tester.Tap(Find.ByKey(StandardComponentType.BackButton.Key()));
        tester.Pump();
        Assert.Equal("Closed", searchViewState);
    }

    [Fact(DisplayName = "SearchAnchor.bar onOpen is called when the search view is opened")]
    public void SearchAnchorBarOnOpenIsCalledWhenTheSearchViewIsOpened()
    {
        using FrameworkDartTester tester = CreateTester();
        string searchViewState = "Idle";
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: SearchAnchor.Bar(
            onClose: () =>
            {
                searchViewState = "Closed";
            },
            onOpen: () =>
            {
                searchViewState = "Opened";
            },
            suggestionsBuilder: (_, _) =>
            {
                return new(Enumerable.Range(0, 5)
                    .Select<int, Widget>(index =>
                    {
                        string item = $"item {index}";
                        return new ListTile(
                            leading: new Icon(Icons.History),
                            title: new Text(item),
                            trailing: new Icon(Icons.ChevronRight),
                            onTap: () => { });
                    })
                    .ToList());
            })))));

        Finds.OneWidget(Find.ByIcon(Icons.Search));
        // Open search view.
        tester.Tap(Find.ByIcon(Icons.Search));
        tester.Pump();
        Assert.Equal("Opened", searchViewState);

        // Pop search view route.
        tester.Tap(Find.ByKey(StandardComponentType.BackButton.Key()));
        tester.Pump();
        Assert.Equal("Closed", searchViewState);
    }

    [Fact(DisplayName = "The last element of the suggestion list should be visible when scrolling to the end of list")]
    public void TheLastElementOfTheSuggestionListShouldBeVisibleWhenScrollingToTheEndOfList()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: SearchAnchor.Bar(suggestionsBuilder: (_, _) =>
        {
            return new(Enumerable.Range(0, 30)
                .Select<int, Widget>(index =>
                {
                    return new ListTile(
                        titleAlignment: ListTileTitleAlignment.Center,
                        title: new Text($"Item {index}"));
                })
                .ToList());
        })));

        // Open search view.
        tester.Tap(Find.ByIcon(Icons.Search));
        tester.PumpAndSettle();
        double fakeKeyboardHeight = 500.0;
        double physicalBottomPadding = fakeKeyboardHeight * tester.View.DevicePixelRatio;

        // Simulate the keyboard opening resizing the view.
        tester.View.ViewInsets = FakeViewPadding.Create(bottom: physicalBottomPadding);

        // Scroll down to the end of the list.
        Finds.OneWidget(Find.ByType<ListView>());
        tester.Fling(Find.ByType<ListView>(), new Offset(0, -5000.0), 5000);
        tester.PumpAndSettle();

        // The last item should not be hidden by the keyboard.
        double lastItemBottom = tester.GetRect(Find.Text("Item 29")).Bottom;
        double fakeKeyboardTop = tester.GetSize(Find.ByType<MaterialApp>()).Height - fakeKeyboardHeight;
        Assert.True(lastItemBottom <= fakeKeyboardTop);
    }

    [Fact(DisplayName = "smartDashesType and smartQuotesType are properly forwarded to inner text fields")]
    public void SmartDashesTypeAndSmartQuotesTypeAreProperlyForwardedToInnerTextFields()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: SearchAnchor.Bar(
            smartDashesType: SmartDashesType.Disabled,
            smartQuotesType: SmartQuotesType.Disabled,
            suggestionsBuilder: (_, _) =>
            {
                return new([]);
            }))));

        // Check anchor's text field.
        TextField anchorTextField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(SmartDashesType.Disabled, anchorTextField.SmartDashesType);
        Assert.Equal(SmartQuotesType.Disabled, anchorTextField.SmartQuotesType);

        // Open view and check view's text field.
        tester.Tap(Find.ByType<SearchBar>());
        tester.PumpAndSettle();

        Finder viewTextFieldFinder = Find.Descendant(
            of: Find.ByWidgetPredicate(widget => widget is ViewContent),
            matching: Find.ByType<TextField>());
        Finds.OneWidget(viewTextFieldFinder);
        TextField viewTextField = tester.Widget<TextField>(viewTextFieldFinder);
        Assert.Equal(SmartDashesType.Disabled, viewTextField.SmartDashesType);
        Assert.Equal(SmartQuotesType.Disabled, viewTextField.SmartQuotesType);
    }

    [Fact(DisplayName = "SearchAnchor does not crash at zero area")]
    public void SearchAnchorDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.View.PhysicalSize = Size.Zero;
        var controller = new SearchController();
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Center(child: new SearchAnchor(
            searchController: controller,
            builder: (_, _) => new Text("X"),
            suggestionsBuilder: (_, _) => new([new Text("Y")])))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<SearchAnchor>()));
        controller.Selection = TextSelection.Collapsed(offset: 0);
        tester.Pump();
        Finds.Widgets(Find.ByType<Text>());
    }

    [Fact(DisplayName = "SearchBar does not crash at zero area")]
    public void SearchBarDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.View.PhysicalSize = Size.Zero;
        var controller = new TextEditingController(text: "X");
        AddTearDown(() => controller.Dispose());
        tester.PumpWidget(new MaterialApp(home: new Center(child: new SearchBar(controller: controller))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<SearchBar>()));
        controller.Selection = TextSelection.Collapsed(offset: 0);
        tester.Pump();
        Finds.OneWidget(Find.Text("X"));
    }

    private static Finder FindTextField()
    {
        return Find.Descendant(of: Find.ByType<SearchBar>(), matching: Find.ByType<TextField>());
    }

    private static TextStyle? IconStyle(FrameworkDartTester tester, IconData icon)
    {
        RichText iconRichText = tester.Widget<RichText>(Find.Descendant(
            of: Find.ByIcon(icon),
            matching: Find.ByType<RichText>()));
        return iconRichText.Text.Style;
    }

    private static readonly Color PressedColor = MaterialColors.Red;

    private static readonly Color HoveredColor = MaterialColors.Orange;

    private static readonly Color FocusedColor = MaterialColors.Yellow;

    private static readonly Color DefaultColor = MaterialColors.Green;

    private static Color GetColor(IReadOnlySet<WidgetState> states)
    {
        if (states.Contains(WidgetState.Pressed))
        {
            return PressedColor;
        }
        if (states.Contains(WidgetState.Hovered))
        {
            return HoveredColor;
        }
        if (states.Contains(WidgetState.Focused))
        {
            return FocusedColor;
        }
        return DefaultColor;
    }

    private static ThemeData Theme => new ThemeData();

    private static readonly TextStyle? PressedStyle = Theme.TextTheme.BodyLarge?.CopyWith(color: PressedColor);

    private static readonly TextStyle? HoveredStyle = Theme.TextTheme.BodyLarge?.CopyWith(color: HoveredColor);

    private static readonly TextStyle? FocusedStyle = Theme.TextTheme.BodyLarge?.CopyWith(color: FocusedColor);

    private static TextStyle? GetTextStyle(IReadOnlySet<WidgetState> states)
    {
        if (states.Contains(WidgetState.Pressed))
        {
            return PressedStyle;
        }
        if (states.Contains(WidgetState.Hovered))
        {
            return HoveredStyle;
        }
        if (states.Contains(WidgetState.Focused))
        {
            return FocusedStyle;
        }
        return null;
    }

    private static TestGesture PointGestureToSearchBar(FrameworkDartTester tester)
    {
        Offset center = tester.GetCenter(Find.ByType<SearchBar>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);

        // On hovered.
        gesture.AddPointer();
        gesture.MoveTo(center);
        return gesture;
    }

    private static Finder FindViewContent()
    {
        return Find.ByWidgetPredicate(widget =>
        {
            return widget is ViewContent;
        });
    }

    private static Material.Material GetSearchViewMaterial(FrameworkDartTester tester)
    {
        return tester.Widget<Material.Material>(Find.Descendant(
            of: FindViewContent(),
            matching: Find.ByType<Material.Material>()).First);
    }
}
