using Microsoft.AspNetCore.Mvc;
using Services.Product.Interfaces;
using BusinessObjects.Product;
using System.Collections.Generic;
using System.Linq;

namespace SmartStockWebAPI.Controllers.Product
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuppliersController : ControllerBase
    {
        private readonly ISupplierService _service;

        public SuppliersController(ISupplierService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Supplier>> Get()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("{id}")]
        public ActionResult<Supplier> Get(int id)
        {
            var entity = _service.GetById(id);
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        [HttpPost]
        public ActionResult Post([FromBody] Supplier entity)
        {
            var allSuppliers = _service.GetAll().ToList();

            // Validate trùng tên nhà cung cấp (case-insensitive)
            var nameTrimmed = entity.SupplierName?.Trim();
            if (!string.IsNullOrEmpty(nameTrimmed))
            {
                if (allSuppliers.Any(s => s.SupplierName.Trim().ToLower() == nameTrimmed.ToLower()))
                    return BadRequest(new { message = $"Tên nhà cung cấp '{nameTrimmed}' đã tồn tại trong hệ thống." });
            }

            // Validate trùng email (chỉ khi email được nhập)
            var emailTrimmed = entity.Email?.Trim();
            if (!string.IsNullOrEmpty(emailTrimmed))
            {
                if (allSuppliers.Any(s => !string.IsNullOrEmpty(s.Email) &&
                    s.Email.Trim().ToLower() == emailTrimmed.ToLower()))
                    return BadRequest(new { message = $"Email '{emailTrimmed}' đã được sử dụng bởi nhà cung cấp khác." });
            }

            // Validate trùng số điện thoại (chỉ khi SĐT được nhập)
            var phoneTrimmed = entity.Phone?.Trim();
            if (!string.IsNullOrEmpty(phoneTrimmed))
            {
                if (allSuppliers.Any(s => !string.IsNullOrEmpty(s.Phone) &&
                    s.Phone.Trim() == phoneTrimmed))
                    return BadRequest(new { message = $"Số điện thoại '{phoneTrimmed}' đã được sử dụng bởi nhà cung cấp khác." });
            }

            _service.Add(entity);
            return Ok();
        }

        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] Supplier entity)
        {
            // Lấy danh sách nhà cung cấp, loại trừ chính record đang sửa
            var otherSuppliers = _service.GetAll().Where(s => s.SupplierID != id).ToList();

            // Validate trùng tên nhà cung cấp
            var nameTrimmed = entity.SupplierName?.Trim();
            if (!string.IsNullOrEmpty(nameTrimmed))
            {
                if (otherSuppliers.Any(s => s.SupplierName.Trim().ToLower() == nameTrimmed.ToLower()))
                    return BadRequest(new { message = $"Tên nhà cung cấp '{nameTrimmed}' đã tồn tại trong hệ thống." });
            }

            // Validate trùng email
            var emailTrimmed = entity.Email?.Trim();
            if (!string.IsNullOrEmpty(emailTrimmed))
            {
                if (otherSuppliers.Any(s => !string.IsNullOrEmpty(s.Email) &&
                    s.Email.Trim().ToLower() == emailTrimmed.ToLower()))
                    return BadRequest(new { message = $"Email '{emailTrimmed}' đã được sử dụng bởi nhà cung cấp khác." });
            }

            // Validate trùng số điện thoại
            var phoneTrimmed = entity.Phone?.Trim();
            if (!string.IsNullOrEmpty(phoneTrimmed))
            {
                if (otherSuppliers.Any(s => !string.IsNullOrEmpty(s.Phone) &&
                    s.Phone.Trim() == phoneTrimmed))
                    return BadRequest(new { message = $"Số điện thoại '{phoneTrimmed}' đã được sử dụng bởi nhà cung cấp khác." });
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