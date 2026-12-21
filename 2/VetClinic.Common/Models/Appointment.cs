namespace VetClinic.Common.Models;

public delegate void AppointmentNotificationHandler(Appointment appointment, string message);

// Незалежний клас №2: Запис на прийом
public class Appointment : IEntity
{
    private static readonly string[] Diagnoses =
    {
        "Плановий огляд",
        "Вакцинація",
        "Чистка зубів",
        "Огляд дерматолога",
        "Аналіз крові",
        "Обробка від паразитів"
    };

    public static readonly double LoyalClientDiscountPercent = 10.0;
    public event AppointmentNotificationHandler? StatusChanged;

    public Guid Id { get; set; }
    public Guid AnimalId { get; set; }
    public Guid VeterinarianId { get; set; }
    public DateTime VisitDate { get; set; }
    public string Diagnosis { get; set; } = string.Empty;
    public double Cost { get; set; }

    public Appointment()
    {
        Id = Guid.NewGuid();
        VisitDate = DateTime.Now;
    }

    public Appointment(Guid animalId, Guid veterinarianId, DateTime visitDate, string diagnosis, double cost) : this()
    {
        AnimalId = animalId;
        VeterinarianId = veterinarianId;
        VisitDate = visitDate;
        Diagnosis = diagnosis;
        Cost = cost;
    }

    // ЛР №2: Статичний фабричний метод
    public static Appointment CreateNew()
    {
        var rnd = Random.Shared;
        return new Appointment(
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.Now.AddDays(-rnd.Next(0, 365)),
            Diagnoses[rnd.Next(Diagnoses.Length)],
            Math.Round(250.0 + rnd.NextDouble() * 2750.0, 2)
        );
    }

    public void UpdateDiagnosis(string newDiagnosis, double newCost)
    {
        Diagnosis = newDiagnosis;
        Cost = newCost;
        StatusChanged?.Invoke(this, $"Оновлено діагноз на '{Diagnosis}', нова вартість: {Cost:F2} грн");
    }

    public static double CalculateDiscountedCost(double originalCost)
    {
        return originalCost * (1.0 - LoyalClientDiscountPercent / 100.0);
    }
}
