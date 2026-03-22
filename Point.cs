using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormsLB6Point
{
    struct Point
    {
        public int X;
        public int Y;

        public void Move(int deltaX, int deltaY)
        {
            X += deltaX;
            Y += deltaY;
        }
        public string PrintCoordinates() {
            return $"Точка: {X}, {Y}";
        }

    }
}
