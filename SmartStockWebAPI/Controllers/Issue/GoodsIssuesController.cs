using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.EntityFrameworkCore;
using SmartStockWebAPI.Common.Constants;
using SmartStockWebAPI.Common.Responses;
using SmartStockWebAPI.DTOs.Issue;
using BusinessObjects.Issue;
using Services.Issue.Interfaces;
using System.Security.Claims;
using Services.Stock.Interfaces;

namespace SmartStockWebAPI.Controllers.Issue
{
    [Route("api/goods-issues")]
    [ApiController]
    [Authorize(Roles = "Admin, Manager, Staff")]
    public class GoodsIssuesController : ControllerBase
    {
        private readonly IGoodsIssueService _issueService;
        private readonly ISerialService _serialService;

        public GoodsIssuesController(IGoodsIssueService issueService, ISerialService serialService)
        {
            _issueService = issueService;
            _serialService = serialService;
        }

        [HttpGet]
        [EnableQuery]
        public IActionResult GetList()
        {
            var issues = _issueService.GetAll().Include(i => i.CreatedByUser).AsQueryable();
            return Ok(issues);
        }

        [HttpGet("{id}")]
        public IActionResult GetDetail(int id)
        {
            var issue = _issueService.GetAll()
                .Include(i => i.Details).ThenInclude(d => d.ProductVariant).ThenInclude(v => v.Product)
                .Include(i => i.Details).ThenInclude(d => d.StorageLocation)
                .Include(i => i.Details).ThenInclude(d => d.Unit)
                .Include(i => i.Details).ThenInclude(d => d.Allocations).ThenInclude(a => a.Batch)
                .Include(i => i.Details).ThenInclude(d => d.Serials).ThenInclude(s => s.Serial)
                .Include(i => i.CreatedByUser)
                .FirstOrDefault(i => i.IssueID == id);
                
            if (issue == null)
            {
                return NotFound(ApiResponse<object>.Fail(404, SystemMessages.NOT_FOUND));
            }

            return Ok(ApiResponse<GoodsIssue>.Ok(issue));
        }

        [HttpPost]
        public IActionResult Create([FromBody] GoodsIssueCreateDTO request)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int userId = int.TryParse(userIdStr, out var id) ? id : 0;
            var role = User.FindFirstValue(ClaimTypes.Role);

            try
            {


                var issueId = _issueService.CreateIssue(request, userId, role);
                return Ok(ApiResponse<object>.Created(new { IssueID = issueId }));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail(400, ex.Message));
            }
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] GoodsIssueUpdateDTO request)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int userId = int.TryParse(userIdStr, out var uid) ? uid : 0;
            var role = User.FindFirstValue(ClaimTypes.Role);

            try
            {


                _issueService.UpdateIssue(id, request, userId, role);
                return Ok(ApiResponse<object>.Ok(null, SystemMessages.SUCCESS));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail(400, ex.Message));
            }
        }

        [HttpPost("{id}/submit")]
        public IActionResult Submit(int id)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int userId = int.TryParse(userIdStr, out var uid) ? uid : 0;

            try
            {
                _issueService.SubmitIssue(id, userId);
                return Ok(ApiResponse<object>.Ok(null, SystemMessages.ISSUE_SUBMITTED));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail(400, ex.Message));
            }
        }

        [HttpPost("{id}/approve")]
        [Authorize(Roles = "Admin, Manager")]
        public IActionResult Approve(int id)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int userId = int.TryParse(userIdStr, out var uid) ? uid : 0;

            try
            {
                _issueService.ApproveIssue(id, userId);
                return Ok(ApiResponse<object>.Ok(null, SystemMessages.ISSUE_APPROVED));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail(400, ex.Message));
            }
        }

        [HttpPost("{id}/cancel")]
        [Authorize(Roles = "Admin, Manager")]
        public IActionResult Cancel(int id)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int userId = int.TryParse(userIdStr, out var uid) ? uid : 0;

            try
            {
                _issueService.CancelIssue(id, userId);
                return Ok(ApiResponse<object>.Ok(null, "Đã hủy phiếu."));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail(400, ex.Message));
            }
        }

        [HttpPost("{id}/reject")]
        [Authorize(Roles = "Admin, Manager")]
        public IActionResult Reject(int id, [FromBody] RejectRequestDTO req)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int userId = int.TryParse(userIdStr, out var uid) ? uid : 0;

            try
            {
                _issueService.RejectIssue(id, req.Reason, userId);
                return Ok(ApiResponse<object>.Ok(null, SystemMessages.ISSUE_REJECTED));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail(400, ex.Message));
            }
        }

        [HttpPost("{id}/post")]
        [Authorize(Roles = "Admin, Manager, Staff")]
        public IActionResult PostIssue(int id)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int userId = int.TryParse(userIdStr, out var uid) ? uid : 0;

            try
            {
                _issueService.PostIssue(id, userId);
                return Ok(ApiResponse<object>.Ok(null, SystemMessages.ISSUE_POSTED));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail(400, ex.Message));
            }
        }

        [HttpPost("import-serials")]
        public IActionResult ImportSerials(Microsoft.AspNetCore.Http.IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(ApiResponse<object>.Fail(400, "Vui lòng chọn file Excel."));

            var ext = System.IO.Path.GetExtension(file.FileName).ToLower();
            if (ext != ".xlsx")
                return BadRequest(ApiResponse<object>.Fail(400, "Định dạng file không hỗ trợ, vui lòng dùng .xlsx"));

            try
            {
                var serials = new List<string>();
                using (var stream = new System.IO.MemoryStream())
                {
                    file.CopyTo(stream);
                    using (var workbook = new ClosedXML.Excel.XLWorkbook(stream))
                    {
                        var worksheet = workbook.Worksheet(1);
                        var rows = worksheet.RangeUsed().RowsUsed();

                        bool isFirstRow = true;
                        foreach (var row in rows)
                        {
                            if (isFirstRow)
                            {
                                isFirstRow = false;
                                continue;
                            }
                            
                            var serial = row.Cell(1).GetString()?.Trim();
                            if (!string.IsNullOrEmpty(serial))
                            {
                                serials.Add(serial);
                            }
                        }
                    }
                }

                return Ok(ApiResponse<List<string>>.Ok(serials, "Import danh sách Serial thành công"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail(400, "Lỗi đọc file Excel: " + ex.Message));
            }
        }
    }
}