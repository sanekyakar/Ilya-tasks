using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSTU
{
    // 25) Многочлен с целыми коэффициентами
    public class Polynomial
    {
        // Коэффициенты, начиная со свободного члена
        private int[] coeffs;

        public Polynomial(int[] coefficients)
        {
            // Убираем старшие нулевые коэффициенты для канонического представления
            int lastNonZero = coefficients.Length - 1;
            while (lastNonZero >= 0 && coefficients[lastNonZero] == 0)
                lastNonZero--;
            if (lastNonZero < 0)
                coeffs = new int[] { 0 };
            else
            {
                coeffs = new int[lastNonZero + 1];
                Array.Copy(coefficients, coeffs, lastNonZero + 1);
            }
        }

        // Степень многочлена
        public int Degree => coeffs.Length - 1;

        // Индексатор для доступа к коэффициентам (только чтение)
        public int this[int i] => i < coeffs.Length ? coeffs[i] : 0;

        // Сложение двух многочленов
        public static Polynomial Add(Polynomial a, Polynomial b)
        {
            int maxDeg = Math.Max(a.Degree, b.Degree);
            int[] result = new int[maxDeg + 1];
            for (int i = 0; i <= maxDeg; i++)
                result[i] = a[i] + b[i];
            return new Polynomial(result);
        }

        // Умножение двух многочленов
        public static Polynomial Multiply(Polynomial a, Polynomial b)
        {
            int newDeg = a.Degree + b.Degree;
            int[] result = new int[newDeg + 1];
            for (int i = 0; i <= a.Degree; i++)
                for (int j = 0; j <= b.Degree; j++)
                    result[i + j] += a[i] * b[j];
            return new Polynomial(result);
        }

        // Строковое представление
        public override string ToString()
        {
            if (coeffs.Length == 1 && coeffs[0] == 0) return "0";
            StringBuilder sb = new StringBuilder();
            for (int i = coeffs.Length - 1; i >= 0; i--)
            {
                int c = coeffs[i];
                if (c == 0) continue;

                if (sb.Length > 0 && c > 0) sb.Append('+');

                if (i == 0)
                    sb.Append(c);
                else
                {
                    if (c == -1) sb.Append('-');
                    else if (c != 1) sb.Append(c);

                    sb.Append('x');
                    if (i > 1) sb.Append('^').Append(i);
                }
            }
            return sb.ToString();
        }
    }
}
