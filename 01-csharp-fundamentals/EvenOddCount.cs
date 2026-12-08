using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int[] numbers = { 10, 25, 30, 15, 40, 7 };
        int even = 0,odd = 0;
        foreach(var item in numbers)
        {
            if(item%2 ==0)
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
//Time Complexity - O(n)
//Space Complexity - O(1)
