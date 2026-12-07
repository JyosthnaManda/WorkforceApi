namespace Workforce.Labs.Week03.ModernCSharp;

public abstract record Worker(string Name, int Hours);
public record Employee(string Name, string Role, string Location, int Hours) : Worker(Name, Hours);
public record Contractor(string Name, decimal HourlyRate, int Hours) : Worker(Name, Hours);

public static class PatternMatchingDemo
{
    // Ideas 1-3: type pattern + property pattern in a switch expression
    static decimal DailyRate(Worker w) => w switch
    {
        Contractor c => c.HourlyRate * 8,   // type pattern + variable
        Employee { Role: "Manager", Location: "Onsite" } => 9000m,              // most specific first
        Employee { Role: "Manager" } => 7000m,
        Employee { Location: "Onsite" } => 6000m,
        Employee => 4500m,
        _ => throw new ArgumentException("Unknown worker type")
    };

    // Idea 4: relational + logical patterns
    static string Band(int hours) => hours switch
    {
        < 0 => "Invalid",
        < 40 => "Normal",
        >= 40 and < 50 => "Overtime",
        >= 50 => "Over limit"
    };

    public static void Run()
    {
        var workers = new List<Worker>
        {
            new Employee("Asha", "Manager",   "Onsite",  45),   // Predict: rate 9000m band Overtime
            new Employee("Ravi", "Manager",   "Offshore", 40),  // Predict: rate 7000m band Overtime
            new Employee("Kiran", "Developer", "Onsite",  38),  // Predict: rate 6000m band Normal
            new Employee("Divya", "Tester",   "Offshore", 52),  // Predict: rate 4500m band Over Limit
            new Contractor("Vikram", 900m, 41)                  // Predict: rate 5600m band Overtime
        };

        foreach (var w in workers)
        {
            Console.WriteLine($"{w.Name}: rate {DailyRate(w)}, band {Band(w.Hours)}");

            if (w is Contractor { Hours: > 40 })                 // is + property + relational
                Console.WriteLine($"  ⚠ {w.Name}: contractor overtime needs approval");
        }
    }
}