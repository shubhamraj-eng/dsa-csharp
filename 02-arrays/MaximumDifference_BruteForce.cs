// Problem: Maximum Absolute Difference
// Date: 10 December 2026
// Approach: Brute Force
// Time Complexity: O(n^2)
// Auxiliary Space Complexity: O(1)
// Learning: Nested loops and pair comparisons

using System;

class Program
{
    static void Main()
    {
        int[] numbers = { 12, -5, 30, 8, -10, 25 };

        int maxDiff = 0;
        int temp = 0;

        for (int i = 0; i < numbers.Length; i++)
        {
            for (int j = 0; j < numbers.Length; j++)
            {
                temp = numbers[i] - numbers[j];

                if (temp > maxDiff)
                {
                    maxDiff = temp;
                }
            }
        }

        Console.WriteLine(maxDiff);
    }
}

// Expected Output: 40
// Limitation: Redundant pair comparisons
// Optimization: Use running minimum and maximum
