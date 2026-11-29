namespace Workforce.Labs.Week02.Linq;

// Interview Q: What is deferred execution in LINQ? When does a query run?
// A: Where/Select only define the query; it runs on Count/First/ToList/foreach,
//    re-runs every time, and sees the data as it is at that moment. Fix: ToList() once.
public static class DeferredExecutionDemo
{
    record Employee(string Name, string Dept, decimal Rate);

    public static void Run()
    {
        var employees = new List<Employee>
        {
            new("Asha",  "IT", 1200),
            new("Ravi",  "HR",  800),
            new("Meena", "IT", 1500)
        };

        // Demo 1: query written, then a new employee added
        var itPeople = employees.Where(e => e.Dept == "IT");
        employees.Add(new("Kiran", "IT", 1000));
        Console.WriteLine($"IT count: {itPeople.Count()}");       // Predict: 2 or 3? = 3

        // Demo 2: ToList() takes a photo
        var itList = employees.Where(e => e.Dept == "IT").ToList();
        employees.Add(new("Divya", "IT", 1100));
        Console.WriteLine($"Photo count: {itList.Count}");        // Predict = 3
        Console.WriteLine($"Live count: {itPeople.Count()}");     // Predict = 4
    }
}