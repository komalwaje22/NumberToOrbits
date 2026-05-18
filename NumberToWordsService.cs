using System.Text;

namespace NumberToWordsWeb.Services
{
    public class NumberToWordsService
    {
        private static readonly string[] Units =
        {
            "", "ONE", "TWO", "THREE", "FOUR", "FIVE",
            "SIX", "SEVEN", "EIGHT", "NINE", "TEN",
            "ELEVEN", "TWELVE", "THIRTEEN", "FOURTEEN",
            "FIFTEEN", "SIXTEEN", "SEVENTEEN",
            "EIGHTEEN", "NINETEEN"
        };

        private static readonly string[] Tens =
        {
            "", "", "TWENTY", "THIRTY", "FORTY",
            "FIFTY", "SIXTY", "SEVENTY", "EIGHTY", "NINETY"
        };
        // Converts numeric dollar amount into words methode
        public string ConvertAmount(decimal amount)
        {
            if (amount < 0)
                throw new ArgumentException("Negative values are not supported.");

            long dollars = (long)Math.Floor(amount);
            int cents = (int)((amount - dollars) * 100);

            string dollarWords = ConvertNumber(dollars);
            string centWords = ConvertNumber(cents);

            if (dollars == 0)
                dollarWords = "ZERO";

            if (cents == 0)
                centWords = "ZERO";

            return $"{dollarWords} DOLLARS AND {centWords} CENTS";
        }

        private string ConvertNumber(long number)
        {
            if (number == 0)
                return "ZERO";

            if (number < 20)
                return Units[number];

            if (number < 100)
            {
                return Tens[number / 10] +
                       ((number % 10 > 0) ? "-" + Units[number % 10] : "");
            }

            if (number < 1000)
            {
                return Units[number / 100] + " HUNDRED" +
                       ((number % 100 > 0)
                           ? " AND " + ConvertNumber(number % 100)
                           : "");
            }

            if (number < 1_000_000)
            {
                return ConvertNumber(number / 1000) + " THOUSAND" +
                       ((number % 1000 > 0)
                           ? " " + ConvertNumber(number % 1000)
                           : "");
            }

            if (number < 1_000_000_000)
            {
                return ConvertNumber(number / 1_000_000) + " MILLION" +
                       ((number % 1_000_000 > 0)
                           ? " " + ConvertNumber(number % 1_000_000)
                           : "");
            }

            if (number < 1_000_000_000_000)
            {
                return ConvertNumber(number / 1_000_000_000) + " BILLION" +
                       ((number % 1_000_000_000 > 0)
                           ? " " + ConvertNumber(number % 1_000_000_000)
                           : "");
            }

            return "NUMBER TOO LARGE";
        }
    }
}