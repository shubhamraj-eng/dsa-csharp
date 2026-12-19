// Problem: LeetCode 15 - 3Sum
// Date: 19 December 2026
// Difficulty: Medium
// Pattern: Sorting + Two Pointers + Duplicate Skipping
// Time Complexity: O(n^2)
// Auxiliary Space: O(log n) for sorting stack,
// excluding output storage
// Learning Status: Guided solve

using System;
using System.Collections.Generic;

public class Solution
{
    public IList<IList<int>> ThreeSum(int[] nums)
    {
        Array.Sort(nums);

        IList<IList<int>> result = new List<IList<int>>();

        for (int i = 0; i < nums.Length - 2; i++)
        {
            if (i > 0 && nums[i] == nums[i - 1])
            {
                continue;
            }

            int target = -nums[i];
            int start = i + 1;
            int end = nums.Length - 1;

            while (start < end)
            {
                int sum = nums[start] + nums[end];

                if (sum < target)
                {
                    start++;
                }
                else if (sum > target)
                {
                    end--;
                }
                else
                {
                    result.Add(new List<int>
                    {
                        nums[i],
                        nums[start],
                        nums[end]
                    });

                    start++;
                    end--;

                    while (start < end &&
                           nums[start] == nums[start - 1])
                    {
                        start++;
                    }

                    while (start < end &&
                           nums[end] == nums[end + 1])
                    {
                        end--;
                    }
                }
            }
        }

        return result;
    }
}
