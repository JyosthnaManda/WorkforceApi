\# Gap Log



Things I could not explain clearly or got wrong. Revise these on Day 7 each week.



| Date | Topic | What I couldn't explain | Status |

|------|-------|-------------------------|--------|

| 20 Nov | Memory | Struct fields inside a class live on the heap, not the stack | Open |

| 20 Nov | Boxing | Unboxing must be to the exact type: (long)boxed fails, (long)(int)boxed works | Open |

| 20 Nov | Boxing | Why it matters: GC pressure in hot paths + lost changes with mutable structs | Open |

| 20 Nov | in / readonly struct | Why the compiler makes a hidden (defensive) copy with in + a normal struct | Open |

| 20 Nov | ref / out | ref works on the caller's variable (no object involved); out MUST be assigned by the method; example: int.TryParse | Open |

| 20 Nov | Records | with makes a shallow copy: a List property is shared between both records | Open |

| 20 Nov | Records | Plain record struct is mutable; use readonly record struct | Open |

| 20 Nov | Records | Two records with same values are "equal", not "the same object" (ReferenceEquals is False) | Open |

| 20 Nov | Records | Record == compares each property with its own Equals; List<T> uses reference equality, so records holding separate lists are not equal | Open |

| 20 Nov | Interview answers | Structure: what it is → key difference → why it matters → when to use; give the concrete value first, then the reason | Open |

| 21 Nov | DSA / Big-O | Total complexity = cost per step × number of steps (one O(1) lookup × n = O(n), not O(1)) | Open |

| 21 Nov | DSA / C# | Dictionary.Add throws on duplicate key; use seen\[key] = value (add or overwrite) | Open |

| 21 Nov | DSA / C# | TryGetValue does one lookup instead of ContainsKey + indexer (two lookups) | Open |

| 21 Nov | DSA | Always test edge cases: duplicates, empty array, single element | Open |

| 21 Nov | JIT| ReadyToRun or Native AOT| open |
| 22 Nov | JobDescription | Front-end (Angular/React): not my skill. Prefer backend-focused roles. Review after 20 job descriptions | open|



