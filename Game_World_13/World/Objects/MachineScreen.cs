using System.Linq;
using Game_World_13.Core;
using Game_World_13.Effects;
using Game_World_13.Mechanics.HP;
using Game_World_13.Mechanics.Level_Player.Character;
using Game_World_13.World.Locations;

namespace Game_World_13.World.Objects
{
    // Экран управления системами бункера.
    public static class MachineScreen
    {
        public static void Show(PlayerCharacter c, Location location)
        {
            while (true)
            {
                Console.Clear();
                ConsoleUI.WriteHeader("Системы бункера");
                Console.WriteLine($"  {GameTime.Clock(c)}");

                string? power = BunkerSystem.PowerLine(location);
                if (power != null) Console.WriteLine($"  {power}");
                Console.WriteLine();

                var machines = BunkerSystem.All(location).ToList();
                var options = machines
                    .Select(m => $"{m.Name} — {m.Durability}/{m.MaxDurability}")
                    .Concat(new[] { "Назад" })
                    .ToArray();

                int choice = ConsoleUI.ShowMenu("Установка", options);
                if (choice == machines.Count) return;

                Operate(c, machines[choice]);
                if (HealthSystem.IsDead(c)) return;
            }
        }

        private static void Operate(PlayerCharacter c, Machine m)
        {
            var actions = new List<(string Label, Func<(bool Ok, string Message)> Run)>();

            if (m.Kind == MachineKind.Generator)
            {
                if (m.IsRunning) actions.Add(("Остановить", () => BunkerSystem.Stop(c, m)));
                else actions.Add(("Пустить", () => BunkerSystem.Start(c, m)));

                actions.Add(("Заправить канистрой", () => BunkerSystem.Refuel(c, m)));
            }

            actions.Add(("Починить (металл)", () => BunkerSystem.Repair(c, m)));

            ConsoleUI.WriteHeader(m.Name);
            if (m.Durability < m.MaxDurability)
                Console.WriteLine("  " + CheckSystem.Describe(c, Characteristic.TECH, EffectContext.Repair,
                    BunkerSystem.RepairDifficulty(m)));

            var options = actions.Select(a => a.Label).Concat(new[] { "Назад" }).ToArray();
            int choice = ConsoleUI.ShowMenu("Действие", options);
            if (choice == actions.Count) return;

            var result = actions[choice].Run();
            ConsoleUI.WriteLineColored($"  {result.Message}", result.Ok ? ConsoleColor.Green : ConsoleColor.DarkYellow);
            ConsoleUI.Pause();
        }
    }
}
