namespace VetClinic.Common.Models;

// Клас-нащадок №1: Собака наслідується від Animal
public class Dog : Animal
{
    private static readonly string[] Names = { "Рекс", "Барон", "Джек", "Макс", "Чарлі", "Бім", "Том", "Роккі" };
    private static readonly string[] Breeds = { "Німецька вівчарка", "Лабрадор", "Хаскі", "Коргі", "Бігль", "Доберман" };
    private static readonly string[] Levels = { "Базовий", "Середній", "Просунутий", "Експерт" };

    public string Breed { get; set; } = string.Empty;
    public bool IsVaccinated { get; set; }
    public string TrainingLevel { get; set; } = "Базовий";

    public Dog() : base()
    {
    }

    public Dog(string name, int age, double weightKg, string breed, bool isVaccinated, string trainingLevel = "Базовий")
        : base(name, age, weightKg)
    {
        Breed = breed;
        IsVaccinated = isVaccinated;
        TrainingLevel = trainingLevel;
    }

    // ЛР №2: Статичний фабричний метод для генерації випадкового об'єкта (потокобезпечний Random.Shared)
    public static Dog CreateNew()
    {
        var rnd = Random.Shared;
        string name = $"{Names[rnd.Next(Names.Length)]}-{rnd.Next(100, 999)}";
        int age = rnd.Next(1, 15);
        double weight = Math.Round(3.0 + rnd.NextDouble() * 42.0, 1);
        string breed = Breeds[rnd.Next(Breeds.Length)];
        bool vaccinated = rnd.Next(2) == 1;
        string level = Levels[rnd.Next(Levels.Length)];
        return new Dog(name, age, weight, breed, vaccinated, level);
    }

    public override string MakeSound() => "Гав-гав!";

    public override string GetDescription()
    {
        string vaccineStatus = IsVaccinated ? "вакциновано" : "не вакциновано";
        return $"Собака {base.GetDescription()}, порода: {Breed}, {vaccineStatus}, дресирування: {TrainingLevel}";
    }
}
