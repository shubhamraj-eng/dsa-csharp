using System;

// Problem: Remove Duplicates from Sorted Array II
// LeetCode: 80
// Difficulty: Medium
// Date: 16 December 2026
// Approach: Two Pointers with Occurrence Tracking
// Time Complexity: O(n)
// Auxiliary Space Complexity: O(1)
// Status: Accepted
// Runtime: 148 ms
// Memory: 53.06 MB

// Learning:
// 1. Retain at most two occurrences of each element.
// 2. Track occurrences using a count variable.
// 3. Perform in-place array modification.
// 4. Reset count when a different element is found.
// 5. Understand index-to-count conversion.

class Program
{
    static void Main()
    {
        int[] numbers = { 1, 1, 1, 2, 2, 2, 3 };

        int slow = 0;
        int count = 1;

        for (int fast = 1; fast < numbers.Length; fast++)
        {
            if (numbers[fast] == numbers[slow] && count < 2)
            {
                slow++;
                numbers[slow] = numbers[fast];
                count++;
            }

            if (numbers[fast] != numbers[slow])
            {
                slow++;
                numbers[slow] = numbers[fast];
                count = 1;
            }
        }

        Console.WriteLine(slow + 1);
    }
}

// Expected Output: 5
// Valid Elements: [1, 1, 2, 2, 3]
