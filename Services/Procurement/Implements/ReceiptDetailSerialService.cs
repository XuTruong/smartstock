using Microsoft.Extensions.Logging;
using Services.Procurement.Interfaces;
using System.Collections.Generic;
using Services.Base.Interfaces;
using Services.Base.Implements;
using Repositories.Procurement.Interfaces;
using BusinessObjects.Procurement;

namespace Services.Procurement.Implements
{
    public class ReceiptDetailSerialService : GenericService<ReceiptDetailSerial>, IReceiptDetailSerialService
    {
        private readonly IReceiptDetailSerialRepository _repository;

        public ReceiptDetailSerialService(IReceiptDetailSerialRepository repository, ILogger<ReceiptDetailSerialService> logger) : base(repository, logger)
        {
            _repository = repository;
        }
    }
}