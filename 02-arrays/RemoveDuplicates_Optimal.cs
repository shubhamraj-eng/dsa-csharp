using System;

// Problem: Remove Duplicates from Sorted Array
// LeetCode: 26
// Date: 11 December 2026
// Approach: Two Pointers (In-place)
// Time Complexity: O(n)
// Auxiliary Space Complexity: O(1)

// Learning:
// 1. Identify duplicates in a sorted array.
// 2. Use slow and fast pointers.
// 3. Modify the array without extra storage.
// 4. Understand the difference between index and count.

class Program
{
    static void Main()
    {
        int[] numbers = { 1, 1, 2, 2, 3, 3, 4 };

        if (numbers.Length == 0)
        {
            Console.WriteLine(0);
            return;
        }

        int slow = 0;

        for (int fast = 1; fast < numbers.Length; fast++)
        {
            if (numbers[slow] != numbers[fast])
            {
                slow++;
                numbers[slow] = numbers[fast];
            }
        }

        Console.WriteLine(slow + 1);
    }
}

// Expected Output: 4
// Valid Unique Elements: [1, 2, 3, 4]
