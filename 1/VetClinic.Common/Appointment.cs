using System.Text.Json.Serialization;

namespace VetClinic.Common;

// Делегат: описує сигнатуру обробника події завершення прийому
public delegate void AppointmentCompletedHandler(Appointment appointment, string message);

public class Appointment : IEntity
{
    public Guid Id { get; set; }
    public Guid AnimalId { get; set; }
    public Guid VeterinarianId { get; set; }
    public DateTime Date { get; set; }
    public string Reason { get; set; } = string.Empty;
    public decimal Price { get; set; }

    // Змінити статус можна лише методом Complete()
    [JsonInclude]
    public bool IsCompleted { get; private set; }

    // Подія: виникає після завершення прийому
    public event AppointmentCompletedHandler? Completed;

    // Конструктор без параметрів
    public Appointment()
    {
        Id = Guid.NewGuid();
    }

    // Конструктор з параметрами
    public Appointment(Guid animalId, Guid veterinarianId, DateTime date, string reason, decimal price) : this()
    {
        AnimalId = animalId;
        VeterinarianId = veterinarianId;
        Date = date;
        Reason = reason;
        Price = price;
    }

    // Метод: завершує прийом і викликає подію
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
