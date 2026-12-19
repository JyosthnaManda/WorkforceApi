# DSA: patterns and problems

Revision notes. Before an interview, re-solve each problem from a blank file, then read the **Must-say words**.

Answer structure for any DSA question: **restate → brute force → optimise → complexity → edge cases.**

---

## Big-O basics

**Must-say words:** time vs space · O(1) constant · O(n) linear · O(n²) quadratic · total = cost per step × number of steps · time-space trade-off

|Code shape|Time|Say it as|
|-|-|-|
|one step, whatever the size (`list[0]`, `dict[key]`)|O(1)|"O of 1", constant|
|cut in half each step (binary search on SORTED data, DB index)|O(log n)|"O of log n": 1,000 → ~10 steps, 10 lakh → ~20|
|one loop over n|O(n)|"O of n", linear|
|loop inside a loop|O(n²)|"O of n squared", quadratic|

* **Order, fastest → slowest:** O(1) → O(log n) → O(n) → O(n log n) → O(n²).
* **Space** = extra memory beyond the input. Ask: *"am I STORING things that grow?"* Only a few variables → O(1), **even with nested loops** (loops cost time, not space). A new List/Dictionary/HashSet that grows with n → O(n).
* **Hidden loop:** `List.Contains` inside a loop = O(n²). Fix: load into a HashSet first → O(n).
* **Total = per-step cost × number of steps:** one O(1) dictionary lookup done n times = O(n), **not** O(1).
* **Trade-off:** using extra memory (a Dictionary/HashSet) to save time, like a cache.
* **Sorting = O(n log n).** log n = how many times you can halve n until 1 (1,000 → about 10), so n log n sits between O(n) and O(n²): for 1,000 items about 1,000 / 10,000 / 1,000,000 steps.
* **Loops one AFTER another → ADD:** O(n) + O(n) = O(2n) = **O(n)**. **Loops one INSIDE another → MULTIPLY:** O(n × n) = **O(n²)**.
* **Why constants are dropped:** Big-O is the growth category (does it scale?), not the exact step count. "Double it" test: input ×2 → O(n) work ×2, O(n²) work ×4. Interview phrasing: *"two passes, so O(2n), which simplifies to O(n), because Big-O ignores constant factors."*

---

## Pattern 1: "Have I seen this before?" (HashSet / Dictionary)

**When to use:** finding pairs, duplicates, or anything that needs "have I already seen X?" in one pass.

|Collection|Stores|Use when|
|-|-|-|
|`HashSet<T>`|unique values only|you only need "seen or not"|
|`Dictionary<K,V>`|key → value|you also need extra info, e.g. the index|

**C# details:**

* `HashSet.Add` returns **false** if the value is already there (no exception). `Contains` is O(1).
* `Dictionary.Add` **throws** on a duplicate key. Use the indexer `dict[key] = value` (add or overwrite).
* `TryGetValue(key, out var v)` = one lookup instead of `ContainsKey` + indexer (two lookups).
* `List.Contains` is O(n): it checks one by one. HashSet/Dictionary lookups are O(1) on average.

---

### Two Sum

**What it asks (one line):** find the TWO numbers that add up to the target and return their positions.

**Problem:** given numbers and a target, return the positions of the two numbers that add up to the target.
`[2, 7, 11, 15]`, 9 → `[0, 1]`

* **Brute force:** check every pair with two nested loops (`j = i + 1`). Time O(n²), space O(1).
* **Optimal:** one pass with `Dictionary<int, int>` (number → index). For each number, `complement = target - num`; if seen, return `[seen[complement], i]`; otherwise `seen[num] = i`. Time O(n), space O(n).
* **Order inside the loop: CHECK first, then ADD.** Found → return both indexes; not found → `seen[num] = i`. Checking first means a number can never pair with itself.
* **Why Dictionary, not HashSet:** we need the index, so we store number → index.
* **Edge cases:**
  * `[3, 3]`, 6 → `[0, 1]`: at i = 0 the dictionary is empty, so the first 3 can't match itself.
  * duplicates like `[1, 1, 5]`, 6 → use the indexer, not `Add`, or it throws.
  * no pair → return an empty array.
  * negative numbers → nothing special, it's just subtraction.

**45-sec answer:**

> The brute force checks every pair with two nested loops: O(n²) time, O(1) space. To improve it, I walk through the array once and keep a dictionary of numbers I've seen, mapped to their index. For each number I calculate the complement I need and check whether it's already in the dictionary. Each lookup is O(1) on average, so the total is O(n) time, trading O(n) space for the speed. I check before adding, so a number never pairs with itself: 3 and 3 with target 6 works. For duplicates I use the indexer instead of Add, so a repeated number doesn't throw. If there's no pair, I return an empty array.

**Code:** `Workforce.Labs/DSA/TwoSum.cs` (21 Nov) · `TwoSumPractice.cs` (re-solved from memory on 22 Nov)

---

### Contains Duplicate

**What it asks (one line):** does any number appear more than once? Duplicate found → **true** (answer the method's name).

**Problem:** return true if any number appears more than once.
`[1, 2, 3, 1]` → true · `[1, 2, 3, 4]` → false · `[]` → false

* **Brute force:** compare every pair with two nested loops; return true on the first match. Time O(n²), space O(1).
* **Optimal:** one pass with a `HashSet<int>`; if `seen.Add(num)` returns false, it was already seen → return true. Time O(n), space O(n).
* **Don't** detect duplicates by catching an exception from `Dictionary.Add`: exceptions are slow and meant for errors.

**30-sec answer:**

> The brute force compares every pair with two nested loops: O(n²) time, O(1) space. Better: I go through the array once with a HashSet. If Add returns false, the number was already seen, so I return true. That's O(n) time and O(n) space.

**Code:** `Workforce.Labs/DSA/ContainsDuplicate.cs`

---

## Pattern 2: "How many times have I seen it?" (counting with a Dictionary)

**When to use:** anything about frequencies: anagrams, the first/most frequent/unique character, duplicates with counts.

**C# one-liner for counting:** `counts[c] = counts.GetValueOrDefault(c) + 1;` (returns 0 when the key is missing; one line, no ContainsKey).

---

### Valid Anagram

**What it asks (one line):** are these TWO words made of the same letters, the same number of times? (listen / silent) → **count** letters.

**Problem:** return true if `t` uses exactly the same letters as `s`, the same number of times.
`"listen"`, `"silent"` → true · `"rat"`, `"car"` → false · `"aab"`, `"abb"` → false

* **Quick check first:** different lengths → false.
* **Sorting:** `ToCharArray()`, `Array.Sort` both, compare with `new string(...)`. Time O(n log n), space O(n).
* **Counting:** +1 for each letter of `s`, −1 (or remove at 0) for each letter of `t`; a missing letter or a count below 0 → false. Time O(n) (two loops one after another), space O(n); **only a–z → at most 26 keys → O(1)**.

**30-sec answer:**

> First I check the lengths. The simple approach sorts both strings and compares them: O(n log n). Better, I count each letter of the first string in a dictionary and subtract for the second; if any count goes below zero, they're not anagrams. That's two passes, so O(n) time, and if the input is only lowercase letters the dictionary never has more than 26 keys, so space is effectively O(1).

**Code:** `Workforce.Labs/DSA/ValidAnagram.cs` (my own variant: remove a letter when its count reaches 0)

---

### First Unique Character in a String

**What it asks (one line):** the position of the first letter that appears only once, or −1.

**Problem:** return the index of the first character that appears only once, or −1.
`"leetcode"` → 0 · `"loveleetcode"` → 2 · `"aabb"` → −1

* **Brute force:** for each i, check **all** other positions (`j != i`), not just `j > i`. Starting at `i + 1` misses repeats **before** i (e.g. `"aab"` would wrongly return 1). Time O(n²), space O(1).
* **Optimal (two passes):** pass 1 counts every letter; pass 2 loops over the **string** (it keeps the order) and returns the first i with `counts[s[i]] == 1`. Time O(n), space O(1) for a–z (O(k) in general).

**30-sec answer:**

> The brute force compares each character with every other position, O(n²). Better: one pass to count each character in a dictionary, then a second pass over the string in order, returning the first index whose count is 1. Two passes, so O(n) time, and at most 26 keys for lowercase letters, so O(1) space.

**Code:** `Workforce.Labs/DSA/FirstUniqueChar.cs` · `FirstUniqueCharacterV2.cs` (8 Dec re-solve: brute force with `i != j` + optimal, no `ToCharArray()` copy)

---

### Majority Element

**What it asks (one line):** return the number that appears **more than n / 2 times** (it always exists).
`[3, 2, 3]` → 3 · `[2, 2, 1, 1, 1, 2, 2]` → 2 · `[5]` → 5

* **Counting:** `dict[num] = dict.GetValueOrDefault(num) + 1;` then `if (dict[num] > nums.Length / 2) return num;` (return early, no need to finish the loop). O(n) time, O(n) space.
* **Follow-up "O(1) space?": Boyer–Moore voting.** Keep a `candidate` and a `count`: if `count == 0`, take this number as the candidate; same as the candidate → `count++`, different → `count--`. The majority survives because it outnumbers all the others combined. *Analogy:* an election where opposing voters cancel out in pairs.
* **Slips (16 Dec):** comparing with the array instead of `nums.Length / 2`; `TryGetValue` isn't needed right after adding.

**30-sec answer:**

> I count each number in a dictionary and return as soon as a count goes over half the length: O(n) time and O(n) space. For O(1) space, Boyer–Moore voting keeps one candidate and a counter, cancelling out different numbers in pairs; the majority element survives because it appears more than all the others combined.

**Code:** `Workforce.Labs/DSA/MajorityElement.cs` (16 Dec, 4 tests). Re-solve: travel days.

---

## Pattern 3: "Put similar things in the same box" (grouping with Dictionary<key, List<T>>)

**When to use:** grouping items that share something: anagrams, employees by department, orders by status.

**C# one-liner for grouping:** `var list = groups.GetValueOrDefault(key) ?? new List<string>(); list.Add(item); groups[key] = list;`

---

### Group Anagrams

**What it asks (one line):** from a LIST of words, put the anagrams together → key = the word's letters **sorted** ("eat", "tea", "ate" → "aet").

**Don't mix up:** Valid Anagram = 2 words, count letters · Group Anagrams = many words, sorted letters as the key.

**Problem:** group words that are anagrams of each other.
`["eat", "tea", "tan", "ate", "nat", "bat"]` → `[["eat","tea","ate"], ["tan","nat"], ["bat"]]`

* **Key idea:** sort each word's letters to make a label: "eat", "tea", "ate" → `"aet"`. Same label = same group.
* **Optimal:** `Dictionary<string, List<string>>` (sorted label → original words). For each word: `ToCharArray()`, `Array.Sort`, `new string(arr)` = label; add the word to that label's list. Return `groups.Values.ToList()`.
* **Big-O (two sizes: n words, k letters each):** time **O(n · k log k)** (sort each of n words) · space **O(n · k)** (the dictionary stores every word).
* **Gotcha:** don't say O(n) / O(1). Keep both n and k, and space is not O(1), because all words are stored.

**30-sec answer:**

> I use a dictionary where the key is the word with its letters sorted, so all anagrams get the same key. For each word I sort its letters, find or create the list for that key, and add the word. Sorting one word costs k log k, done for n words, so O(n · k log k) time; the dictionary stores all the words, so O(n · k) space.

**Code:** `Workforce.Labs/DSA/GroupAnagrams.cs` · `GroupAnagramsV2.cs` (8 Dec re-solve: look up by the SORTED key, and `list.Add(word)`; edge cases `[""]` = 1 group, `[]` = 0)

---

## Pattern 4: "Two pointers" (one from each end, moving inwards)

**When to use:** comparing or pairing items from both ends of a string or a sorted array: palindromes, reversing, pair sums on sorted data.

**Shape:** `left = 0`, `right = n - 1`; `while (left < right)` compare, then **move both inwards** (`left++`, `right--`). Forgetting to move them = an **infinite loop**.

---

### Valid Palindrome

**What it asks (one line):** does the string read the same forwards and backwards? ("madam" → true, "hello" → false)

* **Simple:** reverse a copy and compare. Time O(n), space **O(n)** (stores the copy). Reversing ≠ sorting: no O(n log n) here.
* **Two pointers:** compare `s[left]` and `s[right]`; different → false; same → `left++`, `right--`; the pointers meet → true. Time O(n), space **O(1)** (two indexes only). Stops early on the first mismatch.
* **Edge cases:** "a" → true · "" → true · even length "abba" → the pointers cross, which is fine.
* **Off-by-one trap:** `right = s.Length - 1` (the last index). `s.Length` → IndexOutOfRangeException on the first compare.
* **Don't copy:** index the string directly (`s[left]`). `ToCharArray()` makes a copy = O(n) space.

**Interview twist: ignore spaces, punctuation and case** (the LeetCode version)
`"A man, a plan, a canal: Panama"` → true · `"race a car"` → false · `" "` → true

* Same two pointers. Inside the main loop, **skip junk first**: `while (left < right && !char.IsLetterOrDigit(s[left])) left++;` and the same on the right with `right--`.
* Then compare `char.ToLower(s[left]) != char.ToLower(s[right])` → false; otherwise move both in.
* `char.IsLetterOrDigit` takes **one char** (`s[left]`), not the string.
* Still **O(n) time** (each character is visited at most once, even with the inner skip loops) and **O(1) space**.

**30-sec answer:**

> A palindrome reads the same forwards and backwards. The simple way is to reverse a copy and compare, which is O(n) time but O(n) space. Better, I use two pointers, one at each end: if the characters differ I return false; otherwise I move both inwards until they meet. That's O(n) time and O(1) space, and it stops early on the first mismatch.

**30-sec answer (twist):**

> Same two pointers. Inside the loop, each pointer first skips anything that isn't a letter or digit, then I compare the two characters with ToLower. If they differ, return false; otherwise move both in. Still O(n) time, because each character is visited at most once, and O(1) space.

**Code:** `Workforce.Labs/DSA/ValidPalindrome.cs` (2 Dec, two pointers written from the steps) · `ValidPalindromeV2.cs` (6 Dec, re-solved from a blank file + clean version `IsPalindromeClean`, 8 tests)

---

### Two Sum II (sorted array)

**What it asks (one line):** the array is **already sorted**; find the two numbers that add up to the target and return their positions, with **O(1) extra space**.
`[2, 7, 11, 15]`, 9 → `[0, 1]` · `[2, 3, 4]`, 6 → `[0, 2]` · `[-1, 0]`, −1 → `[0, 1]` · `[1, 2, 3, 4]`, 10 → `[]`
(LeetCode counts positions from 1; we use 0, like Two Sum.)

| Approach | Time | Space | Note |
|-|-|-|-|
| Brute force: nested loops, `j = i + 1` | O(n²) | O(1) | checks every pair |
| Dictionary (the Two Sum way): check complement FIRST, then add `num → index` | O(n) | O(n) | works even if not sorted |
| **Two pointers from both ends** | **O(n)** | **O(1)** | only because the array is **sorted** |

* **Two pointers:** `sum = nums[left] + nums[right]`; equal → return `[left, right]`; **too small → `left++`** (bigger number); **too big → `right--`** (smaller number). No pair when the pointers meet → empty array.
* The last branch can be a plain `else`: not equal and not smaller means bigger.
* **Analogy:** two people at opposite ends of a sorted price list looking for two items that total ₹9.
* **Key interview line:** "Sorted input is the clue for two pointers instead of a dictionary."
* **Re-solve slip (10 Dec):** in the dictionary version, don't forget the insertion `dict[nums[i]] = i` after the check.
* **Re-solve (15 Dec):** two-pointer version from a blank file, correct first time (`TwoSumSortedV2.cs`, LeetCode's 1-based positions: `left + 1, right + 1`; no pair → `Array.Empty<int>()`).

**30-sec answer:**

> The brute force checks every pair, O(n²). The Two Sum way uses a dictionary of numbers seen, O(n) time but O(n) space. Because this array is sorted, I can do better on space: two pointers from both ends. If the sum is too small I move the left pointer up, if it's too big I move the right pointer down, and stop when it matches. That's O(n) time and O(1) space.

**Code:** `Workforce.Labs/DSA/TwoSumSorted.cs` (10 Dec, all three approaches, 4 tests)

---

### Reverse String

**What it asks (one line):** reverse a `char[]` **in place** (same array, no new array).
`['h','e','l','l','o']` → `['o','l','l','e','h']`

* **Brute force:** copy backwards into a **new** array and **return** it. Time O(n), space **O(n)**. (`Array.Reverse` is a built-in, not the brute force; interviewers want your logic.)
* **Two pointers:** `left = 0`, `right = s.Length - 1`; while `left < right` **swap**, then `left++`, `right--`. Time O(n), space **O(1)**.
* **Swap:** `(s[left], s[right]) = (s[right], s[left]);` or a `temp` variable (the third cup).
* **How many swaps?** n / 2, rounded down: "hello" = **2** (the middle letter never moves). Still O(n): constants are dropped.
* **Edge cases:** `"a"` and an empty array → nothing to swap.

**30-sec answer:**

> The brute force copies the characters backwards into a new array: O(n) time and O(n) space. To do it in place, I use two pointers, one at each end, swap them and move both inwards until they meet. That's n over 2 swaps, so O(n) time, and O(1) space because I only use two indexes.

**Code:** `Workforce.Labs/DSA/ReverseString.cs` (7 Dec, brute force + two pointers, 4 tests)

---

## Pattern 4b: "Two pointers, same direction" (read / write)

**When to use:** rearranging or filtering an array **in place** while keeping the order: move zeros, remove duplicates from a sorted array, remove a value.

**Shape:** `write = 0`; `read` walks through every item; when the item should stay → `nums[write] = nums[read]; write++`. Afterwards, everything before `write` is the kept part.

**Analogy:** a bookshelf with gaps. Walk along the shelf (`read`); slide every real book to the next free spot from the left (`write`).

---

### Move Zeroes

**What it asks (one line):** move all 0s to the **end**, keeping the other numbers in their **order**, **in place**.
`[0, 1, 0, 3, 12]` → `[1, 3, 12, 0, 0]` · `[0, 0, 1]` → `[1, 0, 0]` · `[1, 2, 3]` → unchanged

* **Brute force:** a new `List<int>`: add the non-zeros, then add zeros until it's as long as the input; return `ToArray()`. Time O(n), space **O(n)**.
* **Optimal:** loop 1: every non-zero is copied to `nums[write]`, `write++`. Loop 2: from `write` to the end, set 0. Time O(n), space **O(1)**.
* **Why O(n) with two loops:** one **after** the other → O(n) + O(n) = O(2n) = **O(n)**. Only nested loops multiply.
* **Edge cases:** `[0]`, `[]`, no zeros at all.
* **Testing in place:** print the array **before** calling the method, because it changes the same array; call a brute force that returns a new array **before** the in-place one.

**30-sec answer:**

> The brute force builds a new list with the non-zero numbers and then the zeros: O(n) time but O(n) space. In place, I use two pointers moving the same way: a read pointer goes through every number, and a write pointer marks where the next non-zero goes. Every non-zero is copied to the write position, then I fill the rest with zeros. Two loops one after another is still O(n) time, and O(1) space.

**Code:** `Workforce.Labs/DSA/MoveZeroes.cs` (8 Dec, brute force + read/write pointers, 5 tests)

---

## Pattern 5: "Last opened, first closed" (Stack)

**When to use:** matching pairs where the **most recent** open item must close first: brackets, undo, backspace, nested tags.

**Shape:** `Stack<T>`: **Push** = put on top · **Pop** = remove the top AND return it · **Peek** = look at the top without removing it. Last in, first out (LIFO).

**Analogy:** a stack of plates: you always take the top one.

---

### Valid Parentheses

**What it asks (one line):** a string of `()[]{}` is valid if every bracket is closed by the same type in the right order.
`"()[]{}"` → true · `"([)]"` → false · `"({[]})"` → true · `"("` → false · `")"` → false

* **Approach:** walk the string. An **opening** bracket → push it and `continue`. A **closing** bracket → if the stack is **empty**, false; otherwise **Pop** and check it's the matching opener (a switch expression: `')' => '('`, `']' => '['`, `'}' => '{'`). After the loop → valid only if `stack.Count == 0`.
* **Two checkpoints:** inside the loop (empty stack or wrong match → false) and after the loop (leftover openers → false).
* **Complexity:** O(n) time, **O(n) space** (the stack can hold up to n characters).
* **Edge cases:** an empty string (true), a single bracket, only closing brackets.

**30-sec answer:**

> I use a stack, because the most recently opened bracket must be the first to close. Opening brackets are pushed. For a closing bracket, if the stack is empty or the popped bracket doesn't match, it's invalid. At the end, the string is valid only if the stack is empty, so nothing was left open. That's O(n) time and O(n) space.

**Code:** `Workforce.Labs/DSA/ValidParentheses.cs` (11 Dec, 9 tests). Re-solve: overdue (16 Dec).

---

## Pattern 6: "One pass, remember the best so far"

**When to use:** the answer depends on something **earlier** in the array (the minimum so far, the maximum so far), and order matters, so you can't sort.

**Shape:** one loop; update the remembered value first, then compute today's result, then keep the best.

---

### Best Time to Buy and Sell Stock

**What it asks (one line):** buy on one day and sell on a **later** day; return the maximum profit, or 0 if no profit is possible.
`[7, 1, 5, 3, 6, 4]` → 5 (buy 1, sell 6) · `[7, 6, 4, 3, 1]` → 0 · `[2, 4, 1]` → 2 · `[5]` → 0 · `[]` → 0

* **Brute force:** every buy day × every later sell day. O(n²) time, O(1) space.
* **Optimal:** `cheapest = prices[0]`, `best = 0`; for each price: **first** update `cheapest`, **then** `profit = price - cheapest`, `best = Math.Max(best, profit)`. O(n) time, **O(1) space**.
* **Why not sort:** sorting loses the day order, so you could "sell" before you buy (`[7, 1, ...]`: 7 − 1 is not allowed). `[2, 4, 1]` shows the lowest price can come after the best sale.
* **Slips (13 Dec):** `Math.Max(best, -profit)` (a sign error); computing today's profit with yesterday's cheapest. Guard an empty array first (guard clause, then the main logic).

**30-sec answer:**

> The brute force tries every buy day with every later sell day, O(n²). Better: one pass, remembering the cheapest price seen so far. On each day I update the cheapest, compute today's price minus the cheapest as the profit if I sold today, and keep the best profit. The cheapest is always from today or earlier, so I never sell before buying. O(n) time, O(1) space.

**Code:** `Workforce.Labs/DSA/BestTimeToBuySell.cs` (13 Dec, 5 tests). Re-solve: 16 Dec.

---

## Pattern 7: "Sliding window" (fixed size k)

**When to use:** something about **k consecutive** items (the maximum sum or average of k in a row, k-length checks).

**Shape:** compute the first window once; then for each step **add the item entering** (`nums[i]`) and **subtract the item leaving** (`nums[i - k]`). Each step is O(1), instead of re-adding k numbers.

**Analogy:** a train window: one tree leaves on the left, one new tree enters on the right.

---

### Maximum Average Subarray I

**What it asks (one line):** the highest average of any **k consecutive** numbers.
`[1, 12, -5, -6, 50, 3]`, k = 4 → 12.75 · `[5]`, 1 → 5 · `[-1, -2, -3]`, 2 → −1.5 · `[4, 2, 1, 3]`, 4 → 2.5

* **Brute force:** re-add every window. O(n × k) time.
* **Optimal:** `windowSum` = the first k; `bestSum = windowSum`; for `i` from k to the end: `windowSum += nums[i] - nums[i - k]`, `bestSum = Math.Max(bestSum, windowSum)`. Return `(double)bestSum / k`. O(n) time, **O(1) space**.
* **Two variables:** `windowSum` (changes every slide) and `bestSum` (the best so far).
* **Space is O(1), not O(n):** only two ints are created; the input array doesn't count (slip, 15 Dec).
* **Cast before dividing:** `(double)bestSum / k`; `51 / 4` in ints is 12. `double(x)` is C++ syntax, not C#.
* **Guard:** `k <= 0 || k > nums.Length` (return 0, or throw `ArgumentException` by team convention).

**30-sec answer:**

> Re-adding every window of k numbers is O(n times k). With a sliding window, I sum the first k numbers once, then each step adds the number entering and subtracts the number leaving, keeping the best sum. The average is the best sum divided by k, cast to double first. That's O(n) time and O(1) space.

**Code:** `Workforce.Labs/DSA/MaxAverageSubarray.cs` (15 Dec, 4 tests). Re-solve: 17 Dec.

---

## Pattern 4c: "Two pointers from the end" (merging in place)

**When to use:** merging into an array that has **free space at the end**; writing from the back means you never overwrite data you still need.

---

### Merge Sorted Array

**What it asks (one line):** merge sorted `nums2` into sorted `nums1` **in place**; `nums1` has `m` real numbers followed by `n` placeholder zeros.
`[1, 2, 3, 0, 0, 0]`, m = 3 + `[2, 5, 6]`, n = 3 → `[1, 2, 2, 3, 5, 6]` · `[4, 5, 6, 0, 0, 0]` + `[1, 2, 3]` → `[1, 2, 3, 4, 5, 6]`

* **Why from the back:** filling from the front would overwrite `nums1`'s real numbers (or force shifting everything, O(n²)).
* **Pointers:** `i = m - 1` (last real in nums1) · `j = n - 1` (last in nums2) · `write = m + n - 1` (last slot).
* **Loop while `j >= 0`:** if `i >= 0` and `nums1[i] > nums2[j]` → `nums1[write--] = nums1[i--]`; otherwise `nums1[write--] = nums2[j--]`.
* **Leftovers:** nums2 left → they get copied in by the same loop; nums1 left → already in place, nothing to do.
* **The zeros are placeholders** (int's default value): trust `m`, never "look for zeros", because real data can contain 0.
* **Guard in real code:** `nums1.Length == m + n` and `nums2.Length == n`.
* **Complexity:** O(m + n) time, O(1) space.
* *Analogy:* two sorted queues merging into one row, tallest first, into the last empty seat.

**30-sec answer:**

> Filling from the front would overwrite nums1's numbers, so I fill from the back, where the empty slots are. Three pointers: the last real number of each array and the last slot. I put the bigger of the two at the last slot and move that pointer left, looping while nums2 still has numbers; anything left in nums1 is already in place. O(m + n) time, O(1) space.

**Code:** approach done 18 Dec (in the train); code on Sun 20.
