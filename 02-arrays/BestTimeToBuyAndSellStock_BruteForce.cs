// Problem: Best Time to Buy and Sell Stock
// LeetCode: 121
// Date: 10 December 2026
// Approach: Brute Force
// Time Complexity: O(n^2)
// Auxiliary Space Complexity: O(1)
// Learning: Ordered pair comparison and profit tracking

using System;

class Program
{
    static void Main()
    {
        int[] prices = { 10, 2, 5, 1, 3 };

        int maxProfit = 0;

        for (int i = 0; i < prices.Length; i++)
        {
            for (int j = i + 1; j < prices.Length; j++)
            {
                int profit = prices[j] - prices[i];

                if (profit > maxProfit)
                {
                    maxProfit = profit;
                }
            }
        }

        Console.WriteLine(maxProfit);
    }
}

// Expected Output: 3
// Limitation: Quadratic time complexity
