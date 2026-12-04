using System;

namespace Game_World_13.Core
{
    // Помощники для вывода в консоль

    public static class ConsoleUI
    {
        public static void WriteColored(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.Write(text);
            Console.ResetColor();
        }

        public static void WriteLineColored(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        public static void WriteHeader(string title)
        {
            Console.WriteLine();
            WriteLineColored($"═══ {title} ═══", ConsoleColor.Cyan);
            Console.WriteLine();
        }

        public static void WriteSeparator()
        {
            Console.WriteLine(new string('─', 50));
        }

        public static void Pause()
        {
            Console.WriteLine();
            WriteColored("Нажмите любую клавишу...", ConsoleColor.DarkGray);
            Console.ReadKey(true);
        }

        // Получить число от пользователя с проверкой

        public static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write($"{prompt} [{min}-{max}]: ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out int value) && value >= min && value <= max)
                    return value;

                WriteLineColored($"Ошибка! Введите число от {min} до {max}.", ConsoleColor.Red);
            }
        }


        // Получить строку от пользователя (не пустую)

        public static string ReadString(string prompt)
        {
            while (true)
            {
                Console.Write($"{prompt}: ");
                string input = Console.ReadLine()?.Trim();

                if (!string.IsNullOrEmpty(input))
                    return input;

                WriteLineColored("Введите непустое значение.", ConsoleColor.Red);
            }
        }


        // Меню с выбором

        public static int ShowMenu(string title, string[] options)
        {
            WriteHeader(title);
            for (int i = 0; i < options.Length; i++)
            {
                Console.WriteLine($"  {i + 1}. {options[i]}");
            }
            Console.WriteLine();
            return ReadInt("Выберите", 1, options.Length) - 1;
        }
    }
}
