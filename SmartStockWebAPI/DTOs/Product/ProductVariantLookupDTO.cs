using BusinessObjects.Product.Enums;
using System.Collections.Generic;

namespace SmartStockWebAPI.DTOs.Product
{
    public class ProductVariantLookupDTO
    {
        public int VariantID { get; set; }
        public int ProductID { get; set; }
        public string VariantName { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public string SKU { get; set; } = null!;
        public string Barcode { get; set; } = null!;
        public decimal CostPrice { get; set; }
        public string ImageUrl { get; set; } = null!;
        public int TrackingMethod { get; set; }
        public int BaseUnitID { get; set; }
        public string BaseUnitSymbol { get; set; } = null!;
        public List<AllowedUnitDTO> AllowedUnits { get; set; } = new();
    }

    public class AllowedUnitDTO
    {
        public int UnitID { get; set; }
        public string UnitName { get; set; } = null!;
        public string Symbol { get; set; } = null!;
        public decimal ConversionFactor { get; set; }
    }
}

