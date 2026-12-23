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

// Dart parity source: flutter/packages/flutter/test/widgets/value_listenable_builder_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ValueListenableBuilderUpstreamDartParityTests : UpstreamDartTestBase
{
    private SpyStringValueNotifier _valueListenable = null!;

    private Widget _textBuilderUnderTest = null!;

    private static Widget BuilderForValueListenable(IValueListenable<string?> valueListenable)
    {
        return new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ValueListenableBuilder<string?>(
                valueListenable: valueListenable,
                builder: (context, value, child) =>
                {
                    if (value == null)
                    {
                        return new Placeholder();
                    }
                    return new Text(value);
                }));
    }

    private void SetUp()
    {
        _valueListenable = new SpyStringValueNotifier(null);
        _textBuilderUnderTest = BuilderForValueListenable(_valueListenable);
    }

    private void TearDown()
    {
        _valueListenable.Dispose();
    }

    [Fact(DisplayName = "Null value is ok")]
    public void NullValueIsOk()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        tester.PumpWidget(_textBuilderUnderTest);

        Finds.OneWidget(Find.ByType<Placeholder>());
    }

    [Fact(DisplayName = "Widget builds with initial value")]
    public void WidgetBuildsWithInitialValue()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        var valueListenable = new SpyStringValueNotifier("Bachman");

        tester.PumpWidget(BuilderForValueListenable(valueListenable));

        Finds.OneWidget(Find.Text("Bachman"));
    }

    [Fact(DisplayName = "Widget updates when value changes")]
    public void WidgetUpdatesWhenValueChanges()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        tester.PumpWidget(_textBuilderUnderTest);

        _valueListenable.Value = "Gilfoyle";
        tester.Pump();
        Finds.OneWidget(Find.Text("Gilfoyle"));

        _valueListenable.Value = "Dinesh";
        tester.Pump();
        Finds.Nothing(Find.Text("Gilfoyle"));
        Finds.OneWidget(Find.Text("Dinesh"));
    }

    [Fact(DisplayName = "Can change listenable")]
    public void CanChangeListenable()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        tester.PumpWidget(_textBuilderUnderTest);

        _valueListenable.Value = "Gilfoyle";
        tester.Pump();
        Finds.OneWidget(Find.Text("Gilfoyle"));

        var differentListenable = new SpyStringValueNotifier("Hendricks");

        tester.PumpWidget(BuilderForValueListenable(differentListenable));

        Finds.Nothing(Find.Text("Gilfoyle"));
        Finds.OneWidget(Find.Text("Hendricks"));
    }

    [Fact(DisplayName = "Stops listening to old listenable after changing listenable")]
    public void StopsListeningToOldListenableAfterChangingListenable()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        tester.PumpWidget(_textBuilderUnderTest);

        _valueListenable.Value = "Gilfoyle";
        tester.Pump();
        Finds.OneWidget(Find.Text("Gilfoyle"));

        var differentListenable = new SpyStringValueNotifier("Hendricks");

        tester.PumpWidget(BuilderForValueListenable(differentListenable));

        Finds.Nothing(Find.Text("Gilfoyle"));
        Finds.OneWidget(Find.Text("Hendricks"));

        // Change value of the (now) disconnected listenable.
        _valueListenable.Value = "Big Head";

        Finds.Nothing(Find.Text("Gilfoyle"));
        Finds.Nothing(Find.Text("Big Head"));
        Finds.OneWidget(Find.Text("Hendricks"));
    }

    [Fact(DisplayName = "Self-cleans when removed")]
    public void SelfCleansWhenRemoved()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        tester.PumpWidget(_textBuilderUnderTest);

        _valueListenable.Value = "Gilfoyle";
        tester.Pump();
        Finds.OneWidget(Find.Text("Gilfoyle"));

        tester.PumpWidget(new Placeholder());

        Finds.Nothing(Find.Text("Gilfoyle"));
        Assert.False(_valueListenable.HasListenersForTest);
    }

    [Fact(DisplayName = "ValueListenableBuilder does not crash at zero area")]
    public void ValueListenableBuilderDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        tester.View.PhysicalSize = Size.Zero;
        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new ValueListenableBuilder<string?>(
            valueListenable: _valueListenable,
            builder: (context, value, child) => new Placeholder()))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType(typeof(ValueListenableBuilder<string?>))));
    }

    private sealed class SpyStringValueNotifier : ValueNotifier<string?>
    {
        public SpyStringValueNotifier(string? value) : base(value)
        {
        }

        public bool HasListenersForTest => HasListeners;
    }
}
