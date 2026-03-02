using System;
using System.Collections.Generic;
using System.Text;

namespace AbstractClass
{
    internal abstract class Shape
    {
        internal string Name { get; set; }
        public abstract double Area();
        public virtual string Describe()
        {
            return $"This is a shape named {Name}.";
        }
    }
}
