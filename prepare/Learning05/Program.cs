using System;
using System.Collections.Generic;

public class Program
{
    public static void Main(string[] args)
    {
        // Create the shapes
        Square square = new Square("Blue", 5);

        Rectangle rectangle = new Rectangle("Red", 7, 4);

        Circle circle = new Circle("Green", 3);

        // Test the Square
        Console.WriteLine("SQUARE TEST");
        Console.WriteLine($"Color: {square.GetColor()}");
        Console.WriteLine($"Area: {square.GetArea():F2}");

        // Test the Rectangle
        Console.WriteLine("\nRECTANGLE TEST");
        Console.WriteLine($"Color: {rectangle.GetColor()}");
        Console.WriteLine($"Area: {rectangle.GetArea():F2}");

        // Test the Circle
        Console.WriteLine("\nCIRCLE TEST");
        Console.WriteLine($"Color: {circle.GetColor()}");
        Console.WriteLine($"Area: {circle.GetArea():F2}");

        // Create a list of shapes
        List<Shape> shapes = new List<Shape>();

        // Add the shapes to the list
        shapes.Add(square);
        shapes.Add(rectangle);
        shapes.Add(circle);

        // Demonstrate polymorphism
        Console.WriteLine("\nALL SHAPES");

        foreach (Shape shape in shapes)
        {
            string color = shape.GetColor();
            double area = shape.GetArea();

            Console.WriteLine($"Color: {color}, Area: {area:F2}");
        }
    }
}