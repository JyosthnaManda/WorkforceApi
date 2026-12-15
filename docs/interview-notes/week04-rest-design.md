# Week 4: REST API design

Revision notes. Before an interview, read the **Must-say words**, the **30-sec answer** and the **Lead angle** of each section.
The 30-sec answers are model answers: rewrite them in your own words.
**Technical terms** are the words to use in interviews. *Analogies* are only for remembering.

---

## 1. Resources and URLs

**One line:** A REST API is designed around resources (the nouns), each with a URL, and the HTTP method says what to do with it; verbs don't go in the URL.

**Must-say words:** resource · noun, plural · ID in the path · nesting one level · filters and paging in the query string · lowercase with hyphens · API guidelines

*Analogy:* a library: every book has a shelf address; you go to the same address and say what you want to do.

| ❌ Action-style | ✅ REST |
|-|-|
| `POST /getEmployees` | `GET /api/employees` |
| `POST /createEmployee` | `POST /api/employees` |
| `POST /deleteEmployee?id=5` | `DELETE /api/employees/5` |
| `GET /getEmployeeLeaves?empId=5` | `GET /api/employees/5/leaves` |
| `POST /api/approveLeave?leaveId=12` | `PATCH /api/leaves/12` `{ "status": "Approved" }` or `POST /api/leaves/12/approval` |

**Rules:** plural nouns (`/employees`) · the ID in the path (`/employees/5`) · nest for "belongs to", one level only (`/employees/5/leaves`) · filters, sorting and paging in the query string (`?department=HR&page=2`) · lowercase with hyphens (`/leave-requests`).

**"Designing around resources" means:** first list the things the business manages (employees, departments, leave requests), give each an address, then decide which HTTP methods apply. Not a list of functions (`getEmployeeList`, `approveLeave`), which grows into an inconsistent list of verbs.

**Gotcha:** making a verb URL plural doesn't fix it (`/approveLeaves` is still an action in the URL).

## 2. HTTP methods

**One line:** GET reads, POST creates, PUT replaces the whole resource, PATCH changes some fields, DELETE removes.

**Must-say words:** GET is safe · PUT = full replace · PATCH = partial · POST returns 201 + Location · DELETE returns 204

| Method | Example | Success |
|-|-|-|
| GET | `/api/employees`, `/api/employees/5` | 200 (404 if missing) |
| POST | `/api/employees` | **201 Created + Location** |
| PUT | `/api/employees/5` (all fields) | 200 or 204 |
| PATCH | `/api/employees/5` (changed fields only) | 200 or 204 |
| DELETE | `/api/employees/5` | 204 |

**Key points:**
- **PUT with only some fields** (`{ "phone": "98..." }`) is unsafe: required fields fail validation (400) or the other fields are overwritten with null. Partial change = **PATCH**.
- **Location** is a response header with the URL of the new resource (`Location: /api/employees/6`), so the client can GET it straight away. It's strongly recommended for a 201, not compulsory. `Results.Created(url, body)` / `CreatedAtAction(...)` set it.
- **Bulk POST:** no single Location; return the new IDs in the body (201 or 200), per-item results for partial success, or **202 Accepted + a job-status URL** for a background import. Decide all-or-nothing vs partial success, document it, and limit the batch size.
- **Always-200 APIs** (common in enterprise projects) work, but clients, gateways and monitoring can't act on the status. For new APIs use precise codes; don't change an existing API suddenly, because that's a **breaking change** (introduce it in a new version).

## 3. Status codes

**One line:** The first digit tells the story: 2xx success, 3xx redirect, 4xx the client's mistake, 5xx the server's mistake.

**Must-say words:** 201 Created · 204 No Content · 400 validation · 401 unauthenticated · 403 forbidden · 404 · 409 conflict · 429 rate limit · 500 real bug · retry only 5xx/429 · alert on 5xx

| Code | Meaning |
|-|-|
| 200 / 201 / 202 / 204 | OK · Created (+ Location) · Accepted for later · No Content |
| 400 | Invalid input (validation) |
| **401** | **Not authenticated:** no or expired token, "who are you?" (named "Unauthorized" by a historical mistake) |
| **403** | **Authenticated but not allowed:** "I know who you are, you can't do this" |
| 404 / 409 / 429 | Not found · Conflict (duplicate, concurrent update) · Too many requests |
| 500 / 502 / 503 / 504 | Bug · Bad gateway · Service unavailable · Gateway timeout |

*Analogy:* 401 = no ID card; 403 = ID card OK, room locked. (Authentication = who are you; authorization = what may you do.)

**Gotchas:** validation errors returned as 500 (false alarms) · clients retrying 4xx (they'll fail again) · stack traces in a 500 (use ProblemDetails with a safe message).

## 4. Idempotency

**One line:** An operation is idempotent if doing it once or many times leaves the same result; GET, PUT and DELETE are, POST is not.

**Must-say words:** idempotent · safe (GET only) · retries · duplicate POST · Idempotency-Key header · retry only idempotent calls

*Analogy:* a lift button (idempotent) vs a vending machine (not).

| Method | Idempotent? | Safe? |
|-|-|-|
| GET | ✅ | ✅ |
| PUT, DELETE | ✅ | ❌ |
| POST | ❌ | ❌ |
| PATCH | depends (`phone = x` yes, `salary + 1000` no) | ❌ |

**Key points:**
- A lost response or a double tap makes the client repeat a POST → duplicates (two leave requests, a double payment).
- Fix in two layers: **disable the button in the UI**, and support an **Idempotency-Key** on the server (the same key returns the first result instead of repeating the action). Never trust the UI alone.
- Retry libraries should retry only idempotent calls automatically.
- Building idempotency keys: Week 6.

---

**Interview question:** "What makes a good REST API?" / "How do you define API standards for your team?"
**Also asked as:** "PUT vs PATCH?" · "401 vs 403?" · "What is idempotency?" · "Which status code for a create?" · "How do you enforce API design standards across teams?" (EY question bank)

**30-sec answer:**
> I design endpoints around resources, plural nouns with the ID in the path, and the HTTP method expresses the action: GET reads and never changes data, POST creates and returns 201 with a Location header, PUT replaces, PATCH updates part of a resource, DELETE returns 204. I use precise status codes: 400 for validation with ProblemDetails, 401 when the caller isn't authenticated, 403 when they're authenticated but not allowed, and 500 only for real bugs. GET, PUT and DELETE are idempotent, so they can be retried safely; for important POSTs like payments, I support an idempotency key.

**Lead angle:**
- *Team rule:* written API guidelines (naming, methods, status codes, error format, versioning), checked in code review and visible in the OpenAPI document.
- *Production symptoms:* data deleted by a crawler → a GET that changes data; fields wiped → PUT used as a partial update; duplicate orders → retried POST with no idempotency key; false 5xx alerts → validation errors returned as 500.

**Next:** validation and OpenAPI (16 Dec) · JWT / OAuth2 (travel days).
