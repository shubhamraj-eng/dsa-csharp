// Problem: Move Zeroes
// LeetCode: 283
// Date: 10 December 2026
// Approach: Same Direction Two Pointers
// Time Complexity: O(n)
// Auxiliary Space Complexity: O(1)
// Learning: In-place modification and swapping
// LeetCode Status: Accepted (75/75 test cases)

using System;

class Program
{
    static void Main()
    {
        int[] numbers = { 0, 5, 0, 2, 8, 0, 4 };

        int slow = 0;

        for (int fast = 0; fast < numbers.Length; fast++)
        {
            if (numbers[fast] != 0)
            {
                int temp = numbers[slow];
                numbers[slow] = numbers[fast];
                numbers[fast] = temp;

                slow++;
            }
        }

        foreach (int number in numbers)
        {
            Console.Write(number + " ");
        }
    }
}

// Expected Output: 5 2 8 4 0 0 0
// Preserves the original order of non-zero elements.
// Modifies the array without allocating another array.
