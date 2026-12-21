namespace VetClinic.Infrastructure.Models;

public class AppointmentModel : IDbEntity
{
    public int Id { get; set; }
    public Guid ExternalId { get; set; } = Guid.NewGuid();
    public DateTime VisitDate { get; set; }
    public string Diagnosis { get; set; } = string.Empty;
    public double Cost { get; set; }

    public int AnimalModelId { get; set; }
    public AnimalModel Animal { get; set; } = null!;

    public int VeterinarianModelId { get; set; }
    public VeterinarianModel Veterinarian { get; set; } = null!;

    public ICollection<ServiceModel> Services { get; set; } = new List<ServiceModel>();
}
