// LeetCode 1 - Two Sum
// Approach: One-pass Dictionary + Complement Pattern
// Average Time Complexity: O(n)
// Auxiliary Space Complexity: O(n)

using System;
using System.Collections.Generic;

public class Solution
{
    public int[] TwoSum(int[] nums, int target)
    {
        Dictionary<int, int> storage = new Dictionary<int, int>();

        for (int i = 0; i < nums.Length; i++)
        {
            int complement = target - nums[i];

            if (storage.ContainsKey(complement))
            {
                return new int[] { storage[complement], i };
            }

            storage[nums[i]] = i;
        }

        return Array.Empty<int>();
    }
}
