using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using DataAccessLayer.Base;
using BusinessObjects.Procurement;

namespace DataAccessLayer.Procurement
{
    public class GoodsReceiptDAO : GenericDAO<GoodsReceipt>
    {
        public static IQueryable<GoodsReceipt> GetGoodsReceiptsWithDetails()
        {
            using var db = new SmartStockContext();
            return db.GoodsReceipts
                .Include(g => g.Supplier)
                .Include(g => g.CreatedByUser)
                .Include(g => g.ApprovedByUser)
                .Include(g => g.Details)
                    .ThenInclude(d => d.ProductVariant)
                .Include(g => g.Details)
                    .ThenInclude(d => d.StorageLocation)
                .Include(g => g.Details)
                    .ThenInclude(d => d.Unit)
                .ToList()
                .AsQueryable();
        }

        public static void UpdateGoodsReceiptWithDetails(GoodsReceipt receipt)
        {
            using var db = new SmartStockContext();
            
            var existing = db.GoodsReceipts
                .Include(g => g.Details)
                .ThenInclude(d => d.Serials)
                .FirstOrDefault(x => x.ReceiptID == receipt.ReceiptID);

            if (existing == null)
            {
                throw new KeyNotFoundException("Phiếu nhập kho không tồn tại.");
            }

            if (existing.Status == BusinessObjects.Procurement.Enums.ReceiptStatus.APPROVED ||
                existing.Status == BusinessObjects.Procurement.Enums.ReceiptStatus.POSTED)
            {
                throw new InvalidOperationException("Không thể chỉnh sửa phiếu nhập kho đã được duyệt hoặc hoàn thành.");
            }

            existing.SupplierID = receipt.SupplierID;
            existing.ReceiptDate = receipt.ReceiptDate;
            existing.Note = receipt.Note;

            if (existing.Details != null)
            {
                foreach (var detail in existing.Details)
                {
                    if (detail.Serials != null && detail.Serials.Any())
                    {
                        db.RemoveRange(detail.Serials);
                    }
                }
                db.GoodsReceiptDetails.RemoveRange(existing.Details);
            }

            if (receipt.Details != null)
            {
                foreach (var item in receipt.Details)
                {
                    existing.Details.Add(new GoodsReceiptDetail
                    {
                        VariantID = item.VariantID,
                        LocationID = item.LocationID,
                        UnitID = item.UnitID,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice
                    });
                }
            }

            db.SaveChanges();
        }
    }
}
