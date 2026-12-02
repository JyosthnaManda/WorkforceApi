namespace Workforce.Labs.Week02.Concurrency;

// Interview Q: What is a race condition and how do you fix it?
// A: Unsafe count++ loses updates; lock (several steps) or Interlocked (one number) fix it.
public static class CounterDemo
{
    public static async Task RunAsync()
    {
        int unsafeCount = 0, lockedCount = 0, interlockedCount = 0;
        object gate = new();

        var tasks = Enumerable.Range(0, 100_000).Select(_ => Task.Run(() =>
        {
            unsafeCount++;                                   // race condition
            lock (gate) { lockedCount++; }                   // one at a time
            Interlocked.Increment(ref interlockedCount);     // one atomic step
        }));
        await Task.WhenAll(tasks);
        
        Console.WriteLine($"  Unsafe:      {unsafeCount}");       // Predict 
        Console.WriteLine($"  lock:        {lockedCount}");       // Predict
        Console.WriteLine($"  Interlocked: {interlockedCount}");  // Predict
    }
}