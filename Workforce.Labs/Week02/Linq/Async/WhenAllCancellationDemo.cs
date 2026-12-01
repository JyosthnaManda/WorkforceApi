using System.Diagnostics;

namespace Workforce.Labs.Week02.Async;

// Interview Q: How do you run independent async calls together? How do you stop work the user no longer needs?
// A: Task.WhenAll starts them together: total ≈ the longest call, not the sum.
//    CancellationToken is a stop signal passed down to the slow call; it throws OperationCanceledException.
public static class WhenAllCancellationDemo
{
    static async Task<string> CallServiceAsync(string name, int ms, CancellationToken ct = default)
    {
        await Task.Delay(ms, ct);                 // pretend API/database call
        return name;
    }

    public static async Task RunAsync()
    {
        // Part 1: one after another
        var sw = Stopwatch.StartNew();
        await CallServiceAsync("Employee", 2000);
        await CallServiceAsync("Leave", 1000);
        await CallServiceAsync("Timesheet", 500);
        Console.WriteLine($"  One after another: {sw.ElapsedMilliseconds} ms");      // Predict 3500ms

        // Part 2: all together with WhenAll
        sw.Restart();
        var t1 = CallServiceAsync("Employee", 2000);
        var t2 = CallServiceAsync("Leave", 1000);
        var t3 = CallServiceAsync("Timesheet", 500);
        await Task.WhenAll(t1, t2, t3);
        Console.WriteLine($"  WhenAll: {sw.ElapsedMilliseconds} ms");                // Predict 2000ms

        // Part 3: a slow report, cancelled after 1.5 seconds (like a user leaving)
        sw.Restart();
        using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(1500));
        try
        {
            await CallServiceAsync("Big report", 5000, cts.Token);
            Console.WriteLine("  Report finished");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine($"  Report cancelled after {sw.ElapsedMilliseconds} ms");  // Predict cancellation happens after 5000ms
        }
    }
}