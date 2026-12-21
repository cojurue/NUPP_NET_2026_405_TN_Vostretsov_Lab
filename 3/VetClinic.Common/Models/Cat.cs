namespace VetClinic.Common.Models;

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

    public static Cat CreateNew()
    {
        var rnd = Random.Shared;
        return new Cat(
            $"{Names[rnd.Next(Names.Length)]}-{rnd.Next(100, 999)}",
            rnd.Next(1, 18),
            Math.Round(1.8 + rnd.NextDouble() * 7.2, 1),
            Colors[rnd.Next(Colors.Length)],
            rnd.Next(2) == 1,
            Toys[rnd.Next(Toys.Length)]);
    }

    public override string MakeSound() => "Мяу-мяу!";

    public override string GetDescription()
    {
        string living = IsIndoor ? "домашній" : "вуличний";
        return $"Кіт {base.GetDescription()}, забарвлення: {CoatColor}, {living}, іграшка: {FavoriteToy}";
    }
}
