using Microsoft.AspNetCore.Mvc;
using Services.Stock.Interfaces;
using BusinessObjects.Stock;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using BusinessObjects.Stock.Enums;

namespace SmartStockWebAPI.Controllers.Stock
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockBalancesController : ControllerBase
    {
        private readonly IStockBalanceService _service;
        private readonly ISerialService _serialService;

        public StockBalancesController(IStockBalanceService service, ISerialService serialService)
        {
            _service = service;
            _serialService = serialService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<StockBalance>> Get()
        {
            var balances = _service.GetAll()
                .Include(b => b.Batch)
                .Include(b => b.StorageLocation)
                .ToList();
            return Ok(balances);
        }

        [HttpGet("by-product/{productId}")]
        public ActionResult GetByProduct(int productId)
        {
            var dbBalances = _service.GetAll()
                .Where(b => b.VariantID == productId && b.Quantity > 0 
                    && b.StorageLocation != null && b.StorageLocation.Status == BusinessObjects.Warehouse.Enums.StorageLocationStatus.ACTIVE 
                    && b.StorageLocation.Warehouse != null && b.StorageLocation.Warehouse.Status == BusinessObjects.Warehouse.Enums.WarehouseStatus.ACTIVE)
                .OrderBy(b => b.Batch != null ? b.Batch.ReceivedDate : DateTime.MinValue)
                .Select(b => new {
                    LocationID = b.LocationID,
                    LocationName = b.StorageLocation.LocationCode,
                    Quantity = b.Quantity,
                    BatchID = b.BatchID,
                    BatchNumber = b.Batch != null ? b.Batch.BatchNumber : null
                }).ToList();

            var availableSerials = _serialService.GetAll()
                .Where(s => s.VariantID == productId && s.Status == BusinessObjects.Stock.Enums.SerialStatus.AVAILABLE)
                .OrderBy(s => s.ReceivedDate)
                .Select(s => new { s.BatchID, s.SerialNumber })
                .ToList();

            var result = dbBalances.Select(b => new {
                LocationID = b.LocationID,
                LocationName = b.LocationName,
                Quantity = b.Quantity,
                BatchID = b.BatchID,
                BatchNumber = b.BatchNumber,
                Serials = availableSerials.Where(s => s.BatchID == b.BatchID).Select(s => s.SerialNumber).ToList()
            }).ToList();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public ActionResult<StockBalance> Get(int id)
        {
            var entity = _service.GetById(id);
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        [HttpPost]
        public ActionResult Post([FromBody] StockBalance entity)
        {
            _service.Add(entity);
            return Ok();
        }

        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] StockBalance entity)
        {
            _service.Update(entity);
            return Ok();
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            _service.Delete(id);
            return Ok();
        }

        [HttpPost("transfer")]
        [Authorize(Roles = "Admin, Manager, Staff")]
        public IActionResult Transfer([FromBody] DTOs.Stock.StockTransferRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            using var db = new DataAccessLayer.SmartStockContext();
            using var transaction = db.Database.BeginTransaction();
            try
            {
                if (request.SourceLocationID == request.TargetLocationID)
                {
                    return BadRequest(new { message = "Vị trí nguồn và vị trí đích phải khác nhau." });
                }

                var sourceLoc = db.StorageLocations.FirstOrDefault(l => l.LocationID == request.SourceLocationID);
                var targetLoc = db.StorageLocations.FirstOrDefault(l => l.LocationID == request.TargetLocationID);

                if (sourceLoc == null)
                {
                    return NotFound(new { message = "Không tìm thấy vị trí nguồn." });
                }
                if (targetLoc == null)
                {
                    return NotFound(new { message = "Không tìm thấy vị trí đích." });
                }

                if (sourceLoc.WarehouseID != targetLoc.WarehouseID)
                {
                    return BadRequest(new { message = "Vị trí chuyển và nhận phải thuộc cùng một nhà kho." });
                }

                if (sourceLoc.Status != BusinessObjects.Warehouse.Enums.StorageLocationStatus.ACTIVE)
                {
                    return BadRequest(new { message = $"Vị trí nguồn '{sourceLoc.LocationCode}' đang không hoạt động." });
                }
                if (targetLoc.Status != BusinessObjects.Warehouse.Enums.StorageLocationStatus.ACTIVE)
                {
                    return BadRequest(new { message = $"Vị trí đích '{targetLoc.LocationCode}' đang không hoạt động." });
                }

                var variant = db.ProductVariants
                    .Include(v => v.Product)
                    .FirstOrDefault(v => v.VariantID == request.VariantID);

                if (variant == null)
                {
                    return NotFound(new { message = "Không tìm thấy sản phẩm biến thể." });
                }

                var tracking = variant.Product?.TrackingMethod ?? BusinessObjects.Product.Enums.TrackingMethod.NONE;

                // Validate based on tracking method
                if (tracking == BusinessObjects.Product.Enums.TrackingMethod.BATCH || tracking == BusinessObjects.Product.Enums.TrackingMethod.BATCH_AND_SERIAL)
                {
                    if (!request.BatchID.HasValue || request.BatchID.Value <= 0)
                    {
                        return BadRequest(new { message = $"Sản phẩm '{variant.VariantName}' yêu cầu chọn Lô hàng để chuyển." });
                    }
                }

                if (tracking == BusinessObjects.Product.Enums.TrackingMethod.SERIAL || tracking == BusinessObjects.Product.Enums.TrackingMethod.BATCH_AND_SERIAL)
                {
                    if (request.SerialNumbers == null || request.SerialNumbers.Count != request.Quantity)
                    {
                        return BadRequest(new { message = $"Sản phẩm '{variant.VariantName}' yêu cầu chọn đúng {request.Quantity} số serial để chuyển." });
                    }
                }

                // Check source stock balance
                var sourceBalance = db.StockBalances
                    .FirstOrDefault(b => b.VariantID == request.VariantID && b.LocationID == request.SourceLocationID && b.BatchID == request.BatchID);

                if (sourceBalance == null || sourceBalance.Quantity < request.Quantity)
                {
                    int availableQty = sourceBalance?.Quantity ?? 0;
                    return BadRequest(new { message = $"Số lượng tồn kho tại vị trí nguồn không đủ để thực hiện chuyển (Yêu cầu: {request.Quantity}, Hiện có: {availableQty})." });
                }

                // Retrieve user ID
                var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                int userId = int.TryParse(userIdStr, out var uid) ? uid : 1;

                string trfCode = "TRF-" + DateTime.Now.ToString("yyyyMMddHHmmss");

                // If serial tracking, validate and update serials
                if (tracking == BusinessObjects.Product.Enums.TrackingMethod.SERIAL || tracking == BusinessObjects.Product.Enums.TrackingMethod.BATCH_AND_SERIAL)
                {
                    foreach (var sn in request.SerialNumbers)
                    {
                        if (string.IsNullOrWhiteSpace(sn)) continue;

                        var serial = db.Serials.FirstOrDefault(s => s.SerialNumber == sn.Trim() && s.VariantID == request.VariantID);
                        if (serial == null)
                        {
                            return BadRequest(new { message = $"Không tìm thấy số serial '{sn}' cho sản phẩm này." });
                        }

                        if (serial.Status != BusinessObjects.Stock.Enums.SerialStatus.AVAILABLE)
                        {
                            return BadRequest(new { message = $"Số serial '{sn}' hiện không khả dụng (Trạng thái: {serial.Status})." });
                        }

                        if (serial.LocationID != request.SourceLocationID)
                        {
                            return BadRequest(new { message = $"Số serial '{sn}' không nằm tại vị trí nguồn đã chọn." });
                        }

                        if (request.BatchID.HasValue && serial.BatchID != request.BatchID.Value)
                        {
                            return BadRequest(new { message = $"Số serial '{sn}' không thuộc Lô hàng đã chọn." });
                        }

                        // Update serial location
                        serial.LocationID = request.TargetLocationID;
                        db.Serials.Update(serial);

                        // Create Stock Movement per serial
                        var serialMovement = new StockMovement
                        {
                            VariantID = request.VariantID,
                            BatchID = request.BatchID,
                            SerialID = serial.SerialID,
                            MovementType = MovementType.TRANSFER,
                            ReferenceType = ReferenceType.ADJUSTMENT,
                            ReferenceID = 0,
                            ReferenceCode = trfCode,
                            Quantity = 1,
                            QuantityBefore = sourceBalance.Quantity,
                            QuantityAfter = sourceBalance.Quantity - 1,
                            Variance = 0,
                            FromLocationID = request.SourceLocationID,
                            ToLocationID = request.TargetLocationID,
                            CreatedBy = userId,
                            CreatedAt = DateTime.Now,
                            Remark = $"Chuyển serial {sn} từ {sourceLoc.LocationCode} sang {targetLoc.LocationCode}"
                        };
                        db.StockMovements.Add(serialMovement);
                    }
                }

                // Update balances
                int qtyBefore = sourceBalance.Quantity;
                sourceBalance.Quantity -= request.Quantity;
                sourceBalance.LastUpdated = DateTime.Now;
                if (sourceBalance.Quantity == 0)
                {
                    db.StockBalances.Remove(sourceBalance);
                }
                else
                {
                    db.StockBalances.Update(sourceBalance);
                }

                var destBalance = db.StockBalances
                    .FirstOrDefault(b => b.VariantID == request.VariantID && b.LocationID == request.TargetLocationID && b.BatchID == request.BatchID);

                if (destBalance == null)
                {
                    destBalance = new StockBalance
                    {
                        VariantID = request.VariantID,
                        BatchID = request.BatchID,
                        LocationID = request.TargetLocationID,
                        Quantity = request.Quantity,
                        UnitCost = sourceBalance.UnitCost,
                        LastUpdated = DateTime.Now
                    };
                    db.StockBalances.Add(destBalance);
                }
                else
                {
                    destBalance.Quantity += request.Quantity;
                    destBalance.LastUpdated = DateTime.Now;
                    db.StockBalances.Update(destBalance);
                }

                // Create stock movement for batch or general movement
                if (tracking != BusinessObjects.Product.Enums.TrackingMethod.SERIAL && tracking != BusinessObjects.Product.Enums.TrackingMethod.BATCH_AND_SERIAL)
                {
                    var movement = new StockMovement
                    {
                        VariantID = request.VariantID,
                        BatchID = request.BatchID,
                        MovementType = MovementType.TRANSFER,
                        ReferenceType = ReferenceType.ADJUSTMENT,
                        ReferenceID = 0,
                        ReferenceCode = trfCode,
                        Quantity = request.Quantity,
                        QuantityBefore = qtyBefore,
                        QuantityAfter = sourceBalance.Quantity,
                        Variance = 0,
                        FromLocationID = request.SourceLocationID,
                        ToLocationID = request.TargetLocationID,
                        CreatedBy = userId,
                        CreatedAt = DateTime.Now,
                        Remark = $"Chuyển từ {sourceLoc.LocationCode} sang {targetLoc.LocationCode}"
                    };
                    db.StockMovements.Add(movement);
                }

                db.SaveChanges();
                transaction.Commit();

                return Ok(new { success = true, message = "Chuyển vị trí thành công!" });
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return BadRequest(new { message = "Lỗi khi chuyển vị trí: " + ex.Message });
            }
        }
    }
}