using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSTU
{

    // 15) Перемещение всех отрицательных элементов в начало массива без дополнительного массива
    //     и с сохранением взаимного порядка как отрицательных, так и положительных чисел.
    public static class Task15
    {
        // Модифицирует переданный массив "на месте"
        public static void MoveNegativesToFront(int[] arr)
        {
            if (arr == null || arr.Length == 0) return;

            // insertPos – индекс, куда будет вставлен следующий найденный отрицательный элемент
            int insertPos = 0;

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] < 0)
                {
                    // Сохраняем текущий отрицательный элемент
                    int temp = arr[i];
                    // Сдвигаем все элементы от insertPos до i-1 вправо на одну позицию
                    for (int j = i; j > insertPos; j--)
                    {
                        arr[j] = arr[j - 1];
                    }
                    // Помещаем отрицательный элемент на своё место в "отрицательной" зоне
                    arr[insertPos] = temp;
                    insertPos++;
                }
            }
        }
    }
}
