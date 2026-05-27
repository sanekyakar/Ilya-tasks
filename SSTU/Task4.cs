using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSTU
{
    public static class Task4
    {
        // Прямоугольник: (x1,y1) – левый верхний, (x2,y2) – правый нижний
        public static double IntersectArea(
            (double x1, double y1, double x2, double y2) a,
            (double x1, double y1, double x2, double y2) b)
        {
            double xOverlap = Math.Max(0, Math.Min(a.x2, b.x2) - Math.Max(a.x1, b.x1));
            double yOverlap = Math.Max(0, Math.Min(a.y2, b.y2) - Math.Max(a.y1, b.y1));
            return xOverlap * yOverlap;
        }
    }
}
