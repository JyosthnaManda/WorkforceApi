using System.Diagnostics;
using System.Text;

namespace Workforce.Labs.Week02.Performance;

// Interview Q: Why use StringBuilder instead of += in a loop?
// A: Strings are immutable: += creates a new string and copies everything each time.
//    StringBuilder keeps one growing buffer: far fewer allocations, much faster.
public static class StringBuildingDemo
{
    public static void Run()
    {
        const int count = 20_000;

        // Part A: += in a loop
        long bytesBefore = GC.GetAllocatedBytesForCurrentThread();
        int gcBefore = GC.CollectionCount(0);
        var sw = Stopwatch.StartNew();

        string text = "";
        for (int i = 0; i < count; i++)
            text += $"EMP{i},";

        sw.Stop();
        Console.WriteLine($"  +=            : {sw.ElapsedMilliseconds} ms, " +
            $"{(GC.GetAllocatedBytesForCurrentThread() - bytesBefore) / 1_000_000} MB allocated, " +
            $"{GC.CollectionCount(0) - gcBefore} Gen0 collections");

        // Part B: StringBuilder
        bytesBefore = GC.GetAllocatedBytesForCurrentThread();
        gcBefore = GC.CollectionCount(0);
        sw.Restart();

        var sb = new StringBuilder();
        for (int i = 0; i < count; i++)
            sb.Append("EMP").Append(i).Append(',');
        string text2 = sb.ToString();

        sw.Stop();
        Console.WriteLine($"  StringBuilder : {sw.ElapsedMilliseconds} ms, " +
            $"{(GC.GetAllocatedBytesForCurrentThread() - bytesBefore) / 1_000_000} MB allocated, " +
            $"{GC.CollectionCount(0) - gcBefore} Gen0 collections");

        Console.WriteLine($"  Same result? {text == text2}");
    }
}