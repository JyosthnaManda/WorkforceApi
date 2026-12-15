# Week 3: Configuration and logging

Revision notes. Before an interview, read the **Must-say words**, the **30-sec answer** and the **Lead angle** of each section.
The 30-sec answers are model answers: rewrite them in your own words.
**Technical terms** are the words to use in interviews. *Analogies* are only for remembering.

---

## 1. Configuration (layered providers)

**One line:** ASP.NET Core reads settings from several providers in layers, and when the same key appears twice, the provider added last wins.

**Must-say words:** configuration providers · layered · last one wins · appsettings.{Environment}.json · environment variables · user secrets · Azure Key Vault

*Analogy:* sticky notes stacked on a board: the top note (added last) is the one you read.

**Default order (later overrides earlier):**
1. `appsettings.json`
2. `appsettings.{Environment}.json` (Development, QA, Production)
3. User secrets (Development only)
4. Environment variables
5. Command-line arguments

Azure Key Vault is added as another provider in QA and Production.

**Key points:**
- Same key in appsettings (`Timeout: 30`) and an environment variable (`Timeout: 20`) → **20 wins**, because environment variables come later. That lets operations change a value **without a redeploy**.
- Nested keys use `:` in code (`"Payroll:TimeoutSeconds"`) and `__` in environment variables (`Payroll__TimeoutSeconds`).

## 2. Secrets

**One line:** Secrets (connection strings, API keys, passwords) never go in appsettings or the repository: user secrets locally, Azure Key Vault in QA and Production.

**Must-say words:** never in source control · user secrets · Azure Key Vault · managed identity

**Key points:**
- **An API key is a secret too**, not only the connection string (missed in Mock #1).
- Key Vault is accessed with a **managed identity**, so there's no password in the code to read the vault.
- A secret committed to Git stays in the history: **rotate it** (change it), don't just delete the line.

## 3. Options pattern

**One line:** Bind a configuration section to a class with `Configure<T>` and inject `IOptions<T>`, so settings are strongly typed instead of magic string keys.

**Must-say words:** Options pattern · `Configure<T>(GetSection(...))` · `IOptions<T>` · strongly typed · no magic strings

**Easy code:**

    // appsettings.json:  "Payroll": { "TimeoutSeconds": 30, "Currency": "INR" }

    public class PayrollOptions
    {
        public int TimeoutSeconds { get; set; }
        public string Currency { get; set; } = "";
    }

    builder.Services.Configure<PayrollOptions>(builder.Configuration.GetSection("Payroll"));

    public class PayrollService(IOptions<PayrollOptions> options)
    {
        private readonly PayrollOptions _options = options.Value;     // _options.TimeoutSeconds
    }

**Why not `config["Payroll:TimeoutSeconds"]`?** A typo in a string key silently returns **null**, and you find out in production. A typed class groups related settings, has no magic strings, and the compiler catches name mistakes.

**Awareness only:** `IOptionsSnapshot<T>` (re-reads per request, Scoped) · `IOptionsMonitor<T>` (live reload, Singleton-safe) · `ValidateOnStart()` (fail at startup if settings are missing).

**Interview question:** "How do you manage settings and secrets across environments?"
**Also asked as:** "Where do you store a connection string?" · "What is the Options pattern?" · "How does configuration layering work?"

**30-sec answer:**
> Non-secret settings go in appsettings.json, with environment-specific values in appsettings.{Environment}.json. Secrets, like connection strings and API keys, never go in the repo: user secrets locally and Azure Key Vault in QA and Production, accessed with a managed identity. Configuration is layered, so the last provider wins, and environment variables can override values without a redeploy. In code I use the Options pattern, binding a section to a class and injecting IOptions, so settings are strongly typed.

**Lead angle:**
- *Team rule:* no secrets in Git (a pre-commit or CI secret scan helps); every setting group has an options class; `ValidateOnStart` for required settings.
- *Production symptom:* a feature silently using a default or null value → a typo in a string key; a leaked key in an old commit → rotate it.

---

## 4. Logging

**One line:** `ILogger<T>` (injected by DI) writes what the app is doing at a chosen level, and structured logging with `{Placeholders}` makes the values searchable fields.

**Must-say words:** `ILogger<T>` · log levels · structured logging · message template · `{Placeholders}` · never log secrets or personal data · correlation ID · Application Insights / Serilog sinks

*Analogy:* a ship's logbook, written as a form with boxes, not one long sentence.

**Easy code:**

    public class EmployeeService(ILogger<EmployeeService> logger)
    {
        public void Create(int id)
        {
            logger.LogInformation("Creating employee {EmployeeId}", id);      // ✅ structured
            // logger.LogInformation($"Creating employee {id}");              // ❌ interpolation
        }
    }

**Log levels** (least to most serious): `Trace → Debug → Information → Warning → Error → Critical`. The minimum level comes from configuration:

    "Logging": { "LogLevel": { "Default": "Information", "Microsoft.AspNetCore": "Warning" } }

**Why `{Placeholders}`, not `$"..."`:**
1. **Searchable:** the tool stores `EmployeeId = 42` as a field, so you can query every log for employee 42 (KQL in Application Insights: `traces | where customDimensions.EmployeeId == "42"`). With `$"..."` the logger only gets flat text.
2. **No wasted work:** with a template, nothing is built when the level is off; `$"..."` builds the string first and then throws it away.

**Gotchas:**
- Never log passwords, tokens or personal data (an email address is personal data).
- Log exceptions with the exception object: `logger.LogError(ex, "Payroll run failed for {RunId}", runId)`.
- An empty `catch { }` hides failures: handle the error, or log it and rethrow.
- Debug level left on in production = huge log bills and a slower app.

**Interview question:** "How do you do logging in your APIs?"
**Also asked as:** "What is structured logging?" · "What should never be logged?" · "How do you trace one request across logs?"

**30-sec answer:**
> We use ILogger with structured logging, so values like UserId and CorrelationId become searchable fields in Application Insights, where we query them with KQL. Production runs at Information, with framework noise at Warning, and levels can be changed through configuration without a redeploy. Our rules are no secrets or personal data in logs, exceptions logged with the exception object, and a correlation ID on every log line so we can trace one request end to end.

**Lead angle:**
- *Team rule:* templates, never interpolation; no secrets or personal data; no empty catch blocks; analyzers (for example SonarQube) flag them in the build.
- *Production symptom:* "we can't find what happened for this user" → unstructured logs or no correlation ID; a big logging bill → Debug left on.

**Next:** Serilog and sinks (Week 5), Application Insights and distributed tracing (Week 10).
