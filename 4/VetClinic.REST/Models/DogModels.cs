using System.ComponentModel.DataAnnotations;

namespace VetClinic.REST.Models;

public class DogResponseModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public double WeightKg { get; set; }
    public string Breed { get; set; } = string.Empty;
    public bool IsVaccinated { get; set; }
    public string TrainingLevel { get; set; } = string.Empty;
}

public class CreateDogModel
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(0, 30)]
    public int Age { get; set; }

    [Range(0.2, 120)]
    public double WeightKg { get; set; }

    [Required]
    [MaxLength(100)]
    public string Breed { get; set; } = string.Empty;

    public bool IsVaccinated { get; set; }

    [MaxLength(50)]
    public string TrainingLevel { get; set; } = "Базовий";
}

public class UpdateDogModel
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(0, 30)]
    public int Age { get; set; }

    [Range(0.2, 120)]
    public double WeightKg { get; set; }

    [Required]
    [MaxLength(100)]
    public string Breed { get; set; } = string.Empty;

    public bool IsVaccinated { get; set; }

    [MaxLength(50)]
    public string TrainingLevel { get; set; } = "Базовий";
}
