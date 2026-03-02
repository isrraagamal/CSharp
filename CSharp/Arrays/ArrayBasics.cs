using System;

namespace CSharp.Arrays
{
    public class ArrayBasics
    {
        // An array is a collection of elements of the same data type.
        // It allows storing multiple values in a single variable.

        // Array Indexing:
        // Arrays are zero-based.
        // First element index = 0, last = length - 1.
        public static void Run()
        {
            FixedArrayExample();
            Console.WriteLine("\n========================\n");
            DynamicArrayExample();
        }

        // --------------------------------------------
        // Task 1:
        // Declare a fixed array and print its elements
        // using both for and foreach loops
        // --------------------------------------------
        private static void FixedArrayExample()
        {
            int[] numbers = { 10, 20, 30, 40, 50 };

            Console.WriteLine("Using for loop:");
            for (int i = 0; i < numbers.Length; i++)
                Console.Write(numbers[i] + " ");

            Console.WriteLine("\nUsing foreach loop:");
            foreach (int number in numbers)
                Console.Write(number + " ");
        }

        // --------------------------------------------
        // Task 2–4:
        // - Take dynamic array input
        // - Calculate sum
        // - Find max and min values
        // --------------------------------------------
        private static void DynamicArrayExample()
        {
            Console.Write("\nEnter number of elements: ");
            int size = int.Parse(Console.ReadLine());

            int[] numbers = new int[size];

            for (int i = 0; i < size; i++)
            {
                Console.Write($"Enter value #{i + 1}: ");
                numbers[i] = int.Parse(Console.ReadLine());
            }

            int sum = 0;
            int max = numbers[0];
            int min = numbers[0];

            foreach (int num in numbers)
            {
                sum += num;

                if (num > max)
                    max = num;

                if (num < min)
                    min = num;
            }

            Console.WriteLine($"Sum: {sum}");
            Console.WriteLine($"Max: {max}");
            Console.WriteLine($"Min: {min}");
        }
    }
}