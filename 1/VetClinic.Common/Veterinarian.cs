namespace VetClinic.Common;

// Наслідування: ветеринар є людиною
public class Veterinarian : Person
{
    public string Specialization { get; set; } = string.Empty;
    public int ExperienceYears { get; set; }
    public string LicenseNumber { get; set; } = string.Empty;

    // Конструктор без параметрів
    public Veterinarian() { }

    // Конструктор з параметрами
    public Veterinarian(string firstName, string lastName, string specialization,
        int experienceYears, string licenseNumber) : base(firstName, lastName)
    {
        Specialization = specialization;
        ExperienceYears = experienceYears;
        LicenseNumber = licenseNumber;
    }

    // Перевизначений метод
    public override string GetInfo() =>
        $"{base.GetInfo()}, {Specialization}, стаж (років): {ExperienceYears}, ліцензія {LicenseNumber}";
}
