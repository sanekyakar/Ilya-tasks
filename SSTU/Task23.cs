using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace SSTU
{
    // 23) Подсчёт натуральных n < 1000, для которых (2^n - n) делится на 7
    public static class Task23
    {
        public static int CountDivisibleBy7()
        {
            int count = 0;
            // n от 1 до 999 включительно
            for (int n = 1; n < 1000; n++)
            {
                // Для демонстрации используем BigInteger, хотя эффективнее вычислять 2^n mod 7 по периоду
                BigInteger power = BigInteger.Pow(2, n);
                if ((power - n) % 7 == 0)
                    count++;
            }
            return count;
        }
    }
}
