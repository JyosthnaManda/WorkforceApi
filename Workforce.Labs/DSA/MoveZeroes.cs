namespace Workforce.Labs.DSA
{
    public static class MoveZeroes
    {
        public static int[] BruteForce(int[] nums) //Time: O(n) ; space: O(n)
        {
            var list = new List<int>();

            for(int i =0; i< nums.Length; i++)
            {
                if (nums[i] is not 0)
                  list.Add(nums[i]);
            }
            while (list.Count < nums.Length)
            {
                list.Add(0);
            }
            return list.ToArray();
        }
        public static void Move(int[] nums) //Time: O(n) ; Space: O(1)
        {
            int write = 0;

            for(int read =0; read< nums.Length; read++)
            {
                if (nums[read] != 0)
                {
                    nums[write] = nums[read];
                    write++;
                }
            }

            for (int i = write; i < nums.Length; i++)
                nums[i] = 0;
        }
        public static void Run()
        {
            int[][] testCases = new int[][]
           {
                new int[] { 0, 1, 0, 3, 12 },
                new int[] { 0, 0, 1 },
                new int[] { 1, 2, 3 },
                new int[] { 0 },
                new int[] { }
           };

            foreach (var arr in testCases)
            {
                Console.Write($"[{string.Join(", ", arr)}] → ");
                int[] brute = BruteForce(arr);          // FIRST: arr is still the original
                Move(arr);                              // THEN: changes arr in place
                Console.WriteLine($"brute [{string.Join(", ", brute)}] · two pointers [{string.Join(", ", arr)}]");
            }
        }
       
    }
}
