namespace VetClinic.Infrastructure.Models;

public class ServiceModel : IDbEntity
{
    public int Id { get; set; }
    public Guid ExternalId { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public double BasePrice { get; set; }

    public ICollection<AppointmentModel> Appointments { get; set; } = new List<AppointmentModel>();
}
