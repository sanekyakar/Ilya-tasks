using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSTU
{
    // 12) Функция map без циклов: применяет переданную функцию ко всем элементам
    public static class Task12
    {
        public static int[] Map(int[] arr, Func<int, int> func)
        {
            if (arr == null) return null;
            int[] result = new int[arr.Length];
            MapRecursive(arr, func, result, 0);
            return result;
        }

        private static void MapRecursive(int[] src, Func<int, int> f, int[] dst, int i)
        {
            if (i >= src.Length) return;
            dst[i] = f(src[i]);
            MapRecursive(src, f, dst, i + 1);
        }
    }
}
