using Microsoft.AspNetCore.Mvc;
using Services.Warehouse.Interfaces;
using BusinessObjects.Warehouse;
using BusinessObjects.Warehouse.Enums;
using BusinessObjects.Stock;
using AutoMapper;
using FluentValidation;
using SmartStockWebAPI.DTOs.Warehouse;
using SmartStockWebAPI.Common.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace SmartStockWebAPI.Controllers.Warehouse
{
    [Route("api/[controller]")]
    [ApiController]
    public class StorageLocationsController : ControllerBase
    {
        private readonly IStorageLocationService _service;
        private readonly IWarehouseService _warehouseService;
        private readonly IMapper _mapper;
        private readonly IValidator<StorageLocationCreateDTO> _createValidator;
        private readonly IValidator<(int Id, StorageLocationUpdateDTO DTO)> _updateValidator;

        public StorageLocationsController(
            IStorageLocationService service,
            IWarehouseService warehouseService,
            IMapper mapper,
            IValidator<StorageLocationCreateDTO> createValidator,
            IValidator<(int Id, StorageLocationUpdateDTO DTO)> updateValidator)
        {
            _service = service;
            _warehouseService = warehouseService;
            _mapper = mapper;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        // GET: api/StorageLocations/lookup
        [HttpGet("lookup")]
        public IActionResult GetLookup()
        {
            var locations = _service.GetStorageLocationsWithDetails()
                .Where(s => s.Status == StorageLocationStatus.ACTIVE && s.Warehouse != null && s.Warehouse.Status == WarehouseStatus.ACTIVE)
                .Select(s => new
                {
                    LocationID = s.LocationID,
                    LocationCode = s.LocationCode,
                    WarehouseID = s.WarehouseID
                })
                .ToList();
            return Ok(locations);
        }

        // GET: api/StorageLocations?search=...&warehouseId=...&page=...&pageSize=...
        [HttpGet]
        public IActionResult Get(
            [FromQuery] string? search,
            [FromQuery] int? warehouseId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;

            var query = _service.GetStorageLocationsWithDetails();

            if (warehouseId.HasValue && warehouseId.Value > 0)
            {
                query = query.Where(s => s.WarehouseID == warehouseId.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(x => x.LocationCode.ToLower().Contains(s) ||
                                         x.Zone.ToLower().Contains(s) ||
                                         x.Rack.ToLower().Contains(s) ||
                                         x.Shelf.ToLower().Contains(s) ||
                                         x.Bin.ToLower().Contains(s));
            }

            var totalCount = query.Count();
            var items = query.OrderByDescending(s => s.LocationID)
                             .Skip((page - 1) * pageSize)
                             .Take(pageSize)
                             .ToList();

            var responseItems = _mapper.Map<List<StorageLocationResponseDTO>>(items);

            return Ok(ApiResponse<object>.Ok(new
            {
                totalCount = totalCount,
                items = responseItems,
                page = page,
                pageSize = pageSize
            }));
        }

        // GET: api/StorageLocations/{id}
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var location = _service.GetStorageLocationsWithDetails().FirstOrDefault(s => s.LocationID == id);
            if (location == null)
            {
                return NotFound(ApiResponse<object>.Fail(404, "Không tìm thấy vị trí lưu trữ này."));
            }

            var response = _mapper.Map<StorageLocationDetailsDTO>(location);

            // Fetch and map StockBalances manually to include nested relationships
            using var db = new DataAccessLayer.SmartStockContext();
            var balances = db.StockBalances
                .Include(sb => sb.ProductVariant)
                    .ThenInclude(pv => pv.Product)
                .Include(sb => sb.Batch)
                .Where(sb => sb.LocationID == id)
                .ToList();

            var responseBalances = _mapper.Map<List<StockBalanceResponseDTO>>(balances);

            // Fetch available serials at this location
            var serials = db.Serials
                .Where(s => s.LocationID == id && s.Status == BusinessObjects.Stock.Enums.SerialStatus.AVAILABLE)
                .ToList();

            foreach (var rb in responseBalances)
            {
                rb.SerialNumbers = serials
                    .Where(s => s.VariantID == rb.VariantID && (rb.BatchID == null || s.BatchID == rb.BatchID))
                    .Select(s => s.SerialNumber)
                    .ToList();
            }

            response.StockBalances = responseBalances;

            return Ok(ApiResponse<StorageLocationDetailsDTO>.Ok(response));
        }

        // POST: api/StorageLocations
        [HttpPost]
        public IActionResult Post([FromBody] StorageLocationCreateDTO dto)
        {
            var validationResult = _createValidator.Validate(dto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => new { field = e.PropertyName, message = e.ErrorMessage }).ToList();
                return BadRequest(ApiResponse<object>.Fail(400, "Dữ liệu không hợp lệ.", errors));
            }

            var location = _mapper.Map<StorageLocation>(dto);
            location.LocationCode = $"{dto.Zone?.Trim()}-{dto.Rack?.Trim()}-{dto.Shelf?.Trim()}-{dto.Bin?.Trim()}".ToUpper();

            _service.Add(location);

            // Fetch the created one to return with Warehouse Details
            var created = _service.GetStorageLocationsWithDetails().FirstOrDefault(s => s.LocationID == location.LocationID);
            var response = _mapper.Map<StorageLocationResponseDTO>(created);

            return Ok(ApiResponse<StorageLocationResponseDTO>.Ok(response));
        }

        // PUT: api/StorageLocations/{id}
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] StorageLocationUpdateDTO dto)
        {
            var existing = _service.GetById(id);
            if (existing == null)
            {
                return NotFound(ApiResponse<object>.Fail(404, "Không tìm thấy vị trí lưu trữ này."));
            }

            var validationResult = _updateValidator.Validate((id, dto));
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => new { field = e.PropertyName, message = e.ErrorMessage }).ToList();
                return BadRequest(ApiResponse<object>.Fail(400, "Dữ liệu không hợp lệ.", errors));
            }

            // Check if changing status to Inactive while stock exists
            if (dto.Status == 0) // INACTIVE
            {
                using var db = new DataAccessLayer.SmartStockContext();
                bool hasStock = db.StockBalances.Any(sb => sb.LocationID == id && sb.Quantity > 0);
                if (hasStock)
                {
                    return BadRequest(ApiResponse<object>.Fail(400, "Không thể chuyển trạng thái INACTIVE vì vị trí này đang còn tồn kho."));
                }
            }

            _mapper.Map(dto, existing);
            existing.LocationCode = $"{dto.Zone?.Trim()}-{dto.Rack?.Trim()}-{dto.Shelf?.Trim()}-{dto.Bin?.Trim()}".ToUpper();

            _service.Update(existing);

            var updated = _service.GetStorageLocationsWithDetails().FirstOrDefault(s => s.LocationID == id);
            var response = _mapper.Map<StorageLocationResponseDTO>(updated);

            return Ok(ApiResponse<StorageLocationResponseDTO>.Ok(response));
        }

        // DELETE: api/StorageLocations/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existing = _service.GetById(id);
            if (existing == null)
            {
                return NotFound(ApiResponse<object>.Fail(404, "Không tìm thấy vị trí lưu trữ này."));
            }

            // Check if location has references in transactional/stock tables
            using var db = new DataAccessLayer.SmartStockContext();
            bool hasData = db.StockBalances.Any(sb => sb.LocationID == id)
                           || db.StockMovements.Any(sm => sm.FromLocationID == id || sm.ToLocationID == id)
                           || db.GoodsReceiptDetails.Any(gr => gr.LocationID == id)
                           || db.GoodsIssueDetails.Any(gi => gi.LocationID == id)
                           || db.InventoryCountDetails.Any(ic => ic.LocationID == id)
                           || db.StockAdjustments.Any(sa => sa.LocationID == id)
                           || db.IncidentReports.Any(ir => ir.LocationID == id);

            if (hasData)
            {
                return BadRequest(ApiResponse<object>.Fail(400, "Không thể xóa vị trí đã phát sinh giao dịch kho hoặc số dư tồn kho."));
            }

            _service.Delete(id);
            return Ok(ApiResponse<object>.Ok(null, "Xóa vị trí lưu trữ thành công."));
        }

        // PATCH: api/StorageLocations/{id}/status
        [HttpPatch("{id}/status")]
        public IActionResult UpdateStatus(int id, [FromBody] StatusUpdateModel statusModel)
        {
            var existing = _service.GetById(id);
            if (existing == null)
            {
                return NotFound(ApiResponse<object>.Fail(404, "Không tìm thấy vị trí lưu trữ này."));
            }

            if (statusModel.Status < 0 || statusModel.Status > 3)
            {
                return BadRequest(ApiResponse<object>.Fail(400, "Trạng thái không hợp lệ."));
            }

            if (statusModel.Status == 0) // INACTIVE
            {
                using var db = new DataAccessLayer.SmartStockContext();
                bool hasStock = db.StockBalances.Any(sb => sb.LocationID == id && sb.Quantity > 0);
                if (hasStock)
                {
                    return BadRequest(ApiResponse<object>.Fail(400, "Không thể chuyển trạng thái INACTIVE vì vị trí này đang còn tồn kho."));
                }
            }

            existing.Status = (StorageLocationStatus)statusModel.Status;
            _service.Update(existing);

            return Ok(ApiResponse<object>.Ok(new { id = id, status = existing.Status }, "Cập nhật trạng thái thành công."));
        }

        // GET: api/StorageLocations/warehouses/active
        [HttpGet("warehouses/active")]
        public IActionResult GetActiveWarehouses()
        {
            var activeWarehouses = _warehouseService.GetAll()
                .Where(w => w.Status == WarehouseStatus.ACTIVE)
                .Select(w => new { w.WarehouseID, w.WarehouseName })
                .ToList();

            return Ok(ApiResponse<object>.Ok(activeWarehouses));
        }

        public class StatusUpdateModel
        {
            public int Status { get; set; }
        }
    }
}


