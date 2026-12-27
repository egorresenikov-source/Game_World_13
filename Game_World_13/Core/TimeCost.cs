namespace Game_World_13.Core
{
    // Стоимость действий в минутах. Крутить баланс здесь.
    public static class TimeCost
    {
        // Мир
        public const int MoveBetweenZones = 5;      // было 60 = много, очень много, теперь всё в минутах... Ура!!!
        public const int SearchZone = 10;
        public const int Wait = 60;
        public const int Sleep = 8 * 60;

        // Предметы
        public const int TakeItem = 1;
        public const int PutItem = 1;
        public const int DropItem = 1;
        public const int MoveItem = 1;
        public const int UseItem = 3;
        public const int EquipItem = 2;
        public const int UnequipItem = 1;

        // Обслуживание
        public const int RepairClothing = 20;
        public const int LoadMagazine = 1;
        public const int UnloadMagazine = 1;
        public const int InsertMagazine = 1;
        public const int EjectMagazine = 1;

        // Системы бункера
        public const int ToggleGenerator = 1;
        public const int Refuel = 5;
        public const int RepairMachine = 30;
    }
}