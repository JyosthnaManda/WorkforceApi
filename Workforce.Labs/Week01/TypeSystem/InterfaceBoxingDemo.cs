namespace Workforce.Labs.Week01.TypeSystem;

/// <summary>
/// Interview Q: Why are mutable structs dangerous when used through an interface?
/// Answer: (write it after running)
/// </summary>
public static class InterfaceBoxingDemo
{
    public static void Run()
    {
        var tracker = new HoursTracker();      // a struct, stored in the variable itself

        // TODO 1: assign tracker to a variable of type IHoursTracker called viaInterface
        //         (this line boxes: think about what gets copied)

        IHoursTracker viaInterface = tracker;  // boxing: copy the value into a heap object

        // TODO 2: call AddHour() on viaInterface, two times

        viaInterface.AddHour();
        Console.WriteLine($"After 1st AddHour: viaInterface.Hours = {viaInterface.Hours}, tracker.Hours = {tracker.Hours}");
        viaInterface.AddHour();
        Console.WriteLine($"After 2nd AddHour: viaInterface.Hours = {viaInterface.Hours}, tracker.Hours = {tracker.Hours}");
        tracker.AddHour();   // change the ORIGINAL struct directly
        Console.WriteLine($"After tracker.AddHour(): viaInterface.Hours = {viaInterface.Hours}, tracker.Hours = {tracker.Hours}");

        // The fix: with an immutable struct, every change must be assigned explicitly
        var billable = new BillableHours(0);
        billable.AddHour();                   // result thrown away: nothing changes
        Console.WriteLine($"Immutable, without assigning: {billable.Hours}");    // 0

        billable = billable.AddHour();        // assign the new value
        billable = billable.AddHour();
        Console.WriteLine($"Immutable, after 2 assigned adds: {billable.Hours}");  // 2
    }
}

public interface IHoursTracker
{
    void AddHour();
    int Hours { get; }
}

public struct HoursTracker : IHoursTracker      // readonly struct: AddHour cannot change it
{
    private int _hours;
    public  void AddHour() => _hours++;
    public int Hours => _hours;
}

// The fix: an immutable struct. AddHour returns a NEW value instead of changing this one.
public readonly record struct BillableHours(int Hours)
{
    public BillableHours AddHour() => this with { Hours = Hours + 1 };
}