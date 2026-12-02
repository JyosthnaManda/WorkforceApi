# Week 2: async/await

Revision notes. Before an interview, read the **Must-say words**, the **30-sec answer** and the **Lead angle** of each section.
The 30-sec answers are model answers: rewrite them in your own words.

Answer structure for "What is X?": **what it is → how it works → why it matters → when to use it.**
For "X vs Y?": **what they share → the key difference → when to use each.**

---

## 1. async/await basics (Task<T>, I/O vs CPU, never .Result)

**One line:** `await` frees the thread while the code waits for I/O (database, another API), so the server can handle more requests with the same threads. It does not make a single request faster.

**Must-say words:** frees the thread · I/O-bound · Task<T> = a promise of the result · same response time, better scalability · CPU-bound gets no benefit · .Result / .Wait() block the thread · thread starvation · async all the way

**Analogy:** a restaurant waiter. Without async, the waiter stands at the kitchen door until the dish is ready. With async, he takes the order to the kitchen and serves other tables meanwhile. The kitchen (the database) takes the same time either way. `Task<T>` is the token you get at a food counter: a promise that the dosa will come; `await` collects it.

**Easy code:**

    public async Task<Employee?> GetEmployeeAsync(int id, CancellationToken ct)
        => await db.Employees.FindAsync(new object[] { id }, ct);   // thread is free while the DB works

    var emp = GetEmployeeAsync(101, ct).Result;   // ❌ blocks the thread: never do this

**Key points:**
- Rules: `async` on the method, return `Task<T>` (or `Task` when nothing is returned), `await` where you wait.
- A 3-second query still takes 3 seconds with `await`; what changes is that the thread is not stuck for those 3 seconds.

| Kind of work | Example | Does async help? |
|---|---|---|
| I/O-bound (waiting for something outside) | database, another API, file, email | ✅ yes: the thread is freed |
| CPU-bound (the thread is busy calculating) | big loop, payroll for 10,000 rows, image resize | ❌ no: nothing to wait for |

**Gotchas:**
- `.Result` / `.Wait()` block the thread. Under load, all threads get stuck waiting → **thread starvation**: requests slow down or time out while the CPU is almost idle (e.g. 10%).
- In older ASP.NET and UI apps, `.Result` can also **deadlock**. ASP.NET Core avoids that classic case, but starvation still happens.
- `.Result` wraps errors in an `AggregateException`; `await` gives the real exception.
- Don't wrap CPU work in `Task.Run` in ASP.NET Core to "make it async": it only borrows another thread.
- `async void`: avoid (only for UI event handlers).

**Interview question:** "What does async/await do, and does it make code faster?"
**Also asked as:** "Why use async in ASP.NET Core?" · "What happens to the thread during await?" · "Why shouldn't we use .Result or .Wait()?" · "When does async not help?" · "What is thread starvation?"

**30-sec answer:**
> async/await frees the thread while the code waits for I/O, like a database or another API. The method returns a Task, a promise of the result, and await collects it without blocking. It doesn't make one request faster: a 3-second query still takes 3 seconds. But the thread can serve other requests meanwhile, so the server scales better. It helps only for I/O-bound work, not CPU-bound calculations. We never block with .Result or .Wait(), because blocked threads cause thread starvation; we use async all the way, from the controller to the repository.

**Lead angle:**
- *Team rule:* async all the way; no `.Result` / `.Wait()`; flagged in code review.
- *Production symptom:* API slow, requests timing out, but CPU low → suspect thread starvation from blocking calls.

**Demo (W2.2):** `Workforce.Labs/Week02/Async/AsyncBasicsDemo.cs`
`await`: "Waiter: serving table 2" printed WHILE the kitchen cooked · `.Result`: printed only AFTER · both ~1,000 ms.

---

## 2. Task.WhenAll and CancellationToken

**One line:** `Task.WhenAll` runs independent waits together (total ≈ the longest call, not the sum); a `CancellationToken` is a stop signal passed all the way down so slow work stops when nobody needs it.

**Must-say words:** independent calls · total ≈ the longest call · dependent calls stay sequential · stop signal · pass it all the way down · OperationCanceledException is expected · timeout with CancellationTokenSource · reads and outbound calls

**Analogy:** WhenAll = ordering a dosa, coffee and juice at three food-court counters at once: you wait about as long as the slowest counter. CancellationToken = a customer leaves, the waiter shouts "order 12 cancelled", and the kitchen stops cooking.

**Easy code:**

    var t1 = GetEmployeeAsync(101, ct);   // 2 s
    var t2 = GetLeaveAsync(101, ct);      // 1 s
    var t3 = GetTimesheetAsync(101, ct);  // 0.5 s
    await Task.WhenAll(t1, t2, t3);       // ~2 s (one after another: 3.5 s)

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id, CancellationToken ct)   // ASP.NET Core cancels it on disconnect
        => Ok(await _service.GetEmployeeAsync(id, ct));                  // pass it down to the DB call

    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));   // timeout for a slow external API
    var rate = await http.GetStringAsync(taxApiUrl, cts.Token);

**Key points:**
- WhenAll only for **independent** calls; if call 2 needs call 1's result, they run one after another.
- `.Result` is safe only **after** `WhenAll` (the task is already finished); `await t1` also works.
- A token does nothing unless it reaches the slow call: controller → service → repository → `ToListAsync(ct)` / `GetAsync(url, ct)`.
- When cancelled, the call throws `OperationCanceledException`: normal, not a bug.
- Whichever comes first wins: the work finishing, or the token's timer.

**Gotchas:**
- A token added to the controller but not passed to the repository = the query still runs.
- Front-end cancellation (Angular `switchMap`, React `AbortController`) only stops the browser waiting; the server must honour the token.
- Critical writes (saving a timesheet, a payment): decide deliberately; usually let them complete, or make them transactional, so a cancelled request never leaves data half-saved.

**Interview question:** "How do you call several services in parallel, and how do you stop work the user no longer needs?"
**Also asked as:** "What does Task.WhenAll do?" · "Is WhenAll faster? Why?" · "What is a CancellationToken and how do you use it in ASP.NET Core?" · "What happens if you don't pass the token down?" · "How do you add a timeout to an HTTP call?"

**30-sec answer:**
> For independent calls I start them together and await Task.WhenAll, so the total time is about the longest call instead of the sum; dependent calls stay sequential. For cancellation, I take a CancellationToken in the controller action, which ASP.NET Core cancels when the user disconnects, and pass it all the way down to the database or HTTP call, so the work stops instead of running for nobody. I also use a CancellationTokenSource with a timeout for slow external services. For reads and outbound calls I always cancel; for critical writes I decide deliberately so data is never half-saved.

**Lead angle:**
- *Team rule:* every async method accepts a CancellationToken and passes it down; independent calls use WhenAll; outbound HTTP calls have a timeout.
- *Production symptom:* the database stays busy with heavy report queries after users close the page → tokens not passed down.

**Demo (W2.3):** `Workforce.Labs/Week02/Async/WhenAllCancellationDemo.cs`
One after another 3,516 ms · WhenAll 2,009 ms · report cancelled after 1,538 ms (token fired at 1.5 s; the 5 s work never finished).

---

## One-line awareness answers (if asked; not studied in depth)

- **State machine:** "The compiler turns an async method into a state machine, so it can pause at each await and resume later on any thread."
- **ConfigureAwait(false):** "Not needed in ASP.NET Core, which has no synchronization context; it matters in library and UI code."
- **ValueTask:** "A lighter Task for methods that often complete synchronously; used in hot paths, not by default."

**Later (gap log):** outbox pattern for "save + send email" (Week 9); transactions and idempotency for critical writes (Week 6).
