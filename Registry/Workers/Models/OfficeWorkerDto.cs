namespace Registry.Workers.Models;

public class OfficeWorkerDto : WorkerDto
{
    public Guid CorporateOfficeId { get; set; }
    public int Iq { get; set; }
    
    
}