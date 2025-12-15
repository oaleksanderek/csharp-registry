namespace Registry.Workers.Models;

public interface IWorkerMapper
{
    WorkerDto Map(Worker worker);
}
public interface IWorkerMapper<TSource, TDestination> : IWorkerMapper
    where TSource : Worker
    where TDestination : WorkerDto
{
    TDestination Map(TSource source);
}