using Registry.Workers.Models;

namespace Registry.Workers.Classes;

public class OfficeWorker : Worker
{
    public Guid CorporateOfficeId { get; } = Guid.NewGuid();
    public int Iq { get; }

    public OfficeWorker(string name, string surname, int age, int experience, Address address, int iq) : base(name, surname, age, experience, address)
    {
        if (iq is < 70 or > 150)
        {
            throw new ArgumentException("IQ must be between 70 and 150.");
        }
        Iq = iq;
    }

    public override double GetValueForCorporation()
    {
        return Experience * Iq;
    }
}