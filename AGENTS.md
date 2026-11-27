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

## Sandbox: `Assets/_Learning/`
- Learning experiments. The skills' rules do **not** apply there — don't
  "fix" style in those files unless asked.
- Code graduates into `com.jimmy.*` only by being rewritten to the rules.
- Track topics and progress in `docs/learning.md`.

## Status & roadmap
- `docs/roadmap.md` — current state, open decisions, milestones. Update it
  when a milestone lands.
