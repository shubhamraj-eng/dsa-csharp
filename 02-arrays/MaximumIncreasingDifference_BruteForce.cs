// Problem: Maximum Difference Between Increasing Elements
// LeetCode: 2016
// Date: 10 December 2026
// Approach: Brute Force
// Time Complexity: O(n^2)
// Auxiliary Space Complexity: O(1)
// Learning: Ordered pair comparison and edge case handling

using System;

class Program
{
    static void Main()
    {
        int[] numbers = { 9, 4, 3, 2, 5, 8 };

        int maxDiff = -1;

        for (int i = 0; i < numbers.Length; i++)
        {
            for (int j = i + 1; j < numbers.Length; j++)
            {
                if (numbers[j] > numbers[i])
                {
                    int difference = numbers[j] - numbers[i];

                    if (difference > maxDiff)
                    {
                        maxDiff = difference;
                    }
                }
            }
        }

        Console.WriteLine(maxDiff);
    }
}

// Expected Output: 6
// Returns -1 if no increasing pair exists.
