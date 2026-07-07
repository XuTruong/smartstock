using BusinessObjects.Product.Enums;
namespace SmartStockWebAPI.DTOs.Procurement
{
    public class GoodsReceiptDetailItemDTO
    {
        public int ReceiptDetailID { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; } = null!;
        public string SKU { get; set; } = null!;
        public string? ImageUrl { get; set; }
        public string LocationCode { get; set; } = null!;
        public int LocationID { get; set; }
        public string UnitSymbol { get; set; } = null!;
        public int UnitID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice => Quantity * UnitPrice;

        public int TrackingMethod { get; set; }
        public string? BatchNumber { get; set; }
        public DateTime? ManufactureDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public System.Collections.Generic.List<string> SerialNumbers { get; set; } = new();

        public string? BaseUnitSymbol { get; set; }
        public decimal ConversionFactor { get; set; } = 1.0m;
        public int InventoryQuantity { get; set; }
        public decimal InventoryUnitPrice { get; set; }
    }
}

