# Week 4: Validation, OpenAPI and IHttpClientFactory

Revision notes. Before an interview, read the **Must-say words**, the **30-sec answer** and the **Lead angle** of each section.
The 30-sec answers are model answers: rewrite them in your own words.
**Technical terms** are the words to use in interviews. *Analogies* are only for remembering.

---

## 1. Validation: why and where

**One line:** Validation checks the input before using it, and bad input is rejected with 400 Bad Request and a ProblemDetails body, before any business logic or database work runs.

**Must-say words:** validate at the edge · fail fast · 400 + ProblemDetails · never trust the client · defence in depth · input validation vs business rules

*Analogy:* the bank clerk checks the form before opening the account.

| Kind | Checks | Example | Where |
|-|-|-|-|
| **Input validation** | The shape of the data | Email required, salary > 0, name ≤ 100 chars | The request model, at the API edge |
| **Business rules** | Rules that need data or context | Leave requested ≤ leave balance | The domain / service layer |

**Key points:**
- The API validates **even if the UI does**: other apps, scripts and tools like Postman can call it directly (**defence in depth**, "never trust the client").
- Without validation the API doesn't always crash: it can **silently save bad data** (worse), or throw deep in the code and return a misleading **500**.

## 2. Validation in ASP.NET Core

**One line:** DataAnnotations attributes on the request class are checked during model binding, and `[ApiController]` turns invalid input into an automatic 400 with ValidationProblemDetails.

**Must-say words:** DataAnnotations · `[Required]` `[StringLength]` `[Range]` `[EmailAddress]` · `[ApiController]` automatic 400 · ValidationProblemDetails · `ModelState.IsValid` · FluentValidation

**Easy code:**

    public class CreateEmployeeRequest
    {
        [Required, StringLength(100)] public string Name { get; set; } = "";
        [Required, EmailAddress]      public string Email { get; set; } = "";
        [Range(1, 10_000_000)]        public decimal Salary { get; set; }
    }

**The response** for a missing email:

    { "status": 400, "title": "One or more validation errors occurred.",
      "errors": { "Email": [ "The Email field is required." ] } }

**Key points:**
- **`[ApiController]` OR `ModelState.IsValid`, not both.** With `[ApiController]`, the check is automatic and the action never runs on bad input. Without it, nobody checks unless you write `if (!ModelState.IsValid) return ValidationProblem(ModelState);` in **every** action; otherwise the action runs with bad input.
- **Minimal APIs:** not automatic; **.NET 10** adds opt-in validation with `builder.Services.AddValidation()`.
- **FluentValidation** (awareness): a library for complex, cross-field rules written in code.

*Analogy:* `[ApiController]` is an automatic security gate at the entrance; `ModelState.IsValid` is a guard you must place at every door.

**Interview question:** "How do you handle validation in your APIs?"
**Also asked as:** "What does `[ApiController]` do?" · "Where do business rules go?" · "Why validate on the server if the UI validates?" · "400 or 422?"

**30-sec answer:**
> I validate at the API edge and fail fast. Request models use DataAnnotations, and `[ApiController]` returns a 400 with ValidationProblemDetails automatically, so invalid input never reaches the action. Complex rules go in FluentValidation, and business rules that need data live in the domain layer. The API always validates, even when the UI does, because anyone can call it directly.

**Lead angle:**
- *Team rule:* every API controller has `[ApiController]`; every request model has validation and a test.
- *Production symptoms:* records with missing fields in the database, or 500s caused by bad input → validation missing or `ModelState` not checked.

---

## 3. OpenAPI / Swagger

**One line:** OpenAPI is a standard JSON/YAML document describing every endpoint, parameter, model and status code; Swagger UI is an optional viewer that reads it and lets you try the endpoints.

**Must-say words:** OpenAPI document · `AddOpenApi()` + `MapOpenApi()` · /openapi/v1.json · Swagger UI = viewer · contract between teams · client generation · Development only

*Analogy:* OpenAPI is the menu (the PDF); Swagger UI is the waiter who lets you taste (the PDF reader).

    builder.Services.AddOpenApi();
    var app = builder.Build();
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();                                                     // the document
        app.UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/v1.json", "v1"));    // the viewer
    }

**Key points:**
- **Swagger UI doesn't work without the OpenAPI document:** it only displays it.
- Older projects use **Swashbuckle** (`AddSwaggerGen()` + `UseSwaggerUI()`), which does both; .NET 9/10 generates the document **built in**.
- It's the **contract** with front-end and other teams, clients can be **generated** from it, and API standards are **reviewable** in one place.
- Generated from code, it **stays in sync** automatically.
- **Swagger UI open in Production = no:** it exposes every endpoint and model. Enable it only in Development, or protect it.

**30-sec answer:**
> We generate an OpenAPI document from the code, so it's always in sync, and it acts as the contract with the front-end and other teams, who can also generate clients from it. Swagger UI is just a viewer for that document, and we enable it only in Development, because exposing it in Production shows the whole API surface.

---

## 4. IHttpClientFactory

**One line:** IHttpClientFactory creates and manages `HttpClient` objects for calls to other APIs, pooling and recycling the connection handlers to avoid socket exhaustion and stale DNS.

**Must-say words:** socket exhaustion · stale DNS · handler pooling and recycling · typed client · `AddHttpClient<T>` · resilience handler

*Analogy:* a taxi stand: cars are reused, and old ones are swapped out regularly.

| Wrong way | Production problem |
|-|-|
| `new HttpClient()` per request | **Socket exhaustion** under load: connections stay in TIME_WAIT, calls start failing |
| One static `HttpClient` forever | Never picks up **DNS changes** |

    builder.Services.AddHttpClient<PayrollApiClient>(c =>
    {
        c.BaseAddress = new Uri("https://payroll.example.com/");
        c.Timeout = TimeSpan.FromSeconds(10);
    });

**Key points:**
- A typed client is **Transient**: injecting it into a Singleton is a **captive dependency**.
- `.AddStandardResilienceHandler()` adds retries, timeouts and a circuit breaker (Week 9).
- A third-party **API key** for that client is read from **Key Vault** through the Options pattern and added as a header.

**30-sec answer:**
> For outgoing HTTP calls I use IHttpClientFactory with typed clients. Creating an HttpClient per request causes socket exhaustion under load, and a single static one misses DNS changes. The factory pools and recycles the handlers, and I add a resilience handler for retries and timeouts.

**Lead angle (whole file):**
- *Team rules:* `[ApiController]` everywhere; OpenAPI generated from code, UI in Development only; no `new HttpClient()` in request code.
- *Production symptoms:* bad data saved → validation missing; API surface exposed → Swagger UI public; intermittent outgoing-call failures under load → socket exhaustion.
