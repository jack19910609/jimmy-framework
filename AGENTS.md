# Jimmy Framework

A layered, reusable Unity framework shipped as embedded UPM packages
(VContainer + R3 + MessagePipe). Unity 6000.6, C# 9.0 / netstandard2.1.

This file is the single source of project instructions for every coding
agent. `CLAUDE.md` only imports it — edit here, not there.

## Naming (locked)
- Package:   `com.jimmy.<name>`   (lowercase, reverse-domain)
- Namespace: `Jimmy.<Name>`       (PascalCase)
- asmdef:    same as namespace

## Layering (current — under review, see `docs/roadmap.md`)
- Dependencies flow one direction:
  `core ← logger ← runtime ← feature modules ← app/boot`.
  Feature modules never depend on each other. Full tier table (ui, pool,
  editor) is the source of truth: jimmy-architecture
  `references/package-rules.md`.
- `com.jimmy.core` is pure C#: no `using UnityEngine`
  (asmdef `noEngineReferences: true`). Contracts / pure data only — and
  only *framework* knowledge; game vocabulary never enters `com.jimmy.*`.

## Conventions live in skills (auto-trigger; don't restate their rules here)
- **jimmy-csharp** — all `.cs` work (language: naming, `#nullable`, `sealed`, C# 9).
- **jimmy-unity** — Unity-facing code only (engine: Update hot-path, banned
  APIs, lifecycle). Not applicable in `com.jimmy.core` (pure C#).
- **jimmy-architecture** — between types/packages (layering, core membership,
  communication choice R3/MessagePipe/event, DRY scope, LoD).

### Editing skills
- Source of truth: `.agents/skills/`. `.claude/skills/` is a generated
  mirror (Claude Code only loads skills from there).
- After editing, run `tools/sync-skills.ps1`; `tools/sync-skills.ps1 -Check`
  fails if the mirror has drifted.
- Skills ship with the framework to other projects: every rule carries its
  own reasoning; never cite this repo's history or external projects.

## Build & test
Batch mode needs the project lock, so it only works while no Editor has
this project open; otherwise it exits `6` ("already open in a running
Editor"). Never close someone's Editor to get the lock — use the Editor path.

- **Editor closed** (Unity CLI, run from the repo root; `Logs/` is ignored):
  - Compile: `unity run . --log-file Logs/batch.log --no-tail -- -nographics`.
    Exit `0` = clean; any `error CS` in the log is a failure.
  - EditMode tests: `unity test . --mode EditMode --output Logs/test-results.xml`.
    Exit `0` pass, `8` failing tests, `6` no verdict (compile error, lock).
    With no tests yet it reports `total="0"` and exits `0`.
    Always pass `--output`; the default `test-results.xml` lands untracked
    in the repo root.
- **Editor open** (Unity CLI through the project's `com.unity.pipeline`
  package). Other projects' Editors may be running too, so pass
  `--project-path <this repo's full path>` on every call; without it the
  target follows the shell's cwd. Never drive an Editor whose project is
  not this checkout.
  - Run these outside the agent sandbox. Sandboxes (Codex on Windows)
    block either reading the Editor's discovery file
    (`Library/Pipeline/.unity-pipeline-port`, owner-only because it holds
    the token that lets callers run code in the Editor) or the loopback
    connection to it, depending on the sandbox mode. The symptom varies:
    `STATUS_DESCRIPTOR_UNREADABLE`, `STATUS_ALL_UNREACHABLE`,
    `EDITOR_TIMEOUT`, or a wait ending in a wrong "compiling" message,
    with exit `1`, `6`, `12` or `14`. Don't diagnose by exit code: if
    sandboxed, ask to run the one command outside the sandbox. Never
    widen access to that file.
  - The open Editor is shared with other sessions: don't modify, save or
    close a scene you didn't open. For scratch work, add a new untitled
    scene additively and close it unsaved when done.
  - Compile: `unity recompile --project-path <repo>`. Exit `0` clean,
    `6` compile errors (listed on stderr), `12` no reachable Editor
    (unknown, not a failure). On `12`, run
    `unity status --project-path <repo>`: an Editor that booted with
    compile errors is in Safe Mode (no Pipeline loaded), and status lists
    those errors.
  - EditMode tests: `unity command test run --mode editor --project-path <repo>`.
    With no tests yet it exits `2` ("No EditMode tests found").
  - Console: `unity command console get --level error --project-path <repo>`.
    Never run `console clear` (it wipes everyone's entries).
  - The Unity MCP server is not used in this project; don't call its tools.

## Sandbox: `Assets/_Learning/`
- Learning experiments. The skills' rules do **not** apply there — don't
  "fix" style in those files unless asked.
- Code graduates into `com.jimmy.*` only by being rewritten to the rules.
- Track topics and progress in `docs/learning.md`.

## Status & roadmap
- `docs/roadmap.md` — current state, open decisions, milestones. Update it
  when a milestone lands.
