using Microsoft.Extensions.Logging;
using Services.Warehouse.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using Services.Base.Interfaces;
using Services.Base.Implements;
using Repositories.Warehouse.Interfaces;
using BusinessObjects.Warehouse;

namespace Services.Warehouse.Implements
{
    public class StorageLocationService : GenericService<StorageLocation>, IStorageLocationService
    {
        private readonly IStorageLocationRepository _repository;

        public StorageLocationService(IStorageLocationRepository repository, ILogger<StorageLocationService> logger) : base(repository, logger)
        {
            _repository = repository;
        }

        public IQueryable<StorageLocation> GetStorageLocationsWithDetails()
        {
            try { return _repository.GetStorageLocationsWithDetails(); }
            catch (Exception ex) { _logger.LogError(ex, "Error in GetStorageLocationsWithDetails"); throw new Exception("Error in GetStorageLocationsWithDetails", ex); }
        }
    }
}