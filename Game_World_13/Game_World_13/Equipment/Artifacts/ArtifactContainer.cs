namespace Game_World_13.Equipment.Artifacts
{
    // Контейнер для артефактов. Прототип: свинцовые контейнеры Сталкера.
    // В текущей версии не встречается в игре.

    public class ArtifactContainer
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Сколько артефактов вмещает.
        public int Capacity { get; set; } = 1;

        // Уровень защиты. Снижает порчу и излучение артефактов внутри.
        // 0 — без защиты, 100 — полная изоляция.

        public int ProtectionLevel { get; set; }

        // Вес пустого контейнера в кг.
        public double Weight { get; set; }

        // Содержимое. Пусто, пока контейнеры не введены в игру.
        public List<ArtifactData> Contents { get; set; } = new();
    }
}