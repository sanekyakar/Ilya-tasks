using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSTU
{
    // 22) Проверка наличия числа N в текстовом файле, содержащем упорядоченные по возрастанию числа.
    //     Предполагаем, что числа разделены пробелами или переводами строк.
    public static class Task22
    {
        public static bool IsNumberInFile(string filePath, int n)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("Файл не найден", filePath);

            string content = File.ReadAllText(filePath);
            // Разбиваем на токены по пробельным символам
            string[] tokens = content.Split(new char[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            List<int> numbers = new List<int>();

            foreach (string token in tokens)
            {
                if (int.TryParse(token, out int num))
                    numbers.Add(num);
            }

            // Так как массив упорядочен, применяем бинарный поиск
            int index = numbers.BinarySearch(n);
            return index >= 0;
        }
    }
}
