using System;
using System.Collections;
namespace Activity10_1
    {
        class Program
        {
            static void Main(string[] args)
            {
                Random rnd = new Random();

               
                int n1 = ReadNumber("Enter first number: ");
                int n2 = ReadNumber("Enter second number: ");
                while (n2 == n1)
                {
                    Console.WriteLine("The numbers must be different. Try again.");
                    n2 = ReadNumber("Enter second number: ");
                }
                HashSet<int> setA = new HashSet<int>();
                HashSet<int> setB = new HashSet<int>();

                for (int i = 0; i < n1; i++)
                {
                    setA.Add(rnd.Next(0, 10));  
                }
                for (int i = 0; i < n2; i++)
                {
                    setB.Add(rnd.Next(0, 10));  
                }
                Console.WriteLine();
                Console.WriteLine("Set A: " + Format(setA));
                Console.WriteLine("Set B: " + Format(setB));
                int choice = 0;
                do
                {
                    Console.WriteLine();
                    Console.WriteLine("--CHOOSE OPERATION--");
                    Console.WriteLine("[1] Union");
                    Console.WriteLine("[2] Intersection");
                    Console.WriteLine("[3] Difference");
                    Console.WriteLine("[4] Symmetric Difference");
                    Console.WriteLine("[5] Exit");
                    choice = ReadNumber("Enter your choice: ");
                    Console.WriteLine();

                    HashSet<int> result;

                    switch (choice)
                    {
                        case 1:
                            result = new HashSet<int>(setA);
                            result.UnionWith(setB);
                            Console.WriteLine("A U B = " + Format(result));
                            break;

                        case 2: 
                            result = new HashSet<int>(setA);
                            result.IntersectWith(setB);
                            Console.WriteLine("A n B = " + Format(result));
                            break;

                        case 3: 
                            result = new HashSet<int>(setA);
                            result.ExceptWith(setB);
                            Console.WriteLine("A - B = " + Format(result));

                            result = new HashSet<int>(setB);
                            result.ExceptWith(setA);
                            Console.WriteLine("B - A = " + Format(result));
                            break;

                        case 4: 
                            result = new HashSet<int>(setA);
                            result.SymmetricExceptWith(setB);
                            Console.WriteLine("A (symmetric difference) B = " + Format(result));
                            break;

                        case 5:
                            Console.WriteLine("Program ended. Goodbye!");
                            break;

                        default:
                            Console.WriteLine("Invalid choice. Please enter 1 to 5.");
                            break;
                    }
                } while (choice != 5);

                Console.ReadKey();
            }

            static int ReadNumber(string prompt)
            {
                int value;
                Console.Write(prompt);
                while (!int.TryParse(Console.ReadLine(), out value) || value < 1)
                {
                    Console.Write("Invalid input. " + prompt);
                }
                return value;
            }
            static string Format(HashSet<int> set)
            {
                List<int> items = new List<int>(set);
                items.Sort();
                return "{" + string.Join(", ", items) + "}";
            }
        }
    }