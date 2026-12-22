using Plumix.Foundation;
using Plumix.Rendering;

namespace Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/scroll_aware_image_provider.dart

/// <summary>
/// An <see cref="ImageProvider"/> that makes use of
/// <see cref="Scrollable.RecommendDeferredLoadingForContext"/> to avoid loading images when rapidly scrolling.
/// </summary>
/// <remarks>
/// It waits to resolve the wrapped <see cref="ImageProvider"/> until scrolling slows down, the image is already
/// cached, or something else completes the stream; it never loads for a context that left the tree. The wrapped
/// provider's keys are used as they are, so both share cache entries.
/// </remarks>
public class ScrollAwareImageProvider : ImageProvider<object>
{
    public ScrollAwareImageProvider(IDisposableBuildContext context, ImageProvider imageProvider)
    {
        Context = context ?? throw new ArgumentNullException(nameof(context));
        ImageProvider = imageProvider ?? throw new ArgumentNullException(nameof(imageProvider));
    }

    /// <summary>The context that may or may not be enclosed by a <see cref="Scrollable"/>.</summary>
    public IDisposableBuildContext Context { get; }

    /// <summary>The wrapped image provider to delegate <see cref="ObtainKey"/> and loading to.</summary>
    public ImageProvider ImageProvider { get; }

    protected override void ResolveStreamForKey(
        ImageConfiguration configuration,
        ImageStream stream,
        object key,
        ImageErrorListener handleError)
    {
        // Something managed to complete the stream, or it's already in the image
        // cache. Notify the wrapped provider and expect it to behave by not
        // reloading the image since it's already resolved.
        // Do this even if the context has gone out of the tree, since it will
        // update LRU information about the cache. Even though we never showed the
        // image, it was still touched more recently.
        // Do this before checking scrolling, so that if the bytes are available we
        // render them even though we're scrolling fast - there's no additional
        // allocations to do for texture memory, it's already there.
        if (stream.Completer is not null || ImageCache.Shared.ContainsKey(key))
        {
            ImageProvider.ResolveStreamForKeyObject(configuration, stream, key, handleError);
            return;
        }

        // The context has gone out of the tree - ignore it.
        if (Context.Context is not { } context)
        {
            return;
        }

        // Something still wants this image, but check if the context is scrolling
        // too fast before scheduling work that might never show on screen.
        // Try to get to end of the frame callbacks of the next frame, and then
        // check again.
        if (Scrollable.RecommendDeferredLoadingForContext(context))
        {
            SchedulerBinding.Instance.ScheduleFrameCallback(_ => EventLoop.ScheduleMicrotask(
                () => ResolveStreamForKey(configuration, stream, key, handleError)));
            return;
        }

        // We are in the tree, we're not scrolling too fast, the cache doesn't
        // have our image, and no one has otherwise completed the stream. Go.
        ImageProvider.ResolveStreamForKeyObject(configuration, stream, key, handleError);
    }

    protected override ImageStreamCompleter LoadImage(object key, ImageDecoderCallback decode) =>
        ImageProvider.LoadImageWithDecoder(key, decode);

    public override ValueTask<object> ObtainKey(ImageConfiguration configuration) =>
        ImageProvider.ObtainKeyObject(configuration);

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj)
        || (obj is ScrollAwareImageProvider other
            && other.GetType() == GetType()
            && Context.Equals(other.Context)
            && ImageProvider.Equals(other.ImageProvider));

    public override int GetHashCode() => HashCode.Combine(Context, ImageProvider);
}
