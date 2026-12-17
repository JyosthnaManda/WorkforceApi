namespace Workforce.Labs.DSA
{
    public static class MaxAverageSubarrayV2 //Time: O(n); Space: O(1)
    {
        public static double MaxAverage(int[] nums, int k)
        {
            int sum = 0;

            for(int i=0; i < k; i++)
            {
                sum += nums[i];
            }

            int best = sum;

            for(int slide =k; slide < nums.Length; slide++)
            {
                sum = sum + nums[slide] - nums[slide - k];

                best = Math.Max(best, sum);
            }

            return (double)best / k;
        }

        public static void Run()
        {
            var cases = new (int[] nums, int k, double expected)[]
            {
                (new[] { 1, 12, -5, -6, 50, 3 }, 4, 12.75),
                (new[] { 5 },                    1, 5.0),
                (new[] { -1, -2, -3 },           2, -1.5),
                (new[] { 4, 2, 1, 3 },           4, 2.5),
            };
            foreach(var (nums, k, expected) in cases)
            {
                Console.WriteLine($"Max Average of [{string.Join(",", nums)}] is {MaxAverage(nums, k)} - expected is {expected}" );
            }
        }
    }
}
