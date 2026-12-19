// Problem: LeetCode 11 - Container With Most Water
// Date: 19 December 2026
// Difficulty: Medium
// Pattern: Opposite Direction Two Pointers
// Time Complexity: O(n)
// Auxiliary Space Complexity: O(1)

public class Solution
{
    public int MaxArea(int[] height)
    {
        int left = 0;
        int right = height.Length - 1;
        int maxArea = 0;

        while (left < right)
        {
            int width = right - left;
            int minHeight = Math.Min(height[left], height[right]);
            int currentArea = width * minHeight;

            if (currentArea > maxArea)
            {
                maxArea = currentArea;
            }

            if (height[left] < height[right])
            {
                left++;
            }
            else
            {
                right--;
            }
        }

        return maxArea;
    }
}
