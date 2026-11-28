# Week 1: Runtime (CLR, IL, JIT, GC)

Revision notes. Before an interview, read the **Must-say words** and the **30-sec answer** of each section.
The 30-sec answers are model answers: rewrite them in your own words.

---

## 1. From C# to CPU (CLR, IL, JIT)

**One line:** C# is compiled to IL at build time; at run time the CLR loads it and the JIT compiles each method to machine code for the actual CPU.

**Must-say words:** build time vs run time · Roslyn · IL in a .dll · CLR · JIT · method by method, on first call · tiered compilation · managed code

**Flow:**
C# → (Roslyn compiler, at build) → IL in a .dll → (CLR loads it at run time) → JIT compiles each method to machine code on first call → CPU runs it.

**Key points:**
- **IL** is not tied to any CPU or OS, so one .dll runs on Windows, Linux or Mac, on x64 or ARM.
- **CLR** = the runtime: loads IL, runs the JIT, manages memory (GC), type safety, exceptions and threads. Code running under it is *managed code*.
- **JIT** compiles each method the first time it is called, so the first call is slower (*warm-up*). That is why BenchmarkDotNet warms up before measuring.
- **Tiered compilation:** Tier 0 = compile fast with few optimisations (fast startup); hot methods are recompiled at Tier 1 with full optimisation (fast running). Trade-off: startup speed vs running speed.

**Gotcha:** Roslyn is NOT part of the runtime. Build time = Roslyn; run time = CLR + JIT.

**30-sec answer:**
> It happens in two stages. At build time, the Roslyn compiler turns C# into IL, stored in a .dll. IL is not tied to any CPU or OS, so the same .dll runs anywhere. At run time, the CLR loads the .dll and its JIT compiler turns IL into machine code for the actual CPU, method by method, the first time each method is called. With tiered compilation it compiles quickly first, then recompiles hot methods with full optimisation. The CLR also manages memory through the GC, type safety and exceptions, which is why it is called managed code.

**Proof: boxing is a real IL instruction** (seen in sharplab.io):

    BoxIt(int hours) => hours;
    IL_0000: ldarg.1
    IL_0001: box System.Int32     ← boxing
    IL_0006: ret

**Skipped for now (gap log if needed):** IL opcodes in detail, ReadyToRun, Native AOT.

---

## 2. Struct or class?

**One line:** Use a struct only for small, immutable, single values that are rarely boxed; otherwise use a class.

**Must-say words:** small (~16 bytes) · single value · immutable · rarely boxed · readonly record struct

| Example | Choice | Why |
|---|---|---|
| `EmployeeId` | `readonly record struct` | small, single value, immutable |
| `Money(decimal Amount, string Currency)` | `readonly record struct` | small value object |
| `Employee` (EF entity) | `class` | has identity, changes over time |
| `SalaryBreakdown` (4 decimals = 64 bytes) | `class` or `record` | too big to copy around cheaply |

**30-sec answer:**
> I pick a struct only when the type is small, around 16 bytes or less, represents a single value like an ID or an amount of money, can be immutable, and won't be boxed often. Then I make it a readonly record struct. For anything with identity, that changes over time, or that is large, I use a class.

---

## 3. Garbage collection (GC)

**One line:** Automatic memory management: the GC frees objects that are unreachable from the roots.

**Must-say words:** roots · reachable / unreachable · Mark → Sweep → Compact · generations 0/1/2 · "most objects die young" · promotion · full collection · large object heap (85,000 bytes) · Server vs Workstation GC

**How garbage is found:**
- **Roots** = local variables in running methods + static fields (+ some runtime handles).
- The GC follows every reference from the roots. Anything it **cannot reach** is garbage, even objects that point to each other (a cycle).

**The three steps (cupboard analogy):**
1. **Mark:** put a sticker on everything reachable.
2. **Sweep:** throw out everything without a sticker.
3. **Compact:** push the survivors together so free space is one block and `new` is fast.

("Collection" is the name of the whole process, not a step.)

**Generations (desk analogy: desk top / drawer / storage cupboard):**

| Generation | Holds | Collected |
|---|---|---|
| Gen 0 | new objects | very often, fast (small) |
| Gen 1 | survived one collection (a buffer) | sometimes |
| Gen 2 | long-lived (caches, singletons, statics) | rarely, slowest |

- Why: **most objects die young**, so collecting the small Gen 0 often catches most garbage cheaply without scanning the whole heap.
- A **Gen 2 collection is a full collection**: Gen 0 and Gen 1 are collected too.
- The GC may **pause threads** while collecting, so more garbage = more collections = more pauses.

**Large object heap (LOH):**
- Objects of **85,000 bytes or more** (big arrays, big strings) go straight to the LOH, reported as Gen 2.
- Not compacted by default (moving big objects is expensive), collected only with Gen 2.
- Repeated large temporary arrays → expensive Gen 2 collections + fragmentation. Fix: reuse buffers with `ArrayPool<T>`.

**Workstation vs Server GC:**

| Mode | Used for | How |
|---|---|---|
| Workstation | desktop and console apps | one heap, tuned for responsiveness |
| Server | ASP.NET Core (its default) | a heap and a GC thread per CPU core, tuned for throughput |

**Gotchas:**
- The GC frees **unreachable** memory, not **unneeded** memory. A static list that keeps growing is a root, so everything in it stays reachable: a **logical memory leak**. It is a code bug, not a GC weakness.
- In a healthy app, Gen0 count >> Gen1 >> Gen2 (e.g. 500 / 50 / 2). Counts close together = too many full collections (warning sign).
- **Never call `GC.Collect()` in production.** Only in demos.

**Demo (W1.6):** `Workforce.Labs/Week01/Runtime/GcDemo.cs`
Showed: Gen 0 → 1 → 2 promotion · `byte[100,000]` goes straight to Gen 2 (LOH) · memory 467 KB → 10,765 KB with garbage → back to 467 KB after a full collection · Gen0 = Gen1 = Gen2 = 5 because all collections were forced full ones.

**30-sec answer:**
> The GC is .NET's automatic memory management: it frees objects that are no longer reachable. It starts from the roots, local variables and static fields, and follows every reference; anything it can't reach is garbage. A collection marks the reachable objects, sweeps the rest and compacts the survivors. Because most objects die young, the heap is split into generations: Gen 0 is collected often and cheaply, survivors are promoted to Gen 1 and Gen 2, and Gen 2 is collected rarely as a full collection. Objects of 85 KB or more go to the large object heap. A common pitfall is a static collection that keeps growing: it stays reachable, so it's a leak the GC can't fix.

**Skipped for now (gap log if needed):** GC tuning settings, concurrent/background GC, finalizer internals, WeakReference. Leak patterns and IDisposable: see section 4.

---

## 4. IDisposable, using, finalizers and memory leaks

**One line:** `IDisposable` releases resources the GC doesn't handle on time (connections, files, sockets); `using` makes sure `Dispose()` runs, even on an exception. A .NET memory leak is our code still holding a reference, so the object stays reachable.

**Must-say words:** unmanaged resources · IDisposable only declares · `using` calls · try/finally · even on exception · timing (GC runs for memory, not connections) · reachable · publisher holds subscriber · `-=` in Dispose

**Analogy:** a library book. The GC is a cleaner who collects books only when the shelf is full, but other people need the book now, so you return it yourself as soon as you're done. `Dispose()` = returning the book.

**Key points:**
- `IDisposable` only **declares** `Dispose()`; it calls nothing by itself.
- `using` **calls** it: the compiler turns `using` into **try/finally**, so `Dispose()` runs **even if an exception is thrown**.
- Why not wait for the GC? The GC runs when **memory** is needed, not when **connections** run out, so the connection pool can be exhausted long before a collection.
- A class should implement `IDisposable` when it **owns** a disposable resource in a **field** used across several methods.
- **Finalizer** (`~ClassName()`): a last-chance cleanup the GC runs at an unknown time. It makes collection slower (the object survives an extra GC). Only needed when a class directly holds an unmanaged handle; normally use `Dispose()` and call `GC.SuppressFinalize(this)` inside it.

**The 3 leak patterns:**

| Pattern | What happens | Fix |
|---|---|---|
| Static collection keeps growing | A static field is a root, so everything in it stays reachable forever | Remove old items, size limit, cache with expiry |
| Event never unsubscribed | `publisher.Event += subscriber.Handler` → the **publisher holds the subscriber**; a long-lived publisher keeps it alive | `-=` to unsubscribe, usually in `Dispose()` |
| Closure capture | A long-lived lambda captures a variable and keeps its object alive | Don't capture large objects in long-lived lambdas |

**Gotchas:**
- Direction matters: the **publisher** (long-lived) holds the **subscriber** (short-lived), not the other way round.
- "Leak" in .NET ≠ "the GC failed". The GC works correctly; our code keeps the object **reachable**.
- To find leaks: compare memory snapshots and look for object counts that keep growing.

**Interview question:** "What is IDisposable and why do we need it if .NET has a garbage collector?"
**Also asked as:** "What does the using statement do?" · "What happens to Dispose if an exception is thrown?" · "What's the difference between Dispose and a finalizer?" · "Can a .NET app have memory leaks? Give examples." · "How would you find a memory leak in production?"

**30-sec answer:**
> IDisposable is for objects that hold unmanaged resources like database connections or files. It only declares a Dispose method; the using statement is what calls it. The compiler turns using into try/finally, so Dispose runs even if an exception is thrown. We can't rely on the GC because it runs when memory is needed, not when connections run out. Memory leaks in .NET happen when our code still holds a reference: a static collection that keeps growing, an event subscription never removed, because the publisher holds the subscriber, or a closure capturing a large object. The fixes are to unsubscribe with minus-equals in Dispose, limit caches, and avoid those captures.

**Demo (W1.7):** `Workforce.Labs/Week01/Runtime/EventLeakDemo.cs`
