// Problem: Maximum Absolute Difference
// Date: 10 December 2026
// Approach: Running Minimum and Maximum
// Time Complexity: O(n)
// Auxiliary Space Complexity: O(1)
// Learning: Brute Force to Optimal Algorithm

using System;

class Program
{
    static void Main()
    {
        int[] numbers = { 12, -5, 30, 8, -10, 25 };

        if (numbers.Length < 2)
        {
            Console.WriteLine(0);
            return;
        }

        int max = int.MinValue;
        int min = int.MaxValue;

        foreach (int number in numbers)
        {
            if (number > max)
            {
                max = number;
            }

            if (number < min)
            {
                min = number;
            }
        }

        long maxDiff = (long)max - min;

        Console.WriteLine(maxDiff);
    }
}

// Expected Output: 40
// Previous Complexity: O(n^2)
// Optimized Complexity: O(n)
// Handles empty arrays, single elements and negative numbers.
