using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Workforce.Labs.Week01.Runtime;

/// <summary>
/// Interview Q: How does the .NET garbage collector work?
/// Answer: The GC is .NET's automatic memory management: it frees objects that are no longer reachable.
//It starts from the roots(local variables in running methods and static fields) and follows every reference.Anything it can't reach is garbage.
//Because most objects die young, the heap is split into generations.New objects go into Gen 0, which is collected often and cheaply.Survivors are promoted to Gen 1 and then Gen 2, which holds long-lived objects like singletons and is collected rarely, and that's a full collection of all generations.
//Objects of 85 KB or more go straight to the large object heap, which is collected with Gen 2. And a common pitfall is a static collection that keeps growing: everything in it stays reachable, so it's a memory leak the GC can't fix
/// NOTE: GC.Collect() is used here ONLY to make the GC visible in a demo.
///       Never call it in production code: let the runtime decide when to collect.
/// </summary>
public static class GcDemo
{
    public static void Run()
    {
        // 1. Promotion: an object that survives moves up the generations
        var timesheet = new List<string> { "Mon 8h" };
        Console.WriteLine($"New object:             Gen {GC.GetGeneration(timesheet)}");  // PREDICT: Gen 0
        GC.Collect();
        Console.WriteLine($"After 1st collection:   Gen {GC.GetGeneration(timesheet)}");  // PREDICT: Gen 1
        GC.Collect();
        Console.WriteLine($"After 2nd collection:   Gen {GC.GetGeneration(timesheet)}");  // PREDICT: Gen 2
        GC.KeepAlive(timesheet);   // keeps it reachable until here

        // 2. Large object heap: 85,000 bytes or more goes straight to the LOH (reported as Gen 2)
        var smallBuffer = new byte[1_000];
        var largeBuffer = new byte[100_000];
        Console.WriteLine($"byte[1,000]:            Gen {GC.GetGeneration(smallBuffer)}");  // PREDICT: Gen 0
        Console.WriteLine($"byte[100,000]:          Gen {GC.GetGeneration(largeBuffer)}");  // PREDICT: Gen 2

        // 3. Garbage really gets freed
        long before = GC.GetTotalMemory(forceFullCollection: true);
        CreateGarbage();
        long afterCreating = GC.GetTotalMemory(forceFullCollection: false);
        long afterCollecting = GC.GetTotalMemory(forceFullCollection: true);
        Console.WriteLine($"Memory before:          {before / 1024:N0} KB");
        Console.WriteLine($"After creating garbage: {afterCreating / 1024:N0} KB");   // PREDICT: higher or lower?
        Console.WriteLine($"After collecting:       {afterCollecting / 1024:N0} KB"); // PREDICT: back near 'before'?

        // 4. How many collections of each generation have run so far
        Console.WriteLine($"Collections: Gen0 = {GC.CollectionCount(0)}, Gen1 = {GC.CollectionCount(1)}, Gen2 = {GC.CollectionCount(2)}");
    }

    // Creates lots of short-lived objects that nothing keeps a reference to
    private static void CreateGarbage()
    {
        var temp = new List<byte[]>();
        for (int i = 0; i < 10_000; i++)
            temp.Add(new byte[1_000]);   // about 10 MB in total
    }   // when this method ends, 'temp' is no longer a root, so it all becomes garbage
}