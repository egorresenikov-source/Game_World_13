using System;
using System.Threading;
using Game_World_13.Players;

namespace Game_World_13.Core
{
    public static class BootSequence
    {
        private static readonly (string Text, int Delay, ConsoleColor Color)[] Normal = new[]
        {
            ("Инициализация подключения к серверу...", 700, ConsoleColor.DarkGray),
            ("Начало синхронизации...",                600, ConsoleColor.DarkGray),
            ("Запущен протокол начала симуляции...",   800, ConsoleColor.DarkGray),
            ("Подключение...",                         900, ConsoleColor.DarkGray),
            ("Успешно.",                               500, ConsoleColor.Gray)
        };

        private static readonly (string Text, int Delay, ConsoleColor Color)[] Anomaly = new[]
        {
            ("Внимание...",                                700, ConsoleColor.DarkYellow),
            ("В системе обнаружена аномалия...",           900, ConsoleColor.DarkYellow),
            ("Служба безопасности уведомлена...",          900, ConsoleColor.DarkYellow)
        };

        // Обычный запуск. После аномалии — с предупреждением.
        public static void Play()
        {
            Console.Clear();
            PlayLines(Normal);

            if (MetaState.AnomalyDetected)
            {
                Thread.Sleep(400);
                PlayLines(Anomaly);
            }

            Thread.Sleep(500);
            Console.Clear();
        }

        // Вход в проклятую сессию: обычная загрузка → залитый экран → название.
        public static void PlayCursedIntro()
        {
            Console.Clear();
            PlayLines(Normal);
            Thread.Sleep(300);

            GlitchText.FloodScreen("Отключись, оно видит.");

            Console.Clear();
            Console.CursorVisible = false;
            Console.WriteLine();
            Console.WriteLine();
            ConsoleUI.WriteLineColored("        G A M E   W O R L D   1 3", ConsoleColor.Gray);
            Thread.Sleep(1500);
            Console.CursorVisible = true;
            Console.Clear();
        }

        private static void PlayLines((string Text, int Delay, ConsoleColor Color)[] lines)
        {
            Console.CursorVisible = false;
            bool skipped = false;

            foreach (var (text, delay, color) in lines)
            {
                ConsoleUI.WriteLineColored(text, color);
                if (skipped) continue;

                int waited = 0;
                while (waited < delay)
                {
                    if (Console.KeyAvailable)
                    {
                        Console.ReadKey(true);
                        skipped = true;
                        break;
                    }
                    Thread.Sleep(20);
                    waited += 20;
                }
            }

            Console.CursorVisible = true;
        }
    }
}