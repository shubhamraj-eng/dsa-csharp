// Problem: Remove Element
// LeetCode: 27
// Date: 10 December 2026
// Approach: Same Direction Two Pointers
// Time Complexity: O(n)
// Auxiliary Space Complexity: O(1)
// Learning: In-place array compaction
// LeetCode Status: Accepted (116/116 test cases)

using System;

class Program
{
    static void Main()
    {
        int[] numbers = { 3, 2, 2, 3, 4, 3, 5 };
        int val = 3;

        int slow = 0;

        for (int fast = 0; fast < numbers.Length; fast++)
        {
            if (numbers[fast] != val)
            {
                numbers[slow] = numbers[fast];
                slow++;
            }
        }

        Console.WriteLine(slow);
    }
}

// Expected Output: 4
// Valid elements: 2, 2, 4, 5
// No additional array is required.
// Elements beyond the valid count can be ignored.
