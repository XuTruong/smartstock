using Microsoft.AspNetCore.Mvc;
using Services.Procurement.Interfaces;
using BusinessObjects.Procurement;
using System.Collections.Generic;

namespace SmartStockWebAPI.Controllers.Procurement
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReceiptDetailSerialsController : ControllerBase
    {
        private readonly IReceiptDetailSerialService _service;

        public ReceiptDetailSerialsController(IReceiptDetailSerialService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<IEnumerable<ReceiptDetailSerial>> Get()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("{id}")]
        public ActionResult<ReceiptDetailSerial> Get(int id)
        {
            var entity = _service.GetById(id);
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        [HttpPost]
        public ActionResult Post([FromBody] ReceiptDetailSerial entity)
        {
            _service.Add(entity);
            return Ok();
        }

        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] ReceiptDetailSerial entity)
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