using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSTU
{
    // 14) Вычисление значения формулы в постфиксной записи (обратная польская нотация)
    public static class Task14
    {
        // Принимает строку вида "5 6 + 3 * 22 -", возвращает целочисленный результат
        public static int EvaluatePostfix(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
                throw new ArgumentException("Пустое выражение");

            var stack = new Stack<int>();
            string[] tokens = expression.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach (string token in tokens)
            {
                // Если токен – число, кладём в стек
                if (int.TryParse(token, out int number))
                {
                    stack.Push(number);
                }
                // Иначе – оператор
                else
                {
                    if (stack.Count < 2)
                        throw new ArgumentException("Недостаточно операндов для оператора " + token);

                    int right = stack.Pop();
                    int left = stack.Pop();
                    int result = token switch
                    {
                        "+" => left + right,
                        "-" => left - right,
                        "*" => left * right,
                        "/" => left / right, // целочисленное деление
                        _ => throw new ArgumentException($"Неизвестный оператор: {token}")
                    };
                    stack.Push(result);
                }
            }

            if (stack.Count != 1)
                throw new ArgumentException("Некорректное выражение");

            return stack.Pop();
        }
    }
}
