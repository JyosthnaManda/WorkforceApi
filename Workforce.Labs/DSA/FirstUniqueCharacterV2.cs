namespace Workforce.Labs.DSA
{
    public static class FirstUniqueCharacterV2
    {
        public static int UniqueBrute(string code) //Time: O(n2); Space: O(1)
        {           
            for(int i = 0; i< code.Length; i++)
            {
                bool unique = true;
                for (int j= 0; j<code.Length; j++)
                {
                    if(i != j && code[i] == code[j])
                    {
                        unique = false;
                        break;
                    }
                }
                if (unique)
                    return i;
            }
            return -1;
        }

        public static int UniqueOptimal(string code) /// Time: O(n); Space: O(1) for a-z (max 26 keys), O(k) in general
        {
            
            var count = new Dictionary<char, int>();

            foreach (var c in code)
            {
                count[c] = count.GetValueOrDefault(c) + 1;
            }

            for(int i = 0; i< code.Length; i++)
            {
                if (count[code[i]] == 1)
                    return i;                
            }
            return -1;
        }

        public static void Run()
        {
            string[] tests = { "leetcode", "loveleetcode", "aabb", "" };   // expect: 0, 2, -1, -1

            foreach (var t in tests)
                Console.WriteLine($"\"{t}\" → brute: {UniqueBrute(t)}, optimal: {UniqueOptimal(t)}");
        }
    }
}
