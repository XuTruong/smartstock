using BusinessObjects.Stock.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace SmartStockWebAPI.DTOs.Stock.Response
{
    public class BatchResponseDTO
    {
        [Key]
        public int BatchID { get; set; }
        
        public int VariantID { get; set; }
        public string ProductName { get; set; }
        public string SKU { get; set; }
        
        public int ReceiptDetailID { get; set; }
        public string ReceiptCode { get; set; }
        
        public string BatchNumber { get; set; }
        public DateTime? ReceivedDate { get; set; }
        public DateTime? ManufactureDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        
        public BatchStatus Status { get; set; }
    }
}
