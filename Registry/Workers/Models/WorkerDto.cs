namespace Registry.Workers.Models;

public class WorkerDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public int Age { get; set; }
    public int Experience { get; set; }
    public Address Address { get; set; }
    public double ValueForCorporation { get; set; }
    public string WorkerType { get; set; }
}