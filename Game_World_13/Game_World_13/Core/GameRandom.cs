using System;

namespace Game_World_13.Core
{
    // Система случайных чисел для игры

    public static class GameRandom
    {
        private static readonly Random _random = new Random();

        // Случайное число от min до max (включительно)
 
        public static int Next(int min, int max)
        {
            return _random.Next(min, max + 1);
        }

        // Случайное число от 1 до max (включительно)

        public static int Next(int max)
        {
            return _random.Next(1, max + 1);
        }

        // Проверка процента (0-100). Возвращает true, если случайное число <= percent

        public static bool Chance(int percent)
        {
            return _random.Next(1, 101) <= percent;
        }

        // Случайный элемент массива

        public static T Pick<T>(T[] array)
        {
            return array[_random.Next(array.Length)];
        }
    }
}
