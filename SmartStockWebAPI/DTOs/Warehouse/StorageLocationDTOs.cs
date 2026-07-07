using System;
using System.Collections.Generic;

namespace SmartStockWebAPI.DTOs.Warehouse
{
    public class StorageLocationCreateDTO
    {
        public int WarehouseID { get; set; }
        public string Zone { get; set; } = null!;
        public string Rack { get; set; } = null!;
        public string Shelf { get; set; } = null!;
        public string Bin { get; set; } = null!;
        public int Status { get; set; } = 1;
    }

    public class StorageLocationUpdateDTO
    {
        public int WarehouseID { get; set; }
        public string Zone { get; set; } = null!;
        public string Rack { get; set; } = null!;
        public string Shelf { get; set; } = null!;
        public string Bin { get; set; } = null!;
        public int Status { get; set; } = 1;
    }

    public class StorageLocationResponseDTO
    {
        public int LocationID { get; set; }
        public int WarehouseID { get; set; }
        public string WarehouseName { get; set; } = null!;
        public string Zone { get; set; } = null!;
        public string Rack { get; set; } = null!;
        public string Shelf { get; set; } = null!;
        public string Bin { get; set; } = null!;
        public string LocationCode { get; set; } = null!;
        public int Status { get; set; }
    }

    public class StorageLocationDetailsDTO
    {
        public int LocationID { get; set; }
        public int WarehouseID { get; set; }
        public string WarehouseName { get; set; } = null!;
        public string Zone { get; set; } = null!;
        public string Rack { get; set; } = null!;
        public string Shelf { get; set; } = null!;
        public string Bin { get; set; } = null!;
        public string LocationCode { get; set; } = null!;
        public int Status { get; set; }
        public List<StockBalanceResponseDTO> StockBalances { get; set; } = new();
    }

    public class StockBalanceResponseDTO
    {
        public int StockBalanceID { get; set; }
        public int VariantID { get; set; }
        public string VariantName { get; set; } = null!;
        public string SKU { get; set; } = null!;
        public string Barcode { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public int? BatchID { get; set; }
        public string? BatchNumber { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int Quantity { get; set; }
        public DateTime? LastUpdated { get; set; }
        public int TrackingMethod { get; set; }
        public List<string> SerialNumbers { get; set; } = new();
    }
}
