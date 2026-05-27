using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSTU
{
    // 6) Палиндром ли число n в системе счисления с основанием p
    public static class Task6
    {
        public static bool IsPalindromeInBase(int n, int p)
        {
            if (n < 0) return false;
            string s = "";
            int temp = n;
            do
            {
                s = (temp % p).ToString() + s;
                temp /= p;
            } while (temp > 0);

            for (int i = 0, j = s.Length - 1; i < j; i++, j--)
                if (s[i] != s[j]) return false;
            return true;
        }
    }
}
