namespace VetClinic.Infrastructure.Models;

public class CatModel : AnimalModel
{
    public string CoatColor { get; set; } = string.Empty;
    public bool IsIndoor { get; set; }
    public string FavoriteToy { get; set; } = "Мишка";
}
