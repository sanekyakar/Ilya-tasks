using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSTU
{
    // 20) Найти три минимальных числа в массиве (без использования полной сортировки)
    public static class Task20
    {
        // Возвращает массив из трёх наименьших значений (не обязательно в порядке возрастания)
        public static int[] FindThreeMinimums(int[] arr)
        {
            if (arr == null || arr.Length < 3)
                throw new ArgumentException("Массив должен содержать минимум 3 элемента");

            // Инициализируем три переменные максимальными значениями
            int min1 = int.MaxValue, min2 = int.MaxValue, min3 = int.MaxValue;

            foreach (int val in arr)
            {
                if (val < min1)
                {
                    // Сдвигаем все минимумы вниз
                    min3 = min2;
                    min2 = min1;
                    min1 = val;
                }
                else if (val < min2)
                {
                    min3 = min2;
                    min2 = val;
                }
                else if (val < min3)
                {
                    min3 = val;
                }
            }

            return new int[] { min1, min2, min3 };
        }
    }
}
