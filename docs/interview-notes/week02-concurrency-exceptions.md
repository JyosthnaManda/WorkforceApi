# Week 2: Concurrency and exceptions

Revision notes. Before an interview, read the **Must-say words**, the **30-sec answer** and the **Lead angle** of each section.
The 30-sec answers are model answers: rewrite them in your own words.

---

## 1. Concurrency: race conditions, lock, Interlocked, SemaphoreSlim, deadlocks

**One line:** When threads change shared data at the same time, updates get lost (a race condition); lock, Interlocked and SemaphoreSlim control access, and a consistent lock order prevents deadlocks.

**Must-say words:** race condition · lost update · count++ = read, add, write · lock = one thread at a time · Interlocked = one atomic step · no await inside lock · SemaphoreSlim(1,1) / SemaphoreSlim(N) · Release in finally · deadlock · same lock order · only one server's memory

**Analogies:**
- Race condition: two cashiers read ₹100 at the same moment, add ₹10 and ₹20, and write ₹110 and ₹120; the ₹10 is lost (should be ₹130).
- lock: one pen for the notebook; the others wait.
- Interlocked: the bank token machine; read + add + hand out in one go.
- SemaphoreSlim(3): a clinic with 3 doctors; patient 4 waits in the hall.
- Deadlock: A holds the leave key and waits for the payroll key; B holds the payroll key and waits for the leave key.

**Easy code:**

    lock (countLock) { count++; }                 // several steps, one thread at a time
    Interlocked.Increment(ref count);             // one number, one atomic step

    var gate = new SemaphoreSlim(3);              // N at a time; (1,1) = an async lock
    await gate.WaitAsync();
    try   { await CallTaxApiAsync(); }
    finally { gate.Release(); }                   // ALWAYS release

**Key points:**

| Tool | Use for | await inside? |
|---|---|---|
| `lock` | several steps that belong together (check balance, then subtract) | ❌ no |
| `Interlocked` | one simple number change (count requests, add to a total) | — |
| `SemaphoreSlim(1,1)` | protecting async code (an async lock) | ✅ yes |
| `SemaphoreSlim(N)` | limiting concurrent calls (e.g. an API that allows 3 at a time) | ✅ yes |

- No `await` inside `lock`: a lock belongs to the thread that took it, and after `await` the code may continue on another thread, so it's a compile error.
- `Release()` in `finally`: if an error skips it, that place is lost forever; after N errors nobody gets in and the app hangs.
- Use `WaitAsync()`, not `Wait()` (which blocks the thread, like `.Result`).
- Deadlock fixes: **same lock order** (main), **avoid nested locks**, keep locks short, use timeouts (`WaitAsync(timeout)` returns false).
- `lock`, Interlocked and SemaphoreSlim protect **one server's memory only**. With 2+ servers, shared data in the database needs **transactions or concurrency tokens** (Weeks 5–6).

**Gotchas:**
- A race condition is wrong only sometimes, by a different amount each run (W2.4: 99,833 / 99,670 / 99,808 instead of 100,000).
- Lock on a private object, never on `this` or a string.
- Thread-pool starvation: many threads blocked (`.Result`, `.Wait()`), so new requests wait while the CPU is low.
- SQL Server has deadlocks too (rows locked in opposite order); the database cancels one "victim" (Week 6).

**Interview question:** "How do you handle concurrency and thread safety in .NET?"
**Also asked as:** "What is a race condition?" · "lock vs Interlocked vs SemaphoreSlim?" · "Why can't you await inside a lock?" · "What is a deadlock and how do you prevent it?" · "How do you limit concurrent calls to an external API?" · "Does lock work across servers?"

**30-sec answer:**
> A race condition happens when threads change shared data at the same time and an update is lost. For a simple counter I use Interlocked, which updates in one atomic step. For several steps that belong together I use lock, kept short. Since you can't await inside a lock, for async code I use SemaphoreSlim(1,1), and SemaphoreSlim(N) to limit concurrent calls, always releasing in finally. To avoid deadlocks I take locks in a consistent order, avoid nesting and use timeouts. And these only protect one server's memory; for shared data across servers I rely on database transactions or concurrency tokens.

**Lead angle:**
- *Team rule:* no await inside lock; Release() always in finally; one agreed lock order; Interlocked for counters.
- *Production symptoms:* totals wrong only under load → race condition. Requests hang with CPU near 0 → deadlock or blocked threads.

**Demo (W2.4):** `Workforce.Labs/Week02/Concurrency/CounterDemo.cs`
100,000 increments: unsafe 99,833 / 99,670 / 99,808 (different each run) · lock 100,000 · Interlocked 100,000.

---

## 2. Exceptions, global handling and ProblemDetails

**One line:** Catch only what you can handle and rethrow with `throw;`; let everything else bubble up to one global handler that logs full details and returns a safe ProblemDetails response.

**Must-say words:** throw; keeps the stack trace · never throw ex; · never swallow · bubbles up · IExceptionHandler (.NET 8+) · AddExceptionHandler + UseExceptionHandler · ProblemDetails · 400 vs 500 · full details to logs, safe message to the caller · OWASP

**Analogy:** a safety net under a trapeze. The performer doesn't call the net; if they fall, the net catches them, because it was set up before the show.

**Easy code:**

    // Service: throws, nobody catches it below
    if (id <= 0) throw new ArgumentException("Employee ID must be positive");

    // Global handler (.NET 8+)
    public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext http, Exception ex, CancellationToken ct)
        {
            logger.LogError(ex, "Request {Path} failed", http.Request.Path);   // full details → logs
            var problem = ex switch
            {
                ArgumentException => new ProblemDetails { Status = 400, Title = "Invalid request", Detail = ex.Message },
                _ => new ProblemDetails { Status = 500, Title = "Something went wrong", Detail = "Please try again later." }
            };
            http.Response.StatusCode = problem.Status!.Value;
            await http.Response.WriteAsJsonAsync(problem, ct);                  // safe answer → caller
            return true;                                                        // handled
        }
    }

    // Program.cs
    builder.Services.AddProblemDetails();
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();             // registers the class
    app.UseExceptionHandler();                                                  // the safety net, early in the pipeline

**Key points:**
- `throw;` rethrows the same exception and keeps the original stack trace. `throw ex;` resets it to the catch line (a mistake, not a feature).
- To add context: `throw new EmployeeServiceException("Couldn't load employee 101", ex);` (the original becomes the InnerException).
- An exception nobody catches **bubbles up**: service → controller → MVC → the `UseExceptionHandler` middleware, which calls your `TryHandleAsync(context, ex, ct)`.
- `TryHandleAsync` returns `true` = handled; `false` = try the next handler.
- **ProblemDetails** = the standard JSON format for API errors: `status`, `title`, `detail` (plus `type`, `instance`).
- Validation error → **400 Bad Request** with a safe message. Unexpected error (e.g. database down) → **500 Internal Server Error** with a generic message only.
- Development shows a detailed error page; Production shows only a 500. Internal details (SQL, server names) must never reach the caller (OWASP).
- Before .NET 8: the same idea as a custom middleware with try/catch around `await next(context)`.

**Gotchas:**
- Empty `catch (Exception) { }` swallows the error: nothing logged, nobody ever finds out.
- Don't wrap every method in try/catch "just in case"; catch only where you can handle it.
- Exceptions are slow and for real errors, not normal flow.

**Interview question:** "How do you handle exceptions in an ASP.NET Core API?"
**Also asked as:** "throw vs throw ex?" · "What is global exception handling?" · "What is ProblemDetails?" · "What do you return to the client when something fails?" · "How do you avoid leaking internal details in errors?" · "Middleware vs IExceptionHandler?"

**30-sec answer:**
> I catch exceptions only where I can actually handle them, and when I rethrow I use throw, not throw ex, so the stack trace is kept. Everything else bubbles up to one global handler: in .NET 8 an IExceptionHandler registered with AddExceptionHandler and app.UseExceptionHandler, in older projects a custom middleware. The handler logs the full details and returns a ProblemDetails response: 400 with a safe message for validation errors, 500 with a generic message for unexpected ones, so internal details never leak to the caller.

**Lead angle:**
- *Team rule:* no empty catch blocks; `throw;` never `throw ex;`; no try/catch in controllers; one global handler; ProblemDetails for every error response.
- *Production symptom:* errors with no useful logs → swallowed exceptions or `throw ex;`. Users or a security scan seeing SQL or stack traces → no global handler in Production.

**Demo (capstone, 4 Dec):** `src/Workforce.Api/ErrorHandling/GlobalExceptionHandler.cs` + `Controllers/EmployeesController.cs`
`GET api/employees/0` → 400 "Invalid request" · `GET api/employees/999` → 500 "Something went wrong" · both include `correlationId`.
In .NET 8, a client that disconnects (OperationCanceledException) is handled by UseExceptionHandler itself (499, Debug log), so no extra code is needed in the handler.

---

## 3. Correlation ID

**One line:** A correlation ID is a tracking number for one request: it goes into every log line and the error response, so one request can be traced end to end.

**Must-say words:** one ID per request · X-Correlation-ID header · reuse the caller's ID or create a Guid · logging scope · in every log line · returned in the response and in ProblemDetails · passed between services

**Analogy:** a courier tracking number: one number shows the parcel's whole journey through every hub.

**Easy code:**

    public async Task InvokeAsync(HttpContext context)
    {
        var id = context.Request.Headers["X-Correlation-ID"].FirstOrDefault() ?? Guid.NewGuid().ToString();
        context.TraceIdentifier = id;
        context.Response.Headers["X-Correlation-ID"] = id;
        using (logger.BeginScope("CorrelationId:{CorrelationId}", id))   // message template, not a Dictionary
            await next(context);
    }

    // Global handler: problem.Extensions["correlationId"] = http.TraceIdentifier;
    // Program.cs: app.UseMiddleware<CorrelationIdMiddleware>(); then app.UseExceptionHandler();

**Key points:**
- Hundreds of requests run at once, so logs get mixed; the ID shows which lines belong to which request.
- The user's error response carries the ID, so support can find the exact logs in seconds.
- Reuse the caller's ID so one request can be traced across several services (full distributed tracing: Week 10).
- Order matters: the correlation middleware first, then UseExceptionHandler, so error logs still carry the ID.
- Console logs show the scope only with `IncludeScopes = true`.
- Use a message template in `BeginScope`; a Dictionary prints only its type name in the simple console.

**Demo (capstone, 4 Dec):** `src/Workforce.Api/Middleware/CorrelationIdMiddleware.cs`
Every log line shows `CorrelationId:<id>`; the response has the `X-Correlation-ID` header; the error JSON has `correlationId`.

**Interview question:** "How do you trace a request across logs or services?"
**Also asked as:** "What is a correlation ID?" · "How do you find the logs for one failing request?" · "How do you debug an error a user reports in production?"

**30-sec answer:**
> I give every request a correlation ID in a small middleware: I reuse the X-Correlation-ID header if the caller sent one, or create a new Guid. I put it in a logging scope so every log line carries it, return it in the response header, and add it to the ProblemDetails of any error. When a user reports a problem, the ID takes me straight to that request's logs, and when it's passed between services, I can trace the request end to end.

**Lead angle:**
- *Team rule:* every request has a correlation ID, in every log line and every error response.
- *Production symptom:* "we can't tell which logs belong to the failing request" → no correlation ID.
