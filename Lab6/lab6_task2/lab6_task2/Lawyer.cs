using System;

namespace lab6_task2
{
    public class Lawyer : IPerson, IEnterprise
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Company { get; set; }
        public int ExperienceYears { get; set; }

        public Lawyer(string name, int age, string company, int experienceYears)
        {
            Name = name;
            Age = age;
            Company = company;
            ExperienceYears = experienceYears;
        }

        
        public string GetPersonalInfo() => $"Юрист: {Name}, вік {Age}, досвід {ExperienceYears} років.";
        public string Work() => $"{Name} спеціалізується на супроводі правових питань клієнтів.";

        
        public string GetCompanyInfo() => $"Підприємство: {Company}.";
        public string PerformDuty() => "Займається юридичним супроводом, підготовкою контрактів, представництвом у суді.";

        
        public string PrepareCase() => $"{Name} підготував справу: збір доказів, складання позову.";
        public string GiveLegalAdvice() => $"{Name} дав юридичну консультацію щодо договору.";

        public override string ToString() => $"Юрист — {Name} ({Company})";
    }
}