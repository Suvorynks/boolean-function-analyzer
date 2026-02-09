using System;
using System.Linq;

namespace Lab3_Variant2_1
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            bool continueProgram = true;

            while (continueProgram)
            {
                Console.WriteLine("Введіть вектор значень логічної функції (0 або 1, через пробіл):");
                // Приклад самодвоїстої (x): 0 1
                // Приклад не самодвоїстої (AND): 0 0 0 1
                string input = Console.ReadLine().Trim();
                string[] tokens = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                // Перетворення в масив цілих
                int[] vector;
                try
                {
                    vector = tokens.Select(t =>
                    {
                        if (t != "0" && t != "1")
                            throw new Exception();
                        return int.Parse(t);
                    }).ToArray();
                }
                catch
                {
                    Console.WriteLine(" Вектор повинен містити лише 0 або 1.\n");
                    continue;
                }

                int length = vector.Length;

                // --- ВИПРАВЛЕННЯ ТУТ ---
                // Перевірка на мінімальну довжину.
                // Функція повинна мати хоча б 1 змінну, отже вектор має бути мінімум 2 елементи (2^1).
                if (length < 2)
                {
                    Console.WriteLine(" Довжина вектора повинна бути не менше 2 (мінімум одна змінна).\n");
                    continue;
                }

                // Перевірка, чи довжина є ступенем двійки
                double nDouble = Math.Log2(length);
                if (nDouble % 1 != 0)
                {
                    Console.WriteLine(" Довжина вектора повинна бути ступенем двійки (2, 4, 8, 16, ...).");
                    continue;
                }

                int n = (int)nDouble;
                Console.WriteLine($"Кількість змінних: {n}");

                bool isSelfDual = true;

                // Перевірка самодвоїстості: f(i) ≠ f(2^n - 1 - i)
                // Для самодвоїстості значення на протилежних кінцях вектора мають бути різними (0 і 1 або 1 і 0).
                for (int i = 0; i < length; i++)
                {
                    int oppositeIndex = length - 1 - i;

                    // Якщо протилежні значення однакові (наприклад 0 і 0, або 1 і 1), то функція НЕ самодвоїста
                    if (vector[i] == vector[oppositeIndex])
                    {
                        isSelfDual = false;
                        break;
                    }
                }

                Console.WriteLine("\nРезультат перевірки:");
                if (isSelfDual)
                    Console.WriteLine(" Функція є самодвоїстою.");
                else
                    Console.WriteLine(" Функція не є самодвоїстою.");

                // Запит на повтор
                Console.WriteLine("\nБажаєте перевірити іншу функцію?");
                Console.WriteLine("1 - Так");
                Console.WriteLine("2 - Ні");
                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine()?.Trim();

                if (choice != "1")
                {
                    continueProgram = false;
                    Console.WriteLine("\n Програма завершена. Гарного дня!");
                }
                else
                {
                    Console.WriteLine();
                }
            }
        }
    }
}

