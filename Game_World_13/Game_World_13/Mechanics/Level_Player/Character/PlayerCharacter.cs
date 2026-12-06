using Game_World_13.Effects;
using Game_World_13.Mechanics.Economy;
using Game_World_13.Data;
using Game_World_13.Mechanics.Inventory;
using Game_World_13.World.Locations;
using System.Collections.Generic;
using System.Linq;

namespace Game_World_13.Mechanics.Level_Player.Character
{
    // Персонаж игрока.
    public class PlayerCharacter
    {
        // Идентичность.
        public string Name { get; set; }
        public Gender Gender { get; set; }
        public Race Race { get; set; }
        public Difficulty Difficulty { get; set; }
        public CreationMethod CreationMethod { get; set; }

        // Характеристики (0-10)
        public Dictionary<Characteristic, int> Stats { get; set; }

        // Здоровье и состояния.
        public int HP { get; set; }
        public int MaxHP { get; set; }
        public int Stability { get; set; }  // Психика (0-100)
        public int Hunger { get; set; }     // Сытость (0-100)
        public int Thirst { get; set; }     // Вода (0-100)
        public int Fatigue { get; set; }    // Усталость (0-100)
        
        // Счётчики голода/жажды (для урона по времени)
        public int HoursWithoutFood { get; set; }
        public int HoursWithoutWater { get; set; }

        // Черты.
        public List<Trait> PositiveTraits { get; set; }
        public List<Trait> NegativeTraits { get; set; }
        public List<string> Phobias { get; set; }

        // Инвентарь.
        public PlayerInventory Inventory { get; set; }

        // Кошелёк.
        public long Credits { get; set; }

        public PlayerCharacter()
        {
            Stats = new Dictionary<Characteristic, int>();
            PositiveTraits = new List<Trait>();
            NegativeTraits = new List<Trait>();
            Phobias = new List<string>();
            Inventory = new PlayerInventory();

            // Значения по умолчанию.
            HP = 20;
            MaxHP = 20;
            Stability = 100;
            Hunger = 100;
            Thirst = 100;
            Fatigue = 0;
            Credits = 0;
        }

        // Начислить креды.
        public void Earn(long amount)
        {
            if (amount > 0) Credits += amount;
        }

        // Списать креды. false — не хватает денег.
        public bool TrySpend(long amount)
        {
            if (amount <= 0 || Credits < amount) return false;
            Credits -= amount;
            return true;
        }

        // Характеристика с учётом черт.
        public int GetStat(Characteristic stat) => EffectCalculator.GetStat(this, stat);

        // Применить эффекты черт. Вызывать после выбора черт.
        public void ApplyTraitEffects()
        {
            MaxHP = EffectCalculator.GetMaxHp(this);
            HP = MaxHP;
        }

        // Максимальная грузоподъёмность в кг.
        public double GetMaxCarryWeight()
        {
            return EffectCalculator.GetCarryWeight(this);
        }

        // Текущий вес.
        public double CurrentWeight => Inventory.TotalWeight;

        // Сколько ещё можно поднять.
        public double FreeWeight => GetMaxCarryWeight() - CurrentWeight;

        public bool IsOverloaded() => CurrentWeight > GetMaxCarryWeight();

        // Подобрать предмет с проверкой веса. false — не влезает.
        public bool TryPickUp(string id, int quantity = 1)
        {
            var item = ItemDatabase.Create(id, quantity);
            if (item.TotalWeight > FreeWeight) return false;

            Inventory.Add(item);
            return true;
        }

        // Выдать предмет без проверки веса (стартовый набор, сюжет)
        public void Give(string id, int quantity = 1)
            => Inventory.Add(ItemDatabase.Create(id, quantity));

        // Подсчёт суммы очков черт (положительные - отрицательные)
        public int CalculateTraitPoints()
        {
            int positive = PositiveTraits.Sum(t => t.Cost);
            int negative = NegativeTraits.Sum(t => t.Cost);
            return positive - negative;
        }

        // Проверка: укладываемся в лимит сложности?
        public bool IsWithinDifficultyLimit()
        {
            return CalculateTraitPoints() <= (int)Difficulty;
        }

        // Положение в мире.
        public Location? CurrentLocation { get; set; }
        public string CurrentZoneId { get; set; } = string.Empty;
        public int TotalHours { get; set; } = 8;

        public Zone? CurrentZone => CurrentLocation?.FindZone(CurrentZoneId);
        public int Day => TotalHours / 24 + 1;
        public int Hour => TotalHours % 24;
    }
}
