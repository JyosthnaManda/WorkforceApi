namespace Workforce.Labs.DSA
{
    public static class GroupAnagramsV2 //Time: O(n * k logK) , Space: O(n * k)
    {
        public static List<List<string>> Group(string[] strs)
        {
            var dict = new Dictionary<string, List<string>>();

            foreach(var str in strs)
            {
                var strCharArray = str.ToCharArray();
                Array.Sort(strCharArray);
                var strSorted= new string(strCharArray);
                var list = dict.GetValueOrDefault(strSorted) ?? new List<String>();
                list.Add(str);

                dict[strSorted] = list;
            }

            return dict.Values.ToList();
        }
        public static void Run()
        {
            string[][] srtloop = new string[][]
            {
                new string[]{ "eat", "tea", "tan", "ate", "nat", "bat" },
                new string[]{"a"},
                new string[]{}
            };

            foreach(var s in srtloop)
            {
                Console.WriteLine($"Input: [{string.Join(", ", s)}]");
                var groups = Group(s);
                foreach (var g in groups)
                    Console.WriteLine($"   [{string.Join(", ", g)}]");
                Console.WriteLine($"   → {groups.Count} group(s)");
            }
        }
    }
}
