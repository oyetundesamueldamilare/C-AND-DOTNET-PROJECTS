using System;
using System.ComponentModel;

namespace AbstractClass
{
        internal class Program
    {
        static void Main(string[] args)
        {

            Triangle myTriangle = new Triangle("triangle", 10, 5);
            Square mySquare = new Square(4, "square");
            Trapezoid myTrapezoid = new Trapezoid("trapezoid", 5, 3, 4);
            Parallelogram parallelogram = new Parallelogram("parallelogram", 6, 4);
            Ellipse ellipse = new Ellipse("ellipse", 5, 3);

            var shape = new List <Shape>();

            shape.Add(mySquare);
            shape.Add(myTrapezoid);
            shape.Add(myTriangle);
            shape.Add(parallelogram);
            shape.Add(ellipse);


            //double ellipseArea = ellipse.Area();
            //Console.WriteLine($"The area of the triangle is: {area}");
            //Console.WriteLine(ellipse.Describe());         

            //mySquare.Add(shape);
            //myTrapezoid.Add(shape);
            //myTriangle.Add(shape);
            //parallelogram.Add(shape);
            //ellipse.Add(shape);

          

            foreach (Shape s in shape)
            {
                Console.WriteLine(s.Describe());
                Console.WriteLine($"the area of the shape is {s.Area()}");
            }

            double total = ShapeCalculator.TotalArea(shape);
            Console.WriteLine($"Total area: {total}");

            Console.ReadLine();
            }
    }
}