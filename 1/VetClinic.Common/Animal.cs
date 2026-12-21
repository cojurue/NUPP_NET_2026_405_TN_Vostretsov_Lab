using System.Text.Json.Serialization;

namespace VetClinic.Common;

[JsonDerivedType(typeof(Dog), "dog")]
[JsonDerivedType(typeof(Cat), "cat")]
// Абстрактний базовий клас тварини
public abstract class Animal : IEntity
{
    // Статичне поле: кількість створених об'єктів тварин
    private static int _createdCount;

    // Статичне поле: назва клініки, спільна для всіх об'єктів
    public static readonly string ClinicName;

    // Статичний конструктор: виконується один раз перед першим використанням класу
    static Animal()
    {
        ClinicName = "Лапка";
        _createdCount = 0;
    }

    // Статична властивість
    public static int CreatedCount => _createdCount;

    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public Guid OwnerId { get; set; }

    // Конструктор без параметрів
    protected Animal()
    {
        Id = Guid.NewGuid();
        _createdCount++;
    }

    // Конструктор з параметрами
    protected Animal(string name, DateTime birthDate, Guid ownerId) : this()
    {
        Name = name;
        BirthDate = birthDate;
        OwnerId = ownerId;
    }

    // Абстрактний метод: кожен нащадок зобов'язаний його реалізувати
    public abstract string MakeSound();

    // Віртуальний метод
    public virtual string GetInfo() => $"{Name}, народження: {BirthDate:dd.MM.yyyy}";
}
