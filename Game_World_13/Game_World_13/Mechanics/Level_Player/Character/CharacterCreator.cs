using System;
using System.Collections.Generic;
using System.Linq;
using Game_World_13.Mechanics.Economy;
using Game_World_13.Core;
using Game_World_13.Data;
using Game_World_13.Effects;

namespace Game_World_13.Mechanics.Level_Player.Character
{
    // Создание персонажа: ручное и режим «Хаос».
    // Возвращает готового персонажа или null (игрок отказался).

    public static class CharacterCreator
    {
        // Взаимно исключающие пары черт (по Id)
        private static readonly (string, string)[] ExclusivePairs = new[]
        {
            ("strongman", "weakling"),
            ("acrobat", "clumsy"),
            ("cold_mind", "anxiety"),
            ("stable_psyche", "fragile_psyche"),
            ("implant_adapted", "implant_rejection")
        };

        // ТОЧКА ВХОДА
        public static PlayerCharacter? Create(CreationMethod method)
        {
            while (true)
            {
                PlayerCharacter? character = method == CreationMethod.Manual
                    ? BuildManual()
                    : BuildChaos();

                // Сессия перехвачена — персонаж не создан
                if (character == null) return null;

                ShowSummary(character);

                int choice = ConsoleUI.ShowMenu("Подтверждение", new[]
                {
                    "Принять персонажа",
                    "Пересоздать",
                    "Выйти в главное меню"
                });

                if (choice == 0) return character;
                if (choice == 2) return null;
                // choice == 1 → цикл повторяется
            }
        }

        // СБОРКА ПЕРСОНАЖА
        private static PlayerCharacter? BuildManual()
        {
            Console.Clear();
            ConsoleUI.WriteHeader("Ручное создание");

            var c = new PlayerCharacter { CreationMethod = CreationMethod.Manual };

            c.Name = ConsoleUI.ReadString("Имя персонажа");
            c.Gender = PickGender();
            c.Race = PickRace();
            ApplyRaceStats(c);
            c.Difficulty = PickDifficulty();

            // Выбрана Проклятая судьба — оболочка перехватила управление
            if (ShellState.CursedSession) return null;

            PickTraits(c);
            c.ApplyTraitEffects();

            return c;
        }

        private static PlayerCharacter? BuildChaos()
        {
            Console.Clear();
            ConsoleUI.WriteHeader("Режим «Хаос»");
            Console.WriteLine("Пол, раса, сложность и черты будут определены случайно.");
            Console.WriteLine();

            var c = new PlayerCharacter { CreationMethod = CreationMethod.Chaos };

            c.Name = ConsoleUI.ReadString("Имя персонажа");
            c.Gender = GameRandom.Chance(50) ? Gender.Male : Gender.Female;
            c.Race = GameRandom.Pick(new[] { Race.Human, Race.Shek, Race.Heever, Race.Android });
            ApplyRaceStats(c);

            // Сложность — случайно, с проверкой доступа
            var rolled = GameRandom.Pick(new[]
            {
                Difficulty.Easy, Difficulty.Normal, Difficulty.Hard, Difficulty.CursedFate
            });

            if (!DifficultyGate.IsAvailable(rolled))
            {
                DifficultyGate.ShowDenial(rolled);
                ConsoleUI.WriteLineColored("  Переподключение...", ConsoleColor.DarkGray);
                rolled = GameRandom.Pick(DifficultyGate.GetAvailable()
                    .Select(d => d.Difficulty).ToArray());
            }

            c.Difficulty = rolled;

            // Проклятая судьба выпала случайно — сессия всё равно перехватывается
            if (c.Difficulty == Difficulty.CursedFate)
            {
                ShellState.BeginCursedSession();
                BootSequence.PlayCursedIntro();
                return null;
            }

            RollTraits(c);
            c.ApplyTraitEffects();

            return c;
        }

        // ШАГИ ВЫБОРА
        private static Gender PickGender()
        {
            int choice = ConsoleUI.ShowMenu("Пол", new[] { "Мужской", "Женский", "Случайно" });
            return choice switch
            {
                0 => Gender.Male,
                1 => Gender.Female,
                _ => GameRandom.Chance(50) ? Gender.Male : Gender.Female
            };
        }

        private static Race PickRace()
        {
            var races = RaceDatabase.GetAll();
            string[] options = races.Select(r => $"{r.Name} — {r.Description}").ToArray();
            int choice = ConsoleUI.ShowMenu("Раса", options);
            return races[choice].Race;
        }

        private static Difficulty PickDifficulty()
        {
            var list = DifficultyDatabase.GetAll();
            string[] options = list
                .Select(d => $"{d.Name} (лимит очков: {d.TraitPointsLimit}) — {d.Description}")
                .ToArray();

            while (true)
            {
                Console.Clear();
                int choice = ConsoleUI.ShowMenu("Сложность", options);
                var selected = list[choice];

                // Карантин: режим ещё закрыт
                if (!DifficultyGate.IsAvailable(selected.Difficulty))
                {
                    DifficultyGate.ShowDenial(selected.Difficulty);
                    continue;
                }

                // Проклятая судьба разблокирована — вход в сессию
                if (selected.Difficulty == Difficulty.CursedFate)
                {
                    ShellState.BeginCursedSession();
                    BootSequence.PlayCursedIntro();
                    return selected.Difficulty;
                }

                Console.WriteLine();
                ConsoleUI.WriteLineColored($"«{selected.AtmosphericQuote}»", ConsoleColor.DarkGray);
                ConsoleUI.Pause();

                return selected.Difficulty;
            }
        }

        private static void ApplyRaceStats(PlayerCharacter c)
        {
            var race = RaceDatabase.GetRace(c.Race);
            c.Stats = new Dictionary<Characteristic, int>(race.BaseStats);
        }

        // РУЧНОЙ ВЫБОР ЧЕРТ
        private static void PickTraits(PlayerCharacter c)
        {
            int limit = DifficultyDatabase.GetDifficulty(c.Difficulty).TraitPointsLimit;
            bool cursed = c.Difficulty == Difficulty.CursedFate;

            while (true)
            {
                Console.Clear();
                ConsoleUI.WriteHeader("Выбор черт");

                int spent = c.CalculateTraitPoints();
                Console.WriteLine($"  Очки: {spent} / {limit}   (свободно: {limit - spent})");
                if (cursed)
                    ConsoleUI.WriteLineColored("  Проклятая судьба: положительные черты недоступны.", ConsoleColor.DarkRed);
                Console.WriteLine();

                foreach (var t in c.PositiveTraits)
                    ConsoleUI.WriteLineColored($"  [+] {t.Name} ({t.Cost}) — {t.Description}", ConsoleColor.Green);
                foreach (var t in c.NegativeTraits)
                    ConsoleUI.WriteLineColored($"  [-] {t.Name} ({t.Cost}) — {t.Description}", ConsoleColor.Red);

                Console.WriteLine();
                int choice = ConsoleUI.ShowMenu("Действие", new[]
                {
                    "Добавить положительную черту",
                    "Добавить отрицательную черту",
                    "Убрать черту",
                    "Завершить выбор"
                });

                switch (choice)
                {
                    case 0:
                        if (cursed)
                        {
                            ConsoleUI.WriteLineColored("На этом режиме нельзя брать положительные черты.", ConsoleColor.Red);
                            ConsoleUI.Pause();
                        }
                        else AddTrait(c, TraitType.Positive, limit);
                        break;
                    case 1:
                        AddTrait(c, TraitType.Negative, limit);
                        break;
                    case 2:
                        RemoveTrait(c);
                        break;
                    case 3:
                        return;
                }
            }
        }

        private static void AddTrait(PlayerCharacter c, TraitType type, int limit)
        {
            var pool = type == TraitType.Positive
                ? TraitDatabase.GetPositiveTraits()
                : TraitDatabase.GetNegativeTraits();

            var taken = c.PositiveTraits.Concat(c.NegativeTraits).ToList();
            var available = pool.Where(t => !taken.Any(x => x.Id == t.Id)).ToList();

            if (available.Count == 0)
            {
                ConsoleUI.WriteLineColored("Доступных черт не осталось.", ConsoleColor.DarkYellow);
                ConsoleUI.Pause();
                return;
            }

            string[] options = available
                .Select(t => $"{t.Name} ({t.Cost}) — {t.Description}")
                .Concat(new[] { "Отмена" })
                .ToArray();

            int choice = ConsoleUI.ShowMenu(
                type == TraitType.Positive ? "Положительные черты" : "Отрицательные черты",
                options);

            if (choice == available.Count) return;
            var selected = available[choice];

            if (HasConflict(selected, taken))
            {
                ConsoleUI.WriteLineColored($"Конфликт: «{selected.Name}» несовместима с уже взятой чертой.", ConsoleColor.Red);
                ConsoleUI.Pause();
                return;
            }

            if (type == TraitType.Positive && c.CalculateTraitPoints() + selected.Cost > limit)
            {
                ConsoleUI.WriteLineColored(
                    $"Не хватает очков. Нужно {selected.Cost}, свободно {limit - c.CalculateTraitPoints()}.",
                    ConsoleColor.Red);
                ConsoleUI.Pause();
                return;
            }

            if (type == TraitType.Positive) c.PositiveTraits.Add(selected);
            else c.NegativeTraits.Add(selected);
        }

        private static void RemoveTrait(PlayerCharacter c)
        {
            var all = c.PositiveTraits.Concat(c.NegativeTraits).ToList();
            if (all.Count == 0)
            {
                ConsoleUI.WriteLineColored("Черты не выбраны.", ConsoleColor.DarkYellow);
                ConsoleUI.Pause();
                return;
            }

            string[] options = all
                .Select(t => $"{(t.Type == TraitType.Positive ? "[+]" : "[-]")} {t.Name} ({t.Cost})")
                .Concat(new[] { "Отмена" })
                .ToArray();

            int choice = ConsoleUI.ShowMenu("Убрать черту", options);
            if (choice == all.Count) return;

            var selected = all[choice];
            if (selected.Type == TraitType.Positive) c.PositiveTraits.Remove(selected);
            else c.NegativeTraits.Remove(selected);
        }

        // СЛУЧАЙНЫЕ ЧЕРТЫ (РЕЖИМ ХАОС)
        private static void RollTraits(PlayerCharacter c)
        {
            int limit = DifficultyDatabase.GetDifficulty(c.Difficulty).TraitPointsLimit;

            // 1d6: 1→0, 2→1, 3→2, 4→3, 5→4, 6→4+1d6
            int posRoll = GameRandom.Next(6);
            int posCount = posRoll == 6 ? 4 + GameRandom.Next(6) : posRoll - 1;

            // 1d8: 1→0 ... 8→7
            int negCount = GameRandom.Next(8) - 1;

            if (c.Difficulty == Difficulty.CursedFate) posCount = 0;

            // Сначала отрицательные — они освобождают бюджет очков.
            var negPool = TraitDatabase.GetNegativeTraits().ToList();
            for (int i = 0; i < negCount && negPool.Count > 0; i++)
            {
                var t = negPool[GameRandom.Next(0, negPool.Count - 1)];
                negPool.Remove(t);
                if (!HasConflict(t, c.PositiveTraits)) c.NegativeTraits.Add(t);
            }

            // Затем положительные — в рамках лимита сложности.
            var posPool = TraitDatabase.GetPositiveTraits().ToList();
            for (int i = 0; i < posCount && posPool.Count > 0; i++)
            {
                var t = posPool[GameRandom.Next(0, posPool.Count - 1)];
                posPool.Remove(t);

                if (HasConflict(t, c.NegativeTraits)) continue;
                if (c.CalculateTraitPoints() + t.Cost > limit) continue;

                c.PositiveTraits.Add(t);
            }
        }

        private static bool HasConflict(Trait candidate, IEnumerable<Trait> taken)
        {
            foreach (var (a, b) in ExclusivePairs)
            {
                if (candidate.Id == a && taken.Any(t => t.Id == b)) return true;
                if (candidate.Id == b && taken.Any(t => t.Id == a)) return true;
            }
            return false;
        }

        // ИТОГОВЫЙ ЛИСТ.
        public static void ShowSummary(PlayerCharacter c)
        {
            var race = RaceDatabase.GetRace(c.Race);
            var diff = DifficultyDatabase.GetDifficulty(c.Difficulty);

            Console.Clear();
            ConsoleUI.WriteHeader("Лист персонажа");

            Console.WriteLine($"  Имя:       {c.Name}");
            Console.WriteLine($"  Пол:       {(c.Gender == Gender.Male ? "Мужской" : "Женский")}");
            Console.WriteLine($"  Раса:      {race.Name}");
            Console.WriteLine($"  Сложность: {diff.Name}");
            Console.WriteLine($"  Создание:  {(c.CreationMethod == CreationMethod.Manual ? "Ручное" : "Хаос")}");
            Console.WriteLine($"  Кошелёк:   {Currency.Format(c.Credits)}");
            Console.WriteLine();
            ConsoleUI.WriteLineColored($"  {race.SpecialAbility}", ConsoleColor.DarkCyan);
            Console.WriteLine();

            // Характеристики: база → с чертами
            ConsoleUI.WriteLineColored("  Характеристики:", ConsoleColor.Cyan);
            foreach (Characteristic stat in Enum.GetValues<Characteristic>())
            {
                int baseVal = c.Stats.ContainsKey(stat) ? c.Stats[stat] : 0;
                int eff = EffectCalculator.GetStat(c, stat);
                string line = $"    {StatName(stat)}: {baseVal}";
                if (eff != baseVal) line += $" → {eff}";
                Console.WriteLine(line);
            }
            Console.WriteLine($"    HP: {c.MaxHP}");
            Console.WriteLine($"    Грузоподъёмность: {c.GetMaxCarryWeight()} кг");
            Console.WriteLine();

            // Множители
            var multipliers = new (string Label, EffectType Type)[]
            {
            ("Расход еды/воды", EffectType.ConsumptionPercent),
            ("Накопление усталости", EffectType.FatigueRatePercent),
            ("Лечение едой", EffectType.FoodHealPercent),
            ("Время крафта", EffectType.CraftTimePercent)
            };
            bool shown = false;
            foreach (var m in multipliers)
            {
                int p = EffectCalculator.GetMultiplierPercent(c, m.Type);
                if (p == 100) continue;
                if (!shown) { ConsoleUI.WriteLineColored("  Множители:", ConsoleColor.Cyan); shown = true; }
                Console.WriteLine($"    {m.Label}: {p}%");
            }

            // Сопротивления
            shown = false;
            foreach (EffectContext ctx in Enum.GetValues<EffectContext>())
            {
                int p = EffectCalculator.GetPercent(c, EffectType.ResistancePercent, ctx);
                if (p == 0) continue;
                if (!shown) { ConsoleUI.WriteLineColored("  Сопротивления:", ConsoleColor.Cyan); shown = true; }
                Console.WriteLine($"    {EffectContextNames.GetName(ctx)}: {(p > 0 ? "+" : "")}{p}%");
            }

            // Бонусы к проверкам
            shown = false;
            foreach (EffectContext ctx in Enum.GetValues<EffectContext>())
            {
                int b = EffectCalculator.GetCheckBonus(c, ctx);
                if (b == 0) continue;
                if (!shown) { ConsoleUI.WriteLineColored("  Бонусы к проверкам:", ConsoleColor.Cyan); shown = true; }
                Console.WriteLine($"    {EffectContextNames.GetName(ctx)}: {(b > 0 ? "+" : "")}{b} ({b * 5:+0;-0}%)");
            }
            Console.WriteLine();

            // Черты
            if (c.PositiveTraits.Count > 0)
            {
                ConsoleUI.WriteLineColored("  Положительные черты:", ConsoleColor.Green);
                foreach (var t in c.PositiveTraits)
                    Console.WriteLine($"    {t.Name} ({t.Cost}) — {t.Description}");
            }
            if (c.NegativeTraits.Count > 0)
            {
                ConsoleUI.WriteLineColored("  Отрицательные черты:", ConsoleColor.Red);
                foreach (var t in c.NegativeTraits)
                    Console.WriteLine($"    {t.Name} ({t.Cost}) — {t.Description}");
            }
            if (c.PositiveTraits.Count == 0 && c.NegativeTraits.Count == 0)
                ConsoleUI.WriteLineColored("  Черты отсутствуют.", ConsoleColor.DarkGray);

            Console.WriteLine();
            Console.WriteLine($"  Очки черт: {c.CalculateTraitPoints()} / {diff.TraitPointsLimit}");
            ConsoleUI.WriteSeparator();

            var quoteColor = c.Difficulty == Difficulty.CursedFate ? ConsoleColor.DarkRed : ConsoleColor.DarkGray;
            ConsoleUI.WriteLineColored($"  «{diff.AtmosphericQuote}»", quoteColor);
        }

        private static string StatName(Characteristic stat) => stat switch
        {
            Characteristic.STR => "СИЛ",
            Characteristic.DEX => "ЛОВ",
            Characteristic.INT => "ИНТ",
            Characteristic.TECH => "ТЕХ",
            Characteristic.CHA => "ХАР",
            Characteristic.WILL => "ВОЛ",
            _ => stat.ToString()
        };
    }
}