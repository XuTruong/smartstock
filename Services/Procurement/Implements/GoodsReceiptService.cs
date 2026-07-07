using System;
using BusinessObjects.Procurement.Enums;
using System.Linq;
using Microsoft.Extensions.Logging;
using Services.Procurement.Interfaces;
using System.Collections.Generic;
using Services.Base.Interfaces;
using Services.Base.Implements;
using Repositories.Procurement.Interfaces;
using BusinessObjects.Procurement;

namespace Services.Procurement.Implements
{
    public class GoodsReceiptService : GenericService<GoodsReceipt>, IGoodsReceiptService
    {
        private readonly IGoodsReceiptRepository _repository;

        public GoodsReceiptService(IGoodsReceiptRepository repository, ILogger<GoodsReceiptService> logger) : base(repository, logger)
        {
            _repository = repository;
        }

        public IQueryable<GoodsReceipt> GetGoodsReceiptsWithDetails()
        {
            return _repository.GetGoodsReceiptsWithDetails();
        }

        public void CreateGoodsReceipt(GoodsReceipt receipt)
        {
            if (receipt == null) throw new ArgumentNullException(nameof(receipt));
            if (receipt.Details == null || receipt.Details.Count == 0)
            {
                throw new InvalidOperationException("Phiếu nhập kho phải có ít nhất một mặt hàng.");
            }

            receipt.ReceiptCode = "GR-" + DateTime.Now.ToString("yyyyMMdd") + "-" + new Random().Next(1000, 9999);
            receipt.Status = ReceiptStatus.DRAFT;
            receipt.CreatedAt = DateTime.Now;
            if (receipt.CreatedBy <= 0)
            {
                receipt.CreatedBy = 1; // Fallback Staff User ID if not specified
            }

            _repository.Add(receipt);
        }

        public void UpdateGoodsReceipt(GoodsReceipt receipt)
        {
            if (receipt == null) throw new ArgumentNullException(nameof(receipt));
            _repository.UpdateGoodsReceipt(receipt);
        }

        public void SubmitGoodsReceipt(int id)
        {
            var existing = _repository.GetGoodsReceiptsWithDetails()
                .FirstOrDefault(x => x.ReceiptID == id);

            if (existing == null)
            {
                throw new KeyNotFoundException("Phiếu nhập kho không tồn tại.");
            }

            if (existing.Status != ReceiptStatus.DRAFT)
            {
                throw new InvalidOperationException("Chỉ có thể gửi duyệt phiếu nhập ở trạng thái nháp (DRAFT).");
            }

            existing.Status = ReceiptStatus.PENDING;
            _repository.Update(existing);
        }
    }
}
