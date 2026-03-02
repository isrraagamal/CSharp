using System;

namespace CSharp.Basics
{
    public class DataTypes
    {
        // Data types define what kind of data a variable can store.
        // Examples: integers, decimals, text, characters, and boolean values.

        // int -> whole numbers
        // double -> decimal numbers (high precision)
        // float -> decimal numbers (lower precision)
        // decimal -> financial calculations (high precision)
        // string -> sequence of characters (text)
        // char -> single character
        // bool -> true or false
        public static void Run()
        {
            // Task 1: Common data types
            int age = 20;
            double price = 99.99;
            float height = 1.75f;
            decimal salary = 5000.50m;
            char grade = 'A';
            string message = "Welcome";
            bool isActive = true;

            Console.WriteLine($"int: {age}");
            Console.WriteLine($"double: {price}");
            Console.WriteLine($"float: {height}");
            Console.WriteLine($"decimal: {salary}");
            Console.WriteLine($"char: {grade}");
            Console.WriteLine($"string: {message}");
            Console.WriteLine($"bool: {isActive}");

            // Task 2: Type ranges
            Console.WriteLine($"\nint Min: {int.MinValue}");
            Console.WriteLine($"int Max: {int.MaxValue}");

            Console.WriteLine($"\ndouble Min: {double.MinValue}");
            Console.WriteLine($"double Max: {double.MaxValue}");

            // Task 3: Type conversion
            string numberText = "100";
            int number = int.Parse(numberText); // string -> int

            int num = 50;
            string text = num.ToString(); // int -> string

            Console.WriteLine($"\nConverted int: {number}");
            Console.WriteLine($"Converted string: {text}");
        }
    }
}