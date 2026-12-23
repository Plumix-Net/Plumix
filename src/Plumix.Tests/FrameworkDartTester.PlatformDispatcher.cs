using Plumix.UI;
using Plumix.Widgets;

// C#-only test infrastructure: flutter_test's `TestPlatformDispatcher` and `FakeAccessibilityFeatures`
// (flutter/packages/flutter_test/lib/src/window.dart), reduced to the accessibility features, the text
// scale factor, `supportsShowingSystemContextMenu` and the text spacing overrides.

namespace Plumix.Tests;

internal sealed partial class FrameworkDartTester
{
    /// <summary>Dart's <c>tester.platformDispatcher</c>.</summary>
    public TestPlatformDispatcher PlatformDispatcher => TestPlatformDispatcher.Instance;

    /// <summary>
    /// The test values a test left behind go away with it, as <c>TestWidgetsFlutterBinding</c> resets
    /// its dispatcher between tests.
    /// </summary>
    private static void ResetPlatformDispatcherTestValues()
    {
        if (UI.PlatformDispatcher.Instance.HasAccessibilityFeaturesTestValue)
        {
            TestPlatformDispatcher.Instance.ClearAccessibilityFeaturesTestValue();
        }

        if (UI.PlatformDispatcher.Instance.HasTextScaleFactorTestValue)
        {
            TestPlatformDispatcher.Instance.ClearTextScaleFactorTestValue();
        }

        if (UI.PlatformDispatcher.Instance.HasPlatformBrightnessTestValue)
        {
            TestPlatformDispatcher.Instance.ClearPlatformBrightnessTestValue();
        }

        UI.PlatformDispatcher.Instance.EngineDevicePixelRatioOverride = null;
        TestPlatformDispatcher.Instance.ResetSupportsShowingSystemContextMenu();
        TestPlatformDispatcher.Instance.ClearNativeSpellCheckServiceDefined();
        TestPlatformDispatcher.Instance.ResetFocusedViewTestValues();
        if (UI.PlatformDispatcher.Instance.HasTextSpacingOverrideTestValues)
        {
            TestPlatformDispatcher.Instance.ClearTextSpacingOverrideTestValues();
        }
    }
}

/// <summary>
/// flutter_test's <c>TestPlatformDispatcher</c>: the real <see cref="PlatformDispatcher"/> with
/// properties a test can fake.
/// </summary>
/// <remarks>
/// Dart wraps the dispatcher and makes every test view report the wrapper as its
/// <c>platformDispatcher</c>. Plumix's views always report <see cref="PlatformDispatcher.Instance"/>, so
/// the wrapper writes its test values into that dispatcher, where the framework reads them.
/// </remarks>
internal sealed class TestPlatformDispatcher
{
    private readonly List<ViewFocusEvent> _testFocusEvents = [];
    private int? _currentlyFocusedViewId;

    private TestPlatformDispatcher() =>
        Dispatcher.ViewFocusChangeRequested += @event => _testFocusEvents.Add(@event);

    public static TestPlatformDispatcher Instance { get; } = new();

    private static PlatformDispatcher Dispatcher => PlatformDispatcher.Instance;

    /// <summary>
    /// Dart's <c>onViewFocusChange</c>: tells the framework, and this dispatcher, that the platform moved the
    /// focus of a view.
    /// </summary>
    public Action<ViewFocusEvent> OnViewFocusChange => @event =>
    {
        _currentlyFocusedViewId = @event.State == ViewFocusState.Focused ? @event.ViewId : null;
        WidgetsBinding.Instance.HandleViewFocusChanged(@event);
    };

    /// <summary>
    /// Dart's <c>testFocusEvents</c>: a copy of the requests made since the last
    /// <see cref="ResetFocusedViewTestValues"/>.
    /// </summary>
    public List<ViewFocusEvent> TestFocusEvents => [.. _testFocusEvents];

    /// <summary>Dart's <c>resetFocusedViewTestValues</c>.</summary>
    public void ResetFocusedViewTestValues()
    {
        if (_currentlyFocusedViewId is { } viewId)
        {
            OnViewFocusChange(new ViewFocusEvent(viewId, ViewFocusState.Unfocused, ViewFocusDirection.Undefined));
        }

        _testFocusEvents.Clear();
    }

    /// <summary>
    /// Dart's <c>accessibilityFeatures</c>: the test value if one is set, otherwise the real
    /// dispatcher's, whose default (no flag reported) has <c>supportsAnnounce</c> on.
    /// </summary>
    public AccessibilityFeatures AccessibilityFeatures => Dispatcher.AccessibilityFeatures;

    /// <summary>
    /// Dart's <c>accessibilityFeaturesTestValue</c> setter: hides the real
    /// <see cref="AccessibilityFeatures"/> and invokes <see cref="OnAccessibilityFeaturesChanged"/>.
    /// Consider <see cref="FakeAccessibilityFeatures"/> to provide specific values.
    /// </summary>
    public AccessibilityFeatures AccessibilityFeaturesTestValue
    {
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            Dispatcher.SetAccessibilityFeaturesTestValue(value);
        }
    }

    /// <summary>
    /// Dart's <c>clearAccessibilityFeaturesTestValue</c>: the real value shows again and
    /// <see cref="OnAccessibilityFeaturesChanged"/> is invoked.
    /// </summary>
    public void ClearAccessibilityFeaturesTestValue() => Dispatcher.SetAccessibilityFeaturesTestValue(null);

    /// <summary>Dart's <c>onAccessibilityFeaturesChanged</c>, forwarded to the real dispatcher.</summary>
    public Action? OnAccessibilityFeaturesChanged
    {
        get => Dispatcher.OnAccessibilityFeaturesChanged;
        set => Dispatcher.OnAccessibilityFeaturesChanged = value;
    }

    /// <summary>Dart's <c>textScaleFactor</c>: the test value if one is set, otherwise the real one.</summary>
    public double TextScaleFactor => Dispatcher.TextScaleFactor;

    /// <summary>
    /// Dart's <c>textScaleFactorTestValue</c> setter: hides the real <see cref="TextScaleFactor"/> and
    /// invokes <c>onTextScaleFactorChanged</c>.
    /// </summary>
    public double TextScaleFactorTestValue
    {
        set => Dispatcher.SetTextScaleFactorTestValue(value);
    }

    /// <summary>
    /// Dart's <c>clearTextScaleFactorTestValue</c>: the real value shows again and
    /// <c>onTextScaleFactorChanged</c> is invoked.
    /// </summary>
    public void ClearTextScaleFactorTestValue() => Dispatcher.SetTextScaleFactorTestValue(null);

    /// <summary>
    /// Dart's <c>platformBrightnessTestValue</c> setter: hides the real <c>platformBrightness</c> and invokes
    /// <c>onPlatformBrightnessChanged</c>.
    /// </summary>
    public Brightness PlatformBrightnessTestValue
    {
        set => Dispatcher.SetPlatformBrightnessTestValue(value);
    }

    /// <summary>Dart's <c>clearPlatformBrightnessTestValue</c>.</summary>
    public void ClearPlatformBrightnessTestValue() => Dispatcher.SetPlatformBrightnessTestValue(null);

    /// <summary>
    /// Dart's <c>supportsShowingSystemContextMenu</c>: the test value if one is set, otherwise the real
    /// dispatcher's. Setting it notifies nobody, as in Dart.
    /// </summary>
    public bool SupportsShowingSystemContextMenu
    {
        get => Dispatcher.SupportsShowingSystemContextMenu;
        set => Dispatcher.SetSupportsShowingSystemContextMenuTestValue(value);
    }

    /// <summary>Dart's <c>resetSupportsShowingSystemContextMenu</c>.</summary>
    public void ResetSupportsShowingSystemContextMenu() =>
        Dispatcher.SetSupportsShowingSystemContextMenuTestValue(null);

    /// <summary>Dart's <c>nativeSpellCheckServiceDefinedTestValue</c> setter.</summary>
    public bool NativeSpellCheckServiceDefinedTestValue
    {
        set => Dispatcher.SetNativeSpellCheckServiceDefinedTestValue(value);
    }

    /// <summary>Dart's <c>clearNativeSpellCheckServiceDefined</c>.</summary>
    public void ClearNativeSpellCheckServiceDefined() =>
        Dispatcher.SetNativeSpellCheckServiceDefinedTestValue(null);

    /// <summary>Dart's <c>onMetricsChanged</c>, forwarded to the real dispatcher.</summary>
    public Action? OnMetricsChanged
    {
        get => Dispatcher.OnMetricsChanged;
        set => Dispatcher.OnMetricsChanged = value;
    }

    /// <summary>Dart's <c>lineHeightScaleFactorOverride</c>: the test value over the real one.</summary>
    public double? LineHeightScaleFactorOverride => Dispatcher.LineHeightScaleFactorOverride;

    /// <summary>
    /// Dart's <c>lineHeightScaleFactorOverrideTestValue</c> setter: a <see langword="null"/> value forces
    /// the override to read <see langword="null"/>; invokes <see cref="OnMetricsChanged"/>.
    /// </summary>
    public double? LineHeightScaleFactorOverrideTestValue
    {
        set => Dispatcher.SetLineHeightScaleFactorOverrideTestValue(value);
    }

    /// <summary>Dart's <c>clearLineHeightScaleFactorOverrideTestValue</c>.</summary>
    public void ClearLineHeightScaleFactorOverrideTestValue() =>
        Dispatcher.ClearLineHeightScaleFactorOverrideTestValue();

    /// <summary>Dart's <c>letterSpacingOverride</c>: the test value over the real one.</summary>
    public double? LetterSpacingOverride => Dispatcher.LetterSpacingOverride;

    /// <summary>Dart's <c>letterSpacingOverrideTestValue</c> setter.</summary>
    public double? LetterSpacingOverrideTestValue
    {
        set => Dispatcher.SetLetterSpacingOverrideTestValue(value);
    }

    /// <summary>Dart's <c>clearLetterSpacingOverrideTestValue</c>.</summary>
    public void ClearLetterSpacingOverrideTestValue() => Dispatcher.ClearLetterSpacingOverrideTestValue();

    /// <summary>Dart's <c>wordSpacingOverride</c>: the test value over the real one.</summary>
    public double? WordSpacingOverride => Dispatcher.WordSpacingOverride;

    /// <summary>Dart's <c>wordSpacingOverrideTestValue</c> setter.</summary>
    public double? WordSpacingOverrideTestValue
    {
        set => Dispatcher.SetWordSpacingOverrideTestValue(value);
    }

    /// <summary>Dart's <c>clearWordSpacingOverrideTestValue</c>.</summary>
    public void ClearWordSpacingOverrideTestValue() => Dispatcher.ClearWordSpacingOverrideTestValue();

    /// <summary>Dart's <c>paragraphSpacingOverride</c>: the test value over the real one.</summary>
    public double? ParagraphSpacingOverride => Dispatcher.ParagraphSpacingOverride;

    /// <summary>Dart's <c>paragraphSpacingOverrideTestValue</c> setter.</summary>
    public double? ParagraphSpacingOverrideTestValue
    {
        set => Dispatcher.SetParagraphSpacingOverrideTestValue(value);
    }

    /// <summary>Dart's <c>clearParagraphSpacingOverrideTestValue</c>.</summary>
    public void ClearParagraphSpacingOverrideTestValue() => Dispatcher.ClearParagraphSpacingOverrideTestValue();

    /// <summary>The four text spacing clears <c>clearAllTestValues</c> runs.</summary>
    public void ClearTextSpacingOverrideTestValues()
    {
        ClearLineHeightScaleFactorOverrideTestValue();
        ClearLetterSpacingOverrideTestValue();
        ClearWordSpacingOverrideTestValue();
        ClearParagraphSpacingOverrideTestValue();
    }

    /// <summary>Dart's <c>clearAllTestValues</c>, for the values this harness can fake.</summary>
    public void ClearAllTestValues()
    {
        ClearTextScaleFactorTestValue();
        ClearAccessibilityFeaturesTestValue();
        ClearTextSpacingOverrideTestValues();
    }
}

/// <summary>
/// flutter_test's <c>FakeAccessibilityFeatures</c>: a test version of <see cref="AccessibilityFeatures"/>
/// in which specific features may be enabled. By default, all features are disabled; for an instance
/// where all of them are enabled, see <see cref="AllOn"/>.
/// </summary>
/// <remarks>
/// Dart's class <c>implements AccessibilityFeatures</c>; C# derives from it and overrides every
/// getter. Unlike the real class, <see cref="SupportsAnnounce"/> defaults to <see langword="false"/>.
/// </remarks>
internal sealed class FakeAccessibilityFeatures : AccessibilityFeatures
{
    /// <summary>An instance of <see cref="AccessibilityFeatures"/> where all the features are enabled.</summary>
    public static readonly FakeAccessibilityFeatures AllOn = new(
        accessibleNavigation: true,
        invertColors: true,
        disableAnimations: true,
        boldText: true,
        reduceMotion: true,
        highContrast: true,
        onOffSwitchLabels: true,
        supportsAnnounce: true,
        autoPlayAnimatedImages: true,
        autoPlayVideos: true,
        deterministicCursor: true);

    /// <summary>Creates a test instance of <see cref="AccessibilityFeatures"/>; all features disabled by default.</summary>
    public FakeAccessibilityFeatures(
        bool accessibleNavigation = false,
        bool invertColors = false,
        bool disableAnimations = false,
        bool boldText = false,
        bool reduceMotion = false,
        bool highContrast = false,
        bool onOffSwitchLabels = false,
        bool supportsAnnounce = false,
        bool autoPlayAnimatedImages = false,
        bool autoPlayVideos = false,
        bool deterministicCursor = false)
    {
        AccessibleNavigation = accessibleNavigation;
        InvertColors = invertColors;
        DisableAnimations = disableAnimations;
        BoldText = boldText;
        ReduceMotion = reduceMotion;
        HighContrast = highContrast;
        OnOffSwitchLabels = onOffSwitchLabels;
        SupportsAnnounce = supportsAnnounce;
        AutoPlayAnimatedImages = autoPlayAnimatedImages;
        AutoPlayVideos = autoPlayVideos;
        DeterministicCursor = deterministicCursor;
    }

    public override bool AccessibleNavigation { get; }

    public override bool InvertColors { get; }

    public override bool DisableAnimations { get; }

    public override bool BoldText { get; }

    public override bool ReduceMotion { get; }

    public override bool HighContrast { get; }

    public override bool OnOffSwitchLabels { get; }

    public override bool SupportsAnnounce { get; }

    public override bool AutoPlayAnimatedImages { get; }

    public override bool AutoPlayVideos { get; }

    public override bool DeterministicCursor { get; }

    public override bool Equals(AccessibilityFeatures? other)
    {
        if (other is null || other.GetType() != GetType())
        {
            return false;
        }

        return other is FakeAccessibilityFeatures fake
               && fake.AccessibleNavigation == AccessibleNavigation
               && fake.InvertColors == InvertColors
               && fake.DisableAnimations == DisableAnimations
               && fake.BoldText == BoldText
               && fake.ReduceMotion == ReduceMotion
               && fake.HighContrast == HighContrast
               && fake.OnOffSwitchLabels == OnOffSwitchLabels
               && fake.SupportsAnnounce == SupportsAnnounce
               && fake.AutoPlayAnimatedImages == AutoPlayAnimatedImages
               && fake.AutoPlayVideos == AutoPlayVideos
               && fake.DeterministicCursor == DeterministicCursor;
    }

    public override bool Equals(object? obj) => Equals(obj as AccessibilityFeatures);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(AccessibleNavigation);
        hash.Add(InvertColors);
        hash.Add(DisableAnimations);
        hash.Add(BoldText);
        hash.Add(ReduceMotion);
        hash.Add(HighContrast);
        hash.Add(OnOffSwitchLabels);
        hash.Add(SupportsAnnounce);
        hash.Add(AutoPlayAnimatedImages);
        hash.Add(AutoPlayVideos);
        hash.Add(DeterministicCursor);
        return hash.ToHashCode();
    }
}
