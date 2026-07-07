using Microsoft.AspNetCore.Mvc;
using Services.Product.Interfaces;
using BusinessObjects.Product;
using System.Collections.Generic;
using System.Linq;

namespace SmartStockWebAPI.Controllers.Product
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategorysController : ControllerBase
    {
        private readonly ICategoryService _service;

        public CategorysController(ICategoryService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Category>> Get()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("{id}")]
        public ActionResult<Category> Get(int id)
        {
            var entity = _service.GetById(id);
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        [HttpPost]
        public ActionResult Post([FromBody] Category entity)
        {
            // Validate trùng tên danh mục (case-insensitive)
            var nameTrimmed = entity.CategoryName?.Trim();
            if (!string.IsNullOrEmpty(nameTrimmed))
            {
                var duplicate = _service.GetAll()
                    .Any(c => c.CategoryName.Trim().ToLower() == nameTrimmed.ToLower());
                if (duplicate)
                    return BadRequest(new { message = $"Tên danh mục '{nameTrimmed}' đã tồn tại trong hệ thống." });
            }

            _service.Add(entity);
            return Ok();
        }

        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] Category entity)
        {
            // Validate trùng tên danh mục (loại trừ chính record đang sửa)
            var nameTrimmed = entity.CategoryName?.Trim();
            if (!string.IsNullOrEmpty(nameTrimmed))
            {
                var duplicate = _service.GetAll()
                    .Any(c => c.CategoryID != id && c.CategoryName.Trim().ToLower() == nameTrimmed.ToLower());
                if (duplicate)
                    return BadRequest(new { message = $"Tên danh mục '{nameTrimmed}' đã tồn tại trong hệ thống." });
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