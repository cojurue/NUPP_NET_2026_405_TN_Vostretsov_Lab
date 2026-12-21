namespace VetClinic.Common.Models;

// Клас-нащадок №2: Кіт наслідується від Animal
public class Cat : Animal
{
    private static readonly string[] Names = { "Мурка", "Барсік", "Сімба", "Луна", "Тіша", "Фелікс", "Клео", "Марсель" };
    private static readonly string[] Colors = { "Рудий", "Чорний", "Білий", "Сірий", "Трьохколірний", "Смугастий" };
    private static readonly string[] Toys = { "Мишка", "Лазерна указка", "М'ячик", "Пірячко", "Дряпка" };

    public string CoatColor { get; set; } = string.Empty;
    public bool IsIndoor { get; set; }
    public string FavoriteToy { get; set; } = "Мишка";

    public Cat() : base()
    {
    }

    public Cat(string name, int age, double weightKg, string coatColor, bool isIndoor, string favoriteToy = "Мишка")
        : base(name, age, weightKg)
    {
        CoatColor = coatColor;
        IsIndoor = isIndoor;
        FavoriteToy = favoriteToy;
    }

    // ЛР №2: Статичний фабричний метод для генерації випадкового об'єкта
    public static Cat CreateNew()
    {
        var rnd = Random.Shared;
        string name = $"{Names[rnd.Next(Names.Length)]}-{rnd.Next(100, 999)}";
        int age = rnd.Next(1, 18);
        double weight = Math.Round(1.8 + rnd.NextDouble() * 7.2, 1);
        string color = Colors[rnd.Next(Colors.Length)];
        bool indoor = rnd.Next(2) == 1;
        string toy = Toys[rnd.Next(Toys.Length)];
        return new Cat(name, age, weight, color, indoor, toy);
    }

    public override string MakeSound() => "Мяу-мяу!";

    public override string GetDescription()
    {
        string living = IsIndoor ? "домашній" : "вуличний";
        return $"Кіт {base.GetDescription()}, забарвлення: {CoatColor}, {living}, іграшка: {FavoriteToy}";
    }
}
