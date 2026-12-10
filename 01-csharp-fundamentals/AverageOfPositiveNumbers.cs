// Problem: Average of Positive Numbers
// Date: 10 December 2026
// Approach: Accumulator and Counter Pattern
// Time Complexity: O(n)
// Auxiliary Space Complexity: O(1)
// Learning: Type casting and edge case handling

using System;

class Program
{
    static void Main()
    {
        int[] numbers = { 10, -5, 20, 0, -8, 15, 8 };

        long sum = 0;
        int count = 0;
        double average = 0;

        foreach (int number in numbers)
        {
            if (number > 0)
            {
                sum += number;
                count++;
            }
        }

        if (count > 0)
        {
            average = (double)sum / count;
        }

        Console.WriteLine(average);
    }
}

// Expected Output: 13.25
