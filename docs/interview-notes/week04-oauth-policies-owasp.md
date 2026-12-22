# Week 4: OAuth2, OIDC, authorization policies and OWASP

Revision notes. Before an interview, read the **Must-say words**, the **30-sec answer** and the **Lead angle** of each section.
The 30-sec answers are model answers: rewrite them in your own words.
**Technical terms** are the words to use in interviews. *Analogies* are only for remembering.

---

## 1. OAuth2

**One line:** OAuth2 is a standard way for an app to get permission to call an API on a user's behalf without ever seeing their password; the result is an access token.

**Must-say words:** authorization (not authentication) · access token · scopes · consent · resource owner · client · authorization server · resource server

*Analogy:* a hotel key card: shown your ID once at reception, it opens only certain rooms, until checkout.

| Role | Who | In the Workforce world |
|-|-|-|
| Resource owner | The user | Priya, the HR admin |
| Client | The app wanting access | The Workforce web app |
| Authorization server | Checks the user, issues tokens | Entra ID |
| Resource server | The API with the data | Workforce API |

**Key points:**
- **Scopes** (e.g. `employees.read`, `employees.write`) limit what the token allows; the user or an admin consents.
- The client app **never sees the password**: the user types it only on Entra ID's page.
- A read-only token calling POST gets **403 only if the API checks the scope** with a policy; `[Authorize]` alone just checks the token is valid.

## 2. OIDC (OpenID Connect)

**One line:** OIDC is a layer on top of OAuth2 that adds login: an ID token tells the client app who the user is.

**Must-say words:** authentication · ID token (for the client) · access token (for the API) · "Sign in with Microsoft / Google" · audience

*Analogy:* the hotel gives a welcome slip with your name (ID token) and a key card for the doors (access token).

| Token | Answers | Read by |
|-|-|-|
| ID token | Who logged in? (name, email, `sub`) | The client app ("Welcome, Priya") |
| Access token | What may this app do? (scopes, roles) | The API |

**Key point:** the API accepts **only access tokens** (checked by audience), never ID tokens. **OAuth2 = permission; OIDC = identity on top.**

## 3. The two flows

**One line:** A flow (grant type) is the steps an app follows to get a token: Authorization Code + PKCE when a user logs in, Client Credentials when an app calls on its own.

**Decider:** *Is a person logging in?* Yes → **Authorization Code + PKCE**. No → **Client Credentials**.

**Authorization Code + PKCE (user):**
1. The user clicks Login → the **client app** sends them to Entra ID's page.
2. They log in there (password + MFA) → Entra ID sends a short **one-time code** (through the browser, not a safe place, so no token there).
3. The client app **swaps the code for tokens** in a direct call (in the browser for an SPA; on the server for MVC).
4. The app calls the API with the access token. The **API is not involved in login**; it only checks tokens.

**PKCE** ("pixie"): before step 1 the app makes a **one-time random secret** (the code verifier) and sends only a scrambled version; at the swap it must show the original, so a **stolen code is useless**. Required for SPAs and mobile apps. *Analogy:* a dry-cleaner ticket plus a secret word.

**Client Credentials (no user):** the app proves its own identity (managed identity, certificate or client secret) → gets an access token (e.g. `Employees.Read`) → calls the API. Used for background jobs and service-to-service calls. *Analogy:* a company pass for the cleaning crew.

**Three different things:**

| Term | Secret? | Lifetime | Used by |
|-|-|-|-|
| Client ID | No (public app ID) | Permanent | Every flow |
| Client secret | Yes → Key Vault | Months, rotated | Server-side apps, Client Credentials; never in Angular/React |
| PKCE code verifier | Yes, for seconds | One login | Authorization Code + PKCE |

**Avoid:** the Implicit and Password flows (the Password flow even skips MFA).

**Passwords and MFA:** either the app stores **salted hashes** itself (ASP.NET Core Identity, with its own 2FA) **or** Entra ID holds the passwords and does MFA; never both. Hashing protects stored passwords; MFA protects the login. With Entra ID, MFA is enforced through **Conditional Access policies**, and the app must never collect passwords itself.

## 4. Authorization policies

**One line:** Policies define authorization rules once, by business name, in `AddAuthorization`, and endpoints refer to them by name.

**Must-say words:** policy-based authorization · `AddPolicy` · `RequireRole` · `RequireClaim("scp", ...)` · resource-based authorization · fallback policy · `[AllowAnonymous]` · secure by default

*Analogy:* a rulebook at security instead of hand-written signs on every door.

    builder.Services.AddAuthorization(o =>
    {
        o.AddPolicy("CanDeleteEmployees", p => p.RequireRole("HRAdmin", "PayrollManager"));
        o.AddPolicy("CanWriteEmployees",  p => p.RequireRole("HRAdmin")
                                                .RequireClaim("scp", "employees.write"));
        o.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
    });

    [Authorize(Policy = "CanDeleteEmployees")]   // or .RequireAuthorization("...") in Minimal APIs

**Key points:**
- Roles scattered as strings across controllers are hard to change; a policy changes in **one place**.
- **Scope** = what the app may do; **role** = what the user is; often both are required.
- Data-dependent rules ("only your own profile", "only your team's leave") need a **custom requirement + handler** (resource-based authorization): compare the record's owner with the user's `sub`. A role alone isn't enough.
- **Fallback policy:** every endpoint requires login unless marked `[AllowAnonymous]`, so a forgotten `[Authorize]` doesn't open an endpoint.

## 5. OWASP API basics and DTOs

**One line:** OWASP's API Security Top 10 lists the most common API mistakes; number 1 is BOLA, reading or changing someone else's record by changing the ID.

| Risk | Simple words | Fix |
|-|-|-|
| **BOLA** (Broken Object Level Authorization), #1 | `/api/payslips/1045` shows another employee's payslip | Ownership check on every ID endpoint → 403 or 404 |
| Broken Authentication | Weak token checks | Full JWT validation, Entra ID |
| Broken Function Level Authorization | An ordinary user calls an admin endpoint | Policies + fallback policy |
| Broken Object Property Level Authorization | Returning extra fields (salary) or accepting them (`"role": "Admin"`) | DTOs in and out |
| Security Misconfiguration | Swagger in Production, stack traces, secrets in config | Development-only Swagger, ProblemDetails, Key Vault |

**DTOs (Data Transfer Objects):** use DTOs for requests and responses; keep database entities inside the API.

    public record CreateEmployeeRequest(string Name, string Email, string Department);    // in
    public record EmployeeResponse(int Id, string Name, string Email, string Department); // out
    // The server sets Role; Salary has its own protected endpoint; entities never leave the API.

- Request DTOs stop **mass assignment** (a client setting its own role or salary).
- Response DTOs stop **over-exposure** (salary, internal flags).
- The database can change without breaking the API contract.

---

**Interview question:** "How do you implement authentication and authorization in your APIs?"
**Also asked as:** "OAuth2 vs OIDC?" · "Which OAuth2 flow for a background job / an SPA?" · "What is PKCE?" · "Roles or policies?" · "What is BOLA?" · "Why use DTOs?" (EY question bank: "API security using JWT or OAuth2")

**30-sec answer:**
> Users sign in through Entra ID with the Authorization Code flow and PKCE; OIDC gives the app an ID token for who they are, and the API receives an access token with scopes and roles. Background services use the Client Credentials flow with a managed identity. In the API, I use named authorization policies, combining roles and scopes, with a fallback policy so everything is authenticated by default, and resource-based checks so users can only reach their own records, which prevents BOLA, the top OWASP API risk. Request and response DTOs stop mass assignment and over-exposure.

**Lead angle:**
- *Team rules (security review checklist):* secure by default (fallback policy); every ID endpoint checks ownership; DTOs in and out; policies on every write endpoint; no secrets in code, tokens or logs; validate all input; no Implicit or Password flows.
- *Production symptoms:* users seeing others' data → BOLA; a read-only client creating records → no scope policy on POST; a new endpoint open to everyone → no fallback policy; a user making themselves admin → entity bound directly.

**Next:** Week 4 capstone (Thu 24): JWT + a policy + validation in the Workforce API.
