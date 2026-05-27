using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSTU
{
    // 9) Упаковка строки: группы одинаковых символов VVVVV => @5V
    public static class Task9
    {
        public static string Pack(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;
            var sb = new StringBuilder();
            int count = 1;
            char prev = input[0];

            for (int i = 1; i < input.Length; i++)
            {
                if (input[i] == prev)
                    count++;
                else
                {
                    AppendGroup(sb, prev, count);
                    prev = input[i];
                    count = 1;
                }
            }
            AppendGroup(sb, prev, count);
            return sb.ToString();
        }

        private static void AppendGroup(StringBuilder sb, char ch, int cnt)
        {
            if (cnt > 1)
                sb.Append($"@{cnt}{ch}");
            else
                sb.Append(ch);
        }
    }
}
