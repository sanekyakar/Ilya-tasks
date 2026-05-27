using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSTU
{
    /// 1) Самая длинная последовательность чисел одного знака
    public static class Task1
    {
        public static int[] FindLongest(int[] arr)
        {
            if (arr == null || arr.Length == 0) return new int[0];
            int bestStart = 0, bestLen = 1;
            int curStart = 0, curLen = 1;

            for (int i = 1; i < arr.Length; i++)
            {
                // Оба >=0 или оба <0 => одинаковый знак (ноль считаем положительным)
                bool sameSign = (arr[i] >= 0 && arr[i - 1] >= 0) || (arr[i] < 0 && arr[i - 1] < 0);
                if (sameSign)
                    curLen++;
                else
                {
                    curStart = i;
                    curLen = 1;
                }

                if (curLen > bestLen)
                {
                    bestLen = curLen;
                    bestStart = curStart;
                }
            }

            int[] result = new int[bestLen];
            Array.Copy(arr, bestStart, result, 0, bestLen);
            return result;
        }
    }
}

