using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/localizations_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class WidgetsLocalizationsUpstreamDartParityTests
{
    [Fact(DisplayName = "English translations exist for all WidgetsLocalizations properties")]
    public void EnglishTranslationsExistForAllWidgetsLocalizationsProperties()
    {
        using var tester = new FrameworkDartTester();
        WidgetsLocalizations localizations = new DefaultWidgetsLocalizations();

        Assert.NotNull(localizations.ReorderItemUp);
        Assert.NotNull(localizations.ReorderItemDown);
        Assert.NotNull(localizations.ReorderItemLeft);
        Assert.NotNull(localizations.ReorderItemRight);
        Assert.NotNull(localizations.ReorderItemToEnd);
        Assert.NotNull(localizations.ReorderItemToStart);
        Assert.NotNull(localizations.SearchResultsFound);
        Assert.NotNull(localizations.NoResultsFound);
        Assert.NotNull(localizations.CopyButtonLabel);
        Assert.NotNull(localizations.CutButtonLabel);
        Assert.NotNull(localizations.PasteButtonLabel);
        Assert.NotNull(localizations.SelectAllButtonLabel);
        Assert.NotNull(localizations.LookUpButtonLabel);
        Assert.NotNull(localizations.SearchWebButtonLabel);
        Assert.NotNull(localizations.ShareButtonLabel);
    }

    [Fact(DisplayName = "Locale is sent to engine if this is a top level Localizations")]
    public void LocaleIsSentToEngineIfThisIsATopLevelLocalizations()
    {
        using var tester = new FrameworkDartTester();
        var @delegate = new FakeLocalizationsDelegate();
        tester.PumpWidget(new Localizations(
            locale: new Locale("fo"),
            isApplicationLevel: true,
            delegates: [new WidgetsLocalizationsDelegate(), @delegate],
            child: new Text("loaded")));
        @delegate.Completer.SetResult("foo");
        tester.Idle();
        tester.Pump();
        Assert.Equal(new Locale("fo"), PlatformDispatcher.Instance.ApplicationLocale);
    }

    [DebugOnlyFact(DisplayName = "Localizations.localeOf throws when no localizations exist")]
    public void LocalizationsLocaleOfThrowsWhenNoLocalizationsExist()
    {
        using var tester = new FrameworkDartTester();
        var contextKey = new LabeledGlobalKey<State>("Test Key");
        tester.PumpWidget(new Container(key: contextKey));

        Assert.ThrowsAny<AssertionError>(() => Localizations.LocaleOf(contextKey.CurrentContext!));
    }

    [Fact(DisplayName = "Localizations.maybeLocaleOf returns null when no localizations exist")]
    public void LocalizationsMaybeLocaleOfReturnsNullWhenNoLocalizationsExist()
    {
        using var tester = new FrameworkDartTester();
        var contextKey = new LabeledGlobalKey<State>("Test Key");
        tester.PumpWidget(new Container(key: contextKey));

        Assert.Null(Localizations.MaybeLocaleOf(contextKey.CurrentContext!));
    }

    [Fact(DisplayName = "Semantics set locale semantics")]
    public void SetLocaleSemantics()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Localizations(
            locale: new Locale("fo"),
            delegates: [new WidgetsLocalizationsDelegate()],
            child: new Semantics(
                container: true,
                label: "1",
                explicitChildNodes: true,
                child: new Column(
                    children:
                    [
                        new Text("2"),
                        new Localizations(
                            locale: new Locale("zh"),
                            delegates: [new WidgetsLocalizationsDelegate()],
                            child: new Text("3")),
                    ]))));
        SemanticsNode node1 = tester.GetSemantics(Find.BySemanticsLabel("1"));
        Assert.Equal(new Locale("fo"), node1.GetSemanticsData().Locale);

        SemanticsNode node2 = tester.GetSemantics(Find.BySemanticsLabel("2"));
        Assert.Equal(new Locale("fo"), node2.GetSemanticsData().Locale);

        SemanticsNode node3 = tester.GetSemantics(Find.BySemanticsLabel("3"));
        Assert.Equal(new Locale("zh"), node3.GetSemanticsData().Locale);
    }

    [Fact(DisplayName = "Semantics application level does not set semantics")]
    public void ApplicationLevelDoesNotSetSemantics()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Localizations(
            locale: new Locale("fo"),
            isApplicationLevel: true,
            delegates: [new WidgetsLocalizationsDelegate()],
            child: new Semantics(
                container: true,
                label: "1",
                explicitChildNodes: true,
                child: new Column(children: [new Text("2"), new Text("3")]))));
        SemanticsNode node1 = tester.GetSemantics(Find.BySemanticsLabel("1"));
        Assert.Null(node1.GetSemanticsData().Locale);

        SemanticsNode node2 = tester.GetSemantics(Find.BySemanticsLabel("2"));
        Assert.Null(node2.GetSemanticsData().Locale);

        SemanticsNode node3 = tester.GetSemantics(Find.BySemanticsLabel("3"));
        Assert.Null(node3.GetSemanticsData().Locale);
    }

    private sealed class FakeLocalizationsDelegate : LocalizationsDelegate<string>
    {
        public TaskCompletionSource<string> Completer { get; } = new TaskCompletionSource<string>();

        public override bool IsSupported(Locale locale) => true;

        public override ValueTask<string> LoadTypedAsync(Locale locale) => new(Completer.Task);

        public override bool ShouldReload(LocalizationsDelegate old) => false;
    }

    private sealed class WidgetsLocalizationsDelegate : LocalizationsDelegate<WidgetsLocalizations>
    {
        public override bool IsSupported(Locale locale) => true;

        public override WidgetsLocalizations LoadTyped(Locale locale) =>
            DefaultWidgetsLocalizations.Load(locale);

        public override bool ShouldReload(LocalizationsDelegate old) => false;
    }
}
