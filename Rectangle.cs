using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Arv
{
    public class Rectangle: Shape
    {
        public Rectangle(float width, float height): base(width, height)
        {
            this.width = width;
            this.height = height;
        }

        public override float Area()
        {
            return width * height;
        }
        public override float Circumference()
        {
            return 2 * (width + height);
        }
    }
}
