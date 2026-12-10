using System.Runtime.InteropServices;

namespace _02_HW
{
    internal class Program
    {
        static void Task1()
        {
            Console.WriteLine("It's easy to win forgiveness for being wrong;");
            Console.WriteLine("being right is what gets you into real trouble.");
            Console.WriteLine("Bjarne Stroustrup");
        }

        static void Task2()
        {
            Console.Write("Enter number: ");
            int number = int.Parse(Console.ReadLine()!);

            int sum = 0;
            int times = 1;
            int max = 0;
            int min = 9;
            while (number > 0)
            {
                int digit = number % 10;

                sum += digit;

                max = (digit > max) ? digit : max;
                min = (digit < min) ? digit : min;

                times = digit * times;

                number /= 10;
            }
            Console.WriteLine($"Sum is {sum}");
            Console.WriteLine($"Max is {max}");
            Console.WriteLine($"Min is {min}");
            Console.WriteLine($"Times is {times}");   
        }

        static void Task3()
        {
            Console.Write("Enter a number : ");
            int number = int.Parse(Console.ReadLine()!);
            int reverseNumber = 0;
            while (number > 0)
            {
                int digit = number % 10;
                reverseNumber = reverseNumber * 10 + digit;
                number /= 10;
            }
            Console.WriteLine($"Number reversed is {reverseNumber}");
        }
        static void Task4()
        {
            Console.Write("Enter 1 number : ");
            int number1 = int.Parse(Console.ReadLine()!);

            Console.Write("Enter 2 number : ");
            int number2 = int.Parse(Console.ReadLine()!);

            int digit1 = 0;
            int digit2 = 1;
            Console.Write("Digits are ");
            while(digit1 <= number2)
            {
                if (digit1 >= number1)
                {
                    Console.Write($"{digit1} ");
                }

                int sum = digit1 + digit2;
                digit1 = digit2;
                digit2 = sum;
            }
            Console.WriteLine();
        }

        static void Task5()
        {
            Console.Write("Enter 1 number : ");
            int A = int.Parse(Console.ReadLine()!);

            Console.Write("Enter 2 number : ");
            int B = int.Parse(Console.ReadLine()!);

            for (int i = A; i <= B; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    Console.Write($"{i} ");
                }
                Console.WriteLine();
            }
        }
        static void Task6()
        {
            Console.Write("Enter line length : ");
            int lenght = int.Parse(Console.ReadLine()!);

            Console.Write("Enter character : ");
            char character = char.Parse(Console.ReadLine()!);

            Console.Write("1 - Horizontal\n2 - Vertical\nEnter number : ");
            int choice = int.Parse(Console.ReadLine()!);

            switch (choice)
            {
                case 1:
                    for (int i = 0; i < lenght; i++)
                    {
                        Console.Write(character);
                    }
                    break;
                case 2:
                    for (int i = 0; i < lenght; i++)
                    {
                        Console.WriteLine(character);
                    }
                    break;
                default:
                    Console.WriteLine("No such choice.");
                    break;
            }
        }
        static void Main(string[] args)
        {
            Task1();
            Task2();
            Task3();
            Task4();
            Task5();
            Task6();
        }
    }
}
