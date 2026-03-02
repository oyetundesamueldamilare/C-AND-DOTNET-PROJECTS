namespace AbstractClass
{
  internal class Trapezoid : Shape
    {
           public double Base1 { get; set; }
            private double Base2 { get; set; }
            private double Height { get; set; }
              
            public Trapezoid(string name, double base1, double base2, double height)
            {
                Name = name;
                Base1 = base1;
                Base2 = base2;
                Height = height;
            }
    
            public override double Area()
            {
                return 0.5 * (Base1 + Base2) * Height;
        }
    }
}