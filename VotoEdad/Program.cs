using System;
namespace VotoEdad
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Inserte su Edad:");
            int edad = int.Parse(Console.ReadLine());

            if (edad >= 18)
            {
                Console.WriteLine("Usted puede votar");
            }
            else
            {
                Console.WriteLine("Usted no puede votar");
            }
            Console.ReadKey();
        }
    }
}