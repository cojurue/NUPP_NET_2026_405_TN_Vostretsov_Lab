namespace VetClinic.Infrastructure.Models;

public interface IDbEntity
{
    int Id { get; set; }
    Guid ExternalId { get; set; }
}
