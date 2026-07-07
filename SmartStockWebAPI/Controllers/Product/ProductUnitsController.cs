using Microsoft.AspNetCore.Mvc;
using Services.Product.Interfaces;
using BusinessObjects.Product;
using SmartStockWebAPI.DTOs.Product;
using SmartStockWebAPI.Common.Responses;
using AutoMapper;
using FluentValidation;
using System.Collections.Generic;
using System.Linq;

namespace SmartStockWebAPI.Controllers.Product
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductUnitsController : ControllerBase
    {
        private readonly IProductUnitService _service;
        private readonly IMapper _mapper;
        private readonly IValidator<ProductUnitCreateDTO> _createValidator;
        private readonly IValidator<ProductUnitUpdateDTO> _updateValidator;

        public ProductUnitsController(
            IProductUnitService service,
            IMapper mapper,
            IValidator<ProductUnitCreateDTO> createValidator,
            IValidator<ProductUnitUpdateDTO> updateValidator)
        {
            _service = service;
            _mapper = mapper;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        // GET: api/ProductUnits/variant/{variantId}
        [HttpGet("variant/{variantId}")]
        public IActionResult GetByVariant(int variantId)
        {
            using var db = new DataAccessLayer.SmartStockContext();
            var conversions = db.ProductUnits
                .Where(pu => pu.VariantID == variantId)
                .Select(pu => new ProductUnitResponseDTO
                {
                    ProductUnitID = pu.ProductUnitID,
                    VariantID = pu.VariantID,
                    UnitID = pu.UnitID,
                    UnitName = pu.Unit != null ? pu.Unit.UnitName : "",
                    Symbol = pu.Unit != null ? pu.Unit.Symbol : "",
                    ConversionFactor = pu.ConversionFactor
                })
                .ToList();

            return Ok(ApiResponse<List<ProductUnitResponseDTO>>.Ok(conversions));
        }

        // GET: api/ProductUnits/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var entity = _service.GetById(id);
            if (entity == null)
                return NotFound(ApiResponse<object>.Fail(404, "Không tìm thấy dòng quy đổi đơn vị"));

            using var db = new DataAccessLayer.SmartStockContext();
            var unit = db.Units.FirstOrDefault(u => u.UnitID == entity.UnitID);

            var response = _mapper.Map<ProductUnitResponseDTO>(entity);
            if (unit != null)
            {
                response.UnitName = unit.UnitName;
                response.Symbol = unit.Symbol;
            }

            return Ok(ApiResponse<ProductUnitResponseDTO>.Ok(response));
        }

        // POST: api/ProductUnits
        [HttpPost]
        public IActionResult Post([FromBody] ProductUnitCreateDTO dto)
        {
            var validationResult = _createValidator.Validate(dto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => new { field = e.PropertyName, message = e.ErrorMessage });
                return BadRequest(ApiResponse<object>.Fail(400, "Validation failed", errors));
            }

            var entity = _mapper.Map<ProductUnit>(dto);
            _service.Add(entity);

            using var db = new DataAccessLayer.SmartStockContext();
            var unit = db.Units.FirstOrDefault(u => u.UnitID == entity.UnitID);
            
            var response = _mapper.Map<ProductUnitResponseDTO>(entity);
            if (unit != null)
            {
                response.UnitName = unit.UnitName;
                response.Symbol = unit.Symbol;
            }

            return Ok(ApiResponse<ProductUnitResponseDTO>.Created(response));
        }

        // PUT: api/ProductUnits/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] ProductUnitUpdateDTO dto)
        {
            var validationResult = _updateValidator.Validate(dto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => new { field = e.PropertyName, message = e.ErrorMessage });
                return BadRequest(ApiResponse<object>.Fail(400, "Validation failed", errors));
            }

            var existing = _service.GetById(id);
            if (existing == null)
                return NotFound(ApiResponse<object>.Fail(404, "Không tìm thấy dòng quy đổi đơn vị"));

            _mapper.Map(dto, existing);
            _service.Update(existing);

            using var db = new DataAccessLayer.SmartStockContext();
            var unit = db.Units.FirstOrDefault(u => u.UnitID == existing.UnitID);

            var response = _mapper.Map<ProductUnitResponseDTO>(existing);
            if (unit != null)
            {
                response.UnitName = unit.UnitName;
                response.Symbol = unit.Symbol;
            }

            return Ok(ApiResponse<ProductUnitResponseDTO>.Ok(response));
        }

        // DELETE: api/ProductUnits/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existing = _service.GetById(id);
            if (existing == null)
                return NotFound(ApiResponse<object>.Fail(404, "Không tìm thấy dòng quy đổi đơn vị"));

            // Check if this unit conversion is currently in use in inventory transactions (procurement or issue)
            using var db = new DataAccessLayer.SmartStockContext();
            var isInUseInProcurement = db.GoodsReceiptDetails.Any(grd => grd.VariantID == existing.VariantID && grd.UnitID == existing.UnitID);
            var isInUseInIssue = db.GoodsIssueDetails.Any(gid => gid.VariantID == existing.VariantID && gid.UnitID == existing.UnitID);

            if (isInUseInProcurement || isInUseInIssue)
            {
                return BadRequest(ApiResponse<object>.Fail(400, "Không thể xóa quy đổi đơn vị này vì đã có giao dịch sử dụng đơn vị này!"));
            }

            _service.Delete(id);
            return Ok(ApiResponse<object>.Ok(null, "Xóa đơn vị quy đổi thành công"));
        }
    }
}