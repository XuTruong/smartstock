using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Stock.Interfaces;
using BusinessObjects.Stock;
using System.Collections.Generic;
using Microsoft.AspNetCore.OData.Query;
using SmartStockWebAPI.DTOs.Stock.Response;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.OData.Routing.Controllers;


namespace SmartStockWebAPI.Controllers.Stock
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BatchsController : ODataController
    {
        private readonly IBatchService _service;
        private readonly IMapper _mapper;

        public BatchsController(IBatchService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet]
        [EnableQuery]
        public IActionResult Get()
        {
            var query = _service.GetAll().ProjectTo<BatchResponseDTO>(_mapper.ConfigurationProvider);
            return Ok(query);
        }

        [HttpGet("{id}")]
        public ActionResult<Batch> Get(int id)
        {
            var entity = _service.GetById(id);
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        [HttpPost]
        public ActionResult Post([FromBody] Batch entity)
        {
            _service.Add(entity);
            return Ok();
        }

        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] Batch entity)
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
