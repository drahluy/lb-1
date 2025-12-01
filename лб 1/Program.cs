using System;

namespace лб_1
{
    class Program
    {
        static void Main(string[] args)
        {
            // Тестирование всех логических операций
            TestLogicOperations();
        }

        /// <summary>
        /// Логическое И (AND)
        /// Возвращает true, если оба операнда true
        /// </summary>
        static bool LogicalAnd(bool a, bool b) => a && b;

        /// <summary>
        /// Логическое ИЛИ (OR)
        /// Возвращает true, если хотя бы один операнд true
        /// </summary>
        static bool LogicalOr(bool a, bool b) => a || b;

        /// <summary>
        /// Логическое НЕ (NOT)
        /// Инвертирует значение
        /// </summary>
        static bool LogicalNot(bool a) => !a;

        /// <summary>
        /// Импликация (a → b)
        /// Ложна только когда a=true, b=false
        /// Эквивалентна: !a || b
        /// </summary>
        static bool Implication(bool a, bool b) => !a || b;

        /// <summary>
        /// Эквивалентность (a ↔ b)
        /// True когда значения совпадают
        /// Эквивалентна: a == b
        /// </summary>
        static bool Equivalence(bool a, bool b) => a == b;

        /// <summary>
        /// Тестирование всех операций на всех возможных комбинациях
        /// </summary>
        static void TestLogicOperations()
        {
            bool[] values = { true, false };

            Console.WriteLine("Таблица истинности логических операций:\n");
            Console.WriteLine("A\tB\tAND\tOR\tNOT A\tA→B\tA↔B");
            Console.WriteLine(new string('-', 50));

            foreach (bool a in values)
            {
                foreach (bool b in values)
                {
                    Console.WriteLine($"{a}\t{b}\t" +
                        $"{LogicalAnd(a, b)}\t" +
                        $"{LogicalOr(a, b)}\t" +
                        $"{LogicalNot(a)}\t" +
                        $"{Implication(a, b)}\t" +
                        $"{Equivalence(a, b)}");
                }
            }
        }
    }
}