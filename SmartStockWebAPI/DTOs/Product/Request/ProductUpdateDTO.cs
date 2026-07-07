using System;
using System.ComponentModel.DataAnnotations;
using BusinessObjects.Product.Enums;

namespace SmartStockWebAPI.DTOs.Product.Request
{
    public class ProductUpdateDTO
    {
        [Required(ErrorMessage = "Tên sản phẩm là bắt buộc")]
        public string ProductName { get; set; } = null!;

        [Range(1, int.MaxValue, ErrorMessage = "Danh mục không hợp lệ")]
        public int CategoryID { get; set; }

        public int? BrandID { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Đơn vị tính không hợp lệ")]
        public int BaseUnitID { get; set; }

        [Required(ErrorMessage = "Phương thức theo dõi là bắt buộc")]
        public TrackingMethod TrackingMethod { get; set; }

        public string? ImageUrl { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }
    }
}
