using System;
namespace FootballApp.Models
{



    public class Footballer
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Patronymic { get; set; }
        public string Nationality { get; set; }
        public int Height { get; set; }
        public int Weight { get; set; }
        public DateTime BirthDate { get; set; }
        public string Phone { get; set; }
        public string Team { get; set; }
        public int Number { get; set; }
        public string Position { get; set; }
        public int Goals { get; set; }
        public int Matches { get; set; }
    }
}