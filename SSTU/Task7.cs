using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSTU
{
    // 7) Переставить символы: чем чаще встречается, тем левее.
    public static class Task7
    {
        public static string SortByFrequency(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;
            // считаем частоту и запоминаем индекс первого появления для стабильности
            var freq = new Dictionary<char, int>();
            var firstIndex = new Dictionary<char, int>();
            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];
                if (!freq.ContainsKey(c))
                {
                    freq[c] = 0;
                    firstIndex[c] = i;
                }
                freq[c]++;
            }

            // сортируем символы: сначала по убыванию частоты, затем по первому вхождению
            var sorted = input.OrderByDescending(c => freq[c])
                              .ThenBy(c => firstIndex[c])
                              .ToArray();
            return new string(sorted);
        }
    }
}
