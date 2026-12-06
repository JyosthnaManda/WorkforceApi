# Week 2: LINQ

Revision notes. Before an interview, read the **Must-say words**, the **30-sec answer** and the **Lead angle** of each section.
The 30-sec answers are model answers: rewrite them in your own words.

Answer structure for "What is X?": **what it is → how it works → why it matters → when to use it.**
For "X vs Y?": **what they share → the key difference → when to use each.**

---

## 1. Deferred execution

**One line:** A LINQ query runs when you USE the result, not when you WRITE it.

**Must-say words:** deferred execution · defines vs runs · enumerate (foreach, ToList, Count, First) · re-runs on every use · sees the latest data · materialise once with ToList() · snapshot

**Analogy:** a recipe card vs the cooked meal. `Where` / `Select` write the recipe; `foreach`, `ToList()`, `Count()` or `First()` cook it. Cook twice → cooked twice, with the ingredients as they are at cooking time. `ToList()` = cook once and keep the dish (a photo of the data at that moment).

**Easy code:**

    var aNames = people.Where(p => p.StartsWith("A"));   // only defined, nothing runs
    people.Add("Anil");
    Console.WriteLine(aNames.Count());                    // runs HERE → Anil is counted

**Key points:**

| Deferred: only defines the query | Immediate: runs it now |
|---|---|
| `Where`, `Select`, `OrderBy`, `Take`, `Skip` | `foreach`, `ToList`, `ToArray`, `ToDictionary` |
| return a sequence (`IEnumerable<T>`) | `Count`, `First`, `Sum`, `Max`, `Any` |

- Easy rule: returns a **sequence** → usually deferred; returns a **single value or a concrete list** → runs now.
- Every enumeration **runs the whole query again**, against the data **as it is at that moment**.
- Why it exists: compose a query step by step and run it once; no wasted work (`First()` stops at the first match); large sequences processed one item at a time.
- `ToList()` makes a **new, separate list**. Adding to the source afterwards changes the source (3 → 4), not the saved list.

**Gotchas:**
- Using a query twice = it runs twice. On a database = **2 database calls**.
- `ToList()` is a **snapshot**: later changes to the source are not seen. Need fresh data → run the query again.
- An exception inside the lambda is thrown where the query **runs** (the `foreach`), not where it was written.
- A method returning a lazy query whose data source is disposed → the caller's `foreach` fails (EF Core version: Week 5).
- Return `List<T>` / `IReadOnlyList<T>` from repositories and services, not a lazy `IEnumerable<T>`. Analyzer **CA1851** warns about multiple enumeration.
- Don't call `ToList()` too early on a **database** query: it loads the whole table → see section 2.

**Interview question:** "What is deferred execution in LINQ?"
**Also asked as:** "When does a LINQ query actually run?" · "What's the difference between deferred and immediate execution?" · "What's the problem with enumerating an IEnumerable twice?" · "Why do we call ToList()?" · "You add an item to the list after writing the query. Is it included?"

**30-sec answer:**
> Deferred execution means a LINQ query doesn't run when you write it, only when you use the result. It's like a recipe card versus cooking the meal: Where and Select just write the recipe; foreach, ToList, Count or First actually cook it. Because it runs at that moment, it sees the latest data. The catch is that it runs again every time you use it, so using it twice on a database means two database calls. The fix is to call ToList() once and reuse that list. That's a snapshot, so later changes won't show up in it.

**Lead angle:**
- *Team rule:* repositories and services return finished lists (`List<T>` / `IReadOnlyList<T>`), not lazy `IEnumerable<T>`; turn on analyzer CA1851.
- *Production symptom:* the same query shows up twice in the database logs for one request → a lazy query enumerated twice.

**Demo (W2.1):** `Workforce.Labs/Week02/Linq/DeferredExecutionDemo.cs`
Query written, then Kiran added → IT count **3** (query ran at `Count()`) · `ToList()` before Divya joined → photo count **3** · same query run again after Divya → live count **4**.

**Skipped for now (gap log if needed):** how `Where` works inside (`yield return`, the iterator state machine), PLINQ.

---

## 2. IEnumerable vs IQueryable

**One line:** Both are deferred queries; IEnumerable filters in C# memory, IQueryable is turned into SQL so the database filters.

**Must-say words:** both deferred · where it runs · in memory vs in the database · EF Core translates to SQL · only matching rows come back · ToList() too early loads the whole table · filter, select, page first, ToList last

**Analogy:** a library with 10,000 books, you want Ravi's 5. IEnumerable = carry all 10,000 home, then pick 5 yourself. IQueryable = give the librarian a note ("only Ravi's books"); she brings 5. `ToList()` = the moment she hands you the books: anything on the note before it, she does; anything after it, you do at home.

**Easy code:**

    // ✅ Where BEFORE ToList → in the SQL
    var itStaff = db.Employees.Where(e => e.Dept == "IT").ToList();
    // SQL: SELECT * FROM Employees WHERE Dept = 'IT'   → only IT rows come back

    // ❌ ToList BEFORE Where → whole table loaded, filtered in C#
    var itStaff2 = db.Employees.ToList().Where(e => e.Dept == "IT").ToList();
    // SQL: SELECT * FROM Employees                     → every row comes back

**Key points:**

| | IEnumerable | IQueryable |
|---|---|---|
| Where the filter runs | C# memory | Database (as SQL) |
| Used for | Lists and arrays already in memory | Database queries (EF Core `db.Employees`) |
| Deferred? | Yes | Yes |

- A `List<T>` or array **is** IEnumerable: the data is already in memory, so there is nothing to send SQL to.
- IQueryable keeps collecting `Where`, `OrderBy`, `Select` and builds the SQL only when it runs (`ToList`, `Count`, `First`).
- Order matters: steps written **before** `ToList()` → database; steps written **after** `ToList()` → C# memory.

**Gotchas:**
- `ToList()` (or `AsEnumerable()`) too early → whole table loaded: slow API, high memory, heavy database. The result is the same, so tests with 50 rows don't catch it.
- A repository returning `IEnumerable<T>` over a database query → the caller's `Where` runs in memory and loads everything. The wrong return type hides the problem.
- Not every C# method can become SQL: calling your own method inside `Where` on IQueryable → EF Core throws **"could not be translated"** at run time.
- Fixes: filter, `Select` only the needed columns, page with `Skip`/`Take`, **then** `ToList()`; check the generated SQL in the logs (Week 5); run the query inside the repository and return a `List`.

**Interview question:** "What's the difference between IEnumerable and IQueryable?"
**Also asked as:** "When would you use IQueryable over IEnumerable?" · "Where does the filtering happen with each?" · "Why is calling ToList() early on an EF query a problem?" · "What happens if you return IEnumerable from a repository?"

**30-sec answer:**
> Both represent a query and both are deferred. The difference is where it runs. IEnumerable works in memory: the data is already in my app and the filter runs in C#. IQueryable is for databases: EF Core turns the Where, OrderBy and Select into SQL, so the database filters and only the matching rows come back. The common mistake is calling ToList() too early: everything after it runs in memory, so the whole table gets loaded. My rule: filter, select and page first, ToList last, and return finished lists from repositories.

**Lead angle:**
- *Team rule:* filter, Select and page before ToList(); no ToList()/AsEnumerable() in the middle of an EF query; check the generated SQL in code review for heavy queries.
- *Production symptom:* an API fine in testing becomes slow with high memory as data grows → the whole table is being loaded (ToList too early).

**Demo:** none yet (no database in the repo). Planned for Week 5 with EF Core: log the generated SQL for "Where before ToList" vs "ToList before Where".

**Skipped for now (gap log if needed):** expression trees (how the lambda becomes SQL), custom query providers, `AsQueryable()` on in-memory lists.
