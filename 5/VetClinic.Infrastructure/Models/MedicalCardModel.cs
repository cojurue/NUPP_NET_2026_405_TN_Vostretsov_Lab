namespace VetClinic.Infrastructure.Models;

public class MedicalCardModel : IDbEntity
{
    public int Id { get; set; }
    public Guid ExternalId { get; set; } = Guid.NewGuid();
    public string CardNumber { get; set; } = string.Empty;
    public string BloodType { get; set; } = string.Empty;
    public DateTime IssuedAt { get; set; } = DateTime.UtcNow;

    public int AnimalModelId { get; set; }
    public AnimalModel Animal { get; set; } = null!;
}
