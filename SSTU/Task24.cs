using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSTU
{
    // 24) Определить, является ли n членом последовательности Фибоначчи
    public static class Task24
    {
        public static bool IsFibonacci(int n)
        {
            if (n <= 0) return false;
            // Первые два числа 1, 1
            int a = 1, b = 1;
            while (a < n)
            {
                int temp = a + b;
                a = b;
                b = temp;
            }
            return a == n;
        }
    }
}
