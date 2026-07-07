using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using FluentValidation;
using Services.Product.Interfaces;
using BusinessObjects.Product;
using BusinessObjects.Product.Enums;
using SmartStockWebAPI.DTOs.Product;
using SmartStockWebAPI.Common.Responses;
using System.Collections.Generic;
using System.Linq;

using Microsoft.EntityFrameworkCore;

namespace SmartStockWebAPI.Controllers.Product
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductVariantsController : ControllerBase
    {
        private readonly IProductVariantService _variantService;
        private readonly IMapper _mapper;
        private readonly IValidator<ProductVariantCreateDTO> _createValidator;
        private readonly IValidator<(int Id, ProductVariantUpdateDTO DTO)> _updateValidator;

        public ProductVariantsController(
            IProductVariantService variantService,
            IMapper mapper,
            IValidator<ProductVariantCreateDTO> createValidator,
            IValidator<(int Id, ProductVariantUpdateDTO DTO)> updateValidator)
        {
            _variantService = variantService;
            _mapper = mapper;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            using var db = new DataAccessLayer.SmartStockContext();
            var variants = db.ProductVariants
                .Include(v => v.Product)
                    .ThenInclude(p => p.BaseUnit)
                .Include(v => v.ProductUnits)
                    .ThenInclude(pu => pu.Unit)
                .Where(v => v.Status == ProductVariantStatus.ACTIVE && v.Product.Status == ProductStatus.ACTIVE)
                .ToList();

            var result = variants.Select(v => new ProductVariantLookupDTO
            {
                VariantID = v.VariantID,
                ProductID = v.ProductID,
                VariantName = v.VariantName,
                ProductName = v.Product?.ProductName ?? "Không xác định",
                SKU = v.SKU,
                Barcode = v.Barcode,
                CostPrice = v.CostPrice,
                ImageUrl = string.IsNullOrEmpty(v.ImageUrl) ? (v.Product?.ImageUrl ?? "") : v.ImageUrl,
                TrackingMethod = (int)(v.Product?.TrackingMethod ?? TrackingMethod.NONE),
                BaseUnitID = v.Product?.BaseUnitID ?? 0,
                BaseUnitSymbol = v.Product?.BaseUnit?.Symbol ?? "Không xác định",
                AllowedUnits = new List<AllowedUnitDTO>
                {
                    new AllowedUnitDTO
                    {
                        UnitID = v.Product?.BaseUnitID ?? 0,
                        UnitName = v.Product?.BaseUnit?.UnitName ?? "Không xác định",
                        Symbol = v.Product?.BaseUnit?.Symbol ?? "Không xác định",
                        ConversionFactor = 1.0m
                    }
                }.Concat(v.ProductUnits.Select(pu => new AllowedUnitDTO
                {
                    UnitID = pu.UnitID,
                    UnitName = pu.Unit?.UnitName ?? "Không xác định",
                    Symbol = pu.Unit?.Symbol ?? "Không xác định",
                    ConversionFactor = pu.ConversionFactor
                })).DistinctBy(u => u.UnitID).ToList()
            }).ToList();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var variant = _variantService.GetById(id);
            if (variant == null)
                return NotFound(ApiResponse<object>.Fail(404, "Variant not found"));

            var response = _mapper.Map<ProductVariantResponseDTO>(variant);
            return Ok(ApiResponse<ProductVariantResponseDTO>.Ok(response));
        }

        [HttpGet("product/{productId}")]
        public IActionResult GetByProduct(int productId)
        {
            var variants = _variantService.GetVariantsByProductId(productId).ToList();
            var response = _mapper.Map<List<ProductVariantResponseDTO>>(variants);
            return Ok(ApiResponse<List<ProductVariantResponseDTO>>.Ok(response));
        }

        [HttpPost]
        public IActionResult Create([FromBody] ProductVariantCreateDTO dto, [FromQuery] int productId)
        {
            var validationResult = _createValidator.Validate(dto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => new { field = e.PropertyName, message = e.ErrorMessage });
                return BadRequest(ApiResponse<object>.Fail(400, "Validation failed", errors));
            }

            var variant = _mapper.Map<ProductVariant>(dto);
            variant.ProductID = productId;
            variant.ImageUrl = variant.ImageUrl ?? string.Empty;
            variant.Status = ProductVariantStatus.ACTIVE;
            variant.CostPrice = 0m;

            _variantService.Add(variant);
            var response = _mapper.Map<ProductVariantResponseDTO>(variant);
            return Ok(ApiResponse<ProductVariantResponseDTO>.Created(response));
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] ProductVariantUpdateDTO dto)
        {
            var validationResult = _updateValidator.Validate((id, dto));
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => new { field = e.PropertyName, message = e.ErrorMessage });
                return BadRequest(ApiResponse<object>.Fail(400, "Validation failed", errors));
            }

            var existing = _variantService.GetById(id);
            if (existing == null)
                return NotFound(ApiResponse<object>.Fail(404, "Variant not found"));

            var originalCostPrice = existing.CostPrice;
            _mapper.Map(dto, existing);
            existing.CostPrice = originalCostPrice;
            existing.ImageUrl = existing.ImageUrl ?? string.Empty;
            _variantService.Update(existing);

            var response = _mapper.Map<ProductVariantResponseDTO>(existing);
            return Ok(ApiResponse<ProductVariantResponseDTO>.Ok(response));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existing = _variantService.GetById(id);
            if (existing == null)
                return NotFound(ApiResponse<object>.Fail(404, "Variant not found"));

            // Check if variant has inventory transactions
            using var db = new DataAccessLayer.SmartStockContext();
            var hasMovements = db.StockMovements.Any(m => m.VariantID == id);
            var hasBalances = db.StockBalances.Any(b => b.VariantID == id && b.Quantity > 0);

            if (hasMovements || hasBalances)
            {
                return BadRequest(ApiResponse<object>.Fail(400, "Không thể xóa biến thể này vì đã có giao dịch tồn kho!"));
            }

            _variantService.Delete(id);
            return Ok(ApiResponse<object>.Ok(null, "Xóa biến thể thành công"));
        }
    }
}


