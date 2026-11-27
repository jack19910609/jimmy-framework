---
name: jimmy-architecture
description: >-
  Architecture rules for the Jimmy Framework — the layer that governs
  relationships BETWEEN types and packages (where jimmy-csharp governs the
  language and jimmy-unity governs the engine). Use this skill when creating a
  new package or asmdef, deciding which package a class or interface belongs
  in, choosing how two modules communicate (R3 vs MessagePipe vs C# event),
  writing or editing a LifetimeScope / Installer, introducing a new interface
  or service, or making any abstraction/refactoring decision ("extract this",
  "share this", "clean this up"). Covers the dependency-direction iron rules,
  the core membership test, scoped DRY (duplication over cross-package
  dependency), Law of Demeter with fluent-API exemptions, and the forbidden
  architecture patterns table.
---

# Jimmy Framework — Architecture Rules

The third layer of the rulebook. `jimmy-csharp` governs the language,
`jimmy-unity` governs the engine — this skill governs **what stands between
types**: dependency direction, communication choice, and when an abstraction
is allowed to exist.

## Why this skill exists

Architecture decays through small, locally-reasonable decisions: a helper
shared "just this once" between two modules, a manager reached through
`a.B.C`, an interface extracted for a single consumer. Each is harmless alone;
together they erase the layering. This skill keeps the boundary rules in
context at the moment those small decisions are made. Every rule here is
falsifiable — you can look at code and answer ✅/❌.

## Communication decision table

Pick the mechanism from the need — never from habit:

| Need | Mechanism | Why |
|------|-----------|-----|
| A continuous value that changes over time (HP, score, current state) | R3 `ReactiveProperty` / `ReadOnlyReactiveProperty` | Has a "current value"; late subscribers get it immediately |
| A one-shot event across module boundaries (achievement unlocked, door opened) | MessagePipe `IPublisher<T>` / `ISubscriber<T>` | Publisher must not know subscribers exist |
| Notifying a neighbor inside the same package | Plain C# `event` or a direct method call | Don't build a bridge to talk to your roommate |
| Getting a dependency | VContainer constructor injection (`[Inject]` method on MonoBehaviours) | The only channel — see Forbidden patterns |
| Services that live exactly as long as a scene | Child `LifetimeScope` | Scope disposal cleans up automatically |

MessagePipe message types are **immutable** — that is the architectural
requirement: a mutable message lets one subscriber corrupt what the next
subscriber sees, a hidden coupling channel. The concrete type follows
jimmy-csharp's frequency rule: `readonly struct` for high-frequency
messages, `sealed record` for occasional lifecycle events (C# 9 — no
`record struct` either way).

**Broker registration (Unity constraint).** MessagePipe needs an explicit
`RegisterMessageBroker<T>` per message type — open generics are unavailable on
Unity / IL2CPP. The convention: the module that **owns** a message registers
its broker in that module's `IInstaller`; the one-time `RegisterMessagePipe()`
setup lives in the runtime base installer. App/boot only composes — it never
registers another module's brokers.

## Layering — the iron rules

```
core  ←  logger  ←  runtime  ←  feature modules  ←  app/boot (GameLifetimeScope)
```

1. **Dependencies flow one direction only.** A package references only
   packages to its left. **Feature modules never reference each other** —
   they communicate through core contracts, R3 values, or MessagePipe.
2. **Core membership test** — a type enters `com.jimmy.core` only if ALL
   four hold (details: `references/package-rules.md`):
   - ① pure C# — compiles with `noEngineReferences: true`
   - ② a contract or pure data — interfaces, enums, message structs; never an implementation
   - ③ shared by multiple framework modules with no single owner
   - ④ framework knowledge, not game knowledge — meaningful to *every*
     project that adopts the framework
   `ISceneLoader` fails ③ (the scene module owns it) — it stays there. A
   game's `GameState` enum fails ④ — it lives in the game's app layer. An
   **empty core is healthy**: contracts are promoted by demonstrated
   sharing, never placed there by speculation.
3. **Composition happens only in scopes.** A project-root `LifetimeScope`
   (the game's app/boot layer, wired via `VContainerSettings`) parents the
   per-scene child scopes; each scope pulls module `IInstaller`s together.
   A concrete implementation from another package may be named ONLY inside a
   `LifetimeScope` / `IInstaller` — never in business code. Scopes name
   concretes; everything else asks for contracts.
4. **State drives scenes, never the reverse.** A flow controller in the
   game's app layer listens to the state machine and asks `ISceneLoader`
   to act. A scene load is an effect of a state change, not the cause of
   one.
5. **Framework ships mechanisms; games supply vocabulary.** Generic
   machinery (`IStateMachine<TState, TTrigger>`, pooling, saving) lives in
   `com.jimmy.*`; concrete game words (state enums, message types, item
   ids) live in the game's app layer. No game word may appear in any
   `com.jimmy.*` package.

## DRY — scoped, not absolute

DRY means *knowledge* appears once — not that similar-looking text is
forbidden. The scope decides:

- **Inside one package:** apply the Rule of Three. Extract on the third
  occurrence, and only if the copies would change *for the same reason*.
  Two occurrences = keep the duplication.
- **Across packages: duplication beats dependency.** Two modules each keeping
  a private 5-line helper is correct. Creating a shared utility package, or
  making module A reference module B, to deduplicate it is a layering
  violation. A helper moves up only by passing the core membership test.
- Never "deduplicate" two methods by merging them behind a `bool` flag
  parameter — that is one name for two behaviors.

## Law of Demeter — Tell, Don't Ask

- **Forbidden:** navigating through another object's structure to reach state
  — two or more property hops across *different* objects
  (`_gameManager.Player.Inventory.Gold += 10`). The fix is always the same:
  inject the thing you actually need (`IWallet`) and tell it what to do
  (`_wallet.Add(10)`).
- **Exempt — not violations:** fluent chains where each step returns a new
  value at the same abstraction level (R3 operators, UniTask, MessagePipe
  filters, `IContainerBuilder` registration chains) and plain value access
  (`transform.position.x`).
- **The signal:** if a class needs `X.Y.Z` to work, its constructor is asking
  for the wrong dependency — it should ask for `Z`'s interface directly.

## Forbidden patterns

| Forbidden | Use instead |
|-----------|-------------|
| Service-locator calls in business code (`Container.Resolve`, `LifetimeScope.Find`) | Constructor injection; `Resolve` may appear only inside composition-root / scope-management code |
| Mutable `static` state (`static GameObject s_Active…`) | A singleton registered in the root scope |
| God packages (`utility`, `common`, `helpers`, `shared`) | Each helper lives in the package that owns its reason to change |
| An interface + service for a single consumer | Inline it in the consumer; extract when the second consumer is real, not imagined |
| Silent empty interface-method stubs | Real logic OR `// intentionally no-op: <reason>` (same rule as jimmy-csharp) |
| Scene-driven state (scene load implies state change) | State machine drives; scene loading reacts |
| `bool` flag parameter that switches a method between two behaviors | Two well-named methods |

Details, symptom→fix code pairs: `references/anti-patterns.md`.

## References

- `references/solid-falsifiable.md` — SOLID as five falsifiable checks with
  ❌/✅ pairs; includes where SOLID deliberately yields to hot-path rules.
- `references/package-rules.md` — package topology, the core membership test
  expanded, new-package birth checklist.
- `references/anti-patterns.md` — symptom → why it's wrong → fix, for every
  entry in the forbidden table.
