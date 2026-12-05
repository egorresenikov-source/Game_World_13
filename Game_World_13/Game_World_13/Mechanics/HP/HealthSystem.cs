using System;
using Game_World_13.Mechanics.Level_Player.Character;

namespace Game_World_13.Mechanics.HP
{
    public static class HealthSystem
    {
        // Лечит. Возвращает, сколько HP реально восстановлено.
        public static int Heal(PlayerCharacter c, int amount)
        {
            if (amount <= 0) return 0;
            int before = c.HP;
            c.HP = Math.Min(c.MaxHP, c.HP + amount);
            return c.HP - before;
        }

        // Наносит урон. Возвращает, сколько HP реально потеряно.
        public static int Damage(PlayerCharacter c, int amount)
        {
            if (amount <= 0) return 0;
            int before = c.HP;
            c.HP = Math.Max(0, c.HP - amount);
            return before - c.HP;
        }

        public static bool IsDead(PlayerCharacter c) => c.HP <= 0;
    }
}