// Problem: Best Time to Buy and Sell Stock
// LeetCode: 121
// Date: 10 December 2026
// Approach: Running Minimum (Prefix Minimum)
// Time Complexity: O(n)
// Auxiliary Space Complexity: O(1)
// Learning: Brute Force to Optimal Algorithm

using System;

class Program
{
    static void Main()
    {
        int[] prices = { 10, 2, 5, 1, 3 };

        int maxProfit = 0;
        int minPrice = int.MaxValue;

        foreach (int price in prices)
        {
            if (price < minPrice)
            {
                minPrice = price;
            }

            int currentProfit = price - minPrice;

            if (currentProfit > maxProfit)
            {
                maxProfit = currentProfit;
            }
        }

        Console.WriteLine(maxProfit);
    }
}

// Expected Output: 3
// Previous Complexity: O(n^2)
// Optimized Complexity: O(n)
// Handles decreasing prices and single-element arrays.
