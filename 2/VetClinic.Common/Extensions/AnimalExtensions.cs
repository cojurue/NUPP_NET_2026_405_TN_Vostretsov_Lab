using VetClinic.Common.Models;

namespace VetClinic.Common.Extensions;

public static class AnimalExtensions
{
    public static string ToShortSummary(this Animal animal)
    {
        return $"[{animal.GetType().Name}] {animal.Name}, {animal.Age} р., голос: "{animal.MakeSound()}"";
    }

    public static string FormatUah(this double amount)
    {
        return $"{amount:F2} грн";
    }
}
