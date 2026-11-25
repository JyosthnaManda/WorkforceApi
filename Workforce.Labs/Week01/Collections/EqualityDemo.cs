namespace Workforce.Labs.Week01.Collections;

/// <summary>
/// Interview Q: Why must you override GetHashCode when you override Equals?
/// Answer: Because Dictionary and HashSet use the hash code to find the bucket where the key is stored.
/// If you override Equals but not GetHashCode , two objects that are "equal" may have different hash codes, so the dictionary won't find the key.
/// </summary>
public static class EqualityDemo
{
    public static void Run()
    {
        // 1. Class with NO overrides
        var noOverride = new Dictionary<KeyNoOverride, decimal> { [new KeyNoOverride(101)] = 85000 };
        Console.WriteLine($"No overrides:     found = {noOverride.ContainsKey(new KeyNoOverride(101))}");   // PREDICT: No

        // 2. Class with Equals ONLY (the bug)
        var equalsOnly = new Dictionary<KeyEqualsOnly, decimal> { [new KeyEqualsOnly(101)] = 85000 };
        Console.WriteLine($"Equals only:      Equals = {new KeyEqualsOnly(101).Equals(new KeyEqualsOnly(101))}, " +
                          $"found = {equalsOnly.ContainsKey(new KeyEqualsOnly(101))}");                    // PREDICT: No GetHashCode is being called, so the dictionary can't find it

        // 3. Class with Equals AND GetHashCode (the fix)
        var both = new Dictionary<KeyBoth, decimal> { [new KeyBoth(101)] = 85000 };
        Console.WriteLine($"Both overridden:  found = {both.ContainsKey(new KeyBoth(101))}");               // PREDICT: Yes

        // 4. Record (the easy fix)
        var record = new Dictionary<KeyRecord, decimal> { [new KeyRecord(101)] = 85000 };
        Console.WriteLine($"Record:           found = {record.ContainsKey(new KeyRecord(101))}");          // PREDICT: Yes

        // 5. HashSet duplicates: add "the same" employee twice
        var set = new HashSet<KeyEqualsOnly> { new KeyEqualsOnly(101), new KeyEqualsOnly(101) };
        Console.WriteLine($"HashSet (Equals only) count = {set.Count}");                                   // PREDICT: 2
    }
}

public class KeyNoOverride
{
    public int Id { get; }
    public KeyNoOverride(int id) => Id = id;
}

#pragma warning disable CS0659   // the warning is intentional here: this class shows the bug
public class KeyEqualsOnly
{
    public int Id { get; }
    public KeyEqualsOnly(int id) => Id = id;
    public override bool Equals(object? obj) => obj is KeyEqualsOnly o && o.Id == Id;
}
#pragma warning restore CS0659

public class KeyBoth
{
    public int Id { get; }
    public KeyBoth(int id) => Id = id;
    public override bool Equals(object? obj) => obj is KeyBoth o && o.Id == Id;
    public override int GetHashCode() => Id.GetHashCode();
}

public record KeyRecord(int Id);