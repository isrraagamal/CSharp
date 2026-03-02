using System;

namespace CSharp.ControlFlow
{
    public class Switch
    {
        // Used when comparing one value with multiple options.
        // Cleaner alternative to many if-else statements.
        public static void Run()
        {
            // Task 1: Day of week
            Console.Write("Enter day number (1-7): ");
            int day = int.Parse(Console.ReadLine());

            switch (day)
            {
                case 1: Console.WriteLine("Sunday"); break;
                case 2: Console.WriteLine("Monday"); break;
                case 3: Console.WriteLine("Tuesday"); break;
                case 4: Console.WriteLine("Wednesday"); break;
                case 5: Console.WriteLine("Thursday"); break;
                case 6: Console.WriteLine("Friday"); break;
                case 7: Console.WriteLine("Saturday"); break;
                default: Console.WriteLine("Invalid day"); break;
            }

            // Task 2: Grade system
            Console.Write("\nEnter grade (A, B, C, D, F): ");
            string grade = Console.ReadLine().ToUpper();

            switch (grade)
            {
                case "A": Console.WriteLine("Excellent"); break;
                case "B": Console.WriteLine("Very Good"); break;
                case "C": Console.WriteLine("Good"); break;
                case "D": Console.WriteLine("Pass"); break;
                case "F": Console.WriteLine("Fail"); break;
                default: Console.WriteLine("Invalid grade"); break;
            }
        }
    }
}