using Registry.Workers.Classes;
using Registry.Workers.Models;

namespace Registry.Workers.Mappers;

public class OfficeWorkerMapper : IWorkerMapper<OfficeWorker, OfficeWorkerDto>
{
    public OfficeWorkerDto Map(OfficeWorker source)
    {
        return new OfficeWorkerDto
        {
            Id = source.Id,
            Name = source.Name,
            Surname = source.Surname,
            Age = source.Age,
            Experience = source.Experience,
            Address = source.Address,
            ValueForCorporation = source.GetValueForCorporation(),
            CorporateOfficeId = source.CorporateOfficeId,
            Iq = source.Iq
        };
    }
    
    WorkerDto IWorkerMapper.Map(Worker worker)
    {
        if (worker is OfficeWorker officeWorker)
        {
            return Map(officeWorker);
        }
        throw new ArgumentException("Invalid worker type for OfficeWorkerMapper.");
    }
}