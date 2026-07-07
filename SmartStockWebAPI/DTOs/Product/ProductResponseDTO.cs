using System;
using System.Collections.Generic;
using BusinessObjects.Product.Enums;

namespace SmartStockWebAPI.DTOs.Product
{
    public class ProductResponseDTO
    {
        public int ProductID { get; set; }
        public int CategoryID { get; set; }
        public string CategoryName { get; set; } = null!;
        public int BrandID { get; set; }
        public string BrandName { get; set; } = null!;
        public int BaseUnitID { get; set; }
        public string BaseUnitName { get; set; } = null!;
        public string BaseUnitSymbol { get; set; } = null!;
        public string ImageUrl { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public TrackingMethod TrackingMethod { get; set; }
        public string Description { get; set; } = null!;
        public int Status { get; set; }
        
        public List<ProductVariantResponseDTO> ProductVariants { get; set; } = new();
    }
}
