using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreetingApp
{
    class GreetingProgram
    {
        static void Main(string[] args)
        {
            string name;
            int numberOfCourses;
            double bookPrice;

            Console.Write("Enter your name: ");
            name = Console.ReadLine();

            Console.Write("Enter the total number of your enrolled courses: ");
            numberOfCourses = int.Parse(Console.ReadLine());

            Console.Write("Enter the price of your favorite book: ");
            bookPrice = double.Parse(Console.ReadLine());

            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Total enrolled courses: {numberOfCourses}");
            Console.WriteLine($"Price of my favorite book: {bookPrice}");

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey(true);
        }
    }
}