using System.Runtime.Intrinsics.X86;
using System.Threading.Channels;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Workforce.Labs.Week01.TypeSystem;

/// <summary>
/// Interview Q: Why does list[0].Hours = 5 not compile when the list holds structs?
/// 30-sec answer: (write this yourself after running the demo)
/// </summary>
public static class StructInListDemo
{
    public static void Run()
    {
        //A List indexer returns a copy of a struct, not a reference to the item.Assigning to a field
        //of that copy would change a temporary value that’s immediately discarded, so the compiler blocks
        //it with CS1612.The fix is to copy it out, change it, and assign it back. A better design is to make
        //the struct immutable, or to use a class if the item really needs to change

        var shifts = new List<ShiftSlot> { new ShiftSlot { Hours = 8 } };
        Console.WriteLine($"Before: {shifts[0].Hours}");      // 8

        // shifts[0].Hours = 5;   // CS1612: shifts[0] returns a COPY, so this change would be lost

        // 1. Copy the struct out of the list
        ShiftSlot slot = shifts[0];

        // 2. Change the copy
        slot.Hours = 5;
        Console.WriteLine($"Copy changed: slot = {slot.Hours}, list still = {shifts[0].Hours}");   // 5, 8

        // 3. Put the changed copy back into the list
        shifts[0] = slot;
        Console.WriteLine($"After assign back: {shifts[0].Hours}");   // 5
    }
}

public struct ShiftSlot
{
    public int Hours;
}