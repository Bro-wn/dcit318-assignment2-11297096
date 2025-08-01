using System;

namespace InheritanceApp
{
    class Animal
    {
        public virtual void MakeSound()
        {
            Console.WriteLine("Some generic sound");
        }
    }

    class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Bark");
        }
    }

    class Cat : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Meow");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            bool continueProgram = true;
            while (continueProgram)
            {
                Console.WriteLine("===== Animal Sound Simulator =====");
                Console.WriteLine("1. Generic Animal");
                Console.WriteLine("2. Dog");
                Console.WriteLine("3. Cat");
                Console.Write("\nSelect an animal (1-3): ");

                if (int.TryParse(Console.ReadLine(), out int choice))
                {
                    Animal animal = choice switch
                    {
                        1 => new Animal(),
                        2 => new Dog(),
                        3 => new Cat(),
                        _ => null
                    };

                    if (animal != null)
                    {
                        animal.MakeSound();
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

                Console.Write("\nDo you want to hear another animal sound? (y/n): ");
                continueProgram = Console.ReadLine()?.ToLower() == "y";
            }
            Console.WriteLine("Thank you for using the Animal Sound Simulator!");
        }
    }
}
