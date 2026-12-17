namespace Workforce.Labs.DSA
{
    public static class ValidParenthesesV2
    {
        public static bool IsValid(string parentheses) //Time: O(n) ; Space : O(n)
        {
            var stack = new Stack<char>();

            foreach (var p in parentheses)
            {
                if (p is '(' or '{' or '[')
                {
                    stack.Push(p);
                    continue;
                }

                if (stack.Count == 0)
                    return false;

                char s = stack.Pop();

                char expected = p switch
                {
                    ')' => '(',
                    '}' => '{',
                    ']' => '[',
                    _ => ' '
                };

                if (s != expected)
                    return false;

            }
            return stack.Count == 0;
        }

        public static void Run()
        {
            var cases = new (string s, bool expected)[]
            {
                ("()[]{}", true),
                ("([)]",   false),
                ("({[]})", true),
                ("(",      false),   // left open
                (")",      false),   // closing with an empty stack
            };

            foreach(var (s, expected) in cases)
            {
                var isValid = IsValid(s);

                Console.WriteLine($"{s} ==> expected -{expected}, result: {isValid}");
            }
        }
    }
}
