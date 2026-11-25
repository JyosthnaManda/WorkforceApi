namespace Workforce.Labs.DSA;

public static class GroupAnagrams
{
    // Time O(n · k log k): n words, each sorted in k log k
    // Space O(n · k): the dictionary stores every word
    public static List<List<string>> Group(string[] words)
    {
        var groups = new Dictionary<string, List<string>>();

        // for each word:
        //   1. make the label: sort its letters (ToCharArray, Array.Sort, new string)
        //   2. if the label isn't in groups yet → add it with a new empty list
        //   3. add the word to that label's list
        foreach (var word in words)
        {
            var wordArray = word.ToCharArray();
            Array.Sort(wordArray);
            var label = new string(wordArray);

            var list = groups.GetValueOrDefault(label) ?? new List<string>();
            list.Add(word);

            groups[label] = list;
        }

        return groups.Values.ToList();
    }

    public static void Run()
    {
        var result = Group(["eat", "tea", "tan", "ate", "nat", "bat"]);
        foreach (var group in result)
            Console.WriteLine($"[{string.Join(", ", group)}]");
        // expected (order may differ): [eat, tea, ate]  [tan, nat]  [bat]
    }
}