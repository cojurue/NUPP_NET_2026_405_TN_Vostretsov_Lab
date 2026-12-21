namespace VetClinic.Infrastructure.Models;

public class DogModel : AnimalModel
{
    public string Breed { get; set; } = string.Empty;
    public bool IsVaccinated { get; set; }
    public string TrainingLevel { get; set; } = "Базовий";
}
