namespace Workforce.Labs.DSA;

public static class FirstUniqueChar
{
    // Brute force: Time O(n2)  Space O(1)
    public static int BruteForce(string s)
    {
        // outer loop over i; inner loop over ALL j (skip j == i)
        // if no other position has the same char → return i
        for( int i = 0; i < s.Length; i++)
        {
            bool isUnique = true;
            for (int j = 0; j < s.Length; j++)
            {
                if (i != j && s[i] == s[j])
                {
                    isUnique = false;
                    break;
                }
            }
            if (isUnique)
                return i;
        }
        return -1;
    }

    // Optimal: Time O(n)  Space O(1)
    public static int Optimal(string s)
    {
        var counts = new Dictionary<char, int>();
        // pass 1: count each letter
        foreach (var c in s)
        {
            counts[c] = counts.GetValueOrDefault(c) + 1;
        }
        // pass 2: loop the STRING with an index; return the first i where counts[s[i]] == 1
        for (int i = 0; i < s.Length; i++)
        {
            if (counts[s[i]] == 1)
                return i;
        }
        return -1;
    }

    public static void Run()
    {
        Console.WriteLine($"Brute   leetcode     → {BruteForce("leetcode")}");      // 0
        Console.WriteLine($"Brute   aab          → {BruteForce("aab")}");           // 2 (the bug case)
        Console.WriteLine($"Optimal leetcode     → {Optimal("leetcode")}");         // 0
        Console.WriteLine($"Optimal loveleetcode → {Optimal("loveleetcode")}");     // 2
        Console.WriteLine($"Optimal aabb         → {Optimal("aabb")}");             // -1
    }
}