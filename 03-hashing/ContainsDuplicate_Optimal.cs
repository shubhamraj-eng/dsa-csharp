// LeetCode 217 - Contains Duplicate
// Problem: https://leetcode.com/problems/contains-duplicate/
// Approach: HashSet with early return
// Average Time Complexity: O(n)
// Auxiliary Space Complexity: O(n)

using System.Collections.Generic;

public class Solution
{
    public bool ContainsDuplicate(int[] nums)
    {
        HashSet<int> seen = new HashSet<int>();

        for (int i = 0; i < nums.Length; i++)
        {
            if (!seen.Add(nums[i]))
            {
                return true;
            }
        }

        return false;
    }
}
