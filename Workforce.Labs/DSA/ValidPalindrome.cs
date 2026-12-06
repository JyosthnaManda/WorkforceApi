using System.Runtime.InteropServices;

namespace Workforce.Labs.DSA;

public static class ValidPalindrome
{
    // Simple version: reverse and compare. Time O(n), Space O(n)
    public static bool IsPalindromeSimple(string s)
    {
        char[] reversed = s.ToCharArray();
        Array.Reverse(reversed);
        return s == new string(reversed);
    }

    public static bool IsPalindrome(string s) // Time O(n), space O(1)
    {
        char[] reversed = s.ToCharArray();

        int left = 0;
        int right = reversed.Length - 1;

        while (left < right)
        {
            var temp = reversed[left];

            if( reversed[left] != reversed[right])
                return false;
            
        }

        return true;
    }

    public static void Run()
    {
        Console.WriteLine(IsPalindromeSimple("madam"));    // Predict : true
        Console.WriteLine(IsPalindromeSimple("hello"));    // Predict : false
        Console.WriteLine(IsPalindromeSimple("a"));        // Predict : true
        Console.WriteLine(IsPalindromeSimple(" "));        // Predict : true


        //Console.WriteLine(IsPalindrome("madam"));    // Predict : true
        //Console.WriteLine(IsPalindrome("hello"));    // Predict : false
        //Console.WriteLine(IsPalindrome("a"));        // Predict : true
        //Console.WriteLine(IsPalindrome(" "));        // Predict : true
    }
}