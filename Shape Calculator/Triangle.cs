using System;
using System.Collections.Generic;
using System.Text;

namespace AbstractClass

{    internal class Triangle : Shape
    {
        private double BaseLength { get; set; }
        private double Height { get; set; }
        private double Side1 { get; set; }
        private double Side2 { get; set; }

              public Triangle(string name, double baseLength, double height)
        {
            BaseLength = baseLength;
            Height = height;
            Name = name;
        }

            public Triangle(string name, double baseLength, double side1, double side2)
        {
            BaseLength = baseLength;
            Side1 = side1;
            Side2 = side2;
            Name = name;
        }

        // Override Area from Shape
        public override double Area()
        {
                       if (Height > 0)
            {
                return 0.5 * BaseLength * Height;
            }
            else
            {
               
                double s = (Side1 + Side2 + BaseLength) / 2.0;
                return Math.Sqrt(s * (s - Side1) * (s - Side2) * (s - BaseLength));
            }
        }
    }
}

