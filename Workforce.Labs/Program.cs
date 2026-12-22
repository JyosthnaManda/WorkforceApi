using Workforce.Labs.DSA;
using Workforce.Labs.Week01.Collections;
using Workforce.Labs.Week01.Delegates;
using Workforce.Labs.Week01.Runtime;
using Workforce.Labs.Week01.TypeSystem;
using Workforce.Labs.Week02.Async;
using Workforce.Labs.Week02.Concurrency;
using Workforce.Labs.Week02.Linq;
using Workforce.Labs.Week02.Performance;
using Workforce.Labs.Week03.ModernCSharp;


Console.OutputEncoding = System.Text.Encoding.UTF8;

// ===== Week 1: Type system =====
//Section("W1.1 Struct inside List<T>"); StructInListDemo.Run();
//Section("W1.2 Boxing copy"); BoxingDemo.Run();
//Section("W1.3 Mutable struct via interface"); InterfaceBoxingDemo.Run();
//Section("W1.4 Record vs class equality"); RecordEqualityDemo.Run();
//Section("W1.5 with + shallow copy"); ShallowCopyDemo.Run();

//// ===== Week 1: Runtime =====
//Section("W1.6 GC in action"); GcDemo.Run();
//Section("W1.7 Event-handler leak"); EventLeakDemo.Run();
//Section("W1.8 ref / out"); RefOutDemo.Run();
//// ===== Week 1: Delegates =====
//Section("W1.9 Delegates and Events"); DelegatesDemo.Run();

//// ===== Week 1: Collections =====
//Section("W1.10 GetHashCode and Equals"); EqualityDemo.Run();

//// ===== Week 2: LINQ =====
//Section("W2.1 Deferred execution"); DeferredExecutionDemo.Run();

//// ===== Week 2: Async =====
//Section("W2.2 async/await basics"); await AsyncBasicsDemo.RunAsync();
//Section("W2.3 WhenAll + CancellationToken"); await WhenAllCancellationDemo.RunAsync();
//Section("W2.4 Race condition: lock vs Interlocked"); await CounterDemo.RunAsync();
// ===== Week 2: Performance =====
//Section("W2.5 += vs StringBuilder"); StringBuildingDemo.Run();

// ===== Week 3: Performance =====
//Section("W3.1 pattern matching"); PatternMatchingDemo.Run();

// ===== Week 3: init / required / nullable =====
//Section("W3.2 init / required / nullable"); InitRequiredNullableDemo.Run();


// ===== DSA =====
//Section("DSA: Two Sum"); TwoSum.Run();
//Section("DSA: Two Sum (practice from memory)"); TwoSumPractice.Run();
//Section("DSA: Contains Duplicate"); ContainsDuplicate.Run();
//Section("DSA: Valid Anagram"); ValidAnagram.Run();
//Section("DSA: First Unique Character"); FirstUniqueChar.Run();
//Section("DSA: Group Anagrams"); GroupAnagrams.Run();
//Section("DSA: Two Sum Day 7 Resolve"); Day7Resolve.Run();
//Section("DSA: Valid Palindrome"); ValidPalindrome.Run();
//Section("DSA: Valid Palindrome V2"); ValidPalindromeV2.Run();
//Section("DSA: Reverse String"); ReverseString.Run();
//Section("DSA: Move Zeros"); MoveZeroes.Run();
//Section("DSA: Group Anagrams V2"); GroupAnagramsV2.Run();
//Section("DSA: First Unique Character V2"); FirstUniqueCharacterV2.Run();
//Section("DSA: Two Sum Sorted"); TwoSumSorted.Run();
//Section("DSA: Reverse String V2"); ReverseStringV2.Run();
//Section("DSA: Move Zeros V2"); MoveZeroesV2.Run();
//Section("DSA: Valid Parentheses"); ValidParentheses.Run();
//Section("DSA: Best Time To Buy and Sell"); BestTimeToBuySell.Run();
//Section("DSA: Two Sum Sorted V2"); TwoSumSortedV2.Run();
//Section("DSA: Max Average SubArray"); MaxAverageSubarray.Run();
//Section("DSA: Majority Element"); MajorityElement.Run();
//Section("DSA: Valid Parentheses V2"); ValidParenthesesV2.Run();
//Section("DSA: Max Average SubArray V2"); MaxAverageSubarrayV2.Run();
//Section("DSA: Merge Sorted Array"); MergeSortedArray.Run();
//Section("DSA: Majority Element V2"); MajorityElementV2.Run();
Section("DSA: Merge Sorted Array V2"); MergeSortedArrayV2.Run();
static void Section(string title)
{
    Console.WriteLine();
    Console.WriteLine($"=== {title} ===");
}