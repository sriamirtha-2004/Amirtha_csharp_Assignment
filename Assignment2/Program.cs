using System;

class Program
{
    static void Main()
    {
        int choice;

        do
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1. Simple Calculator (Switch)");
            Console.WriteLine("2. Sum of Digits (Jump Statement)");
            Console.WriteLine("3. Number Sign Checker");
            Console.WriteLine("4. Multiplication Table");
            Console.WriteLine("5. Exit");
            Console.Write("Enter your choice: ");
            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    // Simple Calculator
                    Console.Write("Enter first number: ");
                    double num1 = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Enter second number: ");
                    double num2 = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Enter operator (+, -, *, /): ");
                    char op = Convert.ToChar(Console.ReadLine());

                    switch (op)
                    {
                        case '+':
                            Console.WriteLine("Result = " + (num1 + num2));
                            break;
                        case '-':
                            Console.WriteLine("Result = " + (num1 - num2));
                            break;
                        case '*':
                            Console.WriteLine("Result = " + (num1 * num2));
                            break;
                        case '/':
                            if (num2 != 0)
                                Console.WriteLine("Result = " + (num1 / num2));
                            else
                                Console.WriteLine("Division by zero is not allowed");
                            break;
                        default:
                            Console.WriteLine("Invalid operator");
                            break;
                    }
                    break;

                case 2:
                    // Sum of Digits using Jump Statement
                    Console.Write("Enter a number: ");
                    int number = Convert.ToInt32(Console.ReadLine());
                    int sum = 0;

                    while (number > 0)
                    {
                        int digit = number % 10;
                        sum += digit;
                        number /= 10;

                        if (number == 0)
                            break; // jump statement
                    }

                    Console.WriteLine("Sum of digits = " + sum);
                    break;

                case 3:
                    // Number Sign Checker
                    Console.Write("Enter a number: ");
                    int n = Convert.ToInt32(Console.ReadLine());

                    if (n > 0)
                        Console.WriteLine(n + " is a positive number");
                    else if (n < 0)
                        Console.WriteLine(n + " is a negative number");
                    else
                        Console.WriteLine("The number is zero");
                    break;

                case 4:
                    // Multiplication Table
                    Console.Write("Enter a number: ");
                    int table = Convert.ToInt32(Console.ReadLine());

                    for (int i = 1; i <= 10; i++)
                    {
                        Console.WriteLine(table + " x " + i + " = " + (table * i));
                    }
                    break;

                case 5:
                    Console.WriteLine("Exiting program...");
                    break;

                default:
                    Console.WriteLine("Invalid choice");
                    break;
            }

        } while (choice != 5);
    }
}
