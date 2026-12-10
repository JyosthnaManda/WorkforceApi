namespace Workforce.Labs.DSA
{
    public static class ReverseStringV2
    {
        public static char[] Brute(char[] s) //Time: O(n); Space: O(n)
        {
            char[] c = new char[s.Length];

            for (int i=0; i < s.Length; i++)
            {
                c[i] = s[s.Length - 1 - i];
                
            }
            return c;
        }

        public static void Optimal(char[] s) //Time: O(n); Space: O(1)
        {
            int left = 0;
            int right = s.Length - 1;

            while(left < right)
            {
                (s[left], s[right]) = (s[right], s[left]);

                left++;
                right--;
            }           
        }

        public static void Run()
        {
            string[] strs = { "hello", "Hannah", "a", "" };

            foreach(var s in strs)
            {
                char[] chr = s.ToCharArray();
                string brute = new string(Brute(chr));

                Optimal(chr);
                Console.WriteLine($"Brute: {brute}, Optimal: {new string(chr)}");
            }
        }
    }
}
