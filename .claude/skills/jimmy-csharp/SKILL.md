---
name: jimmy-csharp
description: >-
  C# code style, naming, and modern C# 9 conventions for the Jimmy Framework — a
  layered Unity package project (VContainer + R3 + MessagePipe). Use this skill
  whenever writing, editing, refactoring, or reviewing ANY .cs file in this
  project — even for a one-line fix, or when the request only says "implement",
  "fix", "add a method", or names a class without mentioning style. Load it at
  the start of any C# work to prevent style drift between sessions. Covers
  naming, #nullable rules, sealed rules, modern C# 9 feature limits, Unity-vs-
  plain-C# null handling, native Inspector attributes (no third-party inspector
  dependency), and XML documentation rules for public framework API.
---

# Jimmy Framework — C# Style & Conventions

The one source of truth for C# style in this project. It loads for any `.cs` work
so the same feature, written across different sessions, comes out identical.

**Target language: C# 9.0 / netstandard2.1 (Unity 6).** Anything above C# 9
does not compile here — the most common traps (e.g. `record struct`, file-scoped
namespaces, global usings) are listed in `references/modern-csharp9.md`.

## Why this skill exists

Style rules that live only in prose get forgotten the moment you start writing
code. The result is drift: sometimes `is null`, sometimes `== null`; sometimes a
field is sealed, sometimes not. This skill keeps the rules in context at the
moment of writing so the codebase reads as if one person wrote it.

## Non-negotiables

These should never appear violated in committed code. Each has a real reason —
they are not arbitrary taste.

1. **`#nullable enable`** at the top of every hand-written `.cs` — see the
   `#nullable` section. Null-safety is the framework's core contract.
2. **Access modifiers are explicit** — no implicit `private`. Ambiguity costs
   more than the keystrokes.
3. **Concrete classes are `sealed`** unless they are an inheritance base — see
   the `sealed` section.
4. **`readonly`** for fields that never change after construction; **`const`**
   for compile-time constants. State the invariant in the type.
5. **Throw on unrecoverable errors** — never silently swallow. A swallowed
   exception is a bug you'll debug twice.
6. **No bare `Debug.Log`** in framework code — use the injected `ILogger`
   (from `com.jimmy.logger`, which owns both the contract and `UnityLogger`).
   The framework must not hard-wire Unity logging.
7. **No heavy logic or side effects in constructors.** With VContainer a
   constructor only stores injected dependencies; real initialization goes in
   `IInitializable` / `IStartable`. Construction must stay cheap and predictable.
8. **`[SerializeField] private`** for Inspector fields — never `public` fields.
   Public fields break encapsulation and can't be validated.
9. **`nameof()`** instead of hardcoded member-name strings — survives renames.
10. **No heap allocations** in `Update` / `Tick` / hot paths — no `new` per
    frame. GC spikes are felt, not measured after the fact.
11. **Public API carries XML `<summary>`** — see Comments. For a framework, the
    public surface is the product; its docs are IntelliSense for consumers.

## `#nullable` — enabled everywhere we own

Nullable reference types move the most common crash (`NullReferenceException`)
from runtime to compile time. The pure-C# core benefits most, because its null
contracts become compiler-enforced rather than hopeful.

**Two-layer enforcement (belt and suspenders):**

- Each asmdef has a sibling `csc.rsp` file containing `-nullable:enable`. This is
  the compile-time guarantee — it holds even if someone forgets the pragma.
  (Unity's generated `.csproj` omits `<Nullable>`, so the IDE may not show
  squiggles from this alone — hence the second layer.)
- Every hand-written `.cs` starts with `#nullable enable`. This gives IDE
  warnings, portability if the file moves, and explicit intent at the top.

**Scope — only code we do NOT own is exempt:**

| File kind                                              | Required? |
|-------------------------------------------------------|-----------|
| Runtime code (core / runtime / modules)               | ✅ yes    |
| Editor code                                           | ✅ yes    |
| Test code                                             | ✅ yes    |
| Source-generated code (InputActions, source gens)     | ❌ exempt |
| Third-party vendored code                             | ❌ exempt |

**Companion rules — NRT has two halves:**

- **Unity objects** (`GameObject`, `MonoBehaviour`, `Transform`, anything deriving
  from `UnityEngine.Object`) use `!= null` — **never `?.` or `is null`**. Unity
  overrides `==` to report destroyed-but-not-null objects as null; NRT's flow
  analysis cannot see this, so `?.` gives wrong results.
- **Plain C# objects** use `is null` / `is not null` / `?.`.
- Prefer `?` over `!`. `?` declares nullability honestly in a signature — it is
  part of the API contract. `!` only silences the compiler with no runtime check.

**Where `!` is allowed vs forbidden** — these are different uses; don't conflate:

| `!` position                         | Example                       | Verdict |
|--------------------------------------|-------------------------------|---------|
| Declaration site (field initializer) | `private Slider _s = null!;`  | ✅ allowed — states an invariant the compiler can't see (Unity will assign it) |
| Use site (dereference)               | `_s!.value = x;`              | ❌ forbidden on Unity objects — a destroyed object makes the guarantee unsound |

### MonoBehaviour fields under `#nullable`

Unity fills serialized fields and `[Inject]` dependencies through paths the
compiler can't see, so it falsely flags them as uninitialized (CS8618). Declare
the intent rather than fighting it:

| Field kind                                                | Pattern                                              |
|----------------------------------------------------------|------------------------------------------------------|
| Required serialized field (always wired in Inspector/prefab) | `[SerializeField] private T _field = null!;`      |
| Optional serialized field (may be left empty by design)  | `[SerializeField] private T? _field;` + `!= null` guard |
| Component cached in `Awake` (e.g. `[RequireComponent]`)   | `private T _cached = null!;` then assign in `Awake`  |
| Injected dependency (`[Inject]` method)                  | `private IService _service = null!;` then assign in the inject method |

Add an `OnValidate` warning for required serialized fields so a missing wire-up
surfaces in the editor instead of as a runtime `NullReferenceException`.

> The framework stays self-contained: required fields use `= null!` rather than
> relying on an external analyzer to suppress the warning, so the code compiles
> cleanly in any consumer project. Microsoft.Unity.Analyzers (USP0016) is a
> useful optional dev tool — it suppresses these warnings and catches other Unity
> mistakes — but the convention does not depend on it.

## `sealed` — sealed by default, opened only by an explicit signal

> A concrete class is `sealed` UNLESS it is explicitly signaled as an inheritance
> base: it is `abstract` and/or named `*Base`.

The point is to make "this is designed to be inherited" *visible*. If the signal
is absent, the class is a leaf and should be sealed. This turns a judgment call
into a near-mechanical rule.

| Type                                                        | `sealed`? |
|-------------------------------------------------------------|-----------|
| Concrete class (not `abstract`, name not ending `Base`)     | ✅ sealed |
| Concrete event / DTO `record`                               | ✅ sealed |
| `abstract` class, or `*Base`-named class                    | ❌ no — it's a declared extension point |
| `interface` / `struct` / `readonly struct` / `static` class | ⛔ N/A — don't write `sealed` |
| Source-generated `partial`                                  | ⛔ don't touch |

**To open a class for inheritance you MUST signal it** — make it `abstract`
and/or name it with the `*Base` suffix (`PresenterBase`, `ViewBase`,
`GameStateBase`). A concrete, non-`Base` class left unsealed is a mistake, not a
feature.

**Why this works for this framework:** extension happens by *implementing
interfaces* and registering via VContainer's `IInstaller` — not by subclassing concrete
classes. Because the extension model is interface-based, almost everything
concrete can be sealed without limiting consumers. Use `internal sealed` for
non-public leaves to keep the public API surface small.

When it is genuinely ambiguous whether a new class needs to be derived from, ask
once. Otherwise default to sealed without interrupting the flow.

## Naming

| Element                                                       | Convention                          |
|--------------------------------------------------------------|-------------------------------------|
| Types, methods, properties, events, public members, constants, enums | `PascalCase`                |
| Local variables, parameters                                  | `camelCase`                         |
| Private instance fields                                      | `_camelCase`                        |
| Interfaces                                                    | `I` prefix + role (`IResourceLoader`) |
| Async methods                                                 | `Async` suffix                      |
| `CancellationToken` parameter                                | always the last parameter           |
| Booleans and bool-returning methods                          | verb / question form (`isReady`, `IsGameOver`, `HasItem`) |

Full naming + member-ordering detail: `references/style-canonical.md`.

## Formatting

- **Allman braces** — opening brace on its own line.
- Never omit braces, even on single-line statements (debuggability).
- One declaration per line. `using` directives at the top, ordered:
  `System` → `Unity*` → third-party (`VContainer` / `R3` / `MessagePipe`) → `Jimmy.*`.
- Use `var` only when the type is obvious from the right-hand side.

## Inspector (native Unity only)

The framework must stay freely redistributable, so it takes **no third-party
inspector dependency**. Use native attributes.

```csharp
[SerializeField] private float _moveSpeed = 5f;

[Tooltip("Seconds before the door auto-closes.")]
[SerializeField] private float _autoCloseDelay = 3f;
```

Prefer `[Tooltip]` over an explanatory comment on a serialized field — it does
double duty in the Inspector. Use `[Range]`, `[Serializable]` as needed. Write a
custom `PropertyDrawer` only when it clearly earns its weight.

## Comments

Let names carry the meaning; comment only what code cannot express. Public API
docs are **English** (consumer IntelliSense); internal *why* comments may be
**Chinese**.

**Type level — required.** Every type (class, record, struct, interface, enum)
gets a one-line `<summary>` that states its role — not a restatement of its name.

**Method / member docs — on the contract only.**

- Document a method on the **interface or `abstract` base** that defines it:
  `<summary>`, plus `<param>` / `<returns>` when not obvious from the signature,
  and `<exception>` when throwing is part of the contract. Use `<see cref=""/>`
  for cross-references.
- **Concrete implementations write no method XML** — the IDE already surfaces the
  interface/abstract doc, so repeating it is redundant. Use `<inheritdoc/>` only
  if you want the doc to also appear on the concrete type.
- Exception: a `public` method that exists only on a concrete class (not on any
  interface) gets its own `<summary>`, since it has no other doc source.

**Inside method bodies — minimal.** Don't narrate what the code does; rename or
restructure instead. A comment earns its place only for something the code can't
say — a non-obvious *why*: a workaround, a Unity quirk, an ordering constraint.

**Markers — only these three** (so they stay greppable): `// TODO:`, `// HACK:`,
`// FIXME:`.

**Never** write attribution comments (`// created by …`) — version control tracks
that. Empty interface-method stubs carry `// intentionally no-op: <reason>` so an
empty body reads as a deliberate contract, not unfinished work.

## References

Read these when you need the detail behind a rule:

- `references/style-canonical.md` — full canonical style: naming tables,
  formatting, class member organization, properties, events, enums, methods.
- `references/modern-csharp9.md` — what C# 9 offers, what is NOT available at
  this language level, preferred idioms, and the `?` vs `!` distinction.
