using System;

namespace InterfaceApp
{
    interface IMovable
    {
        void Move();
    }

    class Car : IMovable
    {
        public void Move()
        {
            Console.WriteLine("Car is moving");
        }
    }

    class Bicycle : IMovable
    {
        public void Move()
        {
            Console.WriteLine("Bicycle is moving");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            bool continueProgram = true;
            while (continueProgram)
            {
                Console.WriteLine("===== Vehicle Movement Simulator =====");
                Console.WriteLine("1. Move Car");
                Console.WriteLine("2. Move Bicycle");
                Console.Write("\nSelect a vehicle (1-2): ");

                if (int.TryParse(Console.ReadLine(), out int choice))
                {
                    IMovable vehicle = choice switch
                    {
                        1 => new Car(),
                        2 => new Bicycle(),
                        _ => null
                    };

                    if (vehicle != null)
                    {
                        vehicle.Move();
                    }
                    else
                    {
                        Console.WriteLine("Invalid choice!");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                }

                Console.Write("\nDo you want to move another vehicle? (y/n): ");
                continueProgram = Console.ReadLine()?.ToLower() == "y";
            }
            Console.WriteLine("Thank you for using the Vehicle Movement Simulator!");
        }
    }
}
