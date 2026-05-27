using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSTU
{
    // 3) Количество инверсий (когда большее число левее меньшего)
    public static class Task3
    {
        public static int CountInversions(int[] arr)
        {
            int count = 0;
            for (int i = 0; i < arr.Length - 1; i++)
                for (int j = i + 1; j < arr.Length; j++)
                    if (arr[i] > arr[j])
                        count++;
            return count;
        }
    }
}
