using Plumix.Foundation;
using Plumix.Rendering;

namespace Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/image.dart

public sealed class DefaultAssetBundle : InheritedWidget
{
    public DefaultAssetBundle(AssetBundle bundle, Widget child, Key? key = null) : base(child, key)
    {
        Bundle = bundle ?? throw new ArgumentNullException(nameof(bundle));
    }

    public AssetBundle Bundle { get; }
    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        return !Equals(Bundle, ((DefaultAssetBundle)oldWidget).Bundle);
    }

    public static AssetBundle Of(BuildContext context)
    {
        return MaybeOf(context) ?? PlatformAssetBundle.Root;
    }

    internal static AssetBundle? MaybeOf(BuildContext context)
    {
        return context.DependOnInheritedWidgetOfExactType<DefaultAssetBundle>()?.Bundle;
    }
}

public static class ImageConfigurationUtils
{
    public static ImageConfiguration CreateLocalImageConfiguration(
        BuildContext context,
        Size? size = null)
    {
        return new ImageConfiguration(
            Bundle: DefaultAssetBundle.Of(context),
            DevicePixelRatio: MediaQuery.MaybeOf(context)?.DevicePixelRatio,
            Locale: System.Globalization.CultureInfo.CurrentUICulture,
            TextDirection: Directionality.MaybeOf(context),
            Size: size,
            Platform: ResolvePlatform());
    }

    /// <summary>
    /// Prefetches an image into the image cache. The returned task completes when the first image yielded by
    /// the <paramref name="provider"/> is available or failed to load.
    /// </summary>
    /// <remarks>
    /// Dart's top-level <c>precacheImage</c>. The task never fails: an error goes to <paramref name="onError"/>,
    /// or silently to <see cref="FlutterError.ReportError"/>. The cache may evict the image again if nothing uses
    /// it soon.
    /// </remarks>
    public static Task PrecacheImage(
        ImageProvider provider,
        BuildContext context,
        Size? size = null,
        ImageErrorListener? onError = null)
    {
        ArgumentNullException.ThrowIfNull(provider);
        ImageConfiguration config = CreateLocalImageConfiguration(context, size);
        var completer = new TaskCompletionSource();
        ImageStream stream = provider.Resolve(config);
        ImageStreamListener? listener = null;
        listener = new ImageStreamListener(
            OnImage: (image, _) =>
            {
                completer.TrySetResult();
                // Give callers until at least the end of the frame to subscribe to the
                // image stream.
                // See ImageCache's live images.
                SchedulerBinding.Instance.AddPostFrameCallback(_ =>
                {
                    image.Dispose();
                    stream.RemoveListener(listener!);
                });
            },
            OnError: (exception, stackTrace) =>
            {
                completer.TrySetResult();
                stream.RemoveListener(listener!);
                if (onError is not null)
                {
                    onError(exception, stackTrace);
                    return;
                }

                FlutterError.ReportError(new FlutterErrorDetails(
                    context: new ErrorDescription("image failed to precache"),
                    library: "image resource service",
                    exception: exception,
                    stack: stackTrace?.ToString(),
                    silent: true));
            });
        stream.AddListener(listener);
        return completer.Task;
    }

    private static ImageTargetPlatform ResolvePlatform()
    {
        if (OperatingSystem.IsIOS()) return ImageTargetPlatform.IOS;
        if (OperatingSystem.IsMacOS()) return ImageTargetPlatform.MacOS;
        if (OperatingSystem.IsAndroid()) return ImageTargetPlatform.Android;
        if (OperatingSystem.IsWindows()) return ImageTargetPlatform.Windows;
        if (OperatingSystem.IsLinux()) return ImageTargetPlatform.Linux;
        return ImageTargetPlatform.Android;
    }
}
