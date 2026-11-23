namespace Workforce.Labs.Week01.TypeSystem;

/// <summary>
/// Interview Q: What's the difference between ref and out? Why would you use ref with a reference type?
/// Answer: ref keyword means the caller's variable is passed by reference, so the callee can change the caller's variable.
/// out is like ref, but the callee must assign it before returning, and the caller doesn't have to initialize it.
/// With a reference type, ref lets the method REPLACE the caller's object (point the caller's variable at a new
/// object); without ref, the method only gets a copy of the reference, so replacing it doesn't affect the caller.
/// </summary>
public static class RefOutDemo
{
    public static void Run()
    {
        // Part A: ref with a value type
        int morning = 4, evening = 8;
        Swap(morning, evening);
        Console.WriteLine($"Swap WITHOUT ref: morning = {morning}, evening = {evening}");   // 4, 8 (copies swapped, caller unchanged)
        Swap(ref morning, ref evening);
        Console.WriteLine($"Swap WITH ref:    morning = {morning}, evening = {evening}");   // 8, 4 (caller's variables swapped)

        // Part B: out (TryParse pattern)
        bool ok = TryParseEmployeeId("EMP-101", out var id);
        Console.WriteLine($"TryParse 'EMP-101' → success: {ok}, id: {id}");                 // True, 101
        bool bad = TryParseEmployeeId("garbage", out _);
        Console.WriteLine($"TryParse 'garbage' → success: {bad}");                          // False

        // Part C: ref with a REFERENCE type
        var team = new List<string> { "Asha" };
        ReplaceWithoutRef(team);
        Console.WriteLine($"After ReplaceWithoutRef: {string.Join(", ", team)}");           // Asha (only a copy of the reference replaced)
        ReplaceWithRef(ref team);
        Console.WriteLine($"After ReplaceWithRef:    {string.Join(", ", team)}");           // Ravi (caller's variable replaced)
    }

   
    private static void ReplaceWithoutRef(List<string> list) => list = new List<string> { "Ravi" };
    private static void ReplaceWithRef(ref List<string> list) => list = new List<string> { "Ravi" };
 

    private static void Swap(ref int a, ref int b)
    {
       (a, b) = (b, a);
    }

    private static void Swap(int a, int b)
    {
        (a, b) = (b, a);
    }

    private static bool TryParseEmployeeId(string input, out int id)
    {
        id = 0; 
        if (!input.StartsWith("EMP-"))
            return false;

        return int.TryParse(input.Substring(4), out id);
    }

}