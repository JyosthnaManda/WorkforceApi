# Workforce API

A production-style **ASP.NET Core Web API** for workforce management (employees, staffing, payroll), built step by step as a portfolio project showing the practices I apply as a technical lead.

The repo has two parts:

- **The API** (`src/`): the real application, which grows each week with the features a production service needs.
- **The labs** (`Workforce.Labs`): small, runnable demos of .NET internals and data-structure problems, each written to answer a common interview question.

> Status: in progress (started November 2026). The roadmap below shows what is done and what comes next.

## Tech stack

C# · .NET 10 · ASP.NET Core Web API · SQL Server · Git

## Repository structure

```
WorkforceApi.slnx
src/
  Workforce.Api/        ASP.NET Core Web API (HTTP layer: controllers, middleware)
  Workforce.Domain/     Business entities and rules (no dependency on the web)
Workforce.Labs/         Console app with runnable demos
  Week01/               C# type system, runtime and GC, delegates, collections
  Week02/               LINQ, async/await, concurrency, exceptions, performance
  Week03/               Modern C#: pattern matching, init/required/nullable
  DSA/                  Problem solutions with brute-force and optimal versions
docs/
  interview-notes/      Revision notes per topic
```

### Design decision: why two projects?

`Workforce.Domain` holds the business rules and knows nothing about HTTP. `Workforce.Api` handles requests and calls the domain. The dependency goes one way (Api → Domain), so the business logic can be reused (for example by a background job) and tested without starting a web server.

## How to run

```
dotnet run --project src/Workforce.Api
```

Then open `http://localhost:5298/weatherforecast`.

To run the labs:

```
dotnet run --project Workforce.Labs
```

## API features (production practices)

| Feature | What it shows |
|---|---|
| Global exception handler | Every unhandled error returns a consistent **ProblemDetails** (RFC 7807) response; no stack traces leak to clients |
| Correlation ID middleware | Each request gets an ID (read from or added to the headers) that appears in every log line, so one request can be traced end to end |
| Async endpoint with cancellation | `CancellationToken` flows from the request to the work, so a cancelled request stops using server resources |
| Request timing middleware | `Stopwatch` per request, an `X-Response-Time-Ms` header set in `Response.OnStarting`, and a warning log for requests slower than 1 second |

Middleware order: correlation ID → timing → exception handler → endpoints, so every log line (including errors) carries the correlation ID and the timing covers the whole pipeline.

## Week 1: .NET internals (labs)

| Demo | Topic | What it shows |
|---|---|---|
| W1.1 | Struct inside `List<T>` | Why `list[0].Hours = 5` fails (CS1612): the indexer returns a copy |
| W1.2 | Boxing | Boxing copies the value to the heap; unboxing must use the exact type |
| W1.3 | Interface boxing | A mutable struct used through an interface changes a boxed copy |
| W1.4 | Record equality | Value equality vs reference equality; records holding lists |
| W1.5 | Shallow copy | `with` shares reference properties such as a `List` |
| W1.6 | Garbage collection | Generation promotion; large objects go to the large object heap |
| W1.7 | Event leak | A long-lived publisher keeps short-lived subscribers alive; fix with `-=` |
| W1.8 | ref / out | Swap, `TryParse`-style methods, replacing the caller's object with `ref` |
| W1.9 | Delegates and closures | `Func` / `Action`, events, and the for-loop closure trap |
| W1.10 | Equals and GetHashCode | Why overriding only `Equals` breaks dictionary lookups |

## Weeks 2 and 3: async, LINQ and modern C# (labs)

| Topic | What it shows |
|---|---|
| LINQ | Deferred execution and multiple enumeration |
| async / await | Non-blocking I/O, `Task.WhenAll`, why `.Result` and `async void` are dangerous |
| Concurrency | Race conditions and thread-safe alternatives |
| Exceptions | Cost of exceptions, `throw;` vs `throw ex;`, exception filters |
| Performance | Measuring correctly (never under the debugger) |
| Pattern matching | Switch expressions, property and relational patterns |
| init / required / nullable | Immutable setup, required members, nullable reference types and null operators |

## DSA

| Problem | Pattern | Optimal |
|---|---|---|
| Two Sum | Have I seen this before? (Dictionary) | O(n) time, O(n) space |
| Contains Duplicate | Have I seen this before? (HashSet) | O(n) time, O(n) space |
| Valid Anagram | Counting with a Dictionary | O(n) time, O(1) space for a–z |
| First Unique Character | Counting, two passes | O(n) time, O(1) space for a–z |
| Group Anagrams | Grouping by a sorted key | O(n · k log k) time, O(n · k) space |
| Valid Palindrome | Two pointers from both ends | O(n) time, O(1) space |
| Reverse String | Two pointers, swap in place | O(n) time, O(1) space |
| Move Zeroes | Read / write pointers | O(n) time, O(1) space |
| Two Sum II (sorted input) | Two pointers on a sorted array | O(n) time, O(1) space |
| Valid Parentheses | Stack | O(n) time, O(n) space |

## Roadmap

- [x] Week 1: C# type system, CLR/JIT, GC, IDisposable and memory leaks, delegates and closures, generics, collections
- [x] API and domain project skeleton
- [x] Global exception handling with ProblemDetails; async endpoints with cancellation
- [x] Middleware: correlation ID and request timing
- [ ] Services registered with the correct dependency injection lifetimes
- [ ] REST design, validation, JWT authentication and authorization policies, API versioning
- [ ] Structured logging, health checks, EF Core, integration tests
- [ ] SQL performance (indexes, execution plans), rate limiting, idempotency keys
- [ ] Clean Architecture, domain value objects, architecture decision records (ADRs)
- [ ] Caching, messaging with an outbox and idempotent consumers, resilience
- [ ] Docker, CI pipeline, deployment
