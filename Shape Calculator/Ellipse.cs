using System;
using System.Collections.Generic;
using System.Text;

namespace AbstractClass
{
   internal class Ellipse : Shape
    {
        private double MajorAxis { get; set; }
        private double MinorAxis { get; set; }
        public Ellipse(string name, double majorAxis, double minorAxis)
        {
            Name = name;
            MajorAxis = majorAxis;
            MinorAxis = minorAxis;
        }
        public override double Area()
        {
            return Math.PI * (MajorAxis / 2) * (MinorAxis / 2);
        }
    }
}
