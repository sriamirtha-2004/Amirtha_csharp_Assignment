using System;

class Program
{
    static void Main()
    {
        int choice;

        do
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("1. Even or Odd");
            Console.WriteLine("2. Palindrome");
            Console.WriteLine("3. Prime Number");
            Console.WriteLine("4. Factorial");
            Console.WriteLine("5. Fibonacci");
            Console.WriteLine("6. Reverse Number");
            Console.WriteLine("7. Exit");
            Console.Write("Enter your choice: ");

            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    EvenOrOdd();
                    break;
                case 2:
                    Palindrome();
                    break;
                case 3:
                    PrimeNumber();
                    break;
                case 4:
                    Factorial();
                    break;
                case 5:
                    Fibonacci();
                    break;
                case 6:
                    ReverseNumber();
                    break;
                case 7:
                    Console.WriteLine("Exiting program...");
                    break;
                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }

        } while (choice != 7);
    }

    static void EvenOrOdd()
    {
        Console.Write("Enter a number: ");
        int n = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine(n % 2 == 0 ? "Even" : "Odd");
    }

    static void Palindrome()
    {
        Console.Write("Enter a number: ");
        int n = Convert.ToInt32(Console.ReadLine());
        int original = n, rev = 0;

        while (n > 0)
        {
            rev = rev * 10 + n % 10;
            n /= 10;
        }

        Console.WriteLine(original == rev ? "Palindrome" : "Not Palindrome");
    }

    static void PrimeNumber()
    {
        Console.Write("Enter a number: ");
        int n = Convert.ToInt32(Console.ReadLine());
        bool isPrime = true;

        if (n <= 1) isPrime = false;

        for (int i = 2; i <= Math.Sqrt(n); i++)
        {
            if (n % i == 0)
            {
                isPrime = false;
                break;
            }
        }

        Console.WriteLine(isPrime ? "Prime Number" : "Not Prime");
    }

    static void Factorial()
    {
        Console.Write("Enter a number: ");
        int n = Convert.ToInt32(Console.ReadLine());
        long fact = 1;

        for (int i = 1; i <= n; i++)
            fact *= i;

        Console.WriteLine("Factorial = " + fact);
    }

    static void Fibonacci()
    {
        Console.Write("Enter number of terms: ");
        int n = Convert.ToInt32(Console.ReadLine());

        int a = 0, b = 1, c;

        Console.Write("Fibonacci Series: ");
        for (int i = 1; i <= n; i++)
        {
            Console.Write(a + " ");
            c = a + b;
            a = b;
            b = c;
        }
        Console.WriteLine();
    }

    static void ReverseNumber()
    {
        Console.Write("Enter a number: ");
        int n = Convert.ToInt32(Console.ReadLine());
        int rev = 0;

        while (n > 0)
        {
            rev = rev * 10 + n % 10;
            n /= 10;
        }

        Console.WriteLine("Reversed Number = " + rev);
    }
}
