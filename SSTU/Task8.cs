using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSTU
{
    // 8) Проверка правильности скобочной структуры (три вида скобок)
    public static class Task8
    {
        public static bool CheckBrackets(string s)
        {
            var stack = new Stack<char>();
            var pairs = new Dictionary<char, char>
            {
                { ')', '(' },
                { ']', '[' },
                { '}', '{' }
            };

            foreach (char c in s)
            {
                if (c == '(' || c == '[' || c == '{')
                    stack.Push(c);
                else if (c == ')' || c == ']' || c == '}')
                {
                    if (stack.Count == 0 || stack.Pop() != pairs[c])
                        return false;
                }
                // другие символы игнорируем
            }
            return stack.Count == 0;
        }
    }
}
