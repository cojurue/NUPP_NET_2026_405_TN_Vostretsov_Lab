using System.Text.Json.Serialization;

namespace VetClinic.Common;

public delegate void AppointmentCompletedHandler(Appointment appointment, string message);

public class Appointment : IEntity
{
    public Guid Id { get; set; }
    public Guid AnimalId { get; set; }
    public Guid VeterinarianId { get; set; }
    public DateTime Date { get; set; }
    public string Reason { get; set; } = string.Empty;
    public decimal Price { get; set; }

    [JsonInclude]
    public bool IsCompleted { get; private set; }

    public event AppointmentCompletedHandler? Completed;

    public Appointment()
    {
        Id = Guid.NewGuid();
    }

    public Appointment(Guid animalId, Guid veterinarianId, DateTime date, string reason, decimal price) : this()
    {
        AnimalId = animalId;
        VeterinarianId = veterinarianId;
        Date = date;
        Reason = reason;
        Price = price;
    }

    public void Complete()
    {
        if (IsCompleted)
        {
            return;
        }

        IsCompleted = true;
        Completed?.Invoke(this, $"Прийом «{Reason}» завершено. До сплати: {Price:F2} грн.");
    }
}
