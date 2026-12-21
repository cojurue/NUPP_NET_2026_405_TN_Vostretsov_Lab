using System.Text.Json.Serialization;

namespace VetClinic.Common;

[JsonDerivedType(typeof(Dog), "dog")]
[JsonDerivedType(typeof(Cat), "cat")]
public abstract class Animal : IEntity
{
    private static int _createdCount;

    public static readonly string ClinicName;

    static Animal()
    {
        ClinicName = "Лапка";
        _createdCount = 0;
    }

    public static int CreatedCount => _createdCount;

    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public Guid OwnerId { get; set; }

    protected Animal()
    {
        Id = Guid.NewGuid();
        _createdCount++;
    }

    protected Animal(string name, DateTime birthDate, Guid ownerId) : this()
    {
        Name = name;
        BirthDate = birthDate;
        OwnerId = ownerId;
    }

    public abstract string MakeSound();

    public virtual string GetInfo() => $"{Name}, народження: {BirthDate:dd.MM.yyyy}";
}
