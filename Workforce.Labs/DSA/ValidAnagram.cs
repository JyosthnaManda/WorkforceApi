namespace Workforce.Labs.DSA;

public static class ValidAnagram
{
    // Sorting: Time O(n log n), Space O(n)
    public static bool Sorting(string s, string t)
    {
        // 1. length check
        if (s.Length != t.Length)   
            return false;
        // 2. turn each string into a char array, sort both, compare
        var sArray = s.ToCharArray();
        var tArray = t.ToCharArray();
        Array.Sort(sArray);
        Array.Sort(tArray);
        return new string(sArray) == new string(tArray);
    }

    // Counting: Time O(n), Space O(n). If only a-z: at most 26 entries → O(1)
    public static bool Counting(string s, string t)
    {
        // 1. length check
        if (s.Length != t.Length)
            return false;

        var counts = new Dictionary<char, int>();
        // 2. foreach letter in s → add 1
        foreach (var c in s)
        {
            if (counts.ContainsKey(c))
                counts[c]++;
            else
                counts[c] = 1;
        }
        // 3. foreach letter in t → subtract 1; if it goes below 0 → return false
        foreach (var c in t)
        {
            if (!counts.ContainsKey(c))
                return false;
            counts[c]--;
            if (counts[c] == 0)
                counts.Remove(c);
        }
        return true;
    }

    public static void Run()
    {
        Console.WriteLine($"Sorting  listen/silent → {Sorting("listen", "silent")}");   // True
        Console.WriteLine($"Sorting  rat/car       → {Sorting("rat", "car")}");         // False
        Console.WriteLine($"Counting listen/silent → {Counting("listen", "silent")}");  // True
        Console.WriteLine($"Counting aab/abb       → {Counting("aab", "abb")}");        // False
        Console.WriteLine($"Counting a/ab          → {Counting("a", "ab")}");           // False (length)
    }
}