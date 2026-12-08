namespace Game_World_13.Mechanics.Equipment
{
    public static class EquipmentSlotNames
    {
        public static string GetName(EquipmentSlot slot) => slot switch
        {
            EquipmentSlot.None => "—",
            EquipmentSlot.Head => "Голова",
            EquipmentSlot.Mask => "Лицо",
            EquipmentSlot.InnerTorso => "Внутренний слой",
            EquipmentSlot.OuterTorso => "Внешний слой",
            EquipmentSlot.ArmorTorso => "Броня",
            EquipmentSlot.Legs => "Ноги",
            EquipmentSlot.Socks => "Носки",
            EquipmentSlot.Feet => "Ступни",
            EquipmentSlot.Back => "Спина",
            EquipmentSlot.MainHand => "Основная рука",
            EquipmentSlot.OffHand => "Вторая рука",
            _ => slot.ToString()
        };
    }
}