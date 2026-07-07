using Microsoft.AspNetCore.Mvc;
using Services.Warehouse.Interfaces;
using BusinessObjects.Warehouse;
using System.Collections.Generic;

namespace SmartStockWebAPI.Controllers.Warehouse
{
    [Route("api/[controller]")]
    [ApiController]
    public class WarehousesController : ControllerBase
    {
        private readonly IWarehouseService _service;

        public WarehousesController(IWarehouseService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<IEnumerable<BusinessObjects.Warehouse.Warehouse>> Get()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("{id}")]
        public ActionResult<BusinessObjects.Warehouse.Warehouse> Get(int id)
        {
            var entity = _service.GetById(id);
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        [HttpPost]
        public ActionResult Post([FromBody] BusinessObjects.Warehouse.Warehouse entity)
        {
            _service.Add(entity);
            return Ok();
        }

        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] BusinessObjects.Warehouse.Warehouse entity)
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