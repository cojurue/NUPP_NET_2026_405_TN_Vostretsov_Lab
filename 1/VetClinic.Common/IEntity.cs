namespace VetClinic.Common;

// Інтерфейс: усе, що зберігається в CRUD сервісі, має унікальний Id
public interface IEntity
{
    Guid Id { get; set; }
}
