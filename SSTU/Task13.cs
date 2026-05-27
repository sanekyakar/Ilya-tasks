using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSTU
{
    // 13) Рекурсивное вычисление синуса через ряд Тейлора с точностью eps
    public static class Task13
    {
        public static double Sin(double x, double eps)
        {
            // Приводим x к диапазону [-π, π] для улучшения сходимости
            x = x % (2 * Math.PI);
            return SinRecursive(x, x, 1, eps, x);
        }

        // currentTerm – текущий член ряда, n – номер (начиная с 1 для x), сумма
        private static double SinRecursive(double x, double term, int n, double eps, double sum)
        {
            if (Math.Abs(term) < eps) return sum;
            // следующий член: term * (-x*x) / ((2n)*(2n+1))
            double nextTerm = -term * x * x / ((2 * n) * (2 * n + 1));
            return SinRecursive(x, nextTerm, n + 1, eps, sum + nextTerm);
        }
    }
}
