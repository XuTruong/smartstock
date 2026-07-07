using System;
using System.ComponentModel.DataAnnotations;

namespace SmartStockWebAPI.DTOs.Procurement
{
    public class GoodsReceiptDetailUpdateDTO
    {
        [Range(1, int.MaxValue, ErrorMessage = "Sản phẩm không hợp lệ")]
        public int ProductID { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Vị trí kho không hợp lệ")]
        public int LocationID { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Đơn vị tính không hợp lệ")]
        public int UnitID { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
        public int Quantity { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Đơn giá phải lớn hơn hoặc bằng 0")]
        public decimal UnitPrice { get; set; }

        public string? BatchNumber { get; set; }
        public DateTime? ManufactureDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public List<string>? SerialNumbers { get; set; }
    }
}
