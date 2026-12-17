namespace Workforce.Labs.DSA
{
    public static class BestTimeToBuySellV2 //Time: O(n); Space:O(1)
    {
        public static int Best(int[] nums)
        {
            if (nums.Length == 0) return 0;
            int cheapest = nums[0];
            int best = 0;

            foreach (var p in nums)
            {
                if (p < cheapest)
                    cheapest = p;

                int profit = p - cheapest;

                best = Math.Max(best, profit);

            }

            return best;
        }

        public static void Run()
        {
            var cases = new (int[] prices, int expected)[]
            {
               (new[] { 7, 1, 5, 3, 6, 4 }, 5),   // normal case
                (new[] { 7, 6, 4, 3, 1 },    0),   // price only falls
                (new[] { 2, 4, 1 },          2),   // lowest comes AFTER the best sale
                (new[] { 5 },                0),   // one day
                (new int[] { },              0),   // empty
            };

            foreach (var (prices, expected) in cases)
            {
                // 3. call + print
                int result = Best(prices);
                string mark = result == expected ? "✓" : "✗";
                Console.WriteLine($"[{string.Join(", ", prices)}] → {result} (expected {expected}) {mark}");
            }

        }
    } 
}
