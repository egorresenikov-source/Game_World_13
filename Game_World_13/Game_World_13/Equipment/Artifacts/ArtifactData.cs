namespace Game_World_13.Equipment.Artifacts
{
    // Артефакт. НЕ является обычным предметом инвентаря.
    // Хранится только в ArtifactContainer. В текущей версии не встречается в игре.
    // Прототип: трилогия Сталкер.

    public class ArtifactData
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Вес в кг. Учитывается только вместе с контейнером. (Надо поменять... У контейнера свой вес у артефакта свой и это всё складывается...)
        // В дискорд писать об этом можешь, а не код засорять?
        // Так будет не интересно.
        public double Weight { get; set; }

        public ArtifactRarity Rarity { get; set; }

        // Количество слотов инвентаря. Всегда 0 — артефакты не занимают слоты.
        public int Slots { get; set; } = 0;

        // Требует ли стабилизированного контейнера.
        public bool RequiresContainer { get; set; } = true;

        // Деградация в час вне контейнера. 0 — не деградирует.
        public int DegradationPerHour { get; set; }

        // Излучение в час вне контейнера (вред персонажу).
        public int RadiationPerHour { get; set; }

        // Бонусы и побочные эффекты добавим, когда введём артефакты в игру.
        // Я подумаю над деградацией артефактов... Может и не будет этого... Ещё под вопросом излучение вне контейнера...
        // Иди к чёрту.
        // Пока что не хочу... Иди пахай дальше... :)
    }
}