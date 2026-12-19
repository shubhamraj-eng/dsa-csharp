// Problem: LeetCode 125 - Valid Palindrome
// Date: 19 December 2026
// Difficulty: Easy
// Pattern: Opposite Direction Two Pointers
// Time Complexity: O(n)
// Auxiliary Space Complexity: O(1)

public class Solution
{
    public bool IsPalindrome(string s)
    {
        int left = 0;
        int right = s.Length - 1;

        while (left < right)
        {
            if (!char.IsLetterOrDigit(s[left]))
            {
                left++;
            }
            else if (!char.IsLetterOrDigit(s[right]))
            {
                right--;
            }
            else if (char.ToLowerInvariant(s[left]) == 
                     char.ToLowerInvariant(s[right]))
            {
                left++;
                right--;
            }
            else
            {
                return false;
            }
        }

        return true;
    }
}
