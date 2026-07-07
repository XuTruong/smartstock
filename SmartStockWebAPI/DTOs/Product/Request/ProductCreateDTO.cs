using System;
using System.ComponentModel.DataAnnotations;
using BusinessObjects.Product.Enums;

namespace SmartStockWebAPI.DTOs.Product.Request
{
    public class ProductCreateDTO
    {
        [Required(ErrorMessage = "Tên sản phẩm là bắt buộc")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "Tên sản phẩm phải từ 3 đến 200 ký tự")]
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
    }
}

