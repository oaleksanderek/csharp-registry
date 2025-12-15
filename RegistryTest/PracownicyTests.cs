using System.Reflection;
using System.Text;
using NUnit.Framework.Internal;
using Registry.Services;
using Registry.Workers;
using Registry.Workers.Classes;
using Registry.Workers.Enums;
using Registry.Workers.Mappers;
using Registry.Workers.Models;

namespace RegistryTest;

[TestFixture]
public class Tests
{
    private Registry.Services.Registry _registry;
    private Registry.Services.MapService _mapService;
    private Registry.Workers.Mappers.OfficeWorkerMapper _owMapper;
    private Registry.Workers.Mappers.PhysicalWorkerMapper _pwMapper;
    private Registry.Workers.Mappers.SalesWorkerMapper _swMapper;
    
    [SetUp]
    public void Setup()
    {
        _mapService = new Registry.Services.MapService();
        _owMapper = new();
        _pwMapper = new();
        _swMapper = new();
        _mapService.RegisterMapper(_owMapper);
        _mapService.RegisterMapper(_pwMapper);
        _mapService.RegisterMapper(_swMapper);
        
        _registry = new Registry.Services.Registry(_mapService);
    }

    [Test]
    public void MapService_ShowMappers()
    {
        var res = _mapService.GetAllMappers();
        StringBuilder resString = new StringBuilder();
        foreach (var mapper in res)
        {
            resString.AppendLine(mapper.ToString());
        }
        Assert.That(resString.ToString(), Is.EqualTo("Registry.Workers.Mappers.OfficeWorkerMapper\nRegistry.Workers.Mappers.PhysicalWorkerMapper\nRegistry.Workers.Mappers.SalesWorkerMapper\n"));
    }

    [Test]
    public void MapService_MapWorker()
    {
        Address address = new ("Sezamkowa", 12, 2, "Gdańsk");
        OfficeWorker owWorker = new OfficeWorker("Ciasteczkowy", "Potwór", 12, 30, address, 120);
        var res = _mapService.Map(owWorker);

        Assert.That(res, Is.TypeOf(typeof(OfficeWorkerDto)));
    }

    [Test]
    public void Registry_RegisterWorker_GetWorkerByCity()
    {
        Address address = new ("Sezamkowa", 12, 2, "Gdańsk");
        var owWorker = new OfficeWorker("Ciasteczkowy", "Potwór", 12, 30, address, 120);
        _registry.AddWorker(owWorker);
        var res = _registry.GetWorkersByCity("Gdańsk");
        
        Assert.That(res.First().Name, Is.EqualTo("Ciasteczkowy"));
    }

    [Test]
    public void Registry_DeregisterWorker()
    {
        Address address = new ("Sezamkowa", 12, 2, "Gdańsk");
        var owWorker = new OfficeWorker("Ciasteczkowy", "Potwór", 12, 30, address, 120);
        _registry.AddWorker(owWorker);
        _registry.RemoveWorker(owWorker.Id);
        
        var res = _registry.GetWorkersByCity("Gdańsk");
        Assert.IsEmpty(res);
    }

    [Test]
    public void Registry_RegisterMultipleWorkers()
    {
        Address address = new ("Sezamkowa", 12, 2, "Gdańsk");
        var owWorker = new OfficeWorker("Ciasteczkowy", "Potwór", 12, 30, address, 120);
        Address address2 = new ("Sezamkowa", 12, 3, "Gdańsk");
        var pwWorker = new PhysicalWorker("Elmo", "Sezamkowy", 5, 12, address2, 15);
        List<Worker> workers = new()
        {
            owWorker,
            pwWorker
        };
        
        _registry.AddWorkers(workers);
        var res = _registry.GetWorkersByCity("Gdańsk");
        var resCount = res.Count();
        Assert.That(resCount, Is.EqualTo(2));
    }

    [Test]
    public void Registry_GetWorkersSorted()
    {
        Address address = new ("Sezamkowa", 12, 2, "Gdańsk");
        var owWorker = new OfficeWorker("Ciasteczkowy", "Potwór", 12, 30, address, 120);
        Address address2 = new ("Sezamkowa", 12, 3, "Gdańsk");
        var pwWorker = new PhysicalWorker("Elmo", "Sezamkowy", 5, 12, address2, 15);
        Address address3 = new("Sezamkowa", 12, 4, "Gdańsk");
        var swWorker = new SalesWorker("Peggy", "Sezamkowa", 17, 300, address3, EEffectivnessLevel.High, 1200.00);
        
        List<Worker> workers = new()
        {
            owWorker,
            pwWorker,
            swWorker
        };

        _registry.AddWorkers(workers);
        var sortedWorkers = _registry.GetAllWorkersSorted(
            new List<Func<Worker, object>>
            {
                w => -w.Experience,
                w => w.Age,
                w => w.Surname
            }
        ).ToList();
        
        var workerWithBestExperience = sortedWorkers[0].Experience;
        Assert.That(workerWithBestExperience, Is.EqualTo(300));
    }

    [Test]
    public void Address_TestCreation()
    {
        Address address = new Address("Ulica", 1, 1, "Miasto");
        Assert.That(address.City, Is.EqualTo("Miasto"));
    }

    [Test]
    public void Worker_TestCreation()
    {
        Address address = new Address("Ulica", 1, 1, "Miasto");
        OfficeWorker owWorker = new OfficeWorker("Robot", "Robotowski", 1, 2000, address, 150);
        Assert.That(owWorker, Is.TypeOf(typeof(OfficeWorker)));
    }

    [Test]
    public void MapService_RegisterMapper()
    {
        MapService mapService = new MapService();
        OfficeWorkerMapper owMapper = new();
        mapService.RegisterMapper(_owMapper);
        var res = mapService.GetAllMappers();
        var resCount = res.Count();
        Assert.That(resCount, Is.EqualTo(1));
    }

    [Test]
    public void MapService_NoRegisteredMapperMapWorker()
    {
        MapService mapService = new MapService();
        Address address = new Address("Ulica", 1, 1, "Miasto");
        OfficeWorker owWorker = new OfficeWorker("Robot", "Robotowski", 1, 2000, address, 150);
        var ex = Assert.Throws<InvalidOperationException>(() => mapService.Map(owWorker));
        Assert.That(ex.Message, Is.EqualTo("No mapper registered for OfficeWorker"));
    }
}