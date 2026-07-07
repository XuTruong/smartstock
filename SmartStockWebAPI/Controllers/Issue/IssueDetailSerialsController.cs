using Microsoft.AspNetCore.Mvc;
using Services.Issue.Interfaces;
using BusinessObjects.Issue;
using System.Collections.Generic;

namespace SmartStockWebAPI.Controllers.Issue
{
    [Route("api/[controller]")]
    [ApiController]
    public class IssueDetailSerialsController : ControllerBase
    {
        private readonly IIssueDetailSerialService _service;

        public IssueDetailSerialsController(IIssueDetailSerialService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<IEnumerable<IssueDetailSerial>> Get()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("{id}")]
        public ActionResult<IssueDetailSerial> Get(int id)
        {
            var entity = _service.GetById(id);
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        [HttpPost]
        public ActionResult Post([FromBody] IssueDetailSerial entity)
        {
            _service.Add(entity);
            return Ok();
        }

        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] IssueDetailSerial entity)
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