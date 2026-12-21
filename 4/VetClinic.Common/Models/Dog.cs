namespace VetClinic.Common.Models;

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

    public static Dog CreateNew()
    {
        var rnd = Random.Shared;
        return new Dog(
            $"{Names[rnd.Next(Names.Length)]}-{rnd.Next(100, 999)}",
            rnd.Next(1, 15),
            Math.Round(3.0 + rnd.NextDouble() * 42.0, 1),
            Breeds[rnd.Next(Breeds.Length)],
            rnd.Next(2) == 1,
            Levels[rnd.Next(Levels.Length)]);
    }

    public override string MakeSound() => "Гав-гав!";

    public override string GetDescription()
    {
        string vaccineStatus = IsVaccinated ? "вакциновано" : "не вакциновано";
        return $"Собака {base.GetDescription()}, порода: {Breed}, {vaccineStatus}, дресирування: {TrainingLevel}";
    }
}
