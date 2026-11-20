namespace Workforce.Labs.Week01.TypeSystem;

/// <summary>
/// Interview Q: What is boxing, and is a boxed value linked to the original?
///
/// Answer:
/// Boxing happens when a value type (like int) is assigned to object or to an interface.
/// The runtime creates a new object on the heap and COPIES the value into it.
/// The box and the original are independent: changing one does not change the other.
///
/// Unboxing copies the value back out, and it must be to the EXACT original type.
/// (long)boxed fails with InvalidCastException because the box holds an Int32;
/// the correct way is (long)(int)boxed.
///
/// Why it matters: each box is a heap allocation, which adds GC pressure in hot paths.
/// Avoid it with generics (List&lt;int&gt; instead of ArrayList).
/// </summary>
public static class BoxingDemo
{
    public static void Run()
    {
        int billableHours = 10;


        // TODO 1: box it: put billableHours into an object variable called boxed
        object boxed = billableHours;  // boxing: copy the value into a heap object

        Console.WriteLine($"After boxing: {boxed}");

        // TODO 2: change the original: set billableHours to 20
        billableHours = 20;

        // TODO 3: print both values
        Console.WriteLine($"Original billableHours: {billableHours}");
        Console.WriteLine($"Boxed value:            {boxed}");
        // TODO 4: unbox: get an int back from boxed into a new variable and print it
        int unboxed = (int)boxed;
        Console.WriteLine($"Unboxed value:          {unboxed}");

        // TODO 5 (trap): uncomment the line below, run, read the exception, then comment it again
        //long wrong = (long)boxed;
        // 4. Trap: unboxing to a different type throws at RUNTIME, even int → long
        try
        {
            long wrong = (long)boxed;
        }
        catch (InvalidCastException ex)
        {
            Console.WriteLine($"(long)boxed failed: {ex.Message}");
        }

        // Correct: unbox to the exact type (int) first, then convert to long
        long correct = (int)boxed;
        Console.WriteLine($"(long)(int)boxed works: {correct}");
    }
}