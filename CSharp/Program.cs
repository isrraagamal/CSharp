using System;
using CSharp.ControlFlow;
using CSharp.Basics;
using CSharp.Methods;
using CSharp.Control_Flow;

namespace CSharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n=== C# Menu ===");
                Console.WriteLine("1 - Variables");
                Console.WriteLine("2 - Data Types");
                Console.WriteLine("3 - Operators");
                Console.WriteLine("4 - If-Else");
                Console.WriteLine("5 - Switch");
                Console.WriteLine("6 - Loops");
                Console.WriteLine("7 - Methods");
                Console.WriteLine("0 - Exit");
                Console.Write("Choose option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Variables.Run();
                        break;

                    case "2":
                        DataTypes.Run();
                        break;

                    case "3":
                        Operators.Run();
                        break;

                    case "4":
                        IfElse.Run();
                        break;

                    case "5":
                        Switch.Run();
                        break;

                    case "6":
                        Loops.Run();
                        break;

                    case "7":
                        MethodExamples.Run();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid option, try again.");
                        break;
                }
            }
        }
    }
}