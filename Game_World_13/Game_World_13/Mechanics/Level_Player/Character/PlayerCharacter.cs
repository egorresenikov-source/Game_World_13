using Game_World_13.Effects;
using System.Collections.Generic;
using System.Linq;

namespace Game_World_13.Mechanics.Level_Player.Character
{
    // Персонаж игрока
    public class PlayerCharacter
    {
        // Идентичность
        public string Name { get; set; }
        public Gender Gender { get; set; }
        public Race Race { get; set; }
        public Difficulty Difficulty { get; set; }
        public CreationMethod CreationMethod { get; set; }

        // Характеристики (0-10)
        public Dictionary<Characteristic, int> Stats { get; set; }

        // Здоровье и состояния
        public int HP { get; set; }
        public int MaxHP { get; set; }
        public int Stability { get; set; }  // Психика (0-100)
        public int Hunger { get; set; }     // Сытость (0-100)
        public int Thirst { get; set; }     // Вода (0-100)
        public int Fatigue { get; set; }    // Усталость (0-100)

        // Черты
        public List<Trait> PositiveTraits { get; set; }
        public List<Trait> NegativeTraits { get; set; }
        public List<string> Phobias { get; set; }

        // Инвентарь (в кг)
        public double CarryWeight { get; set; }
        public List<object> Inventory { get; set; }  // Пока object, потом заменю на Item

        // Ресурсы
        public int Metal { get; set; }

        public PlayerCharacter()
        {
            Stats = new Dictionary<Characteristic, int>();
            PositiveTraits = new List<Trait>();
            NegativeTraits = new List<Trait>();
            Phobias = new List<string>();
            Inventory = new List<object>();

            // Значения по умолчанию
            HP = 20;
            MaxHP = 20;
            Stability = 100;
            Hunger = 100;
            Thirst = 100;
            Fatigue = 0;
            Metal = 0;
        }

        // Характеристика с учётом черт
        public int GetStat(Characteristic stat) => EffectCalculator.GetStat(this, stat);

        // Применить эффекты черт. Вызывать после выбора черт.
        public void ApplyTraitEffects()
        {
            MaxHP = EffectCalculator.GetMaxHp(this);
            HP = MaxHP;
        }

        // Максимальная грузоподъёмность в кг
        public double GetMaxCarryWeight()
        {
            return EffectCalculator.GetCarryWeight(this);
        }

        // Проверка перегруза
        public bool IsOverloaded()
        {
            return CarryWeight > GetMaxCarryWeight();
        }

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
    }
}
