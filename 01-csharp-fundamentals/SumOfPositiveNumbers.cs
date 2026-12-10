// Problem: Sum of Positive Numbers
// Date: 10 December 2026
// Approach: Accumulator Pattern
// Time Complexity: O(n)
// Space Complexity: O(1)

using System;

class Program
{
    static void Main()
    {
        int[] numbers = { 10, -5, 20, 0, -8, 15 };

        int sum = 0;

        foreach (int number in numbers)
        {
            if (number > 0)
            {
                sum = sum + number;
            }
        }

        Console.WriteLine(sum);
    }
}

// Expected Output: 45
