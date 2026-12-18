// Problem: LeetCode 344 - Reverse String
// Date: 18 December 2026
// Difficulty: Easy
// Pattern: Opposite Direction Two Pointers
// Time Complexity: O(n)
// Auxiliary Space Complexity: O(1)

public class Solution
{
    public void ReverseString(char[] s)
    {
        int left = 0;
        int right = s.Length - 1;

        while (left < right)
        {
            char temp = s[left];
            s[left] = s[right];
            s[right] = temp;

            left++;
            right--;
        }
    }
}
