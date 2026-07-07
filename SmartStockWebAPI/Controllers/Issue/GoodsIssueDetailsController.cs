using Microsoft.AspNetCore.Mvc;
using Services.Issue.Interfaces;
using BusinessObjects.Issue;
using System.Collections.Generic;

namespace SmartStockWebAPI.Controllers.Issue
{
    [Route("api/[controller]")]
    [ApiController]
    public class GoodsIssueDetailsController : ControllerBase
    {
        private readonly IGoodsIssueDetailService _service;

        public GoodsIssueDetailsController(IGoodsIssueDetailService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<IEnumerable<GoodsIssueDetail>> Get()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("{id}")]
        public ActionResult<GoodsIssueDetail> Get(int id)
        {
            var entity = _service.GetById(id);
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        [HttpPost]
        public ActionResult Post([FromBody] GoodsIssueDetail entity)
        {
            _service.Add(entity);
            return Ok();
        }

        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] GoodsIssueDetail entity)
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