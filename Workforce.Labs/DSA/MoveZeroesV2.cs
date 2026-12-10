namespace Workforce.Labs.DSA
{
    public static class MoveZeroesV2
    {
        public static int[] Brute(int[] nums) //Time: O(n) ; Space: O(n)
        {
           var newNums = new List<int>();

            for(int i = 0; i<nums.Length; i++ )
            {
                if (nums[i] is not 0)
                    newNums.Add(nums[i]);
            }
            
            while(newNums.Count < nums.Length)
            {
                newNums.Add(0);
            }

            return newNums.ToArray();
        }

        public static void Optimal(int[] nums) //Time: O(n) ; Space:O(1).
        {
            int write = 0;

            for(int read = 0; read< nums.Length; read++)
            {
                if (nums[read] is not 0)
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
            int[][] numLoop = new int[][]
            {
                new int[]{ 0, 1, 0, 3, 12 },
                new int[]{ 0,0,1 },
                new int[]{ 1,2,3 },
                new int[]{ 0 },
                new int[]{ }
            };

            foreach(var loop in numLoop)
            {
                int[] brute = Brute(loop);
                Optimal(loop);
                Console.WriteLine($"brute [{string.Join(", ", brute)}] · two pointers [{string.Join(", ", loop)}]");
            }
        }
    }
}
