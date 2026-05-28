using System.Text;
using System.Threading.Tasks;

namespace SSTU
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("1: " + string.Join(", ", Task1.FindLongest(new int[] { 1, 2, -3, -4, 5, 6, 7 })));
            Console.WriteLine("2: " + Task2.ReverseDigits(-120));
            Console.WriteLine("3: " + Task3.CountInversions(new int[] { 2, 3, 8, 6, 1 }));
            Console.WriteLine("4: " + Task4.IntersectArea((0, 0, 2, 2), (1, 1, 3, 3)));
            Console.WriteLine("5: " + Task5.HasSameDigit(10, 3)); // 10 в троичной = 101 – есть повтор 1?
            Console.WriteLine("6: " + Task6.IsPalindromeInBase(5, 2)); // true (5=101)
            Console.WriteLine("7: " + Task7.SortByFrequency("барракуда"));
            Console.WriteLine("8: " + Task8.CheckBrackets("(a [b c {(x q b)}] d r)"));
            Console.WriteLine("9: " + Task9.Pack("XXXZZRRVBVVVVVWW"));
            Console.WriteLine("10: " + Task10.Unpack("@3X@2Z@2RVB@5V@2W"));
            Console.WriteLine("11: " + Task11.MaxRecursive(new int[] { 3, 5, 1, 9, 2 }));
            Console.WriteLine("12: " + string.Join(", ", Task12.Map(new int[] { 1, 2, 3 }, x => x * x)));
            Console.WriteLine("13: " + Task13.Sin(1.0, 1e-6));

            // Задача 14
            Console.WriteLine("14: " + Task14.EvaluatePostfix("5 6 + 3 * 22 -")); // 11

            // Задача 15
            int[] arr15 = { 1, 2, -5, -3, 8, -10, 7, 5 };
            Task15.MoveNegativesToFront(arr15);
            Console.WriteLine("15: " + string.Join(", ", arr15));

            // Задача 16
            bool inside = Task16.PointInTriangle(0, 0, 0, 3, 3, 0, 1, 1); // точка (1,1) внутри? да
            Console.WriteLine("16: " + inside);

            // Задача 17
            int[] a = { 1, 5, 10, 20, 40, 80 };
            int[] b = { 2, 3, 20, 50, 80, 100 };
            int[] c = { 4, 6, 20, 30, 70, 80, 120 };
            int? common = Task17.FindFirstCommon(a, b, c);
            Console.WriteLine("17: " + (common.HasValue ? common.ToString() : "null")); // 20

            // Задача 18 (пример без файла, используя встроенную строку)
            string sampleText = "Съешь ещё этих мягких французских булок, да выпей чаю.";
            // Для теста можно записать во временный файл, но просто передадим строку в обёртке
            // Для задачи реализован метод, принимающий путь, поэтому создадим временный файл.
            string tempFile = Path.GetTempFileName();
            File.WriteAllText(tempFile, sampleText, Encoding.UTF8);
            string formatted = Task18.FormatTextFromFile(tempFile, 30);
            Console.WriteLine("18:\n" + formatted);
            File.Delete(tempFile);

            // Задача 19
            int[] set = { 1, 2, 3 };
            List<int[]> subsets = Task19.GenerateNonEmptySubsets(set);
            Console.Write("19: ");
            foreach (var subset in subsets)
                Console.Write("{" + string.Join(",", subset) + "} ");
            Console.WriteLine();

            // Задача 20
            int[] arr20 = { 9, 4, 2, 7, 1, 5, 0, 3 };
            int[] threeMin = Task20.FindThreeMinimums(arr20);
            Console.WriteLine("20: " + string.Join(", ", threeMin)); // 0, 1, 2 (или другой порядок)

            // 21. Hex-дамп блока файла
            // Для примера создадим временный файл с тестовыми данными
            string tempFile21 = Path.GetTempFileName();
            File.WriteAllBytes(tempFile21, new byte[] { 0x00, 0x11, 0x22, 0x33, 0x44, 0x55, 0x66, 0x77, 0x88, 0x99, 0xAA, 0xBB, 0xCC, 0xDD, 0xEE, 0xFF, 0x01, 0x02 });
            Console.WriteLine("21. Hex dump файла (offset 2, length 10):");
            Task21.PrintHexDump(tempFile21, 2, 10);
            File.Delete(tempFile21);

            // 22. Поиск N в упорядоченном файле чисел одной разрядности
            string tempFile22 = Path.GetTempFileName();
            File.WriteAllText(tempFile22, "123 234 345 456 567 678 789", Encoding.UTF8);
            bool found = Task22.IsNumberInFile(tempFile22, 456);
            Console.WriteLine($"22. Число 456 присутствует: {found}");
            File.Delete(tempFile22);

            // 23. Количество n<1000, для которых (2^n - n) делится на 7
            int count = Task23.CountDivisibleBy7();
            Console.WriteLine($"23. Количество n<1000: {count}");

            // 24. Является ли число членом Фибоначчи
            Console.WriteLine($"24. 21 – число Фибоначчи: {Task24.IsFibonacci(21)}");
            Console.WriteLine($"24. 22 – число Фибоначчи: {Task24.IsFibonacci(22)}");

            // 25. Сложение и умножение многочленов
            var p1 = new Polynomial(new int[] { 1, 2, 3 });    // 1 + 2x + 3x^2
            var p2 = new Polynomial(new int[] { 0, 1, 1 });    // 0 + 1x + 1x^2
            var sum = Polynomial.Add(p1, p2);
            var prod = Polynomial.Multiply(p1, p2);
            Console.WriteLine($"25. P1: {p1}");
            Console.WriteLine($"25. P2: {p2}");
            Console.WriteLine($"25. Сумма: {sum}");
            Console.WriteLine($"25. Произведение: {prod}");

            // 26. Вычисление выражения со сложением и вычитанием
            int result26 = Task26.EvaluateExpression("12+345-67+89-100");
            Console.WriteLine($"26. '12+345-67+89-100' = {result26}");
        }
    }
}
