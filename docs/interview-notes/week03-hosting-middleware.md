# Week 3: Hosting, request lifecycle and middleware

Revision notes. Before an interview, read the **Must-say words**, the **30-sec answer** and the **Lead angle** of each section.
The 30-sec answers are model answers: rewrite them in your own words.
**Technical terms** are the words to use in interviews. *Analogies* are only for remembering.

---

## 1. Hosting (Program.cs)

**One line:** Program.cs sets up the app in two phases: register services on the builder, then build the app and configure the request pipeline; `Run()` starts the Kestrel web server.

**Must-say words:** WebApplication builder · register services before `Build()` · pipeline after `Build()` · middleware · Kestrel · `Run()`

*Analogy:* opening a restaurant. Hire staff (services), set the route every customer takes (pipeline), open the doors (`Run`).

**Easy code (the Workforce API):**

    var builder = WebApplication.CreateBuilder(args);          // config, logging, Kestrel ready

    builder.Services.AddProblemDetails();                       // 1. register services
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.AddScoped<IEmployeeReportService, EmployeeReportService>();

    var app = builder.Build();                                  // services list is now fixed

    app.UseMiddleware<CorrelationIdMiddleware>();               // 2. the pipeline, in order
    app.UseMiddleware<RequestTimingMiddleware>();
    app.UseExceptionHandler();
    app.MapControllers();                                       // endpoints last

    app.Run();                                                  // 3. start Kestrel

**Key points:**
- **Kestrel** is ASP.NET Core's built-in, cross-platform web server. In production it often sits behind IIS, Nginx or Azure App Service (a reverse proxy).
- `builder.Services.Add…` = registering services (before `Build()`). `app.Use…` / `app.Map…` = the pipeline (after `Build()`).
- After `Build()` you can no longer add services.

**Interview question:** "What happens in Program.cs?"
**Also asked as:** "What is the role of WebApplicationBuilder?" · "What is Kestrel?" · "What's the difference between services and middleware?"

**30-sec answer:**
> Program.cs has two phases. First, on the builder, I register services in the DI container: controllers, exception handlers, my own services. Then I call Build, and on the app I configure the middleware pipeline in order: correlation ID, exception handling, routing, authentication, authorization, and finally the endpoints. Run starts Kestrel, ASP.NET Core's built-in web server, which in production usually sits behind a reverse proxy such as IIS or Azure App Service.

---

## 2. Request lifecycle

**One line:** Every request passes through the middleware in order, routing picks the endpoint, model binding fills the parameters, the action runs, and the response returns through the same middleware in reverse.

**Must-say words:** HttpContext · middleware in order · routing · endpoint · model binding · response in reverse

*Analogy:* a letter passing office desks to the manager, and the reply coming back through the same desks.

**The journey of `GET /api/employees/101`:**

    Kestrel receives it → creates HttpContext (Request + Response + User + TraceIdentifier)
      → CorrelationIdMiddleware → RequestTimingMiddleware → UseExceptionHandler
      → routing: which endpoint matches?
      → model binding: "101" (text in the URL) → int id
      → EmployeesController.Get(101) runs
    ← the response travels back through the same middleware in reverse

**Key points:**
- **HttpContext** carries the request and the response through the whole pipeline; every middleware can read or change it.
- **Model binding** (not HttpContext) converts route, query and body values into action parameters.
- A middleware early in the pipeline wraps everything after it: it sees the request first and the response last.

**Interview question:** "Explain the ASP.NET Core request pipeline / request lifecycle."
**Also asked as:** "What happens when a request hits your API?" · "What is HttpContext?" · "What is model binding?"

**30-sec answer:**
> Kestrel receives the request and creates an HttpContext, which carries the request and response through the pipeline. The request passes through each middleware in the order it was registered: for example correlation ID, exception handling, routing, authentication and authorization. Routing selects the endpoint, model binding converts the route and body values into the action's parameters, and the action runs. The response then travels back through the same middleware in reverse, so each middleware sees both the request and the response.

---

## 3. Middleware

**One line:** A middleware is a component in the request pipeline that can act on the request, call `next` to pass it on, act on the response, or short-circuit and return early.

**Must-say words:** request pipeline · `await next(context)` · before and after · short-circuit · `InvokeAsync` · `app.UseMiddleware<T>()`

*Analogy:* one office desk. It looks at the letter, passes it on, sees the reply, or stops the letter itself.

**Easy code:**

    public class RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();   // BEFORE: on the way in
            try
            {
                await next(context);                // pass on, wait for everything after it
            }
            finally
            {
                stopwatch.Stop();                   // AFTER: on the way out, even on errors
                logger.LogInformation("{Path} → {StatusCode} in {ElapsedMs} ms",
                    context.Request.Path, context.Response.StatusCode, stopwatch.ElapsedMilliseconds);
            }
        }
    }

**Key points:**
- Code before `await next(context)` runs on the way in; code after it runs on the way out, once everything later has finished.
- **Short-circuit** (real technical term): a middleware that does not call `next` ends the request there; the controller never runs. Built-in examples: **authorization** (401/403) and **static files**.
- Two ways to write one: inline `app.Use(async (context, next) => …)` for small things; a class with `InvokeAsync` + `app.UseMiddleware<T>()` for real, testable, reusable middleware.
- Response headers must be set before the response starts: use `context.Response.OnStarting(...)` to add a header at the last moment.

**Gotchas:**
- Forgetting `await next(context)` silently short-circuits every request.
- Writing to the response after it has started throws, which is why `OnStarting` is used for headers.

**Interview question:** "What is middleware in ASP.NET Core?"
**Also asked as:** "How do you write custom middleware?" · "What does `next` do?" · "What is short-circuiting?" · "Middleware vs filters?" (filters: Week 4)

**30-sec answer:**
> Middleware is a component in the request pipeline. Each one receives the HttpContext, can work on the request, then calls next to pass it to the next middleware, and can work on the response when it comes back. If it doesn't call next, it short-circuits the pipeline and returns a response itself, like authorization returning 401. I write custom middleware as a class with InvokeAsync, registered with UseMiddleware: for example, correlation ID and request timing in my Workforce API.

---

## 4. Middleware order

**One line:** Middleware runs in the exact order it is registered, so the order decides what each step can see and catch.

**Must-say words:** order of registration · exception handler early · authentication before authorization · endpoints last

*Analogy:* security checks your ID card (who you are) before deciding which rooms you may enter (what you're allowed to do).

**Standard order for an API:**
1. Correlation ID (so every log line has the ID)
2. `UseExceptionHandler` (catches errors from everything after it)
3. `UseHttpsRedirection`, `UseStaticFiles`
4. `UseRouting`, `UseCors`
5. `UseAuthentication` (who are you?) → `UseAuthorization` (are you allowed?)
6. `MapControllers` (always last)

**Classic bugs:**

| Wrong order | What happens |
|---|---|
| `UseAuthorization` before `UseAuthentication` | Nobody is identified yet, so every request gets 401 |
| `UseExceptionHandler` placed late | Errors from the middleware before it aren't caught: a raw error instead of ProblemDetails |
| Correlation ID after the exception handler | Error log lines have no correlation ID |

**Interview question:** "Does middleware order matter? Give an example."
**Also asked as:** "Where do you put the exception handler?" · "Why authentication before authorization?"

**30-sec answer:**
> Yes, middleware runs in the order it's registered. I put correlation ID first so every log has it, then the exception handler early so it catches errors from everything after it. Authentication must come before authorization, because you can't check permissions before you know who the user is; reversed, every request gets 401. Endpoints are always last.

**Lead angle (whole topic):**
- *Team rule:* cross-cutting concerns (correlation ID, timing, error handling) live in middleware, not in every controller; the pipeline order is reviewed like code.
- *Production symptoms:* every request 401 → authorization before authentication. Raw errors instead of ProblemDetails → exception handler too late. Slow endpoints nobody noticed → no request timing.

---

## Capstone (10 Dec): request timing middleware

**Files:** `src/Workforce.Api/Middleware/RequestTimingMiddleware.cs` · Program.cs (registered after `CorrelationIdMiddleware`, before `UseExceptionHandler`).

**What it does:** times every request with `Stopwatch`; logs method, path, status code and milliseconds (in a `finally`, so failed requests are timed too); logs a **SLOW** warning over 1,000 ms; adds an `X-Response-Time-Ms` header via `Response.OnStarting`.

**Results:**

| Request | Status | X-Response-Time-Ms |
|---|---|---|
| `/api/employees/101` | 200 | 2 ms |
| `/api/employees/0` | 400 (ArgumentException → ProblemDetails) | fast |
| `/api/employees/999` with the debugger (F5) | 500 | 1,869 ms, then 1,144 ms |
| `/api/employees/999` without debugging | 500 | 135 ms |
| `/api/employees/report` | 200 | ~5,000 ms → SLOW warning |

**Lessons:**
- **Never measure performance under the debugger:** it inspects every exception (1,144 ms vs 135 ms). Measure without debugging, ideally in Release.
- **Exceptions really cost time:** 135 ms vs 2 ms for a normal request, so exceptions are for errors, not normal flow.
- **Measure, don't assume:** the first guess (JIT warm-up) was wrong; the numbers showed the real cause.
- The same response showed `Server: Kestrel`, `X-Correlation-Id` and `X-Response-Time-Ms`: hosting, correlation and timing working together.

**Awareness only:** `app.Run(...)` (terminal middleware, never calls next) · `app.Map(...)` / `MapWhen` (branch the pipeline by path or condition).
