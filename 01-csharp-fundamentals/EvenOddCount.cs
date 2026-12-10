// Problem: Count Even and Odd Numbers
// Date: 8 December 2026
// Approach: Counter Pattern
// Time Complexity: O(n)
// Auxiliary Space Complexity: O(1)
// Learning: Modulo operator and conditional statements

using System;

class Program
{
    static void Main()
    {
        int[] numbers = { 10, 25, 30, 15, 40, 7 };

        int even = 0;
        int odd = 0;

        foreach (int number in numbers)
        {
            if (number % 2 == 0)
            {
                even++;
            }
            else
            {
                odd++;
            }
        }

        Console.WriteLine($"Even Numbers: {even}");
        Console.WriteLine($"Odd Numbers: {odd}");
    }
}

// Expected Output:
// Even Numbers: 3
// Odd Numbers: 3
