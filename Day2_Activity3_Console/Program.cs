using System.Runtime.Intrinsics.X86;

namespace Day2_Activity3_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the weight in kilograms: ");
            double weight= double.Parse(Console.ReadLine());

            Console.Write("Enter the height in meters: ");
            double height = double.Parse(Console.ReadLine());

            double BMI = weight / (height * height);
            Console.WriteLine("BMI = "  +BMI);

            if (BMI < 18.5) 
            {
                Console.WriteLine("Underweight");
            }
            else if (BMI >=18.5 && BMI <= 24.9)
            {
                Console.WriteLine("Normal weight");
            }else if (BMI >=25 && BMI <= 29.9)
            {
                Console.WriteLine("Overweight");
            }else if(BMI >= 30)
            {
                Console.WriteLine("obesity");
            }
            Console.ReadKey();
          
        }
    }
}
