using System.Text.Json.Serialization;

namespace VetClinic.Common.Models;

[JsonDerivedType(typeof(Dog), typeDiscriminator: "dog")]
[JsonDerivedType(typeof(Cat), typeDiscriminator: "cat")]
public abstract class Animal : IEntity
{
    private static int _totalRegistered;
    public static readonly string ClinicName;

    static Animal()
    {
        ClinicName = "ВетКлініка «Лапа Допомоги»";
        _totalRegistered = 0;
    }

    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public double WeightKg { get; set; }

    protected Animal()
    {
        Id = Guid.NewGuid();
        Interlocked.Increment(ref _totalRegistered);
    }

    protected Animal(string name, int age, double weightKg) : this()
    {
        Name = name;
        Age = age;
        WeightKg = weightKg;
    }

    public abstract string MakeSound();

    public virtual string GetDescription()
    {
        return $"{Name} (вік: {Age} р., вага: {WeightKg:F1} кг)";
    }

    public static int GetTotalRegistered() => Volatile.Read(ref _totalRegistered);
    public static void ResetCounter() => Interlocked.Exchange(ref _totalRegistered, 0);
}
