using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Arv
{
    public class Triangle : Shape
    {
        public Triangle(float width, float height) : base(width, height)
        {
            this.width = width;
            this.height = height;
        }

        public override float Area()
        {
            return (width * height) / 2;
        }
        public override float Circumference()
        {
            return width + height + (float)Math.Sqrt((width * width) + (height * height));
        }
    }
}
