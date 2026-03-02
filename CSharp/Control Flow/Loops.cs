using System;

namespace CSharp.Control_Flow
{
    public class Loops
    {
        // Loops repeat code instead of writing it multiple times.
        // They are useful for iteration and automation.

        // for loop:
        // Used when number of iterations is known.

        // foreach loop:
        // Used to iterate over collections (like arrays).

        // while loop:
        // Runs while a condition remains true.
        public static void Run()
        {
            ReverseArray();
            Console.WriteLine("\n========================\n");
            CalculateAverage(); 
            Console.WriteLine("\n========================\n");
            WhileLoopExample();
        }

        // -------------------------------------------------------
        // Task 1:
        // Create an application that:
        // - Takes dynamic array size from the user
        // - Fills the array with user input
        // - Reverses the array using a for loop
        // - Prints both original and reversed arrays
        // -------------------------------------------------------
        private static void ReverseArray()
        {
            Console.WriteLine("=== Array Reversal Application ===");

            // Ask user for array size
            Console.Write("Please enter the number of items: ");
            int arrSize = int.Parse(Console.ReadLine());

            // Validate that size is positive
            if (arrSize <= 0)
            {
                Console.WriteLine("Array size must be greater than zero.");
                return;
            }

            // Create original and reversed arrays
            int[] originalArray = new int[arrSize];
            int[] reversedArray = new int[arrSize];

            // Fill original array with user input
            for (int i = 0; i < arrSize; i++)
            {
                Console.Write($"Enter value #{i + 1}: ");
                originalArray[i] = int.Parse(Console.ReadLine());
            }

            // Reverse array using for loop 
            for (int i = 0; i < arrSize; i++)
            {
                reversedArray[i] = originalArray[arrSize - 1 - i];
            }

            // Display original array
            Console.WriteLine("\nOriginal Array:");
            foreach (int number in originalArray)
                Console.Write(number + " ");

            // Display reversed array
            Console.WriteLine("\nReversed Array:");
            foreach (int number in reversedArray)
                Console.Write(number + " ");
        }

        // -------------------------------------------------------
        // Task 2:
        // Create an application that:
        // - Takes dynamic array size from the user
        // - Fills the array with numbers
        // - Calculates total sum using foreach loop
        // - Calculates and prints the average
        // -------------------------------------------------------
        private static void CalculateAverage()
        {
            Console.WriteLine("=== Average Calculator Application ===");

            // Ask user for number of elements
            Console.Write("Please enter the number of items: ");
            int size = int.Parse(Console.ReadLine());

            int[] numbers = new int[size];

            // Fill array with user input
            for (int i = 0; i < size; i++)
            {
                Console.Write($"Enter value #{i + 1}: ");
                numbers[i] = int.Parse(Console.ReadLine());
            }

            int sum = 0;

            // Calculate total using foreach loop
            foreach (int number in numbers)
                sum += number;

            // Cast to double
            double average = (double)sum / size;


            Console.WriteLine("----------------------------------");
            Console.WriteLine($"Total Sum     : {sum}");
            Console.WriteLine($"Average Value : {average:F2}");
        }

        // -------------------------------------------------------
        // Task 3:
        // Create an application that:
        // - Uses while loop to read numbers from user
        // - Continues until user enters 0
        // - Calculates total sum of entered numbers (excluding 0)
        // - Displays the final sum
        // -------------------------------------------------------
        private static void WhileLoopExample()
        {
            Console.WriteLine("=== While Loop Example ===");

            int sum = 0;
            int number;

            // Runs until user enters 0.
            while (true)
            {
                Console.Write("Enter a number (0 to stop): ");
                number = int.Parse(Console.ReadLine());

                if (number == 0)
                    break; // Exit Loop

                sum += number;
            }

            Console.WriteLine($"Total Sum: {sum}");
        }
    }
}