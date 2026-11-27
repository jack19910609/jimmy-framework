# Modern C# in the Jimmy Framework (C# 9.0)

This project compiles at **C# 9.0 / netstandard2.1** (Unity 6, confirmed in
`Assembly-CSharp.csproj` → `<LangVersion>9.0</LangVersion>`). Newer syntax that
looks correct will fail to compile. This file lists what's available, what isn't,
and the idioms to prefer.

## Contents

- Available (C# 9 and earlier)
- NOT available at this language level
- Preferred idioms
- Events / DTOs: `record` vs `readonly struct`
- `?` vs `!` quick reference

## Available (C# 9 and earlier)

| Feature                                   | Example                                      |
|-------------------------------------------|----------------------------------------------|
| Nullable reference types                  | `string?`, `#nullable enable`                |
| `record` (reference type)                 | `public sealed record EnemyDied(int Id);`    |
| Target-typed `new`                        | `List<int> xs = new();`                       |
| Init-only setters                         | `public int Id { get; init; }`               |
| Pattern matching / property patterns      | `obj is { Count: > 0 }`                       |
| Switch expressions                        | `state switch { Boot => …, _ => … }`         |
| `is null` / `is not null`                 | `if (x is not null)`                          |
| Expression-bodied members                 | `public int Hp => _hp;`                       |
| Static local functions                    | `static int Add(int a, int b) => a + b;`     |
| `using` declarations                      | `using var d = subscriber.Subscribe(…);`     |

## NOT available at this language level

Do not use these — they require C# 10+ and will not compile:

| Feature                          | Introduced | Use instead                                |
|----------------------------------|-----------|---------------------------------------------|
| `record struct`                  | C# 10     | `readonly struct` (see below)               |
| File-scoped namespaces           | C# 10     | Block-scoped `namespace Jimmy.X { … }`      |
| Global usings                    | C# 10     | A `using` block per file                     |
| `with` on structs                | C# 10     | Manual copy / constructor                    |
| Class/struct primary constructors| C# 12     | Explicit constructor                         |
| Collection expressions `[ ]`     | C# 12     | `new[] { … }` / `new List<T> { … }`         |
| Required members (`required`)    | C# 11     | Constructor parameters / init + validation   |

## Preferred idioms

- Use **switch expressions** and **property patterns** instead of long
  `if/else` chains — they read as data, not control flow.
- Use **target-typed `new()`** where the type is already on the left.
- Use **`is not null`** rather than `!= null` for plain C# objects (but keep
  `!= null` for Unity objects — see `SKILL.md`).
- Use **expression-bodied members** for genuine one-liners; use a block body when
  there is real logic.
- Use **`using` declarations** for scoped disposables.

## Events / DTOs: `record` vs `readonly struct`

MessagePipe message types and small DTOs need value semantics. Choose by
frequency, because `record` (a reference type) allocates on the heap:

- **High-frequency messages** (published every frame or in tight loops) →
  `readonly struct`. Zero heap allocation, which matters in hot paths.

  ```csharp
  public readonly struct DamageApplied
  {
      public readonly int TargetId;
      public readonly float Amount;

      public DamageApplied(int targetId, float amount)
      {
          TargetId = targetId;
          Amount = amount;
      }
  }
  ```

- **Occasional messages** (state changes, lifecycle events) → `sealed record`.
  You get value equality and concise syntax; the allocation is negligible at low
  frequency.

  ```csharp
  public sealed record SceneLoadRequested(string SceneKey);
  ```

> `record struct` would be the natural "best of both" but is C# 10 — not
> available here. That is why the split above exists.

## `?` vs `!` quick reference

These are opposites and easy to confuse.

| Token         | Meaning                                  | Runtime effect | Position        |
|---------------|------------------------------------------|----------------|-----------------|
| `string?`     | This may be null — caller must check     | none (metadata)| type            |
| `value!`      | Trust me, not null — suppress warning    | **none**       | expression      |
| `value?.M()`  | Null-conditional: skip call if null      | yes (short-circuits) | expression |
| `a ?? b`      | Null-coalescing: fall back to `b`        | yes            | expression      |

Key point: **`!` does no runtime check** — it only silences the compiler. A wrong
`!` still throws `NullReferenceException`. Prefer real checks (`is not null`) or
`?.` / `??`. Reserve `!` for invariants the compiler can't see, and comment why.
Never use `!` on a Unity object — its null state is unsound for this purpose.
