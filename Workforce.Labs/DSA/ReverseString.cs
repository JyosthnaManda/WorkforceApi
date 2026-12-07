namespace Workforce.Labs.DSA
{
    public static class ReverseString
    {
        
        public static char[] BruteForce(char[] s) //Time : O(n) , space: O(n)
        {
            char[] result = new char[s.Length];
            for (int i = 0; i < s.Length; i++)
                result[i] = s[s.Length - 1 - i];
            return result;
        }
        public static void Reverse(char[] s) //TIme: O(n) , space: O(1)
        {
            int left = 0;
            int right = s.Length - 1;
            while (left< right)
            {
                (s[left], s[right]) = (s[right], s[left]);

                left++;
                right--;
            }            
        }

        public static void Run()
        {
            string[] strs = { "hello", "Hannah", "a", "" };
            foreach (var s in strs)
            {
                char[] arr = s.ToCharArray();
                string brute = new string(BruteForce(arr));   // new array, arr untouched
                Reverse(arr);                                  // in place, arr changed
                Console.WriteLine($"\"{s}\" → brute: \"{brute}\", two pointers: \"{new string(arr)}\"");
            }
        }
    }
}
