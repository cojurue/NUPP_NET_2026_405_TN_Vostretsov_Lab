namespace VetClinic.Common;

public static class AnimalExtensions
{
    // Метод розширення: повертає вік тварини в повних роках
    public static int GetAgeInYears(this Animal animal)
    {
        var today = DateTime.Today;
        var age = today.Year - animal.BirthDate.Year;

        if (animal.BirthDate.Date > today.AddYears(-age))
        {
            age--;
        }

        return age;
    }
}
