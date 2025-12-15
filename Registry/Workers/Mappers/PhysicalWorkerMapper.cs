using Registry.Workers.Classes;
using Registry.Workers.Models;

namespace Registry.Workers.Mappers;

public class PhysicalWorkerMapper : IWorkerMapper<PhysicalWorker, PhysicalWorkerDto>
{
    public PhysicalWorkerDto Map(PhysicalWorker source)
    {
        return new PhysicalWorkerDto
        {
            Id = source.Id,
            Name = source.Name,
            Surname = source.Surname,
            Age = source.Age,
            Experience = source.Experience,
            Address = source.Address,
            ValueForCorporation = source.GetValueForCorporation(),
            PhysicalPower = source.PhysicalPower
        };
    }
    
    WorkerDto IWorkerMapper.Map(Worker worker)
    {
        if (worker is PhysicalWorker physicalWorker)
        {
            return Map(physicalWorker);
        }
        throw new ArgumentException("Invalid worker type for PhysicalWorkerMapper.");
    }
}