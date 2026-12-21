namespace VetClinic.Infrastructure.Models;

public class AnimalModel : IDbEntity
{
    public int Id { get; set; }
    public Guid ExternalId { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public double WeightKg { get; set; }

    public MedicalCardModel? MedicalCard { get; set; }
    public ICollection<AppointmentModel> Appointments { get; set; } = new List<AppointmentModel>();
}
