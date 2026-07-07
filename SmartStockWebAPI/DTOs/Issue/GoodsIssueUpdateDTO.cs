using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SmartStockWebAPI.DTOs.Issue
{
    public class GoodsIssueUpdateDTO
    {
        public DateTime IssueDate { get; set; }
        
        public string ReceiverName { get; set; }
        
        public string Reason { get; set; }
        
        public List<GoodsIssueDetailCreateDTO> Details { get; set; }
    }
}
