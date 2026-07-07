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
    public class UnitsController : ControllerBase
    {
        private readonly IUnitService _service;
        private readonly IMapper _mapper;
        private readonly IValidator<UnitCreateDTO> _createValidator;
        private readonly IValidator<(int Id, UnitUpdateDTO DTO)> _updateValidator;

        public UnitsController(
            IUnitService service,
            IMapper mapper,
            IValidator<UnitCreateDTO> createValidator,
            IValidator<(int Id, UnitUpdateDTO DTO)> updateValidator)
        {
            _service = service;
            _mapper = mapper;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        // GET: api/Units/lookup
        [HttpGet("lookup")]
        public IActionResult GetLookup()
        {
            var units = _service.GetAll()
                .Select(u => new
                {
                    UnitID = u.UnitID,
                    UnitName = u.UnitName,
                    Symbol = u.Symbol
                })
                .ToList();
            return Ok(units);
        }

        // GET: api/Units?search=cai&page=1&pageSize=10
        [HttpGet]
        public IActionResult Get([FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;

            var query = _service.GetAll();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(u => u.UnitName.ToLower().Contains(s) || u.Symbol.ToLower().Contains(s));
            }

            var totalCount = query.Count();
            var items = query.OrderBy(u => u.UnitID)
                             .Skip((page - 1) * pageSize)
                             .Take(pageSize)
                             .ToList();

            var responseItems = _mapper.Map<List<UnitResponseDTO>>(items);

            return Ok(ApiResponse<object>.Ok(new
            {
                totalCount = totalCount,
                items = responseItems,
                page = page,
                pageSize = pageSize
            }));
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var entity = _service.GetById(id);
            if (entity == null) 
                return NotFound(ApiResponse<object>.Fail(404, "Không tìm thấy đơn vị tính"));

            var response = _mapper.Map<UnitResponseDTO>(entity);
            return Ok(ApiResponse<UnitResponseDTO>.Ok(response));
        }

        [HttpPost]
        public IActionResult Post([FromBody] UnitCreateDTO dto)
        {
            var validationResult = _createValidator.Validate(dto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => new { field = e.PropertyName, message = e.ErrorMessage });
                return BadRequest(ApiResponse<object>.Fail(400, "Validation failed", errors));
            }

            var entity = _mapper.Map<Unit>(dto);
            _service.Add(entity);

            var response = _mapper.Map<UnitResponseDTO>(entity);
            return Ok(ApiResponse<UnitResponseDTO>.Created(response));
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] UnitUpdateDTO dto)
        {
            var validationResult = _updateValidator.Validate((id, dto));
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => new { field = e.PropertyName, message = e.ErrorMessage });
                return BadRequest(ApiResponse<object>.Fail(400, "Validation failed", errors));
            }

            var existing = _service.GetById(id);
            if (existing == null) 
                return NotFound(ApiResponse<object>.Fail(404, "Không tìm thấy đơn vị tính"));

            _mapper.Map(dto, existing);
            _service.Update(existing);

            var response = _mapper.Map<UnitResponseDTO>(existing);
            return Ok(ApiResponse<UnitResponseDTO>.Ok(response));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existing = _service.GetById(id);
            if (existing == null) 
                return NotFound(ApiResponse<object>.Fail(404, "Không tìm thấy đơn vị tính"));

            // Check if unit is in use in products or product units
            using var db = new DataAccessLayer.SmartStockContext();
            var isInUseAsBase = db.Products.Any(p => p.BaseUnitID == id);
            var isInUseAsConversion = db.ProductUnits.Any(pu => pu.UnitID == id);

            if (isInUseAsBase || isInUseAsConversion)
            {
                return BadRequest(ApiResponse<object>.Fail(400, "Không thể xóa đơn vị tính này vì đang được gán cho sản phẩm hoặc quy đổi đơn vị!"));
            }

            _service.Delete(id);
            return Ok(ApiResponse<object>.Ok(null, "Xóa đơn vị tính thành công"));
        }
    }
}