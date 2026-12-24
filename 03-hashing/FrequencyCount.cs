// Approach: Hashing using Dictionary
// Average Time Complexity: O(n)
// Auxiliary Space Complexity: O(n)

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int[] nums = { 4, 2, 4, 7, 2, 4, -3 };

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

        foreach (var item in freq)
        {
            Console.WriteLine($"{item.Key} : {item.Value}");
        }
    }
}
