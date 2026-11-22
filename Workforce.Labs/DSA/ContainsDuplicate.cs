namespace Workforce.Labs.DSA;

public static class ContainsDuplicate
{
    // Brute force: Time O(n2)  Space O(1)
    public static bool BruteForce(int[] nums)
    {
        // two nested loops
        for(int i = 0; i < nums.Length; i++)
        {
            for (int j = i + 1; j < nums.Length; j++)
            {
                if (nums[i] == nums[j])
                {
                    return true;
                }
            }
        }
        return false;
    }

    // Optimal: Time O(n)  Space O(n)
    public static bool Optimal(int[] nums)
    {
        var seen = new HashSet<int>();
        // one loop: use seen.Add(...)
        foreach (var num in nums)
        {
            if (!seen.Add(num))
            {
                return true;
            }
        }
        return false;
    }

    public static void Run()
    {
        Console.WriteLine($"Brute   [1,2,3,1] → {BruteForce([1, 2, 3, 1])}");   // True
        Console.WriteLine($"Brute   [1,2,3,4] → {BruteForce([1, 2, 3, 4])}");   // False
        Console.WriteLine($"Optimal [1,2,3,1] → {Optimal([1, 2, 3, 1])}");      // True
        Console.WriteLine($"Optimal [1,2,3,4] → {Optimal([1, 2, 3, 4])}");      // False
        Console.WriteLine($"Optimal []        → {Optimal([])}");                // False (edge case)
    }
}
