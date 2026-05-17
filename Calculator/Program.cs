using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Checking right input
            bool isRightOperator = false;
            bool isRightInput = false;

            // Math Operator
            string mathOperator;

            // Numbers
            int firstNumber = 0;
            int secondNumber = 0;

            // Result
            float result;

            Console.WriteLine("Please enter first number: ");

            // Converting string to number (First Number)
            while (isRightInput == false)
            {
                string firstNumberStr = Console.ReadLine();

                if (int.TryParse(firstNumberStr, out firstNumber))
                {
                    // Convert succesfull
                    isRightInput = true;
                }
                else
                {
                    Console.WriteLine("Please enter a valid number!");
                }
            }

            isRightInput = false;

            Console.WriteLine("Please enter second number: ");

            // Converting string to number (Second Number)
            while (isRightInput == false)
            {
                string secondNumberStr = Console.ReadLine();

                if (int.TryParse(secondNumberStr, out secondNumber))
                {
                    // Convert succesfull
                    isRightInput = true;
                }
                else
                {
                    Console.WriteLine("Please enter a valid number!");
                }
            }

            // Operator Section
            while (isRightOperator == false)
            {
                Console.WriteLine("Please select math operations you wish to perform. (+,-,*,/)");
                mathOperator = Console.ReadLine();

                if (mathOperator == "+")
                {
                    result = firstNumber + secondNumber;
                    Console.WriteLine($"Result is: {result}");
                    isRightOperator = true; // For breaking loop
                }
                else if (mathOperator == "-")
                {
                    result = firstNumber - secondNumber;
                    Console.WriteLine($"Result is: {result}");
                    isRightOperator = true;
                }
                else if (mathOperator == "*")
                {
                    result = firstNumber * secondNumber;
                    Console.WriteLine($"Result is: {result}");
                    isRightOperator = true;
                }
                else if (mathOperator == "/")
                {
                    if(secondNumber == 0)
                    {
                        Console.WriteLine("You cannot divide 0"); // Check is second number 0
                    }
                    else
                    {
                        result = (float)firstNumber / (float)secondNumber;
                        Console.WriteLine($"Result is: {result:F2}"); // Showing with decimal
                        isRightOperator = true;
                    }
                }
                else
                {
                    Console.WriteLine("Please enter one of these: +, -, *, /");
                }
            }

            Console.ReadLine();
        }
    }
}