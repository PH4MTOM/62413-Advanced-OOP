using System;
using System.Linq;

//Fun Idea. Could also add different colors to the responses. Red for invalid and green for inputs.

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool isAValid = false;
            bool isBValid = false;
            bool isMathOpsValid = false;

            string? a = null;
            string? b = null;
            string? mathOps = null;

            while (!isAValid)
            {
                Console.WriteLine("First Digit:");
                a = Console.ReadLine();

                if(isValidDigit(a))
                {
                    isAValid = true;
                }
            }

            while (!isBValid)
            {
                Console.WriteLine("Second Digit:");
                b = Console.ReadLine();

                if(isValidDigit(b))
                {
                    isBValid = true;
                }
            }

            while (!isMathOpsValid)
            {
                Console.WriteLine("Choose a basic operator: +, -, *, /");
                mathOps = Console.ReadLine();

                if (isValidOps(mathOps))
                {
                    isMathOpsValid = true;
                }
            }

            //Converting from a string to a double
            double numericA = double.Parse(a);
            double numericB = double.Parse(b);
            double sum = 0;

            switch(mathOps)
            {
                case "+":
                    sum = numericA + numericB;
                    break;
                case "-":
                    sum = numericA - numericB;
                    break;
                case "*":
                    sum = numericA * numericB;
                    break;
                case "/":
                    sum = numericA * numericB;
                    break;
            }

            Console.WriteLine($"Result: {a} {mathOps} {b} = {sum}");
        }

        static bool isValidDigit(string promp)
        {
            if (string.IsNullOrEmpty(promp))
            {
                Console.WriteLine("Invalid: Cannot be null or empty. Please try again");
                return false;
            }

            if (string.IsNullOrWhiteSpace(promp))
            {
                Console.WriteLine("Invalid: Cannot be null or contain white space. Please try again");
                return false;
            }

            if (!promp.All(char.IsDigit))
            {
                Console.WriteLine("Invalid: Only accepts digits from 0-9. Please try again");
                return false;
            }

            return true;
        }

        static bool isValidOps(string promp)
        {
            if (string.IsNullOrEmpty(promp))
            {
                Console.WriteLine("Invalid: Cannot be null or empty. Please try again");
                return false;
            }

            if (string.IsNullOrWhiteSpace(promp))
            {
                Console.WriteLine("Invalid: Cannot be null or contain white space. Please try again");
                return false;
            }

            if (promp.Length != 1 && !"+-*/".Contains(promp))
            {
                Console.WriteLine("Invalid: Wrong operator. Please try again");
                return false;
            }

            return true;
        }
    }
}