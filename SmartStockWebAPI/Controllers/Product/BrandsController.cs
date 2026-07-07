using Microsoft.AspNetCore.Mvc;
using Services.Product.Interfaces;
using BusinessObjects.Product;
using System.Collections.Generic;
using System.Linq;

namespace SmartStockWebAPI.Controllers.Product
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandsController : ControllerBase
    {
        private readonly IBrandService _service;

        public BrandsController(IBrandService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Brand>> Get()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("{id}")]
        public ActionResult<Brand> Get(int id)
        {
            var entity = _service.GetById(id);
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        [HttpPost]
        public ActionResult Post([FromBody] Brand entity)
        {
            // Validate trùng tên thương hiệu (case-insensitive)
            var nameTrimmed = entity.BrandName?.Trim();
            if (!string.IsNullOrEmpty(nameTrimmed))
            {
                var duplicate = _service.GetAll()
                    .Any(b => b.BrandName.Trim().ToLower() == nameTrimmed.ToLower());
                if (duplicate)
                    return BadRequest(new { message = $"Tên thương hiệu '{nameTrimmed}' đã tồn tại trong hệ thống." });
            }

            _service.Add(entity);
            return Ok();
        }

        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] Brand entity)
        {
            // Validate trùng tên thương hiệu (loại trừ chính record đang sửa)
            var nameTrimmed = entity.BrandName?.Trim();
            if (!string.IsNullOrEmpty(nameTrimmed))
            {
                var duplicate = _service.GetAll()
                    .Any(b => b.BrandID != id && b.BrandName.Trim().ToLower() == nameTrimmed.ToLower());
                if (duplicate)
                    return BadRequest(new { message = $"Tên thương hiệu '{nameTrimmed}' đã tồn tại trong hệ thống." });
            }

            _service.Update(entity);
            return Ok();
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            _service.Delete(id);
            return Ok();
        }
    }
}