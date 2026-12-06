# Week 2: Performance (awareness level)

Revision notes. Before an interview, read the **Must-say words**, the **30-sec answer** and the **Lead angle**.

---

## 1. Allocations, StringBuilder, Span, measuring

**One line:** Measure first; then cut allocations in hot paths (code that runs very often), because every allocation means more GC work and pauses.

**Must-say words:** measure before and after · allocation hotspot · GC pressure / Gen 0 collections · strings are immutable · StringBuilder in loops · string.Join for values + separator · Span = a view without copying · Stopwatch for quick checks · BenchmarkDotNet + MemoryDiagnoser · warm-up

**Analogies:**
- Allocations: a canteen using a new paper plate for every bite; the bins fill up and the cleaner (the GC) keeps stopping service.
- `+=` vs StringBuilder: rewriting the whole letter on a fresh sheet for every new sentence vs adding sentences to one notebook and copying it once at the end.
- Span: a highlighter frame on a page instead of a photocopy.

**Key points:**

| Hotspot | Better |
|---|---|
| String `+=` in a loop | StringBuilder; `string.Join(",", values)` for values with a separator |
| Boxing (ArrayList, `object` parameters) | Generics (`List<int>`) |
| Whole tables loaded into memory (`ToList()` too early) | Filter and project to DTOs before `ToList()` |
| New big arrays or lists on every request | Reuse (e.g. `ArrayPool<T>`) |
| LINQ in very hot loops | A plain loop, only if measured to matter |

- Strings are **immutable**: `+=` creates a new string and copies all the text so far, every time.
- 2–3 joins once: `+` or `$"..."` is fine. Building text in a loop: StringBuilder. Values + separator: `string.Join` (no trailing separator).
- `Span<T>` / `ReadOnlySpan<char>`: a view over part of an array or string without copying (`s.AsSpan(9)` vs `s.Substring(9)`); used in parsing and hot paths; can't be stored in a field or used across `await` (a ref struct).
- **Stopwatch:** quick timing, no warm-up. **BenchmarkDotNet:** warms up automatically (the first calls are slower because of the JIT and tiered compilation), runs many times, reports the mean; `[MemoryDiagnoser]` adds **memory allocated** and **GC collections**. Run in Release.
- In real APIs: measure response times before and after a change (logs, browser tools, Application Insights in Week 10).

**Gotchas:**
- Don't optimise by guessing; measure, fix the biggest bottleneck, measure again.
- Don't replace readable code with "clever" code unless a measurement shows it matters.

**Interview question:** "How do you improve the performance of a .NET application?"
**Also asked as:** "Why StringBuilder instead of string concatenation?" · "What are allocation hotspots?" · "What is Span<T>?" · "How do you measure performance in .NET?" · "What is BenchmarkDotNet?" · "Tell me about a performance problem you fixed."

**30-sec answer:**
> I start by measuring, never guessing: response times for APIs, and BenchmarkDotNet with MemoryDiagnoser for code-level comparisons. Then I fix the biggest bottleneck first. In .NET a common one is allocation hotspots: code that runs often and creates many objects, which means more garbage collections and pauses. For example, strings are immutable, so += in a loop creates a new string each time; in my own test with 20,000 iterations it allocated over 3 GB and caused 947 Gen 0 collections, while StringBuilder took under a millisecond. In a real project I cut a home page from 7 to 2.8 seconds by removing duplicate calls, running independent calls in parallel, and returning only the fields needed.

**Lead angle:**
- *Team rule:* measure before and after any optimisation; StringBuilder for text built in loops; project to DTOs before `ToList()`.
- *Production symptom:* high memory, frequent GCs and latency spikes under load → look for allocation hotspots (string building, boxing, loading whole tables).

**Demo (W2.5):** `Workforce.Labs/Week02/Performance/StringBuildingDemo.cs`
20,000 iterations: `+=` 415 ms, 3,258 MB allocated, 947 Gen 0 collections · StringBuilder ~0 ms, under 1 MB, 0 collections · same result.

---

## 2. Capstone (Workforce.Api), done 4 Dec

- **Global exception handling:** `GlobalExceptionHandler : IExceptionHandler` + `AddProblemDetails()` + `AddExceptionHandler<>()` + `app.UseExceptionHandler()`. `GET /api/employees/-5` → 400 ProblemDetails; `/999` → 500 generic message; both with `correlationId`.
- **Correlation ID:** `CorrelationIdMiddleware` (reuses `X-Correlation-ID` or creates a Guid; response header; logging scope `BeginScope("CorrelationId:{CorrelationId}", id)`). Registered before `UseExceptionHandler()` so error logs carry the ID.
- **Async endpoint with cancellation:** `GET /api/employees/report` → `EmployeeReportService.GetStaffingReportAsync(ct)` (5 s `Task.Delay(…, ct)`). Closing the tab logs "Staffing report cancelled: the client left" and never "finished"; the catch rethrows with `throw;` so no result is sent. Since .NET 8, `UseExceptionHandler` itself handles client aborts (status 499, Debug log) without calling `IExceptionHandler`.
- **Interview line:** "In my API every error returns ProblemDetails with a correlation ID, full details only in the logs, and slow endpoints take a CancellationToken down to the slow call, so work stops when the user leaves."
