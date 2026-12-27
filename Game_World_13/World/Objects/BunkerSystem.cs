using System.Linq;
using Game_World_13.Core;
using Game_World_13.Effects;
using Game_World_13.Mechanics.Level_Player.Character;
using Game_World_13.World.Locations;

namespace Game_World_13.World.Objects
{
    // Энергия, расход, износ и обслуживание установок. Крутить баланс здесь.
    public static class BunkerSystem
    {
        private const double BaseConsumption = 0.2;       // л/ч
        private const double PerSystemConsumption = 0.1;  // л/ч за каждую целую систему
        private const double LeakMultiplier = 1.5;        // генератор прочнее половины не течёт

        private const int GeneratorWear = 1;
        private const int AirlockWearPowered = 1;
        private const int AirlockWearUnpowered = 3;

        private const double CanisterLiters = 10;
        private const int RepairAmount = 25;
        private const string RepairMaterial = "metal";
        private const string FuelItem = "fuel_canister";

        public static IEnumerable<Machine> All(Location location)
            => location.Zones.SelectMany(z => z.Machines);

        public static Machine? Generator(Location location)
            => All(location).FirstOrDefault(m => m.Kind == MachineKind.Generator);

        public static bool HasPower(Location location)
        {
            var g = Generator(location);
            return g != null && g.IsRunning && g.IsIntact && g.Fuel > 0;
        }

        // Текущий расход, л/ч. Без энергии — ноль.
        public static double Consumption(Location location)
        {
            if (!HasPower(location)) return 0;

            var g = Generator(location)!;
            int systems = All(location).Count(m => m.Kind != MachineKind.Generator && m.IsIntact);
            double rate = BaseConsumption + systems * PerSystemConsumption;

            if (g.Durability * 2 < g.MaxDurability) rate *= LeakMultiplier;
            return rate;
        }

        // Один час работы бункера.
        public static void TickHour(Location location)
        {
            bool powered = HasPower(location);
            double rate = Consumption(location);

            foreach (var airlock in All(location).Where(m => m.Kind == MachineKind.Airlock))
                airlock.ApplyWear(powered ? AirlockWearPowered : AirlockWearUnpowered);

            if (!powered) return;

            var g = Generator(location)!;
            g.Fuel = Math.Max(0, Math.Round(g.Fuel - rate, 3));
            g.ApplyWear(GeneratorWear);

            if (g.Fuel <= 0 || !g.IsIntact) g.IsRunning = false;
        }

        // Строки состояния для шапки. Пусто, если в локации нет генератора.
        public static string? PowerLine(Location location)
        {
            var g = Generator(location);
            if (g == null) return null;

            string state = !g.IsIntact ? "разобран" : HasPower(location) ? "работает" : "стоит";
            return $"Энергия: {state}, Топливо {g.Fuel:0.##}/{g.FuelCapacity:0.##} л, Расход {Consumption(location):0.##} л/ч";
        }

        public static string? AirlockLine(Location location)
        {
            var a = All(location).FirstOrDefault(m => m.Kind == MachineKind.Airlock);
            return a == null ? null : $"Шлюз {a.Durability}/{a.MaxDurability}";
        }

        // Операции. Каждая возвращает, получилось ли, и текст для игрока.

        public static (bool Ok, string Message) Start(PlayerCharacter c, Machine g)
        {
            if (g.IsRunning) return (false, "Генератор уже работает.");
            if (!g.IsIntact) return (false, "Запускать нечего: генератор разобран. Сначала ремонт.");
            if (g.Fuel <= 0) return (false, "Бак пуст. Без топлива не запустить.");

            GameTime.Advance(c, TimeCost.ToggleGenerator);
            g.IsRunning = true;
            return (true, "Генератор заработал.");
        }

        public static (bool Ok, string Message) Stop(PlayerCharacter c, Machine g)
        {
            if (!g.IsRunning) return (false, "Генератор и так стоит.");

            GameTime.Advance(c, TimeCost.ToggleGenerator);
            g.IsRunning = false;
            return (true, "Генератор остановлен.");
        }

        public static (bool Ok, string Message) Refuel(PlayerCharacter c, Machine g)
        {
            if (!c.Inventory.Has(FuelItem)) return (false, "Нет канистры с топливом.");
            if (g.Fuel >= g.FuelCapacity) return (false, "Бак уже полон.");

            GameTime.Advance(c, TimeCost.Refuel);
            c.Inventory.Remove(FuelItem, 1);

            double before = g.Fuel;
            g.Fuel = Math.Min(g.FuelCapacity, g.Fuel + CanisterLiters);
            return (true, $"Залито {g.Fuel - before:0.##} л.");
        }

        public static int RepairDifficulty(Machine m) => m.Kind == MachineKind.Generator ? 8 : 7;

        public static (bool Ok, string Message) Repair(PlayerCharacter c, Machine m)
        {
            if (m.Durability >= m.MaxDurability) return (false, "Чинить нечего.");
            if (!c.Inventory.Has(RepairMaterial)) return (false, "Нужен металл.");

            // Металл расходуется при любом исходе.
            c.Inventory.Remove(RepairMaterial, 1);
            bool success = CheckSystem.Try(c, Characteristic.TECH, EffectContext.Repair, RepairDifficulty(m));
            GameTime.Advance(c, TimeCost.RepairMachine);

            if (!success) return (false, "Не вышло. Металл испорчен.");

            m.Repair(RepairAmount);
            return (true, $"Починено: {m.Name}, {m.Durability}/{m.MaxDurability}.");
        }
    }
}
