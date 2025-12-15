using Registry.Workers;
using Registry.Workers.Models;

namespace Registry.Workers;

public abstract class Worker
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; }
    public string Surname { get; }
    public int Age { get; }
    public int Experience { get; }
    public Address Address { get; }

    public Worker(string name, string surname, int age, int experience, Address address)
    {
        Name = name;
        Surname = surname;
        Age = age;
        Experience = experience;
        Address = address;
    }

    public abstract double GetValueForCorporation();
}