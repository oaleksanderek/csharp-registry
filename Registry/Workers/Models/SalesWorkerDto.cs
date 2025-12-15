using Registry.Workers.Enums;

namespace Registry.Workers.Models;

public class SalesWorkerDto : WorkerDto
{
    public EEffectivnessLevel Effectivity { get; set; }
    public double Commision { get; set; }
}