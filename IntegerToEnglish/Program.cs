using System;


namespace IntegerToEnglish
{
    internal class Program
    {
        static void Main(string[] args)
        {
            NumbersToWords obj = new NumbersToWords();

            Console.Write("Enter Number: ");
            int n = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine(obj.Convert(n));

            Console.ReadLine();

        }
    }
}
