using System;

namespace CSharp.ControlFlow
{
    public class IfElse
    {
        // Used when we need to check conditions.
        // If condition is true -> execute block.
        // Otherwise -> execute else block.
        public static void Run()
        {
            // Task 1: Check positive or negative
            Console.Write("Enter a number: ");
            int number = int.Parse(Console.ReadLine());

            if (number > 0)
                Console.WriteLine("Positive number");
            else if (number < 0)
                Console.WriteLine("Negative number");
            else
                Console.WriteLine("Zero");

            // Task 2: Nested if (age + permission)
            Console.Write("\nEnter your age: ");
            int age = int.Parse(Console.ReadLine());

            if (age >= 18)
            {
                Console.Write("Do you have permission? (yes/no): ");
                string permission = Console.ReadLine();

                if (permission.ToLower() == "yes")
                    Console.WriteLine("Access granted");
                else
                    Console.WriteLine("Access denied");
            }
            else
            {
                Console.WriteLine("You are too young");
            }

            // Task 3: Login simulation
            string username = "admin";
            string password = "1234";

            Console.Write("\nEnter username: ");
            string inputUser = Console.ReadLine();

            Console.Write("Enter password: ");
            string inputPass = Console.ReadLine();

            if (inputUser == username && inputPass == password)
                Console.WriteLine("Login successful");
            else
                Console.WriteLine("Invalid credentials");
        }
    }
}