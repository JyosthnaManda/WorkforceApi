namespace Workforce.Labs.DSA
{
    public static class BestTimeToBuySell
    {

        public static int MaxProfitBrute(int[] prices)// Time: O(n2); Space: O(1)
        {
            int best = 0;
            for (int buy = 0; buy < prices.Length; buy++)
                for (int sell = buy + 1; sell < prices.Length; sell++)   // sell AFTER buy
                    best = Math.Max(best, prices[sell] - prices[buy]);
            return best;
        }
        public static int MaxProfit(int[] prices) //Time: O(n); Space: O(1)
        {
            // 1. cheapest = first price; best = 0
           
            int cheapest = 0;

            if(prices.Length == 0)
                return 0;
            else
                cheapest = prices[0];

            int best = 0;
            foreach (int price in prices)
            {
                // 2. if price is lower than cheapest → update cheapest

                if (price < cheapest)
                    cheapest = price;

                // 3. profit if I sell today = price - cheapest
               int  profit = price - cheapest;


                // 4. best = the bigger of best and profit
                best = Math.Max(best, profit);

            }

            return best;
        }

        public static void Run()
        {
            // 1. inputs
            var cases = new (int[] prices, int expected)[]
            {
                (new[] { 7, 1, 5, 3, 6, 4 }, 5),   // normal case
                (new[] { 7, 6, 4, 3, 1 },    0),   // price only falls
                (new[] { 2, 4, 1 },          2),   // lowest comes AFTER the best sale
                (new[] { 5 },                0),   // one day
                (new int[] { },              0),   // empty
            };

            // 2. foreach
            foreach (var (prices, expected) in cases)
            {
                // 3. call + print
                int result = MaxProfit(prices);
                string mark = result == expected ? "✓" : "✗";
                Console.WriteLine($"[{string.Join(", ", prices)}] → {result} (expected {expected}) {mark}");
            }
        }
    }
}
