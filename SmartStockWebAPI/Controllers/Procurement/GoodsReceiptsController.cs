using Microsoft.AspNetCore.Mvc;
using Services.Procurement.Interfaces;
using Services.Stock.Interfaces;
using BusinessObjects.Procurement;
using BusinessObjects.Stock;
using BusinessObjects.Stock.Enums;
using System.Collections.Generic;
using System.Linq;
using SmartStockWebAPI.DTOs.Procurement;
using Microsoft.AspNetCore.Authorization;
using System;
using BusinessObjects.Product.Enums;
using BusinessObjects.Procurement.Enums;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using DataAccessLayer;

namespace SmartStockWebAPI.Controllers.Procurement
{
    [Route("api/[controller]")]
    [ApiController]
    public class GoodsReceiptsController : ControllerBase
    {
        private readonly IGoodsReceiptService _service;
        private readonly IStockBalanceService _stockBalanceService;
        private readonly IStockMovementService _stockMovementService;

        public GoodsReceiptsController(
            IGoodsReceiptService service,
            IStockBalanceService stockBalanceService,
            IStockMovementService stockMovementService)
        {
            _service = service;
            _stockBalanceService = stockBalanceService;
            _stockMovementService = stockMovementService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<GoodsReceiptListDTO>> Get()
        {
            var list = _service.GetGoodsReceiptsWithDetails()
                .OrderByDescending(g => g.ReceiptID)
                .Select(g => new GoodsReceiptListDTO
                {
                    ReceiptID = g.ReceiptID,
                    ReceiptCode = g.ReceiptCode,
                    ReceiptDate = g.ReceiptDate,
                    SupplierName = g.Supplier != null ? g.Supplier.SupplierName : "Không xác định",
                    TotalItems = g.Details != null ? g.Details.Sum(d => d.Quantity) : 0,
                    Status = g.Status.ToString(),
                    CreatedByName = g.CreatedByUser != null ? g.CreatedByUser.FullName : "Không xác định",
                    ApprovedBy = g.ApprovedBy,
                    // Người duyệt đơn: user được chỉ định trong trường ApprovedBy
                    ApprovedByName = g.ApprovedByUser != null ? g.ApprovedByUser.FullName : null,
                    TotalAmount = g.TotalAmount
                }).ToList();

            return Ok(list);
        }

        [HttpGet("{id}")]
        public ActionResult<GoodsReceiptDetailDTO> Get(int id)
        {
            using var db = new DataAccessLayer.SmartStockContext();
            var g = db.GoodsReceipts
                .Include(x => x.Supplier)
                .Include(x => x.CreatedByUser)
                .Include(x => x.ApprovedByUser)
                .Include(x => x.Details)
                    .ThenInclude(d => d.ProductVariant)
                        .ThenInclude(v => v.Product)
                .Include(x => x.Details)
                    .ThenInclude(d => d.StorageLocation)
                .Include(x => x.Details)
                    .ThenInclude(d => d.Unit)
                .Include(x => x.Details)
                    .ThenInclude(d => d.Serials)
                        .ThenInclude(rs => rs.Serial)
                .FirstOrDefault(x => x.ReceiptID == id);

            if (g == null) return NotFound();

            var detailIds = g.Details.Select(d => d.ReceiptDetailID).ToList();
            var batches = db.Batches.Where(b => detailIds.Contains(b.ReceiptDetailID)).ToList();

            var detail = new GoodsReceiptDetailDTO
            {
                ReceiptID = g.ReceiptID,
                ReceiptCode = g.ReceiptCode,
                ReceiptDate = g.ReceiptDate,
                SupplierName = g.Supplier != null ? g.Supplier.SupplierName : "Không xác định",
                SupplierID = g.SupplierID,
                CreatedByName = g.CreatedByUser != null ? g.CreatedByUser.FullName : "Không xác định",
                ApprovedByName = g.ApprovedByUser != null ? g.ApprovedByUser.FullName : null,
                ApprovedBy = g.ApprovedBy,
                Status = g.Status.ToString(),
                Note = g.Note,
                CreatedAt = g.CreatedAt,
                ApprovedAt = g.ApprovedAt,
                TotalAmount = g.TotalAmount,
                Items = g.Details != null ? g.Details.Select(d => {
                    var batch = batches.FirstOrDefault(b => b.ReceiptDetailID == d.ReceiptDetailID);
                    decimal factor = 1.0m;
                    int baseUnitId = d.ProductVariant?.Product?.BaseUnitID ?? 0;
                    if (d.UnitID != baseUnitId)
                    {
                        var pu = db.ProductUnits.FirstOrDefault(u => u.VariantID == d.VariantID && u.UnitID == d.UnitID);
                        if (pu != null) factor = pu.ConversionFactor;
                    }
                    var baseUnit = db.Units.FirstOrDefault(u => u.UnitID == baseUnitId);
                    var itemUnit = db.Units.FirstOrDefault(u => u.UnitID == d.UnitID);
                    return new GoodsReceiptDetailItemDTO
                    {
                        ReceiptDetailID = d.ReceiptDetailID,
                        ProductID = d.VariantID,
                        ProductName = d.ProductVariant != null && d.ProductVariant.Product != null ? d.ProductVariant.Product.ProductName : "Không xác định",
                        SKU = d.ProductVariant != null ? d.ProductVariant.SKU : "Không xác định",
                        ImageUrl = d.ProductVariant != null ? d.ProductVariant.ImageUrl : null,
                        LocationCode = d.StorageLocation != null ? d.StorageLocation.LocationCode : "Không xác định",
                        LocationID = d.LocationID,
                        UnitSymbol = itemUnit != null ? itemUnit.Symbol : (d.Unit != null ? d.Unit.Symbol : "Không xác định"),
                        UnitID = d.UnitID,
                        Quantity = d.Quantity,
                        UnitPrice = d.UnitPrice,
                        TrackingMethod = d.ProductVariant != null && d.ProductVariant.Product != null ? (int)d.ProductVariant.Product.TrackingMethod : 0,
                        BatchNumber = batch?.BatchNumber,
                        ManufactureDate = batch?.ManufactureDate,
                        ExpiryDate = batch?.ExpiryDate,
                        SerialNumbers = d.Serials != null ? d.Serials.Select(s => s.Serial?.SerialNumber).Where(sn => sn != null).ToList()! : new List<string>(),
                        BaseUnitSymbol = baseUnit?.Symbol,
                        ConversionFactor = factor,
                        InventoryQuantity = d.InventoryQuantity,
                        InventoryUnitPrice = d.InventoryUnitPrice
                    };
                }).ToList() : new List<GoodsReceiptDetailItemDTO>()
            };

            return Ok(detail);
        }

        [HttpPost]
        public ActionResult Post([FromBody] GoodsReceiptCreateDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            using var db = new SmartStockContext();
            using var transaction = db.Database.BeginTransaction();
            try
            {
                var receipt = new GoodsReceipt
                {
                    SupplierID = dto.SupplierID,
                    ReceiptDate = DateTime.Now,
                    Note = dto.Note ?? string.Empty,
                    CreatedBy = dto.CreatedBy <= 0 ? 1 : dto.CreatedBy,
                    ApprovedBy = dto.ApprovedBy,
                    ReceiptCode = "GR-" + DateTime.Now.ToString("yyyyMMdd") + "-" + new Random().Next(1000, 9999),
                    Status = ReceiptStatus.DRAFT,
                    CreatedAt = DateTime.Now,
                    TotalAmount = dto.Items.Sum(i => i.Quantity * i.UnitPrice) * 1.1m
                };

                db.GoodsReceipts.Add(receipt);
                db.SaveChanges();

                foreach (var item in dto.Items)
                {
                    var variant = db.ProductVariants
                        .Include(v => v.Product)
                        .FirstOrDefault(v => v.VariantID == item.ProductID);

                    if (variant == null)
                    {
                        throw new InvalidOperationException($"Không tìm thấy sản phẩm biến thể có ID {item.ProductID}");
                    }

                    int baseUnitId = variant.Product?.BaseUnitID ?? 0;
                    decimal factor = 1.0m;
                    if (item.UnitID != baseUnitId)
                    {
                        var pu = db.ProductUnits.FirstOrDefault(u => u.VariantID == item.ProductID && u.UnitID == item.UnitID);
                        if (pu != null) factor = pu.ConversionFactor;
                    }

                    var detail = new GoodsReceiptDetail
                    {
                        ReceiptID = receipt.ReceiptID,
                        VariantID = item.ProductID,
                        LocationID = item.LocationID,
                        UnitID = item.UnitID,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        ConversionRate = factor,
                        InventoryQuantity = (int)Math.Round(item.Quantity * factor),
                        InventoryUnitPrice = factor == 0 ? 0 : item.UnitPrice / factor
                    };
                    db.GoodsReceiptDetails.Add(detail);
                    db.SaveChanges();

                    var tracking = variant.Product?.TrackingMethod ?? TrackingMethod.NONE;

                    if (tracking == TrackingMethod.BATCH)
                    {
                        if (string.IsNullOrWhiteSpace(item.BatchNumber))
                        {
                            throw new InvalidOperationException($"Sản phẩm '{variant.VariantName}' yêu cầu nhập Số lô.");
                        }

                        var batch = new Batch
                        {
                            VariantID = item.ProductID,
                            ReceiptDetailID = detail.ReceiptDetailID,
                            BatchNumber = item.BatchNumber.Trim(),
                            ReceivedDate = receipt.ReceiptDate,
                            ManufactureDate = item.ManufactureDate,
                            ExpiryDate = item.ExpiryDate,
                            Status = BatchStatus.DRAFT
                        };
                        db.Batches.Add(batch);
                    }
                    else if (tracking == TrackingMethod.SERIAL)
                    {
                        if (item.SerialNumbers == null || item.SerialNumbers.Count == 0)
                        {
                            throw new InvalidOperationException($"Sản phẩm '{variant.VariantName}' yêu cầu nhập danh sách Số serial.");
                        }

                        int expectedSerialsCount = (int)Math.Round(item.Quantity * factor);
                        if (item.SerialNumbers.Count != expectedSerialsCount)
                        {
                            throw new InvalidOperationException($"Sản phẩm '{variant.VariantName}' yêu cầu nhập đúng {expectedSerialsCount} số serial (số lượng cơ bản = {item.Quantity} * hệ số {factor}), hiện có {item.SerialNumbers.Count} serial.");
                        }

                        foreach (var sn in item.SerialNumbers)
                        {
                            if (string.IsNullOrWhiteSpace(sn)) continue;
                            
                            var dup = db.Serials.Any(s => s.SerialNumber == sn.Trim());
                            if (dup)
                            {
                                throw new InvalidOperationException($"Số serial '{sn.Trim()}' đã tồn tại trong hệ thống.");
                            }

                            var serial = new Serial
                            {
                                VariantID = item.ProductID,
                                SerialNumber = sn.Trim(),
                                ReceivedDate = receipt.ReceiptDate,
                                Status = SerialStatus.DRAFT
                            };
                            db.Serials.Add(serial);
                            db.SaveChanges();

                            var detailSerial = new ReceiptDetailSerial
                            {
                                ReceiptDetailID = detail.ReceiptDetailID,
                                SerialID = serial.SerialID
                            };
                            db.ReceiptDetailSerials.Add(detailSerial);
                        }
                    }
                    else if (tracking == TrackingMethod.BATCH_AND_SERIAL)
                    {
                        if (string.IsNullOrWhiteSpace(item.BatchNumber))
                        {
                            throw new InvalidOperationException($"Sản phẩm '{variant.VariantName}' yêu cầu nhập Số lô.");
                        }
                        if (item.SerialNumbers == null || item.SerialNumbers.Count == 0)
                        {
                            throw new InvalidOperationException($"Sản phẩm '{variant.VariantName}' yêu cầu nhập danh sách Số serial.");
                        }

                        int expectedSerialsCount = (int)Math.Round(item.Quantity * factor);
                        if (item.SerialNumbers.Count != expectedSerialsCount)
                        {
                            throw new InvalidOperationException($"Sản phẩm '{variant.VariantName}' yêu cầu nhập đúng {expectedSerialsCount} số serial (số lượng cơ bản = {item.Quantity} * hệ số {factor}), hiện có {item.SerialNumbers.Count} serial.");
                        }

                        var batch = new Batch
                        {
                            VariantID = item.ProductID,
                            ReceiptDetailID = detail.ReceiptDetailID,
                            BatchNumber = item.BatchNumber.Trim(),
                            ReceivedDate = receipt.ReceiptDate,
                            ManufactureDate = item.ManufactureDate,
                            ExpiryDate = item.ExpiryDate,
                            Status = BatchStatus.DRAFT
                        };
                        db.Batches.Add(batch);
                        db.SaveChanges(); // Save batch to get BatchID

                        foreach (var sn in item.SerialNumbers)
                        {
                            if (string.IsNullOrWhiteSpace(sn)) continue;

                            var dup = db.Serials.Any(s => s.SerialNumber == sn.Trim());
                            if (dup)
                            {
                                throw new InvalidOperationException($"Số serial '{sn.Trim()}' đã tồn tại trong hệ thống.");
                            }

                            var serial = new Serial
                            {
                                VariantID = item.ProductID,
                                BatchID = batch.BatchID, // Associate with Batch!
                                SerialNumber = sn.Trim(),
                                ReceivedDate = receipt.ReceiptDate,
                                Status = SerialStatus.DRAFT
                            };
                            db.Serials.Add(serial);
                            db.SaveChanges();

                            var detailSerial = new ReceiptDetailSerial
                            {
                                ReceiptDetailID = detail.ReceiptDetailID,
                                SerialID = serial.SerialID
                            };
                            db.ReceiptDetailSerials.Add(detailSerial);
                        }
                    }
                }

                db.SaveChanges();
                transaction.Commit();

                return Ok(new { success = true, receiptId = receipt.ReceiptID, code = receipt.ReceiptCode });
            }
            catch (System.Exception ex)
            {
                transaction.Rollback();
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] GoodsReceiptUpdateDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            using var db = new SmartStockContext();
            var existing = db.GoodsReceipts
                .Include(g => g.Details)
                .FirstOrDefault(x => x.ReceiptID == id);

            if (existing == null) return NotFound();

            if (existing.Status != ReceiptStatus.DRAFT)
            {
                return BadRequest(new { message = "Chỉ có thể chỉnh sửa phiếu nhập kho ở trạng thái nháp (DRAFT)." });
            }

            using var transaction = db.Database.BeginTransaction();
            try
            {
                existing.SupplierID = dto.SupplierID;
                existing.ReceiptDate = DateTime.Now;
                existing.Note = dto.Note ?? string.Empty;
                existing.ApprovedBy = dto.ApprovedBy;
                existing.TotalAmount = dto.Items.Sum(i => i.Quantity * i.UnitPrice) * 1.1m;

                var detailIds = existing.Details.Select(d => d.ReceiptDetailID).ToList();

                var batchesToDelete = db.Batches.Where(b => detailIds.Contains(b.ReceiptDetailID)).ToList();
                db.Batches.RemoveRange(batchesToDelete);

                var rdsToDelete = db.ReceiptDetailSerials.Where(r => detailIds.Contains(r.ReceiptDetailID)).ToList();
                var serialIds = rdsToDelete.Select(r => r.SerialID).ToList();
                var serialsToDelete = db.Serials.Where(s => serialIds.Contains(s.SerialID)).ToList();

                db.ReceiptDetailSerials.RemoveRange(rdsToDelete);
                db.Serials.RemoveRange(serialsToDelete);
                db.GoodsReceiptDetails.RemoveRange(existing.Details);
                db.SaveChanges();

                foreach (var item in dto.Items)
                {
                    var variant = db.ProductVariants
                        .Include(v => v.Product)
                        .FirstOrDefault(v => v.VariantID == item.ProductID);

                    if (variant == null)
                    {
                        throw new InvalidOperationException($"Không tìm thấy sản phẩm biến thể có ID {item.ProductID}");
                    }

                    int baseUnitId = variant.Product?.BaseUnitID ?? 0;
                    decimal factor = 1.0m;
                    if (item.UnitID != baseUnitId)
                    {
                        var pu = db.ProductUnits.FirstOrDefault(u => u.VariantID == item.ProductID && u.UnitID == item.UnitID);
                        if (pu != null) factor = pu.ConversionFactor;
                    }

                    var detail = new GoodsReceiptDetail
                    {
                        ReceiptID = existing.ReceiptID,
                        VariantID = item.ProductID,
                        LocationID = item.LocationID,
                        UnitID = item.UnitID,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        ConversionRate = factor,
                        InventoryQuantity = (int)Math.Round(item.Quantity * factor),
                        InventoryUnitPrice = factor == 0 ? 0 : item.UnitPrice / factor
                    };
                    db.GoodsReceiptDetails.Add(detail);
                    db.SaveChanges();

                    var tracking = variant.Product?.TrackingMethod ?? TrackingMethod.NONE;

                    if (tracking == TrackingMethod.BATCH)
                    {
                        if (string.IsNullOrWhiteSpace(item.BatchNumber))
                        {
                            throw new InvalidOperationException($"Sản phẩm '{variant.VariantName}' yêu cầu nhập Số lô.");
                        }

                        var batch = new Batch
                        {
                            VariantID = item.ProductID,
                            ReceiptDetailID = detail.ReceiptDetailID,
                            BatchNumber = item.BatchNumber.Trim(),
                            ReceivedDate = existing.ReceiptDate,
                            ManufactureDate = item.ManufactureDate,
                            ExpiryDate = item.ExpiryDate,
                            Status = BatchStatus.DRAFT
                        };
                        db.Batches.Add(batch);
                    }
                    else if (tracking == TrackingMethod.SERIAL)
                    {
                        if (item.SerialNumbers == null || item.SerialNumbers.Count == 0)
                        {
                            throw new InvalidOperationException($"Sản phẩm '{variant.VariantName}' yêu cầu nhập danh sách Số serial.");
                        }

                        int expectedSerialsCount = (int)Math.Round(item.Quantity * factor);
                        if (item.SerialNumbers.Count != expectedSerialsCount)
                        {
                            throw new InvalidOperationException($"Sản phẩm '{variant.VariantName}' yêu cầu nhập đúng {expectedSerialsCount} số serial (số lượng cơ bản = {item.Quantity} * hệ số {factor}), hiện có {item.SerialNumbers.Count} serial.");
                        }

                        foreach (var sn in item.SerialNumbers)
                        {
                            if (string.IsNullOrWhiteSpace(sn)) continue;

                            var dup = db.Serials.Any(s => s.SerialNumber == sn.Trim());
                            if (dup)
                            {
                                throw new InvalidOperationException($"Số serial '{sn.Trim()}' đã tồn tại trong hệ thống.");
                            }

                            var serial = new Serial
                            {
                                VariantID = item.ProductID,
                                SerialNumber = sn.Trim(),
                                ReceivedDate = existing.ReceiptDate,
                                Status = SerialStatus.DRAFT
                            };
                            db.Serials.Add(serial);
                            db.SaveChanges();

                            var detailSerial = new ReceiptDetailSerial
                            {
                                ReceiptDetailID = detail.ReceiptDetailID,
                                SerialID = serial.SerialID
                            };
                            db.ReceiptDetailSerials.Add(detailSerial);
                        }
                    }
                    else if (tracking == TrackingMethod.BATCH_AND_SERIAL)
                    {
                        if (string.IsNullOrWhiteSpace(item.BatchNumber))
                        {
                            throw new InvalidOperationException($"Sản phẩm '{variant.VariantName}' yêu cầu nhập Số lô.");
                        }
                        if (item.SerialNumbers == null || item.SerialNumbers.Count == 0)
                        {
                            throw new InvalidOperationException($"Sản phẩm '{variant.VariantName}' yêu cầu nhập danh sách Số serial.");
                        }

                        int expectedSerialsCount = (int)Math.Round(item.Quantity * factor);
                        if (item.SerialNumbers.Count != expectedSerialsCount)
                        {
                            throw new InvalidOperationException($"Sản phẩm '{variant.VariantName}' yêu cầu nhập đúng {expectedSerialsCount} số serial (số lượng cơ bản = {item.Quantity} * hệ số {factor}), hiện có {item.SerialNumbers.Count} serial.");
                        }

                        var batch = new Batch
                        {
                            VariantID = item.ProductID,
                            ReceiptDetailID = detail.ReceiptDetailID,
                            BatchNumber = item.BatchNumber.Trim(),
                            ReceivedDate = existing.ReceiptDate,
                            ManufactureDate = item.ManufactureDate,
                            ExpiryDate = item.ExpiryDate,
                            Status = BatchStatus.DRAFT
                        };
                        db.Batches.Add(batch);
                        db.SaveChanges(); // Save batch to get BatchID

                        foreach (var sn in item.SerialNumbers)
                        {
                            if (string.IsNullOrWhiteSpace(sn)) continue;

                            var dup = db.Serials.Any(s => s.SerialNumber == sn.Trim());
                            if (dup)
                            {
                                throw new InvalidOperationException($"Số serial '{sn.Trim()}' đã tồn tại trong hệ thống.");
                            }

                            var serial = new Serial
                            {
                                VariantID = item.ProductID,
                                BatchID = batch.BatchID, // Associate with Batch!
                                SerialNumber = sn.Trim(),
                                ReceivedDate = existing.ReceiptDate,
                                Status = SerialStatus.DRAFT
                            };
                            db.Serials.Add(serial);
                            db.SaveChanges();

                            var detailSerial = new ReceiptDetailSerial
                            {
                                ReceiptDetailID = detail.ReceiptDetailID,
                                SerialID = serial.SerialID
                            };
                            db.ReceiptDetailSerials.Add(detailSerial);
                        }
                    }
                }

                db.SaveChanges();
                transaction.Commit();

                return Ok(new { success = true, message = "Chỉnh sửa phiếu nhập kho thành công!" });
            }
            catch (System.Exception ex)
            {
                transaction.Rollback();
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            _service.Delete(id);
            return Ok();
        }

        [HttpPost("{id}/submit")]
        public ActionResult Submit(int id)
        {
            try
            {
                var receipt = _service.GetGoodsReceiptsWithDetails().FirstOrDefault(x => x.ReceiptID == id);
                if (receipt == null) return NotFound();

                if (receipt.Status != ReceiptStatus.DRAFT)
                {
                    return BadRequest(new { message = "Chỉ có thể gửi duyệt phiếu nhập ở trạng thái nháp (DRAFT)." });
                }

                if (receipt.ApprovedBy == null || receipt.ApprovedBy <= 0)
                {
                    return BadRequest(new { message = "Vui lòng chọn người duyệt trước khi gửi duyệt." });
                }
                
                receipt.Status = ReceiptStatus.PENDING;
                _service.Update(receipt);
                return Ok(new { success = true, message = "Phiếu nhập kho đã được gửi duyệt thành công!" });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{id}/cancel")]
        [Authorize(Roles = "Admin, Manager")]
        public ActionResult Cancel(int id)
        {
            try
            {
                using var db = new SmartStockContext();
                var receipt = db.GoodsReceipts
                    .Include(r => r.Details)
                    .FirstOrDefault(r => r.ReceiptID == id);

                if (receipt == null) return NotFound();
                
                if (receipt.Status != ReceiptStatus.DRAFT && receipt.Status != ReceiptStatus.PENDING)
                {
                    return BadRequest(new { message = "Chỉ có thể hủy phiếu nháp hoặc phiếu đang chờ duyệt." });
                }

                var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                int userId = int.TryParse(userIdStr, out var uid) ? uid : 0;
                var role = User.FindFirstValue(ClaimTypes.Role);

                if (role == "Manager" && receipt.Status == ReceiptStatus.PENDING && receipt.ApprovedBy != userId)
                {
                    return StatusCode(403, new { message = "Bạn không được phân công hủy/từ chối phiếu nhập kho này." });
                }

                using var transaction = db.Database.BeginTransaction();
                try
                {
                    if (receipt.Status == ReceiptStatus.DRAFT)
                    {
                        receipt.Status = ReceiptStatus.CANCELLED;
                    }
                    else if (receipt.Status == ReceiptStatus.PENDING)
                    {
                        receipt.Status = ReceiptStatus.REJECTED;
                    }

                    var detailIds = receipt.Details.Select(d => d.ReceiptDetailID).ToList();
                    
                    var batches = db.Batches.Where(b => detailIds.Contains(b.ReceiptDetailID)).ToList();
                    foreach (var batch in batches)
                    {
                        batch.Status = BatchStatus.CANCELLED;
                        db.Batches.Update(batch);
                    }

                    var detailSerials = db.ReceiptDetailSerials
                        .Include(ds => ds.Serial)
                        .Where(ds => detailIds.Contains(ds.ReceiptDetailID))
                        .ToList();
                    foreach (var ds in detailSerials)
                    {
                        if (ds.Serial != null)
                        {
                            ds.Serial.Status = SerialStatus.CANCELLED;
                            db.Serials.Update(ds.Serial);
                        }
                    }

                    db.GoodsReceipts.Update(receipt);
                    db.SaveChanges();
                    transaction.Commit();
                }
                catch (System.Exception ex)
                {
                    transaction.Rollback();
                    return BadRequest(new { message = "Lỗi hủy phiếu: " + ex.Message });
                }

                return Ok(new { success = true, message = "Phiếu nhập kho đã được hủy thành công!" });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{id}/approve")]
        [Authorize(Roles = "Admin, Manager")]
        public ActionResult Approve(int id)
        {
            try
            {
                var receipt = _service.GetById(id);
                if (receipt == null) return NotFound();

                // Cho phép duyệt phiếu ở trạng thái nháp (DRAFT) hoặc đang chờ duyệt (PENDING).
                if (receipt.Status != ReceiptStatus.PENDING && receipt.Status != ReceiptStatus.DRAFT)
                {
                    return BadRequest(new { message = "Chỉ có thể duyệt phiếu đang ở trạng thái nháp (DRAFT) hoặc chờ duyệt (PENDING)." });
                }

                var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                int userId = int.TryParse(userIdStr, out var uid) ? uid : 0;
                var role = User.FindFirstValue(ClaimTypes.Role);

                // Manager chỉ được duyệt phiếu mà mình được chỉ định (ApprovedBy == userId).
                // Admin có thể duyệt bất kỳ phiếu nào.
                if (role == "Manager" && receipt.ApprovedBy != userId)
                {
                    return StatusCode(403, new { message = "Bạn không được phân công duyệt phiếu nhập kho này." });
                }

                receipt.ApprovedBy = userId;
                receipt.ApprovedAt = DateTime.Now;
                receipt.Status = ReceiptStatus.APPROVED;
                
                _service.Update(receipt);
                return Ok(new { success = true, message = "Phiếu nhập kho đã được duyệt thành công!" });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{id}/post")]
        [Authorize(Roles = "Admin, Manager")]
        public ActionResult PostReceipt(int id)
        {
            try
            {
                using var db = new SmartStockContext();
                var receipt = db.GoodsReceipts
                    .Include(r => r.Details)
                        .ThenInclude(d => d.ProductVariant)
                            .ThenInclude(pv => pv.Product)
                    .FirstOrDefault(r => r.ReceiptID == id);

                if (receipt == null) return NotFound();

                if (receipt.Status != ReceiptStatus.APPROVED)
                {
                    return BadRequest(new { message = "Chỉ có thể nhập kho phiếu đã được duyệt." });
                }

                var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                int userId = int.TryParse(userIdStr, out var uid) ? uid : 1;

                using var transaction = db.Database.BeginTransaction();
                try
                {
                    var detailIds = receipt.Details.Select(d => d.ReceiptDetailID).ToList();
                    var batches = db.Batches.Where(b => detailIds.Contains(b.ReceiptDetailID)).ToList();
                    var detailSerials = db.ReceiptDetailSerials
                        .Include(ds => ds.Serial)
                        .Where(ds => detailIds.Contains(ds.ReceiptDetailID))
                        .ToList();

                    foreach (var detail in receipt.Details)
                    {
                        var tracking = detail.ProductVariant?.Product?.TrackingMethod ?? TrackingMethod.NONE;
                        int? batchId = null;

                        if (tracking == TrackingMethod.BATCH || tracking == TrackingMethod.BATCH_AND_SERIAL)
                        {
                            var b = batches.FirstOrDefault(x => x.ReceiptDetailID == detail.ReceiptDetailID);
                            if (b != null)
                            {
                                batchId = b.BatchID;
                                b.Status = BatchStatus.ACTIVE;
                                b.ReceivedDate = DateTime.Now;
                                db.Batches.Update(b);
                            }
                        }

                        // Determine conversion factor to basic unit
                        decimal factor = 1.0m;
                        int baseUnitId = detail.ProductVariant?.Product?.BaseUnitID ?? 0;
                        if (detail.UnitID != baseUnitId)
                        {
                            var pu = db.ProductUnits.FirstOrDefault(u => u.VariantID == detail.VariantID && u.UnitID == detail.UnitID);
                            if (pu != null) factor = pu.ConversionFactor;
                        }
                        int baseQty = (int)Math.Round(detail.Quantity * factor);

                        // Update StockBalance (always in basic unit)
                        var balance = db.StockBalances
                            .FirstOrDefault(b => b.VariantID == detail.VariantID && b.LocationID == detail.LocationID && b.BatchID == batchId);

                        int qtyBefore = 0;
                        int qtyAfter = 0;

                        if (balance == null)
                        {
                            qtyBefore = 0;
                            qtyAfter = baseQty;

                            balance = new BusinessObjects.Stock.StockBalance
                            {
                                VariantID = detail.VariantID,
                                BatchID = batchId,
                                LocationID = detail.LocationID,
                                Quantity = qtyAfter,
                                UnitCost = detail.InventoryUnitPrice,
                                LastUpdated = DateTime.Now
                            };
                            db.StockBalances.Add(balance);
                        }
                        else
                        {
                            qtyBefore = balance.Quantity;
                            qtyAfter = qtyBefore + baseQty;

                            // Calculate moving average cost
                            if (qtyAfter > 0)
                            {
                                decimal totalValueBefore = qtyBefore * balance.UnitCost;
                                decimal newValue = baseQty * detail.InventoryUnitPrice;
                                balance.UnitCost = (totalValueBefore + newValue) / qtyAfter;
                            }

                            balance.Quantity = qtyAfter;
                            balance.LastUpdated = DateTime.Now;
                            db.StockBalances.Update(balance);
                        }
                        db.SaveChanges();

                        // Create StockMovements
                        if (tracking == TrackingMethod.SERIAL || tracking == TrackingMethod.BATCH_AND_SERIAL)
                        {
                            var itemSerials = detailSerials.Where(ds => ds.ReceiptDetailID == detail.ReceiptDetailID).ToList();
                            int count = 0;
                            foreach (var itemSerial in itemSerials)
                            {
                                if (itemSerial.Serial != null)
                                {
                                    itemSerial.Serial.Status = SerialStatus.AVAILABLE;
                                    itemSerial.Serial.ReceivedDate = DateTime.Now;
                                    itemSerial.Serial.LocationID = detail.LocationID;
                                    db.Serials.Update(itemSerial.Serial);
                                }

                                var movement = new BusinessObjects.Stock.StockMovement
                                {
                                    VariantID = detail.VariantID,
                                    BatchID = batchId,
                                    SerialID = itemSerial.SerialID,
                                    MovementType = MovementType.RECEIPT,
                                    ReferenceType = ReferenceType.RECEIPT,
                                    ReferenceID = receipt.ReceiptID,
                                    ReferenceCode = receipt.ReceiptCode,
                                    Quantity = 1,
                                    QuantityBefore = qtyBefore + count,
                                    QuantityAfter = qtyBefore + count + 1,
                                    Variance = 1,
                                    ToLocationID = detail.LocationID,
                                    CreatedBy = userId,
                                    CreatedAt = DateTime.Now,
                                    Remark = "Receipt Serial " + (itemSerial.Serial?.SerialNumber ?? "") + " (" + receipt.ReceiptCode + ")"
                                };
                                db.StockMovements.Add(movement);
                                count++;
                            }
                        }
                        else
                        {
                            var movement = new BusinessObjects.Stock.StockMovement
                            {
                                VariantID = detail.VariantID,
                                BatchID = batchId,
                                SerialID = null,
                                MovementType = MovementType.RECEIPT,
                                ReferenceType = ReferenceType.RECEIPT,
                                ReferenceID = receipt.ReceiptID,
                                ReferenceCode = receipt.ReceiptCode,
                                Quantity = baseQty,
                                QuantityBefore = qtyBefore,
                                QuantityAfter = qtyAfter,
                                Variance = baseQty,
                                ToLocationID = detail.LocationID,
                                CreatedBy = userId,
                                CreatedAt = DateTime.Now,
                                Remark = "Receipt " + receipt.ReceiptCode
                            };
                            db.StockMovements.Add(movement);
                        }
                    }

                    receipt.ReceiptDate = DateTime.Now;
                    receipt.Status = BusinessObjects.Procurement.Enums.ReceiptStatus.POSTED;
                    db.GoodsReceipts.Update(receipt);

                    db.SaveChanges();

                    // Recalculate average CostPrice for each variant in the receipt
                    var uniqueVariantIds = receipt.Details.Select(d => d.VariantID).Distinct().ToList();
                    foreach (var variantId in uniqueVariantIds)
                    {
                        var postedDetails = db.GoodsReceiptDetails
                            .Include(d => d.GoodsReceipt)
                            .Include(d => d.ProductVariant)
                                .ThenInclude(pv => pv.Product)
                            .Where(d => d.VariantID == variantId && d.GoodsReceipt.Status == BusinessObjects.Procurement.Enums.ReceiptStatus.POSTED)
                            .ToList();

                        decimal totalCost = 0;
                        decimal totalBaseQty = 0;

                        foreach (var detail in postedDetails)
                        {
                            decimal factor = 1.0m;
                            int baseUnitId = detail.ProductVariant?.Product?.BaseUnitID ?? 0;
                            if (detail.UnitID != baseUnitId)
                            {
                                var pu = db.ProductUnits.FirstOrDefault(u => u.VariantID == detail.VariantID && u.UnitID == detail.UnitID);
                                if (pu != null) factor = pu.ConversionFactor;
                            }

                            decimal baseQty = detail.Quantity * factor;
                            totalCost += detail.UnitPrice * detail.Quantity;
                            totalBaseQty += baseQty;
                        }

                        var variantToUpdate = db.ProductVariants.FirstOrDefault(pv => pv.VariantID == variantId);
                        if (variantToUpdate != null)
                        {
                            variantToUpdate.CostPrice = totalBaseQty > 0 ? (totalCost / totalBaseQty) : 0m;
                            db.ProductVariants.Update(variantToUpdate);
                        }
                    }

                    db.SaveChanges();
                    transaction.Commit();

                    return Ok(new { success = true, message = "Đã nhập kho thành công!" });
                }
                catch (System.Exception ex)
                {
                    transaction.Rollback();
                    return BadRequest(new { message = "Lỗi nhập kho: " + ex.Message });
                }
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
