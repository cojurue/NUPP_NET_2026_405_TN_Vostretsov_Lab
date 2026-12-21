namespace VetClinic.Common;

// Наслідування: власник тварини є людиною
public class Owner : Person
{
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    // Конструктор без параметрів
    public Owner() { }

    // Конструктор з параметрами, викликає конструктор базового класу
    public Owner(string firstName, string lastName, string phone, string email, string address)
        : base(firstName, lastName)
    {
        Phone = phone;
        Email = email;
        Address = address;
    }

    // Статичний метод: перевіряє формат українського номера +380XXXXXXXXX
    public static bool IsValidPhone(string phone) =>
        phone.Length == 13 && phone.StartsWith("+380") && phone.Skip(1).All(char.IsAsciiDigit);

    // Перевизначений метод
    public override string GetInfo() =>
        $"{base.GetInfo()}, тел. {Phone}, {Email}, {Address}";
}
