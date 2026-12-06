using System;
using System.Collections.Generic;
using System.Linq;
using Game_World_13.Core;
using Game_World_13.Data;
using Game_World_13.Mechanics.Level_Player.Character;
using Game_World_13.World.Locations;

namespace Game_World_13.Players
{
    public static class SaveScreen
    {
        // TODO: Потом сделаем прикол с сохранением... Надеюсь все знают игру "Вангеры" вышедшую 19 июня 1998 года и игру Dark Souls... :)
        // TODO: Не забыть разобраться с разделением одинаковых сохранений на разные файлы и автосохранением...

        // Сохранить персонажа. 
        public static void Save(PlayerCharacter c)
        {
            Console.Clear();
            ConsoleUI.WriteHeader("Сохранение");

            if (SaveManager.Exists(c.Name))
            {
                Console.WriteLine($"  Сохранение «{c.Name}» уже существует.");
                int confirm = ConsoleUI.ShowMenu("Перезаписать?", new[] { "Да", "Нет" });
                if (confirm == 1) return;
            }

            try
            {
                SaveManager.Save(c);
                ConsoleUI.WriteLineColored($"  Сохранено: {c.Name}", ConsoleColor.Green);
            }
            catch (Exception ex)
            {
                ConsoleUI.WriteLineColored($"  Ошибка записи: {ex.Message}", ConsoleColor.Red);
            }

            ConsoleUI.Pause();
        }

        // Меню загрузки. null — игрок ничего не выбрал.
        public static PlayerCharacter? LoadMenu()
        {
            while (true)
            {
                Console.Clear();
                ConsoleUI.WriteHeader("Загрузка игры");

                List<SaveEntry> entries = SaveManager.GetAll();
                if (entries.Count == 0)
                {
                    ConsoleUI.WriteLineColored("  Сохранений нет.", ConsoleColor.DarkGray);
                    ConsoleUI.Pause();
                    return null;
                }

                string[] options = entries.Select(Describe).Concat(new[] { "Назад" }).ToArray();
                int choice = ConsoleUI.ShowMenu("Сохранения", options);
                if (choice == entries.Count) return null;

                SaveEntry entry = entries[choice];

                if (ShellState.CursedSession)
                {
                    ShowFileError();
                    continue;
                }

                if (entry.Data == null)
                {
                    ConsoleUI.WriteLineColored("  Файл повреждён или создан более новой версией.", ConsoleColor.Red);
                    ConsoleUI.Pause();
                    continue;
                }

                int action = ConsoleUI.ShowMenu(entry.Data.Name, new[] { "Загрузить", "Удалить", "Назад" });
                if (action == 2) continue;

                if (action == 1)
                {
                    int confirm = ConsoleUI.ShowMenu("Удалить сохранение?", new[] { "Да", "Нет" });
                    if (confirm == 0)
                    {
                        SaveManager.Delete(entry.FilePath);
                        ConsoleUI.WriteLineColored("  Удалено.", ConsoleColor.DarkYellow);
                        ConsoleUI.Pause();
                    }
                    continue;
                }

                PlayerCharacter? c = SaveManager.Restore(entry.Data);
                if (c == null)
                {
                    ConsoleUI.WriteLineColored("  Не удалось восстановить персонажа.", ConsoleColor.Red);
                    ConsoleUI.Pause();
                    continue;
                }

                return c;
            }
        }

        private static string Describe(SaveEntry e)
        {
            if (e.Data == null) return $"{e.FileName} — повреждён";

            var d = e.Data;
            string race = RaceDatabase.GetRace(d.Race).Name;
            string diff = DifficultyDatabase.GetDifficulty(d.Difficulty).Name;
            string location = LocationDatabase.Create(d.LocationId).Name;
            string time = d.SavedAt.ToString("dd.MM.yyyy HH:mm");
            string name = d.Name;

            // Сейв Проклятой судьбы битый всегда. В проклятой сессии — все сейвы.
            if (d.Difficulty == Difficulty.CursedFate)
            {
                location = GlitchText.Corrupt(location, 40);
                time = GlitchText.Corrupt(time, 40);
            }

            if (ShellState.CursedSession)
            {
                name = GlitchText.Corrupt(name, 40);
                location = GlitchText.Corrupt(location, 55);
                time = GlitchText.Corrupt(time, 55);
            }

            return $"{name} — {race}, {diff}, {location}, HP {d.HP}, {time}";
        }

        private static void ShowFileError()
        {
            Console.Clear();
            ConsoleUI.WriteHeader("Открытие файла");
            ConsoleUI.WriteLineColored("  Ошибка чтения файла сохранения...", ConsoleColor.DarkRed);
            Console.WriteLine();
            Console.WriteLine("  Контрольная сумма не совпадает.");
            Console.WriteLine("  Данные повреждены или принадлежат другой сессии.");
            Console.WriteLine("  Открытие невозможно.");
            ConsoleUI.Pause();
        }
    }
}