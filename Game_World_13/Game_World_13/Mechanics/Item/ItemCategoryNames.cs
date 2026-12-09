namespace Game_World_13.Mechanics.Item
{
    // Русские названия категорий предметов.
    public static class ItemCategoryNames
    {
        public static string GetName(ItemCategory category) => category switch
        {
            ItemCategory.Consumable => "Расходники",
            ItemCategory.Medicine => "Медицина",
            ItemCategory.Weapon => "Оружие",
            ItemCategory.Ammunition => "Боеприпасы",
            ItemCategory.Armor => "Броня",
            ItemCategory.Cloth => "Одежда",
            ItemCategory.Mask => "Маски",
            ItemCategory.Artifact => "Артефакты",
            ItemCategory.Resource => "Материалы",
            ItemCategory.Tool => "Инструменты",
            ItemCategory.Furniture => "Мебель",
            ItemCategory.Magazine => "Обоймы",
            _ => category.ToString()
        };
    }
}