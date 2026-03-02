using System;
using System.Collections.Generic;

namespace AbstractClass
{
    internal static class ShapeCalculator
    {

        public static double TotalArea(List<Shape> shape)
        {
            double totalArea = 0;

            foreach (var item in shape)
            {
                totalArea += item.Area();
            }

            return totalArea;
        }
    }
}
