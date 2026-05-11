using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week2_1_Investment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Monthly Investment:");
            double monthlyInvestment = double.Parse(Console.ReadLine());

            Console.Write("Enter Yearly Rate:");
            double yearlyInterest = double.Parse(Console.ReadLine());

            Console.WriteLine("Enter the number of years:");
            int numberOfYears = int.Parse(Console.ReadLine());

            //The difference between int Parse and Convert ToInt32 in C#
            //is that passing a null value to int Parse will throw an
            //ArgumentNullException while passing a null value to Convert
            //ToInt32 will give zero.

            double monthlyInterest = yearlyInterest / 12 / 100;

            int numberOfMonths = numberOfYears * 12;
            double futureValue = 0.0;

            for (int i = 0; i < numberOfMonths; i++) 
            {
                futureValue = (futureValue + monthlyInvestment) * (1 + monthlyInterest);
            }

            Console.WriteLine("\nFuture Value: " + futureValue.ToString("C"));
            Console.ReadLine();
        }
    }
}
