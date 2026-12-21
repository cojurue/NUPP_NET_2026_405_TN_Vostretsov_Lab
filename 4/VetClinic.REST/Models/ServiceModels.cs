using System.ComponentModel.DataAnnotations;

namespace VetClinic.REST.Models;

public class ServiceResponseModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public double BasePrice { get; set; }
}

public class CreateServiceModel
{
    [Required]
    [MaxLength(120)]
    public string Title { get; set; } = string.Empty;

    [Range(0, 100000)]
    public double BasePrice { get; set; }
}
