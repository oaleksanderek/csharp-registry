using Registry.Workers.Enums;
using Registry.Workers.Models;

namespace Registry.Workers.Classes;

public class SalesWorker : Worker
{
    public EEffectivnessLevel Effectivity { get; }
    public double Commision { get; }

    public SalesWorker(string name, string surname, int age, int experience, Address address, EEffectivnessLevel effectivity, double comision) : base(name, surname, age, experience, address)
    {
        Effectivity = effectivity;
        Commision = comision;
    }

    public override double GetValueForCorporation()
    {
        return Experience * (int)Effectivity;
    }
}