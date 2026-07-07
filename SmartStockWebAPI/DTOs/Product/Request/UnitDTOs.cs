using System;
using System.ComponentModel.DataAnnotations;

namespace SmartStockWebAPI.DTOs.Product
{
    public class UnitCreateDTO
    {
        [Required(ErrorMessage = "Tên đơn vị tính là bắt buộc")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Tên đơn vị tính từ 1 đến 100 ký tự")]
        public string UnitName { get; set; } = null!;

        [Required(ErrorMessage = "Ký hiệu đơn vị tính là bắt buộc")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "Ký hiệu đơn vị tính từ 1 đến 50 ký tự")]
        public string Symbol { get; set; } = null!;
    }

    public class UnitUpdateDTO
    {
        [Required(ErrorMessage = "Tên đơn vị tính là bắt buộc")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Tên đơn vị tính từ 1 đến 100 ký tự")]
        public string UnitName { get; set; } = null!;

        [Required(ErrorMessage = "Ký hiệu đơn vị tính là bắt buộc")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "Ký hiệu đơn vị tính từ 1 đến 50 ký tự")]
        public string Symbol { get; set; } = null!;
    }

    public class UnitResponseDTO
    {
        public int UnitID { get; set; }
        public string UnitName { get; set; } = null!;
        public string Symbol { get; set; } = null!;
    }

    public class ProductUnitCreateDTO
    {
        [Required(ErrorMessage = "Biến thể là bắt buộc")]
        public int VariantID { get; set; }

        [Required(ErrorMessage = "Đơn vị tính quy đổi là bắt buộc")]
        public int UnitID { get; set; }

        [Required(ErrorMessage = "Hệ số quy đổi là bắt buộc")]
        [Range(0.0001, double.MaxValue, ErrorMessage = "Hệ số quy đổi phải lớn hơn 0")]
        public decimal ConversionFactor { get; set; }
    }

    public class ProductUnitUpdateDTO
    {
        [Required(ErrorMessage = "Hệ số quy đổi là bắt buộc")]
        [Range(0.0001, double.MaxValue, ErrorMessage = "Hệ số quy đổi phải lớn hơn 0")]
        public decimal ConversionFactor { get; set; }
    }

    public class ProductUnitResponseDTO
    {
        public int ProductUnitID { get; set; }
        public int VariantID { get; set; }
        public int UnitID { get; set; }
        public string UnitName { get; set; } = null!;
        public string Symbol { get; set; } = null!;
        public decimal ConversionFactor { get; set; }
    }
}
