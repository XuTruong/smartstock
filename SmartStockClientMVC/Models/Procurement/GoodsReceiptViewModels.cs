using System;
using System.Collections.Generic;

namespace SmartStockClientMVC.Models.Procurement
{
    public class GoodsReceiptListViewModel
    {
        public int ReceiptID { get; set; }
        public string ReceiptCode { get; set; } = null!;
        public DateTime ReceiptDate { get; set; }
        public string SupplierName { get; set; } = null!;
        public int TotalItems { get; set; }
        public string Status { get; set; } = null!;
        public string CreatedByName { get; set; } = null!;
    }

    public class GoodsReceiptDetailViewModel
    {
        public int ReceiptID { get; set; }
        public string ReceiptCode { get; set; } = null!;
        public DateTime ReceiptDate { get; set; }
        public string SupplierName { get; set; } = null!;
        public int SupplierID { get; set; }
        public string CreatedByName { get; set; } = null!;
        public string? ApprovedByName { get; set; }
        public string Status { get; set; } = null!;
        public string? Note { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public List<GoodsReceiptDetailItemViewModel> Items { get; set; } = new();
    }

    public class GoodsReceiptDetailItemViewModel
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
    }

    public class GoodsReceiptCreateViewModel
    {
        public int SupplierID { get; set; }
        public DateTime ReceiptDate { get; set; }
        public string? Note { get; set; }
        public int CreatedBy { get; set; }
        public List<GoodsReceiptDetailCreateViewModel> Items { get; set; } = new();
    }

    public class GoodsReceiptDetailCreateViewModel
    {
        public int ProductID { get; set; }
        public int LocationID { get; set; }
        public int UnitID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class SupplierLookupViewModel
    {
        public int SupplierID { get; set; }
        public string SupplierName { get; set; } = null!;
    }

    public class ProductLookupViewModel
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = null!;
        public string SKU { get; set; } = null!;
        public string? ImageUrl { get; set; }
    }

    public class StorageLocationLookupViewModel
    {
        public int LocationID { get; set; }
        public string LocationCode { get; set; } = null!;
        public int WarehouseID { get; set; }
    }

    public class UnitLookupViewModel
    {
        public int UnitID { get; set; }
        public string UnitName { get; set; } = null!;
        public string Symbol { get; set; } = null!;
    }

    public class WarehouseLookupViewModel
    {
        public int WarehouseID { get; set; }
        public string WarehouseName { get; set; } = null!;
    }

    public class UserLookupViewModel
    {
        public int UserID { get; set; }
        public string FullName { get; set; } = null!;
    }
}
