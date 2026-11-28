# Workforce API

A production-style **ASP.NET Core Web API** for workforce management (employees, staffing, payroll), built step by step as a portfolio project while I prepare for .NET Technical Lead roles.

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
  DSA/                  Problem solutions with brute-force and optimal versions
docs/
  interview-notes/      Revision notes per topic
  gap-log.md            What I couldn't explain yet, and when I fixed it
```

### Design decision: why two projects?

`Workforce.Domain` holds the business rules and knows nothing about HTTP. `Workforce.Api` handles requests and calls the domain. The dependency goes one way (Api → Domain), so the business logic can be reused (for example by a background job) and tested without starting a web server.

## How to run

```
dotnet run --project src/Workforce.Api
```

Then open `http://localhost:5298/weatherforecast` (template endpoint, to be replaced by workforce endpoints).

To run the labs:

```
dotnet run --project Workforce.Labs
```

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
| W1.9 | Delegates and closures | `Func`/`Action`, events, and the for-loop closure trap |
| W1.10 | Equals and GetHashCode | Why overriding only `Equals` breaks dictionary lookups |

## DSA

| Problem | Pattern | Optimal |
|---|---|---|
| Two Sum | Have I seen this before? (Dictionary) | O(n) time, O(n) space |
| Contains Duplicate | Have I seen this before? (HashSet) | O(n) time, O(n) space |
| Valid Anagram | Counting with a Dictionary | O(n) time, O(1) space for a–z |
| First Unique Character | Counting, two passes | O(n) time, O(1) space for a–z |
| Group Anagrams | Grouping by a sorted key | O(n · k log k) time, O(n · k) space |

## Roadmap

- [x] Week 1: C# type system, CLR/JIT, GC, IDisposable and memory leaks, delegates and closures, generics, collections
- [x] API and domain project skeleton
- [ ] Global exception handling with ProblemDetails; async endpoints with cancellation
- [ ] Middleware (correlation ID, timing); dependency injection lifetimes
- [ ] REST design, validation, JWT authentication and authorization policies, API versioning
- [ ] Structured logging, health checks, EF Core, integration tests
- [ ] SQL performance (indexes, execution plans), rate limiting, idempotency keys
- [ ] Clean Architecture, domain value objects, architecture decision records (ADRs)
- [ ] Caching, messaging with an outbox and idempotent consumers, resilience
- [ ] Docker, CI pipeline, deployment
