using System;
using System.Collections.Generic;
using System.Text;

namespace Workforce.Labs.DSA
{

    public static class Day7Resolve
    {
        // Two Sum: given nums and target, return the indexes of the two numbers that add up to target.
        // [2, 7, 11, 15], 9 → [0, 1]
        public static void Run()
        {
            Console.WriteLine($"Brute   [2,7,11,15], 9 = {string.Join(", ", TwoSumBrute([2, 7, 11, 15], 9))}");  // 0, 1
            Console.WriteLine($"Optimal [2,7,11,15], 9 = {string.Join(", ", TwoSumOptimal([2, 7, 11, 15], 9))}"); // 0, 1
            Console.WriteLine($"Optimal [], 5 = {string.Join(", ", TwoSumOptimal([], 5))}");
            Console.WriteLine($"Optimal [5], 5 = {string.Join(", ", TwoSumOptimal([5], 5))}");
            Console.WriteLine($"Optimal [3,3], 6 = {string.Join(", ", TwoSumOptimal([3, 3], 6))}");

            Console.WriteLine($"IsAnagramSort  listen/silent → {IsAnagramSort("listen", "silent")}"); //True
            Console.WriteLine($"IsAnagramSort  rat/car → {IsAnagramSort("rat", "car")}");//False
            Console.WriteLine($"IsAnagramSort  aab/abb → {IsAnagramSort("aab", "abb")}"); //False
           

            Console.WriteLine($"IsAnagramCount  listen/silent → {IsAnagramCount("listen", "silent")}"); //True
            Console.WriteLine($"IsAnagramCount  rat/car → {IsAnagramCount("rat", "car")}");//False
            Console.WriteLine($"IsAnagramCount  ab/abc → {IsAnagramCount("ab", "abc")}"); //False
            Console.WriteLine($"IsAnagramCount  aab/abb → {IsAnagramCount("aab", "abb")}"); //False

            Console.WriteLine("GroupAnagrams [eat,tea,tan,ate,nat,bat]:");
            foreach (var group in GroupAnagrams(["eat", "tea", "tan", "ate", "nat", "bat"]))
                Console.WriteLine($"  Group: {string.Join(", ", group)}");

            Console.WriteLine($"GroupAnagrams [] → {GroupAnagrams([]).Count} groups");   // 0 groups
        }

        public static int[] TwoSumBrute(int[] nums, int target) // Time O(n2) Space O(1)
        {
            for (int i = 0; i < nums.Length; i++)
            {
                for (int j = i + 1; j < nums.Length; j++)
                {
                    if (nums[i] + nums[j] == target)
                    {
                        return new int[] { i, j };
                    }
                }
            }
            return new int[0];
        }

        public static int[] TwoSumOptimal(int[] nums, int target) // Time O(n) Space O(n)
        {
            var dict = new Dictionary<int, int>();

            for (int i = 0; i < nums.Length; i++)
            {
                var complement = target - nums[i];

                if (dict.TryGetValue(complement, out int complementIndex))
                {
                    return new int[] { complementIndex, i };
                }
                dict[nums[i]] = i;
            }

            return new int[0];
        }

        // Valid Anagram: return true if t has exactly the same letters as s, the same number of times.
        // "listen", "silent" → true · "rat", "car" → false · "aab", "abb" → false
        public static bool IsAnagramSort(string S, string T) //Time : O(n log n) , Space: O(n)
        {
            if (S.Length != T.Length)
                return false;
            var ss = S.ToCharArray();
            Array.Sort(ss);
            var ss1 = new string(ss);

            var tt = T.ToCharArray();
            Array.Sort(tt);
            var tt1 = new string(tt);

            return ss1 == tt1;
        }

        
        public static bool IsAnagramCount(string S, string T) //Time : O(n) , Space: O(n)
        {
            if (S.Length != T.Length)
                return false;
            var counts = new Dictionary<char, int>();

            foreach (var c in S)                       // loop 1: count up
                counts[c] = counts.GetValueOrDefault(c) + 1;

            foreach (var c in T)                       // loop 2: count down
            {
                counts[c] = counts.GetValueOrDefault(c) - 1;
                if (counts[c] < 0) return false;
            }

            return true;
        }

        // Group Anagrams: group words that are anagrams of each other.
        // ["eat","tea","tan","ate","nat","bat"] → [["eat","tea","ate"], ["tan","nat"], ["bat"]]
        public static List<List<String>> GroupAnagrams(string[] words) //Time : O(n. k log k); space O(n.k)
        {
            var dict = new Dictionary<string, List<string>>();
            foreach(var word in words)
            {
                var ss = word.ToCharArray();
                Array.Sort(ss);
                var ss1 = new string(ss);

                var list = dict.GetValueOrDefault(ss1) ?? new List<string>();
                list.Add(word);

                dict[ss1] = list;
            }
            return dict.Values.ToList();
        }
    }
}
