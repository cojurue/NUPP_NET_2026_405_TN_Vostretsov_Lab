namespace VetClinic.Infrastructure.Models;

public class VeterinarianModel : IDbEntity
{
    public int Id { get; set; }
    public Guid ExternalId { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public int YearsOfExperience { get; set; }

    public ICollection<AppointmentModel> Appointments { get; set; } = new List<AppointmentModel>();
}
