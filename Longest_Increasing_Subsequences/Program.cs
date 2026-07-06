using System;


namespace Longest_Increasing_Subsequences
{
    internal class Program
    {
        static void Main(string[] args)
        {

            LongestIncreasingSubsequences obj = new LongestIncreasingSubsequences();

            Console.Write("Enter number of elements (comma separated): ");
            int size = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter Elements :");

            string[] input = Console.ReadLine().Split(',');

            int[] numbers = new int[size];

            for (int i = 0; i < size; i++)
            {
                numbers[i] = Convert.ToInt32(input[i]);
            }

            obj.CalculateLIS(numbers);

            Console.ReadKey();
        }
    }
}
