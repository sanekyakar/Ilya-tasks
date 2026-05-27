using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSTU
{
    // 2) Перевернуть цифры целого числа, сохранив знак
    public static class Task2
    {
        public static int ReverseDigits(int n)
        {
            int sign = n < 0 ? -1 : 1;
            int abs = System.Math.Abs(n);
            int rev = 0;
            while (abs > 0)
            {
                rev = rev * 10 + abs % 10;
                abs /= 10;
            }
            return sign * rev;
        }
    }
}
