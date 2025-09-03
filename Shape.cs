using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Arv
{
    public class Shape
    {
        public float width;
        public float height;
        public Shape(float width, float height)
        {
            this.width = width;
            this.height = height;
        }

        public virtual float Area()
        {
            return 0;
        }

        public virtual float Circumference()
        {
            return 0;
        }
    }
}
