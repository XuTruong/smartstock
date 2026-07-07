using System;
using System.ComponentModel.DataAnnotations;

namespace SmartStockWebAPI.DTOs.Product
{
    public class ProductVariantCreateDTO
    {
        [Required(ErrorMessage = "Tên biến thể là bắt buộc")]
        [StringLength(200, ErrorMessage = "Tên biến thể tối đa 200 ký tự")]
        public string VariantName { get; set; } = null!;

        [Required(ErrorMessage = "Mã SKU là bắt buộc")]
        [StringLength(100, ErrorMessage = "Mã SKU tối đa 100 ký tự")]
        public string SKU { get; set; } = null!;

        [StringLength(100, ErrorMessage = "Mã vạch tối đa 100 ký tự")]
        public string? Barcode { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Mức tồn kho tối thiểu không được âm")]
        public int MinimumStockLevel { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Giá mua không được âm")]
        public decimal CostPrice { get; set; }

        public string? ImageUrl { get; set; }

        public int Status { get; set; } = 1;
    }

    public class ProductVariantUpdateDTO
    {
        [Required(ErrorMessage = "Tên biến thể là bắt buộc")]
        [StringLength(200, ErrorMessage = "Tên biến thể tối đa 200 ký tự")]
        public string VariantName { get; set; } = null!;

        [Required(ErrorMessage = "Mã SKU là bắt buộc")]
        [StringLength(100, ErrorMessage = "Mã SKU tối đa 100 ký tự")]
        public string SKU { get; set; } = null!;

        [StringLength(100, ErrorMessage = "Mã vạch tối đa 100 ký tự")]
        public string? Barcode { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Mức tồn kho tối thiểu không được âm")]
        public int MinimumStockLevel { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Giá mua không được âm")]
        public decimal CostPrice { get; set; }

        public string? ImageUrl { get; set; }

        [Required(ErrorMessage = "Trạng thái là bắt buộc")]
        public int Status { get; set; } = 1;
    }

    public class ProductVariantResponseDTO
    {
        public int VariantID { get; set; }
        public int ProductID { get; set; }
        public string VariantName { get; set; } = null!;
        public string SKU { get; set; } = null!;
        public string Barcode { get; set; } = null!;
        public int MinimumStockLevel { get; set; }
        public decimal CostPrice { get; set; }
        public string ImageUrl { get; set; } = null!;
        public int Status { get; set; }
    }
}
