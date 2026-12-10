namespace Workforce.Labs.DSA
{
    public static class TwoSumSorted
    {
        //Two Pointers
        public static int[] FindWithTwoPointer(int[] nums, int target) //TimeO(n) ; Space: O(1)
        {
            int left = 0;
            int right = nums.Length - 1;

            while (left < right)
            {
                int sum = nums[left] + nums[right];
                if (sum == target)
                {
                    return new[] { left, right };
                }
                else if (sum < target)
                {
                    left++;
                }
                else 
                {
                    right--;
                }
            }

            return Array.Empty<int>();
        }

        //BruteForce
        public static int[] FindWithBruteForce(int[] nums, int target) //TimeO(n2) ; Space: O(1)
        {
            for (int i = 0; i < nums.Length; i++)
            {
                for (int j = i + 1; j < nums.Length; j++)
                {
                    if (nums[i] + nums[j] == target)
                        return new[] { i, j };
                }
            }

            return Array.Empty<int>();
        }

        //Dictionary
        public static int[] FindWithDictionary(int[] nums, int target) //TimeO(n) ; Space: O(n)
        {
            var dict = new Dictionary<int, int>();

            for (int i = 0; i < nums.Length; i++)
            {
                int complement = target - nums[i];

                if (dict.TryGetValue(complement, out int complementIndex))
                {
                    return new[] { complementIndex, i };
                }
                dict[nums[i]] = i;
            }

            return Array.Empty<int>();
        }

        public static void Run()
        {
            var testcases = new (int[] nums, int target)[]
            {
                (new[] { 2, 7, 11, 15 }, 9),
                (new[] { 2, 3, 4 }, 6),
                (new[] { -1, 0 }, -1),
                (new[] { 1, 2, 3, 4 }, 10)
            };

            Console.WriteLine("======Two Pointer Approach==========");

            foreach(var (nums, target) in testcases)
            {
                int[] result = FindWithTwoPointer(nums, target);
                Console.WriteLine($"[{string.Join(", ", result)}]");
            }

            Console.WriteLine("======Brute Force Approach==========");

            foreach (var (nums, target) in testcases)
            {
                int[] result = FindWithBruteForce(nums, target);
                Console.WriteLine($"[{string.Join(", ", result)}]");
            }

            Console.WriteLine("======Dictionary Approach==========");

            foreach (var (nums, target) in testcases)
            {
                int[] result = FindWithDictionary(nums, target);
                Console.WriteLine($"[{string.Join(", ", result)}]");
            }
        }

    }
}
