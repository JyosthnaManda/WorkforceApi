namespace Workforce.Labs.DSA
{
    public static class MaxAverageSubarray
    {
        public static double FindMaxAverage(int[] nums, int k) //Time: O(n); Space:O(1)
        {
            if (k <= 0 || k > nums.Length)
                return (double)0;

            int windowSum = 0;

            for (int i = 0; i < k; i++)
                windowSum += nums[i];

            int bestSum = windowSum;

            for (int i = k; i < nums.Length; i++)
            {
                windowSum = windowSum + nums[i] - nums[i - k];

                bestSum = Math.Max(bestSum, windowSum);
            }

            return (double)bestSum / k;
        }

        public static void Run()
        {
            var cases = new (int[] nums, int k, double expected)[]
            {
                (new[] { 1, 12, -5, -6, 50, 3 }, 4, 12.75),
                (new[] { 5 },                    1, 5.0),     // a single element
                (new[] { -1, -2, -3 },           2, -1.5),    // all negative
                (new[] { 4, 2, 1, 3 },           4, 2.5),     // k = the whole array
            };

            foreach (var (num, k, e) in cases)
            {
                Console.WriteLine($"[Input of {string.Join(",", num)}, {k}], {FindMaxAverage(num, k)}, expected is {e}");

            }
        }
    }
}
