namespace VetClinic.Common.Models;

// Базовий інтерфейс для ідентифікації сутностей у CRUD-сервісі
public interface IEntity
{
    Guid Id { get; set; }
}
