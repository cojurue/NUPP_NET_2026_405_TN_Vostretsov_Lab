using System.Text.Json.Serialization;

namespace VetClinic.Common;

[JsonDerivedType(typeof(Owner), "owner")]
[JsonDerivedType(typeof(Veterinarian), "veterinarian")]
public abstract class Person : IEntity
{

    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;


    protected Person()
    {
        Id = Guid.NewGuid();
    }


    protected Person(string firstName, string lastName) : this()
    {
        FirstName = firstName;
        LastName = lastName;
    }


    public virtual string GetInfo() => $"{FirstName} {LastName}";
}
