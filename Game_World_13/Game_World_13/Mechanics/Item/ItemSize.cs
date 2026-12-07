namespace Game_World_13.Mechanics.Item
{
    // Габарит предмета. Контейнер принимает не крупнее своего лимита.
    public enum ItemSize
    {
        Tiny,    // патрон, бинт, иголка
        Small,   // аптечка, еда, нож, пистолет, носки
        Medium,  // бутылка, камень, металл, штаны, кроссовки
        Large,   // куртка, бронежилет, рюкзак
        Huge     // канистра, ящик
    }

    public static class ItemSizeNames
    {
        public static string GetName(ItemSize size) => size switch
        {
            ItemSize.Tiny => "мелочь",
            ItemSize.Small => "малое",
            ItemSize.Medium => "среднее",
            ItemSize.Large => "крупное",
            ItemSize.Huge => "громоздкое",
            _ => size.ToString()
        };
    }
}