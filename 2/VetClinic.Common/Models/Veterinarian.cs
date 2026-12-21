namespace VetClinic.Common.Models;

// Незалежний клас №1: Ветеринар
public class Veterinarian : IEntity
{
    private static readonly string[] LastNames = { "Коваленко", "Бондаренко", "Ткаченко", "Шевченко", "Мельник" };
    private static readonly string[] FirstNames = { "Олена", "Андрій", "Ірина", "Максим", "Наталія" };
    private static readonly string[] Specs = { "Хірург-терапевт", "Кардіолог", "Дерматолог", "Офтальмолог", "Стоматолог" };

    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public int YearsOfExperience { get; set; }

    public Veterinarian()
    {
        Id = Guid.NewGuid();
    }

    public Veterinarian(string fullName, string specialization, int yearsOfExperience) : this()
    {
        FullName = fullName;
        Specialization = specialization;
        YearsOfExperience = yearsOfExperience;
    }

    // ЛР №2: Статичний фабричний метод
    public static Veterinarian CreateNew()
    {
        var rnd = Random.Shared;
        string fullName = $"{LastNames[rnd.Next(LastNames.Length)]} {FirstNames[rnd.Next(FirstNames.Length)]}";
        string spec = Specs[rnd.Next(Specs.Length)];
        int exp = rnd.Next(1, 25);
        return new Veterinarian(fullName, spec, exp);
    }

    public string GetInfo()
    {
        return $"Лікар {FullName} — {Specialization} (стаж: {YearsOfExperience} р.)";
    }
}
