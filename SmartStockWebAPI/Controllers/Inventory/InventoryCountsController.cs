using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Services.Inventory.Interfaces;
using BusinessObjects.Inventory;
using BusinessObjects.Inventory.Enums;
using SmartStockWebAPI.Common.Responses;
using SmartStockWebAPI.Services.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using DataAccessLayer;

namespace SmartStockWebAPI.Controllers.Inventory
{
    [ApiController]
    [Route("api/inventory-counts")]
    public class InventoryCountsController : ODataController
    {
        private readonly IInventoryCountSessionService _service;
        private readonly ICloudinaryService _cloudinaryService;

        public InventoryCountsController(IInventoryCountSessionService service, ICloudinaryService cloudinaryService)
        {
            _service = service;
            _cloudinaryService = cloudinaryService;
        }

        private int CurrentUserId => int.TryParse(Request.Headers["X-User-Id"], out var id) ? id : 1;
        private string CurrentUserRole => Request.Headers.TryGetValue("X-User-Role", out var role) ? role.ToString() : "Admin";

        // GET: api/inventory-counts
        [HttpGet]
        [EnableQuery(MaxExpansionDepth = 5)]
        public IActionResult Get()
        {
            var sessions = _service.GetSessionsWithDetails();
            // Filter sessions for Staff so they only see their own sessions
            if (CurrentUserRole == "Staff")
            {
                sessions = sessions.Where(s => s.CreatedBy == CurrentUserId);
            }
            return Ok(sessions);
        }

        // GET: api/inventory-counts/{id}
        [HttpGet("{id}")]
        [EnableQuery(MaxExpansionDepth = 5)]
        public IActionResult Get(int id)
        {
            var session = _service.GetSessionsWithDetails().FirstOrDefault(s => s.SessionID == id);
            if (session == null) return NotFound(ApiResponse<object>.Fail(404, "Count session not found."));

            // Enforce role visibility
            if (CurrentUserRole == "Staff" && session.CreatedBy != CurrentUserId)
            {
                return Forbid();
            }

            return Ok(session);
        }

        // POST: api/inventory-counts
        [HttpPost]
        public IActionResult Post([FromBody] InventoryCountSession session)
        {
            try
            {
                _service.CreateSession(session, CurrentUserId);
                return Ok(ApiResponse<InventoryCountSession>.Created(session));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail(400, ex.Message));
            }
        }

        // PUT: api/inventory-counts/{id}
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] InventoryCountSession session)
        {
            try
            {
                _service.UpdateSession(id, session, CurrentUserId, CurrentUserRole);
                return Ok(ApiResponse<object>.Ok(null, "Count session updated successfully."));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail(400, ex.Message));
            }
        }

        // POST: api/inventory-counts/{id}/submit
        [HttpPost("{id}/submit")]
        public IActionResult Submit(int id)
        {
            try
            {
                _service.SubmitSession(id, CurrentUserId);
                return Ok(ApiResponse<object>.Ok(null, "Count session submitted for approval."));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail(400, ex.Message));
            }
        }

        // POST: api/inventory-counts/{id}/approve
        [HttpPost("{id}/approve")]
        public IActionResult Approve(int id)
        {
            if (CurrentUserRole != "Admin")
                return Forbid();

            try
            {
                _service.ApproveSession(id, CurrentUserId);
                return Ok(ApiResponse<object>.Ok(null, "Count session approved successfully."));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail(400, ex.Message));
            }
        }

        // POST: api/inventory-counts/{id}/reject
        [HttpPost("{id}/reject")]
        public IActionResult Reject(int id, [FromBody] RejectRequest request)
        {
            if (CurrentUserRole != "Admin")
                return Forbid();

            try
            {
                _service.RejectSession(id, CurrentUserId, request?.RejectReason);
                return Ok(ApiResponse<object>.Ok(null, "Count session rejected successfully."));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail(400, ex.Message));
            }
        }

        // POST: api/inventory-counts/{id}/cancel
        [HttpPost("{id}/cancel")]
        public IActionResult Cancel(int id)
        {
            if (CurrentUserRole != "Admin")
                return Forbid();

            try
            {
                _service.CancelSession(id, CurrentUserId);
                return Ok(ApiResponse<object>.Ok(null, "Count session cancelled successfully."));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail(400, ex.Message));
            }
        }

        // POST: api/inventory-counts/{id}/post
        [HttpPost("{id}/post")]
        public IActionResult PostAdjustment(int id)
        {
            if (CurrentUserRole != "Admin")
                return Forbid();

            try
            {
                _service.PostAdjustment(id, CurrentUserId);
                return Ok(ApiResponse<object>.Ok(null, "Count adjustments posted to inventory successfully."));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail(400, ex.Message));
            }
        }

        // POST: api/inventory-count-details/{detailId}/evidences
        [HttpPost("/api/inventory-count-details/{detailId}/evidences")]
        public async Task<IActionResult> UploadEvidence(int detailId, IFormFile file, [FromForm] string description = "")
        {
            if (file == null) return BadRequest(ApiResponse<object>.Fail(400, "No file uploaded."));

            try
            {
                using var db = new SmartStockContext();
                var detail = db.InventoryCountDetails.Find(detailId);
                if (detail == null) return NotFound(ApiResponse<object>.Fail(404, "Count detail item not found."));

                // Upload to Cloudinary
                var imageUrl = await _cloudinaryService.UploadImageAsync(file);

                var evidence = new InventoryCountEvidence
                {
                    CountDetailID = detailId,
                    ImageUrl = imageUrl,
                    Description = description ?? "",
                    CreatedBy = CurrentUserId,
                    CreatedAt = DateTime.UtcNow.AddHours(7)
                };

                db.InventoryCountEvidences.Add(evidence);
                await db.SaveChangesAsync();

                return Ok(ApiResponse<InventoryCountEvidence>.Created(evidence));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail(400, ex.Message));
            }
        }

        // GET: api/inventory-count-details/{detailId}/evidences
        [HttpGet("/api/inventory-count-details/{detailId}/evidences")]
        public IActionResult GetEvidences(int detailId)
        {
            using var db = new SmartStockContext();
            var list = db.InventoryCountEvidences
                .Where(e => e.CountDetailID == detailId)
                .ToList();
            return Ok(ApiResponse<List<InventoryCountEvidence>>.Ok(list));
        }

        // DELETE: api/inventory-count-evidences/{id}
        [HttpDelete("/api/inventory-count-evidences/{id}")]
        public IActionResult DeleteEvidence(int id)
        {
            try
            {
                using var db = new SmartStockContext();
                var evidence = db.InventoryCountEvidences.Find(id);
                if (evidence == null) return NotFound(ApiResponse<object>.Fail(404, "Evidence not found."));

                db.InventoryCountEvidences.Remove(evidence);
                db.SaveChanges();
                return Ok(ApiResponse<object>.Ok(null, "Evidence deleted successfully."));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail(400, ex.Message));
            }
        }
    }

    public class RejectRequest
    {
        public string RejectReason { get; set; }
    }
}
