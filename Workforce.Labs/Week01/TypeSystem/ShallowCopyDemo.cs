namespace Workforce.Labs.Week01.TypeSystem;

/// <summary>
/// Interview Q: Does a 'with' expression make a full copy of a record?
/// Answer: No, it makes a shallow copy. 'with' creates a NEW record and the original is unchanged
/// (non-destructive). The new record gets its own copy of each property, but for reference types
/// only the reference is copied, so both records share the same object.
/// This is only a problem when the shared object is mutable (e.g. a List): a change made through
/// one record is visible in the other. Strings are safe because they are immutable.
/// Fix: give the copy its own object, e.g. with { Members = new List<string>(Members) },
/// or use immutable collections.
/// </summary>
public static class ShallowCopyDemo
{
    public static void Run()
    {
        var team1 = new Team("Payroll", new List<string> { "Asha" });

        // PREDICT (write your guesses here before running): with creates record with is created in a heap, and the list is copied by reference,
        // so team1 and team2 share the same list.
        // team1.Name after step 1    = "Payroll"       (with created a NEW record; team1 is unchanged)
        // team1.Members after step 2 = "Asha, Ravi"    (the list is shared, so Ravi appears in team1 too)

        // TODO 1: create team2 from team1 using 'with', changing Name to "Billing"
        //         print team1.Name and team2.Name
        var team2 = team1 with { Name = "Billing" };

        Console.WriteLine($"team1.Name: {team1.Name}");
        Console.WriteLine($"team2.Name: {team2.Name}");
        // TODO 2: add "Ravi" to team2.Members
        //         print team1.Members and team2.Members
        team2.Members.Add("Ravi");
        Console.WriteLine($"team1.Members: {string.Join(", ", team1.Members)}");
        Console.WriteLine($"team2.Members: {string.Join(", ", team2.Members)}");

        // TODO 3 (the fix): create team3 from team1 using 'with', giving it its OWN new list
        //         add "Meera" to team3.Members, then print team1.Members again
        var team3 = team1 with { Members = new List<string>(team1.Members) };
        team3.Members.Add("Meera");
        Console.WriteLine($"team1.Members: {string.Join(", ", team1.Members)}");
        Console.WriteLine($"team3.Members: {string.Join(", ", team3.Members)}");
    }
}

public record Team(string Name, List<string> Members);