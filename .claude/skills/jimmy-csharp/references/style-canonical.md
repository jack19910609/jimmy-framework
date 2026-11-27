# Canonical C# Style — Jimmy Framework

Full detail behind the rules in `SKILL.md`. Derived from Unity's official C#
style guide (which itself follows Microsoft's Framework Design Guidelines),
adapted to this framework's decisions: `_camelCase` private fields, Allman
braces, native Inspector (no third-party dependency), C# 9 / netstandard2.1.

## Contents

- Naming
- Using directives
- Class member organization
- Formatting and spacing
- Properties
- Events
- Enums
- Methods
- `var` usage
- Serialized fields

## Naming

Favor readability over brevity. A name should reveal intent without a comment.

| Element                              | Convention      | Example                          |
|--------------------------------------|-----------------|----------------------------------|
| Class, struct, record, enum          | `PascalCase`    | `ResourceLoader`, `Direction`    |
| Interface                            | `I` + role      | `IResourceLoader`, `IDamageable` |
| Method                               | `PascalCase` verb | `LoadAsync`, `FindTarget`       |
| Property, event                      | `PascalCase`    | `MaxHealth`, `DoorOpened`        |
| Public / const field                 | `PascalCase`    | `MaxCount`                       |
| Private instance field               | `_camelCase`    | `_elapsedTime`                   |
| Local variable, parameter            | `camelCase`     | `targetId`, `newPosition`        |
| Type parameter                       | `T` + name      | `T`, `TResult`                   |
| Async method                         | `Async` suffix  | `SaveAsync`                      |

Rules:

- Nouns for types and variables; verbs for methods.
- Booleans and bool-returning methods read as a question: `isDead`, `IsGameOver`,
  `HasHealthPotion`.
- No abbreviations unless mathematical or universally understood.
- No redundant prefixes: in a `Player` class use `Score`, not `PlayerScore`.
- Make type names unambiguous across namespaces — prefer `PhysicsSolver` over a
  bare `Solver`.
- `CancellationToken` is always the last parameter.
- Avoid snake_case, kebab-case, Hungarian notation.
- A file containing a `MonoBehaviour` must match the type name.

## Using directives

Keep them at the top of the file; remove unused ones. Order:

```csharp
using System;
using System.Collections.Generic;     // System first
using UnityEngine;                     // Unity next
using R3;                              // third-party (VContainer / R3 / MessagePipe)
using VContainer;
using Jimmy.Core;                      // project last
```

## Class member organization

Order members so readers find things predictably:

1. Constants and static fields
2. Instance fields
3. Properties
4. Events
5. Constructors (and `IInitializable` / lifecycle entry points)
6. Unity messages (`Awake`, `OnEnable`, `Start`, `OnDisable`, `OnDestroy`)
7. Public methods
8. Private methods
9. Nested types

Do not use `#region` — needing one usually means the class is too large and
should be split.

## Formatting and spacing

- **Allman braces**: opening brace on its own line.
- Never omit braces, even for single-line bodies.

```csharp
for (int i = 0; i < count; i++)
{
    DoSomething(i);
}
```

- One statement / one declaration per line.
- Single space before flow-control conditions and around comparison operators:
  `if (x == y)`.
- No space inside brackets (`array[index]`) or between a method name and its
  parenthesis (`Drop(prefab, 0)`).
- Single space after commas in argument lists.
- Use vertical blank lines to separate logical blocks.
- Keep lines reasonably short; break long expressions rather than letting them
  overflow.

## Properties

Prefer a property over a public field. Use methods (not properties) when a get/set
involves real computation or side effects.

```csharp
private int _maxHealth;

// Read-only, expression-bodied
public int MaxHealth => _maxHealth;

// Auto-implemented with private setter
public int Score { get; private set; }

// Auto-implemented with default
public string DescriptionName { get; set; } = "Fireball";
```

## Events

- Name with a verb phrase. Present participle = before (`OpeningDoor`), past
  participle = after (`DoorOpened`).
- Use `System.Action` / `Action<T>` for most events.
- Prefix the raising method with `On`: `OnDoorOpened`.

```csharp
public event Action? DoorOpened;          // null until someone subscribes
public event Action<int>? PointsScored;

public void OnDoorOpened() => DoorOpened?.Invoke();
```

> In this framework, cross-module notification usually goes through MessagePipe,
> and reactive value changes through R3 `ReactiveProperty`. Plain C# events are
> for tight, local publisher/subscriber relationships within a single type.

## Enums

- `PascalCase` for the enum and its values.
- Singular noun for a normal enum; plural for a `[Flags]` enum.
- No prefix/suffix. Public enums may live outside a class.

```csharp
public enum Direction { North, South, East, West }

[Flags]
public enum AttackModes
{
    None    = 0,
    Melee   = 1,
    Ranged  = 2,
    Special = 4,
}
```

## Methods

- Start with a verb; bool-returning methods phrase a question (`IsValid`,
  `HasStartedTurn`).
- Avoid long methods — split when a method does more than one thing.
- More than ~3 parameters → group them into a struct or class.
- Avoid flag parameters that switch a method between modes; write two named
  methods instead (`GetAngleInDegrees` / `GetAngleInRadians`).
- A method should do only what its name advertises — no hidden side effects.

## `var` usage

Use `var` when the type is obvious from the right-hand side; use an explicit type
when it aids readability.

```csharp
var loaders = new List<IResourceLoader>();   // clear
int count = ParseCount(raw);                 // explicit aids clarity
```

## Serialized fields

Native Unity attributes only — no third-party inspector dependency.

```csharp
[SerializeField] private float _moveSpeed = 5f;

[Tooltip("Normalized 0–1 difficulty multiplier.")]
[Range(0f, 1f)]
[SerializeField] private float _difficulty = 0.5f;
```

- `[SerializeField] private`, never `public`.
- `[Tooltip]` instead of a comment on the field.
- Drop redundant initializers (`= 0`, `= null`) — defaults already apply.
  This does not cover `= null!` on required references: that one states an
  invariant for `#nullable` (see `SKILL.md`), so keep it.
