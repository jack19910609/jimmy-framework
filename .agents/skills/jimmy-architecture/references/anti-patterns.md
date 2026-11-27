# Anti-Patterns — Symptom → Why → Fix

Each entry in SKILL.md's forbidden table, expanded: symptom → why it's
wrong → fix. Several of these are common in shipped Unity projects and
official samples — frequency is not permission; each entry stands on the
cost it describes.

## 1. Service locator in business code

**Symptom**

```csharp
void Start()
{
    _session = Container.Resolve<SessionService>();      // hidden dependency
    var scope = LifetimeScope.Find<GameLifetimeScope>(); // scene-wide search
}
```

**Why it's wrong:** the dependency is invisible in the constructor signature,
so the type lies about what it needs; tests must build a container instead of
passing two arguments; rename/refactor tools can't see the edge.

**Fix:** constructor injection (plain C#) or `[Inject]` method (MonoBehaviour).
`Resolve` is legal only inside composition-root / scope-management code — the
code whose *job* is the container.

## 2. Mutable static state

**Symptom**

```csharp
private static GameObject s_ActiveStateGO;   // "there can be only one"
```

**Why it's wrong:** invisible global coupling; survives scene loads and
domain reloads in surprising ways (Unity's enter-play-mode-without-reload
keeps statics); untestable in parallel; "who set this?" has no answer.

**Fix:** whatever uniqueness or shared state the static provided becomes a
`Lifetime.Singleton` in the root scope — visible, injectable, disposed with
the scope.

**Sanctioned exception:** `GlobalMessagePipe.SetProvider(...)` is a framework
static set **once** at the composition root (via `RegisterBuildCallback`),
purely to feed MessagePipe's diagnostics window. It is write-once at boot, not
mutable shared state, and is the only static the framework permits. Skip it if
the diagnostics window is not used.

## 3. God package

**Symptom:** a package named `utility` / `common` / `helpers` / `shared`, or
any package whose description needs the word "misc".

**Why it's wrong:** it is a dependency magnet — everything references it, so
everything is transitively coupled to everything it absorbs; it grows
monotonically because "where else would this go?" always answers it; it has
every reason to change.

**Fix:** each helper lives in the package that owns its reason to change.
Same-namespace extension classes (the Microsoft pattern) beat a central
dumping ground. `com.jimmy.logger` is the model — one honest job, named for
it. There is deliberately no `com.jimmy.utility` in this framework, and none
may be added.

## 4. Train wreck

**Symptom**

```csharp
_gameManager.Player.Inventory.Gold += 10;
```

**Why it's wrong:** this one line couples the caller to the internal
structure of three foreign types; any of them refactoring breaks it; the
mutation bypasses whatever rules `Inventory` wanted to enforce.

**Fix — Tell, Don't Ask:**

```csharp
public GoldRewarder(IWallet wallet) { _wallet = wallet; }
_wallet.Add(10);
```

**Not a train wreck:** fluent chains returning same-level values —
`source.Where(...).Subscribe(...).AddTo(...)`,
`builder.RegisterEntryPoint<T>().AsSelf()`, `transform.position.x`. The test
is "am I reaching *through* objects' structure?" not "how many dots".

## 5. Premature abstraction / single-consumer service

**Symptom:** an interface with exactly one implementation injected into
exactly one consumer, created "for testability" or "we might need another".

**Why it's wrong:** every abstraction is a debt of indirection paid by every
reader; with one consumer the abstraction encodes zero knowledge (nothing
varies); the imagined second consumer, when it finally arrives, usually wants
a different shape anyway — so the speculative interface gets rewritten, after
having taxed every reader in between.

**Fix:** inline the logic in its consumer. Extract when the second consumer
*exists*. Exception: the contract is the product — an interface that *is* a
package's public API (`ILogger` in the logger package,
`IStateMachine<TState, TTrigger>` in the state package) may precede its
second consumer; being implemented and swapped is its job.

## 6. Flag parameter

**Symptom**

```csharp
loader.LoadScene("Battle", additive: true, fade: false, unloadPrevious: true);
```

**Why it's wrong:** one name, 2^n behaviors; every caller re-decides the
combination; tests must cover the matrix; the booleans leak implementation
into every call site.

**Fix:** distinct well-named methods (`LoadAdditiveAsync` /
`ReplaceSceneAsync`), or a `readonly struct` options type when the space is
genuinely combinatorial.

## 7. Scene-driven state

**Symptom:** the game's state changes *because* a scene finished loading —
each scene carries a component that declares "loading me means we are now in
state X", and the only way to change state is to load a different scene.

**Why it's wrong:** state logic becomes untestable without loading scenes;
the state machine's transition table lives nowhere — it is implied by scene
flow; networked scene managers can force this, but it couples domain logic to
engine plumbing.

**Fix:** the state machine's `Fire(trigger)` is the only way state changes;
a flow controller (an entry point in the game's app layer) observes state
and calls `ISceneLoader`. State is the cause; the scene is the effect.
Domain tests never load a scene.

## 8. Silent stub

**Symptom**

```csharp
public void OnPause() { }   // is this finished, forgotten, or intentional?
```

**Why it's wrong:** unreviewable — a reviewer cannot distinguish "genuinely
nothing to do" from "forgot to implement". Bugs hide in exactly this hole,
because an empty body never crashes; it just silently doesn't do its job.

**Fix:**

```csharp
public void OnPause()
{
    // intentionally no-op: rendering-only service, nothing to suspend
}
```
