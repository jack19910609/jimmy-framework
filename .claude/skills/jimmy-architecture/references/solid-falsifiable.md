# SOLID as Falsifiable Checks

SOLID stated as slogans ("high cohesion!") cannot be reviewed. Each principle
below is restated as a question you can answer ✅/❌ by looking at code, with
the Jimmy-specific practice attached.

## S — Single Responsibility

**Check:** can you describe the type's job in one sentence *without the word
"and"*? Does the type have more than one reason to change?

```csharp
// ❌ two reasons to change: scoring rules AND persistence format
public sealed class ScoreService
{
    public void Add(int points) { /* ... */ }
    public void SaveToDisk() { /* json + file IO here */ }
}

// ✅ one reason each
public sealed class ScoreService          // scoring rules
public sealed class JsonScoreRepository   // persistence format (behind IScoreRepository)
```

**Jimmy practice:** the package layout enforces this at coarse grain — if a
class needs `using` directives from two unrelated feature areas, it is in the
wrong package or doing two jobs.

## O — Open/Closed

**Check:** does adding *one more kind* of X require editing existing files?
A growing `switch`/`if-else` over a type tag is the ❌ signature.

```csharp
// ❌ every new state edits this method
switch (state)
{
    case GameState.MainMenu: /* ... */ break;
    case GameState.Battle:   /* ... */ break;
    // case GameState.NewThing ← edit here forever
}

// ✅ new behavior = new class registered in the Installer; no existing file edited
builder.RegisterEntryPoint<NewThingFlow>();
```

**Jimmy practice:** extension happens by implementing a core interface and
registering it in a module Installer — never by subclassing concrete classes
(see jimmy-csharp `sealed` rules; the two skills meet here).

**Boundary:** a `switch` over a *closed, stable* enum (e.g. mapping
`GameState` → scene name inside the one class that owns that mapping) is
fine. O/C protects against *open-ended* growth, not against `switch` itself.

## L — Liskov Substitution

**Check:** does any implementation throw `NotSupportedException`, silently
no-op a contract method, or narrow what the interface promises? Can you swap
implementations in the Installer without any caller noticing?

```csharp
// ❌ the contract lies — callers must know which implementation they have
public sealed class ReadOnlySaveSlot : ISaveSlot
{
    public void Write(SaveData d) => throw new NotSupportedException();
}

// ✅ split the contract so every implementation honors all of it
public interface ISaveSlotReader { SaveData Read(); }
public interface ISaveSlot : ISaveSlotReader { void Write(SaveData d); }
```

**Jimmy practice:** value types and `sealed` classes sidestep most L
violations — inheritance of concrete behavior is already forbidden. The
remaining risk is interface implementations that quietly don't implement;
the silent-stub rule (`// intentionally no-op: <reason>`) makes those
reviewable.

## I — Interface Segregation

**Check:** does any consumer receive an interface and use fewer than half of
its members? An interface with more than ~5 methods needs a stated reason.

```csharp
// ❌ in com.jimmy.state: a view that only reads Current can also Fire()
public interface IStateMachine<TState, TTrigger>
{
    ReadOnlyReactiveProperty<TState> Current { get; }
    void Fire(TTrigger trigger);
}

// ✅ readers get the read side; only the flow controller gets the trigger side
public interface IStateReader<TState>
{
    ReadOnlyReactiveProperty<TState> Current { get; }
}

public interface IStateMachine<TState, TTrigger> : IStateReader<TState>
{
    void Fire(TTrigger trigger);
}
```

**Jimmy practice:** expose the narrowest capability everywhere, including
collections — return `IReadOnlyList<T>`, not `List<T>`. Choosing `Queue<T>`
over `List<T>` when the semantics are FIFO is the same principle applied to
data.

## D — Dependency Inversion

**Check:** grep the package for `new` on a class from another package. The
only files allowed to name foreign concrete types are Installers /
`LifetimeScope`s.

```csharp
// ❌ business code constructs its collaborator — untestable, unswappable
public sealed class GameFlow
{
    private readonly SceneLoader _loader = new SceneLoader();
}

// ✅ business code asks for the contract; the Installer picks the concrete
public sealed class GameFlow
{
    private readonly ISceneLoader _loader;
    public GameFlow(ISceneLoader loader) { _loader = loader; }
}
```

**Jimmy practice:** dependency direction is physical here — asmdefs make an
illegal reference a compile error, not a review comment.

## Where SOLID deliberately yields

Inside per-frame hot paths (`Update` / `Tick`), polymorphism through
interfaces on structs causes boxing, and abstraction layers cost frames.
The rule of the house:

> **SOLID at module boundaries; mechanical sympathy inside hot loops.**

Concrete types, pre-sized collections, and manual `foreach` inside a `Tick`
body are not D violations — they are jimmy-unity territory. The boundary of
the system stays abstract; the inside of a frame stays concrete.
