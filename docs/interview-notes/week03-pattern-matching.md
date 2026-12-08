# Week 3: Pattern matching and switch expressions

Revision notes. Before an interview, read the **Must-say words**, the **30-sec answer** and the **Lead angle**.
The 30-sec answer is a model answer: rewrite it in your own words.

---

## Pattern matching (is, switch expressions, property and relational patterns)

**One line:** Pattern matching checks an object's type, properties or value range and acts on it in one readable expression, instead of long if/else chains and casts.

**Must-say words:** check + cast in one step · returns false, never throws · switch expression returns a value · arm = pattern => result · top to bottom, first match wins · most specific first · `_` last · comma = AND · `and / or / not` · C# 7 → 8 → 9 · boundary values · rates in config, not code

**Analogies:**
- `is` type pattern: a security guard checks your ID and hands you the badge in the same moment.
- Switch expression: a railway fare chart. Find your row, read the fare; `_` is the "anyone else" row at the bottom.
- Property pattern: a Naukri filter (Location + Experience). Whatever fits the shape matches.
- Relational patterns: income tax slabs. Each slab is a range; you fall into the first one that fits.

**Easy code:**

    if (emp is Manager m) Console.WriteLine(m.TeamSize);     // check + cast; false for non-managers, no exception
    if (emp is not null) { ... }

    string Access(Employee e) => e switch
    {
        { Dept: "IT", Role: "Manager" } => "Full access",     // most specific first; comma = AND
        { Dept: "IT" }                  => "IT access",
        { Role: "Manager" }             => "Manager access",
        _                               => "Basic access"     // anything else, always last
    };

    string Band(int hours) => hours switch
    {
        < 0            => "Invalid",
        < 40           => "Normal",
        >= 40 and < 50 => "Overtime",                         // 40 is Overtime (boundary)
        >= 50          => "Over limit"
    };

**Key points:**

| Feature | C# version | Example |
|---|---|---|
| Type pattern `is T x` | C# 7 | `if (o is int hours)` |
| Switch expression, property pattern | C# 8 | `role switch { "Tester" => "QA", _ => "OTHER" }` · `{ Dept: "IT" }` |
| Relational + logical patterns | C# 9 | `>= 40 and < 50` · `"IT" or "HR"` · `is not null` |

- `is` **asks** (non-match = false, the `if` body is skipped); a forced cast `(int)o` **orders** and throws `InvalidCastException` on the wrong type.
- Switch **statement** does things (case/break); switch **expression** gives back a value (`var x = v switch {...};`).
- Arms are checked top to bottom and the **first match wins**: `_` first swallows everything (compile error **CS8510**); a general arm above a specific one silently wins (an IT Manager gets "IT access").
- No `_` and nothing matches → warning **CS8509**, then `SwitchExpressionException` at run time. When every value is covered (like `Band`), no `_` is needed.
- Inside patterns use the words `and / or / not`, not `&& / || / !`.
- A property pattern never matches null, so the null check is built in.

**Production trade-offs → fixes:**

| Problem | Fix |
|---|---|
| Wrong arm order gives a wrong result silently | Most specific first + a unit test for every arm and every boundary (39, 40, 49, 50) |
| Business numbers (rates) hard-coded: every change needs a deployment | Keep the rule shape in code, the numbers in config or the DB (Story 1's switch table) |
| The switch keeps growing (30+ arms, used in many places) | Move to the strategy pattern (Week 7 LLD) |
| A new subtype is added and nobody updates the switch | `_ => throw new ArgumentException(...)`, so it fails loudly instead of returning 0 |

**Gotchas:**
- Boundary values are where bugs hide: knowing the rule isn't enough, test 40 and 50.
- `arm` = one `pattern => result` line (the word used in compiler errors).
- Awareness only: list patterns `[1, .., 5]` (C# 11), positional/deconstruct patterns.

**Interview question:** "What is pattern matching in C#, and where have you used it?"
**Also asked as:** "What's a switch expression?" · "Switch statement vs switch expression?" · "What's new in C# 8 / 9?" · "How do you replace a long if-else chain?" · "What's the difference between `is` and a cast?"

**30-sec answer:**
> Pattern matching lets me check an object's type, properties or value ranges and act on it in one readable expression. The is pattern checks and casts in one step, and returns false instead of throwing. A switch expression maps each pattern to a result; arms are checked top to bottom, so I put the most specific first. With property patterns and relational patterns like greater-or-equal 40 and less than 50, rules such as billing rates or overtime bands read like the requirement. As a lead, I keep the changing numbers in config, not in the switch, and make sure every arm and boundary has a unit test. For example, in my Workforce API's global exception handler, a switch expression maps ArgumentException to 400 and everything else to 500.

**Lead angle:**
- *Team rule:* switch expressions for small, stable rules; most specific arm first; every arm and boundary unit-tested; changing numbers live in config, not code.
- *Production symptom:* "some employees are billed at the wrong rate" → check the arm order and the boundaries first.

**Demo (W3.1):** `Workforce.Labs/Week03/ModernCSharp/PatternMatchingDemo.cs`
Asha (Manager, Onsite, 45 h) → 9000, Overtime · Ravi (Manager, Offshore, 40 h) → 7000, Overtime · Kiran (Developer, Onsite, 38 h) → 6000, Normal · Divya (Tester, Offshore, 52 h) → 4500, Over limit · Vikram (Contractor, 900/h, 41 h) → 7200, Overtime + "contractor overtime needs approval".

**Later (gap log):** unit tests for the W3.1 rules (xUnit) in the testing topic.
