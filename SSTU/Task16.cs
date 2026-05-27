using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSTU
{
    // 16) Лежит ли точка (x,y) внутри треугольника с вершинами (x1,y1), (x2,y2), (x3,y3)
    public static class Task16
    {
        // Возвращает true, если точка внутри (или на границе, с учётом погрешности)
        public static bool PointInTriangle(
            double x1, double y1,
            double x2, double y2,
            double x3, double y3,
            double x, double y)
        {
            // Вычисляем площадь треугольника по координатам (удвоенную)
            double area2 = Math.Abs((x2 - x1) * (y3 - y1) - (x3 - x1) * (y2 - y1));

            // Площади треугольников, образованных точкой и каждой парой вершин
            double a1 = Math.Abs((x2 - x) * (y3 - y) - (x3 - x) * (y2 - y));
            double a2 = Math.Abs((x1 - x) * (y3 - y) - (x3 - x) * (y1 - y));
            double a3 = Math.Abs((x1 - x) * (y2 - y) - (x2 - x) * (y1 - y));

            // Точка внутри, если сумма площадей трёх треугольников равна общей площади
            // (сравниваем с небольшой погрешностью для чисел с плавающей точкой)
            return Math.Abs(area2 - (a1 + a2 + a3)) < 1e-9;
        }
    }
}
