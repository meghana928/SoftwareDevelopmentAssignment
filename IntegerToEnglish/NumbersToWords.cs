using System;

namespace IntegerToEnglish
{
    public class NumbersToWords
    {
         private readonly string[] ones =
           {
            "", "One", "Two", "Three", "Four", "Five",
            "Six", "Seven", "Eight", "Nine", "Ten",
            "Eleven", "Twelve", "Thirteen", "Fourteen",
            "Fifteen", "Sixteen", "Seventeen",
            "Eighteen", "Nineteen"
           };

         private readonly string[] tens =
           {
            "", "", "Twenty", "Thirty", "Forty",
            "Fifty", "Sixty", "Seventy",
            "Eighty", "Ninety"
           };

        // Converts numbers from 1 to 999
        public string ConvertThreeDigit(int n)
        {
            string result = "";

            if (n >= 100)
            {
                result += ones[n / 100] + " Hundred ";
                n = n % 100;
            }

            if (n >= 20)
            {
                result += tens[n / 10] + " ";
                n = n % 10;
            }

            if (n > 0)
            {
                result += ones[n] + " ";
            }

            return result.Trim();
        }

        public string Convert(int n)
        {
            if (n == 0)
            {               
                return "Zero" ;
            }
            string result = "";

            if (n < 0)
            {
                result = result + "Negative ";
                n = -n;
            }

           

            if (n >= 1000000000)
            {
                result += ConvertThreeDigit(n / 1000000000) + " Billion ";
                n %= 1000000000;
            }

            if (n >= 1000000)
            {
                result += ConvertThreeDigit(n / 1000000) + " Million ";
                n %= 1000000;
            }

            if (n >= 1000)
            {
                result =  result + ConvertThreeDigit(n / 1000) + " Thousand ";
                n %= 1000;
            }

            result = result + ConvertThreeDigit(n);

            return(result.Trim());
        }

    }
}
