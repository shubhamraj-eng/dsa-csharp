// Problem: LeetCode 167 - Two Sum II
// Date: 19 December 2026
// Difficulty: Medium
// Pattern: Opposite Direction Two Pointers
// Time Complexity: O(n)
// Auxiliary Space Complexity: O(1)

public class Solution
{
    public int[] TwoSum(int[] numbers, int target)
    {
        int left = 0;
        int right = numbers.Length - 1;
        int[] result = new int[2];

        while (left < right)
        {
            int sum = numbers[left] + numbers[right];

            if (sum < target)
            {
                left++;
            }
            else if (sum > target)
            {
                right--;
            }
            else
            {
                result[0] = left + 1;
                result[1] = right + 1;
                return result;
            }
        }

        return result;
    }
}
