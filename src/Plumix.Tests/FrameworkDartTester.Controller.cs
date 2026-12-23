using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit.Sdk;

// C#-only test infrastructure: the rest of flutter_test's `WidgetController`/`WidgetTester` the ported
// tests use (`press`, `scrollUntilVisible`, `dragUntilVisible`, `pumpFrames`, `hitTestOnBinding`;
// controller.dart, widget_tester.dart) and `find.semantics` (finders.dart).

namespace Plumix.Tests;

internal sealed partial class FrameworkDartTester
{
    /// <summary>Dart's <c>tester.press(finder)</c>: a down at the match's center that is not released.</summary>
    public TestGesture Press(
        Finder finder,
        PointerButtons buttons = PointerButtons.Primary,
        PointerDeviceKind kind = PointerDeviceKind.Touch) =>
        StartGesture(GetCenter(SingleElement(finder, "press")), kind, buttons);

    /// <summary>Dart's <c>tester.hitTestOnBinding(location)</c>.</summary>
    public HitTestResult HitTestOnBinding(Offset location, int? viewId = null)
    {
        var result = new HitTestResult();
        RendererBinding.Instance.HitTestInView(result, location, viewId ?? View.ViewId);
        return result;
    }

    /// <summary>Dart's <c>tester.pumpFrames(target, maxDuration, [interval])</c>.</summary>
    public void PumpFrames(Widget target, TimeSpan maxDuration, TimeSpan? interval = null)
    {
        TimeSpan step = interval ?? TimeSpan.FromMilliseconds(16) + TimeSpan.FromMicroseconds(683);
        _root = new RootWidget(child: Wrap(target), debugShortDescription: "[root]").Attach(_owner, _root);
        SchedulerBinding.Instance.ScheduleFrame();
        for (TimeSpan elapsed = TimeSpan.Zero; elapsed < maxDuration; elapsed += step)
        {
            Pump(step);
        }
    }

    /// <summary>Dart's <c>tester.scrollUntilVisible(finder, delta)</c>.</summary>
    public void ScrollUntilVisible(
        Finder finder,
        double delta,
        Finder? scrollable = null,
        int maxScrolls = 50,
        TimeSpan? duration = null,
        bool continuous = false)
    {
        scrollable ??= Find.ByType<Scrollable>();
        Offset moveStep = Widget<Scrollable>(scrollable).AxisDirection switch
        {
            AxisDirection.Up => new Offset(0.0, delta),
            AxisDirection.Down => new Offset(0.0, -delta),
            AxisDirection.Left => new Offset(delta, 0.0),
            _ => new Offset(-delta, 0.0),
        };
        DragUntilVisible(finder, scrollable, moveStep, maxScrolls, duration, continuous);
    }

    /// <summary>Dart's <c>tester.dragUntilVisible(finder, view, moveStep)</c>.</summary>
    public void DragUntilVisible(
        Finder finder,
        Finder view,
        Offset moveStep,
        int maxIteration = 50,
        TimeSpan? duration = null,
        bool continuous = false)
    {
        TestGesture? gesture = null;
        while (maxIteration > 0 && finder.Evaluate(this).Count == 0)
        {
            if (continuous)
            {
                gesture ??= StartGesture(GetCenter(view), PointerDeviceKind.Touch);
                gesture.MoveBy(moveStep);
            }
            else
            {
                Drag(view, moveStep);
            }

            Pump(duration ?? TimeSpan.FromMilliseconds(50));
            maxIteration -= 1;
        }

        gesture?.Up();
        _ = Scrollable.EnsureVisible(Element(finder));
    }

    /// <summary>flutter_test's <c>_HitTestableWidgetFinder</c> predicate.</summary>
    internal bool IsHitTestable(Element element, Alignment at)
    {
        var box = (RenderBox)element.RenderObject!;
        Offset location = box.LocalToGlobal(at.AlongSize(box.Size));
        return HitTestOnBinding(location).Path.Any(entry => ReferenceEquals(entry.Target, box));
    }
}

internal static partial class Find
{
    /// <summary>flutter_test's <c>find.semantics</c>.</summary>
    internal static class Semantics
    {
        /// <summary>Dart's <c>find.semantics.byLabel(label)</c>.</summary>
        public static SemanticsFinder ByLabel(string label) =>
            new(node => node.Label == label, $"SemanticsNode with label \"{label}\"");

        /// <summary>Dart's <c>find.semantics.byValue(value)</c>.</summary>
        public static SemanticsFinder ByValue(string value) =>
            new(node => node.Value == value, $"SemanticsNode with value \"{value}\"");
        /// <summary>Dart's <c>find.semantics.byFlag(flag)</c>.</summary>
        public static SemanticsFinder ByFlag(SemanticsFlags flag) =>
            new(node => node.GetSemanticsData().HasFlag(flag), $"SemanticsNode with flag {flag}");

        /// <summary>Dart's <c>find.semantics.byAction(action)</c>.</summary>
        public static SemanticsFinder ByAction(SemanticsActions action) =>
            new(node => node.GetSemanticsData().HasAction(action), $"SemanticsNode with action {action}");
    }
}

/// <summary>flutter_test's <c>SemanticsFinder</c>: a lazy query over the semantics tree of the live tester.</summary>
internal sealed class SemanticsFinder(Func<SemanticsNode, bool> matches, string description)
{
    public IReadOnlyList<SemanticsNode> Evaluate()
    {
        var found = new List<SemanticsNode>();
        void Visit(SemanticsNode node)
        {
            if (matches(node))
            {
                found.Add(node);
            }

            node.VisitChildren(child =>
            {
                Visit(child);
                return true;
            });
        }

        if (FrameworkDartTester.RequireCurrent().SemanticsRootNode is { } root)
        {
            Visit(root);
        }

        return found;
    }

    public override string ToString() => description;
}

internal static partial class Finds
{
    /// <summary><c>findsOne</c> over a semantics finder.</summary>
    public static void OneWidget(SemanticsFinder finder) => Check(finder, 1);

    /// <summary><c>findsNothing</c> over a semantics finder.</summary>
    public static void Nothing(SemanticsFinder finder) => Check(finder, 0);

    private static void Check(SemanticsFinder finder, int expected)
    {
        int count = finder.Evaluate().Count;
        if (count != expected)
        {
            throw new XunitException($"Expected: {expected} {finder}\nActual: {count}");
        }
    }
}
