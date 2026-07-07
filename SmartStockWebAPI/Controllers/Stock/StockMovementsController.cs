using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Stock.Interfaces;
using BusinessObjects.Stock;
using System.Collections.Generic;
using Microsoft.AspNetCore.OData.Query;
using System.Linq;
using SmartStockWebAPI.DTOs.Stock.Response;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.OData.Routing.Controllers;

namespace SmartStockWebAPI.Controllers.Stock
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StockMovementsController : ODataController
    {
        private readonly IStockMovementService _service;
        private readonly IMapper _mapper;

        public StockMovementsController(IStockMovementService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet]
        [EnableQuery]
        public IActionResult Get()
        {
            var query = _service.GetAll()
                .ProjectTo<StockMovementResponseDTO>(_mapper.ConfigurationProvider);

            return Ok(query);
        }

        [HttpGet("{id}")]
        public ActionResult<StockMovement> Get(int id)
        {
            var entity = _service.GetById(id);
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        [HttpPost]
        public ActionResult Post([FromBody] StockMovement entity)
        {
            _service.Add(entity);
            return Ok();
        }

        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] StockMovement entity)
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
