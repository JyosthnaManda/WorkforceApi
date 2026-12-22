
namespace Workforce.Labs.DSA
{
    public static class MergeSortedArrayV2 //Time : O(n) ; Space: O(1)
    {
        public static void Merge(int[] nums1, int m, int[] nums2, int n)
        {
            int i = m - 1; int j = n - 1; int write = m + n - 1;

            while (j >= 0)
            {
                if (i >= 0 && nums1[i] > nums2[j])
                {
                    nums1[write] = nums1[i];
                    i--;
                }
                else
                {
                    nums1[write] = nums2[j];
                    j--;
                }
                write--;
            }
        }

        public static void Run()
        {
            var cases = new (int[] nums1, int m, int[] nums2, int n, int[] expected)[]
             {
                (new[] { 1, 2, 3, 0, 0, 0 }, 3, new[] { 2, 5, 6 }, 3, new[] { 1, 2, 2, 3, 5, 6 }),
                (new[] { 4, 5, 6, 0, 0, 0 }, 3, new[] { 1, 2, 3 }, 3, new[] { 1, 2, 3, 4, 5, 6 }),  // nums1 runs out first
                (new[] { 1 },                1, new int[] { },     0, new[] { 1 }),                 // nothing to merge
                (new[] { 0 },                0, new[] { 1 },       1, new[] { 1 }),                 // nums1 has no real numbers
             };

            foreach (var (nums1, m, nums2, n, expected) in cases)
            {
                Merge(nums1, m, nums2, n);
                Console.WriteLine($"[{string.Join(", ", nums1)}] → expected [{string.Join(", ", expected)}]");
            }
        }
    }
}
