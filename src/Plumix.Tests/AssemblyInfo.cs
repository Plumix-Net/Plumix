using Xunit;

// C#-only test infrastructure; no Dart parity source.

// The framework's `Scheduler`, `FocusManager` and `RawKeyboard` are process-wide singletons, and
// clock-driven tests advance the shared frame clock. Running test classes in parallel lets one class
// rewind another class's tickers mid-animation, so the assembly runs serially.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

// xUnit runs the classes in a different order each time, so what one test leaves in those singletons
// reaches a random other one; see IsolatedTestFramework.
[assembly: TestFramework("Plumix.Tests.IsolatedTestFramework", "Plumix.Tests")]
