namespace VetClinic.Common;

public class Cat : Animal
{
    public string Color { get; set; } = string.Empty;
    public bool IsIndoor { get; set; }
    public bool IsSterilized { get; set; }

    public Cat() { }


    public Cat(string name, DateTime birthDate, Guid ownerId, string color, bool isIndoor, bool isSterilized)
        : base(name, birthDate, ownerId)
    {
        Color = color;
        IsIndoor = isIndoor;
        IsSterilized = isSterilized;
    }

    public override string MakeSound() => "Мяу!";

    public override string GetInfo() =>
        $"Кіт {base.GetInfo()}, забарвлення: {Color}, домашній: {(IsIndoor ? "так" : "ні")}, стерилізований: {(IsSterilized ? "так" : "ні")}";
}
