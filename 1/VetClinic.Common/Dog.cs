namespace VetClinic.Common;

public class Dog : Animal
{
    public string Breed { get; set; } = string.Empty;
    public bool IsTrained { get; set; }
    public int WalksPerDay { get; set; }

    public Dog() { }

    public Dog(string name, DateTime birthDate, Guid ownerId, string breed, bool isTrained, int walksPerDay)
        : base(name, birthDate, ownerId)
    {
        Breed = breed;
        IsTrained = isTrained;
        WalksPerDay = walksPerDay;
    }

    public override string MakeSound() => "Гав-гав!";

    public override string GetInfo() =>
        $"Пес {base.GetInfo()}, порода: {Breed}, дресирований: {(IsTrained ? "так" : "ні")}, прогулянок на день: {WalksPerDay}";
}
