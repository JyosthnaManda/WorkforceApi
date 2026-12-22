namespace Workforce.Labs.DSA
{
    public static class MajorityElementV2
    {
        public static int Majority(int[] nums) //Time: O(n) ; Space: O(n)
        {
            var dict = new Dictionary<int, int>();

            int count = nums.Length / 2;

            foreach(var num in nums)
            {
                var c = dict.GetValueOrDefault(num) + 1;
                dict[num] = c;

                if (c > count)
                    return num;                    
            }

            return -1;
        }

        public static void Run()
        {
            var cases = new (int[] nums, int expected)[]
            {
                (new[] { 3, 2, 3 },             3),
                (new[] { 2, 2, 1, 1, 1, 2, 2 }, 2),
                (new[] { 5 },                   5),
                (new[] { 1, 1, 1, 2, 3 },       1),
                (Array.Empty<int>(),            0)
            };

            foreach(var (num, expected) in cases)
            {
                Console.WriteLine($"[{string.Join(",",num)}] of expected is {expected} and the result is {Majority(num)}");
            }
        }
    }
}
