namespace Workforce.Labs.DSA;

public static class TwoSum
{
    // Brute force: Time O(n²)  Space O(1)         
    public static int[] BruteForce(int[] nums, int target)
    {
        // your code
        for (int i = 0; i < nums.Length; i++)
        {
            for (int j = i + 1; j < nums.Length; j++)
            {
                if (nums[i] + nums[j] == target)
                {
                    return [i, j];
                }
            }
        }
        return [];
    }

    // Optimal: Time O(n) Space O(n)
    public static int[] Optimal(int[] nums, int target)
    {
        var seen = new Dictionary<int, int>(); // number -> index

        for (int i = 0; i < nums.Length; i++)
        {
            int need = target - nums[i];

            if (seen.ContainsKey(need))
            {
                return [seen[need], i];
            }

            seen[nums[i]] = i; // Insert or update
        }

        return [];
    }

    public static void Run()
    {
        Console.WriteLine($"Brute   [2,7,11,15], 9 = {string.Join(", ", BruteForce([2, 7, 11, 15], 9))}");  // 0, 1
        Console.WriteLine($"Brute   [3,2,4], 6     = {string.Join(", ", BruteForce([3, 2, 4], 6))}");       // 1, 2
        Console.WriteLine($"Optimal [2,7,11,15], 9 = {string.Join(", ", Optimal([2, 7, 11, 15], 9))}");     // 0, 1
        Console.WriteLine($"Optimal [3,2,4], 6     = {string.Join(", ", Optimal([3, 2, 4], 6))}");          // 1, 2
        Console.WriteLine($"Optimal [1,1,5], 6     = {string.Join(", ", Optimal([1, 1, 5], 6))}");          // 1, 2 (duplicate case)
    }
}