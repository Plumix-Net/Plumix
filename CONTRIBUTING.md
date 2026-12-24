# Contributing to Plumix

Thanks for your interest in Plumix! Bug reports, questions and ideas are welcome from everyone. Code is developed
**AI-first**: it is written by coding agents under maintainer guidance, and the repository is structured around that
workflow (`AGENTS.md`, `docs/ai/*`).

## AI-first policy for code

Code contributions are produced with a **current frontier coding model** — the strongest generally available tier of its
vendor when you open the PR (for example Claude Opus or GPT) — driven through an agentic tool such as Claude Code or
Codex. Docs-only PRs are exempt.

Why:

- The repo ships a context system for agents (`AGENTS.md`, `docs/FRAMEWORK_PLAN.md`, `docs/ai/MODULE_INDEX.md`). It
  encodes the architecture boundaries, porting rules and doc updates that manual contributions tend to miss.
- Plumix ports Flutter to C# file by file, and a change closes a control end to end: API, defaults, composition, states,
  layout, paint and tests (`docs/ai/PORTING_MODE.md`). Partial ports create parity drift that is expensive to review.
- One style and one architectural idiom across the codebase.

## Where help is needed

The ports of Flutter 3.47.0, `material_ui` 1.11.1 and `cupertino_ui` 1.1.7 are complete, so there is no list of missing
widgets. Open work:

- **Bugs.** Anything that behaves differently from Flutter and is not in
  [`docs/ai/DIVERGENCES.md`](docs/ai/DIVERGENCES.md).
- **Host gaps.** Embedding native views on Android and iOS, desktop accessibility, font and display notifications:
  *Host-level gaps* in [`docs/ai/BACKLOG.md`](docs/ai/BACKLOG.md).
- **Checks on real devices and desktops.** *Pending runtime verification* in the same file lists what only automated
  tests have covered so far. This needs no code; report what you see in an issue.
- **Divergences that can be closed.** Rows of [`docs/ai/DIVERGENCES.md`](docs/ai/DIVERGENCES.md) whose close condition is
  now met.

Before a larger piece, open an issue titled `Claim: <what>` so that two people do not do the same work. Ports of pub.dev
packages (`provider`, `bloc`, ...) live in [Plumix.Packages](https://github.com/Plumix-Net/Plumix.Packages).

### Report a bug

Open a [GitHub issue](https://github.com/Plumix-Net/Plumix/issues) with:

- a minimal widget tree that reproduces it (a C# snippet that can be dropped into the sample app);
- expected behavior, ideally the same Flutter (Dart) snippet and how Flutter renders it;
- actual behavior, with a screenshot for visual issues;
- platform and OS version, .NET SDK version, Plumix package versions (or commit hash).

### Fix a bug

- Reference the issue; file one first if it does not exist.
- Add a test that fails without the fix. [`docs/ai/TEST_MATRIX.md`](docs/ai/TEST_MATRIX.md) says where the tests of each
  subsystem live.
- Flutter's behavior is the spec, unless `docs/ai/DIVERGENCES.md` documents the difference.

### Propose a feature

Open an issue first and name the Flutter counterpart, if there is one. Two limits apply:

- Framework logic stays out of the hosts and of Avalonia controls (`docs/ai/INVARIANTS.md`).
- The public API is stable within the current Flutter pin: a release such as `3.47.0.N` only fixes, and a breaking change
  waits for the next pin ([`docs/VERSIONING.md`](docs/VERSIONING.md)).

### Improve docs and samples

Docs PRs are welcome. `dart_sample` (real Flutter) and `src/Sample/Plumix.Sample` stay in lockstep: change both in the same
PR and update `docs/ai/PARITY_MATRIX.md`.

## Getting started

You need the **.NET SDK 11**. The browser, Android and iOS hosts also need their workloads, Android JDK 17+, and iOS a Mac
with Xcode; the commands below do without them.

```bash
git clone https://github.com/Plumix-Net/Plumix.git
cd Plumix

dotnet build src/Plumix.Ci.slnf -c Debug     # framework, F# DSL, desktop host and tests; no workloads
dotnet run --project src/Sample/Plumix.Desktop/Plumix.Desktop.csproj
dotnet test src/Plumix.Tests/Plumix.Tests.csproj
```

`src/Plumix.sln` adds the browser, Android and iOS hosts.

A port also needs the pinned Dart sources as symlinks in the repository root. The pins and the full list are in
[`AGENTS.md`](AGENTS.md) (*Local Reference Paths*):

```bash
ln -s /path/to/your/flutter flutter-src
ln -s ~/.pub-cache/hosted/pub.dev/material_ui-1.11.1 material-ui-src
ln -s ~/.pub-cache/hosted/pub.dev/cupertino_ui-1.1.7 cupertino-ui-src
```

Point your agent at the repository and let it read `AGENTS.md` → `docs/FRAMEWORK_PLAN.md` → `docs/ai/MODULE_INDEX.md` → the
tests of the subsystem you are touching. For a port, one instruction is enough: **"follow `docs/ai/PORT_PLAYBOOK.md`"**,
with a control name or without. In Claude Code that is `/port`.

## Pull request checklist

1. Branch from `main`; one logical change per PR.
2. All four gates pass locally:

   ```bash
   dotnet build src/Plumix.Ci.slnf -c Debug
   dotnet test src/Plumix.Tests/Plumix.Tests.csproj
   scripts/check_line_length.sh
   python3 scripts/generate_port_map.py
   ```

3. New behavior is covered by tests and mapped in `docs/ai/TEST_MATRIX.md`.
4. `CHANGELOG.md` has a one-line entry under `[Unreleased]` (rules at the top of that file).
5. Tracking docs are updated where relevant: `docs/ai/DIVERGENCES.md`, `docs/ai/BACKLOG.md`, `docs/ai/PARITY_MATRIX.md`.
6. The PR template is filled in, including **AI model used**, and says how the change maps to Flutter.

PRs with code and no declared model are closed without review. PRs that break the architecture invariants, port a control
only in part or come without tests go back for another iteration instead of being patched in review.

## License

By contributing, you agree that your contributions are licensed under the [MIT License](LICENSE).
