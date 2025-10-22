using System;

namespace lab6_task2
{
    public class Engineer : IPerson, IEnterprise
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Company { get; set; }
        public int ProjectsCount { get; set; }

        public Engineer(string name, int age, string company, int projectsCount)
        {
            Name = name;
            Age = age;
            Company = company;
            ProjectsCount = projectsCount;
        }

        
        public string GetPersonalInfo() => $"Інженер: {Name}, вік {Age}, проєктів {ProjectsCount}.";
        public string Work() => $"{Name} розробляє технічні рішення, тестує і впроваджує системи.";

       
        public string GetCompanyInfo() => $"Підприємство: {Company}.";
        public string PerformDuty() => "Розробка систем, проєктування, тестування та підтримка технічних рішень.";

        
        public string DesignSystem() => $"{Name} спроєктував модульну архітектуру продукту.";
        public string RunSimulation() => $"{Name} запустив симуляцію та отримав звіт про продуктивність.";

        public override string ToString() => $"Інженер — {Name} ({Company})";
    }
}