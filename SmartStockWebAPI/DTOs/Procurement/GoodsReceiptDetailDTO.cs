using System;
using System.Collections.Generic;

namespace SmartStockWebAPI.DTOs.Procurement
{
    public class GoodsReceiptDetailDTO
    {
        public int ReceiptID { get; set; }
        public string ReceiptCode { get; set; } = null!;
        public DateTime ReceiptDate { get; set; }
        public string SupplierName { get; set; } = null!;
        public int SupplierID { get; set; }
        public string CreatedByName { get; set; } = null!;
        public string? ApprovedByName { get; set; }
        public int? ApprovedBy { get; set; }
        public string Status { get; set; } = null!;
        public string? Note { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public decimal TotalAmount { get; set; }
        public List<GoodsReceiptDetailItemDTO> Items { get; set; } = new();
    }
}
