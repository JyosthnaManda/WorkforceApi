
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

        public static bool IsPalindromeClean(string s)
        {
            int left = 0;
            int right = s.Length - 1;

            while (left < right)
            {
                // 1. Skip junk on the LEFT: move left forward while it's on a space/comma/colon
                while (left < right && !char.IsLetterOrDigit(s[left]))
                    left++;

                // 2. Skip junk on the RIGHT: same check, but on s[right], and move BACKWARD (right--)
                while (left < right && !char.IsLetterOrDigit(s[right]))
                    right--;

                // 3. Both are on a real letter now: compare, ignoring upper/lower case
                if (char.ToLower(s[left]) != char.ToLower(s[right]))
                    return false;

                // 4. Matched: move both inwards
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

            Console.WriteLine(IsPalindromeClean("A man, a plan, a canal: Panama")); // True
            Console.WriteLine(IsPalindromeClean("race a car"));                     // False
            Console.WriteLine(IsPalindromeClean(" "));                              // True
        }
    }
}
