namespace Workforce.Labs.DSA
{
    public static class MajorityElement //Time:O(n) ; Space: 0(n)
    {
        public static int Majority(int[] nums)
        {
            var dict = new Dictionary<int, int>(); //[2, 2, 1, 1, 1, 2, 2]  → 2 

            foreach (var num in nums)
            {                
                dict[num] = dict.GetValueOrDefault(num) + 1;
                if (dict[num] > nums.Length / 2)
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
                (new[] { 5 },                   5),   // a single element
                (new[] { 1, 1, 1, 2, 3 },       1),
            };

            foreach(var (num, exp) in cases)
            {
                Console.WriteLine($"[{string.Join(", ", num)}], expected {exp} → { Majority(num)}");
            }
        }
    }
}
