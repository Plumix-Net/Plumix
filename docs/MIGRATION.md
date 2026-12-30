# Migration guide

Updated 2026-12-30. The newest version comes first.

## 3.50.4 (from 3.47.0.N)

Update the packages compiled against the core together with it: `Plumix.Material` 1.14.0.1, `Plumix.Cupertino` 1.1.8.1,
`Plumix.GoogleSignIn` 7.2.0-rc.3 and `Plumix.SignInWithApple` 8.2.0-rc.2. Older builds of them fail at run time with
`MissingMethodException`; the published `Provider`, `Bloc`, `Slang` and `InAppPurchase` packages keep working.

| Before | After |
|---|---|
| `new IgnorePointer(ignoringSemantics: ...)`; also `AbsorbPointer`, `SliverIgnorePointer` | wrap the child in `ExcludeSemantics` |
| `RegularWindow`, `RegularWindowController`, `RegularWindowControllerDelegate` | `Window`, `WindowController`, `WindowControllerDelegate` |
| `XxxWindowController.SizedToContent(...)` | `ShrinkWrap(...)` |
| `WindowingOwner.CreateRegularWindowController` | `CreateWindowController` |
| `new WindowManager(child: ...)` | `new WindowManager(initialWindows: [...])` |

- `Plumix.Widgets.Window` is new: a file that also imports `Avalonia.Controls` or `Android.Views` needs an alias, such
  as `using Window = Avalonia.Controls.Window;`.
- With windowing enabled, `ShowDialog` stays in the window that shows it. Create a `DialogWindow` for a native one.
- A subclass of `ScrollPhysics` with its own fields overrides `ShouldUpdate`, or changing them on a live list has no
  effect.
- Text selection highlights hug the text. For the old look pass `selectionWidthStyle: BoxWidthStyle.Max`.

## 3.47.0 (from 3.47.0-preview.N)

The stable release makes the public API follow Flutter's. Most changes are renames the compiler points at; the
full list is in `CHANGELOG.md` under the `Breaking:` prefix.

| Before | After |
|---|---|
| `CustomPainter.Paint(PaintingContext context, Size size)` | `Paint(Canvas canvas, Size size)`; also `ShapeBorder`, `BoxBorder`, `BoxPainter` |
| `TextInputActionType` | `TextInputAction` |
| `BlendMode.SourceOver`, `SourceIn`, `DestinationOut`, ... | `BlendMode.SrcOver`, `SrcIn`, `DstOut`, ... |
| `Container.PaddingInsets` | `Container.Padding` |
| `BoxDecoration.BoxShadows` | `BoxDecoration.BoxShadow` |
| `EdgeInsetsGeometry.DirectionalOnly(...)` | `EdgeInsetsGeometry.Directional(...)`; same for `BorderRadiusGeometry` |
| `CustomSingleChildLayout.LayoutDelegate` | `Delegate` |
| `TruncatingDivide` | `TruncateDivide` |
| `BorderRadius.TopLeft` and the other corners as `double` | as `Radius` |
| `Scaffold.HasDrawerOf` | `Scaffold.HasDrawer` |
| `AnimationController.Behavior` | `AnimationController.AnimationBehavior` |
| `MediaQuery.WithNoTextScaling(context, child)` | `MediaQuery.WithNoTextScaling(child)` |
| `SnackBar.CreateAnimationController()`, `MaterialBanner.CreateAnimationController()` | pass the `vsync` |
| `Scrollbar`, `CupertinoScrollbar`, `ScrollbarThemeData` radius as `double` | as `Radius` |
| `OverlayWidgetBuilder` | `WidgetBuilder` |
| `IconButton.StyleFrom(shape: BorderRadius.Circular(r))` | `shape: new RoundedRectangleBorder(borderRadius: ...)` |
| `SemanticsNode.GlobalRect` | apply `Transform` to `Rect` up the `Parent` chain with `MatrixUtils.TransformRect` |
| `SearchDelegate.Close(result)`, `ShowResults()`; optional `BuildLeading`/`BuildActions` | pass `context`; both abstract |
| `MaterialTextTheme`; non-null `TextTheme` styles | `TextTheme`; styles are nullable (`textTheme.BodyMedium!`) |
| `FloatingLabelAlignment` enum | class with the static values `Start` and `Center` |
| two equal `CharacterActivator`s as one key | they compare by identity: reuse the instance |
| `new Navigator(initialRouteName: "/a")`; `initialRoute` as a `Route` | `initialRoute: "/a"`; build routes in `onGenerateRoute` or `pages` |
| `RouteData` | `onGenerateRoute` gets the whole name, query included: parse `settings.Name` |
| `RadioGroupRegistry<T>` as a base class | an interface |
| `locale.ToString()` as `en-US` | `en_US`; use `ToLanguageTag()` for `en-US` |
| `DefaultSpellCheckService.PlatformHandler` | implement `ISpellCheckService`, or answer `SystemChannels.SpellCheck` |
| `new ExtendSelectionToNextWordBoundaryIntent(..., collapseAtReversal: ...)` | drop the argument |
| `new ScrollController(physics: ...)` | pass `physics` to the scroll view |
| `ScrollController.AnimateTo(offset, duration)` | also pass a `curve` |
| `ImageTargetPlatform`, `ImageConfiguration` with a `CultureInfo` | `TargetPlatform`, `Locale` |
| `ImageProvider.LoadImage(key)` | `LoadImage(key, decode)` |
| `new RenderParagraph(text) { ... }` | every setting is a constructor parameter; `textDirection` is required |
| `TextParentData.InlineOffset` | `Offset`, null before layout |
| `RenderObject.CreateCompositedLayer` | `UpdateCompositedLayer(oldLayer)` creates and configures the layer |
| `RenderUnconstrainedBox` | `RenderConstraintsTransformBox` |
| `ImageFilter.Blur(...).TileMode` as non-null | nullable: null means decal, or mirror for a backdrop |
| `SemanticsConfiguration.IsSelected` as `bool?` | `bool` |
| `WidgetStateBorderSide.Lerp(a, b, t)` with sides | takes and returns `WidgetStateProperty<BorderSide?>?` |
| `FutureBuilder<T>.DebugRethrowError` | `FutureBuilder.DebugRethrowError` |

Behavior to check:

- `TextField`, `Radio`, `Drawer`, `BottomNavigationBar` and menus require the ancestors Flutter requires
  (`Material`, `MediaQuery`, `Overlay`) and say so in debug builds.
- A missing `Directionality` throws where Flutter throws.
- An `OverlayEntry` must be removed before it is disposed, even after its `Overlay` is gone.
- Argument checks that threw `ArgumentException` or `InvalidOperationException` are Dart's asserts now: an
  `AssertionError` or `FlutterError` in debug builds, no check in release builds.
- Code after `await Navigator.Push(...)` or `await ShowDialog(...)` runs once the pop is complete.
- `new BorderSide()` is a black side of width 1; an empty side is `BorderSide.None`.
- `RawTooltip` and `Tooltip` need an `Overlay` ancestor.
- `Theme.Of` without a `Theme` ancestor returns a fallback theme for the current platform.
- `RawImage` and `RenderImage` dispose the image they are given: pass `image.Clone()` to keep using yours.
- Popping a typed route with a result of another type throws in debug builds.
- A missing asset throws `FlutterError`, not `FileNotFoundException`.
- A state that is disposed with an active `AnimationController` or ticker reports it in debug builds.
- `EditableText` needs a `MediaQuery` ancestor and `SliverReorderableList` an `Overlay`; debug builds say so.

## 3.47.0-preview.1

- `Plumix.Avalonia.Android` (`PlumixMainActivity`) and `AndroidActivityDelegate` are removed. An Avalonia Android
  head moves to the native host: reference `Plumix.Android`, derive the Activity from `PlumixActivity`, return the
  app from `CreateApp()` and drop the Avalonia `Application` (see 1.0.0-preview.6 below).

## 1.0.0-preview.6

- The Android host on Avalonia is now the package `Plumix.Avalonia.Android` with the namespace
  `Plumix.Avalonia.Android` (`PlumixMainActivity` is unchanged): an Avalonia Android head replaces the
  `Plumix.Android` package reference and `using Plumix.Android;`. The name `Plumix.Android` now belongs to the native
  host without Avalonia: derive the Activity from `PlumixActivity`, return the app from `CreateApp()` and drop the
  Avalonia `Application`; it renders through `Plumix.Impeller`.

- `Plumix` no longer brings Avalonia, SkiaSharp or HarfBuzzSharp with it; `Plumix.Avalonia` does. Applications
  already reference `Plumix.Avalonia` and are unaffected. A library that references only `Plumix` and also uses
  Avalonia directly (calls `Dispatcher.UIThread`, say) adds `Plumix.Avalonia` or the Avalonia packages it uses;
  framework code can marshal to the UI thread with `EventLoop.IsFrameworkThread`/`EventLoop.ScheduleMicrotask`.
- Such a library's `AvaloniaResource` items are no longer compiled, since Avalonia's build targets come with
  Avalonia. Embed package assets as `EmbeddedResource` with `LogicalName` equal to the asset path
  (`Assets/Fonts/MyIcons.ttf`); `packages/<assembly>/<path>` then resolves through `PlatformAssetBundle` without a
  host, as the Material and Cupertino icon fonts do.

## 1.0.0-preview.5 (from preview.4)

Before 1.0 the public API of `Plumix`, `Plumix.Material` and `Plumix.Cupertino` stopped naming Avalonia types, so the
widget API can outlive the Avalonia host. Hosting moved to a new package, `Plumix.Avalonia`. Most widget code
compiles unchanged; the sections below list what does not.

### Packages

- Add `Plumix.Avalonia` to the application project (desktop, browser, iOS). It holds `PlumixApplication`,
  `PlumixHost`, `WidgetHost` and `PlumixOptions`, still in the `Plumix` namespace. Android uses the native host
  `Plumix.Android` instead (see above).
- `PlumixExtensions.Run(widget, lifetime, options)` is now `PlumixApplication.Run(...)`.
  `PlumixExtensions.RunApp`/`RunWidget` are unchanged.

### Geometry

Avalonia's `Point`, `Vector`, `Size` and `Rect` are replaced by `Plumix.UI.Offset`, `Size` and `Rect`, value types with
Dart's members. Drop `using Avalonia;` where it only served geometry.

| Before | After |
|---|---|
| `Point`, `Vector` | `Offset` |
| `p.X`, `p.Y` | `p.Dx`, `p.Dy` |
| `rect.X`, `rect.Y`, `rect.Position` | `rect.Left`, `rect.Top`, `rect.TopLeft` |
| `new Rect(x, y, w, h)` | `Rect.FromLTWH(x, y, w, h)` |
| `new Rect(point, size)`, `new Rect(size)` | `point & size`, `Offset.Zero & size` |
| `DartGeometry.RectFromLTRB(...)` and other `DartGeometry` members | `Rect.FromLTRB(...)`, `Offset.Lerp(...)`, ... |
| `rect.Translate(v)`, `rect.Union(r)`, `rect.Intersects(r)` | `rect.Shift(v)`, `rect.ExpandToInclude(r)`, `rect.Overlaps(r)` |
| `vector.Length`, `vector.SquaredLength` | `offset.Distance`, `offset.DistanceSquared` |
| `size.AspectRatio` (Avalonia) / `DartAspectRatio` | `size.AspectRatio` (Dart rules for zero height) |
| `Size.Infinity` | `Size.Infinite` |

Behavior follows Dart where Avalonia differed: `Rect.Contains` excludes the right and bottom edges, `Intersect` of
disjoint rects has negative size instead of being empty, `Deflate` does not clamp at zero, and `==` treats NaN as
unequal to itself (`Equals` still matches, so dictionaries work).

### Text

- `FontWeight` and `FontStyle` are `Plumix.UI` types. `FontWeight.Normal`/`Bold` are unchanged; Avalonia's other
  names become Dart's: `Thin` -> `W100`, `Light` -> `W300`, `Medium` -> `W500`, `SemiBold` -> `W600`,
  `ExtraBold` -> `W800`, `Black` -> `W900`. `(int)weight` is `weight.Value`; `(FontWeight)700` is `new FontWeight(700)`.
- A font family is a `string` (`TextStyle.FontFamily`, `StrutStyle`, `ThemeData(fontFamily:)`, `TextTheme.Apply`).
- Register custom fonts with `FontLoader` instead of an `avares://` family:

```csharp
await new FontLoader("Inter")
    .AddFont(PlatformAssetBundle.Root.LoadBytesAsync("fonts/Inter-Regular.ttf"))
    .Load();
var style = new TextStyle(FontFamily: "Inter");
```

  A font in another assembly is addressed as `packages/<Assembly>/<path>`.

### Images

- `RasterImage` (dart:ui `Image`) replaces Avalonia `IImage`/`Bitmap` in `ImageInfo`, `FrameInfo`, `RawImage`,
  `RenderImage`, `Canvas.DrawImage*`, `paintImage`, `ToImage`/`ToImageSync`, `ImageTexture.SetImage` and inspector
  screenshots. It is a disposable handle: `Width`, `Height`, `Clone()`, `IsCloneOf()`, `ToByteData()`.
- `colorBlendMode` (image widgets) and `ColorFilter.Mode` take `BlendMode` (`BitmapBlendingMode.Multiply` ->
  `BlendMode.Modulate`, `SourceIn` -> `BlendMode.SrcIn`).

### Painting

- `Gradient.CreateShader`, `Paint.Shader`, `ShaderCallback` and shader masks use `Plumix.UI.Shader`; a shader-mask
  callback returns `new LinearGradient([...]).CreateShader(bounds)` instead of an Avalonia brush.
- Draw with `Paint` and `Path`: the `Canvas` overloads taking `IBrush`/`IPen`/`Geometry` are no longer public.
  `canvas.DrawRectangle(brush: new SolidColorBrush(c), ...)` becomes
  `canvas.DrawRRect(RRect.FromRectXY(rect, rx, ry), new Paint { Color = c })`.
- `NotchedShape.GetOuterPath` returns a `Path`; `GradientTransform.Transform` returns a `Matrix4`.
- `PaintUtilities.PaintZigZag` takes a `Paint` (use `Style = PaintingStyle.Stroke`).

### Interop with Avalonia

Mixing Plumix and Avalonia code? `using Plumix.Hosting;` brings `ToAvalonia()`/`ToPlumix()` for `Color`,
`EdgeInsets`, `Matrix4`, `Offset`, `Size` and `Rect`, and `picture.Playback(drawingContext)`. The implicit
conversions `Color` <-> `Avalonia.Media.Color` and `Thickness` -> `EdgeInsets` are gone.
