namespace Workforce.Labs.Week01.Runtime;

/// <summary>
/// Interview Q: What causes memory leaks in .NET, and how do you prevent them?
/// Answer: Memory leaks happen when an long-lived object keeps reference to a short-lived object, preventing the GC from collection.
/// 3 ways generally memory leaks happens in.Net. 
/// 1. Static fields with out bounded cache with expiry, 
/// 2. Event handlers that are not unsubscribed, 
/// 3. Closures that capture variables and keep them alive.
/// Always static fields with bounded cache with expiry, always unsubscribe event handlers, and avoid closures that capture variables and keep them alive.
/// </summary>
public static class EventLeakDemo
{
    public static void Run()
    {
        var service = new PayrollService();          // long-lived publisher

        // 1. LEAK: open and "close" 1,000 screens without unsubscribing
        for (int i = 0; i < 1_000; i++)
        {
            var screen = new EmployeeScreen(service);
            // screen goes out of scope here... but is it collectable?
        }
        GC.Collect();
        Console.WriteLine($"Without unsubscribe: alive screens = {EmployeeScreen.AliveCount}");  // PREDICT: 1000

        // 2. FIX: dispose each screen (which unsubscribes)
        var service2 = new PayrollService();
        EmployeeScreen.AliveCount = 0;
        for (int i = 0; i < 1_000; i++)
        {
            using var screen = new EmployeeScreen(service2);
        }
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        Console.WriteLine($"With unsubscribe:    alive screens = {EmployeeScreen.AliveCount}");  // PREDICT: 0

        Console.WriteLine($"Subscribers still on service:  {service.SubscriberCount}");   // PREDICT: 1000
        Console.WriteLine($"Subscribers still on service2: {service2.SubscriberCount}");  // PREDICT: 0
        GC.KeepAlive(service);
        GC.KeepAlive(service2);
    }
}

public class PayrollService
{
    public event EventHandler? SalaryUpdated;
    public int SubscriberCount => SalaryUpdated?.GetInvocationList().Length ?? 0;
}

public class EmployeeScreen : IDisposable
{
    public static int AliveCount;              // counts screens that have NOT been collected
    private readonly PayrollService _service;

    public EmployeeScreen(PayrollService service)
    {
        _service = service;
        _service.SalaryUpdated += OnSalaryUpdated;    // subscribe
        AliveCount++;
    }

    private void OnSalaryUpdated(object? sender, EventArgs e) { }

    public void Dispose() => _service.SalaryUpdated -= OnSalaryUpdated;   // unsubscribe

    ~EmployeeScreen() => AliveCount--;   // demo only: runs when the GC collects a screen
}