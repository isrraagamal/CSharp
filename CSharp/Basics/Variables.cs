using System;

namespace CSharp.Basics
{
    public class Variables
    {
        // A variable is a container in memory that stores data.
        // It can change during program execution.
        public static void Run()
        {
            // Task 1: Declare and print variables
            int age = 23;
            double salary = 5500.75;
            string name = "Israa";
            bool isDeveloper = true;

            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Age: {age}");
            Console.WriteLine($"Salary: {salary}");
            Console.WriteLine($"Is Developer: {isDeveloper}");

            // Task 2: Read input and store in variables
            Console.Write("\nEnter your name: ");
            string userName = Console.ReadLine();

            Console.Write("Enter your age: ");
            int userAge = int.Parse(Console.ReadLine());

            Console.WriteLine($"Hello {userName}, you are {userAge} years old.");

            // Task 3: Demonstrate var
            var number = 10;          // int
            var text = "Hello";       // string
            var flag = true;          // bool

            Console.WriteLine($"\nvar examples -> number: {number}, text: {text}, flag: {flag}");
        }
    }
}