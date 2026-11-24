namespace Workforce.Labs.Week01.Delegates;

/// <summary>
/// Interview Q: What is a delegate, and how is an event different? What is a closure?
/// Answer: Delegate is a variable that can hold a method. Its type-safe.it accepts a method with a matching signature.
///         So we can pass a method around like a parameter and call it later.
///         An event is a protected delegate: outside code can only subscribe or unsubscribe (+= / -=).
///         It can't invoke the event, or replace/clear the subscribers with =. Only the owner class can raise it.
///         Closure is a lambda expression uses a variable from outside. it only captures the variable not the value of that time.
/// </summary>
public static class DelegatesDemo
{
    public static void Run()
    {
        // A. Func and Action: store methods in variables and swap them
        Func<decimal, decimal> rule = basic => basic + 5000;       // add bonus
        Console.WriteLine($"Bonus rule: {rule(50000)}");           // PREDICT: 55000
        rule = basic => basic * 0.9m;                              // swap in a tax rule
        Console.WriteLine($"Tax rule:   {rule(50000)}");           // PREDICT: 50000 * 0.9 = 45000

        Action<string> log = msg => Console.WriteLine($"[LOG] {msg}");
        log("Payroll run complete");                               // Action: returns nothing

        // B. Closure: captures the VARIABLE, not its value
        int bonus = 5000;
        Func<decimal, decimal> addBonus = b => b + bonus;
        bonus = 8000;
        Console.WriteLine($"Closure:    {addBonus(50000)}");       // PREDICT: 58000 (you know this one!)

        // C. The classic loop trap
        var shiftPrinters = new List<Action>();
        for (int i = 0; i < 3; i++)
        {
            shiftPrinters.Add(() => Console.Write($"Shift {i}  "));
        }
        Console.Write("for loop:      ");
        foreach (var print in shiftPrinters) print();              // PREDICT: Shift 3 Shift 3 Shift 3
        Console.WriteLine();

        // D. The fix: copy the loop variable into a fresh local each iteration
        var fixedPrinters = new List<Action>();
        for (int i = 0; i < 3; i++)
        {
            int shift = i;                                         // a NEW variable each iteration
            
            fixedPrinters.Add(() => Console.Write($"Shift {shift}  "));
        }
        Console.Write("with copy:     ");
        foreach (var print in fixedPrinters) print();              // PREDICT: Shift 0 Shift 1 Shift 2
        Console.WriteLine();

        // E. Event vs delegate field: uncomment each line in another class to see the compile error
        // service.SalaryChangedEvent?.Invoke(999999);   // ❌ CS0070 from outside the owner
        // service.SalaryChangedEvent = null;            // ❌ CS0070
    }
}