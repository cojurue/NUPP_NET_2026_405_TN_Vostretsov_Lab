using System.ComponentModel.DataAnnotations;

namespace VetClinic.REST.Models;

public class VeterinarianResponseModel
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public int YearsOfExperience { get; set; }
}

public class CreateVeterinarianModel
{
    [Required]
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Specialization { get; set; } = string.Empty;

    [Range(0, 60)]
    public int YearsOfExperience { get; set; }
}

public class UpdateVeterinarianModel
{
    [Required]
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Specialization { get; set; } = string.Empty;

    [Range(0, 60)]
    public int YearsOfExperience { get; set; }
}
