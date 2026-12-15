namespace Workforce.Labs.DSA
{
    public static class TwoSumSortedV2
    {
        public static int[] TwoPointerTwoSum(int[] nums, int target) //Time: O(n) ; Space: O(1)
        {
            int left = 0;            
            int right = nums.Length - 1;

            while(left < right)
            {
                int sum = nums[left] + nums[right];

                if(sum == target)
                {
                    return new int[] { left + 1, right + 1 };
                }
                else if(sum < target)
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

        public static void Run()
        {
            var testcases = new (int[] nums, int target)[]
            {
                (new[] { 2, 7, 11, 15 }, 9),
                (new[] { 2, 3, 4 }, 6),
                (new[] { -1, 0 }, -1)
            };

            foreach(var (num, t) in testcases)
            {
                int[] result = TwoPointerTwoSum(num, t);
                Console.WriteLine($"[{string.Join(", ", num)}], target {t} → [{string.Join(",", result)}]");
            }
        }
    }
}
