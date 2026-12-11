namespace Workforce.Labs.DSA
{
    public static class ValidParentheses
    {
        public static bool IsValid(string s) //Time: O(n) ; Space(n)
        {
            var stack = new Stack<char>();

            foreach(var c in s)
            {
                if(c is '(' or '[' or '{')
                {
                    stack.Push(c);
                    continue;
                }

                if (stack.Count == 0)
                    return false;

                char top = stack.Pop();

                char expected = c switch
                {
                    ')' => '(',
                    ']' => '[',
                    '}' => '{',
                    _ => ' '
                };

                if (top != expected)
                    return false;
            }
            return stack.Count == 0;
        }

        public static void Run()
        {
            // ① the test inputs, with the expected answer for each
            var tests = new (string input, bool expected)[]
            {
                ("()", true),
                ("()[]{}", true),
                ("{[]}", true),
                ("(]", false),
                ("([)]", false),
                ("(", false),
                (")", false),
                ("({[", false),
                ("", true)
            };

            // ② loop through them
            foreach (var (input, expected) in tests)
            {
                // ③ call the method, then print input → result
                bool result = IsValid(input);
                string mark = result == expected ? "✓" : "✗ MISMATCH";
                Console.WriteLine($"\"{input}\" → {result} (expected {expected}) {mark}");
            }
        }
    }
}
