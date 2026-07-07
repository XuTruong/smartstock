using Microsoft.Extensions.Logging;
using Services.Procurement.Interfaces;
using System.Collections.Generic;
using Services.Base.Interfaces;
using Services.Base.Implements;
using Repositories.Procurement.Interfaces;
using BusinessObjects.Procurement;

namespace Services.Procurement.Implements
{
    public class GoodsReceiptDetailService : GenericService<GoodsReceiptDetail>, IGoodsReceiptDetailService
    {
        private readonly IGoodsReceiptDetailRepository _repository;

        public GoodsReceiptDetailService(IGoodsReceiptDetailRepository repository, ILogger<GoodsReceiptDetailService> logger) : base(repository, logger)
        {
            _repository = repository;
        }
    }
}