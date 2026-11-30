using System.Diagnostics;

namespace Workforce.Labs.Week02.Async;

// Interview Q: What does async/await do? Does it make code faster?
// A: It frees the thread while waiting for I/O (DB, API). The wait takes the same time,
//    but the thread can do other work. .Result/.Wait() block the thread instead.
public static class AsyncBasicsDemo
{
    // Pretend database call: takes 1 second
    static async Task<string> GetEmployeeFromDbAsync(string name)
    {
        Console.WriteLine($"  Kitchen: started cooking {name}");
        await Task.Delay(1000);                       // the slow "database" wait
        Console.WriteLine($"  Kitchen: {name} is ready");
        return name;
    }

    public static async Task RunAsync()
    {
        // Demo 1: await → the thread is FREE while waiting
        Console.WriteLine("Demo 1: await");
        var sw = Stopwatch.StartNew();
        Task<string> token = GetEmployeeFromDbAsync("Asha");     // get the token
        Console.WriteLine("  Waiter: serving table 2 meanwhile"); // free to do other work
        string emp1 = await token;                                // collect the result
        Console.WriteLine($"  Got {emp1} after {sw.ElapsedMilliseconds} ms");

        // Demo 2: .Result → the thread is BLOCKED while waiting
        Console.WriteLine("Demo 2: .Result");
        sw.Restart();
        string emp2 = GetEmployeeFromDbAsync("Ravi").Result;      // stands and waits
        Console.WriteLine("  Waiter: serving table 2 meanwhile"); // only NOW
        Console.WriteLine($"  Got {emp2} after {sw.ElapsedMilliseconds} ms");
    }
}