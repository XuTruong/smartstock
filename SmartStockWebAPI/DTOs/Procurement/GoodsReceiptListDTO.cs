using System;

namespace SmartStockWebAPI.DTOs.Procurement
{
    public class GoodsReceiptListDTO
    {
        public int ReceiptID { get; set; }
        public string ReceiptCode { get; set; } = null!;
        public DateTime ReceiptDate { get; set; }
        public string SupplierName { get; set; } = null!;
        public int TotalItems { get; set; }
        public string Status { get; set; } = null!;
        public string CreatedByName { get; set; } = null!;
        public int? ApprovedBy { get; set; }
        // Tên người được chỉ định duyệt phiếu (Người duyệt đơn)
        public string? ApprovedByName { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
