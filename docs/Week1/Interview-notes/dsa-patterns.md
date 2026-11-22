# DSA: patterns and problems

Revision notes. Before an interview, re-solve each problem from a blank file, then read the **Must-say words**.

Answer structure for any DSA question: **restate → brute force → optimise → complexity → edge cases.**

---

## Big-O basics

**Must-say words:** time vs space · O(1) constant · O(n) linear · O(n²) quadratic · total = cost per step × number of steps · time-space trade-off

| Code shape | Time | Say it as |
|---|---|---|
| one step, whatever the size | O(1) | "O of 1", constant |
| one loop over n | O(n) | "O of n", linear |
| loop inside a loop | O(n²) | "O of n squared", quadratic |

- **Space** = extra memory beyond the input. Only a few variables → O(1). A collection that can grow with n → O(n).
- **Total = per-step cost × number of steps:** one O(1) dictionary lookup done n times = O(n), **not** O(1).
- **Trade-off:** using extra memory (a Dictionary/HashSet) to save time, like a cache.

---

## Pattern 1: "Have I seen this before?" (HashSet / Dictionary)

**When to use:** finding pairs, duplicates, or anything that needs "have I already seen X?" in one pass.

| Collection | Stores | Use when |
|---|---|---|
| `HashSet<T>` | unique values only | you only need "seen or not" |
| `Dictionary<K,V>` | key → value | you also need extra info, e.g. the index |

**C# details:**
- `HashSet.Add` returns **false** if the value is already there (no exception). `Contains` is O(1).
- `Dictionary.Add` **throws** on a duplicate key. Use the indexer `dict[key] = value` (add or overwrite).
- `TryGetValue(key, out var v)` = one lookup instead of `ContainsKey` + indexer (two lookups).
- `List.Contains` is O(n): it checks one by one. HashSet/Dictionary lookups are O(1) on average.

---

### Two Sum
**Problem:** given numbers and a target, return the positions of the two numbers that add up to the target.
`[2, 7, 11, 15]`, 9 → `[0, 1]`

- **Brute force:** check every pair with two nested loops (`j = i + 1`). Time O(n²), space O(1).
- **Optimal:** one pass with `Dictionary<int, int>` (number → index). For each number, `complement = target - num`; if seen, return `[seen[complement], i]`; otherwise `seen[num] = i`. Time O(n), space O(n).
- **Edge case:** duplicates like `[1, 1, 5]`, 6 → use the indexer, not `Add`, or it throws.

**45-sec answer:**
> The brute force checks every pair with two nested loops: O(n²) time, O(1) space. To improve it, I walk through the array once and keep a dictionary of numbers I've seen, mapped to their index. For each number I calculate the complement I need and check whether it's already in the dictionary. Each lookup is O(1) on average, so the total is O(n) time, trading O(n) space for the speed. For duplicates I use the indexer instead of Add, so a repeated number doesn't throw.

**Code:** `labs/Workforce.Labs/DSA/TwoSum.cs` (solved with help on 21 Nov) · `TwoSumPractice.cs` (re-solved from memory on 22 Nov)

---

### Contains Duplicate
**Problem:** return true if any number appears more than once.
`[1, 2, 3, 1]` → true · `[1, 2, 3, 4]` → false · `[]` → false

- **Brute force:** compare every pair with two nested loops; return true on the first match. Time O(n²), space O(1).
- **Optimal:** one pass with a `HashSet<int>`; if `seen.Add(num)` returns false, it was already seen → return true. Time O(n), space O(n).
- **Don't** detect duplicates by catching an exception from `Dictionary.Add`: exceptions are slow and meant for errors.

**30-sec answer:**
> The brute force compares every pair with two nested loops: O(n²) time, O(1) space. Better: I go through the array once with a HashSet. If Add returns false, the number was already seen, so I return true. That's O(n) time and O(n) space.

**Code:** `labs/Workforce.Labs/DSA/ContainsDuplicate.cs`
