using System;

class Program
{
    static void Main(string[] args)
    {
        List<Shape> shapes = new List<Shape>();

        Square shape1 = new Square(5, "Blue");
        shapes.Add(shape1);

        Rectangle shape2 = new Rectangle(4, 10, "Yellow");
        shapes.Add(shape2);

        Circle shape3 = new Circle(8.5, "Red");
        shapes.Add(shape3);

        foreach (Shape shape in shapes)
        {
            Console.WriteLine($"The shape that's color {shape.GetColor()} has an area of {shape.GetArea():F2}");
        }
    }
}