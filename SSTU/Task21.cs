using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSTU
{
    // 21) Вывод шестнадцатеричного дампа заданного блока файла
    public static class Task21
    {
        /// <summary>
        /// Читает файл, начиная со смещения offset, длиной length байт,
        /// и выводит hex-дамп (адрес, hex-значения, ASCII представление).
        /// </summary>
        public static void PrintHexDump(string filePath, long offset, long length)
        {
            const int bytesPerLine = 16;

            using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                // Проверка, что запрошенный блок не выходит за пределы файла
                if (offset + length > fs.Length)
                    throw new ArgumentException("Запрошенный блок выходит за пределы файла.");

                fs.Seek(offset, SeekOrigin.Begin);
                byte[] buffer = new byte[bytesPerLine];
                long remaining = length;
                long currentOffset = offset;

                while (remaining > 0)
                {
                    int toRead = (int)Math.Min(bytesPerLine, remaining);
                    int read = fs.Read(buffer, 0, toRead);
                    if (read == 0) break;

                    // Вывод адреса (8-значное hex)
                    Console.Write($"{currentOffset:X8}  ");

                    // Hex-представление
                    for (int i = 0; i < bytesPerLine; i++)
                    {
                        if (i < read)
                            Console.Write($"{buffer[i]:X2} ");
                        else
                            Console.Write("   "); // дополняем пробелами
                    }

                    Console.Write(" ");
                    // ASCII представление (символы с кодом < 32 заменяем точкой)
                    for (int i = 0; i < read; i++)
                    {
                        char c = buffer[i] >= 32 ? (char)buffer[i] : '.';
                        Console.Write(c);
                    }
                    Console.WriteLine();

                    currentOffset += read;
                    remaining -= read;
                }
            }
        }
    }
}
