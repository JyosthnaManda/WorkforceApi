namespace Workforce.Labs.Week01.TypeSystem;

/// Answer:
/// A record compares by VALUE: two records are equal if they have the same type and all properties are equal.
/// A class compares by REFERENCE: two objects are equal only if they are the same object in memory.
/// ReferenceEquals always checks "same object", so it is False for two separately created records.
/// Records also generate ToString() showing all properties; a class prints only its type name.
/// Use records for DTOs, messages and value objects; classes for entities with identity (e.g. EF Core).
public static class RecordEqualityDemo
{
    public static void Run()
    {
        // 1. Record: two separately created objects with the same values
        var r1 = new EmployeeRecord(1, "Asha", "Developer");
        var r2 = new EmployeeRecord(1, "Asha", "Developer");
        Console.WriteLine($"r1 == r2: {r1 == r2}");
        Console.WriteLine($"ReferenceEquals(r1, r2): {ReferenceEquals(r1, r2)}");

        // 2. Class: two separately created objects with the same values
        var c1 = new EmployeeClass { Id = 1, Name = "Asha", Role = "Developer" };
        var c2 = new EmployeeClass { Id = 1, Name = "Asha", Role = "Developer" };
        Console.WriteLine($"c1 == c2: {c1 == c2}");

        // 3. ToString: record vs class
        Console.WriteLine($"r1: {r1}");
        Console.WriteLine($"c1: {c1}");
    }
}

public record EmployeeRecord(int Id, string Name, string Role);

public class EmployeeClass
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public string Role { get; init; } = "";
}