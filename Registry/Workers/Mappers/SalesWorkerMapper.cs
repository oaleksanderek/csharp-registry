using Registry.Workers.Classes;
using Registry.Workers.Models;

namespace Registry.Workers.Mappers;

public class SalesWorkerMapper : IWorkerMapper<SalesWorker, SalesWorkerDto>
{
    public SalesWorkerDto Map(SalesWorker source)
    {
        return new SalesWorkerDto
        {
            Id = source.Id,
            Name = source.Name,
            Surname = source.Surname,
            Age = source.Age,
            Experience = source.Experience,
            Address = source.Address,
            ValueForCorporation = source.GetValueForCorporation(),
            Effectivity = source.Effectivity,
            Commision = source.Commision
        };
    }
    
    WorkerDto IWorkerMapper.Map(Worker worker)
    {
        if (worker is SalesWorker salesWorker)
        {
            return Map(salesWorker);
        }
        throw new ArgumentException("Invalid worker type for SalesWorkerMapper.");
    }
}