using System;
using BusinessObjects.Stock.Enums;
using System.ComponentModel.DataAnnotations;

namespace SmartStockWebAPI.DTOs.Stock.Response
{
    public class StockMovementResponseDTO
    {
        [Key]
        public int MovementID { get; set; }
        
        public int VariantID { get; set; }
        public string ProductName { get; set; }
        public string SKU { get; set; }
        
        public int? BatchID { get; set; }
        public string BatchNumber { get; set; }
        
        public int? SerialID { get; set; }
        public string SerialNumber { get; set; }
        
        public MovementType MovementType { get; set; }
        public ReferenceType ReferenceType { get; set; }
        public int ReferenceID { get; set; }
        public string ReferenceCode { get; set; }
        
        public int Quantity { get; set; }
        public int? QuantityBefore { get; set; }
        public int? QuantityAfter { get; set; }
        public int? Variance { get; set; }
        public string Remark { get; set; }
        
        public int? FromLocationID { get; set; }
        public string FromLocationName { get; set; }
        
        public int? ToLocationID { get; set; }
        public string ToLocationName { get; set; }
        
        public int CreatedBy { get; set; }
        public string CreatedByUserName { get; set; }
        
        public DateTime? CreatedAt { get; set; }
    }
}

