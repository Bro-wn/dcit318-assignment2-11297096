using System;

namespace AbstractShapeApp
{
    abstract class Shape
    {
        public abstract double GetArea();
    }

    class Circle : Shape
    {
        public double Radius { get; set; }

        public Circle(double radius)
        {
            Radius = radius;
        }

        public override double GetArea()
        {
            return Math.PI * Radius * Radius;
        }
    }

    class Rectangle : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public override double GetArea()
        {
            return Width * Height;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            bool continueProgram = true;
            while (continueProgram)
            {
                Console.WriteLine("===== Shape Area Calculator =====");
                Console.WriteLine("1. Circle");
                Console.WriteLine("2. Rectangle");
                Console.Write("\nSelect a shape (1-2): ");

                if (int.TryParse(Console.ReadLine(), out int choice))
                {
                    Shape shape = null;
                    switch (choice)
                    {
                        case 1:
                            Console.Write("Enter radius: ");
                            if (double.TryParse(Console.ReadLine(), out double radius))
                                shape = new Circle(radius);
                            break;
                        case 2:
                            Console.Write("Enter width: ");
                            if (double.TryParse(Console.ReadLine(), out double width))
                            {
                                Console.Write("Enter height: ");
                                if (double.TryParse(Console.ReadLine(), out double height))
                                    shape = new Rectangle(width, height);
                            }
                            break;
                    }

                    if (shape != null)
                        Console.WriteLine($"Area: {shape.GetArea():F2}");
                    else
                        Console.WriteLine("Invalid input!");
                }
                else
                {
                    Console.WriteLine("Invalid choice!");
                }

                Console.Write("\nDo you want to calculate another shape's area? (y/n): ");
                continueProgram = Console.ReadLine()?.ToLower() == "y";
            }
            Console.WriteLine("Thank you for using the Shape Area Calculator!");
        }
    }
}
