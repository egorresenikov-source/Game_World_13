using System;
using System.Threading;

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

        // Меню с постоянной перерисовкой. Буквы дрожат, пока игрок думает.
        // Только для коротких меню (до 9 пунктов).
        
        public static int ShowMenuLive(string title, string[] options, int corruption)
        {
            if (corruption <= 0 || options.Length > 9)
                return ShowMenu(title, options);

            WriteHeader(title);
            int firstRow = Console.CursorTop;

            for (int i = 0; i < options.Length; i++)
                Console.WriteLine($"  {i + 1}. {options[i]}");

            Console.WriteLine();
            Console.Write("Выберите: ");
            int promptRow = Console.CursorTop;

            Console.CursorVisible = false;
            int width = Math.Max(20, Console.WindowWidth - 1);

            while (true)
            {
                for (int i = 0; i < options.Length; i++)
                {
                    string line = $"  {i + 1}. {options[i]}";
                    string shown = GlitchText.Jitter(line, corruption);

                    if (shown.Length > width) shown = shown.Substring(0, width);
                    Console.SetCursorPosition(0, firstRow + i);
                    Console.Write(shown.PadRight(width));
                }

                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo key = Console.ReadKey(true);
                    if (char.IsDigit(key.KeyChar))
                    {
                        int n = key.KeyChar - '0';
                        if (n >= 1 && n <= options.Length)
                        {
                            Console.CursorVisible = true;
                            Console.SetCursorPosition(0, promptRow);
                            Console.WriteLine($"Выберите: {n}   ");
                            return n - 1;
                        }
                    }
                }

                Thread.Sleep(110);
            }
        }
    }
}
