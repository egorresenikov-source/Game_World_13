namespace Game_World_13.Mechanics.Equipment
{
    public static class EquipmentSlotNames
    {
        public static string GetName(EquipmentSlot slot) => slot switch
        {
            EquipmentSlot.None => "—",
            EquipmentSlot.Torso => "Торс",
            EquipmentSlot.Legs => "Ноги",
            EquipmentSlot.Feet => "Ступни",
            EquipmentSlot.Socks => "Носки",
            EquipmentSlot.MainHand => "Основная рука",
            EquipmentSlot.OffHand => "Вторая рука",
            EquipmentSlot.Back => "Спина",
            _ => slot.ToString()
        };
    }
}