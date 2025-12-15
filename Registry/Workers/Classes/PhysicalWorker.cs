using Registry.Workers.Models;

namespace Registry.Workers.Classes;

public class PhysicalWorker : Worker
{
    public int PhysicalPower  { get; }

    public PhysicalWorker(string name, string surname, int age, int experience, Address address, int physicalPower) : base(name, surname, age, experience, address)
    {
        PhysicalPower = physicalPower;
    }

    public override double GetValueForCorporation()
    {
        return (double)(Experience * PhysicalPower) / Age;
    }
}