using Microsoft.Extensions.Logging;
using Services.Stock.Interfaces;
using System.Collections.Generic;
using Services.Base.Interfaces;
using Services.Base.Implements;
using Repositories.Stock.Interfaces;
using BusinessObjects.Stock;

namespace Services.Stock.Implements
{
    public class SerialService : GenericService<Serial>, ISerialService
    {
        private readonly ISerialRepository _repository;

        public SerialService(ISerialRepository repository, ILogger<SerialService> logger) : base(repository, logger)
        {
            _repository = repository;
        }
    }
}