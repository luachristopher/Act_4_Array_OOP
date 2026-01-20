using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//ACTIVITY 4:  2D Array of Objects
namespace Array_OOP
{
    class Program
    {
        static void Main(string[] args)
        {
            // 2D array of base class (polymorphism)
            Countries[,] countries = new Countries[6, 1];

            Console.WriteLine("=== Array Sorting Program ===");

            // Predefined data using derived class
            countries[0, 0] = new Size("America", "Los Angeles", "Dollar", "331 million");
            countries[1, 0] = new Size("Japan", "Tokyo", "Yen", "125 million");
            countries[2, 0] = new Size("Philippines", "Manila", "Peso", "113 million");
            countries[3, 0] = new Size("France", "Paris", "Euro", "67 million");
            countries[4, 0] = new Size("Canada", "Toronto", "Dollar", "38 million");
            countries[5, 0] = new Size("Australia", "Sydney", "Dollar", "26 million");

            // INPUT ONLY FOR SORT ORDER
            char choice;
            do
            {
                Console.Write("\nChoose sorting order (A = Ascending, D = Descending): ");
                choice = char.ToUpper(Console.ReadKey().KeyChar);
                Console.WriteLine();

                if (choice != 'A' && choice != 'D')
                    Console.WriteLine("Invalid choice. Please enter A or D.");
            } while (choice != 'A' && choice != 'D');

            // Convert array to list for sorting
            List<Countries> list = new List<Countries>();
            for (int i = 0; i < countries.GetLength(0); i++)
            {
                list.Add(countries[i, 0]);
            }

            // Sort by Country Name
            list.Sort((a, b) => string.Compare(a.CountryName, b.CountryName));

            if (choice == 'D')
                list.Reverse();

            // Copy back to 2D array
            for (int i = 0; i < list.Count; i++)
            {
                countries[i, 0] = list[i];
            }

            // Display (polymorphism in action)
            Console.WriteLine("\n=== Sorted List of Countries ===");
            for (int i = 0; i < countries.GetLength(0); i++)
            {
                Console.Write($"[{i + 1}] ");
                countries[i, 0].DisplayCountries();
            }

            Console.WriteLine("\nPress any key to exit.");
            Console.ReadKey();
        }
    }
}