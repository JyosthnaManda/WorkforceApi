# Week 1: C# type system

Revision notes. Before an interview, read the **Must-say words** and the **30-sec answer** of each section.
The 30-sec answers are model answers: rewrite them in your own words.

Answer structure for "What is X?": **what it is → how it works → why it matters → when to use it.**
For "X vs Y?": **what they share → the key difference → when to use each.**

---

## 1. Value types vs reference types

**One line:** A value type holds its data directly; a reference type holds a reference to an object on the heap.

**Must-say words:** holds data directly · reference to a heap object · assignment copies data vs copies the reference · storage depends on where it's declared

||Value type|Reference type|
|-|-|-|
|Examples|`int`, `DateTime`, `decimal`, `Guid`, any struct, enums|`string`, `List<T>`, any class, records (record class), arrays|
|Variable holds|the data|a reference (address)|
|Assignment `b = a`|copies the data → independent|copies the reference → same object|
|Can be null|no (unless `T?`)|yes|

**Gotchas:**

* Myth: "value types live on the stack." A local can; a **struct field inside a class lives on the heap** with that object. Array elements and captured/async locals also live on the heap.
* `string` is a reference type but behaves like a value: immutable, and `==` compares contents because it overrides `Equals`.
* "Reference type" decides how **assignment** works; overriding **`Equals`** decides how **comparison** works. `List<T>` does not override `Equals`, so two lists with the same items are not equal.
* **Primitive** ≠ value type: primitives are the CLR's built-in list (`int`, `bool`, `double`, `char`…). `decimal`, `DateTime`, `Guid` are value types but **not** primitives. Records are never primitives.
* `decimal` for money: base-10 and exact. `double` is binary, so `0.1 + 0.2 != 0.3`.
* `DateTime` is an immutable struct: `d.AddDays(1)` does nothing unless you assign it: `d = d.AddDays(1)`.

**30-sec answer:**

> A value type holds its data directly, like int, DateTime or any struct. A reference type holds a reference to an object on the heap, like string, List or any class. The key practical difference is copying: assigning a value type copies the data, so the two are independent; assigning a reference type copies only the reference, so both point to the same object. And value types aren't always on the stack: a struct field inside a class lives on the heap with that object.

**Demo (W1.1):** `StructInListDemo.cs`. `list[0].Hours = 5` fails with **CS1612** because the List indexer returns a **copy** of the struct. Fix: copy out, change, assign back (`list[0] = slot`), or better, make the struct immutable. Arrays allow `arr[0].Hours = 5` because an element is a real memory location.

---

## 2. Boxing and unboxing

**One line:** Boxing copies a value type into a new heap object when it's converted to `object`, `ValueType` or an interface it implements.

**Must-say words:** heap allocation · copy · independent · unbox to the exact type · InvalidCastException at runtime · GC pressure · generics avoid it

**Key points:**

* Boxing targets: `object` and `ValueType` (always allowed for every struct), `System.Enum` (enums), or an **interface the struct implements** (C# is nominal: the struct must declare `: IInterface`; having a matching method isn't enough).
* Interfaces are reference types, so an interface variable must point to a heap object → the struct is boxed.
* **Unboxing** must be to the **exact** boxed type: `(long)boxed` on a boxed `int` → `InvalidCastException`. Correct: `(long)(int)boxed`.
* Boxing is the same for every value type. `int` is immutable, so you only see the copy; a **mutable struct** behind an interface can be changed **in the box**, so changes silently miss the original.
* Nullable: `int?` with null boxes to `null`; `int?` with 5 boxes to a boxed `int`.
* Hidden boxing: `ArrayList`, `object` parameters, struct → interface, `GetType()` on a struct, `Equals/ToString/GetHashCode` on a struct that doesn't override them.
* Avoid it: generics (`List<int>`), generic methods with interface constraints (`void Show<T>(T x) where T : IPrintable`), `IEquatable<T>` on structs. Measure with BenchmarkDotNet `[MemoryDiagnoser]`.
* Boxing is visible in IL as a `box` instruction.

**Why it matters:** performance (heap allocation → GC pressure in hot paths) + correctness (lost changes with mutable structs).

**30-sec answer:**

> Boxing is when a value type is converted to object or to an interface. The runtime allocates a new object on the heap and copies the value into it. Unboxing copies it back out, and it must be to the exact original type, or you get an InvalidCastException. A developer should care for two reasons: performance, because every box is a heap allocation that adds GC pressure in hot paths; and correctness, because the box is a copy, so changes to a mutable struct through an interface are lost. Generics and immutable structs avoid both.

**Demos:**

* **W1.2** `BoxingDemo.cs`: box 10, change original to 20, box still 10. `(long)boxed` throws; `(long)(int)boxed` works.
* **W1.3** `InterfaceBoxingDemo.cs`: mutable `HoursTracker` via `IHoursTracker`: box = 1, 2 / original = 0; then original = 1, box still 2. Fix: `readonly record struct BillableHours` with `AddHour()` returning a new value.

---

## 3. ref / out / in, and readonly struct

**One line:** By default C# passes a copy; ref, out and in pass the caller's variable itself.

**Must-say words:** caller's variable · ref = two-way · out = method must assign · in = read-only reference · defensive copy · readonly struct

||Caller must initialise?|Method can read?|Method must assign?|Method can write?|Keyword at call site|
|-|-|-|-|-|-|
|(none)|yes|yes|no|its own copy|—|
|`ref`|yes|yes|no|yes|required|
|`out`|no|only after assigning|**yes**|yes|required|
|`in`|yes|yes|no|**no**|optional|

**Key points:**

* `ref` on a **reference type** lets the method replace the caller's object (`list = new List<int>()` is visible to the caller). Without `ref`, only a copy of the reference is replaced.
* `out` is the `TryParse` pattern: `int.TryParse(text, out var n)`, `dict.TryGetValue(key, out var v)`.
* `in` avoids copying **large** structs. For small ones it gives no benefit.
* Not allowed in `async` methods, iterators, or captured by lambdas.
* **Defensive copy:** with `in` (or a readonly field) on a **non-readonly** struct, the compiler can't tell whether a method changes the struct, so it calls it on a hidden copy ("photocopy"). The original is always safe; the copy is the cost.
* **`readonly struct`:** compiler guarantees immutability (all fields must be readonly: **CS8340**; methods can't change state). No defensive copies. Single method: `public readonly int Sum() => X + Y;`.
* Recommendation: `readonly struct` by default; `in` only for large readonly structs on hot paths, after measuring.

**30-sec answer:**

> Both ref and out pass the caller's variable itself, so changes are visible to the caller. With ref the caller must initialise it and the method can read and update it. With out the caller doesn't need to, but the method must assign it before returning, which is why TryParse uses it. in passes a read-only reference to avoid copying large structs, and should be combined with a readonly struct, otherwise the compiler makes defensive copies on every member call.

**Demo (W1.8):** `RefOutDemo.cs`. Swap without ref: 4, 8 (copies); with ref: 8, 4. TryParseEmployeeId("EMP-101") → True, 101. ReplaceWithoutRef → Asha; ReplaceWithRef → Ravi (caller's variable replaced).

---

## 4. Records

**One line:** A record is a type for holding data, with compiler-generated value equality, ToString, deconstruction and `with` support.

**Must-say words:** value equality · init-only · `with` = non-destructive · shallow copy · record class vs record struct · DTOs and value objects, not EF entities

||`record` / `record class`|`record struct`|`readonly record struct`|
|-|-|-|-|
|Kind|reference type|value type|value type|
|Positional properties|`{ get; init; }`|`{ get; set; }` ⚠ mutable|`{ get; init; }`|
|Inheritance|yes|no|no|

**Key points:**

* **Value equality:** two records are equal if they have the **same type** (Manager ≠ Employee) and **every property** is equal by its own `Equals`. They are "equal", not "the same object" (`ReferenceEquals` is False).
* **Collection trap:** a `List` property is compared by reference, so records holding separate lists with the same items are **not** equal.
* **`with`** = non-destructive: creates a new record with some properties changed; the original is unchanged.
* **Shallow copy:** `with` copies references, so a `List` property is **shared** between both records. Strings are safe because they are immutable. Fix: `with { Members = new List<string>(Members) }` or immutable collections.
* Properties you write yourself with `set` are mutable even in a record.
* Use records for DTOs, messages, value objects; classes for EF Core entities (identity + change tracking).

**30-sec answer:**

> A record is a type designed for holding data. The compiler generates value-based equality, ToString and support for with expressions. The key difference from a class is equality: two records with the same values are equal even though they're separate objects, while two classes are equal only if they're the same object. Records are immutable by default, and with creates a modified copy, but it's a shallow copy. I use records for DTOs, messages and value objects, and classes for EF entities.

**Demos:**

* **W1.4** `RecordEqualityDemo.cs`: records `==` True, `ReferenceEquals` False; classes `==` False; record `ToString` prints all properties.
* **W1.5** `ShallowCopyDemo.cs`: `team2 = team1 with { Name = "Billing" }`; adding Ravi via team2 also shows in team1; team3 with its own new list does not affect team1.

---

## 5. Delegates, events and closures

**One line:** A delegate is a variable that holds a method; an event is a protected delegate; a closure is a lambda that captures outside variables.

**Must-say words:** holds a method · type-safe (matching signature) · Func returns / Action doesn't · += adds, -= removes, = replaces · event: only owner raises · captures the variable, not the value · for-loop trap

**Key points:**

- A delegate can hold a list of methods: `+=` adds one, `-=` removes one, `=` replaces the whole list; invoking calls them all in order.

- Built-in delegates: `Func<..., TResult>` returns a value (last type = return type), `Action<...>` returns nothing, `Predicate<T>` returns bool. LINQ's `Where` takes a `Func<T, bool>`.

- **Event vs public delegate field:** from outside, an event allows only `+=` / `-=`. Outside code can't invoke it or use `=` to replace/clear the subscribers (compile error CS0070). Only the owner class raises it.

- **Closure:** a lambda that uses an outside variable captures the **variable itself**; the compiler moves it to a hidden class on the heap, so it lives as long as the lambda (a source of leaks).

**Gotchas:**

- Say "can't use = to replace or clear the subscribers", not "can't unsubscribe" (`-=` is allowed).

- **for-loop trap:** lambdas created in a `for` loop share one `i` and all see its final value (3, 3, 3). Fix: `int copy = i;` inside the loop. `foreach` creates a fresh variable per iteration (C# 5+).

**30-sec answer:**

> A delegate is a variable that holds a method. It's type-safe, so it only accepts methods with a matching signature, and we can pass a method around like data and call it later. An event is a protected delegate: outside code can only subscribe or unsubscribe with += and -=; it can't invoke the event or use = to replace or clear the subscribers, and only the owner class can raise it. That protects subscribers and stops fake notifications, like a fake salary-change email. A closure is a lambda that captures an outside variable itself, not its value.

**Demo (W1.9):** `labs/Workforce.Labs/Week01/Delegates/DelegatesDemo.cs`. Func rule swap 55000 → 45000.0; closure 58000; for loop: Shift 3 ×3; with copy: Shift 0, 1, 2.

