using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using FluentValidation;
using Services.Product.Interfaces;
using BusinessObjects.Product;
using BusinessObjects.Product.Enums;
using SmartStockWebAPI.DTOs.Product;
using SmartStockWebAPI.DTOs.Product.Request;
using SmartStockWebAPI.Common.Responses;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SmartStockWebAPI.Controllers.Product
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IProductVariantService _variantService;
        private readonly IMapper _mapper;
        private readonly IValidator<ProductCreateDTO> _createValidator;
        private readonly IValidator<(int Id, ProductUpdateDTO DTO)> _updateValidator;

        public ProductsController(
            IProductService productService,
            IProductVariantService variantService,
            IMapper mapper,
            IValidator<ProductCreateDTO> createValidator,
            IValidator<(int Id, ProductUpdateDTO DTO)> updateValidator)
        {
            _productService = productService;
            _variantService = variantService;
            _mapper = mapper;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        // GET: api/Products?search=...&categoryId=...&brandId=...&trackingMethod=...&page=...&pageSize=...
        [HttpGet]
        public IActionResult Get(
            [FromQuery] string? search,
            [FromQuery] int? categoryId,
            [FromQuery] int? brandId,
            [FromQuery] TrackingMethod? trackingMethod,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;

            var query = _productService.GetProductsWithDetails();

            // Filters
            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                // Find variants that match SKU or Barcode first
                using var db = new DataAccessLayer.SmartStockContext();
                var matchingProductIdsFromVariants = db.ProductVariants
                    .Where(v => v.SKU.ToLower().Contains(s) || v.Barcode.ToLower().Contains(s))
                    .Select(v => v.ProductID)
                    .Distinct()
                    .ToList();

                query = query.Where(p => p.ProductName.ToLower().Contains(s) || matchingProductIdsFromVariants.Contains(p.ProductID));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryID == categoryId.Value);
            }

            if (brandId.HasValue)
            {
                query = query.Where(p => p.BrandID == brandId.Value);
            }

            if (trackingMethod.HasValue)
            {
                query = query.Where(p => p.TrackingMethod == trackingMethod.Value);
            }

            var totalCount = query.Count();
            var items = query.OrderByDescending(p => p.ProductID)
                             .Skip((page - 1) * pageSize)
                             .Take(pageSize)
                             .ToList();

            // Map and include variants
            using var context = new DataAccessLayer.SmartStockContext();
            var responseItems = items.Select(p =>
            {
                var dto = _mapper.Map<ProductResponseDTO>(p);
                var variants = context.ProductVariants.Where(v => v.ProductID == p.ProductID).ToList();
                dto.ProductVariants = _mapper.Map<List<ProductVariantResponseDTO>>(variants);
                return dto;
            }).ToList();

            return Ok(ApiResponse<object>.Ok(new
            {
                totalCount = totalCount,
                items = responseItems,
                page = page,
                pageSize = pageSize
            }));
        }

        // GET: api/Products/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var product = _productService.GetProductsWithDetails().FirstOrDefault(p => p.ProductID == id);
            if (product == null)
                return NotFound(ApiResponse<object>.Fail(404, "Không tìm thấy sản phẩm"));

            using var context = new DataAccessLayer.SmartStockContext();
            var variants = context.ProductVariants.Where(v => v.ProductID == id).ToList();

            var response = _mapper.Map<ProductResponseDTO>(product);
            response.ProductVariants = _mapper.Map<List<ProductVariantResponseDTO>>(variants);

            return Ok(ApiResponse<ProductResponseDTO>.Ok(response));
        }

        // POST: api/Products
        [HttpPost]
        public IActionResult Post([FromBody] ProductCreateDTO dto)
        {
            var validationResult = _createValidator.Validate(dto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => new { field = e.PropertyName, message = e.ErrorMessage });
                return BadRequest(ApiResponse<object>.Fail(400, "Validation failed", errors));
            }

            var newProduct = new BusinessObjects.Product.Product
            {
                ProductName = dto.ProductName,
                CategoryID = dto.CategoryID,
                BrandID = dto.BrandID ?? 1,
                BaseUnitID = dto.BaseUnitID,
                TrackingMethod = dto.TrackingMethod,
                ImageUrl = dto.ImageUrl ?? string.Empty,
                Description = dto.Description ?? string.Empty,
                Status = ProductStatus.ACTIVE,
            };

            // Add product first to get ID
            _productService.Add(newProduct);

            var response = _mapper.Map<ProductResponseDTO>(newProduct);
            response.ProductVariants = new List<ProductVariantResponseDTO>();

            return Ok(ApiResponse<ProductResponseDTO>.Created(response));
        }

        // PUT: api/Products/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] ProductUpdateDTO dto)
        {
            var validationResult = _updateValidator.Validate((id, dto));
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => new { field = e.PropertyName, message = e.ErrorMessage });
                return BadRequest(ApiResponse<object>.Fail(400, "Validation failed", errors));
            }

            var existing = _productService.GetById(id);
            if (existing == null)
                return NotFound(ApiResponse<object>.Fail(404, "Không tìm thấy sản phẩm"));

            existing.ProductName = dto.ProductName;
            existing.CategoryID = dto.CategoryID;
            existing.BrandID = dto.BrandID ?? 1;
            existing.BaseUnitID = dto.BaseUnitID;
            existing.TrackingMethod = dto.TrackingMethod;
            existing.ImageUrl = dto.ImageUrl ?? string.Empty;
            existing.Description = dto.Description ?? string.Empty;
            if (dto.Status.HasValue) 
            {
                if (Enum.IsDefined(typeof(ProductStatus), dto.Status.Value))
                    existing.Status = (ProductStatus)dto.Status.Value;
            }

            try
            {
                _productService.Update(existing);
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail(400, ex.Message));
            }

            // Sync default variant name if it is the only variant and has the same name
            using var context = new DataAccessLayer.SmartStockContext();
            var variants = context.ProductVariants.Where(v => v.ProductID == id).ToList();
            if (variants.Count == 1)
            {
                var single = variants.First();
                single.VariantName = dto.ProductName;
                _variantService.Update(single);
            }

            var response = _mapper.Map<ProductResponseDTO>(existing);
            response.ProductVariants = _mapper.Map<List<ProductVariantResponseDTO>>(variants);

            return Ok(ApiResponse<ProductResponseDTO>.Ok(response));
        }

        // PATCH: api/Products/5/status
        [HttpPatch("{id}/status")]
        public IActionResult ChangeStatus(int id, [FromQuery] int status)
        {
            if (!Enum.IsDefined(typeof(ProductStatus), status))
            {
                return BadRequest(ApiResponse<object>.Fail(400, "Trạng thái không hợp lệ."));
            }

            var existing = _productService.GetById(id);
            if (existing == null)
                return NotFound(ApiResponse<object>.Fail(404, "Không tìm thấy sản phẩm"));

            existing.Status = (ProductStatus)status;
            _productService.Update(existing);

            return Ok(ApiResponse<object>.Ok(null, "Cập nhật trạng thái thành công"));
        }

        // DELETE: api/Products/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existing = _productService.GetById(id);
            if (existing == null)
                return NotFound(ApiResponse<object>.Fail(404, "Không tìm thấy sản phẩm"));

            // Check if product has variants with inventory transactions
            using var db = new DataAccessLayer.SmartStockContext();
            var variantIds = db.ProductVariants
                .Where(v => v.ProductID == id)
                .Select(v => v.VariantID)
                .ToList();

            if (variantIds.Any())
            {
                var hasMovements = db.StockMovements.Any(m => variantIds.Contains(m.VariantID));
                var hasBalances = db.StockBalances.Any(b => variantIds.Contains(b.VariantID) && b.Quantity > 0);

                if (hasMovements || hasBalances)
                {
                    return BadRequest(ApiResponse<object>.Fail(400, "Không thể xóa sản phẩm này vì đã phát sinh giao dịch tồn kho!"));
                }

                // Delete all variants if no transactions exist
                foreach (var variantId in variantIds)
                {
                    _variantService.Delete(variantId);
                }
            }

            _productService.Delete(id);
            return Ok(ApiResponse<object>.Ok(null, "Xóa sản phẩm thành công"));
        }
    }
}

