using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSTU
{
    // 26) Вычисление значения строкового выражения вида "nn+mm-kk+...zz"
    public static class Task26
    {
        // Поддерживаются только операции '+' и '-', числа целые
        public static int EvaluateExpression(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
                throw new ArgumentException("Пустое выражение");

            int result = 0;
            int currentNumber = 0;
            int sign = 1; // 1 для '+', -1 для '-'
            bool numberStarted = false;

            // В начале выражения может идти число без знака
            for (int i = 0; i < expression.Length; i++)
            {
                char ch = expression[i];
                if (char.IsDigit(ch))
                {
                    numberStarted = true;
                    currentNumber = currentNumber * 10 + (ch - '0');
                }
                else if (ch == '+' || ch == '-')
                {
                    if (numberStarted)
                    {
                        result += sign * currentNumber;
                        currentNumber = 0;
                        numberStarted = false;
                    }
                    sign = (ch == '+') ? 1 : -1;
                }
                else if (!char.IsWhiteSpace(ch))
                {
                    throw new ArgumentException($"Недопустимый символ: '{ch}'");
                }
            }

            // Последнее число
            if (numberStarted)
                result += sign * currentNumber;
            else
                throw new ArgumentException("Выражение не может заканчиваться оператором");

            return result;
        }
    }
}
