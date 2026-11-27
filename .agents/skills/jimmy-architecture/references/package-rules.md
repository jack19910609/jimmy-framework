# Package Rules — Topology, Core Membership, Birth Checklist

## Topology (locked)

| Tier | Package | Role | May reference |
|------|---------|------|---------------|
| 0 | `com.jimmy.core` | Contracts, enums, message structs. Pure C# (`noEngineReferences: true`) | nothing of ours |
| 0.5 | `com.jimmy.logger` | `ILogger` contract **and** `UnityLogger` implementation (one namespace: `Jimmy.Logger`) | core |
| 1 | `com.jimmy.runtime` | Wiring: base Installers, entry-point drivers, scope plumbing | core, logger |
| 2 | feature modules (`com.jimmy.state`, `com.jimmy.scene`, `com.jimmy.save`, …) | One feature each; **never each other** | core, logger, runtime |
| 2.5 | `com.jimmy.ui` | UI presenters/views | core, logger, runtime |
| 3 | `com.jimmy.pool`, `com.jimmy.editor` | Leaf utilities / editor-only | per their asmdef |
| top | app/boot (`GameLifetimeScope`) | Composition layer: project-root scope (via `VContainerSettings`) + scene scopes | everything |

Naming (locked): package `com.jimmy.<name>` lowercase; namespace and asmdef
`Jimmy.<Name>` PascalCase.

## The core membership test

A type may enter `com.jimmy.core` only if **all four** hold:

1. **Pure C#** — no `using UnityEngine`; compiles under
   `noEngineReferences: true`.
2. **Contract or pure data** — interface, enum, immutable message type,
   abstract event shape. Never an implementation, never behavior.
3. **Cross-module shared, no single owner** — at least two unrelated
   framework modules consume it, and no single module is "the" owner.
4. **Framework knowledge, not game knowledge** — meaningful to *every*
   project that adopts the framework. A concrete game word (state name,
   message name, item, level) means it belongs to the game's app layer.

### Worked examples (keep these — they calibrate ③ and ④)

- `ISceneLoader` — ①② ✅, ③ ❌: the scene module clearly owns it →
  **stays in `com.jimmy.scene`**. An interface does not belong to core just
  because it *could* compile there.
- `IStateMachine<TState, TTrigger>` — ①②④ ✅, ③ ❌ *today*: the state
  module owns it and no other framework module consumes it → contract and
  generic engine live together in **`com.jimmy.state`** (the logger model).
  The day `com.jimmy.ui` genuinely needs a generic `IStateReader<TState>`,
  that read-side contract — and only it — is promoted to core:
  demonstrated sharing.
- A game's `GameState` enum (`MainMenu`, `Battle`, …) — ④ ❌: game
  vocabulary. The framework ships the *mechanism*
  (`IStateMachine<TState, TTrigger>`); each game supplies its own states
  and triggers in its app layer.

Scattered contracts are correct: a contract lives with its owner until a
second unrelated owner appears. Promotion to core is driven by demonstrated
sharing, never by speculation — which means **an empty core is a healthy
core**, not a design failure.

## Third-party dependencies of core

A library enters core's asmdef **only if its types appear in a promoted
contract's signature**:

- **R3** — qualifies when needed: `ReadOnlyReactiveProperty<T>` *is*
  contract vocabulary ("a value with a current state; late subscribers get
  it immediately"). Hiding it behind `IObservable<T>` loses that semantic
  and taxes every consumer with adapters — speculative abstraction for a
  library swap that cannot happen (R3 is foundation).
- **MessagePipe** — does not qualify: message types are plain immutable
  data needing no reference; `IPublisher<T>` / `ISubscriber<T>` appear in
  *consumers'* constructors, and consumers live in modules.
- **VContainer** — never qualifies, anywhere near contracts: DI's whole
  point is that business code and contracts don't know the container
  exists. Container types are legal only in Installers / `LifetimeScope`s.

## New package birth checklist

Before creating `com.jimmy.<name>`, answer in order — stop at the first ❌:

1. **Does it have one honest job** you can name without "and"/"misc"/"utils"?
   (`logger` passes — "it logs". A `utility` package cannot pass by
   definition; see the god-package anti-pattern.)
2. **Does it have a tier?** Point at the row in the topology table. If it
   needs to reference a sibling feature module, it has no valid tier —
   redesign.
3. **Two real consumers?** A package serving one consumer is that consumer's
   internal folder, not a package.
4. **Could it live inside an existing package** without that package gaining
   a second reason to change? Then it does.

Only after four ✅: create it with the standard skeleton (asmdef named
`Jimmy.<Name>`, sibling `csc.rsp` with `-nullable:enable`, `package.json`,
`Runtime/` + `Tests/` split — full skeleton spec lives in the package
structure document, pending).

## Cross-package DRY (restated here because it bites hardest)

When the same 5-line helper appears in two feature modules:

- ✅ leave both copies; optionally note `// duplicated in com.jimmy.<other> by design`
- ❌ create a shared package for it
- ❌ make one module reference the other
- Promotion path: it earns a move **up** (runtime or core) only by passing
  that tier's membership rules — for core, the four-condition test, where
  a convenience helper fails ② almost by definition.

Cost comparison that justifies the rule: a duplicated helper costs you a
double edit when it changes (greppable, local). A wrong dependency costs a
permanent edge in the dependency graph that every future change must respect
(invisible, global).
