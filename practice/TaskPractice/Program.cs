using System;

namespace Program
{
    public static class GameSettings
    {
        public const string GAME_NAME = "Game Arena";
        public static readonly DateTime START_TIME;

        public static void PrintInfo()
        {
            Console.WriteLine(GAME_NAME, START_TIME);
        }

    }

    public class Player
    {
        private string _name;
        private int _score;

        public string Name {return _name };
    }
}

