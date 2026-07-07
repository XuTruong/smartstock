using System.ComponentModel.DataAnnotations;

namespace SmartStockWebAPI.DTOs.Issue
{
    public class RejectRequestDTO
    {
        [Required]
        public string Reason { get; set; }
    }
}
