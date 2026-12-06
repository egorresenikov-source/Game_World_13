using System.Collections.Generic;
using Game_World_13.Equipment.Artifacts;

namespace Game_World_13.Data
{
    // База артефактов. ПУСТА в текущей версии.
    // Артефакты не добавляются сюда, пока не будут готовы контейнеры и аномалии.

    public static class ArtifactDatabase
    {
        private static readonly Dictionary<string, ArtifactData> _artifacts = new();

        // Намеренно пусто. Наполним, когда введём артефакты в игру.
        // А это будет неизвестно когда... У нас в команде одна скрытая лентяйка есть...
        // Та иди ты.
        // Фу как не пристойно... 
        // Она мне после верхнего комментария по дискорду кучу текстовых сообщений прислала... Знайте... Она очень злая... Надо дисклеймер будет сделать... Присутствует очень злая программистка...

        public static ArtifactData? Get(string id)
            => _artifacts.TryGetValue(id, out var a) ? a : null;

        public static List<ArtifactData> GetAll() => new(_artifacts.Values);
    }
}