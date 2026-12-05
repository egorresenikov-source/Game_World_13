using System.Globalization;

namespace Game_World_13.Mechanics.Economy
{
    // Валюта мира. Кред — расчётная единица, веса не имеет.
    public static class Currency
    {
        public const string Name = "Кред";
        public const string Short = "кр.";

        public const string Description =
            "Кред — расчётная единица довоенного реестра.\n\n" +
            "Физической формы не имеет. Существует как запись в распределённом реестре, " +
            "который до сих пор поддерживают уцелевшие узлы связи. " +
            "Никто не знает, кто обслуживает эти узлы. Известно только, что они работают.\n\n" +
            "Корпорации, фракции и торговцы признают креды по одной причине: " +
            "альтернатива — бартер, а бартер не масштабируется.\n\n" +
            "Металл, платы, стабилизаторы — товар. Креды — счёт.";

        private static readonly CultureInfo Ru = CultureInfo.GetCultureInfo("ru-RU");

        //  суммы: 1 250 кр.
        public static string Format(long amount)
        {
            return $"{amount.ToString("N0", Ru)} {Short}";
        }
    }
}