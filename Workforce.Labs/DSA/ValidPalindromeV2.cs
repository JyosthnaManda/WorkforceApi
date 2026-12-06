
namespace Workforce.Labs.DSA
{
    public static class ValidPalindromeV2
    {

        public static bool Simple(string s) //Time: O(n) , space : O(n)
        {
            var sArray = s.ToCharArray();
            Array.Reverse(sArray);
            return s == new string(sArray);
        }

        public static bool IsPalindromeV2(string s) //Time: O(n) Space : O(1)
        {
            int left = 0;
            int right = s.Length - 1;

            while (left < right)
            {
                if (s[left] != s[right])
                    return false;

                left++;
                right--;

            }

            return true;
        }

        public static void Run()
        {
            string[] tests = { "madam", "hello", "abba", "a", "" };   // expect: T, F, T, T, T
            foreach (var t in tests)
                Console.WriteLine($"\"{t}\" → Simple: {Simple(t)}, TwoPointers: {IsPalindromeV2(t)}");
        }
    }
}
