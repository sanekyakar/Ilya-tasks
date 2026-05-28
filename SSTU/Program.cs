using System.Text;
using System.Threading.Tasks;

namespace SSTU
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.OutputEncoding = Encoding.UTF8; // для корректного отображения русских букв

            // ------------------------------------------------------------------
            // Задание 1
            int[] arr1 = { 1, 2, -3, -4, 5, 6, 7 };
            Console.WriteLine("=== Задача 1: самая длинная знакопостоянная последовательность ===");
            Console.WriteLine($"Входной массив: {{{string.Join(", ", arr1)}}}");
            var res1 = Task1.FindLongest(arr1);
            Console.WriteLine($"Результат: {{{string.Join(", ", res1)}}}\n");

            // ------------------------------------------------------------------
            // Задание 2
            int num2 = -120;
            Console.WriteLine("=== Задача 2: переворот цифр числа ===");
            Console.WriteLine($"Входное число: {num2}");
            var res2 = Task2.ReverseDigits(num2);
            Console.WriteLine($"Результат (цифры в обратном порядке): {res2}\n");

            // ------------------------------------------------------------------
            // Задание 3
            int[] arr3 = { 2, 3, 8, 6, 1 };
            Console.WriteLine("=== Задача 3: подсчёт инверсий ===");
            Console.WriteLine($"Входной массив: {{{string.Join(", ", arr3)}}}");
            var res3 = Task3.CountInversions(arr3);
            Console.WriteLine($"Количество инверсий: {res3}\n");

            // ------------------------------------------------------------------
            // Задание 4
            Console.WriteLine("=== Задача 4: площадь пересечения прямоугольников ===");
            var rect1 = (x1: 0.0, y1: 0.0, x2: 2.0, y2: 2.0);
            var rect2 = (x1: 1.0, y1: 1.0, x2: 3.0, y2: 3.0);
            Console.WriteLine($"Прямоугольник 1: левый верхний ({rect1.x1},{rect1.y1}), правый нижний ({rect1.x2},{rect1.y2})");
            Console.WriteLine($"Прямоугольник 2: левый верхний ({rect2.x1},{rect2.y1}), правый нижний ({rect2.x2},{rect2.y2})");
            var res4 = Task4.IntersectArea(rect1, rect2);
            Console.WriteLine($"Площадь пересечения: {res4}\n");

            // ------------------------------------------------------------------
            // Задание 5
            int n5 = 10, p5 = 3;
            Console.WriteLine("=== Задача 5: проверка наличия одинаковых цифр в p-ичной записи ===");
            Console.WriteLine($"n = {n5}, основание p = {p5}  (троичное представление 10 -> 101)");
            var res5 = Task5.HasSameDigit(n5, p5);
            Console.WriteLine($"Есть повторяющиеся цифры? {res5}\n");

            // ------------------------------------------------------------------
            // Задание 6
            int n6 = 5, p6 = 2;
            Console.WriteLine("=== Задача 6: палиндром в системе счисления p ===");
            Console.WriteLine($"n = {n6}, p = {p6}  (5 в двоичной = 101)");
            var res6 = Task6.IsPalindromeInBase(n6, p6);
            Console.WriteLine($"Является палиндромом? {res6}\n");

            // ------------------------------------------------------------------
            // Задание 7
            string s7 = "барракуда";
            Console.WriteLine("=== Задача 7: сортировка символов по частоте ===");
            Console.WriteLine($"Входная строка: \"{s7}\"");
            var res7 = Task7.SortByFrequency(s7);
            Console.WriteLine($"Результат: \"{res7}\"\n");

            // ------------------------------------------------------------------
            // Задание 8
            string s8 = "(a [b c {(x q b)}] d r)";
            Console.WriteLine("=== Задача 8: проверка скобочной структуры ===");
            Console.WriteLine($"Входная строка: \"{s8}\"");
            var res8 = Task8.CheckBrackets(s8);
            Console.WriteLine($"Скобки расставлены верно? {res8}\n");

            // ------------------------------------------------------------------
            // Задание 9
            string s9 = "XXXZZRRVBVVVVVWW";
            Console.WriteLine("=== Задача 9: упаковка строки (RLE) ===");
            Console.WriteLine($"Исходная строка: \"{s9}\"");
            var res9 = Task9.Pack(s9);
            Console.WriteLine($"Упакованная строка: \"{res9}\"\n");

            // ------------------------------------------------------------------
            // Задание 10
            string packed10 = "@3X@2Z@2RVB@5V@2W";
            Console.WriteLine("=== Задача 10: распаковка строки ===");
            Console.WriteLine($"Упакованная строка: \"{packed10}\"");
            var res10 = Task10.Unpack(packed10);
            Console.WriteLine($"Распакованная строка: \"{res10}\"\n");

            // ------------------------------------------------------------------
            // Задание 11
            int[] arr11 = { 3, 5, 1, 9, 2 };
            Console.WriteLine("=== Задача 11: максимум массива без циклов ===");
            Console.WriteLine($"Входной массив: {{{string.Join(", ", arr11)}}}");
            var res11 = Task11.MaxRecursive(arr11);
            Console.WriteLine($"Максимальный элемент: {res11}\n");

            // ------------------------------------------------------------------
            // Задание 12
            int[] arr12 = { 1, 2, 3 };
            Console.WriteLine("=== Задача 12: map (применение функции ко всем элементам) ===");
            Console.WriteLine($"Входной массив: {{{string.Join(", ", arr12)}}}");
            Console.WriteLine($"Функция: x => x * x (квадрат числа)");
            var res12 = Task12.Map(arr12, x => x * x);
            Console.WriteLine($"Результат: {{{string.Join(", ", res12)}}}\n");

            // ------------------------------------------------------------------
            // Задание 13
            double x13 = 1.0, eps13 = 1e-6;
            Console.WriteLine("=== Задача 13: вычисление синуса через ряд Тейлора ===");
            Console.WriteLine($"x = {x13}, точность = {eps13}");
            var res13 = Task13.Sin(x13, eps13);
            Console.WriteLine($"sin({x13}) ≈ {res13}\n");

            // ------------------------------------------------------------------
            // Задание 14
            string expr14 = "5 6 + 3 * 22 -";
            Console.WriteLine("=== Задача 14: вычисление постфиксного выражения ===");
            Console.WriteLine($"Выражение: \"{expr14}\"");
            var res14 = Task14.EvaluatePostfix(expr14);
            Console.WriteLine($"Значение: {res14}\n");

            // ------------------------------------------------------------------
            // Задание 15
            int[] arr15 = { 1, 2, -5, -3, 8, -10, 7, 5 };
            Console.WriteLine("=== Задача 15: перенос отрицательных в начало ===");
            Console.WriteLine($"Исходный массив: {{{string.Join(", ", arr15)}}}");
            Task15.MoveNegativesToFront(arr15);
            Console.WriteLine($"После перемещения: {{{string.Join(", ", arr15)}}}\n");

            // ------------------------------------------------------------------
            // Задание 16
            Console.WriteLine("=== Задача 16: точка внутри треугольника? ===");
            (double x, double y)[] triangle = { (0, 0), (0, 3), (3, 0) };
            (double px, double py) point = (1, 1);
            Console.WriteLine($"Треугольник: {triangle[0]}, {triangle[1]}, {triangle[2]}");
            Console.WriteLine($"Точка: ({point.px}, {point.py})");
            var inside = Task16.PointInTriangle(
                triangle[0].x, triangle[0].y,
                triangle[1].x, triangle[1].y,
                triangle[2].x, triangle[2].y,
                point.px, point.py);
            Console.WriteLine($"Точка внутри? {inside}\n");

            // ------------------------------------------------------------------
            // Задание 17
            int[] a17 = { 1, 5, 10, 20, 40, 80 };
            int[] b17 = { 2, 3, 20, 50, 80, 100 };
            int[] c17 = { 4, 6, 20, 30, 70, 80, 120 };
            Console.WriteLine("=== Задача 17: первое общее число в трёх отсортированных массивах ===");
            Console.WriteLine($"Массив A: {{{string.Join(", ", a17)}}}");
            Console.WriteLine($"Массив B: {{{string.Join(", ", b17)}}}");
            Console.WriteLine($"Массив C: {{{string.Join(", ", c17)}}}");
            var common17 = Task17.FindFirstCommon(a17, b17, c17);
            Console.WriteLine($"Первое общее число: {(common17.HasValue ? common17.ToString() : "не найдено")}\n");

            // ------------------------------------------------------------------
            // Задание 18 (форматирование текста)
            string sampleText = "Съешь ещё этих мягких французских булок, да выпей чаю.";
            int width18 = 30;
            Console.WriteLine("=== Задача 18: форматирование текста по ширине ===");
            Console.WriteLine($"Исходный текст: \"{sampleText}\"");
            Console.WriteLine($"Ширина строки: {width18} символов");
            string tempFile18 = Path.GetTempFileName();
            File.WriteAllText(tempFile18, sampleText, Encoding.UTF8);
            string formatted = Task18.FormatTextFromFile(tempFile18, width18);
            Console.WriteLine("Отформатированный текст:");
            Console.WriteLine(formatted);
            Console.WriteLine();
            File.Delete(tempFile18);

            // ------------------------------------------------------------------
            // Задание 19
            int[] set19 = { 1, 2, 3 };
            Console.WriteLine("=== Задача 19: все непустые подмножества ===");
            Console.WriteLine($"Исходное множество: {{{string.Join(", ", set19)}}}");
            var subsets = Task19.GenerateNonEmptySubsets(set19);
            Console.WriteLine("Подмножества:");
            foreach (var subset in subsets)
                Console.Write("{" + string.Join(",", subset) + "} ");
            Console.WriteLine("\n");

            // ------------------------------------------------------------------
            // Задание 20
            int[] arr20 = { 9, 4, 2, 7, 1, 5, 0, 3 };
            Console.WriteLine("=== Задача 20: три минимальных числа ===");
            Console.WriteLine($"Входной массив: {{{string.Join(", ", arr20)}}}");
            var res20 = Task20.FindThreeMinimums(arr20);
            Console.WriteLine($"Три наименьших: {string.Join(", ", res20)}\n");

            // ------------------------------------------------------------------
            // Задание 21 (Hex-дамп)
            string tempFile21 = Path.GetTempFileName();
            byte[] dumpData = { 0x00, 0x11, 0x22, 0x33, 0x44, 0x55, 0x66, 0x77,
                                0x88, 0x99, 0xAA, 0xBB, 0xCC, 0xDD, 0xEE, 0xFF,
                                0x01, 0x02 };
            File.WriteAllBytes(tempFile21, dumpData);
            Console.WriteLine("=== Задача 21: шестнадцатеричный дамп файла ===");
            Console.WriteLine($"Создан временный файл с {dumpData.Length} байтами, смещение=2, длина=10");
            Task21.PrintHexDump(tempFile21, 2, 10);
            File.Delete(tempFile21);
            Console.WriteLine();

            // ------------------------------------------------------------------
            // Задание 22
            string tempFile22 = Path.GetTempFileName();
            File.WriteAllText(tempFile22, "123 234 345 456 567 678 789", Encoding.UTF8);
            int searchN = 456;
            Console.WriteLine("=== Задача 22: поиск числа в упорядоченном файле ===");
            Console.WriteLine($"Содержимое файла: \"123 234 345 456 567 678 789\"");
            Console.WriteLine($"Ищем число: {searchN}");
            bool found22 = Task22.IsNumberInFile(tempFile22, searchN);
            Console.WriteLine($"Число присутствует? {found22}");
            File.Delete(tempFile22);
            Console.WriteLine();

            // ------------------------------------------------------------------
            // Задание 23
            Console.WriteLine("=== Задача 23: подсчёт n<1000, где (2^n - n) кратно 7 ===");
            int count23 = Task23.CountDivisibleBy7();
            Console.WriteLine($"Количество таких n: {count23}\n");

            // ------------------------------------------------------------------
            // Задание 24
            int fibTest1 = 21, fibTest2 = 22;
            Console.WriteLine("=== Задача 24: проверка на принадлежность к числам Фибоначчи ===");
            Console.WriteLine($"Число {fibTest1}: {Task24.IsFibonacci(fibTest1)}");
            Console.WriteLine($"Число {fibTest2}: {Task24.IsFibonacci(fibTest2)}\n");

            // ------------------------------------------------------------------
            // Задание 25
            Console.WriteLine("=== Задача 25: многочлены ===");
            var p1 = new Polynomial(new int[] { 1, 2, 3 });    // 1 + 2x + 3x^2
            var p2 = new Polynomial(new int[] { 0, 1, 1 });    // 1x + 1x^2
            Console.WriteLine($"P1 (1 + 2x + 3x^2): {p1}");
            Console.WriteLine($"P2 (x + x^2): {p2}");
            var sum = Polynomial.Add(p1, p2);
            var prod = Polynomial.Multiply(p1, p2);
            Console.WriteLine($"Сумма: {sum}");
            Console.WriteLine($"Произведение: {prod}\n");

            // ------------------------------------------------------------------
            // Задание 26
            string expr26 = "12+345-67+89-100";
            Console.WriteLine("=== Задача 26: вычисление выражения со сложением/вычитанием ===");
            Console.WriteLine($"Выражение: \"{expr26}\"");
            var res26 = Task26.EvaluateExpression(expr26);
            Console.WriteLine($"Результат: {res26}\n");

            Console.WriteLine("Все задания продемонстрированы.");
            Console.ReadKey();
        }
    }
}
