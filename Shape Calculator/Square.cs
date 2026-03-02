using System;
using System.Collections.Generic;
using System.Text;

namespace AbstractClass
{
   internal class Square : Shape
    {
        public int Side { get; set; }

        public Square(int side, string name)
        {
            Side = side;
            Name = name;
        }

        public override double Area()
        {
            return Side * Side;
        }
    }
}
