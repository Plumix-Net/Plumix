using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

// C#-only test infrastructure: the flutter_test helpers the `*UpstreamDartParityTests` classes need on top of
// `FrameworkDartTester` and `PaintPattern`.

namespace Plumix.Tests;

internal static class UpstreamDartTestExtensions
{
    /// <summary>
    /// flutter_test's <c>FinderBase.hitTestable({at})</c>: only the matches a pointer at that point reaches.
    /// </summary>
    public static Finder HitTestable(this Finder finder, Alignment? at = null) => new HitTestableFinder(
        finder,
        at ?? Alignment.Center);

    private sealed class HitTestableFinder(Finder parent, Alignment alignment) : Finder(parent.SkipOffstage)
    {
        public override string Description => $"{parent.Description} (considering only hit-testable ones)";

        protected internal override IEnumerable<Element> AllCandidates(FrameworkDartTester tester) =>
            parent.Evaluate(tester);

        protected internal override IEnumerable<Element> FindInCandidates(IEnumerable<Element> candidates) =>
            candidates.Where(IsHitTestable);

        private bool IsHitTestable(Element candidate)
        {
            var box = (RenderBox)candidate.FindRenderObject()!;
            Offset absoluteOffset = box.LocalToGlobal(alignment.AlongSize(box.Size));
            var result = new HitTestResult();
            FrameworkDartTester.RequireCurrent().RenderView.HitTest(result, absoluteOffset);
            return result.Path.Any(entry => ReferenceEquals(entry.Target, box));
        }
    }
}
