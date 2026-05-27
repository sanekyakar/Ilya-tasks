using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSTU
{
    // 18) Чтение текста из файла и форматирование "по ширине" с заданной шириной w
    public static class Task18
    {
        /// <summary>
        /// Читает содержимое файла (UTF-8), удаляет исходные переводы строк,
        /// разбивает на слова и форматирует абзац по ширине w.
        /// Возвращает отформатированный текст.
        /// </summary>
        public static string FormatTextFromFile(string filePath, int w)
        {
            if (w <= 0) throw new ArgumentException("Ширина должна быть положительной");

            // Читаем весь текст, объединяем в одну строку, удаляем знаки переноса строк
            string rawText = File.ReadAllText(filePath, Encoding.UTF8);
            // Убираем все \r и \n
            rawText = rawText.Replace("\r", "").Replace("\n", " ");

            // Разбиваем на слова (любые непробельные последовательности)
            var words = new List<string>(rawText.Split(' ', StringSplitOptions.RemoveEmptyEntries));

            if (words.Count == 0) return "";

            var result = new StringBuilder();
            int index = 0;

            while (index < words.Count)
            {
                // Собираем слова в текущую строку, пока они помещаются с учётом минимальных пробелов
                int lineStart = index;
                int currentLength = words[index].Length;
                index++;

                while (index < words.Count && currentLength + 1 + words[index].Length <= w)
                {
                    currentLength += 1 + words[index].Length;
                    index++;
                }

                // lineStart .. index-1 – слова для текущей строки
                int wordCount = index - lineStart;
                // Если это последняя строка или в строке только одно слово – выравниваем влево
                if (index == words.Count || wordCount == 1)
                {
                    for (int i = lineStart; i < index; i++)
                    {
                        if (i > lineStart) result.Append(' ');
                        result.Append(words[i]);
                    }
                    // Оставшееся место не заполняем пробелами (последняя строка не растягивается)
                }
                else
                {
                    // Полная строка: распределяем дополнительные пробелы между словами
                    int totalSpaces = w - (currentLength - (wordCount - 1)); // сколько пробелов всего надо добавить
                    int gaps = wordCount - 1;
                    int spacesPerGap = totalSpaces / gaps;
                    int extraSpaces = totalSpaces % gaps;

                    for (int i = lineStart; i < index; i++)
                    {
                        result.Append(words[i]);
                        if (i < index - 1) // не после последнего слова
                        {
                            // Вставляем пробелы: базовое количество + возможно один дополнительный
                            int spacesToAdd = spacesPerGap + (i - lineStart < extraSpaces ? 1 : 0);
                            result.Append(new string(' ', spacesToAdd));
                        }
                    }
                }

                // Если ещё есть слова – добавляем перевод строки (кроме последней строки)
                if (index < words.Count)
                    result.AppendLine();
            }

            return result.ToString();
        }
    }
}
