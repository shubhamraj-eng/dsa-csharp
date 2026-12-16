using System;

// Problem: Sort Array By Parity
// LeetCode: 905
// Difficulty: Easy
// Date: 16 December 2026
// Approach: Two Pointers (In-place Swapping)
// Time Complexity: O(n)
// Auxiliary Space Complexity: O(1)
// Status: Independently Solved

// Learning:
// 1. Identify even numbers using the modulo operator.
// 2. Apply the same-direction two-pointer technique.
// 3. Perform in-place swapping.
// 4. Maintain the relative order of even elements.
// 5. Apply an existing pattern to a new problem independently.

class Program
{
    static void Main()
    {
        int[] numbers = { 3, 8, 5, 2, 7, 4, 6 };

        int slow = 0;

        for (int fast = 0; fast < numbers.Length; fast++)
        {
            if (numbers[fast] % 2 == 0)
            {
                int temp = numbers[slow];
                numbers[slow] = numbers[fast];
                numbers[fast] = temp;
                slow++;
            }
        }

        foreach (int i in numbers)
        {
            Console.WriteLine(i);
        }
    }
}

// Expected Output: 8, 2, 4, 6, 7, 5, 3
