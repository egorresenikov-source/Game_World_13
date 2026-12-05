using System;
using System.Collections.Generic;
using System.Linq;
using Game_World_13.Core;
using Game_World_13.Data;

namespace Game_World_13.Mechanics.Level_Player.Character
{
    // Проверка доступа к режимам сложности.
    public static class DifficultyGate
    {
        public static bool IsAvailable(Difficulty difficulty)
            => !DifficultyDatabase.GetDifficulty(difficulty).IsLocked;

        public static List<DifficultyData> GetAvailable()
            => DifficultyDatabase.GetAll().Where(d => !d.IsLocked).ToList();

        // Отказ доступа.
        public static void ShowDenial(Difficulty difficulty)
        {
            var data = DifficultyDatabase.GetDifficulty(difficulty);

            Console.WriteLine();
            ConsoleUI.WriteSeparator();
            foreach (string line in data.LockMessage.Split('\n'))
                ConsoleUI.WriteLineColored($"  {line}", ConsoleColor.DarkRed);
            ConsoleUI.WriteSeparator();
            ConsoleUI.Pause();
        }
    }
}