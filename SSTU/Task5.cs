using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSTU
{
    // 5) Есть ли в p-ичной записи числа n две одинаковые цифры (p <= 9)
    public static class Task5
    {
        public static bool HasSameDigit(int n, int p)
        {
            if (n < 0) n = -n;
            bool[] seen = new bool[p]; // все цифры от 0 до p-1
            while (n > 0)
            {
                int digit = n % p;
                if (seen[digit]) return true;
                seen[digit] = true;
                n /= p;
            }
            return false;
        }
    }
}
