using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Voter_Eligibility_and_Categorization
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] names = new string[10];
            int[] ages = new int[10];

            Console.WriteLine("Enter the names and ages of 10 citizens:");
            for (int i = 0; i < names.Length; i++)
            {
                Console.Write($"Citizen {i + 1} Name: ");
                names[i] = Console.ReadLine();

                // Validate age input
                int age;
                while (true)
                {
                    Console.Write($"Citizen {i + 1} Age: ");
                    if (int.TryParse(Console.ReadLine(), out age) && age >= 0 && age <= 120)
                    {
                        ages[i] = age;
                        break; // Exit loop if valid age
                    }
                    else
                    {
                        Console.WriteLine("Invalid age. Please enter an age between 0 and 120.");
                    }
                }
            }
            
            Console.WriteLine("\nVoting Eligibility Results:");
            
            for (int i = 0; i < names.Length; i++)
            {
                string category;

                if (ages[i] < 18)
                {
                    category = "Not eligible to vote";
                }
                else if (ages[i] <= 30)
                {
                    category = "Young Voter";
                }
                else if (ages[i] <= 59)
                {
                    category = "Mid-age Voter";
                }
                else
                {
                    category = "Senior Voter";
                }

                Console.WriteLine($"Name: {names[i]}, Age: {ages[i]}, Category: {category}");
            }
        }
    }
}
