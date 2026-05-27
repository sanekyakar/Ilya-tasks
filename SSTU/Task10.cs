using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSTU
{
    // 10) Распаковка строки, упакованной по правилу задачи 9
    public static class Task10
    {
        public static string Unpack(string packed)
        {
            if (string.IsNullOrEmpty(packed)) return packed;
            var sb = new StringBuilder();
            int i = 0;
            while (i < packed.Length)
            {
                if (packed[i] == '@')
                {
                    // читаем число и символ
                    i++; // перешагнули @
                    int numStart = i;
                    while (i < packed.Length && char.IsDigit(packed[i]))
                        i++;
                    int count = int.Parse(packed.Substring(numStart, i - numStart));
                    char ch = packed[i];
                    sb.Append(ch, count);
                    i++;
                }
                else
                {
                    sb.Append(packed[i]);
                    i++;
                }
            }
            return sb.ToString();
        }
    }
}
