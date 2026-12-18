// Problem: Reverse an Array In-Place
// Date: 18 December 2026
// Pattern: Opposite Direction Two Pointers
// Time Complexity: O(n)
// Auxiliary Space Complexity: O(1)

class Program
{
    static void Main()
    {
        int[] numbers = { 12, -5, 30, 8, 0, 25 };
        int left = 0;
        int right = numbers.Length - 1;

        while (left < right)
        {
            int temp = numbers[left];
            numbers[left] = numbers[right];
            numbers[right] = temp;

            left++;
            right--;
        }

        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }
    }
}
