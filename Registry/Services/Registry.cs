using Registry.Workers.Classes;
using Registry.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using Registry.Workers;
using Registry.Workers.Models;

namespace Registry.Services
{
    public class Registry
    {
        private readonly Dictionary<Guid, Worker> _workers = new Dictionary<Guid, Worker>();
        private readonly MapService _mapService;

        public Registry(MapService mapService)
        {
            _mapService = mapService ?? throw new ArgumentNullException(nameof(mapService));
        }

        public void AddWorker(Worker worker)
        {
            if (worker == null)
                throw new ArgumentNullException(nameof(worker));

            if (_workers.ContainsKey(worker.Id))
                throw new ArgumentException("Worker with the same ID already exists.");

            _workers.Add(worker.Id, worker);
        }

        public void RemoveWorker(Guid workerId)
        {
            if (!_workers.Remove(workerId))
                throw new KeyNotFoundException("Worker with the specified ID does not exist.");
        }

        public void AddWorkers(IEnumerable<Worker> workers)
        {
            if (workers == null)
                throw new ArgumentNullException(nameof(workers));

            foreach (var worker in workers)
            {
                AddWorker(worker);
            }
        }

        public IEnumerable<WorkerDto> GetAllWorkerDtos()
        {
            return _workers.Values.Select(worker => _mapService.Map(worker));
        }

        public IEnumerable<WorkerDto> GetWorkersByCity(string cityName)
        {
            if (string.IsNullOrWhiteSpace(cityName))
                throw new ArgumentException("City name cannot be null or empty.");

            return _workers.Values
                           .Where(worker => string.Equals(worker.Address.City, cityName, StringComparison.OrdinalIgnoreCase))
                           .Select(worker => _mapService.Map(worker));
        }

        public IEnumerable<WorkerDto> GetAllWorkersSorted(IEnumerable<Func<Worker, object>> keySelectors, bool descending = false)
        {
            if (keySelectors == null || !keySelectors.Any())
                throw new ArgumentException("At least one key selector must be provided.");

            IOrderedEnumerable<Worker> sortedWorkers = null;
            bool first = true;

            foreach (var keySelector in keySelectors)
            {
                if (first)
                {
                    sortedWorkers = descending 
                        ? _workers.Values.OrderByDescending(keySelector) 
                        : _workers.Values.OrderBy(keySelector);
                    first = false;
                }
                else
                {
                    sortedWorkers = descending 
                        ? sortedWorkers.ThenByDescending(keySelector) 
                        : sortedWorkers.ThenBy(keySelector);
                }
            }

            return sortedWorkers.Select(worker => _mapService.Map(worker));
        }
    }
}