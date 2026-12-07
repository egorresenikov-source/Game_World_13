namespace Game_World_13.Mechanics.Equipment
{
    // Слот экипировки. Куда можно надеть предмет.
    public enum EquipmentSlot
    {
        None,       // Не экипируется
        Torso,      // Торс: куртка, бронежилет
        Legs,       // Ноги: штаны
        Feet,       // Ступни: кроссовки, ботинки
        Socks,      // Носки
        MainHand,   // Основная рука: оружие
        OffHand,    // Вторая рука
        Back,       // Спина: рюкзак

        // На будущее:
        // Head,      // Голова
        // Gloves,    // Перчатки
        // Belt,      // Пояс
    }
}