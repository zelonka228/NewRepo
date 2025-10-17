using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konverter
{
    internal class Program
    {
        const double UsdToUah = 40.0;
        const double EurToUah = 42.0;
        const double UsdToEur = UsdToUah / EurToUah;
        const double EurToUsd = EurToUah / UsdToUah;

        static void Main(string[] args)
        {
            Console.WriteLine("=== Currency Converter ===");
            Console.WriteLine("Supported currencies: USD, EUR, UAH");

            Console.Write("Enter amount: ");
            double amount = Convert.ToDouble(Console.ReadLine());

            Console.Write("From currency (USD/EUR/UAH): ");
            string from = Console.ReadLine().ToUpper();

            Console.Write("To currency (USD/EUR/UAH): ");
            string to = Console.ReadLine().ToUpper();

            double result = ConvertCurrency(amount, from, to);

            if (result >= 0)
            {
                Console.WriteLine($"{amount} {from} = {result:F2} {to}");
            }
            else
            {
                Console.WriteLine("Error: Conversion not supported.");
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        static double ConvertCurrency(double amount, string from, string to)
        {
            if (from == to) return amount;

            switch (from)
            {
                case "USD":
                    switch (to)
                    {
                        case "UAH": return amount * UsdToUah;
                        case "EUR": return amount * UsdToEur;
                    }
                    break;

                case "EUR":
                    switch (to)
                    {
                        case "UAH": return amount * EurToUah;
                        case "USD": return amount * EurToUsd;
                    }
                    break;

                case "UAH":
                    switch (to)
                    {
                        case "USD": return amount / UsdToUah;
                        case "EUR": return amount / EurToUah;
                    }
                    break;
            }

            return -1;
        }
    }
}
