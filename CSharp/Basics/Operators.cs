using System;

namespace CSharp.Basics
{
    public class Operators
    {
        // Operators perform operations on data.
        // They can be arithmetic, comparison, or logical.

        // Arithmetic Operators:
        // Used for mathematical calculations (+, -, *, /, %).

        // Comparison Operators:
        // Compare values and return true or false (>, <, ==, !=).

        // Logical Operators:
        // Combine conditions (&&, ||, !).
        // AND (&&) -> both conditions must be true
        // OR (||) -> at least one condition must be true
        // NOT (!) -> reverses true/false
        public static void Run()
        {
            // Task 1: Arithmetic operators
            int a = 10, b = 3;

            Console.WriteLine($"Addition: {a + b}");
            Console.WriteLine($"Subtraction: {a - b}");
            Console.WriteLine($"Multiplication: {a * b}");
            Console.WriteLine($"Division: {a / b}");
            Console.WriteLine($"Modulus: {a % b}");

            // Task 2: Comparison operators
            Console.WriteLine($"\nIs a greater than b? {a > b}");
            Console.WriteLine($"Is a equal to b? {a == b}");
            Console.WriteLine($"Is a not equal to b? {a != b}");

            // Task 3: Logical operators
            bool isAdult = true;
            bool hasID = false;

            bool canEnter = isAdult && hasID;
            bool canEnterWithCondition = isAdult || hasID;
            bool opposite = !isAdult;

            Console.WriteLine($"\nCan enter (AND): {canEnter}");
            Console.WriteLine($"Can enter (OR): {canEnterWithCondition}");
            Console.WriteLine($"Opposite of isAdult: {opposite}");
        }
    }
}