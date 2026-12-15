# Week 3: Dependency injection and lifetimes

Revision notes. Before an interview, read the **Must-say words**, the **30-sec answer** and the **Lead angle** of each section.
The 30-sec answers are model answers: rewrite them in your own words.
**Technical terms** are the words to use in interviews. *Analogies* are only for remembering.

---

## 1. Dependency injection (DI)

**One line:** A class asks for what it needs in its constructor, and the DI container creates and supplies it, so classes depend on interfaces, not on concrete classes they create themselves.

**Must-say words:** DI container · constructor injection · register in Program.cs · depend on interfaces · loose coupling · testable (mock the interface)

*Analogy:* a café kitchen. The chef doesn't build the oven; the café provides it.

**Easy code:**

    builder.Services.AddScoped<IEmployeeService, EmployeeService>();     // register

    public class EmployeesController(IEmployeeService service) { ... }  // the container supplies it

**Why:** swap an implementation without changing the consumers; unit test with a fake (mock) implementation; one place (Program.cs) shows how the app is wired.

---

## 2. The three lifetimes

**One line:** Transient = a new object every time it's asked for; Scoped = one object per request (per scope); Singleton = one object for the whole application.

**Must-say words:** Transient · Scoped · Singleton · one per request · DbContext is Scoped · Singleton must be thread-safe

*Analogy (the café):* Transient = a paper cup, a new one each time · Scoped = a mug for one visit · Singleton = the water cooler everyone shares.

| Lifetime | Created | Typical use |
|-|-|-|
| **Transient** | Every time it's injected | Small, stateless helpers (a mapper, a calculator) |
| **Scoped** | Once per HTTP request | **DbContext**, a unit of work, per-request user info |
| **Singleton** | Once for the app | Config/options, an in-memory cache, `HttpClient` handlers via the factory, stateless shared services |

**Key points:**
- **Scoped = the SAME object within one request:** two classes in the same request get the same DbContext (one unit of work); another request gets its own.
- **Transient** creates a new object even within the same request.
- A **Singleton** is shared by every request at the same time, so it must be **thread-safe** and must never hold per-user data.

## 3. Captive dependency

**One line:** A captive dependency is a longer-lived service holding a shorter-lived one, most often a Singleton holding a Scoped DbContext, so one DbContext is shared by all requests forever.

**Must-say words:** captive dependency · Singleton → Scoped is wrong · DbContext is not thread-safe · ValidateScopes · ValidateOnBuild · IServiceScopeFactory

*Analogy:* taping one customer's mug to the water cooler.

**Rule:** a service may depend only on services that live **as long or longer**.

| From → To | OK? |
|-|-|
| Scoped → Singleton | ✅ |
| Transient → Scoped | ✅ |
| **Singleton → Scoped** | ❌ captive dependency |
| Singleton → Transient | ⚠️ the transient also lives forever |

**What goes wrong:** "A second operation was started on this context" errors under load (DbContext isn't thread-safe), stale data from the change tracker, and memory growth.

**Why it hides:** **ValidateScopes** is on only in **Development**, so Development throws (*Cannot consume scoped service from singleton*) but **Production starts normally** and the bug ships silently. A single developer testing alone also never sends concurrent requests.

**Fixes:**
1. Make the consumer **Scoped** (the simplest).
2. Keep it Singleton and inject **`IServiceScopeFactory`**, creating a short scope each time:

        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();   // fresh DbContext
        // ...use it here; don't store it in a field
                                                                            // scope disposed → DbContext disposed
3. Turn the checks on in **every** environment:

        builder.Host.UseDefaultServiceProvider(o => { o.ValidateScopes = true; o.ValidateOnBuild = true; });

## 4. BackgroundService

**One line:** A hosted service (`AddHostedService<T>()`) is registered as a Singleton and runs outside any HTTP request, so there's no request scope; it injects `IServiceScopeFactory` and creates a scope on each run.

*Analogy:* the café's night cleaner: employed for as long as the café exists, no customer present, takes a fresh mug from the shelf each night.

**Gotchas (whole topic):**
- Per-user data stored in a Singleton → one user sees another user's data.
- A non-thread-safe object (a plain `Dictionary`, a DbContext) inside a Singleton → random errors under load; use `ConcurrentDictionary` or make it Scoped.
- Heavy disposable objects registered as Transient → many created and disposed per request.
- A `using` missing around `CreateScope()` → the scope and its connections leak.

**Interview question:** "Explain DI lifetimes with an example from production."
**Also asked as:** "Can a Singleton depend on a Scoped service?" · "What is a captive dependency?" · "Why is DbContext Scoped?" · "How does a BackgroundService use the database?"

**30-sec answer:**
> Transient creates a new instance every time, Scoped creates one per request, and Singleton one for the whole app. DbContext is Scoped because it's a unit of work and isn't thread-safe. The classic production bug is a captive dependency: a Singleton holding a Scoped DbContext, so one context is shared by all requests, causing threading errors and stale data. It hides because ValidateScopes runs only in Development. I fix it by making the consumer Scoped, or with IServiceScopeFactory when it must be a Singleton, like a BackgroundService, and I turn on ValidateScopes and ValidateOnBuild in all environments.

**Lead angle:**
- *Team rule:* "no Scoped inside a Singleton" in the review checklist; Singletons must be stateless or thread-safe; ValidateScopes + ValidateOnBuild everywhere.
- *Production symptoms:* random "second operation" DbContext errors only under load, users seeing stale or other users' data, memory slowly growing → look for a captive dependency first.

**Still to do:** lifetimes capstone in the Workforce API (Week 5, with EF Core) · IHttpClientFactory (awareness).
