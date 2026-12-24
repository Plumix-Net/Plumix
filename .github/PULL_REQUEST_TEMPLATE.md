<!--
  Plumix is developed AI-first: code is produced with a current frontier coding model.
  "AI model used" is required for code; docs-only PRs may write "none (docs-only)".
  See CONTRIBUTING.md.
-->

## AI model used (required)

<!-- Model and tool, e.g. "<model name and version> via Claude Code". -->

Model/agent:

## What & why

<!-- What was ported or fixed and how it maps to Flutter.
     Ports: link the Flutter counterpart (class/file). Bug fixes: link the issue. -->

## Checklist

- [ ] The agent followed the repo protocol: `AGENTS.md` → `docs/FRAMEWORK_PLAN.md` → `docs/ai/MODULE_INDEX.md`
- [ ] The four gates pass locally: build of `src/Plumix.Ci.slnf`, `dotnet test`, `scripts/check_line_length.sh`, `scripts/generate_port_map.py`
- [ ] New behavior is covered by tests and mapped in `docs/ai/TEST_MATRIX.md`
- [ ] `CHANGELOG.md` has a one-line entry under `[Unreleased]`; no breaking change within the current Flutter pin
- [ ] Ports are closed end-to-end (API/defaults/composition/states/layout/paint/tests), not partial
- [ ] Sample changes (if any) update both `src/Sample/Plumix.Sample` and `dart_sample`, and `docs/ai/PARITY_MATRIX.md`
- [ ] Architecture invariants respected (`docs/ai/INVARIANTS.md`); intentional divergences documented in `docs/ai/DIVERGENCES.md`
