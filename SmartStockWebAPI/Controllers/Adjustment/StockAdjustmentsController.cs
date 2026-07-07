using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Adjustment.Interfaces;
using BusinessObjects.Adjustment;
using System.Collections.Generic;

namespace SmartStockWebAPI.Controllers.Adjustment
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StockAdjustmentsController : ControllerBase
    {
        private readonly IStockAdjustmentService _service;

        public StockAdjustmentsController(IStockAdjustmentService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<IEnumerable<StockAdjustment>> Get()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("{id}")]
        public ActionResult<StockAdjustment> Get(int id)
        {
            var entity = _service.GetById(id);
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        [HttpPost]
        public ActionResult Post([FromBody] StockAdjustment entity)
        {
            _service.Add(entity);
            return Ok();
        }

        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] StockAdjustment entity)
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
