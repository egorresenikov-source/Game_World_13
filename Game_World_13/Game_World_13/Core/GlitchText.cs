using System;
using System.Text;
using System.Threading;

namespace Game_World_13.Core
{
    // Порча текста. Только вывод, данные не трогает.
    public static class GlitchText
    {
        private static readonly char[] Noise = { '▓', '▒', '░', '#', '?', '/', '█', '§', '¤', '×' };
        private static readonly char[] Marks = { '\u0300', '\u0301', '\u0316', '\u0334', '\u0336', '\u0489' };

        // Замена символов. Длина строки сохраняется.
        public static string Corrupt(string text, int percent)
        {
            if (percent <= 0 || string.IsNullOrEmpty(text)) return text;

            char[] chars = text.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
                if (chars[i] != ' ' && GameRandom.Chance(percent))
                    chars[i] = GameRandom.Pick(Noise);

            return new string(chars);
        }

        // Лёгкое дрожание: 1–2 символа за кадр + случайный сдвиг строки.
        public static string Jitter(string text, int percent)
        {
            if (percent <= 0 || string.IsNullOrEmpty(text)) return text;

            char[] chars = text.ToCharArray();
            int hits = Math.Max(1, text.Length * percent / 100);

            for (int n = 0; n < hits; n++)
            {
                int i = GameRandom.Next(0, chars.Length - 1);
                if (chars[i] != ' ') chars[i] = GameRandom.Pick(Noise);
            }

            string result = new string(chars);
            return GameRandom.Chance(25) ? " " + result : result;
        }

        // Наложение диакритики. Ломает ширину — только короткие строки.
        public static string Zalgo(string text, int marks)
        {
            if (marks <= 0 || string.IsNullOrEmpty(text)) return text;

            var sb = new StringBuilder();
            foreach (char c in text)
            {
                sb.Append(c);
                for (int i = 0; i < marks; i++)
                    sb.Append(GameRandom.Pick(Marks));
            }
            return sb.ToString();
        }

        // Строка на кадр подменяется другой и возвращается обратно.
        public static void Flicker(string normal, string altered, int cycles = 3)
        {
            int row = Console.CursorTop;
            Console.WriteLine(normal);

            for (int i = 0; i < cycles; i++)
            {
                Thread.Sleep(70);
                Console.SetCursorPosition(0, row);
                ConsoleUI.WriteColored(altered.PadRight(normal.Length), ConsoleColor.DarkRed);

                Thread.Sleep(45);
                Console.SetCursorPosition(0, row);
                Console.Write(normal.PadRight(altered.Length));
            }

            Console.SetCursorPosition(0, row + 1);
        }

        // Мгновенно залить весь экран одной фразой.
        public static void FloodScreen(string phrase, int holdMs = 1600)
        {
            Console.Clear();
            Console.CursorVisible = false;

            int width = Math.Max(20, Console.WindowWidth - 1);
            int height = Math.Max(5, Console.WindowHeight - 1);

            var sb = new StringBuilder();
            while (sb.Length < width) sb.Append(phrase).Append(' ');
            string row = sb.ToString(0, width);

            for (int y = 0; y < height; y++)
            {
                Console.SetCursorPosition(0, y);
                ConsoleUI.WriteColored(row, ConsoleColor.DarkRed);
            }

            Thread.Sleep(holdMs);
            Console.Clear();
            Console.CursorVisible = true;
        }
    }
}