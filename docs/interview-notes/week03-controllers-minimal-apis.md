# Week 3: Controllers vs Minimal APIs

Revision notes. Before an interview, read the **Must-say words**, the **30-sec answer** and the **Lead angle** of each section.
The 30-sec answers are model answers: rewrite them in your own words.
**Technical terms** are the words to use in interviews. *Analogies* are only for remembering.

---

## 1. Controllers

**One line:** A controller is a class that groups related endpoints as action methods, with attributes for routing, and `[ApiController]` adds API conventions such as an automatic 400 for invalid input.

**Must-say words:** controller class · action method · attribute routing · `[ApiController]` · automatic 400 · model binding · filters

*Analogy:* a department office with many counters (actions) under one signboard (the route).

**Easy code:**

    [ApiController]
    [Route("api/employees")]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _service;
        public EmployeesController(IEmployeeService service) => _service = service;   // DI

        [HttpGet("{id}")]
        public ActionResult<Employee> Get(int id) => Ok(_service.Get(id));

        [HttpPost]
        public IActionResult Create(CreateEmployeeRequest request)
        {
            var employee = _service.Create(request);
            return CreatedAtAction(nameof(Get), new { id = employee.Id }, employee);
        }
    }

**Key points:**
- **`[ApiController]`** gives: an **automatic 400 Bad Request** (ProblemDetails) when the model is invalid, binding rules (complex types from the body), and attribute routing required.
- Controllers support **filters** (action, exception, authorization filters) and are the familiar structure for large teams.
- `ControllerBase` (no views) is for APIs; `Controller` adds MVC view support.

---

## 2. Minimal APIs

**One line:** Minimal APIs map endpoints directly in Program.cs (or extension methods) with lambdas, with less ceremony and slightly less overhead, and `MapGroup` keeps related routes together.

**Must-say words:** `MapGet` / `MapPost` · lambda handler · `Results.Ok` / `Results.Created` · `MapGroup` · route group · less ceremony

*Analogy:* a food truck: one counter, no building, fast to set up.

**Easy code:**

    var employees = app.MapGroup("/api/employees")
                       .RequireAuthorization();                       // applies to every route in the group

    employees.MapGet("/{id}", (int id, IEmployeeService service) =>
        Results.Ok(service.Get(id)));

    employees.MapPost("/", (CreateEmployeeRequest request, IEmployeeService service) =>
    {
        var employee = service.Create(request);                      // body bound from JSON
        return Results.Created($"/api/employees/{employee.Id}", employee);
    });

    var leaves = employees.MapGroup("/{employeeId}/leaves");          // nested group: /api/employees/5/leaves

**Key points:**
- Parameters are bound automatically: route values (`id`), the JSON **body** for complex types (POST), and services from DI.
- **`MapGroup`** gives a shared prefix and shared settings (authorization, tags, filters); groups can be **nested**, and you can have as many groups as you want.
- Validation is **not automatic** like `[ApiController]`; you add it yourself (endpoint filters or a validation library).

---

## 3. Which one to choose

| | Controllers | Minimal APIs |
|-|-|-|
| Best for | Large APIs, big teams, many endpoints | Small services, microservices, simple APIs |
| Structure | One class per resource | Route groups, extension methods |
| Validation | Automatic 400 with `[ApiController]` | Add it yourself |
| Filters | Rich filter pipeline | Endpoint filters (simpler) |
| Performance | Very good | Slightly faster, less overhead |

**Gotchas:**
- Minimal APIs written all inside Program.cs become unreadable: move each group into an extension method (`app.MapEmployeeEndpoints()`).
- Don't mix both styles randomly in one service; pick one per service and document why.

**Interview question:** "Controllers or Minimal APIs: which would you choose?"
**Also asked as:** "What does `[ApiController]` do?" · "What is `MapGroup`?" · "Are Minimal APIs production-ready?"

**30-sec answer:**
> Both are production-ready. For a small microservice I'd choose Minimal APIs: less ceremony, a bit faster, and route groups keep endpoints organised. For a large API with many endpoints and a bigger team, I'd choose controllers, because the structure is familiar, `[ApiController]` gives automatic 400 responses for invalid input, and the filter pipeline is richer. The important thing is one consistent style per service.

**Lead angle:**
- *Team rule:* one style per service, decided up front; Minimal API endpoints are grouped in extension methods, never one long Program.cs.
- *Production symptom:* invalid input reaching the database or causing 500s in a Minimal API → validation was forgotten, because it isn't automatic there.

**Demo:** `Results.Created` and `MapGroup` (nested groups, `.RequireAuthorization()`), 11 Dec.
