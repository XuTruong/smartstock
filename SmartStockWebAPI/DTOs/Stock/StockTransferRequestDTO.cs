using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SmartStockWebAPI.DTOs.Stock
{
    public class StockTransferRequestDTO
    {
        [Required(ErrorMessage = "Vui lòng chọn vị trí nguồn.")]
        public int SourceLocationID { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn vị trí đích.")]
        public int TargetLocationID { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn sản phẩm.")]
        public int VariantID { get; set; }

        public int? BatchID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số lượng cần chuyển.")]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng chuyển phải lớn hơn 0.")]
        public int Quantity { get; set; }

        public List<string> SerialNumbers { get; set; } = new List<string>();
    }
}
