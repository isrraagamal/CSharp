using System;

namespace CSharp.Methods
{
    public class MethodExamples
    {
        // Methods are reusable blocks of code.
        // They help structure programs and avoid repetition.

        // Method with no return:
        // Performs an action (e.g., printing a message).

        // Method with return:
        // Returns a value (e.g., sum of numbers).

        // Parameters:
        // Data passed to methods to make them flexible.
        public static void Run()
        {
            Greet("Israa");
            Console.WriteLine($"Sum: {Add(5, 10)}");
            Console.WriteLine($"Max: {GetMax(7, 3)}");
        }

        // Task 1: Simple method
        static void Greet(string name)
        {
            Console.WriteLine($"Hello {name}");
        }

        // Task 2: Method with return (addition)
        static int Add(int a, int b)
        {
            return a + b;
        }

        // Task 3: Return max value
        static int GetMax(int a, int b)
        {
            return (a > b) ? a : b;
        }
    }
}