using System;


namespace Longest_Increasing_Subsequences
{
    public class LongestIncreasingSubsequences
    {
        public int BinarySearch(int[] lisArray, int count, int value)
        {
            int start = 0;
            int end = count - 1;

            while (start <= end)
            {
                int middle = (start + end) / 2;

                if (lisArray[middle] == value)
                {
                    return middle;
                }
                else if (lisArray[middle] < value)
                {
                    start = middle + 1;
                }
                else
                {
                    end = middle - 1;
                }
            }

            return start;
        }

        public void CalculateLIS(int[] numbers)
        {
            if (numbers.Length == 0)
            {
                Console.WriteLine("Length of Longest Increasing Subsequence = 0");
                return;
            }

            int[] lisArray = new int[numbers.Length];
            int count = 0;

            for (int i = 0; i < numbers.Length; i++)
            {
                int index = BinarySearch(lisArray, count, numbers[i]);

                lisArray[index] = numbers[i];

                if (index == count)
                {
                    count++;
                }
            }

            Console.WriteLine("Length of Longest Increasing Subsequence = " + count);
        }
    }
}
