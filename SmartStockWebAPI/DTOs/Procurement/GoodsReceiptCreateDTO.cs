using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SmartStockWebAPI.DTOs.Procurement
{
    public class GoodsReceiptCreateDTO
    {
        [Required(ErrorMessage = "Nhà cung cấp là bắt buộc")]
        [Range(1, int.MaxValue, ErrorMessage = "Nhà cung cấp không hợp lệ")]
        public int SupplierID { get; set; }

        [Required(ErrorMessage = "Ngày nhập hàng là bắt buộc")]
        public DateTime ReceiptDate { get; set; }

        public string? Note { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Người phụ trách không hợp lệ")]
        public int CreatedBy { get; set; }

        public int? ApprovedBy { get; set; }

        [Required(ErrorMessage = "Danh sách sản phẩm nhập không được trống")]
        public List<GoodsReceiptDetailCreateDTO> Items { get; set; } = new();
    }
}
