using BusinessObjects.Stock.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace SmartStockWebAPI.DTOs.Stock.Response
{
    public class SerialResponseDTO
    {
        [Key]
        public int SerialID { get; set; }
        
        public int VariantID { get; set; }
        public string ProductName { get; set; }
        public string SKU { get; set; }
        
        public int? BatchID { get; set; }
        public string BatchNumber { get; set; }
        
        public string SerialNumber { get; set; }
        
        public DateTime? ReceivedDate { get; set; }
        public SerialStatus Status { get; set; }
        
        public int? LocationID { get; set; }
        public string LocationCode { get; set; }
    }
}
