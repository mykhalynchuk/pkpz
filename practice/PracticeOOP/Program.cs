using System;
using System.Collections.Generic;

namespace Program
{
    //сатичний клас для налаштувань: не інстанціюється, містить лише статичні члени
    public static class GameSettings
    {
        //const - компіляційна константа (значення відоме на етапі компіляції)
        public const string GAME_NAME = "Tiny Arena";
        // static readonly - значення задається під час виконання (статичним конструктором)
        public static readonly DateTime START_TIME;

        //статичний конструктор виконується лише раз, при першому звернені до класу
        static GameSettings()
        {
            //ініціалізуємо статичне readonly поле 
            START_TIME = DateTime.UtcNow;
        }
    }

    //інтерфейс/ interface - оголошення контракту(без реалізації), який можуть реалізувати класи.
    //тут ми кажемо: "будь який IDamageable має мати TakeDamage і властивість IsAlive"
    public interface IDamageable
    {
        //метод , який має реалізуватися у класах
        void TakeDamage(int amount);
        //властивість (тільки для читання) - також чачтина контракту
        bool IsAlive { get; }
    }

    //Абстрактний базовий клас
    // abstract class - клас, який не можна інстанціювати напряму і може містити абстрактні методи
    public abstract class Entity
    {
        //privat field -внутрішня змінна класу (не доступна зовні)
        private string _name; // приклад поля field

        
        //public property - обгортка над полемб контролює доступ (інкапсуляція)
        //тут get повертає значення, protrcted set дозволяє змінювати Name тільки в похідних класах
        public string Name
        {
            get { return _name; } // get - повертає внутрішнє поле
            protected set { _name = value; } //protected set - змінити можна лише в класі або в похідних
        }
        
        public int X { get; protected set; }
        public int Y { get; protected set; }
    }
    class Program
    {
        static void Main()
        {
            
        }
    }
}

