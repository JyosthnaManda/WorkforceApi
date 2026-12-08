# Week 3: init, required, nullable reference types and null operators

Revision notes. Before an interview, read the **Must-say words**, the **30-sec answer** and the **Lead angle**.
The 30-sec answer is a model answer: rewrite it in your own words.

---

## init, required, nullable reference types, null operators

**One line:** `init` and `required` make objects that are created complete and can't be changed by accident; nullable reference types make the compiler warn wherever a null could crash, before the code runs.

**Must-say words:** init = set only while creating · required = must set at creation · required + init · named, not positional · string = never null · string? = may be null · compile-time warnings, not a run-time check · treat warnings as errors · `?.` only if it's there · `??` or else · `??=` set only if empty · `!` silences the warning only

**Analogies:**
- `init`: the date of birth on an Aadhaar card. Filled in once when the card is made, never changed.
- `required`: an online form with red-star (*) fields. Submit is blocked until they're filled.
- Nullable reference types: a "may contain nuts" label. It doesn't remove the nuts; it warns you to check.
- `<Nullable>enable</Nullable>`: switching on a smoke detector. Stricter, not "allow null".
- `?.` knock on the door (only if someone's home) · `??` curd rice if the main dish is over · `??=` fill the bottle only if empty · `!` tape over the smoke detector.

**Easy code:**

    public class StaffMember
    {
        public required int Id { get; init; }          // must set, never changes
        public required string Name { get; init; }
        public string? Location { get; init; }         // optional: may be null
        public StaffMember? Manager { get; init; }
    }

    var asha = new StaffMember { Id = 101, Name = "Asha" };   // ✅ inside { } = during creation
    var bad  = new StaffMember { Id = 103 };                  // ❌ CS9035: Name is required
    asha.Id = 999;                                            // ❌ CS8852: init-only

    string city = asha.Location ?? asha.Manager?.Location ?? "Unknown";   // own → manager's → default
    asha.Skills ??= new List<string>();                                  // create only if null

**Key points:**

| Combination | Must set at creation? | Can change later? | Use for |
|---|---|---|---|
| `{ get; set; }` | no | yes | ordinary mutable data |
| `{ get; init; }` | no | no | set-once data (but may stay null) |
| `required … { get; set; }` | yes | yes | must exist, legitimately changes (Status, Location) |
| `required … { get; init; }` | yes | no | IDs, creation data, DTOs |

- "While creating" = inside the `{ }` right after `new` (or in a constructor). The next line is already too late.
- `init` alone does not force a value: `new Employee()` compiles and Name stays null. `required` closes that gap.
- Constructor vs `required`: both force values, but a constructor is positional (two strings swapped = compiles = wrong data); `required` + object initializer is named and any order. Use a constructor for 2–3 values or when creation needs validation logic.
- `string` = a promise "never null"; `string?` = "may be null". It applies to all reference types (classes, records, List, arrays). Value types are unaffected (`int?` is the old `Nullable<int>`).
- Two warnings to recognise: **CS8600** null put into a non-nullable type · **CS8602** using (`.`) a maybe-null value without a check. **CS8618**: a non-nullable property never set → fix with `required`, `string?` or a default (`= ""`).
- Nullable is on per project (`<Nullable>enable</Nullable>`), on by default for .NET 6+. Warnings only: nothing changes at run time.
- Versions: `init` C# 9 · `required` C# 11 · nullable reference types C# 8.

**Production trade-offs → fixes:**

| Problem | Fix |
|---|---|
| Turning on Nullable in an old project gives hundreds of warnings | Enable file by file (`#nullable enable`) or project by project; fix new code first |
| `!` used everywhere to silence warnings, so it still crashes | Treat `!` as a code-review flag; prefer a real check, `??` or `required` |
| Warnings ignored ("it's just yellow") | Make nullable warnings errors in CI (`TreatWarningsAsErrors`) |
| Request DTOs half-filled | `required` on request properties + validation for the values (Week 4) |
| `init` on a value that legitimately changes, so people work around it | `init` for identity/creation data; `set` for values that change |

**Gotchas:**
- `<Nullable>enable</Nullable>` makes the compiler stricter; it does not mean "allow nulls".
- With nullable enabled, `string city = null;` still compiles: it's a warning, not an error.
- `emp!.Name` with a null `emp` → NullReferenceException at run time; `!` only silenced the compiler.
- Answer "what does this give?" questions with the value first ("null", "Bangalore"), then the reason.

**Interview question:** "How do you prevent NullReferenceExceptions in C#?"
**Also asked as:** "What are nullable reference types?" · "string vs string?" · "What does `required` do?" · "init vs set?" · "What do `?.` and `??` do?" · "What does the `!` operator do?" · "Constructor vs object initializer?"

**30-sec answer:**
> I enable nullable reference types, so string means never null and string? means it may be null, and the compiler warns wherever a null could crash. These are compile-time warnings, so as a team we treat them as errors. For objects, I use required with init: the compiler forces every required value at creation, and it can't be changed afterwards. In code, the ?. operator avoids the crash and ?? gives a sensible default. I keep the null-forgiving operator rare, because it only silences the warning, and it still crashes at run time if you're wrong.

**Lead angle:**
- *Team rule:* Nullable enabled in every project; new DTOs use `required` + `init`; `!` needs a comment justifying it; nullable warnings fail the build.
- *Production symptom:* frequent NullReferenceException in the logs → nullable warnings ignored or silenced with `!`.

**Demo (W3.2):** `Workforce.Labs/Week03/ModernCSharp/InitRequiredNullableDemo.cs`
Step A: CS9035 (Name missing) · CS8852 (`asha.Id = 999`) · CS8600 (`string ravisCity = ravi.Location`) · CS8602 (`ravi.Location.Length`).
Output: Asha: manager Jyosthna, city Bangalore (her own Location is null, so the manager's is used) · Ravi: manager NoManager, city Unknown · Ravi skills: C# (`??=` created the list once, then left it alone).

**Awareness only:** `[SetsRequiredMembers]` on a constructor; nullable attributes (`[NotNull]`, `[MaybeNull]`).
