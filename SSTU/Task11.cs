using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSTU
{
    // 11) Максимум массива без операторов цикла и goto (рекурсия)
    public static class Task11
    {
        public static int MaxRecursive(int[] arr)
        {
            if (arr == null || arr.Length == 0) throw new ArgumentException("Массив пуст");
            return MaxHelper(arr, arr.Length - 1);
        }

        private static int MaxHelper(int[] arr, int index)
        {
            if (index == 0) return arr[0];
            int prevMax = MaxHelper(arr, index - 1);
            return arr[index] > prevMax ? arr[index] : prevMax;
        }
    }
}
