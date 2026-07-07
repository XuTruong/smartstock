using Microsoft.AspNetCore.Mvc;
using Services.Inventory.Interfaces;
using BusinessObjects.Inventory;
using System.Collections.Generic;

namespace SmartStockWebAPI.Controllers.Inventory
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryCountDetailsController : ControllerBase
    {
        private readonly IInventoryCountDetailService _service;

        public InventoryCountDetailsController(IInventoryCountDetailService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<IEnumerable<InventoryCountDetail>> Get()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("{id}")]
        public ActionResult<InventoryCountDetail> Get(int id)
        {
            var entity = _service.GetById(id);
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        [HttpPost]
        public ActionResult Post([FromBody] InventoryCountDetail entity)
        {
            _service.Add(entity);
            return Ok();
        }

        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] InventoryCountDetail entity)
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
    }
}