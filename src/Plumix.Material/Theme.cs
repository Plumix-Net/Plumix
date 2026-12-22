using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/theme.dart

public sealed class ThemeDataTween : Tween<ThemeData>
{
    public ThemeDataTween(ThemeData? begin = null, ThemeData? end = null)
    {
        Begin = begin;
        End = end;
    }

    public override ThemeData Lerp(double t) => ThemeData.Lerp(Begin!, End!, t);
}

public sealed class Theme : StatelessWidget
{
    private static ThemeData? _cachedFallbackTheme;

    public Theme(
        ThemeData data,
        Widget child,
        Key? key = null) : base(key)
    {
        Data = data;
        Child = child;
    }

    public ThemeData Data { get; }

    public Widget Child { get; }

    // Dart's `Theme._fallbackTheme`: `ThemeData.fallback()`, cached until the target platform changes.
    private static ThemeData FallbackTheme
    {
        get
        {
            ThemeData? cached = _cachedFallbackTheme;
            if (cached is null || cached.Platform != PlatformDefaults.TargetPlatform)
            {
                cached = ThemeData.Fallback;
                _cachedFallbackTheme = cached;
            }

            return cached;
        }
    }

    public static ThemeData Of(BuildContext context)
    {
        InheritedMaterialTheme? inheritedTheme = context.DependOnInheritedWidgetOfExactType<InheritedMaterialTheme>();
        InheritedCupertinoTheme? inheritedCupertinoTheme =
            context.DependOnInheritedWidgetOfExactType<InheritedCupertinoTheme>();
        ThemeData data = inheritedTheme?.Theme.Data
                         ?? (inheritedCupertinoTheme is not null
                             ? new CupertinoBasedMaterialThemeData(
                                 inheritedCupertinoTheme.Theme.Data).MaterialTheme
                             : FallbackTheme);
        return Localize(data, context);
    }

    // Dart's `Theme._inheritedCupertinoThemeData`.
    private CupertinoThemeData InheritedCupertinoThemeData(BuildContext context)
    {
        InheritedCupertinoTheme? inheritedTheme = context.DependOnInheritedWidgetOfExactType<InheritedCupertinoTheme>();
        return (inheritedTheme?.Theme.Data ?? new MaterialBasedCupertinoThemeData(Data))
            .ResolveFrom(context);
    }

    /// <summary>
    /// Dart's <c>Theme.brightnessOf</c>: the brightness descendant Material widgets should use,
    /// falling back to <see cref="MediaQuery.PlatformBrightnessOf"/> when no ancestor theme
    /// declares one.
    /// </summary>
    public static Brightness BrightnessOf(BuildContext context)
    {
        InheritedMaterialTheme? inheritedTheme = context.DependOnInheritedWidgetOfExactType<InheritedMaterialTheme>();
        return inheritedTheme?.Theme.Data.Brightness ?? MediaQuery.PlatformBrightnessOf(context);
    }

    /// <summary>
    /// Dart's <c>Theme.maybeBrightnessOf</c>: like <see cref="BrightnessOf"/>, but null when
    /// neither an ancestor theme nor a <see cref="MediaQuery"/> declares a brightness.
    /// </summary>
    public static Brightness? MaybeBrightnessOf(BuildContext context)
    {
        InheritedMaterialTheme? inheritedTheme = context.DependOnInheritedWidgetOfExactType<InheritedMaterialTheme>();
        return inheritedTheme?.Theme.Data.Brightness ?? MediaQuery.MaybePlatformBrightnessOf(context);
    }

    // Dart's `Theme._wrapsWidgetThemes`: the inherited themes in the widgets library cannot infer
    // their values from a Material `Theme`, so the subtree is wrapped in the widget-library themes
    // that carry them. The text style is not among them - `Material` installs it.
    private Widget WrapsWidgetThemes(BuildContext context, Widget child)
    {
        DefaultSelectionStyle selectionStyle = DefaultSelectionStyle.Of(context);
        return new IconTheme(
            data: Data.IconTheme,
            child: new DefaultSelectionStyle(
                selectionColor: Data.TextSelectionTheme.SelectionColor ?? selectionStyle.SelectionColor,
                cursorColor: Data.TextSelectionTheme.CursorColor ?? selectionStyle.CursorColor,
                child: child));
    }

    public override Widget Build(BuildContext context)
    {
        return new InheritedMaterialTheme(
            theme: this,
            child: new CupertinoTheme(
                // If a CupertinoThemeData doesn't exist, we're using a MaterialBasedCupertinoThemeData
                // here instead of a CupertinoThemeData because it defers some properties to the
                // Material ThemeData.
                data: InheritedCupertinoThemeData(context),
                child: WrapsWidgetThemes(context, Child)));
    }

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new DiagnosticsProperty<ThemeData>("data", Data, showName: false));
    }

    private static ThemeData Localize(ThemeData data, BuildContext context)
    {
        MaterialLocalizations? localizations = Localizations.MaybeOf<MaterialLocalizations>(context);
        ScriptCategory category = localizations?.ScriptCategory ?? ScriptCategory.EnglishLike;
        return ThemeData.Localize(data, data.Typography.GeometryThemeFor(category));
    }
}

/// <summary>Provides a <see cref="Theme"/> to the widgets below it. Dart's <c>_InheritedTheme</c>.</summary>
public sealed class InheritedMaterialTheme : InheritedTheme
{
    public InheritedMaterialTheme(Theme theme, Widget child, Key? key = null) : base(child, key)
    {
        Theme = theme ?? throw new ArgumentNullException(nameof(theme));
    }

    public Theme Theme { get; }

    public override Widget Wrap(BuildContext context, Widget child)
    {
        return new Theme(Theme.Data, child);
    }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        return !Equals(((InheritedMaterialTheme)oldWidget).Theme.Data, Theme.Data);
    }
}

public sealed class AnimatedTheme : StatefulWidget
{
    public static TimeSpan DefaultDuration { get; } = TimeSpan.FromMilliseconds(200);

    public AnimatedTheme(
        ThemeData data,
        Widget child,
        TimeSpan? duration = null,
        Curve? curve = null,
        Action? onEnd = null,
        Key? key = null) : base(key)
    {
        TimeSpan effectiveDuration = duration ?? DefaultDuration;
        if (effectiveDuration < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(duration));
        }

        Data = data ?? throw new ArgumentNullException(nameof(data));
        Child = child ?? throw new ArgumentNullException(nameof(child));
        Duration = effectiveDuration;
        Curve = curve ?? Curves.Linear;
        OnEnd = onEnd;
    }

    public ThemeData Data { get; }

    public Widget Child { get; }

    public TimeSpan Duration { get; }

    public Curve Curve { get; }

    public Action? OnEnd { get; }

    public override State CreateState() => new AnimatedThemeState();

    private sealed class AnimatedThemeState : State<AnimatedTheme>
    {
        private AnimationController? _controller;
        private ThemeData _begin = null!;
        private ThemeData _end = null!;

        private AnimatedTheme CurrentWidget => (AnimatedTheme)StateWidget;

        public override void InitState()
        {
            _begin = _end = CurrentWidget.Data;
            _controller = new AnimationController(duration: CurrentWidget.Duration, vsync: this)
            {
                Curve = CurrentWidget.Curve,
            };
            _controller.Changed += HandleChanged;
            _controller.Completed += HandleCompleted;
        }

        public override void DidUpdateWidget(AnimatedTheme oldWidget)
        {
            _controller!.Duration = CurrentWidget.Duration;
            _controller.Curve = CurrentWidget.Curve;
            ThemeData current = ThemeData.Lerp(_begin, _end, _controller.Evaluate());
            if (!Equals(CurrentWidget.Data, _end))
            {
                _begin = current;
                _end = CurrentWidget.Data;
                _controller.Forward(from: 0.0);
            }
        }

        public override Widget Build(BuildContext context)
        {
            ThemeData data = ThemeData.Lerp(_begin, _end, _controller!.Evaluate());
            return new Theme(data, CurrentWidget.Child);
        }

        public override void Dispose()
        {
            _controller!.Changed -= HandleChanged;
            _controller.Completed -= HandleCompleted;
            _controller.Dispose();
            _controller = null;

            base.Dispose();
        }

        private void HandleChanged()
        {
            if (Mounted)
            {
                SetState(() => { });
            }
        }

        private void HandleCompleted()
        {
            if (Mounted)
            {
                SetState(() => { });
                CurrentWidget.OnEnd?.Invoke();
            }
        }
    }
}
