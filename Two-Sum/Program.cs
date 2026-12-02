namespace LeetCode_Practice;

internal static class Program
{
    public static void Main(string[] args)
    {
        int[] nums = new int[] { 2, 1, 3, 4 };
        int target = 4;
        
        int[] result = Solution.TwoSum(nums, target);
        
        foreach (int i in result)
            Console.WriteLine(i);
    }
}