using Registry.Workers;
using Registry.Workers.Models;

namespace Registry.Services;

public class MapService
{
    private readonly Dictionary<Type, IWorkerMapper> _mappers = new Dictionary<Type, IWorkerMapper>();

    public void RegisterMapper<TSource, TDestination>(IWorkerMapper<TSource, TDestination> mapper)
    where TSource : Worker
    where TDestination : WorkerDto
    {
        _mappers[typeof(TSource)] = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }
    
    public WorkerDto Map(Worker worker)
    {
        if (worker == null)
            throw new ArgumentNullException(nameof(worker));

        var workerType = worker.GetType();
        if (_mappers.TryGetValue(workerType, out var mapper))
        {
            return mapper.Map(worker);
        }
        throw new InvalidOperationException($"No mapper registered for {workerType.Name}");
    }

    public IEnumerable<object> GetAllMappers()
    {
        return _mappers.Values;
    }
}