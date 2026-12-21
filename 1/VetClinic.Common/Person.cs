using System.Text.Json.Serialization;

namespace VetClinic.Common;

// Атрибути потрібні, щоб під час серіалізації зберігався тип нащадка
[JsonDerivedType(typeof(Owner), "owner")]
[JsonDerivedType(typeof(Veterinarian), "veterinarian")]
// Абстрактний базовий клас
public abstract class Person : IEntity
{
    // Властивості
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    // Конструктор без параметрів (потрібен для десеріалізації)
    protected Person()
    {
        Id = Guid.NewGuid();
    }

    // Конструктор з параметрами
    protected Person(string firstName, string lastName) : this()
    {
        FirstName = firstName;
        LastName = lastName;
    }

    // Віртуальний метод, який можна перевизначити в нащадках
    public virtual string GetInfo() => $"{FirstName} {LastName}";
}
