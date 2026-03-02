using System;

namespace CSharp.Arrays
{
    public class ArrayReverse
    {
        // Reversing means changing order of elements.
        // First becomes last, last becomes first.
        public static void Run()
        {
            ReverseUsingNewArray();
            Console.WriteLine("\n========================\n");
            ReverseInPlace();
        }

        // ------------------------------------------------
        // Task 1:
        // Reverse array by creating a new array
        // ------------------------------------------------
        private static void ReverseUsingNewArray()
        {
            int[] original = { 1, 2, 3, 4, 5 };
            int[] reversed = new int[original.Length];

            for (int i = 0; i < original.Length; i++)
            {
                reversed[i] = original[original.Length - 1 - i];
            }

            Console.WriteLine("Reversed using new array:");
            foreach (int num in reversed)
                Console.Write(num + " ");
        }

        // ------------------------------------------------
        // Task 2:
        // Reverse array in-place (swap elements)
        // No extra array used
        // ------------------------------------------------
        private static void ReverseInPlace()
        {
            int[] numbers = { 10, 20, 30, 40, 50 };

            for (int i = 0; i < numbers.Length / 2; i++)
            {
                int temp = numbers[i];
                numbers[i] = numbers[numbers.Length - 1 - i];
                numbers[numbers.Length - 1 - i] = temp;
            }

            Console.WriteLine("\nReversed in-place:");
            foreach (int num in numbers)
                Console.Write(num + " ");
        }
    }
}