namespace VetClinic.Common;


public class Veterinarian : Person
{
    public string Specialization { get; set; } = string.Empty;
    public int ExperienceYears { get; set; }
    public string LicenseNumber { get; set; } = string.Empty;

    public Veterinarian() { }


    public Veterinarian(string firstName, string lastName, string specialization,
        int experienceYears, string licenseNumber) : base(firstName, lastName)
    {
        Specialization = specialization;
        ExperienceYears = experienceYears;
        LicenseNumber = licenseNumber;
    }

    public override string GetInfo() =>
        $"{base.GetInfo()}, {Specialization}, стаж (років): {ExperienceYears}, ліцензія {LicenseNumber}";
}
