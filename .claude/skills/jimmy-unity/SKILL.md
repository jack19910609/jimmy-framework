---
name: jimmy-unity
description: >-
  Unity engine runtime rules for the Jimmy Framework — the non-negotiable
  "every Unity engineer must know this" rulebook for the Unity-facing layers
  (runtime, ui, modules, pool — anything that references UnityEngine or derives
  from MonoBehaviour). Use this skill whenever writing, editing, or reviewing a
  MonoBehaviour, a VContainer LifetimeScope, an ITickable, or any .cs that uses
  UnityEngine APIs. Covers per-frame hot-path rules (no allocation / no LINQ /
  no GetComponent in Update), banned APIs and their Jimmy replacements, the
  cache-in-Awake pattern, Unity object lifecycle and null handling, and the
  main-thread / threading rules. Do NOT load this for com.jimmy.core — core is
  pure C# (noEngineReferences) and these engine rules cannot even compile there.
---

# Jimmy Framework — Unity Engine Rules

The engine-layer counterpart to **jimmy-csharp**. Where `jimmy-csharp` governs
the C# language (naming, `#nullable`, `sealed`, C# 9), this skill governs the
**Unity runtime**: the rules that bite the moment code touches `UnityEngine`.

## Scope — Unity-facing layers only

| Layer | This skill applies? |
|-------|---------------------|
| `com.jimmy.core` (pure C#, `noEngineReferences`) | ❌ no — engine APIs don't exist here |
| `com.jimmy.runtime`, modules, `com.jimmy.ui`, `com.jimmy.pool` | ✅ yes |
| Any MonoBehaviour / file using `UnityEngine` | ✅ yes |

If you are editing a file with no `using UnityEngine;`, you are below this layer
— follow `jimmy-csharp` only.

## Why this skill exists

These rules are not framework taste — they are the floor every Unity engineer is
expected to know. A single `GameObject.Find()` in `Update()` or a `new List<>()`
per frame will quietly cost frames that no amount of clever architecture buys
back. Keeping them in context at write-time stops them from being "remembered
later, after the profiler screams."

## Per-frame hot paths — zero allocation, zero search

The hot paths are `Update`, `FixedUpdate`, `LateUpdate` **and** VContainer's
`ITickable.Tick` / `IFixedTickable.FixedTick`. Inside them:

**Forbidden:**

```csharp
// ❌ every frame
void Update()
{
    var list = new List<int>();                         // heap alloc → GC
    var enemies = FindObjectsByType<Enemy>(...);        // full-scene scan
    var active = _enemies.Where(e => e.IsActive).ToList(); // LINQ allocates
    var label = $"HP: {_health}";                       // string alloc
    _slider = GetComponent<Slider>();                   // repeated search
}
```

**Required — cache once, reuse with `Clear()`:**

```csharp
private readonly List<Enemy> _activeCache = new(32);    // pre-sized field
private Slider _slider = null!;                          // cached in Awake

private void Awake()
{
    _slider = GetComponent<Slider>();
}

private void Update()
{
    _activeCache.Clear();
    foreach (Enemy e in _allEnemies)
    {
        if (e.IsActive)
        {
            _activeCache.Add(e);
        }
    }
}
```

> The "no per-frame allocation" principle is also jimmy-csharp non-negotiable
> #10. This skill is its Unity-specific application. `struct`s (`Vector3`,
> `Quaternion`, `Color`, …) are stack-allocated — `new Vector3(...)` in a hot
> path is fine.

**Distance & math in hot paths:** compare *squared* distances —
`(a - b).sqrMagnitude < radius * radius` — never `Vector3.Distance(a, b)` or
`.magnitude` in a per-frame check; both compute a square root you don't need for
a comparison. Cache `radius * radius` if the radius is constant.

## Banned APIs and their Jimmy replacements

| Banned | Why | Use instead |
|--------|-----|-------------|
| `GameObject.Find()` / `FindWithTag()` | full hierarchy walk | inject via VContainer, or `[SerializeField]` reference |
| `FindObjectsByType<T>()` / `FindObjectOfType<T>()` | full-scene scan | inject the service, or cache once in `Awake` |
| `GetComponent<T>()` **in a hot path** | repeated search each frame | cache in `Awake`/`Start` into a field |
| `Camera.main` (in a hot path) | does `FindGameObjectsWithTag` internally | cache the `Camera` reference once |
| `SendMessage()` / `BroadcastMessage()` | reflection-based, untyped, slow | **MessagePipe** publish/subscribe |
| `Object.DestroyImmediate()` at runtime | editor-only semantics | `Object.Destroy()` |
| LINQ in `Update`/`Tick` | allocates iterators/lambdas | manual `foreach` over a cached collection |

## Component access

- Cache references in `Awake` (or `Start` if cross-object), never re-query per
  frame.
- Prefer `TryGetComponent<T>(out var c)` over `GetComponent<T>()` when the
  component may be absent — it avoids the failed-lookup allocation and is faster.
- For required wired components, declare `private T _c = null!;` and assign in
  `Awake` (see jimmy-csharp MonoBehaviour `#nullable` rules).

## MonoBehaviour wiring (VContainer + R3)

A MonoBehaviour is **not** constructed by you — Unity owns its lifecycle — so the
jimmy-csharp "constructor only stores injected dependencies" rule does **not**
apply here. MonoBehaviours cannot have a parameterized constructor.

- **Inject via a `[Inject]` method**, not a constructor. Store into `= null!`
  fields. Register the component with VContainer
  (`RegisterComponentInHierarchy` / `RegisterComponentInNewPrefab`) so the
  container fills it.

  ```csharp
  private IHealthService _health = null!;

  [Inject]
  public void Construct(IHealthService health)
  {
      _health = health;
  }
  ```

- **Every R3 subscription must be disposed.** Bind it to the object's lifetime
  with `.AddTo(destroyCancellationToken)` — a leaked subscription keeps firing
  on a destroyed object.

  ```csharp
  _health.Current
      .Subscribe(hp => _slider.value = hp)
      .AddTo(destroyCancellationToken);
  ```

  For a single subscription, `.AddTo(destroyCancellationToken)` is enough. When
  a type sets up **several** subscriptions, prefer R3's builder — it disposes
  them as one batch with less per-subscription overhead:

  ```csharp
  var d = Disposable.CreateBuilder();
  _health.Current.Subscribe(hp => _slider.value = hp).AddTo(ref d);
  _ammo.Current.Subscribe(n => _ammoLabel.SetText(n)).AddTo(ref d);
  d.RegisterTo(destroyCancellationToken);   // build + bind to lifetime
  ```

## Unity object lifecycle & null handling

- **Unity objects use `!= null`, never `?.` or `is null`.** Unity overrides `==`
  to report destroyed-but-not-null objects as null; `?.` bypasses that and
  misbehaves on destroyed objects. (Same rule as jimmy-csharp — restated because
  it is an *engine* fact, not a style choice.)
- Do **not** cache components/GameObjects across a scene unload without
  re-checking `!= null` — they may have been destroyed.
- Avoid strong references to large assets in `static` fields — they pin the asset
  and block unload across scenes.

## Threading & async

- **Never touch `GameObject` / `Transform` / `Component` from a background
  thread.** The Unity API is main-thread only.
- **Never** call `Task.Result` or `Task.Wait()` on the main thread — it
  deadlocks. Use `UniTask` and `await`; switch back with
  `UniTask.SwitchToMainThread()` when needed.
- `CancellationToken` is the last parameter (jimmy-csharp naming); for
  MonoBehaviour lifetimes use `destroyCancellationToken`.

## Coroutines (prefer UniTask, but if used)

- Cache yield instructions — `private readonly WaitForSeconds _wait = new(0.5f);`
  — never `new WaitForSeconds(...)` inside the loop.
- In this framework, prefer `UniTask` over coroutines for anything beyond a
  trivial wait; it composes, cancels, and allocates less.

## Update-loop scale

Many MonoBehaviours each running their own `Update` carries per-call engine
overhead. For systems that tick many objects, prefer a single
VContainer `ITickable` that iterates a list, over N MonoBehaviour `Update`s.
Delete empty `Update`/`FixedUpdate`/`LateUpdate` bodies — Unity still pays the
per-call cost for a method that does nothing.

## Object pooling

For frequently spawned/despawned objects (bullets, VFX, UI items) use
`com.jimmy.pool` rather than `Instantiate`/`Destroy` per occurrence — runtime
allocation and destruction are the most common avoidable GC source.
