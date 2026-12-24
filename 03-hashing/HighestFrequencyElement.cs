// Approach: Hashing + Running Maximum
// Average Time Complexity: O(n)
// Auxiliary Space Complexity: O(n)

// Assumption: Non-empty array with a unique
// highest frequency element.

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int[] nums = { 4, 2, 4, 7, 2, 4, 7, 7, 7 };

        Dictionary<int, int> freq = new Dictionary<int, int>();

        for (int i = 0; i < nums.Length; i++)
        {
            if (freq.ContainsKey(nums[i]))
            {
                freq[nums[i]]++;
            }
            else
            {
                freq[nums[i]] = 1;
            }
        }

        int maxFrequency = int.MinValue;
        int maxElement = int.MinValue;

        foreach (var item in freq)
        {
            if (item.Value > maxFrequency)
            {
                maxFrequency = item.Value;
                maxElement = item.Key;
            }
        }

        Console.WriteLine($"{maxElement} : {maxFrequency}");
    }
}
