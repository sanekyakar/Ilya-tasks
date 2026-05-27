using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSTU
{
    // 17) Найти первое число, которое присутствует во всех трёх отсортированных по возрастанию массивах
    public static class Task17
    {
        // Возвращает первое общее число или null, если такового нет
        public static int? FindFirstCommon(int[] arr1, int[] arr2, int[] arr3)
        {
            if (arr1 == null || arr2 == null || arr3 == null)
                return null;
            if (arr1.Length == 0 || arr2.Length == 0 || arr3.Length == 0)
                return null;

            int i = 0, j = 0, k = 0;

            while (i < arr1.Length && j < arr2.Length && k < arr3.Length)
            {
                // Если все три равны – нашли
                if (arr1[i] == arr2[j] && arr2[j] == arr3[k])
                {
                    return arr1[i];
                }

                // Иначе сдвигаем указатель на наименьший элемент
                if (arr1[i] <= arr2[j] && arr1[i] <= arr3[k])
                    i++;
                else if (arr2[j] <= arr1[i] && arr2[j] <= arr3[k])
                    j++;
                else
                    k++;
            }

            return null; // общих элементов нет
        }
    }
}
