using System.Diagnostics;

namespace Day2_Activity5_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
          
            double basePrice = 12.50;
            Console.Write("Enter your age: ");
            int age = int.Parse(Console.ReadLine());

            Console.Write("Are you a Student?(yes or no) : ");
            string Student = Console.ReadLine().ToLower();

            if(age<=12 || age >= 65)
            {
                double Price = basePrice-(basePrice * 0.5);
                Console.WriteLine("Final Price = " +Price);
            }
            else if (Student == "yes")
            {
                double Price = basePrice-(basePrice * 0.25);
                Console.WriteLine("Final Price = " + Price);
            }
            else //No discount
            { 
                Console.WriteLine("Final Price = " +basePrice);
            }
            Console.ReadKey();
        }
    }
}
