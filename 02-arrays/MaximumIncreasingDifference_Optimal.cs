// Problem: Maximum Difference Between Increasing Elements
// LeetCode: 2016
// Date: 10 December 2026
// Approach: Running Minimum (Prefix Minimum)
// Time Complexity: O(n)
// Auxiliary Space Complexity: O(1)
// Learning: Pattern recognition and ternary operator

using System;

class Program
{
    static void Main()
    {
        int[] numbers = { 9, 4, 3, 2, 5, 8 };

        int maxDiff = 0;
        int min = int.MaxValue;

        for (int i = 0; i < numbers.Length; i++)
        {
            if (min > numbers[i])
            {
                min = numbers[i];
            }

            int current = numbers[i] - min;

            if (current > maxDiff)
            {
                maxDiff = current;
            }
        }

        Console.WriteLine(maxDiff == 0 ? -1 : maxDiff);
    }
}

// Expected Output: 6
// Previous Complexity: O(n^2)
// Optimized Complexity: O(n)
// Related Problem: LeetCode 121
// Returns -1 if no strictly increasing pair exists.
