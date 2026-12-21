namespace VetClinic.Common;

// Наслідування: пес є твариною
public class Dog : Animal
{
    public string Breed { get; set; } = string.Empty;
    public bool IsTrained { get; set; }
    public int WalksPerDay { get; set; }

    // Конструктор без параметрів
    public Dog() { }

    // Конструктор з параметрами
    public Dog(string name, DateTime birthDate, Guid ownerId, string breed, bool isTrained, int walksPerDay)
        : base(name, birthDate, ownerId)
    {
        Breed = breed;
        IsTrained = isTrained;
        WalksPerDay = walksPerDay;
    }

    // Реалізація абстрактного методу
    public override string MakeSound() => "Гав-гав!";

    // Перевизначений метод
    public override string GetInfo() =>
        $"Пес {base.GetInfo()}, порода: {Breed}, дресирований: {(IsTrained ? "так" : "ні")}, прогулянок на день: {WalksPerDay}";
}
