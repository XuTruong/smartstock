using System;
using System.Collections.Generic;
using BusinessObjects.Issue.Enums;

namespace SmartStockWebAPI.DTOs.Issue
{
    public class GoodsIssueDetailResponseDTO
    {
        public int IssueID { get; set; }
        public string IssueCode { get; set; }
        public DateTime IssueDate { get; set; }
        public string ReceiverName { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }
        public decimal TotalAmount { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public List<GoodsIssueItemDTO> Items { get; set; }
    }

    public class GoodsIssueItemDTO
    {
        public int ProductId { get; set; }
        public int LocationId { get; set; }
        public int UnitId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public int? BatchId { get; set; }
        public List<int> SerialIds { get; set; }
        public List<string> SerialCodes { get; set; }
    }
}
