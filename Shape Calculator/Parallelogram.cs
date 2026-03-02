using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Text;

namespace AbstractClass
{
    internal class Parallelogram : Shape
    {
        private double Base { get; set; }
        private double Height { get; set; }

        public Parallelogram(string name, double baseLength, double height)
        {
            Name = name;
            Base = baseLength;
            Height = height;
        }
        public override double Area()
        {
            return Base * Height;
        }
    }
}
