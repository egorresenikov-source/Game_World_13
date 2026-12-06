using System;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace Game_World_13.Players
{
    public class MetaData
    {
        public int Version { get; set; } = 1;
        public bool CursedFateUnlocked { get; set; }
        public bool TrueEndingSeen { get; set; }
        public int CompletedRuns { get; set; }
        public bool AnomalyDetected { get; set; }
    }

    // Состояние оболочки. Живёт отдельно от персонажей.
    public static class MetaState
    {
        private static readonly string MetaPath = Path.GetFullPath(
            Path.Combine(SaveManager.SavesDirectory, "..", "meta.json"));

        private static readonly MetaData _data = Read();

        public static bool CursedFateUnlocked => _data.CursedFateUnlocked;
        public static bool TrueEndingSeen => _data.TrueEndingSeen;
        public static int CompletedRuns => _data.CompletedRuns;

        // Вызывается из любого места игры по триггеру из тетради... Что за тетрадь?
        // Весёлая... Называется тетрадь смерти и будущей ненависти. :)
        // Хватит засорять код своими комментариями.
        // Неа... :)
        public static void UnlockCursedFate()
        {
            if (_data.CursedFateUnlocked) return;
            _data.CursedFateUnlocked = true;
            Write();
        }

        public static void MarkTrueEnding()
        {
            _data.TrueEndingSeen = true;
            Write();
        }

        private static MetaData Read()
        {
            try
            {
                if (!File.Exists(MetaPath)) return new MetaData();
                return JsonSerializer.Deserialize<MetaData>(File.ReadAllText(MetaPath)) ?? new MetaData();
            }
            catch { return new MetaData(); }
        }

        private static void Write()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(MetaPath)!);
                File.WriteAllText(MetaPath, JsonSerializer.Serialize(_data, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                }));
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine($"  Ошибка записи меты: {ex.Message}");
                Console.ResetColor();
                Console.WriteLine("  Нажмите любую клавишу...");
                Console.ReadKey(true);
            }
        }

        public static bool AnomalyDetected => _data.AnomalyDetected;

        // Фиксируется при входе в проклятую сессию. Переживает перезапуск.
        public static void MarkAnomaly()
        {
            if (_data.AnomalyDetected) return;
            _data.AnomalyDetected = true;
            Write();
        }

        // Полный путь к файлу меты.
        public static string FilePath => MetaPath;

        // Создать файл со значениями по умолчанию, если его ещё нет.
        public static void EnsureExists()
        {
            if (!File.Exists(MetaPath)) Write();
        }
    }
}