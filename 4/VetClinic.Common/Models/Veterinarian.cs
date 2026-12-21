namespace VetClinic.Common.Models;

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

    public static Veterinarian CreateNew()
    {
        var rnd = Random.Shared;
        return new Veterinarian(
            $"{LastNames[rnd.Next(LastNames.Length)]} {FirstNames[rnd.Next(FirstNames.Length)]}",
            Specs[rnd.Next(Specs.Length)],
            rnd.Next(1, 25));
    }

    public string GetInfo() => $"Лікар {FullName} — {Specialization} (стаж: {YearsOfExperience} р.)";
}
