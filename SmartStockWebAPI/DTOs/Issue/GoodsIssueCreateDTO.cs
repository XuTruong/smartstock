using System;
using System.Collections.Generic;

namespace SmartStockWebAPI.DTOs.Issue
{
    public class GoodsIssueCreateDTO
    {
        public DateTime IssueDate { get; set; }
        public string ReceiverName { get; set; }
        public string Reason { get; set; }
        public List<GoodsIssueDetailCreateDTO> Details { get; set; }
    }

    public class GoodsIssueDetailCreateDTO
    {
        public int ProductId { get; set; }
        public int LocationId { get; set; }
        public int UnitId { get; set; }
        public int Quantity { get; set; }
        public int? BatchId { get; set; }
        public decimal UnitPrice { get; set; }
        public List<int> SerialIds { get; set; }
        public List<string> SerialCodes { get; set; }
    }
}
