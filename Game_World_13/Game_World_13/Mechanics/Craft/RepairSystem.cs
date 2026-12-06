using System.Collections.Generic;
using Game_World_13.Mechanics.Item;
using Game_World_13.Mechanics.Level_Player.Character;

namespace Game_World_13.Mechanics.Craft
{
    // Прототип ремонта одежды: заплатка из бинта или тряпки при помощи иголки.
    // Броня и оружие будут чиниться отдельно, позже.
    // Я уже запарился делать эту фигню...
    // А ты вообще молчи. Я тут кучу механик сделала.
    // А я придумал...
    // Справедливо.
    // Но вопрос. Где деньги?
    // Меня таким не возьмёшь, любительница китайского риса. Я тебе купил тарелку риса? Ну вот... Сиди и молча кушай, а не возникай по поводу денег... Их нет... :(

    public static class RepairSystem
    {
        // Сколько прочности восстанавливает материал-заплатка.
        private static readonly Dictionary<string, int> PatchValues = new()
        {
            ["rags"] = 25,       // тряпка — грубая, но большая
            ["bandage"] = 15     // бинт — тоньше
        };

        // Попытка починить одежду. Возвращает текст результата (успех или причину отказа).

        public static string RepairClothing(PlayerCharacter c, string clothingId, string materialId)
        {
            var clothing = c.Inventory.Find(clothingId);
            if (clothing == null)
                return "Предмет не найден.";

            if (clothing.Category != ItemCategory.Cloth)
                return "Иголкой с заплаткой чинится только одежда.";

            if (!clothing.HasDurability)
                return "Этот предмет нельзя починить.";

            if (!clothing.IsBroken && clothing.Durability >= clothing.MaxDurability)
                return "Одежда не повреждена.";

            if (!PatchValues.TryGetValue(materialId, out int patchValue))
                return "Этот материал не подходит для заплатки.";

            if (!c.Inventory.Has("needle"))
                return "Нужна иголка, чтобы поставить заплатку.";

            if (!c.Inventory.Has(materialId))
                return "Нет материала для заплатки.";

            // Расходуем материал, иголка остаётся
            c.Inventory.Remove(materialId, 1);
            clothing.Repair(patchValue);

            return $"Заплатка поставлена: {clothing.Name} (+{patchValue} прочности).";
        }

        // Можно ли в принципе починить этот предмет (для показа действия)
        public static bool CanRepair(PlayerCharacter c, ItemData item)
        {
            return item.Category == ItemCategory.Cloth
                   && item.HasDurability
                   && (item.Durability < item.MaxDurability);
        }
    }
}