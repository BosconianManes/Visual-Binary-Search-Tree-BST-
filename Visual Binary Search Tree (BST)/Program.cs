using System;

namespace BST_Project
{
    class Program
    {
        static void Main()
        {
            BinarySearchTree bst = new BinarySearchTree();
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("=== BINARY SEARCH TREE MENU ===");
                Console.WriteLine("[1] Insert");
                Console.WriteLine("[2] Search");
                Console.WriteLine("[3] Delete");
                Console.WriteLine("[4] Display");
                Console.WriteLine("[5] Exit");
                Console.Write("\nSelect option: ");

                string choice = Console.ReadLine();
                Console.Clear();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter number to insert: ");
                        string input = Console.ReadLine();
                        if (int.TryParse(input, out int val))
                        {
                            if (bst.Contains(val))
                            {
                                Console.WriteLine("Duplicate value. Already exists.");
                            }
                            else
                            {
                                bst.Insert(val);
                                Console.WriteLine($"Inserted {val} successfully.");

                                if (bst.IsUnbalanced())
                                {
                                    Console.ForegroundColor = ConsoleColor.Yellow;
                                    Console.WriteLine("\n⚠ Warning: Tree is becoming unbalanced (too skewed).");
                                    Console.WriteLine("Tip: Insert values in mixed order for a better shape.");
                                    Console.ResetColor();
                                }
                            }
                        }
                        else Console.WriteLine("Invalid input. Please enter a number.");
                        Console.ReadKey();
                        break;

                    case "2":
                        Console.Write("Enter number to search: ");
                        if (int.TryParse(Console.ReadLine(), out int sVal))
                            bst.Search(sVal);
                        else
                            Console.WriteLine("Invalid number.");
                        Console.ReadKey();
                        break;

                    case "3":
                        Console.Write("Enter number to delete: ");
                        if (int.TryParse(Console.ReadLine(), out int dVal))
                        {
                            bst.Delete(dVal);
                            Console.WriteLine($"Deleted {dVal} (if it existed).");
                        }
                        else
                            Console.WriteLine("Invalid number.");
                        Console.ReadKey();
                        break;

                    case "4":
                        bst.Display();
                        break;

                    case "5":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid option. Try again.");
                        Console.ReadKey();
                        break;
                }
            }

            Console.WriteLine("\nExiting program...");
        }
    }
}
