using System;
using System.Threading;
using Game_World_13.Mechanics.Level_Player.Character;
using Game_World_13.Players;

namespace Game_World_13.Core
{
    // Состояние оболочки и два независимых канала порчи.
    public static class ShellState
    {
        public static bool CursedSession { get; private set; }

        // Порча интерфейса. Только проклятая сессия.
        public static int UiCorruption => CursedSession ? 6 : 0;

        // Порча мира: описания, предметы, враги, локации. Все режимы.
        public static int WorldCorruption(PlayerCharacter c)
            => Math.Clamp(100 - c.Stability, 0, 100);

        public static void BeginCursedSession()
        {
            CursedSession = true;
            MetaState.MarkAnomaly();
        }

        public static void EndCursedSession() => CursedSession = false;

        // Аварийное прерывание: сообщение и закрытие процесса.
        public static void Crash()
        {
            Console.Clear();
            Console.CursorVisible = false;
            Console.WriteLine();
            ConsoleUI.WriteLineColored("  Аварийное прерывание сессии...", ConsoleColor.DarkRed);
            Thread.Sleep(1400);
            Environment.Exit(0);
        }
    }
}