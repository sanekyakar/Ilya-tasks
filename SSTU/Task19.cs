using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSTU
{
    // 19) Построение всех непустых подмножеств элементов целого массива
    public static class Task19
    {
        // Возвращает список массивов – непустых подмножеств (каждое как новый массив)
        public static List<int[]> GenerateNonEmptySubsets(int[] array)
        {
            var result = new List<int[]>();
            if (array == null || array.Length == 0)
                return result;

            int n = array.Length;
            // Всего 2^n - 1 непустых подмножеств
            for (int mask = 1; mask < (1 << n); mask++)
            {
                // Считаем количество единичных бит, чтобы создать массив нужного размера
                int bits = CountBits(mask);
                int[] subset = new int[bits];
                int idx = 0;
                for (int i = 0; i < n; i++)
                {
                    if ((mask & (1 << i)) != 0)
                    {
                        subset[idx++] = array[i];
                    }
                }
                result.Add(subset);
            }

            return result;
        }

        // Вспомогательный метод: количество установленных бит в числе
        private static int CountBits(int num)
        {
            int count = 0;
            while (num != 0)
            {
                count += num & 1;
                num >>= 1;
            }
            return count;
        }
    }
}
