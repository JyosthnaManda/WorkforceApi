using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Workforce.Labs.DSA
{
    public class TwoSumPractice
    {
        public static int[] OptimalPratice(int[] nums, int target)
        {
            var dict = new Dictionary<int, int>();

            for (int i = 0; i < nums.Length; i++)
            {
                int complement = target - nums[i];

                if (dict.ContainsKey(complement))
                {
                    return [dict[complement], i];
                }                
                dict[nums[i]] = i;
            }

            return [];
        }

        public static void Run()
        {
            Console.WriteLine($"Optimal [2,7,11,15], 9 = {string.Join(", ", OptimalPratice([2, 7, 11, 15], 9))}");     // 0, 1
            Console.WriteLine($"Optimal [3,2,4], 6     = {string.Join(", ", OptimalPratice([3, 2, 4], 6))}");          // 1, 2
            Console.WriteLine($"Optimal [1,1,5], 6     = {string.Join(", ", OptimalPratice([1, 1, 5], 6))}");          // 1, 2 (duplicate case)
        }
    }
}
